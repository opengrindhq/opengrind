## The question {#question}

An app records runs and rides on people's phones. Each run goes on a map, with its distance and pace, and into a history with totals and records. Friends can see it too. Many runs are recorded where the phone has no signal.

{{figure: question}}

We'll follow one run. On Sunday at 7:00, Esme taps Start at her front door. She runs through woods with no signal, waits a minute at a red light, and is home at 7:32. Her friend Joel will see the run, but he shouldn't learn where she lives.

That last part is harder than it sounds. To hide her home, the app cuts out every part of a route within {{zone_m}} of her front door. {{fig:circle}} shows three of her runs as Joel sees them.

He has no address. What can he work out? Step 12 answers it.

{{figure: circle@lines}}

## What we're building {#scope}

Ask before you design.

| You ask | They say |
|---|---|
| Must a run be recorded with no signal at all? | Yes, from Start to Finish. It may reach us hours later. |
| What may we lose if a phone breaks during a run? | A few minutes. A whole run only if it never had signal. |
| How soon must a finished run be on her history? | Within {{ready_s}} of its last part reaching us, 99 times in 100. Until then her phone shows its own numbers. |
| Which records do we keep? | The fastest time over a few set distances, such as 5 km, anywhere inside a run. |
| Can people delete runs, or add old ones? | Both. Totals and records must then match the runs that are left. |
| Who sees a run? | Friends, once both have agreed. Up to a few hundred each. |

So we record a run with no signal, count it exactly once, and show it on a map with distance and pace. We keep history and records true, and show friends the run but not her home.

We're not building leaderboards, a way to catch cheats, or the street map itself. A map service draws the streets, and we draw a line on top.

## The numbers that matter {#numbers}

People record {{runs_day}} a day, an hour long on average. A phone writes down one point a second, a time and a place. Sunday morning is {{peak_factor}} as busy as the average hour. These are assumptions, and three sums from them decide something.

- **Points: {{point_rate}} at the peak.** This decides whether a point can be a row in a database.
- **Finished runs: {{finish_rate}} at the peak.** This decides where one row for each run can live. One ordinary database takes a few writes for each of these, for now.
- **Friends' runs: {{feed_lookups}}, if each opened feed asks for every friend's runs.** This decides how a feed is put together.

{{all-numbers}}

## Step 1: Record a run with no signal {#record}

Esme wants her route on a map. But from 7:08 to 7:22 she is in the woods, and her phone can't reach us at all.

> Think first: Esme's phone has no signal for fourteen minutes. Who should record the run, the phone or our server?

The phone. It finds its place by listening to satellites, and that needs no mobile signal. {{fig:woods}} shows what it hears along the way.

{{figure: woods}}

So once a second, the phone writes a point to its own storage: the time, and where she is. It never waits for us. When Esme taps Finish, it sends the whole list. Our upload server saves each point as a row in a table, and draws a line through them.

An app built like this is **offline-first**: it does its work on the phone, and tells the server when it can.

If the phone sent each point as it went, fourteen minutes of the route would never arrive. The line would cut straight across the woods. And points kept only in the app's memory go when the phone closes the app to save battery. Points in storage survive that, and a restart too.

They don't survive a broken phone. Until Finish, the only copy of the run is in a runner's pocket.

## Step 2: Send the run in pieces {#pieces}

A cyclist four hours into a ride drops her phone in a river. Nothing has been sent yet, so four hours are gone.

> Think first: How do we lose only minutes when a phone breaks, without emptying its battery?

We need a second copy early, so the phone must send while she runs. The question is how often.

| Option | Verdict |
|---|---|
| Send everything at Finish | Breaks: a phone that breaks takes the whole run with it |
| Send every point as it happens | Works at a cost: the phone's radio never sleeps, and that empties the battery |
| Send a piece every few minutes | Our pick |

Every {{piece_min}}, the phone closes a piece of the recording, gives it the next number, and sends it. With no signal, pieces wait on the phone, and go when signal returns. This is a **chunked upload**: one long thing sent as numbered pieces.

{{figure: pieces-line}}

Esme's run is seven pieces: six of five minutes, and a last one of two. Pieces 2, 3 and 4 wait in the woods and go together at 7:22.

Size isn't the reason to cut it. An hour's run is smaller than one photo. We cut it to have a second copy early.

A broken phone still loses the piece it was writing, up to {{piece_min}}, and any piece waiting for signal. In the woods that can be more than one.

So far, our server still unpacks each piece and saves every point as a row. And on Sunday morning, everybody is running.

## Step 3: Store billions of points {#files}

At the Sunday peak we get {{point_rate}}. One database writes about {{db_writes}}.

> Think first: On a Sunday morning, points arrive about two hundred times faster than one database can write them. Where do they go?

{{figure: point-load}}

Look at how points are read. Nobody ever asks for a single point. We always want a whole run, in order. So a point doesn't have to be a row.

| Option | Verdict |
|---|---|
| A row for each point, over hundreds of databases | Works at a cost: hundreds of machines, to look up single points nobody asks for |
| A row for each piece, with its points packed inside | Works at a cost: {{piece_rate}} is most of what one database writes, and {{day_bytes}} of points a day fills it up |
| A file for each piece, and a row for each run | Our pick |

Each piece becomes one small file in **object storage**. That is a store that keeps whole files under a name, cheaply, on several machines. S3 is one example. A file is there whole or not at all, so half a piece is never saved.

The database keeps one row for each run: whose it is, when it started, and how it stands. For now it is open, which means still being recorded.

Only a run's first message writes that row. Later pieces just look it up, and one database answers {{db_reads}}, far more than we need.

The cost is that we can't ask the database about points, such as "who ran past this bridge?". Object storage also charges for each file written, and we write {{files_day}} a day. Longer pieces would cost less, and lose more when a phone breaks.

But the phone doesn't always know that a piece got there.

## Step 4: Count a repeated piece once {#once}

At 7:22 signal is back, and the phone sends piece 4. We save it, but signal drops before our reply arrives. To the phone, that looks like a failure. So at 7:23 it sends piece 4 again.

> Think first: Piece 4 was saved, but the phone never heard so. What stops the second copy from counting?

Suppose our server gives each arrival a new name. Then the second copy is saved as something new. Read the pieces one after another, and those five minutes are there twice.

{{figure: resend@new-ids}}

So the phone names things before it sends them. At Start, it makes up a run id: a random number so long that two phones won't pick the same one. That needs no signal. A piece's name is the run id and its number.

The upload server saves the piece under that name with a conditional write, one that happens only if something holds: create this file, but only if the name is free. The store checks and creates in one step. So when two copies land together, only one gets the name. For the other, nothing changes, and the server answers "saved" again.

```text
PUT  /runs/7c1f-94ab/pieces/4     create only if the name is free
```

{{figure: resend@phone-names}}

A name like this, made up once by the sender, is an **idempotency key**. The phone may now send anything as often as it likes. The run's row is made the same way, by whichever message comes first. So one run id can only ever have one row.

The server also puts the signed-in person into every name, so nobody else can write into Esme's run.

The cost: the phone must keep the run id and the numbers with the points, through a restart. And the id means "same recording", not "same run". A watch that recorded the run too has its own id.

Every piece we have, we now have once. We still can't say whether we have them all.

## Step 5: Know when the run is over {#whole}

It is 7:15. We hold piece 1, and have heard nothing for ten minutes. Is this a short run that ended, or a runner in the woods?

> Think first: The server has piece 1 and ten minutes of silence. How does it know whether the run is over?

It doesn't. From here, both look the same.

{{figure: silence}}

If we ended a run after ten quiet minutes, Esme's one run would become two. So silence never ends a run. Only the phone knows it's over, so the phone says so. It also says how much there is: "Finish, seven pieces".

```text
POST /runs/7c1f-94ab/finish       {"pieces": 7}
```

A list of what should be there is a **manifest**. Ours is just a count, since the pieces are numbered. The upload server lists the files it holds for the run, and compares.

Here is Sunday, from 7:32:

1. The phone sends piece 7 and "Finish, seven pieces" side by side. Finish gets there first.
2. The server finds pieces 1 to 6, and answers "send 7".
3. Piece 7 lands.
4. The phone says Finish again. The server counts seven, and marks the row whole in one change.

{{figure: finish-check}}

Without the count, the run would have been saved two minutes short. If a reply is lost, the phone asks again, and hears the same answer. Until it hears "whole", it deletes nothing.

A phone that never says Finish leaves its run open. After {{give_up_h}} of silence, we close the run with the pieces we have, and Esme sees which part is missing. Closed isn't locked. If the missing piece comes later, we save it and work the run out again.

We now hold every point of the run, once. They don't yet say how far she ran.

## Step 6: Work out how far she ran {#distance}

At the red light, Esme stands still for a minute. Her points don't. Each one is a few metres off, in a new direction every second. This is **GPS drift**, after GPS, the satellites a phone finds its place by.

> Think first: Esme stood still, and her points kept jumping a few metres. How do we stop that from adding distance?

Take five seconds of it. Along the street, her points read 0, 4, 1, 5 and 2 metres. Add up every hop, from each point to the next, and that's 4 + 3 + 4 + 3 = 14 metres, standing still. A minute of it is well over a hundred.

{{figure: red-light}}

So clean the points before adding. Two rules do most of it.

- A point no runner could reach is dropped. One lands 80 metres away across the river, only a second later.
- A small move doesn't count. Stay with the last counted point until a new one is more than {{noise_m}} away. Then add that one straight hop.

At the light, no point is more than {{noise_m}} from 0, so nothing is added. When it turns green, a point reads 12, and 12 metres are added.

The second rule also gives us her moving time. While no hop is added for several seconds, she is standing. Pace is moving time over distance. Esme moved for 31 of her 32 minutes and ran 6.0 km, so her pace is 5:10 a kilometre.

A separate program, the stats worker, does this once a run is whole. The upload server has phones waiting.

The answer is still an estimate. A straight hop cuts across a tight corner, so a twisty path reads a little short, and slow drift can slip past the rule.

One day the rule will get better. What of the runs we've already measured?

## Step 7: Work everything out again {#rework}

Two things go wrong here. The worker measuring Esme's run stops halfway. And a month later we find a better rule, so every distance we ever saved is a little off.

> Think first: A worker can stop halfway, and next month's rule may be better than today's. How do we make both harmless?

Keep two kinds of data apart. The points are what happened, and we never change them. Distance, pace and the rest are only worked out from the points. That makes them **derived data**: we can throw them away and make them again.

{{figure: points-and-results}}

So a worker reads all the points, and writes all the results to the run's row in one change, over any older ones. If it stops halfway, it has written nothing, and another worker starts from the beginning. Doing it twice leaves the same row as doing it once. What Esme typed, such as a title, isn't a result, so no worker touches it.

On Sunday we get {{finish_rate}}, each {{work_s}} of work, which keeps {{busy_workers}} busy at once. We run twice as many, but runs still arrive in bursts.

So a whole run goes on a queue, a line of jobs waiting for a free worker. If a worker stops, the queue hands its run to another after a minute.

We promised results within {{ready_s}}. At a slow moment, one that 99 runs in 100 beat, checking Finish, the wait in line, the work and the write add up to {{path_s}}.  A run whose worker stops waits a minute more and misses it, so that must stay rare.

Now the better rule. Results carry a label of version numbers: which points and which rule they came from. The row also keeps the newest of each number. New points raise the first, and a better rule raises the second.

The change that raises a number also puts the run on a to-do list in the database. So does the change that marks a run whole or closed. Saving results with the newest numbers takes it off.

Once a minute, a check reads that short list, never the whole table, and puts what it finds back on the queue. The same check closes runs after a day of silence. A better rule makes every old run stale at once, so those join a batch at a time, and wait on a slow line behind today's runs.

A slow worker may still turn up late with results from the old rule. The numbers only ever go up, so a write is refused if any of its numbers is lower than the row's. That is one conditional change in the database.

The cost is that we keep every point for as long as the run exists, and that an old distance may change slightly.

One run is now right, and stays right. It still takes thousands of points to draw it.

## Step 8: Draw the route with few points {#line}

Esme's list of past runs shows {{feed_runs}} to a page. That's {{feed_points}} sent to a phone, to draw lines a few centimetres wide.

> Think first: A page of past runs holds tens of thousands of points. Which of them does the drawing need?

On a straight road, the points in the middle add nothing. So keep the points where the route bends, and drop the ones the line passes close to anyway. This is **line simplification**.

{{fig:short-line}} has six points round a street corner. Draw a straight line from the first to the last, and find the point farthest from it. It's the corner, and it is far off, so keep it.

Then do the same with each half. Now every other point is within {{line_m}} of the line, so they all go. Six points become three.

{{figure: short-line}}

The stats worker does this once, and saves the short line with the other results. An hour's run needs about {{line_points}}, each saved as a small step from the one before. Pace goes on top as colour, a stretch at a time.

The short line is only for looking at. Distance and records still come from the full points, or every bend would shorten the run. When Esme zooms far in, her app asks for a finer line.

She can now open one run. She also wants her year, and to know whether Sunday was a record.

## Step 9: Keep totals and records true {#history}

In May, Esme forgot to tap Finish, and drove home. Her 5 km record has said 14:30 ever since. On Sunday she ran 5 km in 25:40, which doesn't beat it. Then she notices, and deletes the May run.

> Think first: Esme deletes the May run that held her record. How do we know what her record is now?

{{figure: three-bests}}

Suppose we stored one number, and replaced it whenever a run was faster. On Sunday, 25:40 lost to 14:30, so it was never written down. With May gone, nothing says which run comes next.

So don't store a record, or a total. Each run's row already holds what that run did: its distance, and its own fastest 5 km. The stats worker finds that once, when it measures the run.

The record is the smallest of those times, over the runs she still has. The year is the sum of their distances.

```sql
-- her 5 km record
SELECT MIN(best_5k) FROM runs
WHERE person = 'esme' AND deleted = false;

-- her year so far
SELECT SUM(distance_m) FROM runs
WHERE person = 'esme' AND deleted = false
  AND started_at >= :new_year;
```

An **index** finds her rows at once. It's a sorted list the database keeps beside the table, here by person and start time. Even a keen runner has only about {{person_rows}} after ten years, so asking every time is cheap. An app server, which answers the apps' questions, does the asking.

Delete a run, add an old one, or measure one again, and the next look is right. A stored total could work too. But every late, deleted or measured-again run needs its own undo, and one slip stays in the total for good.

The cost is adding up those small rows at each visit. Esme's own history is done, and Joel hasn't seen any of it.

## Step 10: Show friends the run {#feed}

Joel's feed shows his friends' newest runs. If every opened feed looked up every friend, that would be {{feed_lookups}}. One database answers about {{db_reads}}.

> Think first: Feeds are opened far more often than runs are finished. When should we put Joel's feed together?

Memory answers faster than a database. So we keep what feeds need in a store that lives in memory, such as Redis: the feed store.

| Option | Verdict |
|---|---|
| Ask the database for every friend's runs at each open | Works at a cost: the same lookups over and over, on several databases |
| Keep each person's newest runs in memory, and ask every friend's list at each open | Works at a cost: nothing is copied, but it comes to {{pull_load}}, and each open waits for the slowest of its friends' lists |
| Copy the whole run into every friend's list | Breaks: when Esme deletes the run, dozens of copies live on |
| Add the run's id to every friend's list, and look up the cards | Our pick |

Runs finish rarely, and feeds are opened often. So do the work when a run is ready. Adding it to each reader's list as it is made is called **fan-out on write**.

{{figure: feed-fan-out}}

The feed store holds three things. Each person has a list of run ids, ready to read, and a copy of who their friends are. Each recent run has a small card: her name, the distance and the short line.

When Esme's results are saved, a feed worker writes the card, then adds the run's id to each friend's list. Adding an id twice changes nothing. From now on, a run stays on the to-do list until the feed worker is done too. So if that worker stops in between, the minute check sends the run again.

Joel's app reads his list, his friends, and a card for each run on the page. In all, the store takes {{store_load}}. That's too much for one machine with room to spare, so we split it over several.

Whether Joel may see a run is checked when he looks, not when it was added. A delete marks the row in the database, then swaps the card for a marker. Ending a friendship changes the database, then both people's friends in the store. So the next time Joel opens his feed, the run is gone, though its id may still be on his list.

Our pick is a trade: a small write for each friend at every run, for one list to read at each open. It suits hundreds of friends. Go deeper has someone with a million.

The store is only a copy. If part of it is lost, we build it again from the database. Until then some feeds are short or empty.

Joel now sees Esme's run. Its line starts at her front door.

## Step 11: Cut home out of what friends get {#hide-home}

Nearly all of Esme's runs start and end at the same spot. The line ends at her door.

> Think first: Joel may see the run, but not where it starts. Where do we take the hidden part out?

Joel's app could leave that part off the map. But the full route would still reach his phone, and anyone who looks inside the reply can read it. It has to be cut on our side.

Esme marks a **privacy zone**, a circle of {{zone_m}} around her home. The stats worker takes out every point inside it. That leaves a second, shorter set of points: the friends' copy. Everything Joel sees is worked out from that copy alone, even the start time.

{{figure: friends-copy}}

Esme's page says 6.0 km. Joel's says 5.2 km, because the circle hides 0.4 km at each end. If his page said 6.0 beside a line of 5.2, he would know how much street is hidden.

Her fastest 5 km still shows, because all of it lies in the part he can see. If it didn't, his page would leave it out.

A run can also pass her door halfway. Then the friends' copy has a gap there, neither drawn nor added up.

What of her old runs? Every zone has a version number, and setting or changing the zone raises it. The label from step 7 gets this as its third number. One change saves the zone, raises the number on all her rows, and puts those runs on the to-do list, to be cut again.

Until then, Joel mustn't see the old cut. So the feed store also keeps each person's newest zone number. We save the zone in the database, then its number in the feed store. Only then does the app say "saved".

Each time Joel opens his feed, the app server compares the zone number on a card with its owner's newest. If the card's is lower, he gets that run without a map. So even a card written late by a slow worker shows him nothing old.

The cost is two sets of results for each run, and friends who see a shorter one. Looking up a zone number for each card also takes the feed store to {{zone_load}}.

A new person has no zone number yet. So friends see no map at all until she sets a zone, or says she doesn't want one.

The door is hidden. But the edge of the circle can be seen, and that brings back the puzzle.

## Step 12: Stop the circle from pointing home {#off-centre}

Three of Esme's runs leave by three streets. Each line begins {{zone_m}} from her door.

> Think first: Three of Esme's lines begin on the edge of the same circle. How do we keep its centre from being her home?

Three points are enough to draw the circle they lie on. Joel finds its centre, and that's her front door.

{{figure: circle@joined}}

A bigger circle has the same centre. A new random circle for each run only fails more slowly. Each line then begins somewhere else around her door, on any side of it. After a hundred runs, her door is near the middle of all the beginnings.

So move the circle, once. When Esme sets the zone, we pick a random spot up to {{shift_m}} from her door, and use that as the centre. The circle still reaches {{zone_m}} from the spot, so the door is always well inside. That makes {{zone_m}} the smallest zone she may pick.

{{figure: circle@moved}}

Joel can still find the circle and its centre. But now the centre is only a spot in the neighbourhood, and her door could be anywhere around it. Sunday's run now hides 0.3 km at the start and 0.5 km at the end, so Joel's page still says 5.2 km.

We keep the spot secret, and use it for every run. Moving the centre is a zone change. So its number goes up, and all her old runs are cut again.

This hides a door, not a neighbourhood. Joel can tell she lives within {{shift_m}} of that centre. In a town, that's hundreds of homes. On a country road it may be one, so there the circle and the move must be much bigger.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. The example is Wednesday's run: half an hour, with signal all the way.

{{figure: flow-upload}}

Next, her results, and the friends' copy.

{{figure: flow-results}}

Then two people look.

{{figure: flow-open}}

{{fig:stores}} shows what each store keeps, and which parts could be lost and made again. The database has a copy on another machine, and a write is saved on both before we answer. The map leaves out the nightly cleaner under Go deeper, and the minute check's look at file times.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: a run that counts once, results that stay right, and the hidden home. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: no signal, what may be lost, who sees a run |
| 12 | Steps 1 to 5: record on the phone, pieces, files, names, Finish |
| 13 | Steps 6 to 9: distance, working it out again, the short line, records |
| 6 | Step 10: the feed |
| 9 | Steps 11 and 12: the friends' copy and the circle |

Expect a push on the fastest 5 km inside a run, a Finish that never comes, a worker that hangs, a run recorded twice, or a delete. Each is answered under Go deeper.

What each level should show:

{{levels}}

## Recap {#recap}

One run, and where it got stuck:

1. No signal: the phone records, and sends pieces when it can.
2. Too many points for a database: a file for each piece, a row for each run.
3. A lost reply: names made up on the phone. A silence: Finish carries a count.
4. Points that jump: clean them, then add.
5. Workers that stop and rules that improve: keep the points, and work out the rest again.
6. A deleted record: ask her remaining runs every time.
7. Feeds opened far more often than runs finish: fill the lists when a run is ready.
8. A home at the end of every line: a friends' copy, cut by a circle whose centre isn't her door.

If you remember one thing, make it this: keep the points she recorded, and work out everything else from them.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

For later reading.

### The fastest 5 km inside a longer run {#best-window}

Esme's fastest 5 km on Sunday didn't start at her door. It ran from 0.4 km to 5.4 km. How does the stats worker find it?

It uses a **sliding window**, a stretch that moves along the cleaned points. Each point knows how far along the run it is, and when. Start with the first 5 km.

Then move the front on by one point, and pull the back up until the window is 5 km again. Note the time between its two ends, and keep the smallest.

{{figure: sliding-best}}

Each end only moves forward, so one pass over the points is enough.

The clock doesn't stop at a red light. The last window in {{fig:sliding-best}} includes Esme's minute of waiting, and it's the slowest of the three.

A missing piece can't make a false record on its own. We join its two ends with a straight line, which is never longer than what she ran. The time across it is still the true time, so a window over it can only look slower.

### When Finish never comes {#never-finished}

Say a phone's battery dies at 7:28. We hold the pieces up to 7:25, and no Finish.

The points it wrote are still in its storage. When it's charged, the app finds a run without a Finish, and asks: go on, or end it here?

If the phone is lost, nobody answers. So the minute check takes runs open for more than a day, and reads the time of each one's newest file. After {{give_up_h}} without a file, it closes the run, and we measure what we have. A missing piece in the middle is drawn as a dashed line, and the page says which minutes are missing.

{{figure: gap}}

Later the phone may turn up and send that piece. We save it, because its name is still free. The upload server sees that the run is closed, so it raises the points number before it answers "saved". The run is measured again, and the hole fills in.

### A worker hangs, and a rule for every old run {#worker-stops}

The queue hides a run from other workers while one has it. If that worker hasn't finished within {{hold_s}}, the queue gives the run to someone else. The minute check is a second net, for a run that never reached the queue. It leaves alone any run queued in the last few minutes, since that one may still be in line.

The first worker may only have been slow. When it wakes up and writes, its label is lower than the row's, so the write is refused.

{{figure: two-workers}}

One bad run could stop every worker that tries it. After five tries we take it off the to-do list and mark it "set aside", so the check stops sending it. Esme's page keeps her phone's own numbers. A person or a new rule puts it back on the list.

At the peak {{busy_workers}} are busy, and we run {{workers}}, so losing a few machines leaves room.

A new rule means measuring every old run again. The spare workers need about {{remeasure_days}} for each year of runs. So they start with the newest, and runs waiting for a new zone go first. Before any of that, try the rule on a few thousand runs, and see how far the distances move.

### A watch and a phone record the same run {#two-devices}

Esme's watch recorded Sunday too. The phone made up one run id and the watch another. To us, these are two runs, so her year grows by 12 km, not 6.

{{figure: watch-and-phone}}

A name can't catch this. When a run is measured, the stats worker looks for another of hers that covers mostly the same time. If their routes also stay close together, it's the same run recorded twice.

Then count one and keep both. The second row says "same as the first". The queries of step 9 skip such rows, and friends' lists never get them.

Her page says so, and lets her count both. We don't delete either, because we might be wrong.

If she deletes the one that counts, the same database change clears "same as the first" on the other. That one now counts, and joins the to-do list so that friends get it.

Two workers could measure the two runs at the same moment, and each miss the other. So this step takes her runs one at a time, behind a lock on her row.

A file she adds by hand has no run id. We make one from the file's contents. The same file added twice then gets the same id, and step 4 does the rest.

### Delete a run, and mean it {#delete-run}

A run lives in a row, a card and its files.

{{figure: delete-order}}

First the row is marked as deleted, and every total leaves it out at once. Then a marker takes the card's place. Only then does Esme hear "deleted". If the store can't be reached, the app says it isn't done yet, and tries again.

The marker is there for a slow feed worker. It may have read the row before the delete, and now it writes the card. The marker refuses it.

Her phone may still hold a late piece of that run. The upload server looks up the row for every piece. It sees the mark, saves nothing, and tells the phone to clear its copy. So the mark stays when the rest is gone.

The files go last. A nightly job, the cleaner, deletes them and clears the results.

One danger is left. The feed store copies itself to a spare machine a moment later, so a crash can lose its newest writes. Before the spare answers anyone, we write the last hour's deletes, ended friendships and zone numbers again, from the database. Runs finished in that hour go back on the to-do list.

### What a patient friend can still work out {#still-learn}

Say Esme's zone gets a new centre, and Joel remembers the old lines. Now he knows her door is within {{shift_m}} of one spot, and of another.

{{figure: two-circles}}

Each new centre shrinks the patch. So a zone keeps its centre for life, even when she makes it bigger. It can't go below {{zone_m}}, or the door might end up outside. Only a new home gets a new spot, and the old home keeps its zone, so old runs stay hidden.

If only one road leads into the circle, she lives along it, and only a bigger circle helps. If Mia ran with her from the same door and has no zone, Mia's line shows it. We can warn Esme, but Mia's run is Mia's to show.

Cutting all of a keen runner's old runs again is about {{recut_min}} of work for one worker.

### Let a friend follow live {#live}

Pieces come every few minutes, which is too slow to watch someone run.

So while someone is watching, the phone also sends its newest place every {{live_s}}, on a path of its own. If one is lost, the next replaces it.

{{figure: live-path}}

The server keeps only the newest place for each run, in memory. Before it passes a place on, it checks who may watch, and whether the place is inside her zone. Inside, the watcher sees no dot. Nor does anyone, until she has set a zone or said she doesn't want one.

When signal goes, the dot stays where it was last seen: "seen at 7:08". Her history still comes from the pieces.

### Ten times the runs {#growth}

The runs table breaks first, and by size before speed. It grows by {{rows_year}} a year, so even at today's size it needs splitting within a year or two. Split it by person. All of Esme's runs stay on one machine, and her year is still one question.

Small files come next. Once a run is whole and measured, join its pieces into one file, point the row at it, then delete the pieces. After a few months, move it to cheaper, slower storage.

The feed store is already split over {{store_nodes}}, by person for lists and by run for cards. Cards stay for {{card_days}}, which puts about {{node_bytes}} on each. Even if lists and friends double that, it fits in memory, so the operations set the count.  An older run comes from the runs table, and its map only if the zone it was cut with is current.

With a million followers, one run would mean a million small writes. So don't add such a run to anyone's list. Keep a short list of that person's own newest runs, copied over several machines.

When Joel opens his feed, the app server reads his list and those few, and merges them by time.

Watch the time from last piece to history for the slowest run in a hundred, runs that stay on the to-do list, and runs open more than a day. And check a sample of the maps friends get. None should be cut with an older zone.
