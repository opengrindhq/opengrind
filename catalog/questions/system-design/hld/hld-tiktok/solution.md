## The question {#question}

A short-video app lets people post clips from their phones. Others swipe through an endless page of videos picked for each of them. Design it: the upload, the playback, the choice of the next video, and the removal of a video that must come down.

{{figure: question}}

We'll follow one clip the whole way. Ines films a kite on a beach and posts it as Kite.

Ravi rides a bus on a slow link. He likes cooking and kites, and swipes every few seconds. Later, a dangerous stunt clip called Rooftop must come down.

Here's one problem to keep in mind. By the time Rooftop is reported, copies of it sit in our store, on servers in many cities, and on Ravi's phone, as {{fig:copies}} shows.

We can't be sure of reaching every copy. How do we stop it playing within two minutes? Step 10 answers it.

{{figure: copies@spread}}

## What we're building {#scope}

Ask before you design.

| You ask | They say |
|---|---|
| How many people use it, and how much do they watch? | {{dau}} open the app on a day, and each watches {{views_per_user_day}}. And {{uploads_per_day}} arrive. |
| What are the phones and links like? | Mostly phones, many on slow links. Assume a slow link moves {{slow_link_rate}}. |
| What should a swipe feel like? | The next video starts at once, with no black screen, even on a slow link. |
| What does personal mean? | Every page is picked for that person. A video they watched must not come back for {{seen_days}}. |
| How soon must a new upload be seen? | Within about two minutes of the creator starting to send it. And new videos must get viewers. |
| What happens when a video has to come down? | It must stop starting within about two minutes of the decision. The same clip posted again should be blocked. |
| Do I design the model that scores videos? | No. Take it as a service that scores a video for a person, and say what you ask of it. |

So we're building five things.

- Take an upload from a phone, and play it on any phone.
- Start a video in about a second on a slow link, and the next one at once.
- Serve an endless page picked for each person, with no repeat within {{seen_days}}.
- Show a new upload within two minutes, and give it viewers.
- Stop a harmful video within two minutes, and block the same clip posted again.

The feed is the service that sends each phone its next page of videos. A view is one video started. At peak, the feed answers {{peak_feed_qps}}. The peak is the busiest hour of the day, about twice the average.

Comments and likes are out of scope, and so are ads and messages. We also leave out live streams, editing inside the app, and training the model. We design for one region, one group of data centres in one part of the world. Go deeper comes back to several.

## The numbers that matter {#numbers}

Four numbers decide this design.

- A slow link brings {{slow_link_rate}}. So the first thing a phone fetches must be small, and a sharp picture can't be the only choice.
- At peak, phones pull {{peak_egress}}, from {{views_per_day}} at twice the day's average rate. Sending video is the biggest job by far, so it belongs on servers near phones.
- There are {{pool_videos}} worth showing, a month of uploads. No request can look closely at all of them, so a page is picked in passes, wide and cheap first.
- The feed answers {{peak_feed_qps}}: every view, ten to a page, at twice the average. It's the one request that computes, so its cost sets how many cores, a server's processors, we buy.

## Step 1: Post a clip and play it back {#first-post}

Ines posts Kite from her phone. Ravi opens the app, and Kite plays. Start with the least that does that.

> Think first: What's the least we need for Ines to post Kite and Ravi to watch it?

Her phone sends the file to an upload service. The service saves it in a video store. The store is **object storage**: a store that keeps big files by name, cheaply, and hands them out whole or in ranges, such as S3.

Then the service writes a row in a videos table, in an ordinary database. The row says whose video Kite is, and where its file lives.

```sql
CREATE TABLE videos (
  id        BIGINT PRIMARY KEY,
  owner     BIGINT NOT NULL,
  file      TEXT NOT NULL,       -- its name in the video store
  posted_at TIMESTAMP NOT NULL
);
```

{{figure: video-row}}

The feed answers Ravi's phone with the newest videos. His phone downloads Kite's file from the store, and plays it as it arrives.

```sql
-- the feed, for anyone: the ten newest
SELECT id, file FROM videos ORDER BY posted_at DESC LIMIT 10;
```

Why not keep the file in the row? Then the database would read and copy every byte of every play. Rows are small and many; files are big and read in long runs. Each belongs in a store built for it.

This works for a handful of people. But every phone gets one file at one quality, from one store, and one list. And Kite was filmed sharp, for a fast link, while Ravi's bus has a slow one.

## Step 2: Start a video on a slow link {#slow-link}

Kite's sharp quality plays {{sharp_rate}}: each second of video takes that many bytes. Ravi's link brings {{slow_link_rate}}.

> Think first: Kite plays faster than Ravi's link can bring it. What should we send him?

{{fig:one-quality}} puts the two side by side. For each second Ravi watches, only {{video_per_link_s}} of Kite arrives, so Kite stops and starts. Downloading the whole file first is worse: he'd wait many seconds for the first frame.

{{figure: one-quality}}

Compressing harder gives one smaller file. But one quality fits one kind of link: too soft on a fast one, or too big on a slow one.

| Option | Verdict |
|---|---|
| One file at Kite's sharp quality, played as it arrives | Breaks: the slow link brings less than a second of video each second, so it stalls |
| One small quality for everyone | Works at a cost: every phone on a fast link gets a soft picture |
| Several qualities, cut into short pieces, chosen piece by piece | Our pick |

So we make Kite at three qualities: small, middle and sharp. Then we cut each into short pieces of {{seg_s}}. Every piece is its own small file, named by video, quality and piece.

The page the feed sends lists each video's qualities and pieces. The player starts on the small quality, and times each piece. When pieces land well before they're needed, it moves up a quality; when one would take longer to arrive than it plays, it moves down.

A quality's bitrate is the bytes a second it plays. So this is **adaptive bitrate**: the player picks a quality for each short piece from how fast pieces are arriving.

{{figure: kite-pieces@qualities}}

Here's Kite on Ravi's bus. The small quality plays {{low_rung_rate}}, so its first piece is {{first_seg_bytes}}. The piece list came with the page, so this is the first fetch. It arrives in {{first_seg_s}}, and Ravi sees the first frame.

On an open road the link brings {{slow_link_rate}}, more than the middle quality's {{mid_rate}}. Pieces arrive ahead, so the player moves up.

Then the bus enters a tunnel, and the link falls to {{tunnel_rate}}. The next middle piece would take {{mid_tunnel_s}}, longer than it plays. So the player asks for a small one, which takes {{low_tunnel_s}}, and Kite keeps playing, as {{fig:kite-pieces}} shows.

{{figure: kite-pieces@tunnel}}

Why short pieces? The player can change quality only where a file starts, so short pieces let it follow the link every few seconds.

The picture softens instead of stopping, and we pay in storage. The three qualities take {{ladder_store_x}} what the sharp one alone would, and we keep the original too, to make new qualities later. Old videos few people watch can move to cheaper, slower storage.

Kite now starts in under a second. But Ravi swipes every few seconds, and each new video starts from nothing.

## Step 3: Start the next video at once {#next-swipe}

Ravi swipes from Kite to the next video. Its first piece takes {{first_seg_s}} on his link, so he sees a black screen, every few seconds.

{{figure: swipe@without}}

> Think first: Kite starts fast now. What makes the next video start just as fast?

A smaller first piece still crosses the slow link after the swipe, so a gap remains. The fetch must come before the swipe, and Ravi's page already says what's next.

So while Kite plays, the phone fetches the first piece of the next {{prefetch_depth}} on the page, at the small quality. This is **prefetching**: fetching the first piece of the next videos before anyone asks for them.

When Ravi swipes, the next video starts from the phone. Its later pieces arrive while the first one plays, as {{fig:swipe}} shows.

{{figure: swipe@with}}

On a slow link, the order of fetches matters. The player first keeps a few seconds of Kite in hand. Then it fetches the next first pieces, before it reads further into Kite or moves up a quality. So the next video is ready within seconds, and Kite never runs dry.

| Option | Verdict |
|---|---|
| Fetch the next videos whole | Works at a cost: most of those bytes are for videos Ravi swipes past after a second, and they slow the one he's watching |
| Fetch only the first piece of the next few | Our pick |

Little is wasted. A piece fetched ahead gets played when Ravi swipes on. Only when he closes the app, or the page changes, is anything lost: at most {{prefetch_waste}}, against {{view_bytes}} for one view. One more cost returns in step 10: a piece on Ravi's phone is a copy we don't control.

So far, though, every quality of Kite had to exist before anyone could play it. Ines is still waiting.

## Step 4: Get an upload live in two minutes {#prepare}

Kite must be visible within about two minutes of Ines starting to send it. Sending alone takes {{upload_s}} on her phone's link. Making every quality takes {{ladder_s}} more.

> Think first: Making every quality takes longer than the time we have. What must be done before Kite goes live?

Making them inside the upload request would hold Ines's phone open for minutes, and a dropped link would lose the lot. So the work moves off her request.

The upload service saves Ines's original in the store. It writes Kite's row with one more column, its state, which starts as processing. It puts a job on a queue, a list of jobs waiting for a worker to take them. Then it answers her phone.

Transcoders take jobs from the queue. **Transcoding** is turning an original video into the qualities and pieces phones play. A transcoder makes the small quality first, and a scan for harmful content checks it.

If the scan passes, Kite's row turns live. If not, it turns held, which hides it until a reviewer, a person on our safety team, looks. The sharper qualities follow, and the player uses each one as it appears.

{{figure: upload-path}}

{{fig:publish-clock}} times both ways. Going live only after every quality takes {{ladder_publish_s}}, past two minutes.

{{figure: publish-clock@every}}

Going live on the small quality takes {{publish_s}}: the upload, then {{prepare_s}} for the small quality and the scan.

{{figure: publish-clock@first}}

| Option | Verdict |
|---|---|
| Make every quality inside the upload request | Breaks: Ines waits, and a server is held for the whole job |
| Queue a job, and go live only after every quality | Works at a cost: upload to live takes {{ladder_publish_s}}, past two minutes |
| Cut the original into parts, and make them on many transcoders at once | Works at a cost: more machines per clip and a step to join the parts, while short clips are in time without it |
| Queue a job, and go live on the small quality | Our pick |

A burst of uploads could still leave Kite's small quality waiting behind others' sharp ones. So each upload makes two jobs: the small quality with its scan, then the rest. The queue hands out every first job before any second one.

What if a transcoder dies mid-job? It holds its job with a lease, a claim that lapses unless renewed every few seconds. The job leaves the queue only once all its files are written. If the transcoder dies, its lease lapses, and another takes the job.

Work done twice writes the same files, since they're named by video, quality and piece. And the row turns live only if it's still processing, in one conditional write. So a retried scan never sets a held or removed video live.

The feed now shows only live rows, and for its first minutes Kite plays soft even on fast links. Next, everyone watches, from all over the world.

## Step 5: Send video to phones everywhere {#far-phones}

At peak, phones pull {{peak_egress}}: {{views_per_day}}, each about {{view_bytes}}, at twice the day's average rate. All of it would leave one store, and every piece Ravi asks for would cross the world.

> Think first: Phones pull {{peak_egress}} at peak, from every country. Where should those bytes come from?

{{figure: egress@phones}}

More store servers in our one region could carry the bytes. But each piece would still cross the world to Ravi, and a piece slow to arrive is step 2's stall again.

So put copies near phones. A **CDN** is a set of servers in many cities that keep copies of popular files near the people asking. A server that keeps copies like this is a cache.

Ravi's phone asks a server in his city for Kite's piece. If it has the piece, it answers at once. If not, that's a miss: the server fetches the piece from our store once, and keeps it for the next viewer in that city.

{{figure: far-copies}}

| Option | Verdict |
|---|---|
| More store servers in our one region | Works at a cost: the bytes still leave one place, and each piece crosses the world |
| Copies near phones, the store only for misses | Our pick |

Short pieces suit this: everyone watching Kite asks for the same few files, so one copy in a city serves thousands.

The store still sends {{origin_rate}}: the {{cdn_miss_pct}} of bytes the CDN misses.

{{figure: egress@store}}

A new video's first viewers in each city wait for the store; Go deeper comes back to that. And copies we don't own now sit in many cities.

Kite reaches Ravi fast, but only if the feed picks it. And the feed still shows everyone the same newest videos.

## Step 6: Find videos close to Ravi's taste {#ravi-taste}

Ravi's page must be picked for Ravi: cooking and kites. There are {{pool_videos}} worth showing, and the feed answers {{peak_feed_qps}} at peak.

> Think first: How do we find a few hundred videos Ravi might like, out of hundreds of millions, in a few milliseconds?

Scoring every video for Ravi means {{pool_videos}} scores a request. Popular videos are cheap, but the same for everyone. Tags don't narrow it enough: millions of videos carry "cooking", in no order. And pages made ahead of time go stale, missing uploads and removals, and are wasted on people who don't come back.

The model service, which runs the model that scores videos, gives each video and each person an **embedding**: a short list of numbers that places it among the others. Close means similar.

Here's a tiny one, with two numbers: how much a video is about food, and how much about the sky. Pasta is (9, 1), Noodles is (8, 2) and Kite is (1, 9). Pasta and Noodles differ by a point on each number, so they're close. Kite is far from both.

Real embeddings have a hundred or so numbers, and nobody picks their meanings. A new video's comes from its picture, sound and caption, so Kite has one the moment it's live. Ravi's comes from what he watched.

{{figure: taste}}

An index is a structure built to find things without reading them all. Ours finds the {{retrieved}} whose embeddings are nearest Ravi's, in a few milliseconds. It finds nearly the nearest, not exactly, and that's what makes it fast.

The whole index is {{index_total}}: one small embedding per video. That fits in one big server's memory. So each index server holds a full copy, and we add copies to share the load.

How does Kite get in? The videos table has a change stream: an ordered feed of every change to its rows. The index reads it, so a row that turns live is findable within seconds.

| Option | Verdict |
|---|---|
| Score every video for Ravi | Breaks: {{pool_videos}} for every request |
| Show popular videos | Works at a cost: the same for everyone |
| Pull the nearest videos from an index | Our pick |

Being only nearly exact, the index can miss a good video. And the {{retrieved}} come back in rough order, while a page shows ten. Which ten?

## Step 7: Order a thousand candidates cheaply {#order-page}

The model service also has a full model, which predicts how long Ravi will watch each video. It's accurate and costly: one core scores {{heavy_rate}} with it.

> Think first: The full model is accurate and costly. Scoring a thousand for every request at peak takes {{one_stage_cores}}. What do we do?

We plan each core to be {{target_util}} busy at peak, leaving room for bursts. At that, scoring all {{retrieved}} a request takes {{one_stage_cores}}, mostly on videos never shown. The index's own order is free, but it knows closeness, not what Ravi will watch to the end.

So score in two passes. A cheap model scores all {{retrieved}}, and keeps the best {{heavy_kept}}. The full model scores only those, and the feed takes the top of its order for Ravi's page.

This is **two-stage ranking**: a cheap model narrows many candidates to a few, and a costly model orders those few.

{{figure: pool-to-page}}

Both passes together need {{two_stage_cores}}, planned the same way, as {{fig:cores}} shows.

{{figure: cores}}

| Option | Verdict |
|---|---|
| The full model on all {{retrieved}} | Works at a cost: {{one_stage_cores}}, mostly on videos never shown |
| A cheap pass first, then the full model on the best few | Our pick |

If the full model is slow or down, the feed sends the cheap pass's order. Ravi gets a slightly worse page, not an error.

What we give up: a video the cheap pass drops never meets the full model. So on a small sample of requests, the full model scores all {{retrieved}}. If the page would often differ, we widen the cheap pass.

Ravi's page is his own now. Then he closes the app on the bus, and opens it an hour later.

## Step 8: Never show Ravi a video twice {#no-repeats}

Ravi watched Pasta at 8:10 on the bus. At 9:10 he opens the app again. Pasta is still close to his taste, so the index finds it, and it comes back.

> Think first: Ravi comes back an hour later. How does the feed know what he has already watched?

A session is one stretch of using the app, from open to close. A seen list kept in the app fails, since each session starts empty. We need a record of what each person watched, on our side.

So first, the phone tells us. It sends view events, each a small record of a video id and how long it played. It sends them in small batches, and when the app closes. Any it couldn't send, it keeps and sends first next time, so Pasta's view arrives even if Ravi shut the app at once.

The feed appends these events to a view log: a list that only grows. Several readers, separate jobs, each work through it at their own pace. One updates Ravi's seen record, one his taste, and one each video's view count, which step 9 needs.

Readers run a few seconds behind. So the phone asks for its next page a few videos early, sending its unsent views and the ids it still holds. The feed drops those. Nothing repeats while the record catches up, and the next swipe never waits.

What is the seen record? A plain list holds {{seen_entries}} per person, so lists for everyone take {{seen_list_bytes}}.

Instead, each person gets a **Bloom filter**: a row of bits that answers "seen" or "not seen", sometimes wrongly "seen", never wrongly "not seen".

Each video sets a few bits, picked by hashes of its id: numbers made from the id that look random but never change for that id. To ask about a video, look at its bits. If any is clear, it's not seen; if all are set, it's called seen.

{{figure: ravi-set@two-videos}}

Here's a filter of sixteen bits, where each video sets three. Noodles sets bits 2, 7 and 11, and Pasta sets 4, 7 and 13. Asked about Pasta, all three are set: seen, so it's dropped.

{{figure: ravi-set@dumpling}}

Now Dumpling, which Ravi never watched. Its bits are 2, 4 and 13, all set by the other two, so Dumpling is hidden too. A watched video's bits are always set, so the filter never wrongly says "not seen".

A Bloom filter can't forget one video, since clearing its bits might clear another's. So Ravi keeps {{seen_filters}}, one per stretch of {{stretch_days}}. New views go into the newest, and a check looks in all of them.

The window is the last {{seen_days}}, the time a watched video stays off his pages. Once the window has passed a filter's last day, that filter is dropped whole, as {{fig:set-stretches}} shows.

{{figure: set-stretches}}

Each filter is sized for an average watcher. A heavy watcher would overfill it, and its mistakes would climb steeply. So a filter that reaches its size closes early, and a new one starts.

| Option | Verdict |
|---|---|
| Remember seen videos in the app, for the session | Breaks: a new session starts empty, so Pasta comes back |
| A list of ids per person in a store | Works at a cost: {{seen_list_bytes}} for everyone |
| A few Bloom filters per person, by stretch of the window | Our pick: {{seen_bytes}} for everyone |

The filters take {{seen_bytes}} for everyone, in memory, split by person across servers. Each server also saves them to disk every few minutes.

About {{seen_fp_pct}} of unseen videos are hidden by mistake, counting every filter. When most of the nearest are seen, the feed asks the index for more.

What can still go wrong? Since the oldest filter goes whole, a watched video stays hidden for between {{seen_days}} and {{seen_max_days}}. Before that, it comes back only if its view was lost with the phone, or a reader fell further behind than the phone's ids cover.

Ravi's page is fresh and his own, but built from videos the model knows. Kite has been live ten minutes, and nobody has seen it.

## Step 9: Give a new video its first viewers {#new-videos}

Kite is in the index, near Ravi's taste. But the full model scores a video partly by how long people watch it, and nobody has watched Kite. So it scores low, is never shown, and never gets watched.

> Think first: Kite has no views, and the model learns from views. How does it ever get its first?

Waiting for the model to learn won't work, since it never shows Kite. Showing every new video to everyone fails the other way: thousands of uploads a minute would fill every page.

This is the **cold start**: a new video, or a new person, with no history for the model to learn from.

So set aside {{fresh_slot_pct}} of the places on every page for new videos: those with fewer than {{test_impressions}}, by the log's view counts. The feed fills them from new videos near the person's taste, and Kite lands in one of Ravi's.

{{figure: page-slots}}

Once Kite has its views, how long people watched tells the model what it's worth. Then it competes with everything else.

Are there enough places? Each day brings {{uploads_per_day}}, and each needs {{test_impressions}} before the model can judge it. Out of {{views_per_day}}, that's {{fresh_needed}} of all views. We set aside {{fresh_slot_pct}}, so that's covered, with a little to spare.

{{figure: new-share}}

That's an average, though. Popular tastes have many viewers, and their new videos could soak up the places while niche clips starve. So new videos also sit in a small index of their own, and the feed picks the least-viewed of those near each person first.

The price: some places go to videos that turn out weak, so pages are a little worse. And if uploads grow faster than views, the places stop covering every new video. Then each test must get smaller.

Every video we pick now reaches phones fast, from copies in many cities and on phones. That's exactly what hurts when one must come down.

## Step 10: Stop a removed video starting {#take-down}

Now the problem from the start. Rooftop, a dangerous stunt clip, is reported, and a reviewer decides it must come down.

Its pieces sit on CDN servers in many cities, and its first piece is on Ravi's phone. It must stop starting within two minutes of that decision.

{{figure: copies@removed}}

> Think first: Rooftop must stop starting within two minutes, and we can't be sure of reaching every copy. What can we control?

Deleting the row and the files does nothing to the copies. A purge, a message telling every CDN server to drop a file, can be late or lost at one city, and then nothing stops that copy.

Making every cached copy expire within a minute sounds safe. But a video asked for less than once a minute per server then misses every time, and Ravi's piece is untouched.

We can't reach every copy. But every copy needs us to start: the phone gets its page from the feed, and the CDN serves only requests we allow. So make every copy useless without a pass, a permission to play that we can stop giving.

With each video on a page, the feed gives a **signed URL**: an address with an expiry time and a signature only we can make. That address is the pass. The signature is worked out with a secret key, a long random value that only our servers and the CDN hold.

One signature covers every file under the video's path, every quality and piece. It's good for {{token_ttl_s}}. The feed checks the row is live before it signs.

A CDN server checks the signature and the expiry on every request, cached copy or not. Neither is part of the cache key, the name the server files a copy under, so every viewer still shares one copy.

{{figure: edge-check}}

Now the removal. The review tool marks Rooftop's row removed. The change stream carries that to the index, and to the feed's copies of the videos table, which take the feed's many reads.

A stream can stall, so each copy carries a heartbeat: a row the table rewrites every second, sent down the same stream. The feed signs from a copy only if its heartbeat is within {{tombstone_lag_s}}. Otherwise it asks the table, and failing that, signs nothing: Ravi's next videos wait, but Rooftop never plays. So within {{tombstone_lag_s}} of the decision, Rooftop gets no new pass.

{{figure: takedown}}

A pass handed out just before that lives {{token_ttl_s}}. So Rooftop can start for at most {{exposure_s}} after the decision, whatever happens to a purge. We still send one, to free the space.

{{figure: exposure}}

Ravi's phone plays by the same rule. It times each pass from when it asked for the page or the renewal, on its own timer, so it doesn't matter if the phone's clock is wrong. It plays a piece fetched ahead only while that pass is good, and checks again each time a clip loops. It renews passes a few videos ahead, and Rooftop's renewal is refused.

| Option | Verdict |
|---|---|
| Delete the row and the files | Breaks: the copies don't know, and keep playing |
| Purge every CDN server | Works at a cost: a purge late or lost at one city leaves nothing to stop that copy |
| Every cached copy expires within a minute | Works at a cost: rarely watched videos miss every time, and the phone's piece is untouched |
| Short-lived signed addresses, checked on every request | Our pick |

A video already playing finishes the pieces it has, and renewals add feed requests. A stretch with no signal longer than {{token_ttl_s}} costs more: pieces fetched ahead lapse, so the next swipe waits for a renewal.

The removal is a write to the table, carried by its change stream, so it's never dropped. But CDN servers check expiry by their own clocks, so a few seconds of drift moves the bound that much.

Ten minutes later, Rooftop's account posts it again, trimmed by a second.

## Step 11: Block the same clip posted again {#same-clip}

Rooftop's account posts it again, a second shorter, with a colour filter. Its file has different bytes. So a hash of the file, a number made from all its bytes, matches nothing.

> Think first: The trimmed Rooftop has different bytes. How do we know it's the same clip?

One changed frame changes the whole hash. Blocking the account is worth doing, but the clip comes back from another account.

So the scan that runs before a video goes live also takes a **fingerprint**: a short summary of the picture and sound that stays nearly the same through small edits. Every video's fingerprint goes into a fingerprint index, which finds close ones fast. When a video is removed, its fingerprint also joins a removed list.

A new upload whose fingerprint is close to one on the list is held, not published, and goes to a reviewer.

{{figure: reupload}}

Copies posted before the removal are already live. So when a fingerprint joins the list, we search the fingerprint index for close ones, and hold those for review.

| Option | Verdict |
|---|---|
| Compare a hash of the file | Breaks: one changed frame changes the whole hash |
| Compare a fingerprint of picture and sound | Our pick |

A heavy edit gets past it, and reports and reviewers catch those. A close match that's really a different video waits for a reviewer.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Kite, from Ines's phone to live.

{{figure: flow-upload}}

The second is Ravi's next page on a normal day, then a swipe.

{{figure: flow-page}}

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: the first frame, choosing the page, and the removal. One way to use 45 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: scale, links, what personal means, how fast a removal must land |
| 8 | Steps 1 to 3: upload and play, pieces at several qualities, fetching ahead |
| 7 | Steps 4 and 5: the queue and going live, copies near phones |
| 15 | Steps 6 to 9: the index, two passes, no repeats, new videos |
| 10 | Steps 10 and 11: the removal's bound, and the same clip again |

Don't open with arithmetic. Do each sum where it decides something: the slow link against a sharp quality, the bytes at peak, the cores for scoring.

Expect a push on one of these, each answered under Go deeper.

- A brand-new person opens the app. What's on their first page?
- The full model goes down. What does Ravi see?
- Ines's link drops halfway through the upload. What happens?
- Every page checks each row is live. How does the table keep up?
- Nobody near Ravi has watched Kite yet. Who pays for the first view?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one clip, and let each stop on its path add one part.

1. Upload and play: an upload service, a file store and a videos table.
2. Ravi's bus: several qualities in short pieces, picked one at a time.
3. A swipe: the next first pieces, fetched ahead.
4. Two minutes to live: a queue, transcoders, and the small quality first.
5. Bytes everywhere: a CDN near phones.
6. Ravi's taste: embeddings and an index.
7. The cost of scoring: a cheap pass, then the full model.
8. No repeats: view events, a log, and Bloom filters by stretch.
9. New videos: a share of every page set aside for them.
10. A removal: short-lived signed addresses, checked on every request.
11. The same clip again: a fingerprint.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### A person with no history {#first-session}

A new person has no views, so no taste yet. Their first page comes from what's popular in their region and language, and from new videos.

Each swipe is a view event. The log reader that keeps taste updates their embedding within seconds. So after a few swipes, the index has somewhere to search near.

### When a part fails {#parts-fail}

Each failure has a fallback, and each one says what Ravi sees.

- The full model is slow or down. The feed waits a tenth of a second for it at most, then sends the cheap pass's order. After a run of timeouts, a breaker stops calling the model for a few seconds, then lets one request through as a test; a success closes it. Ravi gets a slightly worse page.
- The index falls behind. New videos show up late. Removals still hold, because the feed checks every row in a fresh copy before it signs.
- The change stream stalls. The copies' heartbeats go stale, so the feed asks the table itself, or signs nothing. Ravi waits for his next page, and Rooftop never plays.
- A server holding seen filters crashes. It reloads its last copy from disk and replays the log since then. Until it's back, the feed still drops the ids the phone sent, so Ravi may see an older repeat for a few minutes.
- A transcoder dies mid-job. Its lease lapses, another one takes the job, and pieces already written are skipped. Kite goes live a little later.

### Ines's link drops mid-upload {#dropped-upload}

The phone sends the original in chunks, small parts sent one after another. The upload service remembers which chunks arrived. When the link comes back, the phone asks where to resume, and sends the rest.

The phone also picks an id for the upload before it starts. If the link drops just as it sends "finished", it sends "finished" again with the same id. The service sees the id, and makes one video, not two.

### Reading a million rows a second {#row-reads}

Every page checks each row is live, so the feed reads {{meta_reads}} at peak. That's too many for one database.

So the feed reads copies of the videos table, kept up to date from the change stream. Each copy takes a share of the reads.

{{figure: row-reads}}

A copy lags the table a little, and its lag must stay inside the {{tombstone_lag_s}} a removal has to reach the feed. The heartbeat from step 10 shows each copy's lag. If a copy's heartbeat is older than that, the feed skips it. If every copy is stale, the feed reads the table itself, slower but exact.

### Videos nobody near you has watched {#cold-edge}

When Kite is new, every city's server misses its first piece. Each miss goes to our store, so a new video costs the store one read per city.

So the CDN servers in a region ask one middle server, a shared cache between the cities and the store. Many cities missing the same piece cost the store one read.

{{figure: middle-tier}}

A video that goes viral is the easy case: every city soon has it, and the store hardly sees it.

### Reviewers, reports and appeals {#reviewers}

Held uploads and reported videos go into a queue for reviewers. To size the team, count the videos held each day, and divide by what one reviewer clears in a day.

A video removed by mistake can be appealed. A reviewer sets its row back to live, and takes its fingerprint off the removed list. The feed signs passes for it again at once.

### Several regions {#regions}

Delivery is already near phones. For the rest, each region gets its own copy of the index, and the seen filters of the people it serves.

The videos table is copied to every region. A removal must reach every region's feed, so the bound from step 10 grows by the time the copy takes to cross. If a region's copy falls too far behind, its feed stops signing passes until it catches up.

### Showing creators their views {#view-counts}

Creators want to see how Kite is doing. A reader of the view log counts views per video, off the request path, and shows a fast count that may be a little off.

Phones can send a batch twice, so each event carries an id, and a nightly recount keeps one copy of each.
