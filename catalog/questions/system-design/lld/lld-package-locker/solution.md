## The question {#question}

A shop has a bank of lockers for parcels. This page calls each locker door a compartment: two small, two medium and one large.

Kai, the courier, puts parcels in, and each gets a code. The person it is for types the code, and the compartment opens. A parcel nobody comes for is unclaimed, and Kai takes it out.

We follow one afternoon. Kai brings Ana's book, Ben's shoes, and a mug, a tea, a lamp, a rug, a vase and a pen for others. A parcel is only its name: "book" is the text a test would pass.

We design the classes behind Locker, the one class a test calls.

One problem to keep in mind. Ben's shoes went in at minute 35 with code 1005. Parcels may wait 60 minutes. At 90 Ben has lost his code and asks for a new one, and at 96 he types it.

Step 9 decides what the new code is, whether 1005 still opens the shoes, and whether the shoes open at 96.

{{figure: locker-bank}}

## What we're building {#scope}

This page writes names the Python way: free_compartments, where Java writes freeCompartments. Ask before you design: the table lists what a candidate should find out.

| You ask | They say |
|---|---|
| What calls does the locker take, and in what order do their arguments come? | The eight in the table below. |
| What sizes are there, and can a parcel go in a bigger compartment? | Small, medium and large, for both. A parcel fits its own size or bigger, and takes the smallest free one it fits, the lowest number first. |
| How are compartments named? | The size's letter, a hyphen and a number from 1 within that size: S-1, S-2, M-1, M-2, L-1. |
| What do codes look like? | Digit strings from 1001 up, from one counter for the whole locker. A refused deposit uses none, and no code is given out twice. |
| What happens to a call that can't be carried out? | Nothing throws (raises an error). It answers the empty string or 0, and nothing changes. An empty name, a parcel already in, or an unknown size is refused. |
| What unit is time in, and who says it? | Whole minutes, carried on each call, and calls come in time order. There is no clock. |
| How long may a parcel wait? | No limit until set_hold sets one. A lost code comes later. |
| How big is it, and is anything random, saved or shared? | A few hundred compartments at most. Nothing random, nothing saved, and one call at a time. |

The calls, a row each, with their arguments in order. A string is text, an int a whole number, and a long a large whole number. Names are written without quotes, and '' is the empty string.

| Call | Takes | Answers |
|---|---|---|
| Locker | small: int, medium: int, large: int | a locker with that many of each |
| deposit | parcel: string, size: string, at: long | the code, a string, or '' |
| pickup | code: string, at: long | the parcel's name, or '' |
| free_compartments | size: string | how many of exactly that size are free, an int |
| where_is | code: string | the compartment the code opens, or '' |
| set_hold (step 7) | minutes: int | nothing |
| collect_expired (step 8) | at: long | the parcels taken out, a list of names |
| reissue (step 9) | code: string, at: long | the new code, or '' |

The argument at is the time the caller puts on the call, in minutes. The hold is the longest wait allowed, in minutes. A parcel's deposit time is the at of the deposit that brought it.

We follow one run of calls, starting with Locker(2, 2, 1).

The code on this page is the reference: the tested code, in Java and Python. Where a step says side run, we ran a changed copy of the Python or Java reference. It has no lock, no clock, no disk and no randomness. So every claim here holds for one call at a time.

So we build these:

- Put each parcel in the smallest free compartment it fits, and refuse a bad deposit without using a code.
- Give each stored parcel the next code, which opens it once.
- Say how many compartments of a size are free, and which compartment a code opens.
- Once a hold is set, stop opening a parcel that waited more than it, and let Kai collect those, oldest first.
- Replace a working code with the next number, keeping the parcel's compartment and wait.

We leave out telling anyone their code, screens, payment, accounts and broken compartments. Nothing is saved, so a restart loses every parcel and the counter starts again at 1001. New sizes, other ways to open, a return compartment, a second bank and two calls at once come in Go deeper.

## Step 1: Name every compartment and keep them in one list {#compartments}

The locker opens with 2 small, 2 medium and 1 large compartment. Before any parcel comes, free_compartments must answer 2 for small, 2 for medium and 1 for large. It must answer 0 for huge, which is no size at all.

> Think first: The locker opens with 2 small, 2 medium and 1 large compartment, all empty. What are the compartments called, in what order are they kept, and what does free_compartments(huge) answer?

A Compartment holds a name and a size. The name is the size's letter, a hyphen and a number from 1 within that size.

Pool makes every compartment once and keeps them in a list: a row of items kept in order. The order is smallest size first, then lowest number: S-1, S-2, M-1, M-2, L-1.

A compartment is free while nothing is in it, and for now all five are. Pool's free_count counts the free ones of exactly the size it is asked for.

{{code: Pool.freeCount}}

No compartment has the size huge, so it counts none and answers 0.

Locker exists because the tests call it. It passes each call to Depot, a class that will own the parcels from step 2. For now Depot only passes this call to Pool.

{{code: Locker.freeCompartments}}

That makes Locker a **facade**: one small front that passes each call on and decides no rule itself. The four calls answer 2, 2, 1 and 0.

{{figure: five-doors}}

| Option | Verdict |
|---|---|
| A class for each size: Small, Medium, Large | Works at a cost: the same answers, but the classes differ only by a word, and a new size is a new class |
| A separate list for each size | Works at a cost: the same answers, but choosing must then try the lists in order, and a new size is a new list |
| One list of every compartment, in the order they will be tried | Our pick |

Throwing an error for an unknown size breaks the rule that nothing throws. Counting every free compartment the size fits breaks too: in a side run, small and medium answer 5 and 3, where they must answer 2 and 2.

{{figure: map@compartments}}

The cost is one object for each compartment, a few hundred at most, and free_compartments walks the whole list. Next, Kai deposits Ana's book and a mug. Nothing puts a parcel anywhere yet.

## Step 2: Keep one ticket for each parcel in the locker {#ticket}

Kai deposits Ana's book, small, at time 0. Then a mug, small, at 5. The book must go into S-1, the mug must not land there too, and S-1 must count as taken.

> Think first: The five compartments are empty. The book goes into S-1 at time 0, and the mug comes next. What does the locker keep about the book, and how does the mug's deposit know S-1 is taken?

A Ticket records one stay: the time one parcel spends in the locker, from deposit to leaving. It holds the parcel's name, its compartment, and since, its deposit time. Its code comes in step 5.

{{code: Ticket}}

The compartment holds its ticket, and a compartment with no ticket is free. Depot keeps the stays map, `held`. A map is a lookup from a key to a value, here from each parcel's name to its ticket.

A deposit makes the ticket, puts it in the compartment and adds it to `held`. For now a parcel takes the first free compartment of its own size; step 3 widens that. The deposit answers the parcel's code, 1001 for the book and 1002 for the mug; step 5 gives the rule.

deposit(book, small, 0) makes the ticket book, S-1, 0. deposit(mug, small, 5) makes mug, S-2, 5. S-1 and S-2 each hold a ticket, so free_compartments(small) would now answer 0. `held` lists the book, then the mug.

{{figure: book-stay}}

| Option | Verdict |
|---|---|
| Write the parcel's name on the compartment | Works at a cost: the same answers now, but the deposit time and the code then live on a place, not on a stay |
| A map from parcel to compartment, and nothing more | Works at a cost: the same answers now, but deposit's time is thrown away, though we were told parcels that wait too long are unclaimed |
| One ticket for each stay, which the compartment and `held` both point to | Our pick |

Classes for Parcel, Courier and Recipient work at a cost: a parcel is only a name on a call, and nothing asked needs the other two. A taken flag on the compartment works at a cost too: nothing says which parcel is in S-1, or since when.

{{figure: map@ticket}}

The cost: the compartment and `held` both point at the ticket, so every way out must clear both. Next, a small tea comes with both small compartments taken. Nothing lets it go elsewhere.

## Step 3: Take the first free compartment that fits {#fit}

A tea, small, comes at 10. A lamp, large, comes at 15, and a rug, large, at 20, when only M-2 is free. The tea must go to M-1, the lamp to L-1, and the rug must be refused.

> Think first: S-1 holds the book and S-2 the mug; M-1, M-2 and L-1 are free. A tea, small, comes at 10, then a lamp, large, at 15, then a rug, large, at 20. Where does each go?

The sizes are one list too, smallest first: small, medium, large. A parcel fits a compartment of its own size or any size later in that list. Here is Compartment whole.

{{code: Compartment}}

Pool.find_free walks the compartments in their order and takes the first that is free and fits. The list runs smallest size first, so the first that fits is the smallest, and within a size the lowest number.

{{code: Pool.findFree}}

That is **first fit**: walk a fixed order and take the first that will do. One method holds the whole rule.

The tea walks past S-1 and S-2, both taken, and stops at M-1: code 1003. The lamp fits only L-1: code 1004. The rug finds only M-2 free, too small, and gets the empty string. free_compartments then answers 0 small, 1 medium and 0 large.

{{figure: five-deposits}}

| Option | Verdict |
|---|---|
| Only a compartment of the parcel's own size | Breaks: in a side run the tea is refused, though M-1 is free, and free_compartments(medium) stays 2 |
| The biggest free compartment, to leave small ones for small parcels | Breaks: in a side run the book takes L-1 and the mug M-2, so the lamp is refused |
| Keep the list by number, S-1, M-1, L-1, S-2, M-2 | Breaks: in a side run the mug takes M-1 and the tea L-1, so the lamp is refused |
| An if for each size, trying the sizes above it | Works at a cost: the same answers, but every size is named in the chain, and a new size edits each branch |
| One walk over the list in its order, taking the first free one that fits | Our pick |

{{figure: map@fit}}

The cost: each deposit walks the list, a few hundred compartments at most. Next, three bad deposits come while M-2 is free. Nothing stops them.

## Step 4: Check a deposit before anything changes {#checks}

At 25 Kai deposits the book again, while it is still in S-1. Then a parcel with no name, and a vase of size huge. Each must answer the empty string, and M-2 must stay free.

> Think first: The book is in S-1, the mug in S-2, the tea in M-1 and the lamp in L-1; only M-2 is free. Kai deposits the book again, then a parcel with no name, then a huge vase. What does each answer, and what has changed after?

Depot.deposit checks three things first: the parcel has a name, the name isn't in the locker already, and the size is one of the three. Then it asks Pool for a compartment. Only once one is found does it make the ticket and change anything.

{{code: Depot.deposit}}

The first if is this step's, and the second is Pool finding nothing. The line that issues the code is step 5's.

Each if is a **guard clause**: a test at the top of a method that returns early, before anything changes. So a refused deposit touches no compartment.

The size check also guards the fit rule, which looks the size up in the list of sizes. In Java an unknown size would fit every compartment, because the list lookup answers -1; in Python the lookup would raise an error.

All three answer the empty string, and free_compartments(medium) is still 1.

{{figure: three-calls}}

| Option | Verdict |
|---|---|
| Take the compartment first, then check the name | Breaks: in a side run the book's second deposit is refused but leaves M-2 taken, so free_compartments(medium) answers 0 where it must answer 1 |
| Let Locker check before it passes the call on | Works at a cost: the same answers, but the front then needs `held`, and the rules about deposits live in two classes |
| Every check at the top of Depot.deposit, before Pool is asked | Our pick |

Letting two parcels share a name breaks: in a side run the second book gets 1005 and takes M-2. Throwing an error for the vase breaks the rule that nothing throws. Checking the size only when no compartment is found breaks too: in Java the vase takes M-2 with 1005, and in Python the call raises ValueError.

{{figure: map@checks}}

The cost is three checks and one map lookup on every deposit, before the walk. Next, Ana needs something to type that opens S-1.

## Step 5: Give each ticket the next code, and find tickets by code {#codes}

Each stored parcel needs a code, 1001 for the first, from one counter for the whole locker. The four refused deposits must use no number, and no code may be given out twice. where_is must say which compartment a code opens.

> Think first: The book is in S-1, the mug in S-2, the tea in M-1 and the lamp in L-1. The rug, the second book, the nameless parcel and the vase were refused. What codes did the four stored parcels get, and what does where_is(1005) answer?

CodeBook keeps the counter, from 1001, and a map from each working code to its ticket. Its issue writes the next number onto the ticket, moves the counter on and adds the code.

{{code: CodeBook.issue}}

{{code: CodeBook.lookup}}

Depot.deposit calls issue after the ticket is made, so a refused deposit uses no number.

A code leads to a ticket, and the ticket to its compartment. That is **indirection**: a step between a code and the place it opens, so either can change without the other.

where_is looks the code up through Depot and answers the ticket's compartment. It doesn't look at the time.

{{code: Depot.ticketFor}}

{{code: Locker.whereIs}}

Locker turns Depot's nothing (None in Python, null in Java) into the empty string, and for deposit picks the code out of the ticket.

{{code: Locker.deposit}}

{{code: Locker.codeOf}}

The book got 1001, the mug 1002, the tea 1003 and the lamp 1004. where_is answers S-1, S-2, M-1 and L-1 for them, and the empty string for 1005. The refused deposits used no number, so 1005 is still the next.

{{figure: four-codes}}

| Option | Verdict |
|---|---|
| Make the code from the compartment, so S-2 is always 1002 | Breaks: the same compartment would give the same code twice, and a code is never given twice |
| Take a number at the start of every deposit | Breaks: in a side run the four refused deposits each use one, so the next code is 1009 where it must be 1005 |
| A random code for each parcel | Breaks: the first code must be 1001, and the same calls must give the same answers |
| One counter, used only once a ticket is made, and a map from code to ticket | Our pick |

Keeping the code on the compartment works at a cost: where_is must walk every compartment. A lock, a guard only one call holds at a time, works at a cost too. Around the counter it gives the same answers, since calls come one at a time, and costs a little on every call. Go deeper says where one would go.

{{figure: map@codes}}

The cost is one map entry for each working code, a few hundred at most. And codes in order are easy to guess; a real locker would use random ones, which no test can check. Next, the mug's code is typed. Nothing opens a compartment yet.

## Step 6: Pick up with a code, and undo the stay in one place {#pickup}

The mug's recipient types 1002 at 30, then again at 31. Someone types 9999. Then Kai deposits Ben's shoes, medium, at 35, and a pen, small, at 40. The first pickup must give the mug and free S-2, and the pen must not open with 1002.

> Think first: The book is in S-1 with 1001, the mug in S-2 with 1002, the tea in M-1 with 1003 and the lamp in L-1 with 1004; M-2 is free. 1002 is typed at 30 and again at 31, then the shoes and the pen are deposited. What does each pickup answer, where do the shoes and the pen go, and why can't 1002 open the pen?

Depot.pickup looks the code up, and releases the ticket it finds. Its second check, whether the parcel waited too long, is step 7's.

{{code: Depot.pickup}}

release undoes the stay in one place. The compartment lets go of its ticket, `held` drops the name, and CodeBook's revoke ends the code.

{{code: Depot.release}}

{{code: CodeBook.revoke}}

Locker answers the parcel's name, or the empty string.

{{code: Locker.pickup}}

Now a fact holds after every call. Each ticket in `held` has one compartment pointing at it and one working code, and no other ticket has either. That is an **invariant**: a fact that holds after every call, whatever the calls were. Every way a parcel leaves goes through release, so it stays true.

First, pickup(1002, 30) gives mug. Then pickup(1002, 31) gives the empty string, as do where_is(1002) and pickup(9999, 31). One small compartment is free.

Then deposit(shoes, medium, 35) gives 1005, into M-2. deposit(pen, small, 40) gives 1006, into S-2, and where_is(1006) answers S-2. In a side run that adds pickup(1002, 41) next, it answers the empty string: the pen opens only with 1006.

{{figure: mug-leaves}}

| Option | Verdict |
|---|---|
| Free the compartment and drop the name, but keep the code | Breaks: in a Java side run the second pickup(1002, 31) gives the mug again; in Python it raises KeyError |
| Undo each part where it is needed, in pickup and in every later method | Works at a cost: the same answers today, but each new way out must repeat three lines and miss none |
| One release that clears the compartment, `held` and the code together | Our pick |

Marking the ticket picked up but keeping it in `held` breaks: a parcel picked up may come back. In a side run, Locker(1, 0, 0) takes a, gives it back, then refuses deposit(a, small, 2), where the reference answers 1002.

{{figure: map@pickup}}

The cost: three things change on every pickup, one compartment, one name and one code, and any later way out must use the same release. Next, the book has sat in S-1 since time 0, and nothing limits a wait.

## Step 7: Work out on each call whether a parcel waited too long {#hold}

Now a hold limit of 60 minutes is set. Ana comes for the book at 61, and the lamp's recipient at 75. The book must not open; the lamp must.

> Think first: In the locker are the book (S-1, since 0, code 1001), the tea (M-1, 10, 1003) and the lamp (L-1, 15, 1004). The shoes (M-2, 35, 1005) and the pen (S-2, 40, 1006) are in too. set_hold(60) comes now. Does pickup(1001, 61) open the book, and pickup(1004, 75) the lamp?

Depot keeps one hold limit, 0 until set_hold gives 1 or more. 0 means no limit, and a hold below 1 changes nothing.

{{code: Depot.setHold}}

A parcel is unclaimed (the code calls it expired) when the time now minus its deposit time is more than the hold limit. Depot.expired says so.

{{code: Depot.expired}}

Nothing is stored as unclaimed. Each call works it out from the time it carries, the ticket's deposit time and the hold in force now. That is **lazy expiry**: deciding a thing has run out when it is next looked at, not with a timer.

Step 6's Depot.pickup asks expired before it releases, so it refuses an unclaimed parcel and changes nothing.

The hold was set after both parcels came, and it applies to them. So pickup(1001, 61) gives the empty string: 61 minus 0 is 61, more than 60. But pickup(1004, 75) gives lamp: 75 minus 15 is 60, not more.

{{figure: two-pickups}}

An unclaimed parcel stays in its compartment, and in `held`, until Kai collects it. So where_is(1001) still answers S-1, deposit(book, small, 62) is refused, and no small compartment is free.

| Option | Verdict |
|---|---|
| Copy the hold onto each ticket at its deposit | Breaks: in a side run every parcel came while there was no hold, so the book opens at 61 |
| Unclaimed once the wait reaches the hold | Breaks: in a side run the lamp, waiting exactly 60, is refused at 75 |
| Clear an unclaimed parcel out when someone tries its code | Breaks: in a side run S-1 is freed at 61, and deposit(book, small, 62) gives 1007 where it must be refused |
| Work it out on each call from the deposit time and the hold now | Our pick |

A timer breaks: there is no clock, and the same calls must give the same answers. A flag on the ticket breaks too, since only a call can set it. In a side run pickup(1001, 61) sets it, and after set_hold(100), pickup(1001, 63) still refuses the book.

{{figure: map@hold}}

The cost: an unclaimed parcel fills its compartment until collected. A pickup answers the empty string for "unclaimed" and "no such code" alike.

The locker trusts the time it is given; it never checks that at is correct. Next, Kai comes to clear them out.

## Step 8: Collect the unclaimed in deposit order, then release them {#collect}

Kai calls collect_expired(80). The book and the tea must come out, book first, with S-1 and M-1 freed and their codes ended.

> Think first: At 80, the book (0), the tea (10), the shoes (35) and the pen (40) are in (the lamp left at 75), and the hold is 60. What does collect_expired answer, in what order, and what is freed?

`held` is kept in the order names were added, as a Python dict and a Java LinkedHashMap both are. So walking it gives deposit order. collect walks `held` once, gathers every unclaimed ticket, then releases each with pickup's release and answers their names.

{{code: Depot.collectExpired}}

It gathers first because releasing drops a name from `held`, and a map must not change while it is walked. With no hold set, or nobody unclaimed, it answers an empty list. Locker passes the call on.

The book has waited 80 and the tea 70, both more than 60. The shoes have waited 45 and the pen 40, so they stay. collect_expired(80) gives book, then tea.

Then one of each size is free. pickup(1001, 81) gives the empty string, and where_is(1003) too: both codes ended.

{{figure: courier-round}}

| Option | Verdict |
|---|---|
| Release each parcel as the walk finds it | Breaks: in a side run Python raises RuntimeError at collect_expired(80), and Java throws ConcurrentModificationException |
| Walk the compartments in list order | Breaks: in a side run with one small and one medium, a medium parcel deposited at 0 and a small one at 1 come out small first |
| Gather from `held` in its order, then release each | Our pick |

Sorting by deposit time works at a cost: the same order, since calls come in time order, but a sort the map already gives. Keeping the codes breaks: where_is(1003) then answers M-1, which is now free.

{{figure: map@collect}}

The cost: each collect looks at every parcel in `held`, a few hundred at most. Next, Ben loses his code. Nothing can replace one.

## Step 9: Give a lost code's ticket the next code {#reissue}

Ben lost 1005. At 90 he calls reissue(1005, 90) for a new one. 1005 must stop working, the shoes must stay in M-2, and they must still count as having come at 35.

> Think first: The shoes are in M-2 since 35 with 1005, the pen in S-2 since 40 with 1006, the hold is 60 and the counter is at 1007. Ben gets a new code at 90 and types it at 96. What is it, does 1005 still open, and do the shoes open at 96?

Depot.reissue looks the code up, and refuses an unknown or unclaimed one. Then CodeBook ends the old code and issues the next number on the same ticket.

{{code: Depot.reissue}}

{{code: Locker.reissue}}

The ticket keeps its compartment, its deposit time and its place in `held`. Here step 5's indirection pays: a new code touches no compartment, nothing in `held` and no deposit time.

It reuses CodeBook's revoke and issue as they are, and Depot and Locker each gain one method. The new code comes from the one counter, the next after the pen's.

Then reissue(1005, 90) gives 1007. After it, pickup(1005, 91) gives the empty string, and where_is(1007) answers M-2. At 96, pickup(1007, 96) gives the empty string: 96 minus 35 is 61, more than 60.

A second reissue(1007, 96) is refused too, though where_is(1007) still says M-2. Then collect_expired(101) gives shoes, then pen: the shoes came first, though their code is newer. Then two medium compartments are free, and 1007 is gone.

{{figure: lost-code}}

| Option | Verdict |
|---|---|
| Start the wait again from the new code | Breaks: in a side run pickup(1007, 96) gives the shoes, 61 minutes after they came |
| Add the new code and leave the old one working | Breaks: in a side run pickup(1005, 91) gives the shoes |
| Give new codes from a counter of their own | Breaks: in a side run Ben gets 5001, where the next number in the one counter is 1007 |
| End the old code and issue the next on the same ticket | Our pick |

A new ticket for the new code works at a cost. It gives the same answers if it copies the deposit time and takes the old one's place in `held` and in M-2. Put it at the end of `held`, and collect_expired(101) gives pen, then shoes.

Sorting the collect by code breaks the same way. Giving an unclaimed parcel a new code breaks too: in a side run reissue(1007, 96) gives 1008, using a number, and where_is(1007) goes blank. 1008 opens nothing, since pickup checks unclaimed itself.

{{figure: map@reissue}}

The cost: each new code uses a number, and nothing limits how many a person may ask for. This is the final design.

## The final design {#final}

{{figure: map}}

Locker passes each call on and turns a missing result (None or null) into the empty string. Depot owns the stays in `held`, runs every check, and ends every stay in release.

Pool owns the compartments in the order they are tried, and holds the fit rule's walk. CodeBook owns the counter and which code opens which ticket. A Ticket is one stay, and a Compartment one place.

Here are Ben's shoes going in at time 35, through all of it.

{{figure: deposit-flow}}

And Kai's collect at 80.

{{figure: collect-flow}}

## In the interview {#interview}

Talk the design through, and write the methods that carry a rule. One way to use 45 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: the calls, the sizes, the codes, what is refused |
| 10 | Steps 1 to 3: compartments, tickets and the fit rule |
| 10 | Steps 4 to 6: the checks, codes and pickup |
| 10 | Steps 7 and 8: the hold and the collect |
| 5 | Step 9: a new code |
| 5 | A twist, or two couriers at once |

Say early that a refused call answers the empty string or 0 and changes nothing, and that every way out goes through one release. Write Pool.find_free, Depot.deposit, Depot.collect_expired and Depot.reissue in full.

If time runs short, speak where_is, but keep the deposit time on the ticket and the strict "more than" in the hold.

What mid, senior and staff each show:

{{levels}}

## Recap {#recap}

We let one afternoon's calls break each design.

1. Counting free compartments: one list of every compartment, smallest size first, behind a thin front.
2. The book and the mug: one ticket for each stay, pointed to by the compartment and by a map of names.
3. The tea with the small ones taken: first fit over that list.
4. The book again, a nameless parcel, a huge vase: every check before anything changes.
5. Codes: one counter, used only once a ticket is made, and a map from code to ticket.
6. The mug picked up: one release that clears the compartment, the name and the code.
7. Ana's book unclaimed: the wait worked out on each call from the deposit time and the hold now.
8. Kai's round: gather from `held` in deposit order, then release each.
9. Ben's lost code: the next number on the same ticket, keeping its wait.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

The first four are changes an interviewer may ask for, and none is free.

### An extra large size {#new-size}

"A new extra large size arrives, above large. What changes?"

{{figure: twist-size}}

One more entry goes at the end of the list of sizes. The fit rule compares places in that list, so Compartment.fits and Pool.find_free don't change. But Pool, Depot and Locker each take one more size argument, and Java's Pool a line with its letter.

In a side run with xlarge, all the reference's 41 tests still pass, and Locker(2, 2, 1, 1) puts the rug in X-1. We didn't run it in Java. Python builds the letter from the size's first character, while Java writes it, so in Python two sizes starting with the same letter would clash.

### Opening with a phone as well as a code {#other-opens}

"Recipients should also be able to open a compartment by scanning a QR code or tapping a phone. How do you add that?"

{{figure: twist-open}}

The reference has no seam for it: Depot calls CodeBook's lookup itself. Add an interface, a list of methods a class promises to have, whose one method takes what was shown and answers a ticket or nothing.

CodeBook is one class behind it, and the phone check another; Depot asks the right one. Locker.pickup(code, at) must also take what was shown. Release and what follows stay the same. reissue and where_is are about codes, so they stay on CodeBook.

### Sending unclaimed parcels to a return compartment {#return-box}

"Unclaimed parcels should go back to the courier's own return compartment, not just come out. What changes?"

{{figure: twist-return}}

collect gains a second outcome: move the ticket to a return compartment instead of releasing it. Which parcels are unclaimed is still decided by Depot.expired. The moved ticket leaves `held`, so a second collect skips it.

Pool keeps return compartments apart, so find_free never gives one out. Ask whether the parcel keeps its code there.

### A second locker bank in another town {#two-banks}

"The shop adds a second locker bank in another town. How does one system cover both?"

{{figure: twist-banks}}

The banks share nothing, so they are two Depots in a map by bank name. Either one CodeBook serves both, so codes never repeat, or each bank counts alone. Either way the code must say its bank, so the call goes to the right Depot.

### A small parcel in a large compartment, and a faster search {#choosing}

In a side run, Locker(1, 0, 1) takes two small parcels, a and b, and b goes into L-1. Then a is picked up, so S-1 is free. A large parcel deposited next is refused, though b would fit in S-1.

We don't move b. where_is promised L-1, a parcel can't move itself, and first fit is decided at the deposit. Moving parcels is a courier's job and a new call, so ask whether it is wanted.

deposit and free_compartments walk every compartment: with a few hundred, a few hundred checks a call, which is fine. With many thousands, keep a heap or sorted set of free compartments for each size, lowest number first. deposit tries the sizes in order and takes the first, and free_compartments is its size. The cost: deposit and release must keep those sets in step.

### Two couriers at once {#two-couriers}

Suppose two deposits arrive on two threads, two lines of work running at the same time. A side run starts after the book's deposit, and plays the mug's and the tea's deposits at time 5 by hand, in this order.

{{figure: race}}

Both walks find S-2 free before either puts a ticket in it. Both get codes, 1002 and 1003, and where_is says S-2 for both. The mug's pickup then frees S-2 with the tea still inside.

The walk and the taking must be one atomic step: one no other call can break into. So take a lock. Every parcel lives in one Depot, so one lock there covers it, kept from the checks to the code.

Every Depot method the Locker calls takes it, ticket_for and set_hold too, so no read sees a half-made ticket. Java's synchronized holds the object's lock for the whole method; Python's with block does the same.

```java
synchronized Ticket deposit(String parcel, String size, long at) {
    // the same body as before
}
```

```python
def deposit(self, parcel, size, at):
    with self.lock:  # threading.Lock(), made in __init__
        ...  # the same body as before
```

No locked method of Depot calls another, so the lock is never taken twice. The tests make one call at a time, so the reference leaves it out.

{{figure: race-lock}}

With the lock, the tea's deposit waits, then finds M-1.

### In a machine coding round {#coding-round}

A machine coding round is an interview format where you write working code that runs against tests. Write a file for each class: Compartment, Ticket, Pool, CodeBook, Depot and Locker. Python keeps Compartment and Ticket in `models.py`.

{{timeplan}}

Get the compartments, deposit and pickup right first, with the checks; then the hold and collect, and a new code last. Keep time for a demo that prints the afternoon's calls. The reviewer asks where the fit rule lives and what a new code touches.

### In an implementation round {#stage-by-stage}

An implementation round is an interview format where the work comes in three parts, each tested before the next.

**Deposit and pickup** is steps 1 to 6. These tests catch people: a medium parcel wrongly put in a small compartment, a large one with only medium free, and a refused deposit's number. **Unclaimed parcels** is steps 7 and 8: a pickup exactly at the hold, and a hold set after a deposit. **Replacement codes** is step 9: a new code's wait.

No test has an empty name while room is free, a small parcel two sizes up, or a small parcel arriving with S-1 taken and S-2 and M-1 free. None collects two parcels after a new code, or sets a longer hold after a pickup refused as unclaimed. Check those yourself.
