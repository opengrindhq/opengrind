## The question {#question}

A delivery app needs a dispatcher. Each order becomes a job: one pickup and one drop.

The dispatcher gives each job to a courier who is near the pickup, free, and able to get there about when the food is ready. Couriers move all the time, and their phones report where they are. Jobs come in bursts at dinner time. Design it.

{{figure: question}}

We'll follow one order the whole way. It's Friday, 19:02, and Mira orders noodles from Lotus Noodles. Dev is a street away, Kai two streets away, and Ana a few streets further. Noor is near by too, but her phone died two minutes ago, and she never logged out.

Here's one problem to keep in mind. A second after Mira's order, another job arrives, at Crumb Bakery.

Dev is 2 minutes from Lotus Noodles and 3 from Crumb Bakery. Kai is 3 minutes from Lotus Noodles and 12 from Crumb Bakery. {{fig:pair-up}} draws them.

If each job takes the nearest free courier as it arrives, how long do the two couriers drive, in all, to reach their pickups? Step 6 answers it.

{{figure: pair-up@case}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many jobs, and how many couriers? | {{jobs_per_day}} on an ordinary day, across one large country, the busiest hour several times the average. About {{couriers_online}} online at the peak. |
| How often does a courier's app report where it is? | Every {{ping_s}}, all day. |
| What is one job? | One pickup and one drop, for one courier. The order system says when the food will be ready. |
| Does a good match matter more than a fast one? | A good match fast beats a perfect match late. A job should be offered within seconds. |
| What if a courier says no, or doesn't answer? | Both happen all the time. The job must move on, and a courier whose app has gone quiet must stop getting offers. |
| Do we work out routes and travel times? | No. A route service gives travel times, and you can call it. |
| Must it be fair to couriers? | Yes. No courier should go without offers for long, and none should be flooded with them. |

So the system must do six things:

- Keep a live view of where every online courier is, and whether they're free.
- Choose a free courier near the pickup who gets there about when the food is ready.
- Offer the job, and take a yes, a no or a silence.
- Give each job to exactly one courier, and each courier at most one job.
- Move a job on when its courier declines, answers late or vanishes.
- Stay fair to couriers, and keep up through the peak.

The peak is the busiest hour. Then {{ping_qps}} position reports arrive, and {{peak_jobs_qps}} new jobs.

A courier whose app went quiet should stop getting offers within {{silent_s}}. Reports must never slow matching.

We're not building routes, prices, payments or the customer's app. A job has one drop, and a courier carries one job at a time. The whole country is one system for now; Go deeper says what changes if each city stands alone.

## The numbers that matter {#numbers}

Two streams come in, and they're nothing alike.

Each of {{couriers_online}} reports every {{ping_s}}. That's {{ping_qps}} at the peak, all day long.

Jobs are far fewer: {{jobs_per_day}}. The busiest hour runs at {{peak_factor}} the day's average rate, so new jobs come at {{peak_jobs_qps}}.

So for every new job, {{ping_per_job}} arrive. {{fig:rates}} draws the two beside what one database writes in a second.

{{figure: rates}}

That splits the design in two. The jobs fit in one database, and the positions don't.

Yet positions are small. Each courier's latest report takes about {{state_bytes}}, so every courier fits in {{index_bytes}}. Their rate, not their size, is the problem.

## Step 1: Give each job the nearest free courier {#nearest-query}

Mira's job needs a free courier near Lotus Noodles, within seconds. Start simple.

> Think first: What's the simplest way to give Mira's job a nearby free courier?

Use one database, which we'll call the job store, with two tables. The couriers table has one row per courier: where they are, whether they're free, and when they last reported. The jobs table has one row per job.

The courier's app talks to a gateway: a server that keeps each phone's connection open, so we can push messages to it. Every {{ping_s}}, the app sends its position, and the gateway writes it to the courier's row.

When Mira orders, the order system saves her job as pending, which means it waits for a courier. It's saved before anything else happens, so a crash can only delay the job, never lose it.

One dispatcher, a single program, takes pending jobs one at a time. For each, it asks the job store for the nearest free courier:

```sql
-- Mira's job, at 19:02
SELECT id FROM couriers
WHERE free
ORDER BY distance(position, :lotus_noodles)
LIMIT 1;
```

Then it marks Dev busy, marks the job his, and pushes the job to his phone through the gateway.

{{figure: courier-table}}

{{fig:courier-table}} shows the table at 19:02. Here `distance` is the straight line between two points, which the database works out at once. Driving time would be better, but asking the route service about every courier, for every job, is far too many calls.

This works for a town. But every report is a database write, and every job reads the whole table. Next, count the reports.

## Step 2: Keep up with every courier's reports {#live-positions}

Every report is still a write to the job store.

> Think first: Couriers send {{ping_qps}}. One database takes about {{db_writes}}. Where do the positions live?

Look at {{fig:rates}} again. The reports alone are several times what one database writes, and the jobs need that database too.

Yet a position is worth something for a few seconds, until the next report replaces it. Nobody needs Dev's position from a minute ago.

| Option | Verdict |
|---|---|
| A bigger database | Breaks: reports come hundreds of times faster than jobs, and every one crowds the job writes |
| Write the reports to the database in batches | Works at a cost: disk writes to keep values that are stale in seconds |
| Keep the latest report per courier in memory | Our pick |

So the live view keeps only each courier's latest report, and overwrites it. It lives in an **in-memory store**, such as Redis: a store that keeps its data in memory, so it's fast but starts empty after a restart. Every courier fits in {{index_bytes}}.

Each report also says whether the courier holds a job, so the view knows who is free. The gateway sends reports to the view now, and the couriers table keeps only who holds which job.

Starting empty is fine here. Every courier reports again within {{ping_s}}, so the view refills itself; for those seconds, a search finds fewer couriers.

The gateway also puts each report on a log: a list of messages that only grows, which readers work through at their own pace. It keeps the trail of where couriers went, and nothing live waits on it.

The job store now sees only job writes. Finding couriers near Lotus Noodles, though, still means reading every courier in the view.

## Step 3: Find nearby couriers without reading them all {#map-cells}

Mira's job needs the {{nearby_couriers}} near Lotus Noodles. To find them, the dispatcher reads all {{couriers_online}} in the view.

With every job doing that at the peak, it reads {{scan_reads}} and throws nearly all away. No single machine reads that fast.

> Think first: Mira's pickup needs the couriers near Lotus Noodles. How do we find them without reading the whole fleet?

Sorting by distance doesn't help: the sort still reads every courier.

Cut the map into square cells, each {{cell_m}} wide, and keep a list of the couriers in each cell. A structure like this, which finds things by where they are, is a **spatial index**.

Mira's pickup reads the cell of Lotus Noodles and the eight cells around it. We'll call those nine cells the pickup's ring. Its own cell alone isn't enough: a courier just across the edge would never be seen.

{{figure: around-lotus}}

In {{fig:around-lotus}}, the ring holds Dev, Kai, Noor and Ana. Couriers outside it are never read.

Most reports change nothing but the courier's own entry. Only a courier who crosses a cell's edge moves from one list to another.

A courier goes about {{drift_ping_m}} between reports, against a cell {{cell_m}} wide.

So roughly {{cell_cross_pct}} of reports cross an edge: {{cell_moves_qps}}.

{{figure: dev-moves}}

{{fig:dev-moves}} follows Dev. His first two reports land in one cell, so his entry changes in place. The third crosses an edge, so he joins the next cell's list.

The cells cost two things. A crowded cell holds a long list, and every search reads nine cells, not one.

Each report is now a few operations on one machine, small steps of work such as one write. That machine also answers every ring read.

## Step 4: Spread the reports over several nodes {#split-by-area}

We call one machine of the view a node, or an index node. Let's count what one can take.

> Think first: One node can't apply {{ping_qps}}. How do we split the view so a job still asks few nodes?

A report costs about {{ops_per_report}} on the node: the courier's entry, the cell's list, and the time it came.

One node does about {{node_ops}} while it also answers ring reads. So it applies about {{shard_ups}}, well short of {{ping_qps}}.

The usual split is by id: courier 17 to one node, courier 18 to the next. Here, that spreads the couriers near Lotus Noodles over every node, so every job asks every node.

So split by area instead. Each node owns a block of neighbouring cells, and takes the reports of the couriers inside it. One node's slice of the data is a **shard**. The gateway knows which node owns which block, and sends each report there.

{{figure: city-split}}

A pickup's ring usually lies inside one block, so it asks one node. Near a block's edge, it asks two. Where four blocks meet at a corner, it asks four, as {{fig:city-split}} shows.

We plan to run each node at half of what it can handle, so a busy evening has room. At half of {{shard_ups}}, the reports need {{busy_shards}}. Add a spare, an idle node kept ready, and that's {{index_shards}}.

That sum assumes an even share, but downtown sends far more reports than a suburb. So each node gets many small blocks, handed out so each takes about the same reports a second.

A courier who drives into another block moves to another node. The gateway remembers each courier's block, and on a change tells the old node to delete the entry.

If a node fails, the spare takes its blocks. Until the failure is noticed and the blocks move, and for up to {{ping_s}} after, those cells look empty or thin.

The view now lists every courier who reports. But it also lists couriers who stopped reporting, and never logged out.

## Step 5: Stop offering work to a courier who went quiet {#quiet-couriers}

At 19:00, Noor's phone dies. She never logs out. The view still says she's free, near Lotus Noodles, and it keeps saying so. Every offer sent to her would go unanswered.

> Think first: Noor's phone dies and she never logs out. What should the view say about her a minute later?

Dropping a courier at the first missed report is too quick: one report lost in a tunnel would drop a working courier. Waiting for a logout is far too slow: a dead phone would look free for hours.

So each courier's entry carries the time of their last report. The node writes that time by its own clock, not the phone's. A phone's clock can be wrong, and one clock should decide.

An entry with no report for {{silent_s}} drops out of searches by itself. A time after which an entry stops counting unless renewed is a **time-to-live**. Here, it's {{missed_pings}} missed in a row, so one lost report never drops anyone.

{{figure: noor-quiet}}

{{fig:noor-quiet}} shows Noor's reports stopping at 19:00:00. At 19:00:30 she drops out of searches. By 19:02, when Mira orders, no search finds her.

If Noor comes back, her next report shows her again. If she doesn't, the node deletes her hidden entry a few minutes later, so the view never fills with couriers long gone.

There's a cost. For up to {{silent_s}}, a dead phone still looks free, and a job may be offered to it and wait out that offer.

Now the view shows only couriers who are really there. The next trouble is two jobs that want the same courier.

## Step 6: Match the jobs that arrive together {#batch}

Back to the problem from the start. Mira's job arrives at 19:02:00, and Crumb Bakery's a second later.

> Think first: Two jobs arrive a second apart, and Dev and Kai are free. How do we choose?

Nearest first, Mira's job takes Dev, 2 minutes away, and Crumb Bakery's gets Kai, 12 away. That's 14 minutes of driving to pickups.

Swap them, and it's 3 plus 3: 6 minutes.

{{figure: pair-up@together}}

The nearest courier for one job isn't the best choice for the jobs together. So gather jobs for a window, a short stretch of {{batch_window_s}}, and decide them together. Deciding a short window's jobs at once is **batch matching**.

| Option | Verdict |
|---|---|
| Nearest free courier, the moment a job arrives | Breaks: an early job takes the courier a later one needed far more |
| The best pairing of every job and every courier in the country | Breaks: too slow to finish, and the couriers have moved by the time it does |
| Gather a short window, and decide it together | Our pick |

A program called the matcher replaces the dispatcher. It's split by area like the view, taking the pending jobs whose pickups lie in its blocks.

{{figure: friday-burst}}

{{fig:friday-burst}} shows Friday's jobs gathering. When a window closes, the matcher does four things:

1. It reads the free couriers in each pickup's ring from the view.
2. It keeps the {{shortlist}} nearest to each pickup, by straight line.
3. It makes one call per pickup to the route service, for those couriers' driving times.
4. It picks the pairs with the lowest score in all.

A pair's score starts as its driving time, and it counts the food too. Arriving after the food is ready leaves it going cold; arriving long before leaves the courier standing. Both add to the score.

So a job joins a window only when its ready time, less a typical drive and a short margin, comes round. Lotus Noodles cooks fast, so Mira's job joins at once. A dish that takes forty minutes joins about half an hour later.

Jobs also come back after a no, so each job passes through about {{offers_per_job}} windows, as step 7 works out. Counting those, a window at the peak holds about {{batch_jobs}}.

That makes {{batch_pairs}} to score, a small sum for one machine. The route service gets at least {{route_calls_qps}}.

When jobs outnumber couriers, as on a rainy Friday, some jobs get nobody. They stay pending and join the next window. Each window a job waits lowers its score, so a far job that keeps losing climbs until it wins.

The cost is time: every job waits up to {{batch_window_s}} before it's offered. If the route service is slow, the matcher uses straight distance over a usual speed for that window.

Kai is now chosen for Mira's job. But he can still say no, or nothing.

## Step 7: Offer a job and hear back {#one-offer}

The job isn't Kai's until he accepts, and couriers say no, or nothing, all the time.

> Think first: Kai is chosen for Mira's job, but he may say no. How do we offer it?

{{figure: who-answers}}

{{fig:who-answers}} draws three ways to ask.

| Option | Verdict |
|---|---|
| Offer it to every courier nearby, first yes wins | Breaks: many yeses for one job, most couriers see a job they can't have, and the fastest phone wins |
| Offer it to a small wave at once | Works at a cost: quicker, but most of the wave is shown a job it loses |
| One courier at a time, back to the window on a no | Our pick |

A new part, the offer service, sends the matcher's pick to one courier, through the gateway. The offer stays open for {{offer_timeout_s}}; after that it lapses, which means it runs out unanswered. How long an offer stays open is its **offer timeout**. The job store's own clock sets when it runs out.

A no or a lapse puts the job back to pending. It joins the next window, and skips the couriers who already passed on it.

It doesn't go straight to a runner-up. The matcher picked one courier per job, not a ranked list, and the next window sees who is free by then.

A small program, the sweeper, runs every second, finds offers past their time, and puts their jobs back to pending. So a server crash mid-offer can't strand a job.

{{figure: offer-timeline}}

{{fig:offer-timeline}} follows a job at Fern Pizza on a quieter night. Leo says no. Priya says nothing, and her offer lapses. Sol says yes.

Now the wait. At {{accept_pct}} accepting, a job takes {{offers_per_job}} on average.

Each round costs a window plus about {{response_s}} for a yes, a no or a lapse. So a job waits about {{seq_wait_s}} for its yes.

At worst, {{max_offers}} in a row lapse, which takes {{max_wait_s}}. Then the job widens its search.

That happens when every one of the {{max_offers}} fails, for about {{escalated_pct}} of jobs. Go deeper covers what happens next.

A push to a phone can be lost; the app then fetches its open offer when it reconnects. And one at a time fills slower than a wave.

One case is still open. Two matchers, one each side of a block's edge, can both pick Dev.

## Step 8: Give one courier one job, once {#claim}

Dev sits at the edge between two blocks. The east matcher picks him for Crumb Bakery's job. The west matcher picks him for a job at Fern Pizza.

> Think first: Two matchers pick Dev at the same moment. Where is that decided, and by what?

{{figure: two-matchers@race}}

In {{fig:two-matchers}}, both read Dev as free in the same millisecond. Then each marks him busy, and each sends him an offer. Two programs acting on one value at once, where the result depends on timing, is a race.

Checking that Dev is free, then writing that he's busy, won't fix it: both matchers check before either writes. Nor can the view's free flag, a copy seconds old on another machine.

A lock per courier would work, at a cost. A lock is a mark only one program can hold at a time, and one held by a matcher that crashed blocks Dev until it times out.

Instead, make the claim one transaction in the job store: a group of writes that all happen, or none do. Each write is guarded. It happens only if the row still holds what the matcher read.

The couriers table says which job each courier holds, if any. The claim sets Dev's job only if it's still empty.

Each job carries a version: a number that moves on every change. The claim moves the job from pending to offered only if its version is still the one the matcher read. The offer row goes in the same transaction.

An update whose guard matches no row isn't an error. It just changes nothing. So after each update, the program checks that one row changed, and rolls the whole transaction back if not.

```sql
BEGIN;
UPDATE couriers SET job = 'J-2'
 WHERE id = 'Dev' AND job IS NULL;
-- program: one row changed, else ROLLBACK (Dev holds a job)
UPDATE jobs SET state = 'offered', courier = 'Dev', version = version + 1
 WHERE id = 'J-2' AND version = 4;
-- program: one row changed, else ROLLBACK (the job moved on)
INSERT INTO offers (id, job, courier, state, expires)
 VALUES ('O-32', 'J-2', 'Dev', 'open', now() + interval '15 seconds');
COMMIT;
```

A write that happens only if the row still holds what we read is a **conditional write**.

{{figure: two-matchers@guard}}

The east claim goes first, and sets Dev's job. The west claim's first update finds no row, so it rolls back. The Fern Pizza job stays pending for the next window.

{{figure: tables}}

{{fig:tables}} shows the three tables after the claims of 19:02. A no, a lapse, a delivery or a take-back clears the courier's job in the same kind of transaction.

The view must learn of the claim too. While the offer is open, Dev's reports still say he holds no job. So the offer service puts a busy mark on him in the view, kept apart from his reports so they can't clear it. It lifts the mark when the offer settles, and the mark expires by itself after {{offer_timeout_s}}.

{{figure: job-life@offered}}

The cost is small. Each offer costs the job store two guarded writes, one to make it and one to settle it. At {{offers_qps}}, that's {{offer_writes}}, far under the {{db_writes}} one database takes.

The job store also keeps a replica: a copy on another machine, ready to take over. It copies each write to the replica before it answers. So a failover, when the replica takes over, can't forget an offer a courier already holds.

An answer, though, can arrive after its offer ran out.

## Step 9: Refuse a yes that comes too late {#late-answer}

Dev's offer for Crumb Bakery's job opens at 19:02:02, for {{offer_timeout_s}}. No answer comes.

At 19:02:17 the sweeper puts the job back, and the next window offers it to Ana, who accepts. Then Dev's yes arrives, four seconds late, held up on a weak signal.

> Think first: Dev's yes arrives four seconds after his offer ran out. What happens?

{{figure: dev-late@refused}}

If whoever says yes gets the job, Dev and Ana both believe they hold it. And if each server checks the time by its own clock, two servers can disagree on whether the offer ran out.

So the accept is a second guarded transaction. It assigns the job only if Dev's offer is still open and not past its time. The job store's own clock decides that, not any server's.

```sql
BEGIN;
UPDATE offers SET state = 'accepted'
 WHERE id = 'O-32' AND state = 'open' AND expires > now();
-- program: one row changed, else ROLLBACK (the offer closed)
UPDATE jobs SET state = 'assigned', version = version + 1
 WHERE id = 'J-2' AND state = 'offered' AND courier = 'Dev';
-- program: one row changed, else ROLLBACK (the job moved on)
COMMIT;
```

Dev's offer has lapsed, and the job is Ana's. His first update changes nothing, so the transaction rolls back, and his app hears at once that the job is gone.

The opposite case happens too. Kai taps yes on Mira's job in time, and the job store assigns it. But the reply to his phone is lost, so his app sends the yes again.

{{figure: lost-reply}}

The second yes carries the same offer id, as {{fig:lost-reply}} shows. The offer service finds that offer already accepted by Kai, and gives the same answer: the job is his. An id that makes a repeated request get the first one's answer is an **idempotency key**. Here, the offer id is that key.

{{figure: job-life@assigned}}

Meanwhile, Kai holds Mira's job. Then his phone goes quiet.

## Step 10: Take back a job from a courier who vanished {#take-back}

Kai accepts Mira's job at 19:02:07. He walks into Lotus Noodles to wait for the food, and his reports stop.

> Think first: Kai accepts and then goes silent. How does Mira's job move on, and what if he comes back?

Waiting for Kai is no answer: if his phone died, Mira's noodles go cold. But taking the job back after {{silent_s}}, like a free courier, is too quick. Signal often drops inside restaurants, where Kai is waiting.

So holding a job is a **lease**: a hold that lapses unless it's renewed. Kai's reports renew it, each one carrying the job he holds.

The lease's clock can't live on the area nodes. If Kai drives into another node's block, the old node stops hearing him, and would call him silent.

So the gateway also writes each holder's report time to a small lease store. It's in memory too, but split by courier id, so Kai's entry stays on one node wherever he drives. That's one write per holder's report, far less than the view does.

{{figure: kai-gone}}

Kai's view entry is hidden from searches after {{silent_s}}, as in step 5, but his lease runs longer. When a holder has gone {{assigned_silent_s}} with no report, the sweeper, which reads the lease store, puts the job back to pending and moves its version on:

```sql
BEGIN;
UPDATE jobs SET state = 'pending', courier = NULL, version = version + 1
 WHERE id = 'J-1' AND state = 'assigned' AND version = 8;
-- program: one row changed, else ROLLBACK (picked up, or moved on)
UPDATE couriers SET job = NULL WHERE id = 'Kai' AND job = 'J-1';
-- program: one row changed, else ROLLBACK
COMMIT;
```

The next window gives Mira's job to another courier. If Kai comes back later and taps "picked up", his write carries the old version, finds the version moved, and is refused.

Kai may really have the noodles, though, collected while his phone was off. So a refused "picked up" goes to a person on the support team. If the new courier hasn't collected yet, support can hand the job back to Kai.

{{figure: job-life@back}}

A job already picked up is different: its state says the courier has the food. The food is in Kai's bag, so it's never given to someone else. The sweeper's first update finds the state isn't assigned, and rolls back. Instead, support calls Kai.

The cost: Mira's job can sit with a silent courier for up to {{assigned_silent_s}} before it moves on.

The design now gives every job out correctly. The last question is whether it gives them out fairly.

## Step 11: Share offers fairly {#fair-share}

Another evening, Dev waits outside Lotus Noodles. Each time he's free again, he's back there, and he wins the next job. Kai, two streets away, waits half an hour for one.

> Think first: Dev wins every job at Lotus Noodles. Kai waits half an hour. What do we change?

Pure rotation, where couriers take turns whatever the distance, would make Mira wait while a courier drives across town. So keep distance, and add idle time to the score.

Every {{idle_rate}} a courier has waited counts as one minute less driving, up to {{idle_cap}} off. The cap stops a long wait from beating a long drive. Lower scores win.

Dev is 1 minute away and has waited 2, so he scores 0.8.

Kai is 3 minutes away and has waited 30, so he scores 0, and ranks first.

The job store already knows when each courier's last job ended, on their row. The matcher reads it for its shortlist.

{{figure: offer-counts}}

Two more rules keep it even. A cap on how many offers one courier gets in an hour stops the nearest few being flooded. And a no doesn't push a courier down for later jobs: they're only skipped for the job they passed on.

Idle time works only inside the shortlist, the {{shortlist}} nearest a pickup. A courier waiting farther out isn't scored at all, however long they've waited.

{{fig:offer-counts}} shows an evening's offers before and after. The price is a slightly longer drive to some pickups, in return for every courier getting work.

That's the whole design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is one position report.

{{figure: flow-report}}

1. Kai's app sends his position, and the job he holds if any, to the gateway.
2. The gateway sends it to the index node that owns his block, and tells his old node to delete him if he changed block.
3. The node updates his entry in place, or moves him to another cell's list if he crossed an edge. It notes the time by its own clock.
4. Without waiting, the gateway puts the report on the log for the trail.
5. Since Kai holds a job, the gateway also renews his lease in the lease store.

The second is Mira's job, from her order to Kai.

{{figure: flow-job}}

1. The order system sends the job, and the job store saves it as pending.
2. The matcher for that area takes it with the window's other pending jobs.
3. It reads free couriers in each pickup's ring from the live view.
4. It asks the route service for the shortlist's times, and picks the pairs.
5. It hands Kai's pair to the offer service.
6. One transaction claims Kai and makes the offer, if he and the job are still free.
7. The offer goes through the gateway to Kai's phone.
8. Kai taps yes, and it comes back through the gateway.
9. A second guarded write assigns the job, if his offer is still open.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

The interviewer will push on the live view's write rate, matching a window, and giving each job out exactly once. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: jobs, couriers, how often they report, what's out |
| 5 | Steps 1 and 2: the first design, then positions in memory |
| 10 | Steps 3 to 5: cells, the split by area, quiet couriers |
| 10 | Step 6: deciding a window together |
| 10 | Steps 7 to 10: offers, the claim, late answers, a vanished courier |
| 5 | Step 11, and whatever the interviewer pushes on |

Don't open with arithmetic. Give the two rates from the scope, then do each sum when it decides something. Here, that's the reports against one database, the reports against one node, and how long a job waits for its yes.

Expect a push on one of these. Each is answered under Go deeper.

- A stadium empties into one cell. What happens?
- An index node dies at the peak. What do matchers see?
- Nobody is near a pickup. Then what?
- A burst makes scoring run longer than the window. Then what?
- Would you run one system, or one per city?

What each level should show:

{{levels}}

## Recap {#recap}

We followed Mira's job from her order to Kai, and each step fixed one way it could go wrong.

1. A table of couriers and a nearest query worked for a town.
2. A flood of reports: the latest one per courier, in memory.
3. Reading the whole fleet: cells of the map, read as a ring.
4. Too many reports for one node: split the cells by area.
5. Phones that die: a time-to-live, by the node's clock.
6. Two jobs, two couriers: decide a short window together.
7. Couriers who say no: one offer at a time, back to the window.
8. Two matchers, one courier: one transaction of guarded writes.
9. A late or repeated yes: a guard on the open offer, and the offer id.
10. A courier who vanishes: a lease, renewed by reports.
11. The same courier every time: idle time in the score.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### A busy cell downtown {#hot-cell}

A stadium empties, and hundreds of couriers wait in one cell for the crowd's orders. Every pickup near it reads that cell's long list, and its node takes every one of their reports.

{{figure: hot-cell}}

Split a crowded cell into four smaller ones, as {{fig:hot-cell}} shows, and split again if one stays crowded. A pickup then reads small cells near it, and skips the far side of the crowd. When the crowd leaves, the small cells merge back.

The node is the other worry. Because each node holds many small blocks, a hot block can move to a quiet node, or a node of its own, without moving the rest.

Hexagons, six-sided cells, work too, since every neighbour sits the same distance from the centre.

### An index node restarts at the peak {#restart}

A node fails at 19:05. A small config service, a store of settings every part reads, holds which node owns which block. It notices the failure within a few seconds, gives the node's blocks to the spare, and tells the gateway, which sends those reports there.

{{figure: restart}}

Until then, and for up to {{ping_s}} after, the spare knows only couriers who have reported since. A matcher reading a ring there finds fewer or farther couriers, and scores what it finds: a courier a minute farther away beats a job held back.

Held jobs are safe. Their leases live in the lease store, split by courier id, so a failed area node takes none of them back.

If a lease store node fails instead, its replacement loads the holders whose ids it owns from the job store's couriers table. It starts each holder's clock at the takeover, so nobody counts as silent until a full {{assigned_silent_s}} has passed.

### When nobody is near {#nobody-near}

Late at night, Mira's ring may hold no free courier at all. Or {{max_offers}} in a row may pass on her job.

{{figure: widen}}

Then the matcher widens the ring to the next ring out, as {{fig:widen}} shows. A wider ring costs more reads and longer drives, so it widens one step at a time, up to a limit.

At the peak, {{escalated_qps}} reach a wider ring after every offer fails. If a job finds nobody even then, it goes to a person on the operations team. They can raise the courier's pay for that job, or tell the restaurant and the customer.

### A window that runs long {#long-window}

Rain starts, and jobs triple in a minute. Scoring a window now takes longer than the window.

Cap each window's jobs per matcher, longest-waiting first, and carry the rest to the next window. If the full scoring still runs over, take the best pair first, then the best of what's left. That's a little worse, and far faster.

The route service is the other slow part. Give each call a timeout of a few hundred milliseconds, and on a timeout use straight distance over a usual speed. If calls keep timing out, stop calling for a minute, then try again.

### One system, or one per city {#several-cities}

Our design runs the country as one system, split by area. Most of it would split by city with nothing shared.

One system per city keeps a failure inside one city. The cost is at the edges: a courier between two cities belongs to one at a time, so a pickup near the line misses couriers just across it.

### Keeping the trail {#trail}

The log holds every report for a few days. A small reader copies it into cheap storage, one file per area per hour. The trail settles disputes ("was the courier really at the door?") and trains the driving-time estimates.

Nothing live waits on it. If the log falls behind or loses reports, the trail has a gap, and no job is affected.

### Other ways {#other-ways}

Picking the pairs with the least score in all is the **assignment problem**: pairing jobs with couriers at the least total cost. The Hungarian algorithm, a standard exact method, solves one matcher's window in milliseconds. Taking the best pair first, then the best of the rest, is faster and nearly as good.

Waves of offers show a job to a few couriers at once, and the first yes wins. Jobs fill faster, but some couriers tap yes and lose. Some teams use waves only where couriers are scarce.

If couriers may carry two jobs, the second pickup must lie on the way. The couriers table then holds a short list of jobs, capped at two, and the matcher scores the detour. Several drops per job make each job a route, and the route service orders the drops.

### Four more pushes {#small-pushes}

How does an offer find Kai's phone? Each gateway holds some phones' connections. A small registry maps each courier to their gateway, updated whenever a phone connects.

What if the matcher or the sweeper dies? Run a standby of each. Their writes are all guarded, so even two running at once can't give a job out twice.

What if the order system sends one job twice? The job's row is keyed by the order id, so the second insert is refused.

What if Mira cancels while an offer is open? One transaction of guarded writes moves the job to cancelled, closes the offer and clears the courier's job. The courier's later yes finds the offer closed, and they're free again.
