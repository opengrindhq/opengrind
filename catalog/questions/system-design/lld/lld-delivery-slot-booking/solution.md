## The question {#question}

A grocery store delivers in time slots, such as Saturday at 9. Each slot takes only so many orders, because its drivers can carry only so many. Design the classes that book orders into slots. A slot must never take an order it has no room for, even when two customers choose its last place together.

We'll follow one Saturday at one store. It has three slots, named by day and hour: sat-9 takes 2 orders, sat-11 takes 1, and sat-14, added later, takes 2. Six customers place one order each, and an order goes by its customer's name: Ann, Bo, Cy, Di, Eve and Fay.

{{figure: saturday}}

{{fig:saturday}} shows the store before the first call. Look at sat-11: it has one place, so a second customer who wants it has a problem.

1. Ann and Bo book sat-9, and Cy is turned away. Cy books sat-11 instead.
2. Bo cancels. Ann tries to move to full sat-11, then moves to sat-14.
3. Di and Eve wait: each joins sat-11's waitlist, a queue of orders that want a full slot. Cy cancels, Eve gives up, Fay waits, and Di moves to sat-14.
4. A driver for sat-14 calls in sick, and later another van comes.

One problem to keep in mind: sat-11 has one place, and Cy holds it, with Di waiting first and Eve behind her. Cy cancels, and right after, Bo presses book on sat-11. Who gets the place? Step 6 answers it.

Your code is checked by a fixed set of tests. They call one class, SlotBooking, one call at a time, and compare each answer with the expected one.

## What we're building {#scope}

Ask before you draw a class.

| You ask | They say |
|---|---|
| What is a slot, and what does a bad request do? | A slot is a name and a capacity, the number of orders its drivers can carry, 0 or more. The name isn't empty and isn't taken; adding it again changes nothing. No dates, hours or prices. Nothing throws: a refused call returns false, 0, the empty string or an empty list, and changes nothing. |
| What is an order, and can it hold two places? | An order is a name that isn't empty. It holds one place at most, in one slot, or it waits for one. To change slot it moves; to give up, it cancels and may book again. |
| Who gets the last place, and in what order are orders listed? | Whoever asks first. A slot lists its booked orders in the order they took their places. Calls come in the order they happen, and no time is involved. |
| When can a booked order move, and what if the new slot is full? | When it is booked and the target is another slot that exists and has a free place. It goes on the end of the target's list and its old place is freed. If the move is refused, it keeps its first place. |
| What happens when a slot is full? | An order with no place can wait for it, first come, first served, but only while it is full. A freed place goes to the first order waiting, at once. A waiting order has no slot; it can't book or move, only cancel. |
| Can a slot's capacity change once orders are booked? | Yes, to 0 or more. Lowering it removes nobody, and nobody new gets in until there is room again. Raising it fills the new places from the waiting orders, in order. |
| How big is it, and can calls come at once? | A few thousand slots and orders at most, all in memory in one process. When a week's slots open, up to a thousand customers may press book in the same minute. The tests make one call at a time, but be ready to say what stops two customers taking the last place. |
| Do slots belong to zones, and are there express slots? | Not yet. Every slot takes every order. Zones, express slots and a limit for each customer may come later: be ready to say where each goes. |

These are the calls the tests make. Names are written the Python way; Java spells them in camelCase, joined words with capitals, such as slotOf.

| Call | Takes | Returns; when refused |
|---|---|---|
| add_slot, set_capacity | slot, capacity | true; false |
| book, move, join_waitlist | order, slot | true; false |
| cancel | order | true; false |
| remaining | slot | the free places; 0 for a slot never added |
| slot_of | order | the slot it is booked in; the empty string |
| booked_orders, waiting | slot | the orders, in the order they came; an empty list |

No order may be added to a slot with no free place, and no order may hold two places, even when customers book at once. Lowering a capacity can leave a slot over its new capacity until orders leave. The tested code makes one call at a time. For a rush, step 8 adds a lock, a guard that lets one call at a time run a piece of code.

Not now: dates, hours, prices, drivers, routes and payment. A customer is not a record; an order is a name. Zones and express slots wait for Go deeper, and no slot is ever removed. Everything is in memory, and a restart loses it.

## Step 1: Let each slot count its own places {#slot}

sat-9 takes 2 orders. Ann books it, then Bo, then Cy. Cy must be turned away, and nothing yet knows how many places are taken.

> Think first: sat-9 takes 2 and holds Ann and Bo. Cy asks. Which method says no, and what has changed when it returns?

> Know first: A class is a kind of object, such as Slot, with its own data, its fields, and its own actions, its methods. A class diagram draws each class as a box, with lines for which class holds which.

The prompt asks for classes for slots, zones, orders and bookings. {{fig:nouns}} says what each becomes here. Look at the slot row: the limit belongs to the slot, so we start there.

{{figure: nouns}}

A zone does nothing while every slot takes every order. An order is only its name, and a booking is that name in a slot's list. Neither needs a class until a rule needs one.

A Slot keeps its name, its capacity, and a list of the orders booked in it. A list is an ordered row of names, such as [Ann, Bo], and its length is how many it holds. Free places are the capacity minus the length, worked out when asked: sat-9 holds [Ann, Bo], so 2 minus 2 leaves 0. No counter has to keep in step.

The rule every call must keep is short: no order is added to a slot with no free place. A rule like that is an **invariant**, a rule every call keeps, checked in one place. Step 7 lowers a capacity, which can leave a slot over its new capacity until orders leave. So the rule is about adding, not about the count.

It gets one home: take, a method of the slot. take checks for room and adds the order, or refuses and changes nothing. Every later way into a slot calls it.

{{code: Slot.take}}

| Option | Verdict |
|---|---|
| Each caller reads the free places, then adds the order | Works at a cost: the rule is written again in every way into a slot, and the day one copy is missed, a slot overfills |
| A counter of free places, lowered at each book | Works at a cost: it says what the list's length says, so every change to the list must change it too |
| Throw an error when the slot is full | Breaks: we were told nothing throws; book answers false and changes nothing |
| One method on the slot that checks for room and adds the order | Our pick |

{{figure: places}}

{{fig:places}} follows sat-9's two places. Look at the last row: Cy is turned away, and the list doesn't change.

| Call | Returns |
|---|---|
| add sat-9 with 2 places; its free places | true; 2 |
| Ann, Bo, then Cy book sat-9 | true, true, false |
| sat-9's free places; its booked orders | 0; Ann, Bo |

Something must keep the slots by name; step 2 brings it. With one call at a time, nothing comes between take's check and its add. Step 8 comes back to that.

This is the class diagram. It grows with each step; here it has one box, Slot.

{{figure: map@slot}}

The cost: nothing knows which slot Ann is in without reading every slot.

Ann, already in sat-9, asks for sat-11 too. Nothing can tell that she holds a place.

## Step 2: Keep one record of where every order is {#schedule}

Ann holds a place in sat-9 and asks for sat-11 too. An order holds one place at most, so she must be refused.

> Think first: Ann holds a place in sat-9 and asks for sat-11, which has room. What does she hear, and how does the code know?

A Schedule keeps every slot in a map by name. A map is a lookup from a key, here a slot's name, to its value, the slot. Adding a slot refuses an empty name, a capacity below 0, and a name already taken.

{{code: Schedule.addSlot}}

Beside the slots, a second map, placed, says which slot each booked order is in. A method, busy, asks whether an order is in placed: Ann is in placed, so busy(Ann) is true.

A book is refused for an empty order, a slot never added, and a busy order. Only then does it ask the slot to take the order.

{{code: Schedule.book}}

placed is written only after take says yes. So a refused book changes nothing any call can read.

| Option | Verdict |
|---|---|
| Read every slot's list for the order | Works at a cost: each book, cancel and move reads up to a few thousand slots, and the search is written in each method |
| A Booking object for each order, kept in one list | Works at a cost: it repeats what the slot's list holds, and finding an order still reads the whole list |
| Write placed first, then ask the slot | Breaks: Cy's refused book of full sat-9 would leave placed saying sat-9, so every refusal needs an undo |
| A map from each order to its slot, in the schedule | Our pick |

The calls, in order:

| Call | Returns |
|---|---|
| add sat-9 again, with 5 places | false, and sat-9 keeps 2 |
| add an empty name with 1; sat-11 with -1 | false; false |
| remaining and booked_orders for zz, never added | 0; an empty list |
| add sat-11 with 1 | true |
| Ann books sat-11; Ann books sat-9 again | false; false |
| an empty order books sat-11; Di books zz | false; false |
| Cy books sat-11 | true |
| slot_of Cy, Ann, and Zed, who never booked | sat-11, sat-9, the empty string |

{{figure: lookup}}

{{fig:lookup}} puts placed beside the slots' lists. Look at Ann in placed: one lookup says she holds sat-9, so her book of sat-11 is refused before sat-11 is asked.

slot_of reads placed, and remaining asks the slot. booked_orders returns a copy of the slot's list, so no caller can change the real one.

{{figure: book-flow}}

{{fig:book-flow}} follows Cy's book of sat-11. Look at messages 3 and 6: the slot's take, then the only write to placed.

SlotBooking, the class the tests call, passes every call to the schedule and holds no rule of its own. For slot_of the schedule gives back a slot or nothing, and SlotBooking turns nothing into the empty string.

That's a **facade**: one small class in front that passes calls on, so the classes behind it can change.

{{code: SlotBooking.slotOf}}

The map adds Schedule, and SlotBooking above it.

{{figure: map@schedule}}

The cost: two records hold each booked order, the slot's list and placed, and every change must touch both.

Bo's plans change. He gives up his place, and both records must forget him.

## Step 3: Free the place when an order cancels {#cancel}

Bo cancels his order. His place in sat-9 must come back, and Bo must be free to book again, in any slot. Cancelling twice, or cancelling a name never booked, must answer false.

> Think first: Bo cancels his place in sat-9. Which two records change, and what does a second cancel answer?

cancel is book run backwards. The schedule takes Bo out of placed, which also says which slot he was in. Then it asks that slot to release him. release takes the name out of the slot's list, so the free places rise by one with no counter to change.

{{code: Slot.release}}

Both records forget the order in the same call. placed is written only in the schedule, and the list only through take and release. An order not in placed holds nothing, so cancel answers false. Step 6 shows cancel whole, once it has a waitlist to look at.

{{figure: cancel}}

{{fig:cancel}} shows both records before and after. Look at the two strips after: Bo is gone from placed and from sat-9's list in one call.

| Call | Returns |
|---|---|
| Bo cancels | true |
| sat-9's free places; its booked orders | 1; Ann |
| slot_of Bo | the empty string |
| Bo cancels again; Zed cancels; an empty order cancels | false; false; false |

| Option | Verdict |
|---|---|
| Release the place in the slot, but leave placed as it is | Breaks: slot_of Bo would still say sat-9, and Bo could never book again |
| Find Bo's slot by reading every slot | Works at a cost: placed already says sat-9 in one lookup |
| Take the order out of placed, then have its slot release it | Our pick |

The map's Slot gains release, and Schedule cancel.

{{figure: map@cancel}}

The cost: release scans one slot's short list for the name.

Ann would rather have sat-11. But a cancel then a book could leave her with no place at all.

## Step 4: Take the new place before giving up the old {#move}

Ann is in sat-9 and wants sat-11, which Cy fills. Her move must be refused, and she must still hold her place in sat-9 afterwards.

> Think first: Ann is in sat-9 and moves to full sat-11. In what order does move run, and where is Ann when it returns?

move refuses an order not in placed, a slot never added, and a move to the slot the order is already in. Then it asks the target to take the order. Only if take says yes does the old slot release it and placed change. The order goes on the end of the target's list, like any new booking.

{{code: Schedule.move}}

The last line hands the freed place on to whoever waits for it. Nobody waits yet, so it does nothing; step 6 writes it.

| Option | Verdict |
|---|---|
| Cancel, then book the new slot | Breaks: sat-11 is full, so Ann ends with no place, and the move answers false after changing everything |
| Free the old place first, and put the order back if the new slot refuses | Breaks: the undo puts Ann at the end of sat-9's list, behind Bo, so a refused move changes the order. With a waitlist it is worse (step 6) |
| Take the new place first, then free the old one | Our pick |

A refusal comes before anything is written, so Ann keeps sat-9 with no undo to write.

{{figure: move-order}}

{{fig:move-order}} puts the two orders side by side; free-first means freeing the old place before taking the new one. Look at its first row: for a moment Ann holds no place. We ran a copy of the reference solution with this one change, on sat-9 holding Ann and Bo. sat-11 refuses, the undo adds Ann at the end, and sat-9 lists Bo, Ann.

| Call | Returns |
|---|---|
| the store adds sat-14 with 2 | true |
| Ann moves to sat-11, which Cy fills | false; slot_of Ann still says sat-9, with 1 free |
| Ann moves to sat-9; to zz; Zed moves to sat-14 | false; false; false |
| Ann moves to sat-14 | true |
| sat-14's orders and free places; sat-9's free places | Ann and 1; 2 |

Without the own-slot check, Ann's move to sat-9 adds her twice, release takes one out, and the move answers true with nothing changed.

The map's Schedule gains move.

{{figure: map@move}}

The cost: between take and release, Ann is in two lists for a moment. With one call at a time nobody sees that moment; step 8 comes back to it.

sat-11 is full, and Di and Eve want it. Turned away, they have no way to be next.

## Step 5: Let orders wait for a full slot {#waitlist}

sat-11 is full with Cy. Di and Eve want it. They must be able to wait for a place, in the order they ask, and only while it is full.

> Think first: Fay asks to wait for sat-14, which has a free place. What does she hear, and what should she do instead?

A waitlist is the orders waiting for one full slot. It is **FIFO**, first in, first out: the first to join is the first served. Each slot owns one, a Waitlist that adds at the end, removes a name, and hands out the first. It knows nothing about capacity.

{{code: Waitlist}}

The schedule keeps a third map, waiting_at, from each waiting order to its slot. busy now reads placed and waiting_at. So an order is in one of three states: no place, booked, or waiting.

{{code: Schedule.busy}}

join_waitlist refuses an empty order, a slot never added, a busy order, and a slot with a free place. An order that finds a free place should book it.

{{code: Schedule.joinWaitlist}}

A waiting order has no slot, so slot_of answers the empty string. book refuses it through busy. move refuses it because placed has no entry. Neither method changes. waiting returns a copy of a slot's waitlist.

{{figure: states}}

{{fig:states}} draws the three states. Look at waiting: its only ways out are cancel and a freed place, which step 6 brings.

{{figure: joins}}

{{fig:joins}} runs the joins, a call a row. Look at Fay's row: sat-14 has a free place, so she is refused and should book it.

| Option | Verdict |
|---|---|
| A list of names on the slot | Works at a cost: it keeps the order, but the slot then counts places and keeps who waits, two jobs in one class |
| Let an order wait for two slots at once | Breaks: waiting_at holds one slot per order, so the second join would overwrite the first and the order could be promoted twice |
| Let a booked order wait for a better slot | Breaks: we were told a booked order moves instead; Cy, booked in sat-11, is refused |
| A Waitlist class each slot owns, that knows nothing of capacity | Our pick |

sat-11's waitlist is Di, then Eve, and Di's book and move of sat-14 both answer false.

The map adds Waitlist, owned by Slot.

{{figure: map@waitlist}}

The cost: a third record, waiting_at, must change with the waitlist itself. And nothing yet gives Di the place when Cy leaves.

Cy cancels, and right after, Bo presses book on sat-11. Who gets the place?

## Step 6: Hand a freed place to the first on the waitlist {#promote}

Cy cancels sat-11. Di waits first, and Eve behind her. Right after, Bo presses book on sat-11. Di must get the place, not Bo.

> Think first: Cy cancels sat-11 with Di waiting first, and Bo books right after. Who holds sat-11, and in which call did it happen?

A waiting order taking a freed place is a promotion. The call that frees a place hands it on before it returns. promote asks the slot for free places. While there is one and someone waits, it takes the first order from the waitlist, has the slot take it, and moves it from waiting_at to placed.

{{code: Schedule.promote}}

cancel calls it on the slot it freed, and move on the slot it left. cancel of a waiting order takes it off its waitlist and frees nothing.

{{code: Schedule.cancel}}

So, one call at a time, a slot with a free place has nobody waiting. That is why book never has to look at the waitlist.

{{figure: handover}}

{{fig:handover}} follows sat-11 through Cy's cancel and Bo's book. Look at the middle strip: Di holds the place before Cy's call returns, so Bo finds none.

| Option | Verdict |
|---|---|
| Tell Di a place is free, and let her book it | Breaks: Bo books first and gets it. Di leaves the waitlist, books, and finds sat-11 full: false |
| Make book read the waitlist and refuse anyone not first | Works at a cost: every way into a slot now reads the waitlist, and the place sits free until Di calls |
| Promote only in cancel | Breaks: a move out of a slot frees a place too; when Di moves to sat-14, Fay would wait while sat-11 sat free |
| Hand the place on in the same call that frees it | Our pick |

We ran the first row on a copy of the reference solution, with promote taken out of cancel. The real run:

| Call | Returns | sat-11 after |
|---|---|---|
| before | | Cy booked, Di then Eve wait, 0 free |
| Cy cancels | true | Di booked, Eve waits, 0 free |
| Bo books sat-11 | false | the same |
| Eve cancels while waiting | true | Di booked, nobody waits |
| Eve cancels again | false | the same |
| Fay joins sat-11 | true | Di booked, Fay waits |
| Di moves to sat-14 | true | Fay booked, nobody waits |

After Cy's cancel, slot_of Di says sat-11, and Di's later move leaves sat-14 listing Ann, Di with 0 free. So Di gets the place, inside Cy's call.

Step 4's freeing first now loses the place. On a copy changing only move, sat-9 is full with Ann and Bo, Eve waits for it, and sat-11 is full. Freeing Ann hands her place to Eve, sat-11 refuses, and the undo finds sat-9 full: Ann has nothing. The real move answers false and keeps her in sat-9.

The map's Schedule gains promote.

{{figure: map@promote}}

The cost: cancel and move now do more than free a place. Each frees one place, so each promotes at most one order; step 7 can promote several.

A driver for sat-14 calls in sick. Its capacity must drop with Ann and Di booked and two orders waiting.

## Step 7: Change a slot's capacity after orders are booked {#resize}

A driver for sat-14 calls in sick, so it can carry 1 order, not 2. Ann and Di are booked, and Bo and Eve join its waitlist. Later another van comes, and it can carry 3.

> Think first: sat-14 has capacity 1 and holds Ann and Di. Bo and Eve wait. Ann cancels. Who moves up, and why?

The capacity is one number on the slot, and set_capacity replaces it. It refuses a slot never added and a capacity below 0. Lowering it removes nobody: a place promised is kept.

{{code: Schedule.setCapacity}}

So a slot can hold more orders than its capacity. Free places are the capacity minus the orders booked, but never below 0, so no caller sees a negative. At capacity 1 with Ann and Di booked, 1 minus 2 is -1, shown as 0.

{{code: Slot.remaining}}

set_capacity ends with the same promote, which asks the slot for free places, not whether a place was freed.

{{figure: capacity}}

{{fig:capacity}} draws how many orders sat-14 holds after each call, with its capacity in the label. Look at the second bar: 2 orders under a capacity of 1, and nobody removed.

| Call | sat-14 lists | Waiting | Free |
|---|---|---|---|
| Bo, then Eve, join sat-14 | Ann, Di | Bo, Eve | 0 |
| set_capacity to 1 | Ann, Di | Bo, Eve | 0 |
| Cy books sat-14: false | Ann, Di | Bo, Eve | 0 |
| Ann cancels | Di | Bo, Eve | 0 |
| set_capacity to 3 | Di, Bo, Eve | nobody | 0 |

Ann's cancel freed a place, but 1 place minus 1 order leaves 0 free. Raising to 3 leaves 3 minus 1, so 2 free, and promote fills both. set_capacity for zz, or to -1, answers false.

We ran each wrong design below on a copy of the reference solution, changing that part. Each starts from sat-14 with 2 places, Ann and Di booked, and Bo and Eve waiting.

| Option | Verdict |
|---|---|
| Throw out the newest orders when the capacity drops | Breaks: we were told lowering removes nobody; lowered to 1, Di loses her place |
| Free places are simply the capacity minus the orders booked | Breaks: at capacity 1 with Ann and Di, remaining says -1 |
| Promote one waiting order for every place freed | Breaks: when Ann cancels at capacity 1, Di and Bo sit in 1 place |
| Promote while the slot has a free place, with free places never below 0 | Our pick |

{{figure: twist-resize}}

{{fig:twist-resize}} shows what the change touched. Look at the changed row: Slot, Schedule and SlotBooking, not one class.

The schedule sets the capacity, Java through a Slot setter and Python by writing the field. In Python the only Slot change is the floor in remaining. SlotBooking passes the new call on. The other methods and Waitlist don't change, because each asks the slot for room.

The map's Schedule gains setCapacity.

{{figure: map@resize}}

The cost: a slot stays over its capacity for as long as its orders stay, and nobody new gets in until enough leave.

Every stage is done. But when next week's slots open, a thousand customers press book in the same minute.

## Step 8: Let one call at a time change the schedule {#last-place}

Take a fresh Saturday, separate from steps 1 to 7. sat-9 holds Ann and has one place left, and Bo and Cy press book at the same moment, from two phones.

Each call runs on its own thread, a run of work that goes on beside others. Two threads are like two cashiers using one till at once: both can be inside the schedule together.

> Think first: Bo and Cy press book on sat-9's last place at the same moment. What can our code do, and what stops it?

No test can make two calls overlap, so the tests do not run this step, and you may skip it when practising. The reference solution, our model code, has no lock. Its tests make one call at a time, so nothing ever runs between two lines of a call.

Every claim so far that holds "one call at a time" leans on that. The values below come from running the reference's own pieces in the order shown.

{{figure: race}}

{{fig:race}} shows the two calls with nothing between them. Look at the replies: both hear sat-9 has 1 free place. Both are added, so sat-9 lists Ann, Bo, Cy in 2 places, and remaining says 0, not -1.

That's a **race condition**: a result that depends on which of two calls gets where first. take checks, then adds, and another thread can run between the two. A lock lets one call at a time run the code it guards, and the others wait.

A lock on each slot isn't enough, because busy reads the schedule's maps. We ran a copy of the reference solution with a lock on each slot, on sat-9 with 2 places and sat-11 with 1, both empty.

{{figure: race-order}}

{{fig:race-order}} shows Ann booking sat-9 and sat-11 from two tabs. Look at what each tab reads: placed has no Ann, so both pass busy, and both takes succeed.

placed keeps only sat-11, the last write, but sat-9 keeps Ann in its list. Cancel looks up placed, frees sat-11, and never touches sat-9. A second cancel answers false, so sat-9 holds her for ever.

| Option | Verdict |
|---|---|
| A lock on each slot | Breaks: no slot overfills through book alone, but Ann's two tabs take two locks, both read her as free, and she holds a place in sat-9 and sat-11 |
| A counter on each slot, raised only if below capacity, in one step | Breaks: the same; it guards one slot's count, not the list beside it or the map that says Ann is booked |
| A lock on each slot and each order, taken in a fixed order | Works at a cost: a move takes two slots, and promotion takes a waiting order after its slot; every method needs the same order |
| One lock on the schedule, taken in every public method | Our pick |

Put one lock on Schedule, and take it around step 2's book. In Java it is a ReentrantLock, a lock the thread holding it may take again.

```java
private final ReentrantLock lock = new ReentrantLock();

boolean book(String order, String slotId) {
    lock.lock();
    try {
        return bookUnlocked(order, slotId);  // step 2's book, renamed
    } finally {
        lock.unlock();
    }
}
```

```python
def book(self, order, slot_id):
    with self.lock:  # self.lock = threading.Lock(), made in __init__
        return self.book_unlocked(order, slot_id)  # step 2's book, renamed
```

Every public method of the schedule takes the same lock, the reads too: booked_orders copies a list that a cancel may be changing. In Python, a thread that holds a threading.Lock and asks for it again waits for ever. So no public method may call another public method. Only the schedule changes a slot or a waitlist, so nothing else needs a lock.

Locking book alone breaks. A cancel's promotion adds a waiting order to the list book is checking, and the two can take one place.

{{figure: race-locked}}

{{fig:race-locked}} runs Bo's and Cy's calls with the lock. Look at Cy's call: it waits, then finds sat-9 full and hears false. With the lock, Ann's two tabs answer true for sat-9 and then false for sat-11.

The map's Schedule note says where the lock goes.

{{figure: map@last-place}}

The cost: calls take turns across every slot. A thousand customers in a minute is 1000 / 60, about 17 calls a second. Each holds the lock for a map lookup or two and a scan of one slot's lists, in memory, so the calls wait very little. Anything slow, such as a message to the customer, stays outside the lock.

## The final design {#final}

{{figure: map}}

Read it from the top. SlotBooking passes every call on. Schedule knows where every order is, and only it calls take, release or a waitlist's methods. Each Slot alone decides whether it has room.

{{figure: di-moves}}

{{fig:di-moves}} is Di's move to sat-14 from step 6, with step 8's lock. Look at messages 3 and 4, the take before the release, and 6, Fay's promotion.

## In the interview {#interview}

One way to use 45 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: one place each, a refused move keeps its place, who gets a freed place |
| 10 | Steps 1 to 3: the slot and take, the schedule and placed, cancel |
| 8 | Step 4: move, take first |
| 10 | Steps 5 and 6: the waitlist and promotion |
| 5 | Step 7: the capacity change |
| 7 | Step 8, or a change from Go deeper |

Write take, book, move and promote in full. If time runs short, speak the rest, but trace Cy's cancel with Di waiting.

What each level should show:

{{levels}}

## Recap {#recap}

Each customer of the day broke the design once.

1. Cy turned away: a slot counts its places, and take is the one way in.
2. Ann asking twice: the map placed, written after take.
3. Bo's cancel: placed and the slot's list forget him in one call.
4. Ann's move: take the new place, then free the old.
5. Di and Eve: a waitlist on each slot, and waiting_at.
6. Cy's cancel: promote hands the place on in the same call.
7. The sick driver: the capacity replaced, free places never below 0.
8. Bo and Cy together: one lock on the schedule.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### Finer locks, taken in a fixed order {#finer-locks}

"One lock for the whole schedule sounds coarse. What would you do instead?"

Say each slot gets a lock for its list and waitlist, and one more lock guards placed and waiting_at. Ann's two tabs are stopped only if book, move and cancel hold that maps lock for the whole call. Then the slot locks add nothing: it is one lock again, and no two moves can wait on each other.

Real parallelism needs a lock for each order and one for each slot, taken in one fixed order: the order's lock first, then the slots' locks by name. Ann's two tabs then queue on Ann's lock.

{{figure: finer-locks}}

In that design a move takes two slot locks. {{fig:finer-locks}} shows Ann moving from sat-9 to sat-11 while Fay moves the other way, each taking its own slot's lock first. Look at the first two rows: each waits for the other for ever. Taking slot locks by name stops it.

Promotion finds its order only once it holds the slot's lock, which breaks the fixed order. At about 17 calls a second, one lock is simpler.

### Express slots that take only marked orders {#express}

"Express slots cost more and take only orders marked urgent. How do you add them?"

{{figure: twist-express}}

Look at the new part: a rule the slot owns. It is an interface, a promise that a class has a named method, here one that says whether an order may enter. The slot's take asks it beside the room check. So book, move and promotion all pass through it. An evening slot needs no new class at all: it is a slot with a name and a capacity.

book takes the mark, and the schedule keeps it. promote must skip an order take refuses, and today it doesn't. We ran, for example, exp-9 with 1 place, Ann booked, Bo waiting, and a take that refuses Bo. Ann cancels: exp-9 lists nobody, yet slot_of Bo says exp-9. join_waitlist asks the rule too.

### Slots that belong to a delivery zone {#zones}

"Each slot belongs to a delivery zone, and an order can only use slots in its own zone. Where does that go?"

{{figure: twist-zones}}

Look at the changed row. A slot gains a zone, and so does an order, given when it books and kept by the schedule. The slot's take gets the order's zone and refuses another. The handover and joining pass the same check, as with express slots.

The room check, the order of a move's steps and Waitlist stay.

### At most two orders for one customer in a slot {#per-customer}

"A customer may have at most two orders in one slot. What changes?"

{{figure: twist-per-customer}}

Look at the asked row: an order name alone can't say whose it is. So book takes a customer, and the schedule keeps each order's owner. The slot counts its orders by owner beside the room check, and take is passed the owner. promote must skip an order take refuses. cancel passes the owner to release, which lowers the count. Waitlist and the maps' keys stay.

### Slots in a database {#database}

"The store restarts every night. What would a database keep?"

{{figure: database}}

A database keeps data through a restart, in tables, each a list of rows of one shape. Look at the three tables: each slot's capacity, each booked order and its slot, each waiting order and its place on the waitlist. Taking a place is one conditional update, a write that changes a row only if a test on it holds: booked below capacity.

A unique key, a column no two rows share, keeps an order to one place. A transaction, writes that land together or not at all, holds the cancel and its promotion. The database's count of booked orders is the counter step 1 chose not to keep, so the same write must change it and the bookings.

### In a machine coding round {#coding-round}

A machine coding round is a timed exercise where you write the working code, not a design on a whiteboard. You have about two hours. Write a Java file for each class, Slot, Waitlist, Schedule and SlotBooking, and four Python files, with SlotBooking in `solution.py`.

{{timeplan}}

Get book and cancel right first, then move, the waitlist and the capacity change. Leave time for a demo of Cy's cancel with Di waiting. The reviewer asks where the room check lives, why move takes first, and who gets a freed place.

### In an implementation round {#stage-by-stage}

Book and cancel is steps 1 to 3, move step 4, waitlists steps 5 and 6, and the capacity change step 7. Step 8 has no stage and may be skipped.

The tests that catch people check these. A booked order that books again is refused, and so is a move to the slot it is in. A refused move keeps its place, and a join with a free place is refused. A waiting order can't book, a move out promotes, and a lowered capacity promotes nobody.
