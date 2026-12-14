## The question {#question}

Design a file system for a cluster of ordinary machines. Thousands of batch jobs read and write very large files on it. A file reported as saved must never be lost, and a reader must never see a half-written file. Say how a file is split and placed, how the system finds each piece, how writes from many tasks are ordered, and how it keeps working when machines fail mid-job.

{{figure: question}}

We'll follow one nightly job all the way. Ines runs a sales job of {{job_tasks}}. Each task writes its own output file under /sales/tmp. Each also appends batches of the rows it rejects to one shared file, /sales/rejects.

When every task is done, the job gives /sales/tmp its final name, /sales/daily/dec-14. In the morning, a report job reads the outputs, and a fix-up job reads the rejects.

Here's one problem to keep in mind. Two of Ines's tasks, East and West, append to /sales/rejects. The part of the file they write to is kept on three machines: Ash, Birch and Cedar.

West's record reaches Ash and Birch. Then Cedar's machine dies before writing it, and West never hears back.

{{figure: west-record@setup}}

What does the file hold afterwards? Step 9 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How much is stored, in how many files? | About {{data_bytes}}, in {{files}}. Each day adds {{growth_bytes_day}} and {{growth_files_day}}. Most files are hundreds of megabytes or more, with a long tail of small ones. |
| How are files written? Can a file change in place? | A task writes a file once, start to end, then closes it. Nobody changes bytes in the middle. |
| Do several tasks write to one file? | Yes. Shared outputs and logs take records from up to {{job_tasks}} at once. The order between tasks doesn't matter. |
| What does saved mean, and what may a reader see? | Once a close or an append returns, those bytes survive any machine dying. A reader never gets a half-written file, or part of a record. |
| How busy is it at peak? | About {{tasks}} run at once. Each reads {{task_read_mb}}, and together they write {{peak_write_gb}}. |
| What are the machines like? | Ordinary machines with {{disks_per_machine}} each. They stand in racks: cabinets of a few dozen machines that share one network switch. Disks and machines die every week, and now and then a whole rack goes dark. Tasks run on the same machines. |
| Do jobs rely on renames? | Yes. A job writes under a temporary name, then renames it into place. A slow task is sometimes run twice, and both runs write. |
| How fast must one read be? | Bytes per second across the cluster matter, not how fast one small read returns. |

So we're building a file system that creates, lists, renames and deletes files and directories. A task writes a file from start to end, and the file appears whole when it's closed. Many tasks append records to one file at once. Thousands of tasks read big files at the speed of their disks. And every saved byte survives a dead disk, machine or rack.

We're not building changes in the middle of a file, fast access to tiny files, or a second cluster in another building. Who may read what gets a short note under Go deeper.

## Step 1: Keep every file on one server {#one-server}

Ines's tasks write their output, and the morning report job reads it back. Start with the simplest thing that does that.

> Think first: What's the simplest thing that lets Ines's tasks write files and the report job read them?

One file server, a machine full of disks, holds every file. Tasks open, write, close and read over the network. Directories and renames are the server's own file system, so renaming /sales/tmp is one step. For a small team, this is the right answer.

At our size it fails on two counts. The cluster holds {{data_bytes}}, and one server holds {{machine_bytes}}.

And at peak the tasks read {{read_tb}}, while one server's disks read {{machine_disk_gb}} at most.

{{figure: one-box}}

{{fig:one-box}} counts the servers each would take. Holding the bytes takes {{machines_one}}, even with one copy of each. Serving the reads takes {{reads_machines}}. No storage box on sale comes near either.

## Step 2: Spread each file over many machines {#many-machines}

So the bytes need hundreds of machines, and so do the reads. Once we spread them out, though, the report job has to find East's bytes again.

> Think first: The bytes and the reads need many machines. How does the report job find East's bytes once they're spread out?

Keeping each file whole on one machine works, at a cost. A big input that hundreds of tasks read at once lands on one machine's disks. And machines fill unevenly, since files differ so much in size.

Instead we cut every file into pieces of one fixed size, each stored on its own. Each piece is a **chunk**. The chunks spread over many machines, called chunkservers. A separate metadata server keeps the names: each file's chunks in order, and which machine holds each one. Metadata means data about the files, as opposed to the bytes in them.

{{figure: read-path}}

A read takes two calls, as {{fig:read-path}} shows. The report task asks the metadata server where East's chunks are. Then it fetches the bytes straight from the chunkservers. It caches the answer, keeping a copy in its own memory, so it seldom asks twice.

The metadata server never carries a byte. If it did, every read would cross its one network card.

That card carries {{nic_bytes}}, and the reads come to {{read_tb}} at peak. {{fig:one-card}} draws the two to scale. Spread over the disks of many machines, the same reads fit.

{{figure: one-card}}

Could we skip the metadata server? Hashing the file name, turning it into a machine's number with a fixed formula, picks a machine with no lookup. That works too, at a cost. A rename changes the number and moves the whole file, and adding machines moves most files.

Every name in the cluster now sits on one metadata server. But each chunk lives on one machine, machines die every week, and East's output would die with them.

## Step 3: Keep a saved file when a machine dies {#machine-dies}

A file reported saved must never be lost. With one copy of each chunk, a dead disk loses every chunk on it.

> Think first: Machines die every week. How do we keep a file we told East's task was saved?

Keep {{copies}} of every chunk, each on a different machine. Each copy is a **replica**. East's first chunk has replicas on Ash, Birch and Cedar.

Where they sit matters too. A rack can lose its switch, and every machine in it goes with it.

So one replica goes on the writer's rack, and two go together on another rack. Losing a whole rack still leaves a copy, as {{fig:racks}} shows. Two on one rack saves traffic between racks, which is scarcer than traffic inside one.

{{figure: racks}}

East's task sends each byte once. The bytes travel along a chain, Ash then Birch then Cedar, as {{fig:write-chain}} shows. Each machine passes bytes on as they arrive, and writes them to its disk.

{{figure: write-chain}}

A close returns only when all three replicas have every byte on disk. That is what saved means here.

| Option | Verdict |
|---|---|
| Copy each chunk to its other machines later, in the background | Breaks: the close returns before the copies exist, so a machine dying in between loses a saved file |
| Two copies | Works at a cost: while a dead machine is replaced, one disk stands between each of its chunks and loss |
| Three copies, all on disk before the close returns | Our pick |

What if a machine in the chain dies mid-chunk? East's task keeps each chunk's bytes in memory until the chunk is saved. So it asks the metadata server for three new machines, and writes that chunk again, whole. A close still needs three replicas.

What if East's task itself dies partway through? Its file was never closed, so nobody sees it. While a file is open, its task checks in with the metadata server every few seconds. When the check-ins stop for a while, the metadata server drops the file. A slow task that turns up later is refused, and its job runs it again.

The cost is three times the disks: {{machines}}. A write goes at the speed of the slowest of three. And the metadata server now tracks every chunk and its three places, all in memory. How many chunks is that?

## Step 4: Choose the size of a chunk {#chunk-size}

The metadata server keeps every name and chunk in memory, so it answers each call fast. Each chunk costs it about the same memory, whatever its size.

> Think first: The metadata server keeps every chunk in memory. How big should a chunk be?

Try small chunks of about a megabyte, so that little space goes to waste. The names would then take {{meta_small}} of memory. One machine gives the metadata server {{master_ram}}. {{fig:leader-memory}} draws them to scale.

{{figure: leader-memory}}

So we make chunks large: {{chunk_bytes}}.

Every name and chunk now fits in {{meta_bytes}}, which is {{meta_fill}} of one machine. A file's last chunk is only as long as it needs to be, so big chunks waste no disk.

Large chunks also mean fewer calls. A task asks for the places of several chunks in one call, and caches them. So at peak, finding chunks for every read costs {{lookups}}. With small chunks it would cost {{lookups_small}}, about all one server answers.

{{figure: leader-calls}}

Add the calls about names, new chunks for writes, and heartbeats, the short messages each chunkserver sends to say it's alive. In all, the metadata server at peak is busy with {{master_busy}} of what one answers, as {{fig:leader-calls}} shows.

| Option | Verdict |
|---|---|
| Small chunks of about a megabyte | Breaks: {{meta_small}} of memory, and finding chunks alone takes {{lookups_small}} |
| Keep the names in a database on disk | Works at a cost: a disk read inside nearly every open, create and listing |
| Large chunks, every name and chunk in memory | Our pick |

There's a price. A file smaller than a chunk still costs a whole file entry and chunk entry, so millions of tiny files would fill the metadata server long before the disks. And one machine fits the names today with little room to spare. Step 11 comes back to that.

## Step 5: Publish a job's output all at once {#publish}

With the names in memory, turn to what they must promise. East's output is still under /sales/tmp, and the report job starts the moment /sales/daily/dec-14 appears. It must never get half the output.

> Think first: Ines's job writes a file for each of its {{job_tasks}} under /sales/tmp. How does all of it appear under /sales/daily/dec-14 at once?

Renaming the files one by one breaks. The report job may start when half of them have moved. So the whole directory must move in one step.

One way to keep the tree is a table of whole paths, sorted so a directory's files sit together. Renaming /sales/tmp then rewrites the path of every file under it, one for each of the {{job_tasks}}. That works under one lock, a hold that makes every other call wait its turn. But the work grows with the directory, and the whole cluster waits meanwhile.

{{figure: output-rename@paths}}

We keep the tree the way a disk's own file system does instead. Every file and directory gets a record, found by an id that never changes, called an **inode**. An entry in a directory is found by the parent's id and the child's name, and points at the child's id.

{{figure: output-rename@by-id}}

Renaming /sales/tmp to /sales/daily/dec-14 removes one entry and adds one, as {{fig:output-rename}} shows. The files under it hang off the directory's id, so none of them change. A reader finds no output, or all of it.

{{figure: entries}}

As tables, the metadata server keeps these in memory:

```sql
-- one row per name in a directory, found by its parent's id and its name
CREATE TABLE entries (parent_id BIGINT, name TEXT, child_id BIGINT, PRIMARY KEY (parent_id, name));
-- one row per file or directory; chunk_ids lists a file's chunks in order
CREATE TABLE inodes (id BIGINT PRIMARY KEY, kind TEXT, length BIGINT, chunk_ids BIGINT[]);

-- publish tonight's output: one entry out, one in, as one change
DELETE FROM entries WHERE parent_id = :sales_id AND name = 'tmp';
INSERT INTO entries VALUES (:daily_id, 'dec-14', :tmp_id);
```

A rename never replaces a name that exists; it fails instead. That settles a slow task run twice. Each attempt writes its own file under /sales/attempts, outside the directory the job will publish. The first to finish renames its file into /sales/tmp under the task's name. The second finds the name taken, fails, and deletes its own file. So /sales/tmp only ever holds closed files, one per task.

Two rules say when a reader sees a file. A file written start to end can't be opened until it's closed. A file many tasks append to, like /sales/rejects, can be read up to its last confirmed record. Step 7 says what confirmed means.

Finding a path costs one lookup per part of it, all in memory, so microseconds. But the whole tree lives in one machine's memory. If it crashes right after the rename, the rename is gone, and so is every name.

## Step 6: Survive the metadata server's crash {#server-crash}

Once the rename returns, it must survive the metadata server dying a second later. So must every name.

> Think first: The names live in memory. How does a confirmed rename survive the metadata server dying a second later?

Saving a snapshot of memory every few minutes breaks. A crash loses every change since the last one, renames included.

So before it answers, the metadata server appends each change to a **write-ahead log**: a file of changes, each on disk before it takes effect. After a crash, a fresh start reads the log back and has every name again. Changes that arrive together are written together, so the disk keeps up.

A log on the server's own disk survives a restart, at a cost. Every job waits while that machine is down, and a dead disk loses it all.

So we keep the log on three machines: the leader, which answers calls, and two followers. The leader answers once one follower also has the change on disk. A majority of three, two machines, then holds every confirmed change, as {{fig:log-write}} shows.

{{figure: log-write}}

The followers apply the log in their own memory, and now and then save a snapshot, so the log stays short. If the leader dies, the two survivors pick a new one. Calls about names pause for about {{takeover_s}}.

{{figure: takeover}}

Each leader gets a term, a number one higher than the last leader's, and followers ignore an older term. The new leader is the survivor whose log ends in the newest term, or the longer log if both match. And a leader answers nothing, reads included, once no follower has heard from it for a few seconds. So an old leader that was cut off can't hand out stale names.

Reads already under way go on, as {{fig:takeover}} shows. Tasks have the places cached, and chunkservers don't need the leader to send bytes.

One thing stays out of the log: where each replica lives. Disks die and get replaced, so a logged list of places would drift from the truth.

The chunkservers already know what they hold. Each sends all three metadata machines its full list of chunks when it starts, and again whenever one asks, as one does after a restart. After that, a heartbeat to all three every {{heartbeat_s}} says it's alive and what changed.

So far each file has one writer. But every task of Ines's job also appends to /sales/rejects.

## Step 7: Put many tasks' records in one order {#two-writers}

East and West each append a record to /sales/rejects at the same moment. Both land in the same open chunk, with replicas on Ash, Birch and Cedar.

> Think first: East and West append to the same chunk at the same moment. What makes all three replicas hold their records in the same order?

Suppose each task writes each replica itself. Ash and Birch get East's record, then West's. Cedar gets West's first. The same offset, the place in the chunk where a record sits, now holds different records on different replicas, as {{fig:two-orders}} shows.

{{figure: two-orders@apart}}

The fix is to let one replica decide the order. For each open chunk, the metadata server makes one replica the primary, here Ash. It grants Ash a **lease**: the right to order that chunk alone for {{lease_s}}. Ash renews it with its heartbeats while writes keep coming.

A task now pushes its record to all three replicas, then asks Ash to commit it: to give it a place and make it count. Ash hands out offsets in order, though it writes many records to disk together. Every replica writes each record at its offset, and takes a write only at its own end. So no replica has a hole: each holds the same records from the start, up to its own length.

{{figure: two-orders@primary}}

A record is confirmed only once all three hold it on disk. Ash then moves up the readable point, the end of the confirmed records. It sends that point with its next commit, or on its own when commits pause. A replica serves readers only up to the point it was told, so no reader sees a record that some replica lacks.

If a commit fails, Ash takes no more on that chunk. Step 8 says what happens to it.

A record never crosses a chunk's end. If it doesn't fit, Ash closes the chunk, and the record goes to the next. Every chunk write now goes this way, East's own output included. With one writer, the order is just its own.

| Option | Verdict |
|---|---|
| Each task writes each replica itself | Breaks: the records reach the replicas in different orders |
| The metadata server orders every write | Works for one job, at a cost: Ines's appends alone add {{append_calls}} to the {{master_ops}} it answers, and every appending job adds more to the one server every call needs |
| Lock the file, one task at a time | Breaks: one writer at a time gets at most {{chunk_append_mb}}, and the file takes {{append_mb}} |
| One replica orders, under a lease | Our pick |

Records from different tasks land in no set order, which Ines said is fine. And one chunk is only so fast. Each replica sits on one disk of its machine, so a chunk takes about what one disk writes, {{chunk_append_mb}} with room to spare.

{{figure: open-chunks}}

The file takes {{append_mb}}. So it keeps {{open_chunks}} open at once, each with its own primary. But what if Ash goes quiet in the middle of a commit?

## Step 8: Carry on when the ordering copy goes quiet {#quiet-primary}

East's commit to Ash gets no answer in {{write_timeout_s}}, so East tells the metadata server. Ash may have crashed. Or it may be cut off from East and the metadata server, while West still reaches it and keeps appending.

> Think first: East can't get an answer from Ash, but West still can. What should the metadata server do?

Naming Birch primary of the same chunk breaks. West still writes through Ash, so two replicas would order records at once. {{fig:cut-off}} shows both sides.

{{figure: cut-off@both-sides}}

Waiting out Ash's lease, then naming another, works at a cost. It's safe only if Ash's clock and the metadata server's run at nearly the same speed. And the chunk stalls for up to {{lease_s}}.

Our answer: no second primary for that chunk at all. We seal it, and go on in a new one:

1. The metadata server writes a higher version number for the chunk to its log, on a majority.
2. It gives the new version to the replicas it can reach, Birch and Cedar. From then on they refuse any write that names the old one.
3. It asks their lengths, and seals the chunk for good at the shortest. A replica holding more cuts back to it.
4. Writing goes on in a new chunk, with a new primary.

{{figure: cut-off@sealed}}

The version is a **fencing token**: a number that rises each time the chunk changes hands, so a stale holder is refused. Ash can never commit again. A commit needs every replica, and Birch and Cedar refuse its version. Nothing confirmed is lost, since every replica holds every confirmed record, the shortest included.

The order of the steps matters. Ask the lengths first and raise the version after, and there's a gap. Ash could land one more record on a replica that has already answered. A replica counts only whole records in its length, so a seal never cuts a record in two.

The version lives in the log, so a new leader never hands out an old one again. An old leader can't raise one either, without a majority. Ash, back later, reports its old version in a heartbeat, so its replica is deleted and replaced.

What if no replica answers? The file goes on in a new chunk anyway, and the old one waits, unsealed, until one replica does. One answer is enough to seal it, since that replica holds every confirmed record.

That's where the lease earns its keep. While no replica has the new version, nothing refuses Ash. But Ash can't renew its lease, so within {{lease_s}} it stops taking commits, and the old chunk stops growing.

Seals are for shared files like /sales/rejects. When a commit fails in a file with one writer, like East's output, nothing is sealed. The task drops that chunk and writes it again, whole, on three new machines, as in step 3. Sending just the lost piece again would leave repeats in East's output, with nothing to spot them.

In a shared file, the seal runs whenever a commit fails, a dead replica included. Each leaves a short chunk, which costs the metadata server as much as a full one, but failures are rare. A record that only some replicas took is then kept or cut away. And a record whose answer never came back gets sent again.

## Step 9: Spot a record sent twice {#sent-twice}

Now we can settle the problem from the start. West's record reaches Ash and Birch, then Cedar's machine dies before writing it. West's commit never returns.

> Think first: West's record is on Ash and Birch, Cedar died, and West never heard back. What does the file end up holding?

The commit failed, so the chunk is sealed, as in step 8. The seal counts only live replicas, and Ash and Birch both hold West's record. So the sealed chunk keeps it.

{{figure: west-record@sealed}}

West, with no answer, sends the record again, and it lands in the next chunk. So the file holds it twice.

{{figure: west-record@resent}}

Had Cedar been alive but missed the record, the seal would have cut it. Then the resend would be its only copy. Either way, every record is in the file one or more times. That promise is called **at-least-once**: a record may repeat, but never goes missing.

No storage can tell a resend from a new record. So every record carries an id: the night's run, the task, and a sequence number, like dec-14:West:7. Readers drop a record whose id they've already seen.

{{figure: west-record@reader}}

The id names the run and the task, not the attempt. A rerun that night reuses the ids, and must write the same records in the same order. So a slow task run twice leaves repeats that readers drop too. Tomorrow's records carry dec-15, so none of them looks like a repeat.

| Option | Verdict |
|---|---|
| Never send a record again | Breaks: when the seal cuts a record, the row is simply missing from the rejects, and nobody is told |
| The primary spots the repeat | Breaks: the resend may land in another open chunk, whose primary never saw the first |
| An id on every record, and readers drop repeats | Our pick |

Readers carry the cost. For each task, a reader remembers how far it has seen every number, plus the few it has seen beyond. Having seen West's records 1 to 6 and 8, it keeps "up to 6, plus 8". When 7 arrives, that becomes "up to 8".

Several tasks may read the file, each taking some chunks, so one repeat can reach two of them. So they first send each record to a reader chosen by its id, and both copies meet in one place.

Now back to Cedar. Its machine is gone, and every chunk it held is down to two replicas.

## Step 10: Put a dead machine's copies back fast {#dead-machine}

Cedar's machine held {{machine_bytes}}. Every chunk on it now has two replicas, not three.

> Think first: Cedar's machine dies with {{machine_bytes}} on it. How long until every chunk it held has three copies again?

Copy everything onto one new machine, and its disks set the pace. That takes {{one_target_h}}, with each of those chunks a replica short all that time. Losing one would take two more failures in that window, which is rare. But failures come in bunches, and this leaves a whole day exposed.

{{figure: repair-time}}

Better to have every machine help. Each copies a small share of Cedar's chunks, at {{repair_mb}}, from a surviving replica to a machine with room. Each new replica keeps the two-rack rule. Together they finish in {{spread_min}}, as {{fig:repair-time}} shows.

{{figure: repair-spread}}

This is **re-replication**: making new replicas of chunks that lost one. The metadata server plans it from its map of places, and sends the orders back with heartbeats. Chunks down to one replica go first.

Starting the moment Cedar goes quiet works, at a cost. Every reboot would copy {{machine_bytes}} for nothing.

So the metadata server waits {{dead_after_min}} of silence before calling a machine dead. In all, Cedar's chunks are a replica short for {{window_min}}.

A whole rack going silent at once is most likely its switch, not its machines. Then the metadata server repairs only chunks down to one replica, at a capped rate, and waits for the switch to come back.

A disk can also go bad without dying. Each replica keeps a checksum, a short fingerprint of the bytes, for each small piece of its chunk, and checks it on every read. A bad replica is reported, the reader uses another, and the bad one is replaced like a lost one.

Repair takes disk and network from every machine for a few minutes, and the links between racks carry much of it. Replicas now come back in minutes. What still sits on one machine is the names, and they grow every day.

## Step 11: Grow the names past one machine {#names-grow}

The names grow by {{growth_meta_day}} every day, from new files and new chunks. At that pace, one machine's memory is full in {{full_days}}.

> Think first: One machine's memory is full in {{full_days}}. How do the names outgrow it?

{{figure: names-growth}}

A bigger machine works, at a cost: it buys a few years at most, while one server still takes every call.

Hashing every path across many metadata servers breaks. A directory rename would move its entries between machines, and a listing would ask all of them. A single database of entries, spread over many machines, also works at a cost. Each part of a path becomes a network hop, one more call between machines. And some renames need a transaction across machines, a change that all of them make or none.

We split the names by top directory into several namespaces. Each has its own metadata server, with its own followers and log. A small map says which namespace owns which top directories, and every client keeps it in memory. This is **federation**: one file system made of several namespaces, each with its own metadata server.

{{figure: namespaces}}

Each call still runs from memory, and a rename inside a namespace is still one log record. All namespaces share the same chunkservers, so a chunk's id names its namespace too. Otherwise one metadata server could call another's chunks unused, and have them deleted.

A year from now the names need {{meta_year}}. Keeping each machine at most half full, that's at least {{volumes_year}}. We split by team, so each has years of room. And tiny files from one team can't fill the memory of every other. If one top directory still outgrows its machine, it splits lower, with a short pause on writes while it moves.

The trade: a rename between namespaces is refused, as a move between two disks is on one machine. Ines's job writes and renames inside /sales, so it never needs one.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is East's output, written and published.

{{figure: flow-write}}

1. East's task finds from its map which namespace holds /sales.
2. It creates its file under /sales/attempts. The metadata server names three machines on two racks for the first chunk, with Ash as primary.
3. The create is on a majority of the log before it returns.
4. The task pushes the chunk's bytes along Ash, Birch and Cedar.
5. It asks Ash to commit. All three write the bytes to disk, and Ash answers. A full chunk means asking for the next.
6. At the end, the task closes the file and renames it to /sales/tmp/east. Both go in the log, the close with the file's length.
7. When every task has closed, the job renames /sales/tmp to /sales/daily/dec-14: one entry out, one in, one log record.

The second is the report job reading it.

{{figure: flow-read}}

1. A task of the report job opens /sales/daily/dec-14/east, and asks for the places of the next {{batch_chunks}} in one call.
2. It gets each chunk's machines and version, and caches them.
3. It reads each chunk from the nearest replica, naming the chunk's version.
4. The replica checks the bytes against their checksums and sends them. If a replica refuses or is gone, the task reads another.

Here's what each part stores.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: the metadata server's memory, the order of appends, and failures in the middle of a write. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: file sizes, who writes, what saved means, renames |
| 8 | Steps 1 to 3: chunks, a metadata server, three replicas |
| 10 | Steps 4 to 6: chunk size, the tree, the log |
| 15 | Steps 7 to 9: ordering appends, a quiet primary, records sent twice |
| 7 | Steps 10 and 11: repair, and names past one machine |

Don't open with arithmetic. Give the sizes from the scope, then do each sum where it decides something. Here, that's the bytes against one machine, the metadata server's memory, and the time to repair.

Expect a follow-up question on one of these. Each is answered under Go deeper.

- A rack of empty machines joins. Where do new chunks go?
- How is deleting a directory made safe, and when is space freed?
- Tasks create files in a directory while another renames it. What locks?
- How often is a chunk lost?
- How do tasks read from their own machine?
- Who may read what?
- What about millions of tiny files?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one server, and let each number or failure break it. Each fix lives somewhere on the final map.

1. Too many bytes and reads for one server: chunks on many machines, and a metadata server that never carries a byte.
2. Machines die: three replicas on two racks, all on disk before a close returns.
3. Memory: large chunks, so every name fits on one machine.
4. Half-written output: entries found by the parent's id, so one rename publishes a directory.
5. The metadata server crashes: a log on a majority of three machines.
6. Many writers: one primary per chunk under a lease, and a seal with a higher version when it goes quiet.
7. Records sent twice: ids that readers check.
8. A dead machine: every machine copies a small share back.
9. Names that keep growing: namespaces by top directory.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Adding a rack of empty machines {#new-machines}

A new rack has the most free space. Place new chunks by free space alone, and every new chunk lands there. Its disks become the cluster's hot spot. And if that rack goes dark, so does every fresh write, as {{fig:joins}} shows.

{{figure: joins}}

So we cap how many new chunks a machine takes in a while, and spread the rest by free space. A **balancer** then moves old chunks onto the new machines slowly. It copies each chunk before deleting the old replica, so no chunk drops below three. It runs at a low rate, so filling a new machine takes days.

### Deleting a directory {#deletes}

A delete is a rename into a hidden trash directory: one log record. For a few days the name can come back. Then the metadata server drops the entry and forgets its chunks.

{{figure: delete}}

It never tells a chunkserver to delete anything. Each heartbeat lists the chunks a chunkserver holds, and the reply names those no file uses. The chunkserver deletes them in its own time. A lost message then leaves only stray chunks, which the next heartbeat catches.

### Many creates and a rename in one directory {#locks}

The metadata server handles many calls at once. Creating /sales/tmp/east takes a read lock on /sales and /sales/tmp, and a write lock on the name east. A read lock lets others read alongside; a write lock lets nobody else in. So creates in one directory run side by side. Renaming /sales/tmp takes a write lock on it, and waits for them.

Locks are always taken from the top of the tree down, in one order, so two calls never wait on each other. And a rename into its own subtree, such as /sales/tmp into /sales/tmp/old, is refused.

### How often a chunk is lost {#loss-odds}

Take machines dying one at a time. About {{machine_afr}} of machines die each year.

A chunk is lost only if both other machines holding it die within the {{window_min}} it's a replica short.

Across the cluster, that comes to {{lost_chunks_year}}, or one chunk every {{years_per_loss}}.

That sum assumes failures are independent. They aren't: a power cut or a bad update takes many machines at once. So the two-rack rule, and repairing chunks down to one replica first, matter more than the sum.

### Reading from your own machine {#local-reads}

Tasks run on the same machines as the chunkservers. So the job scheduler asks where an input's chunks are, and runs each task on a machine that holds one. That's **data locality**: the task reads from its own disks, and the network carries far less.

A file every task reads, such as a small lookup table, gets more replicas. Otherwise its three machines would serve thousands of tasks at once. And each chunkserver slowly reads back every chunk it holds, checking the checksums, so a chunk nobody reads still gets checked.

### Who may read what {#permissions}

When a task opens a file, the metadata server checks its permissions. Chunkservers know nothing of names. So the metadata server hands the task a short-lived token, a pass naming the chunks it may read. It signs the pass with a secret the chunkservers share, so they can tell it's real. The task shows it on every call.

### Millions of tiny files {#small-files}

Each file costs the metadata server an entry and a chunk, however small it is. Millions of tiny files fill its memory long before they fill the disks.

So quotas count files, not just bytes. A job can pack small files into one archive, with an index of where each one starts. And a team that truly needs many small files gets a namespace of its own.

### Other ways {#other-ways}

Cold files can be kept with **erasure coding**: the bytes are cut into pieces, and a few extra pieces are computed from them, so any few lost pieces can be rebuilt. That takes about half the disk of three replicas. But every write and every repair touches many machines.

A commit could return once two of three replicas have the record. That's faster, but a commit then needs a repair step before the third replica serves reads.

Changing bytes in place, cheap snapshots, and a second cluster in another building are each a design of their own. A second cluster usually gets a copy of each finished file after it closes, so it trails by minutes.
