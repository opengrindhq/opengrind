## The question {#question}

A small online shop sells a mug at 1200 cents and tea at 450. Once stocked, its shelf holds one mug and ten tea. Two shoppers, Ana and Ben, fill carts, check out into orders and sometimes cancel. The shop runs discounts, and a shopper may ask for a cart to be kept while they pay.

{{figure: shop}}

{{fig:shop}} shows the shop once it is stocked. Look at the mug: both carts name it, and the shelf has one.

Design the classes behind it. Fixed tests call one class, Shop, one call at a time, and compare each answer.

One problem to keep in mind: Ana's cart holds three tea and the mug, and Ben's holds the mug. Ben checks out first, then Ana. Step 3 works out what her checkout answers and how much tea is left.

## What we're building {#scope}

Ask before you draw a class. A unit is one of a product. A line is a sku and a count, in a cart or an order. The shelf is every unit in no order and no hold (a cart kept for a shopper, step 8). stock counts it.

| You ask | They say |
|---|---|
| What calls does the shop take? | Seventeen calls on one class, Shop, listed below. A sku is a product's id, such as mug. |
| What units are money, quantities and time in? | Whole cents, up to billions, and whole units. A time is a whole number of minutes on the call; there is no clock. |
| What makes a product valid, and can it run out? | A new sku that isn't empty, a price above 0 and a starting stock of 0 or more. restock adds more, above 0. Products are never removed. |
| Does a cart keep units for the shopper? | No. A cart may not hold more than the shelf has now, but it takes nothing off it, so two shoppers may both carry the last unit. A line removed and added again goes last. |
| What if one product in the cart has run out at checkout? | The whole checkout fails and changes nothing. Otherwise the cart becomes an order, O-1, O-2 and on, and empties. A failed checkout uses no id. |
| What if a price changes, or a shopper cancels? | A new price reaches carts, never an order already made. A cancel puts a paid order's units back, once. No money moves: paid is only a word. |
| What discounts are there, and how do they round? | A percent off a product, rounded down on the line. Buy some, get one free. The cart rule: an amount off the whole cart once its cost, after the other discounts, reaches a minimum. One rule a product. Holds come later. |
| How big is it, and is anything shared, random or saved? | A few thousand products, carts and orders. One call at a time, nothing random, nothing saved, and nothing throws. |

The calls are written the Python way; Java spells them addProduct and so on. Arguments come in the order shown, without quotes: add_product(mug, 1200, 1) adds a mug at 1200 cents (12.00) with one on the shelf. '' is the empty string.

sku, shopper and order are text. price_cents, min_cents, off_cents and now are whole numbers, a long, a 64-bit whole number, in Java; the rest are ints, 32-bit.

| Call | Answers; when refused |
|---|---|
| add_product(sku, price_cents, stock) | true; false |
| restock(sku, qty) | true; false |
| stock(sku) | the units on the shelf; 0 |
| add_to_cart(shopper, sku, qty) | true; false |
| remove_from_cart(shopper, sku) | true; false |
| cart_lines(shopper) | lines such as tea 3, oldest first; empty |
| cart_total(shopper) | what the cart costs now; 0 |
| set_price(sku, price_cents) | true; false |
| checkout(shopper) | the new order's id; the empty string |
| order_total(order) | what the order cost; 0 |
| order_status(order) | paid or cancelled; the empty string |
| cancel_order(order) | true; false |
| set_percent_off(sku, percent) | true; false |
| set_buy_get_one(sku, buy), buy being how many you pay for before one is free | true; false |
| set_spend_off(min_cents, off_cents): set_spend_off(3000, 500) takes 500 off carts costing 3000 or more | true; false |
| hold_cart(shopper, now, hold_minutes) | true; false for no lines, a held cart, hold_minutes below 1 or a line the shelf can't fill |
| release_expired(now) | how many holds ended |

In money words, a price is one unit's. A line's cost is after its rule, and its list price before any rule. A subtotal adds the line costs, and a total takes the cart rule off too. A discount is any rule that lowers a cost.

The reference is the working solution, in Python and Java, that we ran for every value below. A side run is that solution with one method changed. The reference runs one call at a time, with no clock, disk or randomness, and a restart loses everything.

A good design adds a new kind of discount without editing the code that adds up a cart. Totals are exact in whole cents while every number stays below Java's long limit. A line with a percent rule must stay below about 92 quadrillion cents (step 5).

Not now: payment, tax, delivery, accounts and removing a product. Go deeper comes back to coupon codes, returns, several warehouses and two checkouts at once.

## Step 1: Keep each product and its shelf count in one place {#shelf}

The shop adds a mug at 1200 cents with one on the shelf, and tea at 450 with six. A second mug, a pot at a price of 0 and a product with no sku must each be refused and change nothing. Then four more tea arrive.

> Know first: A class, such as Product, has its own data, its fields, and its own actions, its methods. A map is a lookup from a key to a value.

> Think first: The mug and the tea come in, then a second mug, a pot at 0 and a product with no sku, then four tea. What does each call answer, and what is on the shelf?

A Product holds a sku, a price and a count of units on the shelf. It is the only place either number lives.

{{code: Product}}

Catalog keeps a map from each sku to its Product. Its add checks first: a sku that isn't empty and isn't taken, a price above 0, a starting stock of 0 or more. Only then does it make the Product.

{{code: Catalog.add}}

restock adds a quantity above 0 to a product that exists. stock answers 0 for a sku nobody added.

{{code: Catalog.restock}}

Each option table ends on our pick, the one we build.

| Option | Verdict |
|---|---|
| Two maps in Shop, prices and stock by sku | Works at a cost: the same answers, but every later class reaches into two maps and keeps them in step |
| add_product on a sku that exists updates it | Breaks: add_product(mug, 900, 5) must answer false and leave the mug at 1200 with one on the shelf |
| A Product for each sku, in a map, made only once every check passes | Our pick |

So far: add_product(mug, 1200, 1) and add_product(tea, 450, 6) answer true. add_product(mug, 900, 5), add_product(pot, 0, 3) and add_product('', 500, 2) each answer false and change nothing.

restock(tea, 4) answers true. restock(tea, 0) and restock(pot, 2) answer false. stock(tea) is 10, stock(mug) is 1 and stock(pot) is 0.

{{figure: shelf-cards}}

{{fig:shelf-cards}} runs the calls. Look at the rows that answer false: the shelf column doesn't change.

The tests call Shop, which passes each call to Catalog through one more class, Store, that step 2 puts to work. So Shop is a **facade**: one small front that the tests call, which passes each call on and holds no rule. The picture below is a class diagram: a box per class, a line where one class holds another.

{{figure: map@shelf}}

Look at the chain from Shop down to Product.

The cost: one object for each product, kept for good, since no call removes one. Next, Ana and Ben both want the one mug, and nothing holds what a shopper means to buy.

## Step 2: Let a cart name products, never hold units {#cart}

Ana puts the mug and three tea in her cart, and Ben puts the same mug in his. The shelf has one mug. Both adds must succeed, the shelf must still say one, and a second mug for Ben must be refused.

> Think first: The shelf has one mug and ten tea. Ana adds the mug and three tea, then Ben adds the mug, then a second mug. What do the adds answer, and what does stock(mug) say?

A Cart holds a shopper's lines: a map from sku to count that keeps the order lines were added. Python's dict and Java's LinkedHashMap both keep that order. Ignore every line about held in the code until step 8.

{{code: Cart}}

Store owns the carts, and later the orders. It keeps a map from shopper to Cart, made on the first good add. add_to_cart checks for a named shopper, a product and a count above 0, and that the line after the add fits the shelf now. It takes nothing off the shelf: a cart is a wish.

{{code: Store.addToCart}}

remove_from_cart drops the whole line, so a line added again goes last. cart_lines writes each line as the sku, a space and the count.

{{code: Store.removeFromCart}}

{{code: Store.cartLines}}

A line holds a sku and a count, never a price. cart_total asks Pricing.total, shown in step 5. For now it multiplies each count by its Product's price, looked up when asked, and adds them up. That's a **single source of truth**: each fact stored in one place, and everything else looks it up.

| Option | Verdict |
|---|---|
| Take the units off the shelf when they go in the cart | Breaks: in a side run Ben's add_to_cart(Ben, mug, 1) answered false and stock(mug) read 0; we were told both may carry the last unit |
| Copy the price into each line | Works at a cost: two copies of one number that a later change must keep in step. Step 4 shows one drifting |
| A line of sku and count, priced from the Product when asked | Our pick |

Still from step 1: mug 1 and tea 10 on the shelf. add_to_cart(Ana, mug, 1), add_to_cart(Ana, tea, 3) and add_to_cart(Ben, mug, 1) answer true. Ben's second add_to_cart(Ben, mug, 1) answers false: two against one on the shelf.

add_to_cart(Ana, tea, 8) answers false, eleven against ten on the shelf, and add_to_cart(Ana, pot, 1) false. stock(mug) is still 1. cart_lines(Ana) is mug 1, tea 3, cart_total(Ana) is 2550 and cart_total(Ben) 1200.

Ana removes the mug and adds it again: cart_lines(Ana) is tea 3, mug 1. remove_from_cart(Ana, pot) answers false. A third shopper, Cy, has never added anything, so cart_lines(Cy) is empty and cart_total(Cy) is 0.

{{figure: two-carts}}

{{fig:two-carts}} shows the two carts and the shelf. Look at the shelf after the adds: still one mug.

{{figure: map@cart}}

Look at the new boxes, Cart and Pricing, under Store.

The cost: a cart stays in the map once made, even when empty, and cart_total walks every line, cheap on a few thousand carts. Next, Ben checks out first, then Ana, and both carts name the one mug.

## Step 3: Check every line, then take every unit {#checkout}

Ben checks out his mug, the last one. Then Ana checks out tea 3 and mug 1. Her mug is gone, so her whole checkout must fail: her three tea stay on the shelf, her cart stays as it was, and no id is used.

> Think first: The shelf has one mug and ten tea. Ben's cart holds mug 1, and Ana's holds tea 3 and mug 1. Ben checks out, then Ana. What does each checkout answer, and how much tea is on the shelf after?

Catalog.reserve gets a cart's lines and walks them twice. The first walk checks every line against the shelf, and stops at the first that can't be filled. Only if all fit does the second walk take every unit. reserve is the one method that takes units off the shelf.

{{code: Catalog.reserve}}

Store.checkout needs a cart with a line. It asks reserve, and only then makes the order. Its id is O- and the size of the orders map plus one, so a failed checkout uses none. It copies the lines, prices them and empties the cart.

{{code: Store.checkout}}

Shop turns a checkout that made no order into the empty string.

{{code: Shop.checkout}}

So checkout is **atomic**: all or nothing, every line taken or none. That holds because one call runs at a time, so nothing comes between the two walks.

| Option | Verdict |
|---|---|
| Check and take line by line | Breaks: in a side run Ana's checkout answered the empty string, but stock(tea) read 7: three tea gone with no order |
| Buy the lines that can be filled | Breaks: in a side run Ana got O-2 for her tea alone, and her cart kept the mug. A cart is bought whole or not at all |
| Check every line, take every unit, then number the order | Our pick |

Still from step 2: Ana's cart is tea 3, mug 1, and Ben's is mug 1. The shelf has mug 1 and tea 10. checkout(Ben) answers O-1. stock(mug) is 0, and cart_lines(Ben) is empty.

checkout(Ana) answers the empty string. The first walk finds her tea fits and stops at the mug, so the second never runs. stock(tea) is still 10, and cart_lines(Ana) is still tea 3, mug 1.

{{figure: ana-checkout}}

{{fig:ana-checkout}} follows reserve over Ana's lines. Look at the second walk.

remove_from_cart(Ana, mug) answers true, and checkout(Ana) answers O-2, the next id. stock(tea) is 7. checkout(Ana) again answers the empty string, since her cart is empty.

{{figure: map@checkout}}

Look at the new box, Order, and at Catalog's note.

The cost: reserve walks the lines twice, and the numbering leans on never removing an order. Next, Ben cancels O-1, and then the mug's price rises to 1500.

## Step 4: Freeze what an order cost when it is made {#order}

Ben cancels his order O-1, which cost 1200, and the mug must go back once, however often he asks. Then he puts the mug in his cart again, and its price rises to 1500. His cart must say 1500, and O-1 still 1200.

> Think first: O-1 holds Ben's mug at 1200, the shelf has no mug, and Ben's cart is empty. Ben cancels O-1 twice, puts the mug in his cart, and its price rises to 1500. What do the cancels answer, and what do cart_total(Ben) and order_total(O-1) say?

An Order holds its id, a copy of the cart's lines, the total worked out at checkout, and a status. The copy matters, since checkout empties the cart. Nothing works the total out again. That makes the order a **snapshot**: values copied at one moment that never change after.

{{code: Order}}

Its status starts at paid and moves one way, to cancelled. cancel_order checks for paid, hands the order's lines to Catalog.release, which puts each unit back, and sets cancelled. The total stays.

{{code: Store.cancelOrder}}

{{code: Catalog.release}}

The order stays in the map after a cancel, so step 3's numbering never hands out an id twice. Shop turns an order nobody made into 0, or the empty string for order_status.

{{code: Shop.orderTotal}}

set_price goes straight to Catalog, like add_product: a sku that exists and a price above 0.

| Option | Verdict |
|---|---|
| Let the order hold the cart's own lines | Breaks: in a side run, emptying the cart emptied the order, so cancel_order(O-1) answered true but stock(mug) stayed 0 |
| Work the total out when it is asked for | Breaks: in a side run order_total(O-1) answered 1500 after the price change, where it must stay 1200 |
| Copy the lines and the total at checkout, and change only the status | Our pick |

Still from step 3: order_total(O-1) is 1200, and order_total(O-2) is 1350. order_status(O-1) is paid. cancel_order(O-1) answers true. stock(mug) is 1, and the status is cancelled. cancel_order(O-1) again answers false, and stock(mug) stays 1.

{{figure: order-states}}

{{fig:order-states}} shows an order's states. Look at cancelled: no call leaves it.

add_to_cart(Ben, mug, 1) answers true, and cart_total(Ben) is 1200. set_price(mug, 1500) answers true, and set_price(mug, 0) false. Now cart_total(Ben) is 1500, and order_total(O-1) is still 1200. order_total(O-9) is 0, and order_status(O-9) is the empty string.

{{figure: price-rises}}

{{fig:price-rises}} follows the new price. Look at O-1: the same total before and after.

{{figure: map@order}}

Look at Order's note: it keeps what it cost.

The cost: every order keeps a copy of its lines for good, and orders only grow. Next, the shop wants 15 percent off tea, and Pricing only multiplies and adds.

## Step 5: Price a line through a rule, in whole cents {#percent}

The shop takes 15 percent off tea. Ana's three tea come to 1350 cents, and 15 percent of that is 202.5. The total must be a whole number of cents, the same every time and in both languages.

> Think first: Ana's cart holds three tea at 450, and tea has 15 percent off. What does the line cost, and does the shopper or the shop lose the half cent?

A line rule has one method, cost(price, qty), which answers what a line costs in cents. Python needs no more than that.

Java only: the rules share DiscountRule, an interface, a list of methods a class promises to have.

```java
interface DiscountRule {
    /** What a line of qty units costs at this price, in cents. */
    long cost(long price, int qty);
}
```

```python
"""No interface: Pricing calls cost(price, qty) on whatever rule it holds for the sku."""
```

PercentOff works out price times count, then takes off that times the percent over 100, rounded down by whole-number division. So the shopper pays the part cent: 202.5 off becomes 202, and the line costs 1148.

{{code: PercentOff}}

Pricing keeps a map from sku to rule. total prices each line through its product's rule if it has one, or as price times count. Its last three lines are the cart rule, step 7's.

{{code: Pricing.total}}

set_percent_off needs a product that exists and a percent from 0 to 100, and 0 removes the rule.

{{code: Store.setPercentOff}}

That's the **strategy pattern**: one behaviour behind one method, chosen for each product and swapped without touching the code that calls it.

| Option | Verdict |
|---|---|
| Money in floating point, a number with a fraction that is stored only nearly | Breaks: in a side run at 70 percent off the same three tea, a float discount, floored, gave 406 where whole cents give 405 |
| An if on the kind of discount inside Pricing.total | Works at a cost: the same answers, but each new kind of discount edits the method that adds up every cart |
| A rule object per product that prices its line in whole cents | Our pick |

Still from step 4: Ana's cart is empty, and seven tea are on the shelf. add_to_cart(Ana, tea, 3) answers true, and cart_total(Ana) is 1350.

set_percent_off(tea, 15) answers true, and cart_total(Ana) is 1148. set_percent_off(tea, 101) and set_percent_off(cup, 10) answer false, and the total stays 1148.

{{figure: line-cost}}

{{fig:line-cost}} works the line two ways. Look at the last column: rounding each unit gives 1149.

{{figure: map@percent}}

Look at the new boxes: DiscountRule, with PercentOff under it.

The cost: a map lookup per line, on a few thousand carts. Whole numbers are exact only up to their limit. In Java a line above about 92 quadrillion cents can wrap inside PercentOff: it overflows and comes back a wrong, often negative, number. A stock past the int limit wraps too.

Math.multiplyExact and addExact would catch it. Store.checkout would then price the cart before it reserves, so an overflow refuses with nothing taken.

Next, the shop wants buy two, get one free on tea instead of the percent.

## Step 6: Add buy two, get one free as one more rule {#buyget}

The shop sets buy two, get one free on tea. Ana's three tea must cost 900, and seven must cost 2250. The 15 percent must stop, since a product has one rule at a time.

> Think first: Ana's cart holds three tea at 450, with 15 percent off. The shop sets buy two, get one free on tea, and Ana adds four more. How many are free, what does her cart cost, and what happened to the 15 percent?

BuyGetOne is a second class with the same cost method. In every whole group of buy plus one units, one is free. So free is the count divided by buy plus one, rounded down, and the line costs the price of the rest.

{{code: BuyGetOne}}

set_buy_get_one needs a product and a buy of 0 or more. Pricing.setRule puts the new rule in the product's one place in the map, so it replaces the percent. set_percent_off(tea, 0) and set_buy_get_one(tea, 0) both remove tea's rule, whichever kind it was, so buy 0 never makes every unit free.

{{code: Store.setBuyGetOne}}

{{code: Pricing.setRule}}

Pricing.total doesn't change. That's the **open-closed principle**: open to new rules, closed to edits of the code that uses them. It holds only while a rule needs nothing but one line's price and count: "buy a pot, get a mug free" needs two lines, and cost sees one.

| Option | Verdict |
|---|---|
| Keep both rules on tea | Breaks: in a side run the percent taken off the buy rule's cost gave 765 for three tea, where it must be 900 |
| Count free units as the count divided by buy | Breaks: in a side run seven tea cost 1800, where groups of three give two free and 2250 |
| A second rule class, put in the product's one place | Our pick |

Still from step 5: Ana's cart is tea 3. set_buy_get_one(tea, 2) answers true, and cart_total(Ana) is 900. add_to_cart(Ana, tea, 4) answers true, cart_lines(Ana) is tea 7, and cart_total(Ana) is 2250. set_buy_get_one(tea, -1) answers false.

{{figure: seven-tea}}

{{fig:seven-tea}} lays Ana's seven tea out in groups. Look at the last one: it is in no whole group, so it is paid.

{{figure: map@buyget}}

Look at the new box, BuyGetOne, beside PercentOff.

The cost: each new kind is a class and a new call on Store and Shop, in both languages. Next, the shop wants 500 off any cart of 3000 or more, and no line rule sees the whole cart.

## Step 7: Take money off the whole cart after the line rules {#spend}

The shop takes 500 off any cart of 3000 or more. Ana's seven tea list at 3150 but cost 2250 after buy two, get one free. A minimum checked against the list sum would take 500 off a cart that only costs 2250 after the tea deal. Then she adds the mug at 1500.

> Think first: Ana's cart holds seven tea, 2250 after buy two, get one free, and the rule is 500 off at 3000. What does her cart cost, and what after she adds the mug at 1500?

The cart rule looks at the whole cart, so it is no line rule. Pricing keeps it as two numbers, a minimum and an amount off, set by set_spend_off(min_cents, off_cents). Both must be 0 or more, and (0, 0) means no rule.

{{code: Store.setSpendOff}}

{{code: Pricing.setSpendOff}}

Pricing.total, in step 5, works in two stages: line rules first, cart rule second. The minimum is held against the subtotal of the first. Its last three lines take the amount off if it is above 0 and the subtotal reaches the minimum, never below 0.

Which stage comes first decides Ana's answer: 3150 would reach 3000, but 2250 doesn't. With the mug the subtotal is 3750, and 500 comes off. checkout prices the cart this way once, and the order keeps that total.

| Option | Verdict |
|---|---|
| Hold the minimum against the prices before line rules | Breaks: in a side run seven tea at a list price of 3150 got the 500 off, so cart_total(Ana) said 1750 where it must say 2250 |
| Make it one more line rule | Breaks: a line rule sees one line; tea at 2250 and the mug at 1500 never reach 3000 alone, so it never applies |
| Two numbers on Pricing, used after every line is priced | Our pick |

Still from step 6: Ana's cart is tea 7, and one mug is on the shelf. set_spend_off(3000, 500) answers true, and cart_total(Ana) is still 2250. add_to_cart(Ana, mug, 1) answers true. cart_lines(Ana) is tea 7, mug 1, and cart_total(Ana) is 3250, from 3750.

set_spend_off(-1, 500) answers false. checkout(Ana) answers O-3. set_spend_off(0, 0) answers true, and order_total(O-3) is still 3250. stock(tea) and stock(mug) are both 0.

{{figure: ana-total}}

{{fig:ana-total}} prices Ana's cart in two stages. Look at the side run: list prices reach the minimum too early.

{{figure: map@spend}}

Look at Pricing's note: then the cart rule.

The cost: one cart rule only. A second, such as a coupon, needs a list and an order between them (Go deeper). Next, Ben has had a mug in his cart since step 4, and Ana has just bought the last one.

## Step 8: Set a cart's units aside while the shopper pays {#hold}

Ben's checkout of his mug fails, since Ana bought it first. Two more mugs arrive. He adds one, so his cart holds two, and asks the shop to hold it for 15 minutes from minute 10. Nobody else may have them, his cart may not change, and his checkout must work with the shelf at 0.

> Think first: The shelf has no mug, and Ben's cart holds mug 1. Two mugs arrive, Ben adds one and holds his cart at minute 10 for 15 minutes. Ana tries to add a mug, Ben tries to change his cart, then checks out. What does each call answer?

hold_cart asks the same Catalog.reserve that checkout does, so every line or none leaves the shelf at once. The cart is marked held, with an end time: now plus hold_minutes, here 25. Before that, hold_cart refuses a missing or empty cart, a cart already held and a hold_minutes below 1.

{{code: Store.holdCart}}

While it is held, add_to_cart and remove_from_cart answer false, through the held checks shown in step 2's code, and reads still work. checkout on a held cart skips reserve, since its units are already off the shelf. It prices them at the rules in force, and its last line ends the hold.

So every unit is always in exactly one place: on the shelf, in a held cart, or in a paid order. That is an **invariant**: a fact that holds after every call, whatever the calls were. Only add_product and restock bring new units. Every other call only moves them between those places.

| Option | Verdict |
|---|---|
| Mark the cart held and take nothing off the shelf | Breaks: in a side run stock(mug) read 2, and Ana's add_to_cart(Ana, mug, 1) answered true |
| Let a held cart change | Breaks: in a side run remove_from_cart(Ben, mug) answered true; two mugs sat off the shelf in no cart and no order, and checkout(Ben) answered the empty string |
| Reserve through Catalog, freeze the cart's lines, and buy the held units | Our pick |

Still from step 7: cart_lines(Ben) is mug 1, and checkout(Ben) answers the empty string. restock(mug, 2) answers true, and add_to_cart(Ben, mug, 1) answers true.

hold_cart(Ben, 10, 15) answers true, and stock(mug) is 0. add_to_cart(Ben, mug, 1) and remove_from_cart(Ben, mug) answer false. So does hold_cart(Ben, 12, 15), since the cart is already held. cart_lines(Ben) is mug 2, and cart_total(Ben) is 3000. add_to_cart(Ana, mug, 1) answers false.

At the hold the mugs stand at shelf 0, held 2 and paid 1: one added and two restocked. Ana's O-3 holds the first mug, back on the shelf since O-1 was cancelled. checkout(Ben) answers O-4, stock(mug) is 0, and order_total(O-4) is 3000.

{{figure: unit-places}}

{{fig:unit-places}} counts the mugs in their places. Look at the total: it never changes.

{{figure: map@hold}}

Look at Cart's note: held until a time.

The cost: held units sit off the shelf until checkout, and nothing gives them back if the shopper walks away. Next, Ana holds the last mug at minute 30 for 10 minutes and leaves.

## Step 9: Give a hold's units back when a call says it ran out {#expiry}

Ana holds the last mug at minute 30 for 10 minutes and leaves. At minute 40 the mug must go back on the shelf, her cart must keep its line, and Ben must be able to buy the mug.

> Think first: The shelf has no mug, and no cart is held. One mug is restocked, and Ana adds it and holds her cart at minute 30 for 10 minutes. What do release_expired(39) and release_expired(40) answer, and what does her cart hold after?

release_expired(now) walks every cart. Each held cart whose end time is at or before now gives its lines back through Catalog.release and stops being held. Its lines stay, and the call answers how many holds ended.

{{code: Store.releaseExpired}}

A hold's **time to live**, how long it lasts, is hold_minutes. We store the end time, now plus that, and look at it only when release_expired runs. checkout takes no time, so a held cart past its end still buys its held units. Shop trusts the time on the call.

Once released, a cart is ordinary: whoever checks out first gets the mug.

| Option | Verdict |
|---|---|
| A timer inside the shop that ends each hold on time | Works at a cost: a clock and a thread, a line of work that runs beside others. A test can't say what time it is, so answers change from run to run |
| End a hold only when now is after its end time | Breaks: in a side run release_expired(40) answered 0, and the mug stayed off the shelf |
| Give back every hold whose end time is at or before the time on the call | Our pick |

Still from step 8: restock(mug, 1), add_to_cart(Ana, mug, 1) and hold_cart(Ana, 30, 10) answer true. stock(mug) is 0. release_expired(39) answers 0. release_expired(40) answers 1, stock(mug) is 1, and cart_lines(Ana) is still mug 1.

add_to_cart(Ben, mug, 1) answers true, and checkout(Ben) answers O-5. checkout(Ana) answers the empty string, and cart_lines(Ana) is still mug 1. release_expired(99) answers 0.

{{figure: hold-times}}

{{fig:hold-times}} lays both holds along the minutes. Look at Ana's bar, minutes 30 to 40, and the call at minute 40; Ben's earlier bar is step 8's.

{{figure: map@expiry}}

Look at Store's note: it gives holds back.

The cost: release_expired walks every cart, a few thousand.

## The final design {#final}

{{figure: map}}

Shop passes every call on. Store owns the carts and the orders, numbers orders, and checks calls that touch both a cart and the shelf, such as checkout. Catalog is the one class that changes the shelf: reserve takes units, and release and restock put them back. Pricing prices a cart in whole cents, a rule per product and then the cart rule.

{{figure: checkout-flow}}

{{fig:checkout-flow}} follows an ordinary checkout, Ana's at step 7, where every line fits. Look at message 2: Catalog checks both lines before it takes either.

{{figure: hold-flow}}

{{fig:hold-flow}} follows Ben's hold and checkout at step 8. Look at message 4: checkout skips reserve.

## In the interview {#interview}

One way to use 50 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: the calls, the units, what is refused |
| 8 | Steps 1 and 2: products and carts |
| 12 | Steps 3 and 4: checkout and orders |
| 12 | Steps 5 to 7: the discounts |
| 8 | Steps 8 and 9: holding a cart |
| 5 | A change from Go deeper, or two checkouts at once |

Write reserve, Store.checkout and Pricing.total in full. If time runs short, speak the holds, but keep the one method that takes units.

What each level should show:

{{levels}}

## Recap {#recap}

Each thing Ana and Ben did moved a rule into its home.

1. The mug and the tea: a Product per sku, made once every check passes.
2. Two carts, one mug: lines of sku and count, taking nothing off the shelf.
3. Ana's failed checkout: check every line, then take every unit.
4. Ben's cancel and the new price: an order copies its lines and its total.
5. 15 percent off: a rule per product, in whole cents, rounded down on the line.
6. Buy two, get one free: a second rule class in the same place.
7. 500 off at 3000: the cart rule, after the line rules.
8. Ben's hold: the same reserve, a frozen cart, a checkout that skips the shelf.
9. Ana walks away: a call with a late enough time gives the units back.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

The first four are changes an interviewer may ask for.

### Two checkouts for the last mug at once {#last-item-race}

"Ana and Ben check out for the last mug at the same moment, from two threads. What goes wrong?"

Without a lock, a guard that lets one caller in at a time, both checkouts can run reserve's first walk before either runs the second.

{{figure: two-checkouts}}

A side run from the end of step 2 ran the halves of Store.checkout in that order. Both found the mug, and both read O-1 as the next id. stock(mug) went to -1, and the orders map kept one O-1, Ana's: Ben's mug was gone with no order.

A lock around the shelf alone keeps the count right. But take Ana's tea order and Ben's mug order, both of which fit: each reserve runs whole, yet both read O-1 and one order is lost.

The fix is one lock in Store that every call takes, reads too. Store returns the total or status itself, so Shop reads nothing outside the lock. A plain lock is enough, since no Store method calls another.

### A coupon each shopper may use once {#coupon-codes}

"A coupon takes 10 percent off a whole order, and each shopper may use it once. What changes?"

Pricing holds one cart rule as two numbers, so a second needs a type for cart rules and a list in a stated order. Its 10 percent rounds down, like PercentOff. Store marks the coupon as used when checkout succeeds, not when cart_total shows the discounted total.

{{figure: twist-coupon}}

### Return one product and get money back {#returns}

"A shopper returns one product from an order and wants money back. How much?"

An order keeps its lines and one total, so nothing says what a line cost. So keep each line's charge at checkout. Share the cart rule by each line's part of the subtotal, rounded down, with the last line taking the rest. So 100 off over lines of 1000 and 2000 is 33 and 67.

{{figure: twist-returns}}

On O-3, tea was charged 1950 and the mug 1300. Returning the mug refunds 1300 and puts it back through Catalog.release.

### Stock in several warehouses {#warehouses}

"Stock sits in several warehouses, and one order may ship from more than one. What changes?"

A Product's one count becomes a count for each place. reserve keeps its two walks: the check sums the places, and the take draws from them in a fixed order. Each order line and each held cart records where its units came from, so a cancel or an expiry returns them there. Cart and Pricing stay; add_to_cart's shelf check sums the places.

{{figure: twist-warehouses}}

### In a machine coding round {#coding-round}

A machine coding round asks for a working program, written alone and then shown running. In Java, write a file for each class, DiscountRule.java included. Python groups them by job into five files, such as catalog.py and pricing.py.

{{timeplan}}

Get the shelf and carts right first, then reserve and checkout, then the rules; holds come last. Keep time for a demo of Ana and Ben's last mug. The reviewer asks which method takes units and what a new rule touches.

### In an implementation round {#stage-by-stage}

In an implementation round the work comes in four parts, each tested before the next: steps 1 and 2, 3 and 4, 5 to 7, then 8 and 9.

The tests catch a failed checkout that took units, a second cancel, the minimum before line rules and a release at the end time. The fixed tests pass five wrong versions, so trace them yourself. One cart keeps the price a line was added at. One keeps a buy rule after a percent of 0. One floors a discount from a float, one holds an emptied cart, and one takes a negative restock.
