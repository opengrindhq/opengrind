## The question {#question}

Design a shared calendar. People make events, invite others, and answer yes, no or maybe.

A meeting can repeat, and each invitee sees it in their own time zone. Colleagues can see when you're busy, but never what you're doing. And every phone, laptop and browser stays in step, with no meeting shown twice and none lost.

{{figure: question}}

We'll follow one meeting the whole way. Priya, in London, makes Planning: every Monday at two in the afternoon, with no end. Priya invites Dev in New York, and Ana, Tom and Lin in London.

Keep one problem in mind. On 5 Nov, Priya also invites Dev to a one-off Offsite on 14 Jan, and Dev's phone shows it.

Then Dev puts the phone in a drawer, from 9 Nov to 24 Dec. Meanwhile Priya deletes the Offsite. When the phone wakes up, does the Offsite go away? Step 10 answers it.

## What we're building {#scope}

Ask before you design.

| You ask | They say |
|---|---|
| How many people, and how many events? | {{active_users}} a day, making {{new_events_per_day}}. Each event is changed about {{edits_per_event}} later. |
| How many people on an event, and how many devices each? | About {{attendees_per_event}}, counting the organizer, and {{devices_per_user}} each: phone, laptop and the web. |
| What can repeat? | Daily, weekly and monthly rules, some with no end. A person can change one occurrence, or this one and every later one. |
| How do time zones work? | An event is set in one zone, and each invitee sees it in their own. A weekly meeting at two stays at two across a clock change. |
| What may a colleague see of my time? | With permission, only when you're busy. Never titles, places or names. A few seconds' delay is fine. |
| How long can a device be away? | A phone can sit in a drawer for up to {{offline_days}}, and must still catch up. |
| What's the largest invite? | A company-wide meeting of up to {{all_hands}}. |

It must take {{peak_view_qps}} at peak, the busiest hour of the day, each one a quick read. A change reaches every invitee within seconds, and a phone away for weeks still ends up exactly right.

We're not building room booking, which comes back in Go deeper. Nor video links, search, working hours, importing other calendars, sending reminders, or the screens for sharing a calendar.

## Step 1: Show a person's week {#one-table}

Priya makes Planning for Monday 19 Oct, at two in the afternoon, and opens the week. The meeting must be there, at the right time.

> Think first: What's the least we need to store so Priya's week opens with the meeting in it?

Start with one table of events. Each row has an id, the calendar it's in, a title, a start and an end. A calendar is one person's set of events.

Every time is stored in **UTC**: one world clock that never changes for summer or winter. Two in London on 19 Oct is 13:00 UTC, and the app shows it in each viewer's own time.

Opening a week is one range query: this calendar's events that start before the week ends, and end after it starts. One ending at midnight, just as the week starts, only touches it, so it's out.

```sql
-- Priya's week of 19 Oct, Monday 00:00 to the next Monday 00:00
SELECT id, title, start_utc, end_utc
FROM events
WHERE calendar = :priya
  AND start_utc >= :week_start - :longest   -- only events up to this long are read here
  AND start_utc <  :week_end
  AND end_utc   >  :week_start;
```

The database keeps an index on calendar and start: a sorted list it can jump into at any point. But "starts before the week ends" alone would reach back over every past event.

So this query reads only events up to {{longest_event_days}} long. Any of those that touches the week starts no earlier than that before it, so the read is a short slice. Longer events are rare, and step 2 gives them their own index.

{{figure: week-query}}

In {{fig:week-query}}, the Design summit started before the week, and still shows. The Budget review is in the slice but ended before the week, so the last line drops it.

One row per meeting is fine while every meeting happens once. But Planning is every Monday, with no end. What row do we write for that?

## Step 2: Store a meeting that never ends {#rule}

A row for each Monday has no last row to write.

> Think first: Planning repeats every Monday and never ends. What do we store, and when do the Mondays get worked out?

| Option | Verdict |
|---|---|
| A row for every occurrence | Breaks: an endless series has no last row. Even with an end, a weekly series kept {{retention_years}} is {{instances_per_series}}. |
| Rows for the next year, with a nightly job adding more | Works at a cost: one change to the series rewrites a year of rows |
| One row with a rule, worked out when a week is opened | Our pick |

Across every event we keep, a row per occurrence comes to {{eager_over_lazy}} the rows of one row per event. {{fig:row-count}} draws the two to scale.

{{figure: row-count}}

So we store the series as one row with a **recurrence rule**: a rule, such as every Monday, that says when a meeting repeats. Calendars share a standard text for it. Below, `FREQ=WEEKLY;BYDAY=MO` reads "weekly, on Mondays".

```json
{"id": "planning", "title": "Planning",
 "first_start": "2026-10-19T13:00Z", "length": "1h",
 "rule": "FREQ=WEEKLY;BYDAY=MO",
 "last_end": "9999-12-31T00:00Z"}
```

The last end is when the last meeting ends, far in the future when there's none. A series can run for ever, so it can't fit step 1's bound on length.

Series get their own index instead, on calendar and last end. A week reads the series still running after it starts, and drops those that start after it ends. One-offs longer than {{longest_event_days}} live here too.

When a week opens, the server works out which Mondays fall inside it. Nothing is stored per Monday.

{{figure: one-week}}

The price is work on every view. A week touches about {{series_per_view}}, and working out one series takes about {{expand_us}}. That's {{view_cpu_ms}} a view.

A core is one processor, and we run each at half load so bursts have room. At {{peak_view_qps}}, that's {{view_cores}}, counting one spare. It's cheap, and storage no longer grows with how long a series runs.

But the first start is in UTC. Is "every Monday at 13:00 UTC" what Priya meant?

## Step 3: Keep the meeting at two when clocks change {#clock-change}

Priya made Planning on 19 Oct, when two in London was 13:00 UTC. London's clocks go back an hour on Sunday 25 Oct.

From then on, 13:00 UTC is one o'clock in London. Planning has moved an hour for everyone there.

> Think first: Planning is at two in London. The clocks go back next Sunday. What should change on Monday, and what must not?

{{figure: two-clocks@utc-row}}

{{fig:two-clocks}} shows the drift. New York's clocks go back a week later, so Dev sees Planning drift to eight on 2 Nov.

| Option | Verdict |
|---|---|
| One fixed UTC time | Breaks: it drifts an hour in London at each clock change |
| A local time with a fixed offset from UTC, such as +01:00 | Breaks: 14:00 at +01:00 is always 13:00 UTC, so after 25 Oct London sees one o'clock |
| A wall-clock time with a zone id, worked out in that zone | Our pick |

So we store what Priya meant: a wall-clock start, the time London's clocks show, 14:00. Beside it goes a **time zone id**, Europe/London: the name of a region whose clock changes are kept in a shared zone database. The server works out each Monday at 14:00 in London, and only then turns it into UTC.

On 19 Oct that's 13:00 UTC, nine in New York.

On 26 Oct, London has changed and New York hasn't: 14:00 UTC, ten for Dev. By 2 Nov both have changed, and Dev is back at nine.

{{figure: two-clocks@london-row}}

Dev sees Planning move for one week, and that's right. The meeting is in London. Holding it at nine for Dev would move it for the four people there.

One-offs are stored this way too. If London changed its clock rules before the Offsite on 14 Jan, a stored UTC time would be an hour off, and the wall time wouldn't. Step 1's UTC start and end stay on the row, worked out from the wall time, for the indexes.

The catch is that countries change their clock rules. Each update to the zone database means working out again every UTC time taken from it.

So two in London stays two. Next, Priya moves just the 2 Nov Planning to three, and the rule has no room for one Monday's change.

## Step 4: Move one Monday, or every Monday from here {#one-occurrence}

Only that Monday moves. Every other Monday stays at two.

> Think first: Priya moves one Monday to three. How does a view know that Monday changed, without touching the others?

| Option | Verdict |
|---|---|
| Cut the Monday out of the series, and make it a separate event | Works at a cost: it no longer belongs to the series, so a later change, such as a new title, misses it |
| Key the change by its new time, three o'clock | Breaks: the rule still makes 2 Nov at two, and nothing says that Monday was replaced, so it shows twice |
| A row keyed by the time the rule would have given it | Our pick |

A changed occurrence is a row of its own, an **override**. Its key, the values a view finds it by, is the series and the time the rule would have given it: 2 Nov at 14:00 London. It holds what changed, here a start of 15:00.

{{figure: series-line@moved}}

When a week is worked out, the rule makes 2 Nov at two, finds the override, and uses it instead. A cancelled Monday is an override that says cancelled.

A Monday can also move to another week, say to Tuesday 10 Nov. The week of 9 Nov never works out 2 Nov, so it would miss that override. So overrides are indexed by their new time too, and a week reads those whose old or new time touches it.

"This and every later one" is a different change. Say Priya moves every Monday from 16 Nov to three.

One save ends the old series on Sunday 15 Nov, and starts a new one on 16 Nov at three. The new rule makes three, not two, so the same save rekeys each later override to three on its date, under the new series. The 2 Nov override stays with the old one.

{{figure: series-line@split}}

Moving the whole series to three rekeys every override the same way. Dropping them would lose Priya's changes, and bring back Mondays Priya had cancelled.

Overrides make each view read a little more, though most series have few.

So far, everything lives in Priya's calendar. But Dev, Ana, Tom and Lin must all see Planning, and its moved Monday, in theirs.

## Step 5: Put the meeting in every invitee's calendar {#invite}

Dev opens a week in New York. Planning must be there, and Dev must be able to say yes.

> Think first: Dev opens a week. Where does Planning come from, and how many machines does that read touch?

The calendars of {{active_users}} don't fit on one database. So we split them across machines by calendar id, each a shard: one slice of the data. Dev's week is one read on Dev's shard. But Planning lives on Priya's.

| Option | Verdict |
|---|---|
| One event, plus a pointer in each invitee's calendar: a row naming the event and its machine | Works at a cost: Dev's week follows up to {{series_per_view}} pointers to organizers' machines |
| A copy of the event in each invitee's calendar | Our pick |

With pointers, a week reads many machines, as slow as the slowest: up to {{pointer_reads}} at peak.

With copies, a view stays one read, and changes cost {{peak_copy_qps}} at peak. Views far outnumber changes, so we copy.

Copies take room. Each event is kept once per person on it, about {{attendees_per_event}}, so events come to {{copy_storage}} over the years we keep them.

Writing a copy of one change into each invitee's calendar is called **fan-out**. Each copy holds the rule, the zone and the overrides, so Dev's machine works out Dev's week alone.

{{figure: five-calendars}}

A copy has two owners. Priya owns the event, and Dev owns Dev's answers: yes, no or maybe, to the series or one Monday. So answers live in their own table, keyed by the event and, for one Monday, the rule's time. A copy never writes it, and a split series takes its answers along.

Dev's yes is saved in Dev's table first, with a number Dev's calendar raises on every answer. Then it goes to Priya's table, which keeps only a newer number, so a yes then a no can't land reversed.

Priya's machine then passes it on to the other copies, except on the company-wide meeting, as Go deeper explains.

For now, saving Planning writes Priya's event, then each copy in turn, for up to {{all_hands}}, and only then answers Priya. What if the server dies halfway?

## Step 6: Survive a crash halfway through the invite {#outbox}

The server writes Priya's event, Dev's copy and Ana's, then dies.

> Think first: The server dies after Priya's event and two of the four copies. Who has Planning, and what finishes the job?

{{figure: crash@halfway}}

Nothing records that the copying isn't finished. Priya's app may be closed, and nothing on the server picks the work up, so Tom and Lin never see Planning.

> Know first: a transaction is a group of writes on one database that all happen or none do, even through a crash. It holds on one machine only, so it can't span five calendars on five machines.

| Option | Verdict |
|---|---|
| Write the copies inside the request | Breaks: a crash after two copies leaves two people without Planning, and nothing resumes the work |
| Save the event, then put a message on a queue | Breaks: a crash between the two loses the message |
| Save a task with the event, in one transaction | Our pick |

A queue is a separate system that holds messages for workers, so the event can be saved and the message never sent.

So the transaction holds only what lives with Priya's calendar: the event, and a task, "copy Planning to these four calendars". Then the server answers Priya. This is a **transactional outbox**: a task saved in the same transaction as the change it must carry on.

Fan-out workers do the rest. Each calendar machine has workers that take its tasks, write each copy, and mark the task done.

Taking a task gives the worker a lease: a claim that runs out after half a minute, on the database's clock. If the worker dies, another runs the task again from the start. A task that keeps failing retries with longer waits, and alerts the people running the service.

{{figure: crash@task}}

Dev's answer travels the same way: Dev's yes and a task, "write this answer to Priya's event", saved in one transaction on Dev's machine.

Workers also keep big invites off the request. A lane, one worker writing copies one after another, manages about {{apply_rate}}. So the company-wide meeting, {{all_hands}}, takes one lane {{fanout_s}}.

A save should answer within {{save_wait_s}}, and now it does.

{{figure: lane-time}}

In return, invitees see a change seconds after Priya, longer when workers fall behind. And since tasks rerun, and two for one event can run at once, a copy may get a change twice, or an older one after a newer one.

## Step 7: Apply a change late, twice or out of order {#versions}

Planning is made at version 1. Priya moves 2 Nov to three, which is version 2, then to four, version 3.

Version 2 travels on a slow worker, so version 3 reaches Dev's copy first.

> Think first: Version 3 reaches Dev's copy before version 2. What stops version 2 from winning?

{{figure: two-moves@wrong}}

Applied as they arrive, Dev's copy ends at three, while Priya's says four, for good.

Comparing clocks won't help. Servers disagree about the time, and only Priya's machine knows which save came last. So every save adds one to the event's version, inside the save's transaction. The version is the order.

A task carries the whole event, its version, and the old and new invitee lists. Each copy keeps the version it holds. A worker writes Dev's copy with a **conditional write**: a write that happens only if the stored version is older than the one it brings.

```sql
-- on Dev's machine: insert the copy, or update it only if it's older
INSERT INTO events (calendar, organizer, id, version, body, cancelled)
VALUES (:dev, :priya, :planning, :version, :body, :cancelled)
ON CONFLICT (calendar, organizer, id) DO UPDATE   -- the copy is already there
SET version = EXCLUDED.version, body = EXCLUDED.body, cancelled = EXCLUDED.cancelled
WHERE events.version < EXCLUDED.version;          -- EXCLUDED is the row we tried to insert
-- Dev's answers sit in their own table, which this never touches
```

It's one statement, so the check and the write are one step. Reading first, then writing, would let two workers both read version 1, and the older write land last.

{{figure: two-moves@right}}

Now version 2 after 3 does nothing, and nor does version 3 twice. A copy that doesn't exist yet is inserted.

Deletes need care too. If we drop Dev's row when Priya deletes, a late version 1 finds no row and inserts it, and the meeting comes back.

So a delete keeps the row, marked cancelled, with its version: a tombstone. It stays {{log_days}}, far longer than any task is retried, and step 10 comes back to it. Someone taken off the invite gets one too, since the task names the old list.

The same number guards Priya's own edits. The app sends the version it read, and if Priya's phone saved in between, the save is refused as a conflict.

Answers never touch the version. They carry their own numbers, so Dev's yes can't turn Priya's next edit into a conflict.

Copies may lag, but none goes backwards.

The workers' repeats are safe now. But Priya's laptop can repeat too, and a brand new event has no version to compare.

## Step 8: Save once when a laptop sends twice {#retry-create}

Priya's laptop sends "make Planning" on train wifi. The save works, but the reply is lost, so the laptop sends it again. Now there are two Planning series.

> Think first: The reply to Priya's save is lost, and the laptop sends it again. How does the server know it's the same meeting?

{{figure: lost-reply@twice}}

| Option | Verdict |
|---|---|
| Spot a second Planning with the same title and time | Breaks: two real meetings can share both |
| Check for the request's id, then insert | Breaks: two retries that arrive together both see nothing, and both insert |
| An id the device picks, stored on the event, under a unique constraint | Our pick |

So the laptop picks the new event's id itself, and sends it with every retry. This is an **idempotency key**: an id sent with every retry of one request, so the server can spot a repeat. It comes from a secure random source, one whose values no one can guess, so no two devices pick the same id.

The server stores it as the event's id, under a unique constraint: a rule that the database refuses a second row with the same id. A retry's insert hits it, and the server returns the event as it is now. Check and insert are one step, so two retries at once can't both get in.

{{figure: lost-reply@once}}

The id lives as long as the event, so a create queued on a phone for weeks still can't make a second Planning.

An edit's retry may arrive after another save, with a version that's now old. So each edit carries a request id of its own. The event keeps the ids of its last few edits, and a retry with one of them is answered as saved.

An id is unique only among one organizer's events. That's why step 7 keys Dev's copy by Dev's calendar, the organizer and the id. Someone who reuses Planning's id on their own event lands beside Dev's copy, never on it.

Every calendar now holds the right copy, once. But Dev has a phone, a laptop and the web. How does each of them learn that Planning changed?

## Step 9: Keep every device in step {#sync}

Each device keeps its own copy of Dev's calendar, and must learn what changed, deletes included, without fetching everything.

> Think first: Dev has a phone, a laptop and the web. How does each one learn that 2 Nov moved, and what if one misses the news?

| Option | Verdict |
|---|---|
| Send the whole calendar each time | Works at a cost: {{resync_bytes}} to learn one Monday moved |
| Ask for changes since a time on the device's clock | Breaks: the device's clock and the server's disagree, and two changes can share a time |
| A place in the calendar's own list of changes | Our pick |

So each calendar keeps a change log: a numbered list of every change to it. Any write that changes a calendar appends an entry in the same transaction: Priya's own save, Dev's answer, a copy that changed a row, a delete.

The numbers must commit in order. If 43 landed before 42, a device could read past 42 and never see it. So a write takes the next number from the calendar's counter row, and holds that row locked until it commits. One calendar's writes go one at a time, plenty for one person.

Each device keeps a **sync token**: its place in that list. Dev's laptop is up to entry 43. Dev's phone is at 41.

{{figure: dev-list@places}}

The phone asks for what came after 41, and gets 42, 43 and a new token. No clock is involved, and if the reply is lost, it asks again from 41.

{{figure: dev-list@pull}}

That says what changed, but not when to ask. If every device asked each minute, that's {{poll_qps}}, nearly all answered "nothing new".

{{figure: poll-load}}

So a push gateway tells devices when to ask. It holds an open line to each device, a connection kept open so the server can speak first. A phone with the app closed is woken through its own push service.

When a write to a calendar commits, the gateway sends each of its devices a hint: "ask now". At peak, that's {{peak_push_qps}}.

The hint carries no data, so a lost one costs only time. If the gateway is down, devices learn of changes when the app next opens, or at an hourly check.

The list, kept {{log_days}}, comes to {{log_storage}} across every calendar, far less than sending whole calendars. But Dev's phone is about to be away longer than that.

## Step 10: Bring back a phone that was away for weeks {#long-away}

This is the problem from the start. A laptop away a few days is well inside the list.

{{figure: drawer@inside}}

The phone sleeps from 9 Nov to 24 Dec, {{offline_days}}. Priya deletes the Offsite on 12 Nov.

By 24 Dec, the list goes back only {{log_days}}. It has been trimmed past the delete, and past the phone's place.

> Think first: Dev's phone comes back after {{offline_days}}, and the list only goes back {{log_days}}. What does the phone do, and does the Offsite go?

{{figure: drawer@outside}}

| Option | Verdict |
|---|---|
| Keep the list for ever | Works at a cost: it grows without end, and replaying months of entries is slower than one fetch |
| Fetch everything, and merge: keep whatever either side has | Breaks: the Offsite is missing from the fetch, and a merge keeps what the phone already had |
| Reset: fetch everything, and replace | Our pick |

Why trim at all? A device could ask for rows changed after its number, but only while every cancelled row is kept. Step 7 removes them after {{log_days}}, and the list is trimmed with them. Then nothing on the server says the Offsite existed.

So each list records how far it has been trimmed, say "up to entry 900". The server checks a token against that mark, not against the entries left. A calendar with no recent changes may have no entries left at all, and an empty answer would look like "nothing changed". A token below the mark gets the answer "reset".

The device then does a **full resync**: it fetches the whole calendar, about {{resync_bytes}}, and replaces what it holds. The fetch comes with a new token, read at the same moment as the calendar, so nothing falls between them.

It doesn't merge. The Offsite isn't in the fetch, so the phone drops it, where a merge would keep it.

Edits the phone made while away wait aside, then go again. A new event carries its id, so it can't be made twice. A change carries the version it read, so a stale one comes back as a conflict.

That fetch is rare, and only the device that was away pays. One ask is left: Mia wants an hour with Priya and Dev, and may see only when they're busy.

## Step 11: Show when people are free, and nothing else {#free-busy}

In late October, Mia, a colleague in London, looks for an hour on 2 Nov when Priya and Dev are both free.

> Think first: Mia asks when Priya and Dev are free on 2 Nov. What do we read, and what can the answer never contain?

{{figure: two-answers@app}}

| Option | Verdict |
|---|---|
| Send the full events, and hide the details in the app | Breaks: the titles have already left the server, and anyone calling the server directly reads them |
| Work out busy times from each person's events, and strip them on the server | Works at a cost: every lookup reads titles it must not return, so one bug leaks them |
| A table of busy blocks, with no titles in it | Our pick |

The load is small: {{lookup_qps}}. Even a group of {{big_group}} is only {{onfly_group_ms}} of work, shared across their machines. This choice is about privacy.

The service first checks that Mia may see each person, and skips anyone Mia can't. Then it reads a **busy index**: a table of busy blocks, each a person, a start and an end in UTC, with nothing else. There's no title in it to leak.

The blocks live on each person's own calendar machine. Any write that changes a calendar rewrites that event's blocks for the next {{horizon_days}}, in the same transaction, so a slow worker can't bring back old ones. A daily job adds the day that enters the window.

Answers count too. A yes, a maybe or no answer yet all show as busy, since the person may go. Only a no frees the hour.

Further ahead than {{horizon_days}}, lookups are rare. For those, the busy index also keeps each series' rule, zone and times, with no title, and works blocks out from them.

{{figure: two-answers@table}}

On 2 Nov, London's clocks match UTC, so Planning at three is 15:00 UTC. Priya is busy from 15:00 to 16:00. Dev is busy from 14:00 to 15:00 at the dentist, then for Planning.

Mia's app sees three blocks, and offers 16:00: four in London, eleven in New York.

Blocks trail a change by as long as the workers do: seconds, more at peak. Mia may see an hour free that was just taken. The clash shows when both meetings land, and each person's answer settles it.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. The first is Priya moving one Monday, on a normal day.

{{figure: flow-move}}

1. Priya's laptop sends "move 2 Nov to three", with the version it read and a request id.
2. Priya's machine saves the override, adds one to the version, and saves a task, in one transaction, which also updates Priya's list and busy blocks.
3. A fan-out worker takes the task and, on each invitee's machine, writes the copy if its version is older.
4. The same transaction appends an entry to that calendar's list, and rewrites that person's busy blocks for 2 Nov.
5. The push gateway sends a hint to each of Dev's devices.
6. Dev's phone asks for what came after its token, gets the change, and shows Planning at ten in New York.

The second is Dev opening a week.

{{figure: flow-week}}

1. Dev's laptop asks for the week of 2 Nov, in New York time.
2. The server reads Dev's calendar for events, series and overrides that touch the week.
3. It works out Planning's Mondays in London time, swaps in the override, and turns each into UTC.
4. It returns them in New York time.

The third is Mia finding an hour.

{{figure: flow-lookup}}

1. Mia asks for Priya's and Dev's busy times on 2 Nov.
2. The service checks that Mia may see each of them, and skips anyone Mia can't.
3. It reads their busy blocks, a start and an end each, and returns them.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: time zones, the crash halfway through an invite, and devices that miss changes. Keep scope and free/busy short, and give the invite and its failures the most time.

Don't open with arithmetic. Do a sum only when it decides something: rows per occurrence, work per view, the largest invite, polling against hints. Expect a push on a Go deeper topic.

What each level should show:

{{levels}}

## Recap {#recap}

We followed one meeting, and let each thing that went wrong with it change the design.

1. A week is one range query over events in UTC, with a cap on length.
2. A series is one row with a rule, worked out when a week opens.
3. It's worked out in the event's own zone, so two stays at two.
4. A changed Monday is an override, keyed by the time the rule gave it.
5. Each invitee keeps a copy, and owns their own answers.
6. A task saved in the same transaction makes sure every copy gets written.
7. Versions make late, repeated or reordered copies safe, and cancelled rows keep deletes.
8. An id the device picks makes a create safe to send twice.
9. A change list and a token let each device catch up; a hint says when.
10. A token older than the list gets a reset: fetch, and replace.
11. After a check that Mia may look, a lookup reads busy blocks with no titles.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### A time that happens twice, or never {#missing-hour}

Clocks jump twice a year, and a wall time can land in the jump.

In London on 28 Mar 2027, the clocks go from one straight to two, so half past one that night never happens.

On 25 Oct 2026, they go back from two to one, so half past one happens twice.

{{figure: missing-hour}}

We follow the common choice: a time that never happens moves forward by the jump, to half past two, and a time that happens twice takes the first. One shared library picks, so every server and device with the same zone data agrees.

Dates can be missing too: most months have no 31st. A monthly meeting on the 31st skips them, and the app says so when it's made.

An all-day event, such as a holiday, is a date with no time and no zone. It covers that date wherever the viewer is.

When a country moves its clock rules, a job works out again every UTC time taken from that zone: the index columns and the busy blocks. The wall times stay, which is why we kept them.

### Two people edit at once {#two-editors}

Priya's laptop and phone both read Planning at version 3. Each makes a change.

{{figure: two-editors}}

The laptop saves first, with "read version 3", and the row becomes version 4. The phone then saves, also with "read version 3", and is refused as a conflict.

The phone shows Priya the event as it is now, to redo the change. Nothing is lost unseen. A co-organizer, or a phone's waiting edits after a reset, work the same way.

### Booking into a lagging busy index {#busy-lag}

At peak, the workers may run a minute behind. Say Priya moves the 2 Nov Planning from three to four. For that minute, Priya's busy block still says three.

Mia looks then, sees four free, and books it. Priya sees the clash, and answers one of them no. Nothing is lost and nothing private leaks: it's an ordinary scheduling clash.

To keep the delay short, watch the age of the oldest task not yet done. When it passes a few seconds, add workers.

### When a calendar's machine fails {#store-fails}

Each calendar machine keeps a **read copy**: a copy of its database, kept a little behind, that can answer reads. When the main machine fails, the read copy still opens people's weeks.

{{figure: store-fails}}

Saves fail cleanly until a copy takes over. The app asks the person to try again, and keeps the change on the device, with its id and the version it read.

A copy updated a little after each save can lose the last few when it takes over: a meeting Priya saw saved, then lost. So a save waits until one other copy has it, at a little time per save.

A copy read just after a save may miss the new meeting. So the app shows its own saves at once, and sends its reads to the main machine for a few seconds.

### The company-wide meeting {#company-meeting}

A meeting for {{all_hands}} is one task, and on one lane it takes {{fanout_s}}. So a big task is split into parts of a few hundred invitees each, and many lanes run the parts at once.

At peak, copies arrive at {{peak_copy_qps}}. Each lane writes {{apply_rate}}, and we run lanes at half load. That's {{fanout_lanes}}, with one spare.

Answers are different. Passing each answer to every copy would be {{all_hands}} writes per answer. So a guest list this big stays only on Priya's machine, and is read from there when someone opens it.

If every invitee's devices asked at once, they'd all hit the sync service in the same second. So the gateway spreads the hints over a few seconds.

### Booking rooms {#rooms}

A room is a calendar of its own, on its own machine. Booking it is an invite to the room.

It can't be booked twice for one hour. So one statement on the room's machine inserts a booking only if none overlaps it. Of two people booking at once, the second sees "room taken" straight away.

### Other ways {#other-ways}

A worked-out week can be cached, kept ready for the next open, and dropped on any change to that calendar.

A company spread across the world can home each calendar in one region, a group of data centres near its owner. Reads stay local, and an invite to another region travels there as a task.

An invite to a team can store the team once, and expand its members when copying. Then the team's own changes become tasks, so a newcomer gets a copy.

The push gateway is many machines, each holding many open lines. A small table records which machine holds each device's line, so a hint goes to the right one.

Reminders can read the same change lists, and fix each person's next few reminders when a change comes through.
