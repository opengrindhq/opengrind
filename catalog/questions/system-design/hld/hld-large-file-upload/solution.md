## The question {#question}

People upload files of many gigabytes from laptops and phones, often over links that drop. An interrupted upload should pick up where it stopped. A file counts as uploaded only when it is complete and unchanged. And uploads that people start and never finish must not fill our storage forever.

We'll follow one file the whole way. Noor, a film editor, uploads Harbour, a video of {{max_file}}, from a laptop on a train. Her desktop at the studio holds an older copy of Harbour, and it will cause trouble later.

{{figure: question}}

Here's one problem to keep in mind. When the last byte of Harbour lands, storage holds a copy, as {{fig:whole-check}} shows. How do we know it is exactly Noor's file, every byte there and in order, without reading all of it again? Step 8 answers it.

{{figure: whole-check@ask}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many uploads a day, and how big is a file? | About {{uploads_per_day}}, with {{avg_file}} on average and up to {{max_file}} for the largest. |
| Who uploads, and over what kind of network? | Laptops and phones on slow links, about {{client_mb_s}}. A poor link drops about every {{drop_every_min}}. |
| Must an upload survive an app restart, or a restart on our side? | Both. |
| How long may a paused upload wait? | {{ttl_days}} after its last part, and no upload lives past {{max_life_days}}. |
| What does unchanged mean? | Any flipped or missing byte is caught before the file is announced. |
| How fast must finishing be, once the last part is sent? | Quick. It never waits on reading the file. |
| Do we scan files, share them, or spot the same file sent twice? | No. Leave those out, and quotas too. People already sign in, so each upload has an owner. |

So we're building one thing: a way in for big files. It takes files up to {{max_file}}, and resumes after a drop, a closed app or a restart of our servers. It announces a file, telling its owner it's ready, only once the file is whole. And it frees what abandoned uploads leave behind.

Downloads stay out too, and so do quotas, the limits on what each person stores.

## The numbers that matter {#numbers}

Three numbers shape this design, and each comes back in the step it decides.

Harbour takes {{max_upload_h}} to send on a typical link. A poor link drops about every {{drop_every_min}}.

So about {{drops_max}} come along on the way. The largest file can't go up in one piece.

We get {{uploads_per_day}}, of {{avg_file}} on average.

Over a whole day, that's {{ingest_avg}} arriving. The busiest hour carries three times that: {{peak_ingest}}.

The load is bytes, not calls, and our own servers shouldn't carry them.

About one upload in twenty is never finished. What those leave in storage adds up to {{orphan_bytes_year}} a year. Something has to free it without waiting for the client.

## Step 1: Send the whole file in one request {#one-request}

Noor picks Harbour on her laptop. Start with the simplest thing that gets it into our storage.

> Think first: What's the simplest way to get Noor's file into storage?

The laptop sends the whole file in one request. A load balancer, a front door that spreads requests over our servers, hands it to an upload server.

The server writes the bytes to **object storage**: a store of files by name, cheap for big files, such as S3. From here on we just call it storage. The server also saves a row for the file in a database: its name, its size, and where its bytes live.

The database holds the row, not the bytes: it's built for many small rows.

This works for most files. An average file is {{avg_file}}, and on a typical link it takes {{avg_upload_s}}.

That's well inside the {{drop_every_min}} a poor link lasts between drops.

{{figure: drop-loss@one-stream}}

But a drop anywhere in the request throws away everything sent so far, as {{fig:drop-loss}} shows. The laptop starts again from the first byte. And Harbour is far bigger than average, on a link that drops.

## Step 2: Cut the file into parts {#parts}

Harbour is {{max_file}}, and on Noor's link it takes {{max_upload_h}}.

With a drop about every {{drop_every_min}}, it meets about {{drops_max}} on the way.

> Think first: Harbour takes {{max_upload_h}} to send and the link drops about every {{drop_every_min}}. How does it ever finish?

Retrying won't do it: each try starts from zero, and meets a drop long before the end. Nor do we choose Noor's train.

So cut the file into numbered parts of one size, and send each part as its own request. A part that arrives is kept. A drop costs only the part on the way.

{{figure: part-cut}}

It takes three calls, as {{fig:part-cut}} shows. Start opens an upload, and our server opens one in storage too. Each part goes to our server, which writes it to storage as that numbered part. Finish asks storage to join the parts, in order, into one file.

This is a **multipart upload**: a file sent as numbered parts that storage joins into one file at the end. Storage services offer it for exactly this.

{{figure: drop-loss@parts}}

| Option | Verdict |
|---|---|
| Retry the whole file after a drop | Breaks: with a drop about every {{drop_every_min}}, the largest file almost never gets through |
| Send the file in numbered parts, joined at the end | Our pick |

For now, the upload server keeps the list of arrived parts in its memory. After a drop, the laptop asks it which parts it has, and sends the rest.

Two things are open: who remembers which parts arrived, and how big a part is.

## Step 3: Pick the size of a part {#part-size}

Take size first. Small parts lose little to a drop, so why not make them tiny?

> Think first: Smaller parts lose less to a drop. Why not make them as small as we can?

Storage joins at most {{max_parts}} into one file.

With parts of {{small_part}}, Harbour needs {{parts_small}}. It can't be joined at all.

{{figure: parts-limit}}

{{fig:parts-limit}} draws that against the limit. Every part is also a request, with its own wait for a reply and its own row.

So the limit sets a floor, a smallest size that still works. The largest file split into the most parts gives parts of {{part_floor}}.

We pick a size above the floor, with room to spare. With parts of {{part_size}}, Harbour has {{parts_max}}.

An average file has {{parts_avg}}. One part takes {{part_send_s}} to send, so a drop wastes seconds, not hours.

| Option | Verdict |
|---|---|
| Tiny parts, so a drop costs almost nothing | Breaks: the largest file passes the part limit |
| Huge parts, so the count stays small | Works at a cost: a drop throws away a big part, and on a bad link a part may never finish |
| Parts sized against the limit, fixed for each upload | Our pick |

The size is fixed when the upload starts, and saved with it. So part 5 always covers the same bytes. If the laptop chose a new size after a resume, the file would be joined wrong.

The cost is small. A tiny file is one short part, and pays three calls where one request would do. A file far larger than ours needs bigger parts, which Go deeper covers.

## Step 4: Remember the parts through a restart {#record}

Now the other open question. Halfway through Harbour, the upload server holding Noor's upload restarts, and its list of arrived parts is gone. The laptop's next request goes to another server, which never heard of Harbour.

> Think first: The server holding Noor's upload restarts. What does the laptop find when it asks where it was?

It finds nothing, though storage still holds the parts. {{fig:restart}} shows the two moments.

{{figure: restart@memory}}

Sending each upload back to the same server doesn't help: a restart still forgets. Nor can the laptop remember for us: a part it sent may never have arrived.

So keep what we know about each upload in the database, not in a server. This is an **upload session**: the rows that track one upload. One row holds the upload: its size, its part size, its state. Then one row for each part that arrived: its number and its size.

{{figure: tables}}

The upload servers now keep nothing of their own, so any of them can answer for any upload. A status call, the laptop asking which parts we hold, reads the session.

The laptop keeps a little too, on its own disk: the upload's id, and the file's path, size and last-changed time, as {{fig:tables}} shows. If Noor closes the app, the laptop finds the upload again when it reopens. If the file changed meanwhile, its parts no longer match, so the laptop starts a new upload.

That costs a database write for each part. The rows stay small: the part rows of every open upload, abandoned ones too, come to about {{session_store_bytes}}. One database holds that easily.

Every byte still passes through our upload servers, though.

## Step 5: Send the bytes straight to storage {#direct}

Count those bytes. The busiest hour brings three times the average day's rate: {{peak_ingest}}.

> Think first: At peak, {{peak_ingest}} arrive. Should those bytes pass through our servers?

A network card on one server carries about {{nic_gb_s}}. We run each at half, so a burst or one failed server can't overload the rest. Carrying the busiest hour then takes {{proxy_servers}}, one of them a spare. And each byte crosses our network twice.

The calls about parts are far fewer: about {{peak_part_rps}} at the busiest hour.

One server answers {{api_server_rps}}. Run at half, with a spare, {{api_servers}} do it. {{fig:servers}} draws the two groups to scale.

{{figure: servers}}

We could give the laptop our storage key, the secret our servers use to write to storage. But then any user could read, write or delete anyone's files.

Instead, the upload server hands out a **presigned URL** for each part: a web address for one part of one upload in storage. It's signed with our storage key, which never leaves our servers, so storage knows only we could have made it. It stays good for {{url_ttl_min}}.

The laptop asks for them in batches of {{url_batch}}. A batch takes about {{batch_send_min}} to send, so on a typical link the URLs outlast it, and a slower link asks again. Each URL names one upload, one part number and that part's length. We sign only the part numbers the file needs, so a URL can't write anywhere else.

{{figure: direct-send}}

{{fig:direct-send}} shows one part. The laptop sends the bytes straight to storage. Then it reports the part to our server, which adds its row to the session.

| Option | Verdict |
|---|---|
| Carry the bytes through our upload servers | Works at a cost: {{proxy_servers}} that only copy bytes to storage |
| Give the laptop our storage key | Breaks: any user could touch anyone's files |
| Presigned URLs, bytes straight to storage | Our pick |

Our servers keep the session and never touch a byte. In exchange, we learn about a part only when the laptop reports it.

## Step 6: Trust what storage holds {#crash-gap}

That exchange bites quickly. Part 3 of Harbour lands in storage. A moment later, before the laptop reports it, Noor closes the app. Our session lists only the first two parts.

There's a bigger version. The database keeps a copy on a second machine, a replica, updated a moment behind. If the main machine dies, the replica takes over without the last rows written. In that failover, many uploads lose their newest part rows at once.

> Think first: Part 3 is in storage but not in our session. What does the laptop get when it asks?

Trusting the session works, at a cost. The status call says part 3 is missing, so the laptop sends it again. That does no harm: the same bytes replace the same bytes. An action that's safe to repeat, because the second time changes nothing, is **idempotent**.

But that wastes a part per lost report, and many after a failover. Storage knows what it holds, so we ask it.

{{figure: restart@gap}}

A status call now asks both places. It lists the parts storage holds for this upload, adds any row the session lacks, and only then answers.

{{figure: resume}}

| Option | Verdict |
|---|---|
| Trust the session, and let the laptop resend what it lacks | Works at a cost: one wasted part per lost report, and many after a failover |
| Write the part's row before the part goes to storage | Breaks: the session can list a part storage never got, and the file is joined with a hole |
| Ask storage, and fill the session from it | Our pick |

So storage settles any disagreement about parts, and the session is a fast index of it, a quick place to look them up.

The upload's own row is different. Storage can't rebuild its state, and later steps rest on it. So a write to that row waits until the replica has it. Only part rows may lag.

Storage lists parts a page at a time, so a status call now costs a few list calls. It comes once per resume, so that's cheap.

Storage holds the parts now. But are they the bytes Noor's laptop sent?

## Step 7: Catch a part damaged on the way {#part-checks}

On its way to storage, one byte of Noor's part 7 flips. A bad bit of memory can do that, in the laptop as it sends or in a storage machine as the part arrives. Storage takes the part, and the rest of Harbour arrives fine.

> Think first: One byte of part 7 flips on the way. How do we find out before Harbour is announced?

Calling the file done when the last part lands would announce it broken. And the connection doesn't save us. HTTPS, the web's encrypted connection, guards the wire. It doesn't guard a bad read, or bad memory before encryption or after decryption.

Only a code made at the source and checked at the write covers the whole path. So the laptop works out a **checksum** of each part: a short code computed from every byte, which almost surely changes if any byte does.

When the laptop asks for a batch of URLs, it sends those parts' checksums. Each one is signed into its part's URL, so storage knows what to expect.

{{figure: flip}}

Storage works out its own checksum as it writes, and compares. If the two differ, it refuses the part, as {{fig:flip}} shows. The laptop sends part 7 again, and only part 7.

Storage keeps each part's checksum, and the laptop's report puts it in the part's row too. The laptop saves its own list beside the upload's id.

The laptop pays with a second read of each part from its own disk. That's cheap next to the link.

Each part is now right. Is the whole file right, every part there and in order?

## Step 8: Prove the whole file without reading it {#whole-check}

This is the problem from the start. To check Harbour whole, the finish call could read it back from storage. That takes {{verify_s_max}}, longer than the {{request_timeout_s}} a request may wait. And we agreed finish never waits on reading the file.

> Think first: How do we know Harbour is whole, every part there and in order, without reading it again?

Each part already has a checksum on both sides. So compare the lists, not the bytes. At finish, the laptop sends its list of part checksums. Our server lists the checksums storage holds for this upload, and compares the two, part by part.

The list must be whole, too. The upload's row says how many parts the file needs, so every one must be there, sizes adding up to the file's. Otherwise a list missing its last part would match, and join a short file.

The comparison matters even with every part checked. Days ago, Noor chose continue on Harbour from her open uploads on the studio desktop. That desktop had never saved the upload, so it had no last-changed time to check. Its copy was older: the title card in part 3 had since been redone, at the same length.

Shrink Harbour to four parts to see it. The laptop's part checksums are a1, b2, c3 and d4. Storage lists a1, b2, x9 and d4. Its part 3 came from the desktop, and passed its own checksum when it landed.

{{figure: whole-check@compare}}

The lists differ at part 3 only, as {{fig:whole-check}} shows. So finish answers: send part 3 again. The upload stays open, the laptop sends it, and the second comparison matches.

The laptop checks its own side too. If Noor edited Harbour during the hours of sending, every part would match a mix of two versions.

So before finish, the laptop checks the file's size and last-changed time again, and works out each part's checksum afresh. That's minutes of reading against hours of sending. If anything changed, it starts a new upload.

When the lists match, we ask storage to join exactly those parts, with those checksums. It refuses if a part changed since.

Storage makes the joined file's checksum from the part checksums, in order, without reading a byte. That's a **composite checksum**. The laptop works out the same one from its own list, and compares. It's saved with the file.

{{figure: whole-check@joined}}

| Option | Verdict |
|---|---|
| Read the whole file back in the finish call | Breaks: {{verify_s_max}} for the largest file, longer than {{request_timeout_s}} |
| Send one checksum of the whole file | Breaks: storage would have to read the file to make its side, and it can't name a bad part |
| Read it back in the background, then announce it | Works at a cost: every byte read a second time, as much work as the upload |
| Compare the part checksums, and join with them | Our pick |

This proves storage holds what the laptop read, and no more. A byte that changes on storage's disks years later isn't caught; Go deeper covers that.

The finish call itself can still be cut short, and sent again.

## Step 9: Finish once, however often it's asked {#finish-once}

Noor's laptop sends finish. The comparison matches, and the server starts the join. Then the train enters a tunnel, the reply is lost, and the laptop sends finish again.

> Think first: The reply to Noor's finish is lost, and the laptop sends finish again. What stops a second file?

Two finish calls could each join the parts and write a file row, and Harbour would appear twice.

Checking first doesn't help. Two calls that arrive together both read the state, both see it unfinished, and both go on.

So give each upload a state: uploading, finishing, done. Finish changes uploading to finishing in one **conditional write**: a database update that succeeds only if a value is still what we expect. The same write saves the list just compared, for the join to use.

```sql
-- Noor's finish, for upload u-4410; :checked is the list just compared
UPDATE uploads SET state = 'finishing', part_list = :checked
WHERE id = 'u-4410' AND state = 'uploading';
-- one row changed: this call won. None: another call got there first.
```

Only the first call changes the row. It puts a job on a queue, a list of work that waits until a worker takes it. Then it answers finishing at once.

{{figure: states@finish}}

A worker we call the finalizer takes the job. It reads the saved list, asks storage to join exactly those parts, writes the file's row, and sets the upload to done. The files table, one row per finished file, allows one row per upload.

If storage refuses the join, the finalizer sets the upload back to uploading, and the laptop sends the changed part again.

{{figure: retry-finish}}

The second finish finds finishing and answers finishing, as {{fig:retry-finish}} shows. It also queues the job again, in case the first server died before it could.

That's harmless. The finalizer names the joined file by the upload's id, so it finds a join already made instead of making two. Go deeper walks through each crash.

Joining inside the finish call would keep it waiting, and a server that died halfway would lose the work. The queue keeps the job until a finalizer finishes it.

Start can lose its reply too. So the laptop makes up a random key for each new upload, and sends it with start. The uploads table allows one row per owner and key, so a second start finds the first row and gets the same upload. Only the start that wrote the row opens the upload in storage.

Finishing now takes two moments. The call returns at once, and the file's id comes a little later, through a status call.

All of this assumes the laptop reaches finish. Ravi, another of our users, never does.

## Step 10: Free what nobody finishes {#lease}

Ravi starts an upload on his phone, closes the app, and never comes back. About {{abandoned_per_day}} uploads like his are abandoned each day.

{{figure: orphans}}

Their parts stay in storage: {{orphan_bytes_day}} a day, and {{orphan_bytes_year}} after a year. That's paid for, and seen by nobody, as {{fig:orphans}} shows.

> Think first: Ravi never comes back. What frees the parts he left?

Waiting for a cancel fails, since a client that vanishes never calls. Freeing uploads a fixed time after they start fails too: a slow, live upload of the largest file would be freed under it.

So give each upload a **lease**: a time after which it counts as dead. Each part report pushes the lease to {{ttl_days}} after it, but never past {{max_life_days}} after the start. So does a join that storage refused.

{{figure: lease-line}}

A sweeper, a job that runs every few minutes, finds uploads past their lease and marks them gone in one conditional write. Here `now()` is the database's own clock, so no server's clock decides.

```sql
-- the sweeper's write
UPDATE uploads SET state = 'gone'
WHERE state = 'uploading' AND lease_until < now();
```

Then it asks storage to free the parts of every gone upload whose `freed_at` is still empty, and fills it in once storage confirms. So a run that dies midway is finished by the next. A cancel from the laptop is the same gone write.

Part reports and finish get one more condition: `lease_until > now()`. So nothing writes to an upload past its lease, even before the sweeper comes by.

A live upload reports a part every {{part_send_s}} or so. Only a silence of {{ttl_days}} frees it, so an upload that is moving is never freed.

The sweeper also queues again any upload stuck in finishing for more than a few minutes.

{{figure: states@leaving}}

Now the edge case. Noor's laptop sent Harbour's last part, then slept for almost {{ttl_days}}. It wakes and sends finish just as the lease runs out and the sweep arrives.

{{figure: late-finish}}

Finish needs the lease still running, and the sweep needs it past, by the same clock. Both need uploading, so the database lets exactly one win. If the sweep wins, Noor hears plainly that the upload is gone. If finish lands first, the sweep finds finishing and leaves it alone.

Parts are freed only after gone has won. Freeing first could pull parts from under a join that had just begun.

| Option | Verdict |
|---|---|
| Ask the client to cancel when it gives up | Breaks: a client that vanishes never calls |
| Free the parts first, then mark the upload gone | Breaks: a finish in between joins a file with parts missing |
| A lease each part extends, and a sweeper | Our pick |

The trade: a user back after the lease starts over, so we state the lease up front. And dead bytes wait out their lease: about {{orphan_held}} at any time.

Now the sweeper alone frees them, and it can stop without anyone noticing.

## Step 11: Free them even when the sweeper stops {#backstop}

A release with a bug in it stops the sweeper, and nothing fails loudly. Every day it's down, another {{orphan_bytes_day}} of dead parts stays in storage.

> Think first: The sweeper stopped three days ago, and nobody noticed. What frees Ravi's parts?

Running two sweepers doesn't help much. They share our code and our database, so one bug stops both.

So give storage a rule of its own. A **lifecycle rule** is a rule storage runs by itself. Ours frees any unfinished upload {{rule_days}} after it started, whatever our session says.

It can't free a live upload. Part reports and finish are refused past the lease, so no upload takes a write after {{max_life_days}}. The rule waits a day longer, for a join still under way. Counting {{ttl_days}} from the start would be wrong: storage counts from the start, not the last part, so a live upload with a long pause would be freed.

{{figure: pile-up}}

The sweeper also gets an alarm, when a lease has been past due for more than an hour. When the sweeper comes back, its writes work as before. For an upload storage already freed, storage answers that there's no such upload, and that counts as freed.

If the sweeper never comes back, dead bytes wait {{rule_days}} instead of their lease. That's about {{orphan_held_rule}}, as {{fig:pile-up}} shows. Storage runs its rules a little late, so that's a rough size, not a ceiling.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. The first is Harbour going up, part by part.

{{figure: flow-upload}}

The second is Noor's laptop picking Harbour up after a drop.

{{figure: flow-resume}}

The third is finishing Harbour, on a normal day.

{{figure: flow-finish}}

Behind them, the sweeper frees what outlived its lease, and storage's rule catches what it misses. Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: resuming, the checks, and finishing once. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: file sizes, the network, what must survive, how long a pause may last |
| 10 | Steps 1 to 4: one request, parts, their size, the session in a database |
| 10 | Steps 5 and 6: bytes straight to storage, and storage as the truth |
| 10 | Steps 7 to 9: part checksums, the whole file, finishing once |
| 10 | Steps 10 and 11: the lease, the sweeper and storage's own rule |

Don't open with arithmetic. Do each sum when it decides something: the drops on the largest file, the part limit, the bytes at peak and the bytes left behind.

Expect a push on one of these, each answered under Go deeper.

- Why not one checksum of the whole file?
- The server dies after setting finishing. What happens?
- Can the laptop send several parts at once?
- Noor resumes from two devices. What stops a wrong part?
- The sweeper comes back after a week. What does it do first?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one file, and let each thing that went wrong for Noor add a piece to the map.

1. One request lost everything on a drop.
2. Numbered parts cost one part per drop, and storage's limit set their size.
3. A session in the database outlived a server restart; the laptop's saved id outlived an app restart.
4. Presigned URLs took the bytes off our servers, and storage settled what had arrived.
5. Part checksums caught a flipped byte, and comparing the lists proved the whole file.
6. A conditional write made finish happen once, and a queue made the join survive a crash.
7. A lease and a sweeper freed abandoned uploads, with storage's own rule behind them.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### One checksum of the whole file, and bytes that rot {#whole-hash}

The laptop could work out one checksum over all of Harbour. But storage can only make its own by reading the whole file, the read step 8 avoided. And one checksum can't say which part is wrong.

Part checksums prove storage holds what the laptop read, at the moment of joining. A byte can still rot, changing on a disk years later. Storage services keep several copies on different disks, and compare them as they go.

For proof of your own, add **scrubbing**: reading stored bytes back in the background to find any that changed. Re-read a small share of each day's files, say {{scrub_pct}}, against their saved checksums.

That's about {{scrub_rate}}, beside the {{ingest_avg}} arriving.

{{figure: scrub}}

### A crash in the middle of finishing {#finish-crash}

The server can die after setting finishing and before queueing the job. Noor's laptop got no reply, so it sends finish again, and that finish queues the job.

{{figure: finish-crash}}

If the laptop never comes back, the sweeper finds the upload in finishing for more than a few minutes, and queues it again.

The finalizer can die mid-join, and the queue hands the job to another. Once storage has joined an upload, it forgets it, so a second join gets "no such upload". On that answer, the finalizer looks for the file under the upload's id, with the checksum it expects.

If the file is there, the finalizer writes its row and sets done. If not, it marks the upload failed and tells Noor to start again, so the job isn't queued forever.

A queue may also hand the same job out twice. The files table allows one row per upload, and done is set by a conditional write from finishing. So a second run changes nothing.

### Sending parts side by side {#side-by-side}

One connection often can't fill a lossy link, since it slows down after every lost packet. So the laptop sends a few parts at once, say four, each on its own connection. A drop still costs at most those few parts.

More than a handful just splits the link into slower streams. Parts may land in any order, because each carries its number.

### Two devices, and who may ask {#two-devices}

Noor's desktop and laptop may both pick up Harbour. Two sends of part 3 with the same bytes change nothing. If their copies differ, step 8's comparison catches that part.

A part replaced after the comparison makes storage refuse the join, since the join names each checksum. The finalizer then sets the upload back to uploading with a fresh lease, and the next status call asks for that part.

Only the upload's owner may call status, get presigned URLs or finish. Each URL names one upload, one part and its length, and expires in {{url_ttl_min}}. A URL that leaks can write only that one part, and only until it expires.

### The sweeper comes back {#sweeper-backlog}

After a week's stop, the sweeper finds a week of abandoned uploads past due, {{abandoned_per_day}} for each day. It frees them oldest first, a few hundred a second. That stays under the requests storage allows, and leaves room for live uploads.

A user who returns during the backlog finds the upload past its lease. Their part reports and finish are refused, since both check the lease by the database's clock. They hear plainly that it's gone, even before the sweep reaches it.

### Files far larger than ours {#bigger-files}

At {{part_size}}, the part limit caps a file at {{max_part_file}}. A larger file needs larger parts, so the laptop picks the size at start: the smallest standard size that fits the file under the limit.

Larger parts cost more per drop: a part of a few hundred megabytes takes minutes on a slow link.

### What breaks first {#breaks-first}

{{figure: breaks}}

At this load, nothing here is near a limit. About {{peak_part_rps}} at peak is modest for storage, and {{session_store_bytes}} is small for a database. At many times this load, here is what to watch.

Storage's request limits come first, since every part is a request. Spread uploads over many name prefixes, the opening letters of each stored name; storage splits its load by name. And have the laptop retry with backoff, waiting longer after each refusal.

The database grows with part rows, since paused uploads keep theirs. Split it by upload id, and drop part rows once a file is done.

The finalizer can fall behind a burst of finishes; its work is safe to repeat, so add more. The sweeper has its alarm.

### Other ways and next steps {#other-ways}

Scanning and making smaller copies of videos come next. Each reads finished files: the finalizer announces each new file, and they take it from there.

With several regions, copies of the system in different parts of the world, an upload goes to the nearest one. Its session lives there too, so a resume must reach the same region.

Quotas would check the file's size at start. The joined file's checksum could spot the same file sent twice.
