## The question {#question}

Design a video streaming service. Subscribers watch on TVs, phones and laptops, in many countries. They press play and expect the picture at once, even on a weak link.

They pause on one device and pick up on another. Studios send new titles every day, and they require the video to be locked. Show how a title is prepared, sent and played, and how rights, progress and the screen limit are kept.

{{figure: question}}

Here's one problem to keep in mind. Priya's family shares one plan, which allows {{max_screens}} at once. Mum is on the kitchen TV, Dad on his laptop, and her brother Dev on his tablet. Priya is on her phone in bed.

Her phone's battery dies in the middle of an episode, so it never says it stopped. She switches on the TV in her room and presses play, as {{fig:dead-phone}} shows. When does the family get that screen back? Step 10 answers it.

{{figure: dead-phone@four-screens}}

## What we're building {#scope}

| You ask | They say |
|---|---|
| How many people watch, and how big is the library? | About {{subscribers}} pay, and at the evening peak about {{peak_share}} of them are watching. The library holds about {{asset_count}}, an hour each on average. |
| Which devices, and how fast are their links? | TVs, phones and laptops. A home link runs from {{slow_mbps}} to {{link_mbps}} and up. The best picture needs {{top_mbps}}. |
| How fast must a play start? | The picture should appear within about a second on a typical link. |
| How many new titles come in, and how soon must they play? | About {{new_assets_day}}, as master files from studios. Studios often deliver close to launch, so each must be ready within {{ready_h}} of arriving. |
| How exact must progress be? | Exact for each profile, across devices. Losing up to a minute in a crash is fine. Going backwards, or jumping to another device's old spot, is not. |
| Is there a limit on screens? | A plan allows {{max_screens}} at once. The limit must hold even when a device dies without saying so. |
| How are viewing rights decided? | By plan, country and the dates the studio allows the title, checked when a play starts. Studios also require the video to be encrypted: scrambled so that only a key unlocks it. |

So we prepare each title once for every screen and link, and offer it only when all of it is ready. A play starts within about a second and follows the link. It resumes on any device at the right spot. Rights are checked at play, and the screen limit holds.

We're not building recommendations, search, billing, uploads by members, live events or downloads for offline viewing.

We'll follow one title, Low Tide, a new series that launches on Friday at 21:00.

## Step 1: Play a title from one file {#one-file}

Priya presses play on Low Tide in the living room. Start with the simplest design that plays it.

> Think first: What's the simplest way to let Priya watch Low Tide on her TV?

A studio sends Low Tide as a master file. It keeps every frame nearly whole, so it needs far more bits a second than any home link carries. We can't send it as it is.

So we compress it once, into one file. Compression keeps what the eye needs, and stores only what changes from one frame to the next. Compressing video is called encoding, and the program that does it is an encoder.

The file now has a **bit rate**: the bits a second it needs to play smoothly. A link that carries less can't keep up, and the picture stops to wait.

We keep the file in a video store: cheap storage for big files. A catalog table lists the titles. A web server answers the app, sending the list of titles and the file.

The app asks for the file a piece at a time, and plays while the rest arrives. Priya doesn't wait for the whole episode.

{{figure: links@one-file}}

{{fig:links}} puts the file's bit rate beside two links. The living-room TV's is fine; a weak phone link's isn't. One file means one quality for every screen and every link.

## Step 2: Make the picture fit every link {#renditions}

The TV and the phone want different files.

> Think first: Low Tide's best picture needs {{top_mbps}}, and a phone on a weak link gets {{slow_mbps}}. What do we store?

| Option | Verdict |
|---|---|
| One middle quality for everyone | Works at a cost: the TV gets a blurry picture, and the weakest links still can't keep up |
| Encode a copy for each device when it presses play | Breaks: encoding a title takes many hours of computer time, and a play must start in a second |
| Make every version once, ahead of time | Our pick |

So we encode the title several times over: the same picture at different sizes and bit rates. Each version is a **rendition**: one picture size at one bit rate. We make {{ladder_renditions}}, from a small one for a weak phone link to the top one for a big TV.

{{figure: links@renditions}}

When a play starts, the device picks the best rendition its link carries, and no bigger than its screen needs. {{fig:links}} shows a few of Low Tide's renditions beside the two links.

Storage pays for this: {{library_bytes}} for the whole library. That's cheap next to what we send, and it's written once.

But the device picks only at the start. If the link changes in the middle of a play, it's stuck with its choice.

## Step 3: Switch quality in the middle of a play {#segments}

Priya is watching Low Tide on her phone in the living room. Ten minutes in, she carries it to her bedroom, and the link falls.

> Think first: Priya's link falls ten minutes in. How can her phone move to a smaller rendition without a jump in the picture?

Jumping to the same second in the smaller file fails, because of how compressed video is stored.

> Know first: a compressed video stores a full picture now and then, and only the changes in between. A frame stored whole is a **keyframe**. A decoder, the part of the player that turns the bits back into pictures, can start only at a keyframe.

{{figure: frames}}

In {{fig:frames}}, every frame between two keyframes leans on the ones before it. Start in the middle, and the decoder has nothing to apply the changes to.

{{figure: switch@jump}}

Two renditions encoded separately put their keyframes in different places, as {{fig:switch}} shows. Jump across where the link falls, and the smaller file has no keyframe there.

So we cut every rendition into small files at exactly the same moments. Each **segment** is {{segment_s}} of one rendition, stored as its own file, and it starts with a keyframe. The boundaries between segments fall at the same moments in all {{ladder_renditions}}.

{{figure: switch@cut}}

Now the player can move to another rendition at any segment boundary. The next segment starts with a keyframe, where the last one ended, so the picture carries on.

A small file, the manifest, lists the renditions, their bit rates and their segments by name. Sound and subtitles are separate tracks, cut at the same moments and listed there too.

{{figure: manifest}}

| Option | Verdict |
|---|---|
| Jump to the same second in another rendition's file | Breaks: the decoder can't start between keyframes, and the files don't share them |
| One file per rendition, with a list of where its keyframes sit | Works at a cost: the keyframes must still line up, and each request reads a range of a huge file |
| Separate segment files, cut at the same moments | Our pick |

The price is care at encoding time: every rendition needs its keyframes at the same moments. And a title becomes thousands of small files, each written once and read by name.

Who makes all these files for each new title, and how fast?

## Step 4: Prepare a title in hours {#prepare}

Making every rendition of one title takes {{core_hours_asset}}: a core-hour is one processor core busy for an hour.

One encode keeps only {{task_cores}} busy, since each frame leans on the one before. More cores add little. So as one encode, the work takes {{serial_hours}}, and the title must be ready within {{ready_h}}.

{{figure: encode-times@deadline}}

> Think first: One title is {{core_hours_asset}} of encoding, and it must be ready within {{ready_h}}. How do we share the work?

We split the work into tasks: a task is one piece of encoding that one machine runs alone.

| Option | Verdict |
|---|---|
| One task for each rendition, side by side | Breaks: each still takes {{rendition_hours}}, and a failure near the end loses it all |
| Chunks of time, all on one big machine | Works at a cost: one title fits, but the day's {{new_assets_day}} need {{encode_cores}}, and one machine is one failure |
| Chunks of time across renditions, on a fleet | Our pick |

We cut the title's time into chunks of {{chunk_min}}. Each chunk in each rendition is one task, and a fleet, many machines doing the same job, runs them. Cutting the work by time and running the pieces at once is **chunked encoding**.

1. A small prepare job sees a new master in the video store.
2. It cuts the title's time into chunks, at exact multiples of the segment length.
3. It puts a task for each chunk in each rendition on a queue: a list of work that workers take one item at a time.
4. An encoder takes a task, decodes the master from the keyframe before its chunk, and forces a keyframe at every segment boundary.
5. It writes its segments to the video store under a run id, a fresh name for this attempt.
6. The prepare job counts finished tasks. When all are in, a check compares the boundaries, the manifest lists the segments, and the title is marked ready last.

{{figure: chunks}}

The boundaries line up by construction, as {{fig:chunks}} shows, so nothing is joined afterwards.

Low Tide's first episode is {{asset_min}}. Cut into chunks of {{chunk_min}} and made in every rendition, it comes to {{tasks}}.

A task takes about {{task_min}} on average, a top-rendition chunk the longest. They run at once, so the episode is ready when that slowest task ends, well inside the deadline.

{{figure: encode-times@per-chunk}}

If an encoder dies, its task returns to the queue after a time limit and runs again alone. The manifest names the run it used, so a half-written run never reaches a viewer.

What this costs is a queue, a boundary check and a fleet of {{encode_cores}}. We keep the fleet half idle, so it covers about twice the usual rate. A bigger burst waits in the queue, nearest launch first, or we rent machines for a while.

Priya's phone can now switch at any boundary. But when should it?

## Step 5: Let the player choose each segment {#falling-link}

Back to Priya's phone. On the fast living-room Wi-Fi, it was playing the top rendition. In the bedroom, the link falls to {{slow_mbps}}.

A top segment is {{segment_s}} of picture at {{top_mbps}}. Over this link it takes {{top_fetch_s}} to fetch, longer than it plays.

> Think first: Priya's link falls in the middle of a play. Who should notice, and who picks the next segment?

A player keeps some picture fetched ahead of what's on screen: its buffer. Here it holds {{buffer_s}}. While each segment takes longer to fetch than it plays, the buffer shrinks.

{{figure: buffer@stays-top}}

On the top rendition, the buffer is empty after {{segments_to_stall}}, as {{fig:buffer}} shows. Then the picture stops until the next segment arrives.

| Option | Verdict |
|---|---|
| Keep the quality chosen at the start | Breaks: the buffer empties, and the picture stops |
| Our servers pick for each viewer | Works at a cost: they can't see the buffer or this second's link, and they make a choice for every segment of every viewer |
| The player picks from its speed and its buffer | Our pick |

The player knows what nobody else does: how fast the last segment arrived, and how much picture it holds ahead. So it picks each next segment's rendition itself. Picking each segment's quality from the link and the buffer is **adaptive bitrate**.

Its rules are simple. Keep the buffer near {{buffer_s}}. When it falls, drop straight to the best rendition the measured speed carries. Climb one rendition at a time, and only once the buffer has filled.

{{figure: buffer@steps-down}}

Priya's player sees the buffer fall after the first slow segment. It drops to a rendition below the {{slow_mbps}} it measured, so the buffer refills and the picture never stops.

The player also starts low. The first segment, at {{start_mbps}}, arrives in {{first_fetch_s}} on a typical link. The picture appears at once, and the player climbs once its buffer has filled.

{{figure: first-segment}}

The catch: the rules live in every player, on every kind of device. A badly tuned one jumps up and down, which looks worse than staying put.

Every segment still comes from our servers. At the evening peak, can they send it all?

## Step 6: Serve the evening peak from near viewers {#evening-peak}

At the peak, {{peak_streams}} are playing, at about {{avg_mbps}} each. That's {{peak_egress_gbps}} in all.

One server sends about {{appliance_gbps}}.

{{figure: egress@load}}

> Think first: At the peak we send {{peak_egress_gbps}}, and one server sends {{appliance_gbps}}. Where should the bits come from?

The tool here is a cache: a server that keeps copies of what's asked for often, and answers from them.

| Option | Verdict |
|---|---|
| More servers in our own data centres | Works at a cost: every bit crosses long paths from a few places, over links far bigger than we could buy cheaply |
| Caches in a few regions of our own | Works at a cost: paths to viewers are still long, and each region sends a huge share |
| Edge servers inside viewers' own networks | Our pick |

A segment's name never changes, and every viewer of Low Tide asks for the same ones, so any cache can hold them.

We put edge servers, caches for our segments, inside the networks of viewers' internet providers, in many cities. Behind them sit regional caches: bigger caches, one per region, that the edges ask. The play answer lists a few nearby edges for the player to use.

{{figure: tiers}}

A request goes to the first edge on that list. If the edge doesn't hold the segment, a miss, it asks the regional cache, and only then the video store.

The edges answer {{edge_hit}} of requests. The regional caches answer {{shield_hit}} of the rest. So only {{origin_gbps}} reaches the video store, as {{fig:tiers}} shows.

No edge holds the whole library, {{library_bytes}}. It holds what's popular, since a few titles take most plays. A network of caches near viewers, answering most requests themselves, is a **CDN**: a content delivery network.

{{figure: egress@origin}}

The web server stops sending video, and keeps the small requests, such as the list of titles.

The bill is servers. We run each edge at {{edge_util}} of what it can send, so that one can fail, and the peak needs at least {{edge_servers}}. A segment an edge doesn't hold starts a little slower.

And an edge now hands any segment to anyone who asks its name. Who checks that Priya may watch Low Tide?

## Step 7: Check rights once, when a play starts {#rights}

Rights depend on Priya's plan, her country and the title's dates. Every playing stream fetches a segment every {{segment_s}}, so segment requests run at {{seg_rps}}.

An average play lasts {{session_min}}, so plays start at {{start_rps}}.

{{figure: rights-load@load}}

> Think first: Segment requests run at {{seg_rps}}, and plays start at {{start_rps}}. Where do we check that Priya may watch?

| Option | Verdict |
|---|---|
| The edge asks a rights service for every segment | Works at a cost: a lookup for each of {{seg_rps}}, and one slow answer stalls a picture |
| Check only in the app | Breaks: a changed app skips the check |
| Check once at play, then hand over proof | Our pick |

A playback service checks plan, country and dates once, when Priya presses play. It answers with the manifest and a token. The token holds the title, the account, a play id and an expiry.

The service signs the token with its private key, a secret only it holds. A signature is a stamp only that key can make. Anyone with the matching public key, which can be shared freely, can check it. A token signed this way is a **signed token**.

{{figure: token}}

Each edge holds the public key. It checks every segment request's token with no lookup, as {{fig:token}} shows. It can't make tokens itself, so a stolen edge can't let anyone in.

The token lasts {{token_min}}. The player asks for a fresh one every {{renew_s}}, so one lost request doesn't stop the picture. A renewal checks that the account is still active, and step 10 has it hold the play's screen too.

{{figure: rights-load@renewals}}

Renewals come to {{renew_qps}}: more than the starts, far below the segments. A refused play sees why at once, such as not in this country.

The gap: rights that end mid-play still work until the token runs out, as Go deeper shows.

But a fetched segment is still a plain file.

## Step 8: Lock the picture itself {#keys}

Priya's phone holds Low Tide's segments. Copied off it, they would play on anything, forever, and studios won't allow that.

> Think first: A copied segment would play anywhere. How do we stop that, and still keep one copy at each edge?

{{figure: shared-copy@fetch}}

| Option | Verdict |
|---|---|
| Encrypt each viewer's copy with their own key | Breaks: every viewer gets different bytes, so an edge can't serve one copy to all |
| Encrypt once, and give the key to each checked play | Our pick |

So we encrypt every segment once, when the title is prepared. Step 4 changes a little. A title key, the secret that locks and unlocks this one title, is made before the tasks run, and each encoder encrypts what it writes. Every viewer gets the same locked bytes, so the edges still cache one copy.

{{figure: shared-copy@locked}}

A license server keeps the title keys and hands them out. To play, the phone sends it the play id and the token. It checks rights again itself, never trusting the device.

It sends the key locked to the phone's secure hardware: a sealed part of the device that keeps keys and unlocks video, and never hands a key to an app. The key is good for {{license_h}}. Encrypting the video, and giving keys only to checked plays on trusted hardware, is **DRM**: digital rights management.

{{figure: license}}

The phone asks for the key while its first segment downloads, as {{fig:license}} shows. The picture waits for whichever comes back last, so the key adds little when it's as quick as the segment. The second we have goes on the play call, then on the key and the first segment together.

Every start now passes the license server, {{start_rps}}. If it's down, new plays fail with a message to try again. Plays already running carry on until their keys run out. Not every device has secure hardware, either; Go deeper says how we serve those.

Now Priya stops on the TV and goes to bed.

## Step 9: Resume on another device {#resume}

She opens Low Tide on her phone in bed, and it must start where she stopped.

> Think first: Priya stops on the TV and picks up her phone. Where is her spot kept, and how often is it saved?

The spot can't live on the TV, because the phone can't see it. And saving only when she presses pause misses a TV switched off at the wall.

The player already calls the playback service every {{renew_s}} for a fresh token. Now that call carries the position too. A small report a live play sends every so often, saying it's still there and where it is, is a **heartbeat**. Pause, seek (a jump to another moment) and exit send one at once.

The playback service writes the spot to a progress row for Priya's profile and Low Tide, and a new play reads that row. Below, `ON CONFLICT` turns the insert into an update when the row exists, and `excluded` is the row we tried to add.

```sql
-- the TV's pause, at 41:10
INSERT INTO progress (profile, title, spot) VALUES ('Priya', 'Low Tide', '41:10')
ON CONFLICT (profile, title) DO UPDATE SET spot = excluded.spot;

-- the phone's play, a minute later
SELECT spot FROM progress WHERE profile = 'Priya' AND title = 'Low Tide';
```

{{figure: resume}}

Saving every second would be {{every_second_writes}}, and a minute loses little in a crash.

Even so, heartbeats come to {{renew_qps}}. One node, one machine of the store, writes about {{node_writes}}.

So the session store is split by account into pieces, each on its own nodes. Every account's rows live in one piece.

> Know first: each piece is kept as {{replicas}}, on different nodes. A write counts once two of them hold it. If one node fails, another copy takes over, and no saved spot is lost.

Every heartbeat is written to {{replicas}}, and we run each node at {{write_util}} of what it takes. That needs {{write_nodes}}.

{{figure: report-load}}

A crash loses at most one heartbeat of progress, {{renew_s}}. And rows are capped at the last titles each profile watched, so the store doesn't grow forever.

Every play now reports while it's alive. But the plan's screen limit still isn't held.

## Step 10: Free a screen when a device dies {#screens}

Back to the problem from the start. Priya's phone dies in the middle of Low Tide, while Mum, Dad and Dev are watching. She presses play on the TV in her room. The plan allows {{max_screens}}: is there one for her?

> Think first: Priya's phone dies without a word. When does the family get that screen back?

A counter that goes up at play and down at stop fails at once. The dead phone never says stop.

{{figure: dead-phone@counter}}

The count stays full for good, as {{fig:dead-phone}} shows. Reading the count and then adding a play fails too: two devices starting together both see room.

So each play is a row in the account's screens, with an expiry. Each heartbeat sets the expiry to the store's own time now, plus {{lease_s}}. A screen counts only while its expiry is ahead, so a silent device drops out by itself.

Taking a screen is one transaction in the account's piece of the store: a group of reads and writes that happens whole or not at all. `FOR UPDATE` locks the account's row until `COMMIT`, so two devices starting together take turns. The same transaction gives the play a number from the account's counter, which step 11 uses.

```sql
-- Priya's TV asks for a screen, all in one transaction
BEGIN;
SELECT plays FROM accounts WHERE account = 'priya-family' FOR UPDATE;
DELETE FROM screens WHERE account = 'priya-family'
  AND (expires < now() OR device = 'bedroom-tv');
SELECT count(*) FROM screens WHERE account = 'priya-family';
-- only if the count is under the plan's limit:
UPDATE accounts SET plays = plays + 1 WHERE account = 'priya-family'
  RETURNING plays;
INSERT INTO screens (account, device, play, expires)
  VALUES ('priya-family', 'bedroom-tv', :play, now() + :lease);
COMMIT;
```

A hold that ends by itself unless it's renewed in time is a **lease**. One clock, the store's, sets and checks every expiry; no device's clock is trusted.

The heartbeat that renews the screen also brings the fresh token. So a token never outlives its screen's expiry: {{token_min}}, the same as {{lease_s}}. A device whose screen has lapsed can't keep fetching on an old token.

{{figure: dead-phone@reports}}

The phone's last heartbeat came at 22:10:00, so its screen expires at 22:12:30. Before that, Priya's TV is told every screen is in use, and the app lists them. At 22:12:40 she presses play again, and gets a screen.

So the family gets the screen back within {{lease_s}} of the phone's last report, and at once if the phone itself comes back.

{{lease_s}} is {{lease_over_heartbeat}}, so one lost heartbeat doesn't free a live screen. A device silent longer than that is gone.

After a long drop in the link, a live heartbeat may find its row expired. It retakes a screen the same way, and keeps its play number. If there's no room, it gets no token, and the app stops with the list of screens in use. Stop or exit deletes the row at once, and a paused device keeps reporting, so it keeps its screen.

But now two devices can write the same profile's spot. Which one wins?

## Step 11: Keep the newest play's place {#two-saves}

Priya pauses the TV at 41:10, just as its Wi-Fi drops, so that report waits. Her phone starts from the last spot that arrived, 40:30.

She watches to 52:00. Then the TV's Wi-Fi comes back, and its 41:10 report arrives.

{{figure: two-devices@late-report}}

> Think first: The TV's 41:10 report arrives after the phone has saved 52:00. Which spot should the profile keep?

| Option | Verdict |
|---|---|
| The report that arrives last wins | Breaks: the TV's late 41:10 erases 52:00 |
| The report with the latest device clock wins | Breaks: if the TV's clock runs ten minutes fast, its 41:10 looks newer |
| Only let a spot move forward | Breaks: Priya can't go back to rewatch a scene, or start the episode again |
| The newest play wins | Our pick |

Step 10's transaction already gives each play a number from the account's counter. A newer play always has a bigger one. The TV's play is 41, and the phone's, which started later, is 42.

Every heartbeat carries its play number, and a report number the device counts up within that play. The store writes the spot only if the play is newer than the one stored, or the same play with a higher report number. It's one conditional write: a write that happens only if a test on the row passes.

```sql
-- the TV's late report: play 41, report 9
INSERT INTO progress (profile, title, spot, play, report)
VALUES ('Priya', 'Low Tide', '41:10', 41, 9)
ON CONFLICT (profile, title) DO UPDATE
  SET spot = excluded.spot, play = excluded.play, report = excluded.report
  WHERE progress.play < excluded.play
     OR (progress.play = excluded.play AND progress.report < excluded.report);
-- the row holds play 42, so nothing changes
```

{{figure: two-devices@play-order}}

The TV's late report is refused, as {{fig:two-devices}} shows, and 52:00 stays. A number that only grows, so a store can refuse a write from an older holder, is a **fencing token**.

A report saved up while offline is marked as such. It only offers its spot, and never takes a screen or a new number. Only pressing play or unpausing takes a new number.

So when Priya goes back to the TV and unpauses it, the TV calls play again. It takes 43 and starts at 52:00, and a live play is never locked out.

The trade: if two people share a profile, the older play keeps going, but its saves are refused.

## The final design {#final}

{{figure: map}}

Three flows run through it. First, a master becomes a title.

{{figure: flow-prepare}}

1. The studio puts Low Tide's master in the video store.
2. A title key is made, and the license server keeps it.
3. A task for each chunk in each rendition goes on the queue.
4. Encoders force a keyframe at every segment boundary, encrypt, and write under the task's run id.
5. Once every task is done, a check compares the boundaries.
6. The manifest lists each segment, and the title is marked ready last.

Second, Priya presses play on a normal evening.

{{figure: flow-play}}

1. Her phone asks the playback service to play Low Tide.
2. It checks plan, country and dates against the catalog.
3. In one transaction it takes a screen, numbers the play, and reads Priya's spot.
4. It answers with the manifest, the spot, a signed token and a few nearby edges.
5. The phone asks the license server for the key, and fetches a small first segment from the first edge on its list.
6. The edge checks the token, and answers from its cache, or asks the regional cache.
7. The picture appears, and the player climbs once its buffer has filled.

Third, what repeats while Low Tide plays.

{{figure: flow-watch}}

1. The player picks each next segment's rendition from its speed and its buffer.
2. Every {{renew_s}} it sends a heartbeat with the play number, a report number and the spot.
3. The store saves the spot if the play is the newest, and moves the screen's expiry on.
4. The heartbeat's answer brings a fresh token.
5. Before the key runs out, the phone asks the license server again.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: preparing titles, the player's choice, the edges, and the screen limit. Here's one way to use 50 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the peak, the devices, how exact progress must be, the screen limit |
| 8 | Steps 1 to 3: a file, renditions, segments cut at the same moments |
| 10 | Steps 4 and 5: preparing in chunks, and the player's choice |
| 10 | Steps 6 to 8: edges, a signed token, and locked video |
| 12 | Steps 9 to 11: progress, screens and the newest play |
| 5 | Questions and a push from Go deeper |

Don't open with arithmetic. Do each sum when it decides something: encoding hours, the peak against one server, segments against plays, heartbeats against one node.

Expect a push from Go deeper: launch night, the player's rules, a cancelled plan, a part that fails, or a new way to compress.

What each level should show:

{{levels}}

## Recap {#recap}

We started with one file, and let each number or example break it.

1. One file per title: compressed once, sent a piece at a time.
2. Links of every speed: renditions, made once.
3. A link that falls mid-play: segments cut at the same moments, listed in a manifest.
4. Encoding hours: chunks of time, run at once on a fleet.
5. A buffer that empties: the player picks each segment, and starts low.
6. The evening peak: edge servers in viewers' networks, with regional caches behind.
7. Too many segment requests to check: rights checked once, then a signed token.
8. Copied files: encrypted once, keys only to checked plays.
9. Resume anywhere: a heartbeat saves the spot.
10. A dead device: screens that expire unless renewed.
11. A late report: the newest play's number decides.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### Launch night at the edges {#launch-night}

At 21:00 on Friday, many viewers press play on Low Tide in the same minute. If every edge waited for a miss, the first viewers in every city would wait on the video store.

So before the launch, we push the first few minutes of each episode out to the edges, small renditions first. Every play fetches those first, since the player starts low.

When many edges miss the same segment at once, the regional cache merges their requests into one fetch.

{{figure: launch}}

Each point of edge hits matters. At {{edge_hit}}, the edges pass {{edge_miss_gbps}} on to the regional caches. One point lower doubles that.

### Tuning the player's choice {#player-rules}

The player steps down at once, because a stall is the worst thing a viewer sees. Climbing is slow on purpose. A player that climbs on every fast segment jumps up and down, and each jump is visible. So it waits a few segments at a rendition before it climbs again.

A link too weak for even the smallest rendition still stalls. The player says the link is too slow, rather than spinning without a word.

### A plan cancelled halfway through a film {#cancelled}

Priya's family cancels at 21:30:00, while Dev is watching. His next renewal, at 21:30:40, is refused, and an honest app stops the picture there.

{{figure: cancel}}

A changed app could ignore that. Its last token, from 21:29:40, stays good for {{token_min}}, until 21:32:10. It can fetch segments until then, and play its buffer to 21:32:40. The key it already holds doesn't help past that, since no edge will send more segments.

Closing that gap would mean a check on every segment request, which step 7 turned down. A couple of minutes of picture is the price of the token.

### When a part fails {#when-parts-fail}

{{figure: outages}}

An edge server fails: the player tries the next edge on the list it got at play. At most the buffer dips for a moment.

A session store node fails: a copy takes over within seconds, and the few saves that waited are sent again.

The session store is out of reach for longer than a token lasts. The playback service, on many servers, still renews running plays' tokens, so no picture stops. Meanwhile the screen limit is loose and spots go unsaved. New plays are asked to try again.

One region's license server is down: new plays use another region's, a little slower, and running plays keep their keys.

The token signing key leaks: a thief can sign tokens with any expiry, so trusting the old key keeps them in. Edges get the new public key and drop the old one at once. Players with old tokens are refused, renew, and may pause briefly. Accepting both keys is only for planned changes.

### A better way to compress arrives {#new-codec}

A newer way to compress gives the same picture for fewer bits. But it means encoding all {{asset_count}} again.

So we encode the most-watched titles first, behind new releases on the queue. The manifest lists both kinds of rendition, and a device that can decode the new kind picks it.

Renditions can also be chosen per title: a quiet drama needs fewer bits than fast sport.

Devices differ in their locks too. Not all have secure hardware, and makers use different DRM systems. We encrypt once in a shared format, and run a license service for each system. Weaker hardware gets only the lower renditions, and a second encrypted copy exists only for devices that can't read the shared one.

### Many regions {#regions}

Video already sits near viewers, and the catalog changes rarely, so each region keeps a copy.

An account's screens and progress need one place that decides, since the screen limit and the newest play are checks on shared state. So each account has a home region, usually where it signed up. A device abroad still calls there, and accepts a slower start and slower heartbeats.
