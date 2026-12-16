## The question {#question}

Design the core of an app where friends share expenses. Whoever pays for something logs it and says who shares it. The app says who owes whom, to the cent, takes an expense back when it was a mistake, and suggests how everyone can settle up.

{{figure: trip}}

We'll follow one trip. Nia, Omar and Lena have a pizza, a taxi and a coffee between them. Then Theo joins them, and pays for a boat ride without getting on. Amounts are in cents, so a 10.00 pizza is 1000.

On the last day the pizza place gives the money back, so Nia deletes the pizza. Then everyone wants to settle up.

Here's one problem to keep in mind. The pizza doesn't divide evenly among three people, so one cent is left over. The day Nia logged it, the app gave that cent to the first person listed, who was Nia. Then the app was updated, and now the odd cent goes to the last person listed, Lena.

{{figure: two-days}}

Nia deletes the pizza. If the app splits it again and subtracts that, Nia ends up owing Lena a cent, for a pizza that nobody paid for in the end. What should the app have kept on the day it was logged? Step 8 answers it.

## What we're building {#scope}

Ask before you draw a class, because these answers decide most of the design.

| You ask | They say |
|---|---|
| What unit is money in, and must people be added first? | Whole cents. Nobody signs up: a name exists once an expense uses it. |
| When the amount doesn't divide evenly, who carries the odd cents? | Everyone owes the rounded-down share. The first people listed owe one cent more each, until none are left. |
| Can the payer be one of the people sharing? | Yes, or not. A payer's own share is owed to nobody. |
| What does a balance mean, and which sign is which? | What you paid minus your shares. Above 0, the group owes you. All the balances add up to 0. |
| When I ask what Omar owes Nia, do debts through other people count? | No. Only bills between those two, one side taken from the other, and never below 0. |
| What happens with an expense that makes no sense? | The answer is -1, never an error. Nothing changes, and no id is used up. An id is the number an expense gets: 1, then 2, and so on. |
| What does deleting do, and what about deleting twice? | Everything is as if the expense had never been logged. The second delete says false, and no id is used again. |
| How should the final payments be chosen? | Whoever owes the most pays whoever is owed the most, again and again. Names in alphabetical order break a tie. |

So we build four things.

- An expense can be split equally, by exact amounts or by percentages. Each way gets a method of its own for the app to call.
- Anyone can ask what the group owes them, and what one person owes another.
- An expense can be taken back.
- The app suggests a short list of payments that settles everyone.

Two promises sit above the rest. No cent is ever lost or made up. And a new way to split never touches the code that keeps the balances.

We leave out sign-up, receipts and comments. There is one group and one currency for now. No real money moves, since the app only keeps score.

## Step 1: Start with a list of expenses {#one-list}

Nia pays for the pizza, and by the end of the trip nobody agrees on who paid for what. Nothing has written it down.

> Think first: Of all the nouns in the question, which ones need a class now, and what would a User do that a name doesn't?

The prompt, the question as we were given it, talks of users, groups, expenses, splits and payments. It's tempting to draw a class for each. Give one only to a noun that has something to remember or something to do.

{{figure: nouns}}

A user has neither. Nobody signs up, so a user is only a name. Groups and payments can wait, because there's one group and we only keep score.

An expense has to be remembered: who paid, how much, and who shares it. So the design starts as two classes. Expense is one line in a notebook. ExpenseBook, the class that callers talk to, is the notebook: it keeps the list.

Ask for Nia's balance, and ExpenseBook walks the list. It adds what Nia paid, and takes away Nia's share of each bill.

Could we keep only a balance for each person, with no expenses? No. A balance can't say what was paid or who shared it, and logging that is the job.

For now ExpenseBook does all the work, and walks the whole list for every question. The very first bill already stops it: three people share the pizza, and 1000 doesn't divide by three.

## Step 2: Share out every cent {#whole-cents}

Split the pizza, and a cent goes missing. A third of 10.00 is 3.33, and three of those make 9.99. Nia paid 10.00, so one cent of it is in nobody's share.

{{figure: pizza@rounded}}

> Think first: Split 1000 cents among three people. What does each owe, and where does the odd cent go?

Each share was rounded alone, so nothing makes them add up. Rounding up instead only moves the problem, and Nia would get two cents too many.

First, keep money as a whole number of cents. Code usually stores a decimal as a floating-point number, and that can't hold most cent amounts exactly: 0.1 + 0.2 doesn't come out as 0.3. Each sum is a hair off, and over many bills the totals drift.

Whole cents alone aren't enough, since three shares of 333 still lose one. So divide once, and everyone owes 333 with 1 left over. Then deal out what's left, one cent each, to the first people listed.

{{figure: pizza}}

Nia is first, so the shares are 334, 333 and 333. They add up because of how they were made, so we never have to check.

A rule like "the shares add up to the amount" is an **invariant**: it's true before and after every call. The rest of the design leans on this one.

Should the payer take the odd cent instead? That adds up too. But the payer may not be sharing the bill, and would then owe a cent for nothing.

Making shares is a job of its own, so it gets a class, Splits. Give it an amount and some people, and it says what each person owes.

The order of the names now decides who pays the odd cent. But Splits believes whatever it's handed, and the next bill is typed on a phone, in a moving taxi.

## Step 3: Check before anything is written {#check-first}

Omar logs the taxi, 600 cents, and the name Omar goes in twice: Nia, Omar, Omar. That's 200 each. But Splits keeps the shares in a map, which holds one value for each name. The second Omar is written over the first, and 200 cents are gone.

{{figure: twice@asked}}

> Think first: Omar is listed twice on one bill. What comes back, and what has changed in the book by then?

We could give Omar both shares, and the sum would be right. But that hides what is almost always a slip, and we were told to refuse it.

So Splits checks first. The payer needs a name, and the amount must be above 0. Someone must be sharing, nobody may be nameless, and no name may come twice.

{{code: Splits.peopleOk}}

The check must come before any write. Say we added the expense, then checked it, then removed it. Its id would already be used, and anyone who asked in between would see it.

So Splits gives back finished shares, or nothing at all. ExpenseBook writes only when it has shares in its hand.

{{figure: twice}}

Here is the even split, with the check on its first line.

{{code: Splits.equal}}

A refused bill leaves nothing behind, since nothing had started. The caller gets -1, and the next good bill gets the next id.

Every expense on the list now makes sense. But ExpenseBook splits all of them again, each time someone asks a question.

## Step 4: Keep a running total for each person {#running-totals}

Omar logs the taxi again, properly: Omar paid, and Nia and Omar share it. Nia opens the app five times over breakfast, with nothing new logged. Each time ExpenseBook splits the pizza and the taxi again, to reach the same answer.

> Think first: Nia asks for a balance five times, and nothing has been logged in between. What would you keep, so it isn't worked out five times?

On one trip even this is fast, so we could leave it. Here's what each way costs.

| Option | Verdict |
|---|---|
| Walk the list on every question | Works at a cost: there's one copy of the truth, but every question splits every bill again |
| Keep a total for each person, moved when a bill is logged | Our pick: a balance is one number to look up, and each bill is split once |

When a bill is logged, the payer's total goes up by the whole amount. Then each sharer's total goes down by their share.

{{figure: totals}}

The taxi brings Nia down and Omar up, by 300 each. Every bill adds its amount once and takes it away once, so the totals always add up to 0.

Keeping totals isn't Splits' job, so it gets a class too. A **ledger** is an old word for the books, the one place that holds every expense and every total. Our Ledger takes over the list, and it gives out the ids.

Ledger is handed finished shares, and never asks how they were made. Splits knows no totals. ExpenseBook stands in front and passes the shares from one to the other.

{{code: ExpenseBook.log}}

{{figure: map@running-totals}}

Why not let Splits add the shares to the totals itself? Because every new way to split would have to get the totals right too, and you couldn't test a split without the books.

Answering Nia is now one line.

{{code: Ledger.balance}}

The totals are a second copy of what the bills say, so every change must move both. And a total is one number. Nia's says the group owes Nia 366. It doesn't say who.

## Step 5: Keep what each pair owes {#pair-debts}

Omar pays 300 for Lena's coffee, and Lena asks, "What do I owe Nia?" Only bills between those two count, so the answer is Lena's share of the pizza, 333. Our totals can't say that.

{{figure: three-bills@by-totals}}

> Think first: You know each person's total. Can you work out what Lena owes Nia?

A total mixes everyone together, and you can't unmix it. Lena's -633 is owed to two people. Omar's total is even above 0, yet Omar still owes Nia some of the pizza.

So keep one more number for each pair, with a direction: what this person owes that one. Each share adds to the debt from the sharer to the payer. A payer's own share is no debt, so skip it.

{{figure: three-bills}}

Now take Omar and Nia. The pizza made Omar owe Nia 333, and the taxi made Nia owe Omar 300. To answer, subtract one from the other, and never go below 0. Omar owes Nia 33, and Nia owes Omar nothing.

{{code: Ledger.owes}}

That's one more thing to move on every change. Totals could be added up from the pairs, so we keep both only so that a balance is ready when someone asks.

Both sets of numbers rest on one way to split, though: evenly. Not every bill is like that.

## Step 6: Let people type the shares {#typed-shares}

Nia wants to pay for everyone at the museum, 1000 in all. Omar's ticket costs less than Nia's, and Theo, who has just joined them, gets in cheapest. Our app can only split evenly, so it would charge Theo for part of Nia's ticket.

> Think first: A bill arrives with each person's share typed in. Which of your classes change, and which don't?

What goes in is new, since people now type what each one owes. What comes out isn't: a whole number of cents for each person, adding up to the amount.

{{figure: rules}}

So it's one more method on Splits. It makes the same checks, then three of its own: one share for each person, none below 0, and a sum that is exactly the amount.

{{code: Splits.exact}}

If the typed shares fall short, don't hand the rest to the first person. The odd cents of a division are ours to place. A wrong sum is a typing mistake, so refuse it.

Ledger sees finished shares, as before, and doesn't change at all. If it had to know how each bill was split, every new way would open the class that holds everyone's money.

An interviewer may ask where the interface is. An interface is a type that only names the methods a class must have; Python calls it a protocol. Ours would have one method, and ExpenseBook would take any rule that has it.

```java
interface SplitRule {
    // gives back null, meaning nothing, when the bill must be refused
    Map<String, Long> shares(String payer, long amount, List<String> people);
}

// in ExpenseBook, for every kind of split
int addExpense(String payer, long amount, List<String> people, SplitRule rule) {
    return log(payer, amount, rule.shares(payer, amount, people));
}
```

```python
class SplitRule(Protocol):
    # gives back None, meaning nothing, when the bill must be refused
    def shares(self, payer, amount, people): ...

def add_expense(self, payer, amount, people, rule):
    # in ExpenseBook, for every kind of split
    return self._log(payer, amount, rule.shares(payer, amount, people))
```

An equal rule would hold nothing, and a typed one would hold its typed shares. That's the **strategy pattern**: one job done by rules you can swap, each a class with the same method.

Our code uses plain methods. We were asked for three of them, one each for equal, typed and percentage splits, and no rule has anything to remember afterwards. Reach for the interface when rules carry settings, or come from somebody else's code.

The price is one more method on ExpenseBook for each new way. The museum turns out to be closed, so nothing is logged after all.

Typed shares either add up or they don't. The last way to split is trickier: percentages can add up to 100 and still lose a cent.

## Step 7: Split by percentages {#percents}

Theo pays 1001 for the boat but stays ashore, so Theo is down for 0 percent. The others agree on 33, 33 and 34. We round down, one cent is left, and our rule gives it to the first person listed. That's Theo, who never got on.

{{figure: boat@down}}

> Think first: Someone on the bill is down for 0 percent, and one cent is left over. Who gets it?

Being down for 0 percent means owing nothing, and one cent isn't nothing. So the odd cents go only to people above 0 percent, still in list order. Theo is passed over, and Nia takes it.

{{figure: boat}}

The rest is the pizza again. The percentages must be whole numbers, none below 0, that add up to 100. Multiply first, divide by 100 and round down, then deal out what's left.

{{code: Splits.percent}}

Is one pass down the list always enough? Yes. Rounding down costs each person less than one cent, and costs someone at 0 percent nothing. So the cents left over are always fewer than the people who may take one.

Multiplying first makes a big number in the middle. In Java the amount is a `long`, a whole number with room for huge values, so keep the product one too. An `int` is smaller. On a large bill it would overflow, which means running out of room and turning into a wrong number.

Every kind of bill can go in now, but none can come out. And Nia has just been given the pizza money back.

## Step 8: Take an expense back {#take-back}

This is the problem from the start. To delete the pizza, the app splits it again to learn what to subtract. But the odd cent now goes to the last person listed, so Nia ends up a cent short and Lena a cent over.

The boat is worse. It can't be split again at all, because nobody kept the percentages.

> Think first: Nia deletes the pizza. Exactly what do you subtract, and where do you get it from?

{{figure: split-again}}

One cent has moved between two friends, for a pizza that never happened. The totals still add up to 0, so that check doesn't notice.

Splitting again asks what we would do today. We need what we did then.

| Option | Verdict |
|---|---|
| Split it again and subtract that | Wrong: the boat's percentages are gone, and a changed rule leaves a cent behind |
| Drop the expense, and add up all the others again | Right, if each bill keeps its shares, but one delete walks the whole trip |
| Keep the finished shares, and apply them the other way | What we do: it needs no rule and no percentages |

So an expense keeps what it did: its finished shares, in cents, in place of the list of people. Taking it back runs the same sums with the sign turned round. The payer's total goes down by the amount, each sharer's goes up by their share, and each pair's debt shrinks by it.

{{figure: four-totals}}

In {{fig:four-totals}} Nia's total loses the 1000 and gets 334 back. All four totals end where the taxi, the coffee and the boat alone would put them.

One method does both jobs, with a sign of 1 to log and -1 to take back. So logging and undoing can't drift apart.

{{code: Ledger.record}}

{{code: Ledger.apply}}

{{figure: map@take-back}}

Each expense now holds a number for every sharer, and those numbers must never change once it's logged. The trip has bad signal, though. Nia taps Delete, nothing seems to happen, and Nia taps it again.

## Step 9: Delete it only once {#delete-twice}

Nia's second tap takes the pizza back again. Nia drops to -1297, while Omar and Lena each gain their share a second time. The totals still add up to 0, so nothing looks wrong.

> Think first: The same delete arrives twice. What comes back the second time, and how does your code know?

Turning the button off after one tap won't save us. A phone that gets no answer can send the same request, its message to the server, again by itself. So the books need to know that an expense is already gone.

| Option | Verdict |
|---|---|
| Remove it, and number the next expense from how many are left | Breaks: three are left, so the next one is number 4, which is the boat |
| Remove it, and number from a counter that only goes up | This would pass: a second delete finds nothing, and nobody has asked for history |
| Keep it, marked as no longer live, with the same counter | Our pick: a shared-money app will soon be asked what was removed |

So each Expense gets one flag, a true-or-false mark called `live`.

{{code: Expense}}

A delete looks the id up. If there's none, or it isn't live, the answer is false and nothing moves. Otherwise it applies the shares the other way and turns the flag off.

{{code: Ledger.reverse}}

{{figure: second-tap}}

The expense stays in Ledger's map of expenses, so its id always means the deleted pizza.

{{figure: id-life}}

Deleted expenses stay in memory, but a trip has a few hundred at most.

The books are right now. But five debts are still open between four friends, and they fly home tomorrow.

## Step 10: Settle up in a few payments {#settle-up}

Nobody wants to make five payments. Nia and Lena each owe both of the others, and Omar owes Theo. Omar would collect 600, only to hand on 330 of it.

{{figure: five-debts@pairs}}

> Think first: Five debts are open between four friends. What do you need to know to settle them in fewer payments, and what can you ignore?

To settle, it no longer matters who paid for whom. Only the totals do.

{{figure: five-debts}}

We were given the rule. Whoever owes the most pays whoever is owed the most, as much as settles one of them. Then look again, until everyone is at 0.

{{figure: rounds}}

Lena owes the most, so Lena pays Theo and is done. Nia pays Theo the rest, and then pays Omar. That's three payments, not five.

Each payment brings at least one person to 0, and the last one brings two. So a group of n people needs at most n - 1 payments. For four friends, that's three.

| Option | Verdict |
|---|---|
| Let every pair settle its own debt | Works at a cost: nobody pays a stranger, but it takes five payments here |
| Search for the fewest payments possible | Works at a cost: the search grows very fast with the number of people, often to save nothing |
| Let whoever owes most pay whoever is owed most, again and again | The rule we were given: few payments, quickly found |

This is a **greedy algorithm**: it takes the best-looking choice each time, and never looks ahead. It isn't always the fewest payments, and *Is it the fewest payments?* in Go deeper shows when.

Suggesting payments gets a class of its own, Settlement. Ledger hands over the totals through one small method, `balances`. Settlement works on its own list of them, and never writes back. Nobody has paid yet, so the books don't move.

{{code: Settlement.payments}}

When two people owe the same, the name that comes first goes first. Without that rule, the order would depend on how a map happens to list its names, and the same books could suggest different payments.

{{figure: map@settle-up}}

Someone may now be told to pay a friend they never shared a bill with. So the app should say that these payments stand in for the debts between pairs.

All of this has assumed one call at a time. But the trip has four phones.

## Step 11: Log from two phones at once {#two-phones}

Before anyone pays, Omar logs an ice cream and Lena logs the parking, in the same moment. Nia shares both. Both are accepted. Afterwards the totals add up to 200, not 0, and no later call will put that right.

> Think first: Two phones log a bill that Nia shares, in the same moment. What can go wrong with Nia's total?

Adding to a total is two steps: read it, then write it. On a server, each phone's call can run on its own thread, a line of work that runs beside the others. So one call can slip in between another's two steps.

{{figure: same-moment}}

Both calls read -631. Omar's takes its share away and writes the answer. Lena's takes its share from what it read, and writes over Omar's. So Omar's 200 is gone.

That's a **race condition**: the result depends on which of two callers gets there first. The id has the same trouble. Both can read 5 as the next one, and then one expense replaces the other.

Step 9's flag isn't safe either. Two deletes of one bill at the same moment can both see it live, and both take it back.

So let one caller in at a time, with a lock: something only one thread can hold, while the others wait for it. How much should it cover?

| Option | Verdict |
|---|---|
| Maps and a counter that are each safe for many threads | Breaks: each update is safe, but one bill moves several totals, and someone can settle in between |
| A lock only around the sums in `apply` | Breaks: two deletes still both see the expense live before either gets in |
| A lock for each person | Works at a cost: a bill needs several, always taken in the same order, or two bills wait for each other for ever |
| One lock on Ledger, held for the whole call | Our pick |

Every method of Ledger takes it. Logging holds it from the new id to the last total, and deleting holds it from the look at the flag until the flag is off.

In Java, every object has a lock built in. `synchronized` on a method holds that lock until the method returns. In Python, Ledger makes a lock when it's built, and `with` holds it until the block ends.

```java
synchronized int record(String payer, long amount, Map<String, Long> shares) {
    Expense expense = new Expense(nextId++, payer, amount, shares);
    expenses.put(expense.id, expense);
    apply(expense, 1);
    return expense.id;
}

synchronized Map<String, Long> balances() {
    return new HashMap<>(totals);
}
```

```python
def record(self, payer, amount, shares):
    with self.lock:  # threading.Lock(), made in __init__
        expense = Expense(self.next_id, payer, amount, shares)
        self.next_id += 1
        self.expenses[expense.id] = expense
        self._apply(expense, 1)
        return expense.id

def balances(self):
    with self.lock:
        return dict(self.totals)
```

`record` only gains the lock, but `balances` also changes what it gives back. In step 10 it handed over Ledger's own map, the one every bill writes to. Settlement would read that map after the lock was let go, perhaps with a bill half logged. So `balances` now makes a copy while it holds the lock, and hands that over.

Splits and Settlement keep nothing between calls, so they need no lock.

{{figure: one-waits}}

Omar's bill goes first and Lena's waits. Both shares come off Nia's total, each bill gets its own id, and the totals add up to 0.

The price is that bills on one trip are logged one at a time. Each takes a few additions in memory, so nobody notices. The whole code at the end of this page leaves the lock out on purpose, since its tests make one call at a time.

## The final design {#final}

Here's the whole system.

{{figure: map}}

ExpenseBook is all the callers see, and it holds no rule of its own. On a new trip, Lena pays for breakfast, and then Omar asks how to settle. Follow one bill and one question through every class.

{{figure: breakfast}}

Each class has its own reason to change. A new way to split opens Splits, a new way to settle opens Settlement, and neither one writes a total.

## In the interview {#interview}

Talk the design through. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: cents, the odd cents, what a balance means, what's left out |
| 12 | Steps 1 to 3: the first classes, shares that add up, checks first |
| 7 | Steps 4 and 5: totals and pairs |
| 6 | Steps 6 and 7: two more ways to split |
| 7 | Steps 8 and 9: taking back, and only once |
| 5 | Step 10: settling |
| 3 | Step 11: two phones |

Write the even split and `apply` in full, since those two hold the cents and the undo. The rest can be a name and a line of talk.

Trace the pizza aloud before anyone asks: the three shares, the totals after it, and the totals after a delete. Add them up each time.

If time runs short, speak the settling rule instead of writing it. Then expect a push or two, such as several groups or two currencies. Go deeper answers them.

What each level should show:

{{levels}}

## Recap {#recap}

We started with a notebook, and let each bill break it.

1. Nobody remembers who paid: a list of expenses.
2. A cent goes missing: whole cents, divided once, with the rest dealt out in order.
3. A name typed twice: check first, and write only finished shares.
4. The same sums again and again: a running total for each person.
5. "What do I owe Nia?": a debt for each pair.
6. Tickets at different prices: another way to make the same finished shares.
7. A cent for someone at 0 percent: pass them over.
8. An undo that leaves a cent behind: keep the shares, and turn the sign round.
9. A second tap on Delete: a flag that says it's gone.
10. Five debts among four friends: settle from the totals, biggest first.
11. Two phones at once: one lock, held for the whole call.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

The first three are changes an interviewer may ask for. For each, start with the classes that change and the ones that don't.

### Two shares for the couple, one for the friend {#couple}

"Someone asks to split by shares, like two for a couple and one for a single friend. What changes?"

{{figure: twist-new-split}}

Splits and ExpenseBook get one more method each. A person owes the amount times their shares, divided by all the shares and rounded down. The odd cents go in list order to people with a share.

Ledger, Expense and Settlement stay as they are. Deleting such a bill works with no new code, because it kept its finished shares. If more ways will come from other teams, now is the time for step 6's interface.

### A person in several groups {#several-groups}

"People now belong to several groups, and each group has its own balances. How do you fit that in?"

{{figure: twist-groups}}

Group is a new class: a name, its members, and a Ledger of its own. ExpenseBook finds the group, so every call must name one. Splits, Settlement and Ledger stay the same.

A person is the same name everywhere, but a balance means something only inside one group. Nia may be owed money on the trip and owe the rent at the flat. So settling stays within a group.

Each Ledger has its own lock, so two groups never wait for each other. Each also counts its own ids, so a delete names the group as well.

### A trip with two currencies {#two-currencies}

"Some trips use two currencies. Where does that touch the code?"

{{figure: twist-money-type}}

Give amounts a type of their own. Money holds an amount and its currency, and refuses to add two different ones. Expense keeps a Money, and Ledger keeps its totals and debts for each currency.

The rules in Splits still share out a whole number, now of the currency's smallest unit. Settlement runs once for each currency, so a debt in pesos is never paid off against one in dollars.

While totals stay in each currency, a delete needs no exchange rate. If they want one final sum, convert when they settle, and keep that day's rate with the suggestion.

If the books must be in one currency, convert the amount once, on the day it's logged. Split that, and keep those shares. A delete then takes back exactly them, whatever the rate is by then.

### Logging a payment, and editing an expense {#paid-back}

Lena really does pay Theo the 640. How does the app learn that? It needs no new sums. Log it as an expense that Lena paid and Theo alone shares.

{{figure: pay-theo}}

Lena's total goes to 0, as it should. The pairs read oddly, though: Lena still owes Omar, and now Theo owes Lena. Both are true of the bills, and neither needs paying. Once people settle by totals, show them totals.

An edit is a take-back and a new log. Make the new shares first, so that a bad edit changes nothing. Then do both under one hold of the lock, or someone may settle in the gap between them. If the take-back says false, the bill was already gone, so stop there.

So the edit holds the lock while it calls `reverse` and `record`, and each of those takes it too. Java lets a thread take its own lock again. In Python, make it `threading.RLock()`, or the second take waits for ever.

The edited bill comes back with a new id. If the app must keep the old one, put the new expense under the old id instead of asking for the next.

What if two people pay one bill together? Then Expense keeps what each person paid, beside what each one owes. A new check makes sure the amounts paid add up to the bill. From both lists, `apply` moves the totals: up by what you paid, down by your share. The ways to split and Settlement stay the same.

The pairs need a rule, since a sharer may now owe two people. Compare what each person paid with their share. Then go through the names in order, and let those who are short owe those who are over.

Say dinner is 900 for Nia, Omar and Lena, and Nia pays 500 and Omar 400. Lena is 300 short, Nia is 200 over and Omar 100. So Lena owes Nia 200 and Omar 100. Keep those debts on the expense as well, so that a delete never has to run the rule again.

### Is it the fewest payments? {#fewest}

Not always. On another trip, five friends end with the totals below. Our rule takes four payments, and three will do.

{{figure: five-people}}

By hand, you'd see that Omar's 300 matches Ravi's exactly. Those two settle alone, and Nia pays the other two.

To do that for any trip, put everyone who isn't at 0 into separate groups that each add up to 0. With n people in k groups, n - k payments are enough. So the most groups gives the fewest payments: here, five people in two groups need three.

Finding the most groups means trying sets of people, and the number of sets doubles with each person. For a trip, one payment saved isn't worth it.

Our own rule looks through everyone for each payment. With thousands of people, keep two [heaps](pattern:heap), piles that always have the biggest item on top. One holds people who owe, the other people who are owed. The payments come out the same.

### When the books live in a database {#saved-books}

A lock in memory covers one server. With several, save the expense, its shares, the totals and the pair debts in one transaction: a group of writes that all happen, or none do. The database gives out the ids too.

A transaction alone doesn't stop step 11's races. Two habits do.

- Move a total or a pair debt by telling the database to add to it, never by reading it and writing it back.
- Delete by flipping `live` only if it's still on. Take the shares back only if that flip happened.

A phone that loses its signal will send the same bill again. So the phone makes up an id for the request and sends it along each time.

Save that id in the same transaction, in a column that refuses the same value twice. Of two copies, only one can be saved. The other writes nothing, reads the first one's answer and gives that back.

The saved shares also give you a check. Each night, add up the bills that are still live, and compare with the totals and the pair debts. If they differ, trust the shares.

### In a machine coding round {#coding-round}

A machine coding round gives you about two hours, and the code has to run. Use one file for each job, named after the job, since the reviewer sees the file names before any code.

- The class the callers use: `solution.py`, or `ExpenseBook.java`.
- The ways to split: `splits.py`, or `Splits.java`.
- The books: `ledger.py`, or `Ledger.java`.
- One expense: `models.py`, or `Expense.java`.
- The payments: `settlement.py`, or `Settlement.java`.

{{timeplan}}

Get equal splits and both kinds of total right first, since everything else leans on them. Keep the shares on the expense from the start, and deleting will take minutes. Settling comes last. Besides its own class, it should change nothing but ExpenseBook, plus one method on Ledger that hands out the totals.

Write a small demo of the trip. Log the four bills, and print every total and their sum after each. Then delete the pizza, and print the payments. The reviewer runs that first. Then expect these.

- "Where would I add a new way to split?" In Splits, as step 6 did. Ledger stays closed.
- "Why is there no User class?" Ask what it would do, as step 1 does.
- "Why keep the shares, when you could work them out?" Delete the pizza after a rule change, from step 8.
- "Can a refused bill change anything?" Show that the shares come first, from step 3.

### In an implementation round {#stage-by-stage}

An implementation round hands you the work in four parts, each adding to the last. The code in the steps is the finished version, so leave out what a later part adds.

**Equal splits** is steps 1 to 5. Logging does a little work for each sharer, and a balance or a debt reads one or two numbers. These tests catch people:

- a payer who isn't sharing, and a bill paid for one other person
- fewer cents than people, where someone owes nothing
- a refused bill between two good ones, whose ids must still be next to each other
- amounts too big for an `int`

**Other ways to split** is steps 6 and 7. These tests catch people:

- typed shares that are a cent short, and a share of 0
- a list of shares or percentages that isn't as long as the list of people
- someone at 0 percent listed first, with cents left over

**Deleting** is steps 8 and 9. It costs as much as logging did. These tests catch people:

- deleting twice, and deleting an id that was never given out
- a new bill after a delete, which must get a new id
- deleting a bill that was split by percentages

**Settling** is step 10. Each payment looks through everyone once. These tests catch people:

- two people who owe the same, where the first name in the alphabet goes first
- asking twice, which must give the same list
- nobody owing anything, which is an empty list
