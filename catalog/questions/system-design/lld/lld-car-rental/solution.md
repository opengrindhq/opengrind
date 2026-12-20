## The question {#question}

Design a car rental service. Customers reserve a car of a chosen class, such as a compact or a van, at a branch for a range of days. Later they pick it up and return it, maybe at another branch. One car must never be promised to two customers for days that overlap. The price follows the days and the class of the car, and new price rules must be easy to add.

We'll follow one week at one company. It has two branches, north and south. North has two compacts, N-1 and N-2, and a van, V-1. South has one compact, S-1. Day 0 is a Monday, so days 5 and 6 are the weekend.

{{figure: week}}

{{fig:week}} shows the company before the first call. Ann books a compact at north for days 0 to 3, and Bo one for 2 to 5. Cy asks for 1 to 4, then 3 to 5. Bo cancels, and Di books the van for 4 to 9. The company sets its prices, and Ann drops her car at south.

Here's one problem to keep in mind. Cy's booking holds Ann's car, N-1, at north for days 3 and 4, straight after Ann's. Ann picks N-1 up on day 0 and returns it at south. On day 3 Cy comes to north, where N-2 stands free. What does her pick-up say, and what can she do? Step 10 answers it.

## What we're building {#scope}

Ask before you draw a class.

| You ask | They say |
|---|---|
| What is a date, and does the last day count? | A whole day number from 0. A booking from start to end holds the days from start up to but not including end, so 3 to 5 is days 3 and 4. end must be greater than start. |
| When do two bookings of one car clash? | When they share a day. Back to back is fine: one that ends on day 3 and one that starts on day 3 can share a car. |
| How do cars get in, and which car does a customer get? | addCar adds a car to a branch, once per plate, and none of plate, class or branch may be empty. Of the free cars of that class at that branch, the one whose plate comes first as plain text. |
| What makes a reservation fail, and how are reservations named? | An empty customer, bad days, or no free car. Ids are R-1, R-2 and so on in the order they are made. A refused request uses no number, and a cancelled reservation keeps its id. |
| How is a stay priced, and when? | Whole cents a day for each class; a rate not set is 0, and a negative one is ignored. The price is worked out when it is asked for, with the rates and rules in force then. |
| Which rules change the price? | Weekend days, days 5 and 6 of every seven, can cost a percent more, each day rounded down. A stay of at least some days can get a percent off the whole price, after the weekend extra, rounded down. |
| When can a car be picked up and returned? | Picked up on one of the reserved days, while the car is at the branch it was booked at. Returned at any branch that has had a car, and its days are free again at once. A car that is out is still at the branch it left. |
| What will change later? | More price rules, repairs and late returns, and maybe two companies on one system. |

So we build a service that books a car of a class for some days without ever promising it twice, cancels, prices a booking, and records pick-ups and returns. Price rules must come in without touching how bookings work.

Two promises sit above the rest. A refused call returns false, -1 or the empty string, changes nothing and never throws. And the same calls always give the same cars and answers.

We leave out accounts and payment: a customer is a name on a booking. Times of day, removing a car and changing its class are out too. Go deeper takes up repairs, a car that comes back late, a fee for young drivers, and two companies.

## Step 1: Say when two bookings share a day {#days}

Ann wants a compact for days 0 to 3, and Bo wants one for days 2 to 5. Cy wants one from day 3, the day Ann's ends. Which of them can share a car? Nothing yet can say.

> Think first: Ann holds a car for days 0 to 3. Can Cy have the same car from day 3, and how does the code decide?

{{fig:nouns}} says what each of the prompt's nouns becomes here. Start with the reservation: the hardest rule is about it.

{{figure: nouns}}

A rental gets no class of its own: step 9 makes it a state of the reservation. A Reservation is one car held for a range of days. It keeps its id, its customer, the car it holds, the branch it was made at, and two day numbers, start and end. The car is a Car, which step 2 brings.

A booking doesn't hold its end day, so 0 to 3 is days 0, 1 and 2. That's a **half-open range**: a range that holds its start day but not its end day. Ann's 0 to 3 ends where Cy's 3 to 5 starts, and no day is in both.

Two half-open ranges overlap when each starts before the other ends: two comparisons, with no special case for ranges that touch. The rule lives in one method, overlaps, so it is written once.

Each piece of code is shown in Java and in Python. Names are written the Java way here; Python spells them in snake_case, such as is_free.

{{code: Reservation.overlaps}}

{{figure: overlap}}

{{fig:overlap}} tries the pairs. Ann's 0 to 3 and Bo's 2 to 5 share day 2, and Ann's and Cy's 1 to 4 overlap too. Against Cy's 3 to 5, day 3 isn't before day 3, so there is no overlap.

Look at the last row. A request for 1 to 6 has neither end inside Bo's 2 to 5, yet it covers all his days. That breaks a common first try, which checks whether either end falls inside the old booking. Counting the end day as held breaks too: Ann and Cy would clash on day 3.

{{figure: map@days}}

The cost: two comparisons a pair. A range is two numbers however long the stay.

Two reservations can tell whether they clash. Nothing yet holds a car's reservations, or answers whether a car is free.

## Step 2: Let each car keep its own bookings {#car}

North has two compacts. Ann takes one for 0 to 3. Bo's 2 to 5 clashes with Ann's, so he needs the other. Cy's 3 to 5 can go back to back on Ann's car. A count of free compacts can't tell these apart.

> Think first: Ann has N-1 for 0 to 3. Where does the code look to know whether Cy can have N-1 from day 3?

| Option | Verdict |
|---|---|
| A count of free cars for each class and branch | Breaks: a count has no days in it. With both compacts booked, Ann for 0 to 3 and Bo for 2 to 5, it says none is left, and Cy's 3 to 5 is refused |
| A set, a collection with no repeats, of booked day numbers on each car | Works at a cost: one entry a day of the stay, and a cancel must remove each. A row of slots, one a day, would need 2000000000, since the tests book days that far out |
| Each car keeps its reservations and asks each one | Our pick |

{{figure: calendar}}

{{fig:calendar}} shows why a count fails. Once Ann and Bo have booked, it says two of two booked. Yet N-1 is free for Cy's 3 to 5, back to back with Ann.

The promise is to one car, so the car is the place to ask. A Car keeps its plate, its class, the branch it is at, and bookings: a list, in the order made, of the reservations on it.

isFree(start, end) asks each of those reservations whether it overlaps the days. It says yes only if none does. It also asks each one whether it is active. For now every reservation is; step 5 brings the ones that aren't.

{{code: Car.isFree}}

A reservation points at its car, and the car lists its reservations. Walk the week. N-1 holds Ann's booking, so it isn't free for Bo's 2 to 5, and Bo goes to N-2. Neither car is free for Cy's 1 to 4. For her 3 to 5, N-1 says yes, and then lists both Ann's and Cy's.

One list of every reservation, filtered by car, works at a cost: every check reads every booking in the company. A subclass for each class of car, Compact and Van, works at a cost too. They differ only by a name, which a word on the car already holds.

{{figure: map@car}}

The cost: a check reads every reservation ever made on that car. Step 5 makes the old ones say they no longer count.

One car can say whether it is free. Nothing yet holds all the cars, or picks one of a class at a branch.

## Step 3: Find a free car of a class at a branch {#fleet}

Ann asks for a compact at north, not for N-1. Something must hold every car and find the free ones of her class at her branch. It must also choose one the same way every time, or no test has one right answer.

> Think first: North has two free compacts. Which one does Ann get, and why must it always be that one?

A Fleet holds every car in a map by plate. A map is a lookup from a key to a value: here the key is the plate, and the value its car. The fleet also keeps a set of the branch names it has seen.

| Option | Verdict |
|---|---|
| Any free car, in the order the map gives | Breaks: that order depends on the language and on the order the cars were added, so Python and Java could hand Ann different cars |
| A list of cars for each class and branch | Works at a cost: the search is shorter, but a car returned at another branch must move between lists |
| One map by plate, walked in plate order | Our pick |

add puts a car in, and its branch into the set. It refuses a plate it already has, or an empty word. Step 10 shows it, where the set is used.

freeCars first checks the days: start 0 or more, and end after start, so a bad request finds nothing. Then it walks the cars in plate order and keeps each one of the class, at the branch, that isFree.

{{code: Fleet.freeCars}}

Java's map is a TreeMap, kept sorted by its keys; Python sorts the plates on each walk. Plate order is plain string order, so N-10 comes before N-9. What matters is that it's fixed, and the same in both languages.

firstFree takes the first car of that list, or none.

{{code: Fleet.firstFree}}

{{figure: search}}

{{fig:search}} follows Ann's request. N-1 and N-2 match, and N-1 comes first. S-1 is at the wrong branch and V-1 is the wrong class, so neither is asked whether it is free.

CarRental's available is the length of the same list, so it can never disagree with what reserve finds. A count of its own would be one more thing to keep right. Before any booking, compacts free at north for 0 to 3: 2. Vans at south: 0. Days 3 to 3: 0, not an error. Adding N-1 again, as a van at south: false.

{{figure: map@fleet}}

The cost: each search walks every car in the company and each one's bookings.

The fleet can find the car. Nothing yet makes the reservation, gives it an id, or adds it to the car.

## Step 4: Make every reservation in one place {#reserve}

Ann's booking needs an id, R-1, and must be added to N-1's list. Cy's first request is refused, and a refused request must use no id. Nothing yet makes a reservation, or numbers them.

> Think first: Cy's first request is refused, and her second succeeds. Which id does the second get, and why not R-4?

A new class makes reservations and keeps every one by id: Bookings. reserve checks the customer isn't empty and asks the fleet for the first free car. Only then does it make the id, R- and one more than the reservations made so far. The reservation goes into the car's list and into Bookings' map.

{{code: Bookings.reserve}}

So a refusal changes nothing and uses no number. Bookings never compares days: it asks the fleet. get finds a reservation by its id.

{{figure: reserve-flow}}

{{fig:reserve-flow}} numbers Ann's call. CarRental passes it to Bookings (1). Bookings asks the fleet for a first free compact (2), and the fleet asks N-1 (3), which says yes (4). The fleet hands N-1 back (5), Bookings makes R-1 and adds it (6), and R-1 goes back (7).

Then the other requests:

| Request | Returns | Car |
|---|---|---|
| Bo, 2 to 5 | R-2 | N-2 |
| Cy, 1 to 4 | the empty string | none, and no id used |
| Cy, 3 to 5 | R-3 | N-1 |

Now north has no compact free for 0 to 3 or for 3 to 5, and two for 5 to 7.

A counter that moves on at every request breaks. Cy's refused 1 to 4 would use R-3, and her 3 to 5 would be R-4. Checking the days again in Bookings works at a cost: the overlap rule would live in two places, and the day they differ is a double booking.

The tests call a class named CarRental, so it must exist too. We'll call it the front: the class the tests call. It passes each call on, and turns a missing result into the answer the tests expect, here the empty string.

{{code: CarRental.reserve}}

The other calls pass on the same way. CarRental holds one rule of its own, in quote, which step 6 shows. That makes it a **facade**: one small class in front that passes calls on, so the classes behind it can change.

{{figure: map@reserve}}

The cost: every call passes through one more class, the front. The id is worked out from the size of the map.

Bo wants to cancel R-2. Deleting it would free N-2, but the next id would then repeat.

## Step 5: Mark a booking cancelled, and keep it {#cancel}

Bo cancels R-2, and N-2 must be free for days 2 to 5 at once. Delete it from the map, though, and the next id is worked out from a smaller map. It comes out R-3, which Cy already holds.

> Think first: Bo cancels R-2. What changes, so that N-2 is free and no id ever repeats?

A cancelled reservation stays, and says it no longer counts. Each reservation gets a state, a word for where it is in its life, starting as booked. cancel works only on a booked one, and sets it to cancelled; anything else returns false.

{{code: Bookings.cancel}}

A reservation is active while it is booked, and later while its car is out. isFree has asked active since step 2, so the days are free the moment the state changes.

{{code: Reservation.active}}

Nothing is removed from the car's list or the map, so ids never repeat. Bo cancels R-2: true. Again: false. R-9: false. Now compacts free at north for 2 to 5: 1, N-2, whose list still holds Bo's, cancelled.

{{figure: lifecycle@cancel}}

{{fig:lifecycle}} shows the two states so far, and the one call between them. A fixed set of states, and the only calls that move between them: that's a **state machine**. Two more states come with pick-up and return.

Deleting the reservation breaks: the map shrinks to two, so the next id is R-3 again. A separate list of cancelled ids works at a cost: every check looks in two places.

{{figure: map@cancel}}

The cost: the lists keep every reservation, cancelled ones too, so a check reads past old ones.

The bookings stage is done. Nothing yet says what any of them costs.

## Step 6: Price a booking when it is asked for {#rates}

The company sets 4000 cents a day for a compact and 9000 for a van. Ann's three days must cost 12000. And when a rate changes after a booking, the quote must use the new one.

> Think first: Ann booked when a compact was 4000 a day, and the rate is now 5000. What does her quote say, and why?

Pricing keeps one day rate for each class, in whole cents, in a map from class to rate. setRate ignores a negative rate, and a class with no rate costs 0.

{{code: Pricing.setRate}}

Pricing's quote is end minus start, times the rate of the class; step 8 shows it. Pricing knows nothing about cars or customers: it is handed a class and two days.

CarRental's quote finds the reservation, and says -1 if it was never made or was cancelled: the one rule the front holds. Otherwise it asks Pricing, with the class of the reservation's car. Nothing is stored, so the price uses the rates in force at each quote.

{{code: CarRental.quote}}

{{figure: quote}}

{{fig:quote}} prices the week. Before any rate, Ann's quote is 0. With compact at 4000 and van at 9000, Ann's three days are 12000 and Cy's two are 8000. Bo's cancelled R-2 says -1, and so does R-9, never made. Then Di books the van for 4 to 9: R-4 on V-1, 45000.

For example, had the company raised compact to 5000, Ann's quote would say 15000, and a later rate of -5 would be ignored. A price kept at booking would have gone stale at 12000. Money as a decimal number of dollars breaks too: it can't hold every cent exactly, and the rules round down to a whole cent.

{{figure: map@rates}}

The cost: the price is worked out again at every quote. Money is whole cents in a long, Java's 64-bit whole number. The tests set rates up to 4000000000 cents a day, and three days of that, 12000000000, is past what an int holds.

Di's stay takes in a weekend, and the company wants those days to cost more.

## Step 7: Charge more for each weekend day {#weekend}

The company now charges 50 percent more for each weekend day. Di's van runs from Friday, day 4, to day 9: five days, two of them a weekend.

> Think first: Di's five days include a Saturday and a Sunday. How much does the weekend rule add, and to what?

A weekend day is one whose number leaves 5 or 6 over when divided by 7. The rule changes those days and no others. So it is a class of its own, WeekendRule, with one field, percent, and one method, adjust.

adjust is given the total so far, the days and the day rate, and returns the new total. It counts the weekend days and works out one weekend day's price: the rate times 100 plus the percent, over 100, rounded down. Then it adds the difference once for each weekend day.

{{code: WeekendRule.adjust}}

Each day is rounded on its own, as the brief asks. Pricing now hands its total to the rule before returning it. setWeekendPercent ignores a negative percent.

{{code: Pricing.setWeekendPercent}}

{{figure: weekend}}

{{fig:weekend}} prices Di's days. Her booking from 4 to 9 holds the days 4 through 8, and 5 and 6 are the weekend. A weekend day of the van costs 9000 times 150, over 100: 13500. So 45000 and two extras of 4500 make 54000. Ann's 0 to 3 has no weekend day, so she still pays 12000.

Adding the percent to the whole total breaks: Di's 45000 would become 67500. Rounding once, on the whole extra, breaks too. For example, at 999 a day one weekend day is 1498.5, rounded down to 1498, so two cost 2996. Rounded together, they'd be 2997.

{{figure: map@weekend}}

The cost: the rule walks the days one by one, so a stay of n days takes n steps.

The company wants a discount for long stays too, and another if in quote would be a second rule there.

## Step 8: Add the long-stay discount as a second rule {#long-stay}

A stay of at least 5 days now gets 10 percent off its whole price. Di's five days qualify. Does the discount come off 45000 or off 54000?

> Think first: Di's stay gets both rules. In what order do they run, and what does each change?

| Option | Verdict |
|---|---|
| Another if in Pricing.quote | Works at a cost: two rules fit, but every new rule is an edit to the one method every quote goes through |
| Each rule returns its own amount, and quote adds them up | Breaks: a percent off the whole price needs the total the weekend rule made. The discount would see 45000, and Di would pay 49500 |
| Each rule a class that adjusts the total, run in a list in order | Our pick |

The brief says the discount comes off the whole price after the weekend extra. So the rules run in a fixed order, each handed the total the last one made. LongStayRule has a minimum number of days and a percent off, and the same method, adjust.

{{code: LongStayRule.adjust}}

setLongStay replaces both numbers, and ignores a minimum below 1 or a percent outside 0 to 100.

{{code: Pricing.setLongStay}}

Two rules now answer the same question. So in Java both implement one interface, PriceRule: a list of methods a class promises to have, here only adjust. WeekendRule gains only `implements PriceRule`. In Python any object with adjust will do.

Pricing keeps the rules in a list, weekend first, filled in its constructor. quote starts from days times the rate and passes the total down the list.

{{code: Pricing.quote}}

{{figure: rule-chain}}

{{fig:rule-chain}} runs Di's stay both ways. In our order, 45000 becomes 54000, then 10 percent off makes 48600. The other way round, the discount makes 40500, and the weekend adds 9000: 49500. So the order matters. Ann's three days are too short: 12000. A minimum of 0, or 101 percent, is ignored.

A subclass of Pricing for each mix of rules works at a cost: each new rule doubles the mixes.

Small classes that do one job behind one method, added or swapped without touching the caller: that's the **strategy pattern**. A third rule is a new class, plus three changes: its place in the list in Pricing's constructor, a setter on Pricing, and a CarRental method that passes it on. The bookings never see it.

{{figure: map@long-stay}}

The cost: the order of the list is now part of the price, and it is fixed in Pricing's constructor.

Every booking has its price. Nobody has collected a car yet.

## Step 9: Hand over the car on a reserved day {#pick-up}

Ann comes to north to collect her compact. She comes on day 3 first, then on day 0. The desk must hand over N-1 only on one of her days, and once it's out she can't cancel.

> Think first: Ann comes for her car on day 3, then on day 0. What does each call return, and why?

A rental is not a new object: it is the same reservation, a step further on. pickUp works on a reservation that is booked, on a day from its start up to but not including its end. The car must also be at the branch the reservation was made at. Then it sets the state to picked and returns the plate.

{{code: Bookings.pickUp}}

{{figure: handover}}

{{fig:handover}} follows Ann's two visits. On day 3 the reservation is booked and N-1 is at north, but day 3 isn't one of her days: the empty string. On day 0 all three checks pass, and she gets N-1.

A picked reservation is still active, so the car stays held for its days. cancel needs booked, so cancel R-1 now returns false. Cy, trying on day 2, gets the empty string.

{{figure: lifecycle@pick-up}}

The reservation keeps its own branch because the car's can change, as the next step shows. A car that is out is still at the branch it left, so N-1 is at north. While Ann has it, compacts free at north for 5 to 7: 2.

Handing over any free compact breaks: another car may be promised to someone else for those days, as N-2 was to Bo. A Rental object made at pick-up works at a cost: it carries the same car, days and customer, and both must agree.

{{figure: map@pick-up}}

The cost: one more state, and a car that is out still counts at the branch it left.

Ann wants to return N-1 at south. Where is it then, and what happens to bookings made on it at north?

## Step 10: Let a car come back to another branch {#one-way}

Ann drops N-1 at south. From then on N-1 must be booked from south, not north. And Cy's booking still holds N-1 at north for days 3 and 4.

> Think first: Ann returns N-1 at south, and Cy's booking holds N-1 at north from day 3. What does Cy's pick-up say, and what can she do?

A car knows where it is now, and nothing else keeps that. returnCar works on a reservation that is picked, at a branch that has had a car added. It writes the new branch on the car and sets the state to returned.

{{code: Bookings.returnCar}}

A returned reservation isn't active, so its days are free at once. The fleet already searches by where cars are now, so availability follows. Since step 3, add has kept each branch name it has seen, and knowsBranch asks that set.

{{code: Fleet.add}}

location asks the fleet, which asks the car.

{{code: Fleet.locationOf}}

{{figure: lifecycle}}

{{fig:lifecycle}} now has all four states; only booked and picked are active.

{{figure: one-way}}

{{fig:one-way}} follows the calls. Ann returns R-1 at east: false, since no car was ever added there. At south: true, and N-1 is at south. Again: false. Compacts free at south for 5 to 7: 2. At north for 3 to 5: 1, N-2.

Now the problem from the start. A reservation holds a car, not a class, so Cy's booking stays on N-1. Her pick-up of R-3 at north on day 3 returns the empty string, since N-1 isn't there.

Her booking also keeps N-1 held at south for days 3 and 4: compacts free at south for 3 to 5 says 1. Cy cancels, and south says 2. She books again, R-5 on N-2, and her pick-up on day 3 returns N-2. Ann's quote still says 12000.

{{figure: twist-one-way}}

The tested code keeps the booking on its car on purpose; Go deeper shows the other way. Counting each car where it started breaks: south would say 1 free for 5 to 7, not 2. Moving Cy's booking at the return breaks what we were told, and with no free car it has nowhere to go. Deleting Ann's reservation breaks too: R-1 must still quote 12000.

{{figure: map@one-way}}

The cost: a one-way return can strand a later booking on its car, and the customer finds out at the desk. The tested code leaves the fix to a cancel and a new booking.

Every stage is done. But two customers can ask for the last car at the same moment.

## Step 11: Let only one booking choose at a time {#two-customers}

Two more customers, Eve and Fay, ask for a compact at north for days 5 to 7, from two phones, at the same moment. N-2 is the only one free. Each call asks the fleet, and each is told N-2.

> Think first: Eve and Fay ask for the last compact at north at the same moment. What can our code do, and what stops it?

Each call runs on its own thread: one line of work running at the same time as another. So two calls can be inside CarRental at once, and Fay's can fall into the gap between Eve's look and Eve's add.

{{figure: race}}

{{fig:race}} is a hypothetical, since no test can make two calls at once. Both calls see N-2 free. Both work out the next id from the same map size, five, so both make R-6. Both add to N-2, and the map keeps only the second, so Eve's id names Fay's booking.

That's a **race condition**: a result that depends on which of two calls gets there first. So the look and the add must be one step that no other call can split. A lock does that: it lets one call in at a time, and the others wait until it lets go.

| Option | Verdict |
|---|---|
| A map of reservations that is safe for many threads | Breaks: the map was never the trouble. Both calls still see N-2 free, and both still work out R-6, before either adds |
| A lock on each car | Works at a cost: no car is booked twice, but the id and the map still need a guard |
| One lock on CarRental, held for every call | Our pick |

Put one lock on CarRental, and take it in reserve.

```java
public synchronized String reserve(String customer, String carClass, String branch, int start, int end) {
    Reservation reservation = bookings.reserve(customer, carClass, branch, start, end);
    return reservation == null ? "" : reservation.id;
}
```

```python
def reserve(self, customer, car_class, branch, start, end):
    with self.lock:  # self.lock = threading.Lock(), made in __init__
        reservation = self.bookings.reserve(customer, car_class, branch, start, end)
        return "" if reservation is None else reservation.id
```

Java's synchronized takes the object's lock for the whole call; Python's `with self.lock` takes it for the lines under it. Every public method takes the same lock, even those that only read: in Java, available walking a list while reserve adds to it can throw. No public method calls another, so none waits for a lock it holds.

{{figure: race-locked}}

{{fig:race-locked}} runs the same two calls with the lock. Eve's takes it, finds N-2, makes R-6 and lets go. Fay's waited. It looks now, finds N-2 held for 5 to 7 and no other compact at north, and gets the empty string.

The classes behind the front are reached only through it, so they need no lock. Locking only the add breaks: both calls have chosen N-2 by then.

The reference has no lock. Its tests make one call at a time, so a lock could change no answer they check, and it is left out.

{{figure: map@two-customers}}

The cost: calls take turns. At this size each is one pass over a few cars, so the wait is short; keep anything slow, such as a payment, outside the lock. And available then reserve are still two steps: a customer told 1 free can still be refused.

## The final design {#final}

Here's the whole design.

{{figure: map}}

Read it from the top. CarRental passes every call on. Bookings makes reservations and moves their states. Fleet finds a free car, and each Car asks its own reservations. Pricing hands the total down its rules.

Here's Di's week, from her booking to her price.

{{figure: di-week}}

Each class has one reason to change: a new rule is a new class in Pricing's list, and the overlap rule never moves.

## In the interview {#interview}

Write only the methods that carry a rule. One way to use 45 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: days, back to back, which car, what's refused |
| 15 | Steps 1 to 5: overlaps, a car's list, the fleet, reserve, cancel |
| 10 | Steps 6 to 8: a rate, then two rules in a list |
| 10 | Steps 9 and 10: pick-up, and the return at another branch |
| 5 | Step 11, or a change from Go deeper |

Say early where the overlap rule lives, and that a cancelled booking is kept. Write Reservation.overlaps, Car.isFree, Bookings.reserve and Pricing.quote in full, and name the rest.

If time runs short, speak the rentals, but trace Cy's booking after Ann's return. Then expect a push: a fee for young drivers, a car in for repairs, a late return, or two calls at once.

What each level should show:

{{levels}}

## Recap {#recap}

Each thing the week's customers did broke the design once.

1. Ann's and Cy's back to back days: two half-open ranges overlap when each starts before the other ends.
2. Bo's clash: each car keeps its reservations and asks each one.
3. Ann's request for a compact: the fleet walks its cars in plate order.
4. Cy's refused request: Bookings checks, looks, and only then makes an id.
5. Bo's cancel: a state, and nothing deleted.
6. Ann's three days: days times the rate, read when quoted.
7. Di's weekend: a rule that adjusts the total, a day at a time.
8. Di's discount: rules in a list, in a fixed order.
9. Ann's two visits: pick-up is a state, on a reserved day at the right branch.
10. Ann's return at south: the car knows where it is, and Cy's booking stays on it.
11. Eve and Fay: one lock on the front.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

For each change, name the classes that change and the ones that don't, before any detail.

### Book a class, and choose the car at pick-up {#class-at-pickup}

The other answer to Cy's stranded booking.

{{figure: class-at-pickup}}

A Reservation holds a class and a branch, not a car. reserve checks that on every day of the range, the class's bookings at that branch stay below its cars there, and pickUp chooses the car. The cost: a one-way return can leave north a car short for days already promised, so each return must check again. Pricing and its rules stay.

### A fee for drivers under 25 {#young-driver}

"Drivers under 25 pay a fee on top. Where does that go?"

{{figure: twist-young-driver}}

It is not one new class only. reserve takes the driver's age, and the Reservation keeps it. adjust is handed the reservation instead of two days, so every rule's signature changes. YoungDriverRule joins the list, and its place, before or after the discount, changes the price. Fleet, Car and the overlap rule stay.

### A car off the road for repairs {#maintenance}

"A car must be taken off the road for a few days for repairs. What changes?"

{{figure: twist-maintenance}}

A repair holds a car's days the way a booking does. So Car's list holds a Hold, which Reservation and a new Repair both are, each with its days and active, and isFree reads one list. A repair has no price, no pick-up and no R- id, and one over booked days is refused. CarRental gains a call; the overlap rule, Fleet and Pricing stay.

### A car that comes back late {#late-return}

"A car comes back after its end day and the customer owes extra. How would you charge for it?"

{{figure: twist-late-return}}

returnCar takes the day, and the Reservation keeps it; quote prices the extra days by the same rules. A second change: a late R-1 is still active but holds only days 0 to 2. So today Cy's pick-up on day 3 would get N-1 while Ann still has it. pickUp must refuse a car that is out, and the desk finds Cy another. The overlap rule and Fleet stay.

### Two companies on one system {#two-companies}

"Two rental companies share one system. What has to change?"

{{figure: twist-two-companies}}

A car and a branch belong to a company, so each company has its own plates, branch names, rates and rules, and searches stay inside it. The simplest version keeps one CarRental for each company, behind a small class that picks it by name. Car, Reservation, the overlap rule and every price rule stay.

### In a machine coding round {#coding-round}

You have two hours, and code that has to run. In Java, write a file for each class. Python keeps them in four files, with the class the tests call in `solution.py`.

{{timeplan}}

Get the overlap test and its edges right first, then reserve and cancel, a day rate, and the rules last. Leave time for a demo that prints the week.

Expect "where is the overlap rule?" (step 1), "why no Rental class?" (step 9) and "where does a new rule go?" (step 8).

### In an implementation round {#stage-by-stage}

The work comes in four parts, each adding to the last.

Booking is steps 1 to 5, pricing step 6, rules steps 7 and 8, and rentals steps 9 and 10. The tests that catch people: back to back, a refused request using an id, days near 2000000000, B-10 before B-2, a rate read late, 999 rounded a day at a time, a discount at exactly the minimum, and a moved car's later booking.
