## The question {#question}

An online shop keeps each shopper's cart in a database. We write the engine inside it, the part that puts carts on the disk and finds them again.

Mia has tea in her cart. She adds milk, and sees a tick. A moment later the power fails. When the engine is back, her milk must be there.

{{figure: question}}

Tens of thousands of such changes arrive every second, while other shoppers want their carts back. Writing fast and reading fast pull against each other here, and a crash can come at any moment.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many writes arrive, and how big are they? | {{peak_writes}} at peak, each about {{record_bytes}}: a shopper's key and the whole cart. |
| What does "confirmed" promise? | If the client got its answer, the write survives the engine crashing or the power failing a moment later. |
| Which keys are read? | Mostly carts changed in the last minutes. But any cart can be asked for, and many shoppers have none yet. |
| Do keys get overwritten and deleted? | All the time. A cart is saved again with each change, and deleted when its owner pays. |
| What if the whole disk is lost? | The database above keeps copies on other machines. You write the engine on one machine. |

A **key** is the name a value is stored under. Here the key is the shopper, and the value is the whole cart.

So the engine saves a key's value, reads it and deletes it. It never loses a confirmed write or delete. It takes back the space of old values. And after a crash it starts again by itself, in about ten seconds or less.

It must also be quick. In normal running, a write is confirmed within 10 milliseconds. A cart changed in the last minutes is nearly always read from memory, and any other cart takes about one disk read.

We're not building copies on other machines, or splitting keys across machines. The database above does both. We also leave out queries, and changing several keys as one transaction.

## The numbers that matter {#numbers}

Three sizes decide this design.

- {{peak_writes}} at peak decide how many writes must share one trip to the disk, in step 3.
- {{live_keys}} decide that memory can't hold an entry for every key, in step 5.
- {{live_bytes}} of live carts decide that we can't rewrite everything each time we tidy up, in step 10.

The rate of writes, the number of carts and the size of one are assumptions. So are the speeds of the disk. Every other number is worked out from them.

{{all-numbers}}

## Step 1: Write each change at the end of a file {#append}

Mia adds milk. The engine must save her cart, and find it again when she opens the page.

> Think first: What's the least work an engine can do to save one small change to a cart?

The simplest engine is one file that only grows. Each change becomes one line at its end, with the key and the whole new value. Nothing already written is touched. This is an **append-only log**.

{{figure: log-lines}}

In {{fig:log-lines}}, Mia has two lines: tea, then tea and milk. The last line for a key wins. So a read starts at the end of the file, and goes back until it meets the key.

We could instead give each cart its own place in the file, and change it there. That works at a cost. A disk writes whole pages, fixed pieces of thousands of bytes. Each small cart would rewrite one, and the next shopper's is somewhere else.

Lines added at the end go to the disk together, in one run.

The cost is on the reading side. A read may go back through the whole file, and old values stay in it. We'll fix both. But one question is more urgent: when we answer "saved", where is Mia's line?

## Step 2: Confirm only what the disk holds {#safe-line}

Mia sees her tick, and the power fails. When the engine is back, her milk is gone, though the engine did write her line to the file.

> Think first: We wrote Mia's line to the file and answered "saved". The power fails. Why can her milk be gone?

Writing to a file isn't the same as reaching the disk. The operating system takes the line into its own memory, and writes it to the disk later. If only our engine crashes, that copy survives. If the power fails, it doesn't.

So the engine asks for a flush, with a call named **fsync**: put everything written so far on the disk, and say when it is done. Only then does the client get its answer.

{{figure: power-cut}}

{{fig:power-cut}} shows both orders. In the second, a power cut before the flush ends means Mia never saw a tick, and her app sends the change again.

Sending it again does no harm, because a line holds the whole cart. The app keeps one rule: it repeats a change until it is confirmed before it sends a newer one. Otherwise an old cart could land on top of a new one.

| Option | Verdict |
|---|---|
| Answer once the line is written to the file | Breaks: a power cut empties the operating system's memory |
| Answer now, and flush once a second | Breaks: up to a second of confirmed carts is lost |
| Flush, then answer | Our pick |

The cost is time. Every write now waits for the disk, and we assume one flush takes about {{flush_ms}}.

## Step 3: Let many writes share one flush {#share-flush}

One flush for each write allows {{flush_rate}}. We get {{peak_writes}}.

> Think first: One flush per write allows {{flush_rate}}, and {{peak_writes}} arrive. We may not answer before the flush. What now?

A flush puts everything written so far on the disk, whether that is one line or a hundred. So while one flush runs, the writes that arrive wait together. The next flush takes them all, and then all of them are confirmed.

{{figure: shared-flush}}

This is **group commit**. At peak, each flush carries about {{writes_per_flush}}. Nobody has to choose that size. The busier it gets, the more lines share a flush.

Mia's write in {{fig:shared-flush}} just misses a flush. It waits for that one to end, and then for its own. So its wait is about {{confirm_wait}} at the longest, and our limit is 10.

When the disk stalls, every write behind that flush is late. So 10 milliseconds is a promise for normal running, not for every write.

Several logs, each with its own flush, would also raise the limit. But each log allows only {{flush_rate}}, so we'd need dozens. A restart would then have to put all their lines back in order.

One log also gives us an order. Each line gets the next number, and that number says which of two writes is newer. We'll need that soon.

Writes are now safe and cheap. Reads still go back through the whole log.

## Step 4: Remember where each cart is {#remember-where}

Noor filled her cart last week, and comes back today. The log grows by {{log_per_day}} a day, so finding her line means reading back through a week of everyone's changes.

> Think first: Noor's last line is somewhere in days of log. How do we find it with one disk read?

Keep a map in memory, from each key to the place of its last line. This is a **hash index**. A hash is a sum that turns a key into a number, which says where in the map to look.

{{figure: key-places}}

A write adds its line, and then points its key at that line. A read looks up the key, goes to the place, and reads one line. That is one disk read, however long the log is.

For a store whose keys all fit in memory, this is a good design as it stands. It has two costs. Every key needs an entry in memory, even a cart nobody has opened for months. And after a restart the map is gone, so the whole log must be read to build it again.

## Step 5: Sort the file, so a small index is enough {#sorted-file}

With {{live_keys}}, that map takes {{index_bytes}}: about {{index_entry}} for each key and its place. The machine has {{memory_bytes}}.

> Think first: An entry for every key takes {{index_bytes}}, and we have {{memory_bytes}}. How could we find a key without an entry for it?

Suppose the lines in a file were sorted by key, and cut into blocks of {{block_bytes}}. Then the index needs only the first key of each block.

{{figure: block-index}}

{{fig:block-index}} has nine keys in three blocks, and an index of three entries: ana, mia and sam. To find noor, take the last entry that doesn't come after her, which is mia. If noor is in this file at all, she is in mia's block. So read that one block, and look inside.

Now try leo, who isn't there. The last entry that doesn't come after leo is ana. We read ana's block and don't find him, so one read proves that he isn't in this file.

An unsorted file can't do this. There, knowing where mia is says nothing about noor.

{{figure: index-memory}}

{{fig:index-memory}} compares the two indexes. An entry for each block takes {{block_index_bytes}}, and a read is still one disk read. A sorted file like this, with its index at the end, is an **SSTable**, short for sorted string table.

| Option | Verdict |
|---|---|
| Keep the full map on the disk | Works at a cost: every write must then change an entry somewhere in the map, the scattered write that step 1 avoided |
| Keep only recent keys in the map | Breaks: a key that isn't there may be missing or just old, and only reading the whole log tells which |
| Sort the file, and index one key per block | Our pick |

The cost is that a sorted file has no room in the middle. Once written, it is never changed. But carts arrive in any order, zoe before ana, so we still need a way to make one.

## Step 6: Sort in memory, then write a file {#sort-in-memory}

Zoe's cart arrives, then Ana's. To put ana before zoe in a file, everything after ana would have to move.

> Think first: Carts arrive in any order, and a sorted file can't be changed. How do we get sorted files at all?

Moving things is cheap in memory. So once a line is flushed to the log, the engine also puts it in a table in memory that stays sorted as keys arrive. This is the **memtable**.

Only then is the write confirmed. So once Mia has her tick, her next read finds the new cart in memory.

{{figure: sort-and-write}}

{{fig:sort-and-write}} follows four lines. The log keeps them in the order they came. The memtable holds three keys, and mia has only her newest cart.

When its log reaches {{memtable_bytes}}, the memtable is frozen. We measure the log, not the table. A cart saved five times is one key in the table but five lines in the log, and a restart reads every line.

New writes go to a new memtable, with a new log. The frozen one is written to the disk from first key to last, in one run, as a sorted file. Once that file is flushed, the frozen table and its log can go.

Two memtables are the most we ever hold, so there are never more than two logs to read after a crash. If the open one is full before the frozen one is on the disk, writes wait. Writing one out takes our disk under a second, so that should be rare.

{{figure: read-order}}

A read now looks in several places, from newest to oldest, as {{fig:read-order}} shows. It stops at the first place that has the key, because nothing further down can be newer.

The cost is that each cart is written twice, once to the log and once in a sorted file. And the newest carts live in memory, which a crash empties.

## Step 7: Rebuild memory after a crash {#restart}

The power fails with Mia's milk in the memtable and in no sorted file. The engine must be back in seconds, with her milk.

> Think first: The power fails and the memtable is gone. Where are the carts that were only there, and how far can we trust the last line?

They are in the log. No read has looked there since step 6, and this is what we kept it for. On a start, the engine reads the logs that still exist, oldest first, and puts each line back in a memtable. Then it opens for work.

A log written before the change it protects is a **write-ahead log**, or WAL.

{{figure: replay}}

The power may have failed halfway through a line, as with zoe's in {{fig:replay}}. So each line carries a checksum, a short number worked out from its bytes. The engine stops at the first line whose bytes and checksum don't match, and drops it and anything after it.

If the disk keeps what it has flushed, that loses nothing confirmed. A line is only confirmed after its flush has ended, and this flush never ended. Zoe got no answer, so her app sends her change again.

Before it takes a new write, the engine cuts the log off after the last good line, and flushes that. If new lines went in behind the torn one, the next restart would stop there, and lose confirmed writes.

The crash may also have come while a frozen memtable was being written out. Its log is still there, since we delete a log only after its file is safe. The half-made file still has a temporary name, because a file gets its real name only when it's whole. So the engine throws it away, and makes it again.

The cost is that the engine answers no one until it has read the logs. Two full logs, read back at {{replay_rate}}, take about {{replay_time}}. Opening the sorted files takes a few seconds more. Longer logs would mean a longer restart.

## Step 8: Merge files, and drop old values {#merge}

Each full memtable leaves a sorted file behind, and nothing ever removes one. A day of writes can leave {{files_per_day}}. An old cart may be in any of them, and much of what they hold has been overwritten since.

> Think first: After a day there can be {{files_per_day}}, holding many old values, and none of them may be changed. What can we do?

In the background, take some files and merge them into one. They are all sorted, so one pass is enough: look at the first key of each, write the smallest, and move on. When two files hold the same key, keep the newer value and drop the older. This is **compaction**.

{{figure: zipper}}

In {{fig:zipper}}, six lines go in and four come out. Rice alone and tea alone are gone, because a newer file had a newer cart.

Reads go on using the old files until the merged one is ready. Then the old ones are deleted. Reads have fewer places to look, and the space comes back.

We could go into the old files and blank out old values instead. That is a small scattered write for each one, and just as many files to look in.

The cost is that carts that didn't change are read and written again, to stay sorted beside the ones that did. And a merge drops an old cart only when it meets a newer line for the same key. A cart that was deleted has no newer line yet.

## Step 9: Delete a cart by writing a marker {#delete}

Mia pays, and we take her cart out of the memtable. She opens the shop again and sees tea and milk. The read didn't find her in memory, went on to an older file, and found them there.

> Think first: Mia pays and we delete her cart. An older sorted file still says tea and milk, and we can't change it. What do we do?

Write the delete down like any other change. It is a line that says `mia = deleted`, and it goes the same way: the log, the flush, the memtable, a sorted file. A read that meets it stops, and answers "no cart". This marker is a **tombstone**.

{{figure: deleted-cart}}

A merge treats the marker as the newest value for mia, so it drops the older carts beneath it. The marker itself is harder to drop, as the last part of {{fig:deleted-cart}} shows. Three files are on the disk. The newest has the marker, the middle one has no mia, and the oldest still has her cart.

Merge the newest two and drop the marker, and the next read finds tea and milk in the oldest file. So this merge must keep it. A marker can go only when no older file could still hold its key. Here, that is when the merge takes in the oldest file too.

So for a while, deleting a cart takes more space, not less. If data must be gone by a deadline, such as a privacy request, the engine also merges files that hold old markers on a timer.

## Step 10: Merge a small part at a time {#levels}

So far we haven't said which files to merge. Suppose each new file is merged into one big file. That rewrites all {{live_bytes}}, which takes {{merge_all_time}}. At peak, the next file is there after {{memtable_fill}}.

> Think first: Merging everything takes {{merge_all_time}}, and at peak a new file comes every {{memtable_fill}}. How can we merge less at a time?

Keep the files in levels, each {{level_growth}} bigger than the one above it. New files land on top, and they overlap, since each one holds keys from ana to zoe. Once there are four of them, we merge them all into level 1. That caps the top at four, as long as merging keeps up.

In level 1 and below, every level is cut into small files by key range: one file holds ana to lea, the next mia to omar. No two files of one level overlap. When such a level is full, take one of its files, and merge it into only the files below that share its keys.

{{figure: level-merge}}

In {{fig:level-merge}}, the file from mia to omar shares keys with two files of level 2: leo to mia, and noor to pia. Those three are merged, and written back as new files of level 2. The rest of the level isn't touched.

A read now looks in at most {{files_per_read}}: four new ones, then one in each of three levels. Old values take little space too. When the last level is full, the levels above it hold about a tenth as much, so at most about a tenth is old.

A table in memory above levels of sorted files is a **log-structured merge tree**, or LSM tree. It is the usual name for this whole design.

| Option | Verdict |
|---|---|
| Merge every new file into one big file | Breaks: the next file arrives long before the merge ends |
| Wait for several files of about the same size, then merge those | Works at a cost: less rewriting, but more files to look in, and old values can take as much space as the live ones, or more |
| Levels, merged one key range at a time | Our pick: more rewriting, for few places to read and little wasted space |

The cost is rewriting. The level below is ten times bigger, so a file that moves down overlaps about ten files there. All of them are written again with it, about eleven files for one. The figure shows only two below, to stay small.

That happens for each of the two lower levels. Add the log, the new file and the merge into level 1, and each byte is written {{rewrite_times}} at worst. At peak that is {{background_rate}}, and we assume the disk takes {{disk_write}}.

{{figure: merge-load}}

{{fig:merge-load}} puts the two ways of merging beside the disk. The disk is fast enough for levels. Merges also read about as much as they write, and that still leaves most of the disk's reading speed for shoppers.

The disk also needs space: for the live carts, about a tenth more of old values, two logs, and the files that merges are writing. Each merge takes a small part, so it never needs a second copy of everything.

Whether all that writing wears the disk out too soon is another question, and "Merging less often" in Go deeper answers it.

## Step 11: Keep most reads off the disk {#skip-files}

Many shoppers have no cart yet. To say so, a read looks in up to {{files_per_read}}, and each look can be a disk read that finds nothing.

> Think first: Many shoppers have no cart. How can a read learn that without a disk read in each of {{files_per_read}}?

The index can't tell us. It names the block a key would be in, not whether the key is there. So give each file a small filter, kept in memory, that answers one question: could this key be here?

The filter is a row of bits, all off at first. When the file is written, each of its keys turns on a few of them. A hash of the key, as in step 4, picks which. This is a **Bloom filter**.

{{figure: filter-bits}}

{{fig:filter-bits}} is a toy filter, only twelve bits long. Ana turns on bits 1 and 4, and mia 6 and 9.

Now ask about noor, whose bits are 4 and 8. If noor were in the file, bit 8 would be on. It's off, so she isn't there, and we skip the file.

Zoe's bits are 1 and 9. Both are on, though zoe isn't in the file. That false alarm costs one wasted disk read. So "no" is always right, and "maybe" is sometimes wrong.

The real filters use ten bits for each key, {{filter_bytes}} in all. They still say "maybe" for about {{filter_miss}} of the files that don't have the key.

That leaves reads for a cart that does exist. Most of them want one changed minutes ago, and at peak the memtable holds less than a minute of changes. So the rest of the memory is a **cache**, which keeps copies of what was used lately. Here, it keeps blocks of the sorted files.

A block goes in when a read brings it from the disk. It also goes in when it's written into a new file, or into level 1 or 2, where recent carts are. Otherwise the first read of each new cart would go to the disk.

{{figure: memory-bars}}

After the memtables, the indexes and the filters, {{cache_bytes}} is left for the cache. The new files and levels 1 and 2 are {{upper_bytes}} together, as {{fig:memory-bars}} shows, so nearly every cart changed in the last minutes is read from memory. And a cached block is never out of date, since a file never changes.

A much bigger memtable would also keep recent carts in memory. But a restart reads all of it back from the log, so ten seconds would become minutes.

The cost is that the cache starts empty after a restart, so the first minutes are slower.

## Step 12: Swap merged files in one move {#swap-files}

One worry is left. Every merge deletes files, and the power can fail halfway through that.

File 7 says mia is deleted, and file 4 still has her tea and milk. A merge into file 9 drops both. The engine deletes file 7, and the power fails before it deletes file 4. After the restart, Mia's cart is back.

> Think first: A merge replaces files 4 and 7 with file 9. The power can fail between any two deletes. How does a restart know which files to believe?

It can't, if it trusts every file it finds. So keep a small log of its own that lists the files that count, the level of each, and the logs still needed. This is the **manifest**.

{{figure: half-swap}}

A merge now ends in this order:

1. It writes its new files, and flushes each one and its name. A name is stored in the folder, apart from the file. Without its own flush, a power cut could leave the bytes on the disk and no file with that name.
2. It adds one line to the manifest, "add 9, drop 4 and 7", and flushes that.
3. It deletes the old files.

The second step is the switch. Until that line is on the disk, the old files count. After it, only the new one does. Now try a crash at each point.

| The power fails | After the restart |
|---|---|
| Before the line | Files 4 and 7 count, and 9 is deleted as unlisted. File 7 says mia is deleted |
| Halfway through the line | Its checksum fails, so it's as if the line was never written. The engine cuts it off, as in step 7 |
| After the line | Only 9 counts. If file 4 is still there, it's deleted as unlisted |

Mia has no cart in any of the three.

Deleting the oldest file first would save this cart. But a merge often makes several new files, and the power can fail when only some are finished. Without the list, nothing on the disk would say so.

Writing out a memtable ends the same way, with "add this file, drop its log".

A new log must be listed too. When a memtable is frozen, the engine makes the next log, flushes it and its name, and adds it to the manifest. Only then does it confirm a write in that log. Otherwise a restart could delete a log full of confirmed carts.

The manifest grows with every line, so now and then the engine writes a fresh, short one. It switches by renaming one tiny file that says which manifest to use, and a rename happens whole or not at all.

The cost is one more small flush for each merge, each memtable written out and each new log. Those are far rarer than the log's own flushes, so it costs almost nothing.

## The final design {#final}

Here's the whole engine.

{{figure: map}}

Three flows run through it. The first is one write.

{{figure: flow-write}}

Freezing, writing out and merging all happen after Mia has her tick, in the background.

The second is a read that has to go to the disk, for an old cart.

{{figure: flow-read}}

A cart changed a minute ago is found sooner, in the memtable or in the cache.

The third is a start after a power cut.

{{figure: flow-restart}}

The two waits add up to about {{start_time}}, inside the ten we promised.

A crash empties memory, and everything in it can be made again from the disk.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: what "confirmed" means, how a read stays short, and what a crash can break. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how many writes, what "confirmed" promises, which keys are read |
| 10 | Steps 1 to 3: a log, a flush before the answer, many writes in each flush |
| 12 | Steps 4 to 7: a map that doesn't fit, sorted files, a table in memory, the restart |
| 13 | Steps 8 to 11: merging, deletes, levels, filters and the cache |
| 5 | Step 12: a crash in the middle of a merge |

Expect a push on one of these. Each is answered under Go deeper.

- Why not change each cart in place, as most databases do?
- How much more than the data do you write, and will the disk last?
- What happens when merging can't keep up?
- Can reads and writes use the table in memory at the same time?
- What if the flush itself fails?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one file that only grows. Each part is there because something simpler broke.

1. Lost carts: flush before the answer, and let many writes share a flush.
2. Slow reads: an index. Too big an index: sort the file, and keep one entry for each block.
3. Carts in any order: sort them in memory, and keep the log for a crash.
4. Too many files: merge them, a small part at a time, in levels.
5. Deleted carts that come back: a marker, kept until nothing older can hold the key.
6. Reads that find nothing, and recent carts: filters, and a cache of blocks.
7. A crash in the middle of a merge: one line in a list decides which files count.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Why not a B-tree? {#change-in-place}

Most databases keep their data in a **B-tree**: a sorted tree of pages on the disk, each changed in place. Every key has one home, so a read has one place to look.

A write has to find the key's page, change it, and write the whole page back. Our carts are {{record_bytes}}, and a common page is {{page_bytes}}.

{{figure: page-rewrite}}

In {{fig:page-rewrite}} the two aren't far apart. At peak, a B-tree would write {{page_rate}} of pages, and a log beside them. Ours writes {{background_rate}} at worst. The disk could take either.

The difference is in how the bytes arrive. Our merges write long runs. A B-tree writes tens of thousands of small pages a second, all over the disk. Most of them aren't in memory, so it must read each one before changing it.

Pick a B-tree when reads far outnumber writes, when most reads are over ranges of keys, or when every answer must take about the same time. It has no merging in the background to get in the way.

We have many small writes and mostly recent reads, so we pick the LSM tree.

### Merging less often {#fewer-rewrites}

Flash disks wear out with writing. We assume ours is rated for {{rated_per_day}}, every day of its life. We'd write {{written_per_day}} at worst, and wear it out in less than half the time.

So measure first. Compare the bytes the disk writes with the bytes clients send. The real ratio is usually lower. A cart saved five times in a few seconds is five lines in the log, but only one in the sorted file.

If it's still too high, merge by size. Wait for {{tier_files}} of about the same size, and merge them into one of the next size. This is tiered compaction, and ours is leveled compaction.

{{figure: two-ways-to-merge}}

| | By level | By size |
|---|---|---|
| Each byte is written | {{rewrite_times}} at worst | about {{tier_rewrites}} |
| Written in a day | {{written_per_day}} at worst | {{tier_per_day}} |
| Places a read looks | {{files_per_read}} at most | up to four files in each of {{tiers}} |
| Space for old values | about a tenth | as much as the live carts, or more |

Many engines mix the two: by size while files are small, and by level only into the last level, where nearly all the data is. For us, that writes each byte about {{mix_rewrites}} at worst, or {{mix_per_day}}, which is inside the rating. It costs more files to look in, and more space for old values, than levels alone.

If the measured number passes the rating, we'd switch to the mix, or buy a disk rated for more.

### When merging falls behind {#falling-behind}

A long peak, or a slow disk, can bring new files faster than merges take them away. They pile up on top, where they all overlap. Every read has more places to look, and the filters let through more false alarms.

{{figure: pile-up}}

The engine has to push back before reads suffer much. At {{slow_files}}, it holds each write for a moment longer, so they arrive a little slower. At {{hold_files}}, it holds all of them until a merge finishes. It does the same when a lower level is far over its size.

Clients see slower confirms, and then timeouts. Nothing confirmed is lost, since a held write was never confirmed.

Merges also compete with flushes and reads for the disk. So give them a cap, well above the {{background_rate}} they need at peak and below the {{disk_write}} the disk can take. Watch the number of new files, the bytes waiting to be merged, and the slowest one in a hundred confirms. The first two rise long before clients notice.

### Reading the memtable while it is written {#memtable-access}

Every write changes the memtable, and every read looks in it first. If each had to wait for the other, one lock would slow the whole engine.

So the memtable is often a **skip list**: a sorted chain, with express lanes above it that stop at only some of the keys.

{{figure: skip-list}}

To find noor in {{fig:skip-list}}, start in the top lane at ana and hop to mia. That lane ends there, so go down. In the next lane, zoe is too far, so go down again, and one more hop reaches noor. With a million keys, a search takes a few dozen hops.

One thread adds all the writes of a flush, in their order. It finishes the new entry first, with its own arrows set. Then it points the entry before it at the new one, in one step. A read that passes sees the chain with the new entry or without it, so reads take no lock.

Freezing is one step too. The engine makes a new empty table, and points writes at that. Reads look in both. The frozen table's memory is given back once its file is listed and the last read has left it.

### When the disk itself lies {#bad-disk}

A flush can return an error. Trying again looks sensible, and it is dangerous. Some operating systems drop the lines they couldn't write, so the second flush has nothing to do and says it went well.

So after a failed flush, the engine confirms nothing more. It stops, and tells the database above, which carries on from a copy on another machine.

Months later, a disk can also return wrong bytes. So each block of a sorted file has a checksum of its own, checked on every read. A bad block gives an error, never a wrong cart, and the database reads from another copy.

That machine's sorted files are cut in other places, so the bad file can't simply be copied over. The database copies that range of keys again, or rebuilds this whole copy.

A bad line in the log needs more care, since step 7 simply drops a torn end. So each line also carries the number of its flush, and a flush starts only after the last one has ended.

If lines of a later flush follow the bad line, it was once safe on the disk, and may have been confirmed. That is damage, not a torn end. So is a bad line in any log but the newest, because an old log is only left once its last flush has ended.

The engine then refuses to open, and its data is copied from another machine.

One case still slips through. If a confirmed line in the very last flush goes bad, it looks just like a torn end, and is dropped. One machine can't tell. So after a crash, the database above compares the newest carts with another copy.

### A long read while files change {#long-reads}

A backup reads every cart, and takes many minutes. Carts change and files are merged all that time. The backup should still see the data as it stood at one moment.

Write numbers make that possible. The backup starts at write number 100, and ignores every line with a higher number. That view, the data as of one write number, is a **snapshot**.

{{figure: as-of-read}}

In {{fig:as-of-read}}, Mia pays at number 120, while the backup runs. A merge would normally drop her cart and keep the marker. Now it has to keep both, because the backup may still ask for the cart. The memtable does the same: while a snapshot needs an older value, a new one is added beside it.

A merged file can't be deleted under a reader either. The engine counts the reads that use each file, and deletes a dropped file when its count reaches zero.

The risk is a read that someone forgot to close. Old values and old files then stay for as long as it does, and the disk fills. So give every snapshot a time limit, and watch the age of the oldest one.

### Reading a range of keys {#key-ranges}

Suppose support wants every cart from mia to noor. The keys in between may be in any memtable, any new file and every level.

Put a cursor, a marker for a place in a sorted list, at mia in each of them. Take the smallest key under any cursor, and move that one on. When several hold the same key, the newest value wins. It's the merge from step 8, but its output goes to the reader instead of a file.

The filters are no help here. They answer about one key, not about a range. So a range read touches every level, and costs more than reading one key.

A range full of delete markers is worse. If a thousand shoppers in a row have paid, the read steps over a thousand markers to find one cart. So count the markers in each file as it's written, and merge the files with the most of them early.
