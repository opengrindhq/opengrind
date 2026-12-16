## The question {#question}

Design a food delivery app. A customer orders from one restaurant. The restaurant accepts the order and cooks it, a rider brings it, and the customer gets a bill that is right to the cent.

{{figure: evening}}

We'll follow one Friday evening. Ann is hungry, and Roma sells pizza and salad. Two riders are free: Raj, who has been free longest, and Sue.

Ann orders a pizza and a salad. It's the first order of the evening, so its name is O-1. Roma accepts it and cooks, Raj brings it, and Ann reads her receipt.

Then Bo orders a salad, O-2. His order is given to Sue, whose tyre goes flat, so it has to be given again.

Here's one problem to keep in mind. Roma has accepted O-1, and its tablet asks for a rider. The answer is slow, so the tablet asks again. Now both requests run at the same moment, and both see that O-1 has no rider.

{{figure: two-requests}}

Who brings Ann's dinner, and what do Raj's and Sue's phones say? Step 11 answers it.

## What we're building {#scope}

Ask before you draw a class. These answers decide most of the design.

| You ask | They say |
|---|---|
| What makes an order valid? | A customer name, a restaurant we know, and one or more items, all on that restaurant's menu. Repeats count. A refused order uses no id. |
| Which moves can an order make? | Placed, accepted, prepared, picked up, delivered, one step at a time. Anything else is refused and changes nothing. |
| Which free rider gets the next order? | The one who has been free longest. A rider carries one order at a time. |
| When can an order get a rider, and can it have two? | Once it's accepted and until it's picked up. Never two. |
| What if a rider gives an order back? | Only before pick-up. It goes straight to the next free rider, and never to someone who has already given it back. |
| What is on the bill, and how is it rounded? | Items, less one offer, plus tax on what's left, plus a flat delivery fee. All in whole cents, and the discount and the tax are rounded down. |
| Will there be new charges? | Yes. Expect a surge fee at busy times. |
| Can two calls arrive at once? | Design for one at a time. Then be ready to say what breaks with two. |

So we build four things.

- Orders from one restaurant's menu, moved only by allowed steps.
- One rider for each order, in turn.
- A bill right to the cent, with room for a new charge.
- Another rider, when one gives an order back.

Two promises sit above the rest. A refused request changes nothing and never throws: it gives back false, an empty string or list, or -1 for a bill. And an order never has two riders, even when two calls land at once.

We leave out taking payment, tips and refunds, and customer accounts. There are no maps or arrival times either, though Go deeper looks at sending the nearest rider.

## Step 1: Start with one order {#one-order}

Ann asks Roma for a pizza and a salad, and nothing happens. No code remembers what she asked for, or how far it has got. Start with the fewest classes that do.

> Think first: Of all the nouns in the prompt, which one needs a class first, and why that one?

The prompt speaks of delivery partners, and we'll call them riders. The other nouns are customer, restaurant, menu, item, order and bill.

Don't draw a box for each. Ask which one changes as the evening goes on, and has to be remembered from one tap to the next.

{{figure: nouns}}

Ann taps once and changes nothing after that, so to us a customer is only a name. So is an item. The order is different: every tap is about it, and moves it a little further on.

So the design starts as one class, Order. It holds who asked, which restaurant, the items, and one word for how far it has got. That word is its status, and a new order's status is "placed".

{{figure: map@one-order}}

A tap on a screen finds the order and changes that word. It costs one small object for each order.

But this order believes anything it's told. Ann's says "pizza", and nobody has said what a pizza costs.

## Step 2: Let the restaurant keep its menu {#menu}

The quickest way to get a price is to let Ann's phone send one with each item, and believe it. But her phone hasn't refreshed since last month. It says 900 cents for a pizza that Roma sells at 1200, and Roma has to make up the difference.

> Think first: Ann's order says "pizza". Who should say what that costs?

The price belongs to whoever sets it, and that's the restaurant. So the phone sends only names, and we look the prices up.

One price list for the whole app won't do. Another restaurant, Verde, sells a salad too, at a price of its own. One list has room for only one salad.

{{figure: two-menus@menus}}

So add a class, Restaurant, with a name and a menu. The menu is a map: give it an item's name, and it gives back the price. Each restaurant has a map of its own, so both can sell a salad.

The order asks a restaurant two questions: do you sell this, and for how much?

{{figure: two-menus}}

Putting an item on the menu checks three things first. The name isn't empty, the price is above zero, and the item isn't there yet.

{{code: Restaurant.addItem}}

Prices are whole cents, never decimals. A computer can't store a decimal such as 0.1 exactly, so sums of decimals drift, and this bill must be exact.

There's no class for an item: one name and one price is one entry in the map. If items grow sizes and toppings, give them a class then.

{{figure: map@menu}}

The cost is that an order has to find its restaurant before it can be priced. And Roma can now say no to an item, but nothing asks it yet, or decides what a "no" does to the order.

## Step 3: Check everything, then make the order {#order-book}

Ann's first try is a pizza and a pasta, and Roma sells no pasta. Our code made O-1, added the pizza, then met the pasta and gave up. Half an order is left behind, and Roma's tablet shows a pizza that Ann was told she hasn't ordered.

{{figure: half-made@piece}}

> Think first: Ann asks for a pizza and a pasta, and Roma sells no pasta. What should exist when the call returns?

Nothing should. We were told that a refused request changes nothing, so do all the asking first.

1. Is there a customer name?
2. Do we know the restaurant?
3. Is there at least one item, and is every one of them on the menu?

Any "no" stops it there, with nothing made and no id used. Only after that do we take the next id, add up the prices and make the order.

{{figure: half-made}}

You could make the order first and delete it when an item is missing. But then every way out must remember to undo it, and give the id back too. Checking first leaves nothing to undo.

These checks need a class that sees both restaurants and orders. Add OrderBook, which keeps the restaurants by name and the orders by id.

{{code: OrderBook.place}}

Ann's second try is a pizza and a salad. Both are on the menu, the prices come to 1850, and the order is O-1. Pizza and pasta used no id, so there's no gap.

In front of the order book stands one thin class, FoodDelivery, which the screens call. It passes each call on and holds no rule of its own. Inside, "no order" is simply nothing: null in Java, None in Python. FoodDelivery turns that into the empty string that callers were promised.

The items' total is now written on the order. Under our rules a price can't change once it's on the menu. A real shop would change one, and then the order would still hold the price Ann was shown.

O-1 is placed. Roma's tablet has two buttons for it, "accept" and "ready", and nothing stops a thumb from hitting the wrong one.

## Step 4: Keep the allowed moves in one table {#allowed-moves}

The cook hits "ready" on O-1 before anyone has accepted it. Our method just writes the word, so the order says "prepared", and no one has started the pizza.

> Think first: Roma's tablet says "ready" for an order that was never accepted. How does the code know to refuse?

Hiding the button isn't enough. A slow tablet shows an old screen, and a tap can be sent twice. The order itself has to refuse.

What a tap may do depends on where the order is now. {{fig:life}} shows the whole life of an order: five statuses, with one way on from each but the last.

{{figure: life}}

| Option | Verdict |
|---|---|
| An if in each method that changes the status | Works at a cost: the rule is spread over four methods, and nobody can read an order's whole life in one place |
| A class for each status, each with its own accept, ready and so on | Works at a cost: worth it when each status behaves in its own way, but ours differ only in what comes next |
| One table of allowed moves | Our pick |

Each row of the table holds the status now, the action, and the status after. It goes in a class of its own, Lifecycle, with one method, `next`.

{{code: Lifecycle}}

The order looks up its own status together with the action. If there's a row, it takes the new status. If there isn't, it changes nothing and says false.

{{code: Order.move}}

{{figure: early-ready}}

{{fig:early-ready}} tries three taps on O-1. The early one and the repeated one fail in the same way, because neither has a row. Too early, twice and backwards are now one case.

Numbering the statuses, and refusing a lower number, sounds shorter. But prepared is higher than placed, so the cook's early "ready" would still go through.

A thing with a fixed set of states, and a list of the moves allowed between them, is a **state machine**.

The table knows only the status and the action. A rule that needs more, such as "and it has a rider", must be asked somewhere else.

O-1 is accepted, and the pizza is in the oven. But nobody is coming to fetch it.

## Step 5: Keep the free riders in a line {#rider-line}

Sue waits all evening and gets nothing. We gave each rider a "free" flag, and took the first free one on the list. Raj is first on it, so he takes O-1, comes back, and is first again for the next order.

{{figure: turns@flags}}

> Think first: Raj and Sue are both free. What should we keep, so that the one who has waited longest goes next?

A flag says who is free, and not since when. You could write down the time each rider became free. That works, but it needs a clock, a search, and a rule for two equal times.

A line, or **queue**, says the same with no clock: first in, first out. Free riders stand in it, and the one free longest is at the front. The front rider takes the next order and leaves the line. A rider who finishes joins the back.

{{figure: turns}}

A rider is a small class, Rider, with a name and the order being carried. It's nothing while the rider is free.

The line needs an owner. The order book could keep it, but that class knows menus and orders, and who is free has nothing to do with either. So add Dispatch, which keeps the riders and the line.

{{code: Dispatch.addRider}}

A new rider is free, so they join the back.

Dispatch has one more method, `assign`, which for now gives an order to the rider at the front. Its code comes in step 10, when it's finished.

The cost is that a rider now stands in the line or carries an order, and every change must keep those two in step.

Raj has O-1. But Roma's tablet didn't show his name at once, so someone there taps "find a rider" again.

## Step 6: Join an order and a rider in one place {#one-rider}

Two riders set off for one dinner. The second tap gave O-1 to Sue, who was the new front of the line. The order now says Sue, but Raj's phone still says O-1.

When Sue delivers O-1, only she goes back in the line. Raj never gets another order.

{{figure: asked-twice@unchecked}}

> Think first: O-1 already has Raj, and the tablet asks for a rider again. What must be checked, and which things change together?

An order and its rider are joined at two ends. The order names its rider, and the rider names the order. If only one end changes, the two disagree, and a rider is lost.

So one method in one class does the joining: `assign`, in Dispatch. It has four parts, always in this order.

1. Does the order already have a rider? If so, stop.
2. Is it accepted or prepared? If not, stop.
3. Take the front rider out of the line.
4. Write both ends: the order's rider, and the rider's order.

{{figure: assign}}

The order answers the second question itself, since it's about its own status.

{{code: Order.canTakeRider}}

When either check fails, or nobody is free, `assign` gives back nothing and nobody moves.

The second request shouldn't win and take O-1 from Raj. He may be at Roma's door already, and the tablet was only slow.

{{figure: asked-twice}}

Only Dispatch ever changes either end. Assigning sets both, and the calls that clear them later live there too. So when a rider goes missing, there's one class to look in.

Could we keep the rider on the order only, with no second end to disagree? Yes, that's safe. But then "what is Raj carrying?" means a search through every order.

There's a small cost. The second tap hears an empty string, the same answer as "nobody is free". To tell the two apart, the tablet has to ask who the order's rider is.

Both ends agree now. Next Raj will tap "picked up" and "delivered", and those taps can come twice too.

## Step 7: Move the order first, then free the rider {#move-first}

Raj hands over Ann's dinner and taps "delivered" twice. Our code puts him back in the line, and then asks the table about the move. The second tap is refused, but by then he's in the line twice.

{{figure: double-tap@freed}}

Now he can be given two orders at once.

> Think first: Raj taps "delivered" twice. In what order should the code move the order and free the rider?

The table already knows that the second tap is wrong. So ask it before touching anything else. The order moves first, and only if that says true does the rider let go of it and join the back of the line.

{{code: Dispatch.deliver}}

{{figure: double-tap}}

What if we only checked that Raj isn't in the line before adding him? That fails on a late second tap. By then he may be out with his next order, so the check lets him in, and he looks free.

Dispatch runs this method because it owns the line. It runs pick-up too, because the table can't see riders. From prepared, "pick up" is a row, even when nobody has been found to carry the food. So Dispatch asks for a rider first, then for the move.

{{code: Dispatch.pickUp}}

After a delivery, only the rider's end of the join is cleared. The order still names Raj, as a record, so anyone can ask who brought it.

One gap is left, and only care closes it. `Order.move` can be called from anywhere, so a "deliver" that skips Dispatch would move the order and strand the rider. Only Dispatch may use those two actions.

Ann has her dinner. She opens her receipt, but the order knows only what the items came to.

## Step 8: Build the bill a line at a time {#receipt}

Ann is charged 2056 cents, and it should be 2047. We charged tax on all her items, and then took off her offer. She paid tax on money she never spent.

Her offer is TENOFF: ten percent off the items, but never more than 500 cents. The tax is five percent, and delivery is 299 cents.

{{figure: tax-first@tax-early}}

> Think first: Ann's bill has items, an offer, tax and a delivery fee. In what order are they worked out, and what is tax charged on?

Each part of a bill is worked out from what came before it, so their order is part of the rule.

1. Start with the items.
2. Take the offer off.
3. Charge tax on the total so far.
4. Add the delivery fee. It isn't taxed, because it comes after the tax.

{{figure: tax-first}}

So make a class, Bill, that holds its lines and a running total. Adding a line changes both.

{{code: Bill.add}}

{{figure: lines}}

{{fig:lines}} builds Ann's bill. Five percent of what's left is 83.25, and we round it down to 83 there and then. A receipt shows whole cents, so each line is rounded at once. The total is then the sum of the lines she sees.

Rounding once, at the end, gives Ann 2047 too, since only her tax has a fraction. With two, it can be a cent off. Two charges of 50.5 show as 50 and 50, but add up to 101.

A part that comes to nothing writes no line. An offer works out its own discount, with its cap.

{{code: Offer.discountOn}}

Another new class, Pricing, keeps the offers, the tax and the delivery fee. It builds a fresh bill each time someone asks.

The order remembers which offer it uses. It takes one only, and only while it's placed.

{{code: Order.useOffer}}

The cost: a bill is worked out from today's settings, as we were told. So if the tax changes next month, Ann's old receipt changes too. *A receipt that must not change*, in Go deeper, has the fix.

Now it's raining, and the business wants a surge fee on every bill. More charges will follow.

## Step 9: Make each charge a rule of its own {#price-rules}

A surge fee is coming, and the whole bill is one method with an if for each part. Every new charge opens the code that works out every bill. A slip there changes what everyone pays.

> Think first: A surge fee must go on every bill, and more charges will follow. How do you add one without opening the code that builds a bill?

| Option | Verdict |
|---|---|
| One method, with an if for each charge | Works at a cost: shortest, and fine if the parts never change |
| A subclass of Pricing for each mix of charges | Works at a cost: with and without surge, with and without an offer, is four classes, and each new charge doubles them |
| A list of small rules, run in order | Our pick |

The parts of a bill all do the same thing. They look at the order and the bill so far, and add one line or none. So give each its own small class with the same method, `apply`.

In Java the shared shape is an interface, PriceRule: a type that names a method and says nothing of how it works. Python needs no such type. Any object with an `apply` method will do.

```java
interface PriceRule {
    void apply(Order order, Bill bill);
}
```

```python
class AnyCharge:  # no shared type: a rule is any class with this method
    def apply(self, order, bill):
        ...
```

Tax reads the running total, so it taxes whatever has been added before it. Its rate, `bp`, is in basis points, hundredths of a percent. Five percent is 500, so `bp / 10000` is the share to take.

{{code: Tax.apply}}

OfferDiscount reads the order's offer, and takes the discount off.

{{code: OfferDiscount.apply}}

The third, DeliveryFee, adds its flat fee. Pricing holds all three in a list. To build a bill, it writes the items line and then runs the list in order.

{{code: Pricing.bill}}

{{figure: new-charge}}

{{fig:new-charge}} shows the surge fee arriving in both designs. With ifs, it opens the method behind every bill. With a list, it's one new class, and one place in the list.

That place matters. Before Tax, the surge is taxed, and after Tax, it isn't.

Rules with the same method, in classes of their own, so one can be added or swapped: that's the **strategy pattern**.

The cost is that reading one bill now means opening several small classes. And the order of the charges hides in a list, so it needs a test: one bill with both an offer and a tax.

Ann's order is done, from tap to receipt. Bo's is next, and it won't go as smoothly.

## Step 10: Remember who gave the order back {#given-back}

Bo's order goes round in a circle. Sue has a flat tyre and gives O-2 back, so it goes to Raj. It's too far for him, and he gives it back too. Now Sue is at the front of the line again, so it goes to Sue, flat tyre and all.

{{figure: circle@forgets}}

> Think first: Sue gives O-2 back, and then Raj does too. Who should get it next, and what must the code remember to know that?

Assigning is built already. Giving back is new: it clears both ends of the join, and the rider goes to the back of the line. Then the same `assign` finds someone else.

The status doesn't move. Roma has accepted the order and may have cooked it, so only its rider changes.

What's missing is a memory. Who gave it back is a fact about this order, so the order keeps the names in `droppedBy`, a set: a collection with no repeats. Now `assign` takes the first rider in the line who isn't in that set. Here it is, finished.

{{code: Dispatch.assign}}

Giving back is then short. It's refused once the food is picked up, by the same question as before.

{{code: Dispatch.drop}}

{{figure: circle}}

{{fig:circle}} follows O-2 again. After Raj gives it back, both riders in the line have dropped it, so it waits with no rider. Tom starts his shift and stands behind them. The next `assign` skips two, and O-2 goes to Tom.

Remember only the last name, and after Raj the order would go straight back to Sue. Take Sue out of the line, and she'd miss every other order, which she can still take.

{{figure: twist-rider-drops}}

{{fig:twist-rider-drops}} is what to say when you're asked what changed. Three classes changed, and the table of moves isn't one of them.

There are two costs. `assign` may now walk the whole line, which is short. And an order can be left waiting, with nothing here to try again by itself. *An order that gets stuck*, in Go deeper, has the fix.

Every tap so far has waited for the one before it to finish. Now let the two requests for Ann's rider run at the same moment.

## Step 11: Two requests for a rider at the same moment {#same-moment}

This is the problem from the start. The tablet's two requests for O-1 run at once, each on its own thread, a separate line of running code. Neither waits for the other.

> Think first: Two requests for O-1's rider run at once, and both have seen that it has none. What happens next, and what stops it?

{{figure: race}}

{{fig:race}} follows them. The first request looks, and O-1 has no rider. Before it goes on, the second looks too, takes Raj, and answers "Raj". The first carries on from its old look, finds Sue at the front, and answers "Sue".

So both phones say O-1, and the order says Sue. Raj is lost from the line, just as in step 6.

Our check was right when it was made, and out of date when it was used. That's a **race condition**: a result that depends on which of two callers gets there first.

Checking again just before the write doesn't help, since both can pass the second check too. And Python's habit of running one thread at a time is no shield. It can switch threads between any two steps, and the gap between the look and the write is enough.

Looking and writing must be one step that nobody can enter halfway. So use a lock: something one caller holds while the others wait. The question is where it goes.

| Option | Verdict |
|---|---|
| A lock on each order | Breaks: O-1 and O-2 have different locks and share one line, so both can choose Raj from the front of it |
| One lock on Dispatch | Works at a cost: it closes this gap, but two customers ordering at once can both be given the same id, and one order replaces the other |
| One lock on FoodDelivery, held for every call | Our pick |

FoodDelivery is the only way in, so a lock there covers everything behind it. Each public method holds it from start to end. In Java, `synchronized` does that with the object's own lock. In Python, we make one in `__init__`.

```java
public synchronized String assign(String order) {
    Order found = book.find(order);
    return found == null ? "" : riderName(dispatch.assign(found));
}

public synchronized boolean deliver(String order) {
    Order found = book.find(order);
    return found != null && dispatch.deliver(found);
}
```

```python
def assign(self, order):
    with self.lock:  # threading.Lock(), made in __init__
        found = self.book.find(order)
        return "" if found is None else self._rider_name(self.dispatch.assign(found))

def deliver(self, order):
    with self.lock:
        found = self.book.find(order)
        return found is not None and self.dispatch.deliver(found)
```

Every other public method takes the lock the same way, the ones that only read too. Without it, a question such as "who is free?" could be answered in the middle of a change. None of these methods calls another, so no thread ever waits for itself.

{{figure: race-locked}}

{{fig:race-locked}} is the same moment again. The second request waits, then looks after the first has finished. It sees that O-1 has Raj, and gets the empty string. Sue is still in the line.

Some apps let two riders tap "I'll take it" themselves. That call names the rider, but it makes the same checks under the same lock. The one who loses is told at once, and stays in the line.

The price is that calls take turns, even for two orders that share nothing. Each is a few steps in memory, so for one town that's fine. *When one lock is too few*, in Go deeper, says when it isn't.

The code the tests run leaves the lock out on purpose, because they make one call at a time.

## The final design {#final}

Here's the whole app.

{{figure: map}}

Read it from FoodDelivery, the one class the screens call. It holds the lock and passes each call to one of three owners. The lock comes from step 11, and the tested code leaves it out.

OrderBook keeps the restaurants and the orders. Dispatch keeps the riders and the line, and it's the only class that joins a rider to an order. Pricing keeps the offers and the rules that build a bill.

An order asks Lifecycle before its status moves. Here's O-1 once more. Roma has already accepted it, and now its tablet asks for a rider.

{{figure: ann-delivery}}

## In the interview {#interview}

Talk the design through, and write only the methods that carry a rule. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the moves, who gets an order, what's on a bill |
| 8 | Steps 1 to 3: the order, the menu, checking before making |
| 6 | Step 4: the table of allowed moves |
| 10 | Steps 5 to 7: the line, the join, pick-up and delivery |
| 8 | Steps 8 and 9: the bill, and a rule for each charge |
| 4 | Step 10: an order given back |
| 4 | Step 11: two requests at once |

Say early why your first class isn't Customer. Write `move` and `assign` in full, since most of the rules meet in those two. Then work out one bill aloud, cent by cent.

If time runs short, speak the surge fee instead of writing it. But keep the second tap on "delivered", which is worth more than another class.

Then expect a push or two. The usual ones are a surge fee, a customer who cancels, the nearest rider, and an old receipt that changes. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with one order, and each tap that went wrong added a rule.

1. Nobody remembers the dinner: one class, Order, with a status.
2. A phone with an old price: the restaurant keeps its menu.
3. Half an order left behind: check everything, then make it.
4. "Ready" before "accept": one table of allowed moves.
5. Sue never gets a turn: a line of free riders.
6. Two riders for one dinner: one method that writes both ends.
7. "Delivered" tapped twice: move the order, then free the rider.
8. Tax on money not spent: a bill built a line at a time.
9. A charge nobody planned for: a list of small rules.
10. An order going in circles: the order remembers who gave it back.
11. Two requests at one moment: one lock, held for the whole call.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

The first three are changes an interviewer may ask for. For each, name the classes that change, and the ones that don't, before any detail.

### A surge fee on busy nights {#surge-fee}

"At busy times every bill gets a surge fee. Where does it go?"

{{figure: twist-surge}}

It's one new rule, with an amount that starts at zero.

```java
class SurgeFee implements PriceRule {
    int cents = 0;

    public void apply(Order order, Bill bill) {
        if (cents > 0) bill.add("surge", cents);
    }
}
```

```python
class SurgeFee:
    def __init__(self):
        self.cents = 0

    def apply(self, order, bill):
        if self.cents > 0:
            bill.add("surge", self.cents)
```

Pricing lets the amount be set, and FoodDelivery passes that call on. Pricing's line that makes the list changes too. In Java it's a `List.of(...)`, which can't grow later. Bill and the other three rules stay as they are.

Then ask two questions. Is the surge taxed? Put it before Tax and Ann pays 2257, with a surge of 200 cents. Put it after Tax and she pays 2247.

And which orders pay it? A bill is worked out when someone asks, so an order placed before the rain would pay too. If it shouldn't, write the amount on the order when it's placed, and let the rule read it there.

### A customer cancels {#cancel-order}

"Customers may now cancel an order until it is picked up. What changes?"

{{figure: twist-cancel}}

The table gets one status, cancelled, and three rows that lead to it: from placed, accepted and prepared.

The trap is to stop there. O-1 would be cancelled, and Raj would still be carrying it, so he'd never be free again.

So a cancel goes through Dispatch, like a delivery. It moves the order first. Then, if there's a rider, it clears both ends and puts the rider at the back of the line.

A second cancel has no row, so it changes nothing. Order, OrderBook and Pricing stay the same. Ask who pays for food that's already cooked, because the bill would need to know.

### Send the nearest rider {#nearest-rider}

"Send the nearest free rider instead of the one free longest. How would you change that?"

{{figure: twist-nearest-rider}}

Choosing becomes a rule of its own. Dispatch leaves out the riders who gave the order back, hands the rest to the rule with the restaurant's position, and gets one rider back. The checks and the join stay where they are.

It isn't only one new class, though. A rider and a restaurant each need a position, so the calls that add them change. And our order holds only its restaurant's name, so it must carry the position too, or the Restaurant itself.

Positions go stale as riders move, so something has to keep sending them in. And a rider far from every restaurant may wait for ever. Put a limit on the wait: after it, the one free longest goes first again.

### A receipt that must not change {#old-receipt}

{{figure: kept-receipt}}

Our bill uses the settings in force when someone asks. Say the tax goes up to eight percent next week. Ann's order was delivered on Friday, and now its bill says 2097, not the 2047 she paid.

That's the rule we were given, and a real shop can't keep it. The fix is to keep the finished Bill on the order when Roma accepts it. The offer can't change after that, so nothing on the bill can. From then on, show the kept one.

A refund or a tip is then a new record beside the bill, never an edit to it.

### An order that gets stuck {#stuck-order}

Raj picks up O-1, and then his phone dies. Pick-up is the point of no return: he has the food, so he can't give the order back. O-1 never finishes, and Raj never gets another.

That needs a new action, "rider lost", and a new row in the table, from picked up. Ask where it leads: back to accepted means Roma cooks again. Dispatch runs it, moving the order first and then clearing both ends. Raj stays out of the line until we hear from him.

An order can also wait with no rider, as O-2 did. Our code leaves the retry to the caller. A fuller one has Dispatch keep the waiting orders, oldest first. Whenever a rider joins the line, it tries `assign` on each. That means a new rider, one who has delivered, and one who has given an order back.

### When one lock is too few {#lock-limit}

One lock fails first when something slow runs inside it. Say we message the rider while we hold it. Then every screen in town waits for that phone. So note what must be sent, let go of the lock, and send it after.

Next comes a restart. Everything here is in memory, so it would lose the restaurants, the orders, the riders, the line and the offers. A real app saves each of them in a database.

{{figure: two-servers}}

Then there's the second server. Each has a lock of its own, and neither stops the other. So the database must look and write in one step: set this order's rider only if it has none.

It must claim the rider in the same transaction, a group of writes that all happen or none do. The server that loses is told that nothing changed, and answers with the empty string.

### In a machine coding round {#coding-round}

You have two hours, and code that has to run. Give each job a file of its own, since the reviewer opens the file tree first.

- The class the screens call: `solution.py`, or `FoodDelivery.java`.
- The restaurants and the orders: `order_book.py`, or `OrderBook.java`.
- The table of moves: `lifecycle.py`, or `Lifecycle.java`.
- The riders and the line: `dispatch.py`, or `Dispatch.java`.
- The bill and its rules: `pricing.py` and `rules.py`, or `Pricing.java`, `Bill.java` and a file for each rule.
- The things they all pass round: `models.py`, or `Order.java`, `Restaurant.java`, `Rider.java` and `Offer.java`.

{{timeplan}}

Write the table of moves before any rider. An order that refuses a wrong tap is the base that everything else stands on. Giving back comes last.

Write a small demo that runs the evening. It prints Ann's order from tap to receipt, then Bo's going from Sue to Raj to nobody to Tom. Show the line after each call.

Then expect these.

- "Why is there no Customer class?" Ask what it would do, as step 1 does.
- "Where would a new status go?" Open the table from step 4, and add its rows.
- "Where would a new charge go?" Write a class beside Tax, and put it in the list from step 9.

### In an implementation round {#stage-by-stage}

The work comes in four parts. The code in the steps is the finished version, so leave out what a later part adds until you get there.

**Orders and their moves** is steps 1 to 4. Placing an order does one lookup for each item, and a move is one lookup. These tests catch people:

- a refused order that uses up an id
- an item from another restaurant's menu, or one item twice
- "ready" before "accept", and "accept" twice

**Riders and delivery** is steps 5 to 7. Taking the front rider out of a list moves the others up, which is cheap for a short line. These tests catch people:

- a second request for a rider, on an order that has one
- pick-up with no rider, and pick-up before the food is ready
- "delivered" twice, and who brought an order after it's delivered

**Bills** is steps 8 and 9. A bill is one pass through a short list of rules. These tests catch people:

- an offer of 100 percent, which leaves no tax line
- an offer after "accept", or a second offer
- a bill for an order that doesn't exist, which is -1

**Giving an order back** is step 10. Finding a rider may now walk the whole line. These tests catch people:

- an order that everyone free has given back
- giving back after pick-up
- a rider who gave one order back, and must still get another
