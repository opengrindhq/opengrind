## The question {#question}

A chat app shows a small number beside each chat: how many messages you haven't read. The same numbers add up to a total on the app's icon. Design the system that keeps those numbers right.

{{figure: question}}

We'll follow one person, Maya, through one afternoon. She has two phones, a personal one and a work one, and she's in a small group called Hiking Club. Ravi writes most of its messages.

{{figure: chat-list}}

{{fig:chat-list}} shows where she starts. Hiking Club has 5 unread messages, and her icon says 8. Building Notices is muted, so it keeps its own number but doesn't add to the icon.

Here's one problem to keep in mind. Maya opens Hiking Club, and her phone shows all 5 messages and tells the server to clear the badge. But just before that reaches the server, Ravi sends one more. What should the badge say now? Step 3 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Is there already a chat system that saves and delivers messages? | Yes. You own the badges. You may change how it saves a message, if you need to. |
| What counts as reading a chat? | Opening it. Everything up to the newest message the app had is read, and so is anything that appears while it stays open. |
| Does replying from the lock screen count as reading? | No, the chat wasn't open. But her own message must not raise her own badge. |
| What does the icon show? | All her unread messages added up, leaving out muted chats. |
| How high must a badge be exact? | Up to 99 in each chat. Past that, "99+" is fine, and it adds 99 to the icon. |
| How fast must a badge change? | About two seconds when the app is open. A closed app's icon can take ten. |

So we're building three things. A message raises the count for everyone in the chat except its sender. Opening a chat clears it on all of a person's phones, without hiding a message they never saw. And the icon shows the total, even when the app is closed.

The biggest groups have {{group_members}}, and a busy one gets {{group_rate}}. A badge may be a moment late. But it must always come right by itself, with nobody fixing it.

We're not building the delivery of the messages. Nor the words or the sound of a notification. And we don't show the sender who has read a message.

## The numbers that matter {#numbers}

Two numbers decide this design. Both are worked out from our own assumptions.

- Giving every member of one busy group a new number at every message is {{member_updates}}. So a message must cost neither a write nor a count for each member.
- Opening the app needs the newest message number of every chat on the list. At the evening peak that's {{list_lookups}}, so those numbers are kept in memory.

{{all-numbers}}

## Step 1: Keep a count for each person and chat {#one-counter}

Maya's chat list shows a number beside each chat. Start with the simplest thing that can fill it in.

> Think first: What's the simplest thing to store so each chat can show its unread number?

Keep a table with one row for each person and chat, and a count in each row. The chat service is the server that saves messages. When Ravi writes in Hiking Club, it saves his message, then adds one to every member's row except his. When Maya opens the chat, her row goes back to zero.

```sql
-- Ravi writes in Hiking Club
UPDATE counts SET unread = unread + 1
WHERE chat = 'Hiking Club' AND person <> 'Ravi';

-- Maya opens Hiking Club
UPDATE counts SET unread = 0
WHERE chat = 'Hiking Club' AND person = 'Maya';
```

{{figure: count-table}}

{{fig:count-table}} shows four of the rows. Sana, who is in the group too, goes up with Maya. Ravi's own row doesn't move.

The icon is the sum of her rows, leaving out the muted chats. A single total for each person wouldn't do: opening Hiking Club must clear only Hiking Club.

One message has become a write for every member. That's called **fan-out**: one thing going in, and one for each member coming out. In a group of eight, it costs nothing worth counting.

The table is right. But Maya's phone only learns the number when it asks.

## Step 2: Raise the badge while the app is open {#live-badge}

The badge must go up when a message arrives, and Maya isn't pressing anything.

> Think first: Ravi's message is saved and Maya's count is now 5. How does her open app find out?

The app could ask every second or two, but nearly every answer would be "nothing new". So let the server speak first. An open app keeps one connection to us, a **WebSocket**: a connection that stays open both ways, so the server can send at any moment. The connections get servers of their own, called gateways, which only hold them and pass things along.

{{figure: kept-open}}

When a phone connects, its gateway writes that down in a small table, Connections: this phone is on this gateway. It takes the row out when the phone leaves. After the chat service raises Maya's count, it looks her phones up there. It sends the new number to those gateways, and they pass it down, as {{fig:kept-open}} shows.

A phone with no connection hears nothing. Step 10 comes back to closed apps.

## Step 3: Clear what she saw, not everything {#read-position}

Maya's badge says 5. She opens Hiking Club, her phone shows everything up to message 45, and it sends "clear". Just before that arrives, Ravi's message 46 is saved. The count goes to 6, and then the clear sets it to 0.

Her badge will never tell her about 46.

> Think first: Maya's phone showed up to 45, and 46 arrived just before the clear did. What should her phone send, so that 46 still counts?

"Clear" says nothing about what she saw. So have the phone say it: "read up to 45", the newest message it showed.

{{figure: clear-race}}

Each message in a chat already has a number, and a later message has a higher one. We save one number for each person and chat: her **read position**, the newest message she has seen. It's also called a read cursor.

Whatever comes after it is unread, which here is message 46. So the badge says 1.

| Option | Verdict |
|---|---|
| Set the count to zero | Breaks: it wipes out 46, which she never saw |
| Take away the 5 that were shown | Breaks: if both her phones open the chat, 5 comes off twice, and 46 is hidden again |
| Save the last message that was shown | Our pick |

The table of counts can go. Her badge is now a question we ask of the messages:

```sql
-- Maya has read up to 45: how many after it?
SELECT count(*) FROM (
  SELECT 1 FROM messages
  WHERE chat = 'Hiking Club' AND number > 45
    AND sender <> 'Maya' AND NOT deleted
  LIMIT 100) AS unseen;
```

It stops at 100, because the badge says "99+" from there on.

A small new service, the badge service, takes the phones' reports, saves the positions and runs this count. While a chat stays open, the phone keeps reporting as messages appear. It sends one report every {{report_gap}} at most, and a last one when she leaves.

This has a price. To raise open badges, the chat service now asks for a fresh count for every member with the app open, at every message. It used to be a write for each. Now it's a query.

## Step 4: Two phones, one reader {#forward-only}

Maya has two phones, and both of them report. Earlier, she opened Hiking Club on her work phone when the newest message was 43. The phone lost signal before its report got out.

Since then she has read up to 45 on her personal phone. Now the work phone finds signal, and its old report arrives: "read up to 43".

> Think first: Maya's position is 45. Her work phone comes back and reports 43. What should we save?

If the last report to arrive wins, her position goes back to 43. Messages 44 and 45 are unread again, though she read them both.

The phones' clocks can't settle it. Two clocks disagree, and reading later doesn't mean having read further.

So a position only moves forward. The badge service keeps the larger of the two numbers:

```sql
UPDATE positions SET read_to = GREATEST(read_to, 43)
WHERE person = 'Maya' AND chat = 'Hiking Club';
```

{{figure: late-report}}

It's one statement, so two reports at once can't both act on an old value. The late 43 changes nothing.

Neither does a report that arrives twice. It's **idempotent**: safe to repeat, because doing it again changes nothing. So a phone that doesn't hear back sends its report again.

One check goes with this. A report past the chat's newest message is refused. A position that got too high, through a bug in an app, could never come back down, and would hide every message up to it.

The cost is that nothing can move a position back, not even Maya. "Mark as unread" needs a way of its own, in Go deeper. And each message still sets off a count for every member.

## Step 5: Make a busy group cost one write {#busy-group}

It's race day, and Maya's other group, City Runners, is busy. It has {{group_members}} and gets {{group_rate}}. If everyone has the app open, that's {{member_updates}} to work out, from one chat.

> Think first: {{group_members}}, {{group_rate}}. Which part of everyone's badge is the same for all of them?

Today each of those is a query that counts up to 100 messages. Going back to the counters of step 1 turns each one into a write instead, as {{fig:group-writes}} shows. Our database is spread over many machines. One of them takes about {{db_writes}}, so this one chat would fill {{counter_machines}}. And a crash halfway would leave some members raised twice, or not at all.

{{figure: group-writes}}

But look at what a badge is made of. One half is how far each person has read, and we already save that. The other half is how far the chat has got, and that's the same for everybody.

So save the second half once, in the chat's own row. Each message takes the next number, and there are no gaps. That's a **sequence number**: it goes up by exactly one with each message in the chat. Then unread is a subtraction, and nobody counts messages. With a gap, the subtraction would count a message that doesn't exist.

{{figure: strip@busy-group}}

The number and the message are saved in one transaction, which means both happen or neither does:

```sql
-- Ravi's message, in one transaction
UPDATE chats SET newest = newest + 1
WHERE chat = 'Hiking Club' RETURNING newest;   -- 46
INSERT INTO messages (chat, number, id, sender, text)
VALUES ('Hiking Club', 46, :id, 'Ravi', :text);
```

A save that fails uses up no number. And the phone gives each message an id of its own. If it sends one twice, the database refuses the second insert, the number goes back, and we answer with the number the message already has.

Telling people gets cheaper too. The chat service sends one live note to the chat's channel: "newest is 46". A channel passes each note to everyone listening to it: here, the gateways that hold a member's phone. The phone knows its own position, and does the subtraction.

Messages can reach a phone out of order too. If it has 46 and 48, the missing number tells it to fetch 47. Until 47 is there, it reports only "read up to 46".

The cost is that a chat's messages are saved one at a time, since each one needs the next number. At {{group_rate}} that's no strain. And a badge now needs two numbers, kept in two places.

But subtraction counts every number after hers, and some of those shouldn't count.

## Step 6: Leave out her own and deleted messages {#skip-some}

Maya sees Ravi's 46 on her lock screen and replies from there, without opening the chat. Her reply becomes message 47. Now 47 minus 45 is 2, and one of the two is her own.

Then Ravi deletes 46. There's nothing left for her to read, but the subtraction still says 2. The counting query left both out, and subtraction can't.

> Think first: Maya replies from her lock screen while 46 is still unread. Her reply is 47. What does her badge say, and what should it say?

One tempting fix is to move her position to her own message. But she never opened the chat, and it would jump over 46 while that was still there to read.

Instead, keep the numbers that shouldn't count, and take them away:

- The chat's row gets a short list of deleted numbers. It's the same for everyone.
- Maya's row gets a list of her own messages past her position.

{{figure: strip@skip-some}}

Take away 47, which is hers, and 46, which is gone. Nothing is left, and the badge clears. A number on both lists is taken away once.

The live note now carries the chat's whole row: the newest number, and the deleted ones. A delete sends a note too, so open badges go down.

Both lists stay short. A number leaves Maya's list once her position passes it. The chat's list keeps only recent numbers, and "When many messages are left out", under Go deeper, says why that's enough.

Her own list is a second write, made by the badge service after the message is saved. A crash can fall between the two.

So her phone isn't told "sent" until both are done. If it hears nothing, it sends the message again. The id shows that 47 is already saved, and the second write is made again. Adding 47 to a list twice changes nothing.

Sending a message now costs two writes, one for the chat and one for the sender. It's still none for the other members.

The chat's note is the same for every member, so it can't carry Maya's own numbers. Nothing sends her own row to her other phone yet. So her work phone can't know that 47 is hers, or that she has read further.

## Step 7: Clear the badge on her other phone {#every-phone}

Ravi writes message 48. Maya reads it on her personal phone and leaves the chat. Her work phone is open too, and it still shows a badge.

So we tell the work phone. Suppose we send the new count, 0. At the same moment 49 arrives, and another note says the count is 1. The two notes travel separately, and can arrive in either order.

> Think first: Two updates are on their way to the work phone, one from a read and one from a new message. They may arrive in either order. What should they say?

If the 1 lands first and the 0 second, the work phone ends on 0. Message 49 is hidden. Sending "add one" and "clear" is no better: a lost or repeated "add one" makes the badge wrong for good.

{{figure: crossing}}

So never send a count. Send what we saved, and let the phone do the sum.

- When Maya's row changes, the badge service looks up her connected phones and sends them the row: "read up to 48", and her own numbers past it.
- The chat's note is the chat's row, as in step 6: "newest is 49", and the deleted numbers.

A phone merges whatever it hears with what it already has. It keeps the larger of two numbers, and joins two lists. In {{fig:crossing}}, either order ends with 49 and 48, and the badge says 1.

It's the rule from step 4, now on the phone: a repeated note changes nothing, and a late one can't undo a newer one. Muting can go either way, so it takes one thing more, under Go deeper.

The phone now does the sum, so every version of the app has to do it the same way. And if the chat's note about Maya's own reply gets there before her row does, the work phone shows one too many until the row lands.

All this works while the notes arrive. A phone in a tunnel gets none.

## Step 8: Come right after a missed update {#catch-up}

The work phone goes into a tunnel. Messages 50 and 51 arrive, and nothing reaches it. When it comes out, its badge still says 1. It should say 3.

> Think first: The work phone missed two notes in a tunnel. What does it need when it comes back?

Waiting for the next message could take days in a quiet chat. We could keep the missed notes and play them back. But only the last number matters.

So store nothing. When the app opens or reconnects, it asks for everything as it stands now: a **snapshot**. For each of her chats, that's the newest number, how far she has read, and the numbers to leave out.

{{figure: tunnel}}

The order matters. The phone first connects, so live notes start to arrive, and then asks for the list. Done the other way round, a note sent in between would be missed. One that lands while the list loads does no harm, because the phone merges them.

It also sends its own positions along with the question. If she read something in the tunnel, the server learns it now.

A note can be lost on a healthy connection too. So an open app asks again every {{recheck_min}}. However a note went missing, an open badge is put right by then.

The cost is a whole list each time. And now every open and every reconnect reads the newest number of every chat she's in.

## Step 9: Load the whole chat list in one go {#whole-list}

At the evening peak, apps that open, reconnect or ask again add up to {{list_loads}}. Each load needs the newest number of about {{chats_per_person}}, and those chats sit on many different database machines.

> Think first: Maya opens the app, and her list needs two numbers for each of her chats. Where should each kind live, so that one load is quick?

That comes to {{list_lookups}}. One database machine answers about {{db_reads}}, so it would take {{list_machines}}, running flat out, just to answer with one small number each time.

One half is easy. Positions are split by person: all of Maya's rows sit together on one machine, and a load reads them in one go.

The newest numbers can't sit with her. If they did, every message would write to every member's rows again. So they stay split by chat. But they're tiny, and they can live in memory.

{{figure: list-read}}

A **cache** is a fast store in memory that holds copies of what's read most, such as Redis. It keeps a copy of each chat's row: the newest number, and the deleted ones. The badge service asks for all of Maya's chats at once, with one request to each cache machine that has some. The load is as slow as the slowest of them.

| Option | Verdict |
|---|---|
| Read from copies of the chat database | Works at a cost: that many more machines, for one small number |
| Write the newest number into each member's row | Works at a cost: fine for small chats, but a write per member in a big one |
| Keep the newest numbers in memory | Our pick |

The chat service updates the cache right after each save or delete. The cache merges as the phones do, in one atomic step, which means nothing else can happen in the middle. So an old value can't replace a newer one. If a chat isn't there, the badge service reads its row from the database and puts it back.

What if the chat service crashes after the save, before it updates the cache? The sender hears nothing, so their phone sends again, and the update is made then. But suppose the sender's phone dies too. Then the copy stays one behind until the chat's next message.

So a copy lives for at most {{cache_ttl}}. With the wait until the app asks again, an open badge can be too low for {{stale_max}} at worst, in a chat where nobody else writes. It takes two failures at once.

One check from step 4 needs care. A report past the newest number in the cache may be true, if the copy is behind. Refusing it would bring back messages she has read. So the badge service looks at the chat's own row first.

Every open app is now right. A closed one has no connection, and can't subtract.

## Step 10: Change the icon when the app is closed {#closed-app}

Both of Maya's apps are closed, and her icon says 6. Then message 52 arrives in Hiking Club. The icon must go to 7, but no code of ours is running on her phone.

> Think first: Maya's apps are closed, so nothing on her phone can subtract. Who works out the number on the icon, and when?

The only way in is a **push notification**: a small message sent through the phone maker's own service, which reaches a phone with the app closed. It sets the icon's number, so it must carry the finished total.

A push worker, a server for this one job, does what the app would do. It asks the badge service for Maya's whole list, subtracts chat by chat, skips the muted chats, and adds up.

{{figure: icon-sum}}

Where does the total go? Connections can't name a closed phone, because it only holds open ones. So we keep one more table, Devices. It has every phone Maya is signed in on, with its push address, which the phone maker gives to the app. The app saves it at sign-in.

Her closed phones are the ones in Devices that aren't in Connections. The badge service hands those over with her list, and the worker sends each one the total. An open app has the whole list, so it sets its own icon. Reading works the same way in the other direction: when Maya reads on one phone, the closed one is sent a lower total.

| Option | Verdict |
|---|---|
| Keep a running total for each person | Breaks: it's the counter of step 1 again, and every missed or doubled step leaves it wrong for good |
| Send "add one" | Breaks: the icon takes a number, not a change |
| Work the total out when we send it | Our pick |

A push carries a count, and step 7 showed what two counts can do when they cross. So each person belongs to one push worker, which works out and sends her totals one at a time. We also ask the phone maker to let a newer push replace one still waiting for the same phone.

The phone maker may still delay or drop a push. Or the total is too low, because the copy in memory was behind, or the chat service crashed before asking for one. A closed app never asks again. So its icon stays wrong until her next total, or until she opens the app.

A phone can also vanish without a goodbye, when its battery dies or the signal goes. It looks open until its gateway has heard nothing for {{gone_after}}. Then the gateway removes it from Connections, and the badge service asks for a total for it.

A gateway can die too, and then nobody removes its rows. So each gateway keeps an entry of its own in Connections, which runs out after {{gone_after}} unless the gateway renews it. When one runs out, the badge service removes that gateway's rows and asks for the same totals. Either way, those icons are later than the ten seconds we promised.

Each total costs a whole list read, and one message needs a total for every member whose app is closed.

## Step 11: Send one total for a burst {#wait-and-send}

It's race day in City Runners again, and this time everyone's app is closed. Working out a total for each member at each message takes {{burst_lookups}}. One group would ask as much of the cache as the whole evening peak, {{list_lookups}}.

> Think first: City Runners gets {{group_rate}}, and nearly every app is closed. Does each message need its own total for each member?

Nobody needs to see the icon pass through every number. Folding many updates into one is called **coalescing**.

The first message in a quiet chat is handled at once, so one message from Mum isn't held back. After that, the chat waits {{push_wait_s}}. At the end of the wait, one job works out one total for each member.

{{figure: burst}}

By then {{burst_messages}} have arrived, the first among them. Maya's icon goes from 7 to 8, and then straight to 57. The messages in between cost nothing extra, because a total is worked out fresh and never added to.

For City Runners, that's {{calm_totals}}, where a total for each message would be fifty times as many.

The waiting chats sit in a small saved list, with one entry for each chat. This is how an entry works:

1. A message or a delete marks its chat's entry as changed. If there's no entry, it adds one that's due now.
2. A worker takes an entry that's due, clears the mark, and has the totals worked out.
3. The entry then waits. If the mark is still clear at the end, the worker deletes the entry. If not, it goes round again.

Checking the mark and deleting the entry is one atomic step. Otherwise a message could mark an entry just as it's deleted, and get no total.

A job is cut into parts, one for each push worker, with the people who belong to it. So Maya's totals still come from one worker, and Mum's message waits behind a part of City Runners at most.

Maya's own reading goes on the same list, as an entry with her name on it. So scrolling through a chat sends the closed phone one or two lower totals, not one for each report.

A worker may die halfway. So it holds its people, and each entry it takes, on a lease: a claim that runs out after {{lease_s}} unless it's renewed. Then another worker takes over, and works those totals out again. Those icons miss the ten seconds we promised. We accept that when a machine fails.

A worker may also be stuck rather than dead, and wake up holding an old total. So it checks its lease right before each send, and stops if it has run out. It can still freeze between the check and the send. Then the old total may land last, and the icon is wrong until the next one.

Otherwise, an icon in a busy chat is up to {{push_wait_s}} behind, plus the push's own trip.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Four short flows run through it. Take a normal moment: Maya's personal phone is open, and her work phone is closed. Ravi writes message 53.

{{figure: flow-message}}

The live note then takes a few short hops. Even in a busy chat, where a gateway may hold notes for {{note_hold}}, we plan on {{live_total}} from message to badge. We promised two.

{{figure: flow-open}}

Her work phone is closed, so its icon takes the slower way. In a busy chat the longest wait comes first, and we plan on {{icon_total}} in all. We promised ten.

{{figure: flow-icon}}

Then Maya opens the chat on her personal phone.

{{figure: flow-read}}

Here's what each part keeps.

{{figure: stores}}

Chats' rows, positions, devices and the waiting list must survive a restart. The newest numbers in memory can be read again from the chats' rows, and Connections fills up as phones connect again.

## In the interview {#interview}

Most of this question is one idea: save positions, not counts. Get to it early. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what counts as reading, her own messages, muted chats, how fast |
| 7 | Steps 1 and 2: a table of counts, and a live badge |
| 15 | Steps 3 to 6: the clear that hides a message, two phones, one write for a busy group, what to leave out |
| 10 | Steps 7 to 9: her other phone, a missed update, loading the list |
| 8 | Steps 10 and 11: the closed app's icon, and a burst |

It's fine to start with a counter. Break it yourself before the interviewer does.

Expect a push on "mark as unread", a lost machine, a badge for @mentions, or how you'd know a badge is wrong. Each is answered under Go deeper.

What each level should show:

{{levels}}

## Recap {#recap}

We started with a counter, and tried each thing it does on one small chat.

1. A clear hid a message: save how far she read.
2. A late report: keep the larger number.
3. A group of thousands: number the messages, and subtract.
4. Her own and deleted messages: two short lists to leave out.
5. Two phones, or a missed note: send what's saved, and let the phone merge.
6. A closed app: work out its total for it, once for each burst.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

Read these once the core makes sense.

### Mark as unread {#mark-unread}

Maya reads message 52, then marks the chat as unread so she'll come back to it. Her position must go back to 51. But positions only go forward, and an old report saying "read up to 52" may still be on its way.

Give each position a turn number. Marking as unread starts a new turn, and the new position is saved with it. Every report says which turn it was made in. A higher turn always wins, and within one turn the larger position wins, as before.

{{figure: mark-unread-turns}}

The old report belongs to the turn that ended, so it's refused. Both phones compare the same way, so they agree with the server. The request itself names the turn it ends. So a second copy of it finds that turn already over.

One detail is easy to miss. When her position goes back, her own messages after it are no longer on her list. So the badge service reads the messages after the new position, and puts hers back.

### When many messages are left out {#long-lists}

A spammer posts hundreds of messages in City Runners, and someone deletes them all. The chat's deleted list would grow, and every note carries it.

Numbers in a row are stored as one range, and the list only covers the chat's last {{kept_numbers}}.

A badge stops at 99, so that's enough. If Maya is fewer than that behind, every deletion that matters to her is on the list. If she's further behind, take the kept part, leave out what's deleted or hers, and see what's left. With 100 or more, she gets "99+".

With fewer, nearly everything recent was deleted, and the list can't tell. Then the phone asks the badge service, which runs the counting query from step 3. It's rare.

Notices such as "Ravi joined" aren't messages anyone must read. They get no number, so nothing has to leave them out.

### Joining, leaving and muting {#join-leave}

A new member of City Runners shouldn't find years of history unread. So her position starts at the chat's newest number at that moment.

When she leaves, her row is marked as left, and her phones are told. A phone that missed it finds the chat gone from its next list, and drops the badge. Her gateways stop listening to the chat's channel, unless another member is connected there.

Muting is a mark in her row too. When she changes it, a new total goes to her closed phones.

Both marks can go back and forth, so "keep the larger" can't merge them. A late note could mute a chat she has just unmuted. So the marks get a turn number of their own, one higher at each change, and the higher turn wins.

### When a database machine is lost {#lost-machine}

Each database machine has a copy that takes over if it's lost. If the copy is filled a moment later, the last few writes are gone.

Losing a few positions is mild. Some messages Maya read are unread again, until her phone next sends its own position.

Losing a message's number is worse. Suppose 47 was saved and announced, and the machine was lost before its copy heard. The copy's newest number is 46, so the next message becomes 47 again.

{{figure: reused-number}}

Maya's phone has already read up to 47, so it treats the new one as read. Her badge never tells her about it.

So a message counts as saved only when a second machine has it too. With one copy, a slow copy would hold up every send. So chats get two copies, and we wait for whichever answers first. If both are down, sends stop. We choose a late message over a hidden one, and whichever copy is further ahead takes over. Positions can skip the wait, since losing one hides nothing.

### When a cache or a gateway is lost {#lost-cache}

A cache machine dies at the evening peak. It was answering {{lost_share}}, and one database machine answers about {{db_reads}}. Sent to the databases all at once, those lookups would slow down sending messages too.

So each cache machine has a standby, a second one with the same copies. It may be a moment behind, so a few badges load too low. The chat's next message puts them right, or the end of the copy's life.

If the standby is gone too, we fill the cache again from the databases. Many people ask about City Runners at once, but only one request goes to the database, and the rest wait for its answer. That's called **single flight**.

Meanwhile, a phone that can't load its list keeps showing the last badges it had. It never shows zero for "I don't know".

Now lose a gateway instead, with {{gateway_phones}} on it. If they all came back in one second, their lists alone would be about twice the evening peak. So each phone first waits a random time, up to {{reconnect_spread}}. That makes {{storm_loads}}, small beside the {{list_loads}} we already plan for.

Most are back before the gateway's entry runs out. Only rows that still name it are removed, and only those people are sent a total. If the gateway was merely stuck, it finds its entry gone and drops its connections.

### Sizing the fleet {#fleet}

At the peak, saving positions and people's own numbers takes {{position_writes}}. We run each machine half full, so that one can fail and the rest still cope. That's {{position_machines}} for positions. Each list and each total also reads a person's rows there, about {{reads_each}} on each machine. They lie side by side, about {{chats_per_person}} at a time, so that should fit, but it's the first thing we'd measure.

The cache answers two kinds of question. People loading their lists need {{list_lookups}}. Totals for closed apps need {{total_lookups}}, which is more. Together, at half full, they take {{cache_machines}}. Every machine here also has a standby, so the real count is double.

The totals are an average day's. A burst that goes on sends each member {{totals_a_minute}}, and a phone maker may hold back a phone that gets so many. So after a minute or so the chat's wait grows, and its icons fall further behind than we promised.

A busy chat also costs the gateways, since each message goes down every connected member's connection. But phones merge notes, so gateways can too. A gateway holds a busy chat's notes for up to {{note_hold}}, merges them, and sends one. City Runners then takes {{held_notes}} at most, however fast people write.

One change would save most of the lookups. In small chats, we could copy the newest number into each member's row: a few more writes for a message, and no lookup when a list loads. But then there are two ways to do everything, so we'd add it only once the cache costs too much.

### A separate badge for @mentions {#mentions}

Maya wants to know if an unread message names her. That's one more list. When a message names Maya, the badge service adds its number to a list in her row: numbers where she's mentioned. Only the people named get a write, and that's usually one or two.

Her mention badge is how many of those numbers are past her position and not deleted. Opening the chat moves the position, and clears both badges at once.

"@everyone" would be a write for every member. So its number goes on the chat's row instead, once, like a deleted number. Each phone adds it to its own count.

### How we'd know a badge is wrong {#wrong-badge}

People don't report a wrong badge, they stop trusting it. So a small share of phones send the badges they're showing, with the two numbers behind them.

A slow job picks some of these, runs the counting query from step 3, and compares. If the two numbers are old, a note was lost. If they're right and the badge isn't, the app's subtraction is wrong.

We also watch a few signs as they happen:

- How long a note takes from the save to the phone, at the slow end.
- How old the oldest entry on the waiting list is.
- How many pushes the phone maker refuses.
- How many reports are past the chat's newest message. There should be none, and a rise points at a bug in an app, or at a lost message number.
