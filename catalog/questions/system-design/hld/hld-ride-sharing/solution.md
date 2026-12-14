## The question {#question}

Design a ride sharing service. A rider sees a price, asks for a car from where she stands, and a nearby driver accepts. She watches the car come, rides home, and pays the price she was shown. All day, drivers' phones send where they are.

{{figure: question}}

Here's one problem to keep in mind. At 18:02, Nadia and Theo ask for a ride a street apart. Two of our servers each pick Omar, the best free driver for both, and each reads him as free.

Who gets Omar, and who decides? Step 5 answers it.

## What we're building {#scope}

Ask before you design.

| You ask | They say |
|---|---|
| How many drivers and rides? | At peak {{online_drivers}} are online, and there are {{rides_per_day}} a day. |
| One city, or many? | Many cities. Those numbers are totals. Build one service, then say how it splits by region. |
| How often does a driver's phone send its position? | Every {{location_interval}}, while the driver's app is on. |
| Do we need arrival times by road? | Yes, from a routing service you can call. |
| Is the price fixed? | No. Busy places cost more, which is called surge pricing. But the rider sees the price before asking, and pays what she saw, unless she changes the destination. |
| Can a driver turn a ride down? | Yes. An offer the driver doesn't answer lapses after a short time. |
| How good is the drivers' signal? | Poor in places. Phones drop out in tunnels and parking garages, and positions must keep flowing when they come back. |

So we're building four things:

- A rider sees a price, asks, gets a nearby driver and watches the car come.
- A driver gets an offer to accept or turn down.
- The trip is tracked to the end, and charged at the price shown.
- One driver never gets two rides, nor one ride two drivers.

It must match a rider within seconds, with {{online_drivers}} online. And one busy city must never slow the others.

We're not building shared rides, rides booked for later, driver sign-up, or the payment processor, which we call.

We follow one ride all the way. Nadia stands outside the station on Quay Street at 18:02, and asks for a ride home. Lena and Omar are free nearby.

## The numbers that matter {#numbers}

Three numbers decide the design.

- {{location_qps}}: one position from every online phone, every {{location_interval}}. No database takes that, so positions need a path of their own.
- {{peak_ride_qps}}: ride requests in the busiest hour, from {{rides_per_day}}. Rides are few next to positions, so one database can take every write a ride makes.
- {{index_size}}: the newest position of every driver, at {{index_entry_bytes}} each. That fits in one machine's memory, so the search for nearby drivers runs in memory.

## Step 1: Find a driver for one rider {#one-database}

Nadia asks for a ride from the station, and someone near her has to get the offer. Start simple.

> Think first: What's the simplest way to find Nadia a driver?

Keep one database, a store that keeps data safe on disk and answers queries. It holds two tables. Each row of drivers says where a driver is now, and whether he's free. Each row of trips is one ride.

One ride server, a program that takes riders' and drivers' requests, does the rest.

{{figure: first-tables}}

Every few seconds, each driver's phone sends where it is, and the server updates his row.

```sql
-- Omar's phone, a few seconds after the last time
UPDATE drivers SET position = :here, seen_at = now()
WHERE driver_id = 'omar';
```

Before Nadia asks, her app shows her an estimate: the distance home times the price per mile now. That comes to {{price_shown}}. She taps to ask.

The server saves her trip first, as waiting. A saved trip outlives a crash: when the server starts again, it picks up every trip still waiting. Then it finds the nearest free driver in a straight line.

```sql
-- the nearest free driver to the station
SELECT driver_id FROM drivers
WHERE state = 'free'
ORDER BY distance(position, :station)
LIMIT 1;
```

A **geospatial index**, an index on the position column, lets the database find rows near a point without reading every row. The server marks the driver it finds as offered, and sends the offer to his app. For now, the one server handles one request at a time, so two requests never pick the same driver.

At the end, the fare is the miles driven, as the driver's app reports them, times the price per mile then.

This is fine for a small town. But every position is a write to the drivers table, with its index to update, and the trips wait behind those writes.

## Step 2: Take in a flood of positions {#positions-in-memory}

At our size, those position writes are the whole load. Every online phone sends one every few seconds, so that's {{location_qps}}.

> Think first: Positions arrive at {{location_qps}}. One database takes about {{db_writes}}. Where do they go?

{{fig:two-rates}} draws the three rates to scale. Ride requests barely show.

{{figure: two-rates}}

| Option | Verdict |
|---|---|
| A bigger database | Breaks: no single database takes {{location_qps}} indexed writes, all day |
| Positions split over many databases | Works at a cost: it takes {{db_count}}, with a disk write and an index update per position, for data that's old in seconds |
| Keep only each driver's newest position, in memory | Our pick |

So split the two. Trips, and each driver's state, stay in the database. Positions go to a location service, a set of servers that take in what the phones send.

Each position overwrites the driver's entry in a live index, held in memory, so it holds one entry per driver.

{{fig:live-positions}} shows why memory is enough. A day of every position would be {{location_per_day}}. The newest one per driver comes to {{index_size}}. That fits in one machine's memory, with a standby beside it: a second machine, ready to take over.

{{figure: live-positions}}

The phone doesn't wait for an answer to a position. Losing one costs nothing here, since the next comes {{location_interval}} later.

The index is **soft state**: data that, once lost, the phones rebuild within seconds. If its machine restarts empty, every phone refills it within {{location_interval}}. Trips never lived there, so nothing that matters is lost.

The server can now ask the index who is near Nadia. But to answer, the index still checks every driver.

## Step 3: Look only near the rider {#nearby-cells}

To find Nadia's nearest drivers, the index still measures the distance to every online driver.

> Think first: How do you find the drivers near Nadia without looking at every driver?

At peak, {{peak_ride_qps}} arrive. Each one measures the distance to every online driver, which comes to {{scan_checks}}.

One processor core works out about {{core_checks}}, so that keeps {{scan_cores}} busy. That fits on a few machines, so what follows is a trade, not a rescue: nearly all of that work measures drivers in other cities.

So draw squares on the map, and keep a list of the drivers in each. Each square is a **grid cell**. A position moves a driver to another square's list only when he crosses an edge.

Looking only in her square isn't enough, as {{fig:nadia-edge}} shows. She stands near its east edge. Lena is inside, a little closer in a straight line, and Omar is just over the edge.

{{figure: nadia-edge@her-square}}

Her own square finds Lena, and misses Omar. He could as easily have been the closest. So look in her square and the eight around it.

{{figure: nadia-edge@wider-look}}

| Option | Verdict |
|---|---|
| Check every driver | Works at a cost: a distance to every online driver per request, nearly all of them miles away |
| A geospatial database | Works at a cost: it answers this well, but every position is an indexed write again |
| Squares in memory, the rider's and the eight around it | Our pick |

Squares also let the index share its work. The memory fits one machine, but {{location_qps}} plus every search is a lot for one. So a few machines each hold some areas of the map. A search near the edge of an area asks both machines.

Each entry also carries the driver's state, so the search passes over drivers already busy. The ride server writes it after each change. It's only a hint, though. The database still decides who is free, as step 5 shows.

The catch is choosing a square's size, for both a busy centre and the empty edges of town. Too big holds too many drivers; too small means more squares to look in.

And the nearest driver in a straight line isn't always the nearest by road.

## Step 4: Choose by time on the road {#road-time}

Lena is closer to Nadia in a straight line, but she's across the river. {{fig:river}} shows them both.

> Think first: Lena is the closest driver in a straight line. Should she get Nadia's ride?

{{figure: river}}

No. The nearest bridge is a long way west, so Lena needs 11 minutes by road. Omar, on Nadia's side, needs 3.

A driver's **ETA**, estimated time of arrival, is what Nadia waits for. Only a routing service, one that knows the roads, can give it.

Asking routing about every driver in the nine squares would take dozens of calls per ride, nearly all wasted. So narrow cheaply first, then ask the costly question of a few. Sort the drivers in the nine squares by straight distance, and keep the closest {{eta_candidates}}. Ask routing for each one's time by road, all at once, and offer the ride to the quickest.

{{figure: whole-city-to-one}}

A driver far down the straight-line list is very rarely the quickest by road. A few is enough to step around a river or a highway. At peak, that's {{routing_qps}}, a load a routing service is built for.

Routing adds a wait, on the path that must answer within seconds. So each routing call gets at most {{routing_timeout}}, and a slower one is dropped.

A time and a distance can't be ranked together. So drivers with a time come first, quickest first, and any without one follow in straight-line order. If routing is down, the search uses straight-line order alone, and Nadia may wait a little longer.

One problem is still open. Two riders near each other may choose the same driver at the same moment.

## Step 5: Never give one driver two rides {#claim}

So far, one ride server took one request at a time. At peak, with routing calls to wait on, it can't keep up, and if it dies no ride starts. So we run several, and that brings back the problem from the start.

> Think first: Two ride servers pick Omar at the same instant. What stops both offers going out?

At 18:02, Nadia and Theo ask a street apart. Nadia's server and Theo's server each pick Omar, and each reads his row as free. If each now writes offered, both offers go out.

Reading the state and then writing it takes two steps, and the other server fits between them.

The fix is a write that checks as it writes. Omar's row is the one record of his state: free, offered or on a trip. The claim changes it only if it still says free. That's **compare-and-set**, also called a conditional write.

The claim changes two records in one transaction, a group of writes that land together or not at all. If either write finds the wrong state, the server rolls back: it undoes the whole transaction.

```sql
-- Nadia's server claims Omar for her trip
BEGIN;
UPDATE drivers SET state = 'offered', trip_id = :nadia_trip
WHERE driver_id = 'omar' AND state = 'free';
-- no row changed: Omar is taken, so roll back
UPDATE trips SET state = 'offered', driver_id = 'omar'
WHERE trip_id = :nadia_trip AND state = 'waiting';
-- no row changed: this trip has an offer already, so roll back
COMMIT;
```

The database takes the two claims in turn, as {{fig:two-servers}} shows. Nadia's lands. Theo's finds Omar offered and changes nothing, so his server tries Theo's next driver.

{{figure: two-servers}}

A request can also come twice. Say Nadia's app never gets the answer, and sends the request again to a second server. So her app gives each tap a request id, and sends the same id on every try. The trips table keeps request ids unique, so the second save fails and returns the trip the first one made.

Why check the trip too? The first server may have died, so the second must carry on with that trip. But if the first was only slow, two servers now look for a driver for one trip. The check on the trip's state lets only one claim land.

{{figure: omar-record@claim}}

| Option | Verdict |
|---|---|
| Offer to every nearby driver, first to accept wins | Works at a cost: safe with a checked write on the trip, but it interrupts every nearby driver |
| Lock Omar in the ride server's memory | Breaks: the other server can't see the lock, and it dies with the server |
| One record per driver, changed by a write that checks it first | Our pick |

Is one database enough? Each ride makes about {{writes_per_ride}}: the trip, a claim or a few, the accept, the pickup and the end, and later steps add a saved price and the charge.

At peak, {{peak_ride_qps}} come to {{ride_db_writes}}, for every city together. That's well within what one database takes.

The database keeps a replica, a copy on a second machine. A claim is confirmed only once the replica has it too, since a lagging replica that takes over could lose the last claim. If the database is down, no new ride starts, and the app says so. If no free driver is near, the search widens by a ring of squares, then says there are no cars.

After each claim, the ride server writes Omar's new state to the index. A stale hint that says free costs one failed claim. One that says busy would hide a free driver for good. So each hint ends after a short while, and a driver with no hint counts as free, which also covers an index that restarts empty.

The cost is one offer at a time, so a ride fills more slowly when drivers say no. And something must happen if Omar never answers.

## Step 6: Let an unanswered offer lapse {#offer-expiry}

Omar's phone shows the offer, but he doesn't tap. Or he taps after it ended. Or the ride server that sent it dies while it waits. Then Omar and the trip are both stuck at offered.

> Think first: The server that sent Omar the offer dies before he answers. What frees Omar and the trip?

A dead server frees no one. Omar's app can't decide either: a phone's clock can be wrong or changed, so a late tap would pass as on time.

So the offer carries its own end. The claim writes it into both records, {{offer_seconds}} on, by the database's clock. Every check against that end reads the same clock, inside the write, never a time a server passes in. An offer that ends by itself like this is a **lease**.

The claim from step 5 now also takes a driver whose offer has ended:

```sql
-- the claim, now with the offer's end
UPDATE drivers
SET state = 'offered', trip_id = :nadia_trip,
    offer_end = now() + :offer_length
WHERE driver_id = 'omar'
  AND (state = 'free'
       OR (state = 'offered' AND offer_end < now()));
```

Every answer is then one more checked write.

1. Omar taps accept. The write moves him to on a trip and the trip to driving to pickup, if the offer is still his and still open. If his app sends accept again after a lost reply, the write finds the trip already his and says yes.
2. Omar taps decline. The write puts him back to free and the trip back to waiting, and the trip notes to skip Omar. The ride server that took the decline goes on to Nadia's next driver.
3. Nobody answers. The claim above treats Omar as free once the end passes, so he can get the next ride.
4. A sweeper, a small job that runs every few seconds, finds trips at offered past their end, and trips left waiting for more than a few seconds. It puts each back to waiting, frees its driver, and hands it to a ride server.

Each of these writes touches a driver only if he still holds this trip. Otherwise the sweeper could free Omar from Nadia's lapsed offer after he'd taken Theo's, leaving him free mid-ride.

{{figure: omar-record@offer-expiry}}

{{fig:late-tap}} shows the offer's window. The sweeper hands Nadia's trip back two seconds after the end. Omar taps two seconds after that. His accept finds the offer ended and writes nothing, and his app says "this offer has ended".

{{figure: late-tap}}

The sweeper has a standby, and writes each driver it frees to the index too. If it stops for a while, lapsed trips wait longer, but no driver is held.

So for each driver who doesn't answer, Nadia waits up to {{offer_seconds}}, plus up to one sweep. Say Omar accepts in time, though. Now she wants to watch his car come.

## Step 7: Show the rider her car coming {#watch-the-car}

Nadia watches Omar's car on her map, as it comes and as she rides. So does every rider whose ride is under way: {{concurrent_trips}} at once at peak.

Each of those cars sends a point every {{location_interval}}, so {{trip_push_qps}} must reach riders' maps. The same positions must also be saved as each trip's route.

> Think first: Nadia wants to see Omar's car move on her map. How do his positions reach her phone?

Her phone could ask every second, at a cost: a request a second per rider, mostly answered with the same point. The index could send positions on, but every new job slows the search. And phones can't reach each other reliably.

Instead, every phone keeps a connection open to a location server. A small registry in memory says which server holds each phone. That's how the ride server reaches Omar with an offer, and how anything reaches Nadia.

The location service writes each position once to a **stream**: a log of messages kept in order, where each reader keeps its own place. A log here is a list that only grows at the end. The stream is split by driver, so each driver's points stay in order. A slow reader holds up nobody else.

{{figure: one-update-many-readers}}

The index is now one reader, and a trip tracker is the second. When Omar accepts, the ride server tells the tracker he is Nadia's driver. The tracker sends each of his positions on, through the server that holds her connection. After a restart, it reads the trips under way from the database.

The tracker also keeps each trip's route. Writing {{trip_push_qps}} one at a time is the load step 2 turned away. So it gathers each trip's points for a few seconds, then adds them in one batch to a route store, split by trip. After a crash, it reads the stream again from its last saved place.

It's a trade: a stream to run, and one more step before the index. A reader that falls behind shows its riders their cars a little late.

Then Omar picks Nadia up and heads for the harbour tunnel.

## Step 8: Keep going through a tunnel {#tunnel}

Omar taps that Nadia is in, and the trip moves to riding. In the harbour tunnel, his phone sends nothing for two minutes. Then it comes out with a burst of old points.

> Think first: Omar's phone comes out of the tunnel with two minutes of old points. What do the index and the route do with them?

{{figure: tunnel@quiet}}

While nothing comes, Nadia's map holds Omar's last point, and marks it as old. She sees where he was, and that it isn't now.

Until now, a lost point cost nothing. The route changes that, since a lost point is a hole in the trip's record. So the location service now answers once a point is safe in the stream. Omar's phone keeps every point that has no answer yet, and sends it again.

His phone also numbers each point, one higher than the last. In the tunnel nothing gets an answer, so the phone keeps two minutes of points. When it reconnects, it sends them all.

{{figure: tunnel@back}}

The route takes every point, in number order, so it has no gap. A point sent twice has the same number, so the route keeps it once.

The index and Nadia's map take a point only if its number is higher than the one they hold. Taking points in the order they arrive would let an old point land after a newer one, and the car would jump backwards. A number works where the phone's clock wouldn't. If someone sets that clock back, the map takes each new point for an old one, and freezes.

A phone that stays quiet for good is different. Each position doubles as a **heartbeat**, a regular message that says the phone is still there. A free driver whose phone sends nothing for {{entry_ttl}} drops out of the index, so nobody offers a ride to a dead phone. Here the index's own clock decides, since it judges silence, not order.

What we give up: for a while, the map shows where Omar was, and says so.

Omar drops Nadia at home. What does she pay?

## Step 9: Charge the price the rider saw {#quote}

Nadia saw {{price_shown}} at the station. While she rides, a concert ends nearby, and prices jump. At the end, the miles times the price per mile then comes to {{price_at_end}}.

> Think first: Nadia saw {{price_shown}}, then prices jumped during her ride. What does she pay, and how does the system know?

{{figure: busy-evening}}

Step 1's fare breaks the promise. And her phone can't send back the price it showed, since a phone can send any price it likes.

> Know first: surge pricing, from the scope, means a higher price where many riders ask and few drivers are free. A pricing service sets a price per square every few seconds. It counts the riders asking in each square, and asks the index how many free drivers are there.

So the price Nadia sees must be saved, not worked out again. Pricing saves it as a **quote**: the price, the pickup and the destination, with an end {{quote_minutes}} on. It returns the quote's id.

Her request carries the id. The ride server checks the quote is hers and not past its end, then saves the trip with it, copying the price.

{{figure: nadia-price}}

The charge at the end uses that copied price, whatever prices do during the ride. Quotes that end without a trip are deleted, so the table stays small.

A quote starts one trip only, so its id can serve as step 5's request id. A request sent again with the same quote finds the trip the first one made.

| Option | Verdict |
|---|---|
| Work out the fare at the end | Breaks: Nadia pays {{price_at_end}} after being shown {{price_shown}} |
| Show a range | Works at a cost: a weaker promise than the one asked for |
| Save the price as a quote, and charge the quote | Our pick |

The company bears the risk now: a long detour still earns only the quoted price. If Nadia changes her destination, she accepts a new quote, and the trip records it. A price never changes silently.

The trip ends, and the charge has to go through exactly once.

## Step 10: Charge once, even when the answer is lost {#charge-once}

Omar ends the trip. We ask the payment service to charge Nadia {{price_shown}}, and no answer comes.

> Think first: The charge gets no answer. Do we send it again, and how do we know Nadia pays once?

Not trying again is wrong if the charge didn't land: Nadia rode free. Trying again as a new request is wrong if it did: she pays twice.

First, the charge mustn't be forgotten. Ending the trip writes a charge still to be sent, in the same transaction as the trip's new state. So a crash can't end the trip and lose the charge.

The end is a checked write too, done only if the trip is still riding. If Omar's app sends "end trip" twice, the second writes nothing, and there's one charge.

A charge worker sends every pending charge to the payment service with an **idempotency key**: a name the payment service uses to spot a repeat. Ours is the trip's id plus an attempt number, starting at one. A repeat with a key it has seen gets the first answer back, and no new charge.

{{figure: lost-answer}}

With no answer within a few seconds, the worker sends the same charge with the same key. It waits longer before each try, so a struggling payment service isn't flooded. Whichever try landed, Nadia pays once, and the worker marks the charge sent.

A refused card is an answer, not a lost one. The worker stops and marks the charge unpaid. The trip is still done, and Omar is still paid. Nadia's app asks her for another card, and she can't book again until it's settled.

Her new card is a new attempt, so its key gets the next number. Only a clear refusal moves the number on, never a lost answer. So a retry never charges twice, and the new card never gets the old refusal back.

One delay remains: a charge may land a little after the trip ends.

So far, one system serves every city. A busy night in one reaches all the others.

## Step 11: Keep one city's rush from the others {#by-region}

A concert ends near Quay Street, and thousands ask for rides at once. Every part is shared, so riders in every other city could wait behind them. And if the database fails, every city stops at once.

> Think first: A concert ends near Quay Street. How do we keep that rush from slowing riders in other cities?

{{figure: concert-night@rush}}

One index and one database for every city do fit. The index holds {{index_size}} across its few machines, and the database takes every ride's writes. So splitting isn't about room. It keeps one city's rush, or one failure, inside that city.

Splitting drivers across machines by driver id spreads the load. But the drivers near Nadia would sit on every machine, so every search would ask every machine.

So split by region: a whole metro area, such as a city and its suburbs. Each region gets its own index, its own part of the stream, its own ride servers and its own database. That database holds the region's drivers, trips and quotes. Splitting data and work across machines by a key like this is **sharding**.

{{figure: concert-night@regions}}

A rider's position picks her region, and so does a free driver's. So Nadia's request and Omar's positions land in the same one. On a trip, a driver's positions go to the trip's region, wherever he drives.

Borders run through empty country between cities, so a claim never spans two databases. The busiest regions get more machines.

The cost: a whole region down stops its rides until it's back, and its positions come again from the phones. Every other city carries on.

## The final design {#final}

Here's the whole system. Read it from the left: the apps, the fast path for positions, which may drop one, and the careful path for rides, which never loses or repeats one.

{{figure: map}}

Three flows run through it. First, Nadia's request, from her quote to Omar's accept.

{{figure: flow-request}}

Second, one of Omar's positions, on a normal stretch of road.

{{figure: flow-position}}

Third, the end of the trip.

{{figure: flow-end}}

Here's what each part keeps.

{{figure: stores}}

The careful path holds everything that must not be lost or done twice. Trips, drivers' states, quotes and charges live in the region's database, and routes in the route store. The fast path holds positions, which the next few seconds replace.

## In the interview {#interview}

Spend your time where the interviewer will push: the split between positions and rides, the claim, and failures. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: cities, positions, the price promise, declines |
| 5 | Step 1: one database and one server |
| 10 | Steps 2 to 4: positions in memory, squares, times by road |
| 15 | Steps 5 to 8: the claim, the offer's end, watching the car, the tunnel |
| 10 | Steps 9 to 11: the quote, the charge, regions |

Don't open with arithmetic. Give the totals, then do each sum where it decides something: positions against one database, the index's memory, and ride writes against one database.

Expect a push on one of these, each answered under Go deeper:

- A stadium empties.
- An index machine dies.
- Why squares, and not another shape?
- A rider cancels while the offer is out.
- Could you match nearby riders together?
- A driver crosses into another region.
- The pricing service is down.

What each level should show:

{{levels}}

## Recap {#recap}

We followed one ride, and each moment asked for one idea.

1. One database and one server found a driver, and saved the trip first.
2. A flood of positions: keep only the newest, in memory.
3. Every driver measured: look in the rider's square and the eight around it.
4. A river: narrow by straight line, then ask for times by road.
5. Two servers, one driver: a write that checks the driver and the trip together.
6. An offer nobody answers: an end time by the database's clock, and a sweeper.
7. A car to watch: write positions once to a stream, and let each reader keep its place.
8. A tunnel: every numbered point for the route, only newer ones for the map, and quiet phones dropped.
9. A price that moves: save a quote, and charge it.
10. A lost answer: a pending charge, and the same key on every try.
11. One city's rush: split by region.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### A stadium empties {#stadium}

When a concert ends, thousands of riders and hundreds of drivers crowd into a few squares. Sorting hundreds of drivers for every request adds up.

{{figure: stadium@crowd}}

So split a crowded square into four smaller ones, again if needed, and search the small squares nearest the rider first. The closest {{eta_candidates}} still cap the routing calls.

{{figure: stadium@split}}

Pricing sees many riders and few free drivers there, so the price rises. That draws drivers in, and some riders choose to wait.

### An index machine lags or is lost {#lost-node}

A reader can fall behind the stream, say after a slow restart. Its lag, how far its place sits behind the newest position, is watched, with an alert past a few seconds. While the index lags, the search widens by a ring of squares, and the claim still decides who is free.

If an index machine is lost, its standby takes over. If that's lost too, a fresh machine fills from the phones within {{location_interval}}.

{{figure: lost-node}}

Meanwhile the search finds fewer drivers in that machine's areas, so it widens or waits a moment. No ride is lost.

### Squares, hexagons and codes for the map {#cell-shapes}

Squares are the simplest cells, but a square's corner neighbours are further away than its edge neighbours.

{{figure: cell-shapes}}

Hexagons fix that: all six neighbours are the same distance away, so a ring around the rider is close to a circle.

A **geohash** is a short code for each patch of the map, where nearby patches share the first letters. That turns "near" into a search on the start of a code, which any store can do.

A **quadtree** is a map split into four, with each busy part split into four again, so a busy centre gets small cells. Aim for a few dozen drivers in a busy cell: enough to choose from, few enough to sort fast.

### A rider cancels {#cancel}

A cancel is one more checked write on the trip: from waiting, offered or driving to pickup, to cancelled. The same transaction frees Omar, if he still holds this trip. If he taps accept at that moment, the database takes the two writes in turn, and only one lands. Once Omar is on his way, the cancel may carry a fee.

The driver can cancel too. If Omar does, or his phone stays quiet too long on the way to her, the trip goes back to waiting and the search starts again.

### Matching nearby riders together {#batch-matching}

Matching one rider at a time can be poor for everyone. The first rider may take the only good driver for the second.

**Batch matching** holds requests for a second or two, then pairs several riders with several drivers at once, for the least waiting in total. The cost is that wait on every request, and a harder search. Each pairing is still claimed with the same checked writes.

### A driver crosses into another region {#crossing-regions}

Omar drives a rider to the airport, which lies in the next region. While he's on the trip, his positions go to the trip's region, so the trip lives in one database.

When he's free again, his positions pick the new region. Moving him takes a write in each database, and the two can't land together. So he's marked gone in the old one first, then added in the new one.

Between the two he gets no offer, for a moment. The other order could leave him free in both, with two rides.

### When pricing is down {#pricing-down}

Refusing rides would cost more than a slightly wrong price. So the ride server falls back to the last price published for each square, with a cap on how far it may rise. It saves those quotes itself, and they're honoured like any other.

### Other ways and next steps {#other-ways}

Shared rides put two riders in one car: a claim adds a rider to a trip that still has a seat.

Rides booked for later wait in a table until shortly before pickup, then join the search.

Why not hold the money when she asks, and take it at the end? That works, at a cost: one more payment call while she waits for a car, and a hold to undo on every cancel. In return, a refused card shows up before the ride. The final charge still needs its key.

Drivers can fake their position for better offers. Watch for points that jump further than a car could drive.

What would we watch? The time from a request to an accept, offers that lapse, the stream's lag, and charges still pending.
