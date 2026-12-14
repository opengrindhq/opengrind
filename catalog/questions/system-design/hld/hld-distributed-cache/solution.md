## The question {#question}

Larkspur is an online shop. Its services read prices and product pages millions of times a second, and its database is sized for only a small share of that. Design a cache for it: a fast store in memory that keeps copies of popular values, so most reads never reach the database.

The cache runs on many machines. It must find each key, the name a value is stored under, on the right machine. It must keep each machine's memory bounded, and show a changed price at once. A machine failing must not flood the database.

{{figure: question}}

Here's one problem to keep in mind. Noor sells the Otter lamp on Larkspur, and lowers its price from 40 to 35. The page says saved.

Noor reloads, and sees 40, as {{fig:noor-reload}} shows. Step 8 answers it.

{{figure: noor-reload@reload}}

## What we're building {#scope}

A read the cache answers is a hit. One it can't answer is a miss, and the caller goes to the database instead. The **hit rate** is the share of reads that hit.

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many reads, and how many should the cache answer? | {{peak_reads}} at the evening peak. The database is sized for a hit rate of {{hit_rate}}, and no more misses than that. |
| How stale may a value be? | It depends on the data. A product page can be a few minutes old. A price, like an account balance, must never be stale once its change is confirmed. |
| Is the cache ever the only copy of anything? | No. Every value can be rebuilt from the database. Losing cached values costs time, never data. |
| How big is what people read? | {{daily_keys}} are read in a day, and a tenth of them get nearly all the reads. An entry, one key with its value and bookkeeping, takes about {{entry_bytes}}, though values vary a lot. |
| How often does the data change? | {{db_writes}} change a value someone may have cached. |
| Any unusual readers or keys? | A nightly report reads a great many keys once each. And a viral product page alone can take {{viral_reads}}. |
| How fast must a hit be? | A millisecond or two, and well under 5 milliseconds at the slowest. |

So we're building a cache with three calls: get, set and delete a value by its key, such as `price:otter-lamp`. Each value gets a **time to live**: how long it counts as fresh. After that, it has expired.

If the whole cache vanished, no data would be lost and nothing shown would be wrong. Callers cap their database reads and fail fast past the cap: they answer "try again" at once instead of queueing. So the database slows but stays up.

We're not building queries over many keys, or transactions. Nor durable storage, or several regions, which are data centres far apart.

## The numbers that matter {#numbers}

The database is sized for the misses at a hit rate of {{hit_rate}}. That's {{db_reads}}, one database read for each miss.

Now drop the hit rate by five points. The misses double, to {{db_reads_low}}, as {{fig:database-load}} shows. A small slip in hit rate is an outage.

{{figure: database-load@rates}}

So every choice ahead is judged by the misses it adds. A dead machine, a resize, a report or one popular key can each cost those five points.

## Step 1: Answer most reads from memory {#one-cache}

Services must read popular items without asking the database each time. Start simple.

> Think first: What's the simplest way to stop Priya's page reading the database every time?

Priya is a shopper. Priya's page needs the Otter lamp's price, under the key `price:otter-lamp`.

Put one cache server beside the database. It holds values in memory, in a hash table: a table that finds a value by its key in one step.

1. Priya's page asks the cache for `price:otter-lamp`.
2. On a hit, the cache answers straight back, in well under a millisecond.
3. On a miss, the service reads the price from the database itself.
4. It hands the value to the cache with a time to live, and answers Priya.

{{figure: hit-and-miss}}

This is **cache-aside**: the calling service, not the cache, reads the database on a miss and fills the cache. The service already knows how each value is built, and holds the database's credentials. Otherwise the cache would need every team's.

The cache never holds anything the database doesn't. So losing it costs speed, never data.

The cost: every miss is a database read, and a value can be out of date for up to its time to live. And one server answers about {{node_reads}}, while we get {{peak_reads}}.

## Step 2: Serve millions of reads a second {#split-keys}

One server can't take the peak.

> Think first: One server answers {{node_reads}}, and we get {{peak_reads}}. How do many servers share the keys?

Size it two ways, by memory and by reads. A tenth of the day's keys, {{hot_keys}}, get nearly all reads. At {{entry_bytes}} each, one copy of them takes {{data_bytes}}, which fits on {{nodes_for_memory_one}}.

But the reads need {{nodes_for_reads}}, so reads decide, as {{fig:fleet-size}} shows.

{{figure: fleet-size}}

So we split the keys over many servers. Each is a node: one cache server of the fleet. Each key has exactly one owner, the only node that holds it. Splitting keys this way is **sharding**.

Something must pick each read's owner.

| Option | Verdict |
|---|---|
| A tier of proxies, servers in front that pass each read on | Works at a cost: a second fleet sized for {{peak_reads}}, and an extra network trip on every read |
| Ask any node, which forwards to the owner | Works at a cost: most reads take two trips |
| A library, code inside each caller, that picks the owner | Our pick |

> Know first: a hash turns a key into a big number that looks random. The same key always gives the same number, so every caller gets the same answer.

The library hashes the key, divides by the number of nodes, and keeps the remainder. That remainder is the owner's number, counting from zero.

A membership service keeps the list of nodes. Every library holds a copy in memory, and hears when it changes. So finding a node costs no network call.

We add one spare node, so the peak still fits with a node down: {{nodes_even}} in all.

Every caller now needs the library, and every library must agree on the number of nodes. So what happens to each key's owner when that number changes?

## Step 3: Add a machine without emptying the cache {#ring}

The shop grows, and we add a node. With remainders, nearly every key gets a new owner.

> Think first: We add one node to {{nodes_even}} at the evening peak. Which keys should move?

Try a small case first. Twelve keys go to three nodes by their remainder after dividing by three. Then they go to four nodes, by their remainder after dividing by four. Only 3 keep their owner, as {{fig:remainder-moves}} shows.

{{figure: remainder-moves}}

At our size, one more node gives {{moved_mod}} of keys a new owner. Each moved key is a miss. So at the evening peak, the database's load climbs toward the whole {{peak_reads}}.

Only the new node's own keys should move. Number a circle of positions, here 0 to 99. Hash each node to a position on it, and hash each key too. A key belongs to the first node clockwise from it.

{{figure: circle-of-keys@owners}}

In {{fig:circle-of-keys}}, A sits at 10, B at 45 and C at 80.

- Keys at 22 and 38 go to B.
- Keys at 51, 57, 66 and 74 go to C.
- Keys at 5 and 93 go to A, since 93 wraps past 99 to meet A.

Now D joins at 60. The keys at 51 and 57 meet D first. The other six don't move.

{{figure: circle-of-keys@new-node}}

This is **consistent hashing**. Each node owns an arc: the stretch of circle just before it. A new node takes part of one arc, and every other key stays put. With {{nodes_even}}, a new node takes about {{moved_ring}} of keys.

A lookup is now a search of a sorted list of positions, still only microseconds.

A moved key still misses once on the new node. So for the new node's first few minutes, the library sends those misses to the key's old owner before the database. Deletes go to both owners for that whole window. When it closes, the old owner drops the keys it handed over.

One problem stays. Positions come from a hash, so the arcs between nodes are uneven.

## Step 4: Even out the load across machines {#many-places}

With one place each, some nodes own far more of the circle than others. Take an unlucky tiny ring: A at 10, B at 20 and C at 80. C owns 60 of the 100 positions, and B only 10.

> Think first: With one place per node, C owns six times B's share. What does the busiest node feel?

{{figure: arc-shares@one-place}}

It isn't only bad luck on a tiny ring. With {{nodes_even}} at one place each, the busiest owns about {{one_place_max}} its fair share of keys. So it gets {{busiest_reads}}, far past the {{node_reads}} one node serves.

The fix is to give each node many places on the circle: {{places}}. Each place is a **virtual node**, one of a node's many places. A node's keys are then many small arcs instead of one big one, and small arcs average out.

On the tiny ring, give each node three places by hash.

- A sits at 10, 44 and 90.
- B sits at 20, 38 and 63.
- C sits at 29, 51 and 80.

Now A owns 36 positions, B 31 and C 33, much closer to a third each.

{{figure: arc-shares@three-places}}

At our size, the busiest node owns about {{many_place_max}} its share. So we size the fleet for that busiest node, still with a spare: {{nodes}}. A bigger machine simply takes more places.

In exchange, each library keeps a sorted list of every node's places, a few hundred kilobytes at most.

Each key still has one owner, though. When that node dies, all its hits become misses at once.

## Step 5: Lose a machine without flooding the database {#copy}

One node dies at the evening peak.

> Think first: One node dies at peak. What does the database feel, and how do we keep it small?

Each of the {{nodes}} holds a share of the hits. Until the dead node's keys refill, the database goes from {{db_reads}} to {{db_reads_node_lost}}. That's nearly double, as {{fig:database-load}} shows.

{{figure: database-load@lost}}

| Option | Verdict |
|---|---|
| No copy, since the database has everything | Breaks: the database load nearly doubles, to {{db_reads_node_lost}} |
| A copy on every node | Breaks: each node would need {{data_bytes}}, more than its {{node_memory}} |
| One copy on the next different node | Our pick |

So we keep a second copy of every key, a **replica**. It goes on the next place clockwise that belongs to a different node. We call that node the key's copy holder.

Reads go to the owner. If the owner doesn't answer within {{owner_timeout_ms}}, the library asks the copy holder, still inside the 5 millisecond budget. If the holder misses too, the service reads the database under its cap. The holder takes no fill until it becomes the owner.

{{figure: owner-down}}

The membership service decides when a node is dead, using leases. Each node holds a lease, a right to serve for {{lease_s}}, renewed every second. A node that can't renew stops serving when its lease runs out. Only then is it marked dead, so a cut-off node goes quiet before anyone takes its keys.

Every library then gets the new list. Each of the dead node's arcs passes to exactly the node holding that arc's copies.

{{figure: neighbours}}

With many places, those arcs belong to many different nodes, as {{fig:neighbours}} shows. So no one node inherits all the load, and each already holds what it inherits.

A list change also moves some copies to new holders. A node drops each key it no longer owns or copies. Otherwise it could win the key back later and serve a value that deletes stopped reaching.

The owner copies each value to the holder without waiting, so a read is never slowed by it. Normal reads never touch a copy, though. So the owner tells the holder, in batches, which keys are still being read, and the holder keeps those.

Two copies of the hot keys take {{fleet_bytes}}. That still fits on {{nodes_for_memory}}, so reads still decide the fleet. A copy sent without waiting can be lost when the owner dies, which costs only a miss.

Now two copies of the hot keys, and the tail of rarer keys that lifts the hit rate, must share each node's memory.

## Step 6: Decide what to drop when memory is full {#full-memory}

We give values a long time to live, hours, because a price is kept fresh another way, which step 8 builds. So values don't expire fast enough to make room.

Two copies of every key read in a day take {{day_bytes}}. The fleet holds {{fleet_memory}}, only {{held_share}} of that. So every node is full all day.

> Think first: Every node is full all day. When a new value arrives, what goes?

{{fig:node-memory}} shows one node. The hot keys take only {{hot_per_node}} of its {{node_memory}}. The rest holds as much of the long tail as fits: keys read now and then. That tail is what lifts the hit rate to {{hit_rate}}.

{{figure: node-memory@full-memory}}

| Option | Verdict |
|---|---|
| Cap each node at a number of entries | Breaks: values run from hundreds of bytes to many kilobytes, so if the average value doubles, the same count needs twice the memory |
| Drop a value at random | Works at a cost: a hot key is as likely to go as a cold one |
| Drop the least recently used, counting bytes | Our pick |

Count memory in bytes, not entries. Each node has a byte budget. A value that would pass it pushes out the values read longest ago, until it fits. This is **LRU**, short for least recently used.

Keeping an exact order would mean moving a key in a list on every read. So nodes approximate it: they sample a few keys, and drop the oldest of those.

Recency has one blind spot. A key read once looks just as fresh as one read every second.

## Step 7: Keep the working set through the nightly report {#scan}

Each night, the stock report reads a great many keys once each. Each one becomes the most recent value on its node.

> Think first: The nightly report reads {{scan_keys}} once each. What's left on each node the next morning?

The hot keys survive, since they're read all the time. But the report's keys, two copies each, push out up to {{scan_share}} of every node, as {{fig:node-memory}} shows. Those were tail keys that would have been read again. So the hit rate dips until the tail refills.

{{figure: node-memory@scan}}

Here it is, small. A node holds eight slots, and the report reads keys R1 to R6 once each. With plain recency, they now fill six of the eight slots.

{{figure: report-scan@next-morning}}

| Option | Verdict |
|---|---|
| Ask the report to skip the cache | Works at a cost: it rests on every team remembering a flag, and one forgotten report does the damage |
| Drop the least often used, counting reads per key | Works at a cost: counts cost memory, and yesterday's favourite lingers for days |
| A trial area that new keys leave only by a second read | Our pick |

A new key starts in a small trial area of the node. It moves to the main area only when it's read a second time. The report's keys are read once, so they pass through the trial area and leave. Memory split this way, each part in recency order, is a **segmented LRU**.

Give the node a trial area of two slots. R1 to R6 churn through those two. The six main slots keep the Otter lamp and the other keys read every minute, as {{fig:report-scan}} shows.

{{figure: report-scan@kept}}

A copy counts the owner's batched notes as reads. So a hot key's copy reaches the main area too.

The catch: a new key needs a second read to reach the main area. A tail key read again only after it has left the trial area is lost, as before. And the report's own misses still reach the database, so it runs at a capped pace.

Memory is safe now. But every value can still be stale until its time to live runs out, and Noor's price is.

## Step 8: Show a confirmed price change at once {#delete-on-write}

Back to the problem from the start. Noor lowers the Otter lamp to 35, is told it's saved, reloads, and sees 40.

> Think first: Noor's change is committed. What must happen before Noor is told it's saved?

A change is committed once the database has saved it for good. And a price must never be stale once its change is confirmed. So the write must reach the cache itself.

| Option | Verdict |
|---|---|
| A shorter time to live | Breaks: still stale for up to that time, and every shorter life costs misses |
| Write the new value into the cache | Breaks: two writes can commit in one order and reach the cache in the other |
| Delete the key on both copies, then confirm | Our pick |

Writing the new value in looks natural. Say Noor saves 35, then fixes it to 36 a moment later. Both commit, 35 then 36.

But the cache can get 36 first and 35 last, as {{fig:two-writers}} shows. Then Noor sees 35 until it expires.

{{figure: two-writers}}

Two deletes can't land in a wrong order. Either way, the key is gone.

So Noor's service writes the database first, because it's the truth. Then it deletes `price:otter-lamp` on the owner and on the copy holder. It waits for both before it tells Noor it's saved. The next read misses, and loads 35.

That reload reads the database's main server, the one that takes the writes. A database copy that lags behind could still hand back 40.

{{figure: noor-reload@fixed}}

Removing a cached value when the data behind it changes is **cache invalidation**. It covers both copies, since a read falls back to the holder when the owner is slow.

Each write now costs one miss. The hit rate of {{hit_rate}} that the database is sized for already counts those misses.

If a node can't be reached, the save keeps trying. Within {{lease_s}}, that node's lease runs out, and its keys pass to nodes the delete can reach. Past {{save_deadline}}, Noor sees "not confirmed yet", never a false "saved".

Two gaps remain, both under Go deeper. A service that crashes between its commit and its delete leaves 40 in place, until a second delete from the database's log. And two libraries can briefly hold different lists of nodes.

One race is left. A reader that loaded 40 just before the delete can still put it back.

## Step 9: Stop a slow read putting the old price back {#slow-reader}

Priya's read misses, and loads 40. Then Priya's service pauses. Noor's change commits, and deletes the key. Then Priya's fill, the set that follows a miss, arrives and puts 40 back.

> Think first: Priya's read loaded 40, then paused. Meanwhile Noor's delete landed. What stops Priya's fill?

This is a race: two actions whose result depends on which lands first. {{fig:slow-read}} lays it out.

{{figure: slow-read@race}}

The fix starts with versions. Every database row carries a version that goes up on each change. Every cached value carries the version it was read at.

A delete leaves a small marker on both copies, holding the version it deleted at. This marker is a **tombstone**. A node refuses a set whose version is below the marker, or below the value it already holds.

1. Priya misses, and reads 40 at version 7.
2. Noor commits 35 at version 8, and deletes. The owner and its copy keep a marker at 8.
3. Priya's set arrives with version 7, and is refused.
4. Priya's page still shows the 40 it read, but the cache doesn't keep it. The next read loads 35 at version 8.

{{figure: slow-read@outcome}}

A marker can't live forever, so the node bounds fills too. A miss hands out a claim: a ticket that lets that caller set the value, stamped with the node's own clock. A set must carry a claim no older than {{read_bound}}. A marker lives {{marker_s}}, twice that, so it outlives any fill that began before its delete.

Only the node's clock decides, never a caller's.

The copy holder checks the copies the owner forwards by the same rule. The owner drops any copy it hasn't sent within {{read_bound}}. So a late copy of 40 can't reach the holder after its marker is gone.

Rows now need a version, and a fill slower than {{read_bound}} isn't cached. A node that restarts has lost its markers, so it rejoins only after {{marker_s}}. Until then, the nodes that took over its keys keep serving them.

Misses are safe now. But when a popular key expires, all its readers miss at the same moment.

## Step 10: Reload a popular key once {#one-loader}

The Otter lamp's price key is read {{key_reads}}. Then it expires, or Noor's change deletes it.

> Think first: The price key, read {{key_reads}}, expires. What happens to the database in the next {{reload_ms}}?

One reload takes {{reload_ms}}. In that time {{stampede}} miss, and every one goes to the database for the same row.

One node serves {{key_reads}} easily, so the reads aren't the trouble. The misses are. They all land on one row, on top of the {{db_reads}} the database is sized for. The reload slows, and more misses pile up.

{{figure: popular-expiry@every-miss}}

Many misses for one key reaching the database at once is a **cache stampede**.

| Option | Verdict |
|---|---|
| Let every miss read the database | Breaks: the reload slows under its own misses, and they pile up |
| Never let popular keys expire | Works at a cost: only deletes keep them fresh, so one lost delete leaves them stale for good |
| One loader per key, while the rest wait | Our pick |

The node gives the first miss the claim, as in step 9. It tells the other misses, the waiters, to wait for that loader, up to {{wait_ms}}. When the set arrives, the waiters get the value.

{{figure: popular-expiry@outcome}}

A waiter that hears nothing in that time doesn't read the database. It takes the expired value if its kind of data allows one, such as a product page, or else a fast "try again". Nodes keep an expired value a little past its time to live for this.

After {{wait_ms}}, the next miss gets a new claim. So a loader that dies holds the key up no longer than that.

A delete voids the claim and the expired value. Its waiters get a fast "try again", and the next miss loads the new price. A claim lives only on the owner that issued it. So versions still matter: they guard the copy holder and late copies.

Waiters wait one reload, tens of milliseconds, and never flood the database.

Misses are covered. But now the Otter lamp's page goes viral, and its owner can't serve it even when nothing expires.

## Step 11: Survive a viral product page {#viral-key}

The Otter lamp's page goes viral. It takes {{viral_reads}}, {{viral_over_node}} what one node serves, and every read goes to its owner.

> Think first: The Otter lamp's page goes viral at {{viral_reads}}. Does the copy help?

{{figure: viral-load}}

{{fig:viral-load}} draws it to scale. The copy protects against a dead node, but here the owner is alive and swamped.

| Option | Verdict |
|---|---|
| Read from the owner and its copy | Breaks: still {{viral_over_two}} what a node serves |
| Add nodes | Breaks: the page still has one owner |
| Split the key into several keys on several nodes | Works at a cost: every delete must reach every part, so we keep it for prices |
| Keep it in each caller for a second | Our pick for pages |

Each library keeps the hottest keys in its own service's memory for {{near_s}}. This is a **near cache**: a small cache inside each caller. The first read in that second goes to the owner, and the rest are answered from memory.

{{figure: one-caller}}

With {{callers}}, each asking once a second, the owner sees about {{viral_after_near}} for that key. However viral the page gets, each caller sends one read a second.

The owner decides what's hot. It counts reads per key, and past {{hot_mark}} it marks the key hot in its replies. But once callers keep the key, the owner sees only {{viral_after_near}}, below the mark. So each library's once-a-second read also reports how many reads it answered from memory, and the owner counts those too.

Only kinds whose owning team allows a second of staleness may be kept this way, such as product pages. A price never is, because a delete can't reach {{callers}} memories. So the kept page leaves the price out, and callers read the price key on its own.

That makes the price as viral as the page. So a hot price is split into {{price_parts}} on different nodes, each taking {{part_reads}}. A read picks a part at random. A change deletes every part before it's confirmed.

A page can now be up to {{near_s}} stale in a caller, and a viral price's save waits on every part.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Priya reading a price on a normal evening.

{{figure: flow-read}}

1. Priya's page asks the library for `price:otter-lamp`.
2. The library finds the owner on its own copy of the circle, in memory.
3. It asks the owner. A hit comes straight back, with its version.
4. On a miss, the owner hands out a claim, and the service reads the row and its version from the database.
5. The service sets the value with its version and claim. The owner keeps it, and copies it to the copy holder without waiting.

The second is Noor changing a price.

{{figure: flow-write}}

1. Noor's service writes 35 to the database, at version 8.
2. It deletes `price:otter-lamp` at version 8, on the owner and the copy holder.
3. Each drops the value, and keeps a marker at 8 for {{marker_s}}.
4. Once both answer, the service tells Noor it's saved.
5. The next read misses, loads 35 at version 8, and sets it.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: placing keys, losing a node, and keeping a price fresh. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the read rate, the hit rate, how stale each kind may be |
| 5 | Steps 1 and 2: one cache beside the database, then a fleet sized by reads |
| 12 | Steps 3 to 5: the circle, many places per node, a copy of every key |
| 8 | Steps 6 and 7: a byte budget, recency, and the nightly report |
| 10 | Steps 8 and 9: deleting on write, and the slow reader |
| 5 | Steps 10 and 11: one loader per key, and the viral page |

Don't open with arithmetic. Give the read rate and the hit rate, then do each sum where it decides something. Here, that's what five points of hit rate cost, reads against memory, and a dead node's misses.

Expect a push on one of these. Each is answered under Go deeper.

- Two callers hold different lists of nodes. What goes wrong?
- The service crashes right after its commit. Is the price stale for good?
- A dead node comes back. What does it hold?
- Many keys were filled at once, and now expire together. What then?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one cache server, and let each number break it. Each fix lives somewhere on the final map.

1. Reads from memory: one cache beside the database, filled by the caller on a miss.
2. Millions of reads a second: many nodes, each the only owner of its keys, found by a library.
3. A resize that empties the cache: a circle, so a new node takes keys from one neighbour.
4. Uneven arcs: many places for each node, and a fleet sized for the busiest.
5. A dead node: a copy of every key on the next different node, and leases that decide who's dead.
6. Full memory: a byte budget, dropping what was read longest ago.
7. The nightly report: a trial area that keys leave only by a second read.
8. A stale price: delete on both copies before confirming.
9. A slow reader: versions, markers, and claims that expire.
10. A popular key expiring: one loader, while the rest wait.
11. A viral page: a second of it in each caller, and its price split into parts.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Clients with different lists of nodes {#list-change}

A node joins. For a moment, some libraries still hold the old list. One library reads a key from its old owner, while another deletes it on the new owner. Then the old owner still holds 40.

{{figure: list-change}}

So the list carries an **epoch**, a number that goes up with every change. Each node knows the epoch it was told, and refuses requests from a lower one, so the caller fetches the new list and tries again. A new list takes effect only once every node has acknowledged it, or its lease has run out. So no node serves on a list the others have left.

While keys move, a delete goes to the key's old and new owner, and both keep the marker. Once a change takes a key from a node, as owner or copy holder, the node drops it. Say D joins and takes a key from C, then dies. C wins the key back, and must not still hold 40.

The membership service runs on five machines that agree by majority, so two can fail. If a majority is down, leases can't renew. Nodes stop serving after {{lease_s}}, and reads fall to the database under each caller's cap.

A node that's slow but not dead is the hard case. The library falls back to the copy after {{owner_timeout_ms}}, but only the membership service marks a node dead. So one slow node never splits the fleet's view.

If a writer can't reach a node that the service can, the save says "not confirmed yet" after {{save_deadline}}. The log's delete below keeps retrying.

### A second delete from the database's log {#change-log}

Noor's service commits 35, then crashes before its delete. The cache still holds 40, and nobody will delete it. It stays until it expires, hours later.

{{figure: change-log}}

So a small worker, the invalidator, reads the database's log, its own record of every committed change. That's **change data capture**. For each change, it deletes the key again, at its version, on both copies.

That delete often lands after a read has reloaded the new price. So a delete at version 8 keeps a value already at version 8 or newer. Only older values go.

The invalidator is a few seconds behind. So the service's own delete stays on the path that confirms, and the log's delete is the safety net. If a node can't be reached, the invalidator retries until the node answers or is marked dead.

Kinds that may be a few minutes old, like product pages, can confirm at once and rely on the log's delete alone.

### When a node comes back {#node-returns}

A node that restarts comes back empty, with no markers. It rejoins only after {{marker_s}}, as step 9 said, and fills on misses like a new node.

It can't keep what it held. While it was down, its keys were changed and deleted on other nodes. Any value it kept could be stale, and its markers are gone.

Two nodes can die together. A key is lost from the cache only when both its copies were on those two. With {{nodes}}, that's about {{both_lost}} of keys for any one pair, a short bump in misses.

{{figure: two-down}}

To make that rarer, put each copy in a different rack, a cabinet of machines that share power and network. Then one fault never takes both. And restart nodes for upgrades one at a time, each after the last has refilled.

### Misses that come together {#misses-together}

A batch job fills a million keys in one minute, all with the same time to live. They all expire in the same second, hours later. So give each key a time to live with a little random spread, a few percent either way.

Each caller also caps its own database reads, at {{caller_cap}}. That's the most the database can take, {{db_max_reads}}, shared over {{callers}}. It sits above a caller's normal share of misses, so it only bites in a flood. Past the cap, a caller fails fast with "try again" rather than queueing.

So if the whole cache vanished, the database would slow, but stay up, and nothing shown would be wrong.

### Inside a full node {#memory-detail}

Sampling five keys and dropping the oldest comes close to exact recency, at almost no cost.

Each kind of data can get a share of a node's memory. Then one team's flood of large values can't push out every other team's keys. Each value also has a size limit, so one huge value can't empty a node.

Expired values are swept in the background, a few at a time. And memory freed in small pieces leaves holes, so a node counts what it truly uses, not what it was asked to store.

### Other ways and what comes next {#other-ways}

**Write-through** sends every write through the cache, which writes the database and keeps the new value. Two writes can still reach the cache out of order, as step 8 showed, so it needs versions too.

A viral price's parts add load to their nodes, more than those nodes have spare. So a viral price is also the moment to add nodes. Since the parts spread the load, new nodes now help.

A product page is built from many rows: its title, photos and stock. Give the page the version of one parent row, the product's own, that every change to its parts bumps. Or cache each row alone, and build the page in the caller.

A cache can also keep a short "not found", so a missing product doesn't send every read to the database.

With several regions, each region runs its own cache. Each region's invalidator reads the database's log and deletes in its own region.

Finally, each team gets a quota of reads and memory, so one team's mistake can't take the cache from everyone.
