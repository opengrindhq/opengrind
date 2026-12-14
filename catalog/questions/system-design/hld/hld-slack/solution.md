## The question {#question}

Design a team chat app. People post in channels and threads, and see who's online and what they've read. A message must reach every member of its channel at once, in the same order for everyone, on every device. Unread counts must be right, and search must find anything in years of history.

{{figure: question}}

Here's one problem to keep in mind. Ines and Priya post in #launch at almost the same moment, through two different servers. Tomás reads #launch on his phone and his laptop.

His two devices get the posts in different orders, as {{fig:order-case}} shows. Neither order is wrong. So how do the two devices come to agree on one? Step 3 answers it.

{{figure: order-case@arrivals}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many people use it, and how much do they post? | {{users}} use it daily, each posting about {{msgs_per_user_day}}. Half are online at peak, the busiest hour, on about {{devices_per_user}} each. |
| How big can one channel get? | Up to {{big_members}}. Its busiest minute is about {{busy_msgs_min}}, and half its members are online then. |
| What order is promised? | Every member sees one order for a channel, on every device. Order across channels doesn't matter. |
| How do threads work? | A thread is the replies to one message. A reply belongs to its channel and to the message it answers, and it's ordered with the channel. |
| How exact must unread counts be? | Exact for each person and channel, with a separate count of mentions, the messages that name you. A phone and a laptop must agree. |
| What must presence do? | Presence is the dot that says someone is active or away. Closing the app shows within seconds. A device that just dies may take up to a minute. |
| What must search do? | Find words over {{history_years}} of history, only in channels the searcher may read. A new message is findable within seconds. |
| Can messages be edited or deleted? | Yes. An edit or a delete reaches every member, and never moves the message. |

So we're building six things:

- posting, editing and deleting messages;
- showing each one at once on every online device, in one order per channel;
- bringing a device that was away up to date, with nothing missing or twice;
- unread and mention counts, the same on every device;
- presence;
- search that shows only what the searcher may read.

That's {{msgs_per_day}}, and {{peak_write_qps}} at peak. In its busiest minute, #general, the biggest channel, posts {{busy_qps}}.

We're not building files, calls, bots, billing or admin tools. Nor encryption that hides messages from us, or many workspaces and regions.

## Step 1: Post a message and read a channel {#post-and-read}

> Think first: What's the least we need for Priya to post in #launch and Tomás to read it?

A message service takes every post and every read. Behind it sit three tables: channels, members, which says who is in which channel, and messages.

{{figure: messages-table}}

Each message row is keyed by its channel first, then the time it was sent. The key is what the store sorts and finds rows by. So a channel's messages sit side by side, in order. Opening #launch reads its newest rows in one range read, a single sweep over rows that sit together.

```sql
-- Priya posts in #launch
INSERT INTO messages (channel, sent_at, sender, text, reply_to)
VALUES ('launch', now(), 'Priya', 'Deploying now', NULL);

-- Tomás opens #launch: the newest 50
SELECT sender, text, sent_at, reply_to
FROM messages
WHERE channel = 'launch'
ORDER BY sent_at DESC
LIMIT 50;
```

A thread reply is a message in the same channel, with `reply_to` set to the message it answers.

How does Tomás learn about new messages? His app asks the message service every second whether anything is newer in his channels than what he holds. Asking again and again like this is **polling**.

For a small team, that's fine. But every open app asks every second, and nearly every answer is empty.

## Step 2: Show a message the moment it's posted {#push}

Count those empty answers. At peak, {{peak_connections}} are open, one for each phone or laptop. Each polls once a second, so that's {{poll_qps}}.

Each poll checks all {{channels_per_user}} its person is in. Yet people post only {{peak_write_qps}} in all, so in most seconds a device has nothing new.

> Think first: Tomás's devices ask every second, and nearly always get nothing. How could they hear about a message without asking?

{{fig:poll-timeline}} shows a few seconds of one device. Five polls come back, and one has the message.

{{figure: poll-timeline}}

| Option | Verdict |
|---|---|
| Poll every second | Works at a cost: in most seconds a device has nothing new, so nearly every answer is empty |
| Hold each poll open until something arrives | Works at a cost: each answer ends the request, so a busy device opens a new one after every message, and pays its setup again |
| Keep one connection open, and push | Our pick |

Each device opens one **WebSocket**: a connection that stays open, so the server can send at any time. Devices connect to connection servers, which only hold connections and push. One holds about {{gateway_conns}}. We fill each to {{gateway_util}} and keep a spare, so {{gateways}} hold the peak.

When a device connects, its server notes it in a session directory. That's a small, fast store kept in memory, such as Redis, that says which server holds which person.

After a post is stored, the message service reads the channel's members. It looks each one up in the directory, and asks those servers to push. Polling is gone.

We pay with a connection held for every online device. And a new problem shows. The message service runs on many servers, so two posts made at once may go through two of them, and each pushes on its own.

They race to each device. Tomás's phone shows Ines's post, then Priya's. His laptop shows them the other way round. That's the problem from the start.

## Step 3: Give every message one place in its channel {#one-order}

Back to that race. Ines posted through Server A, and Priya 30 ms later, through Server B. Every device must show the same order.

> Think first: Two devices got the same two messages in different orders. What could every device sort by, and agree?

Sort by the time each server stamped? Server B's clock runs 50 ms slow, so Priya's stamp reads 20 ms before Ines's. Still, both devices would agree once both posts arrive.

Until then, though, a device can't tell what's missing. Holding a post stamped 10:00:00.000, it can't know whether one stamped a millisecond earlier is still on its way. No time is "the next one", so a missing message leaves no gap to see.

{{figure: order-case@stamps}}

| Option | Verdict |
|---|---|
| Sort by the time on the server that took it | Breaks: clocks differ, and no device can tell whether a message is still on its way |
| A counter for each sender | Breaks: it orders Priya's own messages, but says nothing about Priya against Ines |
| A counter row per channel, bumped as part of the insert | Works at a cost: it fits our rates, but pushes and search then need the database's change feed, one more part to run |
| One writer per channel, on a log, hands out places | Our pick |

We need a number per message, one more than the last, from one place that sees every post to the channel. A message's place in its channel is its **sequence number**.

Each channel lives in one partition of a log. A log, such as Kafka, is a list of messages that only grows at the end. Readers work through it in order, each at its own pace. A partition is one slice of the log, and it holds many channels.

One writer owns each partition, so each channel has exactly one writer. It keeps each channel's last place in memory, and gives every new message the next one. Ines's post arrives first and gets 42. Priya's gets 43.

Devices sort by place, so both of Tomás's devices show Ines's post, then Priya's. Now a gap shows, too: a device that holds 42 and gets 44 knows 43 is missing.

{{figure: order-case@places}}

A thread reply takes a place in its channel too, so a thread keeps the channel's order. The writer's clock still stamps the time shown beside each message, but it never decides the order.

The messages table is now keyed by channel, then place. A store writer reads the log, and inserts each message in place order. Once the writer answers with a place, the message service pushes as before, with the place on each push.

Why not the counter row? At our rates it would work, with the database's change feed telling pushes and search. The log is that feed from the start, with no extra part, and later steps add more readers.

A channel can't spread over more than one writer, though, and each writer must be kept alive. Is one enough? One partition takes {{log_partition_cap}}. #general, our busiest channel, posts {{busy_qps}} at its busiest. That's {{busy_headroom}} to spare.

{{figure: headroom}}

## Step 4: Post once when a reply is lost {#retry}

One place per message has a weak spot: a send that happens twice. Priya is on a train. Her laptop sends "Deploying now", and the writer gives it 43. But the train's Wi-Fi drops the reply.

Her app hears nothing, so it sends again. Now #launch shows the message twice, at 43 and 44.

> Think first: The reply to Priya's send was lost, and her app sends again. How does the writer know it's the same message?

Not by its text, since Priya may really send "ok" twice. And never retrying loses a message whose first send was lost on the way in.

So the app makes a random id for each send, and a retry keeps it. This id is an **idempotency key**: it lets the server spot a copy, so sending twice does what sending once does.

The writer remembers each channel's recent send ids for {{dedupe_window_min}}, with the place each one got. It's the only one writing #launch, so it checks the id and appends in one step. Nothing else can append in between. A send it has seen gets back the place it already has, 43.

{{figure: retry@again}}

An app offline for longer looks its id up in the store first, since the store keeps the send id on each message.

The log keeps each partition on two machines, a copy on each. The writer answers only once both copies have the message, and readers like the store writer see it only then.

So a writer that dies never loses a message anyone was told about. Go deeper shows the takeover.

The price is a short memory on each writer, {{dedupe_ids}} across all of them at peak. And each send waits a few milliseconds for the second copy.

## Step 5: Bring a device back without gaps {#catch-up}

Sends are safe now, but pushes aren't. Tomás's phone holds #launch up to 43 when his train goes into a tunnel. While it's gone, people post six more messages, up to 49. His server drops their pushes, because the phone isn't there.

{{figure: tunnel@gone}}

> Think first: Tomás's phone missed every push while it was in the tunnel. How does it find out what it missed?

A push is only a hint. The store has every message, and places say exactly what's missing. A device coming back and fetching, by place, what it missed is called **catch-up**.

The store writer keeps each channel's head, its newest place, in a cache: a small store kept in memory, quick to read. It moves a head only forward, and only after the message is stored. So every place up to the head can be read from the store.

1. The phone reconnects, and says the last place it holds in each channel: 43 for #launch.
2. Its server notes the phone in the session directory, so new pushes reach it.
3. Then it reads the heads of Tomás's channels from the cache: 49 for #launch.
4. It reads 44 to 49 from the store, as one range, and sends them.

The order matters. The phone is reachable first, so a later post reaches it by push.

But the store writer runs apart from the pushes, so a head can trail a push by a moment. A post pushed just before the phone came back might sit above the head the server read. So the server reads the heads again a few seconds later, and sends anything new.

{{figure: tunnel@fetch}}

Pushes and fetched places can now arrive mixed. One rule covers them all, as {{fig:push-rule}} shows: drop a place already shown, show the next one, and for anything further ahead, ask for the gap first.

{{figure: push-rule}}

One push can be lost while the phone stays connected: the last one in a quiet channel. No later place shows that gap. So the app also checks its heads every few minutes, all its channels in one call.

Edits and deletes need catching up too, and Go deeper shows how. A lost head cache refills from the store's newest row in each channel, and reconnects run slower meanwhile.

What does catch-up cost? A reconnect asks about every channel the person is in. And a phone away for days would fetch thousands of places. So it gets only the newest page of each channel, and older pages as Tomás scrolls.

## Step 6: Reach a channel of thousands at once {#big-channel}

Catch-up works for one phone. Now the biggest channel. #general has {{big_members}}, and posts {{busy_qps}} at its busiest. For each post, the message service looks up every member in the session directory.

That's {{member_lookups}}. A node is one machine of the directory, and one answers about {{kv_read_cap}}. So one channel keeps {{lookup_nodes}} busy.

> Think first: Each post in #general looks up {{big_members}} to find a handful of servers. Who could remember that answer?

{{figure: send-cost@lookups}}

Every lookup finds the same answer, since those {{big_members}} all connect through our {{gateways}}.

| Option | Verdict |
|---|---|
| The message service looks up every member and pushes | Works at a cost: {{lookup_nodes}} directory nodes busy for one channel, to learn the same few servers every time |
| Devices in big channels poll | Works at a cost: back to empty answers |
| Add more message servers | Works at a cost: the same lookups, just spread out |
| One copy to each connection server | Our pick |

So turn it around. Each connection server tells a router which channels its people are in. The router reads the log, and sends one copy of each message to each server that asked for its channel. Each server pushes to its own devices.

This is **pub/sub**, short for publish and subscribe. A sender publishes to a topic, here a channel, and the router copies it to everyone subscribed.

{{figure: route}}

The message service no longer pushes, nobody looks up members, and the session directory goes.

For each channel, the router keeps the servers that asked: {{gateways}} at most. So its work follows servers, not members. For #general it sends {{gateway_sends}}.

{{figure: send-cost@copies}}

The pushes still happen, but spread out. In #general's busiest minute, {{big_online}} are online, on about two devices each: {{big_deliveries}} in all.

Each server makes {{per_gateway_pushes}} for #general, and can make {{gateway_push_cap}}. So it can push {{push_headroom}} that load; other channels share the rest.

A server also subscribes to each person it holds, for news that's only theirs. When Tomás joins #design, that news goes to his topic. Each of his servers then subscribes to #design. A leave works the same way.

A reconnect changes too. The phone's new server subscribes for its channels, instead of writing the directory. The router answers with the newest place it has sent in each, and the phone fetches up to there from the store. Anything later comes by push, so nothing falls between.

Servers must now keep the router told what they hold. And every member of #general has one more unread message to count.

## Step 7: Count unread without a write per member {#unread}

The obvious count is a counter for each member and channel, bumped on every post. In #general at its busiest, that's {{naive_counter_writes}}.

One store node takes {{kv_write_cap}}, so one channel needs {{counter_nodes}}.

> Think first: A post in #general would bump {{big_members}} counters. Does a post have to write anything for the members?

{{figure: counter-cost@counters}}

Spread over that many nodes, counters fit. But each post writes once per member. And a counter is easy to get wrong. If the store writer crashes and reads a post again from the log, every counter goes up twice, unless each one also remembers the last place it counted.

| Option | Verdict |
|---|---|
| A counter for each member | Works at a cost: {{counter_nodes}} store nodes for one channel, and each counter must remember the last place it counted, or a replayed post counts twice |
| Count on each device | Breaks: the laptop doesn't know what the phone read |
| A cursor of what each person has read, against the head | Our pick |

Places make a better answer. Keep, for each person and channel, the highest place they've read: a **read cursor**. Unread is the channel's head minus the cursor. A post writes nothing for the members, only the sender's own cursor.

{{figure: unread-case@marks}}

#launch's head is 49, and Tomás's cursor is 41: eight unread. He reads them all on his phone.

A moment later his laptop, which last showed 43, says it read to 43.

A read sets the cursor to the larger of the old and the new, in one step on the store. So the cursor stays at 49. A laptop that lags behind can't move it back.

{{figure: unread-case@two-devices}}

The phone and the laptop share one cursor. The change also goes to Tomás's person topic at the router, so his laptop hears it and clears its count at once.

A new member's cursor starts at the head, so old history isn't unread. "Mark as unread" is a plain write that may move the cursor back; only reads keep the larger. Thread replies take places, so they count too. And posting moves Priya's own cursor up to her post, so what came before counts as read.

Mentions are a short list of places for each person. The mention count is the entries above the cursor. Priya posts at 50 and mentions Tomás: one unread, one mention. A mention of the whole of #general is one entry for the channel, not {{big_members}} entries.

{{figure: unread-case@mention}}

Cursors are written when people read, {{cursor_qps}} at peak. Opening the app reads the head of every channel the person is in, from the head cache, in one call. And a deleted message keeps its place, marked deleted, so head minus cursor would still count it. Go deeper shows how the count leaves it out.

## Step 8: Show who's online without telling everyone {#presence}

Counts are settled; the dots are next. The green dot by Priya's name says she's active. At peak, people go active or away {{flip_qps_peak}}.

Telling every open device about each change is {{presence_naive}}. Yet all our servers can push only {{push_capacity}}.

> Think first: Priya closes her laptop, but her phone is still on. Who needs to know, and how do we know if a device just dies?

{{figure: presence-cost@everyone}}

There are two parts: knowing a device is gone, and telling the people who care.

A device that dies can't say so. So each device sends a **heartbeat** over its connection every {{heartbeat_s}}: a small signal on a timer that says it's still there. Its server renews that device's entry in a presence store, an in-memory store whose entries expire. An entry not renewed for two beats expires.

Each beat also says whether the person used the device lately. Priya is active while any device's entry says she has. She closes her laptop, and the app says so, so its entry goes at once. Her phone still beats, so she stays active.

Then the phone's battery dies, and it says nothing. Its entry expires two beats after its last one, and she shows as away.

{{figure: presence-away}}

Now the telling. At any moment, about {{presence_watchers}} have Priya's dot on screen. So each connection server tells the presence store whose dots its devices show, the way it told the router its channels. A server that starts showing a dot reads its state first.

A change goes only to those servers, which push it to about {{presence_watchers}}: {{presence_pushes}} in all. An expiry is a change too. A sweeper in the presence store finds expired entries, and tells the watching servers.

{{figure: presence-cost@watchers}}

Beats arrive {{heartbeat_qps}}, one per open device. And a device that dies without closing looks active until its entry expires, up to two beats, about a minute. That's what we agreed.

## Step 9: Search years of messages {#search}

A year later, Tomás searches for "login tests". The history is {{msgs_total}}, {{storage}}. The store holds it split by channel, and a long channel by ranges of places, so a range read stays on one machine. But a text match on the messages table still reads every row.

> Think first: Tomás searches "login tests" over every year. How do we avoid reading every message?

Turn it around: from each word to the messages that hold it. That's an **inverted index**. A search for two words takes both lists, and keeps the messages on both.

{{figure: word-index}}

The index lives apart from the store. An indexer reads the log, like the store writer, so a new message is findable within seconds. An edit or a delete reaches it the same way.

The index is {{index_bytes}}, too big for one machine. So it's cut into {{index_shards}}, and each shard is one machine's share. How should it be cut?

| Option | Verdict |
|---|---|
| A text match on the messages table | Breaks: it reads every row of the history |
| An index cut by channel | Works at a cost: Tomás's {{channels_per_user}} sit on most shards, so a search still asks most of them. Old history can't move to cheaper storage, and #general's shard grows for ever |
| An index cut by time | Our pick |

Results come newest first. So each shard holds a run of weeks. A search asks the newest shards first, and stops when it has a page. Old shards are rarely asked, so they can sit on cheaper storage.

In return we keep a second copy of the history, about {{index_bytes}}, a few seconds behind the log. And a search over all years asks every shard.

## Step 10: Show only what the searcher may read {#access}

The index answers fast, but it answers for everyone. Tomás searches "salary". The top result is from #hr-private, a channel he isn't in.

> Think first: The index holds every channel's messages. How do we keep #hr-private out of Tomás's results?

Hiding results after ranking fails. Ranking puts the best matches first, and the top 20 may all be hidden, leaving Tomás an empty page. The filter has to go into the search itself.

Each index entry holds its channel, and whether that channel is public. A search now runs like this.

1. The search service reads the channels Tomás is in, from the members table.
2. It asks the index for "salary", only in his channels or public ones.
3. It checks each hit against the store again: is it still there, and may Tomás still read it?
4. It returns the page.

{{figure: find}}

Why check again, when the filter already holds his channels? Because the index lags by seconds. A message deleted a moment ago, or a channel Tomás just left, may still be in it.

Every search pays for a members read and a second check.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is one message on a normal day, end to end.

{{figure: flow-post}}

1. Priya's app sends "Deploying now" to #launch, with a send id it made.
2. The message service checks Priya may post there, and passes it to #launch's writer.
3. The writer checks the send id, gives the message place 43, and appends it to the log.
4. Once a second copy has it, the writer answers, and Priya's app shows it as sent.
5. The router reads it from the log, and sends one copy to each connection server that asked for #launch.
6. Tomás's server pushes it to his phone and laptop. Each holds 42, so each shows 43.
7. The store writer and the indexer copy it from the log, and the head moves to 43.

The second is a phone coming back, then opening a channel.

{{figure: flow-rejoin}}

1. Tomás's phone reconnects, to any connection server, and says the last place it holds in each channel.
2. The server subscribes to his channels at the router, which answers with the newest place it has sent in each.
3. It sends the missing places, up to those, by range from the store.
4. The phone reads Tomás's read cursors and the heads, and shows each channel's head minus its cursor.
5. Tomás opens #launch. The phone moves his cursor to the newest place, and the router tells his laptop.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: one order per channel, catching up, the big channel and unread counts. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how many people, the biggest channel, what order, how exact |
| 5 | Steps 1 and 2: the tables, then one open connection and push |
| 12 | Steps 3 to 5: one place per message, a send id, and catching up by place |
| 13 | Steps 6 to 8: one copy per server, cursors, and presence |
| 10 | Steps 9 and 10: the search index and who may read |

Don't open with arithmetic. Give the sizes from the scope, then do each sum where it decides something: the polls, the lookups for #general, the counter writes, and the presence pushes.

Expect a push on a writer or a connection server dying, an edit reaching a phone that was away, a slow device, or a closed app. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We followed one message, and fixed each thing that went wrong on its way.

1. A table keyed by channel and time, read by polling.
2. Empty polls: one open connection per device, and a push.
3. Two orders: a place per message, from one writer per channel.
4. A lost reply: a send id the writer remembers.
5. A tunnel: pushes are hints, and a device fetches what it missed by place.
6. A big channel: one copy per server, from a router.
7. Unread: a cursor against the head, not a counter per member.
8. Presence: entries that expire, sent only to those watching.
9. Search: an index from words, cut by time, filtered by channel and checked again.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### The writer dies mid-send {#writer-dies}

Each partition of the log is kept on two machines. The writer answers a send, or a retry of it, only once both have it. The router and the store writer read a message only then too. So nothing anyone has seen can vanish, and a send never answered comes again with the same send id.

If the second machine is down, the log copies the partition to another. Sends to its channels wait meanwhile, and Priya's app shows them as still sending.

The danger in a takeover is an old writer that only paused, or was cut off. If it wakes and appends, two messages could get the same place. So each new writer gets a higher term from the small service that picks writers.

Every append carries its term, and the log refuses one older than the newest it has seen. That number is a **fencing token**.

A new writer first tells the log its term, so the old one is shut out before the new one reads anything. Then it loads each channel's last place and edit number from a checkpoint, a note writers save every few seconds, and replays the log from there. It reads the last {{dedupe_window_min}} of the log for send ids, so Priya's retry still finds hers.

{{figure: failover}}

### A connection server dies {#server-dies}

At peak, one server holds about {{lost_conns}}. When it dies, they all notice at once and reconnect at once. Many clients doing the same thing at the same moment is a **thundering herd**.

So each app waits a random time, up to {{reconnect_window_s}}, before it reconnects. That's {{reconnect_rate}}, spread over the other servers and the spare.

Each reads its person's heads in one call: {{reconnect_heads}} in all, easy for the head cache.

{{figure: server-down}}

The router drops the dead server's subscriptions when it stops answering. As each device reconnects, its new server subscribes for it.

A router can die too. Routers split the log's partitions between them, and keep subscriptions only in memory. When one restarts, the servers subscribe again, then read the heads and fetch any gaps.

### Edits and deletes {#edits-deletes}

An edit or a delete changes a message that already has a place. It goes to the channel's writer like a post, and onto the log, but it takes no new place.

Instead, each channel has a second number, its edit number, which goes up by one for every edit or delete. Pushes carry it, and a device applies the same rule: drop, apply, or ask for the gap.

The store keeps a change list for each channel, by edit number, and the head cache holds both numbers. On reconnect, a phone sends both for each channel, and gets the places and the edits it missed.

A deleted message keeps its place as a **tombstone**: a marker that says "deleted" where the message was. So no device sees a gap there.

Unread counts need care. Head minus cursor still counts a tombstone. So the store keeps each channel's deleted places, and the count takes off those above the cursor. A delete also takes its place off the mention lists at once.

{{figure: delete}}

Tomás has read to 49. Priya posts 50 and mentions him, and Ines posts 51: two unread and one mention.

Then Priya deletes her post, and Tomás sees one unread and no mention.

### A device that can't keep up {#slow-device}

A phone on a weak signal takes pushes slower than #general sends them, and its server would pile them up. So each server gathers a device's pushes for a short window, about a tenth of a second, and sends them together. Each connection's queue, the pushes waiting to go out, has a cap.

When a queue is full, the server closes that connection. The phone reconnects, and fetches what it missed by place, from the store. Cutting off a receiver that can't keep up, so the rest aren't held back, is **backpressure**.

At #general's pace, a weak phone might refill, overflow and reconnect for ever. So after a close, its server sends it only head moves, the newest place per channel, until Tomás opens a channel.

### A channel of a million {#huge-channel}

Picture an announcements channel that everyone in a huge company is in. The router still sends one copy per server. But every server then pushes to nearly all its devices at once, for a message few people read in the first second.

So a huge channel isn't pushed in full. Servers push only that its head moved, gathered over a few seconds. A device fetches the message itself when its person opens the channel.

### A phone whose app is closed {#closed-app}

A closed app holds no connection, so no push reaches it. For a mention or a direct message, a notifier reads the log and checks the presence store. If the person has no open device, it sends a notification through the phone maker's notification service.

Many mentions in a row collapse into one notification. When Tomás opens the app, it fetches by place as usual. The notification only says where to look.

### Several regions {#regions}

A region is one group of data centres in one part of the world. Each channel's writer lives in one region, its home. A post from far away crosses to that region and back before it's answered. That adds tens of milliseconds, and up to a few hundred from the far side of the world.

The log is copied to the other regions, so each has its own routers, stores and indexes close to its readers. Pushes and reads stay near; only the writer is far.

The copy runs a little behind. So if a home region is lost, the last posts it took may be lost with it, even ones it answered.

### Searching all the years {#long-search}

At peak we get about {{search_qps}}. If each asked every shard, that would be {{shard_queries}}. Most stop after the newest few, since they fill a page. Each shard holds about {{shard_weeks}}, and an old one is asked only when a search runs out of newer hits.
