## The question {#question}

A shop hands a parcel to a delivery company. On its way to the customer, the label is scanned at each depot and on each van. The customer opens a tracking page and wants to see each step so far, in order. Design the system between the scanners and that page.

{{figure: question}}

We'll follow one parcel all the way. Lena orders boots from a shop in Bristol. Her parcel, number 308, goes through the Bristol depot, the Birmingham hub and the Leeds depot, then onto a van to her door.

Plenty goes wrong on the way. One scan comes two hours late, and twice. One has the wrong time on it, and one never comes at all. On Tuesday, nobody is home. Lena's page has to tell the true story anyway.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many parcels a day, and how many scans for each? | About {{parcels_per_day}}, each scanned about {{scans_per_parcel}} on its way. |
| How many people look at once? | On a busy morning, about {{open_pages}} are open at the same time. |
| How soon should a new scan show on a page that's open? | Within a minute, when the scanner has signal. |
| Do scanners always have signal? | No. A van can be out of reach for hours. Scanners can keep scans and send them later. |
| Do we know the stops in advance? | Yes. The booking lists the planned stops, and the latest time for each. The plan can change on the way. |
| Can a parcel go back? | Yes. When nobody is home, the van takes it back to the depot, and tries again the next day. |
| Should customers see the van moving on a map? | No, only the steps. |
| How long do we keep a parcel's history? | {{keep_days}}. |

So the page must do three things. It shows each step with its place and time. It shows the steps in the order they really happened, whatever order the scans arrive in. And it says so when a scan is missing or overdue, without ever inventing one.

It must also be quick for everyone who looks at once. And a scan we said we saved must not be lost when a server or the database dies.

We're not building the van's live position, an arrival time to the minute, route planning, or texts about each step.

## The numbers that matter {#numbers}

Two sizes decide this design: what the scans write, and what the open pages read.

In the busiest hour, the scans cost {{peak_writes}}. That counts every row we write to save a scan and make its page. One database takes about {{db_writes}}, more than twice as much. So no step here splits the scans over many databases, or queues them up for speed.

The open pages ask for far more: {{page_reads}}. One database can read about {{db_history_reads}}, where a history is all of one parcel's scans. That's half of what we need, and step 8 deals with it.

But first, the page has to be right.

{{all-numbers}}

## Step 1: Show where the parcel is now {#last-status}

Lena opens the page and wants one answer: where is my parcel? Start with the least that can tell her.

> Think first: Lena types in her parcel's number. What's the least we must store to tell her where it is?

One table, with a row for each parcel. The row is made when the shop books the parcel, and it holds the parcel's status.

A **scanner** is the small device that drivers and depot staff point at a label. It reads the parcel's number. Each scan tells our server which parcel, what happened, and where. For now, say every scan reaches us the moment it's read.

```sql
UPDATE parcels SET status = 'At Bristol depot' WHERE number = '308';
```

A driver collects parcel 308, and the row says "Collected". The Bristol depot scans it, and the row says "At Bristol depot". Lena's page reads that row by the parcel's number.

{{figure: status-row}}

{{fig:status-row}} also shows the cost. Each scan wipes out the one before it. Lena can see where her parcel was last scanned, but not the steps that led there.

## Step 2: Show every step of the trip {#every-scan}

The page must show each step from pickup to doorstep, with its time. The row holds only the last one.

> Think first: The page must list every step. What do we change about how a scan is saved?

Stop changing a row, and start adding lines. Each scan becomes its own line in a table, and no line is ever changed. A table like this is an **event log**: a list we only add to, one line for each thing that happened. From here on, we'll call it the log.

A line says which parcel, what happened, where, and when we saved it. The status needs no row of its own any more. The last line is the status.

{{figure: scan-lines}}

Lena's page asks for every line of parcel 308.

```sql
SELECT what, place, saved_at
FROM scans
WHERE parcel = '308'
ORDER BY saved_at;
```

An index on the parcel's number keeps this quick. An index is a sorted list on the side that says where each parcel's lines are, so the page never searches the rest.

Why not a column for each step: collected at, depot at, delivered at? A parcel that goes out for delivery twice would need the same column twice.

The cost is a table that only grows. {{keep_days}} of scans is about {{log_bytes}}, which fits on one database's disks.

But look at how the lines are ordered: by the time we saved them. That's right only if scans arrive in the order they happen.

## Step 3: Put a late scan in its place {#scan-time}

They don't. The driver who collected parcel 308 at 17:10 had no signal. His scanner kept the scan, and sent it at 19:20.

By then, the Bristol depot had scanned the parcel too, at 19:00. So Lena's page goes from "At Bristol depot" back to "Collected".

> Think first: At 19:20 a scan arrives that was read at 17:10. The page already shows one from 19:00. What should Lena see?

She should still see "At Bristol depot", with "Collected, 17:10" now listed before it. Three ideas come up here.

| Option | Verdict |
|---|---|
| Only let the status move forward: collected, depot, van, delivered | Breaks: when nobody is home, the parcel really does go back from the van to the depot |
| Ignore a scan that's older than the newest one | Breaks: the status is right, but the Collected step never appears in the list |
| Keep every scan, and sort by the time it was read | Our pick |

The first idea is the one most people reach for. {{fig:back-to-depot}} shows Tuesday, the day it fails. At 19:40 the parcel is back on a shelf in Leeds. A status that only moves forward would never say so.

{{figure: back-to-depot}}

So the scanner writes down the time when it reads the label, and sends that time with the scan. This is the **event time**: when the thing happened, not when we heard about it. The page takes all of the parcel's lines and sorts them by it.

{{figure: late-page}}

Now for the idea the rest of the design stands on. We never patch the page with the newest arrival. We work it out again, from all the scans we have. The same scans always give the same page, whatever order they came in.

Try it with three scans: Collected, Bristol and Leeds. Deal them out in any order you like. Once all three are in, the page reads Collected, Bristol, Leeds. Before that, it can miss a step, but the steps it has are in the right order.

{{figure: any-order}}

There's one cost. A step can appear above the last one after Lena has already looked. The page changes its past, and that's right: it knew less before.

## Step 4: Keep one copy of a scan sent twice {#sent-twice}

A scanner keeps each scan until our server says "saved". The server did save "Collected", but its answer never reached the scanner. The scanner can't tell a lost answer from a lost scan, so it sends again. Now Lena's page says "Collected 17:10" twice.

> Think first: The scanner heard no reply, so it sends the scan again. How do we end up with one line?

Sending only once isn't safe. If it was the scan that got lost, and not the answer, the step is gone.

Dropping a second scan of the same parcel at the same place isn't safe either. After Tuesday's failed delivery, the parcel really is at the Leeds depot a second time.

What we need is a way to tell "the same scan again" from "a new scan that looks alike". So the scanner gives each scan an id at the moment it reads the label: its own name and a running number, such as S12-731. Each time it sends that scan, it sends the same id.

An id used like this is an **idempotency key**: a repeat carries it again, so doing the work twice changes nothing.

The table allows one line for each id.

```sql
INSERT INTO scans (id, parcel, what, place, read_at)
VALUES ('S12-731', '308', 'collected', 'the shop', 'Mon 17:10')
ON CONFLICT (id) DO NOTHING;
```

The last line says: if this id is already in the table, add nothing.

{{figure: lost-reply}}

In {{fig:lost-reply}}, the database finds S12-731 already there. So the second copy adds nothing, and the server answers "saved" again. Now the scanner can stop.

The ids also settle a tie. Two scans read in the same minute always come out in the same order, so the page never flips between them.

The cost sits on the scanner. It must keep its running number through a restart. A scanner that's wiped gets a new name. With its old name, its first scans would repeat ids we already have, and be dropped.

One repeat still gets through. A worker who reads one label twice makes two scans, with two ids. So the page shows two reads in a row at one place as one step, and the log keeps both.

## Step 5: Show a gap where a scan is missing {#planned-stops}

In Birmingham the parcel lay under a bigger box, and no scanner saw its label. At 5:30 the Leeds depot scans it. Lena's page jumps from Bristol to Leeds, and nothing says a step is missing.

> Think first: Bristol scanned the parcel, then Leeds did. Birmingham, in between, never did. What should the page show for Birmingham?

We can only see a gap if we know what should have been there. We do: the booking lists the stops the parcel should pass. So we save that plan with the parcel, and lay the scans over it.

{{figure: gap-page}}

Each planned stop on the page is now one of three things.

- It has a scan, so it shows the time.
- It has none, but a later stop does. It shows "No scan here".
- It's beyond the last scan, so it's still to come.

What to put at the gap is a choice about honesty.

| Option | Verdict |
|---|---|
| Save a Birmingham scan ourselves, halfway between the two times | Breaks: nobody can tell it from a real scan later, and the time is a guess |
| Say nothing, and show only the scans we have | Works at a cost: nothing is false, but Lena can't tell a skipped scan from a skipped stop |
| Show the planned stop, marked "No scan here" | Our pick |

"No scan here" doesn't claim the parcel was in Birmingham. It may have gone another way. Holding Leeds back until Birmingham reports would be worse. Birmingham may never report, and the page would stay wrong with the parcel already on the van.

If Birmingham's scan does turn up tomorrow, we don't need any new code. The page is worked out again from all the scans, and the gap fills by itself.

The cost is that the page is only as good as the plan. When staff send a parcel another way, the new plan goes in the log as a line of its own. If nobody tells us, the page shows a gap at a stop the parcel never went near.

## Step 6: Correct a scanner whose clock is wrong {#wrong-clock}

The driver scans the parcel onto his van at 8:05. His scanner's clock is three hours slow, so the scan says 5:05. Sorted by time, it lands before the Leeds depot's scan at 5:30. The page still says "At Leeds depot".

> Think first: The van's scan says 5:05, but it was read at 8:05. How can the server find out?

One easy answer is to use the time the scan arrived. That's right only when there's signal. It would move Monday's Collected scan from 17:10 to 19:20, and undo step 3.

Instead, measure how wrong the clock is. Each time a scanner sends a scan, it adds one more field, `sent_at`: what its own clock says at the moment of sending.

```json
{
  "id": "S40-118", "parcel": "308",
  "what": "out for delivery", "place": "van",
  "read_at": "Tue 5:05",
  "sent_at": "Tue 5:06"
}
```

The server's clock says 8:06 when this arrives. The scanner says 5:06, so it's three hours slow. Add three hours to the scan, and 5:05 becomes 8:05.

{{figure: slow-clock}}

The gap between two machines' clocks is called **clock skew**. This way of measuring it works for a scan the scanner kept for hours, too. The scan and the sending were stamped by the same slow clock, so both are wrong by the same amount.

We save both times, the one stamped and the one corrected, and sort by the corrected one. If the sum ever turns out wrong, we still have what the scanner said.

Setting every scanner's clock from ours is worth doing as well. But a scanner that has been out of reach is wrong until it next connects, and that's when we need this.

The cost is small. The sum counts the message's travel time as clock error, a second or so. A parcel's scans are minutes apart, so the order holds. It fails if the clock is changed between the scan and the sending, which Go deeper covers.

## Step 7: Say so when the next scan is overdue {#overdue}

Every scan we receive is now in its true place. But at 11:20 on Tuesday nobody is home, and then no scan comes at all. The van should have the parcel back at the Leeds depot by 20:00. At 21:00 Lena looks, and the page still says "We missed you, 11:20", as if all were well.

> Think first: No scan comes, so nothing in our system runs. How does the page know something is late?

Every scan tells us what should come next, and by when. After Bristol, it's the next planned stop and its latest time. After a missed delivery, the plan grows: back to the depot by the time its vans are in, then out again the next day.

So the page is worked out with one extra fact: "next, Leeds depot by 20:00". When Lena looks, the server compares that time with its own clock. Past 20:00, she sees "No scan since 11:20. Expected at Leeds depot by 20:00."

{{figure: quiet-evening}}

No timer has to run, because the time is checked when someone looks. The next scan replaces the expected time, so the message goes away by itself. A job that marks late parcels every few minutes would work too. But it would walk through millions of parcels, to change pages that hardly anyone has open.

We don't tell Lena the parcel is lost, because it isn't. It was scanned at the depot at 19:40, on a scanner whose battery then died, with the scan still inside. All we know is that no scan came, so that's all we say.

A parcel that nobody looks at raises no alarm, though. Staff need a list of their own, which Go deeper covers.

The page is now right for one parcel. But on a busy morning, {{open_pages}} are open at once.

## Step 8: Serve everyone who's checking at once {#ready-page}

Every open page asks again each {{ask_s}}, and each ask reads all of a parcel's scans and works out the page. One database can't keep up with that.

> Think first: Open pages ask far more often than scans arrive. When should we work a page out?

{{fig:look-load}} puts the two rates side by side: {{page_reads}}, against {{db_history_reads}}. A parcel's lines were saved hours apart, so they lie far apart on its disks, and each history takes several reads.

{{figure: look-load}}

Now watch one open page for five minutes.

{{figure: asks-and-scans}}

It asks ten times, and nine of those asks find what the one before them found. A parcel's page changes only when a scan arrives, a few times a day.

| Option | Verdict |
|---|---|
| Add copies of the database to share the reads | Works at a cost: it carries the load, but works out unchanged pages over and over. A copy that's behind can take a step off Lena's screen |
| Keep each answer for a minute, then read the log again | Breaks: {{cached_reads}} still reach the database. That's all it can do, with nothing spare |
| Work the page out when a scan arrives, and keep it | Our pick |

The middle one deserves a second look, because it rescues so many other designs. Keeping an answer works when many people want the same one, as with a newspaper's front page. Here, nearly everyone looks at a different parcel. So a kept answer is used again only by the same open page.

It also makes news wait. For up to a minute, the old answer is served, and that's the whole time we promised.

So work the page out when a scan arrives, once, and keep it. The finished pages go in a store that keeps its data in memory, such as Redis, each under its parcel's number. We'll call it the page store. A copy like this, worked out ahead in the shape the reader needs, is a **read model**.

The server that takes scans says "saved" as soon as the database has the scan, so no scanner waits for a page. Then it reads the parcel's lines, works out the page and stores it. Separate page servers answer Lena, with one lookup each. One such store takes about {{store_ops}}, so it has plenty to spare.

The stored page holds "next, Leeds depot by 20:00", not the word "overdue". No scan arrives when a parcel goes quiet, so nothing would put that word there. The page server compares the time with its clock on every ask, as in step 7.

Now the trip is kept in two forms: the scans, and the page made from them. The scans are the truth. The pages, about {{pages_bytes}} of them, can be thrown away. If one isn't in the store, the page server works it out from the log and puts it back.

That second form is the cost. Saving the scan and storing the page are two writes, to two systems, and a crash can fall between them.

## Step 9: Make sure every scan reaches the page {#owed-page}

On Wednesday at 10:45 the parcel is delivered. The server saves "Delivered" and tells the scanner "saved". Then it crashes, before it stores the new page. Lena's page says "Out for delivery", with the parcel in her hands.

> Think first: The scanner has heard "saved", and the server crashes before it stores the page. How does the page ever get fixed?

Not by the next scan: after Delivered there isn't one. Not by the scanner sending again: it has heard "saved", so it has let the scan go. And not by the server trying again, since the server is what crashed.

{{figure: crash-between}}

So write the work down before doing it. When the server saves a scan, it also adds a note to a second table: "scan S40-126 of parcel 308 needs a new page".

> Know first: a transaction is a group of writes that the database saves together. Either all of them are saved, or none are.

```sql
BEGIN;
INSERT INTO scans (id, parcel, what, place, read_at) VALUES ('S40-126', '308', ...);
INSERT INTO owed_pages (scan_id, parcel) VALUES ('S40-126', '308');
COMMIT;
```

Both go in one transaction, so a saved scan always has its note. A table of work saved along with the change that calls for it is an **outbox**.

Making pages is now a job of its own, for a worker we call a page builder. It takes a note, and works out the page from all of the parcel's scans. It stores the page, and then removes the note.

{{figure: owed-note}}

If the builder dies halfway, the note is still there. After {{note_wait_s}}, another builder may take it. A page may then be built twice, and that's harmless. The same scans give the same page, as we saw in step 3.

There's one note for each scan, not one for each parcel, and a builder removes only the note it took. Say a new scan lands while a builder is working. With one note for each parcel, the builder would remove the only note, for a page that lacks the new scan. With its own note, the new scan gets its own build.

A new plan is a line in the log too, and it changes the page. So every line we add saves a note with it, not only a scan.

"Saved" is a promise now, so it has to survive the database too. The server says it only once a second copy of the database, called a standby, has the scan and its note as well.

Three other ways come up here.

| Option | Verdict |
|---|---|
| Store the page first, then save the scan | Breaks: a crash in between shows Lena a step the log has never heard of, and the next page takes it away |
| Say "saved" only once the page is stored too | Works at a cost: the scanner's resend becomes the retry. But a slow page store then holds up every scanner, and one that never comes back leaves the page wrong |
| Put scans on a message queue such as Kafka, and feed the table and the pages from it | Works at a cost: it's sound, but it's one more system to run, at a rate one database takes easily |
| Save the scan and a note of the owed page together | Our pick |

The cost is that the page trails the scan a little. A scan takes up to {{send_s}} to send, and up to {{build_s}} to become a page. Then an open page takes up to {{ask_s}} to ask again.

That's {{scan_to_screen}} at worst, inside the minute we promised. A builder that dies adds its note's wait. That scan can take {{failed_to_screen}}, and miss the minute.

A page that can't be built, because of a bug say, must not be tried for ever. After five failed builds, its note is set aside and staff are told. Lena keeps the last good page, and staff put the note back once the bug is fixed.

An outage is different, because the page isn't at fault. When the page store or the database can't be reached, builders stop taking notes until it answers. The notes wait, and no try is counted.

## Step 10: Stop an older page from winning {#older-page}

There's a race left. On Wednesday at 10:45, two scans arrive together. One is "Delivered". The other is the depot's from last night, off a scanner that's charged again.

Two builders set to work. The first reads seven scans, just before "Delivered" is saved, and stalls. The second reads all eight, and stores "Delivered". Then the first wakes up and stores its page: "Out for delivery".

> Think first: Two builders make a page for the same parcel, and the slower one knows less. How does the store tell which page to keep?

{{figure: two-builders}}

Both notes are gone, so nothing will put this right. "Keep the page stored last" is the rule that just failed us.

Give each page a version: the number of the parcel's lines it was made from. The log only grows, so a page made from more lines always knows more. The store takes a page only if its version is higher than the one it holds.

{{figure: two-versions}}

The page made from seven arrives after the page made from eight, and it's refused. Its builder removes its note, because a newer page is already there.

The store must check the version and write the page in one step. If those were two steps, another page could slip in between them. A write that goes ahead only if a check passes, all in one step, is a **compare-and-set**. In Redis, it's a short script that runs without a break.

The time of the newest scan wouldn't do as a version. Yesterday's depot scan fills a gap in the past. The page with it and the page without it both end at 8:10 on Wednesday, so they'd tie. The count goes from six to seven.

We could give each parcel to one builder, but the check would still be needed. When that builder hangs, another takes over, and the first one can still wake up and store its page.

Builders read the lines on the main database, never on a copy that may be behind. A page server that rebuilds a missing page does the same, and the store checks its version too.

The count has a price: we can't delete a line while its parcel is still moving. A wrong scan is undone by adding a line that cancels it. Go deeper shows how.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three names here are close. Page builders make the pages, the page store keeps them, and page servers hand them out.

Two flows run through it. The first is Wednesday morning's scan, when the parcel goes out again.

{{figure: flow-scan}}

The depot's scan from the night before is still stuck in a flat scanner, so there are six lines, not seven. Lena sees "No scan here" for that stop until it arrives.

The second flow is Lena's page, asking again.

{{figure: flow-look}}

Most answers are "nothing new", which saves sending the same page again. But the version alone isn't enough to say so. When 20:00 passes with no scan, the page is overdue, and its version hasn't moved. So Lena's page also says whether it's showing "overdue", and the server compares both.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on what makes this question different: scans that come late, twice or never. The load is real, but one idea answers it. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how many, how fresh, no signal, planned stops, going back |
| 4 | The two sizes: scans against one database, open pages against one database |
| 8 | Steps 1 to 3: a row, then a log, sorted by the time each label was read |
| 14 | Steps 4 to 7: repeats, gaps, wrong clocks, silence |
| 14 | Steps 8 to 10: a page kept ready, owed pages, older pages |

Say the one idea out loud when you reach it: the page is worked out from all the scans, so the order they arrive in can't matter. Then lean on it. It answers the late scan, the filled gap and the repeated build.

Expect a push on one of these. Each is answered under Go deeper.

- Why not push each change to the page?
- The page store is wiped. What happens?
- A depot was cut off all night, then sends everything at once.
- A driver taps "Delivered" on the wrong parcel.
- What if the database itself dies?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one parcel, and something went wrong on each stretch.

1. One row per parcel said where it was, and forgot the rest. A log kept every step.
2. A late scan: sort by the time it was read, and work the page out from all the scans.
3. A scan sent twice: an id made on the scanner.
4. A missing scan: lay the scans over the plan, and show the gap.
5. A wrong clock: compare it with ours when the scanner sends.
6. Silence: say what's due next, and check the time when someone looks.
7. The crowd: make the page when a scan arrives, and keep it ready.
8. A crash: save a note with the scan. A slow builder: keep only a newer page.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Should the server push changes instead? {#push-or-ask}

Lena's page asks every {{ask_s}}. The other way is to hold a connection open to every page, and send news the moment there is some.

{{figure: push-or-ask}}

A push is faster, and it wastes nothing. With one viewer for each parcel, at most {{useful_share}} of our asks find anything new. But a wasted ask is only one lookup and a few bytes.

A push means holding {{open_pages}} open at once, and knowing which server holds each parcel's page. We promised a minute, and asking keeps that, so we ask.

A page stops asking while its browser tab is hidden, and asks at once when it's shown again. That cuts most of the waste.

If the promise were two seconds, we'd push. The page would still ask once after a dropped connection, because it can't know what it missed.

### When the page store is lost {#store-lost}

The page store runs with a copy that's a moment behind. If the main one dies, the copy takes over and lacks the last few pages. So we add a new note for every scan saved in the last five minutes. The copy is never that far behind. Rebuilding a page that's already right does no harm.

That's a lot of notes at once, so builders take them only after the notes of new scans. For a few minutes, some pages lack their latest step.

Losing both is worse. Every ask finds nothing, and {{page_reads}} turn to a database that can serve half of that. So the page servers may rebuild only {{rebuild_cap}} between them.

{{figure: empty-store}}

A page that's already open keeps what it shows, with "as of 8:31" under it, and asks again. Someone who has just arrived waits on "One moment". At that rate, the pages people have open are back in about {{refill_min}}. The builders' own work still fits beside it.

The store may also be running, but out of reach. The same cap holds, and open pages keep what they show. A page rebuilt now can't be kept, so the next ask needs it again, and we miss our minute until the store is back. No scan is lost: each note waits in the database, and the builders catch up afterwards.

### A depot sends a whole night of scans {#depot-returns}

A big depot loses its link overnight. In the morning its scanners send {{depot_scans}} at once. Each scan is stored with a note, and the notes pile up.

The busiest hour needs a page for each of {{peak_scans}}. One builder makes about {{builder_rate}}, so we run {{builders}}, one of them spare. Clearing the depot's backlog on top takes them about {{backlog_s}}.

That's too long for a scan read a second ago, if it has to wait behind them all. So builders take the notes of freshly read scans first. The old scans are already hours late, and another minute changes little for them.

The scanners send in batches, and wait longer between batches when the server is slow to answer. Nothing is lost while they wait, since a scanner keeps each scan until it hears "saved".

### When a scan itself is wrong {#wrong-scan}

A driver taps "Delivered" on parcel 412, and hands over a different one. The log has a line that isn't true.

We don't delete it. The driver or the staff add a line that cancels it, by the wrong scan's id. Like any line, it saves a note with it. The page is then worked out as if the wrong line weren't there.

{{figure: cancel-line}}

A cancel is one more line, so the version goes up, and the corrected page wins. Had we deleted the line, the count would have gone down, and the store would have refused the right page.

Until the cancel comes, the customer sees "Delivered" with no parcel in sight. The page can offer "I don't have it" there, which tells staff sooner.

### When a clock changes before the scan is sent {#clock-jump}

Step 6 assumes that the scan and the sending were stamped by the same clock. Say a scanner reads a label at 5:05 on its slow clock, then corrects itself, and sends at 8:06. The gap now measures zero, and the scan stays three hours wrong.

A second clock helps: a counter of seconds since the scanner started, which nothing ever sets. The scanner stamps each scan with that counter too. When it sends, the difference between the two counts says how long ago the label was read, whatever happened to the clock.

A restart sets the counter back to zero, so it can't reach across one. The scanner from step 7 is such a case: its battery died in Leeds on Tuesday evening, with a scan still inside.

Then we go back to step 6's sum, and check the result against two things. The scanner's running numbers must be in the same order as its times. And a scan can't come before the parcel was booked. A scan that fails either check still shows on the page, and is flagged for staff.

### The list of overdue parcels for staff {#staff-list}

Lena's page finds out it's overdue when she looks. A parcel nobody looks at needs someone else to notice.

So the builder also saves each parcel's next due time in the parcels table, with an index on it. It does so only for a newer version, as in step 10. That's a fifth write for each scan, on top of the {{writes_per_scan}} we counted, and the database still has room. Every few minutes, a job reads the parcels whose time has passed.

Then it groups them by the place they were due. One overdue parcel in Leeds may be lost, and someone goes to look. Four thousand overdue in Leeds, all since 5:00, is a broken link. That's one flag for staff, not four thousand.

### When one database isn't enough {#split-log}

First, how "saved" stays true when the database dies.

{{figure: second-copy}}

The standby has every scan we said "saved" for, so it can take over. That takes about a minute. The scanners get no answer meanwhile, so they keep their scans, and pages are still served from the store.

If the standby is the one that dies, the server can't say "saved" either. So we run two standbys, and wait for whichever answers first.

A database that seems dead may only be cut off from us, and still be saving scans. So before anything takes over, both standbys stop following it. With no standby to answer, it can't say "saved" any more.

Then the standby with more lines takes over. If only one standby can be reached, we wait, because the other may hold a scan it lacks.

Next, age. The log is a table for each day, and a day's table is dropped whole once it's a little over {{keep_days}} old. The day is the one the parcel was booked, never the one on the scan, which a wrong clock could put anywhere.

The parcel's row holds that day. So all of a parcel's lines sit in one table, and a page reads only that one. A second copy of a scan lands beside the first, and its id is caught.

Last, size. Before we reach twice today's scans, one database runs out of writes. By then, split the log by parcel number over several databases. It's an easy split, because every question we ask names one parcel. A scan, its note and its page all stay together.

### Who may open the page {#who-may-look}

Parcel 308 is a fine name in a story. As a real number, it's a problem. If numbers run in a row, a stranger can type in 309 and read about someone else's delivery.

So the number on the label is long and random, and can't be guessed from another one. The page shows only steps, places and times. A name, an address or a photo of the doorstep needs the postcode as well.

Postcodes can be guessed, so each caller gets a few wrong tries, and then has to wait. The same limit applies to parcel numbers that don't exist, since only someone guessing asks for many of those.
