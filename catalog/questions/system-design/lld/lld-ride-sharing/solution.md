## The question {#question}

Design the classes behind a ride-hailing app. Riders ask for a ride, and the app gives each one a driver nearby. It follows the trip from the match to the drop-off, and works out the fare to the cent.

{{figure: evening}}

We'll follow one ride. The city's streets are a grid, so a place is two numbers: how far across, and how far up. Ann waits in her car at (6, 5), and Bo in his at (8, 1).

At minute 0 Rita, at (2, 1), asks for a ride and gets Bo. A minute later Sam, at (7, 1), asks too. Bo drives Rita past a chemist's and on to her door, and she gets out at minute 16.

Here's one problem to keep in mind. Say Bo's phone had died halfway. The app last hears from it at minute 12, at (5, 7), and the trip still says riding. At minute 28 the phone comes back to life, and sends the message it was stuck on: Rita has got out.

{{figure: no-signal}}

What should Rita pay, and what may that message in {{fig:no-signal}} still change? Step 12 answers it.

## What we're building {#scope}

Ask before you draw a class. These answers decide most of the design.

| You ask | They say |
|---|---|
| How is a driver chosen, and what if two are just as close? | The nearest free driver, counting blocks along the streets. On a tie, the name that sorts first. |
| Will that rule change? | Yes. In busy hours the city will want another one. Trips shouldn't notice. |
| What if nobody is free, or a rider asks twice? | The request is refused and nothing changes. A driver has one trip at a time, and so does a rider. |
| What steps does a trip go through, and which can be refused? | Matched, riding, done. It can be cancelled only before the rider gets in. |
| Is the fare for a straight line, or for the route driven? | The route driven with the rider in the car, plus a base and the minutes. Later, waiting for a late rider counts too, 50 cents a minute after 3 free ones. |
| What if the rates change during a ride, or after it? | The rates at drop-off price the whole ride. After that the fare never changes. |
| What if a driver's phone goes quiet in the middle of a ride? | A live phone reports its point every minute, even when the car hasn't moved. Get the normal ride right first, then end the quiet trip. |
| Can two riders ask at the same moment? | Calls come one at a time, in time order. Then be ready to say what breaks with two. |

So we build five things.

- Drivers come online, move and go offline.
- A rider gets the nearest free driver, by a rule that can be swapped.
- A trip goes from match to drop-off, or is cancelled.
- The fare covers the route driven and the minutes ridden, and later the waiting.
- A trip ends properly when the driver's phone goes quiet.

Two promises sit above the rest. A driver is never on two trips, or stuck on one that has ended. And a refused call changes nothing and never throws an error.

We leave out real roads and traffic, payment, ratings, and what the driver earns. There's no destination either: the trip ends where the rider gets out.

## Step 1: Keep one record for each driver {#drivers}

Bo's phone says "I'm here" twice, because the network was slow. If we simply add each message to a list, the app now has two Bos at (8, 1). One could be given to Rita and the other to Sam, and only one car exists.

> Think first: Rider, driver, vehicle, trip, fare. Nobody has asked for a ride yet. Which needs a class first, and what must it remember?

Give a class only to a noun that has something to remember or do. So far a rider is a name and a point in a request. A vehicle holds nothing that its driver doesn't. Nobody has asked for a ride, so there's no trip and no fare.

A driver does have something to remember: a name, a point, and whether they're online, which means taking trips. That's the first class, Driver.

The second class, Fleet, keeps the drivers. It uses a map: a lookup that holds one thing for each key. Here the key is the name, and the thing is that person's one Driver. {{fig:once}} shows Bo's two messages with a list and with a map.

{{figure: once}}

{{code: Fleet.add}}

A new name joins. A name already online is refused, and isn't moved. Moving has its own call: the Fleet finds the driver and hands over the new point, with `moveTo`.

Going offline keeps the driver in the map. So coming back is the same record, at a new point.

{{figure: map@drivers}}

The cost is that the name is the key, so two drivers called Bo can't both join. A real app would give each driver an id.

The app now knows where Ann and Bo are. Rita is at (2, 1), and nothing says which of them is nearer.

## Step 2: Count blocks along the streets {#nearest}

If we simply send Rita the car that looks closest, it takes the longer drive. In a straight line Ann is about 5.7 blocks away, and Bo is 6. But cars can't cut through buildings.

{{figure: streets@straight}}

> Think first: Ann is 4 across and 4 up from Rita. Bo is 6 across, on the same street. Which car gets there first?

Count what a car drives: the difference across plus the difference up. That's the **Manhattan distance**. Here it is for both cars.

{{figure: streets}}

Ann is 4 + 4 = 8 blocks away. Bo is 6 + 0 = 6. So Bo goes. The sum is always a whole number, so nothing is rounded.

A driver knows their own point, so the driver answers "how far are you from here?"

{{code: Driver.distanceTo}}

Two drivers can be equally far. Say a rider stands at (6, 2) while both cars wait: each is 3 blocks away. The answer mustn't depend on luck, so compare the distance first and the name second. Ann goes, every time.

This is the shortest drive on empty streets. A real app would ask a route service for minutes, in place of this one method.

We can compare two drivers now. But we were told that the rule will change, so it matters where the comparing happens.

## Step 3: Choose the driver in a part of its own {#chooser}

In busy hours the city wants another rule: whoever has waited longest. If today's rule is simply a loop inside the code that takes Rita's request, a second rule means an "if" in the one method that every ride goes through.

> Think first: Next month the city wants a different way to choose. Where do you put today's rule, so that only the choosing changes?

| Option | Verdict |
|---|---|
| An "if" for each rule, inside the request | Works at a cost: each new rule reopens the code that makes every trip |
| A rule that picks the driver and also marks them as taken | Works at a cost: you can't ask who it would send without sending them |
| A rule that only picks | Our pick |

{{figure: rule-apart}}

So split the asking from the choosing, as in {{fig:rule-apart}}. A class called Dispatch takes each request and sees it through. It gets the drivers from the Fleet, and hands them to a small class, NearestDriver, with Rita's point.

NearestDriver has one method, pick. It returns a driver, or nothing when there's no one to send.

{{code: NearestDriver.pick}}

Pick only reads. It changes no driver, so you can test it with two drivers and a point.

Dispatch sees only a Matcher, an interface: a type that names the method and leaves the work to the class behind it. Here that class is NearestDriver. Python needs no such type, since any object with a pick method will do.

This shape is the **Strategy pattern**: rules with the same method, in classes of their own, so one can take the place of another. For a rule that never changes, we'd skip it.

It costs one more class. And a rule sees only drivers and a point. One that needs more must find it on the driver.

Rita gets Bo. Nothing has written that down, so he still looks as ready as before.

## Step 4: Let the driver hold the trip {#free-driver}

Sam asks a minute after Rita, and we send him Bo, who is already on his way to her. Bo is online and one block from Sam, so the rule chose him. Nothing the rule can see says that he's taken.

{{figure: who-is-free@asked}}

> Think first: Bo is online, and one block from Sam. What must the app remember so that Sam doesn't get him?

Rita and Bo together are now something to remember. That's a new class, Trip, with an id, its rider and its driver. Bo must point at it somehow.

| Option | Verdict |
|---|---|
| A busy flag on the driver, beside the trip | Works at a cost: it says one thing twice, and every ending must change both |
| Look through all the trips for one with this driver | Works at a cost: every request searches the whole day's trips |
| The driver holds the trip they're on | Our pick |

Then free needs no field of its own. A driver is free when they're online and hold no trip.

{{code: Driver.isFree}}

The Fleet hands the rule only its free drivers. So no rule, now or later, can pick a busy one.

{{code: Fleet.available}}

{{figure: who-is-free}}

The rule is never offered Bo now, so Sam gets Ann, 5 blocks away.

Going offline asks the same question. A driver on a trip is refused, so nobody signs off in the middle of a ride.

{{figure: map@free-driver}}

The cost is two links that must agree. The driver points at the trip, and the trip points back. When the trip ends, the driver's side must be cleared, and step 7 sees to that.

A driver can't be taken twice now. A rider still can ask twice.

## Step 5: Check the rider before taking a driver {#one-request}

Rita's screen is slow, so she taps again. Bo is taken, so her second tap gets Ann. A minute later Sam asks and is told that nobody is free, while two cars drive to one rider.

{{figure: two-taps@taps}}

> Think first: Rita taps twice. In what order do you check the rider, choose the driver and make the trip?

Let Dispatch keep two maps. One finds any trip by its id. The other finds a rider's open trip, the one that hasn't ended, by the rider's name.

Then a request goes in a fixed order.

1. Is there a name, and does this rider have no open trip?
2. Does the rule find a driver?
3. Make the trip, give it to the driver, and write it in both maps.

{{code: Dispatch.request}}

Nothing changes until both questions are answered yes. So a refused request leaves nothing behind, not even a used number. Rita's second tap is refused, and Sam's trip is T-2.

{{figure: two-taps}}

The cost: a rider's entry must go when their trip ends. And we keep no waiting line, so a rider who finds nobody must ask again.

Callers don't talk to Dispatch. They use RideShare, a thin class in front with no rules of its own. Dispatch answers a refusal with nothing, and RideShare turns that into an empty string, so no call throws.

Rita has Bo, and the trip is made. Nothing says yet which steps it may take, or in what order.

## Step 6: Let a trip refuse a wrong step {#trip-steps}

Rita is in the car at minute 4, and she taps cancel. If a trip simply takes any step at any time, it's now cancelled. Bo drives her across town, and she pays nothing.

> Think first: Rita is in the car and taps cancel. What should happen, and which class should say so?

A trip is always in one state: matched, riding, done or cancelled. Each step names the state it starts from, and {{fig:trip-life}} shows them all.

{{figure: trip-life@four-states}}

Pick-up goes from matched to riding, and notes the minute. Drop-off goes from riding to done. Cancel goes from matched to cancelled. Any other step returns false and changes nothing.

{{code: Trip.dropOff}}

Pick-up and cancel have the same shape: check the state, then change it. Rita's cancel is refused, since her trip is riding.

The check sits inside the trip, so no caller can forget it.

This is a **state machine**: a thing that is in one state at a time, with a fixed list of steps between its states.

| Option | Verdict |
|---|---|
| Three yes-or-no fields: picked up, finished, cancelled | Works at a cost: they make eight mixes, and only four mean anything |
| A class for each state | Works at a cost: four classes where one check in each step is enough |
| One state, and a check at the start of each step | Our pick |

Our code keeps the state as a word, with a named constant for each, because callers ask for that word. An enum, a type with a fixed list of values, is the stricter choice.

The cost comes with the next state. Adding one means looking at every step again, to say whether it may start there.

A trip now ends as it should. The driver who was on it hasn't been told.

## Step 7: End every trip in one place {#one-ending}

Sam cancels T-2 at minute 5, when Ann has driven as far as (6, 3). A minute later he asks again and is refused: the app says he still has a trip. Ann still holds that trip too, so nobody is offered her.

{{figure: left-behind@cancelled}}

> Think first: Sam cancels. Besides the trip's own state, what else must change, and where would you put that code?

A trip that ends leaves two notes behind: the driver's trip, and the rider's open trip. Clear both in one small method, close. It lives in Dispatch, the class that wrote them.

{{code: Dispatch.close}}

Drop-off and cancel each ask the trip to take its step. Only if it says yes do they call close.

{{code: Dispatch.cancel}}

You could clear the driver in drop-off, and again in cancel. But then the same lines live in two places, and the next way to end a trip is the one that forgets them. Step 12 adds exactly such a way.

{{figure: left-behind}}

With both cleared, Ann is free again, at (6, 3). Sam asks again and gets her, on T-3. The cancelled trip stays in the first map, so anyone can still ask how it ended.

So finished trips pile up in memory. A real app moves them to a database.

Rita's ride can begin and end. Nobody knows yet what it costs.

## Step 8: Add up the route as it's driven {#route}

Rita's ride goes past the chemist's, and Bo drives 13 blocks. If we simply measure at drop-off, from where she got in to where she got out, we charge her for 5. The way round is gone.

> Think first: Rita's ride goes past the chemist's before her door. How will the app know, at the end, how far Bo drove her?

At the end nobody can tell which way the car went. So write it down while it happens.

Every move already comes to the driver. The driver counts the blocks from the old point to the new one, and tells the trip they hold.

{{code: Driver.moveTo}}

The trip adds them up, but only while it's riding.

{{code: Trip.recordMove}}

{{figure: driven}}

{{fig:driven}} follows Bo. He drives 6 blocks to Rita, and they don't count. With her in the car it's 6, then 3, then 4: 13 blocks. He drives 3 more alone, when he holds no trip, and the total stays 13.

Keeping every point gives the same answer, and helps to settle an argument about the route. For a fare, one number is enough.

The sum is only as good as the messages. Between two points we count the shortest way along the streets, so a loop driven between them is missed.

13 blocks and 12 minutes are on the trip. Something must turn them into cents, once.

## Step 9: Work the fare out once {#price-once}

If we simply work the fare out each time someone asks, Rita's receipt says 1790 cents when she gets out and 2550 when she looks again later. The rates went up at minute 30.

> Think first: The rates go up at minute 30, and Rita opens her receipt. What should it say, and when was that worked out?

Give money a class of its own, Tariff. It's told the three rates: a base, a price a block and a price a minute. They start at 0, and a call with a negative rate is ignored whole. Hand it a finished trip, and it returns the cents.

Dispatch asks it once, at drop-off, and stores the answer on the trip. From then on, asking for the fare only reads it.

{{code: Dispatch.dropOff}}

The order matters. The trip must say yes first, because the sum needs the minute it ended. Close comes last.

{{figure: receipt}}

Work Rita's fare by hand, as in {{fig:receipt}}. The base is 250. 13 blocks at 100 is 1300, and 12 minutes at 20 is 240. Together that's 1790.

The rates at drop-off price the whole ride, as we were told. And everything is a whole number: cents, blocks and minutes. Decimals such as 17.90 can't be held exactly by most computers, so sums of them can drift by a cent.

How the Tariff adds up inside can wait for step 11.

There's a price for storing: a wrong rate at drop-off stays on that trip, and putting it right takes a refund.

Rita's fare is settled. Ann is at the kerb, the edge of the road, and Sam hasn't come out.

## Step 10: Write down when the driver arrives {#arrived}

Drivers want to be paid when a rider keeps them waiting. Ann reaches Sam's kerb, at (7, 1), at minute 8, and he gets in at minute 15. All the trip knows is minute 15.

{{figure: kerb@wait}}

> Think first: Drivers want to be paid for waiting. What must the trip remember, and which steps may start from there?

Like the route, a wait can't be worked out later. So the trip must note when it starts. Ann's phone reports that she's there, and the trip takes a new step, from matched to arrived, and keeps the minute.

{{code: Trip.arrive}}

Now go over every other step, as step 6 warned. Pick-up and cancel may start from arrived as well as matched. Drop-off still needs riding. A second report is refused, so it can't move the minute.

{{code: Trip.pickUp}}

{{figure: trip-life@at-the-kerb}}

That makes five states. Pick-up straight from matched stays allowed, because a driver may forget to report, as Bo did. Forbid it, and that driver could never start the ride.

{{figure: kerb}}

Sam kept Ann 7 minutes, counted from her report. The first 3 are free, so 4 are left to pay for.

We believe the phone here. A driver could report from three streets away. Checking that needs the pick-up point, which the trip doesn't keep.

The trip knows that Ann waited. The fare still says nothing about it.

## Step 11: Make the fare a list of parts {#fare-parts}

Sam's fare comes to 770, and Ann's wait isn't in it. So far the Tariff has one sum to do: base, blocks and minutes. The waiting charge has rules of its own, and so will the next charge.

{{figure: parts@trip}}

> Think first: Waiting costs 50 a minute after 3 free minutes. Where does that sum go, knowing that more charges will follow?

| Option | Verdict |
|---|---|
| One more term in the one sum | Works at a cost: after five charges, nobody can test one alone |
| A new kind of Tariff that adds waiting | Works at a cost: the next charge needs a kind with waiting and one without |
| A list of parts, added up | Our pick |

Let each charge be a small class that answers one question: given this finished trip, how many cents? In Java they share an interface, FareComponent, with that one method.

The sum from step 9 is the first part, MeteredFare. It holds the three rates.

{{code: MeteredFare.cents}}

WaitingCharge is the second. It takes the minutes from arrival to pick-up, less the free ones, times a price. With no arrival, or no minutes over, it's 0.

{{code: WaitingCharge.cents}}

The Tariff keeps both in a list and adds them up.

{{code: Tariff.price}}

{{figure: parts}}

Sam rode 4 blocks in 6 minutes, so his ride is 250 + 400 + 120 = 770. His wait is 4 minutes at 50, which is 200. In all he pays 970.

Rita still pays 1790, because Bo never reported arriving. Drop-off didn't change.

{{figure: twist-waiting}}

{{fig:twist-waiting}} is what to say when you're asked what waiting changed, in steps 10 and 11 together.

A new charge isn't free. It needs its line in the Tariff's list, and a call in RideShare to set its price. And the list only adds, so a charge that multiplies the others doesn't fit in it.

Every ride so far ended because a phone said so. Bo's phone might not.

## Step 12: End the trip when the phone goes quiet {#quiet-phone}

This is the problem from the start. Bo's phone dies after minute 12, at (5, 7), and no drop-off comes. The trip stays riding. Bo is never free, Rita can't ask for another ride, and there's no fare.

> Think first: We last heard from Bo at minute 12, with Rita in the car. It's now minute 22. How should the app end this trip?

First, what does quiet mean? We were told that a live phone reports its point every minute, even when the car hasn't moved. A report of the same point adds 0 blocks, but we still heard from it.

So a car parked for 15 minutes isn't quiet. A dead phone is.

The server, the app's side that Bo's phone talks to, must end the trip from what it has heard. It already has the distance, 9 blocks. It needs one new fact: the minute it last heard.

| Option | Verdict |
|---|---|
| Wait for the phone to come back | Breaks: Rita is stuck until minute 28. Calls come in time order, so the drop-off carries that minute and charges the quiet ones, 1630 in all |
| Send an ordinary drop-off at minute 22 | Works at a cost: Rita pays for ten quiet minutes, 1510, and the trip says done as if Bo had said so |
| A step of its own, dated at the last minute heard | Our pick |

So the trip gets a sixth state, lost, reached only from riding.

{{figure: trip-life}}

Each move now brings its minute, and the trip keeps the last one it heard. Pick-up sets it too.

A timer on the server, a small job that wakes once a minute, notices the silence. It makes one call, which asks every open trip how long it has been quiet. Most are fine.

{{figure: late-message}}

{{fig:late-message}} runs it. At minute 21 the phone has been quiet for 9 minutes, so nothing happens. At minute 22 the trip is lost, ended as of minute 12. Rita pays 250 + 900 + 160 = 1310.

The rest is old code. The Tariff prices the trip once, and close frees Bo and Rita. One thing is new: Bo also goes offline. Otherwise the next rider would be sent a phone that can't hear.

At minute 28 the late drop-off arrives. The trip isn't riding, so it refuses, and Rita isn't charged twice. Bo comes back online as any driver does.

Now the code. The code in steps 1 to 11 is what the tests run. This is an addition they don't have, and we ran it on a copy, in both languages.

```java
// Trip
boolean closeLost(long now) {
    if (!state.equals(RIDING) || now - lastHeardAt < 10) return false;
    state = "lost";
    droppedOffAt = lastHeardAt;
    return true;
}

// Dispatch
boolean closeLost(String id, long now) {
    Trip trip = trips.get(id);
    if (trip == null || !trip.closeLost(now)) return false;
    trip.fare = tariff.price(trip);
    trip.driver.online = false;
    close(trip);
    return true;
}
```

```python
def close_lost(self, now):  # in Trip
    if self.state != RIDING or now - self.last_heard_at < 10:
        return False
    self.state, self.dropped_off_at = "lost", self.last_heard_at
    return True

def close_lost(self, trip_id, now):  # in Dispatch
    trip = self.trips.get(trip_id)
    if trip is None or not trip.close_lost(now):
        return False
    trip.fare = self.tariff.price(trip)
    trip.driver.online = False
    self.close(trip)
    return True
```

The timer's call runs the second method on each open trip. It goes over a copy of that list, since close changes the list.

In the tested code a move carries no minute. Here it does, so `moveTo(toX, toY)` in Driver becomes `moveTo(toX, toY, at)`. The methods before and after it, from RideShare down to the trip, pass the same minute along. The trip stores it as `lastHeardAt`, the name in the code above.

{{figure: twist-lost-connection}}

Rita may really have ridden all 13 blocks, so 1310 is too little. It's all we can show we know. The word lost marks the trip for a person to check, and any correction is a separate, visible charge.

The 10 minutes is a choice. Shorter ends rides that are only in a tunnel, and longer keeps Rita stuck. And it all rests on phones that report while parked.

A phone can also die before the pick-up. Rita can cancel then, but Bo would look free again. So keep the last minute on the driver too, and let the timer take offline any quiet driver with no trip.

Coming online must then carry a minute as well, or a driver who has just joined would be taken off at the first look. One gap stays: after a cancel, a quiet driver can look free until the timer's next look.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Read it from the top. Callers talk to RideShare. Dispatch takes each request, moves each trip along, and ends it. It asks three helpers: the Fleet for free drivers, a Matcher for one of them, and the Tariff for a price.

Three lines start with "added": the minute last heard, and the two closeLost methods. They are step 12's. The tested code has none of them, and its move has no minute.

Here's Rita's request through all of it.

{{figure: ask-for-ride}}

And here's her drop-off.

{{figure: rita-gets-out}}

## In the interview {#interview}

Follow the ride aloud, and write only the methods that carry a rule. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: who is matched, what a fare is, what's left out |
| 10 | Steps 1 to 3: the drivers, the distance, the rule |
| 8 | Steps 4 and 5: who is free, and one request |
| 7 | Steps 6 and 7: a trip's steps, and one ending |
| 6 | Steps 8 and 9: the route, and the fare once |
| 5 | Steps 10 and 11: waiting |
| 4 | Step 12: the phone that goes quiet |

Write the request, the drop-off and close in full. Those three keep the driver, the rider and the trip in agreement. The rest can be a name and a line of talk.

If time runs short, speak the waiting charge: one new state, one new part. Keep the quiet phone, since the prompt asks for it by name.

Then expect a push or two, such as two riders at once or prices that rise. Go deeper answers the usual ones.

What each level should show:

{{levels}}

## Recap {#recap}

1. A phone that says hello twice: one record for each name.
2. A car that only looked close: blocks along the streets.
3. A rule that will change: a class that only picks.
4. A driver taken twice: the driver holds the trip.
5. A rider who taps twice: check first, change last.
6. A cancel in the middle of a ride: steps that know where they start.
7. A trip that ended and left two notes: one close.
8. A way round that was forgotten: blocks added as they're driven.
9. A receipt that changed: a fare worked out once.
10. A wait that nobody noted: a state, and its minute.
11. A second charge: a list of parts.
12. A phone that went quiet: an ending dated at the last minute heard.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

The first one is the push to expect most. For the next three, name the classes that change, and the ones that don't, before any detail.

### Two riders ask at the same moment {#two-requests}

So far calls came one at a time. On a real server they come on several threads: workers inside one program that run at the same time. Say only Ann is free, and Nia and Sam ask together.

{{figure: same-car}}

In {{fig:same-car}} both calls see Ann as free before either takes her. Both make a trip with her. Then Nia cancels, and close clears Ann, so she looks free while Sam's trip still says matched. This is a race condition: the result depends on which call gets there first.

Choosing a driver and taking her must be one step. Use a lock, something only one thread can hold while the others wait for it.

{{figure: same-car-locked}}

Put one lock in RideShare, around every public call, moves and questions too. Step 12's timer makes one public call, so it takes the lock once for all the open trips. Without the lock, the timer and a drop-off could both end Rita's trip, so it's priced twice and closed twice.

A lock in Dispatch alone isn't enough. Going offline passes through the Fleet, not through Dispatch. Ann could sign off after she was chosen and before she's given the trip. Her phone would be told yes, she'd still get the trip, and every move she sends would be refused.

The tested code leaves the lock out, because the tests make one call at a time. With it, calls go one by one, which is cheap while each is a few steps in memory. Never wait for a network inside the lock.

### Choosing whoever has waited longest {#longest-wait}

"In busy hours the city wants the driver who has waited longest since their last trip. How do you add that?"

{{figure: twist-matching-rule}}

The rule is one new class, say LongestIdle, with the same pick method. But it needs a fact nobody keeps: the minute each driver became free. So more classes change than you'd expect.

- Driver gets that minute, and Dispatch stamps it when a trip ends.
- Cancelling and coming online carry no time today, so both calls gain one.
- Dispatch makes its own NearestDriver today. It must be handed its rule, and RideShare needs a call to switch.

Say it's minute 22. Bo is at (8, 3), free since minute 16, and Ann is at (7, 5), free since 21. A rider asks from Ann's corner. Today's rule sends Ann, and the new one sends Bo, 3 blocks away. That's its price: some riders wait longer.

On equal minutes, the name that sorts first still wins. The order of checks in a request, Trip and the Tariff stay the same.

### Prices that rise when cars are few {#busy-prices}

"Prices should rise when riders outnumber free drivers. Where does that go?"

{{figure: twist-surge}}

Fix a percent when the trip is requested, and keep it on the trip. Then the fare matches what the rider was shown, however busy the city is at drop-off.

It can't be one more part in the list. A part there sees only the trip, not what the others came to. So wrap the sum: the Tariff adds its parts, then multiplies the total by the percent. Rita's 1790 at 150 percent is 2685.

Name a rounding rule, and round once, at the end. Sam's 970 at 125 percent is 1212.5. With half a cent rounded up, he pays 1213.

Dispatch works the percent out, and it needs to know how many riders are asking. Refused requests leave no trace today, so something must count them. Waiting rises too here, so ask if that's wanted.

### Two riders in one car {#shared-car}

"Two riders going the same way may now share one car. What changes?"

{{figure: twist-pooling}}

Driver changes most. It holds a list of trips and a number of seats, and free now means online with a seat left. Each move goes to every trip in the list, and each trip still counts only while it's riding.

Dispatch adds a trip to the list, and close takes just that one off. The Fleet changes too. Going offline needs no trips at all, which is no longer the same as free. NearestDriver, Trip and the Tariff stay as they are.

Say Mia gets in at (2, 7), while Rita is riding. Rita's trip counts 13 blocks and Mia's counts 7, so each pays in full for the part they share. Ask how that should be split before you write anything.

### A driver who turns a trip down {#driver-says-no}

Today a match is final. If drivers may say no, add a state before matched: offered.

The driver holds the trip while they decide, so nobody else is offered them. A yes moves the trip to matched, and the rest is as before.

A no frees the driver, and Dispatch asks the rule again, without those who refused. So Rita's trip goes to Bo, then Ann. No answer within 2 minutes counts as a no, and step 12's timer can check for that.

When nobody is left, the trip ends in a state of its own. The rider is told, and may ask again.

### A whole city, and a restart {#whole-city}

A request looks at every driver. That's fine for a few thousand. For more, cut the city into squares and keep a list of the drivers in each.

{{figure: squares}}

{{fig:squares}} looks for Rita's driver. Nobody is in her square, or in the first ring, the squares touching it. The next ring is the squares touching those. Ann and Bo are there, and Bo is nearer, at 6 blocks.

The ring after that starts at 9 across, 7 blocks from Rita, so the search can stop. The first driver found may not be the nearest. Stop only when the next ring starts further away than the best one so far.

Every move must then check whether the driver has crossed into another square.

Everything here lives in memory, so a restart loses it. Save drivers, every trip, rates and waiting prices as they change. After a restart, load every trip by its id. Then rebuild each rider's open trip and each driver's current trip from the open ones only.

Finished trips matter too: a new id is the number of trips so far, plus one. Drop the finished ones and an old id comes round again. To keep them only in the database, save a counter for the ids.

### In a machine coding round {#coding-round}

You have two hours, and code that has to run. Use one file for each job, named after the job.

- The class the callers use: `solution.py`, or `RideShare.java`.
- Requests, steps and endings: `dispatch.py`, or `Dispatch.java`.
- A driver and a trip: `models.py`, or `Driver.java` and `Trip.java`.
- The drivers by name: `fleet.py`, or `Fleet.java`.
- The matching rule: `matching.py`, or `Matcher.java` and `NearestDriver.java`.
- Money: `fares.py`, or `Tariff.java`, `FareComponent.java` and a file for each part.

{{timeplan}}

Get matching and the trip's steps right before any fare. A driver stuck on a dead trip spoils every later test. The waiting charge comes last, and it shouldn't touch the matching code.

Write a small demo that runs Rita's ride and prints the state, the distance and the fare after each call. The reviewer runs that first.

Then expect these.

- "Where does a new matching rule go?" Beside NearestDriver, from step 3.
- "Why is there no Rider class?" Ask what it would remember, as step 1 does.
- "Who frees a driver?" Show close, from step 7, and who calls it.

### In an implementation round {#stage-by-stage}

The work comes in four parts, and each adds to the last. The code in the steps is the finished version, so leave out what a later part adds.

**Matching** is steps 1 to 5. A request looks at each driver once. Watch for:

- a driver added twice, and one who comes back online at a new point
- a tie, which goes to the name that sorts first
- a refused request, which must not use up a trip number

**Trips** is steps 6 and 7. Each step is one lookup. Watch for:

- a cancel while riding, and a drop-off before the pick-up
- a rider and a driver who must both be free after either ending

**Fares** is steps 8 and 9. A move costs one sum. Watch for:

- a ride out and back, which ends where it began and still costs blocks
- moves before the pick-up and after the drop-off
- rates changed during a ride, and sums too big for 32 bits in Java

**Waiting** is steps 10 and 11. Watch for:

- a second arrival, which must not move the minute
- a pick-up with no arrival, and a wait inside the free minutes
