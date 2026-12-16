## The question {#question}

Design the ticket booking of one cinema. A buyer picks some seats for a show, and holds them for a few minutes while they pay. Nobody else may take a held seat, and a paid seat is never sold again unless its booking, the record of that sale, is cancelled.

{{figure: night}}

We'll follow one evening. The cinema has two shows, called day and night, each with two rows of four seats. In the night show, a seat in row A, the front, costs 1500 cents, and one in row B costs 1000. A hold lasts 15 minutes, and we count minutes from when booking opens.

At minute 0 Hana holds A2 and A3 for the night show. At minute 4 Kofi asks for A1 and A2, and he's told no. Then Hana's phone dies. At minute 15 her hold has run out, so Kofi asks again and gets both seats.

Here's one problem to keep in mind. At minute 16 Hana's phone comes back to life, and sends the message it was stuck on: give my hold back. Her hold names A2. But A2 is in Kofi's hold now, and he's typing in his card number, as {{fig:late-message}} shows.

What should that message do to A2? Step 5 answers it.

{{figure: late-message}}

## What we're building {#scope}

Ask before you draw a class. These answers decide most of the design.

| You ask | They say |
|---|---|
| How is a screen laid out, and how are seats named? | Rows lettered from A, seats numbered from 1, so A1, A2, B1. Each show has its own seats. |
| If some of the seats asked for are gone, does a hold take the rest? | No. All of them or none. A refused hold changes nothing and uses no id. |
| How long does a hold last, and what happens at the exact minute it runs out? | A fixed number of minutes, given at the start. At that exact minute it's already over, and its seats are free. |
| Can a buyer give seats back early? | Yes, while the hold is still on. Doing it twice, or too late, does nothing. |
| Does a paid seat ever free up by itself? | Never. Only when its booking is cancelled, or moved to other seats. |
| How are seats priced, and what if a price changes after someone has paid? | By kind of seat, show by show, in whole cents. A kind with no price costs 0. Someone who has paid keeps the price they paid. |
| What happens on a request that can't be met? | Nothing throws. It changes nothing, and answers with an empty string, an empty list, false, 0 or -1. |
| Can two buyers call at the same moment? | Design for one call at a time, in time order. Then be ready to say what breaks with two. |

So we build four things.

- Hold some seats of a show, all or none, for a set number of minutes.
- Turn a hold into a booking when it's paid in time, and cancel a booking.
- Price seats by kind, show by show.
- Move a paid booking to other seats in one step.

Two promises sit above the rest. A seat is never sold twice. And a seat is never stuck: when a hold ends, for any reason, its seats are free at that minute.

We leave out real card payments. The card always goes through, so paying is one call. We leave out logins too: a buyer is whoever has the id of a hold or a booking. A show is a name and its seats, with no film or poster.

## Step 1: Give each show its own seats {#one-show}

Hana takes A2 for the night show, and the day show loses its A2 as well. We kept one list of taken seats for the whole cinema, and the name A2 is in both shows.

{{figure: two-shows@shared}}

> Think first: Theatre, screen, show, seat, buyer. Which of these needs a class first, and what would it do?

It's tempting to write a class for every noun. Give one only to a noun that has something to do.

A theatre has a name, and nothing we were asked for needs more. A buyer is whoever holds an id, so a Buyer class would carry one piece of text. But a show does something. It lays out its seats once, and finds one by its name.

So Show keeps a map, which is a lookup table, from a name to a Seat. For now, a Seat only says whether it's taken. A name that isn't in the map isn't a seat, so A9 is refused without a rule for it.

{{figure: two-shows}}

Should the two shows share the screen's seats? {{fig:two-shows}} says no. There's one chair, but it's sold twice a day, to different people. So it's two Seat objects, one for each show.

The cost is one small object for each seat of each show. A show can also count its free seats, by asking every one.

But a buyer asks for several seats at once, and a mark on one seat says nothing about the others.

## Step 2: Look at every seat before marking any {#all-or-none}

Seat A1 is taken, and nobody has it. Kofi asked for A1 and A2. Our code marked A1, then found that Hana has A2, and told him no. He went away, and A1 stayed marked.

{{figure: one-by-one@asked}}

> Think first: Kofi asks for A1 and A2, and A2 is gone. After we say no, what should have changed?

Nothing. The trouble is that we marked one seat before we had looked at the next.

| Option | Verdict |
|---|---|
| Mark each seat as soon as it's found free | Breaks: a refused request leaves the earlier seats marked for nobody |
| Mark as you go, and unmark them if one fails | Works at a cost: the undo must free only what this call marked, and every later method needs one of its own |
| Look at all of them, then mark all of them | Our pick |

So make two passes. First, find every seat by name and ask each one whether it's free. Any no ends the call there, and nothing has been touched.

Only after the last yes, mark them all. Marking can't fail, so there's never anything to undo.

{{figure: one-by-one}}

Turning names into seats is the show's job, in a method called pick. It says no to an empty list, to a name the show doesn't have, and to the same name twice.

{{code: Show.pick}}

Two passes over a handful of seats cost almost nothing. But nobody else may mark a seat between the look and the mark. Step 11 comes back to that.

Hana now has A2 and A3. Then her phone dies, and nothing in the design will ever give them back.

## Step 3: Write down when a hold ends {#end-time}

It's minute 40. Hana's phone died at minute 1, and A2 and A3 are still taken. "Taken" doesn't say who has a seat, or until when.

> Think first: Nobody calls at minute 15. What makes A2 free at that minute?

Replace the mark with an object. A Hold knows its seats and the minute it ends, which is the minute it was made plus the length of a hold. Each seat points at the Hold that claims it.

Something must still notice that the time is up.

| Option | Verdict |
|---|---|
| Start a timer for each hold, which frees its seats | Works at a cost: a timer that fires late leaves a seat held when its time is up, and a program that stops and starts again has lost them all |
| Clear out old holds every minute | Works at a cost: between two clear-outs a seat says held when it's free, unless every call clears first |
| Keep the end time, and compare when asked | Our pick |

{{figure: timer}}

So we don't store "free" or "held" at all. When someone asks about A2, the seat asks its hold, and the hold compares the minute with its end. Before the end, it's on. At the end or later, it's over, and a seat whose hold is over is free.

{{figure: clock}}

{{fig:clock}} asks the same seat twice. Hana's hold was made at minute 0, so it ends at 15. At minute 14, A2 is held. One minute later it's free, and no code ran in between.

Kofi asks at that very minute, and he gets both seats.

This is a **lease**: a claim that ends by itself at a set time. It saves us the timer, the clearing out, and any timers to rebuild after a restart.

Our holds live in memory, so a restart still loses them. If they're saved to disk, the end time is saved with them.

{{figure: map@end-time}}

In return, every call that asks about a seat must bring the minute with it. And nothing tells a waiting buyer that a seat came free: they find out when they ask.

Holds exist now, but nobody keeps them. Hana's phone will send back an id, and nothing can turn an id into a hold.

## Step 4: Put one class in charge of the seats {#one-place}

Hana's phone wants to give her seats back. All it can send is a short id, such as `H-1`, and no class in the design can find the hold that goes with it.

> Think first: A message says "give back H-1" and names no show. Which class can find that hold, and what else should that class own?

The first idea is to let each show keep its own holds, and count them. {{fig:same-id}} shows where that ends. Hana makes the night show's first hold, someone else makes the day show's first, and both are told `H-1`. Whose seats does the message give back?

{{figure: same-id}}

Putting the show's name in the id would keep the two apart. But then everyone has to take the id apart to find the show, and we were asked for one count across all shows.

So add a class above them, BoxOffice. It owns the shows by name and the holds by id, and it knows how long a hold lasts. It's also the one place where a seat changes hands. Show finds seats, Seat and Hold answer questions, and only BoxOffice acts on the answers.

> Know first: A caller is any code that uses ours, such as the app on Hana's phone. Callers use one small class in front of the box office, Cinema. It passes each call along, and turns "nothing" into the answer that call promised, such as an empty string.

Taking a hold is now one method.

1. Find the show, and let it pick the seats.
2. Ask each seat whether it's free. One no ends the call.
3. Make the Hold, with its end time and the next id.
4. Point every seat at it.

{{code: BoxOffice.hold}}

{{figure: hold-call}}

The id is the number of holds so far, plus one. It's taken only after the last check, so a refused hold uses none.

So ended holds must stay in the map. Throw one away and the count goes down, and the next id repeats an old one. To drop them later, keep a counter: a number that only goes up.

The box office can find Hana's hold now. It still has no way to end one early.

## Step 5: End the hold, not the seats {#give-back}

This is the problem from the start. It's minute 16, and Hana's phone says "give back H-1". Our first release takes the seats of that hold and clears them.

{{figure: late-release@cleared}}

{{fig:late-release}} shows what that does. A2 says free while Kofi is typing in his card number, so the next buyer who asks for it is told yes. Two live holds now name one seat.

> Think first: Hana's hold ran out, and Kofi's hold has A2 now. What should releasing hers do, and how does the code know?

Two things must change. First, ask the hold whether it's still on before doing anything. Hers ended at 15, so the answer to Hana is false, and nothing happens.

Second, even a good release never touches a seat. It marks the hold done, and that's all. A seat already asks its hold, and a hold that's done is over. So its seats are free at once.

{{code: Hold.activeAt}}

What if a seat points at a newer hold by then? It asks that one, and the old hold has no say.

The box office gets one small method for the first check, activeHold. It gives back the hold with this id if it's on at this minute, or nothing. Everything that starts from a hold's id goes through it.

{{code: BoxOffice.activeHold}}

{{code: BoxOffice.release}}

{{figure: late-release}}

Trace three messages by hand.

| Minute | Message | Her hold | Answer | A2 after |
|---|---|---|---|---|
| 10 | give it back, in time | on until 15 | true | free |
| 10 | the same message again | done | false | free |
| 16 | give it back, too late | over since 15 | false | held by Kofi |

The last row is the story as we told it, with no message at minute 10. Kofi keeps his seat, and Hana hears the truth: there was nothing left to give back.

Clearing only the seats that still point at her hold would keep Kofi safe too. But the hold itself would stay on, and a second message would say true again.

One thing looks untidy: a free seat may still point at an old hold. It's harmless, as long as everyone asks the seat and nobody reads the pointer.

Kofi has A1 and A2 until minute 30. He pays in time. Then his hold ends, and our design gives his seats away.

## Step 6: Give a sold seat a claim that never ends {#paid}

Kofi paid at minute 20, and at minute 30 A2 says free. Everything we've built makes a claim end by itself, and a paid seat must not.

> Think first: Kofi has paid. What must be different about A2 now, so that minute 30 doesn't matter?

| Option | Verdict |
|---|---|
| Keep the hold, and push its end far into the future | Works at a cost: the seat stays taken, but it says held, and a release would free it |
| Copy the seats to a list of sold seats | Works at a cost: two places now say who has A2, and every check must read both |
| A Booking with no end time, and a second pointer on the seat | Our pick |

A Booking has an id and its seats, and no end time. A seat can now point at two things: the hold that claims it for a while, and the booking that owns it. It's free only when no booking points at it and its hold is over.

{{code: Seat.isFree}}

With a booking on it, a seat says sold. Otherwise it's free or held, as before.

{{code: Seat.state}}

{{figure: two-claims}}

Paying is one method of the box office. It asks activeHold first, so a hold that was given back, paid before or ran out is refused.

Then it marks the hold done, makes the booking, and points each seat at it. The seats go from held to sold inside one call, and are never free in between. We'll show its code in step 9, when it's finished.

Is it enough to check that the hold exists? No. Hana's still exists at minute 16, since ended holds stay in the map. Paying it would sell A2 while Kofi holds it.

Had Kofi paid at minute 30 itself, he'd have been refused too, and both seats would be free.

Every free check must now ask two pointers. That's why it lives in one method of Seat, and nobody writes it again.

But a sold seat never comes back. Marta has bought A3 and B3, and now she can't come.

## Step 7: Let a booking go {#cancel}

Marta asks to cancel, and nothing can. Her seats stay sold: no minute will ever free them, so somebody has to.

> Think first: A release never touches a seat. Why does a cancel have to, and why is it safe?

So cancel clears seats by hand. It marks the booking cancelled, and takes it off each of its seats.

{{code: BoxOffice.cancel}}

The helper activeBooking is the twin of activeHold: the booking with this id, unless it's cancelled.

Why may a cancel do what a release must not? A hold can run out, so a newer claim may be sitting on its seats. A booking never runs out. Until it's cancelled, its seats are its own, so clearing them can't hurt anyone.

{{figure: cut-loose}}

{{fig:cut-loose}} follows Marta. She holds A3 and B3 at minute 22, pays at 24 and cancels at 26.

Her old hold was marked done when she paid, and it stays done. So both seats are free at once, and not held again. If her phone sends the payment a second time, it's refused, and the seats stay free.

{{figure: seat-life}}

{{fig:seat-life}} is the life of a seat so far. Only a free seat can be held, and only a held one can be sold. Step 10 will add one shortcut, from free straight to sold.

The cancelled booking stays in the map, like an ended hold. Booking ids are counted the same way.

Seats are held, sold and given back, and nobody has been asked for a cent.

## Step 8: Price the kind, not the seat {#price-list}

Hana is back, and holds A4 and B4. Before she pays, she asks what they cost. The front row is dearer than the one behind it, and no class in our design knows either price.

> Think first: The front row costs more. Where does the price live, so that a new kind of seat or a new price is one change?

| Option | Verdict |
|---|---|
| A subclass of Seat for each kind, a class that's a Seat with something added | Works at a cost: they differ only by a name and a price, and a row that changes kind needs new seat objects |
| A price on every seat | Works at a cost: one new price means writing to every seat of that kind, and nobody sees the one you missed |
| A kind on the seat, and a price for each kind | Our pick |

A seat gets a kind, which is only a name. Every seat starts as regular, and a whole row can be set to another kind. The price belongs to the kind, and the night show may charge more than the day show. So each show owns one PriceList, a map from a kind to cents.

{{figure: price-tags}}

The price list does one sum: look up each seat's kind, and add. It has never heard of holds or bookings.

{{code: PriceList.priceOf}}

A quote is that sum for a hold that's still on. Hana's A4 is front, at 1500 cents, and her B4 is regular, at 1000. So she's told 2500.

{{figure: new-kind}}

Now let the cinema put in sofas. {{fig:new-kind}} tries that on the three designs. In ours, a new kind is a new name and a new price, and no class changes.

Keep money in whole cents: decimals get rounded. In Java, add the cents up in a `long`, the whole-number type with more room. A few very dear seats go past what the usual one, `int`, can hold.

The weak spot is that a kind is any text. Spell it wrong and it has no price, so the seat costs nothing and nobody is warned.

The cinema can change a price at any minute. And Kofi has already paid.

## Step 9: Keep what was paid {#kept-total}

Kofi paid 3000 cents for A1 and A2. At minute 29 a front seat goes up from 1500 to 1800.

If we work out his total the way we work out a quote, it says 3600, and his receipt says something else.

> Think first: The price goes up at minute 29. What should Hana's quote say now, and what should Kofi's total say?

A quote asks "what would it cost now?", so work it out each time. A total asks "what did he pay?", and that has one answer for good.

So pay does the sum once, through the price list, and writes the cents on the booking. That's a **snapshot**: a value copied at one moment and kept. Later changes to a price or a kind never reach it.

{{code: BoxOffice.pay}}

{{figure: quote-total}}

In {{fig:quote-total}}, Hana's quote moves with the price, from 2500 to 2800. Kofi's total doesn't.

The catch falls on Hana. She may be quoted one price and charged another, if it changes in between. To promise her the quote, keep it on the hold as well. We weren't asked to.

Kofi's friends have seats further along the row. He wants to move, and he has already paid.

## Step 10: Move a booking in one step {#move-seats}

Kofi asks to move to A3 and A4. We cancel his booking, then try to hold the new seats. Hana has A4, so the hold is refused. He had two seats, and now he has none.

{{figure: gap}}

> Think first: Kofi has A1 and A2, and wants A2 and A3. In what order do you check, clear and mark?

| Option | Verdict |
|---|---|
| Cancel, then hold the new seats and pay | Breaks: if the hold is refused, the old seats are already gone |
| Hold the new seats and pay, then cancel | Breaks: A2 is in both lists, and it's sold, to him. His own booking refuses him |
| One method: look at every new seat, count his own as free, then swap | Our pick |

A move must be all or nothing too. So build it like a hold, with the same pick and the same free check: look at every new seat, then change.

One thing is new. A seat that's already in this booking counts as free for it.

{{figure: swap}}

Once every seat has passed, take the booking off the old seats, and put it on the new ones. Then work out the total at today's prices. The booking keeps its id.

{{code: BoxOffice.changeSeats}}

Trace Kofi's two tries.

| Minute | He asks for | The look finds | Answer | He has | Total |
|---|---|---|---|---|---|
| 40 | A3, A4 | A4 in Hana's hold until 42 | false | A1, A2 | 3000 |
| 41 | A2, A3 | A2 is his, A3 is free | true | A2, A3 | 3600 |

After the second try A1 is free, and anyone can have it.

{{figure: twist-change-seats}}

{{fig:twist-change-seats}} is what to say when you're asked what changed. The box office gains one method, and Cinema passes one more call along. A booking's seats and total can now change after it's made. Seat, Hold, Show and PriceList stay as they are.

The whole booking is priced again, so Kofi pays today's price even for A2, which he already had. That's the rule we were given. Ask about it, since a cinema might want something kinder.

Who pays the 600 between the two totals? We only record the new one. With real payments the difference is charged or refunded, and a dearer move waits for the money.

Like hold, the move looks first and marks after. So far, nobody has come in between.

## Step 11: Two buyers tap at the same moment {#same-moment}

Go back to minute 0, and let Kofi tap when Hana does. Both are told yes, and both holds name A2. Then both pay, and A2 is sold twice, by code that passed every test.

> Think first: Kofi's call has seen that A2 is free, and hasn't marked it. Hana's call runs now. What is each of them told?

Two taps are two calls running at once. Each runs on its own thread: a line of work that doesn't wait for the others.

{{figure: both-yes}}

Follow {{fig:both-yes}}. Kofi's call looks at A1 and A2, and both are free. Before it marks them, Hana's call runs from start to end, and takes A2.

Then Kofi's carries on from its old answer, and points A2 at his own hold. Both holds are on, and pay asks only the hold.

That's a **race condition**: a result that depends on which of two callers gets there first. Python may run one thread at a time, but it can switch between any two steps. The gap between the look and the mark is enough.

So the look and the mark must be one step that nobody can enter halfway.

| Option | Verdict |
|---|---|
| Maps that are safe to use from two threads | Breaks: each read or write is safe, but both calls still look before either one marks |
| In pay, check that each seat still points at this hold | Works at a cost: Hana was told yes, and hears no when she pays. And pay now looks and then marks, so it has the same gap |
| One lock on the box office, held for the whole call | Our pick |

A lock is like the only key to a room. One caller takes it, and the others wait until it's back. Every change of hands is already a method of one class, so one lock there is enough.

Both languages have one built in. In Java, the word `synchronized` before a method means: take this object's lock first, and give it back at the end. In Python, the box office makes a lock of its own, an `RLock`, and each method runs inside `with self.lock`.

Pay calls activeHold, and both take the lock. That's fine: a thread that already has either of these locks may take it again. Here is hold with its lock.

```java
synchronized Hold hold(String showName, List<String> names, long now) {
    Show show = shows.get(showName);
    List<Seat> seats = show == null ? null : show.pick(names);
    if (seats == null) {
        return null;
    }
    // the look
    for (Seat seat : seats) {
        if (!seat.isFree(now)) {
            return null;
        }
    }
    Hold made = new Hold("H-" + (holds.size() + 1), show, seats, now + holdMinutes);
    // the mark, with nobody in between
    for (Seat seat : seats) {
        seat.hold = made;
    }
    holds.put(made.id, made);
    return made;
}
```

```python
def hold(self, show_name, names, now):
    with self.lock:  # a threading.RLock(), made when the box office is built
        show = self.shows.get(show_name)
        seats = None if show is None else show.pick(names)
        # the look
        if seats is None or not all(seat.is_free(now) for seat in seats):
            return None
        made = Hold(f"H-{len(self.holds) + 1}", show, seats, now + self.hold_minutes)
        # the mark, with nobody in between
        for seat in seats:
            seat.hold = made
        self.holds[made.id] = made
        return made
```

Locking only the marks isn't enough: both calls would look before either one waits.

Pay and release need the lock too, since both ask about a hold and then change it. Say Hana pays and gives back at the same moment. Without a lock, both calls find her hold on. She hears that her seats were given back, and they're sold.

Even a call that only reads could see a move that's half done. Today Cinema is handed a seat or a booking, and reads it afterwards. In a live version, do those reads inside the box office, under the same lock.

{{figure: one-at-a-time}}

{{fig:one-at-a-time}} is the same two taps with the lock. Hana's call gets it first. Kofi's waits, looks after she has marked, and finds A2 held. He's told no, and A1 stays free.

One promise needs care now. We were told that calls come in time order, each with its own minute. A call that waited may carry an earlier minute than the one before it.

Say Kofi's hold is taken at 15, when A2 is free again. Then a late payment for Hana's old hold gets in, stamped 14. At 14 her hold was on, so she's sold the seat that Kofi has. In a live system the box office reads its own clock, inside the lock.

Calls take turns now, even for different shows. Each is a few steps in memory, so that's fine for one cinema. Go deeper says when it isn't.

The finished code that comes with this question has no lock, since its tests make one call at a time. For a real cinema, add it.

## The final design {#final}

Here's the whole system, read from the left.

{{figure: map}}

BoxOffice is the only class that changes who has a seat. The classes to its right answer questions.

Here's one normal purchase through all of it: Kofi holds two seats, and pays.

{{figure: pay-call}}

And here's the whole evening on row A.

{{figure: whole-night}}

Every bar in {{fig:whole-night}} starts with a call. A hold may end with no call at all, as Hana's did twice. A booking ends only when somebody asks.

Each class has its own reason to change. A new way to take a seat opens BoxOffice, a new way to price opens PriceList, and a new rule for when a claim ends opens Hold.

## In the interview {#interview}

Talk the design through, and write only the methods that carry a rule. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how a hold ends, all or none, what's left out |
| 8 | Steps 1 and 2: the show, its seats, look before you mark |
| 11 | Steps 3 to 5: the end time, the box office, the late message |
| 7 | Steps 6 and 7: pay and cancel |
| 5 | Steps 8 and 9: prices, and the total that stays |
| 4 | Step 10: moving a booking, and another change or two |
| 5 | Step 11: two buyers at once |

Say early that a seat's state isn't stored, and why. Write hold and the free check in full, since people get those two wrong.

If time runs short, speak the prices instead of writing them. But keep the late message: no other case shows so well that a release ends a hold and leaves the seats alone.

Then expect a push or two, such as a new price rule, a slow payment or a waiting list. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We followed one seat through an evening, and fixed each wrong answer it gave.

1. One chair, two shows: a Seat for each show.
2. A refused request that left a mark: look at every seat, then mark.
3. A phone that died: an end time, compared when someone asks.
4. An id with no hold behind it: one class that owns the holds and changes the seats.
5. A message that came too late: end the hold, and leave the seats alone.
6. A paid seat that came free: a booking, with no end.
7. A buyer who can't come: cancel clears its own seats.
8. A dearer front row: a kind on the seat, and a price for the kind.
9. A price that went up: the total is written down once.
10. A move that lost both seats: one method, checked first.
11. Two taps at once: one lock, from the look to the mark.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

The first four are changes an interviewer may ask for. Name the classes that change before any detail.

### A dearer evening, and a free seat for a group {#price-rules}

"Evening shows should cost 20 percent more, and a group of six gets one seat free. Where does that go?"

{{figure: twist-pricing-rules}}

Not into an `if` inside the price list. Today it answers one question: what do these seats cost?

Make that question an interface, a type that only names the method. PriceList is one answer to it. Each new rule is a class with its own answer. It wraps another rule: it keeps that rule inside it, and asks it first.

Every rule is handed the seats, not only a sum. The group rule asks the rule inside it for the price of all six, then for each seat alone, and takes one seat's price off. The evening rule takes what the rule inside it says, and adds the 20 percent.

A show puts its rules one around another, in a chain. The night show has the price list, then the group rule, then the evening rule. The day show leaves the last one out.

Show still keeps its plain PriceList beside the chain, since that's where a price is set. BoxOffice, Hold and Booking ask for one number as before, and old totals never move.

Agree first which of the six seats is free, the cheapest or the dearest.

Does the order of the rules matter? With a percentage, hardly: only the rounding can differ. With a flat extra on each seat it does, since the free seat may or may not pay the extra. So ask.

### A payment that takes a while {#slow-payment}

"Payment now goes to a provider that answers after a while, and may say no. What changes?" The provider is the outside company that charges the card.

{{figure: twist-slow-payment}}

Paying becomes two calls: one starts the payment, and one finishes it when the answer comes. In between, the hold is waiting for payment, and its seats stay taken. A yes makes the booking. A no puts the hold back as it was, or ends it.

May a hold run out while it waits? Ask. If it may, a late yes may find the seats taken, and then the money goes back. If it may not, a provider that never answers keeps the seats for ever, so the waiting needs an end of its own.

Can the buyer give the hold back while the payment is out? The simple rule is no: a waiting hold refuses a release, and a second payment too. If you allow it, treat a late yes like one that came after the time ran out.

The answer carries the hold's id. So when the same answer comes twice, the second finds the hold finished, and does nothing. And never keep the lock while you wait for the provider, or the whole cinema waits too.

Our own reply can get lost too. Say Kofi pays, the booking is made, and the answer never reaches his phone. He pays again, and today he gets an empty string, though the seats are his. With real cards, keep the booking's id on the hold, and give the same id back when the payment is repeated.

### Screens with aisles and missing seats {#screen-layouts}

"The theatre has several screens with their own layouts, with aisles and missing seats. What changes?"

{{figure: twist-screens}}

Add a Screen class that knows which seats exist. A show is now made from a screen, and makes one Seat for each place in the layout. The box office owns the screens, and adding a show names one.

A missing seat needs no rule of its own. The show never made it, so pick refuses the name, as it refuses A9 today. An aisle is only something to draw.

Two shows on one screen share the layout, and never the seats. So Seat, Hold, Booking and PriceList stay as they are.

If you're asked for a Theatre, this is its place: a Theatre owns Screens.

### A waiting list for a sold-out show {#waiting-list}

"When a sold-out show has a cancellation, people on a waiting list should get the seats first. How would you add that?"

{{figure: twist-waiting-list}}

Add a WaitingList class, one for each show, which says who is next. Cinema gets a call to join it. Say the order aloud: first come first served, or the first party that fits the seats that came free?

When a cancel, a move or a release frees seats, the box office tells the list, and makes a hold for whoever is next. The offer is an ordinary hold with its own end time. If it runs out, the next in line gets one.

One case is easy to miss. Those three are calls, so they can tell the list. A hold that runs out is not a call, and nothing happens at that minute.

So something must look for holds that have ended: every call could, or a timer that only reminds the list. A late timer here delays an offer. It never sells a seat twice.

### When one lock is too few {#lock-per-show}

{{figure: show-locks}}

{{fig:show-locks}} puts calls for two shows side by side. With one lock, a buyer for the day show waits for a buyer of the night show, though they want different seats. That hurts when there are many shows, or when something slow runs inside the lock.

Every hold, payment, cancel or move touches one show. So a lock for each show works, and no call ever needs two of them.

But a payment, a release or a cancel brings only an id. So look up the id, and lock its show. Then ask again whether the hold or booking is still on, since it may have ended while you waited.

What the shows share needs care of its own: the two id counts, and the maps of shows, holds and bookings. Make those maps safe for two threads, and take each id from a counter that can't give the same number twice.

A lock for each seat goes further, and means taking several at once. Take them in one fixed order, such as by name. Otherwise two buyers can each have one seat's lock and wait for the other's for ever.

None of this helps with two servers, since each has a memory of its own. Then who has a seat must live in a store, such as a database, that both can reach. The look and the mark become one step in that store.

### In a machine coding round {#coding-round}

In this round you have two hours to write code that runs, and a reviewer reads it. Make one file for each job, and name it after the job. The reviewer sees the list of files before any code.

- The class the callers use: `solution.py`, or `Cinema.java`.
- Every change of hands: `box_office.py`, or `BoxOffice.java`.
- The show and its seats: `show.py`, or `Show.java` and `Seat.java`.
- The two claims on a seat: `tickets.py`, or `Hold.java` and `Booking.java`.
- The prices: `pricing.py`, or `PriceList.java`.

{{timeplan}}

Get holds right first: a price rule is worth little on a hold that ends at the wrong minute. Then pay and cancel, prices, and the move. Keep the last minutes for a change asked for on the spot.

Write a small demo, a program that runs Kofi's evening: the refusal, the second try, Hana's late message, the payment, the price rise and the move. Print the answer and the row's four seats after every call.

Then expect these.

- "How does a hold end?" Show the one comparison in Hold, from step 3.
- "Why is there no Buyer class?" Ask what it would do, as step 1 does.
- "Where would a new way to take seats go?" Open the box office at changeSeats, which step 10 added.

### In an implementation round {#stage-by-stage}

The work comes in four parts. The code in the steps is the finished version, so leave out what a later part adds until you get there.

**Holds** is steps 1 to 5. A hold does a little work for each seat it names. A release is one lookup and one mark, and counting the free seats asks every seat of the show. These tests catch people:

- the exact minute a hold ends, and the minute before it
- a name given twice, an empty list, and `a1` for `A1`
- a refused hold that marks a seat, or uses up an id
- a hold given back too late, or twice

**Bookings** is steps 6 and 7. Paying and cancelling do a little work for each seat. These tests catch people:

- paying at the exact end minute, and paying twice
- a seat still sold long after its hold would have ended
- an old hold paid again after its booking was cancelled
- the seats listed in the order they were named

**Pricing** is steps 8 and 9. Setting a row's kind asks every seat of the show, and a quote is one lookup for each seat. These tests catch people:

- a kind with no price, and a price of 0
- a total asked for after the price or the kind has changed
- a quote for a hold that's no longer on

**Changes** is step 10. These tests catch people:

- a move onto a seat the booking already has
- a refused move that loses the old seats, or changes the total
- a move to the same seats, which is priced again at today's prices