## The question {#question}

A video app lets creators stream live, and viewers comment as they watch. Design the comments.

A comment should reach the people watching within a second or two. Comments arrive in huge bursts at big moments, and one spammy viewer must not flood the room. A live video's viewers make up its room, and one room can hold several hundred thousand people, or more.

{{figure: question}}

Here's who we'll follow.

Mira streams a cup semi-final with her own commentary, and {{big_viewers}} watch. At the keeper's save, Tomas types "What a save!". Lena watches from another region, on a weak network. Vik runs a script that pastes a link into the room as fast as it can.

Here's one problem to keep in mind. Tomas watches two seconds behind live. Lena's video runs seventeen seconds after live, so fifteen after his.

{{fig:two-screens}} shows both screens just after Tomas posts. Lena reads "What a save!" about fourteen seconds before her video shows the save. Step 10 answers it.

{{figure: two-screens@early}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many people watch, and how big does one room get? | {{peak_viewers}} across every live video at the evening peak. The biggest room on a normal day has {{big_viewers}}, and a final once a year has {{mega_viewers}}. |
| How many of them write, and how bursty is it? | On a quiet stretch, {{comment_share}} of a room post in a minute. At a big moment, {{burst_share}} of the room post within {{burst_s}}. |
| Must every viewer see every comment? | No. Viewers should feel the room, see their own comment at once, and see the creator's replies. The creator's own tools may show more. |
| How fast must a comment appear? | Within one to two seconds of being posted, for viewers watching close to live. |
| Do all viewers watch the same moment? | No. The video reaches each viewer a few seconds behind live, more on a weak network. Two viewers can be ten seconds or more apart. |
| What must be kept out of the room? | Abuse and spam. Creators keep lists of blocked words. They and their moderators can remove a comment or ban a viewer. |
| Can a comment be lost, and does order matter? | A few missing from the live screen is fine. A comment we accepted must be kept, for the recording, the creator and any appeal. The order should look sensible, and nobody needs one exact order across the service. |
| What happens when the broadcast ends? | The video stays up as a recording. Its comments should appear at the moment they were written about. |

So we're building five things:

- Post a comment, and show it to the people watching that video.
- Show each viewer a readable share of a busy room, the same share for everyone, with the creator's replies and the viewer's own comment.
- Keep abuse and spam out of the room, and stop one viewer flooding it.
- Keep every accepted comment, in an order that looks sensible.
- Show each comment at the moment of video it was written about, live and in the recording.

We're not building the video itself. Another system carries it, and each viewer's app knows where its video is. Reactions such as hearts, comments from people you follow, and the creator's full stream come back under Go deeper.

## Step 1: Show a comment to everyone in a small room {#small-room}

Start with a small room of a few hundred people. Tomas posts a comment, and everyone watching should see it within a second or two.

> Think first: Tomas posts a comment. How does it reach the phones of everyone watching?

Posting is the easy half. Tomas's app sends a plain request to a comment service, a server that takes comments in. It stores the comment in a database table, keyed by the video, so the video's id files all its comments together.

Receiving is the hard half. The server must reach each phone when a comment arrives, without waiting to be asked. So each viewer's app keeps one connection open to a connection server while it watches. That connection is a **WebSocket**: a line that stays open, so either end can send at any time.

{{figure: small-room}}

When "What a save!" comes in, the comment service hands it to the connection server. That server writes it to every open connection for the video, as {{fig:small-room}} shows. A room of a few hundred fits on one server.

| Option | Verdict |
|---|---|
| Each app asks for new comments every second | Works at a cost: a request a second from every viewer, nearly all answered "nothing new" |
| Send comments along with the video | Breaks: another system carries the video, and we only know where each viewer's video is |
| Each app keeps a connection open, and the server pushes | Our pick |

The catch: every comment goes to every viewer, so the work grows with comments times viewers. Mira's room has {{big_viewers}}.

## Step 2: Hold a million open connections {#many-servers}

One connection server can hold {{conn_capacity}}. We plan to fill {{conn_target}} of it, which leaves room for spikes.

That's {{conn_planned}} on each server.

> Think first: Mira's room has {{big_viewers}}, and one server holds {{conn_planned}}. Where does each viewer connect, and how does a comment find them?

We run many connection servers, in every region where viewers are. A region is one part of the world with its own data centres, the buildings that hold the servers. Each app connects to a server in its own region.

Which server? Placing each viewer on any server with space looks fair. But take three live rooms, Mira's, Juno's and Pix's, in {{fig:placement}}. Every server holds a slice of every big room, so every server takes every big room's comments.

{{figure: placement@scattered}}

So place viewers by video. Each region keeps a placement table: which servers hold which room, and how full each one is. The app asks for a server for Mira's video, and gets one already holding her room if it has space. Her viewers then sit together on {{room_servers}}, a few in each region.

{{figure: placement@together}}

Now a comment must find those servers. Each room gets a channel on a **pub/sub** service, such as Redis pub/sub. Pub/sub means publish and subscribe: a sender publishes a message once to a channel, and the service copies it to every subscriber.

A connection server subscribes to Mira's channel when its first viewer of her room arrives. The comment service publishes each comment once, and each subscribed server writes it to its own viewers.

| Option | Verdict |
|---|---|
| Every viewer subscribes to a topic for the video | Breaks: a million subscriptions in one place, and every join at kick-off lands on it |
| Place viewers by video, and let servers subscribe to the room | Our pick |

That still leaves each server writing every comment to every viewer it holds.

## Step 3: Show each viewer what a person can read {#cap-per-viewer}

Count what writing everything means for one full server.

> Think first: At the save, {{burst_rate}} arrive. How many can one person read, and what should a server send them?

Start with a quiet stretch, when Mira's room gets {{steady_rate}}. A comment as sent is about {{comment_bytes}}: its text, the author's name, its ids, and the point in the video it's about.

A full server sends each comment to each of its {{conn_planned}}, which comes to {{server_quiet_bytes}}.

Its network card, the part that puts bytes on the wire, sends {{nic_bytes}}. So even the quiet room breaks it.

At the save it's far worse. Mira's room gets {{burst_rate}}, and every one to every viewer is {{naive}} in all.

From one server, that's {{server_all_bytes}}. {{fig:server-load}} puts these on one scale.

{{figure: server-load@burst}}

A faster card misses the point: nobody could read it all. Letting the app drop what it can't show is no better, since the bytes have already crossed to every phone.

So start from the reader. A person can follow about {{shown_rate}}.

Each server collects comments and sends them as a group every {{batch_ms}}. A group sent together on a timer is a batch, and sending this way is **batching**. A batch holds at most {{per_batch}}. For now, each server keeps the newest comments it has when the batch goes.

What a viewer gets no longer grows with the burst. A full server sends {{server_bytes}}, however many people write.

{{figure: server-load@cap}}

Why that much? A viewer reading {{shown_rate}} already has a fast-moving screen. And twice a second keeps a comment's wait inside our second or two.

The price: most comments of a burst are never shown to the room, only to their authors. And each server picks its own few, so viewers on two servers see two different rooms.

## Step 4: Choose the same comments for the whole room {#one-pick}

Tomas and his brother watch Mira's room side by side, on two servers. Each server sends its batch on its own timer. Thousands of comments arrive between two ticks, so each server keeps a different newest three.

> Think first: Tomas and his brother sit side by side on two servers. Who should choose what they see?

{{fig:two-servers}} shows the result. The brothers see different rooms, and Mira's "Did you all see that?" is on neither screen. One server's newest three are SAVE, SAVE and a slur.

{{figure: two-servers@apart}}

So one place should choose, once, for the whole room. Give each live video one owner, a hub, on one machine. A room directory records which machine runs each room's hub. It's a small store whose copies agree before they answer, so nobody hears two owners.

The comment service looks up the hub there and sends it every comment. Each batch, the hub picks by plain rules, in order:

1. The creator and her moderators go first.
2. Then one author not shown lately, drawn at random among them. The same text from many people counts as one.
3. The last place is the random place: a comment drawn by chance from all that arrived. A topic many people write about wins more of those draws, so the room's mood shows.

The hub publishes the batch to the room's channel, and every server sends the same batch. Tomas's app shows his own comment at once. If the room's batch carries it too, the app matches it by its id and shows it once.

{{figure: two-servers@one-chooser}}

{{fig:one-batch}} shows one batch. Ten comments arrive in half a second: Mira's question, Tomas's remark, five SAVEs, Vik's link twice, and a slur.

{{figure: one-batch}}

Mira's goes first. Nobody else has been shown lately, so the hub draws one author, counting the five SAVEs as one text. This time it draws Tomas.

The random place draws from all ten, and lands on a SAVE, with five chances in ten. Vik's links and the slur weren't drawn this time, but nothing yet stops them.

Choosing a few from many, with chance giving everyone a shot, is **sampling**.

| Option | Verdict |
|---|---|
| Each server picks its own share | Works at a cost: viewers side by side see different rooms |
| Show the most liked comments | Breaks: a comment half a second old has no likes yet |
| Let each app pick from everything | Breaks: every comment crosses the network to every phone again |
| One hub picks once for the room | Our pick |

During a burst, {{arrive_batch}} arrive for every batch, and only {{pick_chance}} reach the room. That's the product working, not a fault.

But the whole room now goes through one machine, which step 9 comes back to.

The table from step 1 keeps the comments, but nothing orders them or records which were shown.

## Step 5: Number and keep every accepted comment {#keep-every-comment}

A comment we accepted must be kept, for the recording, for Mira and for any appeal. That includes the many never shown.

> Think first: Tomas's phone sends "What a save!", loses the answer, and sends it again. What do we store, and in what order?

Order first. The time on each phone won't do: a phone three minutes fast would jump ahead of everyone.

But the hub already sees every comment of the room. So it gives each comment the next number in its room. For now, order is that number, not any clock.

Then keep it. The hub appends each comment, picked or not, to a log split by video, such as Kafka. A log is a list that only grows, read in order, and it replaces the table from step 1. It keeps {{log_copies}} of each comment, on different machines.

The hub also appends each batch it sends, so the log knows what the room was shown. Tomas hears his comment was accepted once most copies hold it. If a log machine dies, only a copy holding every accepted comment may take its place. His own screen waits for none of this.

{{figure: tomas-retry@append}}

Now the retry. The answer to Tomas's phone was lost on a weak signal, so it sends the comment again. We must not store it twice.

His phone gives every comment an id when he writes it, and a retry keeps the id. An id like this, which makes sending twice the same as sending once, is an **idempotency key**. The hub remembers the ids from its room's last few minutes. A retry with a known id gets the number the first one got, and is stored once.

{{figure: tomas-retry@again}}

In exchange, a comment waits for the log's copies before Tomas is told. And every batch still crosses the ocean once for each of the room's far servers.

## Step 6: Send each batch once to each region {#region-copies}

The hub runs in one region. Lena is in another, across an ocean.

> Think first: Lena's region has {{region_servers}} of the room's servers. Should each one talk to the hub across the ocean?

The hub itself sends only {{per_batch}} twice a second, a few lines of text. Nothing is about to break, so this step is a trade, not a rescue.

Today, each of Mira's batches crosses the ocean once for each of her servers in Lena's region, as {{fig:crossings}} shows. And at kick-off, every new server asks the far hub for the recent batches, all at once.

{{figure: crossings@direct}}

Instead, each of the {{regions}} runs copy points in place of the room's one channel. Each is a **relay**: it takes one copy from far away and sends it on nearby.

A region has a few relays, and the room directory gives each room to one of them. The hub sends each batch once to the room's relay in each region, and the relay sends it on to that region's servers.

{{figure: crossings@by-region}}

The relay keeps each room's last few batches, so a joining server gets them nearby. A server subscribes to its relay only for its first viewer of a room. A relay subscribes to the hub only for its first server.

A relay can die. So the hub sends a batch twice a second even when it's empty. A region whose relay goes quiet for a second moves the room to a standby, a spare relay kept ready. Viewers there miss about a second of comments.

Why not one hub in every region? The regions would pick different shares, and the room would split again.

The hub, relays and servers now form a tree, each level sending to many below it. That adds one hop, and spare relays in every region. It saves crossings and joins, not bytes: the servers still send each viewer their own copy.

Nothing so far stops Vik.

## Step 7: Stop one viewer flooding the room {#quick-checks}

Vik's script posts {{vik_rate}}. It changes the link's tail each time, so no two are the same text, and the hub's "same text counts as one" misses him.

> Think first: Vik's script posts {{vik_rate}}. How often does his link reach the room, and where do we stop him?

On a quiet stretch, he sends {{vik_share}} of every comment reaching the hub. The random place draws from every comment, so his link wins it about every {{vik_every}}. Each win is on a million screens.

Nothing in the hub stops him: the more he posts, the more he wins. Counting each viewer at the hub comes too late, once his comments have filled the log.

So the comment service checks every comment before the hub sees it:

- Is the viewer banned?
- Did they post in this room within the last {{user_gap_s}}?
- Is a blocked word in it, once the text is lower-cased, with accents, spacing and look-alike symbols removed?
- Is it their last comment again, or a link from a new account?

A refused comment goes back to the app with a reason. A cap like this on how often one viewer may post is a **rate limit**.

A retry mustn't be refused as a repeat. If a comment has the same id and text as the viewer's last one that passed, it's a retry. It skips the gap and repeat checks, but faces the rest. The hub then drops it by its id before any draw.

The limits live in a store, a fast shared table in memory, keyed by viewer and room. Each viewer has an entry of their own, so a busy room spreads over the whole store. One count per room would put the whole burst on one entry, on one machine.

A small script, a few lines the store runs itself, does the gap check atomically. It reads the last post time and writes the new one by the store's clock, with nothing in between, so two comments sent together can't both slip through. It saves the id and text only when the comment passes.

The time of the last post expires after one gap, and the last id and text after a few minutes. Bans and blocked words live in a database, copied into each comment service machine's memory.

{{figure: vik-share}}

{{fig:vik-share}} shows Vik's share, before and after. Once he may post once every {{user_gap_s}}, his share drops to {{vik_after}}, like any keen viewer's.

This adds about {{checks_ms}} per comment, and a store read and write.

A viewer gets at most {{user_per_min}} a minute in one room. Mira can turn on slow mode, a longer gap for her whole room, which allows {{slow_per_min}} a minute.

Quick checks miss what no list knows. A slur spelled in a way nobody blocked passes every one.

## Step 8: Keep abuse off a million screens {#score-first}

At the save, someone posts a slur that no word list knows. If the random place draws it, a million people read it within a second.

> Think first: A slur nobody blocked is posted at the save. What must happen before the hub can pick it?

Removing it after reports is too late: a million people have read it before the first one. People can't approve each comment either, since nobody approves {{burst_rate}}.

A model must score every comment before the hub may pick it. The model is a program trained on past abuse and spam. It gets a time budget of {{model_ms}}, the longest it may take, and the score decides what happens next, as {{fig:three-scores}} shows.

{{figure: three-scores}}

- A low score may be picked.
- A middle score is held for a moderator, and never picked unless one clears it.
- A high score is shown to its author only. The author sees it posted, and nobody else does. That's a **shadow ban**, and the spammer doesn't learn what to change. Their account also gets a strike, a mark kept for days that lengthens their gap.

What if the model is late? Waiting for it would make every comment late. So a comment with no score in time is never picked, unless a trusted account wrote it: Mira, her moderators, and a short list of long-standing viewers. When the model is slow or down, the room goes calmer, not dirtier.

The log keeps each comment's score. And Mira or a moderator can still remove a comment that went out. The hub logs the removal first, then sends it in the next batches, and every app drops the comment.

The model's time is part of the path. {{fig:budget}} adds up the path from Tomas's thumb to a far viewer's screen: {{latency}}, inside our second or two.

{{figure: budget}}

We pay for {{scorers}} scoring machines at the peak, and a strict model holds back some good comments.

Mira's room is the biggest on a normal day. The final is far bigger, and its hub is one machine.

## Step 9: Survive the final {#split-room}

One hub takes {{hub_capacity}}, and Mira's burst uses {{hub_use}} of that.

At the final, a big moment brings {{mega_rate}}.

> Think first: The final's burst is {{mega_rate}}, and one hub takes {{hub_capacity}}. What in your design is keyed by the video?

{{figure: final-load@final}}

List what is keyed by the video: the hub, the room's log, and any count for the room. Limits are keyed by viewer and room, so they spread already. The final's video is a **hot key**: one key that sends its machine more than it can take.

A bigger machine won't do. We can't count on one that much faster, and next year's final is bigger. Slow mode for everyone would change the room to save our machines, and it's Mira's tool, not ours.

So split the room's intake, the work of taking in every comment, by author into {{slices}}. Each part is a hub of its own, run at {{hub_target}} of what it takes.

- Each part numbers and logs its own authors' comments. A retry comes from the same author, so it reaches the part that saw it first.
- Each batch, each part sends the room's hub its candidates, the comments it offers. They are any from Mira's side, a few from different authors, and one drawn at random with a count of all that arrived.
- The room's hub skips authors it showed lately. For the random place it takes one part's random comment, weighted by that part's count, so every comment keeps the same chance.
- The room's hub numbers the batches, and never waits for a slow part.

{{figure: final-room}}

The split is planned with the final's schedule, and turned on before kick-off. Small rooms keep one hub.

A room can also blow up without warning. Its hub watches its own rate and, past {{hub_target}} of what it takes, asks for parts. It marks the point in its log, and new comments go to the parts from there, with their authors' recent ids. Until then, the comment service turns the excess away with "try again in a moment".

{{figure: final-load@split}}

The split costs a few hours of extra hubs, and a hop of {{part_ms}} that stretches the path to {{latency_split}}.

The numbers of two parts don't compare, so shown comments now go by batch number and place in the batch. Step 10 gives every comment a place in the video.

## Step 10: Show each comment at its moment in the video {#video-moment}

Here's the problem from the start. Tomas types "What a save!" at the save. It reaches Lena's app a second later, fourteen seconds before her video shows the save.

> Think first: Tomas is near live, and Lena's video runs fifteen seconds after his. When should Lena see "What a save!"?

A fixed delay of fifteen seconds fails viewers near live. They'd see comments about moments long gone, and Lena may be further behind. The time on Tomas's phone fails too. It says when he typed, not what his video showed, and a phone's clock can be off.

Every viewer shares the video, so stamp each comment with where the author's video was. Tomas is two seconds behind live and writes at the save, so his comment carries the save's moment.

The comment service checks the stamp against the **live edge**, the newest moment of the broadcast. Nobody can claim a moment that hasn't happened: a later stamp is set back to the edge.

Lena's app knows where her video is, and holds each comment until her video reaches its moment. {{fig:save-moment}} shows this in real time, as a wall clock counts it.

{{figure: save-moment}}

Lena's app gets the comment fourteen seconds before her save, holds it, and shows it at the save. A viewer near live shows it at once.

{{figure: two-screens@held}}

On screen, comments go by moment, then by number.

The hold needs a bound. An app keeps at most {{hold_comments}}, about {{hold_min}} of reading, and drops the oldest past that. Comments are never shown early.

A viewer steadily behind still sees a full room. One who rewinds past the hold sees no live comments until they catch up, and the app says so. That, and one more field to check, is the cost.

## Step 11: Play the comments back with the recording {#replay}

The broadcast ends, and the video stays up as a recording. Its comments should appear at the moment they were written about.

> Think first: Next week someone watches the recording. How do they see "What a save!" at the save?

Replaying each comment at the time it arrived would land every one early, since each author was behind. The moment stamp from step 10 already says where each belongs.

Reading the log as the recording plays would work, at a cost: every viewer would read the log, for answers that never change.

Instead, after the broadcast, a builder, a job that runs once, reads the room's log. It writes one file per {{bucket_s}} of video, sorted by moment.

It takes low-score comments and ones a moderator cleared, leaving out any removed. The live picks go first, found in the logged batches, then others, up to {{file_comments}} a file. A burst's every comment would be far more than anyone reads.

{{figure: replay-files@files}}

The files never change, so a **CDN** serves them. A CDN, a content delivery network, is a set of servers near the viewers that keep copies of files. A viewer's app fetches the file for the stretch they're watching, and the next one ahead, as {{fig:replay-files}} shows.

{{figure: replay-files@ahead}}

That costs a build after each broadcast. A comment removed later means its file is rebuilt under a new version. The app learns each file's version from a small index, which the CDN keeps for only a minute, so a removal shows within a minute or so.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Tomas's comment on a normal day, from his thumb to Lena's screen.

{{figure: flow-comment}}

1. Tomas's app shows "What a save!" at once, stamped with the save's moment and a fresh id.
2. It posts the comment to the comment service, which checks bans, the gap, blocked words and repeats.
3. The model scores it low, inside its budget.
4. The room's hub numbers it, appends it to the log with its score, and Tomas hears it was accepted.
5. The hub picks it for the next batch, and sends the batch once to the room's relay in each region.
6. Lena's relay sends the batch to her server, which writes it to her connection.
7. Lena's app holds it until her video reaches the save, then shows it.

The second is the recording, a week later.

{{figure: flow-replay}}

1. The builder has read the room's log, and written a file per stretch of video with low-score and cleared comments, none removed.
2. A viewer's app fetches the file for the stretch they're at from the content network, and the next one.
3. It shows each comment as the video reaches its moment, Tomas's at the save.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: what each viewer sees, the one place that picks, and moderation inside the time budget. Here's one way to use forty-five minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: room sizes, bursts, how fast, what each viewer sees |
| 8 | Steps 1 and 2: open connections, many servers, a channel per room |
| 12 | Steps 3 and 4: the cap per viewer, and one pick per room |
| 10 | Steps 5 to 8: numbering and keeping, relays, limits, the model |
| 10 | Steps 9 to 11: the final, the video's moment, the recording |

Don't open with arithmetic. Give the room sizes from the scope, then do each sum when it decides something. Here, that's one server's bytes against its network card, one batch against a burst, and the final against one hub.

Expect a push on one of these. Each is answered under Go deeper.

- What does each level of the tree, from hub to relays to servers, cost? What does a slow phone get?
- A moderator removes a comment that already went out. What happens?
- A room's hub dies, or is only slow. What happens?
- A connection server dies. What do its viewers miss?
- What if a spammer uses a thousand accounts?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one server and a small room, and let each number or viewer break it. Each fix lives somewhere on the final map.

1. A small room: an open connection per viewer, and a server that pushes.
2. A million viewers: many servers, viewers placed by video, and a channel per room.
3. More than anyone can read: a small batch for each viewer, twice a second.
4. Different rooms side by side: one hub picks once for the room.
5. Comments that must last: a number from the hub, a log, and an id for retries.
6. Long crossings: relays in each region.
7. Vik: limits per viewer and room, before the hub.
8. Abuse nobody listed: a model scores first, and late means not picked.
9. The final: the room split by author, and one hub still picks.
10. Lena's early comment: a stamp with the video's moment, and a hold in her app.
11. The recording: static files per stretch of video.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### What each level of the tree costs {#tree-costs}

Count each level of the tree at Mira's burst. The hub takes in {{burst_rate}}, and sends out {{hub_tree}}, one copy of each batch per region.

Each relay sends each batch to its region's {{region_servers}}.

The servers carry the real work. Together they write {{capped}}, one copy per viewer. A server builds each batch's bytes once, and writes the same bytes to every connection.

A slow phone can't keep up with even that. When its send queue, the bytes waiting to go out, is full, the server drops older batches and sends the newest. It keeps Mira's comments and any removal from the dropped ones. That viewer sees the room jump ahead, but never misses her replies.

Viewers also flick between rooms. Say a hundred thousand flick between two matches at half-time. {{fig:flicking}} shows what each level feels.

{{figure: flicking}}

A server stays subscribed to a room a little after its last viewer leaves, and a relay does the same. So a viewer who flicks back finds the room still flowing, and the hub feels nothing.

### A comment removed after it went out {#removals}

Mira's moderator removes a comment that is already on screens. The removal must not be lost, so the hub logs it first, like a comment.

Then the hub sends a marker, a **tombstone**, that says the comment is gone. It repeats the tombstone in every batch for {{hold_min}}, as long as an app may hold a comment. Each relay also drops the comment from its recent batches, so a joining server never gets it.

{{figure: removal}}

A missed batch is harmless, because the next one comes half a second later. A missed removal would leave abuse on a screen, which is why it repeats. The recording's file for that stretch is rebuilt under a new version.

### A room's hub dies {#hub-takeover}

Each hub holds a lease on its room in the room directory, a claim it must renew every few seconds. When it stops renewing, the directory gives the room to another machine, with the next owner number. The comment service and the relays look up the new owner there.

The hard case is a hub that is only slow. It may wake up and keep sending. So the new owner first writes a marker with its owner number into the room's log. Then it reads the last number in the log, and goes on from there.

{{figure: takeover}}

The log refuses an append from an older owner, and the relays ignore its batches. A number like this, which rises with each owner so old writes are refused, is a **fencing token**.

A batch may have been appended but never sent. It isn't sent again, since the next comes half a second later. A removal can't be skipped like that, so the new owner resends the tombstones of recent removals it finds in the log.

It also rebuilds its list of recent ids from the last few minutes of the log. The comment service retries comments in flight, and their ids keep them single.

### Order of arrival against order on screen {#order-and-moment}

Take two comments, A and B. A has the lower number, so it arrived first. B has the earlier moment, because its author is further behind.

{{figure: order-moment}}

A viewer near live has passed both moments, so they show each comment as it arrives: A, then B. A viewer far behind holds both, and shows each at its moment: B, then A. The recording sorts by moment, so it shows B, then A.

Each order looks sensible to its viewer, and that is what we agreed.

### A connection server dies {#server-dies}

A server dies, and its {{conn_planned}} lose their line at once. Each app notices when batches stop, since one comes twice a second even in a quiet room. If every app reconnects at the same moment, they all hit the next servers together.

So each app waits a short random time before it retries, longer after each failed try. That random wait is **jitter**. It spreads the returning viewers over a few seconds.

The app joins another server in its region, placed by video as before. That server gets the room's last few batches from the relay. A viewer misses a few seconds of comments. Posting is a plain request, so it isn't touched.

### Many accounts, one spammer {#many-accounts}

Limits per viewer don't stop a thousand new accounts, each posting the same link once a gap.

Signals shared across accounts catch them: how old each account is, its device and network, and the same link from many accounts. These feed the model's score. A room can also cap how many comments from brand-new accounts reach the hub each second. Mira can limit her room to followers when it's under attack.

### When the checks fall behind {#checks-behind}

Scoring every comment at the final takes {{scorers_mega}}, against {{scorers}} at a normal peak. They're added before kick-off, with the parts.

If scoring falls behind anyway, the rule from step 8 holds. An unscored comment is kept, but shown only if a trusted account such as Mira's wrote it. The builder scores what was missed, so the recording still takes only low scores and cleared ones. The room goes calmer for those seconds.

The limits store can fail too. It's split by viewer across machines, so losing one part touches a small share of viewers in every room. For those viewers, the comment service falls back to a looser limit in its own memory.

Bans still hold, from each machine's copy, but strikes on the lost part go unchecked until it's back. The model still scores every comment. Viewers see no change, and a spammer there gets a few more comments through.

### Other ways and variants {#other-ways}

Reactions such as hearts are counts, not messages. Each server adds up its viewers' hearts for a second, and each level sums them on the way up. The room sees one number.

A comment from someone you follow can reach you on top of the room's share. Once it's scored, the comment service finds which of the author's followers are watching, and sends it to their servers.

A famous author may have a hundred thousand followers in one room. So this path is capped at a few thousand watchers, and past that their comments compete in the share like anyone's. Removals follow the same path.

Mira's own tools read the log directly, scores included. A country that keeps comments inside its borders gets its own hubs and log.
