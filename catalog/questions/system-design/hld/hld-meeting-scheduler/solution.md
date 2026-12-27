## The question {#question}

Ana works in London. She wants an hour with Ben in New York and Omar in Dubai, and a room with a camera. Design the scheduler that finds a few good times within seconds, then books the people and the room, and never books anyone twice.

{{figure: question}}

Here's one problem to keep in mind. {{fig:three-days}} shows one Tuesday in the three calendars, all on London's clock.

At 11:00, all three calendars are empty. Yet 11:00 is a bad time, and the scheduler must never offer it. Can you see why? Step 3 answers it.

{{figure: three-days@calendars}}

We'll follow Ana's one meeting the whole way, from "find us an hour" to an event in three calendars. It gets stuck in ten places, and we fix each one.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Whose calendars are these? | People's own, in several calendar products, some at other companies. We connect to them. We don't replace them. |
| So can a calendar change without telling us first? | Yes, at any time. You can't stop that. But never book over something that's already there. |
| Who else books the rooms? | Nobody. Every room booking goes through the scheduler. |
| What may Ana see of other people's days? | Times that work. Never what someone is doing. |
| How fast do suggestions need to be? | Within {{search_target}}, for 99 searches in 100. |
| What's fair when no time suits everyone? | The same person shouldn't always be the one who gets up early or stays late. |

So we're building a scheduler that does five things:

- It suggests three times when everyone is free, in their own time zones, with a room if one is needed.
- It reads when people are busy, never what they're doing.
- It puts the fairest times first.
- It books the people and the room together or not at all, and sends the invites.
- It never books anyone twice itself. When someone's own calendar changes later, it notices, and helps to fix it.

It serves {{people}}, and they book {{meetings_day}}.

We're not building a calendar app. Meetings that repeat every week come back in Go deeper. We leave out travel time, and one meeting that needs rooms in several offices.

## The numbers that matter {#numbers}

Can everything live in one database? Two numbers decide most of it.

For each person in a meeting, a search reads the hours they work, when they're busy, and what we've booked for them. One more read brings the office's rooms. At the busiest moment that's {{busy_reads}}. One database takes about {{db_reads}} this small.

All our bookings, and all the changes to people's calendars, come to {{all_writes}}. One database takes about {{db_writes}}. And we counted eight people in every meeting, more than most have.

It fits on one disk, too. All we keep comes to {{disk_size}}. Each night a job deletes busy times that are past, and archives bookings older than {{carry_weeks}}.

So one database holds everything. Step 8 depends on that: it needs one place that can refuse a clash. The hard part isn't the load. It's that calendars we don't own keep changing under us.

{{all-numbers}}

## Step 1: Find an hour when everyone is free {#free-gaps}

Ana wants one hour on Tuesday with Ben and Omar, between 9:00 and 18:00. Three calendars hold five meetings between them.

> Think first: You have three people's meetings for Tuesday. How do you find every hour when all three are free?

Put all five meetings on one line, sorted by when they start. Then walk along the line from 9:00, where Ana's window opens.

As you walk, remember the latest end you've seen so far. When the next meeting starts after that end, there's a gap. A gap as long as the meeting is a time we can offer.

1. Ana, 9:00 to 11:00. The latest end is 11:00.
2. Omar, 9:30 to 10:00. He ends earlier, so the latest end stays 11:00.
3. Omar, 12:00 to 13:00. He starts after 11:00, so 11:00 to 12:00 is a gap.
4. Ben, 14:00 to 15:00. That leaves a gap from 13:00.
5. Ana, 16:00 to 17:30. That leaves a gap from 15:00.

After the last meeting, only half an hour is left before the window closes at 18:00. That's too short. So the scheduler can offer 11:00, 13:00 and 15:00, as {{fig:three-days}} now shows.

{{figure: three-days@gaps}}

This is known as **merge intervals**: join the stretches that overlap or touch, and what's left between them is free.

Omar's short meeting, line 2 above, is where people slip. If you only compare each meeting with the one just before it, the walk sees Omar end at 10:00 and the next meeting start at 12:00. So 10:00 looks free. Ana is busy until 11:00.

The work is tiny. Eight people have a few hundred meetings in two weeks, and sorting them takes well under a millisecond.

But look at what we read. The scheduler fetched every meeting in full, titles included.

## Step 2: See when people are busy, never why {#busy-only}

Omar's 9:30 on Tuesday is a visit to a clinic. The scheduler has just read that. All it needed was 9:30 to 10:00.

> Think first: What's the least the scheduler needs to know about Omar's 9:30 to do its job?

Hiding the title on Ana's screen isn't enough. It would still reach our servers and logs, so one leak would show Omar's clinic visit. The title shouldn't leave his calendar at all.

So ask for less. For each event we need four things: an id, a start, an end, and whether he counts as busy. A birthday marked "free" shouldn't block his day. This is called **free/busy**: when someone is busy, never why.

{{figure: busy-block}}

Every calendar product has its own way to ask. So we write a **connector** for each one: a small program that speaks to that product, asks for those four things, and gives every answer the same shape.

There's a choice to make here. Many calendars also offer ready-made busy ranges.

| What we ask for | What comes back | What it costs |
|---|---|---|
| Ready-made busy ranges | Overlapping events joined into one range, with no ids | The smallest permission. But we can't tell one event from another |
| One entry for each event | An id, a start, an end, busy or free | A wider permission, which could read more than we ask for |

The ranges are enough to find a time. But later, in step 11, we must tell Omar's own events from the ones we added. So we ask for an entry per event, and tell people plainly what the permission covers.

Someone who allows only the ranges can still be found and booked. We just can't watch over their meetings afterwards.

Ana sees only times that work, never whose day ruled out the others. Even so, busy times are a little private. By searching for Omar alone, Ana could work out his whole week. So a search may only include people whose busy times she's allowed to see.

But all of this is still on London's clock. The first time we'd offer Ana is 11:00. For Ben in New York, that's six in the morning.

## Step 3: Fit the time to everyone's own day {#own-clock}

11:00 in London is 6:00 in New York. Ben's calendar is empty then because he's asleep. That's the problem from the start.

{{figure: three-clocks}}

> Think first: At 11:00 London time Ben's calendar is empty, and he's asleep. How does the search learn that, without a new rule?

Instead, each person sets the hours they can meet, on their own clock. Ben says 7:00 to 20:00, New York. Omar says 8:00 to 20:00, Dubai. These live in our first database.

For each date in a search, we turn the hours outside that into busy time. So Ben's night is just one more busy block, and the merge needs no new rule.

The blocks must share one clock to be merged. We use **UTC**, one clock the whole world shares, which every city's clock is worked out from. In January, London's clock is the same as UTC. New York is five hours behind it, and Dubai is four ahead.

- Ben can start at 7:00 in New York, which is 12:00 UTC.
- Omar must finish by 20:00 in Dubai, which is 16:00 UTC.

So only 12:00 to 16:00 is left for all three. 11:00 is gone. 13:00 and 15:00 stay.

{{figure: three-days@own-hours}}

Save the name of the zone, "New York", and never "five hours behind". The distance changes: from mid-March, New York is four hours behind UTC. A saved distance would then be wrong by an hour.

People further apart may share no hours at all. Then no search can help, and Go deeper says what to offer instead.

The times are right now. But each search still waits for every person's calendar to answer.

## Step 4: Answer without waiting for eight calendars {#busy-copy}

We assume one calendar read in a hundred is slower than {{search_target}}. That sounds fine, since we promised 99 in 100. But a search for eight people waits for the slowest of eight.

> Think first: One calendar read in a hundred takes more than {{search_target}}. Why is that bad news for a meeting of eight?

For the search to be quick, all eight reads must be. The chance of that is 0.99 multiplied by itself eight times. In what's left, {{slow_searches}} of searches, at least one read is slow, and the promise is missed.

{{figure: slowest-of-eight}}

| Option | Verdict |
|---|---|
| Ask all eight at the same time | Breaks: we already assumed that. The search still waits for the slowest |
| Stop waiting, and search without the slow ones | Breaks: someone's day is missing, and we'd offer hours when they're busy |
| Search our own copy of the busy times | Our pick |

So keep a copy of everyone's busy times in our database, for the next two months. A search reads the copy and never calls a calendar. The database answers in milliseconds, so a search fits easily inside {{search_target}}.

The price of a copy is that it goes out of date. We can't ask every calendar for news every few seconds. That's {{people}}, nearly all with nothing new, and each product limits how often we may ask.

Let the calendar tell us instead. When something changes in Omar's calendar, it calls a web address of ours. That's a **webhook**: a call another system makes to ours when something changes.

{{figure: change-arrives}}

The webhook doesn't say what changed. That's why the connector has to ask, on the second arrow of {{fig:change-arrives}}. And calls get lost, so every {{reread_every}} the connector asks anyway. It only gets what changed since last time, so a quiet calendar costs almost nothing.

So the copy is seconds old as a rule, and up to {{reread_every}} old when a call is lost. While a calendar isn't answering at all, it gets older still. That's fine for a suggestion. It isn't fine for a booking, and step 9 deals with that.

Does the copy need a special store? Searches read {{busy_reads}} at the peak, against the {{db_reads}} one database takes. It doesn't.

The people fit. The meeting also needs a room.

## Step 5: Find a room as well {#any-room}

Two London rooms have a camera. On Tuesday, Oak is taken from 13:30 to 14:30, and Elm from 14:30 to 16:00.

> Think first: Ana needs a room too. Can we treat each room as one more person in the merge?

No, as {{fig:all-and-any}} shows. Oak rules out 13:00, and Elm rules out 15:00. With both in the merge, nothing is left. Yet Elm is free at 13:00, and Oak at 15:00.

{{figure: all-and-any}}

The merge finds hours when *everyone* is free. That's right for people, since all of them must come. But only one room has to be free, and any one will do.

So rooms never go into the merge. Work in two passes:

1. Find the times that work for the people. A long gap holds many, so try a start every half hour.
2. For each start, look for a room that's big enough, has the camera, and is free. Take the smallest that fits, so big rooms stay free for big meetings.

Nobody can book a room except through us, so room bookings are in our own database, and never an old copy.

The cost is small. One read brings the office's rooms and all their bookings for the week, and an office has tens of rooms. So every start is checked against that one answer. A time with no free room isn't offered, unless Ana says the room is optional.

Over the week, four times now work for everyone, each with a room. Ana wants a short list.

## Step 6: Put the kindest times first {#worst-off}

Tuesday 13:00, Tuesday 15:00, Wednesday 12:00 and Thursday 14:00 all work. But at 15:00 on Tuesday, it's seven in the evening for Omar.

> Think first: Tuesday at 13:00 costs each of the three one awkward hour. Thursday costs Omar two and the others none. Which goes first?

"Can meet" isn't "likes to meet". So each person also sets the hours they like. Ana and Ben like 9:00 to 18:00, and Ana keeps 13:00 to 14:00 for lunch. Omar likes 8:00 to 17:00.

Then count each person's awkward hours: how far, in hours, the meeting reaches past the nearest edge of the hours they like. Wednesday 12:00 in London is 7:00 for Ben. That's two hours before his 9:00, so it costs him two. A meeting on a lunch hour costs one.

{{figure: awkward-hours}}

There are three ways to pick the best one.

| Option | Verdict |
|---|---|
| The earliest first | Breaks: a 7:00 start for Ben would beat a kinder time the next day |
| The smallest total first | Works at a cost: best for the group, but one person may carry all of it |
| Judge each time by the person it treats worst | Our pick |

Look at the totals in {{fig:awkward-hours}}. Wednesday and Thursday cost two, and Tuesday 13:00 costs three. So by total, Tuesday loses, and one person pays the whole two alone.

Now look at the worst off. On Tuesday at 13:00, nobody is put out by more than one hour. Every other time puts somebody out by at least two. So Tuesday goes first.

Judging each choice by its worst case is called **minimax**. If two times tie, the smaller total goes first, and then the earlier one. And the times we show never overlap, or a long free morning would fill the list with nearly the same hour.

It's a choice. In a meeting of thirty, it can put out many people to spare one, so a company can switch to the total.

But Wednesday and Thursday tie. One costs Ben two hours, and the other costs Omar two.

## Step 7: Share the awkward hours over the weeks {#take-turns}

On this meeting alone, neither is fairer than the other. And there's a worse case. Suppose Omar's time always cost two and Ben's three. They'd never tie, and Omar would pay every week.

> Think first: One time costs Ben two hours, the other costs Omar two. Is there anything that can tell them apart?

The past can. Last week, Omar stayed an hour late for another meeting.

One meeting can't always be fair, but many can. So the scheduler remembers. Each booked meeting keeps the awkward hours it cost each person. A search adds up what each one carried over the last {{carry_weeks}}, and adds what this time would cost.

Then it judges by the worst off, exactly as before. Omar starts at one, and Ana and Ben at zero.

{{figure: turns}}

Thursday drops, because Omar would end up carrying three. Tuesday 13:00 and Wednesday now tie at two. When that happens, they keep the order step 6 gave this meeting alone, before the past was added. That puts Tuesday first.

So Ana sees Tuesday 13:00, Wednesday 12:00, Thursday 14:00. If she can't do Tuesday, it's Ben's turn before Omar's.

Now go back to the worse case, where Omar's time costs two each week and Ben's three. Omar goes first. The next week his time would bring him to four, and Ben's would bring Ben to three. So it's Ben's turn.

The cost is a list that can surprise Ana, since the same three people get a different order next month. And someone could bend it by liking very few hours. Go deeper has the guard.

Ana has three good times. She picks Tuesday 13:00, in Elm. She isn't the only one booking.

## Step 8: Take the time only if it's still free {#one-claim}

At the same moment, Ravi picks 13:30 on Tuesday for a call with Omar. Both lists said Omar was free. Both were right when they were shown.

> Think first: Ana and Ravi both want Omar on Tuesday, half an hour apart, at the same moment. What makes sure only one gets him?

We could hold all three times for Ana while she chooses. But then every open list blocks three hours for everyone on it, and most lists lead to no booking. So use **optimistic locking**: hold nothing while someone decides, and check at the moment of saving.

| Option | Verdict |
|---|---|
| Look once more, then write | Breaks: both look, both see Omar free, and both write |
| A version number on each person's calendar, checked on every write | Works at a cost: it's safe, but any change to Omar's week refuses Ana, even one on Friday |
| One rule in the database: no overlaps | Our pick |

A booking writes a **claim** for each person and one for the room. A claim is a row that says who is taken, from when, until when. Then the database holds one rule: two claims for the same person or room may not overlap. In SQL, that rule is an **exclusion constraint**.

```sql
CREATE EXTENSION btree_gist;  -- lets one index compare names as well as times

CREATE TABLE claims (
  who        text,        -- a person or a room
  during     tstzrange,   -- from the start, up to but not including the end
  meeting_id uuid,
  EXCLUDE USING gist (who WITH =, during WITH &&)   -- same who, overlapping: refused
);
```

A `tstzrange` is a stretch of time, stored as one value. `&&` means "overlaps". And `gist` is the kind of index that can find overlaps quickly.

{{figure: omar-claims}}

A key on the person and the start time wouldn't do. 13:00 and 13:30 are different starts, so both would go in. The rule in {{fig:omar-claims}} compares whole stretches. And since a claim leaves out its own end, one meeting can start just as another finishes.

Ana's booking is four claims: Ana, Ben, Omar and Elm. They're written in one **transaction**, a group of writes the database saves all together or not at all.

{{figure: same-moment}}

Ana's four go in. Ravi's claim on himself is fine, but his claim on Omar is refused, so the database takes both back out. He's told the time has just gone, and gets a new list.

From now on, a search counts claims as busy too, so an unanswered invite still holds its hour.

All of this leans on one database that sees every claim. Bookings write {{booking_writes}} at the peak. With the changes to the copy, that's {{all_writes}}. It fits in the {{db_writes}} one database takes.

Claims stop two of *our* bookings from colliding. They know nothing about what Ben has just put in his own calendar.

## Step 9: Check the real calendars before booking {#ask-source}

Suppose Ben put a school visit in his calendar one minute ago, at the hour Ana is about to book. The webhook is still on its way. Our copy says he's free.

> Think first: Our copy says Ben is free. Is that enough to book him?

It's good enough to suggest from. It isn't good enough to book from. So when Ana presses Book, the booking service asks each person's calendar again, live, about that one hour.

The calendar is the **source of truth**: the one place that's right when two copies disagree. If it says Ben is busy, he's busy, whatever our copy says, and Ana gets a new list.

{{figure: book-check}}

Step 4 threw live reads out of the search, where people look again and again. A booking happens once per meeting. It takes as long as the slowest calendar, usually a second or two, and Ana expects a moment's wait there.

If a calendar hasn't answered in {{book_wait}}, we don't book. Ana is told whose calendar we couldn't check. She can try again, or choose to book unchecked, which Go deeper covers.

The check and the claims do different jobs. The check catches what people put in their own calendars. The claims catch our other bookings, which no calendar may show yet.

One gap is left, and no design closes it. Someone can add an event in the instant after we asked, or an hour later. No outside calendar lets us lock it. So step 11 notices that instead.

First, the guests have to hear about the meeting.

## Step 10: Send every invite, even after a crash {#send-invites}

Ana's claims are saved. Then the server crashes, before it sends a single invite. Elm and three people are held for a meeting nobody has heard of.

> Think first: The booking is saved, and the server crashes before sending the invites. How do they still go out?

Sending first is worse. If Omar's claim is then refused, three people hold an invite to a meeting that doesn't exist. Sending inside the transaction doesn't work either: the database can take back its own rows, but not an event already in Ben's calendar.

So write the invites down. The booking saves one row per person, "Omar: not sent yet", in the same transaction as the claims. That list is an **outbox**: messages still to send, saved in the same step as the change they're about.

{{figure: crash-between}}

A sender reads the list and adds the event to each calendar. It keeps trying until each one says yes, then marks the row as sent. The meeting and its invites are saved together, or neither is. The events follow, usually within seconds.

Several senders run at once, so two could pick up the same row. So a sender first takes the row for itself, in one atomic step: "mine for {{lease}}". That's a lease. Each call to a calendar is cut off after {{book_wait}}, so the lease outlasts the work.

And each person has one row per meeting, which says what their calendar should show now. If Ana moves or cancels, that same row changes. A sender marks it as sent only if it hasn't changed meanwhile. So an old invite is always followed by the newest word.

But a sender can crash too, after adding the event and before marking the row. Once its lease runs out, the next one would add it again.

So every event carries our mark: a code made from the meeting and the person. Some calendars let us choose the id an event gets. There the mark is the id, and adding it twice changes the same event. In the others the mark is a tag on the event, and the sender looks for it before it adds.

If a slow calendar still ends up with two, the connector sees both, and the extra one is deleted.

The mark has two more uses. For events that carry it, and only those, the connector also reads the answer: yes, no, or nothing yet. And a search skips them in the copy while they sit at the hour we claimed, since the claim already covers it. If Omar drags one to another hour, it counts as busy like any other.

The cost is a short stretch in which Omar's hour is claimed and his calendar doesn't show it. If his calendar is down, that lasts longer, and Ana sees "Omar: not delivered yet". After {{give_up}} the sender stops, mails Omar the invite, and tells Ana. Each person must now also let us add events, on top of the reading from step 2.

Omar has the invite. He hasn't answered. And his calendar is still his own.

## Step 11: Notice when someone takes the time {#late-clash}

An hour later, Omar's manager puts a client call straight into his calendar, Tuesday 13:00. No claim can refuse that. The call never came through us.

> Think first: While the invite waits, Omar's manager puts a call in his calendar at the same time. What can the scheduler do?

It can't stop the call, so it must notice it. We hold two records of Omar's Tuesday: our claims, and our copy of his calendar. Comparing two records and fixing where they differ is called **reconciliation**.

A clash checker does the comparing. Every new entry is saved with a flag, "not checked yet". The checker looks for a claim at the same time. Then, in one step, it clears the flag and saves any question it has to ask. If it crashes halfway, the flag is still there, and another checker picks the entry up.

It skips an event that has our mark and sits at the hour we claimed. Otherwise every meeting of ours would clash with itself. An event of ours that was dragged elsewhere isn't skipped.

This is why step 2 asked for one entry per event. In ready-made ranges, Ana's meeting and the client call would be one busy hour, and we'd see nothing.

{{figure: client-call}}

A new booking needs the same look, so it's saved with the flag too. Here's why both are needed.

Suppose the client call and Ana's claims are saved at almost the same moment. The checker looks at the call just before her claims are in, and finds nothing. Then it looks at her booking, and finds the call. Each is saved first and checked second, so whichever comes last meets the other.

Omar is asked first, by mail: can you still make Ana's meeting? He may prefer to skip the client call. The question is saved with a deadline: {{clash_wait}}, or {{last_call}} before the meeting if that's sooner. If he says no, or nothing by then, Ana is told and gets a new list.

Say she picks Wednesday. A move is a booking like any other, so it runs step 9's live check on the new hour, ignoring this meeting's own event. Then, in one transaction, the old claims go, the new ones come in, and each invite's row gets the new hour. If Wednesday has gone too, nothing changes, and Tuesday and Elm are still hers.

The scheduler never moves a meeting by itself. Ana and Ben have planned around Tuesday.

The cost is a delay. We usually notice within seconds, and within {{reread_every}} if the webhook was lost, as long as his calendar answers. Until then, Ana believes in an hour that Omar has lost.

So here's what we can promise. Two bookings of ours never overlap. An outside event can still land on one, and then someone is asked about it.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Here's a search.

{{figure: flow-search}}

And here's a booking, on a normal day.

{{figure: flow-book}}

One database keeps it all. A person's awkward hours sit on their claims, so the claims a search already reads also say what each one has carried.

{{figure: stores}}

No server here keeps anything of its own between requests, so each part runs as two or more copies. If one stops, another carries on, since the work still to do is in the database.

## In the interview {#interview}

Say the split early: a suggestion is a guess, and a booking is a check. Then spend your time on the booking, where most of the questions come. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: whose calendars, who may see what, what fair means |
| 10 | Steps 1 to 4: the merge, busy times only, time zones, the copy |
| 9 | Steps 5 to 7: rooms, and fair suggestions |
| 12 | Steps 8 and 9: claims, and the live check |
| 8 | Steps 10 and 11: the invites, and a clash that comes later |

Don't open with the sums. Give them when you say that one database is enough.

Expect a push on one of these. Each is answered under Go deeper.

- What if no time works for everyone?
- How does it work for a meeting that repeats every week?
- What if someone never answers the invite, or Ana cancels?
- What if a calendar is down when Ana presses Book?
- What if the database fails right after it said yes?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one meeting, and fixed each place where it got stuck.

1. Three calendars: merge the busy times, and read the gaps.
2. Private details: ask when, never why.
3. Time zones: a person's night is one more busy block.
4. Slow calendars: search our own copy.
5. Rooms: everyone must be free, but any one room will do.
6. No perfect time: judge by the worst off, and count what each person carried before.
7. Two bookings at once: one rule in the database, no overlaps.
8. An old copy: ask the real calendars before booking.
9. A crash: save the invites with the claims.
10. A clash that comes later: notice it, and ask.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### When no time works for everyone {#nobody-free}

Add Mei, in Sydney, to Ana's meeting. {{fig:all-but-one}} shows when each of the four can meet. There's no hour with all four in it, on any day, so searching a longer stretch won't help.

{{figure: all-but-one}}

Don't return an empty list. Relax one rule at a time, and say which one:

1. Leave out the people Ana marked as optional. They're counted after the merge, not in it, so each time says how many of them can come.
2. Offer the times that miss the fewest people, and say who would miss. From 8:00 to 9:00 UTC only Ben can't come, and from 12:00 to 16:00 only Mei can't. Whoever misses it gets notes, or a second, shorter call.
3. If meetings block the week, not time zones, search a longer stretch.

"Mei can't come at 13:00" tells Ana when Mei is busy, which Mei has allowed. It never says why.

### A meeting every week, and the clocks change {#weekly}

Say Ana's meeting repeats, every Tuesday at 13:00. One question comes first: whose 13:00? A series follows one clock, and here it's Ana's, in London.

New York and London don't change their clocks on the same day. In 2027, New York moves on 14 March and London on 28 March. In between they're four hours apart, not five.

{{figure: march}}

So for two weeks, Ben joins at 9:00 instead of 8:00. Dubai never changes its clocks. So from 28 March, Omar joins at 16:00 instead of 17:00.

That's why a series is stored as a rule: every Tuesday, 13:00, London. Each week's meeting is worked out from the rule, on its own date, and turned into UTC then.

Each week gets its own claims, for the next two months, and a nightly job adds the week that comes into range. If one week clashes, only that week is moved, and Ana is asked. The rest of the series stands.

### A no, a cancel, or no answer at all {#no-answer}

A meeting that isn't going to happen must give its hour back.

**Ana cancels.** One transaction marks the meeting cancelled, drops all its claims, and changes each person's outbox row to "remove the event". Elm is free the moment that saves. The awkward hours sit on the claims, so they go too.

The events take a little longer to go. Until then, searches and live checks ignore events that carry a cancelled meeting's mark. The sender gives up on a late invite, but never on a removal. If a slow "add" lands after it, the connector sees an event that shouldn't be there, and the sender removes it again.

**Omar says no,** or deletes our event in his own calendar. Both reach us as a change to an event that carries our mark. His claim goes at once, and Ana is told. She can go ahead without him, or pick a new time.

**Omar drags our event to another hour.** We don't follow him, since that would move the meeting for one person. The event no longer sits at the hour we claimed, so the checker sees it, and asks: are you still coming at 13:00? It waits while an invite of ours is unsent, or our own move would look like a drag.

**Omar says nothing.** His claim still holds, and so does Elm's, so a reminder goes out the next day. If there's still no answer a day before the meeting, Ana decides: keep it, move it, or go ahead without him. Nothing is released behind her back.

### Someone who likes only two hours a day {#bend-the-rules}

The fair order trusts what people say they like. Suppose Omar says he likes only 10:00 to 12:00. Then nearly every time looks awkward for him, and the list bends his way.

Three guards help. Liked hours must cover a minimum, say six hours of a working day. One meeting adds at most, say, four awkward hours to anyone. And each person can see their own total, and how it was counted, but nobody else's.

Busy people need care too. Someone in thirty meetings a week carries more than someone in three, so their total can sit above everyone's. Then they're the worst off at every time, all the times tie, and nobody else's past counts.

So on a tie, compare the second worst off too, and only then fall back to step 6's order. When people's weeks differ a lot, compare awkward hours per meeting instead.

### When a calendar stops answering {#calendar-down}

Omar's calendar product has an outage. What still works?

**Search** goes on from the copy. Past {{reread_every}} without an answer, the list says so: "Omar's calendar was last checked at 9:10".

**Booking** needs the live check, so it stops after {{book_wait}}. Ana can wait, or book anyway with Omar marked "not checked". Our claims still protect him from our other bookings. When his calendar is back, the connector fetches what changed, and the clash checker compares it as usual.

**Invites** wait in the outbox. The sender waits longer after each try, with a little randomness, so a calendar that's just come back isn't hit by everything at once.

What if someone disconnects us, or never connected? We delete any copy we have. They get the invite by mail, and Ana sees that we can't tell when they're free.

### Book pressed twice {#press-twice}

Ana presses Book, and her Wi-Fi drops the answer. The page sends the request again. Without care, her own first claims refuse her second try. She'd read "this time has just gone" about her own meeting.

So the page makes the meeting's id before the first press, and every retry carries the same one. It's an **idempotency key**: an id sent with a request, the same on every retry, so the work happens once.

The booking service looks for that id first. If a meeting with it exists, it returns that meeting. If two tries arrive at the same moment, the meeting's row goes in before the claims, and its id is unique. So the second try waits for the first, meets its row, and returns the same meeting.

The order of the claims matters too. Each booking writes its claims sorted by who they're for. Otherwise two bookings could each hold a row the other is waiting for.

### When the database fails, or fills up {#database}

Everything rests on one database, so it needs a **standby**: a second database that follows the main one, ready to take over.

A standby can copy each change a moment later, or before the main one says yes. Later is faster. But if the main one dies in between, its last claims are gone. Ana was told "booked", and Ravi can now book the same hour.

So every booking is on the standby before Ana hears yes. That adds a few milliseconds, to an action that already takes a second.

If the standby itself stops, bookings would wait on it. So keep two, and wait for either one. When the main one dies, promote the standby that's further ahead, since only that one is sure to have the last booking. And cut the old main off first, so it can't come back and take bookings of its own.

Searches can read from a standby too, since a suggestion may be a little old. That takes most reads off the main one.

When one database really isn't enough, split it by company. Nearly all meetings stay inside one company, so their claims still meet in one place. A meeting between two companies is then the hard case. Its claims sit in two databases, and no single transaction covers both.

So write both sides as "held" first. If either is refused, let the other go.

If both are in, save one row in Ana's database: "this meeting is on". That row is the decision, and only then does she hear yes. Then confirm both sides.

What if the service crashes halfway? A held claim still blocks its hour, so a job looks for holds older than a minute. If the decision is there, it confirms both sides. If not, it first saves "called off", so a late yes is refused, and then deletes both holds.

The cost: while Ana's database is down, the other company's people stay held. So stay on one database while it fits.
