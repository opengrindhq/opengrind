## The question {#question}

A chat app shows a dot next to each name. It's green while that person has the app open, and gray when they're away. A change should show within a few seconds, and nobody may look online after they've left. Design the service behind the dot.

{{figure: question}}

Maya and Leo are friends, and Maya's name is in Leo's chat list.

We'll follow Maya's dot on Leo's screen through one day. At 9:00 she opens the app on her phone. At 9:14 her phone dies in a tunnel. In the evening she chats from her laptop and her phone at once.

Here's one problem to keep in mind. Say Leo's screen is told about each change as it happens. At 9:00 it's told that Maya came online, and her dot turns green.

At 9:14 her phone dies without a word, as {{fig:tunnel}} shows. Nothing is sent, so who tells Leo's screen she's gone? Step 2 notices the silence, and step 6 tells Leo.

{{figure: tunnel@dies}}

## What we're building {#scope}

Ask before you design. The answers shape everything after.

| You ask | They say |
|---|---|
| What counts as online? | The app open in front, on any of the person's devices. In the background or closed is away. |
| How fast should a change show? | Within a few seconds of opening or closing the app. |
| And if the phone dies, or loses signal? | It never says goodbye. Turning gray within about half a minute is fine then. But it must turn gray. |
| Who sees a person's dot? | Anyone whose screen shows the name: in a chat list, a chat, or a group's members. |
| How big is the app? | {{daily_users}}, and {{online_peak}} at the busiest time. |

So we're building the dot. It turns green when a person opens the app. It turns gray when they close it, put it in the background, or go silent. Each change reaches every screen showing that name, without the screen asking again.

At the busiest time there are {{online_peak}}, each screen showing about {{names_on_screen}}. It should be light on the servers: a screen that just sits there showing dots should cost nothing.

We're not building "last seen" times or a way to hide your status. Both come back in Go deeper, the extra sections at the end. Typing indicators and an "idle" color are out too.

## Step 1: Show who has the app open {#connection-open}

Leo's chat list shows a green dot next to Maya while she has the app open. Start with the simplest design that does that.

> Think first: What's the simplest way to know Maya has the app open right now?

A chat app already keeps a connection open, so messages arrive at once. That connection is a **WebSocket**: a connection that stays open both ways, so the server can send at any moment. The machines that hold these connections are connection servers, and each one holds many thousands.

So let the connection tell us. Presence means whether each person is online right now, and we keep it in a presence table, a row per person. When Maya's connection opens, her connection server writes "online" in her row. When it closes, the server writes "away".

The background counts as away. So the app sends a goodbye, a short "I'm leaving" message on the connection, when it moves to the background. It sends a hello when it comes back in front. The server writes "away" or "online" for each, as it does when the connection closes or opens.

When Leo opens his chat list, his app reads the status of every name on it, in one request.

```sql
-- Maya opens the app at 9:00
UPDATE presence SET status = 'online', changed = now()
WHERE person = 'maya';

-- Leo opens his chat list
SELECT person, status FROM presence
WHERE person IN ('maya', 'jon', 'ana');
```

{{figure: presence-table}}

{{fig:presence-table}} shows the table and the rows Leo's read returns. For now, Leo sees the dots as they were when he opened the screen. A later step keeps them fresh.

| Option | Verdict |
|---|---|
| Online from log-in to log-out | Breaks: people rarely log out, so Maya would be green for weeks |
| Online if she sent a message lately | Breaks: someone reading without typing looks away |
| Online while her connection is open | Our pick |

The open connection beats the log-in because it ends when the app does. But the dot is only as right as that ending. A goodbye comes when the app closes or leaves the front, and not every phone gets to say one.

## Step 2: Notice a phone that goes silent {#heartbeat}

At 9:14 Maya's phone dies in a tunnel. It sends nothing: no goodbye, and no close.

> Think first: Maya's phone dies without a word. How can the server tell she's gone?

Waiting for the connection to close doesn't work. The server's side of it stays open. The server finds out only when it tries to send and the send fails, which can take many minutes. Meanwhile Maya stays green, as {{fig:half-open}} shows.

{{figure: half-open}}

So the server must notice silence instead. Maya's app sends a tiny "still here" message every {{beat_s}}, a **heartbeat**, and the server answers each one. The presence table keeps when she was last heard, by the database's own clock. One clock decides, so a phone whose clock is wrong can't move her deadline.

Her deadline is {{timeout_beats}}, {{timeout_s}}, after the last heartbeat the server heard. She's online while the deadline is ahead. A goodbye still turns her gray at once.

Why not one interval? In a short drop, a few seconds in a tunnel, a heartbeat can come late or not at all while the app reconnects. With the deadline this far out, one missed or late heartbeat is safe. Losing {{lost_beats_ok}} in a row is touch and go, since the next one lands right on the deadline.

{{figure: beats}}

{{fig:beats}} walks through Maya's morning. At 9:13:30 a heartbeat is lost in a short drop. The next one still arrives well before her deadline, so her dot doesn't blink.

Her last heartbeat is at 9:14:00, so her deadline is 9:14:30. Her phone dies just after, and at 9:14:30 she is gray.

{{figure: tunnel@deadline}}

The worst case is honest. A phone that dies just after a heartbeat stays green for up to {{timeout_s}}, which is what was agreed.

The deadline covers more than a dead phone. If a connection server dies, its people's heartbeats stop getting through. Each of them times out, unless their app gets through to another server in time. And the app sends heartbeats only while it's in front; in the background, it has already said goodbye.

| Option | Verdict |
|---|---|
| Wait for the connection to close | Breaks: a dead phone sends no close, and the server's side can stay open for many minutes |
| The server pings each phone, a tiny message the phone must answer | Works too, with the same goodbye. We'd rather keep one timer, in the app, whose answered beats also tell it the server is alive |
| A heartbeat, with a deadline | Our pick |

In return, every online person sends a heartbeat every {{beat_s}}, and each one is a write to the presence table.

## Step 3: Take a heartbeat from everyone online {#memory-ttl}

That's a lot of writes. At the busiest time there are {{online_peak}}, one heartbeat each every {{beat_s}}: {{beat_writes}}.

> Think first: {{beat_writes}} land on the presence table. Where should they go?

One database writes about {{db_writes}}. {{fig:write-load}} draws the two to scale, and no single database comes near.

{{figure: write-load@gap}}

| Option | Verdict |
|---|---|
| Split the table over {{db_count}} | Works at a cost: every one writes to disk, for a fact that's stale in seconds |
| Send heartbeats less often | Breaks: to fit one database, a phone would beat once every {{db_beat_min}}, and a dead phone would stay green that long |
| Keys in memory that expire by themselves | Our pick |

Presence doesn't need a disk. It's true for a few seconds, and then the next heartbeat says it again. So keep it in memory, the machine's working memory, which is fast but lost on a restart.

A key-value store such as Redis works this way. It keeps each value under a name, its key, and answers in well under a millisecond.

Maya has one key. Each heartbeat writes it again with a **time-to-live** of {{timeout_s}}. If no heartbeat comes in that time, the store deletes the key by itself, by its own clock.

Online means the key exists, and a goodbye deletes it at once.

{{figure: ttl-key}}

In {{fig:ttl-key}}, each heartbeat winds Maya's key back up. After her last one, at 9:14:00, nothing winds it, and the key is gone at 9:14:30. Step 2's deadline is now the key's time-to-live.

One machine can't take all of this, so the keys are split over several store nodes. A node is one machine of the store, holding a share of the keys. Maya's person id, the number that names her account, picks her node. So all of her writes go to one place.

The nodes also answer the reads when screens open. Each open reads the {{names_on_screen}} on screen, one read per name, which at the busiest time comes to {{screen_reads}}.

One node takes about {{store_node_ops}}, so {{store_nodes}} carry the heartbeats and the reads together.

{{figure: write-load@nodes}}

Memory has its usual price. A node that restarts loses its keys, and its people show as away until their next heartbeat, up to {{beat_s}}. Presence is short-lived, so that's fine: the next round of heartbeats fills the node again.

Something is still open. Leo's screen shows the dots from when he opened it.

## Step 4: Change a friend's dot without asking again {#push}

Leo has his chat list open. Maya goes away, and his screen should show it within a few seconds.

> Think first: Maya goes away. How does Leo's screen find out within seconds, without asking again and again?

The obvious answer is to ask again. If every screen asked about its names every {{poll_s}}, that would be {{poll_reads}}. Nearly every answer would be "no change".

How many changes really happen? People open the app about {{opens_per_day}}, and the busiest hour runs at {{peak_factor}} the day's average. Each open is two changes, green and then gray. That's {{change_rate}} at the busiest time.

{{figure: asks-and-changes@asks}}

So turn it around. Leo's app already holds its connection, and the server can send on it at any time. That's **server push**: the server sends each change as it happens, and the screen never asks.

When Leo's app shows a screen, it tells its connection server the names on it. It still reads their statuses once, so the {{screen_reads}} stay. After that, it waits.

{{figure: on-screen}}

Now the servers must learn when Maya changes. The connection server that carries her heartbeat or goodbye learns it from the store's answer. A heartbeat that makes a new key means Maya just came online. A goodbye that deletes her key means she left, and a heartbeat that finds her key already there changes nothing.

That server sends the change to every connection server. Each one passes it to its apps that show Maya, as {{fig:one-change}} shows. Step 5 makes this cheaper.

{{figure: one-change@everyone}}

How many screens get it? The {{online_peak}} each show {{names_on_screen}}. Spread over the names of {{daily_users}}, each name is on about {{watchers}} at once.

So the pushes come to {{push_msgs}}, one per change per screen showing it. Asking again would cost {{poll_ratio}}.

{{figure: asks-and-changes@pushes}}

| Option | Verdict |
|---|---|
| Ask again every few seconds | Works at a cost: {{poll_reads}}, nearly all answering "no change" |
| Watch every contact, not just the names on screen | Works at a cost: most contacts aren't on screen, and a group of thousands means thousands of names |
| Push changes for the names on screen | Our pick |

When Leo's own connection drops and comes back, he may have missed some changes. So his app reads the names on its screen again.

For now, a key that simply expires sends nothing. That's the problem from the start, and step 6 comes back to it.

What this costs is the spreading. Every connection server gets every change, though few of them have a screen showing that name.

## Step 5: Send each change only where it's watched {#pub-sub}

How much spreading? One connection server holds about {{conns_per_server}}, so the busiest time needs {{conn_servers}}. Sending every change to all of them makes {{broadcast_msgs}}.

> Think first: Each change goes to every connection server, though only a few show that name. How can it go only to those?

Look at one server. It reads every change, all {{change_rate}}. Its share of the pushes is only about {{per_server_pushes}}, so it throws away nearly everything it reads.

Better to send each change only to the servers that need it. That's **publish-subscribe**, pub/sub for short. Each person has a channel, a named address for their changes. To publish is to send a message to a channel, and to subscribe is to ask for every message sent to it.

A connection server subscribes to Maya's channel when the first app on it shows Maya. It leaves when the last one stops. A change published to Maya's channel goes only to the servers that subscribed.

{{figure: one-change@channel}}

Where does the channel live? We put it on the same store node as Maya's key. (In a Redis cluster, a plain publish goes to every node, so pinning a channel to one node needs its sharded pub/sub.)

So one script on that node writes her key and publishes the change. A script is a short program the store runs as one step, with no other command in between. Changes no longer travel from one connection server to another.

{{fig:scroll}} shows what scrolling does. Ana comes onto Leo's screen and Jon leaves.

Leo's connection server joins Ana's channel, unless another app on it already shows Ana. It leaves Jon's channel if Leo was the last to show him. And Leo's app reads Ana once.

{{figure: scroll}}

| Option | Verdict |
|---|---|
| Keep sending every change to every server | Works at a cost: each server reads {{change_rate}} and drops nearly all of them |
| Look up which servers show Maya, then send to them | Works at a cost: that lookup is what a channel keeps, so building our own buys nothing |
| A channel per person | Our pick |

Channels bring churn, subscriptions coming and going all the time as people scroll. Each screen that opens joins a channel per name and leaves it later, up to {{join_ops}}. Add those to the heartbeats and reads, and the store needs {{all_nodes}}, not {{store_nodes}}.

A pub/sub message is also sent once and never stored. A connection server whose link to a node drops has missed whatever came meanwhile. So it subscribes again, and has its apps read those names again.

Now back to the problem from the start. A heartbeat that simply stops still publishes nothing.

## Step 6: Tell watchers when a heartbeat stops {#silent-leave}

Back to 9:14. Maya's phone dies, and at 9:14:30 her key expires, quietly. Nobody said goodbye, so nobody publishes. Leo's dot, turned green by a push, stays green.

> Think first: Maya's key expires with nobody watching. Who tells Leo's screen?

The expiry has to become a message. Some stores, Redis among them, announce a key's expiry when its time-to-live runs out. But such a notice can come late. It also goes only to programs connected at that moment, so one sent while none is listening is lost, and Maya stays green.

So we keep the deadlines ourselves, in order, in place of step 3's keys. Each store node keeps a **sorted set**: a set kept in order by a number on each member. Here the member is a person, and the number is their deadline. The soonest deadline is always at the front.

A heartbeat moves Maya's deadline to {{timeout_s}} from now, by the node's clock. Every second, a small worker calls a script on each node. The script takes out every deadline that has passed and publishes "away" for each, in the same step. That's the sweep.

Each run takes a capped batch, and the worker repeats until none are due. A standby worker takes over if it dies.

{{figure: sweep}}

In {{fig:sweep}}, Maya's last heartbeat at 9:14:00 set her deadline to 9:14:30. The sweep at 9:14:30 takes her out and publishes "away" to her channel. Leo's dot turns gray.

The set now does the time-to-live's job, so we drop step 3's keys. Maya is online while she has a deadline in the set. A heartbeat that finds no deadline for her means she just came online, so it publishes "online".

Say a late heartbeat comes at 9:14:32, after the sweep. It finds no deadline, so it publishes "online" again. Maya blinks gray for two seconds. The design errs toward a short gray, never a stuck green.

{{figure: tunnel@told}}

{{fig:tunnel}} now ends the way the problem from the start asked.

| Option | Verdict |
|---|---|
| The store's own expiry notices | Works at a cost: they can come late, and one sent while no listener is connected is lost, leaving Maya green |
| Leo's app grays any dot nobody has refreshed | Works at a cost: every heartbeat must then reach every watcher, {{beat_pushes}} against {{push_msgs}} |
| Deadlines in order, swept every second | Our pick |

The sweep has a price: it runs every second on each node. And when a phone dies, Maya stays green for up to {{timeout_s}}, plus a second at most.

There's a sharper cost too. A node that restarts loses its deadlines and its channels. Anyone who left in the gap is never swept, and stays green on every screen.

So a connection server that sees its link to a node drop subscribes again. It waits {{beat_s}}, so heartbeats refill the node. Then it has its apps read those names again.

## Step 7: Keep a person online while any device is {#devices}

The sweep handles a silent phone. Now give Maya a second device. In the evening she chats on her laptop and her phone at once, then closes the laptop.

> Think first: Maya closes her laptop but keeps chatting on her phone. What should Leo see, and what decides it?

Leo should still see green. With one deadline per person, he doesn't.

The laptop's goodbye takes out Maya's deadline and publishes "away". Her phone's next heartbeat finds no deadline, and publishes "online" again. So Leo sees a wrong gray blink, up to {{beat_s}} long, while Maya types.

The fix is one deadline per device. Three things change in the store, as {{fig:two-devices}} shows.

1. The sorted set's members become a person and a device, such as Maya's phone.
2. Each person gets a small set of their devices online.
3. Maya is online while that set isn't empty.

{{figure: two-devices}}

A hello, a goodbye and the sweep now each run as one script. A goodbye removes the device, then looks at what's left, and publishes "away" only if that was Maya's last device. The sweep does the same for each device whose deadline passed. A hello publishes "online" only if it's her first, and a heartbeat from a device with no deadline counts as a hello.

```text
goodbye(maya, laptop):
  remove the laptop from the deadlines and from maya's devices
  if maya's devices is now empty:
    publish "away" to maya's channel
```

{{figure: last-device}}

{{fig:last-device}} runs it twice. The laptop's goodbye leaves the phone, so nothing is published. The phone's goodbye, later, leaves nothing, so "away" goes out.

Why one script? Say the check and the removal were separate steps.

Maya's laptop and phone say goodbye at the same moment, on two connection servers. Each reads her devices and sees two. Each removes its own and decides one is left.

Neither publishes, and Maya stays green, as {{fig:both-leave}} shows. That's a race: two things run at once, and the result depends on their timing.

{{figure: both-leave}}

The script is an **atomic operation**: it runs whole, and no other command runs between its parts. Devices are split by person id, like everything else, so all of Maya's are on one node. One script there can see them all.

| Option | Verdict |
|---|---|
| Count her devices in the connection server, then write | Breaks: two devices leaving at once each see one left, and neither publishes |
| One script that checks and changes in one step | Our pick |

The price is small: a set of devices per person, and a script for every change. One race is left, and it isn't inside the store. It's between Leo's read and a push about Maya.

## Step 8: Keep an old answer from undoing a push {#versions}

At 9:30 in the evening, Leo opens his chat list. His app reads Maya, "online", and then subscribes.

Maya closes the app in between. Her "away" goes out before Leo's subscription is in place, so it never reaches him. Leo's dot stays green.

> Think first: Leo reads Maya's status and subscribes, and Maya leaves in between. How do we keep Leo's dot right?

Swap the order: subscribe, wait for the node to confirm, then read. Now no change can slip between them.

But another race appears, as {{fig:crossing}} shows. The "away" push lands first. The answer to Leo's read travels separately, and arrives a moment later. It's older, but it's last, so it turns Maya green again.

{{figure: crossing@late-answer}}

So every status carries a **version number**, which says which of two answers is newer. Ours is a time: the store node's clock, in milliseconds, when its script changed Maya's status or read it. The read says "online, read at 21:30:00.350". The push says "away, changed at 21:30:00.480".

Leo's app keeps whichever it has seen with the highest version. The read is older, so Maya stays gray.

{{figure: crossing@with-times}}

Why the node's clock? All of Maya's changes and reads run on her one node, so one clock orders them all. A machine's clock can still step backwards, so a script never stamps lower than the node's last stamp. That last stamp is the only extra thing stored.

A read and a change can land in the same millisecond. If the read ran first, it's stale and the push is right. If it ran after, both say the same. So on a tie, the app keeps the push.

| Option | Verdict |
|---|---|
| Read first, then subscribe | Breaks: a change in between is missed until Leo opens the screen again |
| Subscribe first, and show whatever arrives last | Breaks: the read's older answer can land after the push and undo it |
| Subscribe first, and keep the newest version | Our pick |

Versions are cheap: a few bytes on every answer and every push. But they now trust each node's clock. A node that fails over, handing its work to a copy when it dies, must not hand Maya to a clock that runs behind. Go deeper covers that.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Maya opening the app on her phone at 9:00.

{{figure: flow-online}}

1. Maya's phone opens a connection to a connection server, and sends its first heartbeat.
2. The server sends it to Maya's store node, picked by her person id.
3. A script sets the phone's deadline {{timeout_s}} ahead, by the node's clock. Maya had no device online, so it publishes "online", stamped with the node's time.
4. Her node sends it to each connection server subscribed to Maya's channel, Leo's among them.
5. Leo's server pushes it to his app. It's newer than what the app holds, so Maya's dot turns green.
6. Every {{beat_s}}, the phone's heartbeat moves its deadline on. Nothing is published.

The second is Maya closing her laptop, then her phone, in the evening.

{{figure: flow-close}}

1. Maya closes her laptop, and it says goodbye to its connection server.
2. The script on her node removes it, finds the phone still there, and publishes nothing.
3. Later she closes the app on her phone, and it says goodbye too.
4. It was Maya's last device, so the script publishes "away", stamped with the node's time.
5. Her node sends it to the servers subscribed to her channel.
6. Leo's server pushes it to his app, and within a second her dot is gray.

Here's what each part keeps. Nothing about presence is on disk.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: noticing silence, the heartbeat load, and getting each change to the right screens. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what counts as online, how fast, a dead phone, the size |
| 7 | Steps 1 and 2: the open connection, then heartbeats with a deadline |
| 8 | Step 3: the heartbeat load, and keys in memory that expire |
| 15 | Steps 4 to 6: push, a channel per person, and the sweep |
| 10 | Steps 7 and 8: several devices, and a read that races a push |

Don't open with arithmetic. Give the size from the scope, then do each sum when it decides something. Here, that's the heartbeats against one database, asking against pushing, and one server's share of the changes.

Expect a push on one of these. Each is answered under Go deeper.

- Must every heartbeat reach the store?
- A store node fails. What do people see?
- A connection server dies. What happens to its people, and then?
- Switching apps for a moment makes a dot blink. Do you care?
- What about a group of thousands, or a famous name on a million screens?
- How would you add "last seen", and a way to hide your status?
- What about friends in another region?

What each level should show:

{{levels}}

## Recap {#recap}

We followed Maya's dot through one day, and let each moment break the design so far.

1. The open connection showed who was there, with a goodbye on close or in the background.
2. A phone that died in silence: a heartbeat, and a deadline that allows a late or lost beat.
3. Heartbeats from everyone: keys in memory that expire by themselves.
4. Screens that went stale: push each change, for the names on screen.
5. Every change on every server: a channel per person, on that person's node.
6. A key that expired in silence: deadlines in order, swept every second.
7. A second device: a deadline per device, and one script for the last one out.
8. A read that crossed a push: subscribe first, and keep the newest version.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Heartbeats that stay on the connection server {#quiet-heartbeats}

Most heartbeats change nothing. They only move a deadline on. So why send each one to the store?

The connection server can keep its own connections' deadlines, and sweep them itself. It tells the store only about changes: a hello, a goodbye, or a device that went silent. Store writes then fall from {{beat_writes}} to about the change rate, {{change_rate}}.

The catch: if the connection server dies, its people are never swept, because the store never had their deadlines. So the server holds a lease, a deadline of its own on the store, and renews it every few seconds. The store knows which people each server holds. If a lease runs out, the store takes out all of that server's people at once, and publishes "away" for each.

{{figure: server-lease}}

A restart needs care too. Heartbeats no longer reach the store, so nothing refills a restarted node. Each connection server re-sends its lease and its devices when it reconnects.

It pays off when heartbeats are most of the store's load, as here. In exchange, the store keeps a second kind of deadline, and who each server holds.

### A store node fails {#node-fails}

A node can have a replica: a copy that follows it, and takes over if it fails. The copy is made asynchronously, so the node answers first and copies after. A failover loses whatever the copy hadn't yet got, as {{fig:failover}} shows.

Here that costs little. A lost heartbeat changes nothing, since the copy still holds the earlier deadline. A lost hello leaves that device gray until its next heartbeat, which counts as a hello.

A lost goodbye leaves the old deadline in place, so the sweep takes that person out within {{timeout_s}}. Connection servers treat a failover like the restart in step 6: they subscribe again, wait, and read again.

{{figure: failover}}

Versions come from the node's clock, so the copy's clock must not run behind the old node's, or its new answers would lose to old ones in Leo's app. Clocks kept within a few milliseconds of each other, and a failover that takes seconds, keep that safe.

### A connection server dies {#server-dies}

All {{conns_per_server}} on it drop at once. The server answered each heartbeat, so each app notices when its answers stop.

Each app then reconnects to another server, after a random wait of up to a few seconds. Without it, every app would say hello and read its screen in the same second.

Once back, an app's heartbeats move its deadline on again. So only the people not back by their deadline turn gray, and they turn green again when they return.

### A dot that blinks {#blinking}

Leo switches to his camera for a moment, then back. His app says goodbye, then hello. Everyone watching sees him turn gray, then green.

The fix is to hold an "away" for a few seconds before publishing it. The goodbye's script sets a short deadline instead of removing the device, and the sweep does the rest. If a hello comes in time, nothing is published.

The cost is speed. A real "away" shows a few seconds later, still within what was agreed.

### A group of thousands {#big-groups}

A group's member list can hold thousands of names. Watching every member would mean thousands of channels for one screen. So, as in step 4, a screen watches only the names it shows, about {{names_on_screen}} at a time.

A header such as "120 online" needs a count, not every dot. The members live on many nodes, so no one node can count them. Keep one count per group, worked out at most every half minute and shared by all its viewers. A header a little behind is fine.

A famous name on a million screens is a different shape. Nearly every connection server subscribes to that channel, so each change goes to all of them, as in step 4. That's fine: it happens only when that one person opens or closes the app, about {{opens_per_day}}. The reads of that name come only as screens open, far under what one node takes.

### Last seen and invisible {#last-seen}

"Last seen at 21:42" needs the time of each change to away, kept after the deadline is gone.

A store script can't write to a database. So the script that publishes "away" also appends the person and the time to a list on the node, and a worker writes the list to a database in batches. That's one lasting write per change, not per heartbeat. For a device the sweep took out, the time is its deadline less {{timeout_s}}, when it was last heard.

Hiding your status works at the channel. A hidden person still sends heartbeats, so their own devices work. Hiding publishes one last "away", and after that their channel publishes nothing and reads of them answer "away".

Who may see a status is checked when a connection server subscribes and reads, not on every push. So a block removes that viewer's watch at once, and the viewer's screen shows the person as away.

### Friends in another region {#regions}

With users in several regions, each region runs its own connection servers and store. Maya's presence lives in her home region.

Leo, in another region, still subscribes through his own connection server. His region subscribes to Maya's channel in her home region only while someone there watches her, and passes her changes on to its own servers. Crossing regions adds a fraction of a second, well within a few seconds.
