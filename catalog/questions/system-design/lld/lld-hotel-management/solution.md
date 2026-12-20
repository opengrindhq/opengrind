## The question {#question}

A small hotel takes bookings by the night, and guests check out to a bill. Design the classes behind it. No room may be booked for two guests on one night, and a room just left must be cleaned before the next guest gets the key.

We'll follow one week at one hotel: singles 101 and 102, the double 201 and the suite 301. A night is a whole number, and a stay runs from a first night up to, not including, the leaving night, such as 1 to 3.

{{figure: week}}

{{fig:week}} shows the hotel before the first call. Look at the requests: three want a single, and there are two.

1. Ann, Ben and Cara book singles. Dev is turned away, books the double and cancels it, and Eve takes it.
2. Ann leaves, Ben arrives, Cara leaves early, and Finn takes her night.
3. Ben opens the minibar, the single rate goes up, and he checks out to a bill. Eve stays a night longer.

On night 3 Ann checks out of 101, and Ben arrives for it. No booking but Ben's holds 101 on night 3, so the calendar, the record of who holds which nights, says yes. Should Ben get the key? Step 6 answers it.

The tests call one class, Hotel, one call at a time.

## What we're building {#scope}

| You ask | They say |
|---|---|
| What is a night, and may one guest arrive the day another leaves? | A whole number, 0 or more, on every call. A stay of 1 to 3 holds nights 1 and 2, so leaving and arriving on 3 don't clash. |
| Which room does a guest get, and how are bookings named? | The lowest-numbered room of the type, single, double or suite, free on all the nights. Bookings are B-1, B-2 in order; a refusal uses no id. |
| What can be cancelled, and what does a bad request do? | A booking, until check-in; its nights are available again at once. Nothing throws: a refusal returns the empty string, false, -1, 0 or an empty list, and changes nothing. |
| What happens to a room when a guest leaves? | It is dirty until housekeeping cleans it: nobody checks in, and it is off the free list. A room is free, occupied or dirty. |
| When can a guest check in and out? | In on any night of the stay, if the room is free. Out after check-in, up to the booked end; nights left over can be booked. |
| How is a stay billed? | At check-out: nights stayed times the type's rate then, in whole cents, plus extras such as the minibar. A bill never changes. |
| How big is it, and do calls come at once? | A few hundred rooms, at most 99 of a type, and a few thousand bookings, in memory. The tests make one call at a time. Two desks at once could book one room twice; Go deeper shows how. |
| Payment, guest records, more hotels? | Not now. A guest is a name. Longer stays come next; seasonal rates, upgrades, groups and a second cleaning step may come later. |

These are the calls the tests make, each built in the step that needs it. Names are written the Python way; Java spells them in camelCase, such as roomOf.

| Call | Takes | Returns; when refused | Step |
|---|---|---|---|
| book; available | guest, type, nights; type, nights | an id such as B-1, or a count; the empty string, 0 | 3, 4 |
| room_of; cancel | booking | a room number, or true; the empty string, false | 4, 5 |
| check_in; check_out | booking, night | a room number, or true; the empty string, false | 6, 10 |
| mark_clean; room_status | room | true, or free, occupied or dirty; false, the empty string | 6 |
| free_rooms | type | the free rooms, lowest first; an empty list | 6 |
| set_rate | type, cents a night | nothing | 8 |
| add_charge | booking, item, cents | true; false | 9 |
| bill; bill_lines | booking | the total in cents, or its lines; -1, an empty list | 10 |
| extend | booking, new last night | true; false | 11 |

A room's number is its floor times 100 plus a count, so a type holds at most 99: a hundredth single would be 201, the double's number.

Every value here comes from running the reference, the working solution in Python and Java that the tests were made from. A side run means we ran a changed copy of the code, and says what changed.

The reference has no lock, no disk and no clock, and a restart loses everything. Claims that hold only one call at a time say so.

## Step 1: Say when two stays share a night {#nights}

Ann wants a single for nights 1 to 3, Ben for 3 to 5, Cara for 2 to 4. Which of them can share room 101? Nothing yet can say.

> Know first: A class is a kind of object, such as Booking. Its fields are the data each one keeps, and its methods are what it can do.

> Think first: Ann holds 101 for nights 1 to 3 and leaves on the morning of night 3. Can Ben have 101 from night 3, and how would you test any two stays for a shared night?

{{fig:nouns}} says what each noun of the prompt becomes. Look at the booking row: the hardest rule is about bookings, so we start there.

{{figure: nouns}}

A guest is only a name the booking keeps, and a type a word checked against a fixed list. Neither needs a class until a rule does. Housekeeping is whoever calls mark_clean.

A Booking is one room held for a run of nights: its id, guest, room, and two nights, start and end. A Room, for now, is a number and a type.

The end night isn't held, so 1 to 3 is nights 1 and 2. That's a **half-open range**: its first night counts and its last doesn't.

A booking blocks a night it holds. Two stays share a night when each starts before the other ends: `start < other_end and other_start < end`. One line, no special case for back to back, and one comparison a pair, however long the stays.

{{figure: three-stays}}

{{fig:three-stays}} lays the stays on a strip of nights. Look at night 3: Ben's start, 3, is not before Ann's end, 3, so they share nothing. Cara shares night 2 with Ann and night 3 with Ben.

| Option | Verdict |
|---|---|
| A booked flag on each room | Breaks: in a side run Ben is sent to 102, Cara is refused, and no single shows available for nights 5 to 7 |
| Hold both end nights, so 1 to 3 is nights 1, 2 and 3 | Breaks: in a side run Ann and Ben clash on night 3, so Ben goes to 102 and Cara is refused |
| Check whether the new first or last night is inside the old stay | Breaks: a request for 1 to 6 against Cara's 2 to 4 has neither end inside her stay, yet they share nights 2 and 3 |
| A half-open range on each booking | Our pick |

This is the class diagram: a box for each class, with its fields and methods. It grows with each step.

{{figure: map@nights}}

Two bookings can now say whether they clash. Nothing yet holds all of 101's bookings, or asks them.

## Step 2: Keep every booking in one place {#one-place}

Ann and Ben both hold 101. Cara asks for 2 to 4. To answer for 101, something must look at every booking on 101, and nothing keeps them yet.

> Think first: Ann and Ben hold 101. Which bookings does is_free read to answer for Cara on 101, and what does it say?

Reservations keeps every booking in a map, a lookup from a key to a value: here from a booking's id to the booking. Its is_free(room, start, end) asks every booking on that room whether it blocks the stay, and says yes only if none does. Here free means available on those nights.

{{code: Reservations.isFree}}

{{figure: calendar}}

{{fig:calendar}} asks the map about two rooms. So far: B-1 Ann in 101 for 1 to 3; B-2 Ben in 101 for 3 to 5. Look at the second strip: both share a night with 2 to 4, so is_free(101, 2, 4) says no. No booking is on 102, so is_free(102, 2, 4) says yes.

| Option | Verdict |
|---|---|
| Each room keeps its own list of bookings | Works at a cost: a check reads only that room's bookings, but a booking must also be found by its id, so it sits in two places |
| One map of every booking by id, asked for one room at a time | Our pick |

The diagram adds Reservations.

{{figure: map@one-place}}

The cost: each is_free call reads every booking in the hotel, a few thousand, to find the few on one room. In memory that is quick for one call.

Something must try 101, then 102, and pick one, and only singles for a single.

## Step 3: Give the lowest room that is available {#lowest-room}

Cara asks for a single, not a room. She must get the lowest-numbered single available on all her nights. Dev, asking for 2 to 3 once both are taken, must be turned away.

> Think first: Ann holds 101 for 1 to 3. Cara asks for a single for 2 to 4. Which rooms are looked at, in which order, and which does she get?

A FrontDesk, the desk, owns the rooms in one list, in number order: 101, 102, 201, 301. A second map, by_number, finds a room from its number.

To book, the desk checks the stay: a guest, one of the three types, and a first night of 0 or more, before the last. Then it walks the list and books the first room of the type that Reservations says is available. Reservations.create files the booking and hands it back; step 4 says how it is named.

{{code: FrontDesk.book}}

The list is in number order, so the first match is the lowest. available walks the same list and counts, so, one call at a time, book and available agree.

{{code: FrontDesk.available}}

So far: Ann B-1 and Ben B-2, both in 101.

{{figure: rooms-walk}}

{{fig:rooms-walk}} walks the rooms for two requests. Cara gets B-3, in 102. Look at the last column: both singles hold night 2, so Dev gets the empty string. available single 2 to 3 is now 0, and 5 to 7 is 2.

| Option | Verdict |
|---|---|
| Give the first available room of any type | Breaks: in a side run Dev asks for a single and is given 201, a double |
| Collect the available rooms, then take the smallest number | Works at a cost: the same answer, with a search on every request for an order that never changes |
| Keep the rooms in number order once, and take the first match | Our pick |

The diagram adds FrontDesk.

{{figure: map@lowest-room}}

The cost: each room of the type asks is_free, which tests every booking. A check is one such test. With 99 rooms of a type and 3,000 bookings, one book is 99 times 3,000, or 297,000 checks, about 300,000. Quick in memory for one call; Go deeper's database reads only the room's bookings.

A refused request must use no id, and Dev's next requests are bad ones.

## Step 4: Name a booking only when it is made {#ids}

Dev asks for a penthouse, a stay of 4 to 4, and a stay from night -1, and someone asks with no name. All four are refused, and Dev's real booking must still be B-4.

> Think first: Dev's three bad requests and one with no guest come before his double. What does each answer, and why is his booking B-4?

The desk checks everything first, and asks for a booking only when a room is found. Then create names it B- and the map's size plus one, files it, and hands it back. A refused request never reaches create, so it uses no id.

{{code: Reservations.create}}

Inside, the classes pass a booking or nothing: None in Python, null in Java. Hotel, the class the tests call, passes each call on and turns nothing into the empty string, false, -1, 0 or an empty list, and a Room into its number.

{{code: Hotel.book}}

That's a **facade**: one small front that passes calls on and stays put while the classes behind it change.

{{figure: dev-books}}

{{fig:dev-books}} follows Dev's double. Look at messages 5 and 6: create runs only after a room is found, and the id is the map's size, 3, plus one.

So far: B-1 to B-3, all singles. The four bad requests each get the empty string, and Dev's double for 2 to 5 is B-4, in 201. room_of B-9, never made, is the empty string.

| Option | Verdict |
|---|---|
| A counter raised at the start of every request | Breaks: in a side run Dev's refused single and the four bad requests use B-4 to B-8, and his double is told B-9 |
| Return the empty string from the inner classes too | Works at a cost: every inner class then checks for "" as a room or a booking |
| The id from the size of the map, made only in create | Our pick |

The diagram adds Hotel on top.

{{figure: map@ids}}

The cost: the size of the map is the next id only while nothing leaves the map. Step 5 must keep that true.

Dev's plans change, and he wants to give the double back.

## Step 5: Cancel a booking, and keep it {#cancel}

Dev cancels B-4. The double must be available again, a second cancel must say false, and no later booking may be told B-4.

> Think first: Dev cancels B-4, then Eve books the double. Why is she B-5, and what does a second cancel of B-4 say?

A booking gains a state, one word for where it is in its life: booked or cancelled. Cancel works only on a booked booking: it marks it cancelled and returns true.

{{code: FrontDesk.cancel}}

A cancelled booking blocks no night, so the room is available again at once. It stays in the map, so the map keeps growing and no id comes round twice. room_of finds nothing for it.

{{code: FrontDesk.roomOf}}

| Call | Returns |
|---|---|
| Dev cancels B-4; again; B-9 | true; false; false |
| room_of B-4; available double 2 to 5 | the empty string; 1 |
| Eve books the double for 2 to 6 | B-5, in 201: Dev's 2 to 5 is cancelled, so it blocks nothing |

{{figure: b4-again}}

{{fig:b4-again}} puts a side run that deletes the booking above the reference. Look at the first strip: the map is back to 3, so Eve is told B-4.

| Option | Verdict |
|---|---|
| Delete the booking from the map | Breaks: in the side run Eve is told B-4, and Dev's stale cancel of B-4 answers true and cancels her stay |
| Mark it cancelled and keep it | Our pick |

Only Booking changes, so its note does.

{{figure: map@cancel}}

The cost: cancelled bookings stay for good, and so will checked-out ones, so is_free reads every booking ever made. That is step 3's 300,000 checks a book.

On night 1 Ann arrives at the desk, and nothing yet says who is in a room.

## Step 6: Let a room keep its own state {#room-state}

Ann checks out of 101 on night 3, and Ben arrives for 101 that night. No booking but Ben's holds 101 on night 3, so the calendar says yes. But nobody has cleaned the room.

> Think first: Ann leaves 101 on night 3 and Ben arrives for it. What does his check-in say, and what has to happen first?

Whether a room is clean and empty now isn't in the calendar, so the room keeps it: a status, free, occupied or dirty. Like a booking's state in step 5, it is one word for where the room is in its life. A move is a method that changes the status, and only three do: occupy, vacate, which leaves the room dirty, and clean.

That's a **state machine**: a thing in one of a few states that moves only by set moves.

{{figure: room-states}}

{{fig:room-states}} draws the three states. Look at dirty: its only way out is clean, so no check-in can skip housekeeping.

clean refuses a room that isn't dirty. ready asks whether the room is free.

{{code: Room.clean}}

{{code: Room.ready}}

A booking now has four states: booked, in, out and cancelled. It also gains a field, checked_in, holding the night the guest arrived. check_in needs a booked booking, a night of the stay, and a ready room. It occupies the room and marks the guest in.

{{code: FrontDesk.checkIn}}

check_out needs a guest who is in, on a night after check-in, up to the booked end. It vacates the room and marks the guest out; its code comes in step 10. Then free_rooms lists the ready rooms of a type, and mark_clean asks a room to clean itself.

{{code: FrontDesk.freeRooms}}

{{code: FrontDesk.markClean}}

is_free, despite its name, is about nights; a room's status free is about now. So free_rooms and check_in ask the room; book and available ask the calendar.

{{figure: night-three}}

{{fig:night-three}} puts 101's calendar beside its status on night 3. Look at Ann out: the status turns dirty, and the calendar doesn't change.

| Call | Returns | Why |
|---|---|---|
| free_rooms single, before anyone arrives | 101, 102 | clean and empty, though booked |
| Ann checks in on night 1 | 101 | now occupied |
| cancel B-1 | false | Ann is in |
| Cara checks in on night 1 | the empty string | her stay starts on night 2 |
| Cara checks in on night 2 | 102 | |
| Eve checks in on night 2 | 201 | |
| Ann checks out on night 1 | false | not after her check-in night |
| Ann checks out on night 4 | false | past her booked end, 3 |
| Ann checks out on night 3 | true | 101 is now dirty |
| Ben checks in on night 3 | the empty string | 101 is dirty |
| available single 5 to 7 | 2 | the calendar ignores status |
| mark_clean 101 | true | it was dirty |
| mark_clean 101 again | false | it is free |
| mark_clean 102 | false | Cara is in |
| Ben checks in on night 3 | 101 | it is clean |

| Option | Verdict |
|---|---|
| Take a dirty room out of available too | Breaks: 101 dirty now says nothing about nights 5 to 7, and a room cleaned in an hour would be turned away for next week |
| A status field any method may set | Works at a cost: nothing stops a dirty room being set to occupied; every caller must remember the rules |
| A status the room changes only through its own moves | Our pick |

Room's note changes.

{{figure: map@room-state}}

The cost: two facts about one room, kept by two classes. A dirty room can still be booked for later nights, and should be: in a side run, Ann leaves the only single dirty, yet Ben books it, B-2. His check-in waits for the cleaning.

A guest can't check out past the booked end, as Ann's night 4 shows. She must extend first, or, if the room is wanted, check out on night 3 while Ben waits.

Cara is booked for 2 to 4, and she wants to leave on night 3. Her night 3 is still held.

## Step 7: Free the nights after an early check-out {#early-out}

Cara is booked for 2 to 4 and checks out on night 3. Finn wants a single for night 3 alone. The booking still says it ends on 4, so 102 isn't available.

> Think first: Cara leaves 102 on night 3 of a stay booked for 2 to 4. Which of her nights can Finn book, and what does blocks read to say so?

A booking that has checked out holds its nights only up to the night it left. It keeps a field, checked_out, holding the night the guest left. blocks reads it for a guest who has left, the booked end for anyone else, and nothing for a cancelled booking.

{{code: Booking.blocks}}

The booked end stays, so the booking still says what was asked for. The start never moves either, so a late arrival's first nights stay held; step 10 shows what they pay.

{{figure: cara-leaves}}

{{fig:cara-leaves}} shows Cara's nights before and after she leaves. Look at night 3 in the middle row: it is free, while night 2, slept in, stays hers.

So far: Ben in 101 for 3 to 5, Cara in 102 for 2 to 4. available single 3 to 4 says 0. Cara checks out on night 3, true, and 102 is dirty; now it says 1. Finn books it, B-6 in 102. His check-in is the empty string until mark_clean 102, then 102.

| Option | Verdict |
|---|---|
| Move the booking's end to the check-out night | Works at a cost: the same nights come free, but the booking forgets what was asked for |
| Keep the check-out night, and let blocks read it | Our pick |

Booking's note changes.

{{figure: map@early-out}}

The cost: blocks now has three cases, one for each state that matters. Every later rule on nights must go through it.

Ann and Cara have left, and neither has paid. A night has no price yet.

## Step 8: Price a night by its room type {#rates}

A night in a single costs 8000 cents, a double 12000, a suite 20000, set when the hotel opened. Something must keep them, and a bad type or a negative price must change nothing.

> Think first: Where does the price of a night live, and what does set_rate do with a negative rate?

Rates keeps a map from type to cents a night. Its set_rate stores a rate for a known type at 0 or more, and ignores anything else. The desk's set_rate passes the call on.

{{code: Rates.setRate}}

of(type) answers the rate, or 0 if none was set.

{{code: Rates.of}}

Money is whole cents, so every sum is exact. The rate belongs to the type, since every single costs the same.

{{figure: price-home}}

{{fig:price-home}} shows three places a rate could live. Look at the last strip: a new single rate is one write. set_rate single -5 changes nothing, nor does penthouse 100.

| Option | Verdict |
|---|---|
| A price on each room | Works at a cost: a new single rate means changing every single, and two could drift apart |
| A subclass of Room for each type, with its price | Breaks: a price written in the subclass is fixed in code, so set_rate has nowhere to put a new one |
| One map from type to rate | Our pick |

The diagram adds Rates.

{{figure: map@rates}}

The cost: one rate a type for every night. A dearer weekend needs more, and Go deeper says where it goes.

Ben is in 101 and opens the minibar. Nothing records it.

## Step 9: Charge extras while the guest is in {#extras}

Ben takes 450 cents from the minibar, and Eve books the spa at 3500. Each must reach their bills. A charge for Ann, who has left, must be refused.

> Think first: Ben is in 101 and Ann has left. Which of the two minibar charges is kept, and why?

An extra is a Charge, an item and an amount in cents. add_charge appends it to the booking's list of extras, which keeps them in order. It does so only for a guest in the hotel, with an item and an amount above 0.

{{code: FrontDesk.addCharge}}

The prompt asks how a new charge, such as a spa fee, is added. It is a new item name, not a new class: no extra behaves differently from another.

{{figure: ben-tab}}

So far: Ben in 101, Eve in 201, Finn in 102; Ann and Cara have left. {{fig:ben-tab}} lists each extra asked for. Look at Ann's row: the item and amount are fine, but she has left.

| Option | Verdict |
|---|---|
| A class for each extra, Minibar and Spa | Works at a cost: each holds only a name and an amount, and every new item is a code change |
| One Charge with an item and an amount | Our pick |

The diagram adds Charge.

{{figure: map@extras}}

The cost: an extra can't be taken back; a refund would be a new kind of line.

Ben checks out. His bill needs his nights, his rate and his minibar, and the single rate is about to change.

## Step 10: Make the bill once, at check-out {#bill-once}

The single rate goes from 8000 to 9000 while Ben is in, then to 10000 after he leaves. Ann left at 8000. Each bill must show its own check-out's rate, and never move.

> Think first: The single rate changes after Ann has left. What does her bill say, and why?

check_out makes a Bill there and then from three things. They are the nights stayed, the check-out night minus the check-in night; the type's rate at that moment; and a copy of the extras. That's a **snapshot**: a copy of the values at one moment, kept while the originals change.

{{code: FrontDesk.checkOut}}

total multiplies the nights by the rate and adds the extras. In Java it is a long, a far larger whole number than an int, because add_charge takes cents as a long. Python's int has no such limit.

{{code: Bill.total}}

lines writes the nights as "room 2 x 9000", then a line for each extra. Until there is a bill, bill answers -1 and bill_lines an empty list: Ben, still in, gets both.

{{code: Bill.lines}}

{{figure: ben-bill}}

{{fig:ben-bill}} follows the single rate and two bills. Look at Ann's column: 16000 through both changes of rate.

Ann stayed from night 1 to 3: 3 minus 1 is 2 nights at 8000, 16000, room 2 x 8000. Cara's is 8000, room 1 x 8000. Ben's 2 nights at 9000 are 18000, plus the minibar's 450: 18450. A charge after he left answers false. Bills for B-4, cancelled, and B-9 are -1.

| Option | Verdict |
|---|---|
| Work the total out when asked, from today's rate | Breaks: in a side run Ann's bill says 16000, then 18000 after the single goes to 9000 |
| Charge the nights that were booked | Breaks: Cara would pay for night 3, which Finn is sleeping in |
| Store the total in an int | Breaks when one extra passes what a Java int holds, 2,147,483,647 cents |
| Make the bill at check-out and keep it | Our pick |

The diagram adds Bill.

{{figure: map@bill-once}}

The cost: nights count from check-in. In a side run, Eve books the double for 2 to 6 but arrives on night 4. Her booking still holds nights 2 and 3, so Gus, another guest, is turned away from 2 to 4. Out on night 6, Eve pays for 6 minus 4, 2 nights: 2 x 12000 is 24000. And in a side run with no rates set, Ann's 1 to 3 bills 0, room 2 x 0.

Eve, in 201 for 2 to 6, asks to stay on.

## Step 11: Ask the same question about the added nights {#extend}

Eve is in 201 for 2 to 6 and asks to stay until night 8. Dev has booked 201 for 7 to 9, and she must keep the same room.

> Think first: Eve holds 201 for 2 to 6 and Dev holds it for 7 to 9. Which nights does extend ask about for night 8, and for 7?

extend asks Reservations one question: is the same room available from the booking's current end to the new end? Only the added nights are asked, so the booking never clashes with itself. If yes, the end moves. It works for a guest booked or in, and only for a later end.

{{code: FrontDesk.extend}}

{{figure: one-double}}

So far: Eve in 201 for 2 to 6, and Dev books it for 7 to 9, B-7. {{fig:one-double}} lays 201's nights out. Look at night 7 in the third row: it is Dev's, so an end of 8 is refused, while an end of 7 asks only about night 6.

| Call | Returns |
|---|---|
| Eve extends B-5 to 8; to 6; to 7 | false; false, not later; true |
| available double 6 to 7 | 0 |
| extend B-1, Ann has left; B-4, cancelled; Dev's B-7 to 10 | false; false; true |
| Eve checks out on night 7; bill | true; 63500, room 5 x 12000, spa 3500 |

Eve stayed from 2 to 7: 7 minus 2 is 5 nights at 12000, 60000, plus the spa's 3500: 63500.

| Option | Verdict |
|---|---|
| Ask about the whole stay, from its first night | Breaks: in a side run Eve's own booking blocks 2 to 6, so extends to 7 and 8 both say false |
| Cancel and book again for 2 to 8 | Breaks: a checked-in booking can't be cancelled, and a new booking gets a new id |
| Ask only about the added nights | Our pick |

What changes: one method on the desk, and one on Hotel that passes it on. What doesn't: Booking, Room, Reservations, Rates and Bill.

{{figure: map@extend}}

The cost: the guest keeps the room or nothing; another room for the last nights is a second booking.

## The final design {#final}

{{figure: map}}

Hotel passes calls on. The desk applies every rule. Reservations keeps every booking and answers is_free. A Booking alone says which nights it blocks, a Room alone changes its status, and a Bill never changes.

{{figure: eve-stay}}

{{fig:eve-stay}} is Eve's whole stay. Look at message 7: the extend asks about one night only, night 6.

## In the interview {#interview}

One way to use 52 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: nights, the lowest room, a dirty room |
| 10 | Steps 1 to 3: the overlap test, one place, the lowest room |
| 7 | Steps 4 and 5: ids and cancel |
| 10 | Steps 6 and 7: the room's status, early check-out |
| 10 | Steps 8 to 10: rates, extras, the bill |
| 5 | Step 11: extend |
| 5 | Two receptionists, or a change from Go deeper |

Write blocks, book, check_in, check_out and extend in full. Speak the rest if time runs short, but trace Ben's check-in on night 3.

What each level should show:

{{levels}}

## Recap {#recap}

Each guest of the week broke the design once.

1. Three stays: a half-open range, one comparison.
2. Cara on 101: one map of bookings, and is_free.
3. Dev turned away: rooms in number order.
4. Dev's bad requests: an id made only by create.
5. Dev's cancel: marked and kept.
6. Ben on night 3: a room status with its own moves.
7. Cara leaving early: blocks reads the check-out night.
8. The prices: one map from type to cents.
9. Ben's minibar: a Charge, while he is in.
10. The rate going up: a bill made once.
11. Eve staying on: only the added nights asked.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### Weekend nights that cost more {#seasonal-rates}

"Nights at the weekend cost more than weeknights. Where does that go?"

{{figure: twist-seasonal}}

Look at the changed row: not one class. Rates.of takes the night as well as the type. A rule that prices a night is the first place an interface earns its keep. An interface is a promise that a class has a named method, so weekday and weekend rules can stand in for each other. Bill keeps a price a night, and check_out asks for each night stayed. In Java, setRate and Bill's rate are ints, so the rate's type changes too.

### A suite at the double price {#upgrade}

"When no double room is free, the guest may get a suite at the double price. What changes?"

{{figure: twist-upgrade}}

Look at the changed row. book tries the double, then the suite, an ordered list of types. A Booking keeps the type paid for, since check_out today reads the room's type and would charge the suite rate. available must say whether upgrades count. Rates stays, asked the type paid for.

### Five rooms for one group, all or none {#group}

"A group wants five rooms for the same nights, all or none. How do you do that?"

{{figure: twist-group}}

Look at the first strip, a side run: three singles for a group at a hotel with two. One at a time, the group gets B-1, B-2, then the empty string, and two rooms are held for a group that can't all come. So find a room for each first, skipping rooms already picked, since is_free knows only filed bookings, and book only if all are found. Each is an ordinary booking.

### Cleaned, then inspected {#cleaning-steps}

"Housekeeping now has two steps, cleaning and then an inspection. What changes?"

{{figure: twist-cleaning}}

Look at the new state, cleaned. clean leads there, and a new move, inspect, leads to free. The desk and Hotel gain one call, and room_status a new word. ready doesn't change, so check-in and the free list ask the same question. The calendar doesn't change.

### Two receptionists booking at once {#two-desks}

"Two receptionists book the double for the same nights at the same moment. What happens?"

No test can make two calls overlap. Each call would run on its own thread, a run of work beside others. The values come from running the reference's own pieces in the order shown, after the week's first four bookings, Dev's cancelled.

{{figure: desks}}

{{fig:desks}} shows Eve's call and Gus's for the double, 2 to 6. Look at the replies: both hear 201 is available, and both create, so B-5 and B-6 hold 201 on the same nights.

create races too. If both read the map's size before either files, both are told B-5. With Eve on the double and Gus on the suite, B-5 is Gus's suite and Eve's booking is in no map.

A lock is a guard that lets one call at a time run the code it holds. Put one on the desk, taken in every public method, the reads too, so the check, create and its id run as one step.

```java
private final ReentrantLock lock = new ReentrantLock();

Booking book(String guest, String kind, int start, int end) {
    lock.lock();
    try {
        return bookUnlocked(guest, kind, start, end);  // step 3's book
    } finally {
        lock.unlock();
    }
}
```

```python
def book(self, guest, kind, start, end):
    with self.lock:  # a threading.Lock() made in __init__
        return self._book_unlocked(guest, kind, start, end)  # step 3's book
```

{{figure: desks-second}}

{{fig:desks-second}} runs the two calls with the lock. Look at Gus's call: it waits, then hears the empty string. A thread holding a Python threading.Lock that asks for it again waits for ever, so no public method of the desk may call another.

The lock holds in one process only. Desks on two machines share none, and need the database's conditional insert or unique key, below. The tests make one call at a time, so the reference has no lock.

### Bookings that outlive a restart {#database}

"The hotel's computer restarts at night. What would a database keep?"

{{figure: database}}

A database keeps data through a restart, in tables of rows. Look at the tables: rooms, bookings, extras and bills, and rates.

An index, a lookup the database keeps sorted by room and night, lets is_free read only the room's bookings, not every booking in the hotel. Booking is one conditional insert, a write that lands only if no row for that room overlaps the nights. Or keep one row a night with a unique key, a pair of columns no two rows share: room and night. Either stops two desks at the database.

### In a machine coding round {#coding-round}

A machine coding round is a timed exercise where you write working code. Write a Java file for each class, and five Python files, with Hotel in `solution.py`.

{{timeplan}}

Get blocks and book right first, then the room's moves, the bill, and extend last. The reviewer asks where the overlap test lives, why a dirty room can be booked, and why the bill is copied.

### In an implementation round {#stage-by-stage}

Booking is steps 1 to 5, the stay steps 6 and 7, the bill steps 8 to 10, and extend step 11.

Some tests catch people. They are back to back stays, a refused request using an id, cancel after check-in, and a check-in on the night the stay ends. Then a dirty room, early check-out freeing nights, the rate at check-out, an extra after leaving, and extend clashing with itself.
