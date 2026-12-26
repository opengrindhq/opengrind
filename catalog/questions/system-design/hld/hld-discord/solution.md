## The question {#question}

Nadia makes a game called Emberfall. Its community has text channels, a list of who's online, and a voice room, and today it holds ten friends. On Friday at 20:00 the game launches, and a crowd will come. Design the platform behind it.

{{figure: question}}

Four friends each post one message, and every screen shows every message. Count the squares in {{fig:grid}}: a row for each message, a column for each person who gets it. That's 16 deliveries, counting your own screen. With eight friends it's 64.

{{figure: grid@eight}}

Twice the people is four times the work. Which squares could we leave out, with nobody missing anything? Text, the list of who's online and voice are all this grid, and steps 5, 6 and 9 come back to it.

## What we're building {#scope}

Ask before you design.

| You ask | They say |
|---|---|
| The product calls a community a "server". Can we say community, and keep "server" for a machine? | Yes, please. |
| How large does one community get? | Most have a few dozen people. The largest have a million members, with {{launch_online}} online at once. |
| How fast must a message arrive? | Under a second for people looking at that channel. A mark is enough for the others. |
| How many people in one voice room? | Up to {{room_size}}. Usually a few of them speak. |
| May we ever lose a message? | Not once it shows as sent. A lost moment of voice is fine. A late one isn't. |
| On launch night, may anything wait? | A newcomer may wait a few minutes for the full view. People already talking may not notice. |

So a member can do four things:

- post in a channel, so everyone looking at it sees the message, and everyone else gets an unread mark;
- see who's online, in a community of any size;
- join a voice room, talk and listen;
- join a community along with a crowd, without hurting the people already there.

Voice must be heard within about a fifth of a second, or two people talk over each other.

We're not building video, search, file uploads, bots, or notifications for a closed app. A private message works like a community of two.

## The numbers that matter {#numbers}

Three numbers decide the shape of this design.

- {{peak_connections}} are connected at the evening peak, across all communities. No single server holds that many.
- On launch night, sending every Emberfall message to everyone online would take {{naive_pushes}}. A push is one send to one device.
- All the servers we need for the peak can push {{fleet_pushes}} together.

{{figure: launch-load}}

So one community on one night would need several times everything we have, as {{fig:launch-load}} shows. The rest of the platform could be asleep.

{{all-numbers}}

## Step 1: Let ten friends talk {#ten-friends}

Omar posts "The gate is open!" in #general, and his nine friends should see it at once. Start with the least that does that.

> Think first: What's the least we need for Omar's message to appear on nine other screens at once?

One server and one database. The trouble is the direction. A web server normally answers only when it's asked, and Lena's app doesn't know there's something to ask for. It could ask every second, but nearly every answer would be empty.

So each app opens one connection to the server and keeps it open. This is a **WebSocket**: a connection that stays open, so the server can send without being asked.

When Omar posts, the server does two things, in this order:

1. It gives the message the next number in #general, and saves it.
2. It writes the message to all ten open connections.

Save first, then send. If the server sent first and then stopped, screens would show a message that no longer exists.

{{figure: messages-table}}

{{fig:messages-table}} is the table. Its key, the field we look rows up by, is the channel and then the number. So a channel's messages sit together in order, and opening #general reads the newest few.

The cost is one push for each person online, for every message. With ten friends, that's nothing.

But Emberfall isn't our only community. One server can't hold everyone's connections.

## Step 2: Hold ten million connections {#gateways}

At the evening peak, {{peak_connections}} are connected. An open connection takes memory even when nothing is said. One server can hold about 50,000, and we plan {{gateway_fill}}, so a fifth stays spare.

> Think first: One server holds about {{gateway_fill}} safely, and {{peak_connections}} are connected. What do we split, and how?

Split the server's two jobs.

- A **gateway** only holds open connections and pushes to them. We need {{gateways}}.
- An API server takes posts, checks them and saves them. It remembers nothing between two requests, so any of them can take any post.

A load balancer, a machine that shares new connections out, sends each app to any gateway with room. If a gateway dies, its devices connect again to the others, which is what the spare fifth is for.

Could we keep all of Emberfall's members on the same gateway? No. Omar is in many communities, and he has one connection. And Emberfall alone would soon need several gateways.

{{figure: scattered}}

So friends end up scattered. In {{fig:scattered}}, Omar is on one gateway and Lena on another. The API server that saved his message knows where neither of them is.

## Step 3: Give each community one host {#one-host}

Omar's message is saved, but nobody tells Lena's gateway. And if Omar and Lena post at the same moment, two API servers push, and some screens show his first while others show hers.

> Think first: The API server has Omar's message, and doesn't know where Lena is connected. Who should know?

Give each community one host: a small program that runs on one machine at a time, and keeps what is live about that community in memory. One machine runs the hosts of thousands of small communities. A big community gets a machine to itself. A directory, itself kept on three machines, says which machine has which.

When Lena's app connects, her gateway looks up the hosts of her communities. It tells each one, "send me what happens here". Then Omar posts:

1. The API server checks his post and passes it to Emberfall's host.
2. The host gives it the next number in #general and saves it.
3. The host sends one copy to each gateway that asked.
4. Each gateway pushes it to its own devices.

This is **publish and subscribe**, or pub/sub. One side sends each piece of news once, and those who asked for it get a copy. The host publishes, and the gateways subscribe.

{{figure: two-posts}}

One host also means one order. In {{fig:two-posts}} both posts reach the host together, and Omar's gets 41 and Lena's 42. A screen that shows 40 and then receives 42 knows that 41 is missing, and asks for it.

| Option | Verdict |
|---|---|
| API servers look up every member's gateway for each message | Works at a cost: the same lookups again for every message, and still no single order |
| A topic per channel in a broker, a machine that only passes messages on, such as Redis | Works at a cost: it carries messages well, but who may read, who's online and who's in voice still need a home |
| One host for each community | Our pick |

The cost is one machine that matters. If a host dies, its communities go quiet until another machine takes over. A post then shows as "not sent", and the app tries again. Go deeper follows a takeover.

And every host still saves to the one database we began with.

## Step 4: Keep every message, on many machines {#split-store}

If everyone connected posts once in five minutes, that's {{all_msgs}} over all communities. One database machine takes about {{db_writes}}. And if its disk fails, every message is gone.

> Think first: {{all_msgs}} for one database that takes {{db_writes}}. We need many machines. Which messages should live together?

A channel's messages should, because we read them together. So split the messages by channel. Splitting data over many machines by a key is **sharding**, and each part is a shard. Opening #general then asks one shard, and gets its messages in order.

Spreading messages evenly instead would share the writes better. But then opening #general would ask every machine for its few newest messages.

Each shard is kept on {{store_copies}}. A message shows as sent once two of the three have it.

{{figure: three-copies}}

In {{fig:three-copies}} the third machine is slow, and Omar doesn't wait for it. It catches up a moment later. Losing any one machine now loses nothing that was shown as sent.

Memberships, roles and what each person has read are small and are looked up by person. They get a store of their own, the member store. It's sharded by person, with three copies of each shard.

The cost is that every message is written three times. And a message that shows as sent may be on only two machines for a moment. If both are lost before the third has caught up, it's gone.

So saving scales. But the host still sends every message to everyone online in Emberfall. Test that against launch night.

## Step 5: Send a message only where it's on screen {#open-channel}

On launch night, {{launch_online}} are online, and post {{launch_msgs}}. Each message goes to all of them: {{naive_pushes}}. All our gateways together push {{fleet_pushes}}.

> Think first: On launch night, sending every message to everyone online is {{naive_pushes}}. Who could we leave out, with nobody missing anything?

Turning one message into many deliveries is **fan-out**, and most of ours is for people who aren't looking. On the grid, that's a column nobody would miss.

{{figure: fewer-squares@looking}}

In {{fig:fewer-squares}}, three of the eight friends have the channel open, so 24 squares are left of 64.

So each app says which channel is on its screen. Its gateway asks the host for that channel, once for all of its devices. The host checks that the person may read it, and from then on sends #general in full only to gateways that need it.

The others need one thing, the unread mark. That takes two saved numbers:

- the channel's newest number, which the host has;
- the last number each person read in each channel. Their app saves it when they leave the channel, and at most every ten seconds while they read.

A channel is unread when its newest number is higher than your last-read one. Every {{newest_tick_s}}, the host tells the gateways which channels have a new newest number. A gateway sends each device one small mark for such a channel, and nothing more until it's opened.

Saving after every message would be far too many: all {{lookers}} in #general would save again with each new one. Every ten seconds, only a tenth of them save in any one second, spread over the member store's shards.

Because both numbers are saved, Lena's laptop soon shows the same marks as her phone, and they survive a restart. A message that mentions Lena by name still goes straight to her.

| Option | Verdict |
|---|---|
| Add gateways | Breaks: {{naive_pushes}} against {{fleet_pushes}} is over five times as many, for one community on one night. At twice the size, it's four times that |
| Send everyone everything, several messages in one push | Works at a cost: far fewer pushes, but each phone downloads {{phone_hour_bytes}} an hour, mostly for channels it isn't showing |
| Send full messages only to screens that show the channel | Our pick |

The cost: opening a channel now has to load it from the store, since the app wasn't sent what it missed. And a mark can be {{newest_tick_s}} late.

About one person in ten has #general open, {{lookers}}. That brings the channel down to {{open_pushes}}, which the gateways can push. But look at what its one host must send.

## Step 6: Send messages in batches {#batches}

#general gets half of Emberfall's messages, {{general_msgs}}. The host sends each one to every gateway, all {{gateways}}. That's {{general_sends}}, and one machine manages {{host_send_cap}}.

> Think first: The host sends each of #general's {{general_msgs}} to {{gateways}}. How do we cut that without dropping a message?

Now merge rows. This is **batching**: collecting messages for a moment and sending them together.

One batch for each channel wouldn't be enough. The other half of Emberfall's messages is spread over many slower channels. Most of those would still go out alone, at up to as many sends as #general just cost.

So the host keeps one batch for each gateway. It holds everything new in all the channels that gateway asked for, and leaves at most every {{batch_ms}}. If nothing went to that gateway in the last {{batch_ms}}, a message leaves at once. The gateway opens the batch, and gives each device one push with the channel it shows.

{{figure: quarter-second}}

{{fig:quarter-second}} shows both cases. Two friends in a small community wait for nothing. A busy community goes out four times a second, at any speed of typing.

So all of Emberfall's channels together cost the host {{batch_sends}}, at most. #general costs the gateways {{batch_pushes}}.

On the grid, eight messages in two batches to three open screens is 6 squares, where we began with 64.

{{figure: fewer-squares@batched}}

We could split #general over several hosts, but then no single place numbers its messages. Helpers between the host and the gateways would work too, and a far bigger community needs them. Here a short wait solves it with no new machines.

The cost is up to {{batch_ms}} more delay, in every channel of a busy community. The bytes stay the same, since every message is still in a batch. And nobody can read {{general_msgs}}. So Nadia can also limit how often each person posts.

Messages are under control. But beside #general is a list of who's online, and it changes all the time.

## Step 7: Show who's online in a huge community {#member-list}

People come, go and turn idle: {{status_changes}} in Emberfall. Telling everyone online about each one is {{status_naive}}, again more than all our gateways can push.

> Think first: {{launch_online}} are online, and every few milliseconds one comes or goes. Which of those changes does Lena's screen need?

Whether someone is online, idle or away is their **presence**. It's the same grid, with a row for each change. But a screen shows about {{rows_on_screen}}, and the rest of the list is out of sight.

So the host keeps one list in memory, sorted by role and then by name. An app says which rows it's showing, which for most people is the first hundred. The host sends it only the changes to those rows.

{{figure: rows-on-screen}}

In {{fig:rows-on-screen}} three people change, and Lena's screen needs one of them. If everyone in Emberfall had the top of the list open, that's about {{status_pushes}} in all. When Lena scrolls, her app asks for other rows. How many people are online is one more number, sent every few seconds.

Batching alone wouldn't do. Each phone would still download every change, for names it isn't showing.

How do we know who's here? Each app sends its gateway a heartbeat, a small "still here", every {{heartbeat_s}}. After two missed ones, the gateway closes the connection and tells the host. A person with a phone and a laptop is online while either is.

There are two costs. The first is for people who scroll down. When someone comes online above the rows Lena scrolled to, hers shift: one row in, one out. Halfway down, that's half of all changes.

So shifts travel in step 6's batches too. Even if everyone scrolled down, one push every {{batch_ms}} makes {{all_batched}}, far below what the gateways manage. The second cost is that a phone that dies shows as online for up to a minute and a half.

Text and the green dots now hold for launch night. The friends want to talk while they play.

## Step 8: Let people talk in a voice room {#voice-forward}

Ten friends can each send their voice to the other nine. In a room of {{room_size}}, each app would send its voice to everyone else: {{mesh_upload}}. A home connection may upload {{home_upload}}.

> Think first: With ten friends, each app can send its voice to the other nine. What breaks with {{room_size}}?

Upload breaks first. So put a voice server in the middle. Omar's app sends his voice once, and the server passes a copy to each of the others.

{{figure: who-sends@forwarded}}

The server doesn't decode the sound. It forwards each voice as it is, which makes it a **Selective Forwarding Unit**, or SFU. Each app receives the speakers separately and mixes them itself. That's why Lena can turn one person down.

The other way is a server that decodes everyone and sends each person one mix. It's the least to download. But the server decodes and encodes for every room, that adds delay, and nobody can turn one voice down.

Voice servers are apart from the gateways and hosts, so a busy text channel can't disturb a call. Nor should voice go through Emberfall's host: every packet, a small piece of sound, would pass through the one machine that all its text depends on. Each speaker sends {{voice_packets}}.

The upload is one stream now. The copying moved to our server, and it still sends every voice to everyone. That's the grid again.

## Step 9: Keep a room of hundreds clear {#loudest}

The boss goes down, and all {{room_size}} shout. Every voice to everyone is {{shout_packets}}. One voice server forwards {{voice_server_cap}}. And nobody can follow that many voices anyway.

> Think first: All {{room_size}} shout at once. What should the voice server forward?

First, silence. An app sends sound only while its owner is speaking. The app decides that itself, by **voice activity detection**. On a calm evening that's enough, because two or three people talk and the rest send almost nothing.

A shout needs a cap. Each packet carries its loudness beside the sound, so the server can compare speakers without decoding anyone. It forwards only the loudest {{voices_kept}}: {{kept_packets}} at most.

{{figure: voice-grid@loudest}}

{{fig:voice-grid}} has eight friends all shouting. Keeping the two loudest leaves 16 copies of 64.

The loudest change from word to word. So a speaker keeps their place through a short pause, and one cough doesn't take it: someone else must stay louder for a moment. Nobody is cut off mid-word.

Splitting the room over several voice servers would let the servers keep up. But each phone would still receive and play every voice, {{shout_download}}.

The cost: in a shout you hear the loudest {{voices_kept}}, and not your friend, unless they're one of them. A loud keyboard can take a place too. So in a big room, Nadia can choose who may speak.

The room is clear enough to follow. Now Lena's Wi-Fi starts to lose packets.

## Step 10: Keep a voice smooth on bad Wi-Fi {#lost-packets}

Omar's voice travels as small packets, one every 20 ms. Lena's Wi-Fi loses the third. Over the WebSocket we use for text, the fourth, fifth and sixth now wait until the third is sent again.

> Think first: Lena's Wi-Fi loses one packet of Omar's voice. Should we send it again?

For text, everything must arrive, so late is fine. For voice, late is useless.

The WebSocket runs on TCP, which delivers everything in order and holds back whatever comes behind a lost packet. So voice doesn't use it. Voice goes over UDP, which sends each packet once and never waits.

Packets also arrive unevenly, even when none is lost, and would stutter if played as they come. So Lena's app holds each one for about {{buffer_ms}}, then plays them evenly, in order. That short wait is a **jitter buffer**. If a packet isn't there when its turn comes, the app skips it, and stretches the sound around it to fill the 20 ms.

{{figure: packet-three@skipped}}

{{fig:packet-three}} plays the same six packets both ways. A round trip between the voice server and Lena takes 100 ms here. Waiting for the third leaves a tenth of a second of silence, and everything after it is late. Skipping it costs 20 ms of guessed sound, and the fourth plays on time.

The cost is that everyone hears everyone {{buffer_ms}} later. A buffer of a full second would hide nearly every loss, but people would talk over each other. And half a second of dead Wi-Fi is still heard as a hole.

Some office networks block UDP. There the app falls back to TCP, and sounds worse.

The packets go to a voice server. Which one, and who chose it?

## Step 11: Put a whole room on one voice server {#join-room}

Omar and Lena both tap the raid room. If each app picks the voice server nearest to it, they can land on two different ones. Then they're in the same room and don't hear each other.

> Think first: Omar and Lena tap the same voice room. How do both apps end up on the same voice server?

Let the host decide. It's the one place that knows Emberfall's rooms, and who is in them.

{{figure: same-server@one}}

1. Omar taps the raid room. His app asks the host, over the connection it already has.
2. The host checks that he may join.
3. If the room is empty, the host picks a voice server near most of the community, with room to spare. Every voice server reports its load and its rooms to the voice list once a second, and the host reads that list.
4. It answers with that server's address and a short-lived signed pass, a note only our servers could have written. The voice server can check it without asking anyone.

Lena asks too, and gets the same address. Agreeing how to set up a call, on a separate path from the sound, is **signalling**.

Writing down one voice server per room for good wouldn't do. Tonight that machine may be full, or dead.

The cost: someone who lives far from the rest hears everyone later. If the host dies, calls go on, but nobody new can join until another takes over and knows where each room is. If the voice server dies, its reports stop, and the host gives the room a new one. Go deeper follows those few seconds.

Every part now holds the crowd once it's there. Next comes the crowd all moving at once.

## Step 12: Survive everyone opening one channel {#one-read}

On Thursday, Nadia mentions everyone in #announcements: the gate opens on Friday at 20:00. {{tappers}} tap it within ten seconds. That's {{tap_reads}} of the same page. The three copies of that channel can answer {{copies_cap}}.

> Think first: {{tap_reads}} for the same page, and its three copies can answer {{copies_cap}}. What do all these requests have in common?

They want the same thing. More shards don't help, since new machines would take other channels, not this one. More copies of every channel would help, but we'd pay for them all year, for one busy minute in a few channels.

So put data servers in front of the store: machines that keep no messages, and only read the store for others. Each channel always goes to the same one.

The first request starts a read. Requests that arrive while it runs wait for it, and share its answer. That is **request coalescing**.

{{figure: same-page@shared}}

A read takes about {{page_read_ms}}, and only one runs at a time for a channel. So this channel costs the store at most {{shared_reads}}, however many people tap. The data server isn't flooded either. Each API server first merges the requests that reached it, and passes on one.

A cache, a fast store of ready answers, is the usual idea here. It would be empty at the moment the crowd comes, so they'd all miss together. Sharing a read keeps nothing, so there's nothing to clear when a message is edited.

If a data server dies, its channels move to another one. It held only waiting requests, and the apps ask again.

The cost: a slow read is slow for everyone who shares it. And the copy it read can be a moment behind. The gateways hear each channel's newest number, so a gateway tells the app that number when it opens the channel. If the page stops short of it, the app asks again.

That was a crowd reading. On Friday at 20:00, the crowd comes in.

## Step 13: Let the crowd in at a steady pace {#front-door}

{{launch_online}} open Emberfall in the first minute, {{arrivals}}. Some are new, like Juno, and most joined earlier. For each one, the host checks roles and places a name in the list, and it manages {{host_arrival_cap}}. If everything waits in one line, a message posted at 20:01 waits {{post_wait}}, even with the host at full speed.

> Think first: {{arrivals}} arrive, and Emberfall's host can take in {{host_arrival_cap}}. Who should wait, and what should they see?

The gateways have room for this crowd. The one host doesn't, even with a machine to itself. New machines take minutes to start, and the crowd came in one. Emberfall would still have one host.

So the host keeps two lines.

{{figure: two-lines@two}}

Messages and voice joins go first, always. Arrivals wait in the second line. The host could take in {{host_arrival_cap}}, but lets in {{let_in}}, and keeps a fifth of its time for the people already talking. Deciding who waits, before an overload decides it, is **admission control**.

Juno isn't left at a blank screen:

- An API server saves her membership at once, so she never has to tap Join twice.
- Her app loads #general through the data servers, and again every {{refresh_s}}.
- She can post, and her messages go in the first line.
- When her turn comes, live updates start, and her name appears in the list.

{{figure: doors-open}}

{{fig:doors-open}} shows the line emptying. After the first minute {{waiting}} are waiting, so their reloads come to {{refresh_reads}}. Those are spread over all the API servers, and step 12's shared reads keep them from the store.

Turning people away with "try again later" would be worse. They'd tap again at once, and the crowd at the door would grow.

The cost is the wait. The last to arrive waits about {{longest_wait}} for live updates, and until then sees #general a few seconds late. A bigger crowd waits longer.

This is the final design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. The first is Omar's message.

{{figure: flow-message}}

The second is Omar's voice.

{{figure: flow-voice}}

The third is Juno, at the door.

{{figure: flow-arrival}}

Only messages and what we know about members must survive a restart. The rest is rebuilt from the gateways and voice servers that are still running.

{{figure: stores}}

## In the interview {#interview}

Spend your time on fan-out. It's in the text, the member list and the voice room, and each cut is a small argument with a number. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the largest community, how fast, what may be lost |
| 10 | Steps 1 to 4: one server, gateways, a host per community, messages split by channel |
| 12 | Steps 5 to 7: open screens only, batches, rows on screen |
| 10 | Steps 8 to 11: one voice server, the loudest few, late against lost |
| 8 | Steps 12 and 13: shared reads, and the two lines |

Don't size everything. The sums that pay are launch night's pushes, what one host sends, and how fast it takes people in.

Expect a push on one of these. Each is answered under Go deeper.

- Emberfall's host dies during the launch. What do people see, and what happens to its voice rooms?
- A voice server dies mid-call. What happens to its rooms?
- How does a phone that was offline catch up?
- How do you store a channel with years of messages?
- What changes at a million people online?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one community from ten friends to launch night.

1. A connection that stays open lets the server speak first.
2. Many gateways scatter the friends, and one host per community brings them back together, in one order.
3. Messages are split by channel, on three machines each.
4. Text: leave out screens that aren't looking, and merge messages into batches.
5. Who's online: send only the rows on screen.
6. Voice: send once, forward the loudest few, and skip what's late.
7. A crowd: share one read, and let people in at a pace the host can keep.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### The community's host dies {#host-dies}

A host owns its community by a **lease** in the directory: a claim that runs out unless it's renewed every few seconds. When Emberfall's host dies, the lease runs out, and the directory gives Emberfall to another machine.

{{figure: takeover}}

The new host starts empty, and the old one may not be dead, only cut off. So each takeover gets a higher owner number, and the new host works in this order:

1. It writes its owner number to two of the three copies of each channel. From then on they refuse a save with a lower one, and so do the gateways.
2. Only then does it read each channel's newest number, from two copies, since one alone may be behind.
3. The gateways say which channels their devices show, and messages flow again.
4. It reads from the voice list which server each of Emberfall's rooms is on. Until it has, no voice join is answered.
5. Who's online, and who's in each room, follow more slowly, through step 13's second line.

The order of the first two matters. If the new host read first, the old one could still save a message in between, and two messages would get the same number.

The fourth keeps a room whole. A host that didn't know the raid room was running would pick a fresh server for the next person, and split it. If a room opened too late to be on the list, its apps still tell the new host which server they're on. It keeps the one with the most people, and sends the others there.

For a few seconds posts show as "not sent" and are tried again. The member list is short, and calls go on as before.

If the whole directory is out of reach, nobody can be given a community, so no new host can appear. The hosts that run carry on, even with a lease they can't renew, because the owner number is what keeps two hosts apart. The gateways use the addresses they already have. If a host dies during those minutes, its communities wait for the directory.

We use the same handover on purpose. When Nadia announced the launch, we moved Emberfall to a machine of its own that way, on a quiet morning.

### A voice server dies mid-call {#voice-dies}

The raid room is on a voice server, and its power fails. Every app is sending to a machine that isn't there.

Each voice server reports to the voice list once a second. After three missed reports, the list tells the hosts. Each host picks a new server for its rooms, and sends everyone the new address.

{{figure: room-moves}}

That's about {{voice_gap}} of silence, and nobody has to tap anything. The new server needs only the list of who's in the room, and old sound is useless, so nothing else has to be copied. We keep enough voice servers spare for the rooms of a lost one.

A server might be cut off from the list and still be running. So each new address comes with a higher number, and apps follow the highest. It starts with the host's owner number, so it keeps rising after a takeover. The old server closes a room once its people have left.

The voice list is kept on three machines too. If the list itself goes silent, that says nothing about the voice servers, so no host moves a room. Calls go on, and new rooms use the last list the host read. A list that has just restarted waits for a few rounds of reports before it calls any server gone.

A second voice server ready for every room would save those seconds, for twice the traffic all year.

### Missed messages and messages sent twice {#missed}

Lena's phone goes through a tunnel. A push is only a hint, and the message itself is in the store. So when her phone is back, it compares numbers.

{{figure: tunnel}}

It has everything up to 40, and then 44 arrives. It asks for the three between them. If a hundred messages passed, it loads the newest page instead, and older ones when she scrolls.

When a gateway dies, all its devices connect again. Each waits a short random time first, so they don't all arrive together.

The other way round, Omar's post may be saved while the answer is lost. His app sends it again with the same id. The host remembers the ids of the last few minutes, and answers with the number it already gave. A host that has just taken over checks the newest saved messages for that id, so his message never shows twice.

### Where the time goes {#two-budgets}

We promised a message in under a second, for 99 in 100. Add up each part at its slow end, not its average:

| Part | Slow, in ms |
|---|---|
| Omar's phone to the host | 120 |
| Two copies saved | 60 |
| Waiting for the batch | 250 |
| Host to gateway to Lena's phone | 150 |
| Lena's phone draws it | 50 |

That's 630 ms, so the batch wait fits. A wait of a full second wouldn't.

Voice has about 200 ms, and no slack.

{{figure: delay-parts}}

{{fig:delay-parts}} adds it up: 20 ms to record a packet, the trip in to the server, the trip out to Lena, and her buffer. With a server near both friends that's 180 ms. If Omar is an ocean away, it's 280, and people start to talk over each other.

No server fixes that distance. The host picks the place that suits most of the room, and Nadia can choose the region herself.

### Someone is banned mid-conversation {#banned}

A ban must hold even if a machine dies halfway. So it's saved first, in the member store, and only then does the host act.

The host tells the person's gateways to stop their updates, and the voice server to drop them. It repeats this until each one confirms. Meanwhile API servers check the saved row on every read and post, so someone who's banned can't load or say anything new.

A host that takes over reads the bans again before it lets anyone subscribe. A changed role takes the same path: saved first, then sent to everyone it touches. What is already on the banned person's screen stays there. We can't take it back.

### A channel with years of messages {#long-channel}

Split by channel alone, #general grows for ever on the same three machines. So a shard's key is the channel and a stretch of time, say ten days.

{{figure: pieces}}

Opening the channel reads the newest piece. In {{fig:pieces}} two pieces are empty, because nobody spoke for weeks. Reading back through them one at a time is slow. So we keep a small list, for each channel, of the pieces that hold anything.

Different pieces land on different machines, so an old channel spreads out over the store. The busiest piece is always today's, and one machine takes that easily: {{general_msgs}} against {{db_writes}}.

An edit or a delete keeps the message's number. A deleted message leaves an empty row, so a phone that fetches by number doesn't think one is missing.

### A million online in one community {#bigger-still}

At {{big_online}}, one host fails in a new place. Its second line alone would take {{big_wait}}.

So take the work for each person away from it. A **relay** sits between the host and the gateways, and serves its share of the people. It checks what they may read, and sends the rows they show. The host numbers messages and sends each batch to a few relays.

{{figure: relays}}

Each relay has a door of its own, so ten relays let people in ten times as fast. The member list is split too. Each relay keeps its own people in order, and the first hundred names are merged from the first hundred of each.

It costs a hop of delay for every message. If a relay dies, its share of the people wait while another one takes them. And relays must be running before the crowd comes, which is why Nadia's announcement matters. Most communities never need one.
