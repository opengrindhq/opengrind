## The question {#question}

Design the classes for one parking garage. A vehicle arrives, and the garage gives it a free spot that fits, and a ticket. When it leaves, the garage works out what the stay costs and frees the spot.

{{figure: garage}}

We'll follow one afternoon in a very small garage. It has two small spots, two medium ones and one large: S-1, S-2, M-1, M-2 and L-1. It opens at minute 0.

Tom parks his small car in S-1, and Ivy parks hers in S-2. At minute 10 Lena drives up, also in a small car. Both small spots are taken, so the garage gives her a medium one.

Here's one problem to keep in mind. At minute 40 Tom leaves, so a small spot is free again. Lena stays where she is. At minute 75 she drives to the exit, as {{fig:exit}} shows.

Her car is small, and it stood in a medium spot. An hour in a small spot costs 200 cents, and in a medium one 300. What does she owe, and which object in our code knows it? Step 7 answers it.

{{figure: exit}}

## What we're building {#scope}

Ask before you draw a class.

| You ask | They say |
|---|---|
| How big is it? | A few hundred spots at most. |
| What sizes are there, and can a small car take a bigger spot? | Small, medium and large, for spots and vehicles. A bigger spot is fine, but only when nothing closer to its size is free. |
| How are spots named, and which one is picked? | A size letter, a hyphen and a number, such as S-1. The lowest free number goes first. |
| The garage has several levels. Does a spot's level matter? | Not for now. Treat all the spots as one group. |
| What if the same vehicle shows up twice? | While it's parked, turn it away and change nothing. Once it has left, it's welcome again. |
| How is a stay priced? | By the started hour, at the rate of the spot's size. |
| Will these rules change? | Yes. Expect new kinds of vehicle and new prices. Neither should change the way in or the way out. |
| What about a request that can't be met? | Never throw an error. park and leave return an empty string, a fee is -1, and the free count of an unknown size is 0. |
| Can two cars arrive at once? | Design for one call at a time. Then be ready to say what breaks with two gates. |

So we build four things.

- A vehicle gets the smallest free spot it fits in.
- From its plate alone, that spot comes free when it leaves.
- Anyone can ask how many spots of a size are free, and what a parked vehicle owes.
- A new way to choose a spot, or a new price, leaves the way in and out alone.

The question hands us one class, ParkingLot, the only one that callers talk to. It stays thin: it passes each call on, and turns "nothing" into the answer callers were promised. Every class behind it is ours to choose.

We leave out payment, barriers, display boards, booking ahead and a history of past stays.

## Step 1: Give every spot a name {#spots}

Tom drives in, and our code says two small spots are free. Which one is his? The simplest design keeps three counts, one for each size, and a count of two can't send him anywhere.

{{figure: counts@signs}}

> Think first: Our code says two small spots are free. What must the garage remember so it can send Tom to one of them?

The counts answer "is there room?" but not "where?". And when a car leaves, they can't say which spot came free.

So give each spot an object of its own. Spot has a name, a size, and one fact that changes: taken or not. A class of ours, Garage, holds all five in one list.

{{figure: counts}}

Now Tom is sent to S-1, and S-1 is marked taken. The count isn't lost either. To know how many small spots are free, the garage goes through the list and counts them.

{{code: Garage.freeCount}}

You could keep the three counts beside the list, so that answer is ready. But then one fact lives in two places, and every change must touch both. A few hundred spots are quick to count.

{{figure: map@spots}}

There's no Level class here. The level changes nothing yet, so the class would only pass calls along.

Tom takes S-1, Ivy takes S-2, and then Lena arrives. So far we look only at spots of a car's own size.

## Step 2: Let a small car take a bigger spot {#fits}

Lena is turned away from a garage with three empty spots. Her car is small, both small spots are taken, and we never looked at the medium ones.

> Think first: Lena's car is small and the small spots are full. How does a spot know whether it can take her car?

A vehicle fits a spot of its own size or bigger. "Bigger" needs an order, and the words don't carry one. Compare them as text and they sort by the alphabet: large, medium, small. Lena would still be turned away.

So write the order down once, in one short list: small, medium, large. A spot fits a vehicle when its own size stands at the same place in that list, or later.

{{figure: sizes}}

{{code: Spot.fits}}

The tests hand us the sizes as words. In a design of your own, use an enum, a type with a fixed set of named values. In Java its order can be the size order, and a misspelt size won't compile.

Now the next temptation. The question talks of vehicles, so it's natural to draw a Vehicle class with three subclasses: Bike, Car and Van. A subclass starts from another class and changes or adds a part.

{{figure: vehicles}}

But look at what each would do. Ben's bike, Lena's car and Sam's van differ only by a size, so all three hold the same comparison. A vehicle here is just a plate and a size, two values handed to park.

| Option | Verdict |
|---|---|
| Compare the size words themselves | Breaks: the alphabet puts large first |
| A Vehicle class, with a subclass for each kind | Works, but one rule is written three times |
| One ordered list of sizes, and a spot that looks in it | Our pick |

The price is that the order of that list now means something. A new size must go in at its right place.

Lena can park at last. In fact all three free spots fit her, and nothing says which one she should get.

## Step 3: Keep the spots in the order you'd try them {#try-order}

Lena is sent to L-1, the first spot someone tried that fits. Then Sam's large van has nowhere to go, though two medium spots stand empty.

{{figure: van}}

> Think first: M-1, M-2 and L-1 are all free and all fit Lena. Which should she get, and what is the least work that always finds it?

The rule was given: the smallest size that fits, then the lowest number. One way to find that spot is a list for each size, and a branch for each size of car. A small car looks in three lists, a medium car in two. The answers come out right, with up to three searches for each car.

There's less to write. When the garage opens, put all the spots in one list, in the order you'd try them: smallest size first, then lowest number.

Now the first free spot that fits is always the right one. Any spot further on is bigger, or has a higher number.

{{figure: scan}}

{{fig:scan}} runs it twice. Lena's search passes two taken spots and stops at M-1. Nobody looks at L-1, so it's still there when Sam comes.

No class is new here, only a promise: the garage keeps its list in that order. In a full garage the search looks at every spot. For a few hundred that's nothing, and *When looking through every spot is too slow*, in Go deeper, says what to do when it isn't.

Everyone has a good spot now. But a spot knows only that it's taken, not by whom. At minute 40, Tom wants to leave.

## Step 4: Remember each stay with a ticket {#ticket}

Tom is at the exit with the engine running, and we can't say which spot to free. All he gives us is his plate. Two small spots say "taken", and neither says whose car it holds.

{{figure: tom-leaves@asks}}

> Think first: Tom's plate is all we have at the exit. What should we have written down when he parked, and where?

Asking him won't do. A driver who remembers it wrong would free someone else's spot.

A stay is a thing of its own: this plate, in this spot, since this minute. We were told to charge by the hour, so note the minute now, while we have it. Give the stay a class, Ticket, with those three facts.

{{figure: lena-slip}}

A ticket is open while its car is parked. The garage keeps the open tickets in a map, from plate to ticket. And the ticket holds the spot itself, not a copy of its name, so one lookup is all we need.

| Option | Verdict |
|---|---|
| Write the plate and the minute on the spot | Fair, but the spot now holds the facts of a stay, to be cleared by hand on every exit |
| A map from plate to the spot's name | Not enough: when the stay began needs a second map, kept in step with the first |
| A ticket with all three facts, in one map by plate | Our pick |

Leaving is then short. Take the ticket out of the map, and mark its spot free.

{{code: Garage.release}}

{{figure: tom-leaves}}

One small spot is free again. No history is kept: once the ticket is out of the map, the garage has forgotten the stay.

{{figure: map@ticket}}

There's a price: the spot and the map now change together. If one changes without the other, we lose a spot, or we lose a car. And so far nothing checks a car before letting it in.

## Step 5: Say no before you change anything {#turned-away}

A medium spot is lost for good. Go back to minute 10: the gate read Lena's plate twice, so we parked her twice.

{{figure: read-twice}}

The second read took M-2, and its ticket replaced the first one. When she leaves, M-2 comes free. M-1 stays taken, with no car in it and no ticket that says so.

> Think first: The gate reads Lena's plate a second time while she's parked. What should have changed when that call returns?

Nothing should have changed. Parking has two halves, deciding and writing, so do all the deciding first.

1. Is this plate already parked?
2. Is the size one of the three?
3. Is there a free spot that fits?

A "no" at any of them ends it there. No spot is marked and no ticket is made. Only after the last "yes" do we write both.

The garage's method for letting a car in is `admit`. Here it is, with every check above the first write.

```java
Ticket admit(String plate, String size, long at) {
    if (tickets.containsKey(plate) || !Spot.SIZES.contains(size)) {
        return null;
    }
    for (Spot spot : spots) {
        if (!spot.taken && spot.fits(size)) {
            spot.taken = true;
            Ticket ticket = new Ticket(plate, spot, at);
            tickets.put(plate, ticket);
            return ticket;
        }
    }
    return null;
}
```

```python
def admit(self, plate, size, at):
    if plate in self.tickets or size not in SIZES:
        return None
    for spot in self.spots:
        if not spot.taken and spot.fits(size):
            spot.taken = True
            self.tickets[plate] = Ticket(plate, spot, at)
            return self.tickets[plate]
    return None
```

You could take the spot first, and give it back if the plate turns out to be parked. That's right only if every way out remembers to undo it. Check first, and there's nothing to undo.

Inside, "no" is simply nothing: null in Java, None in Python. ParkingLot turns it into the empty string that callers were promised. It has one small method for that, `spotName`, used by every call that answers with a spot.

{{code: ParkingLot.leave}}

{{figure: plate}}

{{fig:plate}} is the whole life of a plate. Every later change to parking must keep the two halves apart. One write that slips in above a check brings the lost spot back.

Cars can come and go now. But Lena has been in M-1 for over an hour, and nothing can tell her what she owes.

## Step 6: Count every hour that was started {#started-hours}

Lena would pay for one hour after staying 65 minutes. Divide by 60 in whole numbers, and one is what you get. But her second hour has started, and we were told that it counts.

> Think first: Lena stayed from minute 10 to minute 75. How many hours does she pay for, and what sum gets every stay right?

So we must round up. Take five stays and see what each should pay.

{{figure: hours}}

The stay of exactly 60 minutes is the one to watch. It's one hour, and one minute more makes it two.

| Option | Verdict |
|---|---|
| Divide by 60, then add one | Breaks: exactly 60 minutes becomes two hours, and no time at all becomes one |
| Divide as a decimal, then round up | Right too, though whole numbers don't need the trip through a decimal |
| Add 59, then divide by 60 and drop what's left over | Our pick |

Adding 59 pushes any stay that has begun an hour over the line, and leaves an exact hour where it is. Lena's 65 becomes 124, and 124 holds two whole sixties. So she pays for two hours.

Where does this sum live? The garage keeps track of cars, and shouldn't know about money. A ticket is a record, and to give a price it would need the rates. So add a class, Pricing, with one method that matters: `fee` takes a ticket and the minute now, and returns cents.

It reads the arrival from the ticket. So you can test it with one ticket made by hand, and no garage.

It's a small class for now, with a sum and no prices in it. Two hours, then. At what price? Lena's car is small and her spot is medium, and those are two different rates.

## Step 7: Charge for the spot, not the car {#spot-rate}

This is the problem from the start. Price Lena by her car, which is small, and she owes 400 cents. We were told that the spot sets the rate, and hers is medium. The bill is too low.

> Think first: Lena's small car is in a medium spot. Whose rate does she pay, and how does the code find it?

Follow what we already keep. Her plate finds her ticket. The ticket points at M-1, and M-1 says it's medium. The spot's size was there all along.

{{figure: owed}}

Pricing keeps one map, from a spot's size to cents an hour, and reads the size through the ticket. Two hours at the medium rate is 600 cents.

{{code: Pricing.fee}}

The car's size isn't on the ticket, and nothing needs it. Nor does it matter that a small spot came free at minute 40. She never moved.

ParkingLot joins the two classes. It asks the garage for the open ticket with `ticketOf`, and hands that to Pricing.

{{code: ParkingLot.fee}}

So the garage knows nothing of money, and Pricing knows nothing of how the spot was chosen. A new price is one call, `setRate`, which ParkingLot also passes to Pricing. A size with no rate yet costs nothing.

{{figure: map@spot-rate}}

At the exit, ask for the fee first and leave second. Leaving throws the ticket away, and without a ticket the fee is -1.

Say one cost aloud. The rate is read when the fee is asked for, so a new rate covers the whole of a stay that began under the old one. To keep the old price, you'd write the rate on the ticket at the gate.

The garage now does all we were first asked for. But an electric car is on its way, and it should be given a spot by another rule.

## Step 8: Choose the spot in a part of its own {#chooser}

An electric car must be placed another way, and our choice of spot is a loop inside `admit`. To add a second way, we'd edit the code that parks every car. We were told that a new kind of vehicle mustn't change the way in.

{{figure: ways-in@two}}

> Think first: An electric car will need another way to choose a spot. Which code should have to change, and which shouldn't?

`admit` does two jobs. It keeps track of who is in and which spot is taken. It also knows the rule for choosing. Only the rule is about to change, so take the rule out.

| Option | Verdict |
|---|---|
| Leave the loop, and add a branch for each kind of vehicle | Works at a cost: each new rule edits the way in again, and repeats "free and fits" |
| A rule that chooses a spot and marks it taken | Risky: every rule must remember to mark it, and you can't ask what it would choose without using up a spot |
| A rule that only reads, and a garage that writes | Our pick |

The rule becomes a small class, SmallestFit, with one method. `pick` takes the list of spots and a size, and returns a spot or nothing. It's the same loop, with the writing left out.

{{code: SmallestFit.pick}}

How does the garage get its rule? ParkingLot holds the rule, and passes it in with each car. It goes with the car because electric and petrol cars will share this one garage, and each kind needs its own rule.

The garage shouldn't name the class it's given, or a new rule would mean editing the garage. So it knows the rule only as a SpotPicker. That's an **interface**: a type that names the methods a class must have, and says nothing of how they work.

Here it names one method, `pick`. Python needs no such type: any object with a `pick` method will do.

{{code: Garage.admit}}

Compare it with step 5. The checks still come first and the writing still comes last. Only the middle has changed: one line asks the rule, where the loop used to be.

{{figure: lena-parks}}

On the other side, ParkingLot passes the rule in.

{{code: ParkingLot.park}}

{{figure: ways-in}}

A subclass of Garage for each rule wouldn't do. Both kinds of car use the same five spots, and one garage can't be two subclasses at once.

With no change in sight, an extra class and an interface would be a guess. Here we were told the change is coming. And the rule can now be tested with a list of three spots and no garage.

Then the change comes. M-2 gets a charger, and Kofi drives up in an electric car. No class of ours knows which spot has a charger, and we have only one rule.

## Step 9: Send electric cars to a charger first {#chargers}

Kofi's small electric car is sent to S-1, which has no charger, while M-2 has one and stands empty. Our rule did its job: S-1 is the smallest free spot that fits.

{{figure: kofi@spots}}

> Think first: M-2 has a charger, and electric cars should go to a charger first. What do you add, and what stays as it is?

First, the fact. A charger is fixed to a spot, so Spot gets one more yes or no. The garage finds the spot by its name and sets it. For that it keeps a second map, from name to spot.

{{code: Garage.addCharger}}

Then the rule: try the spots with a charger, smallest first. If none will do, park like any other car.

| Option | Verdict |
|---|---|
| An "if electric" inside SmallestFit | Works today, but the rule for every car changes for one kind |
| A second rule with a full search of its own | Works at a cost: "free and fits" is now in two places, and one day only one of them is changed |
| A second rule that shortens the list, then asks the first | Our pick |

So ChargerFirst holds another picker. It keeps only the spots with a charger, in the same order, and asks SmallestFit to pick from those. If that finds nothing, it asks again with the whole list.

{{code: ChargerFirst.pick}}

{{figure: kofi}}

Only M-2 has a charger. It's free and it fits, so the first look is enough. Had it been taken, the second look would have sent Kofi to S-1.

ParkingLot gets one more call for electric cars. It hands the garage the other rule.

{{code: ParkingLot.parkElectric}}

`admit` hasn't changed by a line.

{{figure: twist-chargers}}

This shape is the **strategy pattern**: rules with the same method in classes of their own, so one can be swapped for another. Say the name now, when there are two rules to swap.

Say two costs as well. Other cars don't avoid the charger, so a petrol car can still take M-2.

And say the only charger were in L-1. Then a small electric car takes the large spot, though small ones are free, and the next van is turned away. Both costs follow from the rule we were given, so ask if that's what they want.

Every call so far has come one at a time. But the garage has two gates.

## Step 10: Let only one gate choose at a time {#two-gates}

Zoe and Raj are both sent to S-1. They reached two gates at minute 90, each in a small car, with one small spot free.

> Think first: Zoe and Raj reach two gates at the same moment, and S-1 is the only small spot free. What can our code do?

Both gates call one program, each on a thread of its own: two callers running at once, neither waiting for the other. So two calls can be inside the garage together.

{{figure: gates}}

Between seeing that S-1 is free and marking it taken, there's a gap. Raj's call fell into Zoe's. That's a **race condition**: a result that depends on which of two callers gets there first.

It gets worse later. Zoe leaves, and S-1 is marked free with Raj's car still in it. So Nia, who drives up next in a small car, is sent there too.

To close the gap, looking and marking must be one step that no other call can split. A lock does that: only one thread can hold it, and the others wait. The question is where it goes.

| Option | Verdict |
|---|---|
| A tickets map that many threads can change at once without damage | Breaks: the plates are different, and both still see S-1 free |
| No lock on the garage. Mark a spot only if it's still free, as one step, and look again if it isn't | Half the job: no spot is shared, but the plate check and the ticket still need guarding |
| One lock on the garage, held from the first check to the ticket | Our pick |

A lock inside SmallestFit doesn't help either. It would let go when it returns a spot, and the garage marks that spot afterwards. The gap is still open.

And Python's interpreter lock, which lets one thread run at a time, won't save us. Python can switch threads between the look and the mark.

The whole step already lives in one place, the garage's `admit`. In Java, `synchronized` takes the garage's own lock. In Python, the garage makes one when it's built.

```java
synchronized Ticket admit(String plate, String size, long at, SpotPicker picker) {
    // the same lines as in step 8
}
```

```python
def admit(self, plate, size, at, picker):
    with self.lock:  # threading.Lock(), made in __init__
        ...  # the same lines as in step 8
```

`release` and the garage's other methods take the lock the same way, the ones that only read too. The rules need none of their own, since they run inside `admit`.

{{figure: gates-in-turn}}

With the lock, Raj's call waits. When it looks, S-1 is taken, so he gets M-1.

Gates now take turns, but a search of a few hundred spots in memory is too quick for a driver to notice. Keep slow work outside the lock. A fee is worked out after the lock is let go, from a ticket that never changes. Pricing's map of rates needs a small lock of its own.

The whole code at the end of this page has no lock, on purpose: the tests make one call at a time. Where two gates call at once, add it as above.

## The final design {#final}

{{figure: map}}

Read it from the left. Callers talk to ParkingLot, which holds the rules and passes one in with each car. Garage owns the spots and the open tickets, and the lock that guards them.

A Ticket points at its Spot. That one line is what lets a plate free a spot, and what lets Pricing find a rate.

Here's Lena's whole stay.

{{figure: whole-stay}}

Each class has its own reason to change. A new way to choose a spot is a new SpotPicker. A new way to price changes Pricing. A new fact about a spot changes Spot, and the garage too if somebody must set it.

## In the interview {#interview}

Talk the design through, and write only the methods that carry a rule. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: sizes, how a spot is picked, how a stay is priced, what will change |
| 12 | Steps 1 to 3: spots, what fits, and the order you try them |
| 8 | Steps 4 and 5: the ticket, and saying no first |
| 7 | Steps 6 and 7: the hours, and whose rate |
| 8 | Steps 8 and 9: the rule on its own, and electric cars |
| 5 | Step 10: two gates at once |

Say early why there's no Vehicle class, since most people draw one first. Write `admit` and `fee` in full. The rest can be a name and a line of talk.

Trace one car aloud before you're asked. Lena is a good one: a small car in a medium spot shows whether the fee follows the spot.

Then expect a push or two, such as motorcycles that share a spot, or a second garage. Go deeper answers the usual ones.

What each level should show:

{{levels}}

## Recap {#recap}

We followed one car from the gate to the exit, and let each moment ask for the next class.

1. A count that can't say where: a spot with a name.
2. A small car and full small spots: an order of sizes.
3. A van with nowhere to go: one list, in the order you'd try it.
4. A plate at the exit: a ticket that points at the spot.
5. A plate read twice: decide first, then write.
6. A second hour just begun: round up, in a class for money.
7. A small car in a medium spot: the spot's rate, through the ticket.
8. Another way to choose on its way: a rule that only reads.
9. An electric car: a second rule, which asks the first.
10. Two gates, one spot: one lock, from the check to the ticket.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

The first four are changes an interviewer may ask for. For each, start with which classes change and which don't.

### Three motorcycles in one small spot {#motorcycles}

"Motorcycles are coming, and three can share one small spot. What changes?"

{{figure: twist-motorcycles}}

A motorcycle is a fourth size of vehicle, first in the list of sizes, with no spots of its own. So `park` and `pick` keep their shape, and a rule can tell a motorcycle from a small car.

"Taken or not" is no longer enough. Spot keeps a count of who is in it, and which kind. `fits` and `taken` become one question: have you room for this size? A car needs the spot empty. A motorcycle can also join one or two others.

SmallestFit asks that question in place of its old two. The garage takes one place on the way in, and gives one back on the way out. ChargerFirst stays as it is, since it only hands SmallestFit a list. Ticket stays too: all three motorcycles have their own, pointing at one spot.

Ask what each one pays; if it's the full rate, Pricing stays. Ask whether a spot with one motorcycle in it counts as free. And should a motorcycle fill a shared spot before it opens a new one? That would be a new rule.

The opposite push is a bus that needs several spots in a row. Now the rule returns a list of free neighbours, the ticket holds that list, and leaving frees each one. Spot must know its row. And since `pick` returns something new, `admit` and every rule change once.

### Free minutes and a daily maximum {#new-prices}

"The first 15 minutes should become free, and the fee should be capped at a day's maximum. Where does that go?"

{{figure: twist-pricing-rules}}

Not in branches inside `fee`. Do what ChargerFirst does: let one rule hold another, all with the same `fee` method.

- FreeStart, on the outside, returns nothing for a short stay. For a longer one it asks DailyCap.
- DailyCap splits the stay into pieces of 24 hours. It asks Pricing about each, with a ticket that starts where the piece does, and never charges more than the maximum for one.

ParkingLot puts the three together once. Garage, Spot, Ticket and the pickers don't change.

The order matters. With FreeStart on the inside, it would be asked about every piece. Someone who stays a day and ten minutes would get the last ten free, and free minutes are for the start.

Then ask what the words mean. Does a longer stay pay from its first minute, or only after the free ones? Is a day a date, or 24 hours from arrival, as we took it?

### The level closest to the entrance {#nearest-level}

"Drivers want a spot on the level closest to the entrance. How would you add that?"

{{figure: twist-nearest-level}}

A level is now a fact that matters, so Spot gets one, and the garage sets it by name, as it does a charger. The rule is a third picker, NearestLevel. It takes the levels nearest first, and hands SmallestFit only the spots of one level at a time. The first spot found wins.

SmallestFit, Ticket, Pricing and `admit` stay the same.

Ask which wins when they disagree: the nearest level, or the smallest size? In our rule the level wins, so a small car may take the last large spot there.

### A second garage {#two-garages}

"The company buys a second garage. How would one ticket system cover both?"

{{figure: twist-two-garages}}

Nothing in our code says there's only one Garage. So ParkingLot can hold two, and Spot, Ticket, the pickers and Pricing stay as they are.

But both garages have an S-1. So every call that names a spot or a size must now say which garage it means, and so must the gates when they park a car.

At an exit we have only a plate. ParkingLot keeps a map from plate to garage, and that leads `leave` and `fee` to the right one. Writing the garage on the ticket wouldn't help: we'd need the garage to find the ticket.

"Parked only once" now spans both. Each garage's lock guards its own cars, so one plate could enter both at the same moment.

So claim the plate first: put it in the shared map if it isn't there, as one step. Then ask the garage for a spot, and take the claim out if there's none. On the way out, the garage frees the spot first, and the claim goes last.

### When each gate is its own machine {#separate-machines}

"What if each gate runs on its own computer? And what if the program restarts?" One lock and one map in memory cover neither. Two machines don't share a lock, and a restart forgets every car in the garage.

{{figure: shared-record}}

So the open tickets and the spots move to one database that both gates use. Claiming a spot and writing its ticket become one transaction: both are saved, or neither is. The database also holds two rules for us, whatever the gates do.

```sql
CREATE TABLE open_tickets (
    plate TEXT PRIMARY KEY,
    spot  TEXT NOT NULL UNIQUE REFERENCES spots(name),
    since BIGINT NOT NULL
);
```

Each open ticket is a row, one line of this table. PRIMARY KEY allows one row for each plate, and UNIQUE one for each spot. REFERENCES says the spot must be one we have.

Say both gates choose S-1. One row goes in and the other is refused, so that gate looks again and takes the next spot. If it's the plate that clashes, the car is already in, and the gate turns it away.

With that table, a spot is taken when it has an open ticket, so we needn't store "taken" at all. Leaving deletes the row.

Rates and chargers move to the database too. In memory, they'd be lost in a restart: every fee would be 0, and no spot would have a charger. Two gates could also disagree about them. The database's clock supplies the minute too, not each gate's own.

The rules stay as they are: they still read a list of spots. What's new is a search that can lose, so `admit` tries again when it's refused.

If the database can't be reached, no gate can give out a spot safely. The driver sees "please wait", or staff wave cars in and write plates down. Say which you'd want: an open gate can overfill the garage.

### When looking through every spot is too slow {#huge-garage}

First ask whether it is. A few hundred spots take far less time than a barrier takes to lift, so measure first.

With very many spots, keep the free ones of each size in a heap, a pile that always has its lowest number on top.

{{figure: by-size}}

Parking then looks at the tops of three heaps at most. Leaving puts the number back, and the heap moves it to its place. Keep numbers in it, not names: as text, S-10 sorts before S-2.

The price is a second record of what's free. It must change with the spot, under the same lock. And a picker now asks the heaps instead of reading a list, so every rule we wrote changes once.

Spots with chargers need heaps of their own, or ChargerFirst is back to a search. Then `addCharger` on a free spot must pull it out of the middle of a heap, which a heap can't do quickly. Use a sorted set, which can drop any entry. Or leave the old entry there, and skip it when it reaches the top.

### In a machine coding round {#coding-round}

You have two hours, and the code has to run. The reviewer sees the file tree before any code, so give each job a file named after it.

- The class the callers use: `solution.py`, or `ParkingLot.java`.
- The spots, the open tickets and the way in and out: `garage.py`, or `Garage.java`.
- The two records: `models.py`, or `Spot.java` and `Ticket.java`.
- The ways to choose: `picking.py`, or `SpotPicker.java`, `SmallestFit.java` and `ChargerFirst.java`.
- The fee: `pricing.py`, or `Pricing.java`.

{{timeplan}}

Get parking and leaving right before any pricing. In this round, take the rule out of `admit` from the start: you know the change is coming, and it's a few lines. Keep the last minutes for a live change, one the reviewer asks for while you're there.

Write a small demo that runs Lena's afternoon: Tom, Ivy, Lena, her plate read twice, Sam, Tom leaving, and Lena's fee. Print each answer and the free counts. The reviewer runs that first.

Then expect these.

- "Where would I add a new way to choose?" In a new class beside ChargerFirst, with a `pick` of its own. ParkingLot hands it in, and step 9 shows the shape.
- "Why is there no Vehicle class?" Ask what it would do, as step 2 does.
- "Why is the garage handed its rule with each car?" Both kinds of car share one garage, as step 8 says.
- "How would you test a fee alone?" Write that test: one ticket, no garage. Step 6 says why it's enough.

### In an implementation round {#stage-by-stage}

Here you write the code against tests. The work comes in three parts, and each adds to the last without rewriting it. Read the code in the steps as the finished version.

**Park and leave** is steps 1 to 5. Parking looks through the spots once, and leaving is one lookup. You may write `pick` as a class of its own here already, as step 8 does. These tests catch people:

- a plate that's already parked, and the same plate after it has left
- a size that isn't one of the three, in park and in the free count
- leaving twice, and leaving without having parked
- a small car in a bigger spot: which count goes down?

**Fees** is steps 6 and 7. A fee is two lookups and one sum. These tests catch people:

- stays of 0, 60 and 61 minutes
- a size with no rate yet, and a rate changed in the middle of a stay
- a small car in a medium spot, and a fee asked after leaving

**Charging spots** is steps 8 and 9. Choosing makes a few passes over the spots at worst, so it still grows in step with the garage. These tests catch people:

- a charger added twice, on a spot that doesn't exist, or under a parked car
- no charger free, or none big enough: the car parks like any other
- an electric car whose plate is already parked
