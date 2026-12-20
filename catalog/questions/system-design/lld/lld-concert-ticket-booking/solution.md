## The question {#question}

Design a concert ticket platform. Organisers list shows with sections of numbered seats. Fans hold seats, then buy them, in a sale that can open and close. No seat may go to two fans, even in a rush. A fan who walks away from checkout must give the seats back.

To hold seats is to reserve them for a short time, before paying. We'll follow one evening at one box office. Rock has section A, four seats at 5000 cents, and section B, two at 3000. Jazz has its own section A, three seats at 4000. A hold lasts 10 minutes from the minute it is made. Minutes count from 0, when the evening starts.

{{figure: evening}}

{{fig:evening}} shows the box office before the first call. Look at Rock's A: most of the evening happens there, as fans come.

1. At minute 0 Ann holds A-1 and A-2, and buys them.
2. Bo holds the other two, and gives them back.
3. Cy holds them and walks away. Dan gets A-3.
4. Jazz sells only from minute 20 to 40, and a third show, Folk, sells first to a list of fans.
5. At 70 Eve holds A-4, the last free seat. Fay and Gus line up, and Hal comes last.

Here's one problem to keep in mind. Fay joins a line for one seat, and Gus behind her for two. Eve never buys, and nobody calls about her. At minute 80 Hal asks how many seats of A are free. What should he hear, and who holds A-4?

{{figure: last-seat}}

{{fig:last-seat}} shows the moment Hal asks. Look at A-4: Eve's hold on it ends at minute 80. Step 5 gives the seat back, and step 9 answers him.

Your code is checked by a fixed set of tests: short programs that call the methods of one class, ConcertBooking, one call at a time, and compare each answer with the expected one.

## What we're building {#scope}

Ask before you draw a class.

| You ask | They say |
|---|---|
| What are shows, sections and seats? | A venue is only a name. A show appears with its first section. A section has 1 or more seats, named like A-1, and a price of 0 or more whole cents. One show may not have two sections called A. |
| Which seats does a fan get? | The lowest-numbered free ones, all or nothing: if the section can't give the whole count, nothing changes. A fan has one hold at a time. |
| How long does a hold last? | A fixed number of minutes, given once. Time is whole minutes, in order. A hold made at minute t is over at t plus the length: at that very minute its seats are free. |
| What do buying and giving back do? | Buying makes the held seats sold for good; giving back frees them at once. Either way the fan may hold again. We don't take payment. |
| What rules can a sale have? | None set, anyone may hold. A general sale is open from opens up to but not including closes; a presale is the same, for listed fans only. A second sale replaces the first. The sale is checked at holding, not at buying or serving. |
| What if a section is full? | Fans line up for it and get returned seats in the order they asked, the front first, only if they fit. While anyone waits, nobody else may hold there. A fan in a line can't hold anywhere or join a second line. Nobody joins for more seats than the section has, or while seats are free and nobody waits. |
| How big? | A few dozen shows, a few thousand seats in all, in one process. |
| Can two calls come at once? | The tests call one method at a time. But be ready to say what breaks when two fans reach the last seat together. |

These are the calls the tests make. Names are written the Java way here; Python spells them in snake_case, such as free_seats.

| Call | Takes | Returns; when refused |
|---|---|---|
| new ConcertBooking | holdMinutes, at least 1 | the platform |
| addSection | show, section, seats, priceCents | true; false |
| hold | fan, show, section, count, at | the seats' names, such as A-1; an empty list |
| buy | fan, at | the names of the seats now sold; an empty list |
| release | fan, at | how many seats came back; 0 |
| held | fan, at | the names of the fan's held seats; an empty list |
| freeSeats | show, section, at | how many seats are neither held nor sold; 0 |
| revenue | show | the cents taken for sold seats; 0 |
| setSale | show, kind (general or presale), opens, closes | true; false for another kind, an unknown show, or closes not after opens |
| addPresaleFan | show, fan | true; false unless the sale is a presale, or for an empty name or a fan already listed |
| joinWaitlist | fan, show, section, count, at | the place in line, from 1; 0 |
| waitlistPosition | fan, at | the place in line; 0 |
| leaveWaitlist | fan, at | true; false |

Every `at` is the minute of the call. A refused call changes nothing and never throws. Time is an argument, never a clock, so the same calls always give the same answers.

We leave out payment, sending tickets and fans with accounts: a fan is a name. Seats next to each other, a fan-club limit, refunds and many servers are in Go deeper.

## Step 1: Give each seat one state {#seats}

Ann wants two seats in Rock's section A, which has four. A moment later Bo wants three. Something must say which seats are free, and nothing holds a seat yet.

> Think first: Ann wants two seats in a section of four. What does a seat need to know so we can tell whether it's free?

{{fig:nouns}} says what each of the prompt's nouns becomes. Look at seat: every rule asks about it, so we start there.

{{figure: nouns}}

A venue is only a name, and a ticket is a seat whose state is sold, so neither gets a class.

A Seat has a name, like A-1, and one state: free, held or sold.

| Option | Verdict |
|---|---|
| A taken flag on each seat | Breaks: a held seat may come back and a sold one never does, and one flag can't tell them apart |
| Three lists on the section: free, held and sold | Works at a cost: every move takes a seat from one list to another, and one missed step leaves it in two |
| One state field on each seat | Our pick |

The state field is the only record of whether the seat can be taken. That's a **single source of truth**: one place that records a fact, so no copy can disagree.

{{code: Seat}}

{{figure: seat-states}}

{{fig:seat-states}} shows the three states and the calls that move a seat between them. Look at sold: no arrow leaves it. Steps 3 to 5 bring the calls.

A Section owns its name, a price in cents, and its seats in number order. It answers three things: how many are free, take the lowest free ones and mark them held, and mark some free again. It knows nothing of holds or minutes.

{{code: Section.freeCount}}

{{code: Section.takeLowest}}

{{code: Section.free}}

In Rock's A, take 2 and A-1 and A-2 are held, with 2 free. Take 2 more, A-3 and A-4, and none are free. Free those two, and 2 are free again.

This is the class map. It grows with each step, and the newest box is the one to look at.

{{figure: map@seats}}

The cost: counting free seats walks the whole section, a few thousand seats at most.

A section can hand out seats. Nothing yet says which show it belongs to, or finds it by name.

## Step 2: Find a section by its show {#shows}

The organisers list Rock with sections A and B, and Jazz with its own A. Then Rock's A is sent again by mistake. A section's name only has to be new inside its show.

> Think first: Rock and Jazz both have a section A. Who keeps sections, and how does a call find Rock's A?

A Show keeps its name and its sections in a map: a lookup from a key to a value, here from a section's name to the section. A BoxOffice keeps the shows in a map by name. Later it becomes the one place where seats change.

| Option | Verdict |
|---|---|
| One map of sections by name for the whole platform | Breaks: Jazz's A would replace Rock's, or be refused, though two shows may share a name |
| Let ConcertBooking keep the shows | Works at a cost: the front would hold rules, and every later rule would land there too |
| Each show keeps its sections, and the box office keeps the shows | Our pick |

addSection refuses an empty show name or section name, fewer than 1 seat, a price below 0, or a section name the show already has. Otherwise it finds the show, or makes it, and adds the section.

{{code: BoxOffice.addSection}}

find gives a show's section, or nothing.

{{code: BoxOffice.find}}

{{figure: listing}}

{{fig:listing}} shows what the box office keeps. Look at the two sections called A: each sits under its own show. Rock's A again returns false, and so do an empty show name, 0 seats and a price of -1.

The tests call ConcertBooking, so it must exist too. It passes each call to the box office and holds no rule of its own. That's a **facade**: one small class in front that passes calls on, so the classes behind it can change.

{{code: ConcertBooking.addSection}}

The other eleven calls pass on the same way.

{{figure: map@shows}}

The cost: every call passes through one more class, the front.

The seats are listed and found by name. Nobody can ask for any yet.

## Step 3: Check the whole request before taking a seat {#hold}

At minute 0 Ann holds A-1 and A-2. At 1 she asks for a seat in B too. At 2 Bo asks for three seats, with two left. Taking two would give him part of what he asked for.

> Think first: Bo asks for three seats when two are free. What should he get, and what must be true of the section afterwards?

hold is the call, Hold is the record it makes, and held is the state its seats take. A Hold is seats kept for one fan: the fan, the section, the seats, and expiresAt, at plus holdMinutes. So Ann's hold at 0 ends at 10. Step 5 says who reads expiresAt.

{{code: Hold}}

The box office keeps holds in a second map, from a fan's name to their hold, so one lookup says whether a fan holds anything.

| Option | Verdict |
|---|---|
| Hold what is free, even if it is fewer | Breaks: we were told all or nothing, and Bo would get two of the three he asked for |
| Mark seats one by one, and undo them if the section runs short | Works at a cost: a refused hold changes seats and back, and the undo can go wrong |
| Count the free seats first, then take them | Our pick |

hold checks everything before it changes anything: a name, a count of at least 1, a show and a section that exist, no hold already, and enough free seats. Only then does the section mark seats held. Here is its first form; step 8 shows its last.

```java
List<String> hold(String fan, String show, String section, int count, long at) {
    Section found = find(show, section);
    if (fan.isEmpty() || count < 1 || found == null) return new ArrayList<>();
    if (holds.containsKey(fan) || found.freeCount() < count) return new ArrayList<>();
    Hold made = new Hold(fan, found, found.takeLowest(count), at + holdMinutes);
    holds.put(fan, made);
    return made.names();
}
```

```python
def hold(self, fan, show, section, count, at):
    found = self.find(show, section)
    if not fan or count < 1 or found is None:
        return []
    if fan in self.holds or found.free_count() < count:
        return []
    made = Hold(fan, found, found.take_lowest(count), at + self.hold_minutes)
    self.holds[fan] = made
    return made.names()
```

{{figure: all-or-nothing}}

{{fig:all-or-nothing}} runs the first two minutes, a call a row. Look at the last column: a refused call leaves the free count as it was. A name that is empty, a count of 0 or a missing section also gets an empty list.

Holds in a list would work at a cost: finding one fan's hold walks the list, where a map by fan answers "does she hold?" in one lookup. tick still walks them all, step 5. For now calls come one at a time; step 10 shows two at once.

{{figure: map@hold}}

The cost: each hold walks the section twice, to count and to take.

Ann and Bo hold all four seats. Nothing yet turns a hold into a sale, or gives one back.

## Step 4: Sell a hold, or give it back {#buy}

At minute 4 Ann pays for her two seats. At 5 Bo gives his back. Neither call exists, and nothing counts the money Rock has taken.

> Think first: Ann pays for her hold and Bo gives his up. What does each call change, and where does the money taken come from?

buy takes the fan's hold out of the map and marks its seats sold, for good, so she may hold again. Its first line, tick, ends the holds that are over; step 5 explains it.

{{code: BoxOffice.buy}}

release takes the hold out too, but frees its seats, and says how many came back. A fan with no hold gets an empty list or 0. A sold seat is never given back, since only a hold is freed. Step 9 shows release, once its last line arrives.

Revenue isn't a running total. When asked, the show adds up each section's sold seats times its price.

{{code: Section.soldCount}}

{{code: Show.revenue}}

{{code: BoxOffice.revenue}}

| Option | Verdict |
|---|---|
| A revenue counter, added to at each buy | Works at a cost: a second record of what the seats already say, and a refund later must remember to take from it too |
| Count sold seats times their price when asked | Our pick |

The total is a long in Java, a 64-bit whole number: an int stops at about 2,100,000,000, and three seats at 2,000,000,000 cents make 6,000,000,000.

{{figure: buy-release}}

{{fig:buy-release}} follows Rock's A through both calls. Look at what Rock has taken: it follows the sold seats. Ann's release afterwards gets 0, since her sold seats stay sold.

{{figure: map@buy}}

The cost: revenue walks every seat of the show, which is fine for a call asked rarely.

A fan who pays, or gives up, is handled. A fan who just walks away keeps the seats for ever.

## Step 5: End every hold that is over, first {#expiry}

At minute 6 Cy holds A-3 and A-4, then closes the app. A-1 and A-2 are sold, so nothing is free. His hold ends at 16. Dan asks for one seat at 15 and is refused, rightly. At 16 he asks again, and nothing has given Cy's seats back.

> Think first: Cy walks away and never calls again. Who gives his seats back, and at exactly which minute?

Nobody calls when a hold ends, yet its seats must be free at that minute. So every call that carries a time first runs tick. It takes out each hold whose expiresAt is at or before now, and frees its seats. Then the call does its own work, and can trust what it reads.

```java
private void tick(long at) {
    for (Hold made : new ArrayList<>(holds.values())) {
        if (made.expiresAt <= at) {
            holds.remove(made.fan);
            made.section.free(made.seats);
        }
    }
}
```

```python
def tick(self, at):
    for made in list(self.holds.values()):
        if made.expires_at <= at:
            del self.holds[made.fan]
            made.section.free(made.seats)
```

The loop walks a copy, since it removes from the map as it goes.

That's **lazy expiry**: ending holds in the next call that carries a time, not on a clock.

| Option | Verdict |
|---|---|
| Check the end only in buy | Breaks: Dan's hold at 16 would find Cy's seats still held and be refused, though Cy's time is up |
| A timer that frees ended holds every minute | Works at a cost: time would come from a clock, so no test could say what minute 16 returns |
| End the holds that are over at the start of every call with a time | Our pick |

Every method with a time now starts with tick: buy and release already did, hold does from here, and so do held and freeSeats, though they only read.

{{code: BoxOffice.held}}

{{code: BoxOffice.freeSeats}}

Without tick, freeSeats at 16 would say 0 while Cy's seats are free. revenue carries no time and needn't: an ended hold never changes what is sold.

{{figure: clock}}

{{fig:clock}} walks Cy's hold minute by minute. Look at minute 16: Cy's seats are free before Dan's call does its work.

So far, Hal's question at minute 80 would get 1, since tick frees A-4 when Eve's hold ends. Step 9 changes that.

{{figure: map@expiry}}

The cost: every call walks every hold, a few thousand at most. Holds kept in order of their end would let it stop early.

Seats come back on time. But every show sells to anyone at any minute, and organisers want a sale that opens and closes.

## Step 6: Let the show's sale say who may hold {#sale-window}

Jazz's organiser wants its sale open from minute 20 up to 40. Kim tries to hold at 19, and Mo at 40. Today both would get a seat.

> Think first: Jazz sells from minute 20 up to 40. Who answers whether Kim may hold at 19, and what answers for Rock, with no sale set?

Whether a fan may hold at a minute is the sale's question, and each show has its own answer. So each Show keeps a sale rule in a field, sale, and hold asks it before counting seats. A no gives an empty list.

GeneralSale lets anyone in from opens up to but not including closes.

{{code: GeneralSale.allows}}

In Java the rules share an interface, SaleRule: a list of methods a class promises to have. For now it has one, allows.

A show nobody has set a sale for still needs an answer. So a new Show starts with OpenToAll, which always says yes. That's a **null object**: a stand-in that does nothing, so no caller needs a check for a missing value.

{{code: OpenToAll.allows}}

| Option | Verdict |
|---|---|
| Opens and closes as fields on Show, checked inside hold | Works at a cost: a presale would then add a list to Show and another branch to hold |
| No sale until one is set, and a check for none in hold | Works at a cost: every caller that asks the sale must remember the check |
| A rule on each show, which hold asks, open to all until set | Our pick |

{{figure: window}}

{{fig:window}} puts Jazz's calls against its window. Look at minute 40: it is the close, so it is out.

setSale for an unknown show, the kind vip, or 40 to 20 returns false; general from 20 to 40 returns true. Kim gets nothing at 19, and A-1 at 20. She buys it at 22. Mo at 40 gets nothing, though A-3 is free.

The window is checked at holding, never at buy. Lee held A-2 at 39 and buys it at 41, after the close. Checking at buy would take it from her. Two seats at 4000 is 8000, Jazz's takings. Rock still sells to anyone.

{{figure: map@sale-window}}

The cost: one small class for each kind of sale, and one more question on every hold.

A window works for everyone. Folk's organiser wants the first minutes for a list of fans only.

## Step 7: Add a presale as a second rule {#presale}

Folk's organiser lists a section A of two seats at 2500, and wants a presale from minute 42 to 60 for listed fans. Ivy is on the list; Jo isn't.

> Think first: Folk wants a presale for listed fans. Which classes change, which don't, and who keeps the list?

A presale is a second rule beside the first. PresaleSale has the same window, and a set of fans: a collection with no repeats. It lets in only fans on it.

{{code: PresaleSale}}

addPresaleFan puts a fan on that set. The box office mustn't ask which kind of sale a show has, so SaleRule gains addFan, and the two rules with no list say no.

```java
interface SaleRule {
    boolean allows(String fan, long at);
    boolean addFan(String fan);
}
```

```python
"""Python needs no interface. OpenToAll, GeneralSale and PresaleSale
each have allows(fan, at) and add_fan(fan), and that is enough."""
```

{{code: BoxOffice.addPresaleFan}}

setSale now makes one of two rules from the kind. A second setSale replaces the rule, so a new presale starts with no fans.

{{code: BoxOffice.setSale}}

| Option | Verdict |
|---|---|
| A branch on the kind's name inside hold | Works at a cost: hold learns every kind, and each new kind is an edit to the call every fan goes through |
| A list of fans on Show, read only for a presale | Works at a cost: Show then carries one kind's data, and the next kind brings its own |
| A new rule class beside the first, asked the same two questions | Our pick |

Two rules behind one interface, picked for each show: that's the **strategy pattern**, rules with the same methods in classes of their own, so one can be added or swapped.

{{figure: rules}}

{{fig:rules}} asks each of the three rules about Ivy and Jo. Look at the last row: only the presale tells them apart.

| Call | Returns |
|---|---|
| list Ivy for Folk, before any sale | false: open to all has no list |
| set Folk's presale, 42 to 60 | true |
| list Ivy; again; an empty name | true; false; false |
| Jo holds at 43 | an empty list |
| Ivy holds 2 at 44 | A-1, A-2 |

Ivy buys at 50: Folk has taken 5000. Say the organiser sets the presale a second time, before Ivy holds. The new rule has an empty list, so Ivy's hold at 44 gets an empty list.

{{figure: map@presale}}

The cost: every rule must answer addFan, even one with no list. A new kind is one class and one line in setSale. A show has one sale at a time, so a call to setSale must put the general sale in place when the presale ends.

Sales open and close. But when a section is full, a refused fan can only try again and again.

## Step 8: Line fans up for a full section {#waitlist}

At minute 70 Eve holds A-4, the last free seat in Rock's A. Fay asks for one and is refused. She wants to wait for a seat that comes back, ahead of anyone who asks later.

> Think first: A is full and Fay wants to wait. What must be true before she joins, and what stops a later fan from taking a seat ahead of her?

Each section keeps its own line, a list named waitlist. Each entry is a Waiter: a fan, and how many seats they want, in the order they asked. A line served in the order people joined is a **FIFO queue**: first in, first out.

{{code: Waiter}}

joinWaitlist puts a fan at the back and says the place, from 1. It first runs hold's own checks, now in one method, eligible, which adds one: a fan who waits is refused too.

{{code: BoxOffice.eligible}}

The box office keeps a third map, waiting, from a fan to the section whose line they're in. So a waiting fan can't hold anywhere, and can't join a second line.

{{code: BoxOffice.joinWaitlist}}

A join for five seats in a section of four gets 0, and so does one while seats are free and nobody waits: then the fan should hold.

hold gains its last check. While a section's line isn't empty, hold there is refused, even for free seats.

{{code: BoxOffice.hold}}

| Option | Verdict |
|---|---|
| Let refused fans keep trying | Breaks: a returned seat goes to whoever happens to call first, not to who asked first |
| One line for the whole show | Works at a cost: a fan waiting for B would stand in front of fans waiting for A, whose seats come back on their own |
| A line for each section, which hold respects | Our pick |

{{figure: line}}

{{fig:line}} runs the joins, a call a row. Look at Dan's join for B: B has 2 free and nobody waits, so he should hold instead. And Gus, waiting for A, can't hold in B.

{{figure: twist-waitlist}}

{{fig:twist-waitlist}} shows what the line touched. Look at the last row: Seat, Hold and the sale rules didn't change.

{{figure: map@waitlist}}

The cost: hold now also reads the line, and a fan in a line can't hold anywhere, even in a section with free seats.

Fay and Gus wait. Nothing yet hands them A-4 when Eve's hold ends.

## Step 9: Serve the line in the call that frees seats {#serve}

At minute 80 Eve's hold ends; she never bought. Hal asks how many seats of A are free. Step 5 gives A-4 back and would say 1. But Fay is first in line, and the seat is hers.

> Think first: Eve's hold ends at 80 with Fay first in line. What should Hal's question at 80 hear, and which call hands A-4 to Fay?

Giving seats back always ends with serving the line, in the same call. serve looks at the front waiter. If enough seats are free, that fan gets a hold on the lowest of them, from this call's minute, and leaves the line. Then the next is tried.

{{code: BoxOffice.serve}}

It stops at the first who doesn't fit, so nobody skips ahead. The sale isn't asked again: the fan was let in when they joined.

Three calls can let the front waiter fit, and each ends in serve. release and the ending of holds give seats back. leaveWaitlist gives none, but takes out a waiter who may have blocked the front.

tick gains a second loop: once every ended hold is out, it serves each section that got seats back.

{{code: BoxOffice.tick}}

{{code: BoxOffice.release}}

{{code: BoxOffice.leaveWaitlist}}

waitlistPosition counts a fan's place in their section's line.

{{code: BoxOffice.waitlistPosition}}

| Option | Verdict |
|---|---|
| Serve the lines in a separate call, or once a minute | Breaks: between the give-back and the serving, A-4 sits free while Fay waits, and Hal is told 1 |
| Serve the first waiter who fits, and skip those who don't | Works at a cost: a fan who wants fewer seats overtakes one who has waited longer, and we were told nobody skips ahead |
| Serve from the front, and stop at the first who doesn't fit | Our pick |

{{figure: serving}}

{{fig:serving}} follows A-4 and the front of the line. Look at minute 80: in one call A-4 comes back and goes to Fay.

Fay doesn't buy. Here is the rest of Rock's A:

| Minute | Call | What happens | Line afterwards |
|---|---|---|---|
| 80 | Hal asks freeSeats | Eve's hold ends, Fay is served A-4 until 90, and Hal hears 0 | Gus |
| 90 | any call | Fay's hold ends. A-4 is free, but Gus wants 2, so he stays first; freeSeats says 1 | Gus |
| 91 | Hal holds | Refused, since Gus waits. Hal's join gets place 2 | Gus, Hal |
| 92 | Gus leaves | The call serves the line, and Hal gets A-4 | nobody |
| 95 | Hal buys | Rock has taken 20000: Ann 2 seats, Dan 1, Hal 1, four seats at 5000 | nobody |

From 90 to 92 A-4 was free, and nobody could take it. That's **head-of-line blocking**: a front waiter who can't be served holds up everyone behind. The rule chose it on purpose: nobody skips ahead.

{{figure: map@serve}}

The cost is that blocking, and every give-back now looks at a line too. A waiter who wants more seats than can ever come back blocks the line for good. Leaving is the only way out here; a waiting time limit would end it.

One call at a time, no seat goes to two fans. But the prompt's rush is two fans at the last seat at the same moment.

## Step 10: Let one call at a time change seats {#rush}

Go back to minute 70. Eve and Fay press hold for A's last seat at the same moment, from two phones. Each call runs on its own thread, one line of work running beside another, so both can be inside the box office at once.

> Think first: Eve and Fay press hold for the last seat at the same moment. What can our code do, and what stops it?

This step has no test, since no test can make two calls overlap, so a practice round that runs the tests can skip it. The reference solution, our model code, has no lock. These values come from running its pieces in the order shown.

{{figure: race}}

{{fig:race}} shows the two calls with nothing between them. Look at the replies: both count 1 free, and both get A-4. Both buy it. Rock says 20000: Ann 2, Dan 1 and A-4 once, four seats at 5000. But Eve and Fay each hold a ticket for A-4, so four sold seats make five tickets.

That's a **race condition**: a result that depends on which of two calls gets where first. The check and the take must be one step that no other call can split.

A lock does that: a call takes it on the way in and lets go on the way out, and any other call waits until then.

| Option | Verdict |
|---|---|
| A map of holds that is safe for threads (one that several threads may change without corrupting it) | Breaks: the map was never the trouble. Both calls read A-4 as free before either writes |
| Compare and set on each seat: change its state only if it still reads free | Works at a cost: a fan who wins one seat and loses the next must undo the first, and the holds and lines still need a guard |
| One lock on the box office, taken in every public method | Our pick |

Put one lock on BoxOffice, and take it in hold around step 8's body.

```java
private final ReentrantLock lock = new ReentrantLock();

List<String> hold(String fan, String show, String section, int count, long at) {
    lock.lock();
    try {
        return holdUnlocked(fan, show, section, count, at);  // step 8's hold, renamed
    } finally {
        lock.unlock();
    }
}
```

```python
def hold(self, fan, show, section, count, at):
    with self.lock:  # self.lock = threading.Lock(), made in __init__
        return self.hold_unlocked(fan, show, section, count, at)  # step 8's hold, renamed
```

Every public method takes the same lock. Those with a time first end holds and serve lines, and revenue reads seats another call may be changing. No public method calls another, which matters in Python: its Lock lets nobody back in, not even the thread that holds it. Python's global interpreter lock lets only one thread run Python code at a time. But it can switch threads between two lines, so the check and the take can still be split. Only the box office changes a seat, so nothing else needs a lock.

{{figure: race-locked}}

{{fig:race-locked}} runs the same two calls with the lock. Look at Fay's call: it waits, then finds 0 free and gets an empty list. At 71 she joins the line, as in the evening.

Locking only the take breaks: both have counted 1 free by then, so Fay gets a hold of no seats. That empty hold bars her from holding or joining the line until minute 80.

{{figure: map@rush}}

The cost: calls take turns, across every show, each for a walk over a few thousand seats in memory. Any slow step, such as payment, stays outside the lock. A lock for each show would not be enough: holds are kept by fan, so two show locks could let one fan hold in two shows at once.

## The final design {#final}

{{figure: map}}

Read it from the top. ConcertBooking passes every call on. BoxOffice keeps the shows, the holds and the waiting fans, and is the one place a seat changes. Each Show has its sections and one sale rule, and each Section its seats and its line.

{{figure: dan-hold}}

{{fig:dan-hold}} is Dan's hold at minute 16. Follow it from the lock, through the sale's answer, down to the seat and back.

## In the interview {#interview}

One way to use 45 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: all or nothing, one hold a fan, when a hold ends, what's refused |
| 20 | Steps 1 to 5: seats, holds, buy and release, the ending of holds |
| 8 | Steps 6 and 7: a window, then a presale |
| 8 | Steps 8 and 9: the line, and serving it |
| 4 | Step 10, or a change from Go deeper |

Write takeLowest, hold, tick and serve in full, and name the rest.

If time runs short, speak the sales, but trace Hal's question at minute 80.

What each level should show:

{{levels}}

## Recap {#recap}

Each fan of the evening broke the design once.

1. Ann's two seats: each seat keeps one state.
2. Rock's second A: shows keep sections, and the box office keeps shows.
3. Bo's three seats: hold checks the whole request, then takes.
4. Ann pays and Bo gives up: buy marks sold, release frees, revenue comes from the seats.
5. Cy walks away: every call with a time first ends the holds that are over.
6. Kim at 19 and Mo at 40: the show's sale rule says who may hold.
7. Ivy and Jo: a presale is a second rule.
8. Fay at a full section: each section has a line, and hold respects it.
9. Hal at 80: giving seats back ends by serving the line.
10. Eve and Fay together: one lock on the box office.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

For each change, name the classes that change and the ones that don't, before any detail.

### Seats next to each other {#seats-together}

"Fans want their seats next to each other. What changes?"

{{figure: twist-seats-together}}

Look at the boxes marked changed: every call that places seats. How a section picks seats becomes its own rule, and one picker looks for a run of free seats. The free count no longer decides: hold, joinWaitlist and serve must each ask the picker, since two free seats apart can't serve two together. Seat, Hold, the sales and the line stay.

### A fan-club sale, four seats a fan {#fan-club}

"A fan-club sale lets each fan hold at most four seats. How would you add that?"

{{figure: twist-fan-club}}

Look at the boxes marked changed: the rule's question is one. A new sale class, and one line in setSale. But allows is asked about a fan and a minute, never a count, so the rule's question (SaleRule in Java) changes, and every rule with it. A limit across holds also needs what each fan bought, which nothing records today. Seat, Section, Hold and the line stay.

### Giving back a seat already bought {#refunds}

"Fans may return seats they already bought, for a refund. What changes?"

{{figure: twist-refunds}}

Look at the boxes marked changed: only the box office. Sold can now go back to free, so the box office records each sale's fan and seats, which today it forgets at buy. A refund frees the seats and serves the line, as release does. Revenue needs no change: it counts sold seats when asked. Seat, Section, the sales and the line stay.

### Many servers and one database {#many-servers}

"The box office runs on many servers. What changes?"

{{figure: many-servers}}

Look at the answers: the table, not a lock, decides. Two servers have two locks, and each guards only its own copy. The seats move to a database table, with a row for each seat as the one record. A hold is one update, a write to the rows that match a condition. It marks seats held only where they are still free or their hold has ended. It runs in one transaction, rolled back if fewer rows changed than seats were asked for. Today a restart loses every show, sale, hold and line. A database keeps whichever of these we also put in tables.

### In a machine coding round {#coding-round}

You have two hours, and code that has to run. Java has a file for each class: Seat, Section, Show, Hold, Waiter, the four sale files, BoxOffice and ConcertBooking. Python keeps them in four files, with ConcertBooking in `solution.py`.

{{timeplan}}

Get hold, buy and the ending of holds right first, then the sales, and the line last. Leave time for a demo of Rock's first minutes.

### In an implementation round {#stage-by-stage}

Hold and buy is steps 1 to 5, sale windows steps 6 and 7, and the line steps 8 and 9. Step 10 has no stage and may be skipped. The tests that catch people: all or nothing, one hold a fan, buying at the end minute, a closed window, buying after the close, a new presale's empty list, and a front waiter who doesn't fit.
