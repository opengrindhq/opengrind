## The question {#question}

A video sharing service lets creators upload videos of any length. Viewers watch them on any device, with comments and likes beside them. Design how an upload becomes something every screen can play, and how a video starts quickly for a viewer far away. Then design how views and likes are counted, and what happens when a video goes viral.

{{figure: question}}

We'll follow one video through all of it. Ada films a video called Night Market on her phone, and uploads it on a bus. Kofi watches it on a train.

A week later it goes viral. A year on, hardly anyone watches it, but it must still play.

Here's one problem to keep in mind. The same evening, Ada's friend Ravi uploads a three-hour film. He wants it to play within minutes, just as Night Market does. Step 4 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How much video arrives, and from what devices? | About {{upload_hours_day}} a day, in videos of about {{avg_length}}, mostly from phones at about {{source_mbit}}. Some creators upload films hours long. |
| How much is watched? | About {{watch_hours_day}} a day. Evenings run at {{peak_factor}} the daily average. |
| How slow are the networks? | Many creators upload at about {{uplink}}. Many viewers watch on {{slow_link}} or less, and their speed changes while they watch. |
| How soon after an upload must a video play? | Within a few minutes, for an ordinary video. |
| How exact must views and likes be? | A total may be a few seconds behind. But a recorded view or like must never be lost or counted twice. Creators are paid by them. |
| How busy can one video get? | On the day it goes viral, one video can get {{viral_views}} at its height. |
| Is the delivery network part of this? | Assume one exists, with servers near viewers. Say what video asks of it. |

So we're building five things:

- An upload of any length, over any network, that finishes after a dropped connection without starting again.
- Versions of each upload that suit every screen and network.
- Playback on any device that starts fast, and keeps going when the network slows.
- Views and likes, never lost and never counted twice, with their totals.
- A video's page, with its title, description and comments.

An ordinary video should play within a few minutes of its upload, whatever its length. The first picture should show within a second or two. One viral video should hurt neither itself nor anyone else. And every video stays until its creator deletes it.

We're leaving out search and recommendations, and also live streams, ads and payments to creators. Rights and safety checks run somewhere in the design, but not how they decide. The delivery network's own design is a question of its own.

## The numbers that matter {#numbers}

Uploading and watching are different problems, and the numbers show how different.

At the evening peak, the busiest hours of the day, uploads arrive at {{ingest}}. That's large, but spread over many phones. The trouble is each phone's network. One upload from a phone on a bus takes {{upload_s}}, so a drop along the way is likely.

Watching is far bigger. At peak, viewers take {{egress}}, one stream each at an average of {{watched_mbit}}. That's hundreds of times the uploads, so it has to come from servers near viewers.

{{figure: load@in-out}}

One viral video gets {{viral_views}}. That's {{viral_over_row}} what one database row takes, so a view can't be a write to the video's row.

And every day adds {{day_ladder}} of versions, beside the originals. Nothing is deleted on its own, so what storage costs is part of the design.

## Step 1: Upload a video and play it back {#one-server}

Ada wants to share Night Market, and Kofi wants to watch it. Start with the least that lets both happen.

> Think first: What's the least we need so Ada can upload a video and Kofi can watch it?

Ada's app sends the whole file in one request to an upload service, a program on our servers that takes uploads. The service writes the bytes to **object storage**, such as S3: storage for big files, each kept whole under a name. Ours keeps {{replicas}} of each file on different machines, so one dead disk loses nothing.

The service also writes a record to a database. The record holds the video's id, its title, its owner and a state, uploading or ready. {{fig:video-record}} shows Night Market's record. Its file field points at the bytes.

{{figure: video-record}}

Why two places? A database is built for small rows that change and get searched. Files of hundreds of megabytes would crowd it out. Object storage is the reverse: cheap for big files that are written once and read whole.

Kofi opens Night Market's page. A video service reads the record and sends the page. His player fetches the file from storage. It starts playing once it has the file's index, the table of where each picture sits.

Views, likes and comments sit beside the record. A view adds one to the record's count, and a like adds a like row and one to its count. Comments are rows kept by video id, newest first.

This works on a fast, steady line. But one request carries the whole file, and one version plays on every screen. Every view is a write to one row. And Ada is about to upload on a bus.

## Step 2: Finish an upload after a dropped connection {#chunks}

Night Market is {{video_bytes}}. On the bus, Ada's phone sends at {{uplink}}, so the upload takes {{upload_s}}. Near the end, the bus enters a tunnel and the connection drops.

> Think first: Ada's upload is nearly done when the bus enters a tunnel. What should the drop cost her?

Our service stores a file only once the whole request arrives. Keeping part of it would mean tracking how far it got. So the drop throws away everything Ada sent. A retry takes just as long, and the bus has more tunnels, as {{fig:tunnel}} shows.

{{figure: tunnel@one-request}}

So send the file in pieces, and keep each one. Ada's app opens an upload session, a record of one upload in progress. It gives the file's size and a checksum of the whole file: a short code worked out from every byte. At the end, the checksum tells the server it holds exactly the file she sent.

Then the app sends chunks of {{chunk_bytes}}. Each chunk says where in the file it starts. The service stores the chunk, moves the session's count of bytes received, and only then answers.

A chunk is accepted only if its start equals the count. The check and the move are one conditional write to the session: a write that applies only if the count still holds what we expect. A repeat fails that test, so it's answered with the count instead.

Each copy of a chunk is stored under a name of its own, so a refused copy never overwrites the accepted one. The conditional write records which copy won. After the last chunk, the service joins the winners in order into one file.

{{figure: resume}}

After the tunnel, the app asks for the count and carries on from there, as {{fig:resume}} shows. A drop now wastes one chunk at most: {{drop_loss_s}} of sending. This is a **resumable upload**, an upload sent in pieces that are each kept.

{{figure: tunnel@chunks}}

The service also keeps a running checksum, saved with the count. So a resumed session never reads the file again. When the last chunk lands, the service checks the whole-file checksum. Only then does its last write change the record's state, so the next stage knows the file is ready.

| Option | Verdict |
|---|---|
| One long request, retried on a drop | Breaks: each try is as long as the last, and as likely to drop |
| Chunks sent straight to storage, on signed addresses that let the app write there for a while | Works at a cost: our servers carry none of the bytes, but we can't keep a running checksum or stop an upload midway, and progress follows one storage system's way of tracking parts |
| Chunks to our upload service, each acknowledged once stored | Our pick |

Sending straight to storage is common, and a fine answer. Ours costs more: all {{ingest}} of uploads passes through our servers at peak, and every chunk is a request. In return we get the running checksum, and a quota check on every chunk: a check that Ada hasn't gone past what she may upload.

The file now arrives whole and checked. But it's one version: Ada's original, straight from her phone.

## Step 3: Make a version for every screen and network {#ladder}

Kofi watches on a train, where his phone gets {{slow_link}}. Night Market's original is {{source_mbit}}. So each second of video takes several seconds to fetch, and the picture keeps stopping.

> Think first: Kofi gets {{slow_link}}, and the original is {{source_mbit}}. What do we have to make from Ada's file?

{{figure: ladder@original}}

The phone can't shrink the video for itself. To shrink it, the phone must first download the original, and that needs more speed than its line has. And one smaller version for everyone fails at both ends: too big for the slowest networks, and too soft for a television.

So we encode each upload into several versions. Encoding turns a video into a new file at a chosen size and bitrate, the bits a second it takes to play. We make six versions, called rungs, from {{r144}} for the weakest networks to {{r1080}} for large screens. Together they're a **bitrate ladder**.

{{figure: ladder@rungs}}

No rung is larger than the original. Every rung is made first in a widely supported format, so old devices can play it. The six together come to {{ladder_mbit}}, a little more than the original.

For now, one encoder, a machine that runs the encoding, takes the whole checked file and writes every rung. The record's state now goes uploading, processing, ready. The upload service's last write sets processing, and the encoder finds its work among records in that state. Rights and safety checks run beside the encoding, and the video goes public only once they pass.

This is where Ravi's film comes in. One machine does all of a video's work, and the work grows with the video's length.

## Step 4: Have every video ready in minutes {#parallel}

Encoding every rung of one second of video takes {{encode_cost}}. A core is one of a machine's processors, running one task at a time. On one core, Night Market takes {{serial_s}} and Ravi's film {{film_serial_s}}.

> Think first: Ravi's film takes {{film_serial_s}} on one core. How do we make it play within minutes?

A faster machine cuts every wait by the same factor. But the wait still grows with the length.

| Option | Verdict |
|---|---|
| One machine for each video | Breaks: the wait grows with the length, {{serial_s}} for Night Market and {{film_serial_s}} for Ravi |
| One task for each rung | Breaks: the top rung is most of the work, so one machine still encodes the whole video at full size |
| One task for each few seconds of video and group of rungs | Our pick |

So cut the work by time. A small job, the coordinator, cuts the original into slices of {{piece_s}}. Each slice becomes two tasks on a queue, a list of work that encoders take from. One task is the three low rungs, and the other is the three high rungs.

A video can't be cut just anywhere. Most pictures in a video file are stored as changes from the picture before. A **keyframe** is a picture stored whole, so playing or cutting can start there.

A task writes its seconds of each rung as segments: files of {{segment_s}} each, named by video, rung and time. Every slice starts on a mark, a moment where one segment ends and the next begins. The encoder reads from the original's last keyframe before the mark, and writes from the mark on. Each rung it writes starts with a keyframe of its own, so the slices join cleanly.

{{fig:pipeline}} follows one original through.

{{figure: pipeline}}

Night Market becomes {{pieces}}, and Ravi's film {{film_slices}}. With a free core for each task, either is done in about {{parallel_s}}, as {{fig:encode-wait}} shows. The wait no longer grows with the length.

{{figure: encode-wait}}

Free cores have to exist, though. Every day's uploads, at {{encode_cost}} for each second of video, need {{encoder_cores}} at the evening peak. We run that many, plus some spare. In a burst beyond it, high tasks wait, and videos still go ready on their low rungs.

Low rungs are cheap, so every low task waits in the queue ahead of any high task. The coordinator marks each task done by its id in the record, so a task reported twice counts once. When every low task is marked, it writes a manifest, the list of each rung's segments, and marks the video ready. The high rungs join the manifest when they finish.

An encoder can die halfway through a task. So an encoder holds each task for a short time, and must keep renewing its hold. If it dies, the hold runs out, and another encoder redoes the task under the same names.

All this has a price: many small tasks to schedule, a coordinator to keep track, and cuts that must line up in every rung. But Night Market is ready. Now Kofi has to get it, from far away.

## Step 5: Serve video from near the viewer {#edge}

At the evening peak, {{viewers}} are watching at once, each at about {{watched_mbit}}.

Together they take {{egress}}, {{egress_over}} what arrives from creators. And Kofi is an ocean away from our storage. Every round trip there adds to his wait.

> Think first: Kofi presses play, far from our storage. Where should the bytes come from?

Uploads, at {{ingest}}, can all come to one place. They're a small share of the traffic, and a creator is waiting on the encoding anyway. Watching can't. Each round trip delays Kofi's first picture, and {{egress}} is far too much to leave one place.

More storage servers would still sit far from Kofi. Copying every video to every region, a large area such as a continent, wastes nearly all the copies. Most videos are rarely watched.

So we serve segments from a **CDN**, a content delivery network: servers near viewers that keep copies of what they're asked for. Its edge servers sit in many cities. A shield in each region answers what an edge misses, a request for a segment it doesn't hold. Only the shield reads our storage.

{{fig:edge-path}} follows one request.

{{figure: edge-path}}

A segment never changes once it's written, so an edge can keep one for a year without it going stale. Only the small manifest changes, so edges keep it for a few seconds.

A viral video brings one more case. A new segment of Night Market is asked for by many edges at once. The shield fetches it from storage once, and the other requests wait for that copy.

The page still comes from our video service. It keeps each record in a cache, a fast copy in memory. A title and description rarely change, so the copy lives a minute. The counts in the record change with every view, so for now the page reads those from the database each time.

For now, too, the player picks one rung when the video starts, from the screen's size.

What's left over: a segment that neither edge nor shield holds is read from storage. The network answers {{cache_hit}} of segment bytes, so storage still serves {{storage_reads}}, as {{fig:load}} shows.

{{figure: load@storage}}

That one rung chosen at the start is the next weak spot. On the train, Kofi's speed is about to fall.

## Step 6: Keep playing when the network slows {#player-picks}

A minute in, Kofi's player is on the fifth rung, one below the top, at {{r720}}. Its buffer, the video fetched ahead of what's playing, is full at {{buffer_s}}. Then his speed drops to {{slow_link}}.

> Think first: A minute in, with a full buffer, Kofi's speed falls to {{slow_link}}. What should happen next?

At a fixed rung, the player now takes in less than a second of video for each second it plays. The buffer runs dry in {{stall_s}}, and the picture stops, as {{fig:stall}} shows.

{{figure: stall@fixed}}

| Option | Verdict |
|---|---|
| One quality for the whole video | Breaks: even a full buffer lasts {{stall_s}} once the speed falls below the rung |
| The edge picks the rung | Works at a cost: it sees only its side of the connection, not the buffer, and must keep state for every viewer |
| The player picks, segment by segment | Our pick |

So the player picks the rung for every segment. This is **adaptive bitrate**: the player choosing the version of each next few seconds. It times each segment it fetches, and judges speed over its last few. Before the next, it takes the highest rung at or under {{safety}} of that speed.

On the slow train, the measured speed falls within a few segments. Then the player takes {{slow_pick}} at most: the fourth rung, which fits. The buffer dips while the slow segments arrive, then fills again.

{{figure: stall@picks}}

The same rule makes the start fast. On a slow network, a first segment of the top rung takes {{start_high}}. The second rung's takes {{start_low}}. So the player starts on the second rung, and climbs one rung at a time while its buffer is still low.

A switch needs one thing. Every segment of every rung must cover the same seconds as its partner in the other rungs, and start with a keyframe. Otherwise the player jumps, or waits for a picture it can start from.

{{figure: aligned}}

So we go back to step 4. Each task now forces a keyframe at every mark of {{segment_s}}, in every rung, not only where its slice starts. {{fig:aligned}} shows two rungs cut at the same marks, and one cut where scenes change.

Forced keyframes take a few percent more bits, and every player needs the logic. In exchange, on a slow line the picture goes soft rather than stopping.

A week later, Night Market goes viral. Every view still adds one to its row.

## Step 7: Count the views of a viral video {#view-log}

At its height, Night Market gets {{viral_views}}, and each adds one to its row. One database row takes about {{row_writes}}. So the row gets {{viral_over_row}} what it can take.

{{figure: hot-row@rates}}

> Think first: Night Market gets {{viral_views}}, and one row takes {{row_writes}}. Where do those views go?

A bigger database won't help, since every write still lands on the same row.

| Option | Verdict |
|---|---|
| Add one to the row for every view | Breaks: {{viral_over_row}} what one row takes |
| Spread each video's count over many rows | Works at a cost: how many rows a video gets is decided in advance, and every page load adds them all up |
| Add up views in each server's memory, and write every few seconds | Breaks: a crash loses views we already said were saved, and creators are paid by them |
| Append to a log, and add up before writing | Our pick |

First, when is there a view? After half a minute of playing, the player reports one, with a view id it makes. The video service appends it to an **event log**, such as Kafka: a list of events, records that something happened, that only grows and that readers work through in order. The service answers once several copies of the log hold the view.

The log is split into parts by video id. A hash of the id, a number worked out from it, picks the part. So every view of Night Market lands in one part, in order. Each event there gets the next number, its log place.

That part takes all {{viral_views}}, under the {{part_rate}} one part takes, as {{fig:hot-row}} shows.

{{figure: hot-row@part}}

A counter reads each part in order. It adds up each video's views from the last {{flush_s}}, then writes each video's new total once. Night Market's {{folded_views}} become one write, as {{fig:fold}} shows.

{{figure: fold}}

Totals live in a counts store, a database kept for counts alone, apart from the record. So a busy count never touches the cached page. Most videos get a view or two per batch, so adding up saves them little. At peak, about {{active_videos}} get a view in each batch, so the store still takes {{count_writes}}.

That's more than one machine takes, so the store is split by video id over {{count_shards}}. Each is a shard, holding its share of the videos. A shard keeps copies on other machines, and a write counts once several have it, so losing a machine loses no total.

Likes go the same way for now. The service writes the like row in the counts store, and appends a like event.

Totals are now seconds behind, which was allowed. But two gaps remain. The counter can crash and read part of the log again. And a player that missed an answer sends the same view twice.

## Step 8: Count each view once through a crash {#count-once}

The counter writes Night Market's new total, then crashes before saving how far it got. It starts again from an older place in the log, and adds the same views again. Meanwhile Kofi's player, which missed an answer, sends one view twice.

> Think first: The counter wrote a batch and crashed before saving where it got to. What stops it adding that batch twice?

Saving its place right after every write doesn't fix it. The crash can still fall between the two writes. What we want is **idempotency**: adding an event twice has the same effect as adding it once.

So make the row remember. Night Market's row keeps, beside its total, the log place of the last event added. The counter changes the total and the place in one write, to that one row. The write applies only if the row still holds the place the counter read.

{{figure: replay@crash}}

{{fig:replay}} walks through it in small numbers. Night Market's row holds 1,200 at place 40, and the counter adds events 41 to 45.

It writes 1,205 at place 45, only if the row still says 40. Then it crashes before saving its own progress, which last said 38.

{{figure: replay@restart}}

It starts again at 39. Events 39 to 45 are at or before the row's place, so it skips them. Event 46 is the first it adds. The total ends right, at 1,206.

The place catches replays, but not a view sent twice. A resent view is a new event, at a new place, with an old view id. So the counter drops any view id it has seen in the last {{dedupe_s}}.

{{figure: replay@resend}}

Those ids live in memory, so a restart loses them. A restarted counter rebuilds them first. It rereads the last {{dedupe_s}} of log before its saved place, adding nothing, only noting each view id.

Then it reads on. An event its row already holds is skipped, but its id is noted too. So a repeat on either side of the crash is still caught.

This costs memory: the counter keeps every view id of the last {{dedupe_s}}, and a restart rereads that much log. A repeat sent later than that reaches the page's total. So the page is exact for resends within that time, and the creator's own numbers, which pay creators, check the whole log.

Views are settled. A like is still two writes: a row and an event.

## Step 9: Record a like once through a crash {#likes}

Kofi likes Night Market. The video service writes his like row, then crashes before appending the like event. His app retries, finds the row, and changes nothing. The total is one short for good.

> Think first: The service writes Kofi's like row and crashes before telling the log. How do we make sure the like counts, once?

This is a **dual write**: one change written to two systems, which a crash can leave half done. {{fig:like}} shows Kofi's like going wrong.

{{figure: like@two-writes}}

A transaction would help, a group of writes that land together or not at all. But one transaction works inside one system only.

| Option | Verdict |
|---|---|
| Write the row, then append the event | Breaks: a crash between them leaves a row with no event, and the total stays short |
| Append the event, then write the row | Breaks: a crash between them counts a like with no row, so Kofi's unlike finds nothing to remove |
| One transaction over the row and the log | Breaks: they're separate systems, with no transaction across them |
| Write the row and a pending event together, and relay the event later | Works at a cost: nothing is lost, but it needs a relay, and the relay can send an event twice |
| Append only, and let the counter write the row | Our pick |

The fourth option is often called an outbox. The pending event waits in a table beside the row, and a relay, a small job, appends it to the log later. It's a sound answer, but repeats still need handling. Ours is simpler: give the like one writer.

The video service only appends a like or an unlike to the log, and answers once the log holds it in copies. The counter becomes the only writer of like rows.

For each video in a batch, the counter writes the like rows, both totals and the log place in one transaction. It applies only if the place is still the one the counter read, as in step 8.

{{figure: like@log-only}}

The like rows live in the counts store, in the same shard as the video's counts row. So the transaction never crosses machines. A like whose row is already there changes nothing, and neither does an unlike with no row. So a repeat is harmless, and the total always equals the rows.

Kofi's like row now appears seconds after he taps. Until then, his app shows the heart from its own state. Night Market is counted right. A year on, almost nobody watches it, and it still sits in every rung, in {{replicas}}.

## Step 10: Keep a year of videos affordable {#tiers}

Every day adds {{day_orig}} of originals and {{day_ladder}} of rungs, and nothing is deleted on its own.

At {{raw_tb_cost}} a terabyte a month, in {{replicas}}, keeping one year of uploads costs {{cost_hot}}. Each year adds as much again to the monthly bill.

> Think first: Keeping one year of uploads costs {{cost_hot}}, and each year adds as much. Which bytes need to be where they are?

Deleting unwatched videos isn't allowed: the platform never deletes a video on its own. Compressing every rung harder gives every viewer a worse picture, to save on videos nobody watches.

Instead, store bytes by how often they're read. Each kind of storage is a **storage tier**, priced by how fast and how safely it keeps bytes.

> Know first: erasure coding splits a file into pieces, plus a few parity pieces worked out from them, each on a different machine. With six pieces and three parity pieces, say, any six of the nine rebuild the file. It survives lost disks as full copies do, on about half the disk, but reads are slower.

An original is read only to encode again. So it moves to parity storage, disks kept this way, at {{ec_overhead}} its size instead of {{replicas}}. That alone brings the bill to {{cost_cold_orig}}.

Only {{warm_share}} of videos are still watched after their first month. The counter keeps each video's last day with a view in its counts row. A nightly job finds the videos nobody has watched for a month.

For those, we keep the three low rungs, {{low_share}} of the rungs' bytes, on parity disks. The manifest drops the higher rungs first. Their files go a day later, so a player still holding the old manifest never asks for a file that's gone.

The bill comes to {{cost_trimmed}}. {{fig:cost}} draws the three, to scale.

{{figure: cost}}

| Option | Verdict |
|---|---|
| Keep every rung of every video in full copies | Works at a cost: {{cost_hot}} for one year of uploads, and each year adds as much |
| Delete videos nobody watches | Breaks: the platform never deletes a video on its own |
| Keep originals on parity disks, and trim unwatched videos to low rungs | Our pick |

We never trim the original. A rung made from another rung loses quality, so a video that came back could never look sharp again.

A trimmed video that gets watched again plays soft at first. Once its views climb past a set level, we encode its higher rungs again from the original. That's about {{serial_s}} of one core for a video like Night Market, done across tasks in about {{parallel_s}}. The new segments get new names, so no edge serves an old copy.

{{figure: video-age}}

{{fig:video-age}} follows Night Market's bytes over its first year. That's the last change: each part of the final design answers one stop on its way.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. The first is one upload, end to end.

{{figure: flow-upload}}

1. Ada's app opens a session with Night Market's size and checksum, and gets an id and a chunk size.
2. It sends chunks in order. The service stores each, moves the count, and answers.
3. After the tunnel, the app asks for the count and carries on from there.
4. The last chunk lands, the whole-file checksum matches, and the service marks the record processing.
5. The coordinator finds it, cuts it into slices, and queues every low task ahead of the high ones.
6. When every low task is done, it writes the manifest and marks Night Market ready. The high rungs follow.

The second is one playback, from the page to the view.

{{figure: flow-watch}}

1. Kofi's app asks the video service for the page, and gets the record and the manifest's address.
2. The player fetches the first segment of the second rung from a nearby edge.
3. Before each segment, it picks the rung that fits its measured speed and its buffer.
4. After half a minute of playing, it reports the view with an id it made.
5. The video service appends the view to the log, and answers once the log holds it in copies.

The third turns views and a like into totals.

{{figure: flow-count}}

1. The counter reads Night Market's part of the log in order, dropping view ids it has seen.
2. It adds up the views of the last {{flush_s}}, and Kofi's like.
3. In one transaction, it writes Kofi's like row, both totals and the log place, only if the row still holds the place it read.
4. The page reads the totals from the counts store, a few seconds behind.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Most candidates quickly draw the upload, the storage and a delivery network. The round is about what happens between those boxes. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how much arrives, how slow the networks are, how exact the counts must be |
| 3 | Step 1: a first design |
| 7 | Step 2: an upload that survives a drop |
| 10 | Steps 3 and 4: the rungs, and encoding in slices |
| 8 | Steps 5 and 6: serving from near the viewer, and the player's choice |
| 10 | Steps 7 to 9: counting views and likes |
| 2 | Step 10: what storage costs |

Work in bytes, not requests, and do each sum where it decides something. Here, that's one upload on a weak network, watching against uploading, the viral row, and a year of storage.

Expect a push on one of these. Each is answered under Go deeper.

- Two devices resume one upload at once. What happens?
- A three-hour film arrives when every core is busy. Who waits?
- A viewer jumps to the middle of a long video. What does the player fetch?
- Two counters read the viral video's part for a few seconds. What reaches its row?
- A creator deletes a video. What has to happen, in what order?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one video, and let each stop on its way break the design before.

1. One server stored a file and played it back, with a record beside the bytes.
2. A tunnel: chunks, each kept, and a count to resume from.
3. A slow train: six rungs, from tiny to sharp.
4. A three-hour film: cut into short slices on many cores, with the low rungs done first.
5. A viewer far away: a CDN with edges and a shield.
6. A speed that falls: the player picks a rung for every segment.
7. A viral video: a log, and totals added up before they're written.
8. A crash and a resend: a log place in the row, and recent view ids.
9. A like half written: the log is its only way in.
10. A year of storage: originals on parity disks, unwatched videos trimmed.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### When an upload goes wrong {#upload-trouble}

Ada starts the upload on her phone, then opens the app on a tablet, which resumes the same session. Both send the chunk at the count, each copy under its own name. The conditional write lets one win. The other is refused, gets the new count, and carries on from there.

A file edited between tries fails the whole-file checksum at the end. The session is thrown away, and the app starts a new one. Sessions nobody finishes expire after a week, and a nightly job deletes their chunks.

The same file uploaded twice gets two records, since a creator may mean two videos. Its checksum lets us notice, and the second can share the first one's bytes. Shared bytes keep a count of the records that use them, and go only when that count reaches none.

Chunks go in order for a reason. Chunks taken in any order need a list of what arrived, with gaps in it. In order, progress is one number.

Encoding can't start while the upload is still arriving. Many phone files keep their index at the end, so the start can't be read until the last chunk lands.

### An encoder dies, and a burst of uploads {#encoder-dies}

Step 4 had an encoder hold each task and keep renewing its hold. That hold is a **lease**: a claim on a task that runs out unless its holder renews it.

{{figure: lease}}

If an encoder dies halfway, some segments of its task are already written. Another encoder writes them all again under the same names. A segment is replaced whole, so no player sees half of one. And the manifest lists segments only once their task is done.

In a burst, the queue puts the low tasks of every new upload ahead of any high task. It also takes tasks from uploads in turn. So Ravi's {{film_slices}} don't hold up anyone else. Each upload gets its share of cores, and his film plays once its low rungs are done.

The coordinator can restart too. It finds its work as the encoder did, from records marked processing. Task names are fixed, so a restart queues nothing twice.

A file that can't be read fails its first task. The upload is marked failed and Ada is told, rather than the task going round forever. Where two slices join, each was cut from a keyframe, so the seam is invisible.

### Sound, old devices and newer formats {#sound-formats}

Sound is its own track, cut into segments at the same marks as the picture. The player fetches the two side by side, so a rung switch never touches the sound.

Every rung is made first in a widely supported format, so old devices play it. Newer formats squeeze the same picture into fewer bits, but take far longer to encode. So we make them only for videos watched enough to pay for it, after their views climb past a set level.

### Seeking, noisy speeds and shared lines {#seek-and-noise}

Kofi jumps to the middle of a long video. Every segment is {{segment_s}} long in every rung, so the manifest says which segment covers that moment. The player drops its buffer, fetches that segment on a low rung, and climbs again.

One slow segment shouldn't make the player drop a rung. That's why it judges speed over its last few segments, not the latest one. With a full buffer it rides out a short dip, and steps down only if the speed stays low.

Two players on one home line each see half the speed, and each picks a rung that fits. A rung not yet encoded isn't in the manifest, so no player asks for it.

### A viral day, end to end {#viral-day}

On Night Market's viral day, each region's shield fetches every new segment once. Many requests for one missing segment wait on that single fetch. This is **request collapsing**.

The page is the next load. The record is cached for a minute at the video service. The totals are read apart from it and cached for a few seconds. The first page of comments is cached too, since nearly everyone reads only that.

Records and comments outgrow one database too. Records are split by video id. Comments are kept by video and time, and the next page starts from the last comment seen. So a deep page costs no more than the first.

The counting holds as step 7 showed. Night Market's part of the log takes all its views, and the counter writes its row once every {{flush_s}}.

Across every video, the evening peak brings {{peak_views}}, with a view lasting about half an average upload. One part takes {{part_rate}}, so the log needs {{log_parts}} at the least. We run many more, so a viral video's part keeps room to spare.

Counters share the parts out between them. The view ids of the last {{dedupe_s}} come to {{id_memory}} in all, and each counter holds only those of its own parts.

### Moving a log part between counters {#counter-handover}

When counters are added or replaced, parts of the log move between them. For a few seconds, the old and the new counter may both read Night Market's part, from different places.

Both write only if the row still holds the place they read. Whichever writes first wins. The other's write is refused, so it reads the row again and skips the events already in. A late batch from the old counter can't add them twice, since its place is now out of date.

Before it counts, the new counter rereads the last {{dedupe_s}} of the part, noting view ids, just as a restarted one does. So a view resent just before the move is still caught.

### Deleting and private videos {#delete-private}

Ada deletes a video. The service marks its record deleted and drops it from the cache, leaving a short marker in its place. The marker stops a reader that fetched the old record a moment earlier from caching it again.

Then a job, working from records marked deleted, removes every rung, the manifest and the original. It also tells the delivery network to drop every copy.

{{figure: delete}}

A private video needs its segments kept from strangers. The page hands out a **signed URL** for the video: an address that carries a signature and works only until a set time. The signature covers every file of that video. The player sends it with each segment request, and renews it before it runs out.

The edge checks the signature before it serves a segment. It leaves the signature out of the cache key, the name a cached copy is filed under. So viewers still share one copy of each segment. Private records also stay out of shared caches.

### The creator's own numbers {#creator-counts}

The page shows the totals the counter writes, seconds behind. The creator's own numbers come later, from a job over the same log. It drops repeated view ids across the whole log it pays from, not just the last few minutes.

It also removes views that look automated, such as thousands from one address in a minute. So the count Ada sees can drop a little the next day.
