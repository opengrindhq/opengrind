## The question {#question}

A shopping app has a search box. When you open it, it shows what you searched for last, so you can tap instead of type. You can clear that history, or pause it.

{{figure: question}}

We'll follow one person, Nora. She has the app on her phone. She's also signed in on the family laptop, which her partner Theo uses too.

One evening she searches for a telescope: a surprise for Theo. Then she sees "telescope" on the laptop, and clears her history. A little later, it's back. Where did it come from? Step 9 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What does the list show? | The last ten different searches, newest first. As someone types, the older ones that match. |
| Should her phone and her laptop show the same list? | Yes, wherever she's signed in. Someone signed out gets a list on that device only. |
| What if two people share a signed-in device? | It's one account. The family laptop is signed in as Nora, so what Theo types there goes on her list. |
| How fast should the box open? | Usually it should feel instant. A short wait now and then is fine. |
| After a clear, how soon must her other devices stop showing the old searches? | Within a minute, on any device that's online. And they must never come back. |
| What does pausing mean? | Once she sees "Paused", nothing she searches is saved to her history, from any device, until she turns it back on. The searches from before stay. |
| What if we lose a search? | That's fine if it's rare. Losing a clear isn't. |

So we save each search and show the latest, keep the same list on all of an account's devices, and let a person clear it or pause it. Searching itself never waits for this, and never fails because of it.

We're not building the search results, suggestions made from other people's searches, ads, or a full history of everything a person ever searched.

## The numbers that matter {#numbers}

Four numbers decide something later. The sizes are our assumptions.

- **{{peak_saves}}** to save at the busiest time. One database can't take them all, so step 5 splits the lists across servers.
- **{{slow_open}}** to ask our server for the list on a slow connection. That doesn't feel instant, so step 4 keeps a copy on each device.
- **{{all_lists}}** for every person's list. It fits easily on disk. In memory it would cost far more, for no gain anyone sees.
- **{{clear_within}}** for a clear to reach every device that's online. Step 11 uses it to decide how old a list may be and still be shown.

{{all-numbers}}

## Step 1: Keep the list on the phone {#on-phone}

When Nora opens the search box, it should show what she searched for last. Start with the simplest design that does that.

> Think first: What's the simplest way to show Nora her last searches when she opens the box?

Keep a small list on the phone itself. Every app has **local storage**: space on the device for its own data, which is still there after the app is closed. When Nora presses Search, the app adds her words at the top of the list. When she opens the box, it shows the top ten.

{{figure: phone-list}}

No server takes part. So the box opens at once, and the list never leaves her phone.

When exactly does a search go on the list? When she presses Search, or taps a suggestion. Not on each letter. If we saved as she typed, the list would fill with "t", "te" and "tel", and she searched for none of those.

The cost is that the list lives on one phone. If she loses the phone or removes the app, it's gone.

There's also a small flaw. She searches for the same few things often, and each time adds another row.

## Step 2: Show each search once {#once-each}

Nora searches for "desk lamp", then "rain jacket", then "desk lamp" again. The list now says desk lamp twice. She only sees ten rows, and repeats crowd out her other searches.

> Think first: Nora searches "desk lamp" a second time. What should happen to her list?

One small rule fixes it, and it runs on every search:

1. If the search is already on the list, take it out.
2. Put it at the top.
3. If the list is now longer than {{kept}}, drop the last one.

{{figure: move-to-top}}

So the one that falls off is the one she hasn't searched for the longest. Dropping that one is called **least recently used**, or LRU.

"Desk Lamp" and "desk lamp " count as the same search. We compare them in small letters with the extra spaces removed, and show the words as she last typed them.

Why keep {{kept}} when we show ten? She types "la", and the app looks through the whole list and brings back "desk lamp", even if it's thirtieth. And when she removes a row, another one takes its place.

| Option | Verdict |
|---|---|
| Keep every search, and leave out repeats when the box opens | Works at a cost: the list grows for ever, and so does the work of finding ten different ones |
| Keep exactly the ten we show | Works at a cost: there's nothing older to match as she types |
| Move a repeat to the top, and keep the newest {{kept}} | Our pick |

We forget how often she searched for something, and anything past the end of the list. This feature needs neither.

Now Nora sits down at the family laptop and opens the box. It's empty.

## Step 3: Share the list with her laptop {#on-server}

Her phone knows about the desk lamp. Her laptop doesn't, and the two never talk to each other.

> Think first: The laptop's box is empty, though Nora searched on her phone all day. Where should her list live?

It can't go straight from the phone to the laptop, because the laptop is often closed when she searches. So the list moves to a place both can always reach: a small list service, with a database behind it that we'll call the list store.

{{figure: share-path}}

The list on the server is now the **source of truth**: the copy that counts when two copies disagree.

In {{fig:share-path}}, the phone sends two messages, side by side.

| Option | Verdict |
|---|---|
| The search service saves the words, then sends the results | Works at a cost: one message fewer, but a slow save now slows every search |
| The app sends the save beside the search | Our pick: searching works even when the list service is down, and the app learns whether the save worked |

How does the service know whose list to send? From her sign-in, which the app sends with every request and nobody can make up. It never takes a user id from the message itself. If it did, anyone could put in another person's id and read their searches.

The cost is a second small message for each search. And opening the box used to be instant. Now it takes a trip to our server.

## Step 4: Open the box without waiting {#paint-first}

On a slow connection, the box now stays empty for {{slow_open}}. To feel instant, it has to fill within {{instant}}.

> Think first: The box now takes {{slow_open}} to fill on a slow connection. Would a cache in front of our database fix it?

A cache is a fast store in memory that keeps answers ready. Before adding one, split the wait into its parts.

{{figure: open-time}}

Nearly all of it is the network. The database is only {{store_time}}, so a cache could save that much and no more. Nothing we add on our side can fix this. The list must already be on the device when she opens the box.

So the app keeps a copy of the last list the server sent. When the box opens, it does two things at once. It shows the copy, and it asks the server. If the answer is different, the app changes the rows.

{{figure: copy-then-check}}

This is called **stale-while-revalidate**: show the copy you have, and fetch the new one behind it. The app also asks whenever it comes to the front of the screen. So the copy is usually right before she touches the box.

| Option | Verdict |
|---|---|
| Put a cache, such as Redis, in front of the database | Breaks: it saves at most {{store_time}}, and the rest is the network |
| Send every change to every device over an open connection | Works at a cost: the copy is always fresh, but we hold a connection for every open app, for a box that is usually closed |
| Show the device's copy, and ask the server behind it | Our pick |

The cost is that the box can show an old list for a moment. A search made on the laptop appears on her phone a moment after the box opens. Rows can move just as she reaches for one, so the app never changes them under her finger.

That's one person's list, done well. But everyone searches in the evening.

## Step 5: Take every search at the busiest time {#one-record}

In the evening, {{peak_saves}} need saving. One database takes about {{db_writes}}.

> Think first: We must save {{peak_saves}}, and one database takes about {{db_writes}}. How should we store and split the lists?

{{figure: save-load}}

No request ever needs two people's lists. So split the lists over many servers by user id. Each server takes a share of the saves, and all of Nora's list is in one place.

The user id is the **partition key**: the value that decides which server holds a record. It's a good one here, because one person only searches so fast. Splitting by the words searched would spread Nora's list over many servers, and make "desk lamp" one very busy spot.

A key-value store does the splitting for us. You give it a key, and it finds the server that holds what's stored under it. DynamoDB is one example.

What should we store under Nora's key?

{{figure: rows-or-record}}

| Option | Verdict |
|---|---|
| Rows, one per search | Works at a cost: it holds the load, but one save changes up to three rows, and they must change together |
| Every list in memory, as in Redis | Works at a cost: {{all_lists}} of memory, and more for spare copies, to save milliseconds that the device's copy already hides |
| One record per person, on disk | Our pick |

Rows would work. We take the record, with up to {{kept}} and their times, for one reason: a single write changes everything in it at once, or nothing. Today that's the list. Later steps add more that must change together with the list.

The store keeps each record on three servers, and a write counts once two of them have it, so losing one server doesn't lose the write. The third can be a moment behind. A read that reached it could miss the search Nora just saved. So the service always asks for a strongly consistent read, one that has every confirmed write.

The cost: to change one search, we read the whole record, change it, and write it all back. It's only about {{record_bytes}}, so the size is fine. But something can happen between the read and the write.

## Step 6: Keep both of two searches made at once {#two-at-once}

On another day, Nora searches for a wool hat on her phone, just as Theo searches for a garden hose on the laptop. The two saves reach two different servers. Both read the same record.

> Think first: Two servers read Nora's record at the same moment, and each adds a different search. What goes wrong, and how do we stop it?

{{figure: two-saves-lost}}

Each server writes back the whole list, with its own search added. The second write covers the first. The wool hat is gone, and nobody was told.

The fix is to give the record a version: a number that goes up by one with each change. A server reads version 7, makes its change, and tells the store: write this as version 8, but only if the record is still at 7. The store checks and writes in one step.

{{figure: two-saves-kept}}

The slower server is refused. It reads the record again, and this time the wool hat is in it. It adds the garden hose and writes version 9. Both searches are kept.

This is **optimistic locking**: no lock, only a check that nobody changed the record since we read it.

| Option | Verdict |
|---|---|
| Let the last write win | Breaks: one of the two searches is lost, and nobody is told |
| Lock the record while we change it | Works at a cost: every save takes and frees a lock, and a server that dies holding one blocks her list until it runs out |
| Write only if the version hasn't changed | Our pick |

The cost is a second try when two changes meet. One person seldom does two things at once, so that's rare here. For a record that thousands of people change, most tries would fail.

The server's list is now right. But a search isn't on it until its save has arrived.

## Step 7: Show a search before the server has it {#unsent}

Nora searches for a telescope, and opens the box again at once. The app asks for the list. The service read the record just before her save arrived, so its answer doesn't have the telescope. "telescope" is missing on the very phone she typed it on.

> Think first: Nora searches, opens the box straight away, and her new search is missing. Why, and what should the app do?

Adding it to the phone's copy isn't enough. The next answer from the server replaces the copy, and one sent before the save would take the search out again.

So the app keeps two lists: its copy of the server's list, and the searches the server hasn't confirmed yet. A new search goes on the unsent list first. The box shows both together, with the rule from step 2.

{{figure: unsent-on-top}}

The app sends each unsent search, and tries again until the service answers, waiting longer each time. The answer holds the new list, with the telescope on it, so the search can leave the unsent list. The box doesn't change.

A list of messages kept until the other side confirms them is an **outbox**. It's in the phone's storage, so it survives a restart. It never needs more than {{kept}}, since older ones would fall off the end anyway.

Answers can also arrive in the wrong order. So each one carries the list's version, and the app throws away an answer with a lower version than its copy. The app also sends its version when it asks, and if nothing changed, the service only says "no change".

The cost shows when our service is down. Her new searches are then on this device only, and they reach the server once it's back. The app gives up on a search after {{unsent_life}}, so a few can be lost. We agreed that's fine.

But trying again brings its own problem. A save can now arrive late, or arrive twice.

## Step 8: Put a late search in its place {#late-save}

Back to the evening of the telescope. Nora's save at 19:00 reached our service, but the reply was lost, and then her phone's battery died. At 19:05, Theo searched for a red kettle on the laptop. At 19:30 her phone is charged, and it sends the save again. "telescope" jumps above the kettle.

> Think first: Nora's phone sends its 19:00 search again at 19:30, after Theo's at 19:05. Where should "telescope" go?

{{figure: late-copy}}

Second, below the kettle. Searches belong in the order they were made, not the order they arrived.

So the app puts the time on a search at the moment she makes it, and sends that same time on every try:

```json
{ "words": "telescope", "made_at": "19:00" }
```

If the list already has the same search with that time or a later one, nothing changes. If the first save had never arrived, telescope would go in below the kettle. Either way, the save can arrive once or five times, and the list comes out the same. A request like that is **idempotent**.

Phone clocks can be wrong, so the time is always the service's, which every answer tells the app.

The app's idea of the service's time is off by a moment. So two searches made on two devices in the same second can come out in the wrong order, which nobody would notice.

A search in the wrong place is a small thing. The same late save after a clear is not.

## Step 9: Keep a cleared history clear {#clear}

We left something out of that evening. At 19:12, Nora saw "telescope" on the family laptop and tapped Clear. We emptied her list.

Then at 19:30 her phone started up, and sent its 19:00 save again. The surprise is back on the laptop.

> Think first: Nora clears her history at 19:12, and at 19:30 "telescope" is back. How did it get there, and how do we stop it?

This is the problem from the start. An empty list doesn't remember that it was emptied, so the late save looks like any new search.

{{figure: after-clear}}

So a clear writes a time in her record: ignore every search made at or before 19:12. In the same write, the service takes those searches off the list.

```json
{ "user": "nora", "version": 13, "ignore_up_to": "19:12", "searches": [] }
```

Doing both at once is what the single record gives us. Each save is checked against the time, in the same step that checks the version.

The 19:00 save comes in. That's before 19:12, so it's ignored. At 19:40 Nora searches for a rain jacket. That's after, so it's kept.

A small mark left by a delete, which stops old copies from bringing the thing back, is a **tombstone**. Ours is one time for the whole list. It covers every device and every late save, however late. And it only ever moves forward.

The answer tells the device too. When a device hears of a newer time, it drops its unsent searches from before it. Then it takes the server's list as usual, which is now empty.

| Option | Verdict |
|---|---|
| Delete the record | Breaks: the next late save starts a new record, with "telescope" in it |
| Tell every device to clear itself first | Breaks: her phone is switched off, so we'd wait for it or go ahead without it |
| Remove what was made up to the clear, and write its time | Our pick |

A clear can't be allowed to get lost, as a search can. So Nora sees "Clearing" until two of the three servers holding her record have it, and only then "Cleared".

The app keeps the clear in the device's storage, so it survives a restart. It sends it for as long as it takes. A search is given up after {{unsent_life}}; a clear never is. Until it gets through, her other devices still show the old list, and "Clearing" is there to say so.

So a clear can arrive late too. Say she taps it with no signal, and it gets through the next day. It removes only the searches made up to the moment she tapped. Everything she has searched for since then stays.

She can now forget the past. She'd also like the next hour not to be remembered.

## Step 10: Pause on every device at once {#pause}

Another evening, at 20:00, Nora pauses her history on her phone. The laptop has been open since before that, and hasn't heard. At 20:02 she searches for a star chart on the laptop, and it's saved.

> Think first: Nora pauses on her phone, but her laptop hasn't heard. How do we make sure a search on the laptop isn't kept?

Sending the pause to the laptop helps, but it may be slow to hear, and until then it keeps sending. So the service has to decide.

Put the pause in her record, as a switch that is on or off. A save reads the record anyway, so the service checks the switch in the same step. If history is paused, the search isn't kept, whatever the device believes.

{{figure: paused-laptop}}

The answer says "paused". The laptop drops the search and shows that history is off. Her older searches stay on the list. A laptop that's offline still holds the search on its unsent list, and drops it when it next reaches us.

A pause can get lost on the way, just like a clear. So the screen says "Pausing", and the app stores the pause and keeps sending it. On the phone itself it works from the tap. The promise for all her devices starts when the store has it, and the screen says "Paused".

The switch keeps the time it was tapped, and only a later tap may change it. So a pause that's sent again late can't undo a newer resume.

Turning it back on has a trap. Say the laptop's save of "star chart" didn't get through, because the wifi was down.

Nora resumes at 20:30. At 20:31 the laptop sends the star chart again. Nothing is paused now, so it would be saved.

So resuming also moves the "ignore up to" time from step 9, to the moment she resumed.

{{figure: resume-line}}

The star chart was made at 20:02, so it's ignored. The searches already on her list stay, because only a save that arrives is checked against that time.

| Option | Verdict |
|---|---|
| Each app keeps its own switch and stops sending | Breaks: a device that hasn't heard of the pause keeps sending |
| Keep saving, but hide what was searched while paused | Breaks: she was promised that nothing is saved |
| Check a switch in her record on every save | Our pick |

The cost: a search made just before the pause is lost too, if its save arrives after it. We would rather lose one she wanted than keep one she didn't.

The server now does the right thing. But a screen can still show what the server has already forgotten.

## Step 11: Clear her other screens within a minute {#copy-age}

Say Nora clears from her phone instead, an hour after the laptop was last used. Theo opens the laptop's box. Step 4 shows the laptop's old copy first, so for {{slow_open}} it says "telescope". We promised {{clear_within}}, not an hour.

> Think first: Nora clears her history on her phone. An hour-old copy is still on the laptop. When may the laptop's box show its copy?

Only while the copy is young. The app notes when it last asked the service. If that was less than {{clear_within}} ago, the box shows the copy at once, as before. If it's older, the app asks first, and shows nothing until the answer comes.

How long a copy may be used before it's fetched again is its **time to live**.

An unsent search follows the same rule. When her phone started up at 19:30, "telescope" was still on its unsent list. It mustn't show before the phone hears of the clear.

So a search made on this device in the last minute always shows. An older one shows only while the app's last question to the service is that recent, and was answered. A question with no answer can't tell it about a clear.

{{figure: copy-limit}}

Three details make the promise hold:

- The age counts from when the app asked, not from when the answer came. The service's read has every confirmed write (step 5). So a copy we show already has every clear that finished more than {{clear_within}} ago.
- Only an answer the app accepts, or "no change", makes the copy young again. An answer it throws away (step 7) doesn't.
- A box that's still open at the limit takes its rows down, then asks.

And if the answer is slow? The app waits {{check_wait}}, a little past {{slow_open}}, so a slow connection still gets its list. Then it stops waiting and leaves the box empty. She can still type, and the rows fill in if the answer comes later.

| Option | Verdict |
|---|---|
| Always ask first | Works at a cost: no old search is ever shown, but every open waits for the network again |
| Send clears to devices over an open connection | Works at a cost: faster when it arrives, and worth adding if the app already holds one. A device that misses it still needs the limit |
| Show a copy only while it's young | Our pick |

Most opens stay instant, because people search in bursts, and each save brings back a fresh copy. It's the first open after a break that may wait. Even then, the app asked as it came to the front, and the answer is often there before she reaches the box.

The cost is that wait, {{slow_open}} or more on a slow connection. Once the copy is too old, a device that's offline shows only what was searched on it in the last minute. So does every device while our service is down.

Old words also stay in a device's storage until the app next runs.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. The first is a normal search on Nora's phone.

{{figure: flow-search}}

If the store refuses the write, the service reads the record and checks again. So a clear or a pause that got in first is respected.

The second is the laptop's box opening. The app is brought to the front a moment before.

{{figure: flow-open}}

The third is a clear, from the tap to the other device.

{{figure: flow-clear}}

A pause takes the same path, with the switch in place of the emptied list.

Nora's side of the store is one small record. Each device keeps three things of its own.

{{figure: stores}}

## In the interview {#interview}

The list itself is easy. Spend the time on two devices and one list: what's shown before the server answers, and what stops a cleared search from coming back. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what the list shows, which devices, how fast, what clear and pause promise |
| 8 | Steps 1 to 3: a list on the phone, each search once, a list on the server |
| 10 | Steps 4 to 6: a copy on the device, one record per person, two saves at once |
| 14 | Steps 7 to 9: unsent searches, late saves, and the clear |
| 8 | Steps 10 and 11: pause, and the age limit |

Expect a push on one of these. Each is answered under Go deeper.

- She removes one search, not all of them. What changes?
- Her phone's clock is wrong. Does a clear still work?
- A storage server dies just after she sees "Cleared". Is the clear safe?
- How many servers does the store need?
- What about the backups?

What each level should show:

{{levels}}

## Recap {#recap}

We started with a list on one phone, and each requirement added a copy or a message.

1. A list where a repeat moves to the top.
2. The list on a server, so her devices agree, and a copy on each device, so the box opens at once.
3. One record per person, split by user id, and written only if its version hasn't changed.
4. An unsent list, and a time on each search, so trying again does no harm.
5. A clear that leaves a time behind, and a pause that the service checks on every save.
6. An age limit on what a device may show.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

Read these once the core makes sense.

### Removing just one search {#remove-one}

Nora may want to remove "telescope" and keep the rest. Moving the "ignore up to" time would block every other late save too. So the record keeps a small mark for that one search: its words, and the time she removed it. A save of those words made at or before that time is ignored.

{{figure: one-removed}}

Marks would pile up, so they need an end. No app sends a search for longer than {{unsent_life}}, and the service refuses an older one. So a mark can go after that. If she searches for a telescope again before then, the new search has a later time, and it's kept.

The mark holds the very word she removed, for up to {{unsent_life}}. If that's too much, keep a hash of the words instead, a short code made from them.

Otherwise, removing works like a clear: the app stores it and keeps sending it until it's confirmed.

### Searches made before signing in {#signing-in}

Someone who's signed out still gets a list, on that device only, under no name. Say Nora searches on a new tablet, and then signs in. Each search has its time, so the two lists join in order of time, with the rule from step 2.

{{figure: join-lists}}

The app sends them as unsent searches, so every check still applies. One of those is age: the service refuses a search older than {{unsent_life}}, so only the last day's join. Taking older ones would mean keeping every removal mark for longer, or a search she removed could come back.

On a shared device, those searches may be someone else's. So the app asks before it adds them.

When she signs out, the app deletes its copy and its unsent list, so the next person sees neither. If a clear or a pause is still waiting, the app finishes that first.

### Whose clock decides {#whose-clock}

Every time in the record is the service's. Each answer carries the service's time, and the app remembers how far its own clock is from it. A phone that runs three minutes fast takes three minutes off.

The answer took a moment to reach the phone, so the app's idea of the time can be a little early, never late. That matters for a clear. Its time must not fall before a search Nora can see on the screen, so the app uses the newest time on her list if that's later. A search that Theo makes in the same second, and she hasn't seen, may stay.

People also change clocks by hand. So between answers, the app counts on a timer that a clock change can't move. The age limit in step 11 uses that timer too. After a restart the timer is gone, so everything on the device counts as old until the service answers.

Last, the service cuts any time later than its own back to now. Without that, one clear from the future would ignore every search until then.

### When a storage server dies {#server-dies}

Each record has three copies, on three servers. One of them is the main copy. It takes the writes and passes them on, and a write is confirmed once two copies have it. A strongly consistent read goes to the main copy, so it can't miss a clear that was confirmed.

{{figure: takeover}}

If the main copy's server stops, another copy takes its place. It must be one that has every confirmed write. The third copy, which hadn't seen the clear, isn't allowed to take over until it has caught up.

The change takes a few seconds. Meanwhile, those people's saves wait on their devices, a box with a young copy still opens at once, and a clear stays at "Clearing". Then the apps try again, and it all goes through.

If two of the three servers stop, that record takes no writes until one is back. We accept that: a clear held on one copy could be undone by one more failure.

### Sizing the store {#sizing}

At the busiest time the apps ask for the list {{peak_checks}}, on top of the saves. Each check is a read. Each save is a read, and then a write on three servers. Together that's {{store_work}}.

Say one storage server takes {{server_ops}}. We plan to use half of that, so the others can take over when one is lost.

That gives {{store_servers}}, each with only {{server_space}} on it. So the requests decide how many servers we need, not the space. "No change" makes the answer small, but the service still has to read the record.

Does one record cost less to write than rows? Not where a store bills by size. A record of {{record_bytes}} costs about as much as the three small rows it replaces. What we bought is one write that can't be left half done.

After an outage, every app has something to send. All at once, they'd bring the service down again. So each app waits a random time before it tries, and longer after each failure. And one account may save only so many searches a minute, more than anyone can type, so a script can't flood its record.

### People in several regions {#far-away}

A region is a group of our data centers in one part of the world. Each record has one home region, the one nearest to where the account is used most. All its writes go there, so its versions and clears stay in one order.

{{figure: home-region}}

Nora on holiday, far from home, waits longer for an answer. In a burst of searches, the copy on her phone hides that. The first open after a break may pass {{check_wait}} and start out empty.

We could let every region take writes. Joining two lists is easy: take both, in order of time, and the later of the two "ignore up to" times. The promise is the hard part. "Cleared" would have to wait for every region, and when the link between two is cut, no clear could finish.

A second region still holds a spare copy, a moment behind, in case the home region fails. So we confirm a clear, a removal, a pause or a resume only once the spare has it too. A search doesn't wait for that, so the last few can be lost when the spare takes over.

The takeover has a trap. The spare's version of her record can be lower than the one on her phone, and the app throws away lower versions (step 7).

So each version starts with an epoch, a number that goes up by one at every takeover. The app compares the epoch first. Any answer from the spare is then newer than her copy, and the app takes it.

### What else a clear must reach {#clear-reaches}

Our record isn't the only place with her words. The search service writes its own log. The store is copied each day. Other teams may read either.

So decide what "clear" promises for each, and say it on the history page. The list goes at once. The logs drop who searched after a set number of days. Other teams get each clear as a message, and must act on it within a set time.

Restoring an old copy needs care. Last night's copy of Nora's record still has "telescope" and no 19:12. So keep a small separate list of recent clears, removals, pauses and resumes, for as long as we keep the copies. After a restore, apply them before anyone reads.

Then start a new epoch, as after a takeover. Without one, her devices would throw the restored list away, because their copies have higher versions.

And drop searches that nobody has repeated for some months. Nobody should have to ask.

### Other ways {#other-ways}

**Redis lists.** Memory makes sense when a list is read many times for each write, or when there are few people. Here the device's copy already hides the difference.

**A row for each search.** Store rows under the user id, sorted by time. A save becomes a transaction, a set of changes that all happen or none do. It's the better pick when each person keeps thousands of entries, since we wouldn't rewrite them all each time.

**Saving through a queue.** Workers take each save from a queue and write the store later. This helps when saves come in bursts the store can't take. Here it adds a delay: the laptop could ask before the save is written.

**Recently viewed, recently played.** The same design works for any short list of a person's last things.
