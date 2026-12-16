## The question {#question}

Companies keep their files with us: videos, backups, data sets. Each file is an object, stored under a name and fetched by that name later. Other products depend on it, so a lost object or a wrong byte must never happen, even when whole racks or zones fail. Design the store.

{{figure: question}}

We'll follow one file the whole way. Mira works at Larkspur, a small film studio. She uploads a video called rushes/beach/take-a.mov. Later a disk holding it dies, and then a whole zone goes dark for an afternoon.

Here's one problem to keep in mind. We'll keep three copies of Mira's video. Is that enough to keep our promise, and if not, what would you change? Step 7 answers it with arithmetic.

## What we're building {#scope}

Ask before you design. These answers shape every step.

| You ask | They say |
|---|---|
| How much is stored, and how big are the objects? | About {{objects}}, holding {{data_bytes}}, with {{new_bytes_day}} more each day. Most are small; backups run up to {{max_object_bytes}}. |
| What do companies do with them? | Upload, download whole or by range, delete, and list by prefix. At peak, about {{peak_gets}}, {{peak_puts}} and {{peak_lists}}. |
| What failures must it survive? | Disks, machines and racks failing every day, and a whole zone going dark. Wrong bytes count as a loss. |
| What does "durable" mean, as a number? | {{target_nines}}: the chance of keeping any one object through a year is 99.999…%, with that many nines in all. |
| Must the next read after an upload see it? | Yes, at once. The same for an overwrite, a delete and a list. |
| How are names used? | Like paths with slashes. A list asks for the names under a prefix. Names that go on past the next slash come back as one folder entry. A long list comes in pages, a capped batch of names per call. |
| How many zones? Do companies share machines? | One region with three zones. Companies share the hardware, but none may see another's data. |
| Can an object be changed in place? | No. An object is replaced whole. |

A zone is one or more buildings with their own power and network. A fire or a cut cable takes out one zone, not the others. A region is a few zones close together.

So we're building a store of objects by name: put, get, delete and list. Two promises sit under it. **Durability** is the chance that a stored object is still there, unchanged, after a year; ours is {{target_nines}}. **Read-after-write consistency** means that once a write is confirmed, every later read and list sees it.

We're not building copies in other regions, colder and cheaper storage, editing in place, or billing.

## The numbers that matter {#numbers}

Five numbers decide this design. Each comes back in the step it shapes.

- The bytes alone, one copy each, fill {{plain_disks}}: {{data_bytes}} on disks filled to {{disk_fill}}.
- Each object has a record of about {{record_bytes}}. Together the records come to {{meta_bytes}}.
- About {{afr}} of disks die in a year: the **annual failure rate**. Once we keep three copies, about {{copy_failures_day}} die.
- The promise, as a count: over all our objects, it allows {{loss_budget}} lost.
- The largest object, {{max_object_bytes}}, takes {{one_stream_h}} over one connection.

## Step 1: Store and fetch a file by name {#one-server}

Start with the simplest design that stores, fetches, deletes and lists Larkspur's files by name.

> Think first: What's the simplest thing that stores Mira's video under its name and gives it back?

One server with one disk. An upload of rushes/beach/take-a.mov writes a file at that path. A download reads the file back, a delete removes it, and a list reads the folder.

That's four calls, sent over the web:

```text
PUT    /larkspur/rushes/beach/take-a.mov    store these bytes under this name
GET    /larkspur/rushes/beach/take-a.mov    give the bytes back
DELETE /larkspur/rushes/beach/take-a.mov    remove it
GET    /larkspur?prefix=rushes/             list the names under rushes/
```

The first part of each path, larkspur, is a **bucket**: a company's named space of objects. Two companies can each keep a file called reports/today.csv, one in each bucket.

A database table, one row per file, suits a few small files. But it isn't made for rows the size of a backup, and it still lives on one machine.

The weakness is plain. When the one disk dies, everything is gone. It couldn't hold our data anyway: {{data_bytes}} needs {{plain_disks}}, before a single copy.

## Step 2: Keep the names apart from the bytes {#records-apart}

The bytes need {{plain_disks}}, so they'll sit on thousands of machines. A get of Mira's video has to find the right one.

> Think first: The bytes are spread over thousands of disks. How does a get of Mira's video find the disk that holds it?

One way is to hash the name. A hash turns a name into a number, the same number every time. Divide it by the count of nodes, and the remainder picks a node: one machine full of disks. {{fig:layers}} shows where that goes wrong.

{{figure: layers@by-hash}}

Add a fifth node, and the remainder changes for most names, so their bytes must move. Consistent hashing, which places names and nodes around a ring, moves far fewer. Either way, a huge file lands whole on whichever node its name picks, full or not. We can't choose where any file goes.

So keep two stores. Storage nodes hold the bytes. A records store holds one small record per object: its name, its size, and where its bytes are. Data about data like this is **metadata**.

Front ends are the servers every request reaches first. A get goes to a front end, which reads the record, then fetches the bytes from the node it names. A list reads only records.

{{figure: layers@by-record}}

With the record saying where the bytes are, new bytes can go on any node with room. They can move later by changing only the record. For now, a record names a storage node and a file on it.

A record is about {{record_bytes}}, tiny beside a video, but there's one per object. Together they come to {{meta_bytes}}, read by every request. One machine can neither hold nor serve them.

## Step 3: Split the records in name order {#sorted-shards}

The records come to {{meta_bytes}}. Every request at peak reads one, and lists read many, so they have to be split across machines.

> Think first: The records need thousands of shards. How do we split them so a list of one folder stays cheap?

Each slice is a shard: a share of the records on its own machines. A shard holds up to {{shard_bytes}}, so we need {{shards}}. Which records go together?

Hashing the name spreads records evenly. But look at a list of rushes/beach/ in {{fig:name-order}}. Its names hash all over, so the list must ask every shard.

{{figure: name-order@hashed}}

Instead, sort the records by bucket id, a number each bucket gets when it's made, then by name. Cut the sorted line into ranges, one range per shard. That's **range partitioning**: splitting sorted keys into ranges, each range on its own machines.

{{figure: name-order@ranges}}

A small range map says where each range starts. It lives on a few replicas of its own, and every front end keeps a copy. A shard that reaches {{shard_bytes}} splits in two, so a front end's copy can go out of date. The shard it asks then refuses a name outside its range, and the front end refreshes.

Names under one folder now sit together, so a list of rushes/beach/ is one short run on one shard. Here's a list of rushes/, in {{fig:listing}}. Our pages hold up to {{page_keys}}; this one holds two, to stay small.

{{figure: listing}}

1. Start at the first name at or after rushes/, and read forward.
2. A name with another slash after the prefix belongs to a folder. The three beach names fold into one entry, rushes/beach/, and the scan jumps past the rest of that folder.
3. The page is full after rushes/dock/. It returns that entry as the place to carry on from.
4. The next page starts after every name under rushes/dock/. It returns rushes/notes.txt, and stops at stills/, the first name past the prefix.

One shard per bucket wouldn't do: the biggest bucket holds {{big_bucket}}.

Load is no problem: a shard sees {{shard_load}} on average, against {{shard_ops}} it can take.

The weak spot is names written in rising order, such as a log named by the second. They all land on the last shard of that prefix, and splitting doesn't help. So one shard's {{shard_ops}} is that writer's ceiling. Past it, the writer starts each name with a few varied letters, so its writes spread over many shards.

Each shard is still one copy, and so is each file on each disk. A disk dies, and its objects are gone.

## Step 4: Keep every file through a dead disk or a dark zone {#three-copies}

Once we keep copies, we'll run tens of thousands of disks, and about {{copy_failures_day}} die. A whole zone may also go dark for an afternoon.

> Think first: A disk dies every day, and zone C may go dark. How many copies, and where?

Copies are the answer, and where they sit matters as much as how many. Things fail together in groups: a disk, a machine, a rack of machines sharing power and a network switch, a zone. Each group is a **failure domain**: a set of things one fault can take down together.

| Option | Verdict |
|---|---|
| Three copies in one zone | Breaks: a dark zone makes all three unreadable, and a lost zone loses them |
| Two copies, in zones A and C | Breaks: while C is dark, one dead disk in A leaves objects with no copy to read. They're unreadable until C returns, and gone if it never does |
| Three copies, one in each zone, each on its own rack | Our pick |

{{fig:zones}} shows the video's three copies.

{{figure: zones@copies}}

A placement service picks the three disks. It's a small service, itself kept on several machines, that knows every disk's zone, rack and free space.

The records need copies too. Each shard keeps three replicas, one in each zone. A replica is a full copy of the shard, kept up to date, and a dead one is rebuilt from the other two.

> Know first: three replicas agree through a majority. One replica is the leader: it puts each change in order and sends it to the other two. A change is done once two of the three hold it. Any two majorities share a replica, and only a replica holding every done change can be elected leader, so none is ever lost.

Now zone C goes dark.

{{figure: zones@dark}}

Two copies of the bytes and two replicas of each shard remain, so everything still reads and writes. New uploads put their third copy on another rack in a lit zone, and repair moves it to C when C returns. For now, any replica of a shard may answer a read.

All this triples the disk: {{raw_copies}} on {{copy_disks}}. And copies on dead disks must be rebuilt. First, though, the upload itself. In what order do the copies and the record get written?

## Step 5: Confirm an upload only once it's safe {#bytes-first}

Mira's connection drops halfway through take-a.mov. Someone else then reads that name. What do they get?

> Think first: At what moment does Mira's video exist, and when can we tell her it's done?

It depends on the order of the writes. {{fig:put}} writes the record first, to reserve the name, then the bytes. If the upload drops halfway, a reader finds the name and gets a broken file.

{{figure: put@record-first}}

So write the bytes first, and the record last.

{{figure: put@bytes-first}}

1. The front end streams the bytes to three storage nodes, one in each zone.
2. Each node writes them and syncs: it waits until the disk says they're stored, not just held in memory.
3. The front end writes the record, and the shard commits it on two of three replicas.
4. That commit is the moment the object exists. Then Mira hears "done".

If the upload drops before step 4, no record exists, so no reader sees it. Its bytes sit unused until a cleaner, a background job that frees unused space, removes them.

Saying "done" sooner loses data: the one disk holding a copy, or the front end, can die before the rest land.

Bytes can also arrive wrong. A bit flips in a network card, or a disk writes garbage. So every byte is checked by a **checksum**: a short number computed from some bytes, which changes if any byte changes.

Mira's app sends a checksum of the whole file. The front end computes the same sum as the bytes stream through, and writes the record only if the two match. It also cuts the bytes into small blocks, each with a checksum of its own. Every node checks each block as it writes, and again on each read.

A get reads the record, then the bytes from the nearest copy. The node checks each block, and so does the front end before passing it on. A bad block is read from another copy instead, and the bad one is flagged for repair. The whole file's checksum goes back with the bytes, for Mira's app to check at the end.

If one node fails mid-upload, the upload is written again on healthy nodes, as step 6 shows, and Mira just waits a little longer. If the front end itself dies, her app gets an error and sends the file again.

An overwrite is a new record pointing at new bytes; old bytes never change. A delete swaps the record for a small delete marker, tidied away later. If two uploads to one name race, the later commit wins.

An app that cares adds a condition: only if the record's version, a new id on every write, is still this one. The shard's leader checks it as it commits.

Safety costs a few milliseconds: three syncs in three zones and one commit. And each record still names the disks that hold its copies, while a disk dies every day.

## Step 6: Rebuild a dead disk without touching the records {#extent-map}

A full disk holds bytes of {{objects_per_disk}}. When it dies, its files are rebuilt on other disks, and every one of their records names the dead disk.

> Think first: A disk holding millions of objects dies, and its bytes are rebuilt on other disks. What should have to change?

Rewriting those records isn't many writes: over a day of dead disks, about {{record_rewrites}} across all shards. Finding them is the trouble. Records are sorted by name, not by disk, so we'd read them all or keep a second index. And each rewrite races with uploads to the same name.

{{figure: dead-disk@by-disk}}

So add a level in between. Storage nodes append objects one after another into big shared files. Each is an **extent**, closed at {{extent_bytes}}: after that, nothing more is added.

A record says only extent, offset and length, as {{fig:extent}} shows. The offset is how far into the extent the bytes start. A file that spans extents keeps a short list of them.

{{figure: extent}}

A second map says which disks hold each extent. It has one row per extent, {{extent_count}}, far fewer than the records. The placement service keeps this extent map, and notices when a disk stops answering.

{{figure: dead-disk@by-extent}}

When a disk dies, its {{extents_per_disk}} are rebuilt elsewhere, and only their rows in the extent map change. No record is written, as {{fig:dead-disk}} shows.

With many front ends uploading at once, who decides where bytes go? One of each extent's three copies hands out the offsets. The front end then streams the bytes to all three, as in step 5.

If a copy fails while the extent is open, the extent is closed at the last byte all three hold. Uploads in flight go again into a fresh extent, and the old one is repaired like a dead disk's.

There's a bonus. The bytes at an extent and offset never change, since objects are never edited in place. So front ends keep a cache, a fast store of popular bytes, keyed by extent and offset. It can never go stale, and it answers {{cache_hit}} of downloads.

The price is one more lookup per get. Front ends cache the map rows they use, and refresh one when a node says it no longer holds that extent. Losing the map would lose every object, so it's kept like the records: in shards, three replicas each, and backed up.

Until a dead disk's extents are rebuilt, they're a copy short. How long does that take?

## Step 7: Shorten the time a file is a copy short {#fast-repair}

Now the problem from the start. Is three copies enough?

> Think first: A full disk dies. How long are its extents a copy short, and what decides that?

Data is lost only when every copy of an extent dies before the first is rebuilt. So what matters is the **repair window**: the time from a disk's death until its data has all its copies again.

The simple plan rebuilds a dead disk onto one spare, an empty disk kept ready. The placement service waits {{detect_min}} to call the disk dead, in case it's only restarting. Then the spare writes the dead disk's {{disk_used}}.

At {{disk_mb}}, the window comes to {{window_slow_h}}.

What does that cost? An extent dies only if both its other copies die inside the window too. Each has a small chance, so the two chances multiply.

Over a year of dead disks and their objects, three copies lose about {{lost_slow}}. The promise allows {{loss_budget}}.

{{figure: loss@spare}}

So three copies with slow repair aren't enough. A faster spare barely helps: one disk writes only so fast. A fourth copy works, losing {{four_copy_lost}}, but it costs another full copy of disk.

Our pick is to shorten the window. Don't pair disks, with each disk's copies on the same few partners.

Instead the placement service puts each extent's copies on disks chosen apart. One disk's extents then have their other copies all over the fleet. When it dies, thousands of disks each rebuild about one of its extents at once, in {{extent_rebuild_s}}.

{{figure: rebuild}}

The window shrinks to {{window_copy_min}}, most of it the wait to call the disk dead. Loss falls to {{lost_fast}}, far inside the promise.

{{figure: loss@spread}}

Loss grows with the window raised to the copies left. Two are left after a death, so a tenth of the window means a hundredth of the loss. That answers the problem from the start: three copies are enough if repair is fast. A fourth copy costs disk; faster repair costs no extra disk.

Waiting longer to call a disk dead, say {{late_detect_h}}, would skip more restarts. But loss grows with the window's square, to {{lost_late}}: still inside the promise, but half of it spent.

Extents with the fewest copies left go first. A whole rack or zone that goes silent at once isn't called dead right away. That's far likelier a switch or a power cut, and rebuilding a zone would move a third of everything.

Repair waits up to {{domain_wait_h}}, rebuilding only extents that lose another copy meanwhile. After that, it rebuilds the lot.

Fast repair leans on the network. Rebuilding a disk that quickly moves about {{repair_rate}} between zones, over links and disks that companies' reads use too. So repair is capped at what they can spare. Even ten times slower, it adds minutes to the window, not hours.

So three copies keep the promise, at three times the disk, as long as disks fail apart. Spreading copies over racks and zones is what keeps them apart.

## Step 8: Keep the same safety on less disk {#coded-pieces}

Copies keep the promise, but they need {{copy_disks}}. Can we survive a dark zone and a dead disk on less?

> Think first: Copies keep the promise, at three times the disk. Is there a cheaper way to survive a dark zone and one more disk?

Start small, with {{fig:check-piece}}. Two data pieces hold 5 and 3. A third piece, a check piece, holds their sum, 8.

{{figure: check-piece}}

Lose the 5, and 8 minus 3 gives it back. Lose any one of the three, and the other two rebuild it. Two copies would survive one loss too, at twice the disk. The check piece does it for half again.

Real codes do the same with more pieces and cleverer sums. This is **erasure coding**: cutting data into pieces plus check pieces, so any enough of them rebuild the rest.

Ours works like this. Once an extent closes, cut it into nine data pieces, and compute six check pieces from them. Any nine of the fifteen rebuild the rest. Put five in each zone, each on its own rack, as {{fig:coding}} shows.

{{figure: coding@pieces}}

Now zone C goes dark. Ten pieces are left, and one more dead disk leaves nine: still whole.

{{figure: coding@dark}}

The split matters. Six data and three check pieces leave exactly six when a zone is dark, so one more dead disk makes the extent unreadable. Coding inside one zone is worse: a dark zone takes the whole extent.

The data pieces stay plain bytes, so a healthy read is one disk, as before. Open extents stay as three copies until they close, and those copies are freed only after the pieces are written and read back.

{{figure: disk-count}}

Mostly this buys disk: {{raw_coded}} on {{disks}}, a big drop from three copies.

About {{failures_day}} still die, and fast repair covers them. Loss falls too: losing an extent now takes seven of its fifteen disks dying within the same half hour.

Why not two copies, now that repair is fast? With the same fast repair, two copies lose about {{two_copy_lost}}. And a dark zone would leave them one copy.

Coding isn't free. Rebuilding one piece reads nine, most of them from other zones. And while a zone is dark, a third of reads want a piece in that zone, and rebuild it from nine others. The rest read one disk, so a download costs {{degraded_amp}} on average.

The byte cache answers most downloads first, leaving {{disk_reads}} for the disks. So each lit disk runs at {{outage_share}} of what it can: busy, but within it.

The bytes are settled. But the records still have three replicas, and so far any of them may answer a read.

## Step 9: Read back what was just written {#leader-reads}

Mira overwrites reports/today.csv and reads it straight back. Her read reaches a replica that hasn't applied the new record yet. She gets yesterday's numbers.

> Think first: Mira overwrites a file and reads it straight back. Which replica must answer, and how does it know it's right?

The overwrite committed on two of three replicas. The third was still catching up when her read reached it, as {{fig:overwrite}} shows. We promised the next read would see the write.

{{figure: overwrite@lag}}

So every read of a record goes to its shard's leader. The leader puts every change in order, so it has every committed one.

{{figure: overwrite@leader}}

But a leader cut off from the others may not know it's been replaced. The other two could choose a new leader and commit new changes, while the old one answers with stale records.

So a leader holds a **leader lease**: a stretch of time in which no other replica may become leader. The lease lasts {{lease_s}}, and the others renew it while they hear from the leader. A leader answers only while its lease holds. A cut-off leader's lease runs out before anyone else can take over, as {{fig:lease}} shows.

{{figure: lease}}

That needs clocks that run at nearly the same speed; Go deeper shows how the lease allows for drift.

Lists read the same records, so a new name or a delete shows at once. The byte cache can't serve the old file either, since it's keyed by extent and offset, not by name.

Asking a majority on every read also works, but it costs a round trip across zones each time.

When a leader dies, its shard pauses until the lease runs out, up to {{lease_s}}. Reads and writes to that shard wait, then go on. A very busy shard can also let replicas answer. Each asks the leader how far it has committed and catches up first; one ask covers all the reads waiting.

Every upload so far is one request. Larkspur's nightly backup is {{max_object_bytes}}.

## Step 10: Upload a huge backup in parts {#parts}

Each night, Larkspur uploads its backup, backups/archive.tar, at the largest size we allow. One connection takes {{one_stream_h}}, and a drop starts it again from the beginning.

> Think first: The backup takes over a day on one connection, and the link drops. How does it get in?

Retrying the whole upload throws away up to a day per drop. A stream that resumes costs little on a drop, but one connection is still too slow.

So send it in numbered parts, many at once. That's a **multipart upload**: a big file sent as numbered parts, then finished in one step.

1. Larkspur's backup job starts an upload and gets its id. Nothing is visible yet.
2. It sends numbered parts, {{parallel_parts}} at once, through any front end. Each part has its own checksum and is stored like a small upload, with a row of its own. A failed part is sent again alone.
3. To finish, the job sends the list of parts and their checksums. The shard checks each, then writes one record whose bytes are the parts' bytes, in order.

{{figure: upload}}

No byte is copied. Joining the parts into one new file would work too, but it copies the whole backup again. Since no front end sees the whole file, the record keeps a checksum made from the parts' checksums.

{{figure: upload-time}}

In parts, the backup takes {{parallel_h}}.

An upload may have at most {{max_parts}}, so the largest file needs parts of at least {{min_part_bytes}}.

That many parts is too long a list for one record. So the list sits in rows of its own beside the name, on the same shard, which never splits between them. The finish is one write on one shard: the backup appears whole or not at all.

Forgotten uploads hold disk, though. An upload not finished within a set time, such as a week, is abandoned and its parts freed.

Larkspur's backup now sits on disks every company shares. What keeps it from anyone else?

## Step 11: Keep each company's data apart {#tenants}

Larkspur's files sit on the same disks and shards as every other company's. None may see another's.

> Think first: Larkspur shares every disk with other companies. What stops another company reading its video?

Separate machines per company would sit half empty, and a small company's repair couldn't spread over the fleet. So share the machines, and check every request.

Every request is signed. That's **request signing**: the app proves who sent a request with a code made from the request and its company's secret key. A front end checks the signature first. Then it checks the bucket's rules: which account owns it, and who else may read or write it.

Every record's name starts with its bucket's id. A front end reads only the range of the bucket it has checked, so a request never reaches another company's records. Ids are never reused, so a bucket made again under an old name sees nothing of the old one.

{{figure: tenants}}

The checks happen at the front end, so storage nodes needn't know every rule.

A signed link is a web address that carries the same check, made ahead of time with an end time. Larkspur can hand one to a customer with no key, to fetch one file.

> Know first: envelope encryption locks data with a key of its own, then locks that key with another. Each object's bytes are encrypted with a fresh key from a secure random source. That key is stored locked by its bucket's key, and the bucket's key by a master key in a key service. A stolen disk shows nothing readable, and destroying a bucket's key wipes the bucket at once.

One key for everyone would be a mistake: one leak would open every company's data. The key service is kept in every zone and backed up, since a lost key loses its bucket.

The front end encrypts the bytes as they stream in, and decrypts them on the way out. The block checksums cover the stored, encrypted bytes, so nodes still check them without a key. The whole file's checksum covers the plain bytes.

The price is small. Each read needs its key unlocked, so front ends cache bucket keys briefly, and every request pays for one signature check.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. The first is Mira's video, from upload to done.

{{figure: flow-upload}}

1. Mira's app signs a put with the file's checksum, and sends it to a front end.
2. The front end checks the signature and larkspur's rules, and finds the shard from its cached ranges.
3. It encrypts the bytes and streams checksummed blocks to the open extent's three copies, one a zone. Each appends and syncs.
4. If the file's checksum matches, the shard's leader commits the record on two of three replicas.
5. Mira hears "done". The video exists from that commit.
6. Later the extent closes and is coded into fifteen pieces. Only the extent map changes.

The second is a download.

{{figure: flow-read}}

1. A front end checks the get's signature and the bucket's rules.
2. The shard's leader, holding its lease, returns the record.
3. The extent map, cached at the front end, says which disks hold the pieces.
4. The front end reads one data piece, checking each block.
5. It decrypts the bytes and sends them, with the file's checksum for the app.

The third is a disk dying.

{{figure: flow-disk}}

1. After {{detect_min}} of silence, the placement service calls the disk dead. A silent rack or zone is waited for, up to {{domain_wait_h}}.
2. Every extent with a piece on the disk is queued, fewest pieces left first.
3. Thousands of disks each rebuild a few pieces from nine others.
4. Each rebuilt piece changes one row of the extent map, and no record.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: where copies sit, how fast they're rebuilt, coding, and when an upload exists. Here's one way to use 50 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: sizes, failures, the promise as a number, read after write |
| 8 | Steps 1 to 3: one server, records apart from bytes, sorted shards |
| 12 | Steps 4 to 6: copies across zones, bytes first, extents and their map |
| 15 | Steps 7 and 8: the repair window, and coding |
| 10 | Steps 9 to 11: reads from the leader, parts, keeping companies apart |

Don't open with arithmetic. Do each sum where it decides something. Here that's the disks the bytes need, the size of the records, the disks that die each day, and the loss a year against the promise.

Expect a push on one of these. Each is answered under Go deeper.

- A bit rots on a disk nobody reads. When do you find out?
- Zone C is dark and a disk in zone A dies. What does a download do?
- Rebuilding one piece reads nine. What does that cost?
- A hundred thousand small uploads a second. Do you sync each one?
- How does deleted space come back?
- A leader is cut off with a second of lease left. Is its answer still right?
- How do you list a bucket of ten billion names?
- One company sends ten times its usual load. What protects the others?

What each seniority level should show:

{{levels}}

## Recap {#recap}

We followed one video from one server to the final design. Each fix lives somewhere on the final map.

1. One server: four calls and a bucket.
2. Thousands of disks: records apart from bytes, sorted and split into ranges.
3. A dead disk and a dark zone: three copies, one a zone, each on its own rack.
4. Half an upload: bytes first, checked, then the record.
5. A dead disk under millions of records: extents and an extent map.
6. Slow repair losing too much: every disk rebuilds a little at once.
7. Three times the disk: nine data and six check pieces, five a zone.
8. A stale read: the shard's leader answers, under a lease.
9. A huge backup: parts, finished in one write.
10. Shared disks: signed requests, bucket ranges, and a key per object.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Damage nobody has read yet {#hidden-damage}

A bit can rot on a disk nobody reads for months, while other pieces rot too. So every stored byte is read back and checked within {{scrub_days}}. That's **scrubbing**: reading every stored byte back on a schedule, to find damage early. It takes {{scrub_share}} of each disk's speed.

Doesn't hidden rot stretch the repair window to weeks? Barely. A rotted block is one missing piece in one extent, not a dead disk. A closed extent has six pieces to spare, and open copies are young, so rot rarely meets two more losses in one extent.

Failures that come together are the bigger risk: a bad batch of disks, a rack's power, a firmware update. So each rack mixes disks from different batches. A cleaner's bug could free live bytes in every zone at once, so freeing waits a day, and changes roll out one zone at a time.

The records must be safe too, since a lost record loses its object. Each shard's log of changes is copied to cold storage. And each run of bytes in an extent starts with a small header naming its bucket, name and version, so records can be rebuilt from the bytes.

### Zone C is dark, and a disk in zone A dies {#dark-zone}

Take an extent with five pieces in each zone. Zone C is dark, and a disk in zone A dies. Nine pieces are left, exactly enough.

{{figure: coding@one-more}}

A download of a piece in C, or on the dead disk, reads nine others and rebuilds it. Repair goes first to extents like this one, since one more loss would make them unreadable until C returns.

The cache matters here. If it went cold, say after many front ends restart, the lit disks would need {{cold_share}} of what they can do, and downloads would queue. So front ends restart a few at a time, and fill their cache before taking full traffic.

If zone C never returns, every extent has ten pieces left. Nothing is lost, but repair must rebuild a third of everything into the two lit zones.

### What repair costs, and where pieces sit {#repair-cost}

Rebuilding one piece reads nine, mostly from other zones. So repairing a dead disk sends nine times its bytes between zones.

A **local reconstruction code** cuts that. It adds extra check pieces, each over a small group of data pieces in one zone. A single lost piece, the common case, is rebuilt from its group without crossing zones. The other check pieces still cover rarer, bigger losses.

Spreading has a cost of its own. Before coding, it means many more sets of three disks hold all copies of some extent, so losses come more often, each smaller. Pairing disks would make a loss rarer, but bigger. Some stores limit the sets of disks an extent may use, trading slower repair for rarer losses.

### A hundred thousand small uploads a second {#small-uploads}

At peak, {{peak_puts}} arrive, most of them small. Each open extent takes at most what one disk can write in a stream. So we keep at least {{open_extents}} open, and in practice several times more, so no disk runs flat out.

Syncing each upload alone would mean {{copy_syncs}} on every copy, far more than a disk can do. So each node syncs a few milliseconds of uploads together, then answers them all. None is called done before its sync.

### Getting space back {#reclaim}

Deletes and overwrites leave holes in extents.

{{figure: reclaim}}

A cleaner finds extents that are mostly holes and copies their live bytes to a new extent. Then it moves each record to the new place, only if the record's version hasn't changed since it looked. An upload that overwrote the name in between keeps its own record. The old extent is freed a day later, so a mistaken delete can be undone.

Finding space nothing points at, and freeing it, is **garbage collection**. Bytes from failed uploads go the same way. The cleaner looks only in extents older than the longest an upload may run, and a part's row counts as a pointer. So an upload still in flight never loses its bytes.

### A leader cut off with a second of lease left {#failover}

{{figure: lease@cut}}

A leader cut off with a second of lease left still reads right. No new leader can exist until its lease runs out, so nothing can have committed without it. Its writes fail: it can't reach a second replica.

Clocks drift, so a lease of {{lease_s}} on one machine may run a little long on another. So a leader stops answering a little before its lease ends, and the others wait a little past it.

### Listing a bucket of ten billion names {#huge-lists}

The largest bucket holds {{big_bucket}}, whose records fill {{bucket_shards}}. A list of it walks shard after shard, a page at a time.

Each page returns a **continuation token**: the place it ended, sent back to start the next page. A page can come back short, or even empty, after a long run of delete markers not yet tidied away. So a client keeps asking until no token comes back.

For a company that wants every name, a daily file of the whole bucket is cheaper than millions of list calls.

### A company that sends ten times its usual load {#busy-tenants}

Each company has a rate cap at the front ends, so one company's burst is slowed before it reaches shared shards and disks. Shards and disks serve their queues fairly between companies, so one backlog can't starve another.

A viral video's bytes come almost all from the byte cache. Its record comes from one shard's leader, from memory, and past that leader's ceiling, replicas answer too, as step 9 showed.
