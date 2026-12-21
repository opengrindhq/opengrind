## The question {#question}

A small restaurant has three tables. Some parties arrive at the door and ask for a table now. Others call ahead to reserve one for later.

When no table fits, a party joins a waitlist. Waiters send orders to the kitchen, which has a grill and a fryer.

We follow one evening, and design the classes behind Restaurant, the one class the tests call.

One problem to keep in mind: later, at minute 140, a party of 4 arrives. A table of 4 seats is free, but reserved from minute 200. Can they sit? Step 5 decides.

{{figure: dining-room@ask}}

## What we're building {#scope}

This page writes names the Python way: free_tables, where Java and the class map write freeTables. The first grid below lists what a candidate should ask before designing.

| You ask | They say |
|---|---|
| What calls does the restaurant take, and in what order do their arguments come? | The sixteen in the second grid below. |
| Which table does a party get? | The free table with the fewest seats that still fits the party. On a tie, the one added first. |
| How long does a party without a reservation stay? | It is taken to stay 90 minutes. A table reserved inside that time isn't offered to it. Ending exactly as a reservation starts is fine. |
| Who gets a table that is freed? | The first waiting party that fits it. Bigger parties ahead keep their place. Joining seats nobody, and seat never looks at the waitlist. |
| What happens to a call that can't be met? | Nothing throws (raises an error). The empty string, false, 0 or an empty list comes back, and nothing changes. |
| What unit is time in, and who says it? | Whole minutes since opening, carried on the calls, in time order. There is no clock. |
| What if a waiter sends the same order twice? | Every order carries a key, a name the waiter's tablet gives it. A key accepted once is never accepted again, by any table, even after its party leaves. |
| How big is it, and is anything shared or saved? | A few dozen tables, a few hundred parties, one call at a time. Nothing is saved. |

A party is a group that arrives together, known by one name; its size is how many people it has. A table's seats is how many people it holds. A party fits a table when its size is at most the table's seats. Kim (4) means Kim's party of 4, and T1 (4 seats) the table T1.

A table is free when no party is seated at it. A walk-in is a party that arrives without a reservation. A station is one cooking spot in the kitchen, such as the grill. A ticket is the slip one station gets for one order, and a station's queue is its tickets, oldest first.

The calls, a row each, with their arguments in order. A string is text, an int a whole number, a long a large one. '' is the empty string.

| Call | Takes | Answers |
|---|---|---|
| Restaurant | nothing | an empty restaurant |
| add_table | table: string, seats: int | true, or false if nothing changed |
| seat | party: string, size: int, at: long | the table's name, or '' |
| leave | party: string, at: long | the freed table's name, or '' |
| table_of | party: string | the party's table, or '' |
| free_tables | nothing | the free tables, in the order added |
| reserve (step 4) | party: string, size: int, start: long, end: long | the table's name, or '' |
| cancel (step 6) | party: string | true if a reservation was removed |
| seat_reserved (step 6) | party: string, at: long | the reserved table's name, or '' |
| join_waitlist (step 7) | party: string, size: int | the party's place, from 1, or 0 |
| waiting (step 7) | nothing | the waiting parties, first first |
| give_up (step 7) | party: string | true if the party was waiting |
| add_item (step 9) | item: string, station: string | true, or false if nothing changed |
| send_order (step 9) | table: string, key: string, items: list of strings | the stations given a ticket, or an empty list |
| queue (step 9) | station: string | the station's tickets, oldest first |
| complete (step 9) | station: string | the oldest ticket, taken off, or '' |

The argument at is the minute the caller puts on the call. A span is the time from start up to end, in minutes since opening.

The code on this page is the reference: the tested code, in Java and Python. A side run is a changed copy of the Python reference, run on the calls named.

The reference has no clock, disk or randomness, and nothing in it waits. So every claim here holds for one call at a time, within one run.

So we build these:

- Seat a party at the smallest free table that fits, and free it when the party leaves.
- Reserve a table for a span, and seat the party at it when it arrives.
- Keep a waitlist in join order, and offer a freed table to the first that fits.
- Split each order into one ticket per station, and accept each key once.

We leave out bills, prices and courses. A restart forgets every table, party, reservation and key. Booths, regulars, tables pushed together, no-shows and two hosts at once come in Go deeper.

## Step 1: Keep the tables on one floor, in the order added {#tables}

The restaurant opens with T1 (4 seats), T2 (2 seats) and T3 (4 seats). A second T2 and a T4 with no seats must be refused. free_tables must then answer T1, T2, T3, the order they were added.

> Think first: add_table is called for T1 with 4 seats, T2 with 2 and T3 with 4, then T2 with 6 and T4 with 0. What does each call answer, and in what order does free_tables list the tables?

Table, with a capital T, is the class for one table. It holds its name, its seats, and the party seated at it, or none.

{{code: Table}}

Floor owns every table in a map. A map is a lookup: give it a name, and it gives back what is stored under that name. Here it goes from a table's name to the table, and a Python dict and a Java LinkedHashMap both keep the order names were added.

{{code: Floor.addTable}}

add_table refuses an empty name, a name already used, or fewer than 1 seat. free_tables walks the map and lists the tables no party is seated at.

{{code: Floor.freeNames}}

Restaurant is what the tests call. Every method of it passes the call on.

{{code: Restaurant.addTable}}

That makes Restaurant a **facade**: one small front that passes each call on and decides no rule itself.

So the first three calls answer true, and the last two false. free_tables answers T1, T2, T3.

{{figure: three-tables}}

| Option | Verdict |
|---|---|
| A plain list of tables | Works at a cost: the same order, but finding a name walks the whole list |
| A map sorted by name | Breaks: in a side run Patio is added, then Bar, and free_tables answers Bar, Patio. We were told the order added |
| One map by name, kept in the order added | Our pick |

Throwing an error for a used name breaks: add_table must answer false.

{{figure: map@tables}}

The cost: one more class that every call passes through. Next, Ben (2) arrives at minute 0, and nothing seats anyone yet.

## Step 2: Seat a party at the smallest free table that fits {#smallest}

Ben (2) arrives at minute 0, then Ana (3) at 5. If Ben takes T1, the first table that fits, Ana takes T3. Then Cara (4), at 10, finds nothing. Ben must get T2, and Ana T1.

> Think first: T1 has 4 seats, T2 has 2 and T3 has 4, all free. Ben (2) arrives at minute 0, then Ana (3) at minute 5. Which table does each get, and why?

Host decides who goes where. Its seat hands the free tables, in the order added, and the party's size to a picker, a small class that chooses the table. Then it records the party there with Floor's occupy (written in step 3).

SmallestTable is the picker. It walks the tables once and keeps the one with the fewest seats that still fits. It replaces its pick only for strictly fewer seats, so a tie stays with the table added first.

{{code: SmallestTable.pick}}

That is the **strategy pattern**: one way of choosing, kept in a class of its own so another way of choosing can take its place.

Host makes its own SmallestTable, and pick gets only the tables and a size. So swapping the rule means editing one line in Host. In Java, SmallestTable implements an interface, TablePicker: a promise of one method, pick. Python has only the class.

All three tables fit Ben, and T2 has the fewest seats, so Ben gets T2. Ana's seat finds T1 and T3 free. They tie at 4 seats, and T1 was added first, so Ana gets T1.

{{figure: ben-and-ana}}

| Option | Verdict |
|---|---|
| The first free table that fits | Breaks: in a side run Ben takes T1, Ana T3, and Cara is refused at 10 |
| The biggest free table, so nobody is cramped | Breaks: in a side run Ben takes T1 and Ana T3 again, and Cara is refused |
| Sort the free tables by seats, then take the first that fits | Works at a cost: the same answers, since the sort keeps ties in order, but a sort on every seat |
| One pass over the free tables, in a class of its own | Our pick |

Keeping the tables themselves sorted by seats breaks free_tables: in a side run it answers T2, T1, T3 at the opening.

{{figure: map@smallest}}

The cost: every seat walks every table, a few dozen at most. Next, Ana's party is entered again at 6, with T3 free. Nothing stops a second table.

## Step 3: Record who is seated where, in one place {#one-party}

At minute 6 Ana's party is entered again by mistake, and T3 is free and fits. She must be turned away, or she holds two tables and Cara (4), at 10, finds none. Then Ben leaves at 30, and leave is called for him again at 31.

> Think first: Ben is seated at T2 and Ana at T1; T3 (4 seats) is free. seat(Ana, 3, 6) comes, then seat(Cara, 4, 10), seat(Dev, 5, 12) and seat(Mo, 2, 20). Then leave(Ben, 30) and leave(Ben, 31). What does each answer, and what must stay true after every call?

Floor keeps two records that must agree. Each table holds its party, and a second map, seated, goes from each seated party to its table. occupy writes both. vacate clears both, and gives back the table or nothing.

{{code: Floor.occupy}}

{{code: Floor.vacate}}

Nothing else writes them. That gives an **invariant**: a fact that holds after every call, whatever the calls were. A table has at most one party, a party at most one table, and the two records agree.

Floor checks nothing itself. Host keeps the rule: seat offers only tables with no party, and turns away a party already seated.

table_of reads the seated map. When a call finds no table, Restaurant answers '' for it.

{{code: Floor.tableOf}}

{{code: Restaurant.tableName}}

So seat(Ana, 3, 6) answers '', and table_of(Ana) still answers T1. Cara gets T3. No table has 5 seats, so Dev gets ''; none is free, so Mo gets '' too. leave(Ben, 30) answers T2, leave(Ben, 31) answers '', and free_tables answers T2.

{{figure: floor-records}}

| Option | Verdict |
|---|---|
| Only the party on each table | Works at a cost: the same answers, but table_of and leave walk every table |
| Only the map from party to table | Works at a cost: the same answers, but free_tables and seat look each table up in it |
| Both, written only by occupy and vacate | Our pick |

Letting seat move Ana to the new table breaks: we were told a second seat is turned away and changes nothing. Skipping the check breaks too. In a side run Ana is also given T3, table_of(Ana) answers T3 while T1 still shows her, and Cara is refused at 10.

{{figure: map@one-party}}

The cost: two records to keep in step, so every way in and out must go through occupy and vacate. Next, Eve calls ahead, and nothing holds a table for later.

## Step 4: Reserve a table for a span of time {#reserve-ahead}

Eve calls to reserve 4 seats from 200 to 260; Finn, Gus and Hana call too. Ana is seated at T1 and Cara at T3 now. A table for later must not depend on who is seated there now.

> Think first: Ana is seated at T1 (4 seats), T2 (2 seats) is free, and Cara is seated at T3 (4 seats). reserve comes for Eve, 4 people, 200 to 260; Finn, 3, 220 to 280; Gus, 4, 260 to 320; Hana, 4, 250 to 300; then Ana, 2, 400 to 460. Which table does each get?

A Reservation holds the party, its size, its table and its span.

{{code: Reservation}}

ReservationBook keeps one reservation per party, in a map from the party's name. Two spans on one table clash when each starts before the other ends.

{{code: ReservationBook.clashes}}

That makes each span a **half-open interval**: a span that holds its start but not its end, so two spans may touch without overlapping. 200 to 260 and 260 to 320 only touch.

Host's reserve offers SmallestTable every table with no clashing reservation, whoever is seated there now. It refuses a bad name, size or span. The check known refuses a party already seated or holding a reservation; step 7 adds waiting.

{{code: Host.reserve}}

{{code: ReservationBook.add}}

Eve gets T1, the smallest that fits, though Ana is seated there now. Finn gets T3: T1 clashes with Eve, and T2 is too small. Gus gets T1, touching Eve's end.

Hana gets '': T1 clashes with Eve and Gus, and T3 with Finn. Ana gets '', since she is seated.

{{figure: evening-spans}}

| Option | Verdict |
|---|---|
| Skip tables someone is seated at now | Breaks: in a side run Eve, Finn and Gus are all refused, though Ana and Cara may well leave before 200 |
| Ends that touch count as a clash | Breaks: in a side run Gus is refused, though Eve's span ends exactly as his starts |
| One reservation per table | Breaks: in a side run Gus is refused, since T1 holds Eve's and T3 Finn's |
| A map of spans and one overlap test | Our pick |

{{figure: map@reserve-ahead}}

The cost: every reserve checks every reservation for every table. And reserve has no time of its own, so a reservation may start while someone is still seated there.

Next, Ana and Cara leave at 100 and 105. At 120 Ivo (4) walks in, and T1 is free but reserved from 200.

## Step 5: Keep walk-ins off a table reserved inside their stay {#walk-ins}

At 120 Ivo (4) walks in. T1 is free and first in order, but Eve has reserved it from 200. If Ivo is seated there and stays, Eve finds her table taken.

> Think first: T1 (4 seats), T2 (2 seats) and T3 (4 seats) are free. Eve holds T1 from 200 to 260, and Finn T3 from 220 to 280. Ivo (4) arrives at 120, Jo (2) at 130 and Kai (4) at 140. A walk-in is taken to stay 90 minutes. Where is each seated, and what does free_tables answer after?

A walk-in has no end time, so the design gives it one: the stay, 90 minutes from the minute it arrives. A table is open to a walk-in arriving at minute at when it is free. Also, no reservation on it may overlap the span from at to at plus 90: for Ivo at 120, from 120 to 210.

Host keeps the stay as one constant, a value set once and never changed: STAY in Java's Host, and at the top of Python's host.py. Here is seat whole.

{{code: Host.seat}}

Its first check turns away a bad name or size, and a party already seated, holding a reservation or waiting (step 7). Then it keeps the open tables for SmallestTable. The stay is a guess: nothing makes a walk-in leave.

Ivo would hold T1 to 210, past Eve's 200, so T1 isn't open to him. Finn's span starts at 220, after 210, so Ivo gets T3. Jo gets T2.

Kai would hold a table to 230, past both 200 and 220, so Kai gets ''. free_tables still answers T1, since no party is seated there.

{{figure: stays}}

| Option | Verdict |
|---|---|
| Any free table is open | Breaks: in a side run Ivo takes T1 and Kai T3, so both reserved tables are taken as their spans start |
| A stay of 60 minutes | Breaks: in a side run Ivo takes T1, since 120 plus 60 ends before 200. A walk-in who stays past 200 then keeps Eve from her table |
| Free, and no reservation inside the next 90 minutes | Our pick |

Asking the walk-in how long they will stay breaks: seat takes no end time.

{{figure: map@walk-ins}}

The cost: a free table can stand empty for up to 90 minutes before its reservation, and a walk-in who stays longer still blocks it. Next, Eve arrives, and nothing seats a party that holds a reservation.

## Step 6: Seat a reserved party at its own table, in its span {#arrive}

Eve arrives at 195, then again at 200. Finn arrives at 220, with Ivo still seated at T3. Eve must be seated at 200, and her reservation then gone. Finn must wait, keeping his.

> Think first: Eve holds T1 from 200 to 260, Finn T3 from 220 to 280, and Gus T1 from 260 to 320. T1 is free; Ivo is seated at T3 and Jo at T2. seat_reserved(Eve, 195), seat_reserved(Eve, 200), cancel(Eve), seat_reserved(Finn, 220) and cancel(Gus) come in that order. What does each answer?

seat_reserved looks up the party's reservation. It seats the party only from its start up to its end, at a table with no party. Then it removes the reservation, since the party no longer holds a table for later. If it can't seat them, the reservation stays.

{{code: Host.seatReserved}}

cancel removes a reservation and says whether there was one.

{{code: Host.cancel}}

A party holding a reservation can't use seat: seat's check turns it away.

So seat_reserved(Eve, 195) answers '': it is before her start. At 200 it answers T1, and cancel(Eve) then answers false. seat_reserved(Finn, 220) answers '', since Ivo is still seated at T3, and Finn keeps his reservation. cancel(Gus) answers true.

{{figure: eve-and-finn}}

Seating Finn at T3 anyway breaks: in a side run seat_reserved(Finn, 220) answers T3 while Ivo is seated there. Keeping the reservation after Eve is seated breaks too: in a side run cancel(Eve) then answers true. Seating Finn at another table breaks the rule that a reservation is for one table.

{{figure: map@arrive}}

The cost: a party holding a reservation waits for a walk-in who stays too long, and nobody tells the walk-in. A party that never arrives keeps its reservation, and its span, until someone cancels it.

Next, three parties arrive with every table taken, and nothing keeps them in order.

## Step 7: Keep a waitlist in join order {#line}

Kim (4), Lou (2) and Mo (2) join the waitlist in that order, and Mo gives up. Eve, who is seated, and Finn, who holds a reservation, try to join too. The places must be 1, 2 and 3, Eve and Finn must be turned away, and waiting must answer Kim, Lou.

> Think first: Eve is seated at T1, Finn holds T3 from 220, and the waitlist is empty. join_waitlist comes for Kim (4), Lou (2), Mo (2), Eve (4) and Finn (3), then give_up(Mo) and waiting(). What does each answer?

Waiting, the class, holds a party's name and size; waiting, the call, lists the waiting parties. Waitlist keeps them in a list, a row of items kept in order, in the order they joined.

{{code: Waiting}}

{{code: Waitlist.join}}

join adds at the back and answers the place: the length of the waitlist now, so the first party has place 1. give_up takes a party out, and the rest keep their order.

{{code: Waitlist.remove}}

That makes the waitlist a **FIFO queue**: first in, first out, kept in the order parties joined. Step 8 may pass over a party too big for a freed table; it keeps its place. Joining seats nobody, and a walk-in may take a free table while others wait.

Now a party may be seated, holding a reservation or waiting, and only one of those. Host's one check, known, asks all three, and seat, reserve and join each call it first.

{{code: Host.known}}

{{code: Host.join}}

So Kim gets 1, Lou 2 and Mo 3. Eve and Finn get 0. give_up(Mo) answers true, and waiting answers Kim, Lou.

{{figure: the-line}}

| Option | Verdict |
|---|---|
| A counter for places that only goes up | Breaks: in a side run Pia and Raj join, Pia gives up, and Sol joins. Sol is told place 3, where she is second |
| Let seat turn a walk-in away while anyone waits | Breaks: we were told seat never looks at the waitlist; a walk-in is refused though a table stands free |
| One list in join order, and one check across all three | Our pick |

Seating a party at once when a table is free breaks: we were told joining seats nobody, and Host decides who goes where.

{{figure: map@line}}

The cost: each join, give_up and party check walks the waitlist, a few hundred parties at most. Next, two tables are freed while Kim and Lou wait, and nobody is offered one.

## Step 8: Offer a freed table to the first waiting party that fits {#serve}

Ivo leaves T3 at 225, while Finn's reservation there runs from 220. Then Jo leaves T2 (2 seats) at 240, with Kim (4) and Lou (2) waiting. Kim must not take T3 from Finn, and Lou must get T2.

> Think first: Ivo is seated at T3, which Finn holds from 220 to 280. Jo is seated at T2 (2 seats) and Eve at T1. Kim (4) is first on the waitlist and Lou (2) second. leave(Ivo, 225), seat_reserved(Finn, 226) and leave(Jo, 240) come in that order. Who is seated where after each, and who still waits?

leave frees the table with vacate, then looks at that table only. If it is open, by seat's 90-minute rule, Host asks the waitlist for the first party that fits its seats. That party leaves the waitlist and is seated there.

{{code: Host.leave}}

{{code: Waitlist.firstFitting}}

Parties too big for it keep their place, and at most one party moves. leave answers the freed table, even when a waiting party is now seated there.

leave(Ivo, 225) answers T3. T3 would hold a walk-in to 315, and Finn's span runs from 220, so T3 isn't open and nobody moves. seat_reserved(Finn, 226) answers T3.

leave(Jo, 240) answers T2, which has no reservation: Kim is passed over, and Lou is seated there. waiting answers Kim, and no table is free.

{{figure: freed-tables}}

| Option | Verdict |
|---|---|
| Offer it to the first waiting party only | Breaks: in a side run Kim doesn't fit T2, so Lou isn't seated and T2 stands empty |
| Offer it to the biggest party that fits | Breaks: in a side run A (4 seats) is freed with Pia (2) first and Raj (4) second. Raj gets it, though Pia was first and fits |
| Ignore reservations when offering | Breaks: in a side run Kim takes T3 at 225, and Finn is refused at 226 |
| The first waiting party that fits, if the table is open | Our pick |

Offering every free table breaks the rule that only the freed table is looked at. In a side run Raj (4) joins while B (4 seats) stands free, and Una leaving A (2 seats) moves Raj to B.

{{figure: map@serve}}

The cost: a waiting party is offered a table only when a party leaves; a cancel or a new table offers nothing. Next, T1 orders, and nothing reaches the kitchen.

## Step 9: Split an order into one ticket per station {#tickets}

The menu has burger and steak at the grill, and fries at the fryer. Eve's T1 orders a burger, fries, a steak and a burger. The grill must get one ticket, `T1: burger, steak, burger`, and the fryer one, `T1: fries`.

> Think first: The menu puts burger and steak at the grill and fries at the fryer. Eve is seated at T1, and Finn at T3. send_order(T1, k1, [burger, fries, steak, burger]) comes, then send_order(T3, k2, [fries]). What does each answer, and what does each station's queue hold?

Kitchen keeps the menu, a map from item to station. add_item refuses an empty item or station, and an item already on the menu keeps its first station.

{{code: Kitchen.addItem}}

send_order passes to Kitchen's send. It groups the items by station, in a map kept in the order each station first appears, keeping repeats. Each group becomes one ticket: the table's name, a colon and its items, at the back of that station's queue. Step 10 shows send whole, with its checks.

queue lists a station's tickets, oldest first, and complete takes the oldest off. Kitchen asks Floor whether the table has a party; it never asks Host.

{{code: Kitchen.queue}}

{{code: Kitchen.complete}}

add_item(burger, fryer) answers false, so burger stays at the grill. T1's order answers grill, fryer, since the burger comes first. T3's fries go behind T1's at the fryer.

complete(fryer) gives `T1: fries`, then `T3: fries`, then ''. queue(pot) answers an empty list.

{{figure: kitchen-order}}

| Option | Verdict |
|---|---|
| One ticket for the whole order, to every station | Breaks: the fryer's ticket must read `T1: fries`, and this one lists every item |
| A ticket per item | Breaks: the grill must get one ticket for T1, and gets three |
| One ticket per station, in the order stations first appear | Our pick |

Sorting the stations by name breaks: in a side run T1's order answers fryer, grill. Letting an item added twice move to the new station breaks too. In a side run burger goes to the fryer, and T1's grill ticket holds only the steak.

{{figure: map@tickets}}

The cost: each station's queue grows until someone completes its tickets. Next, T1's tablet sends k1 again, and nothing stops the grill cooking it twice.

## Step 10: Accept each order key once, after every check {#once}

T1's tablet resends k1, and Lou's T2 sends under k1 by mistake. T2's order under k3 holds soup, which isn't on the menu, and is resent without it. After Eve leaves, T1 sends under k1 once more.

> Think first: The kitchen has accepted k1 from T1 and k2 from T3. Eve is seated at T1, Lou at T2, and Kim (4) waits. Soup isn't on the menu. Then come send_order(T1, k1, the same items), send_order(T2, k1, [burger]), send_order(T2, k3, [burger, soup]), send_order(T2, k3, [burger]), leave(Eve, 270), send_order(T1, k1, [steak]) and send_order(T1, k4, [steak]). What does each answer?

The kitchen keeps a set of every key it has accepted: a collection with no repeats. send checks everything first. It needs a seated table, a key not empty and not in the set, at least one item, and every item on the menu. Only then does it add the key and make the tickets.

{{code: Kitchen.send}}

That makes the key an **idempotency key**: a name for one request, so sending it twice has the effect of sending it once. The set is for the whole restaurant, and it outlives every party.

The resend answers an empty list, and so does T2's k1. T2's k3 with soup is refused and leaves k3 unused, so k3 with the burger alone answers grill. leave(Eve, 270) answers T1, and Kim, first waiting, is seated there. T1's k1 answers an empty list, and k4 answers grill.

{{figure: seven-calls}}

| Option | Verdict |
|---|---|
| Add the key before the checks | Breaks: in a side run T2's fixed order under k3 is refused, and its burger never reaches the grill |
| Keep keys per table | Breaks: in a side run Lou's burger under k1 goes to the grill |
| Compare the items with the table's last order, with no key | Breaks: in a side run Kim's T1 sends a steak, then really orders a second steak, and it is refused |
| One set of keys, added after every check passes | Our pick |

Forgetting a table's keys when its party leaves breaks: we were told a key stays used after its party leaves, and T1's old k1 would cook again for Kim.

{{figure: map@once}}

The cost: the set only grows, and lives in memory. A restart forgets it, and a resend after that cooks again. A waiter who sends the same food under a new key gets a second order. This is the final design.

## The final design {#final}

{{figure: map}}

Restaurant passes each call on. Floor owns the tables and the two records of who is seated where. Host decides every seating. Kitchen owns the menu, the keys and the queues.

Host and Kitchen share the Floor, and neither calls the other. Here is Jo leaving T2 at 240, through all of it.

{{figure: leave-flow}}

And T1's first order.

{{figure: order-flow}}

## In the interview {#interview}

Talk the design through, and write the methods that carry a rule. One way to use 45 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: the calls, the smallest table, the stay, what is refused |
| 10 | Steps 1 to 3: tables, the picker, who is seated where |
| 10 | Steps 4 to 6: reservations, walk-ins, a reserved party arriving |
| 8 | Steps 7 and 8: the waitlist and a freed table |
| 7 | Steps 9 and 10: tickets and keys |
| 5 | A twist, or two hosts at once |

Say early that a refused call changes nothing. Write SmallestTable.pick, Host.seat, Host.leave and Kitchen.send in full.

What mid, senior and staff each show:

{{levels}}

## Recap {#recap}

We let one evening's calls break each design.

1. Three tables: one map in the order added, behind a thin front.
2. Ben and Ana: the fewest seats that fit, first added on a tie, in a picker of its own.
3. Ana entered twice: two records of who is seated where, written in one place.
4. Four reservations: half-open spans, whoever is seated now.
5. Ivo and Kai: a 90-minute stay, and no table reserved inside it.
6. Eve and Finn: seated only in their span, at a table with no party.
7. Kim, Lou and Mo: a waitlist in join order, and one check across all three states.
8. Jo leaves: the freed table goes to the first waiting party that fits.
9. T1's order: one ticket per station.
10. A resent order: one set of keys, added after every check.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

The first four are changes an interviewer may ask for; none is free.

### Booths, and parties who ask for one {#booths}

"Some tables are booths, and some parties ask for one. What changes?"

{{figure: twist-booth}}

A booth is a fixed bench table. Table gains a booth mark. pick gets only tables and a size, so it can't see a wish. Either Host narrows the open tables to booths first, or pick gains the wish as an argument.

Either way seat, reserve and join_waitlist must take the wish, and Waiting must keep it for a freed table. The kitchen is untouched. Ask whether a party that wants a booth takes another table when no booth is open.

### Regulars ahead of others on the waitlist {#regulars-first}

"Regulars should be offered a table before other parties on the waitlist. How would you add that?"

{{figure: twist-priority}}

A regular is a returning guest. The order lives in Waitlist.join. It puts a regular after the last regular already waiting, and answers the place it was put at. So first_fitting and waiting need no change, and ties keep join order.

join_waitlist takes one more argument, and Waiting a mark. A regular too big for a freed table is still passed over.

### Pushing two tables together for ten {#push-together}

"A party of ten arrives, and no table is big enough, but two tables could be pushed together. What changes?"

{{figure: twist-merge}}

Floor's seated map holds one table per party, so a seating becomes a group of tables. The picker answers a group, and clashes is asked for each of its tables. leave frees each table, and then has two freed tables to offer; say which goes first.

### A party that reserved and never came {#no-show}

"A party with a reservation hasn't arrived 15 minutes after its start. Its table should go to the waitlist. Where does that go?"

{{figure: twist-no-show}}

Today the reservation stays. In a side run Wes holds A (2 seats), the only table, from 100 to 160. seat_reserved(Wes, 170) answers '', Wes can't walk in or wait, and Pia can't reserve A from 120 to 180 until Wes cancels.

A new call with the time drops each reservation 15 minutes past its start, then offers that table to the waitlist. That offering sits inside Host.leave today, so it must first become its own method that both call.

### Two hosts at once {#two-hosts}

Suppose two calls run on two threads: two lines of work in one program, at the same time. A side run starts with all three tables free. It plays the seats of Ben (2) and Lou (2) at minute 0 by hand, each split into its pick and its occupy.

{{figure: race}}

Both picks find T2 before either occupy. Both are told T2, and T2 then shows Lou while seated maps Ben to T2 too. Ben's leave at 30 frees T2, so free_tables lists T1, T2, T3, and table_of(Lou) still answers T2.

The pick and the occupy must be one atomic step: one no other call can break into. So take a lock, a guard only one call holds at a time. The simplest is one lock for the whole Restaurant, taken by every call, reads too, so no call sees two records that disagree.

```java
public synchronized String seat(String party, int size, long at) {
    return tableName(host.seat(party, size, at));
}
```

```python
def seat(self, party, size, at):
    with self.lock:  # threading.Lock(), made in __init__
        return self._table_name(self.host.seat(party, size, at))
```

No locked method calls another, so no call takes it twice. A lock per table alone misses the party check, which reads every table and the waitlist. Two sends of k1 race the same way, and the grill gets `T1: burger` twice. The tests make one call at a time, so the reference has no lock.

{{figure: race-lock}}

With the lock, Lou's seat waits, then gets T1, the smallest table still free.

### In a machine coding round {#coding-round}

A machine coding round is an interview format where you write working code that runs against tests. Write a file for each class. Python keeps Reservation, ReservationBook, Waiting and Waitlist in `booking.py`, and Table with Floor.

{{timeplan}}

Get seating right first, then reservations, the waitlist and orders. The reviewer asks where the 90 minutes lives, and what a booth rule touches.

### In an implementation round {#stage-by-stage}

An implementation round is an interview format where the work comes in four parts, each tested before the next.

**Tables and seating** is steps 1 to 3; its tests catch the tie and a party seated twice. **Reservations**, steps 4 to 6, catch touching ends. **Waitlist**, steps 7 and 8, catch a big party passed over. **Orders**, steps 9 and 10, catch a refused order's key.

Some wrong designs pass every given test. One lets a waiting party reserve: with one table A of 2 seats, join_waitlist(Pia, 2) then reserve(Pia, 2, 100, 160) answers A, not ''. Others let a waiting party use seat, keep keys per table, or count places up only.

The rest: seat refusing walk-ins while anyone waits, every free table offered on a leave, and the biggest party preferred. Also free_tables sorted by name, and a walk-in stay of 51 to 89 minutes in place of 90, in seat and leave alike. And leave with its own stay of 51 or more.
