## The question {#question}

A group of companies trades gold. Each bar in the vault has a digital token, and whoever owns the token owns the bar. They want one shared record of who owns what.

None of them may control it, because some of them may cheat. Design that record.

{{figure: question}}

Here's the problem to keep in mind. Kestrel owns token 7. At one moment it signs token 7 over to Lark, and also to Heron, as {{fig:two-buyers}} shows. Both will pay, but only one can get the token.

{{figure: two-buyers}}

Every step below comes back to these two transfers.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Who may take part? | Known organisations only. Each signs a contract, and everyone has the list of members. |
| How many, and how many may cheat at once? | {{members}}. Plan for up to {{cheats}} of them being offline or cheating at the same time. |
| What is being moved? | Whole tokens, each with one owner. Splitting amounts can come later. |
| When may a buyer treat a token as theirs? | Within {{wait_limit}} on a normal day. From then on it can never be undone. |
| If too many members are down, keep going or stop? | Stop. A pause is better than two records that disagree. |

So the ledger, the shared record, must do four things:

- Let a token's owner, and nobody else, move it.
- Let only one of two transfers of the same token go through.
- Give every honest member the same history, whatever the cheats do.
- Let a new or returning member catch up without trusting whoever it copies from.

We're not building an open network that anyone can join, programs that run on the ledger, or a way to hide transfers. We're also not checking that the gold is really in the vault.

## The numbers that matter {#numbers}

Three sizes change the design.

- There are {{members}}. That sets how many votes a decision needs, and how many copies a leader has to send.
- The first year's peak is {{peak_now}}. One decision will have to cover many transfers.
- They hope for {{peak_later}} one day. One line of decisions won't carry that.

These are assumptions, and an interviewer may give you others. The sums come later, where each one decides something.

{{all-numbers}}

## Step 1: Let one company keep the ledger {#one-table}

Kestrel signs token 7 over to Lark and to Heron at the same moment. Only one of them may get it. Start with the simplest design that manages that.

> Think first: Kestrel sends two transfers of token 7 at the same moment. With one table, how do we let only one through?

Let one company, Wren, run one table. It has a row for each token, with its owner and a version. The version goes up by one each time the token moves.

A transfer names the version it spends. The table changes the row only if that version is still there.

```sql
-- Kestrel's transfer of token 7 to Lark
UPDATE tokens SET owner = 'Lark', version = 5
WHERE id = 7 AND owner = 'Kestrel' AND version = 4;
```

The check and the change are one atomic step: nothing can slip in between them. Both of Kestrel's transfers spend version 4. {{fig:token-row}} shows what happens to the row.

{{figure: token-row}}

The first transfer finds version 4 and makes Lark the owner. The second finds that version gone, and changes no rows. So it's refused.

Signing the same token over to two people is a **double spend**, and we've just caught one. Reading the owner first and writing it after wouldn't have worked. Both transfers could read "Kestrel" before either of them wrote.

The cost is trust. Everyone has to trust Wren, and the ledger is down whenever Wren is.

## Step 2: Let only the owner move a token {#signed}

Lark owns token 7 now. But Wren runs the table, so it can write "Lark gave token 7 to Wren". Nobody could show that Lark never asked for that.

> Think first: Wren runs the table. How can Lark be sure Wren never moves Lark's token by itself?

A password for Wren's service wouldn't help, since Wren is the one checking passwords. The proof has to come from Lark, in a form that Wren can't make.

> Know first: a member has two linked keys. The private key is secret. The public key is on the member list that everyone holds. What one signs, the other can check.

So the owner signs each transfer: this token, this version, this new owner. That mark is a **digital signature**. Only Lark's private key can make it, and anyone with Lark's public key can check it. Changing one word of the transfer breaks it.

{{figure: signed-transfer}}

In {{fig:signed-transfer}}, Wren's made-up transfer fails the check, because Wren doesn't have Lark's private key.

The version is signed too, and that matters. Suppose Lark buys token 7 back next year. Someone could send Lark's old signed transfer again. It names a version that's long spent, so it does nothing.

The cost is that the key is now the token. A company whose key is stolen loses its tokens. So the key sits in a signing service that does nothing but sign.

Wren can't forge a transfer now. It can still ignore one, delete one, or show Lark and Heron different tables.

## Step 3: Give every member its own copy {#copies}

The members asked that no single company control the record. Wren still does: it can lose Lark's transfer and say it never came.

> Think first: Now every member has its own copy and checks every transfer itself. How could Kestrel still cheat?

Every member runs a node: a server with its own full copy of the table. A company gives its transfer to its own node, and that node sends it to all the others. Each node checks the signature and the version, and updates its own copy.

Now nobody can delete the record for everyone. But watch what Kestrel does. It sends "token 7 to Lark" to Lark and Wren. It sends "token 7 to Heron" to Heron.

{{figure: copies-split@after}}

Each node in {{fig:copies-split}} sees a good signature and the right version, so it accepts. Later the other transfer reaches it too. It refuses that one, and it's right to, because version 4 is spent.

Every node followed the rules. Lark and Heron still have different tables, and they'll never agree again. Both have paid Kestrel.

A server that crashes only goes quiet. Kestrel is worse: it tells different members different things. That's a **Byzantine fault**, and it's why the usual ways to copy a database aren't enough here.

Keeping the transfer with the earlier time on it doesn't help. Kestrel writes that time, so it can send an "earlier" one after Lark has paid.

The cost so far is that every member stores and checks everything. What's missing is an order that all of them share.

## Step 4: Put the transfers in one order {#one-order}

Lark and Wren saw "to Lark" first. Heron saw "to Heron" first. Neither is wrong.

> Think first: Each node sees Kestrel's two transfers in a different order. What do they need, so that all of them end up with the same table?

They need one order, chosen in one place. Here are three ways to get it.

| Option | Verdict |
|---|---|
| Order by the time written on each transfer | Breaks: the sender writes the time, so a cheat picks its own place |
| Wait a while, then take the one with the smaller id | Breaks: a cheat can hold back the smaller one until after Lark has paid |
| One leader numbers them | Our pick |

One member is the leader. It puts transfers into numbered **blocks**, and every node applies block 11, then 12, then 13. For now, a block holds one transfer.

Say Wren leads. It gets both of Kestrel's transfers. It puts "to Lark" in block 12, and leaves the other out, because version 4 is now spent.

{{figure: numbered-blocks}}

In {{fig:numbered-blocks}}, both nodes started with the same table and applied the same blocks in the same order. So they end with the same table. That holds for any number of nodes.

The nodes still check each block themselves. A leader can choose the order, but it can't slip in a transfer with a bad signature or a spent version.

The cost is that every transfer now waits for the leader. And this worked because Wren is honest. Wren can go down, so any member may have to lead, and one day the leader is Kestrel.

## Step 5: Stop a leader from telling two stories {#votes}

Kestrel leads. It sends one block 12 to Lark and Wren, and a different block 12 to Heron. {{fig:two-stories}} shows the two.

{{figure: two-stories}}

If each node applies the block it gets, we're back to tables that disagree.

> Think first: Kestrel leads, and shows Lark and Heron different versions of block 12. How can the other members find out before anyone applies one?

So nobody applies a block on the leader's word. Each node checks the block, signs one vote for it, and sends that vote to everyone. An honest node votes for only one block 12. It writes the vote to disk before sending it, so a restart can't make it vote twice.

How many votes are enough? With four members, Kestrel votes for both blocks. Lark and Wren vote for "to Lark", and Heron votes for "to Heron".

{{figure: vote-count@three}}

| Votes needed, out of four | Verdict |
|---|---|
| Two | Breaks: Kestrel's vote gives each block its second |
| Four | Breaks: one member that's offline, or one cheat who stays quiet, stops the ledger |
| Three | Our pick |

With three needed, "to Lark" passes with Kestrel, Lark and Wren. "To Heron" has two votes, and no more can come.

Three isn't luck. In {{fig:shared-member}}, any two groups of three out of four share at least two members. At most one of those two is a cheat. So an honest member is in both groups, and it voted once.

{{figure: shared-member}}

The three signed votes, kept together, are a **quorum certificate**. It's proof that enough members accepted this block, and anyone with the member list can check it.

Four members hide the real rule, because three is also a plain majority. Take our {{members}}, with up to {{cheats}} cheating. A majority is nine. Nine and nine make eighteen, so two such groups may share just two members, both cheats.

So a decision takes {{quorum}} votes. Two groups that size share at least {{shared}} members, one more than the cheats. And if all the cheats stay quiet, the others can still decide.

That's why Raft, which copies a log to a simple majority, isn't enough here. It expects servers to crash, not to lie.

The cost has two sides. With more than {{cheats}} members silent, the ledger stops, which is what we were asked for. A network cut in two does the same: a side with fewer than {{quorum}} members decides nothing. With more than {{cheats}} lying, it can split, and we don't promise to survive that.

Kestrel can't get two blocks accepted now. But it can send none at all.

## Step 6: Replace a leader who stalls {#new-leader}

Kestrel leads and sends nothing. Or it sends blocks, but always leaves out Lark's transfer. Either way, Lark waits for ever.

> Think first: Kestrel is the leader, and quietly leaves out every transfer from Lark. Who notices, and what do they do?

Checking that the leader is alive won't catch this. Kestrel answers every message, and still leaves Lark out. So watch the transfers, not the leader.

{{figure: stalled-leader}}

1. Lark's node sends its transfer once to every other node.
2. Each node puts a clock on it, a timer that starts now. It does so only if the transfer could be accepted right now: signed by the token's owner, and spending the version in the node's table.
3. Halfway through the clock, a node that still holds the transfer passes it on to all. So a transfer sent to only one node becomes known everywhere.
4. After {{wait_limit}}, the node signs "next leader, please", and stops voting in this round.
5. Three of those start the next round. The next member on the list leads it, which here is Heron.

This is a **view change**. It takes three members, so Lark alone can't remove a leader it dislikes. A node that hears two others ask joins them before its own clock runs out. At least one of those two is honest.

Say Kestrel spends version 9 of a token that's only at version 4. No leader can ever accept that. With a clock on it, every honest leader would be replaced in turn, for ever.

Block 12 is still open. In the new round each member may vote on it again. Without that, a vote split two and two would jam the ledger for good.

The cost is time. When a leader fails, transfers wait {{wait_limit}} or more. A slow network can also look like a bad leader. So each failed round doubles the wait, until an honest leader has time to finish.

But a member may now vote twice on block 12, once in each round. That opens a hole.

## Step 7: Keep a decision when the leader changes {#second-vote}

Kestrel uses that hole. It sends its vote for "to Lark" to Lark alone. Lark counts three votes, and pays. Wren and Heron count two, and their clocks run out.

{{figure: lost-decision}}

In round two of {{fig:lost-decision}}, Heron leads and proposes "to Heron". Wren, Heron and Kestrel vote for it. That's three votes for a second block 12, and Lark has already paid.

> Think first: Lark has seen three votes for its block, but nobody else has, and the leader changes. How do we make sure nothing Lark acts on can be undone?

Lark knew the block was accepted. It didn't know that anyone else knew. So the members vote twice.

1. The first votes make a certificate, as before.
2. A node that holds the certificate saves it, and signs a second vote: "I hold the certificate".
3. Three second votes make the block final. Only then does a node apply it, and only then does Lark pay.

When the leader changes, each member stops voting in the old round. It signs a report with the newest certificate it holds.

The new leader must attach three reports to its proposal. It can't wait for all four, since one member may be down.

It must propose the block of the newest certificate among those reports. The others check the reports before they vote. If none holds a certificate, the leader may choose.

{{figure: vote-twice@first}}

Now try Kestrel's trick again, in {{fig:vote-twice}}. Only Lark and Kestrel can hold the certificate, so there are at most two second votes. Nothing is final, and Lark keeps its money.

Now suppose three members had sent second votes: Kestrel, Lark and Wren.

{{figure: vote-twice@second}}

Heron leads next and needs three reports. Any three include at least two of those three members, and at most one of them lies. So an honest report always shows the certificate. Here it's Wren's, and Heron has to propose "to Lark" again.

That's **finality**: a final block can't be undone, whoever leads next. The cost is one more trip between members for every block. Until the second votes are in, a buyer is told "pending".

The agreement is now right, whichever member leads. It's also slow.

## Step 8: Agree on many transfers at once {#fill-blocks}

A block takes three trips between members: the block itself, and two rounds of votes. On a slow day that's about {{block_time}}. With one transfer in each block, we manage about {{one_each}}.

{{figure: one-or-many}}

We need {{peak_now}}.

> Think first: Agreeing on one block takes about {{block_time}}. How do we get from {{one_each}} to {{peak_now}}?

Faster machines won't help, since nearly all of the time is messages travelling. More members won't either. Each one adds votes and copies, not speed.

| Option | Verdict |
|---|---|
| Move the members closer together | Works at a cost: the trips get shorter, but one site can now take every member down |
| Start the next block before the last is final | Works at a cost: more gets through, but a new leader must carry over every open block, in order |
| Put many transfers in one block | Our pick |

The three trips cost the same for one transfer or a thousand. So while one block is being agreed, the leader collects the transfers that arrive. It puts them all in the next block. Paying once for many items is **batching**.

At peak, a block holds about {{block_fill}}. Sending all of them to every member adds a little time, so the block takes about {{full_time}}. Checking adds almost nothing, because each node checks a signature when the transfer arrives, before its block does. {{fig:three-trips}} compares the two.

{{figure: three-trips}}

Each node applies a block's transfers in the order they're written. So two spends of token 7 in one block are caught just as before. A node votes only for a block in which every transfer is valid.

The cost is a wait. A transfer that just misses a block sits through that one, then goes in the next. Even so, it's final in about {{final_time}} at peak. We promised {{wait_limit}}, and the clocks that catch a stalled leader are set to that promise.

Blocks now go by a few times a second. A member that was offline has missed a lot of them.

## Step 9: Catch up from a member you don't trust {#catch-up}

Heron's node went down after block 12. The others are now at block 15. The first member to answer Heron is Kestrel, and Kestrel is at it again.

In the real block 13, Kestrel gives token 9 to Wren. The block 13 it offers Heron gives token 9 to Heron instead.

> Think first: Heron's node missed blocks 13 to 15, and Kestrel offers them. How can Heron use them without trusting Kestrel?

| Option | Verdict |
|---|---|
| Check the signatures on the transfers | Breaks: Kestrel signed both transfers of token 9. A signature shows a transfer was asked for, not that it was accepted |
| Check each block's own certificate | Works at a cost: {{quorum}} signature checks for every block, against the member list as it stood then |
| Link the blocks, and check only the newest certificate | Our pick |

The second row is a real answer. Kestrel's false block has no certificate, so Heron would throw it away. But old certificates get awkward. A company that left last year may be careless with its old key, and Heron would have to know who was a member at each block.

> Know first: a **hash** is a short fingerprint of some data. Change anything in the data and its hash changes. In practice, nobody can make other data with the same hash.

So each block carries the hash of the block before it. That hash is part of the block, so the votes for the block cover it too. Block 15 pins down block 14, and block 14 pins down block 13. This is a **hash chain**.

{{figure: linked-blocks}}

1. Heron asks every member for its newest block, with its certificate of second votes. It takes the highest one that checks out, which is block 15.
2. It copies blocks 13 to 15 from anyone.
3. It checks each one against the hash in the block after it. In {{fig:linked-blocks}}, Kestrel's block 13 doesn't match the hash in block 14.
4. It throws that one away, and asks Wren.

So one certificate, checked against today's members, covers every block before it. Heron's own member list is as old as block 12, so it takes today's from its contract. A node that missed a single block during a vote gets it the same way.

The cost is that the past can't be edited without every member noticing. A mistake is fixed by a new transfer. And Heron can't vote until it has caught up, so until then it counts as one of the missing members.

Heron missed three blocks. A new member has missed all of them.

## Step 10: Join without replaying every block {#join-late}

Osprey joins after three years, in place of a member that left. Replaying every block from the first would take its node about {{replay_days}}, while new ones keep coming.

> Think first: Osprey joins after three years of blocks. What is the least it must copy before it can vote, and how does it check that?

Osprey doesn't need the whole past to take part. It needs to know who owns each token now.

| Option | Verdict |
|---|---|
| Replay every block | Works at a cost: it trusts nothing after the first block, but takes weeks, and longer each year |
| Copy the table from one member | Breaks: Kestrel can hand over a table that says it owns token 7 |
| Copy a table that the members voted on | Our pick |

Every {{snapshot_blocks}}, each node saves a **snapshot**: its whole table, as it stands after that block. It cuts the snapshot into parts and hashes each part. Then it hashes the list of those hashes. A block soon after carries that one hash, so the members vote on it like anything else.

Osprey takes the member list from its contract, and finds the newest block as Heron did. It copies the blocks back to the last snapshot, and checks each link. One of those blocks carries the voted hash.

Then it copies the snapshot's parts from several members at once. It checks the list against the voted hash, and each part against the list. A bad part is thrown away and copied from someone else.

{{figure: skip-ahead}}

Last, it applies only the blocks since the snapshot. {{fig:skip-ahead}} sets the two ways side by side. On an average day the whole join takes about {{join_time}}, and longer at a busy hour.

Osprey only reads until it has caught up. Then the members vote a block that gives it the empty seat. There are still {{members}}, so a decision still takes {{quorum}} votes. Adding a new seat would change that count, and Go deeper works it out.

Every node pays for this by writing its table out again and again. All must do it after the same block. At the same time of day, two nodes can be a block or two apart, and their hashes wouldn't match.

Osprey trusts that the members checked the years before it. An auditor may not. So the old blocks are kept in cheap storage, about {{old_blocks}} for each copy. More members keep a copy than can cheat, so at least one honest member can always hand them over.

## Step 11: Split the tokens, not the voters {#split-ledger}

One line of blocks carries everything. The more transfers arrive, the bigger each block, and the longer the leader needs to send it to every member. Past about {{line_limit}}, a transfer is no longer final in time. The members hope for {{peak_later}}.

{{figure: line-load@gap}}

> Think first: One line of blocks carries about {{line_limit}}, and we want {{peak_later}}. How do we split the work without making cheating easier?

| Option | Verdict |
|---|---|
| Buy every member a faster link | Works at a cost: it moves the limit a few times over, but one machine still checks every transfer |
| Send only each transfer's hash in the block | Works at a cost: blocks shrink, but one machine still checks every transfer |
| Split the tokens, with four members to each part | Breaks: with only four voters, two cheats are enough to pass a token twice |
| Split the tokens, and every member votes on every part | Our pick |

The second row is what a good interviewer asks about. The nodes have the transfers already, so why send them twice? Sending hashes makes blocks far smaller, and the leader's link stops being the limit.

It has a price. A node that lacks a transfer must fetch it before it can vote, and a cheat can cause that on purpose.

It also isn't enough. Every node still checks every transfer, and we assume one machine manages {{replay_rate}} at best. So we split, and keep whole transfers in the blocks for now.

Split the ledger into {{shards}} by token id. A **shard** is one part of the tokens, with its own line of blocks and its own leader. The shards run side by side. Both of Kestrel's transfers spend token 7, so both go to token 7's shard and meet there.

Who votes in each shard? {{fig:who-votes}} shows the tempting answer, and ours.

{{figure: who-votes}}

Put four members in a shard, two of them cheats, with three votes to decide. The cheats and Lark's node pass "to Lark". The same cheats and Heron's node pass "to Heron".

Among all {{members}}, two cheats are nothing. In a shard of four, they're enough.

So every member runs a node in every shard. All of them still vote on every block, and a decision still takes {{quorum}} votes. The tokens are split. The voters aren't.

At the hoped-for peak, each shard carries about {{shard_load}}. That leaves room for a busy shard, and for one catching up after a leader failed.

{{figure: line-load@split}}

The cost is machines: one for each member in each shard, {{machines}} in all. Each has its own link. If one company's nodes share a single link, splitting gains much less.

The first year fits in one shard, so split only as the peak nears the limit. The members vote a block after which some of the tokens carry on in a new line, starting from a snapshot. And swapping two tokens in different shards needs an extra step, which is in Go deeper.

## The final design {#final}

Here's the whole system, as one member sees it.

{{figure: map}}

Two flows run through it. The first is a normal sale. Lark sells token 7 to Wren.

{{figure: flow-transfer}}

The second is Osprey joining after three years.

{{figure: flow-join}}

{{fig:stores}} shows what each node keeps. The votes and certificates must survive a restart.

The waiting transfers may be lost. The company's app sends a transfer again until it sees "final". A repeat does no harm, because the version can be spent only once.

{{figure: stores}}

## In the interview {#interview}

Spend your time on agreement: the two block 12s, the stalled leader, and the decision only Lark saw. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: who may join, how many may cheat, when a transfer is final, stop or split |
| 7 | Steps 1 to 4: one table, signatures, copies, one order |
| 15 | Steps 5 to 7: votes, a stalled leader, the second vote |
| 6 | Step 8: many transfers in a block |
| 7 | Steps 9 and 10: catching up and joining |
| 5 | Step 11: splitting the tokens |

Work the agreement out on four members, by name. Then say what changes with {{members}}.

Expect a push on one of these. Each is answered in a step or under Go deeper.

- Why isn't a majority enough?
- What stops a node from voting twice after a restart?
- The network splits in two. What does each side do?
- A cheat sends transfers that can never be accepted. Do honest leaders get replaced?
- Why not send only hashes in the block?
- How do you add a member without breaking the vote count?
- How do you swap two tokens that live in different shards?
- What changes if anyone may join?

What each level should show:

{{levels}}

## Recap {#recap}

Two transfers of one token broke each simpler design in turn. Here's what each break needed.

1. Two spends at once: a version, checked and changed in one step.
2. A record keeper who invents transfers: the owner's signature.
3. One company in control: a copy at every member.
4. Copies that disagree: one order, in numbered blocks.
5. A leader with two stories: votes, from enough members that any two groups share an honest one.
6. A leader who stalls: a clock on each transfer that could be accepted.
7. A decision only one member saw: a second round of votes.
8. Too slow: many transfers in each block.
9. A member who was away: linked blocks, and one certificate.
10. A new member: a saved table that the members voted on.
11. Too much for one line: split the tokens, and keep every voter.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### How many votes, for any number of members {#vote-sizes}

Say up to f members may cheat. A decision must not wait for them, so it can need at most all the others. And any two groups that decide must share an honest member, so they must share at least f + 1.

Both hold when there are at least 3f + 1 members. With exactly that many, a decision takes 2f + 1 votes. For f = 1 that's four members and three votes. For f = {{cheats}} it's {{members}} and {{quorum}} votes.

{{figure: sixteen}}

In {{fig:sixteen}}, the two groups share as few members as they can. Even if every cheat is among them, one honest member is left.

A seventeenth member doesn't raise the number of cheats we survive. But it does raise the votes needed. Eleven and eleven make twenty-two, so two such groups may share only five members, all cheats. So a decision then takes twelve votes.

A member that's down counts the same as one that lies, because nobody can tell which it is. A crash is still the kinder fault. Too many crashes only stop the ledger, and it goes on when they return. Too many liars can split it.

If it does split, the proof remains: both blocks carry signed votes from the same members. The companies have to settle it by contract.

### A node restarts in the middle of a vote {#restart}

An honest node that forgets its vote is as dangerous as a cheat. Wren votes for "to Lark", restarts, and is shown "to Heron". If it votes again, Kestrel and Wren are in both groups, and both blocks pass.

{{figure: forgotten-vote}}

So a node writes each vote and each certificate to disk before sending it, as {{fig:forgotten-vote}} shows. After a restart it reads back three things: the round it was in, the votes it cast in that round, and the newest certificate it holds. Then it asks the others for any blocks it missed. Only after that does it vote.

If a node loses its disk, it can't know what it signed. It must not vote again with the same key. It comes back the way a new member joins, with a new key.

### The network splits, or your node is down {#stopped}

Say a broken link leaves eight members on each side. Neither side has {{quorum}}, so neither can make a block final, or even change the leader. Transfers stay "pending", and nobody pays on those.

When the link returns, the nodes ask again for the next leader. A new round starts, and the waiting transfers go into a block. Neither side made anything final while it was cut off, so nothing has to be undone.

A side with {{quorum}} or more carries on. The rest catch up afterwards, as Heron did in step 9.

If only a company's own node is down, its app gives the signed transfer to other members' nodes. They can't change it, but one may ignore it. So the app tries one more member than can cheat, and at least one of those is honest. It learns the result from them too, with the proof below.

### Adding or removing a member {#member-change}

The member list decides whose votes count, so all nodes must change it at the same place. The change is a transfer of its own kind, voted in a block. The block names a later block from which the new list holds, such as ten blocks on. Every block has exactly one list that its votes are checked against.

Change one member at a time, and wait until the newcomer votes. Until then it counts as one of the missing members. Bring in {{cheats}} new members at once, and they use up every absence we planned for. There's no room left for a single crash or cheat.

Osprey took an empty seat, so the count stayed the same. A new seat makes the votes needed go up, as the first section here works out. The new count starts at the block the change names.

A stolen key is replaced the same way: a block removes the old key and adds a new one. From that block on, the old key signs nothing.

A newcomer takes the current list from its contract, not from an old member. Keys that left the list years ago may have leaked. Whoever holds enough of them could sign a false history that looks right to someone with the old list.

### Proving who owns a token {#prove-owner}

A small dealer runs no node, only an app. It asks Kestrel's node who owns token 7. How does it know the answer is true?

Hash each token's row. Then hash those hashes in pairs, and go on up until one hash is left. This is a **Merkle tree**. The hash at the top is what the members vote on.

{{figure: table-tree}}

To check token 7, the app needs token 7's row and the three marked hashes in {{fig:table-tree}}. It works its way up and compares the result with the voted hash. For a hundred million tokens, that's fewer than thirty hashes. The app also holds the member list, so it checks the {{quorum}} signatures on the block that carries the voted hash.

A snapshot's parts are branches of the same tree. So the list of part hashes from step 10 comes for free. And when a token moves, only the hashes above it change. So every block can carry the top hash, as the table stood one block earlier.

A good proof can still be old. Kestrel's node could show a real block from last week, when Kestrel owned token 7. So the app asks one more member than can cheat for their newest block. It takes the highest one with a good certificate, and wants the proof for that block.

### Swapping two tokens in different shards {#swap}

Lark's token 7 is to go to Wren, and Wren's token 9 to Lark. The tokens live in different shards. Neither may move alone.

{{figure: two-shard-swap}}

Each shard first sets its token aside: it can't be spent while the swap is open. The block that did so, with its certificate, is proof that anyone can check.

One shard, named in the swap, keeps the record that decides. Here it's token 7's. When it sees proof that token 9 is set aside, it records "done" and moves token 7. The other shard sees proof of that and moves token 9.

If the proof hasn't come by a block the swap names, the deciding shard records "called off". Both tokens go back to their owners. The other shard never decides by itself, however long it waits. So the two can't end up with different answers.

Every member runs a node in both shards, so any honest one can carry the proof across. The cost is time. A swap takes several blocks, and both tokens are stuck until it ends.

### Catching the cheat, and the flood {#evidence}

Kestrel signed two transfers that spend the same version. Side by side, they're proof against Kestrel, and it can't deny its own signature. Two votes for different blocks in one round are proof in the same way.

Any node that sees such a pair sends it to the others, and it goes in a block. What happens next is in the contract: a fine, or a vote to remove the member.

A flood is harder to call cheating. Kestrel can send thousands of good transfers between its own tokens, so that everyone else waits. The clocks then run out on honest leaders. So each member may have only so many transfers waiting at once, and the leader takes from each member in turn.

A block also has a largest size. After an outage, a backlog would otherwise make one block so big that it misses the clock.

### Other ways {#other-ways}

**Proof of work** suits an open network, where anyone can join under many names. Votes are paid for in computing power, not given to known members. It's slow, uses a lot of power, and a block only becomes less likely to be undone. Known members make votes simpler.

Raft is the right choice when all nodes belong to one company. A majority is enough when nobody lies, and one round of copies does it.

Everyone sending votes to everyone is fine with {{members}}. With hundreds, the leader can gather the votes and send out one certificate. That's fewer messages, but more trips for each block.

Blocks can overlap, so the leader's link is busy while votes travel. One line then carries up to about half as much again. A new leader has more open blocks to carry over.

Amounts can split if a transfer spends whole tokens and makes new ones that add up to the same. The rule stays: each token is spent once.

To hide a transfer, put only its hash on the ledger, and give the details to the members who need them. The others can then agree on the order, but can't check the owner or the version. So they can't stop a double spend. Someone both companies trust has to check that, which brings back a referee.
