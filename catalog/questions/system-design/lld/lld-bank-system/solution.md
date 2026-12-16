## The question {#question}

Design a small bank. People open accounts, put money in, take it out, and send it to each other. Savings earn interest and checking accounts pay a fee, once for each period. No withdrawal may take an account lower than it's allowed to go.

{{figure: month}}

We'll follow one month. Tara has a checking account, A-1, and puts in 5000. All our amounts are cents, so that's 50.00.

Joel has savings, A-2, with 1250 in it. Iris has a checking account, A-3, and leaves it empty.

Tara sends Joel 3000 for dinner, then takes out 2500 for rent. The month ends, and later her card is stolen.

Here's one problem to keep in mind. At the end of the month the bank runs one job, which pays Joel his interest and takes Tara's fee. The job finishes, but its answer is lost on the way back.

{{figure: lost-answer}}

The operator, the person who started the job, sees an error and runs it again. Now Joel would be paid twice and Tara charged twice. What should the bank have remembered? Step 9 answers it.

## What we're building {#scope}

Ask before you draw a class. These answers decide most of the design.

| You ask | They say |
|---|---|
| What unit is money in, and what if a request can't be carried out? | Whole cents, and an amount must be above 0. A refused request changes nothing and says false, or gives an empty word for an open. Nothing throws. |
| How are accounts named, and can one customer have several? | A-1, A-2 and so on, in the order they're opened. A customer can have as many as they like. Accounts are never removed. |
| What kinds of account are there, and how low may each go? | Checking and savings. Savings never goes below 0. Checking may, down to a limit agreed for that account, which starts at 0. |
| When is a transfer refused, and what has changed then? | When either account is missing, when they're the same one, or when the sender couldn't withdraw that much. Nothing has changed. |
| Must we show where the money went? | Yes. Each account lists its changes, oldest first. A refused request leaves no line. |
| What happens at the end of a period? | A period is a month here. Savings earn interest, rounded down to a whole cent. Checking pays a flat fee, or nothing if the fee would break its limit. |
| What if a period is ended twice, or out of order? | Each period number counts once, and asking again does nothing. Any order is allowed. |
| Can two requests arrive at once, or the machine stop halfway? | Design for one request at a time, all in memory. Then be ready to say what breaks. |

So we build five things.

- Accounts can be opened, and take deposits and withdrawals.
- Money moves between two accounts, all of it or none.
- Every change to a balance can be shown.
- Each kind of account has its own rules, and a new kind is easy to add.
- Interest and fees are applied once for each period.

Three promises sit above the rest. A refused request changes nothing at all. No money leaves an account if that would take it below its limit. And ending a period again changes nothing.

We leave out logins, cards and other currencies. Nothing is saved to a disk, so a restart starts empty. Dates and monthly statements wait for Go deeper.

## Step 1: Start with one account {#one-account}

Tara hands the bank 5000 cents, and the bank forgets her at once. Nothing in our code remembers whose money it is, or how much.

> Think first: Bank, customer, account, transaction, statement. Which needs a class first, and what does it remember?

It's tempting to draw a class for each noun. Give one only to a noun that has something to remember or something to do.

{{figure: nouns}}

An account must remember three things: its id, its owner and its balance. So Account is the first class.

A customer has nothing to do yet. An owner is a name on the account, and two accounts with the name Tara are two accounts. The day a customer has an address or a login, Customer becomes a class too.

Could we skip the class, and keep a map from each owner to a balance? One owner may have several accounts, and a second account for Tara would overwrite the first.

The balance is a whole number of cents, a `long` in Java. A floating-point number, the usual type for decimals, can't hold most cent amounts exactly, ten cents included. Each sum would be a hair off, and a bank does many sums.

For now, whoever serves Tara takes her account and changes the number from 0 to 5000.

{{figure: map@one-account}}

That's one small object for each account. The price is that the bank can't say two accounts belong to one person, except by comparing names. And anyone who has the account can change its balance, to any number, with no check.

## Step 2: Let one class move the money {#one-place}

A clerk means to key in a deposit for Tara, and types -4000. Her balance drops by 4000 cents, because the code added what it was given. The phone app checks for that, but the clerk's screen forgot to.

Another deposit names A-9, and there is no A-9.

{{figure: two-doors@each}}

> Think first: The phone app and the clerk's screen both change balances. How do we make sure neither forgets a check?

If every caller can touch a balance, every caller must repeat every check, and one of them will forget. So take the balance out of their hands.

One class owns all the accounts, and each way money moves is one method of it. We call it Ledger. A **ledger** is the book where a bank writes down money that moves; here it's the one class that moves it.

It keeps the accounts in a map, from an id to its account. Callers name an account by its id, and never hold the account itself.

{{figure: two-doors}}

Each method has the same shape. Find the account, return false if a check fails, and only then change the balance.

{{code: Ledger.deposit}}

All the code here comes from the finished version. Its test for `frozen`, here and in three more methods, belongs to step 10, so read past it until then. The line it adds to `history` comes in step 5.

Now -4000 is refused, and so is A-9. Ids come from the ledger too: the next one is the size of the map plus one. An open that's refused adds nothing to the map, so it uses up no id.

You could put `deposit` and `withdraw` on Account instead, and many designs start there. But an account can't say that another one doesn't exist. And a transfer will belong to neither of its two accounts.

Callers don't talk to Ledger directly. One thin class stands in front, Bank, which passes each call along and holds no rule. That gives callers one fixed door, and the ledger can change behind it.

This costs two more classes, and the ledger gains a method for each new way money moves. The rule for ids works only because accounts are never removed. And inside our own code the balance can still be reached, so this is a rule we keep, not one the language enforces.

The ledger now refuses a bad amount and a missing account. It would still let Tara take out more than she has.

## Step 3: Ask before taking money out {#can-pay}

Tara has 5000 and asks for 6000. The account is there and the amount is above 0, so the ledger pays. Her balance is now -1000.

> Think first: Tara has 5000 and asks for 6000. What exactly should the code compare, and which class should say no?

Checking that she has some money isn't enough. She does have some, and 6000 still goes out.

Ask what would be left. If that's below the lowest balance allowed, which is 0 for now, refuse.

{{figure: whats-left}}

{{fig:whats-left}} tries three amounts. 6000 would leave -1000, and 5001 would leave -1, so both are refused. 5000 leaves exactly 0, which is fine: an account may be emptied.

Give the question a name, `canPay`, and put it on Account, which knows the balance. It only answers yes or no, and changes nothing. Its code comes in step 7, when the lowest balance is no longer always 0.

{{code: Ledger.withdraw}}

Could we take the money first, and put it back if the balance is below 0? The sum comes out right. But for a moment the balance is wrong, and each method has to remember to repair it.

The cost is one small method. It says yes or no and not why, so a caller that wants to show a reason needs more than a false.

One account is now safe on its own. Dinner with Joel needs two accounts to change together.

## Step 4: Check everything, then change everything {#whole-transfer}

Tara sends Joel 3000, and types A-9 instead of A-2. We built a transfer from what we had, a withdrawal and then a deposit. The withdrawal works. The deposit finds no A-9 and says false.

{{figure: halves}}

Her 3000 cents are nowhere.

> Think first: Tara mistypes Joel's account. Her money has left, and the deposit finds no account. How do you stop that from ever happening?

The second half failed after the first half had happened. There are three ways out.

| Option | Verdict |
|---|---|
| Withdraw, then deposit, and put it back if the deposit fails | Works at a cost: the put-back is one more step that has to work, and until it does, 3000 cents are in no account |
| Deposit first, then withdraw | Works at a cost: it needs a put-back too, and this one can fail, since Joel may have spent the money before it's taken back |
| Run every check, then make both changes | Our pick |

So a transfer becomes a method of its own, in two parts. First comes every check, while nothing has changed. Then comes every change, with no check between them.

{{figure: checks-first}}

Both accounts must exist. They mustn't be the same one, since moving money to itself is a request that can't be carried out. The amount must be above 0. And the sender must be able to pay, which is the same `canPay` a withdrawal asks.

{{code: Ledger.transfer}}

The transfer to A-9 now says false, and Tara still has 5000.

The one to A-2 passes every check, so Tara goes to 2000 and Joel from 1250 to 4250. Together they had 6250 before, and they have 6250 after.

That makes a transfer **atomic**: it happens whole or not at all.

It holds because adding to a number in memory doesn't fail, and because one request runs at a time. Two requests at once, or a machine that stops between the two changes, each need more. Go deeper takes both.

Tara looks a week later and sees 2000. Nothing says where the rest went.

## Step 5: Write a line for every change {#history}

Tara asks where her 3000 cents went. The bank has only the number 2000. It can't tell her, and it can't check itself either.

> Think first: Tara asks where her 3000 cents went. What do you keep, where, and who writes it?

A balance says where the account ended up. Keep how it got there too: a list of lines on each account, oldest first, with one line for each change.

{{figure: lines}}

The method that changes the balance writes the line straight after. A transfer writes two, one on each account, and each names the other account. {{fig:lines}} adds them up: 5000 less 3000 is Tara's balance, 2000.

A refused request never reaches the part that changes anything, so it leaves no line. A transfer to your own account shows why refusing it matters. Let it through and the balance would be right, but the list would gain two lines for money that never moved.

When someone asks for the history, hand them a copy. Otherwise they could add lines to the bank's own list.

{{code: Ledger.history}}

There are two other ways to keep it.

- One list for the whole bank holds everything. But each question about one account reads every account's lines.
- With no balance at all, you'd add up the lines each time. Many real banks do treat the lines as the truth. But then each withdrawal adds up the whole list first.

Our list grows for as long as the account lives, and a copy costs more as it does. A line is also only text. It has no date, and code can't easily sum it. *A statement for one month*, in Go deeper, changes that.

Every account still has the same lowest balance, 0. But the bank sells two kinds of account, and they differ.

## Step 6: Give each kind of account its own rules {#kinds}

Rent is 2500, and Tara has 2000. After dinner the bank agreed that she may go 2000 below zero, which is called an overdraft. Our code refuses her. Joel's savings must still never go below 0.

{{figure: floors}}

> Think first: Checking may go below 0, and savings may not. Where do you put that difference, so that withdraw and transfer don't change?

Let's call the lowest balance allowed the floor. Tara's is -2000. She takes 2500 from 2000, which leaves -500, so it's allowed.

Joel has 4250 and asks for 4300. That leaves -50, below his floor of 0, so it's refused.

Only the floor depends on the kind of account. Deposits, transfers and history are all the same.

| Option | Verdict |
|---|---|
| Keep the word "savings" on the account, and test it wherever it matters | Works at a cost: it's one test today, the end of a month adds another, and each new kind must find every one of them |
| Subclasses of Account, each with its own floor | Works at a cost: an object can't change its class, so turning savings into checking means a new object, with its history carried over |
| An account that holds its kind, a small object with the rules | Our pick |

So each account holds a kind. Savings answers 0 for the floor, and Checking answers minus the limit. `canPay` asks the kind instead of using 0.

{{figure: kind-choice}}

Withdrawals and transfers both ask `canPay`, so both follow the new rule, and neither method changes.

The account knows its kind only as an AccountKind. That's an **interface**: a type that names the methods a class must have, and says nothing of how they work. Python needs no such type, since any object with those methods will do.

Only the code that opens accounts, or the table it reads, names the two classes. In Python that's `KINDS`, the table of kinds, with one object for each. In Java, `open` makes a new object for each account. A kind neither knows gets an empty word back.

{{code: Ledger.open}}

This costs two small classes, and in Java an interface too. To learn how low an account may go, you now read two classes instead of one line.

One thing is still open: where Tara's 2000 is kept. For now it's a number inside one Checking object, and every checking account uses that object. The code above is the finished version, so its Checking has no number in it.

## Step 7: Keep the limit on the account {#whose-limit}

Iris has nothing in A-3, and no overdraft. She asks for 800, and gets it. When the bank agreed Tara's 2000, we wrote it in the one Checking object that Iris's account uses too.

{{figure: shared-limit@inside}}

> Think first: Every checking account follows one rule, and Tara's limit isn't Iris's. Where does the limit go?

The rule is shared: the floor is minus the limit. The number isn't shared, because each account has its own. So the limit moves to the account, beside the balance, and the kind keeps no numbers at all.

{{figure: shared-limit}}

When an account asks its kind for the floor, it hands itself over. Checking reads the limit from it.

{{code: Checking.lowest}}

Savings has no use for it, and always answers 0.

{{code: Savings.lowest}}

And `canPay` compares what would be left with that answer.

{{code: Account.canPay}}

Now Iris's limit is 0, so 800 is refused. And one Checking object can serve every checking account, as it does in our Python code.

You could make a new Checking object for each account instead, with the limit inside. That stops the leak too. Our Java code does make one for each, but with no number in it, so sharing one would be just as safe.

This shape is the **strategy pattern**: a rule kept in an object of its own, so another rule can take its place.

Setting a limit is one write to the account. But first the ledger asks the kind whether it takes one, which is `takesLimit` in the code. Joel's savings say no.

{{code: Ledger.setLimit}}

The limit is looked at only when money leaves. Say the bank lowers Tara's limit to 200 while she's at -500.

{{figure: lowered-limit}}

Her balance stays. Deposits still work, but she can't take out a single cent until she's back inside the limit. Pulling her balance up to -200 would hand her 300 cents that nobody paid in. Then the bank puts her limit back to 2000.

Two things are a little untidy now. Savings accounts carry a limit they never use. And an account can sit below its floor, so "the balance is never below the floor" is false. What's true is that no money leaves if the balance would end up there.

So far money moves only when a customer asks. At the end of the month the bank moves it, and it treats the two kinds differently.

## Step 8: Let the kind work out its month end {#period-rules}

The month ends, and nothing happens. Joel's savings should earn one percent. Tara and Iris should pay a fee of 300.

Iris has nothing, and no overdraft. A plain loop that takes 300 from each checking account leaves her at -300, past her limit.

> Think first: Savings earn one percent and checking pays 300. Who works out the amount, and who writes it down?

The sums differ by kind, and the kind already has a place for its rules. So give it one more question: what does the end of a period do to this account?

Banks count rates in **basis points**. A basis point is a hundredth of a percent, so one percent is 100 of them. That way the rate is a whole number too.

{{figure: month-end}}

{{fig:month-end}} works out all three. Joel's 4250 earns 42.5, rounded down to 42. Tara's fee would leave -800, above her floor, so she pays. Iris's would leave -300, below her floor of 0, so she pays nothing.

{{code: Savings.closePeriod}}

{{code: Checking.closePeriod}}

Each returns the line to write, or nothing. The ledger goes through the accounts, hands each one to its kind, writes the line and counts the changes. It never asks which kind it has.

The rate and the fee travel together in one small object, Terms. The bank sets both with `setTerms` before the first period ends, and may change them later. A negative rate or fee changes nothing.

A loop in the ledger with one branch for each kind would get the same sums. But then the ledger knows the kinds by name, and a third kind opens this loop as well.

There's a price. A kind now changes a balance, so "only the ledger does" has one exception: the one account the ledger hands it at the end of a period. And the half cent Joel didn't get isn't kept anywhere. Ask whether the bank wants it carried to next month.

The job works. Run it twice, and it works twice.

## Step 9: End each period only once {#only-once}

This is the problem from the start. The job ended period 1, its answer was lost, and the operator ran it again. Joel gets a second 42 and has 4334. Tara pays a second 300 and is at -1100.

{{figure: second-run@forgets}}

> Think first: The job ran, its answer was lost, and it's run again. What must the bank have remembered?

Telling people not to run it twice won't help. The operator saw an error, and can't know whether the job worked. Running it again is the right thing to do.

Nothing in the second call says it's a repeat. But each call carries a period number, so the ledger can remember those. There are three ways to do it.

| Option | Verdict |
|---|---|
| Keep the last period ended, and refuse that number or a lower one | Breaks: periods may end in any order, so once 3 has ended, 2 is refused and nobody is paid for it |
| Look for an interest line in each history | Breaks: a line doesn't say which period it's for, and Iris has no line whether the job ran or not, since her fee didn't fit |
| Keep a set of every period number ended | Our pick |

{{figure: any-order}}

{{fig:any-order}} ends 3, then 2, then 3 again. With the set, the first two run and the last one is refused.

A number below 1, or one already in the set, returns 0 and changes nothing. Otherwise the number goes into the set, and then the accounts are paid.

{{code: Ledger.endPeriod}}

A period counts as used even if no account changed. Say the rates were 0 that month. If the number weren't kept, the period could be ended again after the rates go up, and people would pay for a month that's over.

{{figure: second-run}}

Now a nervous operator can run the job as often as they like. A call like that is **idempotent**: doing it again changes nothing more.

It costs one number for each period, twelve a year. The second answer is 0, not the lost 2, so the caller can't tell "done before" from "nobody changed". And the set is in memory, like the balances, so a restart loses both.

Requests are now safe when they're wrong, and the month end is safe when it's repeated. The last request is right in every way, except that Tara didn't send it.

## Step 10: Freeze an account {#freeze}

Tara's card is stolen. She's at -800 and her limit is 2000, so the thief can still take 1200, and every check we have says yes. Support must stop all money on her account now, and undo that later.

> Think first: Support must stop all money on one account, and undo it later. What changes, and what doesn't?

Add one fact to the account: frozen, yes or no. It's a state the account is in for a while, and Tara's account is still a checking account.

{{code: Ledger.setFrozen}}

Freezing twice says false the second time, so one unfreeze is enough.

Then refuse at each way money moves. There are four, and they're all methods of the ledger.

{{figure: four-ways}}

A deposit and a withdrawal are two. A transfer is the third, and it's refused when either side is frozen. The end of a period is the fourth: it passes a frozen account by. That's the `frozen` test you've been reading past since step 2.

Looking at the account still works. So does setting its limit, since no money moves.

Other ideas come up here, and most of them stop only part of the money.

| Option | Verdict |
|---|---|
| Lower her limit to what she already owes | Breaks: money can still come in, and the thief can take that; her real limit is lost too |
| A third kind of account, Frozen | Breaks: a deposit never asks the kind, and unfreezing must know which kind it was |
| Check it in `canPay`, since every way out for a customer asks that | Works at a cost: deposits, transfers in and the month end never ask it, so they still need a check |
| A flag on the account, checked in each of the four methods | Our pick |
| The same flag, with one small method, say `canMove(account)`, that all four call | Works at a cost: one more method, for a check that's one short test today |

The last two are close. We write the check four times because it's one line, and the tests try every way on a frozen account.

Once a fifth way exists, the shared method is the better habit. The rule then changes in one place, for example when closed accounts must be refused too.

Now freeze Tara at -800. A deposit of 100, a withdrawal of 1200 and a transfer either way all say false, and leave no line. Period 2 ends: Joel gets 42 and has 4334, Tara is passed by, and the call returns 1.

Unfreeze her, and end period 2 again. It returns 0, so her missed fee is never made up.

{{figure: twist-freeze}}

{{fig:twist-freeze}} is what to say when you're asked what changed. Account gets a flag, the ledger gets a check and a switch, and Bank passes two more calls along. The kinds, the terms and `canPay` stay the same.

It has a price for Tara too. If her salary is sent that day, it's refused, and the sender gets a false.

That's everything we were asked for.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Read it from the left. Callers talk to Bank. Ledger owns the accounts, checks every request, and remembers the periods it has ended.

Account holds its own numbers and lines, and answers whether it can pay. Its AccountKind holds the rules, and there are two of them.

Here's dinner, from the first call to the answer.

{{figure: send}}

And here's the end of the month.

{{figure: end-one}}

Each class has its own reason to change. A new way to move money opens Ledger, and a new fact about an account opens Account. A new rule for checking opens only Checking, as long as the account and the terms already hold what it needs.

## In the interview {#interview}

Talk the design through, and write only the methods that carry a rule. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: cents, refusals, the kinds, what a period is |
| 10 | Steps 1 to 3: the account, the ledger, what would be left |
| 8 | Steps 4 and 5: a whole transfer, and its lines |
| 8 | Steps 6 and 7: the kinds, and whose limit it is |
| 8 | Steps 8 and 9: the month end, and running it twice |
| 6 | Step 10, and another change or two |

Write the transfer and the end of a period in full, since those are the two methods people get wrong. The rest can be a name and a line of talk.

Say "exactly once" early. It's in the prompt, and many people never come back to it.

If time runs short, speak the freeze instead of writing it: one flag, and four methods that look at it. But trace the month by hand, with Tara's, Joel's and Iris's balances after each call.

Then expect a push or two. The usual ones are two withdrawals at once, a machine that stops inside a transfer, a fixed deposit, and a monthly statement. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with one account, and let an ordinary month break it.

1. Money with no owner: an account that remembers its id, owner and balance.
2. A check one caller forgot: one class that moves the money.
3. A withdrawal that was too big: ask what would be left.
4. A mistyped account: every check first, then every change.
5. A balance with no story: a line for every change.
6. Two kinds with two floors: an account that holds its rules.
7. One person's limit used by another: the number on the account, the rule in the kind.
8. A month end that differs by kind: the kind works it out.
9. A job run twice: a set of the periods ended.
10. A stolen card: a flag, checked wherever money moves.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

Two of these are about what goes wrong with many callers and real machines. Two are changes an interviewer may ask for.

### Two withdrawals at the same moment {#two-at-once}

Tara has 5000 and no overdraft. Her phone and a cash machine each ask for 3000 at the same moment. Each call runs on its own thread, a line of work the machine runs alongside others, and neither waits for the other.

{{figure: race}}

Both calls ask `canPay` before either takes any money. Both see 5000, and both hear yes. {{fig:race}} ends at -1000. It can also end at 2000, with 6000 handed out, if one thread's write covers the other's.

The check and the change must be one step. So put a lock on the ledger: something only one thread can hold, while the others wait.

```java
synchronized boolean withdraw(String id, long cents) {
    Account account = accounts.get(id);
    if (account == null || account.frozen || cents <= 0) return false;
    if (!account.canPay(cents)) return false;
    account.balance -= cents;
    account.history.add("withdraw " + cents);
    return true;
}
```

```python
def withdraw(self, account_id, cents):
    with self.lock:  # threading.Lock(), made in __init__
        account = self.accounts.get(account_id)
        if account is None or account.frozen or cents <= 0:
            return False
        if not account.can_pay(cents):
            return False
        account.balance -= cents
        account.history.append(f"withdraw {cents}")
        return True
```

{{figure: race-locked}}

Every method that callers reach takes the same lock, the ones that only read too. Otherwise someone could see a transfer with one half done. It also covers two operators who end the same period at once: the second one finds the number in the set.

The tested code makes one call at a time, so it leaves the lock out on purpose.

The price is that the whole bank goes one call at a time, and the end of a period holds everyone up. The next idea is a lock for each account. A transfer then takes two, and here's the trap: Tara pays Joel while Joel pays Tara, each call holds one lock, and each waits for the other for ever. That's called a deadlock.

So always take the two locks in the same order, such as by id. Any fixed order will do. The set of ended periods and the map of accounts then need locks of their own.

### The machine stops halfway through a transfer {#half-done}

"What if the machine stops after taking money from the source but before adding it to the target?"

In our design everything is in memory, so a restart loses every account. Nothing is half done, because nothing is left. The question matters once balances are saved to a disk.

{{figure: crash}}

Two saves can be split, as {{fig:crash}} shows. Checking first doesn't help here, since the checks had all passed. So first save one record that holds both halves: from A-1, to A-2, 3000. Only then change the two balances.

After a restart, load the last saved copy of the accounts, and do again every record saved after it. Each record is a whole transfer, so no half is left over. A record that was itself cut off is dropped, and then neither balance has changed.

In classes, a new one, Journal, writes and reads the records. Ledger saves a record before each change, and Bank replays them at the start. Account and the kinds stay the same.

With a database, use one transaction: a group of changes that are all saved, or none of them. Put both balances and both lines in it. For the end of a period, put the period's number in with the money, or a crash between them pays people twice or never.

A lost answer can hit a transfer too. Tara's phone sees an error, sends the 3000 again, and Joel is paid twice. Give each request an id made by the phone, and remember the ids done, as step 9 does with periods. Then keep each answer too, so the second try hears the first one's true.

### A deposit that can't be touched for a year {#fixed-deposit}

"A fixed deposit holds money until its term ends and then pays a higher rate. How do you add it?"

{{figure: twist-fixed-deposit}}

Start with the new class, FixedDeposit, which is a third AccountKind. Until its term ends, its floor is the balance itself. Any withdrawal would leave less than that, so `canPay` refuses, and withdrawals and transfers need no new code.

It's tempting to stop there and say "just add a class". Three other things change.

- `Ledger.open` must make the new kind and pass it a term, so Bank's call to open one takes a term too. In Python, the table of kinds must also change, to hand out a new object each time instead of a shared one.
- Terms needs a third rate, so the call that sets the terms takes one more value.
- The kind must know when the term is over, and `closePeriod` isn't told which period is ending.

For the last one, let the kind count the periods it has been through. A count belongs to one account, so each fixed deposit needs a FixedDeposit object of its own. A shared one, as in step 7, would mix their counts. When the count reaches twelve, it adds the interest, and its floor drops to 0.

Account, Checking, Savings, the transfer and the history stay the same.

Two questions are worth asking. A frozen account is passed by at the end of a period, so that month wouldn't count towards the term. Is that what they want? And may anyone add money halfway through the year?

### A statement for one month {#statements}

"Customers want a monthly statement. What do you keep so it can be produced?"

{{figure: twist-statements}}

Our lines are text, with no date. So keep a record instead of a line: a class, Transaction, with its kind, its amount, the other account if there is one, and when it happened.

A Statement is then worked out when someone asks, and not stored. It takes the records of one month. The closing balance is the opening balance plus the month's amounts, and the opening one is the sum of everything before. Keep a second copy of the numbers, and one day the two will disagree.

Ask what "a month" is. It could be a period number on each record. It could be a date, and then the ledger is handed a clock, so a test can set the time.

Account keeps a list of records instead of text. The ledger writes them, and turns them into the old lines when someone asks for the history. Both kinds change too: each returns an amount, and the ledger changes the balance and writes the record. That also removes the exception from step 8.

### In a machine coding round {#coding-round}

You have two hours, and code that has to run. Use one file for each job, named after the job. The reviewer opens the file tree before any code.

- The class the callers use: `solution.py`, or `Bank.java`.
- Everything that moves money: `ledger.py`, or `Ledger.java`.
- The rules of each kind: `kinds.py`, or `AccountKind.java`, `Checking.java` and `Savings.java`.
- The data: `models.py`, or `Account.java` and `Terms.java`.

{{timeplan}}

Get a whole transfer working before you think about kinds. The freeze comes last, and it should take minutes. If it changes a kind, the split was wrong.

Write a small demo that runs Tara's month, and print each call's answer. At the end, print the three histories. The reviewer runs that first. Keep some time for a change they ask for on the spot.

Then expect these.

- "Where would a fixed deposit go?" Add a class for the new kind, next to Savings, and say what else changes. *A deposit that can't be touched for a year* has the list.
- "Why is there no Customer class?" Ask what it would do, as step 1 does.
- "What does a failed transfer leave behind?" Show the line between the checks and the changes, from step 4.
- "What if I end the month twice?" Run it twice in the demo. Step 9 says why it's safe.

### In an implementation round {#stage-by-stage}

The work comes in five parts, and each adds to the last. Read the code in the steps as the finished version: leave out what a later part adds until you get there.

**Accounts and money** is steps 1 to 3. Each call is one lookup in a map. These tests catch people:

- one cent more than the account holds, and exactly what it holds
- an open with no owner, which must not use up an id

**Transfers and history** is steps 4 and 5. A transfer is two lookups, and reading a history copies the whole list. These tests catch people:

- a transfer to the same account, and one to an account that isn't there
- a refused transfer, which must leave no line on either side

**Checking and savings** is steps 6 and 7. These tests catch people:

- a balance of exactly minus the limit, and one cent past it
- a limit on a savings account, and a limit lowered below what's already used

**Interest and fees** is steps 8 and 9. Ending a period does a little work for each account. These tests catch people:

- periods out of order, and a period that changed nobody and is ended again
- interest that rounds down to 0, which must leave no line
- a negative rate or fee, which must change neither of the two

**Frozen accounts** is step 10. These tests catch people:

- a transfer to a frozen account, not only from one
- a period missed while frozen, which isn't made up later
