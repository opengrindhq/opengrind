## The question {#question}

Design the part of an app that sends its alerts. Other features raise them: an order shipped, a password changed, a friend replied. A feature only says which alert happened and for whom. The framework decides how and when to send it, by email, push or text.

{{figure: app}}

We'll follow one night. Priya uses a shop app. She has email on, as every new user does, and she has turned push on. Text is off.

Her quiet hours, when nothing should buzz her phone, run from 22:00 to 07:00.

At 23:10 her order ships, and the orders feature sends the alert "shipped" for her. The email goes at once. The push should wait for the morning.

{{figure: night}}

At 07:00 the push provider is down. A provider is the outside service that really delivers a push or an email, and here it fails. At 07:05 the orders feature, which never heard back from its first call, sends "shipped" again.

Here's the problem to keep in mind. The email went out last night, and the push has just failed. Now the same alert arrives a second time. What goes out, and when?

If the framework treats "shipped" as one thing that was sent or not, Priya gets a second email, or never gets the push. Step 9 answers it.

## What we're building {#scope}

Ask before you draw a class. These answers decide most of the design.

| You ask | They say |
|---|---|
| What does an alert carry? A title, a message, a template? | Only an id. The text of a message, templates and languages are out of scope. |
| Which channels are there, and which are on for a new user? | Email, push and text, always in that order. A new user has only email on, and can turn any of them on or off. |
| What if a feature sends the same alert twice? | The second time sends nothing and returns 0. An alert id is used once it's accepted, across all users, even if nothing went out. So the feature gives each event for each user its own id. |
| How are quiet hours given, and which channels do they stop? | As two minutes of the day. The start is quiet, the end isn't, and a start after the end runs past midnight. Push and text wait. Email still goes at once. |
| When does a delivery that waited go out? | When flush is called at a time it may go. The quiet hours in force then decide, but the channels were chosen when the alert was sent. |
| What happens when a channel fails? | Three attempts in all, each at least 10 minutes after the last failure. Then it's given up and shown in failed. Waiting in quiet hours uses no attempt. |
| Will the channels change? | Yes. Expect a new one, such as chat, added while the framework runs. |
| What unit is time in, and can two calls arrive at once? | Whole minutes from 0, and calls come in time order. Design for one call at a time, and be ready to say what breaks with two. |

So we build six things.

- Add users, and let each turn channels on and off.
- Send an alert on every channel the user has on, in a fixed order.
- Accept each alert id once, however often a feature sends it.
- Hold push and text in a user's quiet hours, and send them later.
- Try a failed delivery again, at most three times, resending only the channel that failed.
- Add a new channel while the framework runs.

Three promises sit above the rest. Nothing throws: a bad request gets false, 0 or an empty list, and changes nothing. The same calls always give the same deliveries, in the same order. And no delivery waits for ever.

We leave out the text of messages, templates and languages. The channels are stand-ins: each only says whether its next attempt works. There is one clock for everyone, so no time zones. Users and alerts are never removed, and everything lives in memory.

Time is in minutes from midnight of the first day, so 23:10 is minute 1390.

## Step 1: Keep what each user wants {#one-user}

The orders feature says "shipped, for Priya", and nothing more. It doesn't know she reads email and has turned push on, and it shouldn't have to. Nothing in our code knows either.

> Think first: Of all the nouns in the prompt, which one needs a class first, and why that one?

The prompt is full of nouns, and {{fig:nouns}} lists them. It's tempting to draw a box for each. Give a class only to a noun that has something to do or to remember.

{{figure: nouns}}

An alert is only an id, so it stays a string. A user is a name. The rest wait until a rule needs them.

What a user has chosen is worth a class. Call it Preferences. It holds the names of the channels she has on, email to start, and it answers one question, `wants`: is this channel on?

There are two ways to hold those choices. One is a User class with three flags, one for each channel. It works, but every caller reads the flags by name, and a fourth channel is a new field on every user. The other is a set of the names of the channels she has on.

{{figure: flags}}

We keep the set. Turning a channel on adds its name, and turning it off takes the name out.

{{code: Preferences.turn}}

{{code: Preferences.wants}}

Nothing else reads her settings. Priya's Preferences hold email and push.

{{figure: map@one-user}}

It costs one small object for each user, and a channel's name kept as text. But Priya has two channels on. Something has to walk the channels and ask her about each, in an order.

## Step 2: Walk the channels in a fixed order {#channel-list}

Priya turned push on after email was already on. Walk her set to find what to send, and the set keeps no order, so push may come first. We were told the order is always email, then push, then text.

{{figure: walk@set}}

> Think first: Priya has push and email on. What decides which goes first, and where does that order live?

The order is a fact about channels, not about Priya. So keep it in one place that every user shares: Channels, a list of Channel objects in delivery order. For now a Channel is only a name.

Channels builds that list with one method, `add`, called for email, push and text in turn. Each new channel goes on the end.

Channels also finds a channel by its name, so a caller's "push" becomes the Channel object. A name that is no channel, such as "sms", finds nothing.

{{code: Channels.get}}

Sending walks that list. At each channel it asks Priya's Preferences, `wants`: email, yes; push, yes; text, no. Each yes is one copy of the alert.

{{figure: walk}}

So "shipped" reaches her twice, and `send` returns 2. Her outbox, the list of what reached her, reads "email shipped", then "push shipped".

One alert copied out to each channel that should get it is a **fan-out**. Here it fans out to two channels.

You could write an if for email, one for push and one for text, inside `send`. The order would be right, but `send` would name every channel, and we were told new ones are coming. You could also sort her set each time. The three names happen to sort as email, push, text, but the next name may not sort last.

{{figure: map@channel-list}}

The cost is one list for everyone, walked on every send, and it holds three channels. Then the orders feature waits for an answer, times out, and sends "shipped" again. Priya gets two emails.

## Step 3: Remember every alert you accept {#once}

At 23:10 the orders feature sends "shipped". The answer is slow, so it gives up waiting and sends it again. Both calls walk the channels, and Priya gets two emails and two pushes.

{{figure: repeat@twice}}

> Think first: The same alert id arrives twice. Where do you notice, and when does an id count as used?

The caller has no way to tell if its first call landed. A timeout means "no answer", not "nothing happened". So the framework must make a repeat harmless, since only it knows what it has already done.

Give the sending a class of its own, the Dispatcher. It keeps a set of every alert id it has accepted. A send checks the id and adds it in one step.

A new id goes on to the channels. A known one returns 0 and sends nothing.

{{figure: repeat}}

For now, the Dispatcher finds Priya's Preferences by her name. Step 4 says who keeps them.

When does an id count as used? Take Omar, who has turned email off, so he has no channel on. A feature sends "reply" for him. The send is accepted, but nothing goes out, and it returns 0.

Then Omar turns email on, and "reply" arrives again. If an id counted as used only once something was sent, this second "reply" would go out. It's a repeat, and it would reach him.

{{figure: omar}}

So an id counts as used the moment it is accepted, for every user, even when nothing went out. The second "reply" returns 0.

One set holds the ids for everyone, so an id must name one event for one user, such as "shipped-17" for order 17. Our short ids, such as "shipped", are only to keep the page easy to read. If the orders feature sent plain "shipped" for Priya and then for Omar, Omar's would return 0, and he would never hear.

A call that is safe to repeat, because a second call changes nothing, is **idempotent**. Our `send` is idempotent for each alert id.

{{figure: map@once}}

The check itself is one line inside `submit`, the Dispatcher's method for a send.

The cost: the set of ids only grows. A few thousand alerts are nothing, but a service that runs for years needs a limit, such as forgetting ids after a day. A repeat that comes later than that goes out again, so the limit must outlast any caller's retries.

There's a gap, too. A send for "pryia", a misspelt name, reaches the Dispatcher. So does a second `addUser` for Priya, and nobody checks either.

## Step 4: Give the users an owner {#front-door}

The orders feature sends "shipped" to "pryia", a name nobody added. The account page adds Priya a second time, which would put her back to email only. No Preferences can know either thing, since each knows only about its own user.

> Think first: A send names "pryia", a user nobody added. Who notices, what comes back, and is the alert id used?

Add the class that does know: Recipients. It holds every user's Preferences, by name. It adds a name once, finds a user, and applies the changes a user makes.

{{code: Recipients.add}}

Its `get` finds a user's Preferences by name, or nothing. Every change a user makes goes through it, so a missing user or a missing channel is refused before any Preferences sees it.

{{code: Recipients.setChannel}}

A send now looks the user up first, and records the alert id only after that. So a refused send uses no id. If it were the other way round, the send to "pryia" would use up "shipped", and the real send to "priya" would then return 0.

{{figure: checks}}

"Nothing throws" is that lookup seen from outside. A missing user gives false, 0 or an empty list. Throwing would make every feature write a catch for a case we can answer.

Features call one thin class, Notifier. It builds Channels, Recipients and the Dispatcher, and only passes each call along, so it has no rule of its own.

{{figure: map@front-door}}

The cost: Preferences trust their caller. They'd take any channel handed to them, so every change must come through Recipients.

That finishes sending. But Priya's phone buzzed at 23:10, and she had asked for quiet.

## Step 5: Work out when a user is asleep {#quiet-window}

Priya's quiet hours run past midnight, from 22:00 to 07:00.

The alert comes at 23:10, minute 1390 of the day. 22:00 is minute 1320, and 07:00 is minute 420.

The obvious check asks whether 1390 is at least 1320 and below 420. It isn't, so her phone buzzes.

{{figure: clock@naive}}

> Think first: Her quiet hours run past midnight. How do you tell whether 23:10 is inside, and is 07:00?

Give the window a class, QuietHours, with a start and an end minute, and one question, `covers`.

First turn the time into a minute of the day. That's the time modulo 1440: the remainder after dividing by the minutes in a day. Time counts on past one day, so the next morning starts again from minute 0.

A start below the end is one stretch. A start above the end runs past midnight, so it's two stretches: from the start to midnight, and from midnight to the end. Equal minutes mean no quiet hours. The start is quiet and the end isn't.

{{code: QuietHours.covers}}

Try it on four times.

{{figure: clock}}

At 23:10 she's quiet, and at 06:59 the next morning she still is.

At 07:00 she's free, because the end isn't quiet. At noon she's free too.

A new user's Preferences start with equal minutes, so no quiet hours. A user sets hers through Recipients, which checks the user and both minutes, and puts a new QuietHours on her Preferences.

{{code: Recipients.setQuiet}}

It's tempting to refuse quiet hours whose start is after their end. But we were told they may run past midnight, and most people's do.

{{figure: map@quiet-window}}

The cost: one clock for everyone. A user in another time zone sets her minutes on ours. And QuietHours can now say Priya is asleep, but nothing yet says which channels that stops.

## Step 6: Decide in one place what must wait {#one-rule}

Push and text must wait in quiet hours, and email must not. Chat is coming, and it will be one or the other. Some code must decide, for one channel at one time, whether a delivery waits.

> Think first: Email goes at night, and push and text wait. Which object knows each half of that, and which one decides?

Two facts meet here. Whether a channel interrupts belongs to the channel. So Channel gets a flag, `interrupts`: it buzzes the user, so quiet hours hold it. It's off for email, and on for push and text. When the user is quiet belongs to her.

{{figure: homes@places}}

| Option | Verdict |
|---|---|
| In send: if the channel is push or text, check her quiet hours | Works at a cost: right today, but chat means editing send, and so does every channel after it |
| A Push class and a Text class that each check quiet hours | Works at a cost: the rule is written twice, and a fix made to one copy is missed in the other |
| A flag on each channel, read by one method on Preferences | Our pick |

{{figure: homes}}

So the rule goes on Preferences, which already answers questions about her. Its new question, `holds`, asks whether the channel interrupts and her quiet hours cover the time.

{{code: Preferences.holds}}

It's the only place the rule is written. The sending code asks `holds`, and never reads a flag itself.

Why not let QuietHours decide, given the channel? Then it would have to know about channels, and QuietHours only knows minutes. Her Preferences already hold both of the things the rule reads.

{{figure: map@one-rule}}

The cost: Preferences now know one thing about channels, the flag. Every channel carries it, even email. And at 23:10, `holds` says the push must wait. But `send` can only send the alert or not, and here the email may go while the push must wait.

## Step 7: Split the alert into deliveries {#delivery}

At 23:10 the email for "shipped" should go, and the push should wait until 07:00. Hold the whole alert, and the email waits until the morning. Mark the alert as sent, and the push never goes.

{{figure: split@whole}}

> Think first: At 23:10 the email can go and the push can't. What is the thing that waits?

The thing that goes, waits or fails is never the alert. It is one alert on one channel for one user. So as soon as an alert is accepted, make a Delivery for each channel the user has on. It holds the alert id, the user, the channel, and the time it is due, which for now is the moment of the send.

{{figure: split}}

Each Delivery is tried on its own. One that must wait goes on the Dispatcher's waiting list. That's one list for every user, kept in the order the deliveries began waiting. `send` counts only what went out.

Here is `submit`. It looks the user up, records the alert id, and makes a delivery for each channel she wants. It calls two names we haven't met: `deliver`, which makes one try, and `spent`, which step 10 adds.

{{code: Dispatcher.submit}}

`deliver` asks `holds` first, and a held delivery comes back false having used nothing. Step 9 shows it whole. A held delivery has used no attempt, so for now it's never spent.

A delivery that goes out adds one line to the user's outbox, the channel's name and the alert id.

{{code: Delivery.line}}

So "shipped" at 23:10 goes like this. Email: `holds` says no, so it goes. Push: `holds` says yes, so it joins the waiting list. `send` returns 1.

You could keep the alert, with a sent flag for each channel. It works for one hold, but every later rule loops over the flags, and a channel has nowhere to keep its own times.

And don't check her channels again when the push finally goes. We were told the channels are chosen at send. If she turns push off at midnight, the push still goes in the morning.

{{figure: map@delivery}}

The cost: one more object for each channel of each alert, kept until it goes out. And the push sits on the list. Nothing in our code runs at 07:00 to send it.

## Step 8: Send what waited, later {#flush}

It's 07:00 and Priya is awake. Her push is on the waiting list, and our code only runs when it's called. Nothing calls it.

> Think first: It's 07:00 and the push is waiting. What makes it go, and who calls that?

Add one method, `flush`, that takes the time. Something outside calls it, such as a scheduler, a job that calls it once a minute. A test calls it with any time it likes.

`flush` walks the waiting list in order and tries each delivery again. Trying asks `holds` again, with the quiet hours in force now. A delivery that may go is sent. One that still must wait keeps its place.

{{code: Dispatcher.flush}}

A delivery is tried only once it's due. A held one is due from the moment it was made, so for now that check always passes. Step 9 gives it work.

{{figure: morning}}

At 06:59 she's still quiet. Nothing goes, and `flush` returns 0.

At 07:00 she's free, so the push goes, and `flush` returns 1.

`pending` counts a user's waiting deliveries, so a test can see them. For Priya it was one all night, and none after the push went.

{{code: Dispatcher.pending}}

It's tempting to sleep inside `send` until her quiet hours end. But every other feature would wait behind it, and no test should wait eight hours. Time is a value the caller gives.

{{figure: map@flush}}

The cost: every flush walks the whole list. With a few thousand waiting, that's nothing. That was the good morning. On the real one, the push provider is down at 07:00.

## Step 9: Try a failed delivery again {#retry}

At 07:00 `flush` tries the push, and the push provider is down. The attempt fails, and as written the push is simply gone. We were told to try again, at least 10 minutes later.

{{figure: retry@fail}}

> Think first: The email went out last night and the push just failed. What does the retry send, and when?

A Channel stands in for its provider. Its `attempt` says whether one try works. `failNext` lets a test say how many of the next tries fail, as if the provider were down.

{{code: Channel}}

A Delivery now counts its attempts. A failure at time t sets its due time to t plus 10, and leaves it in its place on the list. `flush` tries only deliveries that are due. Here is `deliver` whole.

{{code: Dispatcher.deliver}}

Look at the order inside it. `holds` is asked before an attempt is counted, so waiting in quiet hours uses none.

A delivery that fails on its first try, inside `send`, joins the waiting list the same way, and `send` leaves it out of its count. An email can fail and retry just like a push.

{{figure: retry}}

Now the real morning.

1. At 07:00 the push is tried for the first time, and it fails. It's due again at 07:10.
2. At 07:05 "shipped" arrives again. The id is used, so `send` returns 0 and makes nothing.
3. At 07:09 `flush` finds the push not yet due, and returns 0.
4. At 07:10 the second attempt works, and `flush` returns 1.

Priya's outbox reads "email shipped", "push shipped". That's the problem from the start, answered: the repeat does nothing, and only the push is tried again.

Only the push, because the email is its own delivery, and it went out the night before. Sending the alert again would be no retry at all. The id is used, so nothing goes, and a send that skipped that check would email Priya twice.

{{figure: resend}}

One more case, away from Priya's morning, tests the order inside `deliver`: a retry that falls due in quiet hours. Say a new alert, "sale", is sent at 21:59, minute 1319, while the push provider fails once.

| Time | What happens | Push attempts |
|---|---|---|
| 21:59 | The email goes. Push attempt 1 fails, due 22:09 | 1 |
| 22:09 | Due, but she's quiet, so it waits | 1 |
| 07:00 | Free, and push attempt 2 works | 2 |

At 22:09 the retry is due, but she's in her quiet hours. It waits without using an attempt, so it still has two left in the morning.

Don't try again at once, in a loop, until it works. A provider that's down is still down a moment later, and all the tries are gone in an instant.

{{figure: map@retry}}

The cost: a delivery that failed is ten minutes late at least, and every delivery now carries a count and a time. Say the provider stays down all morning. The push is tried every 10 minutes, for ever, and never leaves the list.

## Step 10: Stop after three tries {#give-up}

The push provider stays down. The push fails at 07:00, then every ten minutes after, and `flush` keeps trying it. Every alert sent to a dead channel adds one more delivery that never leaves the list.

> Think first: The provider never comes back. What stops the push being tried for ever, and where does it end up?

Give each delivery a limit, three attempts. A delivery is spent when it has made three.

{{code: Delivery.spent}}

When the last attempt fails, the `deliver` method adds its line to the user's failed list, which keeps the oldest first. Then `flush` sees that it's spent and drops it from the waiting list. That's the check in `submit` and `flush` we passed over before.

{{figure: tries}}

After 07:20 nothing of hers waits. Her failed list reads "push shipped", and her outbox reads "email shipped". If "shipped" is sent again, it returns 0, because the alert id stays used.

A list of what was given up on, kept so someone can see it, is a **dead letter queue**. Ours is one list a user, and `failed` reads it.

{{code: Dispatcher.failed}}

You could drop the push quietly after the third failure. The list stays small, but nobody can tell what Priya missed, or send it again by hand. And don't forget the alert id once its deliveries are given up. A repeat of "shipped" would then send the email that already went.

{{figure: map@give-up}}

The cost: Priya never gets that push. What she sees is the email from the night before. The night now works, call by call. Then product asks for a fourth channel.

## Step 11: Add chat while it runs {#new-channel}

Product wants chat as a fourth channel, and like push, it should wait in quiet hours. More channels may follow, and the framework must not stop to add them.

> Think first: Product wants chat, held by quiet hours. Which classes change, and which don't?

Channels already uses `add`, from step 2, to build email, push and text, from a name and the `interrupts` flag. An empty name, or one that's already a channel, is refused.

{{code: Channels.add}}

So expose it: one more call on Notifier, `addChannel`. The new channel goes after text.

{{code: Notifier.addChannel}}

{{figure: chat}}

Now go through the rest. `send` walks the list, so it reaches chat with no edit. Preferences hold names, so chat is off for every user, old and new, until they turn it on.

`setChannel` finds chat through Channels, so Recipients accepts it with no edit. `holds` reads its flag, and `failNext` finds it by name.

So Priya turns chat on. The alert "password" comes at 07:40, after her quiet hours. Email, push and chat each go, and `send` returns 3.

{{figure: twist-new-channels}}

What changed: Channels takes one more call, and Notifier passes it on. Nothing changed in `send`, Preferences or QuietHours. Adding behaviour by adding code, without editing what already works, is the **open-closed principle**.

A ChatChannel class beside Email, Push and Text classes would be four classes that differ only by a name and a flag. A list entry says the same. And don't turn chat on for everyone who has push on: we were told a new channel starts off for every user.

{{figure: map@new-channel}}

The cost: a channel can't be removed or renamed, and a misspelt name becomes a channel of its own. That's the whole tested design.

## The final design {#final}

Here's the whole framework.

{{figure: map}}

Read it from the top. Features call Notifier, which only passes calls along. Recipients owns every user's Preferences, and Channels owns the channels in order. The Dispatcher remembers every alert id, makes the deliveries, and keeps the ones that wait.

Preferences answer the two questions a delivery asks: is this channel wanted, and must it wait now? QuietHours knows the minutes, and each Channel knows whether it interrupts.

Here's the shipped alert on a normal morning, from the send at 23:10 to the flush at 07:00.

{{figure: shipped}}

Each class has its own reason to change. A new channel is a line in Channels, and a new reason to wait opens `holds`. A new rule for retries opens `deliver` and Delivery. The features that raise alerts change for none of them.

## In the interview {#interview}

Talk the design through, and write only the methods that carry a rule. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what an alert carries, which channels, what's left out |
| 10 | Steps 1 to 4: Preferences, the channel list, used ids, Recipients |
| 10 | Steps 5 to 8: quiet hours, the one rule, deliveries, flush |
| 8 | Steps 9 and 10: retries, and giving up |
| 5 | Priya's night, call by call |
| 7 | Step 11, and another change or two |

Say early why the alert isn't a class, and why a Delivery is. Write `holds`, `covers` and `deliver` in full, since those are the methods people get wrong. The rest can be a name and a line of talk.

Then run Priya's night aloud. After each call, say three things: what it returned, her outbox, and what is waiting.

{{figure: trace}}

Slow down at two places, since code usually goes wrong there. The first is 07:00: her quiet hours have just ended and the push is tried, but it fails, so nothing goes. The second is 07:05, where the send is a repeat and makes nothing.

If time runs short, speak the new channel instead of writing it. But keep the trace: it finds mistakes early, when they cost little.

Then expect a push or two. The usual ones are an alert that must get through, a daily digest, a cap on texts, a restart, and two sends at once. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with one user's choices, and let one night break each design.

1. What Priya wants: a set of channel names.
2. A set with no order: one list of channels for everyone.
3. A feature that sent twice: a set of used ids, used when accepted.
4. A name nobody added: Recipients, which looks the user up first.
5. Quiet hours past midnight: the minute of the day, and two stretches.
6. Who decides what waits: one rule on Preferences, a flag on Channel.
7. Half an alert to send: one delivery per channel.
8. Nothing runs at 07:00: flush, called from outside.
9. A failed push: one delivery tried again, ten minutes on.
10. A provider that stays down: three tries, then a failed list.
11. Chat: one more entry in the channel list.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

The first four are changes an interviewer may ask for. For each, name the classes that change, and the ones that don't, before any detail.

### An alert that must get through {#must-get-through}

"Security alerts must reach the user even during quiet hours. Where does that go?"

{{figure: twist-urgent}}

The feature still says what happened and to whom, plus how much the alert matters. `send` gets a second form that takes it, so today's callers keep working. The Dispatcher passes it to each Delivery, and `holds` reads it. An urgent delivery is never held.

Channels, QuietHours, `flush` and the retry rules stay the same. So a security push at 23:10 buzzes Priya's phone, and a "shipped" push at the same minute still waits.

### One email a day instead of many {#one-a-day}

"Users want one email a day that sums up their low-priority alerts, instead of one email each. How would you add it?"

{{figure: twist-digest}}

`send` needs to know which alerts are low-priority, so it takes how much an alert matters, as for urgent alerts. Low-priority alerts are the ones that can wait for the daily email. The Dispatcher keeps a bucket for each user: a list of the low-priority alert ids saved for her. `flush` turns a due bucket into one email delivery, which retries like any other.

A Delivery then carries many ids and writes one line. Each id is still used once, when it's accepted, even though many end up in one message. Preferences, QuietHours and Channels stay the same.

### At most five texts an hour {#a-cap}

"No user should get more than five texts an hour. Where does that rule live?"

{{figure: twist-rate-limit}}

Like quiet hours, it's a reason to wait. So it goes where waiting is decided: `holds`. That needs the times of the user's recent texts, so Preferences keep them, at most an hour of them. The Dispatcher tells Preferences each time a text goes, and the cap is a field on Channel.

A text over the cap waits on the list and uses no attempt, as a held one does. It goes on the first `flush` after the oldest of the five leaves the hour. Time is still an argument, so a test can step through the hour minute by minute.

### The service stops between two tries {#stop-and-start}

"The service restarts between a failed attempt and its retry. How do you avoid losing the alert or sending it twice?"

{{figure: twist-restart}}

Everything is in memory, so a restart loses every list. That's the users and their Preferences, with the channels each has on and her quiet hours. It's the channels added later, such as chat, with their flags. And it's the used ids, the waiting list, the outboxes and the failed lists.

A version that survives stores all of them in a database. Each waiting delivery is stored with its attempts and its due time, so the retry happens on time after the restart.

One gap is left. Say the provider took the push, and the service crashed before it wrote that down. After the restart the push is still waiting, and it goes again.

So hand the provider a key made of the alert id and the channel. A provider that remembers its keys ignores the repeat.

With millions of users, the same shapes move out of memory. The used ids become a table whose key refuses a repeat. The waiting list becomes a queue, a list that many machines take work from in order. Several workers then flush it, so a slow provider holds up one worker, not the features that send.

### Two features send at the same moment {#two-senders}

So far every call came alone. In a real service, two features call at once, each on its own thread: a line of work that runs side by side with others.

{{figure: race}}

{{fig:race}} shows two sends of "shipped" at the same moment. Both ask whether the id is used, and both hear no, before either adds it. Then both send, and Priya gets two emails. The check and the add were one step only when calls came one at a time.

It's not the only clash. Say a send adds to the waiting list just as `flush` rebuilds it. A held push can be lost. And `addChannel` can grow the list that a send is walking.

So let one caller in at a time, with a lock: something only one thread can hold, while the others wait for it. Put one lock on Notifier, and take it in every public method. That includes the reads, `outbox`, `pending` and `failed`, or they'd see a list half rebuilt.

The code below shows three of them. `addUser`, `setChannel`, `setQuiet`, `failNext` and `addChannel` change shared state too, and take the same lock.

```java
public synchronized int send(String alertId, String user, long at) {
    return dispatcher.submit(alertId, user, at);
}

public synchronized int flush(long at) {
    return dispatcher.flush(at);
}

public synchronized int pending(String user) {
    return dispatcher.pending(user);
}
```

```python
def send(self, alert_id, user, at):
    with self.lock:  # threading.Lock(), made in __init__
        return self.dispatcher.submit(alert_id, user, at)

def flush(self, at):
    with self.lock:
        return self.dispatcher.flush(at)

def pending(self, user):
    with self.lock:
        return self.dispatcher.pending(user)
```

The classes behind Notifier take no lock, since every call reaches them through it. So `flush` calling `deliver` never waits on itself. If `deliver` took the lock as well, it would have to be re-entrant: one the thread that holds it may take again.

{{figure: race-locked}}

{{fig:race-locked}} is the same moment again. The second send waits for the first to finish, finds "shipped" used, and returns 0.

The whole code at the end of this page is what the tests run. They make one call at a time, so it leaves the lock out. Where features call at once, add it as above.

The price is that calls go one at a time. That stays cheap while each is a few steps in memory. A real provider that takes a second to answer, inside the lock, would stall every feature. So, under the lock, mark the delivery as in flight, and let go. Call the provider, then take the lock again to count the attempt and set the due time. A flush that runs meanwhile skips a delivery in flight.

### In a machine coding round {#coding-round}

You have two hours, and code that has to run. One file for each job, named after the job. The reviewer opens the file tree before any code.

- The class the features use: `solution.py`, or `Notifier.java`.
- The users, their choices and their quiet hours: `recipients.py`, or `Recipients.java`, `Preferences.java` and `QuietHours.java`.
- The channels in order: `channels.py`, or `Channels.java` and `Channel.java`.
- Sending, waiting and retries: `dispatcher.py` and `delivery.py`, or `Dispatcher.java` and `Delivery.java`.

{{timeplan}}

Get sending and the used ids right first. Then quiet hours, then retries. Each adds to the last: if retries make you rewrite `submit`, the split was wrong.

Keep time for a small demo that prints Priya's night: each call, what it returned, her outbox and what's waiting. The reviewer runs that first.

Then expect these.

- "Where would I add a new channel?" One call to `add`, as step 11 shows.
- "Why isn't the alert a class?" Ask what it would do, as step 1 does.
- "Where does the hold rule live?" Show `holds`, from step 6.
- "How would you test a retry?" Use `failNext` and times, as step 9 does.

### In an implementation round {#stage-by-stage}

The work comes in four parts, and each adds to the last without rewriting it. Read the code in the steps as the finished version: leave out what a later part adds until you get there.

**Send by preference** is steps 1 to 4. A send walks the channels once. These tests catch people:

- an id used by a send that sent nothing, then sent again
- a refused send, to an unknown user, that must not use the id
- a user added twice, and a channel that doesn't exist

**Quiet hours** is steps 5 to 8. A flush walks the waiting list once. These tests catch people:

- the end minute, which is free, and a window past midnight
- equal minutes, which mean no quiet hours
- a push turned off while it waits, which still goes

**Retries** is steps 9 and 10. These tests catch people:

- a retry that falls due in quiet hours, which must not use an attempt
- a failure at send time, which joins the waiting list
- a repeat send after a delivery was given up

**New channels** is step 11. These tests catch people:

- a new channel that must start off for every user, old and new
- a name that's already a channel, and an empty name
