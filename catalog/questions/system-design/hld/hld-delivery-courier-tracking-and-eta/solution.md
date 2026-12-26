## The question {#question}

A delivery app shows each customer a live map and a time. The map has a dot for the courier carrying their order. The time says when they'll be at the door. Design the system behind that screen.

{{figure: question}}

We'll follow one trip the whole way. Mina orders noodles from Basil Kitchen. A courier called Ravi leaves the kitchen at 18:38 with two bags, one for a customer called Ben and one for Mina. Ben is first.

Here's a problem to keep in mind. At 18:50, Mina's screen says 18:54, and the dot hasn't moved for a minute. {{fig:still-dot}} shows three things that could be true.

{{figure: still-dot}}

All three look the same to Mina. What should her screen say, and is 18:54 still right? Step 9 says what to show, and step 11 says how we know it isn't us.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Do we choose the courier and the order of the stops? | No. Another system, dispatch, does. It tells us each courier's stops, and tells us again when they change. |
| When does tracking start and stop? | From pickup until the order is delivered. One courier may carry several orders. |
| How fresh must the map be? | {{fresh_s}} from a phone sending a position to an open screen showing it. |
| How exact must the arrival time be? | Within a couple of minutes is fine. A time that keeps changing is worse than one that's a minute off. |
| Do we work out driving routes? | No. A routing service gives a route and its time, with live traffic. It limits how many we may ask for. |
| Do we keep where a courier has been? | Yes, for {{keep_days}}. Support needs it when an order goes missing. |

So the system must do four things:

- Show a customer their own courier on a live map.
- Show an arrival time that follows the traffic and the courier's other stops.
- Say something true when a courier's phone goes quiet, and recover when it's back.
- Keep each courier's trail, the points he drove through, for support.

We're not building the map, the routes, refunds, or the part that picks a courier. Go deeper has a word on the time before pickup.

## The numbers that matter {#numbers}

These sizes are assumptions, so say them as assumptions. At dinner, {{couriers}} are on the road, and each phone reports every {{report_s}}.

That makes {{report_rate}}. It decides where positions are written, because one database can't take that many.

The routing service gives us {{routing_rate}}, so not every report can have its own route.

About a quarter of the orders have somebody watching. That's {{open_screens}}, and it decides how a move reaches a customer.

{{all-numbers}}

## Step 1: Show Mina where Ravi is {#one-table}

Mina opens the app. She wants to see the courier who has her noodles on a map, and nothing shows her that yet.

> Think first: What's the least we can build that shows Mina where Ravi is?

Two tables and a server will do. A couriers table has one row for each courier, with their newest position. An orders table says which courier carries which order.

{{figure: one-look}}

{{fig:one-look}} shows the two halves. Ravi's phone reports every {{report_s}}, and each report writes over the last one. Mina's app only reads.

Her app asks again every few seconds. Asking again and again like this is called **polling**.

Notice that Mina asks about her order, and never about Ravi. If the app could ask for any courier by id, anyone could follow any courier all day by trying ids.

The dot is as old as Ravi's last report, plus the wait until her app next asks. Each write also covers the last one, so we don't have the trail that support needs yet. Step 7 adds it.

A dot isn't an answer, though. Mina wants to know when to go to the door.

## Step 2: Tell Mina when Ravi will arrive {#arrival}

At 18:40, Ravi is 6 minutes' drive from Mina's door. But he has Ben's bag too, and Ben is first, so 18:46 would be wrong.

> Think first: Ravi is 6 minutes' drive from Mina's door. Is that the right thing to show?

No. An **ETA**, or estimated time of arrival, is the time now plus everything Ravi still has to do before he's at her door. {{fig:legs}} adds it up.

{{figure: legs}}

It's 4 minutes to Ben, 3 at Ben's door, and 5 on to Mina. That makes 12 minutes, so Mina's screen says 18:52.

Dispatch gives us Ravi's stops, in order. On each report, the server asks the routing service for a route through those stops, with a time for each drive. To that it adds the usual time at a door, which comes from past deliveries to that kind of building.

Show a clock time, 18:52, and not "12 minutes", which is wrong a minute later.

Mina's screen also says "one stop before yours", so a dot that heads the wrong way makes sense to her. That dot raises a new problem: it would lead her to Ben's door, and sit there for 3 minutes.

So near another customer's door, Mina's dot stops a couple of streets short, and her screen says "delivering another order". It moves again once Ravi has left. Ben sees the live dot, because this stop is his. Mina can still tell roughly which part of town Ben is in, and we accept that.

The price of the time is one call to the routing service for every report. Now put every courier in the city on the road.

## Step 3: Take a report from every courier {#newest-in-memory}

At dinner, reports come at {{report_rate}}. One database takes about {{db_writes}}, and the orders need it too.

> Think first: That's more writes than one database takes. How long is each position worth keeping?

{{figure: write-load}}

About {{report_s}}, until the next one replaces it. {{fig:write-load}} draws the sizes to scale, and here are three ways out.

| Option | Verdict |
|---|---|
| Split the couriers table over several databases | Works at a cost: it writes to disk, with care, a value that's out of date seconds later |
| Have the phones report half as often | Works at a cost: it only just fits, and every dot is twice as old |
| Keep each courier's newest position in memory | Our pick |

An **in-memory store**, such as Redis, keeps its data in memory and not on disk, so it's fast. One node, meaning one machine, takes about {{store_ops}}. That's plenty, and a second node holds a copy.

Ravi has one entry in it: his position, his stops, and the arrival time of each order he carries. {{fig:one-entry}} shows it as he sets off.

{{figure: one-entry@third}}

Two reports can reach us in the wrong order. So the store compares and writes in one step, and takes a position only if the phone took it later than the one it holds. The phone's clock will do for now, and step 10 replaces it.

The orders stay in the database. With a copy of Ravi's stops in his entry, a report never touches it.

We now run several location servers, the servers that take reports. A load balancer, which shares requests out among servers, may send a report to any of them. That works because none of them keeps anything itself.

The copy runs a moment behind, so if the store's node dies, the last positions are gone. Each phone puts its own back within {{report_s}}.

The writes fit now. But every report still asks for a route.

## Step 4: Stop asking for a route on every report {#keep-route}

A route for each report would be {{each_route}}. The routing service gives us {{routing_rate}}.

> Think first: What about Ravi's route really changes between two reports?

Almost nothing. The route stays the same, and only how far along it he is changes.

So keep the route in Ravi's entry, as a list of road segments. A segment is the piece of road between two junctions, and each has its time. On each report, place Ravi on his route, then add up what's still ahead.

A phone's position can be off by the width of a street. So we pick the nearest segment that fits both his route and where he last was. This is **map matching**: placing a rough position on the road it most likely belongs to.

{{figure: along-route@on-route}}

In {{fig:along-route}}, it's 18:41, and Ravi has driven 1 of the 4 minutes to Ben. He has 3 minutes left, then 3 at the door, then 5 more. That's 11 minutes, so still 18:52.

Had he sat at a red light since 18:40, Ben would still be 4 minutes away. All 12 minutes would be ahead, and the estimate would become 18:53.

We ask for a new route only when one of three things happens:

- He has left the route. Two reports in a row must say so, because one may be a bad position.
- His stops have changed.
- The route is {{route_age_min}} old.

{{figure: route-load}}

{{fig:route-load}} shows the difference. One route every {{route_age_min}} for each courier, plus a detour now and then, comes to {{kept_routes}}. That's about a quarter of what we may ask for. The rest is room for a jam that sends many couriers new ways at once.

| Option | Verdict |
|---|---|
| Route once, then count down the clock | Breaks: at a red light Ravi stands still, and the time left keeps falling |
| Route only the orders somebody is watching | Breaks: that can be {{watched_routes}}, still too many, and nobody hears about an unwatched order running late |
| Keep the route, and move Ravi along it | Our pick |

There are two costs. A better way may be missed for up to {{route_age_min}}. And a server now reads Ravi's entry, works, and writes it back. Two servers doing that at once can undo each other's work, until step 7 gives him one worker.

The kept route also keeps its old times. If the road ahead jams, Ravi's sum doesn't notice.

## Step 5: Notice a jam on the road ahead {#jam}

Ravi is at Ben's door when a lorry breaks down on Mill Bridge, on his way to Mina. From 18:45, crossing takes 4 minutes and not 1. Her screen still says 18:52, and the route may not be refreshed for {{route_age_min}}.

> Think first: Hundreds of kept routes cross that bridge. How do they all find out?

Keep the segments in the route, but not their times. The times go in one shared table, road by road, which a traffic feed refreshes every minute. Every location server holds a copy of it in memory.

Each report adds up the segments ahead with the times as they are now. So one changed row corrects every courier who still has that bridge ahead. Nobody has to look for them, and no new route is needed.

{{figure: bridge@lorry}}

{{fig:bridge}} shows Ravi's sum. He has done 1 of his 3 minutes at Ben's door, so 2 are left. The drive was 5 minutes, and with the lorry it's 8. So 18:52 becomes 18:55.

A better way may exist now, though. So there's a fourth reason to ask for a new route: the kept one has grown {{worse_by_min}} slower than when we got it. Ravi's grew by 3, so we ask. The new route goes by the harbour road.

{{figure: bridge@new-route}}

The harbour road takes 7 minutes, so 2 and 7 make 18:54.

| Option | Verdict |
|---|---|
| Ask for every route again each minute | Works at a cost: half of what we may ask for, nearly all of it for roads that didn't change |
| Look up which couriers have the bridge ahead, and route those again | Works at a cost: a second index, from road to couriers, kept right as each one moves |
| Keep the times apart, and add them up on each report | Our pick |

The cost is up to a minute of delay before we see a jam. And a big jam sends many couriers for new routes at once, so some must wait their turn.

The time is right now, and restless. Within seconds it went 18:52, 18:55, 18:54.

## Step 6: Keep the time on the screen calm {#calm}

The sums go on wandering between 18:53 and 18:55. Each one is honest. On Mina's screen the time flickers, and she stops believing it.

> Think first: The estimate wobbles by a minute from one report to the next. What should Mina's screen do?

Keep two times for each order. The estimate is worked out on every report. The shown time is what Mina sees, and it's slower to move.

The shown time changes only when the estimate has been {{show_change_min}} or more away from it for {{settle_s}} without a break. Then it moves to the estimate. Changing a value only when the change is large enough and lasts long enough is called **hysteresis**.

{{figure: two-times@shown}}

In {{fig:two-times}}, the estimate jumps to 18:55 at 18:45:04, then settles at 18:54. Both are at least {{show_change_min}} from 18:52. So at 18:45:24 the screen changes once, to 18:54. Every later estimate is within a minute of that, and nothing changes again.

Always compare the estimate with the time on the screen, not with the last estimate. Otherwise a slow drift, half a minute at a time, would never count as a change.

There's one exception. If the shown time passes and Ravi isn't there, the screen takes the estimate at once.

Averaging the last few estimates is the other common answer. It works at a cost: the time still changes often, only by less, and it's slow to admit a real jam.

The shown time is what we told Mina, so it must outlive the store. It changes rarely, so we save it with the order in the database too.

The cost: the screen can sit a minute or so from our best estimate, and real news waits {{settle_s}}.

The number is good now. But it can still get stuck behind something slow.

## Step 7: Take a report without waiting for the rest {#log}

At dinner, the routing service slows down, and each answer takes seconds. Location servers sit waiting for it, and new reports wait behind them. Every dot in the city freezes.

> Think first: A slow routing service has frozen every dot in the city. How do we stop that?

More location servers won't help, because they'd wait too. A short time limit helps a little, but each report still waits it out.

The first real fix is to stop waiting. Ask for the route in the background, and use the old one until the answer comes. The dots move again, but three gaps are left:

- The waiting work is only in a server's memory, so it dies with that server.
- Two servers can still work on two of Ravi's reports at once, and undo each other.
- Nobody keeps the trail that support needs.

One part closes all three: a **log**, such as Kafka. A log is a saved list of messages that only grows. Each reader works through it at its own speed.

{{figure: slow-route@log}}

In {{fig:slow-route}}, taking a report and using it are two separate jobs. The location server only checks who sent the report, and adds it to the log. Once the log has it on disk, the server answers the phone. The log keeps copies on several machines, so losing one loses no reports.

So the work outlives any server, and a reader that stops can start again from its last place.

The log is split into slices, and the courier's id picks the slice. So all of Ravi's reports are in one slice, in order.

One tracking worker reads that slice. It does the placing, the sums and the two times, and nobody else changes Ravi's entry. When dispatch changes his stops, that goes on the same slice, and the worker saves the new stops in his entry and in the orders database.

A second reader, the trail writer, saves every point to files. It can fall behind without slowing a dot.

The workers ask for routes in the background. If one stops before the answer comes, the next one finds the same reason to ask on Ravi's next report, and asks again.

The cost is one more system to run, and an extra hop for every report. A worker that stops leaves its couriers' dots still until another takes over, which Go deeper covers.

Ravi's worker now knows the moment he moves. Mina's app finds out only when it next asks.

## Step 8: Send each move only to who is watching {#push}

We promised a move within {{fresh_s}}. To keep that by asking, each open app must ask about once a second. That's {{poll_rate}}.

> Think first: Ravi moves every few seconds. How does Mina's screen find out in time, and who else needs to know?

{{figure: asks}}

In {{fig:asks}}, three answers in four are "nothing new", since Ravi reports only every {{report_s}}. Servers could take that load, but most of the work finds nothing.

So turn it round, and send Mina the news. Her app opens one connection to a view server, and keeps it open. The view server checks once that the order is hers. Then it joins that order's channel.

When Ravi moves, his worker publishes a new screen to the channel of each order he carries. This is **pub/sub**, short for publish and subscribe: a sender publishes to a named channel, and whoever has joined it gets the message. If nobody has joined, the message is dropped.

{{figure: channels}}

In {{fig:channels}}, Ben has put his phone away, so nobody has joined his channel. Mina's view server has joined hers, and her screen moves. Each message holds the whole screen, not just what changed:

```json
{
  "order": "mina-noodles",
  "version": 418,
  "dot": {"place": "harbour road", "seen": "18:48:56"},
  "arrives": "18:54",
  "stops_before": 0
}
```

So a lost message does no lasting harm, because the next one has everything. The version only ever goes up, and the app ignores a lower one.

Opening the app has a trap. If the view server read the screen first and joined after, a message sent in between would be missed. So it joins first, then reads the current screen from Ravi's entry, and keeps whichever has the higher version.

| Option | Verdict |
|---|---|
| Keep asking, once a second | Works at a cost: three answers in four are empty |
| Send every report to every view server | Works at a cost: each one reads the whole city for the few screens it holds, and adding servers doesn't help |
| One channel for each order, joined only while its screen is open | Our pick |

Is it fast enough? Add up every hop from Ravi's phone to Mina's screen, each so slow that only one in a hundred is slower. That comes to {{path_ms}}, inside the {{fresh_s}} we promised.

The cost is {{open_screens}}, each holding a connection. When a view server stops, its apps connect again, each after a short random wait.

A closed app has no connection. So whenever the shown time changes, the worker also hands it to the phone notification service, which can reach a closed app. An app that's open ignores the notification.

All of this runs when a report arrives. At 18:49, Ravi's reports stop.

## Step 9: Say something true when Ravi goes quiet {#quiet}

Ravi enters a stretch of the harbour road with no signal. Nothing arrives, so nothing runs, and the dot sits there without a word. This is the problem from the start.

> Think first: Ravi's reports stopped 30 seconds ago. What should happen to the dot, and what should happen to the time?

Treat them apart. The dot is a fact, so it stays where Ravi was last seen. After {{quiet_after_s}} with no news, Mina's app marks it "last seen 18:49".

The time is a forecast, and it already assumed he'd keep driving. So we stand by it for a while. His worker moves an assumed place along his route at the usual speed, and adds up the road ahead as before. A new jam still counts.

This is **dead reckoning**: working out where something should be by now from its last known place, route and speed. The assumed place is never shown. If Ravi had stopped, Mina would go to the door for a dot we made up.

After {{lost_after_min}}, we stop guessing, and the screen says "18:54 or later". After {{help_after_min}}, a person at support tries to reach the courier, and tells the customer.

{{figure: quiet-screen@lost}}

Nothing arrives to start any of this. So each worker checks once a second how long each of its couriers has been quiet. It counts from the time the log stamped on the last report, by our servers' clock. The phone's own clock may be wrong.

Mina's screen never got past "last seen". Ravi was back at 18:51:04, and 18:54 had been right all along.

Another courier, Ana, was last seen at 18:49 too, and was also due at 18:54. Her phone had died. {{fig:quiet-limits}} shows what her customer saw.

{{figure: quiet-limits}}

Why not add a minute to the time for every quiet minute? He's most likely driving, so a short gap would look like a delay.

The cost is that for up to {{lost_after_min}} we may show a time that's wrong. Shorter limits would call every lift and basement a lost courier.

At 18:51:04, Ravi's signal comes back, with two minutes of driving to tell us about.

## Step 10: Take the missed points without going back {#catch-up}

The phone sends where Ravi is now, then the points it saved. If we draw each one as it arrives, the dot jumps back two minutes and drives the harbour road again. If we throw them away, his trail has a hole just where he went quiet.

> Think first: The newest point arrives first, then two minutes of old ones. What should the dot do, and what should the trail do?

Let the phone count. It puts a **sequence number** on each point, one higher every time, and keeps the point until we answer that the log has it.

{{figure: backlog@by-number}}

In {{fig:backlog}}, point 165 was the last one through. The phone saved 166 to 195. When the signal returns it sends 196 first, so Mina's dot is right at once. The {{saved_points}} it saved follow in batches.

The two readers of the log now want different things from them:

- The tracking worker moves the dot only for a number higher than the one in Ravi's entry. The saved points are all lower than 196, so the dot stays.
- The trail writer takes every point, and files it by its number. The hole is filled.

If our answer gets lost, the phone sends a batch twice. The same number means the same point, so the trail keeps one.

The order of arrival can't tell us which point is newest, since the old ones arrived last. In step 3 we compared the phone's times, but somebody may set its clock back during the trip. The number replaces that.

The count must survive the app restarting, so it's saved on the phone. A new phone asks us where the count had got to. Ravi's phone keeps up to {{phone_keeps_h}} of points, so a longer gap loses its oldest ones.

So far, silence has meant Ravi's phone. It can also mean us.

## Step 11: Tell Ravi's silence from our own {#our-silence}

On another night, at 19:10, a bad release stops every tracking worker. At 19:14 they're back. The last report they used from each courier is {{outage_min}} old, so by step 9's rule all {{couriers}} are lost at once.

> Think first: The workers were down, and now they're back. What stops them from telling every customer that the courier is lost?

The reports never stopped. They're waiting in the log. So "nothing new from Ravi" means something only to a worker that has read everything.

How much of the log a reader still has to read is its **consumer lag**. {{fig:back-again}} shows it at 19:14: the workers have read up to 19:10. Before a worker calls anyone lost, it checks its own lag.

{{figure: back-again@behind}}

While it's more than {{behind_s}} behind, a worker does one thing: it brings each entry up to the newest report. It judges nobody, asks for no routes, and sends no screens. Otherwise {{outage_min}} of old points would run across every open map.

It also reads in big batches, and writes each courier's entry once per batch. At full speed, a read and a write for every report would be {{catch_up_ops}}, more than the store's one node takes.

{{figure: back-again@caught-up}}

Reading what waited takes {{catch_up_s}}. Then the worker does three things, in this order:

1. It starts judging silence again, by the times the log stamped. A courier called Leo was last heard from at 19:09, because his phone really had died. Only he counts as lost, and only he goes to support.
2. It publishes each order's screen once. Ravi's last report is seconds old, so his dot moves once, to where he is. Leo's customer sees "or later".
3. It asks for fresh routes at a steady pace, open screens first. Publishing told it which those are, because the channels answer with how many had joined.

The steady pace matters. After {{outage_min}}, every kept route is too old, so every courier wants a new one at once. Together they would take {{all_routes_s}} of everything we may ask for. Until his turn comes, a courier keeps his old route, with the times as they are now.

Now the three reasons from the start can be told apart, as {{fig:who-is-quiet}} shows.

{{figure: who-is-quiet@told-apart}}

At a red light, reports still come, from the same place. With no signal, the worker has read everything, and there's nothing from Ravi. If our workers stopped, there's plenty still to read.

The screens do stand still while we're down. Each app marks its dot "last seen 19:10", and after {{lost_after_min}} with no message it says by itself that the time may be out of date. A courier who really is lost goes unnoticed a little longer.

Lag has a blind spot, too. If reports can't reach the log at all, the workers have read everything, and many couriers seem to go quiet together. Go deeper has a check for that.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is one report, on a normal stretch of road.

{{figure: flow-report}}

The second is Mina opening the app.

{{figure: flow-open}}

When the order is delivered, the view server closes the connection, so nobody can follow Ravi home.

{{figure: stores}}

{{fig:stores}} lists what each part keeps. The trail is the only big one. Assume {{avg_couriers}} on the road, averaged over a day. Then we keep {{trail_bytes}} of points, which is little for file storage.

The files are kept by day, courier and hour. When an order goes missing, support finds its courier and its times in the orders database, then opens that courier's files for those hours. Old days are deleted whole.

## In the interview {#interview}

Spend your time where the interviewer will push: what a time is made of, how it reaches the screen, and what silence means. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how fresh, how exact, who picks the stops, and the sizes |
| 9 | Steps 1 to 3: a row per courier, the other stop, the newest position in memory |
| 11 | Steps 4 to 6: keep the route, notice a jam, calm the time |
| 9 | Steps 7 and 8: the log, and a channel per order |
| 11 | Steps 9 to 11: a quiet courier, the saved points, our own outage |

Don't open with arithmetic. Only two rates break anything here, the writes and the routes.

Expect a push on one of these. Each has an answer under Go deeper.

- What if the phone itself doesn't know where it is?
- How do you know the arrival times are any good?
- What if the routing service stops?
- A worker stops, or the store comes back empty. What then?
- A whole district goes quiet. Is it them or us?

What each level should show:

{{levels}}

## Recap {#recap}

Each step fixed one way for Mina's screen to be wrong or late.

1. A dot: one row per courier, asked for by order.
2. A time: every drive and every stop before her door.
3. Too many writes: keep only the newest position, in memory.
4. Too many routes: keep the route, and move Ravi along it.
5. A jam: keep the road times apart from the routes.
6. A restless time: show only a change that is large and lasts.
7. A slow part freezing the rest: a log between taking a report and using it.
8. A move that must arrive in time: one channel per order.
9. A quiet courier: hold the dot, stand by the time for a while, then say we don't know.
10. Points that arrive late: compare the phone's own count.
11. Our own outage: check that we've read everything before calling anyone lost.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### When the phone doesn't know where it is {#no-fix}

On the harbour road, Ravi's phone knew where it was and couldn't tell us. In a tunnel, or between tall buildings, it's the other way round. The phone can still talk, but its position is missing or badly off.

{{figure: bad-points@dropped}}

Each position comes with how sure the phone is. We drop a point the phone says is only good to a few hundred metres. We also drop one that would need an impossible speed, as {{fig:bad-points}} shows. The trail keeps both, marked as unused.

A phone with no position still reports: "I'm here, but I can't place myself". That isn't silence, so support isn't called. The dot is marked as old and the time goes on as in step 9, but we know the phone is alive.

### Are our arrival times any good? {#check-times}

Every shown time is a claim we can check. When Ravi reaches Mina's door, compare that moment with what her screen said, at each point along the way. Group the gaps by how far ahead we spoke.

{{figure: how-wrong}}

{{fig:how-wrong}} uses made-up sample trips. A time given long before is off by more, and more often late than early. Late is worse, since the food is cold and Mina has been waiting at the door.

If one kind of building is always late, its door time is too short, so correct it from its own deliveries. If the spread is wide everywhere, show a range such as 18:50 to 19:00 while the courier is far off.

Try each change on past trips first, using the trail and the shown times.

### Before Ravi picks up {#before-pickup}

Before pickup, the time has an extra unknown: the food. The order leaves the kitchen at the later of two moments, when the food is ready and when Ravi gets there.

So work out both, take the later, and add the drives and doors as in step 2. Use that kitchen's usual cooking time until it marks the order ready.

The map stays hidden until pickup, since the courier may still be finishing somebody else's order.

### A van with a hundred parcels {#parcels}

A parcel van has many more stops. A minute gained or lost at each door adds up, so nobody can promise a minute for stop 80.

{{figure: van-window}}

Show a window, and narrow it as stops are done, as in {{fig:van-window}}. The live map opens only for the last few stops, which also hides the doors of everyone before.

### The routing service stops {#routing-stops}

Couriers who stay on their routes barely notice, because the routes are in their entries and the road times still change. If the traffic feed stops too, use the usual times for that hour of the week.

A courier who leaves his route has no new one to follow. We estimate from the straight distance to each stop and the city's usual speed, and the screen says "about 18:54".

When the service returns, ask at a steady pace, as in step 11, starting with the couriers who left their route.

### A worker stops, or the store comes back empty {#something-stops}

Each worker tells the log "still here" every few seconds. After {{notice_s}} without that, the log hands its slices to another worker, as {{fig:takeover}} shows. That worker reads the couriers' entries, then reads on from the last saved place. In all, those couriers are without a worker for about {{takeover_s}}.

{{figure: takeover}}

The old worker may only have been frozen. When it wakes, it would write old positions over new ones. So each takeover has a number, one higher every time, called a **fencing token**.

The store refuses a write with a lower number than it has seen, and view servers ignore a screen with one. The orders database keeps the number beside the stops and the shown time, and refuses a lower one too.

That number also comes first in every screen's version. A version is really two numbers: the takeover, then a count. The takeover number is kept with the log, not in the store.

So say the store's node and its copy both die, and the store comes back empty. The workers take a new takeover number and start their counts from one. Every new screen still beats the old ones, and no open app is stuck.

The entries must come back too, and not only for couriers whose next report arrives. A courier who is quiet just then sends none, and he's the one we must not forget. So each worker first asks the orders database for every courier with an order on its way, and makes his entry again with his stops and shown times.

Next it reads the last {{reread_min}} of its slices again, which takes {{reread_s}}. That gives each courier his last point, and the time the log stamped on it. If there's no point in there, he has been quiet for longer than any of our limits. His last point comes from the trail files, and he goes to support.

Only then does the worker judge silence, send screens and ask for routes, just as in step 11. Until then, open apps keep the screen they have, and mark it as old by themselves.

The channels can stop as well. When a spare takes over, it knows of no one who had joined. So each view server joins its channels again, then reads every open screen from the store, just as when an app opens.

### A whole district goes quiet {#many-quiet}

One quiet courier is a phone. Hundreds in one minute are something else: a phone network has failed, or reports can't reach our log.

{{figure: quiet-share}}

So compare the share of couriers who went quiet in the last minute with a normal minute, by district and by phone network. {{fig:quiet-share}} has made-up sample figures. If one district stands out, send one alert to our engineers, and not hundreds of calls to support. If every district does, the fault is probably ours.

When the network returns, every phone has points to send. Each sends its newest point at once, waits a short random time, and then sends the rest in batches. So the dots come right first, and the trail follows.

### Other ways, and ten times the couriers {#other-ways}

For a small service, polling is a fair choice. There are no connections to look after.

A courier who stands still can report less often, to save battery. His phone must tell us, or step 9 would call him quiet.

A channel for each courier would mean fewer messages than one for each order. But then everyone Ravi carries for gets the same message, and Mina would get the live dot at Ben's door.

At ten times the couriers, give each city its own log, store and workers. A bad release or a full store then stops one city, and the rest go on.
