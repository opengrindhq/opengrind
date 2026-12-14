## The question {#question}

Build a feature that shows which friends are nearby right now, and sends a notice when one comes within a set distance. Phones send their places all the time, and people see only friends who chose to share. Design how the places come in, how nearby friends are found, how privacy holds on every answer, and how a phone that goes offline stops showing.

{{figure: question}}

Here's one problem to keep in mind: Omar is watching his friend Nadia on his screen when her battery dies in the metro. No message will ever come from her phone again. How does she leave his screen? Steps 3 and 8 answer it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many people use it at once? How often does a phone send its place? | About {{active_users}} have the feature on at the evening peak, the busiest time of day. A phone sends its place every {{update_interval_s}}, open or in the background. |
| How many friends does one person see? | Out of hundreds of friends, about {{friends_sharing}} share with you, and about {{friends_visible}} of those are online at a time. Nobody has more than {{max_friends}} sharing. |
| What does nearby mean, and what does a friend see? | Inside a distance the viewer sets, {{radius_m}} by default. A friend sees a rounded distance, never coordinates. |
| Are there alerts? | One notice when a friend comes inside the distance, even with the app closed. No repeats while they hover at the edge. |
| How is privacy decided? | Sharing is opt-in, friend by friend. Turning it off must stop delivery within seconds, and every answer is checked, not only the first. |
| What if a phone goes offline? | It leaves friends' screens within a couple of minutes, even if it never said goodbye. |
| How fresh must a friend's place be? | Within about thirty seconds of the truth. |

So we're building two things. A live list of the friends inside the viewer's distance, each with a rounded distance. And one notice when a friend arrives, with the app open or closed.

We'll follow two people. Omar is the viewer. Nadia is his friend, and she shares her place with him. We follow one of her places from her phone to his screen, and then watch what goes wrong on the way.

We're not building a search for strangers nearby, history or trails, maps or routes, or exact positions for friends. Several regions come back under Go deeper.

## Step 1: Show nearby friends when the app opens {#read-on-open}

Omar opens the app at 18:30 on a Friday. He should see which friends who share with him are inside his distance, and how far away each one is. Start with the simplest design that does that.

> Think first: What's the simplest way to show Omar which of his friends are nearby when he opens the app?

Each phone sends its place to a location service: a server that takes places in and answers questions about them. It saves each place in a location store, one row per user. A row holds the last place, and when it came.

The store is a **key-value store**: a store that finds one value by its key, here the user id. Nobody searches it by place. We only ever ask for a row by whose it is.

We already have a friend service. It keeps who shares with whom, friend by friend. It also keeps each user's distance, which is {{radius_m}} unless they change it. {{fig:place-row}} shows a row of each.

{{figure: place-row}}

When Omar opens the app, it goes like this, as {{fig:open-read}} shows.

{{figure: open-read}}

1. Omar's phone asks the location service for his nearby friends.
2. The location service asks the friend service who shares with Omar, and his distance. That's about {{friends_sharing}}.
3. It asks the store for their rows and Omar's own in one batch, a single request for many rows. Only friends who are online have a row, about {{friends_visible}}.
4. It works out each friend's distance from Omar, and keeps those inside his.
5. It sends back their names, each with a rounded distance.

Here is the phone's request, and the reply it gets.

```text
GET /v1/nearby
200 [{"friend": "Nadia", "about": "1.2 km"}, {"friend": "Leo", "about": "400 m"}]
```

Coordinates never leave the server. Nadia's phone sends hers in, and Omar only ever gets "about 1.2 km". That's why the server, not Omar's phone, works out the distance.

You might reach for a map grid: put every user in a square of the map, and search the squares around Omar. That finds everyone near him, including strangers, then throws away all but his friends. Omar may only see friends who share with him, and their rows are one batch read. So we start from the friend list, not from the map.

Privacy is simple here. Omar reads only the friends who share with him at that moment.

The cost is one batch of about {{friends_sharing}} rows per open, which is cheap. But every phone also writes its place every {{update_interval_s}}. Can one store take that?

## Step 2: Save every phone's place as it arrives {#many-writes}

Count the store's work. Every phone writes its row every {{update_interval_s}}, and every open reads a batch of rows. Each write or row read is one operation, and together that's {{store_ops}}. A node, one machine of the store, takes about {{store_ops_cap}}.

> Think first: The store gets {{store_ops}}, and one node takes about {{store_ops_cap}}. What now?

{{fig:store-load}} draws the two to scale.

{{figure: store-load}}

Memory isn't the problem. A row is about {{entry_bytes}}, so every place together is {{store_bytes}}, which fits one machine. The operations are the problem.

| Option | Verdict |
|---|---|
| One bigger database | Breaks: one node takes about {{store_ops_cap}}, and we need several times that |
| A cache in front of the store | Breaks: a cache, a fast copy kept for reading, only spares reads, and most of the load is writes |
| Keep rows in memory, split by user id | Our pick |

So keep the rows in memory, in a key-value store such as Redis, and split them over several nodes by user id. Each node's slice of the rows is a **shard**. A hash of the user id, a number worked out from it, picks the shard. So anyone can find Nadia's row from her id alone.

A write overwrites one row, and nothing waits on it. Omar's batch read goes to every shard holding one of his friends, all at once.

We run {{store_nodes}}. Each runs at half its rate, which leaves room for a burst, and one is spare.

Each node also has a replica, a copy on another machine, kept up to date without waiting. If a node dies, its replica takes over, but it may lack the last writes. That's at most one place per phone, and the next update replaces it within {{update_interval_s}}.

Now a different problem shows up. Nadia's battery dies, and her last row stays in the store for ever.

## Step 3: Forget a phone that went quiet {#gone-quiet}

Nadia's battery dies in the metro just before 18:52. At 20:00, Omar opens the app. He sees her by the station, an hour late and wrong.

> Think first: Nadia's phone dies and sends nothing more. How does her row leave the store?

Waiting for the app to say goodbye won't work. A dead battery or a crash says nothing.

| Option | Verdict |
|---|---|
| Remove the row when the app says goodbye | Breaks: a dead battery says nothing |
| A job that sweeps every row for old times | Works at a cost: it reads every row over and over, nearly all just renewed |
| Skip rows older than a lifetime when reading | Works at a cost: Omar never sees her, but we'd keep everyone's last place for ever |
| A lifetime on each row, renewed by every update | Our pick |

So save each row with a lifetime. After it, the store deletes the row by itself. A lifetime like this is a **TTL**, a time to live. Every update writes the row again, which starts its lifetime over.

The store's own clock decides when a lifetime is up. No server's clock is compared with another's. A phone that stands still still sends its place, so its row stays.

Call the {{update_interval_s}} between two updates a gap. The lifetime is {{ttl_s}}, or {{ttl_misses}}. So one lost update never removes a phone. With two lost in a row, the third arrives just as the row expires.

{{figure: quiet-phone@gone-quiet}}

Here's Nadia, in {{fig:quiet-phone}}. Her updates come at 18:50:00, 18:50:30 and 18:51:30. The one at 18:51:00 is lost in the metro, and that's fine. Then her battery dies.

The store removes her row at 18:53:00, one lifetime after 18:51:30. At 20:00, Omar's read finds no row, so she isn't shown.

The cost: a phone in a long tunnel vanishes for a while, then comes back at its next update. A longer lifetime would show stale places for longer. So the lifetime is a trade.

The list is still fixed at the moment Omar opened it, though. Nadia keeps walking.

## Step 4: Keep the list moving while it's open {#moving-list}

Nadia walks toward Omar. His screen should follow her within about thirty seconds, not show where she was when he opened the app.

> Think first: Nadia keeps walking after Omar opens the app. How does his screen keep up?

The phone could ask again every {{update_interval_s}}. But a place can sit in the store for a gap before Omar asks, then on his screen for another gap. So it can be a whole minute old, as {{fig:poll-or-push}} shows.

{{figure: poll-or-push}}

Asking also costs: {{poll_reads}} from the store if every screen were open, or {{poll_nodes}} at half load. Few screens are open at once, so freshness is the stronger reason. Step 5 will need every place pushed anyway. So push, don't ask: send each of Nadia's places to whoever is looking at her, as it arrives.

> Know first: a WebSocket is a connection that a phone opens once and keeps open. Either side can send on it at any time, so a server can push to the phone without being asked.

Omar's phone holds a WebSocket to a socket server: a server that keeps open connections to phones. A load balancer, the front door that spreads connections over servers, picks that server by Omar's user id. So everything about Omar lives on one server.

Places reach the socket servers through a message bus, a set of servers that pass messages from senders to listeners. It has a channel per user: a named stream carrying that user's places.

1. When Omar opens the app, his socket server reads his friends' rows, as in step 1.
2. It subscribes to each of those friends' channels on the bus, and to Omar's own.
3. Phones still send places to the location service. It writes the row, then publishes the place once, on its sender's channel.
4. The bus hands the place to every socket server subscribed to that channel.
5. Omar's socket server keeps his last place and his friends'. It works out each distance, and sends a rounded one when it changes. When a friend moves outside the distance, it tells the phone to drop them.

This is **pub/sub**, publish and subscribe. A sender publishes to a channel without knowing who listens, and the bus hands each message to every subscriber. {{fig:update-path}} follows one of Nadia's places.

Our bus keeps messages in memory only. It passes each one on and keeps nothing, unlike a log on disk.

{{figure: update-path}}

The socket servers now answer opens, so the location service only takes places. It could send each place straight to the friends' socket servers, since a user id finds a server. But then it would need each sender's friend list on every update, fresh through every change of sharing. The bus keeps that list for us, as the subscriptions of whoever is looking.

Why Omar's own channel? His socket server needs his place too, to work out how far each friend is.

In return, a friend's place on screen is at most one gap old, as asked. The bus and the socket servers hold every subscription in memory, and lose them if they restart. Go deeper comes back to that.

Then Omar puts his phone in his pocket. His connection closes, and so does his session: what his socket server keeps for him, his place, his friends' and his subscriptions. But he still wants to hear when Nadia comes near.

## Step 5: Tell Omar when a friend arrives {#arrival}

Omar's phone is in his pocket, with no open connection. Nadia walks inside his distance. He should get a notice.

> Think first: Omar's app is closed. Who notices that Nadia has come inside his distance, and how does he hear?

His phone can't work it out, since it never gets Nadia's coordinates. So a server must notice, and only the socket server has both places. A phone in the background still sends its place every {{update_interval_s}}. So we keep Omar's session alive without a connection.

Who starts it, with nothing connected? Omar's own updates do. The location service now also hands each update to its sender's own socket server, found by user id just as the load balancer finds it.

If that server has no session for Omar, it starts one. It asks who shares with him and his distance, reads their rows, and subscribes to their channels. His own places now come straight from the location service, so it drops his own channel. The session ends a lifetime after Omar's own updates stop.

When Omar's own place arrives, the session just keeps it. Each friend's distance is worked out again at that friend's next update, within a gap. Checking every friend on Omar's update too would double the work.

For each friend, the session remembers whether they were last inside or outside. The first reading only sets it, silently. A change from outside to inside sends an alert.

{{figure: alert-path}}

If Omar has a connection open, the alert goes down it. If not, it goes to a push service, which hands it to the phone maker's notice service. That's a **push notification**: a notice the phone shows even when the app is closed.

One server owns Omar's view of each friend. So no two servers can race to alert him twice.

How late can an alert be? Both places can be up to a gap old. A car covers {{drive_move_m}} in that time, and twice that if both people drive. {{fig:late-alert}} puts that beside Omar's {{radius_m}}.

So an alert can come late, by what both travel in a gap. A reading is also only good to tens of metres, so now and then an alert is early or wrong. Step 6 shows what that error does at the edge.

{{figure: late-alert}}

Alerts are rare: about {{alerts_qps}} in all, a small load.

Alerts work. But then Nadia hovers at the edge of the distance, and each step in and out is a change.

## Step 6: Alert once at the edge {#edge}

On Saturday, Nadia walks over from across town and waits near the market, about {{radius_m}} from Omar. She starts outside his distance. Then her readings go in, out, in, out.

> Think first: Nadia hovers right at Omar's distance. How do we send one notice, not a stream?

{{figure: edge-readings@readings}}

Here are her seven readings, {{update_interval_s}} apart: 1,700, 1,590, 1,550, 1,620, 1,580, 1,640 and 1,570 metres. She's barely moving. A phone's place is only good to tens of metres, so the readings jump around her real spot.

Alert on every reading inside {{radius_m}}, and Omar gets four alerts. Alert on each change from outside to inside, as in step 5, and he still gets three.

{{figure: edge-readings@each-change}}

The fix is two lines, not one. Nadia counts as inside below Omar's distance. But she counts as outside again only beyond {{rearm_m}}: his distance plus a margin of {{margin_m}}. Between the two lines, she keeps the state she had.

Two lines like this are **hysteresis**: the state depends on where you came from, not only on where you are. Each viewer sets their own distance, so the outer line is always that distance plus the margin.

{{figure: edge-readings@two-lines}}

Now Nadia comes inside at 1,590, and Omar gets one alert. She never goes past {{rearm_m}} after that, so there's no second one.

The list follows the same state. Omar's screen shows Nadia while she counts as inside. When she flips to outside, the server tells his phone to remove her.

A session's first reading has no state to keep. So it counts as inside anywhere below the outer line. A session that starts while she hovers then stays quiet, instead of alerting again.

Waiting a few minutes between alerts wouldn't do it. The repeats would still come every few minutes while she hovers.

The margin must be bigger than a reading's error, or the repeats come back. Too wide, and it misses a real second visit: Nadia must go beyond {{rearm_m}} before another one alerts.

Now every phone with the feature on has a session, open or not, and hears its friends. How much work is that?

## Step 7: Carry each place to every friend listening {#every-friend}

Updates come at {{update_qps}}: {{active_users}}, each sending a place every {{update_interval_s}}. That looks like the number to size by. It isn't.

> Think first: Updates come at {{update_qps}}. What does each one cause, and which number should we size by?

Each update goes to about {{friends_visible}}, one delivery per friend listening. So the bus hands out {{deliveries}}. One message copied out to many receivers is a **fan-out**. The deliveries are the load, not the updates or the phones.

{{figure: reach-load}}

What about a channel per map square, so you hear everyone in the squares around you? That's how you'd find strangers nearby. In a dense city, the squares around Nadia hold thousands of people, and only a few dozen are her friends. Each update would reach {{cell_over_friends}} as many people, nearly all strangers who are then dropped.

{{figure: city-squares}}

So keep a channel per user. Spread the channels over bus nodes by a hash of the sender's user id, so each node carries many senders and none dominates. One bus node hands out about {{bus_msgs_cap}}. At half load with a spare, the deliveries need {{bus_nodes}}.

The socket servers need the same care. One holds about {{ws_conn_cap}} open, so by phones held, {{ws_by_conn}} would do.

But each delivery is a distance check, and each phone's own update lands on its server too. One server checks about {{ws_msgs_cap}}, so at half load the two together need {{ws_by_msgs}}. We run {{ws_servers}}, with a spare.

{{figure: fleet}}

Most deliveries end at that check. Only friends inside the distance reach a phone, and only when the rounded distance changes.

What we give up: a lost message isn't stored or resent. If the bus drops one of Nadia's places, her next one replaces it a gap later.

Step 3 left a hole, though. The store drops Nadia's row when she goes quiet. But Omar is watching her, and nobody tells his socket server.

## Step 8: Remove a friend who goes quiet on screen {#watching-vanish}

Omar is watching Nadia when her battery dies. The store drops her row after {{ttl_s}}, but that tells nobody. And no message from her will ever come.

> Think first: The store drops Nadia's row, but Omar is watching her. How does his screen find out?

Her steady updates already say she's alive. Messages sent at a steady pace, so that silence means something is wrong, are a **heartbeat**.

So Omar's socket server notes, for each friend, when it last heard from them, by its own clock. Every {{sweep_s}} it makes a pass, one sweep over those times. The pass removes any friend silent for a lifetime, {{ttl_s}}, and tells Omar's phone to drop them.

{{figure: last-heard}}

In {{fig:last-heard}}, the server last heard from Nadia at 18:51:30, by its own clock. Its pass at 18:53:03 finds her silent for more than a lifetime, and removes her. She leaves Omar's screen a few seconds after her row left the store, never more than a pass later.

{{figure: quiet-phone@watching-vanish}}

Why its own clock? Nadia's phone clock may be wrong, and a dead phone sends no time at all. The server compares only times it wrote itself.

A session that just started hasn't heard from anyone yet. So when it reads the rows, the store also returns each row's time left, and each friend's timer starts from that. A friend whose phone died just before Omar looked still leaves on time.

Some stores can announce each row they remove. Where one does, the notice is best effort: sent once, and simply lost if something fails. The server's own timer can't be lost.

All it costs is one time kept per friend, and a pass every {{sweep_s}}.

Privacy is next. Omar's socket server checked who shares with him once, when his session started. Nadia can change her mind while he watches.

## Step 9: Stop sharing the moment someone says so {#revoke-in-flight}

At 19:02 Nadia stops sharing with Omar. Taking back a share like this is a revoke. An update she sent a moment before is still on the bus, and his socket server still has her channel.

> Think first: Nadia stops sharing with Omar while one of her updates is on its way. Where must the check happen so he never sees it?

| Option | Verdict |
|---|---|
| Check when the update is published | Breaks: one publish serves all her friends, so it can't check one of them, and the update already on the bus goes through |
| Check once, when Omar's session starts | Breaks: that's what we have, and a revoke changes nothing until his next session |
| Check every delivery against a set kept on the socket server | Our pick |

So check every delivery. Omar's socket server holds, for him, the set of friends who let him see them. Every delivery is checked against that set, right before anything is sent.

When Nadia revokes, the friend service saves it. Then it sends a change message, a short note that Nadia no longer shares with Omar, to his socket server, found by his user id. The server takes Nadia out of his set, and drops any of her updates still arriving. Then it unsubscribes from her channel, and tells Omar's phone to remove her.

{{figure: revoke}}

Here's the race, in {{fig:revoke}}. Nadia's update leaves her phone at 19:02:09, and she revokes at 19:02:10. The change reaches Omar's socket server at 19:02:10.2. Her update, slowed on the bus, reaches it at 19:02:10.4.

Nadia is no longer in the set, so her update is dropped. Had it come first, it would have been shown. So a place can land up to one change message's trip after a revoke, well within seconds.

A new share travels the same way. The server adds the friend to the set, then subscribes.

We pay with a set per viewer in the socket servers' memory, and {{change_events}}, tiny beside the deliveries.

But the change message is sent once. If the network drops it, the set never changes.

## Step 10: Never lose a sharing change {#lost-change}

The friend service sends the change about Nadia once. The network drops it. Her updates keep reaching Omar for the rest of his evening.

> Think first: The change message about Nadia is lost. How do we make sure Omar's socket server still hears it?

Sending it twice doesn't help, since both copies can be lost. Rebuilding every viewer's set every few seconds would catch it. But that's millions of calls a second to the friend service, to catch a rare loss.

A revoke is a write that must not be lost, so it can't ride a message sent only once. Instead:

1. The friend service saves the revoke and an outbox row in one transaction. The outbox is a table of changes still to send, and the transaction saves both, or neither.
2. A relay, a small worker program, reads the outbox and sends each change to the viewer's socket server.
3. It retries until that server says it has applied the change, then marks the row sent.
4. A server with no session for Omar says applied, since a later session reads the friend service fresh.

Every sharing change rides this outbox: a revoke, a new share, an unfriending, a new distance.

Each change carries a version, a number that only goes up for each pair of friends. The server keeps each pair's last version, even after it removes a friend. So a late retry of an old share never undoes a newer revoke.

A session that is still starting needs care too. Its read of the friend service may come just before a revoke, while the change arrives just after. So a server records a session before reading, holds changes that come in meanwhile, then applies each one newer than what it read.

{{figure: outbox}}

Retries alone leave one hole. A socket server cut off from the relay never hears the change, and can't tell it missed one. So the relay sends every socket server a tick each second, a tiny "still here" note.

Each tick also says how long the oldest change for that server has been waiting. If the last tick is older than {{tick_limit_s}}, or a change has waited that long, the server clears its phones' lists. It sends nothing until it catches up.

Showing nothing when you can't be sure is **fail-closed**.

A friend service that's down is the one hole left. Nadia can't save a revoke, so open sessions keep the last choices they had. She can still turn sharing off on her own phone, so it stops sending, and she leaves every screen within about a lifetime. A session that starts now can't learn who shares with Omar, so he sees no friends until the service is back.

Users also move between socket servers when one joins or leaves. For a moment, two servers could both act for Omar. Go deeper closes that with a lease, a claim on users that runs out unless renewed.

With all this, a revoke usually lands within a second, and a retry adds a second or two. We run two relays, so one failing doesn't silence every server. And we pick an empty list over a leak.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is one of Nadia's places on a normal evening, end to end.

{{figure: flow-update}}

1. Nadia's phone sends its place to the location service.
2. The location service writes her row, which renews its lifetime, and publishes the place on her channel. It also hands the place to her own socket server.
3. The bus hands it to every socket server subscribed to her channel, Omar's among them.
4. Omar's socket server checks that Nadia lets him see her, and notes it has heard from her.
5. It works out her distance from Omar's last place, and updates their pair's inside or outside.
6. While she counts as inside, it sends Omar a rounded distance. If she has just come inside, it also sends an alert, down the connection or through the push service. If she has just gone outside, it tells his phone to remove her.

The second is Omar opening the app.

{{figure: flow-open}}

1. Omar's phone opens a WebSocket, and the load balancer sends it to the socket server picked by his user id.
2. If that server already holds Omar's session, kept alive by his updates in the background, it uses it. Otherwise it starts one.
3. To start one, it records the session, then asks the friend service who lets Omar see them, and his distance.
4. It reads their rows and Omar's in one batch from the location store, and subscribes to their channels.
5. It sends Omar the friends inside his distance, each with a rounded distance.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: the deliveries, a friend who goes quiet, and a revoke in flight. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how many, how often, what a friend sees, alerts, privacy |
| 8 | Steps 1 to 3: a read on open, a store split by user, rows that expire |
| 14 | Steps 4 to 7: pushing over a bus, alerts with the app closed, the edge, sizing by deliveries |
| 13 | Steps 8 to 10: a friend gone quiet, a revoke in flight, a lost change |
| 5 | A push from Go deeper |

Don't open with arithmetic. Give the sizes from the scope, then do each sum when it decides something. Here, that's the store's operations against one node, and the deliveries against the updates.

Expect a push, a follow-up question that tests one part, on one of these. Each is answered under Go deeper.

- Someone shares with a thousand friends. Is that a problem?
- A bus node dies. What do viewers see?
- A socket server restarts. What's lost?
- Can a rounded distance give a place away?
- Why carry places from friends across town at all?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one of Nadia's places from her phone to Omar's screen, and fixed each thing that went wrong on the way. Each fix lives somewhere on the final map.

1. A read on open: one batch of rows, found by user id, with the distance worked out on the server.
2. Many writes: rows in memory, split by user id.
3. A dead phone: a lifetime on each row, renewed by every update.
4. A moving list: a channel per user on a bus, and socket servers that subscribe.
5. A closed app: a session started by the phone's own update, and an alert on a change to inside.
6. A friend at the edge: two lines, one to come in and one to go out.
7. The load: size the bus and the socket servers by deliveries.
8. A friend going quiet on screen: a last-heard time, by the server's own clock.
9. A revoke in flight: check every delivery against an allowed set.
10. A lost change: an outbox, retries until applied, and a tick that makes a cut-off server show nothing.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### A user with a thousand friends {#hot-user}

A few people share with up to {{max_friends}}. Does one of them make a hot channel, one that sends its bus node more than it can take? Compare its rate with one node before deciding.

Each of their updates becomes up to {{max_friends}} deliveries. At one update a gap, that's {{hot_rate}}. One bus node hands out {{bus_msgs_cap}}. Even the biggest sender is a sliver of one node.

{{figure: hot-user}}

The cost shows up on open instead. Their batch read covers up to {{max_friends}} rows, not about {{friends_sharing}}, spread over every shard. That's still one round trip to each shard, all at once. Their socket server also gets that many friends' deliveries, which is one busy session among many.

### A bus node dies {#bus-node-dies}

The bus keeps nothing on disk. If a bus node dies, the places it was carrying are lost, and so are its subscriptions.

Each socket server sees its link to that node break. It subscribes again to the same channels, which now live on another node, picked the same way. Until then, the friends on those channels look still for a few seconds. Their next update after that moves them again.

A copy can also arrive late, after a newer one, if it took a slow path. So the location service stamps each place with the time the store wrote it, by the store's clock. The socket server keeps the newest stamp per friend, and drops an older copy, so a friend never jumps backwards.

A count kept by the phone wouldn't do. A reinstall starts it again, and every new place would look older than the last.

{{figure: bus-fail}}

### A socket server restarts {#socket-restart}

A socket server that restarts loses every session it held, and its phones see their connections drop. Each phone reconnects after a short random delay, so the phones of one server don't all knock at once.

The load balancer finds each user's server with **consistent hashing**. User ids and servers sit on one ring of hash values, and each user goes to the next server along it. Adding or losing a server moves only the users next to it, not everyone.

A phone in the background has no connection to rebuild. Its next update, handed to its own socket server, starts the session again, as in step 5.

{{figure: socket-restart}}

The new session has no record of who was inside. Its first reading of each friend only sets the state, silently, and counts as inside anywhere below the outer line. So a restart can miss an arrival that happened while it was down, but it never repeats one.

Moving users opens a privacy hole. For a moment, the old server may still hold Omar's session, while a revoke goes to the new one, which has none and says applied. So each server holds a lease on its part of the ring: a claim that runs out unless renewed every few seconds, kept by a small coordination service.

Before users move, the old server closes their sessions and gives up its lease on them. Only then does the new one take them. A server without a lease on a user sends that user nothing.

### Can a rounded distance give a place away? {#distance-leaks}

A rounded distance hides a place in one reading. Many readings can give it back. If Omar reads Nadia's distance from three spots, she is where the three rings cross.

{{figure: distance-leak}}

Worse, Omar's own place comes from his phone, so he could fake it. He could jump across town to take readings without moving. So the location service refuses an impossible jump: a new place too far from the last one to reach in the time between them. It keeps each user's last accepted place for hours, apart from the row, so waiting out a lifetime doesn't reset the check.

Changing his own distance is another probe: Omar could watch when Nadia appears as the line moves. So a viewer picks from a few set distances, and can't change them often.

We also round coarsely, and change the shown distance at most once a minute or so, which trades some freshness for privacy. A viewer can also choose to show friends only as inside or not. None of this makes the attack impossible. It makes it slow and rough, and sharing stays a choice made per friend.

### Sending less often {#smarter-updates}

Every phone sends every {{update_interval_s}}, moving or not. A still phone could send less often, and a fast one more. That cuts the updates, and so the deliveries, by however many phones sit still.

The catch is the lifetime. A still phone that sends every few minutes would expire after {{ttl_s}}. So each update carries its own next gap, the store sets that row's lifetime from it, and the socket server times that friend's silence by the same gap.

Why carry places from friends across town at all? Most deliveries end at the distance check. Skipping far pairs would mean tracking how far apart each pair is as both move, to know when to start sending again. That's a second system as hard as the first, so we pay for the deliveries instead.

### Several regions {#regions}

So far everything runs in one region: one group of data centres. With users on several continents, each user's row, channel and session live in their home region, near them.

Most friends who are near each other share a home region. For a pair who live apart, the bus in Nadia's region carries her places to Omar's region, only for the channels his region subscribes to. Someone who moves for good gets a new home region after a while.
