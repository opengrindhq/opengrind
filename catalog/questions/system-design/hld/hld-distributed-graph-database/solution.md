## The question {#question}

A bank's fraud team keeps a graph: people, accounts, and the links between them. A link says that someone owns an account, or that one account paid another. Investigators follow those links to see who is connected to whom. So do automatic checks, which can stop a payout.

Design the database behind it.

{{figure: question}}

Here's one case to keep in mind. Dana is the suspect in an open fraud case. She owns the account Ash, which paid Birch, which paid Cedar.

This morning, Cedar pays Elm, which belongs to Omar. A moment later, Omar asks for a payout from Fir, his other account.

{{figure: chain}}

Before the money leaves, the bank asks: is Fir joined to Dana by a chain of links? It is, by six links. One of them is only a moment old. {{fig:chain}} must never come back without it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What do people ask the database? | Two things. Investigators ask for everything within a few links of someone. And before a risky payout, an automatic check asks whether a chain of up to six links joins the account to a suspect. A rule picks the two. |
| How busy is it? | At peak, about {{check_rate}} and {{new_links}}. Most payments repeat a link that's already there. |
| Does the direction of a payment matter to a chain? | No. A chain may follow a link from either end. |
| If Cedar pays Elm ten times, is that ten links? | One link, made by the first payment. The payments themselves stay in the bank's ledger. |
| What if a check can't finish in time? | Hold the payout and check again. If that fails too, a person looks. Never let it through as if nothing was found. |
| Half the city pays the power company. Does a chain through it count? | Not for a block, once our staff have marked the company as known. But say that the walk stopped there. |

So the database does three things:

- It adds and removes people, accounts and links. No link ever points to one that doesn't exist.
- It finds everything within a few links of a person or account.
- It says whether a chain of up to six links joins two of them, and shows it.

And it does them well. A query finds every link that was confirmed before it started. It sees the graph as it was at one moment. And one account with millions of links must not slow the others down.

We're not scoring how risky a payment is, or running jobs over the whole graph. All our machines are in one region, in three sites: separate buildings, each with its own power.

## The numbers that matter {#numbers}

Four numbers decide something here. They are our assumptions, or sums of them.

- **{{graph_bytes}}** is the whole graph, for {{nodes}}. We'll spread it over many machines.
- **{{avg_links}}** is how many one person or account has, on average. So each step along a chain reaches about that many times more accounts.
- **{{check_budget_ms}}** is the longest a payout check may take. That's time for a few trips between machines, not thousands.
- **{{hub_links}}** sit on one account, a power company. That list alone can stall a query.

{{all-numbers}}

## Step 1: Keep the whole graph in one database {#one-database}

Omar asks for a payout from Fir. We must find out whether a chain joins Fir to Dana. Start with the simplest design that can.

> Think first: What's the simplest way to store people, accounts and links so that we can follow a chain?

Use one ordinary database, with two tables. The first has a row for each person or account. We'll call either one a **node**. The second has a row for each link, with its two ends.

{{figure: tables}}

To follow a chain, read Dana's links, then the links of whatever they reach, and so on. That is a **traversal**; we'll say "a walk". Each round of it is a hop. An index, a sorted copy for quick lookup, finds all the links of one node.

```sql
-- one hop: every link of Ash, from either end
SELECT to_id AS other, kind FROM links WHERE from_id = 'Ash'
UNION ALL
SELECT from_id, kind FROM links WHERE to_id = 'Ash';
```

This small design gets something right that we'll soon miss. One database keeps four promises without our help.

{{figure: promises@one-database}}

1. A link is one row, so both its ends agree.
2. The database refuses a link to a missing row.
3. A walk can run as one transaction, a group of reads the database treats as one. With the right setting, all of them see the data as it was when the walk began.
4. Once the database has said a link is saved, every later walk finds it. That's what we mean by **confirmed**.

The cost is that everything, the data and every walk, has to fit on one machine.

## Step 2: Spread the graph over many machines {#spread}

One machine can't keep up. It reads about {{server_lists}}, and at peak we get {{check_rate}}. That leaves {{lists_per_check}} for each check, while a chain of just three links can need hundreds.

> Think first: The graph is too much for one machine. How do we choose which machine holds what?

Keep each node together with its own links, in one **adjacency list**. Then one hop from a node is one read on one machine.

To choose the machine, hash the node's id: turn it into a number that looks random, and let the number pick. Each machine then holds an even share of the nodes, called a shard. The graph takes {{graph_bytes}}. At {{shard_bytes}} each, that's {{shards}}.

| Option | Verdict |
|---|---|
| One very large machine | Breaks: its disks can hold the graph, but it can't read enough lists for the checks |
| Keep each link once, under the payer | Breaks: who paid Elm can be on any machine, so one hop asks all of them |
| Keep accounts that deal with each other on one machine | Works at a cost: fewer trips, but the groups change with every payment, so accounts keep moving |
| Hash each node, with its list beside it | Our pick |

A chain may arrive at a link from either end. So "Cedar paid Elm" is written twice, once in Cedar's list and once in Elm's.

{{figure: lists}}

This has two costs. Neighbours are scattered, so nearly every hop goes to another machine. And one link is now two writes, on two machines.

The second cost is worse than it looks. Each of our four promises relied on there being one machine, and all four are now broken.

{{figure: promises@spread}}

We'll win them back one at a time, in steps 5 to 8. First, a walk has to be fast enough. So for two steps, let the graph hold still.

## Step 3: Walk the graph one hop at a time {#by-hop}

An investigator asks for everything within four links of Dana. With {{avg_links}} on each list, that's about {{four_link_lists}} to read. One trip after another takes {{one_by_one_s}}.

> Think first: Reading the lists one after another takes seconds. Which reads don't have to wait for each other?

All the reads of one hop. We must read Ash's list before we know about Birch. But once we know every node in a hop, we can ask for all their lists together.

So put a query server between the people who ask and the shards. It runs the walk, and holds the **frontier**: the nodes reached in the last hop. For each hop it does three things.

1. It groups the frontier by shard, and asks all the shards at the same time.
2. Each shard reads its share of the lists side by side, and sends them back in one reply.
3. The query server drops every node it has already seen. What's left is the next frontier.

{{figure: frontier}}

The third line matters. Suppose an account pays back the one that paid it. Without a record of what was seen, the walk would go round that loop again.

Four links now take four rounds, however many lists each round reads. That's {{four_rounds_ms}}, even at a slow moment.

{{figure: rounds}}

Shards could also pass the walk on to each other. That saves trips, but then nobody holds what was already seen. And no machine knows which others are still working, so it's hard to tell when the walk is over.

The cost: a hop is as slow as its slowest shard. And the query server keeps the whole walk in memory. So a walk stops after {{walk_limit}}, and its answer says that it stopped.

## Step 4: Check a six-link chain from both ends {#both-ends}

A payout check asks about six links, not four. Each hop reaches about {{avg_links}} times more accounts. So six links from Dana means about {{one_end_lists}}, for one payout.

> Think first: Six hops from Dana can reach millions of accounts, and we only want to know about Fir. What else could we do?

Use what a check knows and an investigator doesn't: both ends. Walk three hops from Dana and three from Fir, and see whether the two sides share a node. This is **bidirectional search**.

{{figure: meet}}

From Dana, the walk reaches Ash, Birch, then Cedar. From Fir, it reaches Omar, Elm, then Cedar. Both sides hold Cedar, so there's a chain. Joining the two halves shows all six links.

Nothing slips between the two sides. Cut a chain of six in the middle, and that node is three links from each end. In a shorter chain it's nearer still.

The last hops are what cost, and now neither side gets that far. The two together read about {{two_end_lists}}, in three rounds.

That sum puts {{avg_links}} on every list. A few busy accounts on the way can make it thousands. The walk limit from step 3 still holds: a check that reaches it answers "can't say", and the payout is held.

This only works because each link is in both lists. That's what the second write in step 2 bought us.

It costs nothing extra, but it needs both ends named. An investigator who wants everything around Dana still walks from one end, and so asks for fewer links.

We've also left one thing out of the sum: Harbour Power, with its {{hub_links}}. Steps 11 and 12 are about that list. First, let the graph change again, starting with Cedar's payment.

## Step 5: Add a link to both lists or to neither {#both-or-neither}

Cedar pays Elm. The machine doing it writes the link under Cedar, and dies before it writes under Elm. Now Fir's walk reads Elm's list, finds nothing about Cedar, and the payout leaves.

{{figure: half-link}}

> Think first: One link is two writes on two machines, and a machine can die between them. When may we call the link confirmed?

Only when both halves are certain. Here are three tries.

| Option | Verdict |
|---|---|
| Write one half, and let a queue bring the other | Breaks: the link is confirmed while Elm's list still lacks it |
| Write both halves, and confirm once both are in | Works at a cost: if the writer dies in between, a walk from one end sees the link and a walk from the other doesn't, until someone sends it again |
| Save both halves as pending, then decide once | Our pick |

The third is **two-phase commit**: every machine first saves its part as pending, then one decision counts for all of them. A server we call a link writer runs it.

{{figure: two-phase}}

The decision is arrow 6: one word on one machine, "done", on Cedar's shard. Before it, the link doesn't count. After it, the link counts, on both lists.

Now let the writer die at any point. Whoever meets a pending half asks Cedar's shard how it ended. If nothing is there after a short wait, they write "cancelled".

The shard keeps only the first word it gets for each try. So a slow writer can't come back and say "done".

The payments system never heard "confirmed", so it sends the link again. If the link is already there, nothing changes.

A pending half also locks its own entry, the link between Cedar and Elm. Other links to the same two accounts go in as usual. At peak, {{new_links}} arrive. That's about {{shard_halves}} on each shard, almost never for the same entry, so writers don't queue up.

The cost is two rounds of trips instead of one. And a walk that meets a pending half has to find out how it ended.

## Step 6: Never link to an account that's gone {#no-dangling}

Suppose Elm was opened by mistake, and is being deleted just as Cedar pays it. Both sides are careful. The delete looks at Elm's list first, and the add checks that Elm is there.

{{figure: race}}

> Think first: The add checks that Elm exists, and the delete checks who links to it. Both checks pass. How does Cedar still end up pointing to nothing?

Each one looked before the other acted. The lock from step 5 doesn't help. It's on the link's own entry, which the delete never saw.

So make the two meet on one record: Elm's own.

An add takes a **shared lock** on both nodes' records. Many adds can hold it together, but no delete can. A delete needs the lock alone. Each one looks only after it has its lock.

{{figure: in-turn}}

If the add goes first, the delete then finds Cedar's link, and removes it from both lists along with Elm. If the delete goes first, the add finds no Elm, and is refused.

Checking just before writing isn't enough: Elm can vanish between the check and the write. Letting walks skip such links, and cleaning up at night, isn't enough either. A link would point to nothing until the morning.

The cost: a delete waits for the adds in progress, and has to change every neighbour's list too. An account with very many links is first marked as closing, so it takes no new ones. Then it's emptied in batches, and removed last.

Locks can also get stuck, in three ways.

- Two changes can each wait for a lock the other holds: two deletes, or a delete and an add. The one that started later gives up its locks and tries again.
- A writer can die while adding. Its locks belong to the pending link, so they go when that link is settled, as in step 5.
- A writer can die while deleting. So a delete is a two-phase commit too. It saves each removal as pending, and the deciding word goes on Elm's shard. With no word there, the delete is cancelled, and Elm stays.

Somebody has to notice. Every {{sweep_s}}, each shard looks for pending changes that nobody has finished, and settles them. It also looks for accounts left marked as closing. Those are finished, not cancelled: another writer carries on with the batches.

Every link is now whole, and points to something. But a walk takes several hops, and the graph changes between them.

## Step 7: Read the whole graph as of one moment {#one-moment}

Suppose, for this step only, that Omar was recorded as Elm's owner by mistake. Fir's walk reads Omar's list, and sees Elm. Then the bank removes that link, and Cedar pays Elm. The walk reads Elm's list, and sees Cedar.

{{figure: ghost-chain@mixed}}

So the walk reports a chain from Fir to Cedar. It never existed: Omar's link was gone before Cedar's came. And Omar's payout is blocked for nothing.

> Think first: The walk read two true lists and reported a chain that never existed. What went wrong?

It read each list at a different moment. Walking again doesn't help, since the second walk can mix moments too.

We could lock every list a walk has read until it ends. The answer would be right, but payments would wait for investigators.

Instead, never overwrite. Each link keeps the moment it was added. When it's removed, it stays in the list with the moment it was removed.

{{figure: versions}}

A walk picks one moment when it starts. At every hop, it counts only the links that were there at that moment.

Moments are plain numbers here, and step 8 says where they come from. In {{fig:versions}}, Fir's walk picks moment 115. It counts Omar's link with Elm, removed at 117, and leaves out Cedar's, added at 118. So it finds no false chain.

{{figure: ghost-chain@as-of}}

This is **multi-version concurrency control**, or MVCC. Walks and writers no longer block each other, except when a walk meets a pending half.

The cost is space. A removed link stays for {{version_keep_min}}, then it's cleaned up. Each shard remembers the oldest moment it can still answer for. It refuses a walk older than that, and the walk starts again.

One thing is still vague. "One moment" is easy to say on one machine. Whose clock do many machines use?

## Step 8: Number every change from one place {#one-order}

Say we use each machine's own clock. The machine that confirms Cedar's payment runs a little fast, so it stamps the link slightly in the future. Fir's check starts just after, on a machine with the right time. To the check, the link hasn't happened yet, so it ignores a link that was already confirmed.

> Think first: A link is confirmed, and a check starts a moment later on another machine. How can the check be sure that its moment comes after the link's?

Take both moments from the same place. One small service hands out numbers that only go up. This is a **timestamp oracle**; our map calls it the number service.

- A link takes its number after both halves are pending, and before anyone hears "confirmed". Cedar's link gets 118.
- A walk takes one number when it starts. Fir's check gets 121.

So every link confirmed before a walk began has a smaller number than the walk. Removing a link, or an account, takes a number the same way.

{{figure: clocks}}

A walk counts a link that was added with a smaller number than its own, and not removed with one.

There's one trap left. Elm's half may still be pending when the check reads it, even though the link already has number 118. So a walk never skips a pending half. It asks Cedar's shard, as in step 5, and waits if nothing is decided.

It is sure to meet that half: any link numbered below 121 had both halves saved before 121 was handed out.

| Option | Verdict |
|---|---|
| Each machine's own clock | Breaks: clocks differ by a little, and a little is enough to miss the newest link |
| Clocks whose error is known, and a wait that long before each "confirmed" | Works at a cost: no shared service, so it suits many regions, but every change waits |
| One service that numbers changes and walks | Our pick |

Can one service keep up? At peak we need {{numbers_needed}}, and one server hands out {{number_rate}}. A walk needs one number, not one for each hop.

A busy query server also asks once for all the walks waiting on it. But it never keeps spare numbers. A number taken a second ago is too old for a link confirmed since.

The cost: while the service is down, nothing new can start. So it keeps a standby, ready to take over.

All four promises are back.

{{figure: promises@one-order}}

But each shard is still one machine, and machines die.

## Step 9: Keep every shard alive when a machine dies {#three-copies}

Elm's machine dies. {{shard_share}} of the graph goes with it, including links we had confirmed. Most checks read from every shard, so most of them can't finish.

> Think first: Elm's machine dies, and confirmed links die with it. How many copies must save a link before we call it confirmed?

Keep three copies of each shard, one in each site. One copy, the leader, takes the writes. It puts them in a log, a numbered list of changes, and the other two copies follow the log.

| Option | Verdict |
|---|---|
| Three copies, and confirm once the leader has it | Breaks: the leader can die before it passes the change on |
| Three copies, and wait for all three | Breaks: one dead copy stops every new link on that shard |
| Three copies, and wait for any two | Our pick |

Two of three is a **quorum**: enough copies to go ahead. A change counts once two copies have saved it. So wherever steps 5 to 8 said "saved", read "saved on two copies".

{{figure: copies}}

In {{fig:copies}}, Cedar's half is change 57 in the log of Elm's shard. The leader and one copy have it, so it counts.

Then the leader dies. After {{leader_wait_s}} without a word from it, the two left choose a new leader. Only a copy that has every counted change can win. One of them always does: two copies had the change, and only one copy has died.

A pending half is a change in the log too. So the new leader knows which links are still open, and which accounts they lock.

The cost is three times the machines: {{all_servers}}. And each save waits for a trip to another site.

If two of a shard's three copies are down, its lists can't be read. A check that needs them can't finish, so the payout is held. It's checked again once the shard is back.

## Step 10: Let every copy answer, and miss nothing {#any-copy}

At peak, checks read about {{check_lists}}. The leaders give us {{leader_lists}}. The other two copies of each shard do no reading at all.

{{figure: read-load}}

> Think first: Three copies share the reading, but one can be a moment behind. How can it answer without missing a link?

Before it answers, the copy asks its leader one thing: how far is your log counted? That means saved on two copies. Then it waits until it has that much. This is a **follower read**.

{{figure: catch-up}}

Here the copy has 56 changes, and the leader has counted 57. The 57th is Cedar's half. The copy waits a moment for it, and then answers. It now holds every half that was pending before the walk took its number, so nothing is missed.

One detail makes this safe. The leader first makes sure that it still leads, by hearing from one other copy. If a new leader had been chosen, both others would follow it, and neither would say yes.

Another makes it cheap. One answer covers every walk that was already waiting when the copy asked. The leader sends one small number, and the copy does the reading.

| Option | Verdict |
|---|---|
| Read only from leaders, with more shards | Works at a cost: checks alone need {{leaders_needed}}, and two machines in three still do no reading |
| Read from any copy as it is | Breaks: a copy that's a moment behind misses the newest link |
| Read from any copy, once it has caught up | Our pick |

Even with one site down, the copies left read {{site_down_lists}}. That's enough for the checks and about a quarter more. New links and investigators' walks must fit in that quarter, so checks go first.

The cost is a short extra trip at each hop. If a copy is far behind, the query server asks another one.

And while a shard is choosing a leader, none of its copies can answer. The checks that need it are held for those seconds, then run again.

The design now holds for ordinary accounts. Harbour Power isn't one.

## Step 11: Stop a walk at Harbour Power {#stop-at-hub}

Priya has nothing to do with Dana. She asks for a payout from her account, Willow. Willow pays its power bill to Harbour Power, as half the city does.

Her check reads that list, with {{hub_links}} on it. The next round has to open every account on it: {{hub_fleet_s}} of work for all our copies together. And Dana's account Ash pays Harbour Power too. So if the check ever finished, it would find a chain of three links: Willow, Harbour Power, Ash, Dana.

{{figure: everyone@through}}

> Think first: Dana and Priya both pay the same power company. Should that block Priya's payout?

No. The chain is true, and it tells us nothing. Half the city is joined to Dana this way.

A node with a huge number of links is a **supernode**, or hub. A walk doesn't open a list with more than {{hub_limit}}. The shard answers "this is a hub" in place of the list. And two sides that meet at a hub don't count as a chain, for the same reason.

{{figure: everyone@stopped}}

Skipping it silently would be dangerous. A thief could make an account busy on purpose, and hide a chain behind it. So the answer names every hub where the walk stopped, and our staff mark the ones that are known businesses.

| What the check found | What happens to the payout |
|---|---|
| A chain that uses no hub | Held, and the chain is shown |
| No chain, and every hub it met is a known business | It leaves |
| No chain, but an unknown hub was in the way | "Can't say": held, and a person looks |
| It reached the walk limit | "Can't say": held, and a person looks |
| It ran out of time, or a machine didn't answer | "Can't say": held, and checked again by itself once the machines answer. If it runs out of time again, a person looks |

Why {{hub_limit}}? A walk may open {{walk_limit}} in all. One account right at the hub limit uses half of that, so a check can still pass through one.

The cost: a real chain that runs only through a known business isn't blocked. We agreed to that at the start. And people can look at only so many held payouts. So staff must mark busy businesses before they pass the limit, not after.

## Step 12: Cut Harbour Power's list into parts {#split-hub}

Walks now stop at Harbour Power. But an investigator may ask for the list itself: who pays it? The whole list sits on one shard, and one machine takes {{hub_read_s}} to read it. If it does nothing else meanwhile, every check that asks it is left waiting.

> Think first: One account's list keeps a machine busy for half a minute. How do we read it quickly, without dropping links or holding up checks?

Protect the checks first. The machine reads the list in pages of {{hub_limit}}, and checks go first between two pages. So a check waits {{page_ms}} for a page at most, no longer than behind any other busy list.

But then the list gets only the time that checks leave. Say that's {{hub_share}} of the machine. The read now takes {{hub_polite_s}}.

So once a list passes {{part_links}}, cut it into parts, and spread the parts over the shards. Each part holds one range of account ids. Harbour Power's own record says where each part is.

{{figure: hub-parts}}

- To add a link, the writer looks at the record, and saves the half in the part for Willow's id.
- To read it all, the query server asks every part at once, still page by page. That takes about {{hub_parts_read_s}}. Every part is read as of the walk's one number, so together they are still one list.
- To ask one thing, such as "has Willow paid it?", it reads one part.

The whole list is {{hub_bytes}}, too much for a query server to hold. So it passes each page on as it comes, and the investigator sees the first names at once.

Links keep arriving while a list is being cut. So the shard copies it into parts as of one number, then follows its log for what came since, pending halves included. When the parts have caught up, one change to the record switches everyone over. The old list stays for {{version_keep_min}}, for walks already under way.

Asking one part is useful to investigators. A chain through Harbour Power may matter in one case. So they take the few accounts they suspect, and ask only the parts that could hold them.

More copies of the shard wouldn't help here, since each copy still reads the whole list alone. Keeping only the newest links would miss confirmed ones.

The cost: a new link to Harbour Power now touches three shards, not two. They hold its record, its part, and the other account. So it's a little slower to add.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Cedar's payment.

{{figure: flow-add}}

The second is Omar's payout, a moment later.

{{figure: flow-check}}

Here's what each part keeps.

{{figure: stores}}

Once a minute, each shard notes the newest number. That tells it which removed links are over {{version_keep_min}} old, and which walks are now too old to answer.

## In the interview {#interview}

Spend your time where the interviewer will push: seeing one moment while links change, and the huge account. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the two queries, what must never be missed, what a late check does |
| 10 | Steps 1 to 4: the four promises, shards, and a walk that is fast |
| 15 | Steps 5 to 8: both halves, deletes, one moment, one order |
| 8 | Steps 9 and 10: copies, and reading from any of them |
| 7 | Steps 11 and 12: the huge account |

Say the four promises early. Then each part you add has a reason: it wins one of them back.

Expect a push on one of these. Each is answered under Go deeper.

- A walk meets a half-added link. What does it do?
- Does a check really fit in its half second?
- What if the number service dies?
- How do you check against every suspect, not just one?
- How do you add a machine?

What each level should show:

{{levels}}

## Recap {#recap}

One database kept four promises. We spread the graph, lost all four, and won them back.

1. Too much for one machine: shards, with each link in both ends' lists.
2. Too many trips: one round per hop, and a check from both ends.
3. Half a link: two-phase commit, with one word that decides.
4. A link to nothing: a lock that adds share and deletes hold alone.
5. A chain that never was: old versions, read as of one moment.
6. Clocks that disagree: one service that numbers everything.
7. Dead machines, and too many reads: three copies, each answering once it has caught up.
8. Harbour Power: walks stop there and say so, and its list is cut into parts.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### A walk meets a half-added link {#half-added}

Fir's check has number 121. It reads Elm's list, and finds Cedar's half still pending. The half doesn't say whether the link counts. It says who knows: Cedar's shard.

{{figure: in-doubt}}

The query server asks Cedar's shard, through its leader. There are three answers.

- "Done, 118". That's below 121, so the link counts. A number above 121 would mean it came later, and is left out.
- "Cancelled". The link doesn't count.
- Nothing yet. The walk waits a little. Then it writes "cancelled" itself, and moves on. Asking, waiting and cancelling get {{doubt_wait_ms}} in all.

The last case is a race between the walk and a slow writer. Cedar's shard takes the first word it gets, in one atomic step. If the writer's "done" comes second, it's refused, and the writer starts again with a new number. So nobody ever hears "confirmed" for a link that a walk has cancelled.

Halves that no walk meets are settled the same way, by the search that each shard runs every {{sweep_s}}.

### Where a check's half second goes {#check-time}

Add up the slow end of every part, not the average. A check gets its number in {{number_ms}}.

Then come three hops, each of {{hop_ms}}. That covers the slowest shard, and each copy's trip to its leader. One more round asks whether the meeting account is a hub.

In a bad case, every hop also spends its full {{doubt_wait_ms}} on a pending half. {{fig:check-time}} adds it all up: {{check_slow_ms}}.

{{figure: check-time}}

That fits, without much room. So when a copy is slow to reply, the query server asks a second copy, and takes whichever answers first.

If the time runs out anyway, the check stops and answers "can't say". The customer sees that the payout is pending, and the check runs again. Only if that one runs out of time too does a person look.

### The number service dies {#number-service}

A standby must take over, and never hand out a number twice, or one too low. A low number is the dangerous kind. A check that gets one would skip links that were already confirmed.

So the service reserves numbers in blocks. Before it uses a block, it saves the block's top on two of three disks, one in each site. A standby reads that top, and starts above it. Some numbers are never used, and that does no harm.

The old service may only be cut off, not dead. It holds a **lease**, a right to hand out numbers for {{lease_s}}, which it must keep renewing. The standby waits until that time has passed, and a little more in case their clocks run at different speeds.

For those few seconds no new check or link can start. Even {{lease_s}} hold up {{held_checks}}, and people would need {{held_hours}} to look at them all. So nobody is asked to. The payments system holds each payout, and sends its check again when the service is back.

Sent all at once, those checks would slow the new ones. So new checks go first, and the held ones fill the room that's left.

### Check one payout against every suspect {#every-suspect}

Our check names one suspect. A bank may want to test a payout against all of them, and a walk from each one is far too much.

Turn it round. Keep a mark on every account within three links of any suspect, with the suspect's name and the distance. A check then walks three hops from its own side only, and looks for marks.

The work moves to the writers. A new link may bring marks to every account within two links of its ends. The marks must be there before the link is confirmed, or a check could miss a chain. Removing a link takes marks away again.

Two links added at once could each miss the marks the other is about to make. So a change that moves marks must hold every account it marks alone, as a delete does. Every add already shares the lock on both its accounts. So one of the two waits, then sees the other's marks.

So links near a suspect go in slowly, one after another. It pays off when most links are nowhere near a suspect, which is usual.

### Add machines while walks run {#more-shards}

If the hash picked the machine directly, a new machine would move almost every account. So cut the hash into many small slices, far more than there are machines. A small table says which machine holds which slice, and a new machine takes a few slices from each of the others.

{{figure: slices}}

A slice can move while it's in use. The new machine copies it as of one number, then follows the log for what changed since. When it has caught up, the old machine stops taking changes for that slice, and the table is updated.

A walk with an old table asks the old machine, and is sent on to the new one. The walk keeps its number, and the removed links moved too. So it gets the same answer it would have had before.

### What breaks first, and what we watch {#watch}

The first thing to run out is people. They can look at {{reviews_hour}}. At peak, that means only one check in {{one_in}} may end with a person.

One busy shop that nobody has marked could fill the queue alone. So an account that gets near the hub limit goes on a list for staff, before it reaches the limit.

The next is room for a lost site. With one site down, {{spare_lists}} are left beside the checks. Investigators' walks and new links need {{other_work}} of that. So we add machines before checks have grown by {{growth_room}}.

That room rests on a guess: {{avg_links}} on each list a walk opens. At {{high_links}}, checks would need {{high_check_lists}}, more than we can read with a site down. So we count the lists each check really opens, and size for that.

We also watch for copies that are far behind, and for old pending halves. Both make walks wait. Either one, if it lasts, points to a sick machine.

Last, we check our own promises. Each night, a job reads every link from both lists as of one number, and compares the two halves. They should always match. If they don't, there's a bug, and we want to know before a thief does.
