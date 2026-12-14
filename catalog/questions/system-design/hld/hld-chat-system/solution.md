## The question {#question}

Design a chat system where people message each other one to one and in small groups. A message should arrive at once when the other person is online, wait for them when they're offline, and appear in the same order for everyone in the chat. People use phones, so connections drop all the time.

{{figure: question}}

We'll follow one message the whole way. Maya, Theo and Priya are planning dinner in a group chat called Friday dinner. At 18:30, on a train with patchy signal, Maya sends "Running late, start without me".

Priya is online. Theo's phone has been off since he walked into a cinema.

Here's one problem to keep in mind. Earlier, Theo asked "Pizza or sushi?". Twenty seconds later Maya answered "Sushi!", and a second after that Priya answered "Pizza!".

But Maya's phone clock runs a minute slow, so her answer is stamped before Theo's question, as {{fig:dinner-chat}} shows. Which order should all three phones show, and what decides it? Step 7 answers it.

{{figure: dinner-chat@phones}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many people, and how much do they write? | {{dau}} a day, about {{msgs_per_user}} each. |
| How big are groups? | Up to {{max_group}}. The average message goes to {{avg_recipients}}. |
| What does "sent" promise the sender? | Once Maya sees a message as sent, it must never disappear. Everyone in the chat gets it, and sees it once. |
| Do we keep history on the server? | Yes, so a new phone can load it. |
| How fast must a message arrive? | Well under a second when the recipient is online. |
| How exact must "online" be? | Roughly right is fine. It's a nice extra, not the product. |
| One device per person? | Assume one at first, and say what changes with more. |

So we're building text chat that reaches anyone online at once and waits for anyone offline. It shows each message once, in one order per chat, and never loses a sent one. It also shows, roughly, who is online.

At the busiest hour, {{peak_send_qps}} arrive, each going to {{avg_recipients}} on average.

We're not building photos, files or calls, big channels with thousands of members, or several regions. Read receipts and typing come back in Go deeper. So does **end-to-end encryption**, where only the chat's members can read the text.

## Step 1: Send a message and keep it {#one-table}

Start with the simplest design that does the job: Maya sends a message, and the server keeps the chat's history so a new phone can load it.

> Think first: What's the least we can build so Maya's message reaches Theo and stays in his history?

One chat service on one server, and one database with two tables. Maya's phone sends the message in a plain request. The service checks that she's a member of Friday dinner, saves the message, and replies. In SQL, the database's query language, that's one statement:

```sql
-- Maya's message, saved only if she's in the chat
INSERT INTO messages (chat, sender, text, sent_at)
SELECT 'friday-dinner', 'maya', 'Running late, start without me', now()
WHERE EXISTS (SELECT 1 FROM members
              WHERE chat = 'friday-dinner' AND person = 'maya');
```

{{figure: messages-table}}

The time comes from the service's clock, not from Maya's phone. Phone clocks differ, and sorted by them, her "Sushi!" would sit above the question it answers. With one server, one clock stamps every message, so the chat has one order.

How does Theo's phone learn there's something new? Every few seconds it sends the time of its newest message, `:last_seen`, and the service runs this:

```sql
-- Theo's phone asks for what's new
SELECT sender, text, sent_at FROM messages
WHERE chat = 'friday-dinner' AND sent_at > :last_seen
ORDER BY sent_at;
```

Asking like this on a timer is **polling**: the phone asks the server, again and again, whether anything has changed.

That's fine for a small app. But Theo sees the message only at his phone's next ask, and nearly every ask comes back empty.

## Step 2: Reach a phone the moment a message arrives {#arrive-now}

We want a message to arrive well under a second. With polling, Theo's phone would have to ask every second, and so would every other phone online.

> Think first: Theo should see Maya's message well under a second after she sends it. How does it get to his phone?

At the busiest moment, {{online_share}} of each day's people are online at once: {{online_connections}}, one per phone.

Asking once a second, that's {{poll_qps}}, against {{peak_send_qps}}. {{fig:poll-load}} draws them to scale. Nearly every ask finds nothing.

{{figure: poll-load}}

And a message still waits for the next ask, up to a whole second, as {{fig:poll-wait}} shows.

{{figure: poll-wait@before}}

So turn it around, and let the server speak first. A **WebSocket** is a connection that stays open both ways, so the server can send at any time. Each phone keeps one open, and when Maya's message is saved, the service writes it straight down Theo's.

{{figure: poll-wait@after}}

| Option | Verdict |
|---|---|
| Poll every second | Breaks: a message waits up to a second, and nearly every ask is empty |
| Long polling: the phone asks, and the server holds the request open until something arrives | Works at a cost: a new request after every message and every timeout, each with its headers, the labels every request carries |
| One open connection the server can send down | Our pick |

Plain requests stay only for loading old history. What we pay: every online phone holds a connection open on our servers, all the time.

## Step 3: Hold every open connection {#gateways}

At the busiest moment, {{online_connections}} are open. One server holds about {{conns_per_gateway}}.

> Think first: {{online_connections}} are open at once. Who holds them, and how many servers is that?

{{fig:open-connections}} draws the two to scale. One server's room barely shows.

{{figure: open-connections}}

So split the work in two. A **gateway** is a server that only holds connections. It passes what a phone sends to the chat service, and writes what the chat service hands it down the right connection. A load balancer, a server that spreads new connections over the gateways, sends each phone to one.

We fill each gateway to {{gateway_util}} of its room, so we need {{gateways}}. The spare room is for losing many at once: a rack, a cabinet of servers on one power supply, or a batch restarted to ship new code. A gateway being restarted first stops taking new connections, then closes its old ones a few at a time.

The database has to grow too. At the busiest hour it takes {{peak_send_qps}}, while one database machine writes about {{db_writes}}. So the store is split over many machines by chat: all of one chat's messages sit on one machine, and loading a chat reads only that one.

One chat server can't take that rate either, so the chat service runs on many. For now, any chat server may take any message.

The split has a price: Maya and Priya are now nearly always on different gateways.

## Step 4: Find the gateway that holds the recipient {#find-recipient}

Maya is on Gateway A, and Priya is on Gateway B. Maya's message reaches a chat server, which saves it. Now it must reach Priya.

> Think first: Priya is on one of {{gateways}}. How does Maya's message find her connection?

{{figure: two-gateways@apart}}

The chat server knows Friday dinner's members, from the members table. It doesn't know where they're connected.

| Option | Verdict |
|---|---|
| Send every message to every gateway | Breaks: all {{gateways}} handle every message, so more gateways make each message dearer |
| A channel per person on a message broker, a system that passes messages between servers | Works at a cost: one more system to run, and millions of channels come and go as phones reconnect |
| Look the person up | Our pick |

A **session registry** is a store from person to gateway, kept in memory so lookups are fast. When Priya connects, Gateway B writes "Priya is on Gateway B". The chat server looks up each member, and hands the message to their gateways. A group of {{max_group}} is just more lookups.

{{figure: two-gateways@found}}

Nobody says goodbye when a phone goes quiet or a gateway dies, so each entry has a short life. Priya's phone sends a heartbeat, a tiny "still here", every {{heartbeat_seconds}}, and her gateway writes her entry afresh each time. If heartbeats stop, the entry deletes itself {{key_life_seconds}} after the last one, so losing one won't drop her.

Now Priya moves from Gateway B to Gateway C, and B closes her old connection late. If B read "Gateway B" and then deleted, C's new entry could land in the gap and be wiped. So B runs a small script on the store, a few lines run as one step: delete only if the entry still says B.

The registry is busier than it looks. Renewals come at {{heartbeat_qps}}, one per online phone every {{heartbeat_seconds}}. Lookups come at {{peak_delivery_qps}}, one per recipient.

Together that's {{registry_ops}}, and one in-memory machine takes about {{kv_ops}}.

We run each machine at {{kv_util}}, leaving room for a storm of returning phones. So the registry is split by person over {{registry_nodes}}.

If a registry machine dies, its people's messages go the offline way until their next heartbeat writes the entry back. An entry can also point at a gateway that just died, until it runs out. And Theo, whose phone is off, has no entry at all.

## Step 5: Hold a message for someone offline {#offline}

Theo's phone is off in the cinema. No gateway can hand him the message.

> Think first: Theo's phone is off. Where is Maya's message until he comes back, and how does he learn it's there?

{{figure: theo-offline@no-entry}}

The message is already in the store, so it waits there. The chat server also sends a **push notification**: a nudge through the phone maker's own service, which reaches Theo's phone even with our app closed. While his phone is off, the push service holds the nudge. When Theo opens the app, his phone connects and loads the chat from the store.

{{figure: theo-offline@held}}

Two other homes fail. In a gateway's memory, the message dies with a restart, and Theo may come back on another gateway anyway. Sent whole through the push service, it may be dropped, with nothing to send again.

A connection can also look open when it isn't. Say Priya's train enters a tunnel. Her phone stops hearing us, but her gateway doesn't know yet, so writing to her connection still succeeds. Nothing arrives: written is not delivered.

{{figure: priya-tunnel@written}}

So a phone acks each message it gets: a short "got it" back up its connection. If no ack comes within {{delivery_timeout_seconds}}, the chat server treats that person as offline, and pushes. An entry naming a dead gateway ends the same way: the hand-over fails, and the chat server pushes.

{{figure: priya-tunnel@pushed}}

We don't run the push service, and it may drop a nudge. Then Theo sees the message when he next opens the app, late but whole. Until then, Maya's message lives only in our store.

## Step 6: Never lose a message once it shows as sent {#never-lost}

So the store alone stands between Theo and a lost message. And once Maya sees her message as sent, it must never disappear.

> Think first: When may Maya's phone show the message as sent, and what must already have happened?

Order matters. Say the chat server acks Maya first, delivers to Priya, then crashes before writing to the store. Priya has the message, Theo never will, and Maya was told it was sent. {{fig:maya-sends}} shows that order.

{{figure: maya-sends@crash}}

So save first. To survive a machine dying, the store keeps {{copies}} of each message on different machines. One copy is the main one, which takes the writes, and the others follow it.

When does a write count? If the main copy says yes at once and copies a moment later, a crash in between loses the newest messages. A spare takes over without them, though each was shown as sent.

So a write counts only once a majority of the copies have it, two of three. That's **synchronous replication**: the write waits for the copies before it counts. If the main copy dies, the rest pick a new main, and only one holding every counted write may win.

There's always one. Any two of three copies share a copy with any other two, so the pair that holds a write overlaps the pair that picks.

Then the order is:

1. The chat server writes the message to the store, and waits for a majority of copies.
2. It tells Maya the message is sent. That's the ack, and her phone shows a tick.
3. Only then does it look Theo and Priya up, and deliver.

{{figure: maya-sends@reordered}}

A crash before the ack loses nothing promised: Maya's phone never saw the tick, so it sends again, and step 8 makes that safe. A crash after the ack leaves the message safe, though perhaps undelivered. Online Priya, in a quiet chat, might wait until something sends it; step 9 says what.

The price is a few milliseconds of copying on every send. And a year of messages takes {{yearly_stored}} across every copy, so the split by chat matters for disk too.

## Step 7: Give every chat one order {#one-order}

Back to the problem from the start, now with many chat servers, each stamping its own clock.

> Think first: Maya's and Priya's answers arrive at nearly the same moment, on two chat servers. Who decides which comes first?

Maya's "Sushi!" reaches Chat Server A, and Priya's "Pizza!" reaches Chat Server B a second later. A stamps "Sushi!", then stalls for a moment before saving, as servers sometimes do. B stamps "Pizza!" and saves it at once.

{{figure: dinner-chat@servers}}

Priya's phone shows "Pizza!" first. Then "Sushi!" is saved with an earlier stamp, and slips in above a message she already read. And a phone that asks step 1's way, for everything stamped after "Pizza!", never gets "Sushi!" at all.

So no clock can decide; one place has to. Each chat gets one owner, a chat server picked by hashing the chat's id, and every message for Friday dinner goes to it.

> Know first: a hash turns an id into a number that looks random, and the same id always gives the same number. That number picks one server from the list of live chat servers, so every gateway finds the same owner.

A coordination service keeps that list: a small store, copied on several machines, that each chat server checks in with every few seconds. A server that stops checking in drops off, and its chats move to others.

The owner gives each message the next **sequence number**: its place in the chat. Phones show the chat in number order, and the time is only shown beside a message.

Theo's "Pizza or sushi?" reaches the owner first and gets 41. Maya's "Sushi!" comes next and gets 42, whatever her phone's clock says. Priya's "Pizza!" gets 43, and all three phones agree.

{{figure: dinner-chat@agreed}}

Numbers help only if they land in order. So the owner saves a chat's messages one after another, retrying a failed save with the same number, and delivers in number order. The store saves a message only if its number is still free, in one step.

| Option | Verdict |
|---|---|
| The time on the sender's phone | Breaks: Maya's clock runs a minute slow, so her answer comes before the question |
| The time on the chat server | Breaks: a message stamped first can be saved second, and slip in above what phones show |
| The chat's database machine numbers each message as it saves it | Works at a cost: every send waits on a locked counter, and nothing delivers in that order |
| One counter for every chat | Works at a cost: one order for everything, which nobody needs, through one machine |
| A number per chat, from its owner | Our pick |

The owner keeps the counter in memory, so numbering is free. Nothing is ordered across chats, since nobody could see that order, and that's what lets the work spread.

In exchange, every message of a chat passes through one server. If an owner dies, its chats pause for a few seconds until another takes over, and Maya's phone shows "sending" and tries again. Go deeper covers the hand-over.

## Step 8: Show a resent message once {#retries}

Phones retry whenever they hear nothing back. Take Maya's tunnel. Her "Running late" reaches the owner and is saved as 57, but the ack comes back just as her train enters the tunnel.

> Think first: The message was saved, but the ack never reached Maya, so her phone sends again. How does the owner know it's the same message?

{{figure: maya-tunnel@lost}}

Out of the tunnel, her phone sends again, as it should, or a message lost on the way up would be lost for good. The owner sees a new message, saves it as 58, and the chat shows it twice.

{{figure: maya-tunnel@twice}}

Matching the same text from the same person won't do: Maya may really send "ok" twice. Numbering the repeat and then deleting it leaves a hole at 58 that every phone waits on.

So Maya's phone gives each message an id before the first try, and sends the same id on every retry. It's an **idempotency key**: an id that makes doing something twice the same as doing it once. Her phone keeps unacked messages and their ids on its own storage, so a restart still retries them.

The owner looks the id up before handing out a number. If it's there, the owner answers with the original 57 and writes nothing. It delivers 57 again, in case an earlier owner died before delivering.

The store backs this with a unique constraint, a rule that no two rows share a chat and phone id. So even two tries that reach the store together save once.

{{figure: maya-tunnel@again}}

Phones ignore any number they already hold, so a message may arrive twice but shows once. And Maya's phone sends a chat's messages one at a time, each after the last one's ack, so her own keep the order she typed.

The extra work is one lookup per send, and an index on the chat and the phone's id.

## Step 9: Catch up after time away {#catch-up}

Retries cover one message that didn't land. Theo has the opposite problem: many landed while he was gone. Two hours later he leaves the cinema. Friday dinner moved from 43 to 57, two other chats moved, and most didn't move at all.

> Think first: Theo was away for two hours. What's the least his phone can say so the server knows what he missed?

Asking for everything since he went offline trusts a clock again, and step 7 showed a message stamped before can be saved after.

Numbers make this small. Theo's phone holds Friday dinner up to 43, so it needs everything after 43. The last number a phone has safely received in a chat is its **cursor**: how far it has got.

But which chats moved? Theo is in dozens, and asking each one is a read per chat on every reconnect.

| Option | Verdict |
|---|---|
| Copy each message into every member's inbox, a list of messages per person | Works at a cost: as many writes, and a group message's text stored once per member |
| Ask every chat the phone holds what's new | Works at a cost: a read for every chat on every reconnect, though most didn't move |
| One log per chat, and a chat list per person | Our pick |

Each message stays stored once, in its chat's log. Beside it, each person has a chat list: a row per chat, with the chat's latest number and the person's cursor.

So the save from step 6 grows a second write. The owner saves 57, bumps each member's latest number to 57, then acks Maya, then looks members up.

A bump only raises a number, so doing it twice is harmless. If the owner dies between the two writes, Maya's retry finds her message by its id, and the bump is redone.

{{figure: three-chats}}

Theo's phone reads his chat list. Three chats have a latest number past what the phone holds. For each, it sends its own last number and gets what follows, in order:

```sql
-- Friday dinner, after the 43 Theo's phone holds
SELECT number, sender, text, sent_at FROM messages
WHERE chat = 'friday-dinner' AND number > 43
ORDER BY number;
```

His phone acks, and its cursors move, but only over an unbroken run. Holding up to 43, a phone that gets 45 asks for 44 first, so a late message is never skipped.

"Delivered" now has a plain meaning: every recipient's cursor has passed the message. As cursors are written, the owner hears of it and sends Maya the tick; her app also reads it on opening the chat. Theo's cursor passes 57 only now, two hours after "sent".

The gap from step 6 closes here too. A server that takes over a chat sends each member whatever is past their cursor. Go deeper says how it finds quiet chats.

One race is left, two things at once whose order decides the result: a message saved while Theo reconnects. So his gateway writes him into the registry first, and only then asks what he missed. {{fig:mid-reconnect}} shows it.

{{figure: mid-reconnect}}

Saved and bumped before that read: the read finds it. Saved after: the owner's lookup follows the registry write, finds his new gateway, and sends it live. At worst it comes both ways, and he ignores the second.

The bill is in writes. Bumping chat lists is one write per recipient, {{peak_delivery_qps}}, more than the messages themselves. At {{db_writes}} a machine, that alone keeps {{chat_list_machines}} busy.

Cursors are written too. Gateways gather acks and write cursors once a second, saving round trips, though each moved cursor is still a row. A lost batch only means a message comes again.

## Step 10: Survive everyone reconnecting at once {#reconnect-storm}

One phone coming back is cheap. But say a network blip at the evening peak drops every phone at once.

> Think first: The network blinks and every phone loses its connection at once. What reaches the gateways in the next minute?

If each phone tries again at once, all {{online_connections}} come back within {{reconnect_burst_seconds}}. That's {{reconnect_burst_qps}}.

Each is a new encrypted connection, costly to set up, plus a registry write and a catch-up read. All the gateways together accept about {{fleet_accept}}, at {{new_conns_per_gateway}} each.

{{figure: rates@storm}}

Most tries fail. If phones retry every second, the failures come back together, each wave as big as the first. Servers added just for the storm would sit idle the rest of the month.

So phones wait before coming back. With **jittered backoff**, each phone waits a random time, and longer after each failure. The random part, the jitter, spreads them out. Spread over about {{reconnect_spread_seconds}}, they arrive at {{reconnect_qps}}.

{{figure: rates@calmer}}

That's still a little more than the gateways accept. So each gateway takes only its share of new connections a second, and turns the rest away to back off longer.

{{figure: everyone-returns}}

The cap guards the store too. Each phone let in reads its chat list and moved chats, so the cap is set no higher than the store and registry can take.

Only phones that were dropped wait. A person who opens the app connects at once.

The catch: at {{fleet_accept}}, taking back {{online_connections}} needs at least {{storm_seconds}}, a little longer than the random spread, and growing waits stretch it more. Until then the last phones show "connecting", and their messages wait safely in the store.

## Step 11: Show who is online {#presence}

Last, presence: whether someone is online now. Maya opens Friday dinner and wants to see whether Theo is online, or when he was last seen.

> Think first: Maya opens Friday dinner. How does her app know who's online, without it costing more than the messages?

Theo rides home on a train, and his connection drops and returns every few minutes. If every contact hears of each change, each drop sends hundreds of updates. That's on top of heartbeats at {{heartbeat_qps}}, already the biggest rate in the system.

{{figure: rates@heartbeats}}

{{figure: train-ride@flood}}

So nobody is told. Presence becomes a key in a store, which Theo's heartbeats keep alive.

The key has a **time to live**: a life after which the store deletes it. Each heartbeat renews it, and {{key_life_seconds}} after the last one, it runs out. That's Theo going offline, and nothing has to spot it.

Each heartbeat also writes Theo's last-seen time, which never runs out. The presence store stamps it with its own clock, not a phone's.

Maya's app asks about the people on her screen: when she opens a chat, and every heartbeat while it's open. In a group, only members whose names show are looked up.

{{figure: train-ride@quiet}}

Isn't that polling, which step 2 turned down? Here it fits: every ask has an answer, only people on screen are asked about, and a few seconds late is fine for presence.

| Option | Verdict |
|---|---|
| Tell every contact of every change | Breaks: one flaky train ride sends hundreds of updates, again and again |
| Read the registry entry as "online" | Works at a cost: every open chat's reads land on the store delivery needs, and it keeps no last seen |
| A short-lived key, read only for the people on screen | Our pick |

Presence gets a store of its own so its reads never slow delivery. If we lose it, people look offline until their next heartbeat, and anyone already offline loses their last seen. Messages carry on.

Presence costs a second write per heartbeat, another {{heartbeat_qps}}. It can be out of date by up to {{presence_stale}}: the key's life, plus the wait until Maya's app asks again. That's roughly right, as asked.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Maya's message, end to end, on a normal day.

{{figure: flow-send}}

1. Maya's phone gives "Running late, start without me" its own id, keeps it on disk, and sends it to Gateway A.
2. Gateway A passes it to the owner of Friday dinner.
3. The owner checks the id is new, gives the message 57, saves it on a majority of copies, and bumps each member's chat list.
4. The owner acks Maya with 57 through Gateway A, and her phone shows it as sent.
5. The owner looks up Theo and Priya in the registry.
6. Priya is on Gateway B, which writes the message down her connection.
7. Theo has no entry, so the owner sends a push to his phone.
8. Priya's phone acks, and her cursor moves past 57. Maya sees it as delivered once Theo's phone acks too.

The second is Theo coming back.

{{figure: flow-return}}

1. Theo opens the app, and his phone connects through the load balancer to a gateway.
2. The gateway writes Theo into the registry.
3. Then it asks the chat service what Theo missed.
4. The chat service reads Theo's chat list, and sends each chat's latest number.
5. His phone finds three chats past what it holds, and gets everything after its own last number in each.
6. His phone ignores any number it holds, and acks its new cursors.
7. From now on, new messages reach him straight down his connection.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: what "sent" promises, one order, retries, and catching up. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how many, how big a group, what "sent" promises, history, devices |
| 10 | Steps 1 to 3: one table, an open connection, gateways |
| 10 | Steps 4 to 6: finding the gateway, offline people, saving before the ack |
| 15 | Steps 7 to 9: one order, retries, catching up |
| 5 | Steps 10 and 11: the reconnect storm and presence |

Don't open with arithmetic. Give the sizes from the scope, then do each sum where it decides something: asks against messages, connections against one server, the registry's load, and the storm.

Expect a push on one of these. Each is answered under Go deeper.

- A chat's owner dies. What number comes next, and can the old owner still write?
- What changes with a phone and a laptop?
- How would you add read receipts and typing?
- One group is far busier than the rest. What happens?
- What does end-to-end encryption change?
- What changes with several regions?

What each level should show:

{{levels}}

## Recap {#recap}

Each thing Maya's message met changed the design, and each fix lives somewhere on the final map.

1. One table kept history, stamped by one clock.
2. Millions of phones asking: one open connection the server sends down.
3. More connections than one server holds: gateways that only hold connections.
4. A recipient on another gateway: a registry from person to gateway.
5. A recipient offline: the store holds it, a push nudges the phone, and an ack shows delivery.
6. "Sent" must never be lost: save on a majority of copies, then ack, then deliver.
7. Clocks that disagree: one owner per chat gives each message its number.
8. A retry after a lost ack: the phone's own id for each message.
9. Time away: a chat list, and a cursor per chat.
10. Everyone back at once: random waits, and a cap per gateway.
11. Presence: a key with a short life, read only for who's on screen.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### A chat changes owner {#owner-change}

Owners die and servers are added, so chats move. The danger is an old owner that was only slow. It wakes, still thinks it owns Friday dinner, and saves 58. "Only if the number is free" can't help: if the old owner saves first, the rightful one is refused.

So the coordination service leases each chat to one server for a few seconds at a time. Each new lease comes with a **fencing token**: a number that grows each time the chat changes owner. The old owner held 6; the new one gets 7.

{{figure: owner-change}}

The new owner first writes its token to the store, which then refuses any write for the chat with a smaller one. Only then does it read the highest saved number, 57, and hand out 58. The old owner, refused, checks its lease, finds it gone, and stops. Anything it never saved was never acked, so the sender retries it.

To close the gap from step 6, the store indexes when each chat was last written. The new owner lists its chats written in the last few minutes, and sends each member what's past their cursor. A phone that still sees a skip, 56 then 58, asks for 57; told "no such number", it moves on.

A plain hash moves most chats whenever the server list changes. Consistent hashing, which places servers and chats around a ring, moves few.

### A phone and a laptop {#devices}

Say Theo also uses a laptop. Each device gets its own cursor and its own registry entry, so the registry maps Theo to every gateway holding one of his devices.

{{figure: two-devices}}

Each device gets every message, even one Theo sent from his other device, and catches up from its own cursor.

"Delivered" can stay per person: it counts once any of Theo's devices has acked.

### Read receipts and typing {#receipts}

Both are events, small notices that something happened, and both may be lost. Neither takes a message's careful path.

Typing is never stored. The owner passes it to whoever is online in the chat, and a lost one only means nobody sees the dots.

Read is a second cursor per person per chat: the last number Theo has seen on screen. It only moves forward, so a late update can't move it back, and it's written in batches. Maya sees "read" once every recipient's read cursor passes her message.

### One very busy group {#busy-group}

Every message of a chat passes through its owner. For a group of {{max_group}}, that's fine: even a lively group sends a few messages a second, and one chat server takes thousands.

A runaway group, such as a bot posting all day, can still slow the other chats on its owner. The coordination service can pin a busy chat to a server of its own, and we cap how fast one group may send. Past the cap, the sender's phone shows "slow down", and nothing is lost.

Groups of thousands would change more. Each message would bump thousands of chat lists, and a count of who's online would need sampling. That's a different product: a channel.

### End-to-end encryption {#encryption}

With end-to-end encryption, each phone locks the text with keys that only the chat's members hold. The server stores and relays text it can't read.

Numbers, ids, cursors and delivery still work, since none read the text. Server search stops, and a new phone can't load history unless the keys move with it. A push can't show the text unless the phone unlocks it.

### Several regions {#regions}

A region is a group of data centres in one part of the world. Put gateways near the phones in every region, so connecting is quick. Each chat's owner and log live in one region, often where most members are.

A message from Maya in one region to Priya in another crosses twice: to the owner's region, then on to Priya's gateway.

The cost is the trip between regions, tens of milliseconds, on every message of a chat whose owner is far away. If a region is lost, its chats wait for new owners elsewhere. Copies in another region keep every acked message only if the ack waits for a remote copy, which adds that trip to every send.
