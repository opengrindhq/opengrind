## The question {#question}

A professional network shows each member a short list of people they may know. Design the service behind that list, for {{members}}.

It should use mutual contacts, shared workplaces and schools, and activity. It must respect blocks and privacy settings. It must follow new connections, and answer fast. A bad suggestion, such as a former partner, can do real harm.

{{figure: question}}

We'll follow one member, Ana, all the way through. She has three contacts: Cara, Dan and Gus. Some of their contacts are people Ana may know. {{fig:ana-graph}} shows the people around her.

{{figure: ana-graph@two-steps}}

Here's one problem to keep in mind. Say Ana's list was worked out at four in the morning, and Cy is on it.

At noon, Ana blocks Cy. At five past, she opens the page. Cy must not be on it, and Ana must not be on Cy's. Step 9 answers it.

{{figure: noon@morning}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many members, and how many look at suggestions? | About {{members}}. A share of {{active_share}} come in a day, and each opens the page about {{views_per_active}}. |
| How many contacts does a member have? | About {{avg_conn}} on average. About {{big_accounts}}, such as recruiters, have tens of thousands. |
| How fast, and how fresh? | Well under a second on our side. A new connection should change the lists around it within minutes. |
| Which signals count? | Mutual contacts first, then shared workplace, school and activity. A new member with no contacts still gets a list. |
| What are the privacy rules? | A blocked person never appears, in either direction. A member can hide from suggestions, a dismissed person stays dismissed, and deleted accounts vanish. |
| Is a missing suggestion as bad as a wrong one? | No. A wrong one, such as a former partner, does real harm. A missing one costs almost nothing. |

So we're building a ranked list for each member, with a reason beside each person.

Two things guide every choice: each page comes back well under a second, and when we can't check something, we show less, never more.

We're not building the invitation flow, messaging, the training of the ranking model, feed ranking or ads.

## The numbers that matter {#numbers}

Five numbers decide this design. Each step works out its own when it needs it.

- {{peak_view_qps}} in the busiest hour. A page that walks the graph reads a list for each contact, so this rate decides that lists are counted ahead.
- {{paths_per_member}} at least, of two steps from an average member: one through each contact to each of theirs. This sizes every walk and every build.
- {{rosa_ratio}}: what one account with tens of thousands of contacts costs as a middle, against an average one. So such accounts are left out as middles.
- {{incr_peak}} at peak from new connections, which the workers that keep lists fresh must take.
- {{block_writes_s}}. Blocks are rare, so every copy of the block store can confirm one before Ana is told.

## Step 1: Find the people two steps from Ana {#walk-live}

The page shows people Ana may know, most mutual contacts first. Start with the simplest design that does that.

> Think first: Ana opens the page. What's the simplest way to find people she may know?

Store the graph as an **adjacency list**: one list of contacts per member, kept under that member's id. Each connection sits in both people's lists. The lists are split across machines by member id, and each slice is called a shard.

When Ana opens the page, read her list. Then read each contact's list, and count how often each person turns up. Drop Ana and the people she already knows, and sort.

{{figure: ana-graph@counts}}

Ana's list is Cara, Dan and Gus. Cara's adds Ben and Eli. Dan's adds Ben, Cy and Eli, and Gus's adds Cy, Eli and Fay.

So Eli turns up three times and comes first. Ben and Cy turn up twice, and Fay once.

Each time a person turns up is one path of two steps: Ana, a contact in the middle, then them. So the number of paths to a person is how many contacts Ana shares with them.

In SQL, the language most databases speak, the walk is a self-join: the connections table joined to itself. A join pairs up rows that match, and `NOT IN` drops anyone on a list.

```sql
-- people two steps from Ana, most mutual contacts first
SELECT b.contact AS person, COUNT(*) AS mutual
FROM connections a
JOIN connections b ON b.member = a.contact
WHERE a.member = 'Ana'
  AND b.contact <> 'Ana'
  AND b.contact NOT IN (SELECT contact FROM connections WHERE member = 'Ana')
GROUP BY b.contact
ORDER BY mutual DESC;
```

{{figure: contacts-table@join}}

In {{fig:contacts-table}}, each of Ana's rows joins to every row of that contact. Each joined pair is one path, and the count per person is the mutual count.

The whole graph is {{graph_bytes}}: {{members}}, each with a list of ids.

One page reads a list for each of Ana's {{avg_conn}} and counts at least {{paths_per_member}}. It's a floor: your contacts tend to have more contacts than you do.

That's fine for one page. But every open does the same counting again.

## Step 2: Answer a page from one stored list {#pool}

At our size, does the walk still work? At peak, {{peak_view_qps}} come in, and each reads a list per contact. That's {{online_list_reads}}, spread over the graph's shards.

Enough machines can take that, so nothing breaks yet. This step is a trade.

> Think first: Thousands of pages a second each read hundreds of lists. Must every page do the counting?

Look at what one page pays. Its reads go to many machines, and it waits for the slowest. And a member opens the page about {{views_per_active}}, counting the same paths each time.

{{figure: one-page@reads}}

So count ahead. A batch job runs each night. For every member who came that day, it writes a **candidate pool**: a short stored list of the best {{candidates_kept}} two steps away. Each person comes with their signals, the facts that hint two people know each other: the mutual count, and any shared workplace or school.

The pools sit in a candidate store, a database where each member's pool is one row under their id. Now a page reads one row, as {{fig:one-page}} shows, and never touches the graph.

{{figure: one-page@one-row}}

{{figure: ana-row}}

Why only the members who came that day? {{fig:day-work}} puts three choices side by side.

{{figure: day-work}}

| Option | Verdict |
|---|---|
| Keep walking on each page | Works at a cost: every open repeats the count, {{paths_walk_day}}, and waits for its slowest read |
| Build a pool for every member each night | Works at a cost: {{paths_all}}, more than walking every page, and mostly for members who won't come |
| Build each night for the members who came that day | Our pick |

Our pick counts at least {{paths_active_day}} a night. One core counts about {{paths_per_core_s}}.

The build may run for a window of {{batch_window_h}}. We keep its cores {{batch_util}} busy, so a slow machine or a retry still fits. That takes {{batch_cores}}.

Asking the graph store for each list in turn would be nearly as heavy as walking every page. So the build reads a copy of the graph written out to files, and joins it in bulk. Moving those files costs cores on top.

Pools take {{pool_bytes}} at most, if every member had one. A pool unused for {{pool_ttl_days}} is deleted.

The cost is freshness. A pool is rebuilt only after a day its member came. A member back after a gap reads a pool built up to {{pool_ttl_days}} ago, and someone away longer has none.

The build has a problem of its own, though. A few members turn one night's work into thousands of members' work.

## Step 3: Keep a recruiter from swamping the build {#big-accounts}

Rosa, a recruiter, has {{rosa_contacts}}. Any two of her contacts are linked through her.

> Think first: Rosa has tens of thousands of contacts. What does she cost tonight's build?

As a middle, Rosa makes a path from each of her contacts to each other one. That grows with her list squared. An average member makes {{paths_per_member}} as a middle, and Rosa makes {{rosa_ratio}} as many.

{{figure: rosa-pairs@rosa}}

An account like Rosa's is a **hub**: so many contacts that counting through it costs thousands of average members.

We were told there are about {{big_accounts}}. Through them, today's members add {{big_paths_day}} to a night of {{paths_active_day}}. The build no longer fits its window.

| Option | Verdict |
|---|---|
| Count every path, whoever the middle is | Breaks: the big accounts add more than the whole night |
| Sample a big account's list | Works at a cost: counts become guesses for exactly the members near big accounts |
| Leave accounts over a limit out as middles | Our pick |

So an account with more than {{middle_cap}} is never used as a middle. Ana still counts paths through Cara, Dan and Gus, but not through Rosa.

{{figure: rosa-pairs@limit}}

{{fig:rosa-pairs}} shows the largest middle we keep. It costs {{max_middle_ratio}} an average one. The window can take that if few accounts sit near the limit. If many do, we lower it.

Sharing Rosa says little anyway: most of her contacts never met. She can still be suggested, and her own pool is still built.

That has a price: mutual contacts through big accounts are lost. Two people who share only Rosa won't be suggested to each other. And Dev, who joined an hour ago, has a problem of his own.

## Step 4: Give a new member a list {#new-member}

Dev joined an hour ago and has no contacts. A walk from Dev finds nobody, on the day a list matters most.

> Think first: Dev joined an hour ago with no contacts. What does his page show?

This is the **cold start**: a member with no history yet, so the usual signals find nothing. Tonight's build can't help, since it walks from contacts.

| Option | Verdict |
|---|---|
| Show nothing until Dev connects | Breaks: an empty page on his first day |
| Show the most connected people on the network | Breaks: Dev knows none of them, and it suggests Rosa to everyone |
| A signals list from workplace, school and imported contacts | Our pick |

Add a second source that needs no walk. The profile store holds what each member's profile says: Dev's workplace, his school and years. It also holds the contacts he chose to import from his address book. From these, we keep the best few people as a short signals list.

{{figure: dev-list}}

The profile service writes the list when a member joins, and again when they change workplace or school: a few lookups each time. The nightly job refreshes it for members who came.

A page with no pool reads the signals list. For everyone else, it's merged into the pool. That brings back some people lost through big accounts, such as colleagues who share only Rosa.

It's weaker than mutual contacts, though. Dev's first contacts come in step 6.

Ana's pool now mixes people with different signals. Who comes first?

## Step 5: Put the list in order {#rank}

Ana's pool holds Eli, with 3 mutual contacts. It also holds Fay, with 1, who joined Ana's team this week. Sorting by count alone puts Fay last every time, whatever happened this week.

> Think first: Ana's pool has people with different signals. How do we order the page?

Rank when the page is read. The suggestion service sends the pool to a ranker, a service that scores each person from the stored signals and fresh facts. It uses a learned model, trained on which past suggestions members accepted.

The ranker returns the best ten, each with its strongest reason, such as "3 mutual contacts".

The fresh facts come from a **feature store**: a store of fresh facts about each member, read when scoring. "Fay joined Ana's team this week" is one.

Activity counts too, such as going to the same event or replying to each other's posts. And someone Ana has passed over on many visits sinks, so she doesn't see the same ten every time.

{{figure: ana-order@scored}}

| Option | Verdict |
|---|---|
| Sort by mutual count | Breaks: it ignores workplace, school and this week's activity |
| Score in the nightly build | Works at a cost: the order can't use today's facts, and a new model waits a night |
| Score the pool when the page is read | Our pick |

A pool is short, so scoring it costs far less than a walk. At peak, that's {{rank_scores_s}}.

One core scores about {{scores_per_core_s}}. Kept half busy, ranking needs {{rank_cores}}.

Serving the pages themselves takes {{serve_servers}}.

If the ranker doesn't answer within {{rank_timeout_ms}}, the page shows the pool by mutual count. Ana sees a plainer order, never an empty page.

Now the freshness. At 10:00, Ana accepts Ben's invitation. Nobody's pool shows it until tonight.

## Step 6: Change only what a new connection touches {#one-edge}

A new connection should change the lists around it within minutes. Ana and Ben connect at 10:00, and tonight's build is hours away.

> Think first: Ana and Ben connect at 10:00. Whose pools must change?

> Know first: a transaction groups several writes so that all of them happen, or none do.

The connection service writes the new connection, called an edge, into both lists. In the same transaction it writes an event, a small message saying Ana and Ben connected. Their lists usually sit on different shards, so the transaction spans both: one extra round trip, cheap at this write rate.

A relay, a small process, copies each event to an event log: a list of messages that only grows, which readers work through at their own pace.

Refresh workers, servers that keep pools current, read the log. For each event, a worker changes only the pools on paths through the new edge. That's an **incremental update**: change only what one new fact touches, instead of rebuilding.

{{figure: ana-ben@gains}}

{{fig:ana-ben}} shows the four kinds of change.

- Each contact of Ana who doesn't know Ben yet gains Ben, through Ana. Gus gains Ben.
- Ben gains each of those contacts, through Ana. Ben gains Gus.
- Each contact of Ben who doesn't know Ana yet gains Ana, and Ana gains each of them. Hal gains Ana, and Ana gains Hal.
- Ana and Ben leave each other's pools, since they're now contacts.

As step 1 showed, Cara and Dan already know Ben, so they gain no one. Four pools change: Ana's, Ben's, Gus's and Hal's.

When the person gained is already in a pool, its count goes up by one. When they aren't, the pool doesn't know their count, since it keeps only the best. So the worker reads that member's list and counts the people both lists share, leaving out big accounts.

Ben isn't in Gus's pool. Gus's list and Ben's share only Ana, so Ben enters Gus's pool with 1. A person enters only if they beat the pool's lowest, or the pool has room.

That count reads live lists, which may hold connections whose events are still queued. When such an event lands, it adds one again. So a count can drift a little until a later build. Counts only set the order, so we accept that.

Workers change every stored pool, so a member back after a week reads a fresh one. A member without a pool is skipped. When they next open the page, it finds no pool and queues one walk for them. Dev's first connection works the same way: a missing pool at either end of the edge is built with one walk, within minutes.

A disconnect lowers counts the same way, and a big account is never a middle here either. If a pool shrinks, the nightly build refills it.

It also writes a dismissal both ways. Ana and Ben still share Cara and Dan, so otherwise the next update would suggest them to each other again.

| Option | Verdict |
|---|---|
| Wait for tonight's build | Breaks: hours, not minutes |
| Rebuild Ana's and Ben's pools on each event | Breaks: Gus and Hal gain someone too and are missed, and each rebuild walks {{paths_per_member}} |
| Apply only what the edge changes | Our pick |

There are {{new_conn_per_day}}. Each touches up to four groups of about {{avg_conn}}, so up to {{incr_peak}} at peak.

One event's changes to one pool go in one write, so the store sees about {{incr_writes}}. The candidate store is split by member across many machines, and the log by pair, so we add machines and workers as it grows.

The workers also read up to {{incr_list_reads}}, a quarter of what live walking read, and off the page's path.

While the workers are behind, pages still load, from older pools. But a log can hand a worker the same event twice, and an event can come late.

## Step 7: Count each connection once {#repeats}

A worker applies Ana and Ben's event to half its pools, then crashes. The log hands the event to another worker, which applies it again. Gus's count for Ben now reads 2, but they share only Ana.

> Think first: The same event reaches a worker twice. What does Gus's count for Ben read?

{{figure: gus-count@checked}}

Remember what has been applied. Each event has an id, and each pool change carries it. That id is an **idempotency key**: an id that lets a change be applied twice with the effect of once.

A pool keeps the ids of recent events it took. Each change is one atomic script on the candidate store: a small program the store runs as one step. It checks the id, changes the count, and records the id.

Nothing gets in between those three. That matters, because other pairs' workers write Gus's pool too, and a read followed by a separate write could lose their change.

There's a second problem. At 10:02, Ana removes Ben. Then the 10:00 connect arrives again, after the disconnect. It would put Ben back in Gus's pool.

{{figure: late-connect}}

The time each event was sent won't settle it. Two servers' clocks can disagree. Instead, the graph store gives each pair a version that goes up with every change. The connect is version 1 and the disconnect version 2.

Each event carries its version. A small row per pair keeps the last version applied, and an event no newer is ignored. So the late connect, version 1, changes nothing. The version outlives a disconnect, so a later reconnect goes on counting up rather than starting over.

The log is split into partitions by the pair: slices that each go to one worker. So every event of Ana and Ben, repeats included, reaches the same worker, one at a time.

The worker writes the pair row after its pool changes. A later retry checks the pair row first and stops there, so it never reaches the pools. That's why the event's ids in the pools can then be cleared.

We pay with a row per recently changed pair, kept as long as events are kept, and a few ids per pool until each event is done. But the nightly build still writes every pool from scratch.

## Step 8: Keep the nightly build from undoing the day {#rebuild}

The build reads the graph at 1:00 and writes Gus's pool at 4:00. Ana and Ben connected at 2:00.

A worker added Ben to Gus's old pool at 2:01. At 4:00, the build's pool replaces it, without Ben.

> Think first: The build read the graph before Ana and Ben connected, and writes Gus's pool after. What does Gus's pool hold?

Keep the build. It fixes drift, counts that slowly go wrong, such as pools a disconnect left short. But change what it reads, and where it writes.

The copy of the graph it reads becomes a **snapshot**: every list as of one moment, the same moment on every shard. For each partition of the log, it notes the position of the last event in that copy. And it carries each pair's version, removed pairs included.

The build writes into a second set of pools, for the members it rebuilds, not over the live ones. When it ends, a second group of refresh workers replays the log from the snapshot's positions into the new set. Their pair rows start from the snapshot's versions, so an event the snapshot already holds is ignored.

Once the replay has caught up, those members' pages switch to their new pools, and the old ones are dropped. Every other pool stays as it was, still kept fresh by the live workers.

{{figure: night-build@after}}

In {{fig:night-build}}, the replay applies Ana and Ben's event to the new set. So Ben is back in Gus's pool before any page reads it.

| Option | Verdict |
|---|---|
| Stop the refresh while the build runs | Works at a cost: lists freeze for hours every night |
| Drop the nightly build | Works at a cost: drift is never fixed |
| Build from a snapshot into a second set, then replay | Our pick |

The cost is room for a second copy of tonight's pools while the switch is made. And events must be kept longer than a build takes, so we keep them {{retention_h}}.

Now the problem from the start. Ana blocks Cy at noon, and both their pools were built at four this morning.

## Step 9: Keep a blocked person off the page {#read-checks}

Cy is in Ana's pool, and Ana is in Cy's. Both were built at four. At noon, Ana blocks Cy. At five past, either page would show the other.

> Think first: Ana's pool was built this morning, and she blocked Cy at noon. What stops Cy showing at five past?

Check when the page is read. That's a **read-time filter**: a check made when a list is read, against the latest state.

| Option | Verdict |
|---|---|
| Filter when the pool is built | Breaks: a block is ignored until the next build |
| Send the block as an event to fix the pools | Breaks: Cy shows until the event lands, and a block must not wait on events that can lag |
| Check every page against the live block store | Our pick |

A block goes straight into a block store as two rows, one under each member. One lookup by Ana's id then finds whom she blocked, who blocked her, and whom she dismissed. The connection service writes blocks and dismissals, and a removal writes a dismissal both ways.

Hidden and deleted members are flags. The privacy setting writes the hidden flag, and closing an account writes the deleted flag. The set of flags is small, so every copy of the block store holds all of it. Checking the pool's people is then one local lookup, not a trip to many shards.

The page also reads Ana's own list of contacts. So Ben is dropped the moment they connect, before any worker runs.

{{figure: page-checks}}

All of this happens before ranking. The build leaves these people out too, but the read decides.

{{figure: noon@at-noon}}

The block store is small: {{block_bytes}}, every block kept under both members. Another {{hidden_members}} hide from suggestions.

If the block store doesn't answer within {{block_timeout_ms}}, the page shows no suggestions, never an unchecked list. Ana sees an empty card until it's back, since a missing suggestion costs almost nothing.

Each page now makes three small reads. But the block store has copies, and a copy can be behind.

## Step 10: Hold a block on every copy {#copies}

The block store keeps copies of its data, called replicas, so many pages can read at once. One copy, the leader, takes the writes and sends them on to the others. If the leader fails, another copy takes over as leader: a failover.

> Think first: Cy's lookup goes to a copy that's behind. What does Cy see one second after Ana blocks him?

How far a copy is behind its leader is its **replica lag**. Ours can be up to {{replica_lag_s}}.

Cy opens the page a second after Ana's block. His lookup goes to a copy that doesn't have it yet. So his page shows Ana. New blocks come at {{block_writes_s}}, so up to about {{blocks_in_lag}} can be missing from such a copy.

{{figure: two-copies@behind}}

| Option | Verdict |
|---|---|
| Read blocks only from the leader | Works at a cost: every lookup lands on leaders, and a failover to a copy that was behind still loses the newest blocks |
| Confirm a block once every copy that serves reads has it | Our pick |

Tell Ana the block is done only once every copy has it. That holds for both rows, which may sit on two shards. Blocks are few, so waiting on every copy costs little.

But what if a copy is slow, or cut off? A copy serves reads only while it holds a lease: a short permit of {{lease_s}} from the leader, renewed again and again. A copy that hasn't confirmed the block gets no new lease. Within {{lease_s}} it stops serving, until it catches up.

{{figure: two-copies@told}}

Dismissals and the hidden and deleted flags are confirmed the same way. Now no read, by either side, can miss a confirmed one.

A failover can't lose one either. Only a copy that still holds a lease may become leader, and every such copy has every confirmed write.

The cost: a block can take up to {{lease_s}} longer to confirm when a copy is slow or cut off. Until Ana is told, Cy might still see her. The promise holds from the moment she is.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. The first is Ana opening the page on a normal afternoon.

{{figure: flow-open}}

1. At three in the afternoon, Ana's app asks the suggestion service for her page.
2. It reads Ana's pool and signals list from the candidate store, and her own contacts from the graph store.
3. It reads her row of blocks and dismissals and the flags of the pool's people. Ben, now a contact, and Cy, blocked, are dropped.
4. The ranker scores the rest with fresh facts from the feature store.
5. The page shows the best ten, Eli first, each with a reason.

The second is a new connection.

{{figure: flow-connect}}

1. The connection service writes the edge into both lists, with a new version, and its event, in one transaction across the two shards.
2. A relay publishes the event to the pair's partition of the log.
3. A refresh worker takes it and reads Ana's and Ben's lists.
4. It changes the pools through the new edge, each change an atomic script that carries the event's id.
5. It records the pair's version. Within minutes, Gus's page can show Ben.

The third is a block.

{{figure: flow-block}}

1. Ana's app asks the connection service to block Cy.
2. It writes two rows to the block store, one under Ana and one under Cy.
3. Each row's leader waits until every copy holding a lease has it. A copy that is slow loses its lease instead.
4. Only then is Ana told the block is done. From then on, every page check, hers or Cy's, drops the other.
5. An event removes any connection between them, and fixes the pools around it.

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: counting, big accounts, freshness and blocks. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the signals, how fresh, the privacy rules, wrong against missing |
| 8 | Steps 1 and 2: the walk, then pools built each night |
| 8 | Steps 3 to 5: big accounts, new members, ranking |
| 12 | Steps 6 to 8: new connections, repeats, the nightly build |
| 12 | Steps 9 and 10: checks at read time, and copies |

Don't open with arithmetic. Give the members and the page rate, then do each sum when it decides something. Here, that's a page's reads, a big account's paths, and the blocks a copy can miss.

Expect a push on one of these, each answered under Go deeper.

- An employer has hundreds of thousands of staff. Do you pair them all?
- The refresh workers stop for hours. What do pages show?
- How do you never lose a connection event?
- What reason do you show, and what must it never reveal?
- Nobody blocked anyone, but the suggestion still hurts. What then?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one walk through the graph, and let each number and promise change it.

1. One walk per page counts paths of two steps: a self-join.
2. Too much repeated work: count ahead each night into a stored pool, for members who came.
3. Big accounts: never a middle above a limit.
4. A new member: a signals list from the profile store.
5. Order: score the pool when the page is read, with fresh facts.
6. Freshness: change only the pools a new connection touches.
7. Repeats and late events: an id per event, atomic scripts, and a version per pair.
8. The nightly build: a snapshot, a second set, and a replay.
9. Blocks: checked on every page, against the live store.
10. Copies: a block is confirmed only once every copy has it.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### A very large employer {#big-employer}

A workplace signal looks cheap until an employer has {{cohort_size}}. Pairing every two of them gives {{cohort_pairs}}, and no page can show that many anyway.

{{figure: big-employer}}

So a shared employer adds weight to someone already in a pool, rather than adding everyone. For the signals list, each member samples colleagues who share a team, an office or the years they started. That's {{sampled_pairs}} for the whole employer. The same holds for a large school.

### The refresh workers stop for hours {#workers-down}

Say the refresh workers stop for {{outage_h}}. Pages still load: they read older pools, still checked against the live block store. Only freshness is lost.

{{figure: catch-up}}

The workers are sized for the busiest hour, so on an average hour they have room to spare. With that room, they catch up in about {{catch_up_h}}. The log keeps events for {{retention_h}}, far longer than the stop.

A stop longer than that loses events from the log, and nobody can tell whose pools they touched. So we rebuild every stored pool from a fresh snapshot, then replay the log from there.

### Never losing a connection event {#never-lose}

The edge and its event are written in one transaction, in the graph store. The event goes into an **outbox**: a table written in the same transaction as a change, from which a relay publishes its events.

The relay publishes each new row of the outbox to the log, and marks a row sent only after the log confirms. A crash in between publishes it again. So every event arrives at least once, sometimes twice, and step 7's ids and versions make that safe.

### Showing why someone is suggested {#reasons}

Each stored person keeps the ids of a few mutual contacts, and the shared workplace or school. The page shows the strongest, such as "Cara and 2 others" or "Also at Ana's company".

A reason must never reveal more than the viewer could see. Naming Cara beside Eli tells Ana that Cara knows Eli. So a mutual contact who keeps their contacts private, who hides, or who has a block with the viewer, is left out of the names. The reason is checked by the same read-time check as the person.

### Several regions {#regions}

With members on several continents, each region keeps its own pools, signals lists and block copies. Graph writes go to one home region, so each pair's version has one order. Events flow from there to every region's refresh workers.

{{figure: regions}}

A block must hold everywhere, so it's confirmed once every copy in every region holds it. That costs a round trip between regions, which blocks can afford.

### What breaks first as the network grows {#breaks-first}

- The nightly window: watch the build's run time. Add cores, or split this week's members across nights.
- The refresh workers on a surge, such as a conference: watch the log's backlog. Add workers; pages read older pools meanwhile.
- Block lookups: watch their read time. Add copies, since blocks are few.
- Drift: watch how much each build changes pools. If it grows, look for events the workers missed.
- Ranking at peak: watch the ranker against its timeout. Score fewer people, or add cores.

### A bad suggestion without a block {#harm}

A block covers only people a member thought to block. A former partner may not be blocked, and still hurts. So some signals are never used, and some never shown.

We never use who viewed whose profile. We never use another member's imported contacts to suggest them to someone. Both could reveal who looks for whom. A reason only names what both people can already see.

Dismiss and hide are one tap away, and a dismissed person never comes back. A member who hides is never suggested to anyone. What we can't detect, such as a past relationship, we can only limit, by keeping signals visible and easy to undo.

### Other ways {#other-ways}

A **random walk** hops from contact to contact at random, and counts where the walks end. It reaches people three steps away, and a big account doesn't blow up its cost. But its counts are noisy, and harder to explain.

Learned graph embeddings place each member as a point, so people who know the same people sit close. They reach beyond two steps, at the cost of training and a nearest-neighbour index.

A graph database runs the two-step query directly. It's the walk from step 1, with the same cost per page.
