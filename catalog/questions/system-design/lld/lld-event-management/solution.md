## The question {#question}

An arts centre runs events, each with only so many places. Some sell kinds of ticket at different prices, and some have numbered seats. Design the classes behind it. No event may take more people than it has places, and no seat may go to two people, even when two press at the same moment.

We'll follow one weekend at the centre. Jazz has 2 places, and Talk has 3. The Gala has 3, sold as vip at 5000 cents, one of them, and standard at 2000, up to 5. The Play has 2 rows of 2 seats, A1 to B2. The attendees are Ann, Bo, Cy, Di, Eve and Fay.

{{figure: weekend}}

{{fig:weekend}} shows the weekend before the first call. Look at the Gala: 3 places but up to 5 standard tickets, so two limits meet there.

1. Ann and Bo take Jazz, and Cy is turned away. Cy and Ann sign up for Talk.
2. Bo cancels and comes back, and so does Ann.
3. At the Gala, Di takes the vip ticket, Eve a standard one, and Fay a plain place. Di cancels, and Cy takes her vip ticket.
4. At the Play, Ann gets A1, Bo asks for A2 and Cy for B2. Ann cancels, and Di and Eve fill the hall.

One problem to keep in mind: Ann holds A1 at the Play, and Bo and Cy both want A2. One call at a time, step 9 answers it. Step 10 asks what happens when they press at the same moment.

Your code is checked by a fixed set of tests. They call one class, EventPlatform, one call at a time, and compare each answer.

## What we're building {#scope}

Ask before you draw a class.

| You ask | They say |
|---|---|
| What is an event, and what does a bad request do? | A name and a capacity, the number of places, 1 or more. Nothing throws: a refused call returns the empty string, false, -1, 0 or an empty list, and changes nothing. |
| What ids do events and registrations get? | E-1, E-2 as events are made; R-1, R-2 as places are given, across all events. A refused request uses no id. |
| Can an attendee hold two places, and what does a cancel do? | A name, compared exactly, holds one place in an event at most. Cancel frees it; a second cancel answers false. Coming back means a new id, last in the list. |
| What is a ticket type? | A kind, such as vip, a price in whole cents, and a quota, how many places of one type may be held at once. Both the type and the event must have room. A plain sign-up costs 0. |
| What is a seated event? | Rows A to Z, up to {{per_row_max}}, named like A1, in seat order: row A by number, then row B. Ask for a seat, or get the first free one. |
| How big is it, and can calls come at once? | A few thousand events, most of a few hundred places, in memory. A thousand people may sign up in one minute. The tests make one call at a time, but be ready to say what stops two people taking one seat. |
| Can a price change? Waiting lists, sessions? | Not yet. Waiting lists, group bookings, sessions, seat holds and refunds may come later: be ready to say where each goes. |

These are the calls the tests make, written the Python way. Java spells them in camelCase, joined words with capitals, such as signUpAs.

| Call | Takes | Returns; when refused |
|---|---|---|
| create_event; create_seated_event | a name; a capacity, or rows and seats a row | an id, such as E-1; the empty string |
| sign_up; sign_up_as; book_seat | an event, an attendee; a kind or a seat | an id, such as R-1; the empty string |
| cancel; add_ticket_type | a registration; an event, kind, price, quota | true; false |
| price_of; seat_of | a registration | its price or seat; -1 or the empty string |
| seats_left; revenue | an event | free places; prices of places held; 0 |
| attendees; free_seats | an event | holders in sign-up order; free seats in seat order; an empty list |

No event may pass its capacity or a type its quota, and no seat may go to two attendees, even in a rush. The tested code makes one call at a time; step 10 adds a lock, a guard that lets one call at a time run a piece of code. revenue is a long, a 64-bit whole number, since three tickets at 2 billion cents pass what an int holds.

Not now: payment, dates, and venues or organisers as records. Everything is in memory, and a restart loses it.

## Step 1: Let each event count its own places {#places}

Jazz has 2 places. Ann signs up, then Bo, then Cy. Cy must be turned away, and nothing yet knows how many places are taken.

> Think first: Jazz has 2 places, held by Ann and Bo. Cy signs up. Which method says no, and what has changed when it returns?

> Know first: A class is a kind of object, such as Event, with its own data, its fields, and its own actions, its methods. A class diagram draws each class as a box, with lines for which class holds which.

The prompt names many nouns. {{fig:nouns}} says what each becomes here. Look at the event row: the limit belongs to the event, so we start there.

{{figure: nouns}}

An Event keeps its id, its name, its capacity, and a list of the registrations that hold a place, in the order they came. A list is an ordered row of items, and its length is how many it holds. A Registration is one attendee's place in one event: for now, a name and the event.

Free places are worked out when asked: the capacity minus the list's length. Jazz holds [Ann, Bo], so 2 minus 2 leaves 0, and there is no counter of free places. The method is called seats_left, but it counts free places on every event.

{{code: Event.seatsLeft}}

The rule every call must keep: an event never holds more registrations than its capacity. That's an **invariant**, a rule every call keeps, checked in one place. Its home is admit, a method of the event, which checks for a free place and adds the registration, or refuses and changes nothing. Every way to get a place calls it; step 9 shows it whole.

| Option | Verdict |
|---|---|
| Each caller reads the free places, then adds to the list | Works at a cost: the rule is written in every caller, and the day one copy is missed, an event overfills |
| A counter of free places, lowered at each sign-up | Works at a cost: it repeats the list's length, so every change must change both |
| Throw an error when the event is full | Breaks: we were told nothing throws |
| One method on the event that checks for room and adds | Our pick |

{{figure: places}}

{{fig:places}} follows Jazz, E-1, as three attendees ask. Look at the last row: Cy gets the empty string, and the list doesn't change. Ann got R-1 and Bo R-2; the ids come from step 3. With one call at a time, nothing comes between admit's check and its add; step 10 comes back to that.

This is the class diagram. It grows with each step.

{{figure: map@places}}

The cost: nothing can find Jazz by name. The centre adds Talk, and something must keep both and tell them apart.

## Step 2: Keep the events in a registry that names them {#registry}

The centre adds Talk, with 3 places. The tests ask for events by id, E-1 and E-2, in the order they are made. A bad request must make nothing and use no id.

> Think first: The organiser creates an event with 0 places, then Talk with 3. What does each call answer, and why is Talk E-2?

A Registry keeps every event in a map by id. A map is a lookup from a key, here an event's id, to its value, the event. create_event checks the name and the capacity. Only then does it make the next id, E- and the map's size plus one, and add the event.

{{code: Registry.createEvent}}

A refused create never reaches the map, so no id is used, and nothing ever leaves it. An empty name and Talk with 0 both get the empty string, and Talk with 3 gets E-2, not E-4. For E-9, never made, seats_left is 0 and attendees is empty.

{{figure: sign-up-flow}}

{{fig:sign-up-flow}} follows Talk's create through the classes. Look at messages 3 and 5: the id comes from the map's size, and the event goes in only after its checks.

The tests call EventPlatform. It passes every call to the registry and holds no rule; it only turns "nothing" into each method's answer: the empty string, false, -1, 0 or an empty list.

{{code: EventPlatform.seatsLeft}}

That's a **facade**: one small class in front that passes calls on, so the classes behind it can change.

| Option | Verdict |
|---|---|
| Keep the events in a map inside the class the tests call | Works at a cost: three jobs in one class |
| A static counter, one number shared by every Event | Breaks: each test builds a fresh platform, and the second starts past E-1 |
| Make the class the tests call a Singleton, one shared instance for the whole program | Breaks: a shared platform carries Jazz into the next test |
| A registry that keeps the events and makes their ids, behind a thin front | Our pick |

The map adds Registry, and EventPlatform above it.

{{figure: map@registry}}

The cost: every call passes through two classes. Cy, turned away from Jazz, signs up for Talk, and her place needs a name.

## Step 3: Give each place an id, made only when it is given {#ids}

Cy signs up for Talk. Her place needs an id, R- and a number, counted across all events. Her refused sign-up for Jazz must have used none.

> Think first: Cy is turned away from Jazz, then signs up for Talk. Which id does she get, and why not R-4?

The registry keeps a second map, from each registration id to its registration, across every event. Its admit finds the event, works out the next id from that map's size, and asks the event to admit the attendee under that id. Only if the event hands a registration back does the registry file it. sign_up is this admit with no kind and no seat.

{{code: Registry.admit}}

A refused request is never filed, so the map's size doesn't move, and the next attendee gets the same number. The map holds every event's registrations, so the count runs across events, and any call finds a registration by its id alone.

{{figure: ids}}

{{fig:ids}} shows the map as Cy asks twice. Look at the middle row: the refused sign-up leaves the size at 2, so her Talk place is R-3. Di's sign-up for E-9, never made, gets the empty string before any id is worked out.

| Option | Verdict |
|---|---|
| A counter raised at the start of every sign-up | Breaks: on a copy with that change, Cy's refused Jazz sign-up uses R-3, and her Talk place is told R-4 |
| A count on each event, or let the event make the id | Breaks: an event sees only its own list, so Jazz and Talk would both give out R-1 |
| The next id from the size of one map of every registration, filed only on yes | Our pick |

The map's Registry gains the second map and admit, and Registration an id.

{{figure: map@ids}}

The cost: the map's size gives the next id only while nothing leaves it. Ann, already in Jazz, signs up for Talk, then again.

## Step 4: Give an attendee one place in an event {#once-each}

Ann holds a place in Jazz and signs up for Talk: she must get it. Then she signs up for Talk again, and must be refused, or she holds two of its three places.

> Think first: Ann holds a place in Jazz. She signs up for Talk, then for Talk again. What does each call answer, and which class decides?

One place each is a limit on a place, like the capacity, so it lives in the same method. The event's admit asks whether any registration in its own list belongs to this attendee, and refuses if one does.

{{code: Event.isRegistered}}

admit also refuses an empty name, and every check comes before the add. Names are compared exactly, so ann and Ann differ. The rule is the event's own: Ann may hold places in Jazz and Talk at once.

{{figure: two-events}}

{{fig:two-events}} puts the two lists side by side. Look at the last row: Talk's own list has Ann, so her second sign-up is refused, and Jazz is never read. Her first got R-4, and Talk lists Cy, Ann. A set, a collection that answers "is this in it?" in one step, is the other way:

| Option | Verdict |
|---|---|
| Check across every event in the registry | Breaks: on a copy with that change, Ann holds Jazz, so her Talk sign-up is refused |
| A set of names on each event, beside the list | Works at a cost: a second record that every add and every cancel must change too |
| Scan the event's own list for the name | Our pick |

The map's Event gains isRegistered.

{{figure: map@once-each}}

The cost: each sign-up scans one event's list, as long as its capacity, a few hundred names for most events. Bo can't come to Jazz after all, and nothing can take a place back yet.

## Step 5: Let a cancel give the place back, and never reuse its id {#cancel}

Bo cancels R-2. His place in Jazz must come back, a second cancel must answer false, and Bo must be free to sign up again, with a new id.

> Think first: Bo cancels R-2, then signs up again. What does each call answer, and why is his new id not R-2?

The registry looks the id up and asks the event to release the registration. release takes it out of the event's list, so a free place comes back, and marks it cancelled: a flag on it, active, turns false.

{{code: Registry.cancel}}

The registry keeps the cancelled registration in its map, so the size keeps growing and no id is made twice. Its lookup answers only for a registration that holds a place, so a second cancel finds nothing.

{{code: Registry.registration}}

Coming back is a new sign-up: a new id, at the end of the list.

{{figure: life}}

{{fig:life}} draws a registration's life. Look at cancelled: no call leads out of it, so an attendee who comes back gets a new registration.

| Call | Returns |
|---|---|
| Bo cancels R-2 | true; Jazz has 1 free and lists Ann |
| R-2 again; R-99, never made | false; false |
| Bo signs up for Jazz again | R-5 |
| Ann cancels R-1, then signs up again | true; R-6, and Jazz lists Bo, Ann |

Why not delete a cancelled registration? We ran a copy of the reference with that one change, on a fresh Jazz holding Ann as R-1 and Bo as R-2.

{{figure: deleted-id}}

{{fig:deleted-id}} follows that copy. Look at the third row: Ann's cancel shrank the map to 1, so Cy is told R-2, Bo's id, and filed over him. When Bo cancels R-2, Cy's place goes, and Bo's own can never be cancelled.

| Option | Verdict |
|---|---|
| Delete the cancelled registration from the registry | Breaks: Cy is told Bo's id, and Bo's cancel takes her place |
| Mark it cancelled, and leave it in the event's list | Breaks: the list still counts Bo, so Jazz stays full, and his own name blocks him |
| Keep it in the registry, marked cancelled, and let the lookup skip it | Our pick |

The map's Registration gains active, Registry gains cancel, and Event release.

{{figure: map@cancel}}

The cost: the registry keeps every registration ever made. {{events}} of {{places_each}} is {{registrations_made}} before any cancel, and each return adds one more. That fits in memory, but it grows without end; a long-running platform would move past events out.

The Gala sells two kinds of ticket, each with its own price and limit.

## Step 6: Give an event kinds of ticket, each with a quota {#ticket-types}

The Gala has 3 places. One may be vip, at 5000 cents, and up to 5 standard, at 2000. Eve asks for vip after Di took the only one: she must be refused, though the Gala has room.

> Think first: Standard has 4 left and the Gala is full. Cy asks for standard. Which limit says no, and what has changed?

A TicketType is a kind, a price in whole cents and a quota: how many places of that type may be held at once. It counts how many it has sold and says when it is sold out.

{{code: TicketType}}

The event keeps its types in a map by kind. add_type refuses an empty kind, a price below 0, a quota below 1, and a kind it already has.

{{code: Event.addType}}

admit now checks two limits, the event's places and the type's quota. Both must have room, and both are checked before either changes.

sold is a counter, unlike free places, so something must keep it right. admit raises it only after every check. release lowers it, reading the registration's kind, which a Registration now keeps. So, one call at a time, sold always matches the list.

The registry's sign_up_as refuses an empty kind before it asks the event, since inside admit an empty kind means a plain sign-up, with no quota.

{{code: Registry.signUpAs}}

A new kind, such as student at 1500 cents, is one add_ticket_type call, no new class.

{{figure: gala-bars}}

{{fig:gala-bars}} shows how much of each limit is used. Look at the last two bars: every place is held, and standard still has 4 free, so the event's capacity says no to Cy.

| Call | Returns |
|---|---|
| add vip, 5000, quota 1; standard, 2000, quota 5 | true; true |
| add vip again; an empty kind; balcony at -1, with quota 0, or on E-9 | false each |
| Di as vip; Eve as vip; Eve as standard | R-7; the empty string; R-8 |
| Fay as balcony; Fay plain | the empty string; R-9 |

An interface is a promise that a class has some named methods, and a subclass is a class built on another:

| Option | Verdict |
|---|---|
| A subclass for each kind, such as VipTicket | Breaks: the organiser names kinds while the platform runs, so a new kind would need new code |
| A pricing rule behind an interface, one class per kind | Works at a cost: each rule hands back one fixed number, with nothing to decide yet |
| Let the type's quota replace the event's capacity | Breaks: Cy's standard ticket would be given with the Gala full |
| A type with a price, a quota and a count of sold places | Our pick |

The map adds TicketType, owned by Event, and Registration gains kind.

{{figure: map@ticket-types}}

The cost: a second limit means a second record, sold, that release must give back. The organiser then asks what each place cost and what the Gala has taken. Nothing records a price yet.

## Step 7: Let the registration remember what it took {#kept-price}

price_of and revenue must say what each place cost. The kind is already kept; the price joins it. A plain place costs 0, and a cancelled one answers -1.

> Think first: Di holds the Gala's vip ticket at 5000 cents, and then cancels it. What do price_of R-7 and the Gala's revenue answer before and after?

A registration now keeps the price it was charged, copied from the type when it is made; a plain one keeps 0. price_of reads the registration through the registry's lookup, which skips a cancelled one, so EventPlatform turns nothing into -1.

{{code: EventPlatform.priceOf}}

revenue adds up the prices of the event's list, as a long. A cancelled registration has left the list, so revenue drops with no other record to change.

{{code: Event.revenue}}

{{figure: takings}}

{{fig:takings}} lays out the Gala's places with their prices. Look at the middle row: Di's cancel takes her 5000 out of the sum, and price_of R-7 answers -1.

| Call | Returns |
|---|---|
| price_of R-7, R-8, R-9; R-2, cancelled | 5000, 2000, 0; -1 |
| revenue of the Gala; of Jazz; of E-9 | 7000; 0; 0 |
| Di cancels R-7; price_of R-7; revenue | true; -1; 2000 |
| Cy as vip; price_of R-10; revenue | R-10; 5000; 7000 |

Di's cancel gave the vip quota back through release, so Cy can take it.

No method changes a price, so looking it up from the type would give the same answers today. Keeping it buys what comes later: a refund works from what was paid, and a price change can't rewrite it.

| Option | Verdict |
|---|---|
| Look the price up from the type when asked | Works at a cost: the same answers today; a refund later needs what was paid |
| A running revenue on the event | Works at a cost: a third record every cancel must lower |
| Keep the price on the registration | Our pick |

The map's Registration gains price, and Event revenue.

{{figure: map@kept-price}}

The cost: revenue adds up one event's list on every call. The Play has numbered seats. Ann must be given one, and Bo wants to pick his.

## Step 8: Give a seated event its seats in order {#seat-map}

The Play has 2 rows of 2 seats, A1 to B2. Ann signs up without naming a seat, and must be given the first free one, A1.

> Think first: A hall has 1 row of 10 seats and A1 is taken. Which seat does the next sign-up get, and why not A10?

A SeatMap keeps each seat's name and whether it is taken, built in seat order: row A by number, then row B. So the first free seat is the first one a scan finds, and the free seats come out in order with no sorting. Python's dict and Java's LinkedHashMap both keep the order entries went in.

{{code: SeatMap}}

The registry checks the hall: a name, from 1 row to {{rows_max}}, and from 1 seat a row to {{per_row_max}}. The event's capacity is its number of seats, so free places and free seats agree, one call at a time.

{{code: Registry.createSeated}}

An event with no seats holds no map, so one admit serves both kinds; it only asks whether it has a map. The map knows no attendee: who sits where is on the registration, which gains a seat.

{{figure: hall}}

{{fig:hall}} shows the Play's seats. Look at the last row: the four seats in the order they are given out, with Ann on the first.

| Call | Returns |
|---|---|
| create_seated_event with 0 rows; 27 rows; 101 a row; no name | the empty string each |
| the Play, 2 rows of 2; its free_seats | E-4; A1, A2, B1, B2 |
| Ann signs up; seat_of R-11; free_seats | R-11; A1; A2, B1, B2 |
| free_seats of Jazz; seat_of R-9, at the Gala | an empty list; the empty string |

{{figure: seat-order}}

{{fig:seat-order}} puts one row of 10 seats beside the same names sorted as text. Look at the red A10 in the lower strip: as text, it comes before A2. On the reference, with A1 booked, the next sign-up gets A2.

| Option | Verdict |
|---|---|
| A Seat object for each seat | Works at a cost: each holds a name and a yes or no, as one map entry does |
| A set of free names, sorted as text when listed | Breaks: A10 comes before A2, so the first free seat is wrong |
| A subclass, SeatedEvent, with its own admit | Breaks: the capacity and quota checks are written twice |
| A map of names to taken, built in seat order | Our pick |

The map adds SeatMap, owned by Event, and Registration gains seat.

{{figure: map@seat-map}}

The cost: finding the first free seat scans the map, at most {{hall_seats}} in the largest hall. That is fine in memory; an ordered set of free names would make it one step. Bo asks for A2 by name, and then Cy asks for A2 too.

## Step 9: Check every limit before taking the seat {#book-seat}

Bo books A2. Cy then asks for A2 and must be refused. A seat now sits beside the place and the quota, and a seat taken by a request that is then refused would be lost to everyone.

> Think first: For example, Di holds the Play's only front ticket, and Eve asks for front. Which check refuses her, and why is no seat taken before it?

admit runs every check before it changes anything:

1. The name isn't empty.
2. The event has a free place.
3. The attendee holds no place here yet.
4. A kind, if given, is a type the event has, and it isn't sold out.
5. The seat, the one named or the first free one, is free. A seat named on an event with no seats is refused.

Only then does it take the seat, raise the type's sold, and add the registration with its kind, price and seat. A refusal returns before the first change, so there is nothing to undo.

{{code: Event.admit}}

{{figure: admit-order}}

{{fig:admit-order}} runs admit on Cy's request, with Ann on A1 and Bo on A2. Look at the fifth row: A2 is taken, so admit returns before any change.

release gives back each part the registration names: the place, the quota, the seat.

{{code: Event.release}}

SeatMap's taken is a second record of each seat, beside the registration's seat. admit and release change the two together, so one call at a time they agree, and no seat is held by two attendees.

book_seat refuses an empty seat in the registry, since inside admit the empty string means "the first free one". It takes no type.

{{code: Registry.bookSeat}}

| Call | Returns |
|---|---|
| Bo books A2; Cy books A2, then C1 | R-12; the empty string each |
| Bo books B1, holding A2; Cy books B2 | the empty string; R-13 |
| Ann cancels R-11; front, 3000, quota 1, added | true; true |
| Di as front; Eve; Fay | R-14 on A1; R-15 on B1; the empty string |

What if the seat were taken as soon as it was found? We ran a copy of the reference with only that change, on a fresh Play with a front type of quota 1.

{{figure: lost-seat}}

{{fig:lost-seat}} follows that copy. Look at A2 in the middle row: Eve's front request is refused by the quota, yet A2 stays taken by nobody, while seats_left says 3. After Eve and Fay sign up, Ann is turned away from a free place. The reference, after the same refusal, lists A2, B1, B2.

| Option | Verdict |
|---|---|
| Take the seat as soon as it is found, then check the type | Breaks: a refused request leaves a seat taken by nobody |
| Let SeatMap remember who sits in each seat | Works at a cost: a third record of a fact the registration holds |
| Check everything, then change everything | Our pick |

The map's Event now checks every limit, then changes.

{{figure: map@book-seat}}

The cost: admit is the longest method, with five checks. Each new limit is one more check before the first change, and one more line in release.

Every stage is done. But go back to the moment the Play opened: Bo and Cy press for A2 at the same moment, from two phones.

## Step 10: Let one call at a time change the platform {#same-moment}

Take a fresh Play with Ann on A1. Bo and Cy press for A2 at the same moment, from two phones. Each call runs on its own thread, a run of work that goes on beside others.

> Think first: Bo and Cy press for A2 at the same moment. What can our code tell them, and what stops it?

No test can make two calls overlap, so the tests don't run this step, and an implementation round may skip it. The reference solution has no lock, since its tests make one call at a time; every "one call at a time" so far leans on that. These values come from running the reference's own pieces in the order shown.

{{figure: phones}}

{{fig:phones}} shows the two calls with nothing between them. Look at the replies: both read the next id as R-2 and find A2 free. Both take A2 and are told R-2, and the Play lists Ann, Bo, Cy, while seats_left says 1.

The registry files R-2 as Cy, the last write. So Bo's cancel of R-2 takes Cy's place and frees A2 under Bo. Di then signs up and is given A2 too.

That's a **race condition**: a result that depends on which of two calls gets where first. admit checks, then changes, and another thread can run between the two. A lock lets one call at a time run the code it guards, and the others wait.

A lock on each event isn't enough, since the registry's next id is shared by every event. We ran the pieces again on an empty Jazz and Talk, with a lock on each.

{{figure: phones-two-events}}

{{fig:phones-two-events}} shows Ann signing up for Jazz and Bo for Talk at once. Look at the two replies: both read the next id as R-1, and R-1 is filed as Bo. Ann's cancel of R-1 takes Bo's Talk place, and her own can never be given back.

| Option | Verdict |
|---|---|
| A lock on each seat | Breaks: the capacity, one place each and the quota cover the whole event |
| A lock on each event | Breaks: Ann and Bo are both told R-1 |
| A lock in the registry | Works at a cost: EventPlatform reads events outside it, so every read must move inside |
| One lock on EventPlatform, taken in every public method | Our pick |

Put one lock on EventPlatform, the one class every call passes, and take it around sign_up. In Java it is a ReentrantLock, a lock the thread holding it may take again.

```java
private final ReentrantLock lock = new ReentrantLock();

public String signUp(String event, String attendee) {
    lock.lock();
    try {
        return registrationId(registry.signUp(event, attendee));
    } finally {
        lock.unlock();
    }
}
```

```python
def sign_up(self, event, attendee):
    with self.lock:  # self.lock = threading.Lock(), made in __init__
        return self._registration_id(self.registry.sign_up(event, attendee))
```

Every public method takes the same lock, the reads too: attendees copies a list a sign-up may be changing, and in Java that can throw. A cancel frees a seat while a sign-up checks it, so locking only sign-ups breaks. In Python, a thread that asks again for a threading.Lock it holds waits for ever, so no public method may call another.

{{figure: phones-in-turns}}

{{fig:phones-in-turns}} runs the two calls with the lock. Look at Cy's call: it waits, then finds A2 taken and hears the empty string.

The map's EventPlatform note says where the lock goes.

{{figure: map@same-moment}}

The cost: calls take turns across every event. {{rush_signups}} is about {{signups_per_s}}, each holding the lock for a lookup and one event's list, so calls wait very little. Anything slow, such as a payment, stays outside the lock.

## The final design {#final}

{{figure: map}}

Read it from the top. EventPlatform passes calls on. Registry keeps events and registrations, and makes ids. Each Event alone decides whether a place may be given. TicketType and SeatMap keep their counts, and each Registration remembers what it took.

{{figure: di-front}}

{{fig:di-front}} is Di's front ticket from step 9, with step 10's lock. Look at messages 3 to 5, the checks, and then 6 to 8, the changes that come only after them.

## In the interview {#interview}

One way to use 45 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: ids, one place each, what a cancel gives back, two limits at once |
| 10 | Steps 1 to 3: the event and admit, the registry and the front, ids |
| 7 | Steps 4 and 5: one place each, and cancel |
| 8 | Steps 6 and 7: ticket types, quotas and the kept price |
| 10 | Steps 8 and 9: the seat map, and every check before the first change |
| 5 | Step 10, or a change from Go deeper |

Write admit, release and the registry's admit in full. If time runs short, trace Cy's request for A2.

What each level should show:

{{levels}}

## Recap {#recap}

Each request of the weekend broke the design once.

1. Cy turned away: an event counts its places in admit.
2. Talk: a registry keeps events by id, behind a front.
3. Cy at Talk: ids from one map's size, filed on yes.
4. Ann twice: the event's own list.
5. Bo's cancel: out of the list, kept in the registry.
6. Eve's vip: a quota beside the capacity.
7. The takings: the price kept on the registration.
8. Ann at the Play: a seat map in seat order.
9. Cy's A2: every check before the first change.
10. Bo and Cy at once: one lock on the platform.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### A waiting list for a full event {#waitlist}

"When an event is full, people should join a waiting list, and a cancelled place goes to the first of them. What changes?"

{{figure: twist-waitlist}}

Look at the changed row. The line lives beside the capacity check: a first-come list of names on Event, none of them a registration yet. The registry's cancel asks the event to release, then to admit the first in line who still passes every check, and files that new id.

### Five friends, all in or none {#group}

"A group of five signs up together at a lower price, and either all five get a place or none do. What changes?"

{{figure: twist-group}}

Look at the new part. Event gains an admit for many names that runs every check once for the group, then makes every change. Here a pricing rule behind an interface earns its place: a group price is a new rule class. For example, 9001 cents for five leaves 1 cent over, so say who carries it.

### An event with several sessions {#sessions}

"An event has several sessions, each with its own capacity, and an attendee picks sessions. What changes?"

{{figure: twist-sessions}}

This is the one change that moves a rule. A session is what has places now, so the capacity, the types, the seats and the list move to a new Session class. Event becomes a group of sessions, and one place each becomes one per session.

### Holding a seat for ten minutes while someone pays {#seat-hold}

"A seat should be held for ten minutes while the attendee pays, and freed if they don't. How do you add that?"

{{figure: twist-seat-hold}}

Look at the seat row: free, held or taken, with an end time. Time comes in as an argument, never from a clock. Every call first ends the holds that ran out, before any check, and a held seat counts against the capacity.

### Full refunds until a week before, half after {#refunds}

"A cancelled ticket should be refunded in full until a week before the event, and by half after that. Where does that go?"

{{figure: twist-refunds}}

Look at the new part: a refund rule behind an interface takes the registration and the time. The amount comes from the price the registration kept, which is why step 7 kept it. Half of 2001 cents is 1000 or 1001, so say which.

### Finer locks, and many servers {#many-servers}

"One lock for the whole platform sounds coarse. What would you do instead?"

{{figure: many-servers}}

Look at the first row. A lock for each event lets events run side by side, if the next id comes from a counter safe across threads and the shared maps become concurrent ones. At about {{signups_per_s}}, one lock is simpler.

Across servers, a database keeps everything through a restart. A seat is taken by one conditional update, a write made only if the seat is still free. A unique key on event and seat, a pair no two rows may share, stops a second holder.

### In a machine coding round {#coding-round}

A machine coding round is a timed exercise where you write working code, in about two hours. Write a Java file for each class. In Python, keep Event, Registration and TicketType in `models.py`, beside `seats.py`, `registry.py` and `solution.py`.

{{timeplan}}

Get places, ids and cancel right first, then ticket types, then seats. The reviewer asks where the capacity check lives and why the seat is taken last.

### In an implementation round {#stage-by-stage}

Sign-ups are steps 1 to 5, tickets 6 and 7, and seats 8 and 9; step 10 has no stage. The tests that catch people: a refused request using an id, a second cancel, the capacity refusing a type with quota left, and A10 after A9.
