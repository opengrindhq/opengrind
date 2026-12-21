## The question {#question}

A car showroom sells cars, each one a real car on the floor. Each has a vin, the identification number stamped on it, a model and a price. A salesperson books one car for one customer. If the customer wants finance, the salesperson starts a loan for that booking, and the loan is checked until it is approved or rejected.

{{figure: showroom-floor}}

We'll follow one morning. V1 is a hatch at 1,500,000 cents (15,000.00), V2 a sedan at 2,500,000 cents, and V3 an suv at 4,000,000 cents. Times are minutes of the day, so 600 is ten in the morning.

1. Ann books V1 at 600, and Cy is turned away from it.
2. Bo books V2 and cancels. Cy books it and pays cash.
3. Ann asks for a loan on V1, and it is approved.
4. Dee books V3. Her first loan is rejected, and she cancels during her second.
5. Eve books V3 at 700, and nobody comes back for it.

Here's one problem to keep in mind. When Dee's loan is rejected, her booking goes back to held and keeps V3, and later she cancels. The puzzle is which object moves which, so a move of the loan never leaves the booking behind. Steps 8 and 9 answer it.

Your code is checked by a fixed set of tests. They call one class, Showroom, one call at a time, and compare the answers.

## What we're building {#scope}

Ask before you draw a class.

| You ask | They say |
|---|---|
| What calls does the showroom take? | The calls in the table below. More come later in the round. |
| What is a car, and which adds are turned away? | A vin, a model and a price in whole cents. An empty vin or model, a price of 0 or less, or a vin already in stock gets false. |
| When is a booking refused, and how are bookings named? | B-1, B-2 and so on, in the order made. An unknown car, a car an active booking holds, or an empty customer gets the empty string and uses no id. One customer may book many cars. |
| What happens to a cancelled booking? | It stays cancelled for good and frees its car, which a new booking may take. |
| In what order is the free list, and what about an id that isn't there? | In the order the cars were added. An unknown id gets the empty string or false. Nothing throws. |
| How is time given, and is anything random, saved or shared? | Whole minutes, on the call, always in order. Nothing is random or saved, and one call comes at a time. |

These are the calls, with the tests' names. A price or an amount is in whole cents, a time in minutes, a loan's length in whole months. The last eight arrive later in the round, with loans and lapsing.

| Call | Takes | Answers; when refused |
|---|---|---|
| add_vehicle | vin, model, price | true; false |
| book | vin, customer, the minute | the booking's id; the empty string |
| cancel | a booking's id | true; false |
| booking_state, is_available, available | an id, a vin, nothing | its state, whether that car is free, the free vins; the empty string, false |
| start_loan | booking, kind, amount, months | the loan's id, L-1 and so on; the empty string |
| verify, approve, reject | a loan's id | true; false |
| loan_state, confirm | a loan's id, a booking's id | its state, true; the empty string, false |
| set_hold_minutes, expire | minutes, the minute now | nothing, how many lapsed |

A refused call changes nothing, uses no id and never throws, and the same calls always give the same answers.

We leave out payments, interest and credit checks: a loan is its amount, its months and its state. There are no roles: any caller may make any call, and the design says which call makes which move. Nothing is saved to disk.

## Step 1: Keep each car once, by its vin {#stock}

The showroom has three cars, and nothing holds them yet. A second V1, a van priced at 0 and a van with no vin must all answer false and change nothing.

> Think first: V1, V2 and V3 are in stock. What do a second V1 and a van priced at 0 answer, and why?

A Vehicle is one real car: its vin, its model and its price in whole cents. Two hatches of one model are two Vehicles.

Stock keeps the vehicles in a map, a lookup from a key to a value, with the vin as the key. Java's LinkedHashMap and Python's dict also remember the order keys were added, so the free list comes out in order.

| Option | Verdict |
|---|---|
| A plain list of cars, searched for a used vin | Works at a cost: the same answers, but every add and every lookup walks the list |
| A map from vin to car that keeps the order added | Our pick |

{{figure: stock-adds}}

{{fig:stock-adds}} runs the six adds. The vin alone decides a repeat, so V1 as a coupe is refused. The stock holds V1, V2 and V3, in that order.

This is a sketch of the first Vehicle. Step 3 adds one field to it.

```java
class Vehicle {
    final String vin;
    final String model;
    final long price;

    Vehicle(String vin, String model, long price) {
        this.vin = vin;
        this.model = model;
        this.price = price;
    }
}
```

```python
@dataclass
class Vehicle:
    vin: str
    model: str
    price: int
```

Stock.add checks every value before it stores anything, so a refusal leaves the stock as it was.

{{code: Stock.add}}

{{code: Stock.find}}

Letting a used vin replace the old car is the easy slip. We tried it on a copy of the code: the coupe answers true, Ann's hatch is gone, and 1 of the 40 tests fails.

{{figure: map@stock}}

The cost is small: each car keeps its vin twice, as the key and in the car. But Ann wants V1, and nothing records that a customer has picked a car.

## Step 2: Make a booking its own object {#booking}

Ann books V1 at 600 and should get B-1. A booking for V9, which isn't in stock, and one with no customer must answer the empty string and use no id. So Bo's booking of V2 at 610 must be B-2.

> Think first: Ann has B-1. A booking for V9 and one with no customer are refused, then Bo books V2. What id does he get, and why?

| Option | Verdict |
|---|---|
| Put the customer and the time on the car | Works at a cost: booking_state must search the cars for an id |
| A Booking object, kept under its id | Our pick |

A Booking is one car held for one customer: its id, the Vehicle, the customer and the minute it was made. The car stays in the stock; the booking comes and goes.

A new class, Desk, owns the stock and the bookings, and every booking goes through it. It keeps the bookings in a map from id to booking, in the order made. Desk.book checks the car and the customer first, and makes nothing when either fails.

The id is the number of bookings so far plus one. A refusal makes no booking, so it uses no number.

{{figure: booking-ids}}

For now a Booking keeps its state as a plain word, held, in a field. This is a sketch of the first Desk.book. It checks that the car exists and the customer isn't empty, and nothing more:

```java
Booking book(String vin, String customer, long at) {
    Vehicle vehicle = stock.find(vin);
    if (vehicle == null || customer.isEmpty()) return null;
    Booking booking = new Booking("B-" + (bookings.size() + 1), vehicle, customer, at);
    bookings.put(booking.id, booking);
    return booking;
}
```

```python
def book(self, vin, customer, at):
    vehicle = self.stock.find(vin)
    if vehicle is None or not customer:
        return None
    booking = Booking(f"B-{len(self.bookings) + 1}", vehicle, customer, at)
    self.bookings[booking.id] = booking
    return booking
```

Showroom, the class the tests call, is a **facade**: one thin class in front that passes each call on, so the classes behind it can change. It decides one thing itself. Desk answers nothing for a refusal, and Showroom turns that into the empty string.

{{code: Showroom.book}}

Numbering bookings by every call to book is the slip here. On a copy that does it, Bo's booking is B-4, and 1 of the 40 tests fails.

{{figure: map@booking}}

It costs one object for every booking, kept for good. And at 615 Cy asks for V1. This sketch checks nothing about Ann, so it gives him B-3.

## Step 3: Let one flag on the car say it is taken {#one-holder}

Cy asks for V1 at 615, while Ann's B-1 holds it, and the sketch hands him B-3. Two customers now think they have one car. Cy must get the empty string, and V1 must not be on the free list.

> Think first: Ann's B-1 holds V1, Bo's B-2 holds V2, and V3 is free. What should book(V1, cy, 615), is_available(V1) and available() answer?

| Option | Verdict |
|---|---|
| Search the bookings for an active one on this car | Works at a cost: the same answers in every test, but each book walks every booking ever made |
| One flag on the car, set and read only by Desk | Our pick |

Vehicle gains held, a flag that says a booking holds it. Desk.book refuses a car that is held. It sets held only after every check has passed, in the same method, so no call comes between the check and the set.

{{code: Vehicle}}

{{code: Desk.book}}

That keeps one **invariant**, a rule that is true after every call: a car is held exactly when an active booking holds it. Only Desk changes the flag. Step 4 adds the one place that clears it, when a booking ends.

{{figure: one-car}}

{{fig:one-car}} is Cy's call: V1 is held, so he gets the empty string. Now is_available reads the flag, and is false for a car not in stock. And available keeps the cars that aren't held, in order: V3 alone, since Bo holds V2.

{{code: Desk.isAvailable}}

{{code: Stock.available}}

Showroom's isAvailable and available only pass the call on.

Two slips fail. Marking the car taken before checking the customer means the booking with no customer leaves V2 held, so Bo is refused: on a copy, 1 of the 40 tests fails. Refusing a customer who already holds a car breaks the rule that one customer may book many cars, and 3 fail.

{{figure: map@one-holder}}

The cost: two places must agree, the flag and the booking, so only Desk may change the flag. And Bo has changed his mind about V2, but nothing yet ends a booking.

## Step 4: Cancel a booking and free its car {#cancel}

Bo cancels B-2. V2 must be free at once, and B-2 must say cancelled for good. A second cancel must answer false, and Cy's new booking of V2 at 620 must be B-3.

> Think first: Bo holds B-2 on V2, the only booking so far besides Ann's. He cancels it, then cancels again, and Cy books V2. What do the two cancels, booking_state(B-2) and Cy's book answer?

cancel finds the booking and refuses one that is not held. Then it marks the booking cancelled and clears its car's flag. This is a sketch; step 9 gives the whole cancel.

```java
boolean cancel(String bookingId) {
    Booking booking = bookings.get(bookingId);
    if (booking == null || !"held".equals(booking.state)) return false;
    booking.state = "cancelled";
    booking.vehicle.held = false;
    return true;
}
```

```python
def cancel(self, booking_id):
    booking = self.bookings.get(booking_id)
    if booking is None or booking.state != "held":
        return False
    booking.state = "cancelled"
    booking.vehicle.held = False
    return True
```

The booking stays in Desk's map. So booking_state still answers cancelled, and the next id is still one more than the count.

{{code: Showroom.bookingState}}

{{figure: v2-morning}}

{{fig:v2-morning}} is V2's morning. After the cancel, available answers V2 and V3, and Cy's booking is B-3. A cancel of B-9, which doesn't exist, answers false. A cancelled booking is final: the car gets a new booking, not the old one back.

Two slips fail here. Deleting the booking when it is cancelled loses its state. On a copy, booking_state(B-2) answers the empty string and Cy's booking is B-2 again: 4 of the 40 tests fail. Leaving the car taken until someone frees it keeps V2 off the free list, so Cy's booking is refused, and 10 of the 40 tests fail.

{{figure: map@cancel}}

The cost: every booking stays in memory for good. And Cy pays cash, so his booking must move to confirmed, and still be cancellable. States set by hand in each method get hard to follow.

## Step 5: Write a booking's moves in one table {#lifecycle}

Cy pays cash for V2. confirm must move his held B-3 to confirmed, and a second confirm must answer false. A confirmed booking may still be cancelled, but Bo's cancelled B-2 can't be confirmed.

> Think first: Cy's B-3 is held and Bo's B-2 is cancelled. What do two confirms of B-3 and one of B-2 answer, and may a confirmed booking still be cancelled?

| Option | Verdict |
|---|---|
| An if on the state in every method that moves a booking | Works at a cost: the same answers, but the allowed moves are spread over every method |
| One table of moves in a small class, used by every booking | Our pick |

A **state machine** is a set of states and the only moves allowed between them. Ours is a small class, Lifecycle. It holds the current state and a table from each state to the states it may move to. Its moveTo makes a move only if the table has it, and answers whether it did.

{{code: Lifecycle}}

A Booking keeps one Lifecycle, starting at held, and passes its moves on. Its table so far is this sketch; step 10 shows it whole. In Java it sits on Booking as MOVES, and in Python it is BOOKING_MOVES, beside the class in models.py.

```java
static final Map<String, List<String>> MOVES = Map.of(
    "held", List.of("confirmed", "cancelled"),
    "confirmed", List.of("cancelled"),
    "cancelled", List.<String>of());
```

```python
BOOKING_MOVES = {
    "held": ("confirmed", "cancelled"),
    "confirmed": ("cancelled",),
    "cancelled": (),
}
```

{{code: Booking.moveTo}}

{{figure: booking-moves}}

The table says which moves exist, and Desk says which call makes which. Now cancel asks the booking to move to cancelled, which the table allows from held and from confirmed. But confirm asks for held itself, then moves.

{{code: Desk.confirm}}

So confirm(B-3) finds held and answers true. Again, the state is confirmed: false. confirm(B-2) finds cancelled: false.

Making confirmed final looks tidy, but we were told cancel works on a confirmed booking. On a copy, a cancel after a cash confirm answers false, and 2 of the 40 tests fail.

{{figure: map@lifecycle}}

The cost: every state is a string, and a typo in the table is a move nobody can make. Ann now wants a loan for V1, and a loan has states of its own.

## Step 6: Give the loan a state machine of its own {#loan}

Ann starts a standard loan on B-1. The loan must say applied while the booking says pending. A pending booking takes no second loan and can't be confirmed for cash. Cy's confirmed B-3 takes no loan at all.

> Think first: B-1 is held and Cy's B-3 confirmed. Ann calls start_loan(B-1, standard, 1200000, 60). What should booking_state(B-1), loan_state(L-1) and a second start_loan on B-1 answer?

| Option | Verdict |
|---|---|
| One state on the booking for both | Breaks: B-1 must say pending while L-1 says applied, and one field can't answer both |
| A second Lifecycle, with the loan's own table | Our pick |

A Loan is one application: its id, its Booking, the amount, the months, and a Lifecycle of its own that starts at applied. Loan ids are counted like booking ids: L-1, L-2, and a refusal uses none.

start_loan works only on a held booking. It makes the loan, gives the booking a link to it, and moves the booking from held to pending. So the booking's table grows one move, held to pending. Each knows the other: the loan its booking, and the booking its latest loan.

This is a sketch. It takes any kind named standard or short and checks no amount yet:

```java
Loan startLoan(String bookingId, String kindName, long amount, int months) {
    Booking booking = bookings.get(bookingId);
    boolean known = "standard".equals(kindName) || "short".equals(kindName);
    if (booking == null || !known || !"held".equals(booking.state())) return null;
    Loan loan = new Loan("L-" + (loans.size() + 1), booking, amount, months);
    loans.put(loan.id, loan);
    booking.loan = loan;
    booking.moveTo("pending");
    return loan;
}
```

```python
def start_loan(self, booking_id, kind_name, amount, months):
    booking = self.bookings.get(booking_id)
    known = kind_name in ("standard", "short")
    if booking is None or not known or booking.state() != "held":
        return None
    loan = Loan(f"L-{len(self.loans) + 1}", booking, amount, months)
    self.loans[loan.id] = loan
    booking.loan = loan
    booking.move_to("pending")
    return loan
```

verify moves a loan from applied to verified, so the loan's table so far has that one move. Step 9 shows it whole.

{{code: Desk.verify}}

{{code: Showroom.loanState}}

{{figure: two-machines}}

So start_loan(B-1, standard, 1200000, 60) is L-1: B-1 pending, L-1 applied. A second start_loan on B-1 finds it pending and answers the empty string. Then confirm(B-1) answers false, and start_loan on Cy's confirmed B-3 the empty string. Last, verify(L-1) answers true, then false.

Letting a pending booking take a second loan breaks that rule. On a copy, start_loan(B-1, short, 500000, 12) answers L-2, and 1 of the 40 tests fails.

{{figure: map@loan}}

The cost: two links to keep in step, booking to loan and loan to booking. And nothing checks the amount. Dee could ask for more than V3 costs, or for 30 months on a short loan.

## Step 7: Let each kind of loan judge its own limits {#loan-kinds}

Dee books V3, at 4,000,000 cents, at 630. A standard loan may be at most 80 percent of the price over 12 to 84 months, so 3,200,001 cents must be refused. A short loan may be the whole price but over 3 to 24 months, so 30 months must be refused. Kinds called balloon and Short don't exist.

> Think first: Dee's B-4 holds V3 at 4,000,000 cents. What do a standard loan of 3200001 over 60 months and a short loan of 4000000 over 30 answer, and what is B-4 afterwards?

| Option | Verdict |
|---|---|
| An if on the kind name inside start_loan | Works at a cost: the same answers, but every new kind edits the method that links the two machines |
| A kind object with accepts, looked up by name | Our pick |

Each kind is a small object with one method, accepts. It takes the amount, the months and the car's price, and says yes or no. That is the **strategy pattern**: a rule kept in a small object of its own, picked by name, so callers stay the same for every rule.

{{code: StandardLoan}}

{{code: ShortLoan}}

Java writes the shape both share as an interface, LoanKind, with that one method. Python has no such type: any object with accepts will do. The lookup by name is the one place each language differs. Java has a private method on Desk; Python has a map beside the kinds in loans.py.

```java
private LoanKind kindNamed(String name) {
    return "standard".equals(name) ? new StandardLoan() : "short".equals(name) ? new ShortLoan() : null;
}
```

```python
KINDS = {"standard": StandardLoan(), "short": ShortLoan()}
```

start_loan checks the booking, the kind and the limits before it changes anything. A refusal leaves B-4 held.

{{code: Desk.startLoan}}

{{figure: loan-limits}}

{{fig:loan-limits}} is Dee's five tries. 3200001 times 100 is above 4000000 times 80, so the standard loan is refused. The short loan over 30 months is refused, and balloon and Short find no kind. The short loan of 4000000 over 24 months is L-2, and B-4 is pending.

An aside: the 80 percent is checked in whole numbers, the amount times 100 against the price times 80, so nothing rounds. Ann's 1200000 on 1500000 is exactly 80 percent, and passes. The price times 0.8 passes every test too, but it is floating point, with limited digits, and above about 9,000 trillion cents it can be wrong both ways.

Three slips fail on a copy. Matching the kind name without case makes Short a short loan: 1 of the 40 tests fails. A short loan below the price, not up to it, refuses Dee's 4000000: 2 fail. Moving the booking to pending before asking the kind leaves B-4 pending after a refusal, so the good loan is refused: 4 fail.

{{figure: map@loan-kinds}}

The cost: a class for each kind, however small its rule, and a line in the lookup. And Ann's L-1 is verified. Approving it must confirm her booking, and rejecting Dee's must send hers back.

## Step 8: Move the loan and its booking together {#linked-moves}

Approving Ann's verified L-1 must confirm B-1. Rejecting Dee's L-2 must send B-4 back to held, keeping V3, so she can apply again. L-2 can't be approved before it is verified, and Ann's approved L-1 can't be rejected.

> Think first: Ann's L-1 is verified and B-1 pending. Dee's L-2 is applied and B-4 pending. What do approve(L-2), approve(L-1) and reject(L-1) answer, in that order?

approve and reject are Desk's, because each moves two machines. Each starts with a **guard**: a check that every part of a change is allowed, made before any part is done. It asks the loan whether it may move, and the booking whether it may follow.

It moves neither unless both say yes. Then it moves the loan and the booking in the same call.

{{code: Desk.approve}}

{{code: Desk.reject}}

The tables gain the moves these calls need. A booking may go from pending to confirmed or back to held. A loan may go from verified to approved, and from applied or verified to rejected.

The booking half of each check changes no answer today. A loan that is applied or verified always has a pending booking, and we tried both calls without it on a copy: every answer stayed the same. It keeps the rule true if a later change breaks that link.

{{figure: linked-table}}

{{fig:linked-table}} runs the calls. approve(L-2) while applied answers false. approve(L-1) answers true, and B-1 is confirmed. reject(L-1) answers false, because approved may not move to rejected. Then verify(L-2) and reject(L-2) answer true: L-2 rejected, B-4 held, V3 still not free.

Rejection leaves the car's flag alone, since the booking still holds it. A second reject(L-2) answers false. Dee's new start_loan(B-4, standard, 3200000, 84) is L-3.

Four slips fail, each tried on a copy of the code:

- Confirming the booking in a second call leaves B-1 pending after approve, and 3 of the 40 tests fail.
- Freeing the car on a rejection makes is_available(V3) true, and 1 fails.
- Allowing approve straight from applied makes approve(L-2) true, and 1 fails.
- Letting confirm ask the table alone confirms B-1 for cash while L-1 is open, and 1 fails.

{{figure: map@linked-moves}}

The cost: Desk grows a method for each move that touches both machines. And Dee now cancels B-4 while L-3 is applied. The cancel of step 4 frees the car but knows nothing of loans.

## Step 9: End a booking by one path {#release}

Dee cancels B-4 while L-3 is applied. V3 must be free, and L-3 must become withdrawn and move no further. Her rejected L-2 must stay rejected. A cancel of an approved booking must withdraw its loan too.

> Think first: B-4 is held by Dee, its latest loan is L-3, applied, and her older L-2 is rejected. She cancels B-4. What happens to V3, to L-3 and to L-2?

| Option | Verdict |
|---|---|
| Each call that ends a booking frees the car and withdraws the loan in its own lines | Works at a cost: the same answers today, but each new way to end a booking must remember both |
| One release, asked by every call that ends a booking | Our pick |

release ends a booking. It moves the booking to its final state, clears the car's flag, and asks the booking's latest loan to move to withdrawn. If the booking can't move, release changes nothing. In Python it is _release, since only Desk calls it.

{{code: Desk.release}}

cancel is release with cancelled. The booking's table gains pending to cancelled, so a cancel works on held, pending and confirmed.

{{code: Desk.cancel}}

The loan's table is now whole. withdrawn comes from applied, verified and approved, and not from rejected.

```java
static final Map<String, List<String>> MOVES = Map.of(
    "applied", List.of("verified", "rejected", "withdrawn"),
    "verified", List.of("approved", "rejected", "withdrawn"),
    "approved", List.of("withdrawn"),
    "rejected", List.<String>of(),
    "withdrawn", List.<String>of());
```

```python
LOAN_MOVES = {
    "applied": ("verified", "rejected", "withdrawn"),
    "verified": ("approved", "rejected", "withdrawn"),
    "approved": ("withdrawn",),
    "rejected": (),
    "withdrawn": (),
}
```

Loan is finished too: its fields, and the same three small methods as Booking, each passing to its Lifecycle.

{{figure: dee-cancels}}

{{fig:dee-cancels}} follows Dee's cancel, one move at a time.

L-2 stays rejected for two reasons. Here, B-4 points at L-3, so release never asks L-2. And when the latest loan is the rejected one, as when Dee cancels straight after a rejection, the table refuses the move.

After the cancel, verify(L-3) answers false, and a second cancel(B-4) answers false, because cancelled moves nowhere.

Searching every loan for the ones on this booking gives the same answers, but each cancel walks every loan ever made. Setting the loan to withdrawn whatever its state breaks the rule. On a copy, a cancel straight after a rejection turns that loan withdrawn: 2 of the 40 tests fail.

{{figure: map@release}}

The cost: release trusts the table to refuse a loan that must stay as it is. And Eve books V3 at 700, and nobody comes back. The car shouldn't wait for ever.

## Step 10: Lapse old bookings, with the time as an argument {#expiry}

Eve books V3 at 700 and starts a loan, L-4. Her booking must lapse once it has waited 30 minutes, and her loan must be withdrawn. Until a limit is set nothing lapses, and a limit of 0 is ignored. Ann's and Cy's confirmed bookings must stay.

> Think first: B-1 and B-3 are confirmed, B-2 and B-4 cancelled, and Eve's B-5 from 700 is pending. The limit is set to 30, then to 0. What do expire(729) and expire(730) answer?

| Option | Verdict |
|---|---|
| Read the clock inside expire | Breaks: a test can't choose the time, so the same calls give different answers |
| An if that skips confirmed bookings | Works at a cost: the same answers, but it says again what the table already says |
| The time on the call, and release with expired | Our pick |

set_hold_minutes keeps a limit of 1 or more and ignores anything else. With no limit, expire answers 0.

{{code: Desk.setHoldMinutes}}

expire takes the time now as an argument and walks every booking. It asks release to move each one at least the limit old to expired, and counts only the ones that moved. Nothing reads a clock, so a test gives the time it wants.

{{code: Desk.expire}}

The table does the rest. Only held and pending may move to expired, so confirmed and final bookings refuse. Here is the booking's table whole, with expired added:

```java
static final Map<String, List<String>> MOVES = Map.of(
    "held", List.of("pending", "confirmed", "cancelled", "expired"),
    "pending", List.of("held", "confirmed", "cancelled", "expired"),
    "confirmed", List.of("cancelled"),
    "cancelled", List.<String>of(),
    "expired", List.<String>of());
```

```python
BOOKING_MOVES = {
    "held": ("pending", "confirmed", "cancelled", "expired"),
    "pending": ("held", "confirmed", "cancelled", "expired"),
    "confirmed": ("cancelled",),
    "cancelled": (),
    "expired": (),
}
```

{{figure: lapse-times}}

{{fig:lapse-times}} runs it. expire(710), before any limit, answers 0. The limit is set to 30, then to 0, which is ignored, so 30 stays. At 729, B-5 is 29 minutes old: 0. At 730 it is exactly 30, so it lapses, and expire answers 1.

B-5 is expired, L-4 withdrawn and V3 free. B-1 is still confirmed and L-1 still approved. An expired booking is final: cancel(B-5) answers false, start_loan on it the empty string, and Eve's new booking at 735 is B-6.

Four slips fail, each tried on a copy:

- Lapsing only past the limit makes expire(730) answer 0: 6 of the 40 tests fail.
- Counting every booking old enough makes expire(729) answer 4: 3 fail.
- Withdrawing the loan before trying the booking leaves B-1 confirmed but L-1 withdrawn at 730. No test catches it.
- Storing any limit, 0 included, makes expire(730) answer 0. No test catches that either.

{{figure: map@expiry}}

Each expire walks every booking ever made, the final ones too. The design is done.

## The final design {#final}

{{figure: map}}

Read it from the top. Showroom passes every call to Desk, which owns the stock, the bookings and the loans. Each Booking and each Loan has its own Lifecycle and table. A loan's kind judges the amount and the months.

{{figure: approve-flow}}

{{fig:approve-flow}} follows Ann's approval through every class: both machines are asked first, then both move.

{{figure: lapse-flow}}

{{fig:lapse-flow}} follows expire(730). The four older bookings refuse, and only Eve's moves.

The code has no lock, thread, clock, disk or randomness. Every time comes on the call. Everything lives in memory, so a restart loses the stock, every booking and every loan; a database version would save all three, with their states and links.

A new kind of loan is a class and a line in the lookup. A new rule about which call makes which move opens Desk, and a new state opens a table.

## In the interview {#interview}

Talk the design through, and write the methods that carry a rule: book, start_loan, approve, reject and release. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what's refused, how ids count, what's left out |
| 10 | Steps 1 to 4: the stock, the booking, the flag, the cancel |
| 8 | Steps 5 and 6: the table of moves, and the loan's own |
| 6 | Step 7: the kinds of loan |
| 8 | Steps 8 and 9: moving both together, and one way to end |
| 4 | Step 10: bookings that lapse |
| 4 | Two salespeople at once, or a new kind |

Say early that a car and a booking are different things. Trace Dee's rejection and cancel aloud, where the two machines meet. If time runs short, speak the kinds of loan instead of writing them.

The usual pushes are two salespeople on one car, a new kind of loan, electric cars, and a rejection that frees the car. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with a stock of cars and let each customer break the design.

1. Three cars and a repeat: a map from vin to car, in the order added.
2. Refusals that must use no id: a Booking, kept by Desk, numbered by count.
3. Cy given Ann's car: one held flag, set only when every check passes.
4. Bo's cancel: the booking stays, cancelled, and its car is freed.
5. Cy's cash: one table of a booking's moves.
6. Ann's loan: a second machine, linked both ways.
7. Dee's limits: a kind object that judges its own.
8. Approval and rejection: one check of both machines, then both moves.
9. Dee's cancel: one release for every way a booking ends.
10. Eve's wait: the time on the call, and release with expired.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

The first four are changes an interviewer may ask for. For each, name the classes that change and the ones that don't, before any detail.

### Two salespeople at once {#two-salespeople}

"Two salespeople try to book the same car at the same moment. What stops both from winning?"

The tests make one call at a time, so the code leaves the lock out. With two threads, two books of V1 can both read held as false, and both answer an id.

{{figure: race}}

The fix is one lock on Desk, taken once at each public entry: book, cancel, confirm, the loan calls and expire. The reads take it too, or booking_state could see a cancel half done, the booking cancelled and the flag still set.

```java
synchronized boolean cancel(String bookingId) {
    Booking booking = bookings.get(bookingId);
    return booking != null && release(booking, "cancelled");
}
```

```python
def cancel(self, booking_id):
    with self.lock:
        booking = self.bookings.get(booking_id)
        return booking is not None and self._release(booking, "cancelled")
```

release takes no lock of its own, because cancel and expire already hold it. Python's threading.Lock, made in the constructor, waits for ever if one thread takes it twice. Java's synchronized, like any reentrant lock, may be taken again by the thread that holds it.

{{figure: race-lock}}

The loser waits, finds V1 held, and gets the empty string like any refusal.

### A new kind of loan {#new-loan-kind}

"A new kind of loan arrives with its own rule for amount and months. How do you add it?"

{{figure: twist-kind}}

Say a dealer loan allows at most 90 percent over 12 to 60 months. In Python it is a class, DealerLoan, and an entry in KINDS in loans.py. In Java it is a class that implements LoanKind and a branch in Desk's kindNamed.

start_loan, the tables and the booking link stay as they are. On a copy, all 40 tests still pass, and on V3, 3,600,001 cents is refused and 3,600,000 is L-1.

### Electric cars with a grant {#electric-cars}

"Electric cars come with a grant, so the loan should be worked out on a lower price. Where does that go?"

{{figure: twist-electric}}

Vehicle gains loanPrice, which answers the price. ElectricVehicle, a new class, answers the price less its grant. start_loan asks the car for its loan price, so the kinds never learn about grants.

add_vehicle can't say a car is electric, so Showroom and Stock need a new call to add one. On a copy, all 40 tests pass. On a car at 4,000,000 cents with a grant of 500,000, a standard loan of 3,200,000 is refused and 2,800,000 is L-1.

### A rejection that frees the car {#reject-frees}

"After a rejected loan the car should go back on sale instead of staying held. What changes?"

{{figure: twist-reject}}

No table changes. Two lines of Desk.reject do: its check asks whether the booking may move to cancelled, and its move becomes release with cancelled. So the booking ends by the same path as a cancel.

The order matters. Move the loan to rejected first, then release: the loan stays rejected. Release first, and release withdraws the loan before reject can reject it. On a copy, 5 of the 40 tests fail, because they test the old rule.

### What each call costs {#costs}

add_vehicle, book, cancel and each move are one lookup in a map. available walks the stock. expire walks every booking ever made, and that list only grows.

Dropping final bookings would break the ids, which count every booking so far. So keep a separate counter for ids, or a list of active bookings that expire walks.

Java's long overflows both ways in the 80 percent check. On a car above about 1.15e17 cents, the price times 80 wraps, and a 1-cent standard loan is refused in Java and accepted in Python.

On V1, a loan of 9.3e16 cents wraps the amount times 100, and is L-1 in Java and refused in Python. A checked multiply, such as Math.multiplyExact, that treats overflow as a refusal fixes both. No test reaches either.

### In a machine coding round {#coding-round}

You have about two hours, and code that has to run. One file for each class: Vehicle, Stock, Booking, Lifecycle, Loan, the kinds, Desk and Showroom.

{{timeplan}}

Build the stock and book first, then the flag and cancel. Then Lifecycle and the loan, then approve, reject and release, and expiry last. Keep time for a demo of the morning that prints each answer and state. The reviewer will ask what a new kind touches.

### In an implementation round {#stage-by-stage}

The work comes in three parts, and each adds to the last. **Stock and bookings** is steps 1 to 4: watch refusals that use an id, and a cancel that leaves the car taken. **Loans** is steps 5 to 9: watch exactly 80 percent, approve before verify, and a rejected loan withdrawn by a cancel. **Expiry** is step 10: watch an age equal to the limit.

Some slips pass every test: a free list sorted by vin, a stored limit of 0, a refused limit of 1, and verify on a decided loan. So does an approved loan withdrawn by expire. Check those yourself.
