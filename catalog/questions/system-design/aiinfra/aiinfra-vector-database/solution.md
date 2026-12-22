## The question {#question}

Product teams want to search hundreds of millions of vectors by meaning. Build the database that stores them and quickly returns the nearest to a query. Changes must show within about a second, filters must work, and almost nothing near may be missed. A dead machine must lose no write.

{{figure: question}}

We'll follow one search. Tidelark is an app for editing videos, and its Sounds team keeps every sound clip people upload. Petra is editing a film. She types "rain on a tin roof".

A model outside our system has turned every clip into a **vector**: a long list of numbers that places the clip on a kind of map. Clips that sound alike land near each other. Petra's words become a vector on the same map, and we must find the clips nearest to it.

At 9:00 Kofi uploads Shed rain, which suits Petra better than anything there. At 14:00 the owner of Frying pan, a clip that sounds a lot like rain, withdraws it. At 15:00 Petra needs only clips that are free for adverts.

That night a machine dies. The next day, another team starts to work the same machines hard.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many vectors, and how long is each? | The Sounds team's, the largest, has {{vectors}} of {{dims}} each. It will double within a year. |
| How many searches, and how quick must they be? | {{peak_qps}} at the peak, each for the ten nearest. Answer within {{p99_ms}}, 99 times in 100, filtered or not. |
| Must the ten be exactly the ten nearest? | No. On average, find at least {{recall_target}} of the true ten. And show us that you still do, a month from now. |
| How often do vectors change, and how soon must a change show? | About {{writes_day}}. Most replace a clip, some add or withdraw one. A search a second later should know. |
| What do people filter on? | A few labels each team names ahead, such as language. Most searches have no filter. Some filters match half the clips, some a handful. |
| What may we lose when a machine dies? | No write we said yes to. Searches may slow for some minutes, but must still answer from every clip. |
| Who shares the machines? | Many teams. One team's work must not slow another's, and no team may see another's vectors unless it was let in. |

So we build a store with three calls: put a vector, delete one by its id, and return the ten nearest to a query, with or without a filter. "Nearest" means the smallest distance between two vectors. And the store must grow to twice the size while it serves.

We leave out making the vectors, whether a near clip is a useful one, searching by exact words, and what a team does with its results.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{raw_bytes}} of vectors.** It's what one search would read if it compared with everything, and far more than one machine's memory.

**{{peak_qps}} at the peak.** This decides how little work one search may do.

**{{p99_ms}} for an answer.** Everything a search waits for has to fit.

**{{recall_target}} of the true ten.** This decides how far a search must look before it stops.

{{all-numbers}}

## Step 1: Walk from clip to nearby clip {#graph}

The simplest design compares Petra's vector with every clip's, and keeps the ten nearest. It's always right. But it takes one core {{exact_core_s}} to read {{raw_bytes}}, and she should wait {{p99_ms}}.

> Think first: Comparing with every clip takes one core minutes. How could a search skip nearly all of them?

Sorting doesn't help. An ordinary index sorts on one number, and a vector has {{dims}}.

Instead, link each clip to a few dozen of its nearest, ahead of time. Here are sixteen clips on a flat map, with far fewer links so we can see them.

{{figure: walk@links}}

A search walks along the links. It always starts at the same clip, here Typing, and compares Petra's vector with each clip linked to it. It steps to the nearest one and looks at that clip's links, and so on.

One wrong turn shouldn't trap it, so it keeps a short list of the nearest clips seen so far. It steps to each clip on the list in turn, nearest first. It stops when every clip on the list has been stepped to.

{{figure: walk}}

Petra's walk keeps the best three. From Typing, a far link leads to Shower. One of Shower's links is Attic rain, nearer still. From there it finds Tent rain, whose links lead to nothing new.

The list is Attic rain, Tent rain and Shower. Each has been stepped to, so the walk stops.

This graph of links is **HNSW**, the usual index for near vectors. Its far links sit in small upper layers that hold only a few of the clips. A walk starts at the top, crosses the map in a few long steps, then drops down. At the list length we pick in step 2, a walk compares with about {{walk_looks}} instead of {{vectors}}.

| Option | Verdict |
|---|---|
| Compare with everything, spread over many cores | Works at a cost: always right, but the peak would keep {{exact_cores}} busy |
| Group the clips around centres, and look only in the nearest groups | Works at a cost: smaller and quicker to build, but to miss as little it usually compares with many more clips. |
| Walk a graph of near neighbours | Our pick |

The links take memory, and time to make. And the walk stops when its own list has nothing left to try, not when it has the right answer. Petra gets three clips that sound like rain or water. Are they the three nearest?

## Step 2: Count what the walk misses {#recall}

They aren't. Bus stop rain is nearer than two of the three, and Petra never sees it. Nothing failed, and no error was logged.

> Think first: Petra's three clips look fine. How would we know the walk missed a nearer one, and what would we change?

{{figure: two-lists@three}}

The walk saw Frying pan beside Shower, but nearer clips pushed it off the list of three before the walk stepped to it. Only Frying pan links to Bus stop rain. So that clip was never compared.

To know this, we need the truth. For a sample of real searches, we also compare with every clip, slowly, on a machine of its own called the checker. The share of the true ten that the walk found is its **recall at ten**. In our small example it's two of the true three.

The list's length decides it. With a list of five, Frying pan stays on it, the walk steps there, and Bus stop rain comes in second.

{{figure: two-lists}}

A longer list steps to more clips and misses fewer, and takes longer in proportion. So we measure several lengths on our own vectors, and take the shortest that keeps the promise with some to spare. For ours that is a list of {{list_len}}, which finds {{run_recall}}. We measure again every day, because the vectors change, and nobody complains about a clip they never saw.

On 19 days in 20, a check of {{check_queries}} comes within {{check_err}} of the truth. So an alarm rings when the figure falls halfway from {{run_recall}} to the promised {{recall_target}}. Chance rarely moves it that far, and the promise is still kept.

The vectors don't fit in the checker's memory. So they stream past from its disk once, and each is compared with the whole sample. That keeps one machine busy for {{check_hours}} a day.

Recall is an average, so some searches still miss several of their ten. And a walk jumps about in memory, so its vectors must all be there. They are {{raw_bytes}}.

## Step 3: Keep a small copy of each vector in memory {#bytes}

The vectors alone take {{raw_bytes}}. On one machine, we fill {{node_fill}} of memory, and leave the rest free for changes that come later. The links, ids and labels need room as well.

> Think first: The walk needs its vectors in memory, and they don't fit. What can we shrink, and how do we get the order right again?

Shrink each number, from four bytes to one. Take the first of the {{dims}}. See what range it has over all the clips, and cut that range into 256 steps. Then store only which step a clip falls on, which fits in one byte. Do the same for the rest.

This is **scalar quantization**: storing each number of a vector in one byte, as a step on its range.

{{figure: row-size}}

Distances now come out slightly wrong. But near clips stay near, so the walk still reaches the right place. Only the order of close rivals may be off, so we fix it at the end.

The full vectors sit on the machine's own flash drive, which keeps far more than memory and is slower to read. The walk hands over its best {{recheck}}, and we read just those at full precision. Then we sort them by true distance and keep ten.

A clip now takes {{vec_memory}}: {{dims}} at a byte each, {{link_bytes}} of links, and {{row_bytes}} for its id and labels.

The whole collection takes {{copy_memory}}. Small vectors are quicker to read too, so one walk takes one core about {{walk_ms}}.

| Option | Verdict |
|---|---|
| Full vectors in memory | Works at a cost: nothing to recheck, but {{copy_memory_full}}, three and a half times the memory |
| Full vectors on flash, read as the walk needs them | Works at a cost: each step waits for a read, so a walk is many times slower. Fair for a collection few people search |
| Codes far shorter than the vector, a byte for every eight numbers | Works at a cost: much smaller, but so rough that hundreds must be read back from flash for every search |
| A byte a number, and a recheck of the best few | Our pick |

The cost is {{recheck}} reads from flash for every search, on each machine it asks. The drive makes them side by side, in a millisecond or so. A little recall goes too, and the {{run_recall}} we measured includes it.

Still, {{copy_memory}} doesn't fit one machine.

## Step 4: Cut the collection by id, and ask every piece {#shards}

The collection takes {{copy_memory}}, and we fill a machine to {{node_fill}}. It has to span several machines.

> Think first: The collection fills more than three machines. Which clips go where, and whom does Petra's search ask?

Cut it into {{shards}}, one to a machine. A **shard** is one piece of the data. A hash of the clip's id, a sum that spreads ids evenly, picks its shard. So each holds an even, random {{shard_vectors}}, with a graph of its own.

{{figure: four-shards@ask}}

Petra's nearest clips can be on any of them. So a **router**, a server in front, sends her vector to every shard at once. Each walks its own graph and returns its own ten, and the router keeps the ten nearest of them all. Sending to every shard and merging what comes back is called **scatter-gather**.

{{figure: four-shards}}

Why does each return ten, and not its share of two or three? Say five of Petra's true ten sit on one shard, three on another, and one on each of the rest. Had each returned three, two right clips would be lost. Each returns ten, and the merge drops the extra ones.

| Option | Verdict |
|---|---|
| Cut by region of the map, so clips that sound alike share a machine, and ask one or two | Works at a cost: less work for each search, but a popular sound makes one machine hot, clips near a border are missed, and a changed clip may have to move |
| One graph with links that cross machines | Breaks: a walk is over a hundred steps, one after another. At half a millisecond a trip between machines, the trips alone take longer than {{p99_ms}} |
| Cut by a hash of the id | Our pick |

The cost: every search keeps every shard busy, and waits for the slowest. Say each shard is on time 99 times in 100, on its own. Then all of them are on time only {{all_fast_pct}} of the time. Go deeper comes back to this.

Now every clip has one home. At 9:00, Kofi uploads Shed rain to one of them.

## Step 5: Say yes once the write is in a log {#log}

Kofi's clip reaches its shard's machine, which holds it in memory and says yes. A second later the machine dies. Kofi was told his clip was saved, and it's gone.

> Think first: When may we tell Kofi his clip is saved?

{{figure: when-yes@memory}}

Write it down somewhere else first. Each shard gets a **write-ahead log**: a list of its writes in order, safe on disk before we say yes to any of them. The log is kept on three machines in three separate zones, parts of the building that don't fail together.

{{figure: when-yes}}

Here's a write, step by step.

1. The router works out the clip's shard and sends the write to that shard's log. One of the three log machines leads, and gives each write its place in the order.
2. Two of the three have it on disk. The third may be slow, or down.
3. The router says yes. The answer carries the write's position in the log.
4. The search machine reads the log in order, on its own time, and notes how far it has got.

If a search machine dies, the one that takes over reads the rest. If one log machine dies, every write is still on another. If it was the leader, one that has every write we said yes to takes over.

| Option | Verdict |
|---|---|
| Say yes from memory, and save the whole index now and then | Breaks: everything since the last save is lost with the machine |
| Say yes once several search machines have it in memory | Works at a cost: one may die, but a write waits on machines busy with searches, and a restart of all loses it |
| Say yes once two of three log machines have it on disk | Our pick |

A yes now takes a few milliseconds longer. And a safe write isn't yet in any graph. Petra searches a second later, and no graph has Shed rain.

## Step 6: Put new clips in a small graph beside the big ones {#growing}

Petra's search at a second past nine should find Shed rain. But building her shard's graph again takes a whole machine {{build_min}}.

> Think first: Kofi's clip is safe in the log. How does a search one second later find it?

Leave the big graph alone, and start a small one beside it. As a search machine reads the log, it adds each new clip to a small graph in memory. That takes about a millisecond a clip.

Petra's search walks both graphs. The big one returns Attic rain, Bus stop rain and Tent rain. The small one returns Shed rain, nearest of all. Merged, her three are Shed rain, Attic rain and Bus stop rain.

{{figure: small-beside@add}}

After about a million clips, a mark goes in the log, and a new small graph starts from there.

Each machine's own small graph comes out a little different, and is lost with the machine. So a separate machine, the builder, reads the stretch of log before the mark, and builds that graph once more as a file in shared storage. Every machine holding the shard loads the file in place of its own small graph.

{{figure: small-beside}}

The file is sealed: it never changes again.

Each graph with its own rows is a **segment**. The big graphs are segments too, of up to {{segment_vectors}}. At that size, a new one can be loaded beside the old one, in the memory we left free.

So a shard holds {{segs}} at most: four large, and up to eight small. Step 7 shows why eight is enough.

| Option | Verdict |
|---|---|
| Add each clip to the big graph as it arrives | Works at a cost: one graph to walk, but writes and searches fight over the same links, and no saved file stays true |
| Save up the writes, and build again every hour | Breaks: Petra would wait an hour for Shed rain |
| A small graph that takes writes, beside large ones that never change | Our pick |

The cost is more walks: {{segs}} in place of one, which is {{shard_ms}} of one core's time in each shard. They can run side by side. Each keeps a list as long as before, so recall doesn't drop.

New clips now show within a second. At 14:00 the owner of Frying pan withdraws it, and Frying pan is in a graph that never changes.

## Step 7: Mark a withdrawn clip, and clean up elsewhere {#deletes}

Suppose we take Frying pan out of the big graph, links and all. Then nothing leads to Bus stop rain any more. Petra stops getting a clip that nobody withdrew.

> Think first: Frying pan is withdrawn. What do we do to the graph that holds it?

{{figure: take-out@unlinked}}

Mark it, and leave it standing. Each segment has a list of dead rows beside it, one bit a row. The withdrawal goes through the log like any write, and a search machine sets the bit when it reads it.

Such a mark is a **tombstone**. A walk still steps through a dead clip, and never returns it. So Petra's walk goes through Frying pan as before, and finds Bus stop rain.

{{figure: take-out}}

Real clips have dozens of links, so it takes many removals to cut one off.

Replacing a clip works the same way: a new row in the small graph, and a mark on the old one.

But dead rows take places on the list, so they can't pile up. When {{dead_pct}} of a segment is dead, the builder merges it. It reads the segment's file, leaves out the dead rows, fills up with small segments, and builds a clean graph. The search machines load the new file, mark what died meanwhile, and switch.

| Option | Verdict |
|---|---|
| Take the clip out, and link its neighbours to each other | Works at a cost: done with care it holds recall, but it changes links under running searches |
| Mark now, and merge on the search machines | Works at a cost: a segment of {{segment_vectors}} takes half a machine's cores for {{rebuild_min}}, and every copy does it again |
| Mark now, and merge once on the builder | Our pick |

If every write leaves a dead row, each large segment is due every {{trigger_days}}. Over all of them that's {{merges_day}}, or one for each shard. With the day's small ones, the builder works about {{builder_hours}} in a day.

The merges take turns. A shard seals about five small segments a day, and its one merge takes those five in. So eight is enough.

The cost is memory, and slower searches, until a merge comes. A withdrawn clip's data also stays in the old file, and in the log.

Once no copy and no check reads that file, it's deleted everywhere. The log is cut up to the point that the saved files and marks cover. Only then is the clip really gone. So a quiet segment is merged anyway once its oldest mark is a month old.

Clips come and go now, and the walk stays whole. At 15:00, Petra asks only for clips that are free for adverts.

## Step 8: Let the filter's share pick the search {#filter}

Clips free for adverts are {{free_pct}} of all clips. A walk's list holds {{list_len}}, and a search has one list for each segment of each shard. Filter all of those afterwards, and about {{after_matches}} are left. Petra asked for ten.

> Think first: Petra wants only clips free for adverts, and very few are. How do we find her ten nearest?

{{figure: free-clips@after}}

And nearer matches may be missing, because clips that don't match filled the lists first. A longer list slows every such search in proportion, and a rarer filter needs a longer one still.

Two other ways do work. One is to compare with every match. Each segment keeps, for every label, which of its rows have it. So skip the graph, and compare Petra's vector with just those rows. It's exact, and cheap when few match.

The other is to walk until the list is full of matches. Step through clips that fail the filter, but let only matches onto the list. The fewer match, the further it goes: a usual walk's time, divided by the share that matches. For Petra's filter, one walk would take {{free_walk_ms}}.

{{figure: free-clips}}

So count first, then choose. The label lists tell a segment how many rows a filter matches before it searches. That share is the filter's **selectivity**.

The more clips match, the more core time comparing takes, and the less a walk takes. So we walk as soon as a walk is quick enough. Unlike a comparison, a walk can't be split over many cores: each step waits for the one before.

We let one walk take {{walk_cap_ms}}, half of the promise. A plain walk takes {{walk_ms}}, and divided by a share of {{cut_pct}} it reaches that limit. That's the cut: a large segment compares below it, and walks above it.

A small segment has a higher cut, because comparing with its few rows is cheaper than the walk.

That sum assumes matches are spread evenly. Say three clips in a hundred are speech, and none is near rain. Then the walk would go on and on. So it counts the clips it compares, and stops at {{walk_cap_ms}} worth. The segment then compares with the matches after all.

Near the cut, that adds about {{fallback_ms}} on the idle cores. For a common label it adds far more, and the answer is late. If that happens often, the label gets graphs of its own, as Go deeper shows.

| Option | Verdict |
|---|---|
| Walk, then drop what fails the filter | Breaks: about {{after_matches}} left, fewer than she asked for |
| Always walk until the list is full | Works at a cost: right when many match, far over the promise for a rare label |
| Always compare with every match | Works at a cost: exact, but when half the clips match it's half of comparing with everything |
| Count the matches, and pick one of the last two | Our pick |

On the small map, three of the sixteen clips are free: Bus stop rain, Waterfall and Applause. Filtering afterwards gives Petra one. Comparing gives her all three. (So large a share would really be walked.)

The cost: Petra's filtered search takes {{free_scan_ms}} of core time in each shard, against {{shard_ms}} for a plain one. A filter just under the cut takes many times more. There, a walk would use less core time, but run past the limit. Also, labels must be named ahead, so each segment can keep its lists.

Petra has her ten. That night, one of the machines behind them dies.

## Step 9: Make any machine again from files and the log {#rebuild}

The machine holding Attic rain is gone. A quarter of all clips are missing from every search, until someone builds it again.

> Think first: The machine with Attic rain dies at night. What do searches see, and where does its shard come back from?

First, run {{copies}} of each shard in separate zones. Each is a **replica**, able to answer on its own, and the router asks one of them for each search.

{{figure: lost-machine@dies}}

When a machine dies, the router doesn't know at once. If a copy hasn't answered in about twenty milliseconds, the router asks another, so a plain search is still in time. A few filtered ones may be late. After a few such misses in a row, the router stops asking the dead one.

Then make the lost one again. Nothing on a search machine is there alone. Its sealed segments are files in shared storage, with the full vectors. Its dead marks are saved beside them now and then. Whatever came later is in the log, the small graph included.

{{figure: lost-machine}}

A coordinator, a small service that knows which machine holds which shard, picks a spare. The spare downloads the files in about {{restore_min}}, then reads the log from where they end. It takes searches only once it has caught up.

| Option | Verdict |
|---|---|
| One copy of each shard, made again when it dies | Breaks: a quarter of the clips are missing for {{restore_min}} or more, and the peak would need {{one_copy_pct}} of every core |
| Copy a dead machine's shard from a live copy | Works at a cost: the live copy is already doing the dead one's searches |
| Copies, and a new one from files and the log | Our pick |

Can the copies left carry the load? Say {{filtered_pct}} of the peak's searches use a filter as rare as Petra's. Then a search machine uses {{core_pct}} of its cores. With one copy lost, its two partners go to {{down_pct}}.

Three copies are three times the memory, so we run {{nodes}} to search. Add six more: three for the log, and one each for the builder, the checker and a spare. Then a million vectors cost about {{cost_million}} a month, without the routers and file storage. Memory sets that bill, since most cores are free.

Growth is the same act: make two half shards in place of one whole one. Go deeper shows how.

Machines may die now. But one caller can still slow everyone, with only a few searches.

## Step 10: Share the cores by time, not by searches {#fair}

It's the busiest hour of the next day. The Rights team starts to look for copies of protected songs, with a filter that matches {{rights_pct}} of the clips. It adds {{rights_qps_pct}} to the searches, and asks for {{rights_core_pct}} of every core. Petra waits behind it.

> Think first: Rights adds a few searches, and everyone else slows down. What do we limit?

{{figure: core-line@one}}

Its filter falls just under the cut, so every search compares with all its matches. That takes the core time of {{rights_ratio}}. Walking wouldn't save it: this close to the cut, the walks would still take {{rights_walk_ms}} of core time in each shard.

With everyone else's searches, the cores are now {{both_pct}} busy, so long lines form. If a copy dies, they'd need {{both_down_pct}}, more than there is. And that's if memory can feed every core at once. On many machines it can't, and runs out first.

A caller whose work slows everyone else on the same machines is a **noisy neighbour**.

So count what a search uses, which is core time. We set each caller's share: here two thirds of the cores for Petra's app, and a tenth for Rights, whose sweep can wait. A shard knows what a filtered search will take only once it has counted the matches. So the control sits in each search machine, in three parts.

1. It cuts long comparisons into slices of about a millisecond. A long walk pauses as often, and keeps its list. So nobody holds a core for long.
2. It keeps a line for each caller, and gives the next free core to the caller furthest below its share.
3. Idle cores go to whoever wants them.

{{figure: core-line}}

Petra's app is below its share, so her walk goes next, once a slice ends. Rights gets what's idle: today nearly all it wants, and after a lost copy, about half.

Work mustn't pile up either. Each answer reports the core time it used, and the router adds that up for each caller. When a caller is far over its share and no core is idle, the router says "busy, try again" before it asks any shard. So the Rights sweep slows down.

| Option | Verdict |
|---|---|
| The same limit on searches a second for every caller | Breaks: a limit that allows plain searches allows far too much of these |
| Copies of the shards for Rights alone | Works at a cost: nobody can slow anyone, but each copy is {{shards}} more full machines, idle whenever Rights has no work |
| Shares of core time, with idle cores lent | Our pick |

The cost is a slower sweep, and a little time from every search.

Rights and Petra share these clips on purpose. The next team's data is for nobody else.

## Step 11: Give each team its own graphs, and prove it {#isolation}

The Support team wants to store recordings of customers' calls here. No other team may ever get one back, and we must be able to show it.

> Think first: How do we make sure Petra can never get one of Support's calls, and how do we show it?

{{figure: own-graphs@one}}

A vector isn't harmless. A result says that a call is near your words, and text can partly be worked back out of a vector. So we want **tenant isolation**: each team's data kept where no other team's request can reach it.

Three things hold the line.

- Where things are. Each collection has segments, files, a log and label lists of its own. A walk has no link that leads to another team's row.
- Who is asking. The router looks up which collections a caller's key may ask. The collection's name in the request is never trusted alone.
- What leaves. Every row carries its collection's id. The router compares it with the one asked for, and drops a row that doesn't match. Such a row should never have come this far, so it wakes someone.

{{figure: own-graphs}}

To show that it holds, plant a test vector in every collection, one the router leaves out of the team's own results. All day, a tester searches for each one with a test key that may ask only another collection. If all the walls leaked, it would come back first, at distance zero, and someone is woken.

The tester asks every way a real caller can: plain and filtered, by its own collection's name and by another's, and of every copy. Its silence shows that the walls together hold on those paths. If only an inner wall falls, the router's dropped rows show it.

| Option | Verdict |
|---|---|
| One graph for all teams, with the team as a filter | Works at a cost: one bug in a filter shows calls to a stranger, and no team can be moved, deleted or limited alone |
| Machines for each team | Works at a cost: simplest to show, but most would stand nearly empty. Right for a team that must have it |
| Shared machines, with graphs, files and logs of each team's own | Our pick |

The cost is many small graphs. A collection of a few thousand vectors needs none, since comparing with everything takes under a millisecond.

## The final design {#final}

Here's the whole system.

{{figure: map}}

First, Petra's search, end to end.

{{figure: flow-search}}

Does it fit in {{p99_ms}}? A shard's segments are searched side by side, and the longest walk we allow takes {{walk_cap_ms}}. If it stops there and compares instead, a filter near the cut adds about {{fallback_ms}}.

The rest covers a short wait for a core, the reads from flash, two trips across the network, and the slowest shard. A plain search needs far less: even on one core, its walks take {{shard_ms}}.

And a clip replaced, end to end.

{{figure: flow-upload}}

## In the interview {#interview}

Draw the small map early, and walk it. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: vectors, searches, recall, changes, filters, who shares it |
| 12 | Steps 1 to 4: the walk, what it misses, memory for each vector, shards |
| 11 | Steps 5 to 7: the log, the small graph, dead rows and merges |
| 7 | Step 8: filters, and the cut between comparing and walking |
| 10 | Steps 9 to 11: a lost machine, a heavy caller, isolation |

Work out one vector's memory on the board, links and labels included.

Expect pushes on the slowest shard, a fair recall check, a delete during a merge, and ten times the vectors. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

1. Comparing with everything is too slow: walk a graph of links between near clips.
2. A walk misses clips in silence: compare a sample with the truth, and set the list's length by it.
3. The vectors don't fit: a byte a number in memory, and the best few rechecked from flash.
4. Still too big for one machine: cut by a hash of the id, ask every shard, merge their tens.
5. A yes that can be lost: two of three log machines have it on disk first.
6. A graph too slow to build again: a small one for new clips, sealed as a file.
7. A withdrawn clip that others depend on: mark it, and merge it out later.
8. A filter that rules out nearly everything: count the matches, then compare, or walk up to a limit.
9. A machine that dies: copies answer, and files and the log make a new one.
10. A caller with heavy searches: shares of core time, in slices.
11. Data that must not cross: a graph for each team, checks at the door, and a planted vector.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### Waiting for the slowest shard {#slowest}

We promised an answer in time 99 times in 100. If each shard is only that good, all are on time {{all_fast_pct}} of the time.

{{figure: late-copy}}

Step 9 asked another copy when a machine died. Do the same when one is slow. After about twenty milliseconds, 95 in 100 shards have usually answered. If one hasn't, the router asks another copy, and takes whichever answers first. This is a **hedged request**. It adds about a twentieth more requests to each shard.

If the second copy is late no more often than the first, and for reasons of its own, only {{hedged_late}} of searches are still late. That's hopeful, since the second try starts later. More shards make it worse.

It helps only when one copy is slow by itself. A heavy filter is slow on every copy. So the router doesn't ask again for a search the shard has called heavy, or it would double the load just when cores are short.

### A recall check you can trust {#check}

The check compares a walk's ten with the true ten. That's fair only if both saw the same rows. A clip uploaded in between would look like a miss.

So the checker makes its own frozen copy of each shard. It loads the shard's files, reads the log up to one position, and stops. Then it runs both the walk and the full comparison there, with the search machines' own code and settings.

{{figure: list-curve}}

It also tries several list lengths, so we see when the shortest good one has changed.

And it reports each kind of search alone. A filter that matches a few in a hundred may do badly while plain searches hide it. So each kind gets {{check_queries}} of its own, or chance would move its figure. For filtered ones, the truth takes less work, since only the matches are compared.

The check can't see a search machine that has fallen behind the log. So each copy reports how far behind it is, and the router stops asking one that is several seconds late, as long as another is up to date.

### Switching segments while deletes arrive {#swap}

A merge takes many minutes, and clips are withdrawn all the while. If the new file misses those marks, a withdrawn clip comes back.

{{figure: merge-switch}}

So every merge is made as of one position in the log, and the file says which. A search machine loads it, then reads the marks made after that position and sets them in the new file too. While it catches up, each new mark goes to both.

Then it switches between two log records: before it, searches use the old segments, and after it, the new one. Searches already running finish on the old file.

A clip replaced during the merge is just a mark on its old row. If the builder dies halfway, nothing used its half-made file, and another starts again.

### Seeing your own write, and a retry that arrives late {#own-write}

Kofi hears yes and searches at once. The copy the router picks may not have read his write yet.

But his yes carried the write's position in the log. His app can send it back with the search, meaning "answer from at least here". A copy that's behind waits a few milliseconds, or the router asks another.

Say Kofi's app sends an update, hears nothing, and sends it again. Meanwhile he withdraws the clip. If the retry lands last, the clip is back.

So each write carries a version for its id, which the app raises with every change. A search machine skips any write whose version isn't higher than the last for that id. A withdrawal keeps its version on record for a few days, longer than any retry.

### Splitting a shard while it serves {#split}

The clips double within a year, and so does the memory: {{nodes_double}} in place of {{nodes}}. Cutting a collection into more shards while it serves is **resharding**.

Use one more bit of the hash. It's either 0 or 1, so each shard splits into exactly two.

1. The builder reads a shard's files and makes the files of its two halves.
2. New machines load the halves and follow the old log, each keeping only its half of the writes.
3. Once they've caught up, the coordinator closes the old log with a last mark. It takes no write after that, so a router with the old layout is refused, and asks for the new one.
4. From the mark on, each write goes to its half's own log. The halves read up to the mark, take over the searches, and follow their own logs.

So every write is in exactly one log, and none is lost. Until the mark, we can drop the halves and start again. Writes wait a moment at the switch.

We do one shard at a time, well before memory is full. If only the searches grow, add copies instead.

### Ten times the vectors, searched rarely {#cheaper-memory}

An archive team brings ten times the vectors, searched a hundred times a second. In our design, the search machines alone cost {{big_cost}} a month for each million vectors, and nearly all their cores are idle.

**Product quantization** stores a very short code for each vector, a byte for each small group of its numbers. With a byte for every eight, a clip takes {{row_short}} with its links, and the bill falls to {{big_cost_short}}.

The codes are rough, so a search reads hundreds of full vectors from flash. At a hundred searches a second, that's nothing. At our peak it would be about ten times today's {{recheck_reads}} on each machine, close to all that a fast drive can give.

**IVF** goes with it well: vectors kept in groups around centres, where a search looks only in the nearest groups. It needs no links. A search compares with many more codes, which is fine when searches are few.

The other way is to put the graph on flash, with only the short codes in memory. Each step then waits for a read, so an answer takes tens of milliseconds. It pays when each stored vector is rarely searched.

### A filter that every search uses {#hot-filter}

Our cut assumes that costly filters are rare. Say one search in ten used a filter like Rights'. That needs {{hot_pct}} of the cores, more than there are.

So give those rows segments of their own: in each shard, the builder makes a graph of just the clips with that label. A search with that filter is then a plain walk.

Those rows are now stored and written twice. That's cheap for a label on one or two clips in a hundred, and a poor trade for one on half of them. If Rights ran its sweep every day, its filter would earn this too. So would a label whose walks often stop at the limit.

### When the log, the router or a zone goes {#lost-parts}

**Two of a log's three machines.** We can't promise that a write is safe, so we refuse writes for that shard and say why. Searches go on. A log machine that comes back copies what it missed before it counts again.

**A router.** There are several, and none holds anything that matters. The next try reaches another.

**The coordinator.** Routers keep the last layout they were given, so only repairs wait until a second one takes over.

**A whole zone.** Every shard still has two copies, and the log two machines. The cores go to {{down_pct}}, as when one copy dies.

**Every copy of one shard.** Answer from the other shards, and say that a part is missing. The app can tell Petra. Files and the log bring the shard back.
