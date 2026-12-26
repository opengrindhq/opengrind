## The question {#question}

A map company owns a fleet of cars. They film the roads, and their recordings keep the map right. Drivers then follow that map. Design the system that runs the cars and turns what they film into map updates.

{{figure: question}}

We'll follow one road sign the whole way. On Monday, a "no left turn" sign goes up at the end of Mill Lane, a busy road. Lena uses our map, and her phone still tells her to turn left there.

{{figure: mill-lane}}

Here's a problem to keep in mind. The map says Quay Street has no turn bans. Did a car look last week and find none, or has no car been there for two years? Step 9 tells the two apart.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What on the road do we keep up to date? | What navigation needs: turn bans, speed limits, lanes, and roads that open or close for good. |
| How big are the fleet and the map? | {{cars}}, {{depot_cars}} to a depot, and {{roads_km}} of road. That counts each direction. We start from an existing map. |
| How soon must a change reach the map? | On busy roads, within {{busy_promise_days}} for 19 changes in 20. Quiet roads can take up to nine months. |
| Which is worse, a wrong change or a late one? | A wrong one. People drive by it. |
| Do cars have a connection all day? | No. They have a weak mobile link that comes and goes, and a fast line at the depot, the garage they return to. Far roads mean trips of up to a week. |
| May we use other signals, such as drivers' reports? | Yes, as a hint of where to look. The map changes only on what a car saw. |

So the system must do four things:

- Decide which roads each car drives, and how often each road is seen.
- Get what a car filmed off it, over links that drop.
- Turn that into changes people can trust, and undo a bad batch.
- Show which roads are up to date, and which aren't.

We're not building route finding, live traffic, or the training of the software that recognises signs.

## The numbers that matter {#numbers}

These sizes are assumptions, so say them as assumptions. A car records {{car_day_bytes}} in a shift of {{shift_h}}. Its mobile link carries {{mobile_shift_bytes}} in the same time. So most of a recording can't be sent while driving.

Together the cars film {{watch_hours}} a day, too much for people to watch. A year of it is {{raw_year_bytes}}, too much to keep.

Driving every road once takes the whole fleet {{round_days}}. So roads can't all be driven equally often.

The requests, though, are few. Say a car reports once for each short stretch of road it passes. We'll call that report a look. That's {{looks_rate}}, which one ordinary database takes easily.

{{all-numbers}}

## Step 1: Get one new sign onto the map {#one-car}

A sign went up on Mill Lane on Monday. The map must learn of it from a car that drives past.

> Think first: One car, one new sign. What's the least we need between the street and Lena's phone?

Car 12, one of ours, films as it drives, and sends the video over its mobile link to a server. That server is the car service, the one part of our system that cars talk to. It saves the video in **object storage**, a service that keeps large files cheaply, such as S3.

An editor, one of our staff, watches the video, sees the sign, and edits the map.

The map is a database table with one row for each **road segment**. That's a short stretch of road in one direction, never past a junction. Ours are {{segment_m}} long on average.

{{figure: segment-row}}

Each row in {{fig:segment-row}} has an id, a speed limit and any turn bans. The two directions of a street are two rows, because a sign often faces only one of them. Lena's phone reads these rows to pick her route.

For now, the drivers of our cars choose their own roads. And all this needs a good connection, which Mill Lane doesn't have. Neither do most roads.

## Step 2: Get a day's recording off the car {#depot}

Car 12 records about thirty times what its mobile link can carry in the same shift, as {{fig:day-bytes}} shows. Most of the video never arrives.

> Think first: A car records {{car_day_bytes}} in a shift, and its mobile link carries {{mobile_shift_bytes}}. What now?

{{figure: day-bytes}}

| Option | Verdict |
|---|---|
| Shrink the video until it fits | Breaks: it's compressed already, and at a thirtieth of the size a sign can't be read |
| Send a photo every 10 metres, and no video | Works at a cost: {{stills_bytes}} a shift can fit, but it fills most of the link, is stuck wherever there's no signal, and people must still look at every photo |
| Put many mobile links in each car | Works at a cost: it takes about thirty of them, and still sends nothing where there's no signal |
| Save it to disk, and send it at the depot | Our pick |

So the car saves everything to its own disk first, and sends it when it has a good link. This is **store and forward**. The good link is at the depot, where every car plugs into a fast line at night.

A depot's {{depot_cars}} share that line, and it takes {{depot_hours}} to send a full day from all of them. So one night is enough. The disk holds {{car_disk_days}} of driving, so a car can also go on a trip of a week.

The cost is time. Car 12 passes the sign on Tuesday at 10:02, and we have its video that night. On a long trip, it can take days.

Until then, the car's disk holds the only copy. If it's lost, those roads are driven again.

The depot's line isn't perfect either. It drops, and drivers unplug early.

## Step 3: Survive an upload that drops {#resume}

At 22:40 the line drops, with Car 12's recording most of the way up. Sent as one big file, it would start again from nothing.

> Think first: The line drops with four of six pieces stored. What do both sides need to know to carry on?

Use a **resumable upload**. The car cuts the recording into numbered pieces called chunks. For each one it works out a **checksum**, a short value that shows if any byte changed on the way.

{{figure: chunks}}

{{fig:chunks}} follows a recording of six chunks. A real chunk is only a few MB, so a drop costs little.

1. The car sends the list of chunks, with their checksums.
2. It sends the chunks. The car service checks each one, stores it, and only then ticks it off the list.
3. The line drops halfway through chunk 5.
4. When it's back, the car asks what's there. The service answers "I have 1 to 4".
5. The car sends 5 and 6, and the service says "complete".

Suppose the reply to chunk 5 gets lost. The car sends 5 again, and it lands under the same name as the first copy. So a repeat does no harm.

The car knows only what it sent, and the service knows what arrived. So the car may erase a recording only when the service says it has every chunk. If the car erased each chunk once it was sent, a chunk lost on the way would be gone for good.

The list lives in a small database, so it survives a restart of the car service. The other cost is space on the car, which can't be used again until the answer comes.

By midnight the recording is safe with us. But nobody knows yet that it holds a new sign.

## Step 4: Find the sign without watching the video {#car-reads}

The fleet sends in {{watch_hours}} every day. If each person could watch {{watch_day_h}} of it, we'd need {{watchers}}, one for every car on the road.

> Think first: Our cars film {{watch_hours}} a day. Who finds the one new sign in it?

| Option | Verdict |
|---|---|
| Hire people to watch | Breaks: one watcher for every driver, looking mostly at roads that haven't changed |
| Run software on our servers, after the depot | Works at a cost: every recording has to be uploaded first, and the news waits for that |
| Run the software in the car, and send what it finds | Our pick |

A detector is software trained to spot signs, lanes and barriers in video. Ours runs on a small computer in the car. Doing the work where the data is made is called **edge computing**.

{{figure: video-to-notes}}

For each thing it sees, the detector writes a note: what it is, where, when, and a small photo. For each stretch of road, it also notes whether the view was clear. In {{fig:video-to-notes}}, a truck hides the right side, so the car can say nothing about signs there.

A day of these notes is {{obs_day_bytes}}, which the mobile link can carry. They wait on the disk while there's no signal.

{{figure: two-speeds}}

{{fig:two-speeds}} shows Car 12's Tuesday. The note about the sign reaches us at 10:20, and the video follows from the depot that night. Editors read notes, and no longer watch film. And if the disk is lost at noon, the morning's notes are already with us.

The cost is accuracy. A car's computer is small, so its detector makes more mistakes than a big one on our servers. And every car needs a new copy when we improve it.

Car 12's note says "no left turn", with a position. That position is a few metres off.

## Step 5: Put the sign on the right road {#right-road}

A small service road runs beside Mill Lane, 10 metres away. Between tall buildings, GPS can be 10 metres off too. Car 12's position at 10:02 falls nearer the service road.

> Think first: The position is nearer the service road than Mill Lane. How can we still tell which road Car 12 was on?

Look at {{fig:which-road}}. Of five positions in a row, two are nearer Mill Lane and three are nearer the service road. Taking the nearest road each time, the car would jump between two roads that don't meet.

{{figure: which-road}}

Now use the whole drive. A moment earlier, Car 12 was on Bridge Street. Only Mill Lane joins Bridge Street, so Car 12 was on Mill Lane.

This is **map matching**: finding the chain of joined-up roads that best fits all the positions together. So the car sends its track, the list of its positions, along with its notes. A program on our side, the matcher, does the rest.

With the road known, software can compare. The map's row for Mill Lane allows a left turn, and the car saw a ban. We call that a difference: what a car saw doesn't match the map.

For each segment of the drive, the matcher then saves one look: which car, when, whether the view was clear, and what was seen. It saves one even when nothing is new, which step 9 will need.

The matcher waits a few minutes, until it has enough of the drive to be sure. If two roads still fit nearly as well, it drops that part of the drive and saves no look. A road we skip gets driven again, and a sign on the wrong road misleads people.

So we have a difference, on the right road. Do we believe it?

## Step 6: Decide whether to believe a car {#second-look}

On the same Tuesday, Car 20 reads a speed limit of 60 on Park Road, where the limit is 30. It read a sticker on the back of a truck. To our software, that looks just like Car 12's new sign.

> Think first: Car 12 says "no left turn", and Car 20 says "60". One is real. What would tell them apart?

Being sure doesn't help: the sticker does say 60. A second photo a moment later doesn't either, because the truck is still there.

Another day does. So a difference doesn't change the map. It opens a proposed change, which waits for a clear look on another day. Any later look that shows the same thing joins that change, so one sign never opens two.

{{figure: verdicts}}

{{fig:verdicts}} has three of them. For Mill Lane, both looks show the ban, so the change is accepted. If we're wrong, Lena takes a short detour.

For Park Road, Thursday's car reads 30, because the truck has gone. The looks disagree, so an editor sees both photos, and rejects the change.

On Cedar Road, a sign has gone. The map has a turn ban there, and both cars see the spot clearly, with no sign. That's a difference too, but only because the view was clear. A blocked view tells us nothing.

Those two looks agree, yet an editor still checks. Lifting a ban that's still there sends drivers the wrong way. The same goes for a higher speed limit or a new road.

So software settles the plain cases, and a person settles the doubtful and the risky ones. That's a **human in the loop**.

How many people is that? Say we find {{differences_day}}, and two in five need a person for a few minutes. That's {{editors}}, against {{watchers}} to watch all the video. If they fall behind, busy roads go first and the rest wait. Nothing doubtful goes out unchecked.

{{figure: sign-week@second-look}}

The cost is the wait from Tuesday to Thursday. And all our cars share one detector, so two of them can make the same mistake about the same odd sign. That's why agreement alone isn't enough for a risky change.

For now, the second look waits for whichever car passes next. Step 10 will send one. First, an accepted change has to reach Lena.

## Step 7: Publish changes we can take back {#publish}

Every day brings a batch of accepted changes. One night, a bug in our code adds turn bans to every road in a town. By morning, no phone can find a way through it.

> Think first: A bad batch of changes is about to reach every phone. What would you want to have done beforehand?

If we edited the map that phones are using, a bad batch would reach everyone at once. Taking it back would mean finding and undoing each edit.

So never edit that map. Each night, a job called the map builder makes a whole new version. Version 41 plus Thursday's accepted changes is version 42. The builder splits the map into small square tiles, so a phone fetches only the tiles that changed.

First, it tests 42. Are there still routes between a fixed list of places? Is the number of changes in each town normal? The count catches the closed town. The routes do too, if one of the places is in it.

Tests catch only what someone thought of. So next comes a **canary release**: a few users get the new version first, and we watch them. For all of Friday, 1 phone in 100 drives with 42, and more in a town that has changes but few drivers.

{{figure: versions}}

We watch whether those drivers leave their route more often than drivers on 41 in the same town. If they do, 42 goes no further. If not, every phone gets it on Saturday morning, as {{fig:versions}} shows.

If 42 turns out bad later, we point the phones back at 41, which is still there. But the next build would publish 42's changes again, the bad ones included. So all of them are held until the bad ones are found, and the good ones wait too.

{{figure: sign-week@publish}}

The cost is two more waits, one for the nightly build and one for the canary. And a canary catches a bad batch, not one wrong sign, because too few drivers pass any single sign in a day. The second look and the editors guard against that.

The path now works from the street to Lena's phone. Next, what does it cost to run?

## Step 8: Stop keeping every recording {#keep-less}

Every night, each car still uploads its whole day. That adds {{raw_year_bytes}} a year, and nearly all of it shows roads that hadn't changed.

> Think first: Keeping everything adds {{raw_year_bytes}} a year. Which minutes of Car 12's day would anyone want to see again?

The notes arrive first, so we know what's in a recording before it's uploaded. When Car 12 plugs in, a part called the clip picker gives it a list of clips. A clip is a short piece of the video, and we want these:

- the minutes around each difference, for the editors;
- the places where the detector was unsure;
- and {{sample_share}} of the day, picked at random.

{{figure: day-strip}}

In all, that's {{kept_share}} of the day. The car sends it in chunks as before, and can't erase a listed clip until we have it. The rest stays on the car's disk for about {{car_disk_days}}, in case an editor asks for more, and is then written over.

| Option | Verdict |
|---|---|
| Keep everything, in cheaper storage | Works at a cost: the bill grows every year, for video nobody opens |
| Keep only the notes | Breaks: an editor can't settle a doubt from one small photo |
| Keep the clips that matter, and a random part | Our pick |

We delete a clip after a year. So the total stops growing at {{kept_year_bytes}}, as {{fig:year-bytes}} shows. A rule for what is kept, and for how long, is a **retention policy**.

{{figure: year-bytes}}

But if the detector misses a sign, nothing marks that minute. We never ask for it, and it's soon erased.

That's what the random part is for. {{sample_watchers}} watch it in full, and count what the detector missed. That tells us how good the detector is, though it doesn't find every missed sign.

So we throw away most of the video of unchanged roads. But each of those drives told us one thing worth keeping.

## Step 9: Tell an unchanged road from a forgotten one {#last-seen}

Quay Street and Hill Road were both last edited two years ago. A car saw Quay Street two weeks ago, and nothing had changed. Nobody has driven Hill Road for 198 days. On the map, the two look the same.

> Think first: Two roads were last edited two years ago. How could we tell which one to worry about?

{{figure: two-roads}}

The date of the last edit can't. A road that never changes looks older every day, however often we drive it.

The looks can, and most of all the ones that found nothing new. Each segment gets a "last seen" time: the moment a car last had a clear view of it. {{fig:two-roads}} shows each look at the two roads as a dot.

We use the time the car was there, by its GPS clock, and not the time its notes arrived. Otherwise a car back from a week away would make old views look new.

Each segment also gets a **freshness target**, the most days it may go unseen. For now there are two: {{busy_target_days}} for a busy road, and {{quiet_target_days}} for a quiet one.

A road is up to date when it was seen within its target, and no change is waiting on it.

{{figure: freshness-board}}

The dashboard in {{fig:freshness-board}} shows the share of roads that are up to date, for each region. It also lists the ones that aren't. That's how the team knows where the map is stale.

While the cars are out, about {{looks_rate}} come in. So one ordinary database, with a copy in case it fails, holds them all.

Seen lately doesn't mean right, since a car can look and misread. Go deeper has a monthly check for that.

The dashboard says both roads are late. Which one goes first?

## Step 10: Choose which roads to drive next {#most-overdue}

Driving every road once takes the whole fleet {{round_days}}. A busy road may only wait {{busy_target_days}}, so equal turns can't work.

> Think first: Driving every road once takes {{round_days}}, and some roads can't wait that long. How would you order them?

Rank each road by how overdue it is: the days since it was last seen, divided by the days it's allowed. At 1 it's due. Above 1 it's late. Each night a job called the planner works this out for every segment.

{{figure: overdue}}

{{fig:overdue}} has the planner's view for Thursday. Quay Street comes first: it was seen two weeks ago, and is allowed one. Hill Road is second, and Moor Track can wait.

Mill Lane was seen on Tuesday, but its change is waiting for a second look. A busy road with a hint of change is allowed only {{second_look_days}}. A hint can also be a report from drivers. A quiet road with a hint is allowed {{quiet_check_days}}, because reaching it may take a long trip.

| Option | Verdict |
|---|---|
| Oldest first | Breaks: Moor Track, with half its time left, goes ahead of Quay Street |
| Rank by traffic alone | Breaks: the busiest roads come first even if they were seen yesterday, so Hill Road is never driven |
| Most overdue first | Our pick |

The second row is **starvation**: something never gets its turn, because others always go first. In our ranking, a road's number grows until someone goes.

Does the fleet have enough driving in it? The two targets need {{due_km_day}} a day. The fleet clears {{fleet_km_day}} a day, after the trips out and spoilt views are taken off.

{{figure: drive-budget}}

{{fig:drive-budget}} shows how thin the spare part is. It has to cover second looks and bad weather. If the targets ever need more than we have, some roads must slip, and step 11 decides which. The dashboard shows it, and we buy cars or loosen targets.

The list says Quay Street, then Hill Road. They're 90 km apart.

## Step 11: Turn the list into a day's drive {#routes}

Taken in order, Car 31 drives Quay Street, then 90 km to Hill Road, then 90 km back. Its shift is gone, and it saw two roads. Mill Lane never got its second look.

> Think first: The two latest roads are 90 km apart, and Mill Lane is due tomorrow. How would you fill Car 31's shift?

Plan drives, not roads. Each road belongs to its nearest depot. For each depot, the planner fills its cars' shifts in two passes.

1. First, the roads that can't wait: the busy roads, and any road with a hint, that are due tomorrow. They go in, whatever the detour.
2. Then quiet roads, with the km that are left. The planner keeps adding the one with the most lateness for each extra km, until the shift is full. Lateness is the number from step 10.

Busy roads take about {{busy_km_day}} a day, less than half of what the fleet can clear. So on most days, quiet roads get plenty. When driving runs short, they're the ones that slip.

At one depot, though, a bad week can leave more roads that can't wait than its shifts hold. Then the most overdue go first, and a nearby depot lends a car. The rest show as late on the dashboard.

{{figure: two-drives}}

In {{fig:two-drives}}, Quay Street and Mill Lane can't wait, so Car 31 gets both. Then two quiet roads compete for the rest of its {{shift_km}}.

Elm Road's number is 1.2, and it adds 1 km. Hill Road's is 1.1, and it adds 170 km. Divide each number by its km, and Elm Road gives nearly two hundred times as much. So it goes in, with dozens of roads like it.

Finding the shortest drives for a whole depot is the **vehicle routing problem**. It's too slow to solve exactly at this size, and a good plan is enough.

Far roads need long trips. A car goes out for up to a week, follows the far busy roads, and takes late quiet roads on the way. It gets a fresh plan each evening, over the mobile link.

The cost falls on far quiet roads such as Hill Road, which can wait past their target for such a trip. So there's a limit. When the quiet roads in an area reach {{forced_days}}, the planner sends a car there, worth it or not.

Each car downloads its drive before it leaves, so it needs no signal on the way. The plan assumes that every road on it gets seen. On Friday, a car breaks down.

## Step 12: Drive the roads a car missed {#missed-roads}

On Friday, Car 31 breaks down an hour after it sets off. Twelve of its roads are never reached, and Canal Street is one of them. Nobody tells the planner.

> Think first: Car 31 breaks down on Friday, and nobody reports it. How do its missed roads get driven?

Nobody has to report it, because of one rule. A road stops being late only when a look arrives, and never when it's planned.

The plan does need to stop two cars being sent to one road. So when the planner gives Canal Street to Car 31, it holds the road for that car and that day. The hold ends that night by itself. A hold that runs out like this is a **lease**.

{{figure: held-road}}

{{fig:held-road}} shows what happens. On Friday night, Canal Street has no new look, and its hold is over. It's now at 8 days of the 7 it's allowed. So it goes into Saturday's plan, for Car 12.

Marking a road as done when it's planned would have lost it. Asking drivers to report missed roads works until the car or its link is what failed. This rule covers that, and also a truck in the way, snow, or a disk lost before its notes were sent.

The cost: a car on a long trip may have driven a road, but be out of signal. Its look isn't here when the hold ends, so another car goes too. That wastes a few km, but leaves no gap.

Now the path is a loop. Drives make looks. Looks make the map and the last-seen times, and those make tomorrow's drives.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. The first is a sign, from the street to an accepted change.

{{figure: flow-sign}}

The second takes it to Lena's phone.

{{figure: flow-publish}}

The third runs every night, and closes the loop.

{{figure: flow-night}}

Here's what each part keeps.

{{figure: stores}}

**Does it keep the promise?** Add up the waits on a busy road. The sign goes up just after a car has passed, both looks work, and their notes arrive the same day.

{{figure: promise}}

"Publish" is the build, and the day on a few phones. When software can settle the change, {{fig:promise}} adds up to {{busy_path_days}}. Some changes need an editor, so the editors' queue has a limit too: {{editor_days}} for a busy road. Those take {{editor_path_days}}.

An editor may also need the clip. If the car is far from its depot, it sends a few seconds of video over the mobile link.

The spare days are for looks that fail, which are tried again the next day. Say {{spoilt_share}} of planned looks fail, each on its own. Then the spare days run out for less than {{too_many_fail}} of the changes software settles, and less than {{too_many_fail_editor}} of the editors'.

But failures also come together. A week of snow stops every car in a region. A car on a long trip can be out of signal for days, with its notes still on its disk. And if the detector misses the sign on a clear look, the next chance is a week later. That's what the 1 change in 20 is for.

We can't compute that part, so we measure. For each change we publish, count the days from the last clear look without it until every phone has it. The sign can't have been up for longer, unless the detector missed it in that look. The random part of step 8 shows how often that happens.

A change on a quiet road takes about {{quiet_path_days}} if its looks work, inside the nine months.

## In the interview {#interview}

Spend your time on the three hard parts: weak links, trust, and choosing roads. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: what's kept up to date, how soon, and which mistake is worse |
| 9 | Steps 1 to 3: one car, the depot, and an upload that resumes |
| 14 | Steps 4 to 7: read in the car, the right road, a second look, versions |
| 5 | Step 8: which clips to keep |
| 11 | Steps 9 to 12: last seen, most overdue, drives, and a car that breaks down |

The question names planning first, but then you'd have nothing to plan from. Follow one sign to the map, and the last-seen times fall out of it.

Expect a push on one of these.

- How do you notice something that's no longer there? Step 6 has the rule, and Go deeper has more.
- A car comes home a week late. What does its old view do?
- How do you know the map is right, and not only seen lately?
- A bridge closes. Must drivers wait for two looks and a nightly build?
- How would you set the days for each road?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one sign from the street to a phone, and added a part wherever it got stuck.

1. A row for each stretch of road, and one car that films it.
2. A weak link: save on the car, send at the depot, in chunks that can resume.
3. Too much to watch: the car reads its own video, and sends short notes.
4. The wrong road: match the whole drive.
5. Doubt: a clear look on another day, and a person for the risky ones.
6. A bad batch: whole versions, a few phones first, and a way back.
7. Too much to keep: the clips that matter, and a random part.
8. A forgotten road: last seen, against the days it's allowed.
9. The next drive: what can't wait, then what's cheap to add. A road stays late until it's seen.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### What counts as a clear view? {#clear-view}

A truck, heavy rain, low sun or the dark can hide a sign. So the detector marks each stretch as clear or not as it films, for each side of the road.

One view can be clear for signs and useless for lane paint, such as after snow. So keep a last-seen time for each kind of thing, and count a road as late when any of them is.

A sign that has gone needs the strictest rule. The spot where the map has it must be in full view, near enough to read, with nothing there. Even then, a missed sign and a removed one look the same to the car. That's why lifting a ban always goes to an editor.

Some views are spoilt every time, such as by a market each morning. Others never give a look at all. Between two rows of towers, the matcher may drop the drive each time.

So the planner counts visits that bring no clear look. After three in a row, it tries another hour, or another way in. If that fails too, the road goes on a list for a person, and no longer pushes ahead of others.

### A car comes home a week late {#late-car}

On Sunday, before the sign went up, Car 7 drove Mill Lane, then lost its signal for days. Its look, "no sign", arrives on Friday.

{{figure: late-look}}

By then, two cars have seen the sign. Does Car 7 argue against them? No. What counts is when a road was seen, not when the look arrived. Sunday's look is the oldest, so it says nothing about later days.

It can't move the last-seen time back either. The database keeps the later of the two times, in one step.

A look may also be sent twice. It has an id made from the car, the segment and the time seen, so the second copy is dropped. It never counts as two looks on two days.

### Is the map right, or only seen lately? {#map-right}

Last-seen times don't say whether we read the road well. So check that apart from the usual path.

Each month, pick 1,000 busy segments at random. When a car next passes each one, ask for its clip. A person writes down what they see without looking at the map, and we compare.

Say 20 of the 1,000 are wrong. Then about 2% of busy segments are wrong, give or take about 1 percentage point. Quiet roads get their own sample, which takes months to come in.

The picks must be random. If we checked only roads with a difference, we'd never find the signs that every car misses.

### How many days should each road get? {#target-days}

Two targets are coarse. A quiet road in a growing suburb changes far more often than one in the hills.

So for each kind of road in each area, count how often a look finds a real change. Where changes are common and many people drive, give fewer days. Elsewhere, give more. The total still has to fit the fleet's day, so days given to one road come from another.

Phones give hints as well. If drivers stop turning left at the end of Mill Lane, something is probably there. That shortens its days, and a car goes to look. It never changes the map by itself.

Hints cost driving, so cap them. Each area gets a share of the spare km for hints, and one person's reports count once.

### Closures and roadworks {#closures}

Iron Bridge closes tonight. A second look and a nightly build would send people to it for days.

So closures take a faster path. An editor confirms one from a single clear photo, and it goes into a short list. Phones fetch that list every few minutes, on top of the version they have.

{{figure: closure-list}}

This path skips the second look, so a mistake must not last. The road is allowed only {{second_look_days}} without a look. If a car sees the bridge open, an editor checks that photo first, before anything else in the queue, and removes the entry. Every entry also has an end date, when an editor looks at it again. Roadworks use the same list.

### Rolling out a better detector {#better-detector}

A new detector may read signs that the old one missed. On its first day, thousands of roads would seem to change.

So every note carries the version of the detector that wrote it. First, run the new one on the clips we kept, where we know what's there. Then run it beside the old one in a few cars, and compare their notes. Only then does it go to every car, a few depots at a time.

### When a part stops {#things-stop}

- **The car service is down.** Cars keep recording, and hold their notes and clips. The changes come later.
- **The matcher stops halfway through a drive.** The car keeps its notes until we say the looks are saved, so it sends them again. Each look has an id, so none is saved twice.
- **The planner fails one night.** Each car gets a drive from the last late list, less the roads seen since.
- **A car's disk is lost.** Roads whose notes never arrived are still late, so they're driven again. An editor who needed a lost clip waits for another look.
- **42 turns out bad after 43 was built.** Each build starts from the last version every phone has, plus all the accepted changes that aren't held. So Friday night's 43 has 42's changes in it too. We throw 43 away, and build it again without them.
- **The map builder fails.** Phones stay on 41, and Thursday's changes wait a day.
- **A look arrives as an editor decides.** Both write to the same row of proposed changes. Each write names the state it read, and is refused if that has changed.
- **A region is snowed in.** Its roads turn late on the dashboard. Drivers still get the last map.

### Faces, number plates and who may watch {#faces}

Our cars film people who never agreed to it. So the car blurs faces and number plates before a photo or a clip leaves it. Its disk is encrypted, so a stolen one can't be read.

On our side, only editors and the people who watch the random part may open a clip. Each opening is written down, and every clip is deleted after a year.
