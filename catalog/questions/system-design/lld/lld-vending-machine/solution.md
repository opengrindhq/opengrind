## The question {#question}

Design a vending machine. It sells snacks from numbered slots, takes coins, and gives change. It refuses a sale when a slot is empty or the money is short, and staff restock it.

{{figure: machine}}

We'll follow one morning, and one dollar. Omar, who looks after the machine, fills slot 1 with three bags of chips at 70 cents each, and slot 2 with two packs of gum at 55. Slot 3 stays empty.

Ben buys gum. Then Mia puts in a dollar and picks the chips. All money here is whole cents, so her dollar is 100.

Here's one problem to keep in mind. After Ben's sale, the machine holds one quarter and three dimes. That's 55 cents. It owes Mia 30, as {{fig:owed}} shows, and the rule we're given pays change largest coin first.

What should the machine do with her dollar? Step 5 answers it.

{{figure: owed}}

## What we're building {#scope}

Ask before you draw a class. These answers decide most of the design.

| You ask | They say |
|---|---|
| Which coins does the machine take? | 5, 10, 25 and 100 cents: a nickel, a dime, a quarter and a dollar coin. Anything else is refused. |
| Where does change come from, and which coins does it use? | From the coins the machine holds, with the coins just paid among them. Largest coin first, as many as fit. |
| What if that can't pay the change exactly? | Refuse the sale, even when another mix of coins would have worked. |
| What happens to the money when a sale is refused? | Nothing changes. It stays for another try, or for cancel, which hands it back. |
| What does a restock do to the items already in the slot? | They stay, and the new price covers all of them. A price must be a multiple of 5, above 0. |
| What comes back when something is wrong? | Nothing throws. A refused sale says -1, and a bad coin or restock says false. |
| Will there be other ways to pay? | Yes. Start with coins, and expect prepaid cards. |
| Can two people use it at once? | Design for one call at a time. Then be ready to say what breaks with two. |

So we build four things.

- Staff fill a numbered slot, set its price, and load coins for change.
- Customers put in coins, buy one item, and get change from the coins the machine holds.
- A sale that can't be finished is refused, and cancel hands the coins back.
- A new way to pay can be added without changing how a sale works.

Two promises sit above the rest. A refused sale changes nothing. And every coin is either the customer's or the machine's.

We leave out the names and pictures of the items, the motor, the display and the keypad. Paper money and logins for staff are out too.

## Step 1: Start with one slot {#slot}

Omar puts three bags of chips in slot 1 and wants 70 cents for each. Nothing in our design yet remembers the price, or how many are left.

> Think first: Of the nouns in the prompt, which one needs a class first, and why not the snack?

The prompt is full of nouns, and it's tempting to draw a box for each. Give a class only to a noun that has something to do.

{{figure: nouns}}

What would a bag of chips do? Nothing. The next bag is just the same, so a bag is one off a count.

Chips and gum don't need a class each either. They differ by a price and a count, and both belong to the place they're sold from.

So the first class is Slot. The machine gets a class too, when a requirement needs it.

A slot keeps its number, its price and its count. It takes a restock, says whether it's empty, and gives up one item.

{{code: Slot}}

The cost: all the items in a slot are alike. If bags had different dates, and the oldest had to go first, we'd need an object for each bag.

A slot also believes whatever it's told. And it can't know that slot 4 doesn't exist.

## Step 2: Refuse a bad restock {#shelf}

Omar's finger slips, and he types slot 4 on a machine with three. Then he types 72 cents for the chips, and no coins we take could ever pay the last 2.

> Think first: Omar types slot 4, then a price of 72. Who should notice each mistake, and what comes back?

Slot 4 can't complain, because there is no slot 4. So add the class that knows which slots there are: Shelf. It holds them in a list, with slot 1 first.

Every restock comes to the shelf before it reaches a slot. A small method, `find`, returns the slot with that number, or nothing. Then the shelf checks the price and the count, and only then does the slot change.

{{figure: restock}}

{{code: Shelf.restock}}

A bad restock returns false and changes nothing. A good one sets the price for everything in the slot, and adds to the count. We asked about that: the bags already there get the new price too.

One more class stands in front, VendingMachine. It's what callers use, and it only passes each call along.

The cost: a slot still trusts whoever calls it, so every restock must come through the shelf.

The machine can be filled now, but nobody can pay. Mia is holding a dollar.

## Step 3: Keep the customer's coins apart {#credit}

Mia puts in her dollar, then changes her mind and presses cancel. Say we kept one running total. Ben has already paid 55 for his gum, and Mia's 100 goes in on top, so it says 155. Nothing says how much of that is hers.

{{figure: whose-coins@total}}

> Think first: Ben has paid for his gum, and Mia has put in a dollar. She presses cancel. What must we have kept to get that right?

Until a sale goes through, the coins put in are still the customer's. That money is the **credit**. It has to be kept apart from what the machine has earned.

| Option | Verdict |
|---|---|
| One total for all the money | Breaks: it says 155, and cancel can't tell what to hand back |
| Two numbers, the machine's money and the credit | Works at a cost: cancel knows it owes 100, but not whether that was one dollar or four quarters |
| The machine's money, and a list of the coins put in | Our pick |

{{figure: whose-coins@apart}}

So add CoinPayment, which holds the coins of the sale in progress, in a list named `inserted`. Cancel must hand back the coins that went in, and a sale must know which coins it's taking.

A method called `total` adds up the list when someone asks. Cancel works out that sum, empties the list, and returns it.

{{code: CoinPayment.refund}}

Mia gets 100 back, and Ben's 55 cents never moved.

The cost is that money now lives in two places, so a sale has to move coins from one to the other.

Say Mia buys chips after all, at 70. She'll be owed 30 cents, and the machine's side is still only a number.

## Step 4: Count the machine's coins by value {#coin-box}

Go back to Ben, the first customer of the day. He put in two quarters and three dimes, 80 cents, for gum at 55. That's one quarter too many, and the machine started the day with no coins at all.

> Think first: Ben is owed a quarter by a machine that started with no coins. Where does it come from, and what must the machine remember?

It's his own spare quarter. The coins of a sale join the machine's coins first, and the change is then paid out of them all. Pay the change first, and Ben would be refused with his own quarter in hand.

{{figure: ben-change}}

What must the machine remember? One number isn't enough. A machine holding a single dollar has 100 cents, and still can't give anyone 25.

So add CoinBox. It keeps a map, a lookup table, from each value of coin to how many it holds. Two small methods change that count and read it.

{{code: CoinBox.add}}

{{code: CoinBox.count}}

The box is also the one place that says which values are coins. It holds the four in a list named `COINS`, largest first.

{{code: CoinBox.isCoin}}

Now CoinPayment can take a coin. It asks that question first, and a 50 cent coin is refused before it reaches the list.

{{code: CoinPayment.insert}}

After Ben's sale, the box holds one quarter and three dimes. They're worth 55 cents, the price of his gum.

The cost is four counts to keep right, where one number would do.

The box holds 55 cents, and Mia will be owed 30. Is that enough?

## Step 5: Plan the change before a coin moves {#change-plan}

This is the problem from the start. We pay Mia's 30 cents a coin at a time, largest first. A quarter drops into the tray, 5 cents are still owed, and the box has no nickel.

{{figure: stuck@paying}}

> Think first: The box holds one quarter and three dimes, and we owe Mia 30, largest coin first. What happens, and when should we find out?

She has a quarter, and the sale can't be finished. Could we take it back? That needs a second piece of code to undo the first, and the coin may already be in her hand.

So work the change out on paper first. Start with the amount owed. For each value, largest first, take as many as fit and are there, and write the number down. Mia's own dollar counts as one of the coins there, because it joins the box if the sale goes through.

{{figure: stuck@planning}}

If the amount reaches 0, what we wrote is the plan. If anything is left, there's no plan. Either way no coin has moved, so there's nothing to put back.

In the code, `extra` is the list of coins just put in, here Mia's dollar. The answer is how many of each coin to take, or nothing when there's no plan.

{{code: CoinBox.plan}}

Taking the largest that fits, and never going back on a choice, is a **greedy algorithm**. It's the rule we were given, and it has a cost. Three dimes would have paid Mia exactly, and we refuse her all the same.

Having enough money isn't having the right coins. *Change in the fewest coins*, in Go deeper, changes the rule.

Now we know early that Mia's change can't be paid. But nothing yet stops the chips from dropping first.

## Step 6: Check everything, then change everything {#sale}

Mia presses slot 1. We wrote the sale in the order it happens: drop the chips, take the money, pay the change. The chips are in the tray when we learn that her change can't be paid.

> Think first: A sale takes an item, takes coins and pays change. In what order do you check and change, so a refusal leaves no trace?

Split the sale into two halves. The first asks every question, and changes nothing.

1. Does the slot exist?
2. Has it an item left?
3. Do the coins cover the price?
4. Is there a plan for the change?

One no ends it there. Only after four yeses does anything move, as {{fig:two-halves}} shows.

{{figure: two-halves}}

Both halves go in one method, on the shelf. Nothing else lets an item out.

{{code: Shelf.sell}}

The second argument is, for now, always the coin payment. Java calls its type `Payment`, a name step 10 explains. The sale asks it one question, which covers both the price and the change.

{{code: CoinPayment.canPay}}

Here `box` is the machine's CoinBox, which the coin payment was given when it was made. `canMake` only asks whether there's a plan.

After four yeses, the sale takes the item and tells the coins to pay. They join the box, and the box's `giveChange` takes the change out.

{{code: CoinPayment.pay}}

`giveChange` makes the plan again, from the box alone. By then the box holds exactly the coins the question counted, so it's the same plan.

A refused sale hands back nothing at all, and VendingMachine turns that into -1. It can't be 0, because 0 is the change of an exact sale.

Should the machine push Mia's dollar back out? No. We were told her credit stays, so she can pick something else, or add a coin. Cancel is how she gets it back.

The cost: anyone who calls `pay` without asking first can break the machine.

Mia is refused, and her dollar is still inside. So what state is the machine in now?

## Step 7: Read the state, and store no copy of it {#states}

"Which states does your machine have?" the interviewer asks. The usual answer is three words: idle, has money, sold out. Try them on Mia's machine, and more than one is true.

{{figure: one-word@words}}

> Think first: What states can this machine be in between two calls, and where is each one kept?

It has money. Slot 3 is sold out, and slot 1 is full. No single word can say that.

{{figure: one-word@fits}}

So list what can differ between two calls. The credit is empty, or it holds coins. Each slot has items, or none. Both facts are stored already, as a list and a count.

| Option | Verdict |
|---|---|
| One state field for the machine: idle, has money, sold out | Breaks: sold out is true of one slot, and a machine can have money and an empty slot at once |
| A class for each state | Works at a cost: more classes to repeat or share the same checks, for a difference that is one empty list |
| Read the credit and the count | Our pick |

Then draw the credit's two states, and what every call does in both. That drawing answers the question, with no new code.

{{figure: credit-states}}

A class for each state, with the machine handing each call to the current one, is the **State pattern**. It pays off when the same call does something quite different in each state. Here `buy` asks the same four questions in both. With no credit, the coins don't cover the price, so it's refused like any other sale.

The cost is that nothing in our code is called "state". So be ready to draw it. *When a sale stops halfway*, in Go deeper, shows that day.

Mia's credit holds a dollar, and it can stay that way all morning. The box still has no nickel.

## Step 8: Let staff load coins {#load-coins}

Mia's dollar is waiting, and the machine has no nickel. Omar is standing there with four of them. If he uses the coin slot like anyone else, his 20 cents join Mia's credit, and cancel would hand them to her.

> Think first: Omar has four nickels and Mia's dollar is still waiting. How should his coins go in, and what happens when she presses again?

Staff need a way in of their own: `load`, on the box. It refuses a value that isn't one of our coins, and a count below 1. The credit never sees it.

{{figure: rescue@loaded}}

{{code: CoinBox.load}}

Now Mia presses slot 1 again. The same sale asks the same four questions, and this time there's a plan. One quarter leaves 5 cents, no dime fits, and one nickel brings it to 0.

{{figure: rescue@paid}}

She gets her chips and 30 cents. Not one line of the sale changed.

Staff can also ask how many coins of a value the box holds. While Mia's dollar is waiting, it isn't counted, because she may still cancel. It joins the box only when she buys.

The cost is a surprise. More coins don't always help. Under our rule, three dimes pay 30 cents, and the same three dimes with one quarter added can't. Nickels are the safe coin to load.

Each part has been checked on its own. Nobody has followed every coin through the morning.

## Step 9: Follow every coin by hand {#trace}

An interviewer will say "show me it works". With money there's a check you can do with a pen, because no coin may appear or vanish.

> Think first: Mia is refused, Omar loads four nickels, and she presses again. What are the credit, the box and the slot after each?

After each call, write what it returned, the credit, the coins in the box, and the items left. Here `buy(2)` means pressing slot 2, not buying two.

{{figure: trace}}

Slow down at two places. The first is Mia's refused sale, which returns -1 and changes nothing. Her credit is still 100, the box still holds one quarter and three dimes, and three bags are left.

The second is the sale that works, where the bag, the credit, her dollar and her change all move at once.

Then add up. All the money that came in, less all that went out, must be what's still inside.

| | Cents |
|---|---|
| In: Ben's 80, Mia's 100, Omar's 20 | 200 |
| Out: Ben's 25, Mia's 30 | 55 |
| Still inside: the box, with no credit left | 145 |

One dollar, three dimes and three nickels are 145, so no coin was lost or made up. The cost is a few minutes of your round. It finds a coin counted twice, which a test of one call can miss.

The coins are right. But Ravi has no coins at all, only a prepaid card.

## Step 10: Pay with a card, through the same sale {#cards}

Ravi has a prepaid card with 200 cents on it, and he wants chips. All our sale has ever been handed is coins. A card has none, and is owed no change, yet the slot needs the very same checks.

> Think first: What does the sale need to ask of a way to pay, so that a card can be used in place of coins?

Look at what the sale asks of the coins. There are only two things: can you pay this price, and then, pay it. A card can answer both.

{{figure: two-questions}}

| Option | Verdict |
|---|---|
| An `if` in the sale: by coins, or by card | Works at a cost: fine for two, but each new way to pay opens the one method that must never go wrong |
| A second sale method for cards | Works at a cost: the slot checks are written twice, and an item leaves the machine in two places |
| One sale that takes any way to pay | Our pick |

So give those two questions a name, Payment. It's an **interface**: a type that lists the methods a class must have, and says nothing of how they work. Python needs no such type, since any object with both methods will do. Our Python code leaves it out, and the block shows how you'd write one.

```java
interface Payment {
    boolean canPay(int price);

    int pay(int price);
}
```

```python
class Payment(Protocol):  # from typing; optional
    def can_pay(self, price): ...

    def pay(self, price): ...
```

That's the type of the sale's second argument, and the body of the sale does not change.

The card side is two small classes. Cards keeps every card's balance, by name, and a top-up adds to one. CardPayment pays from one of them.

{{code: CardPayment}}

A card payment is made for one sale and then thrown away. The coin payment lives as long as the machine, because the credit has to wait between calls.

{{code: VendingMachine.buyWithCard}}

Here `told` is the small method that turns a refusal into -1, for cards and coins alike.

Leo, the next customer, has just put in his first quarter when Ravi taps his card. The slot gives up a bag, and 130 comes back, the balance left. Leo's quarter is still his credit, and no coin in the box moved.

That's why a card shouldn't be turned into credit first. Its money would mix with Leo's quarter, and cancel would pay it out in coins.

{{figure: twist-cards}}

{{fig:twist-cards}} is what to say when you're asked what changed. This shape is the **strategy pattern**: rules with the same methods in classes of their own, so one can be used in place of another.

The cost: `pay` returns two kinds of number, change for coins and a balance for a card. The caller knows which one it asked for, but the type doesn't say.

Now one bag is left. Ravi wants it, and so does Leo.

## Step 11: Two buyers, one last bag {#two-buyers}

The keypad and the card reader don't take turns. Leo has now put in exactly 70. He presses slot 1 in the same moment that Ravi taps his card, which still holds the 130 left from his first bag. Both sales ask about the slot, and both hear: not empty, one left.

{{figure: last-bag@checks}}

> Think first: One bag is left. Leo presses the slot in the same moment that Ravi taps his card. What does our code do?

Each sale runs on a thread of its own: a line of work that runs at the same time as the others. So the two can overlap, and here both finish asking before either changes anything.

{{figure: last-bag@takes}}

Both pay, and one of them gets no chips. It gets worse: a count of -1 isn't 0, so the slot never looks empty again. It goes on selling nothing to everyone who comes after.

This is a **race condition**: a result that depends on which of two callers gets there first. Checking the count once more, just before taking the bag, makes the gap smaller, but it's still there.

The checks and the changes must be one step that nobody else can enter. That takes a lock, something only one thread can hold while the others wait. Where does it go?

| Option | Verdict |
|---|---|
| Test for a count of 0 or less | Works at a cost: the slot stops selling nothing afterwards, but these two have both paid already |
| A lock on each slot | Breaks: cancel touches no slot, so it can land in the middle of Leo's sale |
| One lock on the machine, held for the whole call | Our pick |

Try the middle one. Leo's sale has asked its questions, and someone presses cancel before it pays. His 70 goes back to him.

Then the bag drops, and the payment works out change on money that has gone back. Nobody paid for the chips, and either the machine's count is now wrong or the sale crashes.

Locking only the two buy methods isn't enough either. A restock can land between a sale's check and its payment. Say it raises the price to 100. Ravi's card is asked for 70 and then charged 100.

So put one lock on the machine, and take it in every public method. In Java, `synchronized` takes the object's own lock. In Python, the machine makes one when it's built.

```java
public synchronized int buy(int slot) {
    return told(shelf.sell(slot, coins));
}

public synchronized int cancel() {
    return coins.refund();
}
```

```python
def buy(self, slot):
    with self.lock:  # threading.Lock(), made in __init__
        return self._told(self.shelf.sell(slot, self.coins))

def cancel(self):
    with self.lock:
        return self.coins.refund()
```

The other public methods take it too, even the ones that only read. The slots, the box, the credit and the cards are reached only through the machine, so they need none of their own.

{{figure: last-bag-locked}}

Leo gets in first and pays 70. Ravi's sale waits, finds the slot empty, and returns -1, with 130 still on his card. Had Ravi been first, he'd have 60 left, and Leo would keep his 70 of credit.

The cost is one call at a time. One machine can afford that while every call is short. A call that waits for a motor or a bank would hold up everyone.

The code the tests run has no lock, on purpose, because they make one call at a time. Where two callers are real, add it as above.

## The final design {#final}

Here's the whole machine.

{{figure: map}}

Callers talk to VendingMachine. Shelf owns the slots, and its one sale method is the only way out for an item.

A Payment (an interface in Java, any object with both methods in Python) answers the sale's two questions. CoinPayment answers with the customer's coins and the CoinBox. CardPayment answers with one balance in Cards.

Here's Ben's sale, the normal case, through all of it.

{{figure: buy-flow}}

The first and last lines take the lock from step 11 and let it go. The tested code makes the same calls without it: there's no `synchronized` and no lock in it.

Each class has its own reason to change. A new check on a restock opens Shelf, and a new rule for change opens CoinBox. A new way to pay is a new class, and one more call on VendingMachine.

## In the interview {#interview}

Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: which coins, where change comes from, what a refusal leaves |
| 6 | Steps 1 and 2: the slot and the shelf |
| 8 | Steps 3 and 4: whose coins are whose |
| 10 | Steps 5 and 6: the change plan, and the sale |
| 3 | Step 7: the states |
| 5 | Steps 8 and 9: loading coins, and the morning by hand |
| 5 | Step 10: a card, and another change or two |
| 3 | Step 11: two buyers |

Write the plan and the sale in full, since those are the two methods people get wrong. The rest can be a name and a line of talk.

Many people open with a state diagram. Draw it if you're asked, but this question is won on the coins.

If time runs short, speak the card instead of writing it: two questions, one new class. Keep the trace.

Then expect a push or two. The usual ones are fewer coins in the change, hot drinks, an "exact change" sign, a sales report, and a bag that jams. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We followed one dollar, and gave the design a class each time it couldn't say whose the dollar was.

1. A price and a count to remember: one slot.
2. A slot that isn't there: a shelf that checks.
3. A cancel that can't tell whose money it is: the customer's coins, apart.
4. A quarter owed by an empty machine: a box that counts each coin.
5. Change that gets stuck halfway: a plan on paper first.
6. Chips that drop too early: every question, then every change.
7. Three words for a machine that fits none: read the state, don't store it.
8. No nickel: a way in for staff's coins.
9. The whole morning: added up by hand.
10. A card with no coins: two questions any payment can answer.
11. Two sales and one bag: one lock, held for the whole call.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

The first four are changes an interviewer may ask for. For each, first name the classes that change, and the ones that don't.

### Change in the fewest coins {#fewest-coins}

"Change should now use the fewest coins possible, even where largest coin first gets stuck. Where does that go?"

{{figure: twist-fewest-coins}}

One method changes, `plan` in CoinBox. The question before a sale and the payment after it both use that plan, so they still agree.

It becomes a small search. Try each number of dollars that fits, then of quarters, dimes and nickels, and keep the mix with the fewest coins. Now Mia gets three dimes at her first press. Amounts here are small, so this is quick.

With our four values, the two rules differ only where largest first gets stuck. Say what happens on a tie, even though these values never gave one when we tried. A 20 cent coin would: 30 is then 25 and 5, or 20 and 10.

### A hot drink made to order {#hot-drinks}

"Hot drinks are coming. A slot never runs out, but each cup needs water and a cup from a shared supply. What changes?"

{{figure: twist-hot-drinks}}

A new class, DrinkSlot, answers the slot's two calls in its own way. It's empty when the shared Supplies have no water or no cup, and taking one uses up both. The sale still asks first and changes second, so its steps stay as they are. With one cup left, a tea sells, and the coffee beside it is then refused.

The shelf must build both kinds, set a drink's price without a count, and decide what `stock` says for a drink. In Java, the two slots need a shared type that has the price, because our sale reads it straight from the slot. VendingMachine gets a call to refill. The payments and the box stay the same.

### An "exact change only" sign {#exact-change}

"The machine should show exact change only when it might not be able to give change. How would you work that out?"

{{figure: twist-exact-change}}

It only asks, so it stores nothing. Take each price on sale, and each coin a customer might use. Put in that coin until it covers the price, and ask the box for a plan, with those coins counted.

One no lights the sign. After Ben's sale it's lit, and once Omar's nickels are in, it goes out.

The shelf must list its prices, CoinPayment or the box does the trying, and VendingMachine gets one call. The sale doesn't change.

It's a warning, not a promise, because customers mix coins. Say gum cost 30, and the box held two quarters and two dimes. Every single kind of coin can be given change, so the sign is off. Then someone pays with a quarter and a dime, and the 5 cents they're owed can't be paid.

### A report of what was sold {#sales-report}

"Staff want a report of how many items each slot sold and how much money came in. Where is that kept?"

{{figure: twist-sales-report}}

Add a SalesLog, and write one record for each sale: the slot, the price and how it was paid. Write it in the one place a sale completes, the shelf's `sell`, right after the payment. Then no way of paying can skip it.

To tell coins from cards, each payment says its kind, so Payment gets a third method. VendingMachine gets the report call, which lists the slots in order. Slot, CoinBox and Cards stay the same.

Log the price, not the coins put in. Ben's line says 55, though he put in 80. And copy the price into the record, because a later restock changes the one in the slot.

### When a sale stops halfway {#stuck-sale}

A bag jams on its way down. Our sale was one short call, but a real one starts a motor and waits for a sensor to see the bag drop.

{{figure: waiting-states}}

Now the same call means different things at different times. A press while a bag is dropping must be refused, and so must a cancel. That's when a class for each state earns its place. By default a call is refused, and each state allows only what makes sense in it.

```java
interface State {
    default boolean press(Machine machine, int number) { return false; }
    default int cancel(Machine machine) { return 0; }
    default void dropped(Machine machine) { }
    default void jammed(Machine machine) { }
}

class Dispensing implements State {
    private final Slot slot;

    Dispensing(Slot slot) { this.slot = slot; }

    public void dropped(Machine machine) {
        slot.takeOne();
        machine.tray.give(machine.coins.pay(slot.price));
        machine.state = new Ready();
    }

    public void jammed(Machine machine) { machine.state = new OutOfOrder(); }
}
```

```python
class State:
    def press(self, machine, number): return False
    def cancel(self, machine): return 0
    def dropped(self, machine): pass
    def jammed(self, machine): pass

class Dispensing(State):
    def __init__(self, slot): self.slot = slot

    def dropped(self, machine):
        self.slot.take_one()
        machine.tray.give(machine.coins.pay(self.slot.price))
        machine.state = Ready()

    def jammed(self, machine): machine.state = OutOfOrder()
```

`Machine` here is our machine with a tray and a `state` field added. The full State also refuses `insertCoin` and `restock` by default, since a coin or a new price during the wait could change what the four questions checked.

Ready, the state not shown, asks the four questions, starts the motor and hands over to Dispensing. OutOfOrder only lets cancel give the coins back.

The customer's coins are already in the machine, and nothing outside it can refuse them. So take the money only after the sensor sees the bag drop. If it sees none in, say, five seconds, the credit is untouched, and cancel still gives it back.

A power cut is harder, because everything here is in memory. Credit, counts and balances would all be gone.

So save each coin, load, restock, top-up and finished sale to disk as it happens, and save "sale started" before the motor turns. If the machine wakes up with a sale started and not finished, it can't know whether the bag dropped. It goes out of order, and staff look.

### One card at two machines {#shared-cards}

Ravi's card works at the machine in the hall and the one in the gym, so its balance lives on a server. It holds 130, and both machines sell him chips at 70 in the same moment.

{{figure: two-machines}}

Each machine has a lock, but not the same one. Both hear that there's enough, both charge, and the card ends at -10. Checking and taking must be one step, in the place where the balance lives.

That step can say no, so a card can't wait until the bag has dropped, as coins do. Hold the 70 first, which means set it aside on the server. Then drop the bag, and then take the money held.

If the bag jams, release the hold. So Payment needs more than two methods here: hold, take and release.

What if the server doesn't answer in, say, two seconds? Refuse the sale, and ask it to release that hold, in case it was made. Give every sale its own number, and send it with each message, so a repeat does nothing twice.

The release may reach the server before a hold that was slow on its way. So the server remembers the number it released, and refuses the late hold. And a hold that nobody takes or releases needs an end time, or the money stays stuck.

Don't keep the machine's lock while you wait for the server. Use a waiting state, as for the jammed bag.

### In a machine coding round {#coding-round}

You have two hours, and code that has to run. Give each job a file, since the reviewer opens the file tree first.

- The class the callers use: `solution.py`, or `VendingMachine.java`.
- The slots and the sale: `shelf.py`, or `Shelf.java` and `Slot.java`.
- The coins: `coins.py`, or `CoinBox.java` and `CoinPayment.java`.
- The cards: `cards.py`, or `Payment.java`, `CardPayment.java` and `Cards.java`.

{{timeplan}}

Get one sale right first, and the refusal before the success. Then loading, which is a few lines, then cards.

Write a small demo that runs the morning, and prints the credit, the box and the slots after every call. Keep some time for a change made live.

Then expect these.

- "Why is there no Product class?" Ask what it would do, as step 1 does.
- "Why no state classes?" Show the two facts you read, as in step 7.
- "Where would a new way to pay go?" Beside CardPayment.
- "How would you test the change alone?" Make a CoinBox, load it, and ask for a plan. It needs no machine.

### In an implementation round {#stage-by-stage}

The work comes in three parts, and each adds to the last without rewriting it. The code in the steps is the finished version, so leave out what a later part adds.

**Sell for coins** is steps 1 to 7. Finding a slot is one lookup, and a plan looks at four values, counting the coins put in for each. These tests catch people:

- an empty box that can't change a dollar
- largest coin first getting stuck, where dimes alone would pay
- coins that were cancelled, and so can't be used as change later
- a restock that gives the old items a new price
- slot 0, a machine with no slots, and a 50 cent coin

**Coins for change** is steps 8 and 9. A load and a count are one lookup each. These catch people:

- the credit, which isn't in the count until a sale goes through
- a refused sale, after which every count is as it was
- a load of 0 coins, or of a value that isn't a coin

**Prepaid cards** is step 10. A card sale is a few lookups. These catch people:

- names that differ only in capitals, which are two cards
- a balance that is exactly the price
- coins and credit, which a card sale leaves alone
