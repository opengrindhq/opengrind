## The question {#question}

Ines edits a film in our cloud storage. Her film isn't stored as one big file. It's cut into chunks, and a record in a database lists which chunks make up each version of it. Chunks don't change once they're stored.

Version 1 is chunks A, B and C. She changes the ending, so version 2 is A, B and D. The new version reuses A and B, and only D is uploaded. Then she deletes version 1. Another upload died halfway, and left chunk E behind.

Some chunks in our store are now garbage: nobody can reach them, and they still take up disk. Design the system that finds them and deletes them, and never deletes one a customer still needs.

{{figure: question}}

Keep one problem in mind. We look at a chunk at midnight, and no version lists it. An hour later we delete it. What could have changed in between?

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What does the storage look like today? | A database holds a record for each file version, with the ids of its chunks. The chunks sit in a separate store, three copies of each. |
| Can two versions share a chunk? | Yes, within one account. A new version or a copy reuses the chunks that didn't change. Two accounts never share one. |
| What makes a chunk garbage? | Its last version was deleted, or it came from an upload that never finished. |
| Which mistake is worse, deleting too much or too little? | Too much, by far. When in doubt, keep it. |
| How soon must the space come back? | Within two weeks is fine. |
| Can the database be restored to an earlier time? | Yes, to any moment in the last {{restore_days}}. |

The fourth answer decides most of the design. A cleaner that misses some garbage wastes a little disk. A cleaner that deletes one chunk too many loses a customer's file for good.

So we're building a cleaner that finds unused chunks and deletes them within two weeks. It can stop anywhere, start again and still be right. It can show when and why it deleted any chunk. And customers' reads and saves don't get slower while it works.

We're not building the chunk store itself, or how it repairs its copies. We also leave out a bin where customers can undo a delete.

## The numbers that matter {#numbers}

These are assumptions to agree with the interviewer. Three of them decide something.

- The store holds {{chunks}}. That's too many to ask about one at a time.
- The live database can spare about {{spare_lookups}} for us. More than that, and customers would notice.
- On a usual day, {{garbage_day}} turn into garbage. Knowing what's usual lets us spot a night that isn't.

{{all-numbers}}

## Step 1: Delete what no version uses {#one-loop}

Ines deleted version 1. Its chunk C takes up space that nobody uses, and so does E, left by an upload that died. Start with the simplest thing that removes both.

> Think first: Ines deletes version 1, which is A, B and C. Version 2 is A, B and D. What may we delete, and how do we find it?

Use a loop. It walks through every chunk in the store, and asks the database whether any version lists it. If one does, the chunk stays. If none does, it's deleted.

```text
for each chunk in the store:
    if no version in the database lists it:
        delete it
```

A version listing a chunk is a **reference** to it. A and B have one from version 2, so they stay, though version 1 is gone. C and E have none, so they go, as {{fig:who-uses}} shows.

{{figure: who-uses@versions}}

Deleting version 1's chunks along with it would be wrong. Version 2 still uses A and B, and her film would no longer open.

The loop starts from the store, not from the version that was deleted. Version 1 could have led us to C. But E's upload died before any version was saved. So no version ever listed E, and no deleted version leads to it.

The cost is one question to the live database for every chunk we hold. And a delete is final the moment it happens. The loop also has a worse fault. It can't tell E from an upload that has just started.

## Step 2: Leave an unfinished upload alone {#unfinished-upload}

At 2:00 Ines uploads chunk F of a new film. At 2:03 the loop reaches F, finds no version that lists it, and deletes it. At 2:05 the upload finishes and her new version is saved. It lists F, which is gone.

> Think first: F has no version yet, because Ines is still uploading. How can the cleaner tell F from E?

{{figure: new-chunk@no-wait}}

Chunks go up first, and the version that lists them is saved last. So a new chunk with no reference may be garbage, or it may be needed in five minutes. Only time tells them apart.

But how long should we wait? If the cleaner skips chunks under an hour old, an upload that takes a day still loses its first chunks. No wait is long enough while an upload may take forever. So the upload needs a deadline too.

Every upload has a record in the database, with its start time and the ids of its chunks. It has {{upload_days}} to be saved, by the database's clock. After that, the database refuses the save.

The cleaner then judges only chunks that were over {{min_age_days}} old when its run started. By then, a chunk with no reference has missed its chance to get one from its own upload.

{{figure: new-chunk@deadline}}

This wait is a **grace period**. It's a day longer than the deadline, because two clocks are involved. The store stamps a chunk's age, and the database times the upload. If the store's clock runs ahead, a chunk looks older than it is. A day covers that with plenty to spare.

| Option | Verdict |
|---|---|
| Save the version first, then upload its chunks | Works at a cost: every reader must handle a version whose chunks may never arrive |
| Skip young chunks, with no deadline on uploads | Breaks: a slow upload outlasts any wait |
| A deadline on uploads, and a longer wait for the cleaner | Our pick |

The cost is that E stays for at least {{min_age_days}}. And an upload that can't finish in {{upload_days}} has to start again.

The loop is now right about new uploads. It still asks about every chunk, one at a time.

## Step 3: Check billions of chunks in one night {#two-lists}

The live database can spare about {{spare_lookups}} for us. At one question a chunk, a single pass over the store takes {{scan_days}}. More workers don't help, since they'd all ask the same database.

> Think first: One question a chunk would take {{scan_days}}. How else can we find which of {{chunks}} have no version?

Stop asking, and compare two lists. The first holds the id of every chunk that some version lists. The second holds every chunk the store really has. The storage servers write that one out themselves.

Sort both lists by id, and walk down them together.

{{figure: side-by-side}}

A and B are on both lists, so keep them. Then the versions' list says D while the store's says C. C comes before D, so no version lists C, and it's garbage.

D matches. Now the versions' list is finished and the store still has E, so E is garbage too.

There are three outcomes:

- **On both lists:** in use. Keep it.
- **Only in the store:** garbage, if it's old enough.
- **Only on the versions' list:** a chunk we've lost. Say version 2 lists D, and the store has no D. That raises an alarm.

This is **mark-and-sweep**: mark what's used, then sweep up the rest.

The first list comes from a **replica**, a second copy of the database that keeps itself up to date. Customers don't use this one, so reading all of it slows nobody down. For the second list, each disk writes out about {{disk_list_bytes}} of ids. It reads them in one go, which a disk does in seconds.

Together the lists are {{list_bytes}}, too much for one machine to sort in a night. But every chunk's id starts with its account. So we cut both lists into {{slices}} at the same places, and each slice can be compared alone.

With {{compare_workers}}, the whole job takes about {{compare_minutes}}.

| Option | Verdict |
|---|---|
| Ask the database about each chunk | Breaks: {{scan_days}} for one pass |
| Keep a count of uses on every chunk | Works at a cost: every save and delete changes a count for each chunk, and one missed change stays wrong for good |
| Compare two sorted lists every night | Our pick |

The cost is that our answer is a few hours old when we act on it. And reading the first list takes a while. Customers don't stop while we read.

## Step 4: Don't miss a file that moves {#one-moment}

We read the versions a folder at a time, in name order. At 1:00 we read the folder "archive", which is empty. At 1:20 Ines copies her film there from "work", and at 1:30 she deletes the original. At 2:00 we read "work". No film there either.

> Think first: We read one folder at 1:00 and another at 2:00. In between, Ines copies her film from the second to the first and deletes the original. What do we see?

{{figure: copy-and-delete@one-by-one}}

Her film existed the whole time, and we saw it nowhere. So A, B and D look like garbage.

Each thing we read was true when we read it. Put together, they describe a moment that never was. Reading faster makes this rarer. It can still happen, because even a short read has room for a copy and a delete.

So read everything as it stood at one moment. Many databases can do this, because they keep old values for a while. Ask for all versions as of midnight, and changes made after midnight don't show. That's a **consistent snapshot**.

{{figure: copy-and-delete@midnight}}

At midnight her film was in "work". So A, B and D are in use, whatever she did at 1:20.

The replica does this work, so customers don't feel it. Once it has every change up to midnight, it writes the snapshot to files. The comparers, as we'll call the workers from step 3, read those files.

Two details keep it honest:

- **Accounts that move.** The database is split over many machines, each called a **shard**, and almost every account lives on one. An account that moved between two shards' midnights could be missed by both. So no account moves until every shard has its snapshot.
- **The order of the lists.** The store writes its list after the snapshot is taken. So if a version lists a chunk and the store doesn't, the chunk really is missing. A chunk's age is measured at that same midnight, not when the store writes its list.

The cost is that the replica must keep every old value until the snapshot is written. And the snapshot is right only about midnight. We delete hours later.

## Step 5: Make sure garbage stays garbage {#old-laptop}

The midnight snapshot says no version lists C, and it's right. At 0:30 Ines opens an old laptop that still has version 1 on it. She likes that ending after all, so the laptop saves version 3: A, B and C. At 2:00 we delete C. Version 3 is broken.

> Think first: The snapshot says C is unused, and it's right. At 0:30 an old laptop saves a version that lists C. How do we keep that from breaking her film?

{{figure: late-save}}

Checking C once more just before the delete only makes the gap smaller. A save can land just after the check.

Instead, make it impossible for garbage to come back. A save may list only two kinds of chunk:

1. Chunks from its own upload, named in that upload's record.
2. Chunks that some version of the account still lists right now.

The laptop's save finds A and B in version 2, so it may reuse them. No version lists C, so the laptop is told to send it again. Every uploaded chunk gets a new id, never used again, even when the bytes are the same. Step 8 shows why that matters. So C's bytes arrive as a new chunk, G. Version 3 is A, B and G.

{{figure: late-save-checked}}

The old C stays garbage, and deleting it hurts nobody.

{{figure: who-uses@third-version}}

One gap is left. Say a save finds B in version 2, and version 2 is deleted before the save finishes. For a moment, no version would list B. A snapshot taken right then would call it garbage.

So the save locks the versions it reuses from: until it's done, nobody can delete them. It checks them, and writes the new version. All of that is one transaction: a group of changes that happen together or not at all. A delete of version 2 then has to wait for the save. Or it comes first, and the save is refused.

Either way, a version lists B at every moment, or no save gets to use it.

Now the snapshot is enough. Take a chunk that was unused at midnight and over {{min_age_days}} old. It has no version to be reused from. And its own upload has passed its deadline. So no later save can list it.

A rule like this, one that holds at every moment, is an **invariant**. Here it says: an old chunk with no reference never gets one again.

| Option | Verdict |
|---|---|
| Take a fresh snapshot right before deleting | Breaks: a save can still land between the snapshot and the delete |
| Ask the live database about each chunk, under a lock that saves respect | Works at a cost: it's right, but it needs an index from every chunk to its versions, and a lock on every chunk a save lists |
| A save may reuse only chunks some version still lists | Our pick |

The cost is small. Now and then a customer uploads a chunk we still hold. And a delete may wait a moment for a save.

Customers can't bring C back now. We still can.

## Step 6: Survive a restored database {#way-back}

On Monday evening Ines deletes version 1, and that night we delete C. On Wednesday a bad release damages the records, so our team restores the database to Monday noon. Version 1 is back. It lists C, and C is gone.

> Think first: On Wednesday we restore the database to Monday noon, and version 1 is back. We deleted its chunk C on Monday night. How should the cleaner have worked?

A restore brings old versions back, so the bytes must outlive every restore we allow. Ours can go back {{restore_days}}.

So the cleaner doesn't delete C. It puts a trash flag on it in the store, and writes it on that night's trash list. Marking something now and removing it later is a **soft delete**.

The delete comes {{trash_days}} later, after a second look. The comparers check the old list against the newest snapshot. Only chunks that are still unused are deleted. Any that are in use again lose their flag.

{{figure: chunk-life}}

Until then, a read of a flagged chunk still works. It also raises an alarm, because it usually means we got something wrong.

Is {{trash_days}} enough? A restore can undo only a delete from the last {{restore_days}}. C was flagged after Ines deleted version 1, and it stays that long again. So C is still in the store when the restore begins, as {{fig:restored-week}} shows.

{{figure: restored-week}}

One danger is left. A program that's deleting could hang, wake up after the restore, and act on a second look made before it.

So every restore starts by stopping the deletes where they happen, at the storage servers. Each delete says which second look it rests on. From now on the servers refuse any look made before the restore, however late the delete arrives.

Deletes start again only after a new snapshot, and a new second look at every list that was waiting. That look finds version 1, and takes the flag off C.

Shorten the trash or lengthen the restores, and all this stops being true. The two settings must change together.

The cost is disk. In three copies, a week of garbage takes about {{trash_disk_bytes}}, or {{trash_share}} of the store.

The second look catches a restore. But it uses the same code as the first, so it repeats our own mistakes.

## Step 7: Stop a night that looks wrong {#strange-night}

A release moves the records of old versions into a second, cheaper table. Nobody tells the cleaner, so it doesn't read that table. That night, {{bad_run}} look newly unused. A usual night has {{garbage_day}}.

> Think first: Tonight's run says {{bad_run}} are garbage. A usual night has {{garbage_day}}. What should the cleaner do?

The trash won't save us here. The second look skips the same table. And the alarm rings only when somebody opens a flagged chunk. Few old versions are opened in any one week, so for most of these chunks it would never ring. In a week they'd be gone.

But the size of the night gives it away.

{{figure: night-size}}

So a run may not flag anything until it passes a check:

1. **Are its lists whole?** Every slice must hold as many rows as the database and the store say they sent. A list cut short makes used chunks look unused.
2. **Is the total normal?** Over {{run_limit}}, the whole run stops, nothing is flagged, and a person looks.

The check counts only chunks that are newly unused. A week of flagged chunks is still in the store, and they're unused too. The store's list says which ones are flagged already, so the check leaves them out.

Each slice is also held to its own usual size. Otherwise a small slice that's all wrong could hide in a normal total.

Why stop the whole run, and not flag the first {{run_limit}}? They come from the same wrong answer, so most of them are still in use.

The most harm one mistake can do is its **blast radius**. This limit caps what one night can flag. A mistake that stays under it can still flag a little every night. Step 10 looks for those.

The cost is that some honest nights stop too. When a big company closes its account, a person has to say yes. The night after a stop holds two nights of garbage, so that person also raises the limit once.

A run that passes is deleted a week later. And a delete can get no answer.

## Step 8: Retry a delete safely {#late-retry}

A week has passed, and C's second look is done. Now separate workers, the deleters, take each list that's due. One of them sends the delete for C, and hears nothing back.

> Think first: The deleter sends a delete and hears nothing back. What should it do, and what must be true for that to be safe?

The delete may have worked and lost its answer, or it may never have arrived. The deleter can't tell, so it has to send it again. That's only safe if the second delete can't hit something new.

Many stores name a chunk by a hash of its bytes, a short fingerprint. The same bytes get the same name. Say we had done that, and our first delete did work, so C is gone.

Now Ines's old laptop wakes up and sends the same bytes. They're stored as a new chunk, also named C. Then our second delete arrives and removes it.

{{figure: silent-delete}}

Step 5 already protects us from this. Every upload gets a new id, even for the same bytes. The laptop's chunk is G, so "delete C" can only ever mean the old C. If C is already gone, that counts as done.

{{figure: silent-delete-new-id}}

An operation you can repeat with the same result is **idempotent**. That helps with other failures too:

- **A deleter dies.** It leaves its slice of the list half done. Another deleter starts that slice from the top. The chunks already gone cost almost nothing.
- **A storage server is down.** Two copies go, and the third server never answers. The deleter moves on, and leaves a flagged copy behind.

When that server is back, the store's list shows the copy, but no waiting trash list holds it. So the comparers have one more rule: a flagged, unused chunk that's on no waiting list goes on tonight's. Its week starts again, and the limit from step 7 doesn't count it.

The same rule finds flags left by a run that died before it wrote its list.

For each chunk whose three copies are gone, the deleter writes a line in the delete log: its id, the two snapshots that found it unused, and when it went. That answers "who deleted this, and why?"

The cost is that the same bytes sent twice are stored twice, under two ids.

A delete can now be sent any number of times. That also makes it easy to send too many at once.

## Step 9: Let customers' reads go first {#customers-first}

A big company closes its account. A week later, {{big_leaver}} come due on one night.

> Think first: Tonight {{big_leaver}} come due at once. What stops the deletes from slowing down customers' reads?

A busy disk already serves {{read_peak}} for customers, and it can do about {{disk_ops}}.

Our {{deleters}} can send {{deleter_rate}} each, and every delete goes to three copies. At full speed, that adds {{burst_per_disk}} to every disk.

{{figure: disk-share@full}}

That's more than the disk can do, so customers' reads start to wait.

Nobody is in a hurry for these deletes. So each storage server gives the cleaner a small allowance: {{disk_allowance}} for each disk. It also watches how long its own customers' reads take. When they slow down, it takes no deletes at all. It answers "later", and the deleter tries again after a wait.

{{figure: disk-share@allowance}}

Holding work back like this is **throttling**. The storage server decides, because only it knows how busy its disks are.

| Option | Verdict |
|---|---|
| Delete only at night | Works at a cost: our customers live in every time zone, so some disk is always busy |
| One fixed limit for all the deleters together | Works at a cost: it can't see that one disk is busy while others are idle |
| An allowance on each disk, cut when reads slow down | Our pick |

At that pace a night like this takes {{big_hours}}, still within the day. And the deleters take turns between slices. So the company's chunks don't hold up everyone else's.

The cost is that in a busy week, the trash grows. So we watch the age of the oldest list still waiting.

Everything runs by itself now. How would we know if it was wrong?

## Step 10: Prove nothing needed was deleted {#second-opinion}

A new feature saves a project as a template, and lists its chunks in a new table. Ines makes a template of her film, then deletes the film. Only the template lists A, B and D now. The cleaner doesn't know that templates exist, so it flags all three. It's far too few to trip the limit.

> Think first: Templates list their chunks in a table the cleaner has never heard of. How could we find out before the chunks are deleted?

Running the comparison a third time won't help. It would skip the same table and agree with itself. We need a second answer, found in a different way.

So a separate program, the checker, starts from the customer's side. For each trash list, it picks {{checked_accounts}} at random from the accounts on it. Then it walks through everything the app itself would show each customer, using the app's own code. None of the chunks it needs may be on that list.

{{figure: two-ways-to-look}}

Say Ines's account is picked. The app shows her template, so the checker needs A, B and D, and finds all three on the list.

It takes that night's flags off. It also stops all flagging and deleting, until a person has taught the cleaner about the new table. Otherwise the next night would flag them again.

The checker must not keep its own list of what an account can hold. It would forget templates just as the cleaner did. It asks the app.

It also reads the live database, not the replica. If the replica had quietly lost some rows, the cleaner would believe it every night. A checker reading the same copy would agree.

A list is deleted only after it passes. If the checker is down, nothing is deleted. Comparing two answers that should agree is **reconciliation**.

How good is the sample? A mistake that touches {{bug_share}} of the accounts on a list gets past it with a chance of about {{miss_chance}}. Go deeper shows the sum.

A smaller mistake can still get past. So each new feature that keeps chunks also adds a test account. It makes a template, say, and then deletes the film, so only the template holds the chunks. The checker opens those accounts every time.

The opposite mistake is quieter. A cleaner that has stopped, or misses garbage, breaks no file, so nobody complains. So we watch two ages: how long since the last finished run, and how long the oldest unused chunk has waited. If a run is a day late, or a chunk has waited over two weeks, someone is called.

The cost is a second program to keep, and {{checker_lookups}} for every list. At the {{spare_lookups}} the live database can spare, they take about {{checker_minutes}}. A sample lowers the risk. It doesn't remove it.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is one night's run.

{{figure: flow-night}}

The second follows chunk C, on a week when the old laptop stays shut.

{{figure: flow-chunk}}

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on what can delete the wrong chunk. That's what the interviewer will push on. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what makes a chunk garbage, which mistake is worse, how far back a restore goes |
| 8 | Steps 1 and 2: the loop, and the upload that isn't finished |
| 14 | Steps 3 to 5: two lists, one moment, and why garbage stays garbage |
| 10 | Steps 6 to 8: the trash, the limit, and a delete sent twice |
| 8 | Steps 9 and 10: customers' reads, and the checker |

Say early that the two mistakes aren't equal. Then ask at each step how this delete could hit the wrong chunk.

Expect a push on one of these. Each is answered under Go deeper.

- Why not keep a count on every chunk?
- Do you really read everything every night?
- What if any upload may reuse any chunk, even another account's?
- A worker dies in the middle of a slice. What happens?
- When does the disk really get its space back?

What each level should show:

{{levels}}

## Recap {#recap}

We started with a loop of three lines, and asked at each step how it could delete the wrong chunk.

1. An upload that isn't finished: a deadline for uploads, and a longer wait for the cleaner.
2. Billions of chunks: compare two sorted lists.
3. A film that moves while we read: read everything as of midnight.
4. An old laptop: a save may reuse only what's still in use.
5. A restored database: a week in the trash, then a second look.
6. Our own mistakes: a limit on each night, and a checker that starts from the customer.
7. A delete with no answer: ids that are never used again.
8. Too many deletes at once: each disk sets the pace.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Why not keep a count on every chunk? {#counts}

A count of uses on each chunk is tempting. A save adds one to each chunk it lists, a delete takes one off, and a chunk at zero is garbage. C would be found seconds after Ines deletes version 1.

The trouble is drift. If a server dies between saving a version and changing the counts, the count is wrong from then on.

{{figure: count-drift}}

In {{fig:count-drift}}, the count on A misses version 3. When version 2 goes, the count drops to zero and A is deleted, while version 3 still lists it.

Putting the count and the version in one transaction prevents that crash. It costs a write for every chunk of every save and delete, instead of one record. A bug can still get a count wrong, and nothing would ever put it right. And a count can't see bytes that have no record at all.

So a system with counts still needs the nightly comparison, to check them. After that, the counts only save a day.

### Freeing space sooner, or reading less each night {#sooner}

A dropped chunk like C waits up to a day for the next snapshot, then {{trash_days}} in the trash. That's {{free_days}} at most, plus some hours of work. What a dead upload leaves behind, like E, must also grow old enough first, so it waits {{orphan_free_days}}.

{{figure: waits}}

Both fit in the two weeks we promised. Checking a deleted version's chunks at once would save a day at most. The trash is the long part, and it can't get shorter unless restores do.

Do we have to read everything every night? No. On most nights we could check only what changed: the chunks of versions deleted that day, and of uploads whose deadline has passed. A full pass once a week finds whatever that misses. Each chunk still needs both looks, against snapshots {{trash_days}} apart.

We start with the full pass because it's simple, and because it takes only {{compare_minutes}}.

Some data must be erased at once, for a legal reason. Then don't wait for the disk. Encrypt each file with a key of its own, which all its versions and copies share. When the file must go, delete every version and copy of it, and then destroy the key. The bytes are still there, but nobody can read them.

Keep the keys outside the database, or a restore would bring one back. And don't use one key for a whole account. Destroying it would take every file the customer still uses, so it fits only when the whole account must go.

### When any upload may reuse any chunk {#shared-chunks}

Some systems name a chunk by a hash of its bytes, and store the same bytes only once for everyone. Then an upload may say "I have these bytes", and reuse a chunk that no version lists. The rule from step 5 is gone. Garbage can come back to life at any moment.

Another rule takes its place. Each chunk gets a state: live, or being deleted. Both sides change it in one atomic step, which nothing else can interrupt:

- A save claims the chunk, but only while it's live. The claim's time is kept with the state. If the chunk is being deleted, the save uploads the bytes again.
- The deleter changes live to being deleted, but only if the last claim is old enough.

Say a save claims the chunk at 23:59 and finishes at 0:01. The midnight snapshot doesn't show it, though the claim came first.

So a claim gets the same deadline as an upload: {{upload_days}} to be saved. The deleter goes ahead only if the last claim was made over {{min_age_days}} before the snapshot. By then, that save has either finished, and shows in the snapshot, or been refused.

Step 8's trouble is back too, because the same bytes get the same name. So each time those bytes are uploaded again, the chunk gets a new **generation number**, one higher than the last. A delete names the chunk and its generation. A late retry for the old one can't touch the new one.

The cost is that every save now writes to a record for each chunk it reuses. That record may sit on another shard, since the chunk isn't tied to one account.

There's a privacy cost too. Someone who guesses a file's bytes can learn whether we already hold them.

### Everything that counts as a use {#holders}

Versions aren't the only thing that keeps a chunk. A bin where customers undo a delete counts as a use. So does a legal hold: an order to keep an account's data, whatever its owner deletes. So does a template.

Keep one registry that names every table holding chunk ids. The snapshot reads exactly the tables in the registry. Once a night, a small job looks through the database's list of tables. If one has a column of chunk ids and isn't in the registry, the run doesn't start.

That would have caught both the second table in step 7 and the templates in step 10. It works only while chunk ids sit in a column we can recognise. So each table also has a test account, with chunks that only this table lists. The checker opens it every time.

### Slices, and a worker that dies {#slices}

A slice is a range of ids, and ids start with the account. So a plain range can be very uneven: one huge account fills a slice alone. We choose the cuts from last night's row counts, so each slice is about the same size. A huge account is cut in several places, by the rest of the id.

A few accounts are too big for one shard. Their shards must all read as of one shared time. Otherwise a film copied from one shard to another could be missed, as in step 4. A database that gives all its shards one clock can do this.

A worker takes a slice with a **lease**: a claim that runs out after a few minutes unless the worker renews it. If the worker dies, the lease runs out and another worker starts the slice again. It reads the same files, so it gets the same answer.

What if the first worker was only slow, and finishes later? It writes the same result for the same slice. We keep one result for each slice and night, so the second copy changes nothing.

### A restore, step by step {#restore}

Step 6 said that a restore stops the deletes first. The storage servers do that with a restore number, which goes up by one at every restore. Each snapshot carries the number of the database it was taken from. So does each second look made from it, and each delete.

{{figure: restore-order}}

1. Our team raises the number on every storage server. From now on, a delete with a lower number is refused.
2. They restore the database. Its replica is built again from it, under the new number.
3. The next snapshot is taken. The comparers look again at every list that's waiting.
4. C is in use again, through version 1. Its flag comes off.
5. Deletes that rest on the new look are let in.

Why not just tell the deleters to stop? One of them may have checked its list and then hung. It wakes up after the restore, and sends its deletes anyway. Only the server that does the deleting can turn those away.

People forget steps in an emergency, so the restore tool won't start until it has raised the number. It's kept outside the database, where a restore can't undo it. A storage server that was down asks for it before it takes any delete.

A restore also loses the versions saved since Monday noon. Their chunks are garbage now, and the next runs find them like any other.

### What a sample can prove {#sample-odds}

Say a mistake touches {{bug_share}} of the accounts on a list. So one account picked at random is almost surely fine. For the mistake to slip by, all of {{checked_accounts}} must be fine. Multiply the chance for one by itself, once for each account, and it falls to {{miss_chance}}.

{{figure: sample-miss}}

A smaller mistake is another matter. One that touches {{tiny_bug_share}} of the accounts is missed {{tiny_miss_chance}} of the time. So the sample is there for mistakes of some size.

We pick from the trash list, not from all accounts, because a mistake shows only where something was flagged.

The test accounts cover new features, however few people use them. That works only if nothing but the feature holds their chunks. If the film is still there too, its chunks are never flagged, and the checker sees nothing wrong.

### When the disk really gets its space back {#packed}

A store doesn't keep each chunk as its own file. It packs many into one big file, because billions of small files are slow to manage. So deleting C only leaves a hole.

{{figure: holes}}

To get the space back, the store copies the chunks that are left into a new file, and deletes the old one. That isn't worth doing for every hole. A common rule is to rewrite a file once a quarter of it is holes.

A lower share frees space sooner, and copies more. A higher one wastes more disk. This work comes out of the same allowance as the deletes in step 9, so customers' reads still go first.

It also changes what we promise. Within two weeks C is deleted, but its hole may wait longer. So we report the space freed on disk, not only the chunks deleted. If the two drift apart, rewriting has fallen behind.
