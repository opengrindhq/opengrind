## The question {#question}

Design the core of a buy now, pay later shop. Users register with a credit limit. They buy items from a stock loaded at the start, and each purchase becomes an order they must pay within 30 days.

What a user still owes counts against the limit until it's paid. A deadline missed with money still owed is a default, and a user with too many defaults may not buy.

We'll follow one month in one small shop. On its shelf are two lamps at 4000 cents and five kettles at 2500. Maya registers with a limit of 10000 cents, and Leo with 8000.

What a user can still spend is their credit: the limit minus what they still owe. Maya, with a limit of 10000 and a 4000 lamp bought, has 6000 of credit.

{{figure: shop}}

{{fig:shop}} shows the month. On day 1 Maya buys a lamp. On day 5 she asks for three kettles, more than her credit, and then takes two. Leo buys a kettle on each of days 6, 7 and 8.

On day 10 Maya pays 6000. The shop looks for late orders on days 35, 36 and 40. On day 41 both pay what they owe.

Here's one problem to keep in mind. On day 5, before the kettles, Maya has 6000 cents of credit left. Her phone taps Buy for the last lamp, 4000. In the same second her laptop taps Buy for two kettles, 5000.

{{figure: two-taps}}

Either buy fits on its own, and both together don't. What does our shop answer each screen in {{fig:two-taps}}, and what is her credit afterwards? Step 11 answers it.

## What we're building {#scope}

Ask before you draw a class.

| You ask | They say |
|---|---|
| What units are money and time in, and what happens to a request that can't be carried out? | Whole cents and whole days. A request that can't be carried out changes nothing and says so with false, an empty string or 0. Nothing throws. |
| When is a purchase refused? | If the user or the item is unknown, the quantity isn't above 0, the stock is short, or the total is more than the credit left. Spending exactly the credit left is fine. A refusal changes nothing. |
| How are orders named, and how long does a user have to pay? | O-1, O-2 and so on across all users, and a refused purchase uses no number. 30 days, so an order bought on day 1 is due on day 31. |
| How is a payment spread over several orders, and what if it's more than owed? | Oldest order first, each filled before the next. Anything over what's owed isn't taken. The call returns what was applied. |
| When is a deadline missed, and can one order default twice? | Only when a check, check_defaults, is given a day after the due day. One order is one default at most, and paying late clears the debt but not the default. |
| When is a user blocked, and will that rule change? | At 3 defaults. The number can be changed at any time, and other rules for blocking may come. A blocked user can still pay. Expect a late fee later too. |
| How many users and orders? | A few thousand at most. A loop over a user's orders, or over every order, is fine. |
| Can two purchases arrive at the same moment? | Yes, and they must never take a user over the limit. The tests call one method at a time, so say how your design keeps the rule. |

So we build a shop that sells on credit within a limit, takes payments oldest order first, and notices missed deadlines when asked. The tests call a class named PayLater; more on it in Step 2. A user with 3 defaults is blocked. The rule for blocking and a late fee must be able to change without touching how a purchase works.

Two promises sit above the rest. A refused call changes nothing and never throws. And credit is always the limit minus what's still owed, to the cent.

We leave out real payment methods, receipts, delivery and interest. There's no clock: a deadline is noticed only when the check is given a day. Returns and restocking are out too, and Go deeper says what returns would change.

## Step 1: Sell one lamp on credit {#first-sale}

Maya, with a limit of 10000 cents, wants a 4000-cent lamp on day 1, and to pay later. Nothing in our code remembers her limit, the two lamps on the shelf, or what she now owes.

> Think first: Of all the nouns in the prompt, which hold something that changes, and so need a class?

The prompt is full of nouns, and {{fig:nouns}} lists them. Give a class only to a noun that holds something that changes.

{{figure: nouns}}

An Item holds a name, a price and the units left.

{{code: Item}}

An Account holds a user's name and limit. For now it also keeps a running total of what the user owes, a field called owed. This is the plain first design. Step 5 takes owed out again, and the tested code has none.

An Order is one purchase: an id, the user, the total and the day it's due. A payment is only a number handed in, and a due date is a number on the order. A class for Payment or DueDate would hold one number and do nothing with it.

Money is whole cents, never a fraction of a dollar. Dollars in a double, a decimal-number type, break. A price of 0.10 bought three times adds up to 0.30000000000000004. So a total can miss the limit by a hair. Whole cents never round, since nothing here divides.

The cents go in a 64-bit whole number, a long in Java. An int stops at 2147483647 cents, and one test buys three items at 3000000000 cents each, 9000000000 in all. Python's whole numbers have no such limit.

{{figure: first-order}}

{{fig:first-order}} follows the lamp. 4000 is within 10000, so the lamps go from 2 to 1. The order is O-1, due on day 1 plus 30, which is day 31.

Maya owes 4000, so her credit is 10000 minus 4000, which is 6000.

{{figure: map@first-sale}}

The cost: the account keeps a running total of what's owed, and every change to a debt must remember to update it. While only purchases change it, that's one place.

A purchase changes the item and the account, and neither can see the other. Somebody has to do both.

## Step 2: Give every change one owner {#one-owner}

Maya's buy must check the lamps on the shelf and her credit, then change both. An Item can't see any account, and an Account can't see the shelf. A buy for a user who isn't registered must answer with an empty string, not a crash.

> Think first: A buy needs the item's stock and the user's credit. Which class can see both?

{{figure: split-buy}}

| Option | Verdict |
|---|---|
| Let the account buy: account.buy(item, qty) | Works at a cost: the account now changes a shelf that every user shares, and the checks are split between two objects |
| Do it all in the class the tests call | Works at a cost: the tests pass at first; then every later rule is another branch in one class, and nothing can be tested alone |
| A Shop that owns items, accounts and orders, behind a thin class in front | Our pick |

A User class that buys for itself breaks the same way as the first option. The kettles are shared, so a user can't take them without reaching into something that belongs to everyone.

So add the class that sees everything: Shop. It keeps the items by name, the accounts by user and the orders by id, each in a map: a lookup from a name to its object. Every register, add and buy is one of its methods, so each rule is written once.

{{code: Shop.registerUser}}

An order sits in two places. One is the shop's map, which numbers orders across all users. The other is a list on its account, orders, which keeps that user's orders in the order they were made. They are the same objects, not copies.

Every lookup that finds nothing gives its method's empty answer: false, the empty string or 0. So a question about a user nobody registered returns 0, as {{fig:front}} shows for Kim, for example.

{{figure: front}}

{{code: Shop.availableCredit}}

account.available() is the limit minus what's owed. For now that's the running total.

The tests are written against a class named PayLater, so it must exist too. We'll call it the front: the class the tests call. It holds the shop and passes each call on, one line a method, so it stays small while the classes behind it change.

{{code: PayLater.buy}}

{{figure: map@one-owner}}

The cost: one more class between the caller and the data, and a front that's a page of one-line methods.

On day 5 Maya asks for three kettles. Nothing says yet in what order buy checks things and changes them.

## Step 3: Check everything before the first change {#check-first}

On day 5 Maya asks for three kettles, 3 times 2500, which is 7500 cents. She has 6000 of credit. A buy that takes the kettles off the shelf first, and only then finds the credit short, says no and leaves 2 kettles where there were 5.

> Think first: Three kettles cost more than Maya's credit. After buy says no, what may have changed?

{{figure: kettles}}

{{fig:kettles}} sets that buy beside the one we want. The refusal is right in both, but the first left the shelf wrong. Putting the stock back when the credit is short works at a cost. It's right only while every refusal remembers its repair.

So write buy in two halves: every check, then every change. {{fig:checks}} lays them out.

{{figure: checks}}

1. The user exists.
2. The item exists.
3. The quantity is above 0.
4. The stock is enough.
5. The total is at most the credit left. Spending exactly what's left is fine.

Only when all pass does anything change. The stock goes down. The order gets its number and is stored in the shop's map and on the account's list. The running total goes up by the order's total.

The number comes from how many orders exist, plus one. So a refused buy uses none. Giving the order its number before the checks breaks: the refused buy would use O-2, and Maya's two kettles would become O-3.

Three kettles: the user, the item, the quantity and the stock all pass, and 7500 is more than 6000. The answer is the empty string. The shelf still has 5 kettles, the credit is still 6000, and the next number is still O-2.

Then she asks for two kettles: 5000 is within 6000. Kettles go to 3, the order is O-2, due on day 5 plus 30, day 35, and her credit is 6000 minus 5000, which is 1000.

Leo then buys a kettle on each of days 6, 7 and 8: O-3, O-4 and O-5. He owes 7500, so his credit is 500, and the kettles are gone. Here are the month's orders.

| Order | User | Item | Total | Bought | Due |
|---|---|---|---|---|---|
| O-1 | Maya | lamp | 4000 | day 1 | day 31 |
| O-2 | Maya | 2 kettles | 5000 | day 5 | day 35 |
| O-3 | Leo | kettle | 2500 | day 6 | day 36 |
| O-4 | Leo | kettle | 2500 | day 7 | day 37 |
| O-5 | Leo | kettle | 2500 | day 8 | day 38 |

Shop.buy is shown whole in step 8, where its last check arrives.

{{figure: map@check-first}}

The cost: each new reason to refuse is one more check above the first change, so buy reads top to bottom as a list of rules.

So far credit only goes down. On day 10 Maya pays 6000, and she has two orders.

## Step 4: Pay the oldest order first {#oldest-first}

On day 10 Maya pays 6000. O-1 owes 4000 and O-2 owes 5000. The running total can drop from 9000 to 3000, but nothing says which order she paid.

> Think first: 6000 arrives, and two orders owe 4000 and 5000. Where does each cent go, and what does pay return?

Each order keeps what it still owes, its balance, and what has been paid on it, paid. A new order's balance is its total. Order.pay takes at most its balance and says how much it took.

{{code: Order.pay}}

Shop.pay walks the account's orders in the order they were made, hands each what's left, and stops when nothing is. The account's list is already in that order, so oldest first needs no sorting. Oldest means made first. Days only go up in our month, so that is also earliest due. It returns what was applied, and money beyond what's owed is never taken.

{{code: Shop.pay}}

This is Shop.pay as it ends up. Until step 5 removes it, one more line takes what was applied off the running total, owed.

{{figure: spread}}

{{fig:spread}} pours the 6000 in. O-1 takes 4000, its balance is 0, and 2000 is left. O-2 takes the 2000, so its balance is 3000. pay returns 6000.

Had she paid 12000, O-1 would take 4000 and O-2 its 5000, 9000 in all. pay would return 9000, and the other 3000 would stay with her.

Splitting the payment evenly breaks: an even 3000 each leaves O-1, due first, still owing 1000. Returning the amount handed in breaks too: offered 12000, the caller would think all of it was taken.

{{figure: map@oldest-first}}

The cost: each order now holds what it owes, and the account's running total holds the same debt again. Both must change on every payment.

Two numbers now say what Maya owes. Nothing makes them agree.

## Step 5: Keep what's owed in one place {#one-number}

After day 10 the running total and the orders both say Maya owes 3000, and one slip breaks them apart. Say Maya had paid 12000, and the total subtracted all 12000 although only 9000 was taken. Her credit would read 13000 on a limit of 10000.

Two calls read the debt. dues is what a user still owes. order_status says whether an order is unpaid, partial (some of it paid) or paid.

> Think first: After Maya's 6000, what does she owe, and where should that number come from?

{{figure: two-copies}}

In {{fig:two-copies}} the slip takes 12000 off a total of 9000, so the total says -3000. The orders say 0. Credit read from the total is 10000 plus 3000, which is 13000.

| Option | Verdict |
|---|---|
| Keep the running total beside the balances | Works at a cost: reading credit is one step, but every path that changes a balance must change the total too |
| Keep the total, and test that it always equals the sum | Works at a cost: the test finds a slip after it happens; adding up can't slip at all |
| Add up the balances whenever someone asks | Our pick |

So drop the running total. Account.dues adds up its orders' balances.

{{code: Account.dues}}

available is the limit minus dues.

{{code: Account.available}}

Shop.availableCredit from step 2 already asked account.available(), so it doesn't change.

Store no status word either; that would be a third copy of the same fact, rewritten on every payment. An order with nothing left is paid, one with something paid is partial, and the rest are unpaid. Order.status is shown in step 7, where its last case arrives.

{{figure: status}}

{{fig:status}} reads the words after day 10. O-1 owes 0, so it's paid. O-2 owes 3000 with 2000 paid, so it's partial. Leo's O-3 has nothing paid, so it's unpaid.

Order.pay is the only thing that lowers what an order owes. An order's balance is set once, when buy makes it, and only a late fee adds to it, in step 10. Everything else only reads it.

That's a **single source of truth**: each fact kept in one place, and everything else worked out from it.

{{figure: map@one-number}}

The cost: every buy and every credit question loops over the user's orders. With a few thousand orders at most, that's a few thousand additions, well under a millisecond.

O-2 is due on day 35, and nothing ever looks at a due day.

## Step 6: Look for late orders when asked {#notice-late}

O-2 is due on day 35, and Maya still owes 3000 on it. The shop has no clock, and nothing in it ever wakes up. How does anyone find out that she's late?

> Think first: Nothing in the shop has a clock. How is a deadline noticed, and on which day is O-2 first late?

Time comes in as an argument. check_defaults takes the day and walks every order. It finds each one that still owes something and whose due day is before that day. The due day itself is still in time.

Each late order it finds adds one default to its user's account, a count that Account gains here, defaults. The call returns how many it found. The shop does it, since it holds every order. Who calls it, such as a job each night, is outside our classes.

{{figure: calendar}}

{{fig:calendar}} sets the orders beside the first two checks. Day 35: O-2 is due that day, so nothing is found. Day 36: O-2 is late, the call returns 1, and Maya has 1 default.

Leo's O-3, O-4 and O-5 are due on days 36, 37 and 38, so none is late yet. O-1 owes nothing, so it's never late.

Calling an order late on its due day breaks: O-2 would be late on day 35, the last day Maya has to pay.

A timer on each order that fires on its due day breaks too. A timer needs a clock, and the answer would then depend on when the test ran.

Shop.checkDefaults is shown in step 10, where its last line arrives. For now each check counts every late order it finds.

{{figure: map@notice-late}}

The cost: a missed deadline stays unnoticed until someone calls the check.

The check runs again on day 40. O-2 is still unpaid, and still late.

## Step 7: Count each late order once {#count-once}

The check runs again on day 40. It finds O-2 again, so Maya has 2 defaults for one missed deadline, and a second check that day makes it 3. And if the shop worked defaults out from what is still owed, Maya's payment on day 41 would wipe her default out.

> Think first: The check runs on day 36 and again on day 40. How does the second run know O-2 was already counted?

{{figure: recount}}

In {{fig:recount}}, the check that counts every time finds 4 orders on day 40: O-2 again, and Leo's three. A second check that day finds the same 4.

The order should remember that it was counted. Give it a mark, a flag named defaulted in the code, set the moment the check finds it late. The check skips marked orders, so running it again finds nothing new.

That makes the check **idempotent**: running it twice does what running it once does. Paying later clears the debt but never the mark or the count.

Keeping a set of counted order ids in the shop works at a cost. It counts once, but the order's own state is now in two places, and its status must ask the shop.

The status gains a fourth word: overdue while a marked order still owes something, and paid once it doesn't.

{{code: Order.status}}

The order of the tests matters. Ask about the balance first, and a marked order that's been paid shows paid.

{{figure: order-life}}

{{fig:order-life}} shows every way an order moves. On day 40 O-2 is skipped, Leo's three orders are marked, and the call returns 3. On day 41 Maya pays 3000, O-2 shows paid, and she keeps her 1 default.

{{figure: map@count-once}}

The cost: a default can never be taken back, not even one made by a mistake. Nothing we were asked for needs that.

Leo has 3 defaults, and nothing about them stops his next buy; only his credit does, and that will come back.

## Step 8: Ask a rule who is blocked {#block-rule}

After day 40 Leo has 3 defaults. On day 41 he will pay all he owes, and his credit will be back at 8000. He still must not buy. The number 3 can be changed while the shop runs, and other rules for blocking will come, without changing how a purchase works.

> Think first: On day 41 Leo has paid everything and has 3 defaults. May he buy the lamp, and which class decides?

| Option | Verdict |
|---|---|
| An if in buy: defaults at least 3 | Works at a cost: right today; each new rule for blocking edits buy, and is_blocked must repeat the same test |
| A blocked flag, set when the count reaches 3 | Breaks: set_block_after(4) leaves Leo blocked, though he has fewer defaults than the rule asks for |
| A rule object that buy and is_blocked both ask | Our pick |

{{figure: stored-flag}}

{{fig:stored-flag}} sets the flag beside the rule. Once set, the flag says blocked whatever the number becomes.

So put the question in a part of its own: BlockPolicy, with one method, blocks, that takes an account. In Java it's an **interface**: a type that names the methods a class must have, not how they work. In Python any object with a blocks method will do, so there is no class for it.

The first rule, MaxDefaults, blocks at a count.

{{code: MaxDefaults}}

The shop holds one rule, in a field, blockPolicy, and starts with MaxDefaults(3). buy asks it as one more check. It sits in the first if, after the quantity and before the stock and the credit, so now there are six checks. Here is Shop.buy whole.

{{code: Shop.buy}}

is_blocked asks the same rule, so the two can never disagree.

{{code: Shop.isBlocked}}

Being blocked is never stored. set_block_after puts in a new rule, so the next question gets the new answer.

{{code: Shop.setBlockAfter}}

A blocked user can still pay, because pay never asks.

{{figure: ask-rule}}

Day 41: Leo pays 7500, so his credit is 8000 again. In {{fig:ask-rule}} his buy for the lamp asks the rule, and gets the empty string. Unblocking a user once they've paid everything breaks: the rule counts defaults, and paying late doesn't take one away.

Set the number to 4 and Leo is unblocked at once. Set it back to 3 and he's blocked again.

{{figure: map@block-rule}}

The cost: an interface and a class for one rule, until a second rule comes.

Every part has been checked on its own. Nobody has run the whole month through them.

## Step 9: Run the month by hand {#trace}

Each part was checked on its own, and the month has never been run end to end. A reader who hasn't run day 36 and then day 40 may expect the second check to return 4, or think O-3 is late on day 36.

> Think first: Walk through days 36 and 40: what does each check return, and why isn't O-3 found on day 36?

Run every call of the month through the classes. No fee yet; step 10 adds one. After each one, say what it returned and what each user has left. {{fig:month}} does it a call a row.

{{figure: month}}

Slow down where code usually goes wrong.

1. The refused buy on day 5 changes nothing: credit 6000, kettles 5, and the next order is still O-2.
2. Maya's 6000 crosses from O-1 into O-2: O-1 paid, O-2 partial, and she owes 3000.
3. Day 35 is O-2's due day, so that check returns 0.
4. On day 36, O-3 is due that day, so only O-2 is found.
5. On day 40, O-2 is already marked, so the check returns 3, not 4.

Day 41 ends it. Maya pays 3000 and her credit is 10000, with 1 default. Leo pays 7500 and his credit is 8000, but he's blocked, and his lamp is refused.

The cost: a few minutes of the round, and the cheapest bugs you'll ever find.

The shop now wants to charge more for a late order.

## Step 10: Charge a fee when an order turns late {#late-fee}

The shop now wants 500 cents more for every late order. Run the month again with set_late_fee(500) just after Maya's payment on day 10.

> Think first: The shop wants a fee on each late order. Which classes change, and which don't?

The check already finds each late order exactly once, which is the right moment for a fee. So ask a second small part: FeePolicy, with one method, feeFor, that takes the order. Like BlockPolicy, it's an interface in Java and no class in Python. The first rule, FlatFee, gives the same amount every time, and the fee starts at 0.

{{code: FlatFee}}

The check adds the fee to the order's balance as it marks it. That's the one place that adds to a balance after buy sets it.

{{code: Shop.checkDefaults}}

{{code: Shop.setLateFee}}

dues, credit, payments and status all read the balance, so none of them changes. The fee in force when an order is marked is the one it gets. Reading the fee in force when the order is paid breaks: raising the fee would change orders already marked.

{{figure: fee}}

In {{fig:fee}}, after day 36 O-2 owes 3000 plus 500, which is 3500, so Maya's credit is 10000 minus 3500, which is 6500. After day 40 each of Leo's orders owes 2500 plus 500, which is 3000, so 9000 in all.

Leo's credit is then 8000 minus 9000, which is -1000. On day 41 Maya pays 3500 and Leo 9000, and both are back at their limits.

Adding the fee only when the order is paid breaks. On day 36 Maya's dues would show 3000, not 3500, and her credit 7000, not 6500. A buy of 7000, for example, would be accepted though she has only 6500.

{{figure: twist-late-fees}}

Two parts now each answer one question, and each can be swapped while the shop runs. That's the **strategy pattern**: rules with the same method in classes of their own, so one can be swapped for another.

{{figure: map@late-fee}}

The cost: credit can now go below 0, and then every buy is refused until the user pays. A fee that depends on the order needs the rule to read it, which feeFor already allows.

Every call so far came one at a time. Maya has a phone and a laptop.

## Step 11: Two buys in the same second {#two-buys}

This is the problem from the start. Day 5, and Maya has 6000 of credit. Her phone asks for the last lamp, 4000, and her laptop for two kettles, 5000, in the same second.

> Think first: Both screens have looked and seen 6000 of credit. What happens next, and what stops it?

Each buy runs on its own thread, a line of work the computer runs beside others. Split each buy into its look, where it reads the credit, and its write, where it changes the shop. {{fig:two-looks}} lets both looks run first.

{{figure: two-looks}}

Both look at her credit, see 6000, and pass. Then both write: the phone's order is O-2 and the laptop's is O-3. Maya owes 4000 plus 4000 plus 5000, which is 13000, on a limit of 10000. Her credit is -3000.

Each look was right when it was made, and out of date when it was used. That's a **race condition**: a result that depends on which of two callers gets there first.

The look and the write must be one step that nobody can enter halfway. Checking the credit again just before writing breaks: both can pass the second look too, and there is still a gap before the write.

So put one lock on the shop: a thing only one caller can hold while the others wait.

```java
synchronized String buy(String user, String itemName, int qty, long at) {
    // the body of buy from step 8, unchanged
}
```

```python
def buy(self, user, item_name, qty, at):
    with self.lock:  # self.lock = threading.Lock(), made in __init__
        ...  # the body of buy from step 8, unchanged
```

In Java, synchronized on a method takes the object's lock for the whole call. In Python, with self.lock takes it for the lines under it.

{{figure: two-looks-locked}}

In {{fig:two-looks-locked}} the phone's buy takes the lock, passes, and writes O-2. The laptop's buy waits. Then it sees 2000 of credit, and 5000 is refused. Maya owes 8000, the lamps are gone, and all 5 kettles are still on the shelf.

Locking only buy breaks. check_defaults can add a fee between buy's look and its write. Say the fee is 500, and on day 36 Maya asks for 7000 of goods, for example. Her buy sees 7000 of credit, the check adds 500 to O-2, and she owes 10500 on a limit of 10000.

check_defaults also walks the shop's orders while a buy may add one. Walking a map while another thread adds to it can crash the walk: Python may raise a RuntimeError, and Java a ConcurrentModificationException.

pay only lowers dues, so it can't break the limit. It takes the lock anyway: two payments at once could both read O-2's 3000 and both take it. So every public method of Shop takes the lock the same way, views too.

Each public method takes the lock and none calls another, so no thread waits for itself. That matters in Python, where a threading.Lock can't be taken twice by the same thread.

"Python runs one thread at a time, so it can't happen" is wrong too. It can switch threads between any two lines, and between the look and the write is enough.

The reference code has no lock, on purpose. The tests make one call at a time, so a lock could never be seen to work or fail there.

A lock for each user lets users who share little run together, at a cost Go deeper weighs.

{{figure: map@two-buys}}

The cost: every call in the shop takes turns, even the calls of two different users. Each call is a loop over at most a few thousand orders, a fraction of a millisecond. check_defaults holds the lock for its whole walk, so a buy may wait that long.

## The final design {#final}

Here's the whole design.

{{figure: map}}

Read it from the top. PayLater passes every call to Shop. Shop owns the items, the accounts and the orders, holds the lock, and is where every check and every change happens.

An Account adds up what its orders owe. An Order keeps its own balance, what was paid and its mark, and reads its status from them. Two small rules answer the questions that will change: who is blocked, and what a late order costs.

Here's Maya's lamp on day 1, from the front to the order.

{{figure: buy-lamp}}

And the check on day 36, order by order.

{{figure: late-check}}

Each class has one reason to change. A new rule for blocking is a new class beside MaxDefaults, and a new fee a class beside FlatFee.

## In the interview {#interview}

Write only the methods that carry a rule. One way to use 45 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: cents and days, what's refused, how orders are named |
| 12 | Steps 1 to 3: the item, account and order, the shop, every check before a change |
| 10 | Steps 4 and 5: oldest first, then what's owed in one place |
| 10 | Steps 6 to 8: the check, the mark, the block rule |
| 3 | Step 9: the month by hand |
| 5 | Steps 10 and 11: the fee, then two buys at once |

Say early why there is no counter of what's owed. Write Shop.buy, Shop.pay, Order.status and Shop.checkDefaults in full, where people slip, and name the rest.

If time runs short, speak the fee instead of writing it, but keep the trace. Then expect a push or two: a new rule for blocking, returns, three payments, a lock for each user, or a restart.

What each level should show:

{{levels}}

## Recap {#recap}

Each thing Maya and Leo did broke the design once.

1. Maya's lamp: an item, an account and an order, in whole cents.
2. The lamp and her credit: a shop that owns every change.
3. Three kettles: every check before the first change.
4. Her 6000: oldest order first, and pay returns what was taken.
5. The 12000 slip: what's owed is added up, never kept twice.
6. O-2's due day: a check that takes the day.
7. Day 40: a mark, so each late order counts once.
8. Leo's defaults: a rule that buy asks.
9. The month: traced by hand.
10. The fee: a second rule, added at the mark.
11. Two screens: one lock on the shop.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

For each change, name the classes that change and the ones that don't, before any detail.

### Block on money overdue, not on a count {#overdue-rule}

"Block a user when the money overdue passes a limit, not when the defaults pass a count. How would you add that?"

{{figure: twist-new-block-rule}}

A second BlockPolicy, MaxOverdue for example, blocks when the money still owed on marked orders passes an amount. buy, pay, the check, Order and MaxDefaults stay as they are.

It isn't one new class only. The rule reads only the account, so Account needs a method that adds up what is overdue. Shop needs a way to put the new rule in, and PayLater one more call.

### An item given back before it is paid {#returns}

"A user returns an item before paying. What changes?"

{{figure: twist-returns}}

Shop gains a return method. Its checks come first, as in buy; then the stock goes back up, and the order's total and balance go down. Order remembers what was returned.

Account, its sums and both rules stay. Settle one rule before any code: money already paid beyond the new total is handed back or kept as credit. A marked order keeps its default.

### An order paid in three parts {#three-parts}

"An order may be paid in three equal parts due a month apart. How do you add it?"

{{figure: twist-installments}}

Order gains three parts, each with an amount, a due day a month apart and its own mark. Order.pay fills the earliest part first, and the check looks at each part. Account, Shop.pay and both rules stay. Shop.buy stays if Order makes its own parts. Order.status then reads all three.

An order of 5000 paid in three equal parts is 1666 and two thirds each, which cents can't hold. Say where the extra cents go: 1667, 1667 and 1666 puts them in the first two parts. Whether one missed part is one default, or makes the whole order a default, is a rule to settle first.

### A lock for each user {#lock-each-user}

One lock makes users who share nothing wait for each other. A lock for each account lets them run together. But two things are shared. The shelf is one.

{{figure: user-locks}}

Say it's day 5 and Leo, with 8000 of credit, asks for the last lamp in the same second as Maya. In {{fig:user-locks}} each holds only their own account's lock. Both see one lamp, both take it, and the shelf shows -1.

The order numbers are the other. Both buys can count 1 order and both name theirs O-2, and the second hides the first in the shop's map. So the number, and the map itself, need a small lock of their own. Each item needs its own lock, taken after the account's, always in that order. Two buys that took them in different orders could each wait for the other for ever.

check_defaults walks every order, so it still needs every account's lock. One lock on the shop is the simpler place to start.

### What a restart loses {#restart}

Everything is in memory, so a restart loses it all. A database version saves the items with their stock, the accounts with limits and defaults, and the orders with balance, paid and the mark.

The mark matters most: lose it, and the next check counts the same order again. A buy writes the stock and the order in one transaction, a group of writes that all happen or none do, so a crash can't leave one without the other.

### In a machine coding round {#coding-round}

You have two hours, and code that has to run. Write a file for each job, in Java and in Python. The Python reference keeps the data classes in `models.py`, both rules in `policies.py`, the shop in `shop.py` and the class the tests call in `solution.py`.

{{timeplan}}

Get buy right first, with every check before any change, then payments, then the check and its mark. The fee should take minutes. Keep time for a demo and a live change.

Write a demo that prints the month, day by day. Expect "why no counter of what's owed?" (step 5), "where does a new rule for blocking go?" (step 8), and "what if two buys come at once?" (step 11).

### In an implementation round {#stage-by-stage}

The work comes in four parts, each adding to the last.

Purchases is steps 1 to 3. Its tests that catch people are spending exactly the credit left, a refused buy that uses a number, and cents past 32 bits. Payments is steps 4 and 5: paying more than is owed, and paying one cent at a time.

Defaults is steps 6 to 9: the due day itself, a check run twice, and a late payment that leaves the default. Fees is step 10: the fee in force at the check, and credit below 0.
