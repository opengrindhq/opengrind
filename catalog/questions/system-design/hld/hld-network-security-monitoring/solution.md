## The question {#question}

A company's security team watches hundreds of offices and a few data centres for break-ins. Priya is on the night shift, and her screen is empty.

That same night, someone signs in with Omar's stolen password. It leaves three lines, in three places, as {{fig:question}} shows.

{{figure: question}}

1. At 21:40 the VPN gateway in Lisbon, the door for people working from outside, records a sign-in as Omar, from a country he has never signed in from.
2. At 22:10 a machine at address 10.4.0.23 tries 40 other machines in ten minutes.
3. At 23:15 Omar signs in to files-07, a file server in the Lisbon office, for the first time.

Each one alone is harmless. People travel, machines get scanned, and a colleague tries a server for the first time. Together they are a break-in.

Two more things happen that night. At 23:20 the intruder wipes the log on files-07. And from 23:00 to 01:00 the private link from Lisbon to our centre is down.

Design the system that still gets those three lines to Priya, as one alert.

## What we're building {#scope}

These answers shape everything after.

| You ask | They say |
|---|---|
| What are we watching? | {{offices}} and {{centres}}. Logs from servers, sign-ins and gateways, and the traffic on each site's network. |
| Do we have to keep the traffic itself? | You tell me. Investigators need to know who talked to whom, when, and how much. |
| How fast must an alert arrive? | Within a minute of the last line we needed reaching our machine at its site. If the site is cut off, the minute starts when the link is back. |
| How many alerts can the team take? | {{analysts}} are on duty at any hour, and one case takes about {{case_minutes}}. |
| How long do we keep things? | A year, and longer for an open case. Nobody may change or delete anything early, our own administrators included. |
| Who may search all this? | Only the security team, and every search is recorded. |
| Should it block an attacker by itself? | No. It raises a case, and a person decides. |

So the system collects logs and a record of the traffic, and searches a year of them. It links unusual events that are hours apart, and raises a case. And it keeps evidence that investigators can show was not changed.

We're not building automatic blocking, virus scanning on laptops, or the full set of detection rules. We build what runs them.

## The numbers that matter {#numbers}

Four numbers shape the design. All of them come from assumptions you'd agree with the interviewer.

- A day of the traffic itself is {{traffic_day}}. We can't keep that, so we keep a short record of each conversation.
- At peak, {{peak_events}} arrive. One server can't take them, so the work is shared out.
- Rules that look for odd events will mark {{signals_day}}. That's far too many to wake someone for each.
- The team can check {{cases_capacity}}. So that's the most we may ever raise.

{{all-numbers}}

## Step 1: Copy every log off its machine {#one-place}

At 23:20 the intruder wipes the log on files-07. If that was the only copy, the sign-in at 23:15 never happened.

> Think first: The intruder can delete anything on files-07. How does Priya still get to read its sign-in line?

The line has to leave before the wipe. So put a small program on every server, an **agent**. It reads each new log line, picks out the time, the person and the machine, and sends it all on within seconds.

One central server saves the lines in a table: when, which machine, which person, what happened. Priya asks one table instead of visiting hundreds of machines.

```sql
-- who signed in to files-07 tonight?
SELECT happened, person, action
FROM events
WHERE machine = 'files-07' AND happened >= '21:00'
ORDER BY happened;
```

{{figure: wiped-log}}

By the time files-07 is wiped, its line is already somewhere else. For now, assume the network is up. Step 3 takes that away.

Copying the logs every night would be too slow. And we can't just forbid deleting them. Someone with full control of files-07 can lift that.

An agent has a limit. Once intruders control a machine, they can stop its agent or send false lines. The lines that left earlier are safe.

And some things write no log at all. No server recorded that 40 machines were tried at 22:10.

## Step 2: Record the traffic without keeping it {#flow-records}

The probing at 22:10 shows only on the network. But a copy of the network's traffic is {{traffic_day}} every day.

> Think first: Nothing on any server recorded the probing. We need to watch the network, but we can't store it. What do we keep?

Keep who talked to whom, not what they said.

Each site's network switch, the box that joins its machines, gives a copy of the traffic to a sensor. The sensor reads the packets, the small pieces traffic travels in, as they pass. It writes one short row for each conversation: from, to, when, and how many bytes. That row is a **flow record**.

{{figure: one-record}}

The probing becomes 40 records from 10.4.0.23, each to a different machine. A whole day of records is {{flow_day}}, about five hundred times less than the traffic.

| Option | Verdict |
|---|---|
| Keep every packet | Breaks: far too much, and most of it is encrypted, or scrambled, so we couldn't read it anyway |
| Keep one packet in a thousand | Breaks: each of the 40 tries is a few packets, so nearly all of them would be missed |
| Keep one record per conversation | Our pick |

A long conversation gets a record every minute, so we see it while it's still going on.

The cost is that the content is gone. A record can show that files-07 sent out 2 GB, but not which files. So while the sensor still has the packets, it checks them for known attack patterns.

From here on, an *event* means one log line or one flow record. All of them now travel from Lisbon to the centre over one private link.

## Step 3: Keep the lines when a site is cut off {#site-collector}

From 23:00 to 01:00 that link is down. The sign-in on files-07 at 23:15 has nowhere to go.

> Think first: Lisbon's link to us is down when the intruder signs in to files-07, and that log is wiped at 23:20. Where does the line wait?

The agent could hold the line and keep trying. But then the waiting line sits on files-07, and the intruder wipes that too. A second link makes a cut rarer, but both can fail, and so can the centre.

So put a **collector** at each site: a machine with a disk, off limits to everyone else there. Agents and sensors send to it over the site's own network. So do gateways and firewalls, which can't run an agent. The collector picks out the same fields from their lines, whatever the maker's format, and keeps the raw line too.

It saves everything to disk first, then sends it to the centre in numbered batches. This is called **store and forward**.

{{figure: cut-line}}

The collector deletes a batch only when the centre says it's saved. {{fig:cut-line}} shows why the numbers matter. The centre saved batch 7, but its reply was lost, so Lisbon sends batch 7 again. The centre remembers the last number it saved from each collector, and skips the copy.

When the link comes back at 01:00, the collector sends what it held. The line from 23:15 arrives at 01:01.

Every event now carries two times: when it happened, and when the collector got it. Machines set their clocks by the collector's. The collector also notes how far off each machine's clock is, so a clock that someone changes stands out.

One office is small. Its collector can hold {{spool_days}} of events in {{spool_bytes}}, which fits on one ordinary disk. A data centre is too much for one machine, so it runs {{dc_collectors}}. Each has its own disk and its own batch numbers.

The cost is a machine to look after at every site, and a spare. If the collector dies, agents keep their lines until the spare answers. The spare starts its own batch numbers, and the centre records where the old ones stopped. Whatever only the dead one held is lost: seconds of lines, unless the site is cut off too.

If a cut outlasts the disk, the oldest flow records go first. A numbered batch saying how many were dropped takes their place, so the gap is never silent.

Each site now sends everything it has. All of it meets one central server.

## Step 4: Take in every event at peak {#event-stream}

Together the sites send {{peak_events}} at peak. One server can take in and store about {{server_rate}}.

> Think first: One server stores about {{server_rate}}. The sites send {{peak_events}}. What takes the events in?

{{figure: intake}}

No bigger server closes the gap in {{fig:intake}}. And whenever that one server stops, we see nothing from anywhere.

Splitting the table over many databases would take the load. But storing and searching would still share machines, so one slow search holds up every site's events.

So put a durable **stream**, such as Kafka, between the collectors and everything that reads them. It does very little with a batch: it adds it to the end of a file. The file is split into slices called **partitions**, spread over many servers.

Each batch is saved in three separate buildings before the collector may delete it, in case one burns down. It stays for three days, so we have time to repair a broken reader.

One collector's batches always go to one partition. So they stay in order, and a repeated number is still easy to skip. Small offices share a partition. No collector sends more than one reader can take, which is why a data centre has several.

Behind the stream sit the readers. The first are {{writers}}. The one table can't take their load, so they save events as files in object storage, such as S3: cheap storage for big files.

The files are grouped by the hour each event happened. Lisbon's late lines simply become one more file for 23:00.

{{figure: readers}}

Each reader keeps its own place in the stream. In {{fig:readers}} a writer is down for an hour. The batches wait, and the collectors never notice. When it's back, it reads on from its place.

The cost is that a crashed reader reads a little again. So every reader must give the same result when it sees an event twice. A writer cuts its files at fixed places in the stream, and names each by where it starts. So a repeat makes the same file again, and replaces it.

The events are safe. Finding one line in a year of them is another matter.

## Step 5: Find one line in a year {#search}

Priya asks: before tonight, has Omar ever signed in to files-07? Reading a year of files, even with {{scan_machines}}, takes {{full_scan}}.

> Think first: Has Omar ever signed in to files-07 before? Reading the year takes {{full_scan}}. How do we read less?

Most of those files can't hold the answer, so don't open them. With each file, the writer saves an **inverted index**, like the one at the back of a book. For each person, machine and address, it lists the places that name appears in the file.

{{figure: skip-files}}

Of the four files in {{fig:skip-files}}, only tonight's holds both names, so only tonight's is opened. Omar has never used files-07 before.

```sql
SELECT happened, machine, action
FROM events
WHERE happened >= '2026-01-01'   -- picks the hours
  AND person = 'Omar'            -- both must be in the file's index
  AND machine = 'files-07';
```

| Option | Verdict |
|---|---|
| Index every word of every line | Works at a cost: any word is fast to find, but the index can grow as big as the events |
| Add machines, and no index | Works at a cost: every question pays to read the whole year |
| Index people, machines and addresses, file by file | Our pick |

A search on any other word, such as a file's name, still reads every file in its hours. The last 30 days sit on fast disks and answer in seconds. Older files are on slower, cheaper storage, and a search there takes minutes.

There's a hole in this. A search for Omar finds his sign-ins, but not the probing. Those records only say 10.4.0.23.

## Step 6: Say who was behind an address {#names}

The probing came from 10.4.0.23, and the sign-in says Omar. Nothing yet connects the two.

> Think first: A flow record from 21:15 arrives at 01:01. It says only 10.4.0.23. Whose is it?

It isn't Omar's, though he has the address by then. Addresses are lent out and reused. {{fig:address-owner}} shows who had this one: Mei until 21:30, and Omar from 21:40.

{{figure: address-owner}}

So the record from 21:15 is Mei's, however late it arrives. The probing is Omar's.

The VPN gateway and the office network write a line for each loan: this address, this person or machine, from when to when. A **namer** reads the stream and keeps a table of those loans. It adds the name to each event, by who had the address *when the event happened*.

Then it puts the event in a second stream. The writers move to that one, so their files hold the names too. The address stays on the event.

Adding known facts to an event as it passes is called **enrichment**.

We could look the name up later, when someone searches. But every search would repeat the work. And no rule could follow a person as events arrive.

The loans are few, so each one goes to every namer, which keeps them all in memory. If a loan hasn't arrived yet, the event waits up to {{name_wait}}. Then it goes on under its address alone, marked as having no name.

Once the loan comes, a job sends the event through again as a correction: the same event id, now with the name. A search shows only the newest copy of each id.

An event within a few seconds of a handover is marked unsure, because clocks never agree exactly.

Now a search for Omar finds all three lines. But nobody has a reason to search for Omar.

## Step 7: Mark the few unusual events {#signals}

We get {{events_day}} a day. Nobody can read them, so something has to pick out the odd ones.

> Think first: Omar signs in to files-07 with the right password. What makes that line worth a second look?

The password is real, and the address is on nobody's list. It's odd only because Omar has never done it before. So most rules compare an event with the **baseline**: what's normal for this person or machine, learned from their own past.

{{figure: usual-omar}}

Programs called detectors read every event and run the rules. An event outside the baseline makes a **signal**: a small row with the rule, the name, the time and some points. The stranger the event, the more points. Tonight's three lines make three signals.

| Option | Verdict |
|---|---|
| Only a list of known bad addresses and files | Breaks: nothing the intruder used is on it |
| One limit for everyone, such as 40 machines in ten minutes | Works at a cost: a backup server passes it every night, and a first sign-in to files-07 passes no limit |
| Compare each person and machine with their own past | Our pick |

A detector has to know everything Omar does. The stream is split by collector, though, and Omar's lines come from many sites. In {{fig:one-owner}}, one detector has never seen him use the wiki, the other has never seen his mail, and both call normal things odd.

{{figure: one-owner}}

So give each event one **owner**: the person in it, or the machine if it names nobody. Then split the second stream by owner. All of Omar's events now reach the same detector. Namers and detectors face the full peak too, so we start with {{writers_each}} for each job.

The sign-in on files-07 counts under Omar only, with files-07 as a detail. A busy server shouldn't collect the odd habits of everyone who uses it.

Baselines live in the detector's memory, and are saved every minute. A new employee has no past, so everything looks odd. For two weeks their signals are worth less. And no rule fires for an attack nobody thought of.

Our {{rules}} mark {{signals_day}}. Nearly all are harmless: someone on holiday, someone in a new job.

## Step 8: Link lines that are hours apart {#timelines}

We mark {{signals_day}}, and the team can check {{cases_capacity}}. So one signal alone can't be a reason to wake Priya.

> Think first: Each of the three signals is common on its own. What do we look at to tell this night from a holiday?

One odd thing about Omar is a holiday. Three different odd things in one night are worth checking.

So keep a **timeline** of signals for each owner, and add up the points that fall within {{window_days}}. At 70, open a case. Linking events that mean little alone is called **correlation**.

{{figure: omar-timeline}}

After two signals, the total in {{fig:omar-timeline}} is 50. The sign-in on files-07 arrives only at 01:01. It takes its place at 23:15, when it happened, and makes the total 75. The late line opens the case.

Two details keep the sum honest. Rules that fire for the same reason share a *kind*, and only the biggest signal of each kind counts. So one trip abroad, or one noisy rule, can't reach 70 alone. And when a late signal lands in the middle of a timeline, the sum runs again for each later signal too.

```sql
-- Omar's points in the three days up to :until, the time of one signal
SELECT SUM(best) FROM (
  SELECT kind, MAX(points) AS best
  FROM signals
  WHERE owner = 'Omar' AND closed_by IS NULL
    AND happened >  :until - INTERVAL '3 days'
    AND happened <= :until
  GROUP BY kind) AS kinds;
```

A few rules, such as a known attack tool, are worth 70 by themselves.

A correction from step 6 moves its signal from the address to Omar's timeline, and both totals are added up again.

| Option | Verdict |
|---|---|
| Join the raw events of several days with each other | Breaks: that's over a hundred billion events, nearly all ordinary |
| Group events until 30 quiet minutes pass | Breaks: an hour passes between the second line and the third |
| One rule for this exact order of events | Works at a cost: precise, but an intruder who skips the probing walks past it |
| A timeline of signals for each owner | Our pick |

Why {{window_days}}, and not two weeks? Most signals are worth 20 to 30 points, so 70 takes at least three of them. We watch {{watched}}. Some will collect three by bad luck, and more so in a longer window.

{{figure: window-cases}}

If signals fell evenly by chance, {{window_days}} would give {{chance_cases}}, and two weeks {{chance_long}}. That's a sum, not a measurement: real signals bunch up around people who travel or change jobs. So before trusting the 70, replay past signals and count the cases. "Choosing the 70", near the end, shows how.

We keep signals for {{keep_days}}, so investigators can look back. That's only {{signals_kept}}, so one small database holds them all. A standby saves every write before it counts, so it can take over with nothing missing.

The cost is a choice. An intruder who does one odd thing a week never reaches 70, and an unlucky traveller sometimes does.

Omar's case is open. But the intruder keeps going.

## Step 9: Page once for one break-in {#cases}

By 01:20 the intruder has set off 30 more signals. Omar's total is over 70 every time, so Priya's phone would ring 30 more times.

> Think first: Omar's total stays over 70, and 30 more signals arrive. When should Priya's phone ring again?

Only when things get worse. The first time a total reaches 70, open a case for that owner, and page once. While the case is open, new signals join it quietly. Folding repeats into one like this is **alert deduplication**.

{{figure: one-case}}

In {{fig:one-case}}, 29 signals join without a sound. At 01:14 Omar signs in to pay-02, a server not yet in the case, and Priya is paged again.

Three things page again, because they change what Priya does next: a sign-in to a new server, another account joining the case, or a rule worth 70 alone. Even then, it's at most once every ten minutes, and the next page lists whatever came in between.

Staying silent for an hour after each page would be simpler. But then nobody would hear about pay-02.

An owner has at most one open case, and the database itself enforces that.

```sql
CREATE UNIQUE INDEX one_open_case ON cases (owner) WHERE closed_at IS NULL;

BEGIN;
SELECT 1 FROM owners WHERE name = 'Omar' FOR UPDATE;  -- lock Omar's row
INSERT INTO signals ...;       -- then add up again
INSERT INTO cases ...;         -- only if the total reached 70
INSERT INTO pages_to_send ...;
COMMIT;
```

The lock makes two signals for Omar take turns, so neither misses the other's points. The signal, the case and the page to send are saved together, or not at all. So a crash can't leave a case that nobody was told about.

A pager picks up the page and keeps trying until Priya accepts it. After three minutes without an answer, it calls the next person.

Now add up the promise we made: an alert within {{alert_target}}.

{{figure: path-time}}

With every part at its slow end, a line takes {{path_delay}} from the collector to Priya's phone. That leaves room for one slow moment.

Priya closes a case with a reason, and its signals stop counting. "Omar is travelling" also stops the new-country rule, for Omar only, until a date. For those days, an intruder abroad with his password scores nothing on that rule.

Priya cuts off Omar's sign-ins at 01:20. Now investigators ask whether they can trust the lines she used.

## Step 10: Keep evidence nobody can change {#evidence}

The intruder wiped files-07. With an administrator's password, they could wipe our files too, or change one line in them.

> Think first: An intruder steals our own administrator's password. How can an investigator still trust the lines about files-07?

Letting only two people delete files is no help, since one stolen password is enough. So keep a second copy that nobody can touch: the raw batches, exactly as each collector sent them, in an **archive**.

Its storage is locked. For a year, no account can change or delete a file, not even ours. An open case extends the lock on its batches.

A lock protects a file only from the moment it's saved. Someone who controls one of the stream's servers could change a batch on its way to the archive.

So each collector takes a fingerprint of every batch: a **hash**, a short code that changes if anything in the batch does. It writes that code into the next batch. This is a **hash chain**.

{{figure: chain}}

In {{fig:chain}}, someone changes Omar to Mei in batch 42 before the archive saves it. The investigator works out its fingerprint again, and it isn't the one that batch 43 carries. If 43 is changed to match, 44 disagrees, and so on.

Could someone rewrite every later batch too? For a while. So once an hour, each collector sends its newest fingerprint straight to a separate account that our administrators can't write to. When it arrives, a rewritten chain no longer ends where it should.

This has limits. It shows that a batch was changed after the collector sent it, but not what the line said before. And it starts at the collector, so it can't show that files-07 told the truth.

The archive costs another {{year_bytes}} for the year. And a password that lands in a log line by mistake can't be deleted early.

One gap is left. For two hours nothing came from Lisbon, and nothing in our design would notice.

## Step 11: Tell a quiet night from a blind one {#silence}

From 23:00 to 01:00, the screen shows no alerts from Lisbon. That's what a safe site looks like. It's also what a cut-off one looks like.

> Think first: It's 23:30. The screen shows no alerts from Lisbon. Is Lisbon safe?

{{figure: same-screen}}

We can't tell. Our own servers were all running, and Lisbon was still cut off.

So make silence mean something. Each collector sends a test line every {{beat_every}}, a **heartbeat**. It takes the same path as real lines: the stream, the namer, a detector. There, a rule turns it into a test signal on the timelines.

A **watcher**, running outside our system, expects every one of them. If a site's last test line is more than {{blind_after}} old, the screen marks that site blind.

{{figure: blind-lisbon}}

Lisbon turns blind at 23:01. After {{blind_page}} of that, at 23:06, the watcher pages Priya by its own route, a phone service that our pager doesn't use. She calls the office, and learns the link is down.

Why {{blind_after}}? A test line can take {{path_delay}} on a slow night, and the next one leaves {{beat_every}} later. Both together fit, so a slow moment doesn't look like a blind site.

A test line has one owner, so it reaches only one detector. So the centre adds a test line for each of the others. Now a cut link, a stuck namer and a crashed detector all show up the same way.

After the cut, Lisbon's test lines wait their turn behind the held batches, and it stays blind until they catch up. Then the batch numbers run on without a gap. So we know that everything its collector got has arrived.

Test lines end at the timelines, so the pager, the writers and the archive's reader could still stop unseen. The watcher checks those too: how long the oldest page has waited for the pager, and how far behind each reader is. If a page waits a minute, the watcher calls Priya itself.

Two silences remain. One server can go quiet while its site's heartbeat carries on. So each collector also reports a server or a sensor that has stopped sending. And the watcher itself can stop, so two run in different places and check each other.

Blind isn't fixed. Until 01:00 we know only that we can't see Lisbon.

## The final design {#final}

Here's the whole system.

{{figure: map}}

First, an ordinary line on its way in.

{{figure: flow-line}}

From there, a writer saves Mei's event, ready for a search. A detector finds nothing odd in it, and makes no signal. Nearly every event ends there.

Next, the break-in, from the cut to the page.

{{figure: flow-case}}

Priya then cuts off Omar's sign-ins. Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Say early that the hard parts are linking events hours apart, and knowing when you're blind. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what's watched, how fast, how many cases the team can check |
| 8 | Steps 1 to 3: agents, flow records, a collector at each site |
| 9 | Steps 4 to 6: the stream, the index, who had the address |
| 13 | Steps 7 to 9: signals, timelines, one page for one case |
| 10 | Steps 10 and 11: evidence, and telling quiet from blind |

Expect a push on one of these. Each is answered under Go deeper.

- A detector crashes. What did you miss, and what do you alert on twice?
- The intruder switches to another account. Do you still see one break-in?
- How did you pick the number that opens a case?
- What if the intruder attacks your own system?
- What if your whole centre is gone?

What each level should show:

{{levels}}

## Recap {#recap}

Without each part, the trail to Priya's phone would have been lost.

1. The log is wiped: copy each line away within seconds.
2. No log at all: a sensor and flow records.
3. The link is cut: a collector with a disk, and numbered batches.
4. Too many events for one server: a stream, and readers behind it.
5. A year of files: an index beside each one.
6. An address with no name: the loan at the time it happened.
7. Billions of ordinary events: compare each owner with their own past.
8. Lines hours apart: one timeline of signals for each owner.
9. Thirty pages for one break-in: one open case.
10. Someone changes the evidence: a locked copy and a hash chain.
11. An empty screen: test lines, and a watcher outside.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### When a flow record isn't enough {#packets}

A flow record shows that files-07 sent out 2 GB. An investigator wants to know what was in it.

So each sensor also writes the packets to its own disk, over the oldest ones. This is a **packet capture**. Four hours of one office is {{ring_bytes}}. A data centre carries far more, so the same disks there hold less time.

{{figure: packet-ring}}

When a case opens, it asks the sensors for the packets of its signals. In {{fig:packet-ring}} the case opens at 01:01, and the slot with the probing is copied out before its turn comes. After a longer cut it would be gone. So a collector also asks its own sensor for a copy when it sees a known attack pattern.

Most traffic is encrypted, so even packets rarely show the content. They still show sizes and timing.

### Two hours of lines arrive at once {#catching-up}

At 01:00 Lisbon's collector holds {{held_events}}. If it sent them as fast as it could, one office could fill its partition and hold up the others that share it.

So an office's collector has a limit while it catches up: {{catch_rate}}. A data centre's gets the {{server_rate}} one reader takes, since at peak it sends {{centre_each}} live. So it catches up slowly at peak, and faster at night.

Each sends the oldest batch first, so the numbers and the hash chain stay in one simple order.

{{figure: catch-up}}

New lines wait behind the held ones. For {{catch_up_min}}, alerts from Lisbon run late.

After an outage of the centre, every site returns at once. Then the limit has to be shared. The centre's reply to each batch says how fast to send the next. After an hour with no centre, off peak, everything has caught up in about {{all_back_min}}.

Late lines also trouble rules that count over ten minutes. The rule itself doesn't wait: it fires as soon as its count passes the limit. But when may the detector forget the count for 23:10 to 23:20? Not by the clock on the wall, since Lisbon's lines come hours later.

Each collector's test lines carry its own time, in order. So a test line is also a **watermark**: it says that everything the collector got before then has been sent. Lisbon's lines are spread over many detectors, so the namer copies the watermark to every partition of the second stream, after all the events before it. Each detector counts each site apart, and drops Lisbon's ten minutes once Lisbon's watermark has passed them.

### A detector or a namer crashes {#restart}

A detector holds its owners' baselines in memory. Every minute it saves them, with its place in the stream.

{{figure: restart}}

The stream hears from each reader every few seconds. After ten seconds of silence it gives the detector's partitions to the others, which have room for a few more. They load the last save, and read on from the place it names. So up to a minute of events is read twice, and an alert in that minute comes late.

A repeat does no harm. A signal's id is its rule and its event, so the same signal can't be added twice. Only a correction from the namer may change one, and it wins whichever arrives first.

The old detector may only have hung, and may wake up later. Each takeover raises a number, a **fencing token**. The timelines and the saved baselines keep the highest one for each partition, and refuse any write with a lower one.

If the timelines are down, detectors stop and hold their place in the stream. Signals then come late, but none is lost.

A namer saves its loan table the same way. It adds named events to the second stream and moves its own place in one step, so a crash repeats nothing there.

One owner can be too busy for any single detector, such as a proxy that a whole company browses through. Its events are spread over several partitions, and those detectors send their counts to one that adds them up.

### The break-in moves to another name {#pivot}

From files-07, the intruder goes on as svc-backup, an account that programs use. Omar's timeline goes quiet, and svc-backup's has one signal.

{{figure: pivot}}

{{fig:pivot}} shows what joins them. Both signals name files-07 as a detail. When a case opens, we look at the machines its signals name, and pull in other owners' signals from the same machines after that time. We look again whenever a new signal names one of them.

An account that joins this way pages Priya again, as step 9 says. The wiped log on files-07 comes in the same way: that signal belongs to files-07 itself.

Two limits keep this from joining everyone. Only signals join, never ordinary sign-ins, since hundreds of people use files-07 every day. And we go one step from the case. Priya can widen it by hand.

Some attacks never gather on one owner at all. In **password spraying**, one outside address tries a common password on hundreds of accounts, once each. Each account shows a single failed sign-in. So the namer also copies failed sign-ins to a small stream split by the *source address*, and one more detector counts those.

### Choosing the 70 {#tuning}

The 70 decides how many cases open, and what slips through. So measure both.

First, replay the last month's signals at several limits, and count the cases each would have opened. The team's {{cases_capacity}} is a ceiling. Aim for well under half, since a bad day brings several at once.

Second, run practice attacks: people paid to break in, using the usual tricks. Each must still open a case. The replay gives the lowest limit the team can live with, and the attacks give the highest one that's safe. If those two don't meet, the rules need work, not the number.

A new rule runs silently for two weeks, so we see how often it fires before it adds points.

And a rule can break. After a software update, "a new program ran" fires for every machine at once. So each rule has a limit per hour. Past it, the rule stops adding points, and the team is told once.

### Searching the past for something learned today {#look-back}

Today someone publishes an address that intruders used last spring. Were they here too?

A job looks the address up in the year's indexes, newest first. Each match becomes a signal at the time it happened, on the owner's timeline. A match older than {{keep_days}} is kept until its case closes.

For the slow intruder of step 8, a weekly report lists the owners with the most kinds of signal over {{keep_days}}.

### The intruder turns on our system {#own-attacks}

**False lines.** A collector accepts lines only from a machine with a **client certificate**, a key pair made for it alone. So files-07 can lie about itself, but not about pay-02.

**A flood.** Millions of junk lines could bury the real ones. Each machine has a limit at the collector. Past it, the extra lines are counted and dropped, and the count becomes a signal of its own.

**Our own search.** The events say a lot about people. Only the security team may search, each search is written to the archive, and a rule watches for odd ones.

**Teaching the baseline.** A patient intruder could do a little more each week, until it looks normal. So a new country or server joins the baseline only after two weeks without a case. And some limits never move, such as how many machines an ordinary account may try.

### Losing the whole centre {#second-centre}

If the first centre is gone, every collector starts holding, as in a cut. Nothing collected is lost for {{spool_days}}. But nobody is watching either.

So a second centre runs the same system, far away. The first sends it a copy of everything it keeps, a few seconds behind: the streams, the archive, the hourly files with their indexes, and the timelines.

The saved baselines and loan tables go too. Without them, every event would look new, and signals would flood in. The price is storing it all twice.

{{figure: second-centre}}

The copy may lack the last few seconds. So collectors keep each batch until the second centre has it as well, and when they switch, they send again from the last number it saved. Its detectors read on from the copied place. A signal made twice has the same id, so it counts once.

Only one centre may page. The right to page is a **lease**, kept in a third place: it runs out after a minute unless the centre renews it. When the first centre is cut off, it can't renew, so it stops paging. The second then takes the lease and starts.

A few rules also run on the collector itself, such as a known attack tool. When a site is cut off, its collector can still page over the office's own internet line. That covers the clearest attacks, not the ones that need a timeline.
