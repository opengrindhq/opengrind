## The question {#question}

Nadia streams chess from her flat, on a home line. Anyone from a handful of people to millions watches her, on whatever screen they have, a few seconds behind her camera. They chat while they watch. Design the service behind it.

{{figure: question}}

Here's one problem to keep in mind. Leo watches Nadia on his phone, on a train. He sees her move and types "why not take the bishop?" Nadia reads it the moment it arrives, and answers aloud at once.

How long after he typed does Leo hear her answer? With the simplest design we could build, it's {{delay_long}}, as {{fig:leo-question}} shows. By then Nadia has moved twice more. Step 2 shows where that time goes, and brings it down.

{{figure: leo-question@question}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many channels are live, and how many people watch? | About {{live_channels}} at the evening peak, with {{peak_viewers}} watching in all. Most channels have a handful of viewers. |
| How big can one broadcast get, and how fast? | The biggest reach {{big_viewers}}, most of them in the first few minutes, some with no warning. |
| How far behind the real moment may a viewer be? | A few seconds. Creators talk to their chat, and a late answer kills the conversation. |
| What do creators send from? | Streaming software or our phone app, at about {{source_mbit}}. Many are on home lines or mobile networks that dip and drop. |
| What screens and networks do viewers have? | Old phones on weak mobile networks, up to televisions on fast lines. A viewer's speed changes while they watch. |
| How must chat behave? | One order for everyone in a broadcast's chat, and your own message at once. Nobody reads every message in the biggest rooms. |
| What if a creator's connection drops? | A short drop must not end the broadcast or lose its viewers. |
| Do we design replays? | No. A finished broadcast goes to the video platform, which already exists. |

So we take a broadcast in over whatever line the creator has, and play it on every screen, a few seconds behind. We run one chat per broadcast, in one order, and ride out short drops. We're not building replays or uploads, guests on screen beside the creator, or payments, ads and recommendations.

## The numbers that matter {#numbers}

Four numbers decide most of this design.

| Number | What it decides |
|---|---|
| {{peak_viewers}} at peak | Bytes to viewers dwarf bytes from creators, so sending video out is the biggest part. |
| {{big_viewers}} on one broadcast | One broadcast can ask for the same new piece of video millions of times in one instant. |
| {{live_channels}} live at once | Encoding every channel into every quality costs too much, so only channels with an audience get it. |
| {{chat_rate}} in the biggest chat | That's more than anyone can read, so each viewer gets a capped share. |

Each comes back in the step it decides. Do each sum there, not up front.

## Step 1: Carry one broadcast to one viewer {#one-viewer}

Start with the smallest case: Nadia goes live, and only Leo watches.

> Think first: Nadia goes live and Leo opens her channel. What's the simplest way to get her video to his screen?

The first idea is a video call. Nadia's app pushes every frame, each picture of the video, to Leo over a two-way connection. For one viewer, under a second behind, that works.

But each viewer is a session of their own, a connection with frames sent just for them. No cache, a store that keeps copies to hand out again, can share that work. With millions of viewers, we want video that a cache can copy.

> Know first: a video is a run of pictures, and most are stored as changes to the one before. Only a fresh picture, a keyframe, can be shown on its own. So a player can start only at a fresh picture.

{{figure: frames}}

So we turn the video into plain files that any web server can hand out. Nadia's app sends one continuous stream to an ingest server, a server that takes broadcasts in. We tell her app to make a fresh picture every {{seg_long_s}}.

The ingest server cuts the stream at each fresh picture. Each piece is a **segment**: a short file of video that starts with a fresh picture, so a player can start there. Each goes to a web server as soon as it's done.

Beside the segments sits a playlist, a small text file listing the newest ones. It's rewritten with every new segment, as {{fig:cut-stream}} shows.

{{figure: cut-stream}}

Leo's player reads the playlist and fetches the segments with plain web requests. It keeps {{held}} ahead of what it shows, so one slow request can't freeze his screen. Then it reads the playlist again. Most players already do this, in a common format such as HLS.

One long file that grows wouldn't do. A viewer joining an hour in would start at its beginning, and one file has one quality to offer.

The price is waiting. A segment is sent only once it's finished, and the player waits for several. So how far behind Nadia is Leo?

## Step 2: Get viewers within seconds of live {#short-parts}

Leo types his question, and Nadia answers at once. He hears her {{delay_long}} after he typed.

> Think first: Leo hears Nadia's answer {{delay_long}} after he typed. What sets that delay, and what would you change?

Add it up, from Nadia's camera to Leo's screen. The camera, her line and the encoding, squeezing pictures into compact video, take about {{pipeline_s}}. A segment must be finished before it's sent, which costs one whole segment. And Leo's player holds {{held}} before it plays.

So the delay is the pipeline, plus one piece, plus the pieces held. With segments of {{seg_long_s}}, that's {{delay_long}}, as {{fig:delay}} shows.

{{figure: delay@whole-segments}}

A faster network for Leo wouldn't help. The delay is pieces being made and held, not bytes on the way. Holding fewer pieces helps a little, but one hiccup on his train would then stall him. So shrink the piece.

Shorter segments come first. Nadia's app now makes a fresh picture every {{seg_s}}, and each segment is that long. The delay falls to {{delay_short}}, still not a few seconds.

{{figure: delay@short-segments}}

Going much shorter costs bitrate, the bits a second the video may use. Fresh pictures are the biggest pictures there are, so more of them leave less room for the rest.

Instead, keep segments of {{seg_s}}, and cut each into parts of {{part_s}}, published the moment they're made. A slice like this is a **partial segment**: a slice of a segment, a fraction of a second long, sent at once. The low-delay form of HLS works this way.

Only a segment's first part starts with a fresh picture, as {{fig:one-segment}} shows. So a player still starts there, then fetches each part as it comes.

{{figure: one-segment}}

The player now holds {{held}} parts, which is {{buffer_s}}. So the delay falls to {{delay_parts}}.

{{figure: delay@parts}}

Asking for the playlist over and over would add a gap after each ask. So Leo's player asks early, naming the next part's number: send me the playlist once it lists this part. The web server keeps that request waiting, and answers the moment the part is written, as {{fig:waiting-asks}} shows.

{{figure: waiting-asks}}

So Leo now hears Nadia's answer {{delay_parts}} after he typed.

{{figure: leo-question@short-parts}}

Parts cost requests. A player makes {{req_ratio}} the requests it made with segments of {{seg_long_s}}, and every viewer does.

The player also holds only {{buffer_s}}, so a longer hiccup is a stall, and leaves it further behind. Go deeper says how it catches up.

Leo is on a train, and Ines watches on a television on a fast line. One quality can't suit both.

## Step 3: Play on every screen and network {#ladder}

Leo's train signal can't carry Nadia's {{source_mbit}}. Ines's television wants the sharpest picture there is.

> Think first: Leo is on a train and Ines on a fast line. How does one broadcast suit both?

Sending everyone Nadia's own stream stalls Leo, whose line is slower than the stream. Sending everyone the lowest quality gives Ines a blurred board on a big screen. We need the same video at several qualities, and a player that picks one.

Nadia's app could send every quality, at a cost most creators can't pay. Her line would carry {{ladder_mbit}} instead of {{source_mbit}}, and her computer would encode them all.

So we encode on our side. When Nadia goes live, a broadcast service, the one place that knows what's live, gives her a transcoder: a server that re-encodes video. The ingest server now just passes her stream on.

The transcoder makes {{rungs}}: her own stream as it is, and copies encoded at lower bitrates, down to one a weak phone can carry. It decodes her stream once, turning it back into pictures, and encodes each copy from those. This is a **bitrate ladder**, and each quality is a rung. Keeping up with the video takes about {{cores_per_ladder}}, a core being one worker inside a processor.

A main playlist lists the rungs, and each rung has its own playlist of parts. Leo's player measures how fast its downloads arrive, and steps down a rung when they slow. Ines's player stays at the top, as {{fig:rungs}} shows.

{{figure: rungs}}

There's a catch. A player can switch only at a fresh picture. If each rung placed its fresh pictures on its own, the rungs' segments wouldn't line up.

So the transcoder puts fresh pictures at the same instants in every rung, and cuts parts and segments at the same points. Her own stream is the top rung, so its fresh pictures set the instants. If a creator's software ignores the interval we asked for, the transcoder re-encodes the top rung too. {{fig:rung-pictures}} shows three rungs lined up.

{{figure: rung-pictures}}

That lets Leo switch at once. He holds only {{buffer_s}}, and the next segment may be {{seg_s}} away, so waiting for it would stall him. His player drops the part it's fetching, and fetches the lower rung's copy of this segment from its first part.

That leaves a bill: {{cores_per_ladder}} for every channel, every second it's live. And at peak, {{live_channels}} are live.

## Step 4: Encode thousands of channels as they play {#ladders-by-audience}

A ladder for every live channel would take {{all_ladder_cores}}, with cores planned {{encode_use}} busy. Most of those channels have a handful of viewers, and nobody watches most of their rungs.

> Think first: A ladder takes {{cores_per_ladder}} a channel, and {{live_channels}} are live. Who really needs one?

We can't encode ahead of time, the way a video site treats uploads. The video doesn't exist yet. Each channel is a job that must keep pace with the clock.

Giving nobody a ladder fails the other way: every slow viewer of a big channel stalls. So give a ladder only to channels with an audience. We draw the line at {{ladder_viewers}}. At peak, {{ladder_share}} of channels are over it.

The rest pass through. The transcoder cuts each one's own stream into parts and segments, encoding nothing, at almost no cost. {{fig:encode-cost}} draws the two choices to scale: {{transcode_cores}} instead of {{all_ladder_cores}}.

{{figure: encode-cost}}

Someone has to count viewers. The web server already sees every player's playlist requests. So it counts the players asking for each channel, and tells the broadcast service every few seconds.

When a channel passes the line, its transcoder starts the ladder at the next segment. Players already watching read the main playlist only when they started. So we add a mark of our own to the playlist of her stream, and our player reads it as "fetch the main playlist again". Other players get the rungs when they next join.

When the audience falls away for a while, the ladder stops.

Nadia starts small, so she passes through. The cost lands on Leo. Watching her early, he gets only her own stream on his train, and may stall.

That changes fast. The world champion joins Nadia's board with no warning. Her ladder starts, and the crowd arrives.

## Step 5: Send video to millions of viewers {#edge-sites}

At peak, viewers take {{egress}}. One server sends about {{edge_gbs}}.

> Think first: Viewers take {{egress}}, and one server sends about {{edge_gbs}}. Where do the bytes come from?

All creators together send only {{ingest}}, as {{fig:bytes-in-out}} draws to scale. The bytes going out are what we build for.

{{figure: bytes-in-out}}

No machine sends {{egress}}, and most viewers are far from our web server anyway. So we add a **CDN**, a content delivery network: edge sites near viewers, each with many servers that keep copies of what they send. Leo's player asks a nearby one. The site asks our web server, now called the origin, only for what it lacks.

We run each edge server at {{edge_use}} of what it can send, leaving room for surges. That's {{edge_servers}} at peak. Nadia's broadcast alone, once her crowd arrives, takes {{big_servers}}.

The origin keeps only the last {{origin_keep_s}} of every rung of every channel, in memory, since every request is for something seconds old. That's {{origin_memory}}, spread over many origin servers by channel.

A copy of every broadcast goes to the video platform's storage, for replay. Edge sites now count each channel's viewers.

A cache helps once it holds a part. But every viewer asks for the next part before any edge has it.

## Step 6: Serve the newest part to a sudden crowd {#one-request-up}

Nadia's {{big_viewers}} ask for each new part within the same {{part_s}}. Each makes {{reqs_per_part}} for it: one for the playlist, one for the part.

That's {{big_rps}}. Every one is a miss, a request the cache can't answer, because no edge has the part yet.

> Think first: {{big_viewers}} ask for the next part in the same instant, and no edge has it yet. What reaches the origin?

The cache never warms up, never fills with what viewers ask for. Each new part has a new name, so the cache starts cold, without a copy, every {{part_s}}. Every request goes on to the origin, as {{fig:next-part-crowd}} shows.

{{figure: next-part-crowd@asks}}

One origin server answers about {{origin_answers}}. Answering them all would take {{crowd_origins}} for this one broadcast, a number that grows with every crowd. That works, at a cost.

Pushing every part to every site ahead of time works too, for a price: every rung of every channel, mostly unwatched there.

Instead, let one request go up, and make the rest wait. Viewers stay spread over a site's servers. Each server holds its own viewers' requests for a part, and asks once.

It asks one server in the site, picked by the part's name: a hash turns the name into a number, and the number picks the server. Only that server asks up. A whole site's viewers can't go to one server, since their share of Nadia's crowd is more bytes than it sends.

Up means a regional shield: a second tier of caches between the sites and the origin, one per region of the world. A shield does the same, sending one request to the origin while the rest wait. Bytes pass down as they arrive, so nobody waits for a whole part.

This is **request collapsing**: one request for a missing item goes up, and the others wait for its answer. If that request fails, or hangs for about {{part_s}}, a waiting one goes up in its place.

{{figure: next-part-crowd@one-up}}

Now each of the {{edge_sites}} asks once per part, for the playlist and the part, in each of the {{rungs}}. So, for Nadia's broadcast, shields get {{site_reqs}}. The {{shields}} pass the origin {{origin_reqs}}. Neither grows with the crowd.

In exchange, a slow answer is everyone's. If the origin is slow with a part, a whole site's viewers wait together. They stall together once their {{buffer_s}} runs out.

The video side holds. The weakest link now is the one we don't run: Nadia's line.

## Step 7: Keep the delay when the creator's line slows {#weak-uplink}

Nadia's brother starts a download, and her line falls from {{source_mbit}} to {{weak_uplink}}.

It stays there for {{dip_s}}.

> Think first: Nadia's line halves for {{dip_s}} while her app keeps sending full quality. What happens to how far behind viewers are?

Her app keeps making full-quality video, and the line carries half of it. The rest waits in her app's send queue, the bytes waiting to leave.

Each second of the dip leaves half a second of video waiting. Over the dip, that adds {{dip_delay}} to everyone's delay, more than our whole delay of {{delay_parts}}.

Parts reach the transcoder late, so Leo's player runs out of what it holds, and stalls. When parts come again, he's further behind than before.

A backlog drains only when the line has room above the bitrate. Hers carries just about {{source_mbit}}, with nothing to spare. So after the dip it sends exactly what she makes, and Leo stays behind all evening, as {{fig:line-dip}} shows.

{{figure: line-dip@full}}

Buffering more at the ingest server can't help: the bytes haven't left Nadia's flat. A bigger buffer in players hides the stall, but keeps viewers further behind. Dropping frames keeps the delay, but the picture stutters.

So lower the bitrate instead of falling behind. Nadia's app watches its send queue. When the queue grows, the app turns its encoder down until the queue drains. When the queue stays empty, it turns back up.

{{figure: line-dip@lowered}}

Viewers pay with a softer picture for {{dip_s}}, in every rung, since every rung is made from her stream. The picture comes back when the line does, and lost time never does.

Lost packets, the small pieces a network carries, are under Go deeper. A dip is survived now. A drop is not, yet.

## Step 8: Keep a broadcast through a dropped connection {#hold-on-drop}

Nadia's router restarts. Her stream goes silent for twenty seconds, and players hold only {{buffer_s}}.

> Think first: Nadia's connection goes quiet for twenty seconds, then comes back. What do viewers see, during and after?

Ending the broadcast is the easy answer, and it fails. Within {{buffer_s}}, every player shows an error. On her return, a new broadcast means a new id, and viewers must find her again.

So a silent stream is not an end. When no frame has come for {{part_s}}, the transcoder writes parts on time anyway, of a still picture saying Nadia is reconnecting. Players keep playing.

That wait is short, so a jittery mobile line will trip it too. Viewers then see the still for a moment, which beats a stall. Frames that arrive after the still took their place are dropped.

A channel passing through has no encoder running, so the transcoder starts one for the still. A still picture costs almost nothing to encode.

Meanwhile the broadcast service marks the broadcast held, paused but not ended, and keeps it open for {{grace_s}}, as {{fig:nadia-drop}} shows.

{{figure: nadia-drop}}

Her app reconnects, maybe to another ingest server, with her stream key, a secret only her app holds. The broadcast service checks it, finds the held broadcast, and keeps its id.

There's a danger. Her old connection may not be dead, only stuck. If it wakes, its frames could mix with the new ones.

So each connection gets a number. The service raises it in one conditional write, which the store makes only if the value is still what we expect: "make it two, only if it's still one". Two ingest servers asking at once can't both win.

A number like this is an **epoch**: it goes up with every new connection, so only the newest may send. Frames carry it, and the transcoder drops any frame under the highest it has seen, as {{fig:two-connections}} shows.

{{figure: two-connections}}

Part numbers carry on under the same id. The first new part is marked as following a break, because the video's own clock starts again.

Viewers see a still picture for twenty seconds, then Nadia again. If she isn't back within {{grace_s}}, the broadcast ends, and players say so.

The video is safe. Now chat.

## Step 9: Show chat in one order {#chat-order}

Each viewer holds one open connection to a chat server. One server holds about {{conn_per_server}}, so Nadia's room needs at least {{chat_servers_big}}. Her viewers may sit on every chat server we run.

Leo sends "e4!" to Chat server A. At the same moment, Ines sends "Nf3?" to Chat server B. Each server passes on what it heard first. So A's viewers see Leo's message first, and B's see Ines's first, as {{fig:two-messages}} shows.

{{figure: two-messages@sent}}

> Think first: Leo and Ines send at the same instant to two chat servers. Who decides which came first?

One chat server can't hold a room of {{big_viewers}}.

Stamp each message with the time it arrived, and sort by that? With a server's id to settle equal times, that does give one order in the end.

But the order is never settled. A message stamped earlier can arrive after later ones are on screen, and land above them. And nobody can tell whether one is still on its way.

So give each room one owner. A hash of the room's id, over the machines that are alive, picks it, as a part's name picked a server in step 6. Every chat server finds the same owner.

Chat servers send every message to the owner. The owner gives it the room's next number, and appends it to a chat log, a list of the room's messages that only grows. That number is a **sequence number**.

The owner sends each numbered message, in small batches, to every chat server with viewers in the room. Viewers sort by number, so every screen shows one order. Each new number goes at the end, so no numbered message lands above another. Leo's own shows at the bottom at once, and may move up into place once numbered.

{{figure: two-messages@numbered}}

One machine per room sounds like a hot spot, a machine asked for more than it can do. The biggest room sends {{chat_rate}}, and one owner numbers about {{owner_rate}}. Even Nadia's room is far from the limit.

If the owner dies, chat pauses a few seconds while another takes over, as Go deeper explains. Everyone sees one order now. But how many messages can each viewer be sent?

## Step 10: Run chat for a room of millions {#chat-cap}

Nadia's room sends {{chat_rate}}. Sending every message to every viewer would be {{chat_naive}}, a delivery being one message reaching one viewer.

> Think first: The room gets {{chat_rate}}. What should each viewer receive?

Sending one message on to many receivers is **fan-out**, and here it's far too much. Nobody could read it either. {{fig:room-deliveries}} draws it to scale.

{{figure: room-deliveries@everyone}}

So cap what each viewer is shown at {{shown_rate}}. The owner marks which numbered messages are shown: a sample, a few picked and the rest skipped, kept in numbered order. Messages from Nadia and her moderators, the viewers she trusts to remove messages, are always shown. In a small room the cap never bites.

Every {{batch_s}}, each chat server builds one batch of the marked messages, at most {{shown_per_batch}}, and writes the same bytes to every connection. Every server batches the same ones, so every screen shows the same sample.

Leo's own message is already on his screen, since his app shows it the moment he sends it. His chat server sends him its number in a small reply of his own. So his message never needs a place in the batch.

{{figure: two-messages@capped}}

In all, viewers now get {{chat_shown}}. A full chat server sends {{chat_per_server}}, but as {{batch_writes}}, each one copy of the same small batch to one connection.

{{figure: room-deliveries@capped}}

The cost: in a huge room, most viewers never see most messages. Nadia sees the same sample, so she may miss Leo's question. Viewers see gaps, never a different order, and a gap doesn't mean a lost message.

Dropping messages at random for each connection would also cut the load. But it builds a batch per viewer, and screens show different samples.

That's the whole design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. First, Nadia goes live.

{{figure: flow-go-live}}

1. Nadia's app sends her stream key and video to the nearest ingest server.
2. The broadcast service checks the key, opens a broadcast with an id and its first connection number, and assigns a transcoder.
3. The transcoder cuts parts and segments, with a ladder once her audience grows, and writes them with their playlists to the origin.
4. A copy goes to the video platform's storage for replay.
5. Leo's player asks the broadcast service what's live, and gets the main playlist.

Second, Leo gets one new part.

{{figure: flow-watch}}

1. Leo's player asks his edge site for the playlist as of the next part, before it exists.
2. His edge server holds it with its other viewers' requests, and asks once, of the server the part's name picks.
3. That server asks the region's shield once, and the shield asks the origin once.
4. The origin answers the moment the transcoder writes the part, and bytes flow down as they arrive.
5. The player fetches the part, plays it, and asks for the next.

Third, Leo sends a chat message.

{{figure: flow-chat}}

1. Leo's app shows his message at once, and sends it with its own id to his chat server.
2. The chat server passes it to the room's owner, which numbers it and appends it to the chat log.
3. The owner sends the numbered message, marked shown or not, to each chat server with viewers in the room.
4. Leo's chat server sends Leo the number in a small reply of its own.
5. Each chat server builds one batch of shown messages every {{batch_s}}, and writes it to every connection.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

The interviewer will push on the delay, the crowd at the newest part, and chat order. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how big, how far behind, what creators send, what chat must do |
| 10 | Steps 1 and 2: segments, the playlist, and where the delay comes from |
| 12 | Steps 3 to 6: the ladder, who gets one, edge sites and the crowd |
| 8 | Steps 7 and 8: a slow line and a dropped one |
| 10 | Steps 9 and 10: one order, and a capped share |

Don't open with arithmetic. Do each sum where it decides something, like the delay when you pick a piece size.

Expect a push on something that dies, a joining viewer, lost packets, a full edge site or spam. Go deeper answers each.

What a mid-level, a senior and a staff engineer should each show:

{{levels}}

## Recap {#recap}

We started with one viewer and a few files, and let each number break the design.

1. One viewer: segments on a web server, a playlist, and a player that holds a few.
2. A delay that kills the conversation: parts, and requests answered the moment the next part exists.
3. Different screens: a ladder of rungs, with fresh pictures lined up.
4. Too many channels: ladders only where there's an audience.
5. Bytes out: edge sites, and an origin that keeps the last stretch in memory.
6. A crowd at the newest part: one request up each tier, while the rest wait.
7. A slow line: a lower bitrate, not a longer delay.
8. A dropped line: hold the broadcast, show a still picture, and number the connections.
9. Chat order: one owner numbers each room's messages.
10. A room of millions: one capped batch for everyone.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### A transcoder or an origin server dies {#transcoder-dies}

Each transcoder sends the broadcast service a heartbeat, a short "still alive" message, every second or so. When one stops for a few seconds, the service gives its broadcasts to a new transcoder. They come with a higher assignment number, the connection number's twin for transcoders, and each stream's connection number and ingest server, so the new one can take the stream in.

{{figure: transcoder-dies}}

The new transcoder reads the playlist to find the last part written, and writes the next, marked as following a break. The origin refuses writes under a lower assignment number, so a slow old transcoder that wakes can't write over the new one's parts. Viewers stall for a few seconds, then see video again, with a short jump.

The origin is the other weak point. So the transcoder writes every part to two origin servers, and each shield knows both. When one stops answering, shields ask the other, which already holds the same last stretch.

The broadcast service runs on several machines, with its store copied among them. If it were down, running broadcasts would play on, but none could start, reconnect or change its ladder.

### Staying near live {#live-edge}

The newest moment a player can play is the **live edge**. A joining viewer must start at a fresh picture, the first part of the newest segment, up to {{seg_s}} back.

Then it plays a few percent fast, which nobody notices, until it's back near the edge. After a stall, the same happens from further back. A player more than a set amount behind, say two segments, skips to the newest segment instead. A jump beats staying behind all evening.

### Lost packets on the creator's line {#lost-packets}

Creators connect to the nearest healthy ingest server, so the stretch of network we can't control is short. If that server dies, the app reconnects to another, as in step 8.

A protocol, the rules for sending video over a network, decides what a lost packet costs. Older ones, such as RTMP, deliver every byte in order, so one lost packet holds up everything after it until it's resent.

Newer ones, such as SRT, resend a lost packet only while it can still arrive in time. After that, viewers see a small glitch instead of a growing delay. We accept both, since many creators' apps only speak the older kind.

### An edge site fills up {#site-full}

A big event can fill the sites nearest a crowd. The service that points players at a site steers new viewers to the next one with room. If every nearby site is full, new viewers start at a lower rung, which costs fewer bytes. Last, they wait in a short queue, so those already watching keep their picture.

For an announced event, sites can fetch that one channel's parts ahead of time.

### A room's owner dies {#owner-dies}

An owner holds its room under a **lease**: the right to own the room for a few seconds, renewed while the owner is alive. The hash only names a candidate; the lease decides. When the owner dies, its lease runs out, and the hash over the live machines picks another. That machine takes a higher lease, and reads the last number from the chat log.

{{figure: owner-dies}}

The owner sends a numbered message on only after the log has stored it on a majority of its copies, with its sender's id. So every number a viewer has seen is in the log, and the new owner carries on after it. The log refuses appends under a lower lease, so a stuck old owner can't add a number.

Chat servers resend any message that got no number. The new owner skips any whose sender's id the log already holds. Viewers see chat pause for a few seconds.

### A chat server dies {#chat-server-dies}

Its viewers reconnect to other chat servers after a short random wait, so they don't all arrive in the same second. The new server sends each one the last few shown messages, from its own memory.

It doesn't send everything after the viewer's last number. In Nadia's room that backlog grows at {{chat_rate}}, for a whole server's viewers at once. Leo's app resends any message of his that never got a number, with the same id, so it's never numbered twice.

### Spam, deletes and bans {#chat-abuse}

Each chat server limits how often one person may send, say one message a second. One person can open several connections, so the owner enforces the same limit for the room.

A delete or a ban is a message too, numbered like any other, and always shown. Every chat server puts it in every batch, so a removed message leaves every screen. After a ban, the owner refuses the sender's later messages.

### Other ways {#other-ways}

A video call's way, pushing frames over two-way connections, gets viewers under a second behind. Servers forward each frame to each viewer, with no cache to share the work, so it costs far more per viewer. It suits small rooms where people talk back.

Rewinding a live broadcast needs the origin, or storage, to keep more than {{origin_keep_s}}. Chat can also be held back to match the video, so viewers don't read reactions before they see the move. Guests on screen beside the creator need a two-way call, a different system again.
