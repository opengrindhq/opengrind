## The question {#question}

A company runs charging stations for electric cars all over a country. A driver opens the app, finds a station with a free stall, plugs in, and pays for the energy taken. The company's operators repair the stalls that break. Design the backend.

{{figure: question}}

We'll follow one driver, Meera, through one charge.

{{figure: trip}}

It looks simple. But this morning her stall, Stall 7, loses its mobile signal twice: once while the car is charging, and once as she unplugs. Only the stall knows what happened, and we hear about it late, twice or not at all.

Keep one question in mind: how can her bill still be exactly $10.00? Steps 8 to 10 answer it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How large is the network? | {{stations}} across the country, with about ten stalls each. |
| How often does a stall report? | Every {{report_every}}: its status, its power and its meter. It also reports at once when its status changes. |
| If a stall loses its signal during a charge, does the charge stop? | No. The car keeps charging, and the driver should still pay the right amount. |
| Can a stall store anything itself? | Yes. It has a small computer, and storage that survives a power cut. |
| Can a driver reserve a stall? | Not in this version. But the station we suggest should very likely have one free when they arrive. |
| What does a driver pay, and when? | A fixed price per kWh, shown before they start, charged to a saved card once the charge has ended. |
| What do operators need? | To see which stalls can't be used, and what to repair. |

A kWh, or kilowatt-hour, is the unit that energy is sold in.

So the system must do four things.

- Find nearby stations with a stall that should be free when the driver arrives.
- Start and stop a charge from the phone.
- Bill each charge once, for the energy taken, and never bill one that didn't happen.
- Show operators which stalls are offline, and why.

A stall that goes silent leaves the search results within {{quiet_after}}. If we can't know the exact energy, we bill too little, never too much.

We're not building reservations, routes and drive times (a maps service gives us those), or the sharing of a station's power between its cars.

## The numbers that matter {#numbers}

Two rates shape the design. {{fig:load}} draws them to scale.

{{figure: load@streams}}

The network has {{stalls}}, and each one sends a reading every {{report_every}}. That's {{readings_rate}}, all day and all night. Each one replaces the reading before it, so they don't belong in the main database.

New charges are the other kind. At the busiest time there are only {{peak_sessions}}. One ordinary database holds every charge and every bill, so we can use its transactions wherever money is involved.

So most messages are worth nothing a few seconds later, and a few are worth money. The design treats the two kinds differently throughout.

{{all-numbers}}

## Step 1: Find the stations near a driver {#nearby}

At 9:58 Meera's battery is low. She opens the app and asks for a charger near her.

> Think first: We have {{stations}} in a table. How does a search find the ones near Meera without reading them all?

One server and one database are enough to begin. The database has a row for each station: its name and its place.

The plain way is to measure the distance to every station. At {{peak_searches}}, that's {{scan_checks}}. A few machines could do it. But nearly all of that work is for stations hours away.

An index helps a database find rows without reading them all. An index on latitude alone isn't enough, as it returns a strip right across the country.

So lay a grid over the map, with cells a few tens of kilometres across. Work out each station's cell once, and save it in an indexed column. The usual way to name the cells is a **geohash**, a short text code for a cell of the map.

{{figure: cells}}

Meera is in the cell `u0mk`. In {{fig:cells}}, Harbour is her closest station, but it's just over the edge, in `u0ms`. A search of her own cell would miss it. So every search reads her cell and the eight around it.

```sql
SELECT id, name, lat, lng
FROM stations
WHERE cell IN ('u0mj', 'u0mm', 'u0mt',
               'u0mh', 'u0mk', 'u0ms',
               'u0m5', 'u0m7', 'u0me');
```

The search service works out the real distance to the few it gets, and returns the closest ten. In empty country, where nine cells hold too few, it also reads the sixteen cells around those.

The cost is small: a search reads nine cells, not one. But so far it only finds stations. It doesn't know if any stall there is free.

## Step 2: Hear from every stall {#connect}

Meera needs a free stall, and only the stall knows if a car is plugged into it.

> Think first: The stall sits on a mobile network. How do we learn its status, and how could we send it a Start later?

A stall is a small computer with a plug, a meter and a mobile connection. We might try to ask each one in turn. But like your phone, a device on a mobile network has no public address. We can't call it.

{{figure: dial-in}}

It can call us. When a stall switches on, it opens a connection to one of our servers. It proves who it is with a certificate, a file that works like an ID card. Then it keeps the connection open, as {{fig:dial-in}} shows. A **WebSocket** is such a connection: it stays open, and either side can send on it at any time.

| Option | Verdict |
|---|---|
| Our server asks each stall in turn | Breaks: a stall on a mobile network has no address we can call |
| The stall sends a new web request for each reading | Works at a cost: we can only answer, so a Start waits for the stall's next request |
| The stall opens one connection and keeps it open | Our pick |

The servers that hold these connections are our gateways. A stall sends its status, its power and its meter every {{report_every}}, and at once when a car plugs in or leaves.

When a stall connects, its gateway writes its own name on that stall's row in the database. Later, that's how we find the stall. For now, the gateway writes every reading to the same row.

One machine could hold all of these connections. But then one crash would silence the whole country. So we put at most {{gateway_max}} on each. That needs ten. We run {{gateways}}, so one can crash while another restarts, and the rest are still within the limit.

Now all {{stalls}} can talk to us. But every reading is a write to the database.

## Step 3: Keep up with the readings {#readings}

One database takes about {{db_writes}}. The stalls send {{readings_rate}}. It can't keep up.

{{figure: load@database}}

> Think first: One database takes {{db_writes}}, and {{readings_rate}} arrive. Which of them do we need to keep, and where?

Read replicas, copies of the database that answer reads, don't help. Every reading would still be written on every copy.

Look at what a reading is for instead. Search wants to know how a stall is now. Nobody on our list asks how it was an hour ago. So keep only the latest one.

Put it in an **in-memory store**, such as Redis: a database that keeps its data in memory. It's fast, because a write never waits for a disk. Ours is the live store. It has one entry for each stall, and the gateway overwrites that entry with each reading.

{{figure: live-entry}}

In {{fig:live-entry}}, Stall 7 goes from free to charging, and its entry never grows. All {{stalls}} fit in the memory of one small machine.

| Option | Verdict |
|---|---|
| Split the stall table over several databases | Works at a cost: a disk write for each value, though it lives only {{report_every}} |
| Write only when the status changes | Works at a cost: power and meter change in every reading of a charge |
| Keep only the latest reading, in memory | Our pick |

The main database keeps what rarely changes: stations, stalls, prices, and which gateway holds each stall. Each search server copies the stations into its own memory every few minutes. So {{peak_searches}} hardly touch the database.

A search now takes the closest {{search_takes}} rather than ten, because some will be full. It reads their stalls from the live store in one call, and shows the closest ten that have a free one.

A station's entries sit side by side, so a search reads each station once. That's still {{live_reads}}, three times the writes. So the live store has copies on other machines, updated as it changes, and searches read those.

The cost is that memory forgets. If the live store restarts, it's empty. One of its copies then takes over. And if they're all lost, every stall that can reach us fills its own entry again within {{report_every}}.

The live store keeps the last thing each stall said. But what if a stall can't speak?

## Step 4: Notice a stall that goes quiet {#silent}

At 9:54, Stall 2 at Harbour loses power. The last thing it said was "free". At 9:58, Meera's search still counts it as free.

> Think first: Stall 2 lost power four minutes ago, and its entry still says "free". How can search know better?

We could wait for its connection to close. But a stall that loses power never says goodbye, and our end of the connection can look open for many minutes.

What we can notice is the silence. A stall sends a reading every {{report_every}}, so each one also says "I'm still here". A message sent regularly to show that the sender is still there is a **heartbeat**.

So the gateway stamps every reading with the time it arrived, by our clock, as a stall's own clock may be wrong. If we last heard a stall more than {{quiet_after}} ago, it's offline, whatever its entry says, and search doesn't offer it.

{{figure: last-heard}}

{{fig:last-heard}} shows Stall 2. Its last reading came at 9:54:00. From 9:54:30 it's offline, so Meera's search at 9:58 leaves it out.

Why {{quiet_after}}? It's six readings missed in a row. One or two go missing whenever a mobile signal dips, so a shorter wait would make good stalls blink in and out of the map. A longer one sends more drivers to dead stalls.

Offline means only that we can't hear the stall. It may still be charging a car. That matters in step 9.

The cost: for up to {{quiet_after}}, a dead stall still looks free. And a working stall with no signal is hidden. That's right for now, as a phone couldn't start it anyway.

So Meera sees what's free at 9:58. But she'll arrive a quarter of an hour later.

## Step 5: Suggest a stall that will still be free {#arrive}

Harbour has one free stall and is the closest, so the app would send Meera there. But it has just sent two other drivers to the same stall.

> Think first: Harbour is closest and has one free stall, right now. Is that where we send Meera?

Fresher readings can't help. The stall really is free now, and a driver we sent will take it in ten minutes. But we know something the stall doesn't: who is on the way.

When a driver picks a station and taps Navigate for directions, a new part, the trip service, saves a trip in the live store. It holds the driver, the station and the time they're due. Search then works out the stalls left on arrival: the free stalls now, less the drivers due before her. Stations with at least one left go first, closest first.

{{figure: on-the-way}}

{{fig:on-the-way}} works it out. Harbour has one free stall and two drivers due before Meera, so none is left for her. Mill Road has four free and one driver due, so three are left. So it goes first, though it's five minutes further.

| Option | Verdict |
|---|---|
| Rank by distance, and show what's free now | Breaks: every driver nearby is sent to the same last stall |
| Reserve a stall for each driver on the way | Works at a cost: a stall stands empty for the whole drive |
| Count the drivers already on the way | Our pick |

While she drives, the app asks again every minute. That also saves her trip again, so trips come back by themselves if the live store restarts. If Mill Road fills up, the app says so, and suggests another station on the way.

When a driver starts a charge, their trip is deleted. Otherwise they'd count twice, once on the way and once at a stall. Any other trip is dropped ten minutes after it was due, for drivers who change their plans.

The cost: this is an estimate, not a promise. We don't see drivers who come without the app.

This time it holds. Meera reaches Mill Road at 10:15 and plugs into Stall 7. Now it has to start.

## Step 6: Start the charge from the phone {#start}

Meera taps Start on her phone. But the power is switched on by the stall, not by us. She must never pay for a charge that didn't begin.

> Think first: Meera taps Start. When is it true that her charge has begun?

Not when we save her request, because the stall may never get it. Not when we've sent it on, because the cable may be loose. It's true when the stall says so.

So each charge gets a row in the main database, a session, that is always in one named state. A **state machine** is a short list of states, and the moves allowed between them.

{{figure: session-states@start}}

Meera's tap only makes the session "starting". The stall's own word makes it "charging". {{fig:start-flow}} shows how that word reaches us.

A new part, the session service, looks after these rows. At {{peak_sessions}}, one database holds them easily.

{{figure: start-flow}}

Meera's phone asks for the session's state every second, until it changes. But any of these messages can be lost, so both sides need a rule for silence.

If we hear nothing from the stall for {{start_wait}}, the session moves to "failed". The app tells Meera that it didn't start and costs nothing. The session service looks for such rows every second, by the database's clock. So even a crash can't leave a session stuck in "starting".

The stall needs our answer, so it sends "started" again every few seconds until one comes. If none has come after {{start_wait}}, it switches off again. Once it has the answer, it keeps charging, signal or not.

{{figure: start-cut}}

In {{fig:start-cut}}, the stall switches on two seconds after the tap, and its signal goes at once. We give up first, and tell Meera. Two seconds later the stall gives up too, and switches off. Half a kWh has flowed, and that's on us.

Sometimes "started" reaches us, and only our "go on" is lost. Then the session already says "charging" when the stall switches off. So the stall saves why it stopped, and tells us once it can. That moves the session to "failed" too, with no bill, and the app says so.

What if "started" reaches us just as we're giving up? Both moves out of "starting" are one conditional update, "set the state if it's still starting". Only one of them can win. If "failed" won, we answer the stall "stop".

The cost is a short wait for Meera, and now and then a little free energy.

This morning the start works. But the answer to Meera's tap never reaches her phone.

## Step 7: Make two taps one session {#one-start}

Meera's phone hears nothing, so it sends Start again. A minute later another driver, Leo, stands at Stall 1 and types a 7 by mistake.

> Think first: Meera's phone sends Start twice, because the first answer was lost. How do we end up with one session?

We could look for an open session first, and insert one if there's none. But two requests can both look before either one inserts. The check and the insert have to be one step, and a database can do that.

At the first tap, Meera's phone makes up a random id for the session. We'll call it `s-41`. It sends that same id with every retry. An id sent with a request, so that a repeat of it changes nothing, is an **idempotency key**.

```sql
CREATE TABLE sessions (
  id       TEXT PRIMARY KEY,     -- made up by the phone
  stall_id INT  NOT NULL,
  driver   TEXT NOT NULL,
  state    TEXT NOT NULL
);

-- at most one open session on a stall
CREATE UNIQUE INDEX one_open_session ON sessions (stall_id)
  WHERE state IN ('starting', 'charging');
```

{{fig:two-taps}} shows the table's two rules at work.

{{figure: two-taps}}

- The primary key, the column that can't hold the same value twice, stops the retry. The second insert finds `s-41` already there, so the session service returns that session.
- The unique index stops Leo. His request has its own id, so the first rule lets it through. But Stall 7 already has an open session, one that's starting or charging, so his insert is refused. He reads "Stall 7 is in use".

If Meera's app was closed, and comes back with a new id, the second rule refuses that insert too. But the open session's driver is Meera, so she gets it back instead of an error. And if the same start reaches the stall twice, the second one changes nothing.

There's one hole left. If Leo had typed 7 before Meera tapped, the session would be his, and he'd pay for the energy in her car. So the stall shows a new four-digit code each time a car plugs in, and the app asks for it. Leo can't see Stall 7's screen.

The cost: a session that never closes would block its stall for good. So every open session needs a way to end. First, though, we need to know how much energy it takes.

## Step 8: Bill the right energy when readings go missing {#meter}

At 10:20 Stall 7's signal drops. It comes back at 10:23. The car kept charging, and those three minutes of readings never reached us.

> Think first: Three minutes of readings are lost. How can Meera's bill still be right?

It depends on what the stall sends. Suppose each reading held only the energy of its own five seconds, and we added them up. By 10:20 we'd have 5 kWh. Then nothing for three minutes, and those 3 kWh are gone. A reading that came twice would make the bill too big.

So never add up small amounts. A stall has a meter, like the one in a house, that counts up and never goes back. Have it send the total. A total that only goes up, sent whole each time, is a **cumulative counter**.

{{figure: meter-gap}}

In {{fig:meter-gap}}, we hear 4215 at 10:20, and 4218 at 10:23. The missing 3 kWh are inside the second number. Losing a reading costs nothing, because the next one already includes it. Hearing one twice does no harm either.

The energy is then one subtraction: the meter at the end, less the meter at the start. So a bill needs only two readings. The ones between are for Meera's phone, which shows the charge as it grows. While the signal is gone, it shows the last number, and how old it is.

The cost is that everything rests on the first and the last reading. A bad one gives a bad bill. So before billing, we check that the energy isn't negative, and isn't more than the stall gives at full power in that time. A bill that fails waits for a person to look at it.

The first reading came with "started". The last one exists only when she unplugs. What if the signal is down then?

## Step 9: Learn that a charge ended, however late {#stop}

The signal drops again at 10:38. At 10:40 Meera taps Stop.

> Think first: Meera unplugs while Stall 7 has no signal. How do we find out, and when?

Her Stop goes the way her Start did: phone, session service, gateway, stall. Most days it arrives. Today it can't. The app says "Stall 7 can't hear us. Press Stop on the stall." She does, and drives off with 4235 on the meter. Either way, only the stall ends a charge, because only the stall knows that it ended.

Why not end the session ourselves, as soon as the stall goes offline? Because offline isn't stopped. At 10:20 the stall went quiet too, and the car charged on. She'd have had 20 of her 25 kWh for free.

A lost reading costs nothing, but a lost stop is a lost bill. So the stall treats a stop differently.

{{figure: late-stop}}

1. At 10:40 the stall saves a stop record on its own storage: the session, both meter readings and both times.
2. It sends the record. With no signal, nothing arrives. It tries again every few seconds.
3. At 10:52 the signal is back, and the record reaches us.
4. The session service moves the session to "ended", with 4235 as the last reading.
5. It answers only when that is saved, on the main database and on the copy that takes over if it fails. The stall stops sending.

If our answer is lost, the stall sends the record again. We find the session already ended, change nothing, and answer again. This is **at-least-once delivery**: a message is sent until it's answered. As long as the stall survives, the record arrives, and sometimes it arrives twice.

A stop record also says why the stall stopped. If it got no answer to its "started" (step 6), the session becomes "failed", not "ended". A record for a session that has already failed is answered too. Neither makes a bill.

{{figure: session-states@stop}}

What if the stall itself loses power in the middle of a charge? It saves its meter reading every few seconds. When it wakes, it writes the stop record from the last one.

And what if a truck destroys it? The session must still end. The live store has the last reading, but only in memory. So once every {{save_every}}, the session service copies the meter reading of each open session to its row. That's {{meter_saves}}, which the database takes easily.

When a stall has been silent for {{close_after}}, a check ends its open session on that saved reading. It does the same when a stall has been talking to us for some minutes and doesn't know the session, because it was replaced.

For Meera, the saved reading would be 4233, from when the signal dropped at 10:38. The 2 kWh after that never reached us. We'd bill 23 kWh, not 25: too little, never too much. That bill stands.

So the cost is a late bill, and now and then a small one. Meera's is twelve minutes late, and right: 4235 less 4210 is 25 kWh. The record came twice, though. The bill must not.

## Step 10: Charge the card once {#bill}

We ask the card provider, the company that charges cards for us, for $10.00. The call times out. Did it charge Meera, or not? We can't tell.

> Think first: Our call to the card provider timed out. It may or may not have charged Meera. What now?

If we ask again and the first call went through, she pays twice. If we don't, and it was lost, nobody pays. So we make asking again safe.

First, there must be exactly one bill to ask about. The transaction that moves the session to "ended" also inserts its bill row. A transaction is a group of changes that all happen or none do. So there's never an ended session without a bill.

Saving the work to do next in the same transaction as the change that caused it is a **transactional outbox**. Billing workers read the unpaid bills and charge them. A card call can take a second, so each worker claims several bills and makes many calls at once. A claim runs out after a minute, so another worker picks up a crashed one's bills.

{{figure: charge-once}}

Second, the worker sends an idempotency key with each request, as the phone did in step 7. It's the session's id and the number of the attempt, `s-41-1`. Card providers charge once for a key, and answer a repeat with the first result.

So in {{fig:charge-once}}, the worker sends the same request again, with the same key. It does that after a timeout, and after a crash, until it gets a clear yes or no. A yes marks the bill paid.

A no, such as an expired card, leaves the bill open, and the app asks for another card. The old key would only repeat the no. So the bill's row counts one attempt more, and the new card goes out with `s-41-2`. Only a clear no does that, never a timeout.

{{figure: session-states@bill}}

| Option | Verdict |
|---|---|
| Call the provider as soon as the stop record arrives | Breaks: after a crash, we can't tell if we called |
| Save the session, then send a message to a billing service | Breaks: a crash between the two leaves a charge that's never billed |
| A bill row in the same transaction, and a key for each attempt | Our pick |

The receipt now comes a few seconds after the stop. And "once" depends on the provider, which remembers a key only for a limited time, often a day. If a bill is still unclear near the end of that time, the worker looks the payment up instead of asking again.

Meera has her receipt, for $10.00. But Ines, who runs the network's repairs, still has a dead stall at Harbour, and nobody has told her.

## Step 11: Tell operators what to repair {#faults}

At 11:00 a mobile mast, a tower that carries the phone signal, fails near Mill Road, and three whole stations go quiet. Ines now sees 31 offline stalls. Only one of them, Stall 2 at Harbour, needs a repair van.

> Think first: 31 stalls are offline this morning. How does Ines know where to send the van?

An alert for each stall would bury the one that matters under 30 that will come back by themselves. So look at who went quiet together.

{{figure: quiet-stalls}}

At Harbour, one stall of ten is quiet, so the fault is its own. At Mill Road, Quay and Park Lane, all 30 are quiet, on one mobile network in one area. Thirty stalls don't break in the same minute. One mast does.

A set of things that fail together, because they depend on one part, is a **failure domain**. A station's stalls share a power feed, a mast's stalls a signal, and a gateway's stalls a server.

So we add a fault check, a small service that does this every few seconds.

1. It goes down the database's list of stalls, and looks each one up in the live store. A stall with an old entry, or none at all, is offline. For a stall with no entry, it counts from when it first found none.
2. It groups the offline stalls by station, by mobile network and area, and by gateway.
3. When most of a group's stalls are offline, it raises one alert for the group. If a whole area is quiet, its stations don't get alerts of their own.
4. Every other offline stall gets an alert of its own.

If the live store itself is down, every stall looks quiet. So the check stops until the store has been back for {{quiet_after}}, and the stalls have filled it.

Ines gets two alerts, not 31. One says "Stall 2 at Harbour". The other says "one mobile network is down around Mill Road".

Sometimes the quiet stalls are all over the country, and all their rows name Gateway 3. Had it crashed, they'd have moved to another gateway within half a minute. So it's up, but stuck: it answers its stalls, and passes nothing on.

Here the check doesn't wait for anyone. It restarts Gateway 3, never two gateways at once, and tells our own engineers. The stalls connect elsewhere, and send any stop record again.

Search hides a stall after {{quiet_after}}, but Ines is told only after {{alert_after}}. Most dropped signals come back by themselves before that.

The cost: each stall's row must say what it depends on: its station, its mobile network, its area and its last gateway. And a group's alert can hide a stall that broke at the same moment. So when the group comes back, any stall that is still quiet gets its own alert.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Readings go into the live store, where a lost one doesn't matter. Charges and bills go into the main database, where nothing may be lost.

The first flow gets Meera to a stall.

{{figure: flow-find}}

The second runs her charge, on a day when the signal holds.

{{figure: flow-charge}}

{{fig:stores}} shows what's kept where. The live store holds only what the stalls and phones will tell us again.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: silent stalls, the start, the late stop and the bill. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how many stalls, how often they report, what happens without a signal |
| 8 | Steps 1 and 2: stations near a driver, and stalls that call in |
| 10 | Steps 3 to 5: the latest readings, silent stalls, drivers on the way |
| 17 | Steps 6 to 10: the start, two taps, the meter, the late stop, the bill |
| 5 | Step 11: what operators see |

Say early that there are two kinds of message here. A reading may be lost. The stall's word that a charge started or stopped may not.

Expect a push on one of these. Each is answered under Go deeper.

- A gateway crashes. How long are its stalls missing from the map?
- A stall says it's free, but it won't charge anyone. Who notices?
- What if the driver's card can't pay?
- Operators want last month's readings. What changes?
- How do you know the bills are right?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one charge, and added a part wherever Meera got stuck. Nearly every time, the stall knew something and we didn't.

1. Stations near her: a grid over the map, and nine cells to read.
2. Which stalls are free: they call in, and keep the line open.
3. Too many readings: keep only the latest, in memory.
4. A dead stall that says "free": check when we last heard it.
5. Free now, taken later: count the drivers on the way.
6. A start with no answer: only the stall's word counts.
7. Two taps: two unique rules in the table.
8. Lost readings: send the meter's total.
9. A stop we never heard: the stall sends it until we answer.
10. A charge that may have gone through: one bill row, one key for each attempt.
11. Many quiet stalls: ask what they have in common.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### When a gateway crashes {#our-side}

Say Gateway 3 crashes at 13:00:00. It held {{gateway_lost}}, spread over the whole country. None of them is broken.

A gateway answers every reading. When a stall gets no answer within {{ping_wait}}, it drops the connection and opens a new one. A load balancer, a server that shares out new connections, picks a gateway that's up.

If all of them did that at once, the gateways left would have thousands of certificates to check in one second. So each stall first waits a random time of up to {{reconnect_spread}}. That spreads them out, to {{reconnect_rate}}.

{{figure: reconnect}}

Add it up along {{fig:reconnect}}. The next reading goes out at most {{report_every}} after the last one we heard. The stall waits {{ping_wait}} for its answer, and then up to {{reconnect_spread}} more. That's {{back_after}} at worst, of the {{quiet_after}} we allow.

The rest is for connecting and sending a new reading, so most are back before search hides them.

After the crash each gateway holds {{gateway_after}}, still under our limit. We also update gateways one at a time, for the same reason. Charges don't notice any of this: the stalls charge on, and send any stop record again.

If the live store and its copies are all down, search shows the stations near her without a number of free stalls, and says so.

### A stall that says free but won't charge {#says-free}

A heartbeat shows that a stall talks, not that it works. A plug can be broken while the computer beside it is fine.

Drivers find that out for us. When three starts in a row fail on one stall, by different drivers, we mark the stall as suspect. Search stops offering it, and Ines gets an alert. They must be different drivers, because one faulty car can fail three times on a good stall. One start that works clears the mark.

Someone can also park in the bay without charging. No reading shows that, so drivers can report it.

### Making sure the card can pay {#hold}

A driver can take $10.00 of energy and then turn out to have an empty card. So before the start is sent, we ask the card provider to set aside an amount, such as $50. This is called a hold. No money moves yet.

If the hold is refused, the stall never starts. If it's accepted, the final charge takes what was used and frees the rest. A failed start frees it all. The hold has its own key, made from the session's id, so a repeat holds the money once.

A charge can still be refused at the end, say because the card expired in between. The bill stays open, the app asks for another card, and that driver can't start a new charge until it's paid.

### Keeping old readings {#keep-readings}

Say Ines also wants each stall's power over the last month, to find the slow ones. The live store keeps only the latest.

We could have the gateway write each reading twice. But then a slow history store would hold up the gateway, and the live store with it. So the gateway puts each reading on a **log**, such as Kafka: a list of messages on disk that only grows. Several readers can follow it, each at its own pace.

{{figure: two-readers}}

One reader keeps the live store up to date. The other collects thousands of readings, and writes them to files in one go. A day of them is {{history_day}}, which is cheap as files.

There's a new risk. If the live store's reader falls a minute behind, every stall in the country looks offline. So it skips ahead, as it needs only the latest reading of each stall. Starts and stops never take this way. They go straight to the session service, which has to answer the stall.

### Checking the money every night {#nightly-check}

Every rule so far can have a bug. So each night a job compares three lists: the stalls' stop records, our sessions with their bills, and the card provider's charges. For this, a stall keeps each record for 30 days after we've answered it.

| What the job finds | What it means |
|---|---|
| A stop record, and a session still open | We lost a stop. End the session and bill it |
| An ended session, and no charge | The bill is stuck. Look the payment up, then charge it |
| Two payments for one session, or one for no session | A key failed. Pay it back |
| A stop record with more energy than the bill | The stall came back after we billed on our saved reading (step 9). Leave the bill |

### If drivers could reserve a stall {#reserve}

A reservation is a promise, so it's a row in the main database: a stall, a driver and an end time. One transaction checks that a stall never has both an open session and someone else's reservation. The stall is told too, and refuses other drivers.

The hard part is people who don't come. The end time frees the stall, and a small fee makes them cancel early.

### Starting when the stall has no signal {#offline-start}

In an underground garage, the driver taps a card on the stall itself.

The stall keeps a list of cards it knows, sent to it while it had a signal. If the card is on the list, it starts, and makes up the session's id itself. The whole session reaches us later, in one stop record.

The risk is a card that can no longer pay. We accept that for cards on the list. For any other, the stall allows a few kWh, or none.
