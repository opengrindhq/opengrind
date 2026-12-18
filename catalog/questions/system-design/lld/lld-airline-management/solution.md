## The question {#question}

An airline sells seats on its flights. Each flight flies one aircraft model, and many flights fly the same model.

A passenger books a seat in a cabin, sometimes at a fare. They may cancel and get some money back. And the airline may move a flight to another aircraft.

{{figure: airline}}

We'll follow one day. The airline has one model so far, the Mini: one business row and two economy rows, four seats a row. Two flights fly it, OG1 and OG2.

On OG1, Priya books economy, and then Tom does. Prices arrive, and Lena buys a cheap saver seat. Omar buys a flex seat in business.

Tom cancels, and Kofi takes his place. Late in the day, OG1 moves to a bigger aircraft.

Here's one problem to keep in mind. By evening OG2 has one economy seat left, 3D. Ben and Mia press buy at the same moment, from two phones, so two calls run at once. Each looks for the first free economy seat, and each finds 3D.

Who gets it, and what does our code do? Step 10 answers it.

{{figure: one-seat}}

## What we're building {#scope}

Ask before you draw a class. These answers decide most of the design.

| You ask | They say |
|---|---|
| How are seats named, and which seat does a passenger get? | Four a row, A to D. Business rows come first from row 1, and economy carries on. A passenger gets the lowest free seat of the cabin: lowest row, then A to D. Nobody picks a seat. |
| Do two flights on the same aircraft model share anything? | The seat map only. Each flight sells its own seats. |
| Can a full cabin sell from the other cabin, or a passenger hold two seats? | No to both. A full cabin is full, and a passenger has one seat on a flight. |
| How are prices set, and what does a booking remember? | For each flight, cabin and fare type, flex or saver, in whole cents above 0. A booking keeps the price it was sold at. A seat booked without a fare paid 0. |
| What comes back on a cancel? | Flex gets everything back. Saver gets a quarter, rounded down to a whole cent. A booking that paid nothing gets nothing. The seat goes back on sale. |
| What happens when a flight changes aircraft? | Everyone keeps their cabin and gets the lowest free seat on the new map, in the order they booked. If any cabin doesn't fit, nothing changes. |
| What comes back for a flight, a model or a booking that isn't there? | Nothing throws. False, the empty string, 0 or -1, as each method says. |
| Can two sales arrive at once? | The tests make one call at a time. Be ready to say how the last seat is sold only once. |

So we build five things.

- Sell the lowest free seat of a cabin on a flight, and never the same seat twice.
- Keep each flight's seats its own, though many flights share one aircraft model.
- Sell a seat at a fare, and remember the price paid.
- Cancel a booking, free its seat, and refund by the fare's rule.
- Move a flight to another aircraft and reseat its passengers, or change nothing.

A few promises sit above those. A request that is turned away changes nothing, and nothing throws. Money is whole cents.

The same calls give the same seats in Java and in Python, after a swap too. A new fare type is a new class, not a new branch. And two buyers with one last seat end with one sale.

We leave out payment, tickets and check-in. There are no dates, times or routes: a flight is an id and an aircraft model. Trips of several flights wait for Go deeper.

Nobody chooses a seat, and we never sell more seats than there are. A passenger is only a name.

## Step 1: Start with one flight's seats {#one-flight}

Priya books economy on OG1, and then Tom does. Nothing yet hands Priya a seat, or remembers that it's hers, so Tom could be given the same one.

> Think first: Seat 2A on OG1 has just been sold. Which object should know that?

The prompt names a lot of things: flights, legs, aircraft, cabins, seats, passengers, fares and bookings. It's tempting to draw a box for each. Start instead with the one fact that must never go wrong: seat 2A on OG1 is taken.

{{figure: nouns}}

That fact belongs to a seat. So Seat is a small class: its name, its cabin and a taken flag.

Ask what a Passenger class would do that the word "Priya" can't, and the answer is nothing yet. A cabin is the same. A business seat behaves exactly like an economy seat, so a cabin is only a word on the seat.

The seats belong to a flight. Flight holds them in one list, in the order they're handed out: lowest row first, then A to D. For now it writes out its own twelve seats when it's made.

{{figure: scan}}

Booking is then one scan, from the front: the first seat of the cabin that isn't taken.

Priya asks for economy. The scan passes the four business seats and stops at 2A. Tom asks next, the scan passes 2A, which is taken, and stops at 2B. Six economy seats are left, and four business.

{{code: Flight.firstFree}}

Counting the free seats is the same walk, adding one for each free seat of the cabin.

{{code: Flight.freeCount}}

Each booking reads the list from the front. A flight has a few hundred seats at most, so the scan costs nothing worth saving, and the order of seats lives in one place.

A full cabin returns nothing, even when the other cabin has room. We were told a full cabin never sells from the other one.

But OG2 flies the same Mini. Where do its seats come from, and does Priya's 2A show up there too?

## Step 2: Copy the seat map for each flight {#seat-plan}

OG2 flies the same Mini as OG1. Say we keep the seats on the aircraft, so both flights use one list. Then OG2 shows 6 free economy seats before anyone has booked it, since Priya's 2A and Tom's 2B are taken there too.

> Think first: OG1 and OG2 fly the same model. What can they share, and what must each keep for itself?

{{figure: shared}}

Two flights share the shape of the aircraft: how many rows each cabin has, and how the seats are named. They don't share who sits where.

| Option | Verdict |
|---|---|
| Taken flags on the aircraft's seats, used by every flight on that model | Breaks: OG2 shows 6 free economy seats after two sales on OG1 |
| One shared list of seats, and a set of taken seat names on each flight | Works at a cost: every scan reads two things, and a flight that changes aircraft must swap one and keep the other in step |
| A fresh list of seats for each flight, made from the plan | Our pick |

So an aircraft model is a plan, not a set of seats. Aircraft keeps its model name and how many rows each cabin has, and it remembers nobody.

{{figure: rows}}

Its one job, makeSeats, writes out a fresh list. Business rows come first, numbered from 1. Economy rows carry on from the next number. Each row gets four seats, A to D.

{{code: Aircraft.makeSeats}}

Each flight calls it once, when the flight is added, and keeps the list as its own. Now OG2 shows 8 free economy seats, and a sale on OG1 can't touch it.

The cost is a copy of every seat for every flight: a few hundred small objects each. That's cheap, and the flight that owns them is the only place a seat's state can change.

Now Priya taps book a second time. The scan finds 2C free and takes it, and nothing can say which seat is hers.

## Step 3: Remember who sits where {#bookings}

Priya taps book again, after Tom has booked. The scan hands her 2C as well. She now holds two seats, OG1 shows 5 free economy seats instead of 6, and when someone asks for Priya's seat there's nothing to read.

> Think first: Priya taps book twice. What must the flight check, and in what order with taking the seat?

A sale needs a record of its own. Booking holds the passenger's name and the seat. The flight keeps its bookings in a map by passenger name, so "has Priya booked?" is one lookup, and her seat is read straight from her booking.

The order of the work matters as much as the record, as {{fig:double-tap}} shows.

{{figure: double-tap}}

Take the seat first and check after, and the second tap is turned away with 2C already marked taken. 2C stays taken, and nobody holds it. So book runs every check before it changes anything: no booking for this name yet, and a free seat in the cabin. Only then does it mark the seat and write the booking.

{{code: Flight.book}}

The last two arguments, the fare type and what was paid, arrive in step 5. Until then they're empty and 0.

Priya's second tap now finds her booking, and returns nothing: null in Java, None in Python. No seat was touched, and 6 economy seats are still free. Tom asks for his seat, and the flight finds his booking, which says 2B.

Why not a seat field on a Passenger class? Priya may fly OG1 and OG2, so it would become a map of seats by flight. And the flight still couldn't see who has booked it.

The cost is one small record for each sale, found by name. But a flight can only check itself. A booking on OG9, which doesn't exist, has nobody to turn it away.

## Step 4: Give flights and aircraft an owner {#schedule}

Requests arrive that no flight can answer. A booking names OG9, and there's no OG9. Another asks for a cabin called first. A flight is added on a model called Jumbo that was never added, and OG1 is added a second time.

> Think first: Someone books a seat on OG9, which doesn't exist. Which class notices, and what comes back?

No flight can say that another flight doesn't exist. So add the class that knows every model and every flight: Schedule. It keeps both in maps by name.

The schedule runs the checks that need that view. The flight exists, the model exists, the new id isn't taken, the passenger's name isn't empty, and the cabin is one of the two. Then it hands the request to the flight, which checks only what it alone can see: an earlier booking, and a free seat.

{{figure: checks}}

Adding a flight shows the shape. Find the model, check the id, then make the flight, which makes its own seats.

{{code: Schedule.addFlight}}

Adding a model is the same: a name that is new and not empty, and row counts of 0 or more. A model with no business rows is fine.

The tests call one thin class, Airline. It passes each call to the schedule, and turns null or None into each method's own empty answer. That kind of thin front, which only passes calls on, is a **facade**. It lets the classes behind it change while callers keep one small surface.

One small helper does most of the turning. It takes a booking and gives its seat's name, or the empty string when there's no booking. seatOf, which asks for a passenger's seat, is one line around it.

{{code: Airline.seatOf}}

{{fig:front}} shows each question about something that isn't there, and the empty answer it gets. Nothing throws, because no class has to.

{{figure: front}}

Every call now passes through two more classes. And a flight trusts its caller: handed a cabin called first, it would scan, find nothing, and say nothing is free. So every request must come through the schedule.

So far every seat was sold for nothing. Prices arrive, and a booking has to remember one.

## Step 5: Keep the price on the booking {#fares}

OG1's economy saver price is set to 8999 cents, and Lena buys: 2C. Then the price goes up to 9499. If her booking only names its fare and looks the price up when asked, it now says she paid 9499.

> Think first: The saver price goes up after Lena has bought. What should her booking say she paid, and where does that number live?

{{figure: receipt}}

There are two facts here, and they live in two places. A flight keeps its prices, one for each cabin and fare type, and a new price replaces the old one. A booking keeps the fare type it was sold under and the cents it paid. Those are copied in at the moment of sale, as a plain number.

{{figure: prices}}

Changing a price later changes the flight's table, never a booking. Lena's booking still says 8999.

The flight's table is a map from cabin and fare type to cents. A price that was never set reads as 0.

{{code: Flight.setFare}}

{{code: Flight.price}}

set_fare checks the flight, the cabin, that the fare type is flex or saver, and that the price is above 0. A price of 0 or below returns false and changes nothing.

The schedule's book now asks the flight for the price before it books. A price of 0 means none is set, so nothing is sold. Kofi asks for economy flex, which has no price, and gets the empty string. A fare name that isn't flex or saver never gets a price, so it's turned away the same way.

{{code: Schedule.book}}

A seat booked with plain book has no fare type and paid 0, like Priya's. Omar buys business flex at 29999 and gets 1A, paid 29999.

{{code: Airline.farePaid}}

Money is whole cents in an int. Prices and refunds are counted, never measured, so a decimal type would only bring rounding where there should be none. Step 7 shows the cent a double loses.

Every booking now carries two more fields, and each flight one table entry for each cabin and fare type. But Tom wants to cancel, and nothing yet takes a booking away.

## Step 6: Give the seat back {#cancel}

Tom cancels. His booking must go, and 2B must be sold again. Otherwise OG1 flies with a seat nobody can buy.

> Think first: Tom cancels 2B. What does the flight change, and which seat does the next economy buyer get?

Cancel is book run backwards. The flight takes Tom's booking out of its map by name. Then it clears the taken flag on the seat that booking points to. It hands the booking back, so the caller can work out a refund from it.

{{code: Flight.cancel}}

That's all. The scan from the front already finds the gap, as {{fig:gap}} shows.

{{figure: gap}}

Before the cancel, Priya, Tom and Lena fill the first three economy seats. Tom cancels, and 2B is free again, so 6 economy seats are free.

Kofi buys saver next. The scan stops at 2B, not 2D, and he pays 9499, the price set now.

Tom has no booking now. If he books again it's a new booking, at whatever price is set then. A second cancel from Tom finds nothing and returns -1.

Could we mark the booking cancelled and keep it? Then every check must skip cancelled bookings, and a passenger who books again has two under one name. Nothing we were asked for needs the old one, so it goes.

Tom gets back 0, since he paid nothing. But Lena paid 8999 at saver, and Omar 29999 at flex, and the two fares give back different amounts.

## Step 7: Let each fare type own its refund {#refund-rule}

A flex booking gets everything back, and a saver booking gets a quarter, rounded down. Write that as an if on the fare's name in cancel, and each new fare type opens cancel again. It opens set_fare too, which keeps its own list of the names.

> Think first: Flex and saver give back different amounts. Where does each rule live, and what number does it read?

| Option | Verdict |
|---|---|
| An if on the fare's name in cancel | Works at a cost: fine for two, but each new fare edits cancel, and set_fare keeps its own copy of the names |
| An enum of fare types, with a switch for the refund | Works at a cost: one list of names, but the switch is still edited for every new fare |
| A rule object for each fare type, found by name | Our pick |

So make the rule an object. FareRule is an interface, a type that names the methods a class must have, with one method: refund. Given what was paid, it says what comes back. Python needs no such type: any object with a refund method will do.

Flex returns all of it. Saver returns paid times 25, divided by 100, in whole numbers, which rounds down. The airline keeps the part of a cent left over.

{{code: Flex}}

{{code: Saver}}

In Java the product is worked out in a long, so a large price can't overflow an int.

Money in a double is the quick answer people reach for, and here it loses a cent. Take a fare of 64.24 dollars. A quarter of it, in cents, comes out as 1605.9999 in a double.

Rounded down, that's 1605 cents, a cent short. In whole cents the same sum is exact: 6424 times 25, divided by 100, is 1606.

The schedule keeps one rule for each fare type's name. That map replaces step 5's list of valid names, so set_fare now asks the map.

{{code: Schedule.setFare}}

On a cancel, the schedule looks up the rule the booking names, and asks it about the booking's own paid. No rule, as for a seat booked without a fare, means 0.

{{code: Schedule.refund}}

{{figure: refunds}}

Lena paid 8999 at saver. Times 25, divided by 100, that's 2249, a quarter of what she paid, not of today's 9499. Omar paid 29999 at flex and gets 29999. Tom and Priya booked without a fare, and get 0.

Airline puts the two halves together: the flight gives the booking back, and the schedule says what it's worth.

{{code: Airline.cancel}}

This shape is the **strategy pattern**: rules with the same method in classes of their own, so one can be swapped for another. A new fare type is a new class and one entry in the map. Cancel, set_fare, Flight and Booking don't change.

The cost is two small classes and an interface for two lines of arithmetic. That pays off with the third fare type.

Late in the day the airline moves OG1 to another aircraft. Every booking points to a seat that's about to disappear.

## Step 8: Check everyone fits before moving anyone {#swap-fits}

The airline wants OG1 on the Coach: no business rows, four economy rows, 16 seats for 4 bookings. Omar holds a business seat, and the Coach has none. Moved one by one, Priya and Lena are already in new seats when Omar finds nowhere to go.

> Think first: The new aircraft has more seats than the old one. Is that enough to swap, and what do you check first?

{{figure: half-moved}}

{{fig:half-moved}} moves them in the order they booked. Priya takes 1A on the Coach, and Lena 1B. Then Omar needs a business seat, and there isn't one. The swap says -1, and the flight is half moved: two passengers on seat names of the Coach, two on the Mini's.

Totals don't decide it either. The Coach has more seats than the Mini, and still can't take Omar.

So count first, and change after. For each cabin, count the flight's bookings in it, and the new plan's seats in it. If any cabin is short, return -1, and nothing has been touched.

{{figure: fit}}

OG1 to the Coach: business has 1 booking and 0 seats. It's short, so the answer is -1.

OG1 is still on the Mini, and every passenger is still in their old seat.

A change like that, which happens in full or not at all, is **atomic**. Here that comes for free, because nothing is written until every cabin has been counted.

The schedule finds the flight and the model, and asks the flight to reseat. The flight's answer is all or nothing.

{{code: Schedule.swapAircraft}}

The count is the first half of the flight's reseat, which the next step shows whole.

{{figure: twist-swap}}

What the swap changes: the flight's aircraft and seats, and each booking's seat. What it doesn't: who has booked, their cabins, what they paid, their refund rules, and every other flight. The Mini's plan is untouched, so OG2 keeps flying it.

The cost is one count of the bookings before the move, a few hundred at most. Now OG1 moves to the Midi instead, and every cabin fits. Its economy rows now start at row 3. Who gets 3A, 3B and 3C?

## Step 9: Reseat in the order they booked {#reseat-order}

OG1 moves to the Midi: two business rows, then two economy rows from row 3. Kofi sits in 2B, ahead of Lena in 2C, but Lena booked first. Walked from a plain hash map, a table that finds a value by its key, Java and Python would seat them differently.

> Think first: Lena booked before Kofi but sits behind him. After the swap, who gets 3B, and why?

{{figure: reseat}}

Two quick answers fail. Reseat by old seat, and Kofi in 2B takes 3B ahead of Lena. Keep each old seat name where the new map has one, and Priya in 2A lands in a business seat, since row 2 is business on the Midi.

The rule we were given is the booking order. Going through the bookings in the order they were made, each passenger takes the lowest free seat of their cabin.

So the flight's bookings must remember the order they were added in, their **insertion order**. Python's dict already keeps it. In Java that's a LinkedHashMap, a map that keeps its entries in the order they were added. A plain HashMap may hand them back in any order.

A cancel takes a booking out, and a new booking goes on the end. So if Tom booked again, he would come last, behind Kofi.

{{code: Flight.reseat}}

The flight takes a fresh list from the new plan, then walks its bookings once. Each gets the first free seat of its cabin, and only the booking's seat is replaced. Its old seat still says the cabin, so the flight reads that before it swaps the seat in.

Booking order is Priya, Lena, Omar, Kofi. Priya, in economy, takes 3A, and Lena takes 3B. Omar, in business, takes 1A. Kofi takes 3C.

The swap returns 4, and OG1 now has 5 economy seats and 7 business seats free.

Lena then cancels, and gets back 2249, as she would have before the swap. Her booking kept what she paid.

The cost: passengers get new seats even when their old one exists on the new map. A swap to the same model reseats too. Before Lena's cancel, OG1 moved back onto a Mini would put Lena in 2B and Kofi in 2C.

So far every call came one at a time. OG2 is down to its last economy seat, and two buyers press at once.

## Step 10: Sell the last seat once {#last-seat}

This is the problem from the start. OG2 has one economy seat left, 3D. Ben and Mia press buy at the same moment, and two calls run at once. Both scans see 3D free, both mark it, and both are told 3D.

> Think first: Ben and Mia both press buy on OG2's last seat. What does our code do, and what one change stops it?

{{figure: race}}

{{fig:race}} lays the two calls side by side. Each checks for an earlier booking, finds none, and scans. Both scans run before either marks the seat, so both find 3D. Both mark it and write a booking, and OG2 has sold one seat twice.

The result depends on which call gets there first, and by how much. That's a **race condition**: a result that depends on which of two callers gets there first.

Looking for a free seat and taking it must be one atomic step. So only one call may be inside a flight at a time. Each call runs on its own thread, a line of work the computer runs alongside others. A lock lets only one call in: only one thread can hold it, and the others wait for it. The question is what it covers.

| Option | Verdict |
|---|---|
| A lock on each seat | Breaks: Priya taps twice, both calls find no booking for her, and each locks a different free seat. She holds two, and one stays taken for ever |
| One lock for the whole airline | Works at a cost: correct, but every flight's sales wait in one line, and a big swap holds them all |
| One lock on each flight, held for the whole call | Our pick |

Lock only the scan, and mark the seat after letting go? Then Mia's scan runs in the gap, still sees 3D free, and both are sold it. Check the free count first, and refuse at 0? Both read 1, both go on, and it's the same check and act with a different name.

So the lock covers everything done to that flight, from the passenger check through the price, the scan, the mark and the booking. Here is the same book as in step 5, with the lock added. In Java, `synchronized (flight) { ... }` takes the flight's own lock, runs the block, and lets go. In Python, the flight makes a lock when it's built, and `with flight.lock:` holds it for the indented block.

```java
Booking book(String flightId, String passenger, String cabin, String fareType) {
    Flight flight = flights.get(flightId);
    if (flight == null || passenger.isEmpty() || !Aircraft.CABINS.contains(cabin)) {
        return null;
    }
    synchronized (flight) {
        if (fareType == null) {
            return flight.book(passenger, cabin, "", 0);
        }
        int price = flight.price(cabin, fareType);
        return price == 0 ? null : flight.book(passenger, cabin, fareType, price);
    }
}
```

```python
def book(self, flight_id, passenger, cabin, fare_type):
    flight = self.flights.get(flight_id)
    if flight is None or not passenger or cabin not in CABINS:
        return None
    with flight.lock:  # threading.Lock(), made in Flight's __init__
        if fare_type is None:
            return flight.book(passenger, cabin, "", 0)
        price = flight.price(cabin, fare_type)
        return None if price == 0 else flight.book(passenger, cabin, fare_type, price)
```

{{figure: race-locked}}

{{fig:race-locked}} runs the same moment again. Ben takes OG2's lock: no booking for Ben, the scan finds 3D, it's marked, and the booking is written. He lets go. Mia takes the lock, finds no booking for Mia, scans, finds no economy seat, and gets the empty string.

The schedule's cancel, its swap, set_fare and the three reads take the same lock, once each. Without it a read could see a seat marked and its booking not yet written. Flight's own methods never take it, so no call takes it twice and waits on itself.

A sale on OG1 never waits for one on OG2. The cost is that sales on one flight go one at a time. Sales on one flight are rare enough for that short wait.

The schedule's maps need care too, since a flight can be added while another is sold. In Java, make them ConcurrentHashMap, a map many threads can read and change at once. In Python, give the schedule a lock of its own, held only while a map is read or changed.

Adding a flight checks that the id is free, then puts it in. Those two must be one step, or two calls add OG3 at once. In Java that's putIfAbsent; in Python, hold the schedule's lock around both. And never take the schedule's lock while holding a flight's, or the other way round, so no two calls wait on each other.

The whole code at the end of this page is what the tests run. They make one call at a time, so it leaves the locks out on purpose. Where buyers call at once, add them as above.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Read it from the top. Callers talk to Airline, which only passes calls on. Schedule knows the models, the flights and the fare rules, and checks what comes in.

Each Flight owns its seats, its prices and its bookings, in the order they were made. Aircraft is a plan that writes out seats. A Booking keeps its seat, its fare type and what it paid. A FareRule says what comes back, and there are two of them.

Here's Kofi's saver booking through all of it.

{{figure: buy}}

And Lena's cancel, after the swap.

{{figure: give-back}}

Each class has its own reason to change. A new rule about who may book opens Schedule, and a new way to hand out seats opens Flight. A new fare type is a new class and one line in Schedule. A new seat layout opens Aircraft.

Everything lives in memory, so a restart loses every sale. *When the seats live in a database*, in Go deeper, says what a stored version keeps.

## In the interview {#interview}

Talk the design through, and write only the methods that carry a rule. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: seat names, cabins, fares, what's left out |
| 12 | Steps 1 to 4: seats, the copy for each flight, bookings, the schedule |
| 8 | Steps 5 and 6: the price on the booking, and cancel |
| 6 | Step 7: a rule for each fare type |
| 8 | Steps 8 and 9: the swap |
| 6 | Step 10: the last seat |

Say early that the seats are the flight's, and why the aircraft only makes them. Write book and reseat in full, since those carry the rules people get wrong. The rest can be a name and a line of talk.

If time runs short, speak the fare rules rather than writing them: one interface, two classes, one map. But keep the swap's count before the move, which is the part interviewers look for.

Then expect a push or two. The usual ones are a flight the airline cancels, a new cabin, a new fare type and a trip of two flights. Go deeper answers each.

Two more come up. Asked to sell more seats than there are, say a cabin may take a set number of extra bookings. Those wait without a seat until someone cancels. That breaks the promise that every booking has a seat, so it opens Flight's book and reseat. If you're asked to let passengers choose, book takes a seat name and checks that one seat instead of scanning.

What each level should show:

{{levels}}

## Recap {#recap}

We started with twelve seats on one flight, and let each passenger break the design.

1. Priya and Tom need different seats: a Seat with a taken flag, in one list on the flight.
2. OG2 saw OG1's sales: an Aircraft that writes out a fresh list for each flight.
3. Priya tapped twice: a Booking, and every check before any change.
4. OG9 doesn't exist: a Schedule that owns the flights, and a thin Airline in front.
5. The price went up after Lena bought: the price paid, copied onto the booking.
6. Tom cancelled: take the booking out, clear the seat, and let the scan find the gap.
7. Two fares give back different amounts: a rule object for each fare type.
8. The Coach has no business seat for Omar: count every cabin before moving anyone.
9. Lena booked before Kofi: reseat in the order the bookings were made.
10. Ben and Mia want the last seat: one lock on the flight, held for the whole call.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

The first four are changes an interviewer may ask for. For each, name the classes that change, and the ones that don't, before any detail.

### The airline cancels a flight {#cancel-flight}

"Bad weather: the airline cancels OG1. What happens to its bookings?"

{{figure: twist-cancel-flight}}

Flight gets a cancelled flag, and book refuses once it's set. The schedule gets one new call, which takes the flight's lock and cancels every booking in one go. Each seat is freed, and each booking is refunded in full, whatever its fare. Airline passes one more call.

The fare rules stay as they are. Flex and Saver say what a passenger gets for cancelling their own seat. When the airline cancels, a different rule applies: everyone gets back what they paid. So the new call reads each booking's paid, and asks no FareRule.

Seat, Aircraft and Booking don't change. A swap of a cancelled flight should say -1, so swapAircraft checks the flag too.

### A cabin between business and economy {#new-cabin}

"Add premium economy, between business and economy. What changes?"

{{figure: twist-premium-cabin}}

A cabin is data: a name, a number of rows, and a place in the order. So the list of cabins in order gets one entry, between the two. That one list drives the seat numbering and the check of valid cabins.

Aircraft changes more than you'd hope. It holds two fields, business rows and economy rows, and Java's makeSeats picks between them by name. Both become rows by cabin, a map from cabin to rows. add_aircraft needs a third count, and a second method with the old two counts keeps today's callers working.

Flight's scan and count don't change, and neither does the swap's check, which already loops over the list of cabins. Booking and the fare rules are the same. Prices are already kept by cabin name, so a premium saver price needs no new code.

### A fare that keeps a fixed fee {#new-fare}

"Add a fare that refunds everything except a fixed change fee."

{{figure: twist-change-fee}}

This is the change step 7 was for. One new rule class: what was paid, less the fee, never below 0. The fee goes to its constructor, the code that runs when the object is made, in whole cents.

```java
class ChangeFee implements FareRule {
    private final int fee;

    ChangeFee(int fee) {
        this.fee = fee;
    }

    @Override
    public int refund(int paid) {
        return Math.max(0, paid - fee);
    }
}
```

```python
class ChangeFee:
    def __init__(self, fee):
        self.fee = fee

    def refund(self, paid):
        return max(0, paid - self.fee)
```

Then one more entry in the schedule's map of rules, in each language. set_fare accepts the new name with no edit, because it asks the map.

Flight, Booking, Seat, cancel, the swap, Flex and Saver don't change. A booking still keeps what it paid, so the fee comes off the right number.

### A trip of two flights {#two-legs}

"A trip has two legs, and the passenger must hold a seat on both or neither."

{{figure: twist-connecting-legs}}

Each leg stays an ordinary Flight with its own seats. What's new is a trip: one booking call that names two flights.

It must be all or nothing, as the swap was. So check both legs first: no booking for this name on either, a free seat in the cabin, and a price. Only then book both. A refusal leaves nothing to undo.

With locks, the trip holds both flights' locks at once, and the order matters. Say one trip takes OG1's lock and then OG2's, while a trip the other way takes OG2's and then OG1's. Each holds one and waits for the other for ever. Take them in one fixed order, by flight id, and that can't happen.

A refund sums what each leg gives back, by each leg's own fare rule.

### When the seats live in a database {#database}

In memory, a restart loses every model, flight, price and sale. A database keeps them all.

{{figure: tables}}

Five tables hold the same facts: aircraft, flights, each flight's seats, prices, and bookings. A booking row keeps its seat, its fare type and what it paid. Rows come back in no order of their own. So a bookings column records the order they were made, for the swap.

Unique keys do some of the lock's work. One booking for a flight and a passenger, and one for a flight and a seat, so a second write of either fails.

The lock becomes a write that only succeeds if the seat is still free.

```sql
UPDATE seats SET taken = true
WHERE flight = 'OG2' AND name = '3D' AND taken = false;
```

If it changes one row, the seat is yours. If it changes none, someone got there first, and the sale tries the next free seat or says no. Checking a version number on each write works the same way. Both are optimistic locking: no lock is held, and a clash is noticed at the write and tried again.

The seat's write and the booking's insert go in one transaction, a group of writes that are kept all together or not at all. Otherwise a booking refused by a unique key leaves its seat marked, and nobody holds it, as in step 3.

A swap then rewrites a flight's seats and its bookings' seats in one transaction, so a crash halfway leaves the old ones.

### In a machine coding round {#coding-round}

You have two hours, and code that has to run. One file for each job, named after the job. The reviewer opens the file tree before any code.

- The class the tests call: `solution.py`, or `Airline.java`.
- The models, the flights and the rules for who may book: `schedule.py`, or `Schedule.java`.
- One flight, with its seats, prices and bookings: `flights.py`, or `Flight.java`.
- The seat map, a seat and a booking: `models.py`, or `Aircraft.java`, `Seat.java` and `Booking.java`.
- The fare rules: `fares.py`, or `FareRule.java`, `Flex.java` and `Saver.java`.

{{timeplan}}

Get seats and bookings right before any price. A flight that never sells a seat twice beats a clever fare on one that does. Refunds come as rule objects from the start. The swap comes last, and keep time for a demo.

Write a small demo that runs OG1's day, call by call: Priya, Tom, the prices, Lena, Omar, Tom's cancel, Kofi, the two swaps. Print each answer, and the free seats after each call. The reviewer runs that first.

Then expect these.

- "Why are the seats the flight's and not the aircraft's?" Show OG2's free count, as step 2 does.
- "Where is the price kept?" On the booking, as paid, and step 5 says why.
- "Where would a new fare go?" One new class beside Flex and Saver, and one map entry.
- "What happens to a swap that doesn't fit?" Nothing, and step 8 shows the count that proves it.

### In an implementation round {#stage-by-stage}

The work comes in four parts, and each adds to the last without rewriting it. Read the code in the steps as the finished version: leave out what a later part adds until you get there.

**Flights and seats** is steps 1 to 4. A booking is one scan of a flight's seats. These tests catch people:

- a full cabin, which never sells from the other one
- a passenger's second booking on one flight
- two flights on one model, where a sale on one must not show on the other
- a flight, a model or a cabin that doesn't exist, and a model with no rows in a cabin

**Fares** is step 5. These tests catch people:

- a fare with no price set, which sells nothing
- a price raised after a sale, which leaves what was paid alone
- a price of 0 or below, and a fare type that doesn't exist

**Cancellations and refunds** is steps 6 and 7. These tests catch people:

- a second cancel of one booking
- saver rounding, which must go down to a whole cent
- a passenger who cancels and books again, who goes to the back of the order

**Aircraft swaps** is steps 8 and 9. These tests catch people:

- one cabin short, though the new model has more seats in all
- a swap to the same model, which still reseats
- the booking order after a cancel
