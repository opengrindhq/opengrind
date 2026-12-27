## The question {#question}

Tansy is an online shop, built from hundreds of small services. When something goes wrong, a service writes an error line. Design a system that reads every error line as it's written, and rings an engineer's phone about a second after a real problem starts.

{{figure: question}}

Most error lines are harmless. A shopper closes the browser halfway through paying, and that's an error line too. A real failure writes the same line thousands of times, and the engineer still needs only one call.

Here's a small case to keep in mind. These five lines came from checkout, the service that takes payments. How many different failures are they?

{{figure: five-lines@lines}}

Step 2 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many error lines arrive? | Up to {{peak_lines}} at a busy hour. A very bad day can bring more. |
| When does the clock start and stop? | It starts when the line that proves the problem is written. It stops when we hand the page to the paging service. |
| What's worse, a missed failure or an extra page? | A missed one. But engineers who get twenty pages for one failure stop reading them. |
| What counts as a problem? | A known error that jumps well above its usual level, and an error nobody has seen. Teams also want rules of their own. |
| Do we keep every line, for searching? | No. Another system does that. |
| Who decides whose phone rings? | A paging service we already have. It knows who is on call, and calls the next person if nobody answers. |

So we're building the part in the middle. Lines go in, and two things can come out. A **page** rings a phone. A **message** is only a post in the team's channel, to read when there's time.

A failure, as people see it, is an **incident**. The question asks for one alert for each incident. For us, that means one page.

We're not building the search, the on-call schedule, or alerts on things that aren't error lines, such as slow replies.

## The numbers that matter {#numbers}

- **{{peak_lines}}**, at a busy hour. One server can't read that many. That can wait until step 7.
- **{{promise_s}}**, from the line that proves a problem to the page. So we can't wait for a minute to finish before looking. Every line is checked as it's counted.
- **{{known_patterns}}** in a month. A pattern is one kind of error, whatever the order number in it. That's few enough to remember every one exactly.

{{all-numbers}}

## Step 1: Page when errors pile up {#too-many-errors}

Start small: one server, watching one service. Mina is on call for checkout. When checkout starts failing, her phone should ring about a second later.

> Think first: Checkout starts failing. How does one server notice within a second?

Checkout sends its error lines to the server as it writes them. The server counts the lines from the last {{window_s}}. When the total climbs to {{limit}}, it calls the paging service.

It needs only ten numbers for that: a slot for each second. A line adds one to the slot of the second it was written. Slots older than ten seconds are emptied. After every line, the server adds up the ten slots.

{{figure: ten-slots}}

In {{fig:ten-slots}}, the card gateway stops answering. That's the service, outside Tansy, that charges cards. Checkout waits three seconds for each reply, so its first timeouts are written at 14:00:03. They fill the newest slot, the total reaches {{limit}}, and Mina is paged.

This is a **sliding window**: a stretch of time that moves forward all the time. Two simpler ways don't work.

| Option | Verdict |
|---|---|
| Save the lines, and query them once a minute | Breaks: a failure just after a check waits most of a minute |
| Count in fixed blocks of ten seconds, and look when each ends | Breaks: a page can wait ten seconds, and a burst across two blocks is cut in half |
| A window that slides, checked on every line | Our pick |

There is no timer: the line that reaches the limit sends the page. We don't wait for lines still on their way either, because they could only raise the count.

The count lives in one server's memory, and we'll come back to that. The bigger problem is that one total stands for everything that can go wrong in checkout.

## Step 2: Tell one failure from another {#which-failure}

{{fig:ten-slots}} caught checkout at a quiet moment. Usually it writes about 25 "Client hung up" lines in ten seconds, from shoppers who closed the browser. Add six ordinary odds and ends, and the total is 31. Mina is paged for nothing.

> Think first: These five lines came from checkout. How many failures are they, and how could a program tell?

With a higher limit, a real failure would have to climb over all that noise first. So count each failure on its own.

Grouping by the whole text fails, as {{fig:five-lines}} hints. Every line has its own order number or session, so five lines make five groups of one.

{{figure: five-lines@by-text}}

But two lines of one failure differ only in their details. So the server blanks out the parts that vary, such as an order number or a time. What's left is the line's pattern: "Card gateway timeout after # ms, order #".

{{figure: five-lines@by-pattern}}

So the five lines are two failures.

The server then makes a **fingerprint** of each line. That's a short code worked out from the service, the kind of error, the blanked message and the functions it came through. It comes from a hash, a function that always turns the same input into the same code. Same fingerprint, same failure.

Each fingerprint gets its own ten slots and its own total. We leave out line numbers in the code, since every deploy moves them.

The blanking is a judgement, and it can miss both ways. Leave a customer's name in, and one failure becomes thousands of patterns, each too small to page. Blank out the words "card gateway" too, and a timeout on any other service looks the same. Go deeper has the recipe we use.

Each pattern now pages when it reaches the limit. And it can reach it again and again.

## Step 3: Page once while a failure lasts {#still-failing}

It's 11:20, and the card gateway is shaky. {{fig:wobble}} shows the timeouts in the last ten seconds, counted once a second. The count climbs over {{limit}} three times, so Mina gets three pages for one failure.

{{figure: wobble@crossings}}

> Think first: The timeouts wobble around the limit, and Mina has three pages in six seconds. What should the server remember?

It should remember that this failure is already known. When a pattern reaches its limit, the server opens an incident: a row in a table that says this pattern is failing. It pages only if it was the one to add the row.

```sql
-- open an incident, unless this pattern already has one open
INSERT INTO incidents (fingerprint, started, page_sent)
VALUES ('c41d', '11:20:01', false)
ON CONFLICT (fingerprint) WHERE closed IS NULL DO NOTHING;
```

The last line of the query means: if this pattern has a row that isn't closed, add nothing.

While the row is open, more lines of that pattern raise the count on it, and nothing else happens. Treating repeats of one thing as one is called **deduplication**.

When should it close? If it closed at the first dip, the next climb would be a new page. So it closes only after {{quiet_min}} in a row below the limit.

{{figure: wobble@incident}}

| Option | Verdict |
|---|---|
| Wait until the count has stayed high for a minute, then page | Works at a cost: the wobble settles, but every real page is a minute late |
| After a page, stay quiet for ten minutes | Works at a cost: an hour-long failure still pages six times |
| Page at once, and keep the incident open until it's been quiet for a while | Our pick |

The table is on disk, so a restarted server doesn't page again for the same failure. But it could crash after adding the row and before calling. It would come back, see an open row, and think the page had gone. So the row also says whether its page was sent, and Go deeper shows how that's used.

The cost: a failure that comes back within {{quiet_min}} makes no second page. Neither does one that gets much worse while it's open. Go deeper returns to that too.

## Step 4: Notice a jump, not a busy evening {#own-usual}

More people shop in the evening, so more of them close the browser. "Client hung up" reaches 50 in ten seconds every night, and every night it pages. Card gateway timeout is usually at 1. For that pattern, reaching the limit is a disaster.

> Think first: Client hung up reaches 50 every evening and is harmless. Card gateway timeout at 30 is a disaster. What rule fits both?

No single limit does. Set it at 60, and the timeouts need twice as many failures before anyone hears. So compare each pattern with itself.

For each pattern, the server keeps its usual level: an average of its ten-second counts over about the last day. It's one number, and every ten seconds a little of the newest count is mixed in. This is the pattern's **baseline**.

A pattern now pages when two things are both true: at least {{limit}} in the window, and at least {{times_usual}} its usual.

{{figure: usual-levels}}

{{fig:usual-levels}} draws both tests. Client hung up is over the fixed limit, but it's only at twice its usual, so nobody is paged. The timeouts reach the limit, at thirty times their usual, and Mina is paged.

Both tests are needed. The jump alone would page for a pattern that goes from one line to six. The limit alone pages every busy evening.

While a pattern's incident is open, its average is frozen. Otherwise a long failure would slowly teach us that failing is usual.

This has two costs. A pattern that's noisy all day hides a small failure, until its team sets a tighter rule, in step 6. And a slow climb over days is missed, since the average climbs with it. Go deeper adds a longer window.

## Step 5: Catch an error nobody has seen before {#never-seen}

At 10:30, a new version of checkout goes out. A line shows up that nobody has seen: "Missing currency", 3 times in ten seconds. That's nowhere near the limit. But it's new, seconds after a deploy.

> Think first: Missing currency appears for the first time, three lines after a deploy. How do we know it's new, and should we page?

Keep a patterns table, on disk. It has a row for every fingerprint seen in the last month, with its first and last sighting and one example line. The server also holds the list in memory, where it looks up each line's fingerprint. If it isn't there, the pattern is new.

{{known_patterns}}, at about a kilobyte each, come to {{known_bytes}}. That fits in one server's memory.

A Bloom filter, a small structure that answers "seen before?" and is sometimes wrong, would take far less. But now and then it would say "seen" about a new error, and nobody would be told. We don't need to save that memory.

The first line of a new pattern posts a message in the team's channel, at once. It doesn't page. Every deploy brings a few new error messages, most of them harmless, and people would learn to ignore the phone.

But a new pattern has no usual level yet. So for its first day it gets a lower limit instead: {{new_limit}} in the window. {{fig:first-sight}} shows Missing currency spreading with the deploy. It reaches that limit at 10:30:17, and Mina is paged.

{{figure: first-sight}}

The cost is a lot of messages on a busy deploy day. And if the table is lost, all the old errors look new at once. So it has a second copy.

## Step 6: Let each team write its own rules {#team-rules}

So far we chose every limit. The refunds team has a rare, serious error called "Ledger out of balance", and wants a page on the first one. Every team will bring a few of its own. Across the company, that will be {{rules}}.

> Think first: There are {{rules}}. A line arrives. How do we avoid comparing it with all of them?

A rule is data, not code. It says which lines it covers, what must be true, and whether to page or to post. A team changes a row in a table, and nothing is deployed.

```json
{ "team": "refunds",
  "match": { "service": "refunds", "pattern": "Ledger out of balance" },
  "when": { "lines": 1, "seconds": 10 },
  "then": "page" }
```

Every service starts with our default rule, which is the limits from steps 1 to 5.

A rule looks at the service and the blanked message, and those are the same for every line of a pattern. So we match rules once, when a pattern is first seen, and keep its short list of rules next to its count. After that, a line is checked against two or three rules.

{{figure: match-once}}

Running each rule as a query, every second, would read the same lines thousands of times. Looking up a service's rules for each line is better, but every repeat works out the same answer.

When a rule changes, only the patterns it can cover are matched again. For one team's rule, that takes seconds. A change to the default covers every pattern, so it runs in the background.

A rule sees only what the pattern keeps. It can't ask about one order number, since that was blanked out. It can't ask about one host or one data center either. Go deeper gives a data center a count of its own.

A careless rule also pages people. So a new rule can first run in watch mode, where it only records the pages it would have sent.

All of this works on one server, for a few services.

## Step 7: Take a million lines a second {#million-lines}

Now the whole company moves in, with {{peak_lines}}. Turning a line into a pattern is the heavy part, and one server manages about {{collector_rate}}.

> Think first: One server reads {{collector_rate}}. We get {{peak_lines}}. How do we split the work so that every count stays whole?

Spreading lines evenly over many servers breaks the counting. Thirty timeouts, shared by twelve servers, are two or three on each. No server sees thirty, and nobody is paged.

{{figure: split-by-pattern@any-counter}}

Look at what the server remembers: the ten slots, the usual level, the first sight, the matched rules. Every one of them belongs to a single pattern. So give each pattern to one server, and nothing we built has to change.

But we only know a line's pattern after reading it, and reading is the heavy part. So the work splits into two stages.

1. Collectors read lines and work out their patterns. Any collector can take any line. We run {{collectors}}: enough for the peak, and half as many again for a lost machine or a worse day.
2. Counters do everything else the one server did, each for its own share of the patterns.

Between them sits a queue, such as Kafka. A queue holds messages until they're read, and it keeps them for a few days in case someone must read them again. It's cut into slices called partitions, and each counter reads its own. The fingerprint picks the partition, so it's the **partition key**: the field that decides where a message goes.

{{figure: split-by-pattern@by-pattern}}

On each host, a small program called an agent reads new error lines, and sends them to a collector every tenth of a second. If a counter falls behind for a moment, its messages wait in the queue and aren't lost.

Splitting by service would keep counts whole too. But the biggest services are too much for one server.

The cost is two more stops on the way to the phone, some tens of milliseconds each. And our {{counters}} are full at the peak. They share a message for every line, so each gets {{counter_full}}, which is all it can take. A big failure is about to need more.

## Step 8: Keep up when one failure floods {#one-flood}

At 14:00:03, every checkout host times out, and tries again, and times out again. That's {{flood_rate}} of one pattern. They all go to the one counter that owns it.

> Think first: {{flood_rate}} of one pattern, and the counter that owns it takes {{counter_rate}}. What do we do?

{{figure: flood@rates}}

The counter falls behind during the very failure it's there for. The timeout pattern is a **hot key**: one key that sends its machine more than it can take. More counters don't help, because the pattern still lands on one of them. Splitting it over several would leave each with part of the count, and someone would have to add the parts.

But a counter doesn't need the lines, only how many there were. So each collector adds up its lines for {{sum_ms}}, then sends one message for each pattern it saw: the fingerprint, the second, how many, and one example line.

{{figure: tenth-of-a-second}}

However big the flood, each collector now sends one message for it every tenth of a second. From all {{collectors}}, that's {{flood_sums}}. It doesn't grow when the failure does.

{{figure: flood@summed}}

A pattern seen once still sends its one message, so there are never more messages than lines. On a busy hour, a counter's load falls to {{counter_sums}}. The counters have room again.

Every line now waits up to {{sum_ms}} more. A longer wait would send fewer messages, but take more of our second.

A collector also holds lines that would die with it. So it answers an agent only when their sums are safely on the queue. An agent that gets no answer sends its batch again, to another collector.

If only the answer was lost, those lines are counted twice. That only raises a count, so at worst a page goes out a little early.

One pattern now makes one page, at any size. But the gateway's failure isn't one pattern.

## Step 9: Send one page when four services fail {#one-cause}

The card gateway is down. Checkout times out, and so do refunds and subscriptions, which charge cards too. Orders fails because it calls checkout. Four services now page, for one cause.

> Think first: The gateway fails, and four services page within seconds. How do we send one page, without waiting to see who else fails?

No counter can see all four, since each pattern has its own. So counters stop paging. When a pattern crosses its limit, its counter sends an alert to a new part, the incident service. Only this part opens incidents and pages people.

The first alert opens an incident and pages at once. A later alert joins it if two things are true. It comes within {{join_min}} of the incident's start, and the two are linked.

What links them is on the line itself. An error line names its target: the service it failed to reach. Two alerts are linked when they name the same target, or when one names the other's service.

{{figure: four-services@joined}}

Checkout's timeouts name the gateway, so they open the incident, and Mina is paged. Refunds and subscriptions name the gateway too, so they join. Orders names checkout, which is already in the incident, so it joins.

Each of those teams gets a message, and no second phone rings. This is **alert grouping**.

Then at 14:01, refunds writes "Ledger out of balance". Refunds is in the incident already, but this line names no target, and no alert there names refunds. So it isn't linked. It opens its own incident, and the refunds engineer is paged.

{{figure: four-services@ledger}}

Holding every page for half a minute would group the alerts well, but make every page late. Joining everything that starts together would hide the ledger error inside the gateway's incident.

New patterns take the same road. A counter reports a first sighting, and the incident service adds it to the patterns table. It posts a message only if it was the one to add the row.

A counter also reports when its pattern has been quiet for {{quiet_min}}. The incident closes when all its patterns are quiet.

Alerts are few, even when lines aren't. So one copy of the incident service is enough. It decides whether to open or join in its own memory, one alert after another, so two alerts at the same moment never open two incidents.

The rows and the paging calls that follow go out side by side, so a slow call holds up nobody. A second copy, the standby, waits in case the first dies.

Linking is a guess, not proof, and it can be wrong in three ways.

- An extra page. An error that names no target pages on its own. So does a linked service that starts failing more than {{join_min}} in.
- The wrong phone. Say orders' alert comes first, so it opens the incident, and the orders engineer is paged. Checkout's alert then joins, because orders named checkout. Mina, who is nearer the cause, gets only a message.
- A hidden failure. Two different faults behind one shared database look linked. The second only posts a message.

For the wrong phone, we add a rule. When a service joins an incident that names it as a target, its team is paged too, unless it has been already. So orders and Mina are both called.

An alert can also be linked to two open incidents. Then it merges them, after both phones have rung.

For a hidden failure, a team's rule can say "always page", and those alerts never join quietly. Every incident also lists its alerts, and an engineer can split one off.

All this works as long as every machine does.

## Step 10: Lose a counter without going quiet {#counter-dies}

Suppose that at 14:00:02 the counter that owns Card gateway timeout dies. Its slots and usual levels were in memory. The timeouts begin one second later.

> Think first: The counter for Card gateway timeout dies one second before the timeouts start. Who pages Mina?

One answer is a counter that saves its memory every minute. When it dies, a new one loads the saved copy, and reads what it missed from the queue. The counts come out right, but late, since noticing the death takes time and so does reading. Its patterns can go unwatched for {{single_gap_s}}.

So run two counters for every partition, on different machines. Both read the same messages and keep the same counts, all the time. Both send every alert.

{{figure: twins}}

Mina's phone still rings once. The incident service ignores an alert for a pattern that already has an open incident, and a first sighting it has already posted. So on a normal day, the second copy changes nothing. When one counter dies, the other goes on.

Two live copies that both do the work all the time are called **active-active**.

A spare that only takes over at a death would stay silent until the death is noticed, some seconds later.

The dead counter still needs replacing. Its replacement loads the counts the twin last saved, with the place in the queue they go up to. Then it reads on from there, and in about half a minute it has caught up. Every message says which second its lines were written in, so old lines land in old slots.

The cost is twice the counters, and step 8 left them little to do, so that's cheap. The slower twin can also send its alert late, after the incident has closed. That would page again for a failure that's over. So each alert says when the limit was crossed, and one from inside a closed incident is dropped.

Go deeper covers the other parts. What's left is more lines than the collectors can read.

## Step 11: Stay on time in a storm of errors {#too-fast}

It's four in the afternoon, and a database that everyone shares fails. The whole company writes {{storm_lines}}. Our collectors, all together, read {{collector_capacity}}.

> Think first: {{storm_lines}} arrive, and we can read {{collector_capacity}}. Which lines do we leave out?

If we leave out nothing, the lines wait. A line written one minute into the storm waits {{storm_wait_s}} to be read. The wait grows every minute, as {{fig:waiting-line}} shows. Nothing is lost, but every page is late.

{{figure: waiting-line}}

So something must be left out. Doing that on purpose, to keep the rest on time, is **load shedding**.

New collectors take minutes, and the storm is now. Keeping one line in ten at random is quick, and dangerous.

Say Ledger out of balance writes three lines. Each has nine chances in ten of being dropped. The chance that all three are is {{drop_miss}}.

A failure's thousandth line tells us only "one more". Its first line tells us everything. So keep the first lines, and count the rest.

When a line's wait at a collector passes {{wait_ms}}, the collector's answers tell the agents to switch to a short form. An agent that gets no answer switches by itself.

Every error line names its place, the line of code that wrote it. For each place, the agent now sends the first {{whole_lines}} of each second whole. For the rest, it sends only a count, with every batch.

{{figure: short-form}}

A count alone doesn't say which pattern it belongs to. So an agent stays with one collector for the whole second. That collector has seen the first lines from the place, and adds the count to their pattern, with nothing more to read. If it dies, the agent picks another and sends the first lines again.

In a storm, a host has about ten places writing errors. Three lines from each, over {{hosts}}, make {{short_lines}}, and the collectors keep up.

Ledger out of balance comes from a place of its own. So its first line gets through, and the refunds engineer is paged.

The counts also say how many lines there really are. So the agents go back to whole lines only when the full number fits again.

This has costs, so the short form is only for storms.

- The counts become estimates. One place can write several patterns. If two of its first three lines were timeouts, the collector gives two thirds of the count to timeouts.
- A rare error that shares a busy place can stay hidden for the whole storm, counted as its neighbours.
- A page in the storm's first moments can take a little over a second, before every agent has switched.

Every page sent in a storm says that its counts are estimates.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is the gateway's failure on a normal day, when no machine has died.

{{figure: flow-page}}

The second flow begins a little later, when orders fails too.

{{figure: flow-join}}

Here's what is kept where. Only a counter's memory is lost in a crash, and its twin holds the same counts.

{{figure: stores}}

## In the interview {#interview}

Get one server right first. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what counts as a problem, when the clock starts, what's worse |
| 12 | Steps 1 to 4: a window, patterns, one page a failure, a usual level |
| 6 | Steps 5 and 6: new errors, and teams' own rules |
| 10 | Steps 7 and 8: split by pattern, and one flood |
| 12 | Steps 9 to 11: one cause, a dead counter, a storm |

Expect a push on one of these. Each is answered under Go deeper.

- Where does the second go?
- What if lines come ten minutes late?
- What if the incident service dies just before it calls?
- A failure is slow, or spread thin. Do you catch it?
- Who tells you when this system is down?

What each level should show:

{{levels}}

## Recap {#recap}

Each step fixed a page that was wrong, late or missing.

1. Too many errors: a sliding window, checked on every line.
2. One total for everything: a count for each fingerprint.
3. Three pages for one failure: an incident that stays open until it's quiet.
4. Busy evenings: a limit, and a jump over the pattern's own usual.
5. New errors: a table of known patterns, a message, and a lower limit.
6. Teams' rules: matched once for each pattern.
7. A million lines a second: read anywhere, then split by pattern.
8. One flood: add up at the collectors.
9. Four services failing for one cause: join the alerts that name the same target.
10. A dead counter: two that both count and both send.
11. More lines than we can read: the first lines from each place, and a count.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### Where the second goes, and how many machines {#the-second}

{{fig:second-budget}} lays the path end to end. Each part is timed at its slow case, the time it beats 99 times in 100.

{{figure: second-budget}}

It comes to {{path_ms}}. The biggest part is handing the page to the paging service, which isn't ours to speed up. In a storm, a line may also wait {{wait_ms}} at a collector. That's {{storm_path_ms}}, still inside the second.

Our clock stops there. The phone network adds a few seconds more, so say that in an interview.

The collectors, the counters and their twins come to {{machines}}.

Everything is spread over three data centers, and twins never share one. So losing a center leaves a counter for every pattern, and {{collectors_peak}}. That's just enough for the peak. Anything more goes into the short form until we've added machines.

### Making good patterns {#good-patterns}

Services that write structured lines make this easy. The message's template and its values arrive apart, so we keep the template. For the rest, we blank out numbers, addresses, long codes and anything in quotes.

The fingerprint also uses the functions the error came through. We keep the top few that are our own code, and skip those of libraries.

A message with a customer's name in it can still slip through, and make a new pattern for every customer. So each service may add a few hundred new patterns an hour. The rest go into one pattern called "other", which is counted and pages like any pattern. The team gets a message about it.

Changing the recipe is the dangerous part. Every fingerprint changes, and all the old errors would look new at once.

So the new recipe runs beside the old one for a day. It learns its patterns and usual levels, and pages nobody. Every line is worked out twice that day, so we nearly double the collectors for it.

{{figure: new-recipe}}

### Failures the two limits miss {#missed-by-limits}

**A slow failure.** A bug hits one order in a thousand, writes five lines a minute, and never reaches the limit. So each pattern also keeps an hour, in sixty slots of a minute, with a limit and a jump of its own. That page comes minutes late, but it comes.

**A failure spread thin.** One bad setting breaks forty things in a service, and each writes only eight lines. So collectors send one more sum for each service, with the service's name as its key. It lands on one counter, which treats it as one more pattern.

**A failure in one place.** One data center fails, and its lines are lost in the total. The same trick works: a sum for each pattern and data center together. It adds messages, so a team turns it on only for the patterns that need it.

**A usual that has really changed.** A new feature doubles the traffic, and a pattern settles at a higher level. Its incident stays open, and its average is frozen. An engineer marks it "normal now", and the average starts again from today.

### Lines that arrive late {#late-lines}

A data center loses its network for ten minutes. Its agents hold their lines, then send them all at once. If we counted them when they arrived, they'd look like a huge new failure.

They count in the second they were written. For patterns with late lines, a counter opens slots for those older seconds, up to fifteen minutes back. It checks the old window the same way as the new one. If the old window crossed the limit, the page goes out, and gives the real time of the failure.

The queue itself can also stall. Say it's stuck for {{stall_s}}. The counters then read faster than new messages come, and catch up in {{catch_up_s}}. Until then every page is late, and our screens say by how much.

{{figure: catch-up}}

A host's clock can be wrong. So the agent also stamps the moment it sends, and the collector compares that with its own clock. It shifts the batch by the gap.

### When the other parts die {#other-deaths}

**The incident service** has a standby. The working copy holds a **lease**, a claim in the database that runs out unless it keeps renewing it. If it dies, the standby takes over in about ten seconds. Counters send an alert again until someone answers, so alerts from those seconds are late, not lost.

It could die after writing the incident and before calling. So the row first says that its page is still owed, and says "sent" only after the call. The standby looks for pages that are owed, and sends them.

{{figure: page-owed}}

It may send a page that had already gone. Each page carries the incident's id, so the paging service can drop the repeat. A copy that hung and woke up can't open anything either. Each new holder of the lease has a higher number, and the table refuses writes with an old one.

**The paging service is down.** We keep trying. After a few seconds we also send texts ourselves, from a copy of the on-call list we take every hour.

**The incidents table is down.** The lease is there too, so the working copy can't renew it, and the standby can't take it. The working copy keeps paging, from the incidents it holds in memory. If only its own link broke, the standby takes over as well, and both may page. That's the better mistake.

**The queue takes no writes.** It keeps each message on three machines, so this takes more than one loss. Until it's back, no page can go out, and the watcher, below, calls our engineer. Collectors don't answer, so agents hold up to fifteen minutes of lines on the host's disk. Then they send them in the short form, for the seconds they were written.

**A collector dies.** Its agents get no answer, and send their batches to another one.

**A message that crashes a counter** would crash its twin too. After a second crash on the same message, a counter skips it, puts it aside and tells us.

**Adding counters** must not split a pattern. So the queue has a few hundred partitions from the start, far more than there are counters. Whole partitions move. The new owner loads that partition's saved counts and reads on, while the old one keeps counting until it has caught up.

### An open incident that gets worse, or never ends {#getting-worse}

Someone takes an incident while it touches a few hosts. Twenty minutes later it touches them all, and it's still the same open row. So we note the count when someone takes an incident. If it passes ten times that, we page again.

A team can mute its own service during planned work. A mute always has an end. Its alerts still post messages, and whatever is still failing at the end pages.

Nobody may fix an error for days, and its incident stays open. Each team gets a daily list, oldest first, and either fixes them or marks them as normal.

A shared failure can still open dozens of incidents at once, when most of its lines name no target. When more than twenty open in a minute, the engineer for shared systems gets one page that lists them.

### Who pages us when we're down? {#watch-us}

If this system stops, nothing rings, and that looks like a quiet day. So a test host writes made-up errors all day. They go all the way through, from the agent to the incident service.

{{figure: test-line}}

There is one fixed test error for each partition, and each is written once a minute, from its own place in the code. One line is enough to page. Its rule sends that page to a small watcher, which runs on someone else's machines.

Then its incident closes at once, ready for the next minute. These patterns are known in advance, so they post no messages and meet no cap.

The watcher calls our own engineer, without using any part of ours, in two cases. When one partition misses twice in a row, nobody is counting its patterns. When nothing at all arrives for ten seconds, we're down.

It also times each one, so we hear that we're slow before anyone else does.

### Other ways {#other-ways}

A stream processor such as Flink can run the counters. But it recovers from a crash by loading a saved copy, so you'd still want two running to stay within the second.

Querying the log store every few seconds needs no new system, and suits a small company. But a storm is when that store is busiest.

Working out patterns on the hosts saves sending the lines at all. But it takes processor time from services that may already be failing.

A map of which service calls which would join more alerts than the target on the line does. It has to be kept true, and an old map joins the wrong things.
