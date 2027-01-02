## The question {#question}

A city wants to know how fast its roads are moving. Some roads have a sensor. Many drivers have our app, so their phones can tell us too. From both, we show a map of the traffic, and suggest the fastest way to anyone who asks.

{{figure: question}}

Any of these readings can be wrong, and some never come. Here's a small case to keep in mind.

At 08:00, Noor sets off for work at the hospital. Her usual way goes through the Old Tunnel. The tunnel's sensor says it counted 0 cars in the last ten seconds. Phones lose their signal in there, so the sensor is all we have.

{{figure: no-cars@counted}}

The tunnel may be empty, and then it's the best way we could suggest. Or the cars in it may be standing still, with none moving over the sensor, and then it's the worst. Or the sensor may be broken.

All three look the same in {{fig:no-cars}}. Do we send Noor in? Step 8 answers the first two, and step 9 the third.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What does a road sensor send us? | It's a wire loop under the road that senses the metal of a car above it. Every ten seconds it reports how many cars passed, and how fast. |
| And the phones? | Drivers with our app share their position every five seconds while they drive. About three cars in ten have it. |
| "Within a minute" of what? | If a road slows down, the map and every suggestion show it within a minute, also for drivers on their way. That's for roads we hear enough from: three phones on it, or a queue that stands on its sensor. |
| And on a quiet road, with one phone or none? | We may find out later. Show your best guess there, and say that it's a guess. |
| If another road clears and becomes faster? | That can take up to five minutes. A missed shortcut is a smaller harm than a jam. |
| Must everyone get the very fastest way? | No. A minute or two slower is fine, if it keeps us from causing a new jam. |

So we turn readings into one current speed for each road, and show which roads are jammed. We suggest the fastest way, and a better one when it slows down. And when sensors fail, we keep working and say so.

We're not drawing the base map, finding addresses, forecasting hours ahead or controlling traffic lights.

## The numbers that matter {#numbers}

Three sums shape the design.

- Only {{sensed_share}} of the roads have a sensor. Sensors alone can't tell us about the city, so we need the phones.
- Phones send {{phone_points}} at the morning peak. They can't each be a write to one database.
- Searching again for every driver, every ten seconds, would keep {{recheck_cores}} busy. We need something cheaper.

The roads of a whole city fit in one computer's memory. Size isn't the hard part here. Trust is.

{{all-numbers}}

## Step 1: Show the speed of one road {#one-sensor}

The city wants a map that shows how fast each road is moving. Start with one road that has a sensor: Dock Bridge.

> Think first: One sensor is fixed to Dock Bridge. What is the least we can build to show that road's speed on a map?

First, what is "a road"? A street can be jammed one way and clear the other, and clear again after the next junction. So we cut the streets into **road segments**: a stretch in one direction, from one junction to the next, each with its own id. We'll say "road" for short.

A sensor is fixed to one road, so its report needs no working out. Every ten seconds the sensor sends its speed to a server. The server writes it over the old speed, in that road's row of a table.

{{figure: road-row}}

The map asks for the roads on screen every ten seconds, and colours each one by its speed. We don't save every report, because the map only shows now.

The cost is that we believe whatever the newest report says. And the map shows Noor the traffic, but not which way to go.

## Step 2: Suggest the fastest way {#fastest-way}

Noor asks for the fastest way to the hospital. A colour for each road is not an answer.

> Think first: We have a speed for each road. How do we find Noor's fastest way to the hospital?

Turn each speed into a crossing time: the road's length over its speed. Dock Bridge is 300 metres long. At 45 km/h, it takes 24 seconds to cross.

Times add up, and speeds don't. So the fastest way is the chain of roads whose crossing times add up to the least. {{fig:ways}} shows the four ways Noor could take, and when each would get her there.

{{figure: ways@usual-day}}

A route server keeps all the roads in memory, and reads their newest speeds from the table every ten seconds. To search, it uses **Dijkstra's algorithm**. From Noor's junction, it always goes on from the junction it can reach soonest, until that junction is the hospital.

A city is small enough for this. One search takes about {{search_ms}} on one core, so nothing needs working out ahead of time.

A road with no sensor gets its speed limit, for now. And a speed of 0 would make a road take forever, so nothing counts as slower than 4 km/h. At that speed, the 300 metres of Dock Bridge take 270 seconds.

The cost is that one wrong speed can now send Noor the wrong way. And most roads have no sensor, so most of her route is a guess.

## Step 3: Hear from roads that have no sensor {#phones}

Only {{sensed_share}} of the roads have a sensor. Canal Road has none, so we quote its speed limit even when it's jammed.

> Think first: Most roads have no sensor, and the city won't dig up all the others. What else could tell us how fast they move?

Use the drivers. While someone drives with our app, the phone sends its position every five seconds. Each trip gets a random id, never the driver's name.

But a position doesn't say which road it's on, and it can be ten metres out. Dock Bridge passes over Quay Street and runs beside it. In {{fig:which-road}}, the newest position lands between the two, nearer to Quay Street.

{{figure: which-road@nearest}}

Put it on the nearest road, and Quay Street gets the bridge's speed. But the three positions before it came up the ramp, and no road joins the ramp to Quay Street. So the phone is on the bridge.

{{figure: which-road@all-four}}

This is **map matching**: take a phone's last few positions together, and pick the chain of joined-up roads that a car could really have driven. Then the metres moved along the road in the last ten seconds give a speed.

It costs more work for each position than a sensor's report does. Phones also need a signal, so the tunnel stays dark to them. And some phones aren't in cars that move with the traffic.

## Step 4: Stop writing down every position {#keep-in-memory}

At the morning peak, phones send {{phone_points}}. One database takes about {{db_writes}}.

> Think first: Phones send {{phone_points}}, and one database takes about {{db_writes}}. Where should each position go?

Most positions are used once and never read again. They don't each need a row.

Several databases could share the writes. But each position would still go to a disk, for a number we need for half a minute. So we keep the last half minute in memory instead. That's long enough for a few cars to pass, and short enough to leave time in our minute.

Ingest servers, the front door for messages, take the positions and the sensor reports. They put each one on a **log**, such as Kafka: a saved list of messages that programs read in order, and can read again.

A speed worker reads the log. It matches each phone to a road, and keeps each road's last 30 seconds of speeds in memory. For now, a road's speed is the average of them.

{{figure: last-thirty}}

Every ten seconds, the worker writes the roads whose speed changed to the road table, in one batch. So a road is one row every ten seconds, however many phones are on it.

If the worker dies, a new one reads the last half minute from the log again. Anything a later step asks it to remember for longer has to be saved.

If every road changes at once, that batch comes to {{road_writes}}, which is all that one database takes. It fits, with nothing to spare, and step 11 comes back to this.

First, the worker itself: it does everything, and matching is slow work.

## Step 5: Share the work over many machines {#two-keys}

Matching one position takes about {{match_ms}} on one core. All of them together keep {{match_cores}} busy. One server has {{server_cores}}.

> Think first: Matching keeps {{match_cores}} busy, and a server has {{server_cores}}. How do we split the positions, so that each machine has what it needs?

A log can be split into parts, with a different machine reading each part. A **partition key** is the field that decides which part a message goes to.

| Option | Verdict |
|---|---|
| By trip | Breaks: the phones on Dock Bridge end up on different machines, and none of them sees the whole bridge |
| By area of the city | Works at a cost: the centre overloads one machine, and a trip that crosses a border is handed over |
| By trip, then by road | Our pick |

Map matching needs one phone's positions together. A road's speed needs that road's readings together. One key can't do both, so we use two, one after the other.

Take two drivers, Tom and Ana. Tom is on Dock Bridge. Ana has just turned from Park Street onto it.

{{figure: by-trip-by-road}}

The first log in {{fig:by-trip-by-road}} is split by trip. All of Tom's positions go to one matcher, and all of Ana's to another. Each matcher puts the speeds it finds on a second log, which is split by road. Now one road worker sees everything about Dock Bridge: Tom's speed, Ana's, and the sensor's.

Matching is the heavy part, so it gets {{matchers}}. At the peak each is about half busy, and one can die without the rest falling behind. Working out the speeds is light, and needs only a few road workers.

The cost is time: passing two logs can take up to three seconds. One road worker holds every reading of Dock Bridge from the last 30 seconds. They don't agree, and some are wrong.

## Step 6: Stop one bad reading from moving the road {#middle-vote}

At 08:05, five phones on Dock Bridge say 12, 43, 45, 47 and 133 km/h. Their average is 56. Nobody in a car is driving above 47.

> Think first: Five phones on one bridge say 12, 43, 45, 47 and 133 km/h. What speed do we show?

The 12 is a cyclist. The 133 is a phone whose position jumped. Each is an **outlier**, a value far from the rest, and an average lets every outlier pull.

So don't average. Line the readings up and take the middle one, the median. That's 45.

{{figure: votes-bridge}}

Turn the 133 into 500, and the average leaps to about 129. The middle is still 45.

With two wrong readings out of five, the middle is always a real car's speed, or sits between two of them. Three wrong ones can win.

Throwing away anything outside 20 to 80 km/h would be a mistake. A real jam moves at 5 km/h, so we'd lose the readings we need most.

Think of it as a vote. Each phone gets one: its newest speed from the last 30 seconds. So a position sent twice changes nothing. With an even number of votes, we take the slower of the middle two.

The phone stamps each position, and the ingest server corrects that stamp if the phone's clock is wrong. A phone that had no signal sends its old positions later. Those are too old to vote.

The cost is that a real jam has to win the vote too. When the bridge stops, the speeds from before keep voting for up to 30 seconds. And it takes five phones to outvote two bad ones. Most streets don't have five.

## Step 7: Fill in when readings are missing {#five-votes}

Even at the peak, there are only about {{phones_per_road}} for each road. At 08:05, Park Street has one, and it says 8 km/h. Its driver is looking for a place to park. The middle of one vote is that vote, so the whole street turns red.

> Think first: One phone on Park Street says 8 km/h, and nobody else is there. Is the street jammed?

One phone isn't enough to say. But a route can't add up a blank.

| Option | Verdict |
|---|---|
| Show nothing until five phones have passed | Breaks: most streets would be blank |
| Keep the last speed until a new one comes | Breaks: one car at 03:00 would speak for the street until morning |
| Fill up to five votes from the next best source | Our pick |

So every road gets at least five votes, and we fill the empty places in a fixed order.

1. Phones vote first. They have driven along the road.
2. Then the road's sensor, with one vote for each car it counted in the last 30 seconds.
3. Then the usual speed: what this road does in this quarter hour of the week.

The usual speed is our **fallback**, what we use when nothing better came in. A nightly job works it out from saved speeds. It learns only from phones and sensors, never from earlier guesses.

{{figure: votes-park}}

On Park Street, the phone says 8. The sensor counted two cars at 36. Two places are left, and the usual speed here is 38. The middle of 8, 36, 36, 38 and 38 is 36, so the street stays green.

The cost shows on a quiet street with no sensor. Two stopped cars can't outvote three usual speeds. We miss that jam until a third phone comes, which is why our promise of a minute starts at three.

So each road also says where its votes came from. When most are the usual speed, the map draws the road in a paler line.

One case is left. A sensor that counted no cars has no votes. That sounds harmless.

## Step 8: Tell an empty road from a standstill {#zero-cars}

Back to the tunnel. At 08:00 its sensor counts 0 cars, and there are no phones. By our rule, all five votes go to the usual speed. The tunnel shows green, and we send Noor into a queue where nothing moves.

> Think first: The tunnel's sensor counted no cars. What one extra thing could it tell us, to know if the tunnel is empty or standing still?

Treating zero as a jam doesn't work, because every empty street would turn red at 03:00. So ask the sensor for one more number. It senses metal above it, so it knows how much of the ten seconds a car was over it. This is its **occupancy**.

{{figure: no-cars@covered}}

No cars and 0% covered looks like an empty road. No cars and 100% covered is a car that isn't moving. And a sensor that sends nothing at all is cut off. Zero cars is a report, and silence is not.

{{figure: sensor-says}}

One car can pause over a sensor, so we wait for two full reports in a row before we call it a standstill. The car may stop partway through a report, and that one doesn't count. So it takes 30 seconds at most, as long as a jam needs to win the vote of phones. Then the sensor fills every empty place with a stopped vote.

A car broke down in the tunnel at 07:55, and by 08:00 the sensor has said "0 cars, 100% covered" for minutes. So the tunnel counts as 4 km/h, and Noor would arrive at 08:32. Dock Bridge gets her there at 08:27, and we send her that way.

{{figure: ways@tunnel}}

The cost is that a sensor watches one spot. If the queue hasn't reached it, a jam looks like an empty road. The same happens when it lies in the gap between two stopped cars. Elsewhere phones would tell us, but the tunnel has none, so it deserves a second sensor.

We now close a road on the word of one sensor. What if the sensor is the thing that's stuck?

## Step 9: Stop listening to a sensor that lies {#stuck-sensor}

It's Wednesday, 03:00. Park Street's sensor has said "0 cars, 100% covered" since midnight. Its wire is damaged. The street is empty, but the map shows a standstill, and we send drivers round it.

> Think first: A sensor has said "standing still" since midnight, and the street is empty. How could we find out without sending someone to look?

A reading that never changes proves nothing: a good sensor on an empty street says the same thing all night too. So check the sensor against something else: the phones that drive past it.

At 03:10, one car drives down Park Street at 37. The votes are one 37 and four times "stopped", so the middle is still "stopped". The same happens at 03:25 and at 03:40. Each car is alone in its half minute, so the vote never changes.

So we add a part that remembers. A sensor checker reads the same log as the road workers. Each time a phone passes a sensor, it compares the phone's speed at that spot with what the sensor said at that moment.

A phone disagrees if it's more than twice as fast as the sensor says, or less than half. It also disagrees if the sensor counted no car at all. When three in a row disagree, the sensor goes into **quarantine**. It keeps reporting, but it gets no votes, and the repair team gets a ticket.

{{figure: votes-stuck}}

At 03:40, the third car settles it. The usual speed for that hour is 40, and it takes the sensor's four places. The street is green again.

The sensor gets its votes back once it has agreed with 50 phones in a row. That's slow on purpose: it costs little to lose a good sensor, and trusting a bad one closes a street. The checker saves its list and its counts in a small database, so a restart forgets nothing.

Three cyclists in a row can still cost a good sensor its votes. And the checker needs phones, while our own routes send drivers away from a street that looks stopped. At night, three phones can take hours. So there's one more alarm.

A real standstill would have phones in it. If a sensor says "standing still" for 30 minutes and no phone is on its road, that raises a ticket too. The tunnel has no signal, but a phone that comes out at the far end shows how long the crossing took. The checker uses those.

## Step 10: Show a jam without flicker {#two-lines}

Each road now has one speed we can defend. People want a colour. At 08:40 on Tuesday, a queue on Dock Bridge drains, and its speed goes 18, 21, 19, 22, 27, 31. If red means under 20, the bridge turns red, green, red, green in half a minute.

> Think first: The bridge's speed goes 18, 21, 19, 22, 27, 31. When should the map stop calling it jammed?

First, slow compared with what? A speed of 20 km/h is a jam on a motorway, and normal in a narrow lane. So we compare a road with its own free speed: how fast it moves late at night, when it's clear. Dock Bridge's is 50.

Then use two lines in place of one. A road turns red under 40% of its free speed. It stops being red only when it climbs over 60%. Between the lines, it keeps the colour it had.

Two limits with a gap between them is called **hysteresis**. We chose 40% and 60% ourselves: the gap only has to be wider than the small ups and downs.

{{figure: two-lines}}

On Dock Bridge, the lines are at 20 and 30. In {{fig:two-lines}}, it's red at 18. Then 21, 19, 22 and 27 are all under 30, so it stays red. At 31 it turns green, once.

A road worker now has to know a road's last colour. So it's saved in the road's row, where a new worker can read it.

The cost is that the map calls a draining jam red for a little too long. Routes don't wait for it, because they never look at colours. They add up crossing times.

Now everyone wants these speeds and colours.

## Step 11: Hand the whole city out at once {#one-snapshot}

On a bad morning, the road workers write {{road_writes}}, and step 4 said that's all one database takes.

Open maps come on top of that, with {{map_reads}}, each for hundreds of roads. And every route server reads the whole table.

> Think first: Every open map and every route server wants the newest speeds, every ten seconds. How do we serve them all?

They all want the same thing. So make it once.

| Option | Verdict |
|---|---|
| Split the road table, and copy it for reading | Works at a cost: many databases, to answer the same question thousands of times |
| Push each changed road to everyone who shows it | Works at a cost: a little fresher, for an open connection to each map and a list of who watches what |
| One numbered file every ten seconds | Our pick |

Every ten seconds, a program we call the publisher starts a new number and asks the road workers for it. Each answers with its roads' crossing times, their colours, and where the votes came from. The publisher waits {{gather_s}} at most, then writes one file.

That file is a **snapshot**: everything as it stood at one moment. It's only {{snapshot_bytes}}, because a road needs just a few bytes.

{{figure: same-file}}

Each route server loads the new snapshot beside the old one, then switches in one go. So a search never mixes the speeds of two moments.

For the map, the publisher also cuts the file into squares of the city. Phones get the squares on their screen from a CDN, a set of servers near people that hand out copies. A square's name holds the snapshot's number, so an old copy is never taken for a new one.

Which number is newest? That's in a tiny file of its own, which the CDN keeps for one second at most.

The road table is gone. A new road worker gets its roads' last colours from the publisher, which keeps the newest snapshot.

The cost is a wait of up to ten seconds for the next number. And one publisher feeds everyone, so a second one stands by.

If no new number comes for a minute, routes and the map go over to the usual speeds. The nightly job leaves those in the same place as the snapshots. The map then says "live traffic paused".

## Step 12: Tell drivers who are already on the road {#keep-the-route}

At 08:10, a truck stops across Dock Bridge, with Noor two minutes away from it. She asked for her route at 08:00, and nobody has told her.

By the time the route servers have the news, {{spent_s}} of our minute are gone. So each driver must check every ten seconds. A full search each time would keep {{recheck_cores}} busy.

> Think first: Every driver must hear about a slow road within a minute. A new search for each of them every ten seconds keeps {{recheck_cores}} busy. What can we do instead?

| Option | Verdict |
|---|---|
| Search again for every driver, every ten seconds | Works at a cost: nearly every search gives the same answer as before |
| Push to the drivers who have the bridge ahead | Works at a cost: we must keep a list of every driver on every road, and keep it right as they move |
| Keep each driver's route, add up its times, and search only when it got slower | Our pick |

So add up again in place of searching. Noor's app keeps her route as a list of roads. Every ten seconds, it sends the roads still ahead of her.

Any route server adds up their crossing times from its newest snapshot. A route of forty roads is forty additions.

{{figure: add-up}}

The server searches again only if the trip is more than a minute slower than at its last search. It offers the new way if that saves at least a minute. Otherwise Noor keeps her way, and sees the new arrival time.

{{figure: ways@truck}}

By the bridge, Noor would now arrive at 08:31, and by Canal Road at 08:29.

Adding up can't notice a road elsewhere that has cleared. So every trip also gets a full search at least every five minutes. Together, that's about {{kept_cores}} of searching. The phone holds the route, so a route server that dies loses nothing.

The news must still reach Noor in time. A **latency budget** gives each wait a share of the minute. {{fig:minute-budget}} lays the waits end to end, each at its slowest.

{{figure: minute-budget}}

That adds up to {{freshness_s}}, so Noor knows before 08:11. It assumes three phones or more on the bridge, or a queue on its sensor, which also takes 30 seconds to believe. Before a traffic light it takes longer, as Go deeper explains. The map gets the news just as soon: it asks for the newest number every ten seconds too.

Her new way is Canal Road. So is everybody else's.

## Step 13: Don't send everyone the same way {#count-places}

In the next {{ahead_min}}, {{bridge_drivers}} with our app will reach the bridge. All of them are about to be told "Canal Road". In that time, Canal Road has room for {{canal_room}}.

> Think first: {{bridge_drivers}} are about to be told to take Canal Road, all at once. It has room for {{canal_room}}. What should we do?

Our own advice would jam Canal Road. This is **herding**: many people act on the same news at once, and so make it untrue.

{{figure: herd@all-one-way}}

Send them all, and Canal Road ends up with a queue of {{canal_queue_min}}. The last of them lose all of that, which is more than the four minutes the truck costs on the bridge.

| Option | Verdict |
|---|---|
| Wait for the readings to show the new jam | Breaks: the cars are already in the queue |
| Pick one of the good ways at random | Works at a cost: it splits the crowd, but doesn't know that one way has far less room |
| Book a place on each busy road | Our pick |

So count the cars we send, before they get there. Each snapshot also carries each busy road's room: how many more cars it can take in the next {{ahead_min}} before it slows.

Before a route server suggests a way, it books a place on each busy road of it. The places live in one store in memory, such as Redis, that all route servers share. "Take a place, if one is left" is a single step there. So two servers can't both take the last one.

When the places are gone, the search leaves Canal Road out, and the next driver gets the next best way.

{{figure: herd@places}}

All these apps check within ten seconds of the news, and the first {{canal_room}} get Canal Road. The other {{ring_gets}} fit on Ring Road. When Noor's app checks, Canal Road's places are gone. So she takes Ring Road, and arrives at 08:30.

The cost is that Noor's way is a minute slower than someone else's. And we count only our own drivers, so the room is a guess. If the store is down, we suggest without counting, and the readings correct us about a minute later.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. The first follows one phone, on a normal morning.

{{figure: flow-point}}

Every ten seconds, the speeds go out in one file.

{{figure: flow-publish}}

The third is a driver whose road ahead has slowed down.

{{figure: flow-recheck}}

If no way has room left, the driver gets the fastest one anyway. Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the readings can't be trusted. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what sensors and phones send, what "within a minute" covers |
| 7 | Steps 1 to 3: one row a road, a search over times, phones |
| 8 | Steps 4 and 5: a log, memory, and two keys |
| 13 | Steps 6 to 10: the vote, missing readings, zero cars, a stuck sensor, colours |
| 12 | Steps 11 to 13: one file, drivers on their way, and places |

Don't open with arithmetic. Do each sum where it decides something.

Expect a push on one of these. Each is answered under Go deeper.

- A car at a red light stands still too. Is that a jam?
- A road worker dies. What did it know, and who tells the new one?
- How do you know how much room a road has?
- What if someone sends you fake phones?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one sensor and one row, and let one morning break it.

1. One row for each road, and a search that adds up crossing times.
2. Roads with no sensor: match phones to them.
3. Too many positions: a log and memory, split by trip and then by road.
4. Readings that lie or never come: five votes, and the middle one wins.
5. Zero cars: ask how long the sensor was covered, and check it against phones.
6. Colours that flicker: two lines.
7. Everyone wants the speeds: one numbered file every ten seconds.
8. Drivers on their way: add up the kept route, then book places for the new one.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

Read these once the core makes sense.

### A red light is not a jam {#red-lights}

Mill Street ends at a traffic light. Half the phones before it stand still for most of a minute, on a perfectly good morning. If each votes "stopped", the street turns red with the light.

{{figure: red-light}}

So on a road that ends at a light, a phone votes once it has crossed. Its vote is the whole crossing, wait included, because that wait is part of every trip. A phone that is still standing says nothing until one full turn of the light has passed. After that, it counts as stopped.

A waiting car covers a sensor too. So before a light, a standstill takes one full turn of the light, not two reports.

The cost is freshness. If a turn takes 90 seconds, a jam at a light takes longer than a minute to show. Say so when you agree on the minute.

### A road that is closed {#closed-roads}

Our lowest speed, 4 km/h, is a floor and not a forecast. A bridge blocked by a truck may take half an hour, and we quote 270 seconds. Other ways win when they're close, and lose when they aren't.

So a closed road is marked as closed. Closures come from the city, or from drivers' reports that a person confirms. They go into the snapshot, and the search leaves those roads out.

Silence never means closed, because most silent roads are just quiet. A closure ends when the city says so, or when several phones have driven through it.

### When readings stop in the middle of a jam {#gone-quiet}

Three phones stand on a small road in a jam. Then two drivers turn off their engines and close the app. The usual speed fills the places, and the road turns green with the jam still there.

No news is not good news. So a road that was slow keeps that speed for ten more minutes, in place of the usual one, unless fresh readings say otherwise. The snapshot says since when we've kept it, and the map draws it paler. After that, it goes back to the usual speed.

Step 7 refused to keep a road's last speed. That version kept any speed, for ever. This one keeps only a slow speed, and only for ten minutes.

### When a part of ours stops {#parts-fail}

**A road worker dies.** It misses the publisher's {{gather_s}}, so its roads keep their last times in the next file. Within seconds, another worker takes over its share of the log, and gets back what the old one knew. If that takes over a minute, the publisher gives its roads their usual speeds.

{{figure: worker-stops}}

**A matcher dies.** Another takes its trips, and reads their last half minute of positions from the point log again. Some speeds are then sent twice. That does no harm, since each phone has one vote, and the checker counts a trip once for each road.

**The publisher dies.** The standby starts the next number. A file is saved only if its number doesn't exist yet. So if both are awake, the second one is refused.

**A district of sensors goes silent together.** That's probably one cut cable, so it's one ticket. Phones and usual speeds fill in.

**A storm slows every road at once.** Now every trip wants a search, and that is the full {{recheck_cores}} again. So searches wait in line, and the trips that lost the most time go first. Adding up is cheap, so the others still see the right arrival time.

### How much room does a road have? {#how-much-room}

Look at its past. The most cars a road has carried in a quarter hour without slowing down is what it can take. Its room is that, less the cars using it now, less the places booked by cars that haven't got there yet.

Where there's a sensor, it counts the cars. Elsewhere, we count phones and scale up, since about {{app_share}} of cars have one.

A booking carries its trip id, so a repeated request takes one place, not two.

It must go once that car is on the road, or the car would be counted twice. The app remembers what it booked. So at its next check, the route server sees that the road is no longer ahead, and gives the place back. A booking also ends when its {{ahead_min}} are over, in case the phone goes silent.

Places are counted for the whole {{ahead_min}}, and that's rough. The first {{canal_room}} reach the turn-off within {{bunch_min}}, so Canal Road still gets a queue of about {{bunch_queue_min}} before it drains. Booking a place for the five minutes in which the car arrives makes that shorter.

If the store fails over to its copy, the last few bookings may be lost. A road then gets a few cars too many.

### The speed when Noor gets there {#time-of-arrival}

In 20 minutes, the jam Noor sees now may be gone, or the school run may have started. So the route server mixes two times. For roads she reaches in the next few minutes, it trusts the live one. Further ahead, it leans more on the usual one for the time she'd get there.

Finished trips show how fast to shift: we pick the mix that would have been closest over last month's.

### Private phones, and phones that lie {#who-was-there}

Positions say where people live and work. So each trip has a new id, and nothing joins two trips. Past speeds are saved without the trip id, and positions leave the log after a day. The phone never sends the first and last few hundred metres.

And one phone can't pull a road's speed past the other votes, so it's hard to read one driver off the map.

Fake phones are harder. Someone who makes up three trips can turn a quiet street red. So a phone must be signed in to get a trip id, and gets one trip at a time. We save only that an account has a trip running, and forget that when the trip ends.

Phones that move as one group share one vote. That covers a cart full of phones, and also a bus full of passengers. It doesn't stop someone with many accounts and careful fakes. Where a sensor disagrees with every phone on its road, a person should look.

### Other ways, and a bigger map {#other-ways}

**Many drivers, one goal.** Before a match, thousands drive to one stadium. Search once, backwards from the stadium, and you have the fastest way there from every junction.

**A whole country.** A plain search takes {{search_ms}} on a city, and seconds on a country. **Contraction hierarchies** are shortcuts over long stretches of road, worked out ahead of time, so a search skips most junctions. Live speeds change the shortcuts, so they must be refreshed quickly.

**Weights in place of votes.** Instead of one vote each, give every source a weight from how wrong it was in the past. It uses the readings better, but it's harder to explain why a road is red.
