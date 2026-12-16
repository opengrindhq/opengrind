## The question {#question}

Design a public library. It lends books and DVDs, and charges for late ones. When every copy of a title is out, members can wait, and the next copy to come back goes to the first of them.

{{figure: library}}

We'll follow one book. The library owns two copies of Moon Soup, and their numbers are I-1/1 and I-1/2.

Ines borrows I-1/1 on day 0. On day 5 Raj takes the other copy, a DVD called Rocket Goat, and a book, Paper Boats.

Zoe asks to wait for Moon Soup, and Tom asks after her. On day 25 Ines brings her copy back, four days late. It's kept for Zoe, the first in line.

Here's one problem to keep in mind. The library has two desks, and Ines is at the first one. Our code has taken her name off the book, and hasn't yet put Zoe's on.

At that moment Tom asks for Moon Soup at the second desk, as {{fig:between-names}} shows. Who gets the book, and what happens to Zoe's place? Step 11 answers it.

{{figure: between-names}}

## What we're building {#scope}

Ask before you draw a class. These answers decide most of the design.

| You ask | They say |
|---|---|
| What can be borrowed, and for how long? | Books for 21 days, DVDs for 7. Expect more kinds later. Time is in whole days, and the caller passes it in. |
| Can the library own several copies of one title? | Yes, 1 to 50. A member gets the free copy with the lowest number. |
| Is there a limit on what one member can borrow? | Three copies at once, and never two of the same title. |
| What does a late return cost? | A book costs 10 cents a late day, up to 500. A DVD costs 50 cents a late day, up to 1000. The due day itself is on time. |
| When is the fine charged, and does it stop someone from borrowing? | Once, when the copy comes back. Owing money doesn't stop anyone. |
| What if every copy is out? | Members can wait in line. A copy that comes back is kept for the first of them, with no time limit for now. |
| What happens for a member or a copy that doesn't exist? | Nothing throws, and nothing changes. An id comes back empty, a list empty, a missing due day or fine as -1. |
| Can two desks call at once? | Design for one call at a time. Then be ready to say what breaks with two. |

So we build four things.

- Copies are lent and taken back.
- A late return is charged by its kind, the same way for everyone.
- Members wait for a title, and a returned copy is kept for the first in line.
- A new kind of item doesn't touch the lending code.

Three promises sit above the rest. A copy is never with two members at once. A refused request changes nothing. And nobody loses their place in line, even with two desks.

We leave out authors, branches, search, lost copies, logins, and how a payment is made. We also don't tell a member that their copy is ready: they find out when they ask.

## Step 1: Lend a copy, not a title {#copy-not-title}

Both copies of Moon Soup are out, one with Ines and one with Raj. A book lands on the return desk, and our count of free copies goes from 0 to 1. Whose book was that? The count can't say.

> Think first: Two copies of one title are out, and one comes back. What must our code have kept, to know whose loan just ended?

That count is the first design most people write: Moon Soup, 2 free.

{{figure: counts}}

Members don't borrow a title. They borrow one physical book, and that same book comes back. With numbers on the copies, as {{fig:counts}} shows, we know which one it was.

So there are two things here, and two classes.

- **Item** is what the library owns once: a title and its kind, book or DVD. Moon Soup is I-1.
- **Copy** is the thing that leaves the building, with a number of its own. I-1/1 is the first copy of I-1.

An item keeps its copies in a list, in number order. That makes "the free copy with the lowest number" the first free one we meet.

{{figure: map@copy-not-title}}

The diamond means "owns", and 1..* means one or more.

You may want a Book class and a Dvd class here. Ask what each does that the other doesn't. So far, nothing. Step 5 comes back to this.

The price is one object for each physical copy, at most 50 for a title. And how many are free is now counted by looking.

Each copy has a number of its own. Nothing says where it is.

## Step 2: Write the borrower on the copy {#name-on-copy}

Raj asks for Moon Soup. I-1/1 went home with Ines, but nothing on the copy says so, and our code offers it to Raj as well.

> Think first: What's the least a copy must remember, so that we know whether it's on the shelf or with someone?

Think of a slip of paper inside each book. With a name on it, the book is with that person. With nothing on it, the book is on the shelf.

{{figure: slip}}

That's one field on the copy, borrower: a member, or nothing. No field says "on the shelf", because an empty slip already does. And one slip can't hold two names, so a copy can't be with two members.

A member is a person with an id and a name, and Member is our third class.

Two other shapes come up.

| Option | Verdict |
|---|---|
| A yes-or-no "on loan" beside the borrower | Works at a cost: two fields for one fact, and a copy can say "not on loan" with a name still on it |
| A Loan class that joins a member and a copy | Works at a cost: a copy has at most one loan at a time, so it's one more object to find and delete |
| One field on the copy: the borrower, or nothing | Our pick |

{{figure: map@name-on-copy}}

There's a price. When a copy comes back the name is wiped, and the past goes with it. Nobody asked for history. *When a loan needs a class of its own*, in Go deeper, says when that changes.

The copy now knows who has it. But a member can't say what they have.

## Step 3: Make every move in one class {#one-desk}

On day 25, Ines asks what she has at home. Only the copies hold names, so our code must open every copy in the library to tell her. The limit of three copies needs the same answer at every checkout.

So give each member a list of the copies they have. Now the answer is one look away. But each loan is written in two places, on the copy and in the member's list.

{{figure: two-records@loan}}

> Think first: Every loan is now written twice, on the copy and in the member's list. Which class should write both?

Watch what happens when nobody owns that job. Ines returns I-1/1, and our code wipes the name on the copy. It forgets the list. She asks again what she has, and she's told I-1/1.

{{figure: two-records}}

The two records must always agree. A fact that must hold after every call is an **invariant**, and the way to keep one is to let a single class write everything it depends on.

Could the member do it, with `member.borrow(copy)`? It could write both. But looking through an item's copies for a free one isn't a member's job.

So we add a class and call it Circulation, the word libraries use for lending. It holds the items, the members and the copies in three maps. A map finds an object by its key, here the id, so "I-1/1" comes in and the copy comes out.

A checkout goes like this.

1. Go down the item's copies in number order, and take the first with no name.
2. Write the member's name on it.
3. Add it to the member's list.

A return undoes the last two. Item, Copy and Member only remember; none of them moves a copy.

{{code: Circulation.loansOf}}

One more class stands in front, Library. Callers use it, and it only passes each call on. Inside, the answer may be an object or nothing. Library turns that into an id or an empty text.

{{code: Library.returnCopy}}

The `at` is the day of the call. Step 5 starts to need it.

The price is that one class will hold most of the rules, and grow. It's long, but every move of a copy can be read in one file.

Circulation makes the moves. It doesn't refuse any yet.

## Step 4: Check everything, then change {#check-first}

Raj has three copies, the most allowed, and asks for Slow Trains. He's refused, as he should be. But from then on nobody can borrow Slow Trains, though no one has it.

Our code had written his name on the copy before it counted what he has.

{{figure: fourth-loan@asks}}

> Think first: Raj has three copies and asks for a fourth. What has changed in the library once he's been refused?

Nothing should have. You could put the copy back when a check fails. But a checkout has five ways to fail, so that's five chances to forget.

- There's no such member.
- There's no such item.
- The member has three copies already.
- The member has this title already.
- No copy is free.

Ask all five before the first change. After the last one nothing can fail, and the two writes go through together.

{{figure: fourth-loan}}

A refusal is a plain return, with nothing to put back.

Here's checkout so far. `holds` says whether the member has this title already, and `firstFree` finds the first copy with no name. Step 9 finishes it.

```java
Copy checkout(String memberId, String itemId) {
    Member member = members.get(memberId);
    Item item = items.get(itemId);
    if (member == null || item == null || member.loans.size() >= MAX_LOANS || holds(member, item)) {
        return null;
    }
    Copy copy = firstFree(item);
    if (copy == null) {
        return null;
    }
    copy.borrower = member;
    member.loans.add(copy);
    return copy;
}
```

```python
def checkout(self, member_id, item_id):
    member = self.members.get(member_id)
    item = self.items.get(item_id)
    if member is None or item is None or len(member.loans) >= MAX_LOANS or self._holds(member, item):
        return None
    copy = first_free(item)
    if copy is None:
        return None
    copy.borrower = member
    member.loans.append(copy)
    return copy
```

The limit and the same-title check sit in checkout itself. That's fine while one rule fits everyone. If students could borrow more, the limit would need a place of its own.

A copy goes out and comes back. Nothing says when it should.

## Step 5: Keep each kind's rules as data {#kinds}

On day 5 Raj borrows a book and a DVD, and our code can't tell him when to bring either back. A book has 21 days and a DVD has 7. More kinds are coming.

{{figure: cards@lent}}

> Think first: A book is lent for 21 days and a DVD for 7. Where do those two numbers live?

What does a DVD do that a book doesn't? Nothing: it's lent and returned in the same way. Only its numbers differ.

| Option | Verdict |
|---|---|
| An `if` on the kind, in checkout | Works at a cost: fine for two kinds, but the fine will need the same `if`, and each new kind must be added in both |
| Book and Dvd classes under Item | Works at a cost: one class for each kind, and the only thing inside is numbers |
| One table, with an entry of plain values for each kind | Our pick |

Each entry is a LoanTerms. For now it holds one kind's loan days. It's a **value object**, a small object that only holds values and never changes. Every book can share one.

When an item is added, its kind is looked up once, and the item keeps the terms it finds. A kind that isn't in the table gives nothing, so the item is refused and uses no id. Step 6 shows the table.

{{code: Circulation.addItem}}

Checkout then adds the item's days to today, and writes the due day on the copy beside the name. It never asks which kind it has.

{{figure: cards}}

Moon Soup is a book, so 5 and 21 make day 26. Rocket Goat is a DVD, so 5 and 7 make day 12.

Terms are values, not behaviour. A kind that needs a step of its own, such as a map that may not leave the building, doesn't fit in a table of numbers. *A new kind of item*, in Go deeper, says what to do then.

Every copy on loan has a due day now. Nothing happens when it passes.

## Step 6: Work out a late fine {#late-fine}

Raj brings the DVD back on day 14, two days late. Our code can say that it's late, but nothing says what it costs. On day 25 Ines brings a book back four days late, and a late day costs less for a book.

{{figure: late-days@loan}}

> Think first: I-1/1 was due on day 21 and comes back on day 25. A book costs 10 cents a late day, up to 500. What does Ines owe, and which class should say so?

The rate belongs to the kind, so it goes where the days already are. LoanTerms gets two more numbers: the cents for each late day, and a cap, the most that one loan can cost.

Then LoanTerms can answer the question itself: given the late days, how much? Nobody else does this sum, so everyone pays by the same rule. A member couldn't do it, since a member knows nothing about kinds.

{{figure: late-days}}

Late days are the day it came back minus the day it was due. For Ines that's 4, at 10 cents each, so 40 cents. Raj's DVD was due on day 12, so it's 2 late days at 50, and 100 cents.

Zero or less costs nothing, so a book returned on its due day is free.

{{figure: cap}}

The bars in {{fig:cap}} stop growing at 50 late days. A book that's 49 days late costs 490 cents, and at 51 days it still costs 500.

{{code: LoanTerms}}

In Java the table sits inside the class. In Python it stands beside the class, in the same file.

Two details are worth saying aloud. Money is kept in whole cents, because a decimal such as 0.10 can't be stored exactly. And the code compares with the cap before it multiplies. A huge number of days could overflow in Java: grow past what the number type can hold, and come out negative.

Every kind's fine now has one shape, a rate and a cap. A fine that grows faster after a week is a rule and not a number, and Go deeper has it.

LoanTerms can say what a late copy costs. Nobody has written it down against Ines.

## Step 7: Charge the fine once, at the return {#charge-once}

Ines asks on day 24 what she'd owe, and hears 30 cents. She asks again on day 25 and hears 40. Then she returns the book, and is told that she owes 110. Our code charged her each time she asked.

{{figure: asking@calls}}

> Think first: Ines asks about her fine twice, then returns the book. When does our code add to what she owes?

Asking and charging are two things. Asking does the sum for a given day and changes nothing. For a copy that isn't on loan it says -1.

{{code: Circulation.fine}}

The return is the one moment when a loan ends, and it ends only once. So that's when the fine is added to what the member owes, a new number on Member.

{{figure: asking}}

You could charge a little every night instead. But that needs a job that never misses a night and never runs twice, and the due day already holds all we need.

The order inside the return matters. The fine needs the borrower and the due day, so charge first and wipe the slip after. Wipe the due day to 0 first, and the sum sees 25 late days and charges 250 cents.

A second return of the same copy finds no borrower and is refused. So nobody is charged twice.

Paying lowers what is owed, and never below zero. Ines owes 40. She hands over 100, and owes 0.

{{code: Circulation.pay}}

We keep one running total for each member. It can't say which loan a cent came from.

Loans and fines now work for anyone who finds a copy free. Moon Soup has none free.

## Step 8: Let members wait in line {#waiting-line}

Zoe wants Moon Soup, and both copies are out. All our code can say is no. She could ask every day for three weeks, and still lose it to someone who walks in an hour before her.

{{figure: line@out}}

> Think first: Zoe wants Moon Soup, and both copies are out. What do we keep for her, and which class keeps it?

Keep a queue: a line where the first to join is the first to leave. But whose line is it?

Give each copy its own line, and Zoe has to bet on one of the two. The other may come back first, and go to nobody. She doesn't mind which copy she gets, so the line belongs to the item.

{{figure: line}}

The call is named reserve. It adds Zoe at the end and tells her the place, 1. Tom comes next, and he's 2.

Here's Item with its line. Step 10 shows reserve, once its last refusal is added.

{{code: Item}}

Sometimes a place in line makes no sense, and then the answer is 0.

- The member or the item doesn't exist.
- A copy is free now, so there's nothing to wait for. A small call, `available`, counts the free copies.
- The member has this title already. Raj asks too, and gets 0, because his copy is at home.
- The member is in the line already.

Nobody needs to wait while a copy is free. So when a line starts, the shelf has no copy of that title. Step 10 will lean on that.

A place in line says nothing about how long the wait is. And the line remembers who is next, but a return doesn't look at it yet.

## Step 9: Keep a returned copy for the first in line {#kept-copy}

Ines returns I-1/1 on day 25, and it goes back on the shelf. Zoe is first in line, but she's at home. Tom is second, and he happens to be at the desk. He asks, a copy is free, and he walks out with it.

> Think first: Ines returns the copy. Zoe is first in line and at home. Tom is second, and he's at the desk. What happens to the copy?

| Option | Verdict |
|---|---|
| Put it on the shelf, and tell Zoe | Breaks: whoever is at the desk gets there before her, as Tom just did |
| Lend it to Zoe at once | Breaks: she isn't here, so her loan days run while the book sits behind the desk. It could also be her fourth copy |
| Keep it for her until she comes | Our pick |

A copy needs a third place to be: kept behind the desk for one member. So it gets a second name, held for. A copy is free only when both names are empty.

A return now ends in one of two ways. If someone is waiting, the first in line leaves the line, and the copy is kept for them. If nobody is, it goes back on the shelf. That choice gets a small method of its own.

{{code: Circulation.release}}

{{figure: handover}}

{{fig:handover}} follows Ines's return. She owes 40 cents, and her name is wiped. Zoe leaves the line, and the copy is kept for her.

{{code: Circulation.returnCopy}}

Checkout changes in one place. It looks first for a copy kept for this member, and only then for a free one. `heldCopy` does the first search. The second passes over a kept copy, since one of its names isn't empty.

{{code: Circulation.checkout}}

Run Tom's request again. He's now first in line, but the only copy on the desk is Zoe's, so he's refused.

The other checks still come first. Say Zoe has three copies when she comes to collect. She's refused, and I-1/1 stays kept for her until she brings one back.

{{figure: places@moves}}

{{fig:places}} is the life of one copy. It's on the shelf, with a member, or kept for one, and the two names say which.

But two name fields allow a fourth case, with both filled: a copy that's with one member and kept for another. That means nothing. Only the order in which Circulation writes keeps it away, and step 11 comes back to it.

The price of keeping a copy is that it waits with no end. If Zoe stops wanting it, Tom still can't have it.

## Step 10: Pass a copy on when someone gives up {#giving-up}

On day 26 Zoe says she doesn't want Moon Soup any more. A first try at cancelling would take her name off the copy and put it on the shelf. But Tom has been first in line since yesterday, and nobody would give it to him.

{{figure: passed-on@gives-up}}

> Think first: Zoe gives up the copy we kept for her. Who gets it, and which code decides?

Giving up a kept copy is the same event as a return. The copy belongs to nobody, and something must decide where it goes. We already have that decision in release: the first in line, or the shelf. So cancelling calls it too.

{{figure: passed-on}}

Cancelling has three cases. A member who is still in the line just leaves it, and those behind move up. A member with a kept copy gives it up. With nothing to cancel, the answer is false.

{{code: Circulation.cancelReservation}}

Reserve needs one more refusal as well: a member who has a copy kept for them can't join the line again.

{{code: Circulation.reserve}}

So Zoe cancels and gets true. Release takes Tom from the line, and I-1/1 is kept for him. On day 27 he checks it out, and it's due on day 48.

{{figure: places}}

The two new arrows both go through release, as a return does. So if anyone is waiting for a title, no copy of it is on the shelf.

Nothing tells Tom that he was given a copy. He finds out when he asks what is kept for him. *In the interview* says what would send a message.

Every call so far has finished before the next one began. The library has two desks.

## Step 11: Let one desk finish before the next starts {#two-desks}

This is the problem from the start. On day 25 Ines returns I-1/1 at one desk. Her name is off the copy, and Zoe's isn't on it yet. At that moment Tom asks for Moon Soup at the other desk.

> Think first: Ines's name is off the copy and Zoe's isn't on it yet. Tom asks for the book at the other desk. What does our code do?

Each desk's call runs on its own thread: two callers running at the same time, neither waiting for the other.

{{figure: race}}

Tom's checkout finds a copy with two empty names. That's a free copy, so he gets it. Then the return carries on. It takes Zoe out of the line, and writes her name on a book that has gone home with Tom.

That's the fourth case from step 9. Zoe has no copy, and no place in line. Tom has the book, and he's still in the line too.

A moment earlier or later, Tom would have been refused. A result that depends on which of two callers gets there first is a **race condition**. Two checkouts race in the same way: both see the last free copy, and both lend it.

Python may run only one thread at a time, but that doesn't save us. It can switch to the other between any two steps, and the gap between the two names is enough.

So let one caller in at a time, with a lock: something only one thread can hold, while the others wait for it.

| Option | Verdict |
|---|---|
| A lock on checkout only | Breaks: the return never asks for the lock, so Tom still gets in halfway |
| No lock: write Zoe's name before wiping Ines's | Works at a cost: it closes this gap, but for a moment both names are filled, the case that means nothing. And two checkouts can still both see the last free copy |
| One lock on Circulation, held for the whole call | Our pick |

A lock on each copy, taken for each write, leaves the same gap. The return writes twice, and Tom fits in between.

So every public method of Circulation takes one lock and holds it to the end. The methods that only read take it too, or they'd see the half-done return.

```java
synchronized Member returnCopy(String copyId, long at) {
    Copy copy = copies.get(copyId);
    if (copy == null || copy.borrower == null) {
        return null;
    }
    Member member = copy.borrower;
    member.owed += copy.item.terms.fine(at - copy.due);
    member.loans.remove(copy);
    copy.borrower = null;
    copy.due = 0;
    release(copy);
    return member;
}
```

```python
def return_copy(self, copy_id, at):
    with self.lock:  # threading.RLock(), made in __init__
        copy = self.copies.get(copy_id)
        if copy is None or copy.borrower is None:
            return None
        member = copy.borrower
        member.owed += copy.item.terms.fine(at - copy.due)
        member.loans.remove(copy)
        copy.borrower = None
        copy.due = 0
        self._release(copy)
        return member
```

There's one trap in Python. Reserve calls available, and both take the lock. A plain `Lock` would make that thread wait for itself for ever, so use an `RLock`, which its own holder may take again. Java's `synchronized` already allows that.

{{figure: race-locked}}

{{fig:race-locked}} is the same moment again. Tom's call waits. By the time it runs the copy is kept for Zoe, so he's refused and she keeps what she waited for.

The whole code at the end of this page is what the tests run. They make one call at a time, so it leaves the lock out on purpose.

The price is that calls go one at a time, even for different titles. Each is a short piece of work in memory, so that's cheap. *Finer locks, and a database*, in Go deeper, says when it isn't.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Read it from the left. Callers talk to Library. Circulation makes every move.

The map shows its lock, which the tested code leaves out. The calls that only read, such as `dueDate` and `queueLength`, just look things up.

Here's Ines's late return through all of it.

{{figure: late-return}}

Each class has its own reason to change. A new kind with its own numbers is one entry beside LoanTerms. A new rule about who may borrow, or who is next, opens Circulation. A new fact about one loan goes on Copy.

## In the interview {#interview}

Talk the design through, and write only the methods that carry a rule. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: kinds, limits, fines, waiting, what's left out |
| 11 | Steps 1 to 4: copies, the borrower, one class for every move, checks first |
| 8 | Steps 5 to 7: kinds as data, the fine, when it's charged |
| 11 | Steps 8 to 10: the line, the kept copy, giving up |
| 5 | Step 11: two desks at once |
| 5 | One or two changes, such as a new kind of item or a renewal |

Say early that a title and a copy are two things, and where a copy can be. Write checkout, the return and release in full, and talk through the rest.

If time runs short, speak the fines instead of writing them. Don't drop the kept copy, since who gets it is the heart of the question.

Three shorter pushes come up as well.

- "How does Tom hear that his copy is ready?" Circulation tells a small class each time release keeps a copy, and that class sends the message. Send it after the lock is let go, because sending is slow. If it fails, the copy is still kept for him.
- "Should someone who owes a lot still borrow?" It's one more check at the top of checkout. Ask how much is too much.
- "What if a copy is lost?" End the loan, and mark the copy as lost. With both names empty it would look free, so the search must pass over the mark.

What each level should show:

{{levels}}

## Recap {#recap}

1. A book came back and the count couldn't say whose: an item has copies.
2. One copy offered twice: the borrower's name on the copy.
3. A list that forgot a return: one class makes every move.
4. A refusal that left a mark: every check before the first change.
5. Two loan periods: each kind's numbers in a table.
6. A late return with no price: a rate and a cap, worked out in one place.
7. A member charged for asking: the fine is added once, at the return.
8. Every copy out: a line on the item.
9. Tom walking out with Zoe's book: a copy kept for one member.
10. A kept copy given up: the same release as a return.
11. Two desks at once: one lock, held for the whole call.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

The first four are changes an interviewer may ask for. Name what changes first, then what doesn't.

### A new kind of item {#magazines}

"The library adds magazines with a 14 day loan and a fine of 5 cents a day. How do you add them?"

{{figure: twist-magazines}}

Add one entry to the table of terms: 14 days, 5 cents. Then ask for the cap, because nobody gave one. Nothing else changes, because only adding an item looks a kind up.

Say where this stops working. Suppose maps may only be read in the building. That isn't a number of days. It needs a new field in the terms, and a check for it in checkout.

### A kept copy nobody collects {#expiring-holds}

"A held copy that is not collected within 3 days should go to the next member. Where does that go?"

{{figure: twist-expiring-holds}}

The copy must remember the day its hold began. Circulation gets a call that someone runs once a day. It takes the day, finds the holds that are too old, and calls release on each. So the copy goes to the next in line, or to the shelf, by the rule we already have.

A hold begun on day 25 may be collected up to day 28.

There's a catch. Release doesn't know what day it is, and it now has to write the day a new hold begins. So it takes the day as an argument. The return already has it, but cancelling doesn't, so that call must carry the day as well, and Library's version changes with it.

Each time a copy is passed on, a new 3 days begin. LoanTerms, Item and Member stay the same. If the daily call is missed, a hold lasts a little longer, and the next call catches up.

### Renewing a loan once {#renewals}

"A member may renew a loan once for another full period, unless somebody is waiting. What changes?"

{{figure: twist-renewals}}

The copy remembers whether its loan was renewed, and the return wipes that too. Circulation gets one method. It checks that the copy is on loan, that it wasn't renewed before, and that nobody is in the item's line. Library passes one more call on, and the rest stays the same.

The new due day is the day of the renewal plus the loan days. Raj has Paper Boats, due on day 26, and nobody is waiting for it. He renews on day 20, so it's due on day 41. He couldn't renew Moon Soup that day, since Zoe is in its line.

Then ask about a late loan. Moving the due day would wipe out its fine. Either refuse to renew a late copy, or charge the fine first.

### A fine that doubles after a week {#fine-rules}

"A DVD's fine should double after its first week late. How would you add that?"

{{figure: twist-fine-rules}}

Now a kind differs in what it does, and not only in numbers. So the fine gets a type of its own, FineRule: late days in, cents out. That's an **interface**: a type that names the methods a class must have, and says nothing of how they work. Python needs no such type, since any object with the method will do.

FlatFine is the rule we have. DoublingFine charges twice the rate after day 7. Each LoanTerms holds a rule instead of a rate and a cap, and the table says which. Circulation still asks the terms for a number, so it doesn't change.

Rules with the same method in classes of their own, so that one can be swapped for another, are the **strategy pattern**. With a single rule it would only be decoration.

Ask what doubles, the daily rate or the whole fine. Take a DVD that's 10 days late. If the rate doubles, the first 7 days cost 350 cents and the next 3 cost 300, so 650. If the whole fine doubles, it's 1000.

Both rules keep the cap.

### When a loan needs a class of its own {#loan-class}

"Where is your Loan class?" Expect that question, since many designs start with one.

{{figure: loan-history}}

We don't need it while a copy has one loan at a time and nobody asks about the past. The borrower and the due day fit on the copy.

It earns its place when someone asks who had this copy in May, or which loan a fine came from. Then the copy points at its open Loan, and a return closes that loan and keeps it in a list.

### Finer locks, and a database {#lock-limit}

One lock makes every desk wait for every other. In memory each call is short, so it hardly matters. It does once something slow happens inside the lock, such as a write to a disk.

A lock for each title lets two titles move at once. But it misses the member. Raj has two loans after he returns the DVD on day 14. He asks for Rocket Goat at one desk and Slow Trains at the other.

{{figure: two-titles}}

Each desk holds a different lock, and each counts two loans. Both say yes, and he ends with four. So a checkout must lock the member as well as the item, always the member first. If two calls took them in different orders, each could hold one and wait for ever for the other.

Our objects live only in memory, so a restart loses everything. A real library saves it in a database: items and their kinds, copies with both names and the due day, members with what they owe, and each line in order.

Every move is then one transaction, a group of writes that all happen or none do. A checkout takes the copy only if both names are still empty, and tries again if another desk got there first. It must lock the member's row too, or the limit breaks as it did above.

### In a machine coding round {#coding-round}

You have two hours, and code that has to run. Use one file for each job.

- The class the callers use: `solution.py`, or `Library.java`.
- Every move and every rule about it: `circulation.py`, or `Circulation.java`.
- What is remembered: `models.py`, or `Item.java`, `Copy.java` and `Member.java`.
- What each kind allows: `terms.py`, or `LoanTerms.java`.

{{timeplan}}

Get lending right first, with every refusal. Then add the fines, and leave the line of members for last. It should change only Item, Copy and Circulation, plus the new calls in Library.

Write a small demo that tells the story of I-1/1, day by day. After each call, print who has it, who it's kept for, and who is waiting. The reviewer runs that first.

Then expect these.

- "Where does a new kind go?" One entry in the table, as step 5 shows.
- "Why is there no Book class?" Ask what it would do, as step 1 does.
- "Where do you decide who gets a copy?" Open release, from step 9, and name the two calls that use it.

### In an implementation round {#stage-by-stage}

The work comes in three parts. The code in the steps is the finished version, so leave out what a later part adds until you get there.

**Lend and return** is steps 1 to 5. A checkout walks one item's copies, at most 50, and one member's loans, at most 3. These tests catch people:

- an add that's refused, which must not use up an id
- a middle copy coming back
- returning a copy twice
- a fourth loan, and a second copy of one title

**Late fines** is steps 6 and 7. Each call is a lookup and a short sum. These tests catch people:

- the due day itself, which is free
- a very late return
- asking for a fine, which must change nothing
- paying more than is owed, and paying 0

**Reservations** is steps 8 to 10. Joining looks through one line, but listing a member's kept copies walks every copy. These tests catch people:

- a member with three loans whose copy is ready: refused, and still kept
- giving up a kept copy when nobody is waiting
- reserving while a copy is free
- the kept copies of one member, in order of item and then copy number
