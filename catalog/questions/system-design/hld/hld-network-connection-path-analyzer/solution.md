## The question {#question}

An IT team wants a tool that traces the route a connection takes from an office to a remote server. It shows each router on the way and how long each one takes. It points at where a slowdown or a drop happens, and it runs from many offices, all day.

Design how a trace is run and collected, and how the offices' traces become one clear view. Say how results are kept to compare over time, and how the tool stays right when a route changes mid-trace.

{{figure: question}}

Here's our example. Mei runs IT at Halden, a company with offices in Lisbon, Pune and Austin. Its payroll server sits in a data centre in Frankfurt. This morning, Lisbon staff say payroll has been slow since 9:00.

Keep one problem in mind as you read. Two days later, a trace from Lisbon comes back as {{fig:broken-trace}} shows. Its fourth router, A1, belongs to Transit A, one of the big networks that carry traffic between others. Its fifth, B2, belongs to another, Transit B.

No cable joins those two routers. So how can a trace show a link that doesn't exist? Step 9 answers it.

{{figure: broken-trace@shown}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Who uses it, and how? | The IT team. They look at a view of each office's route to each important server, and get an alert when one slows down or drops. |
| Which offices, and which servers? | {{offices}}, each tracing to {{targets}}: our own servers and the outside apps staff rely on. |
| How often? | Every {{interval_min}}, all day. And an engineer can start one trace now, from any office. |
| How long do we keep results? | A year, so we can say whether a route is slower than last month. |
| Do we fix what we find? | No. We show where it is and who owns that part of the route. Someone else calls them. |

So we're building a tool that traces every office's route to every server. It lines the traces up in one view, flags trouble as it happens, and keeps a year of results.

It must also stay right when a route changes during a trace. A real slowdown should be flagged within about {{alert_delay_min}}, and a router that's only slow to answer should never be flagged. Our own test traffic must be too small for any router or server to notice.

We're not building the route back from the server, which our tests can't see; Go deeper comes back to it. Nor are we measuring bandwidth, watching the office Wi-Fi, or fixing routes.

## Step 1: Trace one route from one machine {#one-trace}

Mei starts with one question. Which routers sit between a Lisbon laptop and the payroll server, and how long does each one take?

> Know first: a router is a machine that passes packets, the small chunks all network traffic travels in, from one link to the next. Each router a packet passes is one hop. Lisbon's route to payroll is seven hops long.

> Think first: Routers don't announce that they're on your route. How can one machine learn which routers its packets pass?

Asking each router won't work. Most belong to other companies, such as Lisbon's internet provider, the company that connects the office to the internet. They won't let us log in. Timing one packet to the server fails too: it gives the total, not where along the way the time went.

The trick is a field every packet carries. The **TTL**, short for time to live, is a hop count that each router lowers by one. A router that lowers it to zero drops the packet.

It then sends back a short error, "time exceeded", from its own address, the number that names it on the network. So the error says who dropped the packet.

We use that on purpose. A probe is a small packet sent only to get an answer. A probe with TTL 1 dies at the first router, which answers, and one with TTL 2 dies at the second. The time from sending a probe to its answer is that hop's delay, there and back.

{{figure: ttl-probes}}

{{fig:ttl-probes}} shows the first three probes. In the end a probe reaches the payroll server itself, which answers as the end of the road. This is how the tool called traceroute works. It sends three probes to each hop and prints one line a hop.

```text
traceroute to payroll, 7 hops
 1  office gateway    1 ms     1 ms     2 ms
 2  L1                4 ms     4 ms     5 ms
 3  L2                9 ms   160 ms      *
 4  A1               22 ms   180 ms    23 ms
 5  A2               31 ms    32 ms    31 ms
 6  edge             33 ms    33 ms    34 ms
 7  payroll          34 ms    34 ms    35 ms
```

L1 and L2 are routers at Lisbon's provider, and A1 and A2 are routers at Transit A. The edge is the data centre's own router. A star is a probe that got no answer.

That's enough for one machine at one moment, read by a person. But Lisbon slowed at 9:00, when nobody in IT was at a laptop there. And Pune and Austin need the same.

## Step 2: Run traces from every office on a schedule {#office-agents}

Mei needs every office traced all day, whether or not anyone is there. And each run must be kept, so a later run can be compared with the ones before.

> Think first: Nobody is at a Lisbon laptop at 9:00. How do traces run there, and in every other office, every few minutes?

| Option | Verdict |
|---|---|
| A central server logs in to each office machine and runs the trace | Breaks: office firewalls refuse calls from outside, and one office that hangs stalls the rest |
| Trace from a few cloud sites, machines we rent in big data centres | Breaks: those routes start somewhere else, so they never cross Lisbon's provider |
| A program in each office that pulls its own work | Our pick |

So we put an **agent** on one machine in each office: a small program that runs the traces on its own. A controller, a small server of ours, holds the list of tests. A test says which office traces to which server, and how often.

Each agent asks the controller for its tests and runs them. It posts each result to a collector, another server of ours that receives results. The collector keeps each run in a database for a few days.

The agent always calls out, so no office firewall has to let anything in. A firewall is the filter at an office's edge, and it lets calls out far more readily than calls in. An office that hangs stalls only its own agent.

Each test starts at its own fixed time inside each {{interval_min}}, and an agent runs several tests side by side. So two offices rarely probe one server in the same second, as {{fig:office-schedule}} shows.

{{figure: office-schedule}}

The load is tiny. {{offices}} each trace to {{targets}} once every {{interval_min}}, which comes to {{traces_per_s}} from every office together. One collector and one database take that easily.

An agent that stops posting shows as "no data", in grey. That looks the same as an office whose whole link is down; Go deeper comes back to it.

The weak part now is the result itself: three probes a hop. Lose one of the three, and the hop seems to lose a third of all traffic.

## Step 3: Sum each hop up as loss and median delay {#hop-summary}

Lisbon's hop 4 just answered in 22, 180 and 23 ms. Is that hop slow? With three probes, one odd reply is a third of the answer. And loss can only read as none, a third, two thirds or all.

> Think first: Hop 4 answered in 22, 180 and 23 ms. What should the view show for it?

The average is 75 ms, three times the usual, all because of one late reply. The fastest reply, 22 ms, would hide a hop that's slow most of the time. The middle reply, 23 ms, barely notices the odd one.

So the agent sends more probes, still one hop at a time. Each hop gets {{rounds}}. For each hop it reports its **packet loss**, the share of probes with no answer. It also reports the median delay, the middle reply, and the spread, how far replies usually stray from the middle.

{{figure: hop-dots}}

{{fig:hop-dots}} shows hop 4 with ten probes. One got no answer and one took 180 ms. The median is 22 ms, and loss reads one in ten, not one in three.

More probes mean more traffic, though still too little to notice. Each router, and the server too, answers only the probes that die at it. So payroll gets {{target_probes_s}} from all offices together.

A router on every office's route to every server answers more, {{router_probes_s}} at worst. That's still small, though some routers answer only so many a second; step 5 comes back to that.

With more probes, something new shows up. In one Lisbon run, hop 5 answers from two different addresses.

## Step 4: Keep every probe on the same path {#same-flow}

In one Lisbon run, hop 5 answers from Transit A's router A2 on some probes and A3 on others. The next probe flips back. Nothing else changed.

> Think first: Hop 5 answers from two different routers in the same run. Did the route change?

It didn't. A changed route would stay changed, and this one flips probe by probe, within seconds. Averaging the two into one hop would be worse: the view would show a router that doesn't exist, with a delay neither has.

Routers often share traffic over parallel links. A1 has two links onward, one to A2 and one to A3. Packets of one connection must arrive in order, so the router keeps each connection on one link.

To spot a connection, the router reads each packet's header, the few fields at its front. They hold two addresses and two ports. A port is a number that says which program on a machine the packet is for. Together these are the packet's flow fields.

The router hashes the flow fields: it turns them into a number, and the number picks the link. Same fields, same link. This is **ECMP**, equal-cost multipath, which shares traffic over parallel paths that cost the same.

{{figure: parallel-links@scattered}}

Classic traceroute changes the port on every probe, so it can match each answer to its probe. To the router, each probe is a new connection, so the probes scatter over both links, as {{fig:parallel-links}} shows.

So we keep the flow fields fixed. The agent tells its probes apart by another header field that routers leave out of the hash, such as the packet's own id number. The error a router sends back quotes the probe's header, so the agent reads the id there.

{{figure: parallel-links@fixed}}

The controller stores one set of flow fields with each test, and every run of that office and server uses it. Every probe then follows the one path a real connection with those fields would, run after run.

The price is that a run sees only one of the parallel paths. Real traffic spreads over all of them, so trouble on A3 alone would be missed. Go deeper shows how to map every path.

Now the numbers can be trusted, yet one still looks wrong. Lisbon's hop 3 sometimes reads 160 ms and loses 4 probes in 10, while the hops after it are fine.

## Step 5: Tell a slow router from a slow route {#slow-router}

Here's a run from before 9:00 where hop 3, router L2, looks bad. But hop 4 reads 22 ms, and the server loses no probes. Traffic passes hop 3 fine.

{{figure: hop-delays@busy}}

> Think first: Hop 3 reads 160 ms and loses 4 probes in 10, but hop 7 loses none. Should we flag hop 3?

No. A router forwards traffic in fast hardware built for it, and answering a probe is different work. A small processor in the router builds the error message. It does that last, behind its other jobs, and only so many times a second.

That limit is **ICMP rate limiting**. ICMP is the kind of message routers use to report problems, such as "time exceeded". So a hop's own delay or loss can be just slow answering.

Real trouble carries on. If a link is slow, every packet that crosses it is slow, including the probes meant for later hops. So every hop after it shows the extra too, up to the server. The same goes for a link that drops packets.

So we compare each hop with the same hop in the runs before, which the database has kept since step 2. A slowdown is flagged at the first hop where extra delay starts and stays to the end. A drop is flagged the same way, at the first hop where loss starts and stays.

Hop 3's extra delay is gone by hop 4, which reads 22 ms. The probes it loses don't go missing further on, since the server answers every one. So hop 3 is only slow to answer.

{{figure: hop-delays@starts}}

Now take the run at 9:00 this morning. From hop 4 on, every hop reads 60 ms more than in the runs before, all the way to the server. That's the slowdown, and it starts at A1, in Transit A. It may sit on the way there or on the way back; Go deeper explains the way back.

One case can't be told apart. A slowdown on the last link before the server looks the same as a slow server. The view says so, and names both.

A harder question remains. The extra starts between L2 and A1, where Lisbon's provider hands its traffic to Transit A. Lisbon's trace alone can't say which of the two is to blame.

## Step 6: Line up every office's trace in one view {#merge-offices}

At 9:00, Pune slows down too. Lisbon's jump is at its hop 4, and Pune's at its hop 8. Pune uses another provider. Two traces, two different hop numbers: is this one cause?

> Think first: Lisbon jumps at hop 4 and Pune at hop 8. How do we tell whether it's one problem?

Side by side by hop number won't show it. Hop 4 is a different router for every office. So we line hops up by who they are.

An address is the first clue: two hops with the same address are the same router. But a router has several links, each with its own address. It usually answers from the address of the link the probe arrived on. So it may answer Lisbon from one address and Pune from another, and the two never match.

So the collector also tags every address with the network that owns it. It reads that from an owner table, a list of which network holds which addresses, rebuilt daily from public records. One network under one owner, such as Transit A or Lisbon's provider, is an **autonomous system**.

{{figure: office-tree@lisbon}}

The view draws every office's route to one server as a tree, with the server at the top. Routes join where they share an address, or else where they share a network.

{{figure: office-tree@offices}}

Each part is coloured by how much extra delay starts there. "Extra" means against that office's own runs before 9:00, which the database still holds.

{{figure: office-tree@shared}}

Lisbon's jump starts at its first hop inside Transit A. Pune's starts at its own first hop inside Transit A, from another provider. Austin's route crosses Transit C, and it's normal. So the shared cause is most likely Transit A, and the view names it as the owner to call.

It's "most likely" because a link between two networks takes its addresses from one of them. So at a handover, the owner table can be off by one hop. Two offices on two providers make Transit A the best bet, not a proof.

The owner table must be kept fresh. A router that never answers leaves a gap in the tree, drawn as a dashed link. Two gaps are never assumed to be the same router.

Mei's next question is whether 9:00 is new. The database keeps runs for only a few days.

## Step 7: Keep a year of results to compare {#store-trends}

Mei asks whether Lisbon was this slow at 9:00 last month. So far the database keeps whole runs for a few days, one record each.

> Think first: Mei wants to compare 9:00 today with 9:00 last month. What do we keep, and in what shape?

| Option | Verdict |
|---|---|
| Keep only the latest run per office and server | Breaks: no history, so no trends |
| Keep every run's rows for a year | Works at a cost: it fits one database, but a year's chart of one route reads a row for every run |
| Every run for {{raw_days}}, then hourly rows for the year | Our pick |

The collector now writes each run as rows of a **time-series table**. That's a table ordered by time, built for reading one thing, such as one route, over a range of dates.

There's one row per hop per run. It holds the office, the server, the time, the hop's number, address and owner, and whether it's the server. It also holds the probes sent and lost, the median and the spread.

{{figure: hop-rows}}

The raw result goes to object storage, a cheap store for whole files, in case we need to look again. A month of Lisbon at 9:00 is then one query, one request to the database. Here it is in SQL, the usual language for asking a database.

```sql
-- Lisbon to payroll, the server's hop, at 9:00 each day of the last month
SELECT time, median_ms, lost, sent
FROM hop_rows
WHERE office = 'Lisbon' AND server = 'payroll' AND at_server
  AND time >= now() - interval '30 days'
  AND time::time BETWEEN '09:00' AND '09:05'
ORDER BY time;
```

Each run writes a row per hop, so the table gets {{hop_rows_per_day}}. Kept for a year, every run comes to {{year_bytes}}. That fits one database, so size doesn't force a change.

The rest is a trade. A year's chart of one route's server reads {{run_rows_year}}, one per run. That isn't slow, but most of it is detail nobody needs a month later.

So each night a job turns each hour into one row per hop. That row holds the median of the hour's runs, their spread, and the probes sent and lost, added up.

Adding up the counts keeps the hour's loss exact. Averaging each run's loss share would not, if runs sent different numbers of probes. Now the same chart reads {{hour_rows_year}}, and far less is kept.

So every run is now kept for {{raw_days}}, far longer than the few days before, and the hourly rows for the year. For anything older than that, a chart shows hours, not single runs.

{{figure: trend-week}}

{{fig:trend-week}} answers Mei. Lisbon has read about 34 ms at 9:00 every morning, and today is new. But nobody watches charts at 9:00. The tool has to say when something is wrong.

## Step 8: Flag a slowdown against its own normal {#flag-baseline}

Try one rule for everyone: over 100 ms is slow. Pune is far from Frankfurt and always reads about 140 ms, so every Pune run is flagged. Lisbon jumps from 34 ms to 94 and is never flagged.

{{figure: baseline-band@fixed}}

> Think first: Pune's normal is 140 ms and Lisbon's is 34. What counts as slow?

Compare each route with its own past instead. A flagger, a job that reads each new run as it lands, compares it with a **baseline**. That's the route's usual median and spread at this hour of the day. It comes from the route's runs over the last week, leaving out runs that were flagged, so a long slowdown never becomes the normal.

A run is slow when the server's delay is above the baseline by more than {{margin_ms}} and by more than {{spread_count}}. The fixed margin stops a very steady route from alerting over a few milliseconds. The spreads stop a jumpy route from alerting on its usual noise.

Lisbon's baseline at 9:00 is 34 ms with a spread of 2, so slow means over 44. This morning's 94 is slow.

Pune's baseline is 140 ms with a spread of 5, so slow means over 155. This morning's 200 is slow too.

{{figure: baseline-band@band}}

Loss gets its own rule. A run is dropping when, in that run, the server loses at least {{loss_margin}}. The alert then names the hop where the loss starts, as in step 5.

Ten probes can't show a small loss, such as one in a hundred. That shows only when the flagger adds up many runs, such as an hour's.

One odd run shouldn't page anyone, that is, send an alert to their phone. So we alert after {{runs_in_a_row}}, and clear after as many good ones, as {{fig:alert-runs}} shows. A real slowdown is flagged within about {{alert_delay_min}}; the run itself adds a little.

{{figure: alert-runs}}

Each alert names the hop and the network where the extra starts. When Transit A slows, every route through it alerts at once. So alerts that start in the same network within a few minutes join one incident, one problem with one cause. Mei gets one page, "Transit A, since 9:00", listing the routes it hits.

The cost is the wait, up to about {{alert_delay_min}}. And a route that has always been slow at 9:00 is its own normal, so only the trend chart shows that.

Two days later, at 9:02, a trace's hops stop making sense.

## Step 9: Catch a route that changes mid-trace {#route-change}

This is the problem from the start. At 9:02, Lisbon's provider moves its traffic from Transit A to Transit B while a run is going. The first four hops were probed before the move, and the last three after it. The run stitched two routes together into one that never existed.

{{figure: broken-trace@split}}

> Think first: This trace shows a Transit A router followed by a Transit B router. What went wrong, and how would we know?

It isn't parallel links again. The flow fields have been fixed since step 4, and the new route stays for the rest of the run.

Look at how long a run takes. The agent sends one probe after another, each waiting for its answer or for {{timeout_s}}. A usual route of {{hops}}, with {{silent_hops}} that never answer, takes {{trace_s}}, mostly spent waiting on the silent ones. Lisbon's route is shorter and quicker, but a change can still land inside it, and nothing in the result shows it.

{{figure: round-timeline@hop-by-hop}}

So the agent probes in rounds. A round sends one probe to every hop at once, from TTL 1 to the server, and waits {{timeout_s}} for the answers. Each hop still gets {{rounds}}, one a round, and the run takes {{rounds_s}}.

{{figure: round-timeline@all-at-once}}

An office has {{targets}} to trace, though. Back to back, even in rounds, they'd take {{agent_busy_s}}, longer than the {{interval_min}} between runs. So the agent runs them side by side.

Each round is a snapshot of the whole route at one moment. So the agent can compare rounds, as {{fig:round-grid}} shows.

{{figure: round-grid}}

At hops 4 and 5, the first three rounds show A1 and A2. Round 4 shows A1 and B2: the change landed while its probes were out. Every round after it shows B1 and B2.

Two rules read the grid. First, a hop that didn't answer in a round is a gap, and a gap matches any address, like hop 3 in round 2. Second, a route changed when a hop's address changes and the new one holds for the rounds after. One odd answer is not a change.

The agent splits the run there. The rounds before the change are one route and the rounds after it another, each with its own rows, never mixed. Round 4 matches neither, so it's dropped. The run reports both routes, and a route change at 9:02.

Each half now has fewer rounds behind it. And a new problem follows: Lisbon stays on Transit B, which is 12 ms longer. Every run now looks slow next to a baseline learned on Transit A.

## Step 10: Compare a route only with itself {#compare-paths}

Lisbon now reads 46 ms. Its baseline was learned on Transit A, so slow means over 44, and every run is slow. Flagged runs never enter the baseline, so it never learns the new route, and the alert never clears. Charts mix two sets of routers too: last month's hop 5 was A2, and today's is B2.

> Think first: Lisbon moved to a slightly longer route for good. Should every run from now on be flagged slow?

Give each route an id: a hash, a short fingerprint, of its list of hop addresses. Two runs over the same routers get the same path id, and any changed router gives a new one.

Gaps need care. A run with a gap takes the id of a known path it matches at every other hop. If two paths match, it takes the more recent one. A run that never reaches the server keeps the latest path's id, and never makes a new one.

The path id now goes into every row, and into every hourly row from step 7. Baselines and trend charts are kept per path, each from that path's own last week of runs. The view colours each part against that path's baseline, not the office's.

{{figure: path-ids@one-normal}}

{{figure: path-ids@split}}

A run on a new path raises one alert: "route changed, 12 ms longer". Then the new path starts its own baseline.

For its first day, a run is slow if it beats the path's first few runs by more than {{margin_ms}}. That's looser than a full baseline, but it still catches a jump. After a day, a run is judged against the path's runs so far, and by hour of the day once it has a week.

If Lisbon moves back to Transit A, the old path's baseline is still there, since it's built from that path's own runs.

A route that keeps switching back and forth is a **route flap**. The flagger raises it as one alert, "Lisbon to payroll changed paths six times this hour", not one per change.

All this costs a looser first day for each new path, and a history per path instead of per route.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is one scheduled run on a normal day.

{{figure: flow-run}}

1. Lisbon's agent asks the controller for its tests, and gets "payroll, every {{interval_min}}".
2. At the test's own start time, it sends {{rounds}}, a round at a time, every hop at once, with the pair's fixed flow fields.
3. It checks that the rounds agree, and works out each hop's loss, median and spread.
4. It posts the result, with its path id, to the collector.
5. The collector tags each hop with its owner, writes one row per hop to the time-series table, and the raw result to object storage.
6. The flagger compares the run with that path's baseline. It's normal, so nothing is raised.

The second is Mei opening the view.

{{figure: flow-view}}

1. Mei opens the view of every office's route to payroll.
2. The view reads each office's latest run, with each hop's owner.
3. It lines up hops by address and owner, and draws one tree.
4. It colours each part by how much delay starts there, against that path's baseline.
5. Mei clicks Lisbon to see the last month, read from the same table.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: what a probe can and can't tell you. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: who looks, how often, how long to keep results |
| 10 | Steps 1 to 3: one trace, agents in every office, loss and median |
| 15 | Steps 4 to 6: parallel links, slow routers, lining offices up |
| 8 | Steps 7 and 8: a year of rows, and each route's own normal |
| 7 | Steps 9 and 10: a route that changes, and path ids |

Don't open with arithmetic. The load is small and the numbers decide little, so say that once and spend the time on what the probes mean.

Expect a push on one of these. Each is answered under Go deeper.

- Your run sees one of the parallel paths. How would you find them all?
- The delay is there and back. What about the way back?
- A firewall drops your probes. What then?
- An office goes quiet. Is that a drop?
- How does an engineer trace now, from Pune?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one trace from Lisbon to payroll, and added a part each time it told us something wrong. Each fix lives somewhere on the final map.

1. One trace: probes with a growing hop count, each answered by the router that drops it.
2. Every office, all day: an agent per office that pulls its tests and posts results.
3. Odd replies: each hop summed up as loss, median and spread.
4. Two routers at one hop: fixed flow fields, the same for every run of a pair.
5. A slow router: only extra that carries on to the server counts.
6. Many offices: hops lined up by address and owner, in one tree.
7. History: rows in a time-series table, and hourly rows for the year.
8. When to alert: each route against its own normal, a few bad runs in a row, one incident per cause.
9. A route that changes mid-run: probes in rounds, split where the route changed.
10. A new route: a path id, and a baseline per path.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Mapping every parallel path {#all-paths}

Step 4's runs follow one path. Real traffic spreads over every parallel link, so trouble on one link hits only the connections hashed onto it, and our probes may miss it.

To map them all, an agent sometimes sends a run with many flows on purpose, each from a different source port, the port on the agent's side. Each flow lands on one link, picked by the hash, so enough flows find every link.

{{figure: fan-out}}

How many is enough? With four links, each new flow lands on a given link one time in four. Sixteen flows leave less than a one in twenty chance that any link was missed.

The fan-out can branch again at a later hop. So the agent keeps adding flows until a batch of them finds no new address. The view then draws every path a pair can take, and the flagger can watch each one. That costs many more probes, so it runs once an hour, not every run.

An outside app adds a twist: it may answer from several addresses, or change them. Each test pins one address, picked when the test is made, so its runs always follow the same route.

### The way back {#return-path}

Every delay we measure is there and back. The answer comes back over whatever route the router picks, which we never see and which can differ from ours.

{{figure: return-route}}

So a jump at hop 4 may be on the way back from A1, not on the way to it. A slow link on the way back carries on to later hops too, when their answers share it.

Subtracting one hop's delay from the next can even go negative. On its bad runs, L2 reads far slower than A1 after it. Either L2 is slow to answer, as step 5 found, or its answers come back a slower way. A hop's delay is not a link's delay, so the view shows where extra delay starts, never a delay per link.

To see the way back, put an agent in the data centre and trace back to each office. The two directions together show which way the extra is on. That works only for servers we run. Other companies won't run our agent next to their apps.

### Which probes get through {#probe-kind}

Classic traceroute sends UDP probes. UDP is the simplest way to send a packet, with no connection set up first, and these go to a port nobody listens on. Some tools send ICMP probes instead, the same kind of message as the errors. Firewalls often drop both, so the last hops go silent.

TCP is the kind of connection most apps use. A TCP probe looks like the first packet of a real connection, sent to the port the app uses, such as the web port. A firewall in front of payroll must let that through, or nobody could use payroll. The server answers with the second packet of a connection, which also tells us the port is open.

That answer quotes no id field. So the agent puts the probe's number in the sequence number, a counter every TCP packet carries and routers don't hash on. The server's answer echoes it, plus one.

Sending hand-built packets takes a permission most programs lack. So the agent is installed as a system service, a program the machine starts by itself, with that one permission and nothing more.

Each agent signs its calls with a secret key from its install. The controller hands out tests only to servers on Halden's list, so nobody can aim our agents at someone else's server.

### Hops that hide or never answer {#hidden-hops}

Some routers never answer probes at all. Their owners turn the errors off, or set the rate limit to zero. The hop shows as a gap in every run, drawn as a dashed link, and later hops still give us its delay.

Some networks carry traffic through tunnels: they wrap each packet inside one of their own and carry it across. The TTL isn't lowered inside, so a stretch of many routers looks like one hop with a big delay. The view can't open a tunnel. It draws the hop as it is, and the owner table still says whose network it is.

### An office goes quiet {#quiet-agent}

An agent can stop for many reasons: its machine is off, the office lost its link, or the agent crashed. Its results stop arriving, which looks a lot like a total drop.

{{figure: quiet-office}}

So every agent also posts a heartbeat once a minute, a small "still here". If both stop, either the agent or the office's whole link is down, and from here we can't tell which. So the view shows that office as "no data", in grey, and Mei gets one alert, "Austin unreachable: agent or office link", apart from the route alerts.

If only the collector is out of reach, the agent keeps its results on disk and sends them later. It keeps up to a day of them, then drops the oldest.

Late results still go into the table, but the flagger skips them for alerts, since their moment has passed. A result sent twice carries the same run id, made of the agent, the test and the start time, so the collector keeps it once.

If the controller is out of reach, each agent keeps running the last list of tests it got.

### Trace now, from any office {#trace-now}

An engineer in Pune clicks "trace now" to payroll. The controller adds the test to Pune's agent's list. Waiting for the agent's next pull could take minutes, so each agent keeps one call open to the controller, and new work arrives on it at once.

The result comes back like any other, tagged as on demand, so it never moves a baseline. A cap on on-demand traces per server per minute keeps a busy morning from flooding payroll with probes.

### A thousand offices {#bigger}

With {{big_offices}}, the table gets {{big_rows_per_day}}, and a year of every run comes to {{big_year_bytes}}. That's past one comfortable database.

Split the table by server: a server's chart and its view then read one part. The collectors keep nothing between requests, so more of them can sit behind a load balancer, which spreads calls over them.

Splitting doesn't fix two things. A router on every route would answer up to {{big_router_probes_s}}, and many will rate-limit that, so offices sharing a stretch of route take turns probing it. And a tree of a thousand offices is too big to read, so the view groups offices by region. Rounds and per-path baselines stay as they are.
