## The question {#question}

Design the classes behind one cash machine, an ATM. A customer puts a card in, types a PIN, looks at the balance, takes notes out or pays notes in, and gets the card back.

{{figure: visit}}

We'll follow Priya. Her card is 1111, her PIN is 1234, and she has 300 in her account. {{fig:visit}} shows the notes the machine has been loaded with.

She takes out 120. Later she'll send money to Omar, whose card is 2222.

Here's one puzzle to keep in mind. After her 120, Priya has 180 left, and the machine holds one 50 and three 20s. She asks for 60 more.

{{figure: puzzle}}

Her account has enough, and so does the machine. Three of its notes would even make it exactly. What does our machine answer, and what has changed once it has? Steps 7 and 8 tell us.

## What we're building {#scope}

Ask before you draw a class. These answers decide most of the design.

| You ask | They say |
|---|---|
| How do cards and accounts get in, and what is money counted in? | The bank adds a card with a four-digit PIN and an opening balance. One card, one account. Money is whole dollars. |
| What if a customer presses things out of turn? | The call is refused and nothing changes. Nothing throws. A refusal is false, -1 for a balance, or an empty list of notes. |
| How many wrong PINs are allowed? | Three in a row for one card, and the machine keeps it. Taking the card out doesn't start the count again. The right PIN does. |
| Does the visit end after one withdrawal? | No. The customer carries on until the card comes out. |
| Which notes does the machine hold? | Whatever it's loaded with. A value it has never seen can arrive tomorrow. |
| How does it choose the notes to pay? | Largest value first, as many as fit. If that can't make the exact amount it refuses, even if another mix could. |
| What happens to notes a customer pays in? | They join the machine's notes, and can be paid out again. |
| Will there be more kinds of transaction? | Yes. Expect one soon. |

So we build four things.

- The machine takes a card and a PIN, and gives the card back.
- After the right PIN, and only then, it shows the balance, pays notes out and takes notes in.
- It keeps a card after three wrong PINs in a row.
- A new kind of transaction, or a new note value, can arrive without changing how the others work.

Two promises sit above the rest. An account never goes below zero, and the machine never pays a note it doesn't have. And a refused call changes nothing: not a note, not a dollar.

We leave out screens, receipts, coins and other currencies. Changing a PIN is out too, and so is a new card for someone whose card was kept. Two machines at once, and a bank far away, wait for Go deeper.

## Step 1: Walk one visit that goes right {#good-visit}

Priya puts her card in, and nothing happens. All the card gives us is a number, 1111, and no code of ours knows whose money it leads to.

> Think first: When Priya's card comes out, what must still be remembered, and where does it live?

Start with the visit that goes right: card in, PIN, balance, cash, card out. Then ask what has to be remembered for it to work.

It's tempting to draw a Card class with the PIN and the balance on it. But the card leaves in Priya's pocket. Her balance must still be there tomorrow, and someone may pay her in the meantime.

{{figure: remembered}}

So the facts live in a record on the bank's side. Call it Account: the card number, the PIN to compare, and the balance. The card itself stays what it is, a number.

A second class, Bank, keeps the accounts and finds one by its card number. It also refuses a bad new card: an empty or used number, a PIN that isn't four digits, or a balance below zero.

{{code: Bank.addCard}}

The third class is ATM, the one that callers use. When a card goes in, it asks the bank for the account. It holds on to that account until the card comes out.

There's no Customer class here, no Screen and no Keypad. Ask what one would do, and there's no answer.

Balances are whole dollars in a whole-number type. A fractional type such as `double` rounds some sums, and then cents go missing.

Three small classes are cheap. One shortcut to say aloud: the PIN sits in the record as plain text. That's fine for a model. A real bank keeps only a scrambled form that can't be turned back, and checks the PIN on its own side.

This works as long as the calls come in that order. Nothing stops Priya from pressing Balance first.

## Step 2: Remember how far the visit has got {#how-far}

Priya's card is in, and she hasn't typed her PIN. She presses Balance, and our code says 300. Anyone who found her card would see the same.

> Think first: Between two calls, what can the machine be doing? Name every possibility.

The visit has got somewhere, and no code says where. Between two calls, the machine is in one of three **states**. A state is a name for the moment it's at.

- **Idle**: no card is in.
- **Awaiting-pin**: a card is in, and the right PIN isn't.
- **Ready**: the right PIN is in.

Only three things move it on, as {{fig:states}} shows: a card going in, the right PIN, and the card coming out.

{{figure: states@moves}}

This is a **state machine**: something always in exactly one of a few named states, with a fixed list of moves between them.

Two yes-or-no flags would nearly do: "card in" and "PIN right". But two flags make four pairs, and "no card, PIN right" means nothing. Forget to clear one flag when a card comes out, and the next customer is already past the PIN.

So give the visit a home, a class called Session. It holds the state as one word, and the account of the card that's in. There's one Session for the machine, used again by every customer. ATM hands it each card action.

Now Balance can look at the state first. Here's Priya's visit again.

| Call | Returns | State after |
|---|---|---|
| card 1111 in | true | awaiting-pin |
| balance | -1 | awaiting-pin |
| PIN 1243 | false | awaiting-pin |
| PIN 1234 | true | ready |
| balance | 300 | ready |
| card out | true | idle |

It costs one class, and it leaves a duty. Every method must ask "which state are we in?" for itself, and one of them will ask it badly.

## Step 3: Give each state its own answers {#own-answers}

Priya is ready, and leans on the PIN keys by mistake: 1243. In our first try, that sends her back to awaiting-pin in the middle of her visit.

The fault is one missing check. That enter-PIN method asks only whether a card is in, so it compares the PIN and calls it wrong.

> Think first: Three actions, three states. How would you write those nine answers so that none can be left out?

Three card actions in three states make nine answers. We had spread them over ifs in three methods, and nothing showed that one was missing. {{fig:grid}} draws all nine.

{{figure: grid}}

A method is one row, cut up by ifs. A state is one whole column: everything the machine does at that moment. Read the column for Ready and you know all of it: no to a card, no to a PIN, and it gives the card back.

| Option | Verdict |
|---|---|
| One word for the state, and a switch in each method | Works at a cost: fair for three states that never change, but a fourth changes every method |
| A class for each state, with an answer for each action | Our pick |

> Know first: An interface is a type that names the methods a class must have, and says nothing of how they work. Code that holds one can call those methods without knowing which class is behind them.

So make each column a class: Idle, AwaitingPin and Ready. In Java they share an interface, SessionState, and a class that leaves an answer out doesn't compile. Python has no such check here, so a missing answer shows only when it's called.

{{code: Ready}}

The last method, `ready`, answers yes in this class and no in the other two. Step 5 uses it. Balance isn't a card action, so it stays out of these classes. It still checks the state for itself, until step 5.

Session holds one of these objects and passes each card action to it, with no ifs of its own. A state that moves the visit on calls `moveTo` on Session, which swaps in the next state and the account that goes with it.

This is the **state pattern**: a class for each state, each with its own answer to the same calls.

The price is four small types where one word would do, and most of the answers are a plain "no".

Every PIN now gets the right answer for its moment. But nobody counts the wrong ones, so a stranger with a card can guess all day.

## Step 4: Count wrong PINs on the account {#three-tries}

Earlier that day, someone found Omar's card. They tried 0000 and 0001, took the card out, put it back, and had three fresh tries.

We had added a count, and it lived in Session. Each visit started it at zero.

> Think first: Two wrong PINs, card out, card back in, one more wrong PIN. What should happen, and where must the count live?

Ask how long a fact must live, then put it on the thing that lives that long. A visit ends when the card comes out, and the count must not.

{{figure: tries}}

Could Session keep the count and just not clear it? The machine has one Session for everybody, so Priya would pay for the wrong tries on Omar's card. The count belongs to one card, and each card has one account. So it goes there.

The account checks its own PIN. The right one sets the count back to zero. A wrong one adds one, and the third in a row marks the card as kept. The machine holds on to a kept card and never gives it back.

{{code: Account.checkPin}}

AwaitingPin asks the account, then reacts. The right PIN moves to Ready. A kept card moves to Idle. Any other wrong PIN changes no state.

{{code: AwaitingPin.enterPin}}

And Idle refuses a card that the bank doesn't know, or that has been kept.

{{code: Idle.insertCard}}

That adds one move to the drawing of the states.

{{figure: states}}

Only AwaitingPin ever asks the account. So when a ready Priya leans on the PIN keys, nothing is counted. The classes from step 3 did that for us.

The rule has a price. Anyone holding Omar's card can lock him out with three guesses, and only the bank can undo it.

The card actions are now safe. But the PIN is there to guard the money, and nothing makes the next money call check it.

## Step 5: Put one gate in front of the money {#one-gate}

Balance checks the state, because we remembered to write that check. Withdraw comes next, then deposit, and each would have to remember it too. Leave it out of withdraw, and a stranger could put a card in, skip the PIN and ask for 120. The machine would pay.

> Think first: Balance, withdraw and deposit all need a right PIN. How do you write that check so the next one needn't remember it?

A check that must be copied will one day be left out. So the question is how to write it once.

| Option | Verdict |
|---|---|
| The same check at the top of each money method | Works at a cost: right until someone forgets it, and then the mistake pays out cash |
| Withdraw, deposit and balance as methods of every state | Works at a cost: safe, but each new transaction changes all three states, two of them only to say no |
| One gate that runs a transaction object | Our pick |

The gate is one method on Session, called `run`. If the state says it's ready, run the transaction on the account of the card that's in. If not, give back that call's own refusal, since -1 suits a balance and an empty list suits notes.

{{code: Session.run}}

{{figure: gate}}

For `run` to take any of them, each thing a customer can do becomes an object with one method, `execute`. It gets the account and the machine's cash, which Balance doesn't need and the next ones will. In Java the shared type is `Transaction<R>`, where R stands for the kind of answer: a number, true or false, or a list of notes.

The first one is the smallest.

{{code: BalanceInquiry}}

ATM makes the object, and says what a refusal looks like.

{{code: ATM.balance}}

Now the check is written in one place, and nothing that goes through `run` can start before the PIN.

That holds as long as the account is reached only through `run`, and our code doesn't force it. Other classes can still read `account` from Session, as AwaitingPin does. The stricter version keeps that field private to Session, and passes the account to AwaitingPin with each PIN.

The cost is a class for each kind of request, even one as small as reading a number.

Priya can read her 300. But she came for cash, and the machine doesn't know what it holds.

## Step 6: Count the notes, not the dollars {#note-counts}

We store the machine's cash as one number, 230. Priya could ask for 200, and that number says yes. But the machine holds one 100, one 50 and four 20s, and no mix of those makes 200.

> Think first: What must the machine remember about its cash, so that a new kind of note needs no new code?

The machine pays in notes, so it must remember notes.

{{figure: box}}

A new class, CashBox, keeps a map. A map is a table that finds one thing by another. Here it finds a count by a note's value: 100 to 1, 50 to 1, 20 to 4.

{{code: CashBox.load}}

With a field for each note, the first 200 would need a new field, and a change to every method that names the others. In the map, a value is only a key. The day the bank loads 200s there's one more key, and no code changes.

The total isn't stored. It's worked out when someone asks, each value times its count, added up. So it can't disagree with the notes.

The box knows nothing of accounts or PINs. Staff can load it in any state, with a card in or not.

There's a risk in taking any value above zero as a note. A typing slip loads a 2 where a 20 was meant. A real machine would check a list.

The box knows what it holds. It can't yet say which notes to hand over.

## Step 7: Choose notes from the largest down {#which-notes}

Priya asks for 120. The box must come up with exact notes, and starting from the small ones fails: four 20s are 80, and the 40 left can't be made from a 50 or a 100.

> Think first: Pay 120 from one 100, one 50 and four 20s. Then pay 60 from one 50 and three 20s. What does your rule do each time?

Go from the largest value down. At each value, take as many notes as fit in what's left to pay, and no more than the box has. Then move to the next.

{{figure: pick}}

If nothing is left to pay after the smallest value, those notes are the plan. If something is left, there's no plan.

{{code: CashBox.plan}}

The method only reads. It returns the plan, or nothing at all, and the box is as it was.

Now the puzzle. Ask the same rule for 60, from one 50 and three 20s.

{{figure: sixty}}

It takes the 50 first. That leaves 10 to find, and no note is that small. It never goes back to try without the 50. Taking the best-looking piece at each turn, and never going back, is a **greedy algorithm**. It's quick, and it can miss.

| Option | Verdict |
|---|---|
| Smallest value first | Breaks: it refuses Priya's 120, and when it does pay, it empties the small notes |
| Try every mix until one fits | Works at a cost: it pays the 60, but it's a search, and you must also say which mix wins |
| Largest value first, as many as fit | Our pick |

We were told to refuse when largest first can't make it. So say aloud that this is a rule we chose, not a law of notes. The customer sees a refusal, and may try another amount. *Pay whenever some mix of notes works*, in Go deeper, builds the search.

We know which notes to pay, or that we can't. Priya still needs an answer, and her account has to be right afterwards.

## Step 8: Plan it all before moving anything {#nothing-half-done}

Priya asks for 60. Our first try pays each note out as it counts. The 50 is in her hand when the machine finds it can't make the rest. It says "refused", and a 50 is gone from the box.

{{figure: halves}}

> Think first: Priya is refused 60. What may have changed by then, and how does the order of your steps make sure?

You could take the money off first, and put it back if the notes don't work out. That's right only if the repair always runs. Anything that stops between the two leaves her short.

Split the work in two instead: everything that can say no, then everything that changes something.

{{figure: order}}

First ask the account: is the amount above zero, and no more than the balance?

{{code: Account.canPay}}

Then ask the box for a plan. If either says no, stop. The answer is an empty list, and nothing has moved.

Checking the machine's total wouldn't be enough. It covers her 60, and the notes still can't make it. Only a plan knows.

With both answers in hand, take the planned notes out of the box, and take the amount off the balance. Taking money off an account is called a debit. Neither can refuse any more, since both were checked.

{{code: CashBox.take}}

All of this is one more transaction behind the gate.

{{code: Withdrawal}}

That finishes the puzzle. The machine refuses the 60, Priya still has 180, and no note has moved.

The cost is going over the notes twice, once to plan and once to take. And the promise holds for one machine, in memory, one call at a time. If the program stops, everything is gone. A second machine, or a bank that can't be reached, needs more.

Priya still wants her 60. The box is one 10 short, and she has a 10 in her pocket.

## Step 9: Let a deposit feed the next withdrawal {#pay-in}

Priya pays in her 10. Our first try adds it to her balance and does nothing else. She asks for 60 again and is refused again, because the box doesn't know it has the note.

> Think first: Priya pays in one 10 and asks for 60 again. What does she get, and what had to change for that?

A deposit changes the same two things as a withdrawal, the other way round. The notes join the box, and their value joins the account.

The rule from step 8 holds here too: whatever can refuse goes first. The box refuses a value or a count that isn't above zero. So load the box, and add to the account only if it said yes.

{{code: Deposit}}

If we added to the account first, a count of -1 would take money off it before the box said no.

{{figure: ten}}

The 10 is a new key in the box, so the next plan sees it without being told. The 50 goes first again, no 20 fits, and this time the 10 does.

That took one new class, and one more call on ATM. Session, its states and Withdrawal stayed as they were.

We were told these notes can be paid out again, so ours trusts them. Many real machines keep them apart until someone has checked them.

The machine now does everything we were first asked for.

## Step 10: Send money to another card {#send-money}

The bank adds a button: send money to another card. Priya owes Omar 30, and no code of ours can touch an account whose card isn't in the machine.

> Think first: Priya sends 30 to Omar, whose card the machine kept this morning. Does it arrive, and which classes did you have to change to build it?

Every transaction so far used one account, the one that's in. This one needs two. So ATM asks the bank for the other account by its card number, and gives it to a new transaction, Transfer.

{{code: ATM.transfer}}

Transfer checks first, like the others. The other account must exist, and must not be this one. The amount must be above zero and affordable. Then the money leaves one account and joins the other.

{{code: Transfer}}

{{figure: send}}

No notes move. That's why it can't be built as a withdrawal and a deposit: 30 can't even be made from three 20s, so it would be refused for no reason.

Does it arrive, with Omar's card kept? Yes. Keeping a card stops the card, not the account. Omar has 80 now, though he can't use that card here again.

What is refused changes nothing. Card 3333 isn't known, her own card isn't another one, and 200 is more than she has. Each gives false.

{{figure: twist-transfer}}

{{fig:twist-transfer}} is what to say when you're asked what changed. One class is new, and ATM gains one method, since ATM is the list of buttons. The gate covered it from the first day, because it goes through `run` like the rest.

An action made into an object, and run by something that doesn't know which one it has, is the **command pattern**. Say the name now. With four of them, it's earned.

That was the last thing we were asked for.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Callers talk to ATM, which holds three parts. Bank keeps the accounts, and CashBox keeps the notes. Session keeps the visit: the state, and the account of the card that's in.

A state answers the card actions. A transaction does one thing with the money, and only Session runs one.

Here's Priya's 120 through all of it. The tested code has no lock, since it takes one call at a time.

{{figure: take-120}}

1. ATM makes a Withdrawal for 120 and hands it to Session, with the cash box.
2. Session asks its state. It's Ready, so the gate is open.
3. Session runs the withdrawal on Priya's account.
4. The account has 300, so it can pay.
5. The box plans one 100 and one 20. Nothing has moved yet.
6. The box takes those two notes out, and holds 110.
7. The account drops to 180.
8. The notes go back to Priya. The state is still Ready.

And here's her whole visit, one row a call. Say it aloud in an interview: a trace is a test you can run with a pen.

{{figure: whole-visit}}

Slow down at two rows: the PIN typed while she's ready, and the first 60. Neither changes anything.

Each class has its own reason to change. A new moment in a visit is a new state. A new button is a new transaction, and one method in ATM. A new way to choose notes changes CashBox.

## In the interview {#interview}

Talk the design through, and write only the methods that carry a rule. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what a refusal looks like, how PINs are counted, how notes are chosen |
| 10 | Steps 1 to 3: the account, the three states, their answers |
| 7 | Steps 4 and 5: the count of wrong PINs, the gate |
| 10 | Steps 6 to 8: the notes, the plan, nothing half done |
| 4 | Step 9: a deposit, and the visit by hand |
| 5 | Step 10: a new kind of transaction |
| 4 | One more change, or two machines at once |

Say early why there's an Account and no Card. Write the note plan and the withdrawal in full, since those are the two that people get wrong. Write one state, and describe the other two.

If time runs short, speak the transfer instead of writing it. But keep the trace, with the refused 60 in it.

Then expect a push or two. The usual ones are paying whenever any mix works, a limit for each day, a machine with no notes, and a bank that can't be reached. Go deeper answers each.

Take the machine with no notes slowly. The quick answer, a new state, is only half of it.

One more has a short answer: a customer who walks away with the card in. Pass the time in as an argument, never read a clock, and after a set wait take the same way out as eject.

What each level should show:

{{levels}}

## Recap {#recap}

We started with a visit that goes right, and broke it one call at a time.

1. A card that's only a number: an account at the bank.
2. A balance shown before the PIN: three named states.
3. A PIN typed when nobody asked: a class for each state.
4. A stranger who starts the count again: the count, on the account.
5. A check that the next method could forget: one gate.
6. A total that says yes to 200: a count for each note.
7. Exact notes for 120: from the largest down.
8. A 50 handed out before a refusal: plan first, then move.
9. A 10 the box never saw: load the box, then the account.
10. A second account: a new transaction, through the same gate.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

The first four are changes an interviewer may ask for. Name the classes that change, and the ones that don't, before any detail.

### Pay whenever some mix of notes works {#every-mix}

"The machine holds one 50 and three 20s, and it refuses 60. Make it pay whenever some mix adds up."

{{figure: twist-any-mix}}

Only the planning changes. Take it out of CashBox and put it in a class of its own, so rules can be swapped. The box hands that class the notes and the amount.

Withdrawal still asks the box for a plan, and still gets a list or nothing. So the states, the accounts and the promise of step 8 stay as they are.

The new rule is a search over how many of each note to use. Build up every amount the notes can make, one value at a time, and keep the best mix for each. For 60 it finds three 20s.

Now say which mix is best. "Fewest notes" is the usual answer, and it changes amounts that were paid before. From one 50, two 40s and three 10s, largest first pays 80 with four notes. The search pays the two 40s. Whichever mix wins, the plan must still list the notes largest first.

To keep the old answers, search only when largest first finds nothing. The work grows with the amount and the number of notes, so put a limit on one withdrawal.

### A limit on what one card takes in a day {#day-limit}

"The bank adds a limit on how much one card may take out in a day. Where does that go?"

{{figure: twist-daily-limit}}

Ask how long the fact must live, as in step 4. A total on Session would go back to zero each time the card came out. So Account keeps two more facts: the last day money was taken out, and how much was taken that day. On a new day, the total counts as zero.

Withdrawal asks about the limit beside the balance check, before it plans. It adds to the day's total only once the notes are paid, so a refusal doesn't use up the limit.

The day comes in as an argument of `withdraw`, never from a clock, so a test can cover two days in two lines. The states and CashBox don't change. Ask whether sending money counts towards the limit too.

### A machine with no notes left {#no-notes}

"When the machine has no notes left, it should refuse cards until it's loaded again. What changes?"

{{figure: twist-out-of-service}}

The quick answer is a fourth state, OutOfService, which says no to every card action. That's only half the answer, since nothing would ever move the machine into it.

A visit has three ways out today: eject while the PIN is awaited, eject when ready, and the third wrong PIN. Each one goes to Idle by itself. If you change only Idle, an empty machine still takes the next card.

So Session gets one method that decides where to rest. It looks at the box: no notes means OutOfService, any notes means Idle. All three ways out call it, and Session has to be given the box so that it can look. Loading notes calls it too, when the machine is out of service, and that's what wakes it.

A customer who is already in may finish, and may even pay notes in. Session looks at the box only when the visit ends.

And a new machine holds no notes, so it would now start out of service. Every test of the first part puts a card into an empty machine, so each would have to load notes first. The transactions, Account and Bank stay as they are.

### A bank at the far end of a network {#far-bank}

"The accounts now live at the bank, over a network that can fail after the notes are counted but before they come out. What do you do?"

{{figure: twist-bank-link}}

The notes are in one place now and the money in another. So ask the bank to hold the money first. A hold sets 60 aside: Priya can't spend it, and the bank hasn't taken it yet.

{{figure: hold}}

1. Plan the notes. If there's no plan, stop, and the bank never hears of it.
2. Ask the bank to hold 60. The request carries an id of its own, here r-71.
3. The bank says the money is held.
4. Write "paying out" to the machine's disk, before any note moves.
5. Pay the notes out. If none come out, release the hold and stop.
6. Write "paid out" to the disk.
7. Ask the bank to confirm r-71, which takes the money. This time no reply comes.
8. Ask again, with the same id.
9. The bank says it's done. The 60 was taken once.

The plan from line 1 still fits at line 5 because the machine handles one call at a time.

Any call to the bank can get no reply. Then we can't tell whether the bank did it, so we ask again. That's only safe if the bank can spot a repeat. The id is there for that. It's an **idempotency key**, an id that makes the same request sent twice count once.

While nothing has been paid, waiting has a limit, say twenty seconds. After that the customer sees "try later", and the machine sends a release for that id until it gets a reply. The bank remembers a released id, so a hold that turns up late is refused.

Once the notes are out, the machine sends the confirm until the bank replies, even if that takes hours. So the hold mustn't run out first, or the notes are gone and the account never pays. The bank keeps a hold until it's confirmed or released, or else accepts a late confirm.

The disk is there in case the machine loses power. When it starts again, a request marked "paid out" is confirmed, and one that never reached "paying out" is released.

One that stopped between those two can't be settled by code. A person counts the notes in the box. A jam after some of the notes came out is settled the same way.

Other calls cross the network too. The other transactions that move money need an id of their own. And a PIN check with no reply isn't a wrong PIN, so it must never count as a try.

### Two machines and one account {#two-machines}

Our tested code takes one call at a time, so it has no lock. Here's what breaks without one.

First the bank has to be shared. Today each ATM makes its own, so hand the same Bank to both. Then Priya, who has 130, takes 40 at one machine while Lena sends her 30 from another.

{{figure: race}}

Each call runs on its own thread, a line of work that goes on at the same time as others. Both read 130, and whoever writes last wins. She ends with 90 or 160, and the right answer is 120.

That's a **race condition**: a result that depends on which of two callers gets there first. Checking the balance and changing it must be one step that nobody can get into.

So give each account a lock, something only one thread can hold while the others wait. Hold it from the check to the change.

{{figure: race-locked}}

A transfer changes two accounts, so it takes two locks. If Priya sends to Omar while Omar sends to Priya, each could hold one and wait for the other for ever. That's a **deadlock**. To prevent it, always lock the lower card number first. Then both go for the same lock.

```java
public Boolean execute(Account account, CashBox cash) {
    if (target == null || target == account) {
        return false;
    }
    boolean mine = account.card.compareTo(target.card) < 0;
    Account first = mine ? account : target;
    Account second = mine ? target : account;
    synchronized (first) {
        synchronized (second) {
            if (!account.canPay(amount)) {
                return false;
            }
            account.debit(amount);
            target.credit(amount);
            return true;
        }
    }
}
```

```python
def execute(self, account, cash):
    if self.target is None or self.target is account:
        return False
    first, second = sorted((account, self.target), key=lambda a: a.card)
    with first.lock, second.lock:  # each Account makes a threading.Lock()
        if not account.can_pay(self.amount):
            return False
        account.debit(self.amount)
        self.target.credit(self.amount)
        return True
```

The other transactions and the PIN check hold the account's lock the same way, the ones that only read too. The box needs its own lock, held from the plan to the take, because staff may load notes while a customer is paying. The list of accounts needs one as well if cards are added while machines run.

### In a machine coding round {#coding-round}

You have 105 minutes, and the code has to run. One file for each job, named after the job. The reviewer opens the file tree before any code.

- The class the callers use: `solution.py`, or `ATM.java`.
- The accounts: `bank.py` and `account.py`, or `Bank.java` and `Account.java`.
- The visit: `session.py` and `states.py`, or `Session.java` with a file for each state.
- The notes: `cash_box.py`, or `CashBox.java`.
- What a customer can do: `transactions.py`, or `Transaction.java` with a file for each kind.

{{timeplan}}

Build the visit first, with the balance as its only transaction. Then add cash, and the new button last. It should take minutes: if a state has to change, the gate is in the wrong place. Leave the search over every mix, and locks, for talk.

Write a small demo that runs Priya's visit and prints each call, what it returned, the state, the balance and the machine's total. The reviewer runs that first.

Then expect these.

- "Why is there no Card class?" Ask what it would do, as step 1 does.
- "Where would I add a new transaction?" Show Transfer, the class step 10 added.
- "What has a refused withdrawal changed?" Nothing. Show the order in step 8.

### In an implementation round {#stage-by-stage}

The work comes in three parts, and each adds to the last without rewriting it. The code in the steps is the finished version, so leave out what a later part adds.

**Card, PIN and balance** is steps 1 to 5. Each call is one look-up or less. These tests catch people:

- wrong tries counted across an eject, and a right PIN in between that clears them
- a PIN typed when idle or ready, which isn't counted
- a PIN of four characters that aren't all digits from 0 to 9

**Cash out and cash in** is steps 6 to 9. A withdrawal does a little work for each kind of note, never for each note. These tests catch people:

- a refused amount that another mix could make, with the balance and the notes unchanged
- a balance taken down to exactly 0
- a note value the machine has never held, loaded or paid in

**Transfers between cards** is step 10. It's one look-up and two sums. These tests catch people:

- a transfer to a kept card, which is paid in
- a transfer to the same card, or to one nobody knows
- a transfer before the PIN
