## The question {#question}

Many services keep small values by key. A cart service keeps each shopper's cart, and a login service keeps sessions. Design the key-value store they share. It must keep working when machines fail or a data centre is cut off, and a reader must find what was just written.

{{figure: question}}

Here's one problem to keep in mind. Maya shops on her laptop and her phone. One evening the link to one data centre is cut.

Her laptop adds a lamp to her cart on one side, and her phone adds a rug on the other, as {{fig:two-carts}} shows. Once the link is back, what should her cart hold? Step 6 answers it.

{{figure: two-carts@case}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What's stored, and how big is it? | Small values: carts, sessions and settings. About {{keys}}, each about {{entry_bytes}} on disk with its bookkeeping. |
| Do callers need queries, ranges or transactions? | No. Get, put and delete by key. |
| How many data centres, and how far apart? | Three, in one region, a couple of milliseconds apart. Any one can be cut off from the others. |
| When a link is cut, must both sides keep taking writes? | For carts and sessions, yes. Settings would rather fail than be wrong; their owners say which. |
| Can one cart change in two places during a cut? | Yes. A shopper's laptop and phone can reach different data centres. |
| Must every reader see a write at once? | The next reader should find it, and a confirmed write must never vanish. During a cut, a reader on the other side sees it only once the link is back, which can take hours. |
| How long are machines away when they fail? | Mostly restarts and short network faults, about {{outage_min}}. Now and then one dies for good. |
| Do values expire? | Sessions do, after a time the service sets. Carts and settings stay until deleted. |

So the store has three calls: get, put and delete. A key is the name a service gives its value, such as cart:maya. The store runs in three data centres, East, West and Central. It keeps taking writes when any one is cut off, and no single failed disk loses a confirmed write.

Bookkeeping means the store's own records about a key. At peak, callers send {{peak_reads}} and {{peak_writes}}, each answered in a few milliseconds. Queries and a second continent are out, and "save only if nobody changed it" waits for Go deeper.

## The numbers that matter {#numbers}

Two sizes push this design. Each comes back in the step it decides.

One copy of every key is {{data_bytes}}: {{keys}} at {{entry_bytes}} each. That's far more than one machine holds, so the keys must be spread across many machines. Step 2 does that.

Once the keys are spread and copied, each machine takes in {{node_write_mb}} of writes at peak. That decides how it lays data out on disk, in steps 7 to 9.

## Step 1: Save and fetch a value by key {#one-server}

Start with the simplest design that saves and fetches a value by key.

> Think first: What's the simplest thing that saves Maya's cart and gives it back?

One server keeps a map in memory, from key to value. A put sets an entry, a get reads one, and a delete removes one. Maya's cart is the key cart:maya, and its value holds a kettle.

Memory alone loses every cart on a restart. So the server also writes each change to a file on its disk, and reads it back after a restart.

Each entry holds the key, the value and, for sessions, a **time to live**: how long the value lasts. After that, reads treat it as gone. The server turns it into an expiry time when the session is written, so every later read agrees.

One gap is left for step 7. A program's write to a file may not be on the disk itself yet, and for now we don't ask.

That's fine for a small app. But one copy of everything is {{data_bytes}}, and if this server stops, every service stops with it.

## Step 2: Spread the keys across many machines {#spread-keys}

One copy of every key is {{data_bytes}}. A node, one machine of the store, may hold {{node_data_max}}, about three fifths of its disk, leaving room for later work.

{{figure: sizes}}

{{fig:sizes}} draws the two to scale. One copy needs {{dc_nodes_disk}} at least.

> Think first: One copy is {{data_bytes}} and a node holds {{node_data_max}}. How does a request find the node with Maya's cart?

A hash turns a key into a big number that looks random, the same every time. A first idea: hash the key, divide by the number of nodes, and let the remainder name the node. Add one node, though, and nearly every key moves at once.

A central table naming each key's node avoids that. But every request needs a lookup first, and the table is one more thing to keep alive.

Instead, bend the hash's numbers into a ring. Hash each key to a point on it, and give each node a point too. A key belongs to the first node clockwise from its point. This is **consistent hashing**: keys and nodes hashed onto one ring, so adding a node moves only a few keys.

{{figure: ring@spread-keys}}

In {{fig:ring}}, cart:maya and session:maya land on kv-b, and settings:maya on kv-a. A new node takes only the arc just before its point, the stretch of ring back to the previous node. Every other key stays put.

One point per node gives uneven arcs. So each node takes many points around the ring, and the shares even out.

Who knows the ring? Every caller links in a small library that keeps the nodes and their points in memory, and goes straight to the right node. It fetches that list from any node when it starts, and again when an operator adds or removes one.

Still, each node is the only home of its keys. If kv-b restarts, Maya's cart is gone until it's back.

## Step 3: Keep a copy in each data centre {#three-copies}

kv-b restarts, and Maya's cart can't be read or written until it's back. With dozens of nodes, one is often down or restarting.

> Think first: kv-b holds Maya's cart and restarts. Where else should her cart be?

So keep more than one copy. A copy, or replica, is another node holding the same key and value. A standby in the same data centre won't do: one power cut or cut link there takes both.

So keep three copies, one in each data centre. That's a **replication factor** of three: how many copies of each key the store keeps.

The next three nodes clockwise could put two copies in one building. So walk clockwise from the key's point, and take the first node of each data centre. For Maya's cart, that's kv-b in East, kv-a in West and kv-c in Central. The walk skips kv-e, a second East node.

{{figure: ring@three-copies}}

Any of the three can take a write or answer a read, and it passes each write on to the other two. If its first pick is silent past a short timeout, the library tries another copy, preferring its own data centre.

Disk is the price: {{all_bytes}} in all. Each data centre holds a whole copy, which takes {{dc_nodes_disk}}.

Add a spare in each, with room for a dead node's keys, and that's {{nodes}}.

How many copies must have a write before we tell the cart service it's saved?

## Step 4: Confirm a write the next reader will find {#overlap}

The next reader must find a write. And one data centre cut off must not stop writes.

> Think first: A key has three copies. How many must confirm a write, and how many must a read ask?

Waiting for all three copies is safe, but one cut link would stop every write. Writing to two and reading the nearest copy fails. Maya's laptop adds a lamp, and East and West confirm it. Central's copy, nearest her phone, hasn't got it yet.

{{figure: write-read@nearest}}

So a write is confirmed once two of the three copies have it, and a read asks two. With only three copies, the write's two and the read's two can't all be different. So at least one copy the read asks confirmed the write, and it has the lamp.

{{figure: write-read@two-two}}

In {{fig:write-read}}, the phone reads through Central and asks Central and East, or Central and West. Either pair holds the lamp. These counts are a **quorum**: how many copies must answer before a write is confirmed or a read is trusted.

The node that took the request is its coordinator. For a write, it sends to all three copies and confirms once two have it, so one slow building doesn't hold the write up. For a read, it asks two, and if one is slow past a short timeout, it asks the third.

When two answers differ, the coordinator returns the newer and sends it to the copy that was behind, so stale copies get fixed as they're read. For now, newer means written later.

One main copy per key, passing writes on later, would be simpler. But a shopper cut off from it couldn't write at all.

Traffic is what this costs. Each write goes to three copies, and each read asks two, so callers' requests become {{copy_ops}} on the copies. That needs {{dc_nodes_ops}} a data centre, fewer than disk needs, so the node count from step 3 stands.

Now cut the link to Central. On Central's side, each key has only one copy.

## Step 5: Keep writing on both sides of a cut {#cut}

The link to Central is cut. Maya's phone reaches Central, which can reach only its own copy of her cart. Two copies can't confirm.

> Think first: The link to Central is cut. Maya's phone reaches Central and adds a rug. What can Central do?

East and West carry on, with two copies of each key.

{{figure: central-alone@link-down}}

Refusing every write until the link is back suits settings, whose owners would rather fail than be wrong. But carts and sessions must keep working. Confirming with Central's copy alone won't do either: one failed disk would lose a confirmed rug.

So Central finds a second disk on its own side. The write goes to kv-c, Central's copy, and to kv-d, another Central node. kv-d acts as a stand-in: a node that keeps a write for a copy it can't reach. It keeps the rug with a note naming its copies, kv-b in East and kv-a in West. Now the rug is on two disks, and Central confirms.

{{figure: central-alone@held}}

East and West keep notes the same way for Central's copies. When the link comes back, each stand-in hands its writes over. This is **hinted handoff**: another node keeps a write for a copy it can't reach, with a note, and hands it over later. It covers a restarting node too.

Reads change too. A read normally asks two copies, but in Central only kv-c answers, so a cart read settles for one. It finds the rug and misses what East and West took; a cart a little behind beats no cart. Settings refuse reads and writes on the cut-off side, and never use stand-ins.

So the overlap from step 4 is the price. Until the hand-back ends, a read of East and West can still miss the rug. And both its disks are in Central, so losing all of Central before then would lose it. Carts and sessions accept that.

Notes take room. East's and West's notes sit beside two real copies, so they last at most {{hint_window_h}}. That's up to {{cut_hint_per_node}} on each node. kv-d's note is one of the rug's two disks, so it stays until it's handed back.

Now both sides take writes to the same key. Maya's laptop and phone just did.

## Step 6: Keep both changes made during a cut {#versions}

Back to the problem from the start. During the cut, the laptop added a lamp through East, and the phone added a rug through Central.

> Think first: The laptop added a lamp through East and the phone a rug through Central, during the cut. What should Maya's cart hold now?

Step 4 kept the version written later. Here that's the rug, so the lamp silently disappears. And "later" rests on two machines' clocks, which can disagree.

The store can't know what Maya meant, but it can tell whether one version was made from another. So each version carries a mark from the node that wrote it: the node's name and a count, such as kv-b 1. A node's count only goes up, so no mark is given twice. Each version also lists the marks of every version its writer had read.

A get returns the value and the marks it has seen, called its context. A put sends the context back. A version replaces another only if its writer had seen that version's mark.

{{figure: cart-marks}}

{{fig:cart-marks}} follows Maya's cart.

1. The cart starts as a kettle, marked kv-b 1.
2. The laptop read kv-b 1, and writes kettle and lamp through kv-b. The new version is kv-b 2, saw kv-b 1.
3. The phone also read kv-b 1, and writes kettle and rug through kv-c. Its version is kv-c 1, saw kv-b 1.
4. Neither new version saw the other's mark. So both are kept, and a get returns both.

The cart service merges them into kettle, lamp and rug, and writes back with a context covering both. The merge is kv-b 3, saw kv-b 2 and kv-c 1, so it replaces both.

{{figure: two-carts@both-kept}}

Together, these marks are a **version vector**: a set of marks, one count per node, that says which versions a version has seen. A higher count alone means nothing, since kv-b 2 and kv-c 1 never saw each other.

Each kind of data picks its rule. Sessions keep the later write, since losing one refresh costs nothing. Carts keep both, and the cart service merges.

The services pay. Each that can see two versions writes a merge, and a cart's merge must remember removed items, or they come back.

Now Central loses power a second after confirming the rug. Is the rug still anywhere?

## Step 7: Make a confirmed write survive a power cut {#log-first}

Back to the gap from step 1. Writing to a file puts the bytes in a buffer in memory, which the operating system flushes to disk later. If Central loses power first, the rug is gone from both kv-c and kv-d.

> Think first: Central loses power a second after it confirmed Maya's rug. What must have been true before it said "saved"?

"The other copies have it" doesn't help: both copies of the rug are in Central.

{{figure: power-cut}}

So before confirming, a node appends the write to a **commit log**: a file on disk that each write is appended to, and synced, before it is confirmed. A sync returns only once the bytes are on the disk itself.

Then the node adds the write to a table in memory, sorted by key, which answers reads. After a power cut, it reads its log and rebuilds the table. Nobody can read the rug until Central's power is back, but it isn't lost.

{{figure: one-node@log-first}}

A sync per write would spend the disk on tiny flushes, since each node takes {{node_writes}}. So writes that arrive together are appended together, synced once and confirmed together. Each waits for the next shared sync, about a millisecond.

Meanwhile the table in memory fills fast, at {{node_write_mb}} on each node.

## Step 8: Move the table from memory to disk {#sorted-files}

At peak, the table in memory fills every {{flush_s}}. And each node holds {{node_data}}, far more than any memory.

> Think first: The table in memory fills every {{flush_s}}. Where does it go, and how does a read find a key afterwards?

One answer is a sorted tree of pages on disk, updated in place, as most databases keep data. A page is a fixed block of the file. The tree takes {{page_share}} of the disk's writes, but each write first reads a page, then rewrites it whole to change one entry.

Instead, when the table is full, the node writes it out as one sorted file, and never changes that file again. That's an **SSTable**: a sorted file of keys and values, written once and never changed. It goes to disk in one long run, with no read first, and a file that never changes is easy to copy and check.

{{figure: one-node@sorted-files}}

{{fig:disk-writes}} compares the two, before any merging.

{{figure: disk-writes@sorted-files}}

A read now checks the table in memory, then the files, newest first, and gathers every version of the key. Stopping at the newest file would be wrong. A stand-in can hand back an older write late, so a newer file can hold an older version. The marks decide.

> Know first: a Bloom filter is a row of bits that says when a key can't be in a file. Each key sets a few bits, chosen by hashes. If any of a key's bits is unset, the key isn't in the file. If all are set, it probably is, so the read looks.

Most files don't hold the key, so each file keeps such a filter, and a read skips the files it rules out.

A file that never changes can't lose a row, so a delete writes a new row that says deleted, and reads answer not found. That helps copies too: a missing row can't tell "deleted" from "never written".

The cost: each node writes {{files_hour}} new files an hour, full of old versions, and a read may look in many.

## Step 9: Merge the files before they bury the disk {#merge-files}

Each node writes {{files_hour}} files an hour. Sessions are rewritten often, so most rows in old files are versions already replaced.

> Think first: Each node writes {{files_hour}} files an hour. What do we do with them?

Left alone, they fill the disk, and each read checks more filters every hour.

So in the background, the node merges files into bigger ones, the way you'd merge sorted lists. It keeps only versions that haven't been replaced. Where a deleted row is a key's newest version, the older ones go. This is **compaction**: merging files in the background, keeping only what hasn't been replaced.

There are two usual ways. The first joins files of similar size: a few small files become one medium, a few medium become one large. It writes less, {{tiered_share}} of the disk's writes at peak. But a key can sit in many files, and one big merge can need as much free disk as the data it merges.

{{fig:disk-room}} shows why that decides it: one node holds {{node_data}}, with {{node_free}} free.

{{figure: disk-room}}

So we merge into levels, each about ten times the size of the one above. Fresh files land in the first level, and each may hold any key. Below that, each level splits the keys into ranges, runs of keys in order such as a to f, so a key sits in one file per level.

{{figure: levels}}

A merge takes a file from one level and the few files below whose ranges it covers, and writes new ones. It needs only a little free disk at a time. And a read touches at most one file per level below the first.

Disk writes pay for it. A byte is rewritten about {{per_level}} in each of {{levels}}.

Add {{base_writes}} for the log and the first file, and that's about {{leveled_amp}} in all.

{{figure: disk-writes@merge-files}}

At peak, that's {{leveled_share}} of the disk's writes, much more than the tree on disk. On writes alone, the tree wins. Sorted files buy no page read before each write, long runs instead of scattered pages, and files that never change.

The extra writes wear the drives. On an average day, merging writes each node's whole disk about {{drive_writes_avg}} over. Ordinary drives aren't rated for that, so nodes need costlier write-heavy ones.

Now kv-c restarts, and is away for {{outage_min}}. The stand-in keeping its writes dies before handing them back.

## Step 10: Bring a returning node back in step {#catch-up}

kv-c was away for {{outage_min}}, and missed {{hint_count}}, its share of the writes. Its stand-ins hand most back in about {{replay_min}}. But kv-d, which kept some of the notes, dies first. Nobody reads those keys, so no read fixes them.

> Think first: kv-d died holding some of kv-c's missed writes, for keys nobody reads. How does kv-c catch up without copying everything?

Moving kv-c's keys elsewhere the moment it stopped answering would copy {{node_data}} for a fault that usually ends in minutes. So would copying every key back when it returns.

We need a cheap way for two copies to find what differs. A hash of a slice of keys and their versions changes if anything in the slice changes.

A node shares ranges of keys with other copies. Here a range is a stretch of the ring whose keys the same three nodes hold.

For each range, the node keeps a tree of hashes. A leaf is the hash of a small slice, about {{keys_per_leaf}}, and each parent hashes its children, up to one root. This is a **Merkle tree**: a tree of hashes, where each parent is the hash of its children.

{{figure: hash-tree}}

Two copies compare their roots first, and stop if they match. If not, they compare the two halves, then the halves of the half that differs, down to the leaves.

At a leaf that differs, they swap a hash of each key's version, and send only the keys that differ. In {{fig:hash-tree}}, kv-b and kv-c find one such leaf.

That last swap matters: even kv-d's few lost writes touch many leaves, so sending whole leaves would resend much of the node.

Each pair of copies compares every range they share at least once in {{repair_days}}, which we call a round. Each node keeps {{leaf_hashes_bytes}} of leaf hashes, and rebuilds its trees by reading its data once a round.

That gives three ways back. Hand-back is fast, but needs the stand-in alive. A read fixes only keys someone reads. The trees catch the rest.

{{figure: ways-back}}

The cost: until a range is compared, an unread key can stay stale on one copy. A write two real copies confirmed is still found. But a write confirmed through a stand-in, like the rug, rests on one real copy once that stand-in dies. A read of East and West can miss it for up to {{repair_days}}.

One of kv-d's lost notes was the delete of Maya's old session. kv-c still has the session.

## Step 11: Stop a deleted value coming back {#deletes}

Maya's old session is the key session:maya, with copies on kv-b, kv-a and kv-c. It was deleted while kv-c was away, and kv-d lost the note. Say a merge on kv-b then drops the deleted row, since no older version is left under it.

> Think first: kv-c missed the delete of Maya's session, and kv-b's merge could drop the deleted row. What happens at their next comparison, and how do we stop it?

At the next comparison, kv-c has the session and kv-b has nothing. The trees see only a difference, so the session is copied back, alive again.

{{figure: session-back@comes-back}}

So the deleted row must stay until every copy has seen it. A deleted row kept for this is a **tombstone**: a row that says a key was deleted, kept for a while so every copy learns of the delete.

For how long? No fixed time is safe: a copy away or cut off for longer would still miss it. So a merge drops a tombstone only once both other copies have compared that range with this one since the delete. By then each holds the tombstone, or a newer version.

{{figure: session-back@marker}}

Merges also keep every tombstone at least {{marker_days}}, so a note handed back late still meets it. Where every copy stays up, that's when most go.

{{figure: marker-life}}

{{fig:marker-life}} follows kv-c away for {{away_days}}. Its ranges aren't compared meanwhile, so kv-b and kv-a keep the tombstone. Within {{repair_days}} of its return, so by {{away_marker_days}} after the delete, each range is compared and kv-c learns of it. Only then can the tombstone go.

A delete carries a mark, like any write. When it meets a write it never saw, sessions and settings let the delete win, so a refresh can't undo a logout. Carts keep both, as in step 6.

An expired session becomes a tombstone at its next merge, under the same rule. Dropping it outright could let an older copy with a later expiry come back.

The cost is disk: deleted data stays at least {{marker_days}}, and longer while a copy is away. A node dead for good is removed by an operator, and the node that takes its ranges compares in its place. That completes the design.

## The final design {#final}

Here's the whole store.

{{figure: map}}

Two flows run through it. The first is one save on a normal day, end to end.

{{figure: flow-save}}

1. Maya's laptop adds a lamp. The cart service puts cart:maya with the context from its last get.
2. The library hashes the key, finds the copies on the ring, and sends the put to kv-b in East.
3. kv-b gives the version its mark, appends it to its log, syncs, and adds it to its table in memory.
4. It sends the version to kv-a in West and kv-c in Central, which do the same.
5. kv-a answers first. Two copies now have the version on disk.
6. kv-b confirms to the cart service, without waiting for kv-c.

The second is one read.

{{figure: flow-read}}

1. Maya's phone opens her cart. The library sends the get to kv-c in Central.
2. kv-c reads its table in memory and its files, skipping files whose filter rules the key out.
3. It asks kv-b in East for its versions too.
4. kv-b answers with every version it holds.
5. kv-c compares the marks, and returns the newest version with its context.
6. If one copy was behind, kv-c sends it the newer version.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the push comes: how many copies answer, the cut, and the versions. One way to use 45 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: what's stored, the data centres, what a cut must allow |
| 5 | Steps 1 to 3: one server, the ring, a copy in each data centre |
| 15 | Steps 4 to 6: two of three, stand-ins, versions with marks |
| 10 | Steps 7 to 9: the log, sorted files and merging |
| 10 | Steps 10 and 11: trees of hashes and deletes |

Don't open with arithmetic. Do each sum where it decides something: one copy against a node, nodes for disk against traffic, each node's write rate.

Expect a push on one of these, each answered in Go deeper.

- A write times out. Was it saved?
- Two writes go through one node from the same read. What happens?
- Central is cut off for six hours. How does it catch up?
- Who decides a node is down?
- How do you add a node?
- Can a caller save only if nobody changed the value?

What each level of seniority should show:

{{levels}}

## Recap {#recap}

We started with one server and let each failure break it. Each fix is on the final map.

1. Too much data: a ring of points, many per node.
2. A node fails: a copy in each data centre.
3. The next reader: two of three confirm, and a read asks two.
4. A cut: stand-ins keep writes with notes, and hand them back.
5. Two changes during a cut: marks on every version, and a merge.
6. A power cut: a synced log before "saved".
7. A table that fills, then files that pile up: sorted files that never change, merged into levels.
8. A stand-in that dies: each pair of copies compares trees of hashes.
9. A delete coming back: tombstones kept until every copy has compared since the delete.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### A write that times out {#retries}

The cart service puts the cart, and no answer comes. Maybe the write failed, or maybe two copies have it and only the answer got lost. A timeout means unknown.

So the service retries with the same context. If the first write landed, the retry makes a second version with its own mark, and the next get returns two that look alike.

To prevent that, the caller gives each write an **idempotency key**: an id the caller gives a write, so a retried write is applied once. A node already holding that id answers "saved" again and keeps nothing new. If the retry reached another node, the store joins the two into one version and combines their marks. Otherwise a later write that saw only one would leave the other behind.

### Two writes through one node {#same-node}

Say there's no cut. Maya's laptop and phone both read kv-b 1, and both write through kv-b.

{{figure: same-node}}

With only a count per node, the second write would replace the first by its higher count. The lamp would vanish with no cut at all. So each version keeps its own mark apart from what its writer had seen: the rug is kv-b 3, saw kv-b 1. It hasn't seen kv-b 2, so both are kept.

A node's count is one counter for all its keys, kept on disk, and it never goes back. Otherwise a key deleted and written again could reuse kv-b 1, and an old context that saw kv-b 1 would wrongly cover it. A node rebuilt from empty takes a new name for the same reason. Our example's small counts only keep it short.

Marks grow with every node that writes a key, but most keys see few nodes. Past a limit, say ten marks, the oldest are trimmed. That can only make the store keep two versions it could have told apart, never drop one.

### Central cut off for six hours {#long-cut}

Notes beside two real copies last at most {{hint_window_h}}, so they can't fill a disk. After that, East and West take no new notes for Central. kv-d's note of the rug, one of its two disks, stays until it's handed back.

{{figure: long-cut}}

After six hours, nearly every leaf in Central's trees differs, so the copies skip the walk down. They swap a plain list of every key's version hash, {{list_bytes}} for a node, and send only the keys that differ.

The lists are quick. The missed writes then stream into each Central node for about {{long_cut_stream_h}}, at a capped rate so callers keep their share of the link. Meanwhile Central's copies lag behind. Reads still find new writes through their second copy, but one more failure in East or West would show stale values.

### Who decides a node is down {#who-is-down}

Each node decides for itself. A coordinator that gets no answer from a copy within a timeout, a few times a normal reply, treats it as down for that write and uses a stand-in.

Nodes also pass what they know about the rest to a few others each second. That's **gossip**: nodes passing what they know about each other to a few others, again and again. Within seconds, every node hears that kv-c has stopped answering.

Being down changes only where requests go; kv-c keeps its place on the ring. Only an operator removes a dead node, and its ranges pass to the next nodes clockwise.

### Adding a node {#join}

An operator adds kv-g to East. It takes points on the ring, and with them a few ranges from every East node.

{{figure: join}}

It takes writes for its ranges at once, while the old owners stream it their data at a capped rate. Until the switch, the old three still confirm writes and answer reads; kv-g's copy is extra. Once its trees agree with the old owners', it takes reads, and the old owner drops the ranges.

### Save only if nobody changed it {#if-unchanged}

Some callers want to save only if nobody changed the value since they read it. Two of three can't promise that. Two writers can both read the old version, then save through different pairs, and both saves are confirmed.

That needs one order of writes for the key, agreed by a majority of its copies. That's **consensus**: a protocol by which a majority of copies agree on one order of writes, such as Paxos or Raft.

It costs an extra round trip on each write, and writes stop on the side of a cut without a majority. So it suits settings, which already refuse writes when cut off, not carts.

### What gives way first {#growing}

Merging gives way first. Each byte is written {{leveled_amp}} on its way down, which is **write amplification**: how many times the disk writes each byte a caller sends.

A peak lasting all day would write a whole disk {{drive_writes}} a day. Besides write-heavy drives, two levers help: more nodes, or merging files of a size one range at a time, which writes less and needs free room for one range only.

Next come the link between data centres during repair, then a key read far more than others, whose three copies take all its reads. A cache in front, a fast store that keeps answers ready, can take that load, but only for kinds that accept a slightly old value.

A region on another continent can't wait for two of three on every write. Each region keeps its own copies, and versions from two regions are merged by their marks.
