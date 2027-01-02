## The question {#question}

Maya, at home in London, starts a meeting on her laptop and sends the link to her team. Ben opens it on his laptop, and Ravi on his phone, on a train. Lena joins from Sydney. They see and hear each other as they speak.

Design the service that carries this meeting.

{{figure: question}}

Here's one problem to keep in mind. Maya says a sentence, and one small piece of it gets lost on the way to Ben. Should his app ask for that piece again? Step 2 answers it, and much of the design follows from the answer.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many people can be in one meeting? | Most have fewer than ten. The largest has 1,000. |
| How many people are in meetings at the busiest moment? | About 5 million, all over the world. |
| How much delay is acceptable? | From mouth to ear, {{near_budget}} in one part of the world, and {{far_budget}} across it. |
| When a connection is weak, what matters most? | Voice, always. Then a shared screen, then the person talking, then everyone else. |
| What may people notice when a server fails? | A gap of a few seconds. They must not have to start the meeting again. |
| Does it work in a browser? | Yes, and in our own apps on laptops and phones. |

So a host starts a meeting and shares a link, and people join by opening it. Everyone sees and hears the others, live. Anyone can share a screen, and its text stays readable.

One person's weak connection never makes the meeting worse for the others. And a meeting outlives the server that carries it.

We're not building recording, chat, captions, phone calls, or broadcasts to huge audiences.

## The numbers that matter {#numbers}

Six numbers decide this design. All of them are assumptions you'd agree with the interviewer. Speeds are in Mbps, megabits a second, or kbps, which is a thousand times less.

- **Delay:** {{near_budget}} from mouth to ear. It decides how packets are sent, and how close our servers must be.
- **A large video:** {{large_copy}}. It decides how many copies fit on a link.
- **A home's upload:** {{home_up}}. It decides who makes the copies.
- **The largest meeting:** {{biggest_meeting}}. It rules out sending everyone to everyone.
- **One media server:** it sends {{server_send}} at most. It decides what a big meeting may send.
- **The busiest moment:** {{people_peak}}. It means thousands of servers, so people must find the right one.

{{all-numbers}}

## Step 1: Connect two people {#two-people}

Maya starts a meeting and sends Ben a link. Ben's app knows the link, and nothing about where Maya is.

> Think first: Ben opens Maya's link. What does his app need to find out before he can hear her?

It needs to know how to reach her app, and which video formats both apps can play. So there are two paths.

The first path sets the call up. A meeting service keeps a row in a database for each meeting. Each app holds a connection open to that service, so the service can send it messages at any time.

When Ben joins, the service passes his app's details to Maya's app, and hers to his. These messages are called **signaling**.

The second path carries the voice and video. It runs straight from one app to the other, and our service never sees it. {{fig:call-setup}} shows both.

{{figure: call-setup}}

At home, though, an app sits behind a router, the box that connects the home to the internet. The app doesn't know its own outside address. So it asks a small server of ours, "what address do you see?", and sends that answer through the meeting service.

Voice and video travel in small pieces, called packets, and a router refuses packets from strangers. But it lets in answers from an address that the app has just sent to. So both apps send first, and both routers open.

Some networks refuse even that. The packets then need a server of ours in the middle. Step 3 puts one there for a better reason.

The two apps can now reach each other. But packets get lost on the way, and a voice can't wait for them.

## Step 2: Keep the voice on time {#on-time}

Maya's app sends a packet of her voice every 20 ms. The fourth one is lost. If Ben's app waits for it to be sent again, everything Maya says after it waits too.

> Think first: One packet of Maya's voice is lost, and the next ones have arrived. What should Ben's app do?

It should play on without it. That answers the problem from the start: a voice packet that comes too late is as useless as one that's lost.

> Know first: apps have two common ways to send packets. **TCP** delivers everything in order. If one packet is lost, it holds back all the later ones until the lost one has been sent again. **UDP** delivers whatever arrives, as it arrives, and never waits.

So we send voice and video over UDP. But packets also arrive unevenly: one takes 20 ms, another 55. Played on arrival, the voice would stutter.

So Ben's app holds each packet for about {{buffer_wait}} before playing it. That short wait is a **jitter buffer**, and it gives slow packets time to arrive.

{{figure: late-packet}}

In {{fig:late-packet}}, each packet is due 60 ms after it left: 20 to travel, and 40 to wait. Packet 5 takes 55 ms and lands after packet 6, yet both play on time. Only packet 4 is missed. The app fills those 20 ms with a guess from the sound before, and a gap that short is hard to hear.

| Option | Verdict |
|---|---|
| TCP | Works at a cost: each loss holds up the voice for at least one round trip. We keep it for networks that block UDP |
| UDP, and wait a whole second so nothing is missed | Breaks: people start talking over each other |
| UDP, with a short wait | Our pick |

The wait is part of the delay, so it has to fit our limit.

{{figure: voice-budget}}

Maya's voice reaches Ben in {{voice_near}}, and the limit is {{near_budget}}. On an uneven link the app makes the wait longer, and the spare room is there for that.

Video is less forgiving, because a missing piece can't be guessed. If there's still time, the app asks for a lost video packet again. Browsers have all of this built in, under the name **WebRTC**, and our own apps can use the same code.

Two people are fine. Then the rest of the team joins.

## Step 3: Let ten people see each other {#one-copy-up}

Ten people are in the meeting. Maya is talking, and the other nine all want her large. So her laptop sends nine copies of the same large video, {{large_copy}} each. That's {{mesh_up}}, and her home can upload {{home_up}}.

> Think first: Ten people join, and Maya's home can't upload nine large copies of her video. Who else could make them?

Smaller copies only move the limit. Nine medium copies are {{mesh_medium}}, and Maya's home can upload that. But everybody sends, and Ravi's phone, on a train, can upload only {{ravi_link}}. And now nobody can see the speaker large.

{{figure: upload-load}}

A data centre, a building full of servers, has the upload speed that homes and phones lack. So Maya uploads one copy to a media server of ours, and the server makes the other copies.

{{figure: copies@one-copy-up}}

The media server doesn't open the video. It looks at the outside of each packet, and passes it on to the people who need it. A server like this is called a **selective forwarding unit**, or SFU.

Opening and re-encoding video is the heavy work. Without it, one machine can serve hundreds of people.

| Option | Verdict |
|---|---|
| Everyone sends to everyone | Works at a cost: fine for three or four. At ten it's too much for a phone, and each copy is more work for the laptop |
| A server mixes everyone into one video | Works at a cost: one small download each. But the server opens and re-encodes video for every meeting, which takes far more machines and adds delay |
| A server forwards each packet | Our pick |

A server in the same city adds only a few milliseconds of delay. And it has a public address that anyone can reach. So two apps behind two routers no longer have to find each other. We send calls between two people this way too, so nothing has to move when a third one joins.

The cost is bandwidth, the amount of data we send. All voice and video now crosses our servers, and we pay for it. And each person still downloads a video of every other person, which Ravi's phone can't.

## Step 4: Serve a phone and a laptop together {#three-sizes}

If Ravi gets everyone large, that's {{all_large_down}} to download. His phone gets {{ravi_link}}. And the server can't shrink a video that it never opens.

> Think first: Ben's laptop can take a large video of Maya, and Ravi's phone can't. The server only forwards. What could Maya's app do?

It can send her video in three sizes at once: large, medium and small. This is called **simulcast**. The server picks one size for each person and forwards only that.

{{figure: three-sizes}}

Ben gets Maya large. Ravi gets her medium, and a small video of each of the other eight. With the voices of the people talking, that's {{ravi_mix}}, less than the {{ravi_link}} his phone gets. Even for Ben, a small tile on the screen never needed a large video.

| Option | Verdict |
|---|---|
| Maya sends only what Ravi can take | Breaks: eight other people see a blurred Maya because one of them is on a train |
| The server re-encodes a version for each person | Works at a cost: opening and encoding video is the expensive work that step 3 avoided |
| Maya sends three sizes | Our pick |

Maya now uploads {{three_up}} instead of {{large_copy}}, and her laptop encodes three times. Someone with a weak upload sends only the smaller sizes, and nobody else's video gets worse.

This works until Ravi's train nears a tunnel.

## Step 5: Follow a connection that keeps changing {#adapt}

Near the tunnel, Ravi's link falls from {{ravi_link}} to {{ravi_weak}} within seconds. If the server keeps sending the same amount, packets pile up on the way. His voice and his video freeze together.

> Think first: Ravi's train nears a tunnel, and his link gets weaker every second. How can the server tell before his voice breaks up?

It can watch how packets arrive. Ravi's phone reports the arrival time of each packet to the server, several times a second. Packets sent evenly should arrive evenly.

{{figure: arrival-gaps}}

When they arrive further and further apart, a queue of waiting packets is growing somewhere on the way. So the link carries less than we're sending. The server cuts back at once, before packets are lost. Working out a link's speed like this is called **bandwidth estimation**.

Then the server spends what Ravi's link can carry, in order: voices first, then the person talking, then everyone else. It always stays a little below the estimate, so no queue builds.

Ravi can't change size in the middle of a video, because most of its pictures hold only what changed since the last one. So the server asks Maya's app for one whole picture in the new size, and switches when it arrives.

{{figure: ravi-share}}

With {{ravi_weak}}, Ravi keeps the voices, a medium Maya and one small video. The other tiles become still photos. With {{ravi_bad}}, he has the voices alone, and his screen says why. He can follow the meeting all the way down.

| Option | Verdict |
|---|---|
| Wait until packets are lost, then send less | Works at a cost: by then the queue is long, and the voice stuck in it is already late |
| Let Ravi pick a quality in the settings | Breaks: his link changes many times in one journey |
| Watch the gaps between arrivals, and cut back early | Our pick |

The estimate is a guess, and sometimes it's too low. Then Ravi sees a smaller Maya than he could. And when his link improves, the server waits for a few steady seconds before it sends more, or the picture would flicker between sizes.

The same happens in the other direction. When Ravi's own upload weakens, his phone stops sending its largest size first, and keeps his voice to the end. If the link goes completely, he hears nothing until it returns and his app reconnects.

Shrinking works for faces. Then Maya shares a spreadsheet.

## Step 6: Keep a shared screen readable {#share-screen}

Maya shares a spreadsheet. Ravi's link is weak, so the server sends him a smaller picture, as it would of a face. He can't read a single number.

> Think first: Maya shares a spreadsheet, and Ravi's link can't carry it smoothly and in full. What should he lose, and what should he keep?

A face has to move, and it can be a little blurred. A spreadsheet has to be sharp, and it hardly moves. So on a weak link they should give up different things.

{{figure: sharp-or-smooth}}

A shared screen is therefore a stream of its own, beside Maya's camera. It always keeps its full size, because shrinking is what makes the numbers unreadable. When the link is weak, it sends fewer pictures a second instead.

Maya's app sends two versions, both sharp. The smooth one takes {{screen_fast}}. The slow one has one picture a second, and takes {{screen_slow}}. Ravi gets the slow one.

{{figure: screen-order}}

The shared screen comes right after the voices, as we agreed at the start. {{fig:screen-order}} fills Ravi's {{ravi_weak}} in that order. The sheet gets its space, and Maya's face shrinks to a small tile.

Scrolling looks jerky to Ravi. And someone who shares a film wants the opposite, so the app has a "share as video" switch that treats the screen like a camera. Maya uploads {{share_up}} now, and her home can still take that.

The team of ten works, on any link. Then the same link goes out to the whole company.

## Step 7: Hold a meeting of a thousand people {#seen-or-heard}

Now {{biggest_meeting}} are in the meeting, with Lena and her colleague Tom among them. Sending everyone to everyone is {{everyone_sent}}, even at the smallest size. One media server sends {{server_send}}.

> Think first: A thousand people are in the meeting. Does each of them need the other 999 videos and voices?

No. Each person would have to download {{everyone_down}}, for faces that don't fit on any screen. Sound has the same problem: with every microphone open, it's {{everyone_voices}} for each person, and nobody could follow it.

So we use one rule: send only what someone can see or hear.

{{figure: on-screen@seen-or-heard}}

Start with the videos. A screen shows one large one and perhaps eight small. Each app tells the server which videos are on its screen, and gets only those. When Ben scrolls, his app asks for the next eight.

A camera that's on nobody's screen is told to stop sending.

Then the voices. The server forwards only the {{voices_kept}} that are loudest. Each app writes how loud it is on the outside of its voice packets, so the server can rank them without opening any sound.

{{figure: loudest}}

Whoever has been loudest for a second or so is the **active speaker**, and takes the large place on everyone's screen. Waiting that second stops a cough from taking it.

| Option | Verdict |
|---|---|
| Mix all the voices on the server | Works at a cost: one stream each, but the server must open every voice, and make you a mix without your own |
| Send the videos on screen and the loudest voices | Our pick |

Each person now downloads at most {{person_rate}}: three voices, one large video or shared screen, and eight small ones. It's the same in a meeting of ten and in a meeting of a thousand.

{{figure: big-meeting-load}}

There are costs. When a fourth person talks over three others, nobody hears them. And when someone new starts to talk, their large video appears a moment after their voice.

One server can now hold the largest meeting. But we have {{people_peak}} in meetings at once.

## Step 8: Bring a meeting together on one server {#find-server}

One media server carries about {{people_per_server}}. So at the busiest moment we run about {{media_servers}}. Ben opens the link. Which one is Maya on?

> Think first: We run thousands of media servers, and Maya is on one of them. Ben opens the link. How does he end up on hers?

Write it down. The meeting database gets a placements table that says which media server each meeting is on. Maya's meeting has the id kite-42, and its row says London 7.

The first person to join makes the meeting service pick a server with room, and save that choice. Everyone after that is sent to the same one. To know who has room, each media server reports its load to the meeting service every second.

But Maya and Ben may open the link in the same instant. Both requests find no row, and each picks a server. So the save is a **conditional write**: it adds the row only if the meeting has none. The database does the check and the write as one step.

```sql
-- one of the two wins; the other gets no row back
INSERT INTO placements (meeting, server)
VALUES ('kite-42', 'London 7')
ON CONFLICT (meeting) DO NOTHING
RETURNING server;
```

The `ON CONFLICT` line says what to do if the meeting already has a row: add nothing.

{{figure: same-instant}}

Maya's request wins. Ben's is refused, so it reads the row and sends him to London 7 as well.

| Option | Verdict |
|---|---|
| A load balancer, which spreads requests over servers, sends each person to any free one | Breaks: Maya and Ben land on different servers, and neither sees the other |
| Work out the server from the meeting's id, with a hash, a fixed rule that makes a number from an id | Works at a cost: no table, but it can't tell a call of two from a meeting of a thousand. And when the list of servers changes, new joiners go to the wrong one |
| Pick a server with room, and write it down once | Our pick |

Nobody knows how big a meeting will get. So we fill a server only to {{fill_share}} of what it can send. The rest is room for meetings that grow, and for people who arrive from a server that failed. A meeting that outgrows even that is under Go deeper.

The cost is that every join needs the database, and that we pay for room we don't use. People already talking don't need it at all.

Each meeting now lives on one server, in one city. Lena and Tom are in Sydney.

## Step 9: Keep nearby voices nearby {#near-everyone}

Lena and Tom are in the company meeting, which runs on London 7. So Lena's voice travels to London and back to reach Tom, in the same city. That takes {{voice_detour}}, and the limit is {{near_budget}}.

> Think first: Lena and Tom are both in Sydney, and the meeting's server is in London. What do they notice, and what would you change?

They notice that they keep talking over each other. Moving the meeting to Sydney would only give Maya and Ben the same problem. A server halfway would be far from everyone. So the meeting gets a server in each place.

{{figure: detour@near-everyone}}

Each person connects to a media server near them: Lena and Tom to Sydney 3, Maya and Ben to London 7. The servers then forward to each other. London sends each stream that Sydney needs once, and Sydney makes the copies for its own people. Media servers joined like this are called **cascaded SFUs**.

{{figure: voice-paths}}

Lena now reaches Tom in {{voice_near}}. Maya reaches Lena in {{voice_far}}, inside the {{far_budget}} we agreed for across the world.

Two rules keep the servers in step. A server passes on only what its own people send, never what another server sent it, so nothing goes round in circles. And each server sends the others its own loudest three voices. Each then ranks all of those for its own people, so London and Sydney hear the same three.

The placements table now has one row for each place the meeting is in. The conditional write changes with it: it adds Sydney's row only if this meeting has none for Sydney.

{{figure: placements@near-everyone}}

London and Sydney still hear each other later than neighbours do, and no design removes that distance. Traffic between cities also costs more, which is another reason to send each stream across once.

The meeting now also depends on two servers and the link between them. Go deeper covers the link. Here, a server fails.

## Step 10: Survive a server that stops mid-sentence {#server-dies}

Maya is talking when London 7 stops. Everyone on it hears silence. The meeting has to go on without anyone starting it again.

> Think first: Maya is in mid-sentence when her media server stops. What has to happen before people hear her again?

There's nothing on London 7 to rescue. Its packets are already too late, and who is in the meeting is in the database. People only need to agree on a new server. But first we must be sure that the server is the problem.

Two signals tell us.

- The server's own. Its report every second is also its **heartbeat**: a sign that it still works. It sends one only after a test packet has passed through the part that forwards, so a server that hangs goes quiet too.
- Its people's. The server sends each app a tiny packet even when nobody talks. An app that gets nothing at all for {{dead_after}} tells the meeting service that it has lost the sound.

{{figure: two-signals}}

{{fig:two-signals}} has the four cases. "Most" means more than half of the people on that server, so one bad connection in a big meeting can't move it.

- *A few lost the sound, and the heartbeats go on.* It's their own connection, such as Ben's Wi-Fi. In a big meeting, somebody always has this. Nothing moves, and those few reconnect to London 7.
- *Most lost the sound, and the heartbeats go on.* London 7 can reach us, but people can't reach it. Its meetings move.
- *Few lost the sound, and the heartbeats stop.* London 7 only lost its line to the meeting service. Its meetings carry on, and it gets no new ones.
- *Most lost the sound, and the heartbeats stop.* London 7 is dead. Its meetings move.

So the people decide whether a meeting moves. The move itself is one conditional write: change London's row to London 12, if it still says London 7.

{{figure: server-move}}

Maya's app and Ben's both complain, and both complaints ask for a new server. The first changes the row. The second finds it changed, and uses London 12 as well.

The meeting service then tells every app on London 7 to join London 12, over the set-up connections that are still open. It tells Sydney 3 to link there.

Each app also gets a new pass: a short note, signed by the meeting service, that names the person and the server. A media server lets nobody in without one, and the old pass says London 7.

{{figure: placements@server-dies}}

What if London 7 is still running, and a few people can still hear it? They're told to move too, so nobody stays behind.

{{figure: silence}}

People on London 7 lose at most about {{back_in}}. They see the last picture and the word "Reconnecting", and what was said in that time is gone. Each app waits a random moment before it connects, a second at most, so that they don't all arrive at once. Lena and Tom keep talking to each other throughout.

| Option | Verdict |
|---|---|
| Each app picks another server by itself | Breaks: Maya and Ben can pick different ones, and the meeting splits |
| Every app stays connected to two servers all the time | Works at a cost: the gap is under a second, but we pay for every upload and every server twice |
| Move the meeting once in the database, and tell everyone | Our pick |

London 7 carried many meetings, and each gets its own pick. Most are small, so they spread over many servers, into the room that step 8 kept free.

The company meeting is too big for that. It needs up to {{big_meeting_sent}}, and a server filled to our plan has {{spare_room}} left. The service knows this before it picks, because it counts the meeting's people in the database.

So in each city we keep a few media servers running with nothing on them, and London 12 is one. We pay for them to wait. If none is free, the meeting gets two servers in London, linked like London and Sydney. Go deeper shows how.

## The final design {#final}

Here's the whole system. The set-up side decides who is in a meeting and where it runs, and the media side carries it.

{{figure: map}}

Two flows run through it. The first is Lena joining. She's the first to join from Sydney.

{{figure: flow-join}}

London 7 and Sydney 3 can check a signed pass themselves. So a media server never has to ask the database who somebody is.

The second is one sentence of Maya's, on a normal day.

{{figure: flow-talk}}

Maya uploads once. Ben, Ravi and Lena each get what their own link and screen can use. This is what the database keeps, and no voice or video is ever in it.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: who makes the copies, how quality follows a weak link, and what happens when a server dies. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: meeting size, delay, what matters most on a weak link |
| 7 | Steps 1 and 2: the two paths, and why voice never waits |
| 15 | Steps 3 to 6: one copy up, three sizes, a changing link, a shared screen |
| 12 | Steps 7 to 9: a thousand people, finding the server, two cities |
| 6 | Step 10: a server dies |

Do a sum only when it decides something: nine copies against a home's upload, and a thousand people against one server.

Expect a push on one of these. Each is answered under Go deeper.

- What if a company's network blocks UDP?
- What happens when a piece of video is lost?
- What if a meeting outgrows its server?
- Everyone joins at nine o'clock. What breaks first?
- What if the meeting service goes down, or the link between two cities?

What each level should show:

{{levels}}

## Recap {#recap}

We started with two people, and let each new one break something.

1. Two people: one path sets the call up, and another carries it.
2. A lost packet: play on without it, after a short wait.
3. Ten people: each sends one copy, and a server makes the rest.
4. A phone and a laptop: three sizes, and one for each person.
5. A tunnel: watch the gaps, and give up faces before voices.
6. A spreadsheet: keep it sharp, and send fewer pictures.
7. A thousand people: send only what someone sees or hears.
8. Thousands of servers: write down which one, once.
9. Two cities: a server in each, and each stream across once.
10. A dead server: most people lost the sound, so move the row and tell everyone.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Getting through routers and firewalls {#blocked-networks}

Lena joins from a hotel whose network blocks UDP. Her app can't know that in advance. So it tries several ways at once, and keeps the best one that works. The routine that does this is called **ICE**.

{{figure: ways-through}}

UDP to the media server is best. TCP to the same server is next: it works, but each lost packet holds up the voice behind it. The last way is a relay of ours that takes a sealed connection on the port that websites use, so a strict firewall sees ordinary web traffic. Such a relay is called **TURN**.

A relay adds one more stop, so we put relays next to the media servers. That keeps the extra delay to a few milliseconds. The relay can't open the packets either.

The small server from step 1, which told an app its outside address, also has a name: **STUN**. Our media servers have public addresses, so we now hardly need it.

### When a piece of video is lost {#lost-picture}

Most pictures in a video hold only what changed since the last one. So if one is lost, every later one is missing its starting point. Ben sees a frozen or smeared Maya until a whole picture comes. A whole picture is a **keyframe**, many times bigger than a change.

{{figure: picture-chain}}

Ben's app first asks for the missing packet again. The media server keeps the last second of packets, so it can answer by itself, without asking Maya. If the packet can still arrive in time, nobody notices.

If it can't, his app asks for a keyframe, and the server passes the request to Maya's app. In a big meeting, one bad moment can make hundreds of apps ask at once. The server combines those into one request, and sends at most one every half second or so. Otherwise Maya's upload would fill with keyframes.

On a link that keeps losing packets, the server can also add spare ones, from which the app rebuilds a lost one. That costs bandwidth, so it's for links where asking again takes too long.

### When a meeting outgrows its server {#outgrown}

Kite-42 started as a team of ten on London 7, beside many other meetings. Those already use the {{server_plan}} we plan for. Then the whole company opens the link. Forty are in Sydney, and the rest would bring London 7 to {{grown_load}}, more than it can send.

{{figure: outgrown-load}}

So meetings spread before that. When London 7 reports more than {{full_line}}, the meeting service stops sending it new people. The next person to join kite-42 in London makes the service add a second London row. It picks an idle server, London 9, because nobody knows how many more will come. It's the same conditional write, with London-2 as the place, and everyone after that goes there.

If that one fills to the same line, a third row follows. Nobody who is already in the meeting has to move. London 7 and London 9 link up exactly as London and Sydney do. The space above the line is for people already inside, who may switch to a larger video.

The same row solves another case. Sometimes one internet provider can't reach London 7, and everyone else can. Too few people complain for the meeting to move. So an app that fails to reconnect a few times asks for a different server in the same city, and gets the second London row.

### Everyone joins at nine {#on-the-hour}

Meetings start on the hour. If half of the people join within {{rush_minutes}}, that's {{rush_joins}}.

**The meeting service** keeps nothing of its own that it can't lose, so we run as many copies of it as we need. Each copy holds the open connections of some of the people, and Ben and Maya may be on different ones.

So there's a channel for each meeting, in a fast store that passes messages on, such as Redis. Every copy with someone in the meeting listens to it. That's how "join London 12" reaches everyone, and each copy signs the new passes for its own people.

**The database** is split by the meeting's id. All rows of one meeting stay on one machine, so the conditional write still works. The servers' reports are about a server, not a meeting. So they get a table of their own, split by server.

**The media servers** are started before the hour. Starting one takes minutes, and the rush is predictable. Reports are a second old, so if every request picked the emptiest server, they would all pick the same one. Instead, each takes two servers at random and uses the emptier of the two. The idle ones we keep for big meetings aren't in that draw.

**The list of who joined** is a trap too. The company arrives within {{arrive_s}}. Telling everyone about each arrival means {{join_notices}} by the end. So the service sends the changes once a second, in one message: {{list_notices}}.

{{figure: hour-rush}}

### When the set-up side, a link or a region fails {#setup-fails}

The meeting service can stop, and people who are talking won't notice. Their voices never went through it. But nobody new can join, and no meeting can move.

{{figure: setup-down}}

So we keep that time short. The copies run in several data centres, and an app whose copy dies connects to another one. The database has a standby that confirms every write before we answer, so no placement is lost when it takes over. Until it does, a newcomer sees "Joining", and the app tries again after a random pause.

If London 7 dies in that same minute, its people wait for the database as well. That takes two failures at once.

**The link between London and Sydney** can fail while both servers work. Each city still hears itself, so nobody's app goes silent and nobody complains. So linked servers also send each other tiny packets. When none arrive for {{dead_after}}, both tell the meeting service.

Both heartbeats go on, so the service knows it's the link. It tells the two to connect through a relay of ours in a third city, which passes packets on unopened. Until that works, each city keeps talking, and the screen says that the other can't hear it.

**A whole region** is harder. Each meeting's rows live in one region, the one where it started. Each region's meeting service watches its own media servers. If Sydney 3 dies, Sydney's service notices, and asks London to change the row.

If all of London goes down, its people connect to the next nearest region. A copy of the rows is kept there, a second or so behind, so a meeting that started just then may have to be opened again.

Three regions vote on the switch, so two of them never decide at once. Hundreds of thousands of apps reconnect, so they spread themselves over half a minute rather than a second.

### Updating a media server without a gap {#updates}

A failure costs a few seconds of silence. An update doesn't have to.

First, London 7 gets no new meetings. Many end by themselves within the hour. The rest move, but in a different order from step 10: each app joins the new server before it leaves the old one.

The meeting service changes the row first, so a newcomer already goes to London 9. It has the two servers link up, and then tells each app to move, with a new pass.

{{figure: planned-move}}

While both are linked, people on either one hear everybody. For a moment, Maya's app gets some packets twice. Packets are numbered, so it plays one and drops the other. When the new server's first whole picture arrives, it leaves the old one.

For that moment her app uploads twice, so on a weak link it moves the voice first and the video after.

### Who can join, and who can listen {#privacy}

The meeting service decides who may join. It then signs a pass that names the person, the meeting and the media server, and that runs out after a few minutes. An app that has to connect again gets a new one. With a waiting room, there's no pass until the host lets someone in.

The pass is only checked on the way in. So when a host removes someone, the meeting service tells the media server to cut that person off, and refuses them a new pass.

Usually, each packet is sealed between an app and our media server. People who don't want to trust us either can turn on **end-to-end encryption**. Then only the people in the meeting hold the keys, and the keys change when somebody leaves.

{{figure: sealed-packets}}

This works because our server forwards without opening. It needs only the outside of a packet: whose it is, which size, and how loud. Loudness still tells us who is talking, though not what they say.

It also rules things out. We can't record the meeting, mix it, or connect an ordinary phone, because each of those needs a server that can open the sound.

### Other ways, and what comes next {#other-ways}

**Scalable video coding,** or SVC, replaces the three sizes with one video made of layers. The server drops the upper layers for Ravi. Maya uploads less than three separate videos. But fewer devices can encode it quickly, so three sizes is the safer start.

Mixing still has a place. An ordinary phone can play only one sound, so a server mixes the voices for people who dial in.

Recording would be a silent participant that we run. It joins like anyone else, and saves the streams to files.

For a hundred thousand viewers who only watch, a few seconds of delay is fine. Then the meeting's picture goes out as small files through a CDN, a network of servers that keep copies near viewers.
