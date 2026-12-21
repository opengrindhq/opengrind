## The question {#question}

An exchange trades one share. Traders send orders: an order is a request to buy or to sell a number of shares at a price. When a buy and a sell agree on a price, they trade. We design the classes behind the one class the tests call, Exchange.

Two rules decide who trades. The best price goes first, and at one price, the order that came first. Orders that don't trade at once wait in the book until a later order trades with them.

One problem to keep in mind. Four sells wait, and a buy arrives whose price suits three of them.

{{figure: morning}}

Steps 3 and 4 decide which sell it takes. Hold the question until then.

## What we're building {#scope}

Ask before you draw a class.

| You ask | They say |
|---|---|
| What is a side, a price, and the order of arrival? | Buy or sell, in lower case. Price and quantity are whole numbers above 0, the price in paise (hundredths of a rupee). The order of the calls is the order of arrival. |
| Can an id come back once its order is done? | No. An id ever accepted is never accepted again. |
| Which waiting orders does a new order trade with, at whose price? | Those whose price suits it, best price first, then first come. The waiting order's price, for the smaller quantity; the rest waits at its own price, last in line. |
| What happens to a request that can't be met? | Nothing throws. It answers -1, false, the empty string or an empty list, and changes nothing. |
| What comes later, and how big is it? | Cancels, changes and other kinds of order. A few thousand orders waiting, one call at a time. |

These are the calls, one a row. Names are written the Python way; Java spells them bestBid, filledQty and so on. Arguments go in the order of the Takes column, and each call is built in the step that needs it.

| Call | Takes, in this order | Answers; when refused |
|---|---|---|
| place | id, side, price, quantity | how much traded in this call; -1 |
| trades | nothing | every trade, oldest first |
| best_bid, best_ask | nothing | the highest waiting buy price, the lowest waiting sell price; 0 |
| depth | side, levels (the most lines wanted) | price x quantity lines, best first; an empty list |
| status | id | open, partial, filled or cancelled; the empty string |
| remaining, filled_qty | id | the quantity still waiting, the quantity traded; -1 |
| cancel | id | true; false |
| reduce_to | id, quantity | true; false |
| place_typed | id, side, price, quantity, kind | as place; -1 |

A trade is one line: buy id, sell id, quantity@price. So B1 S1 2@99 means B1 bought 2 from S1 at 99 paise. A depth line such as 102x2 means 2 wait at 102.

We follow one morning of 57 calls on one Exchange, numbered in order; call 1 makes it. A buy's id is B and a number, a sell's S and a number, though any non-empty text is valid.

Every value below comes from running the reference, our working solution in Python and Java. It has no lock (a guard letting one caller in at a time), no thread (a line of work running beside others), no clock, disk or randomness. A restart forgets everything.

Your code is checked by 45 fixed tests, 15 in each of three stages. A slip is a wrong version of one rule, written into a copy of the Python reference. "2 of the 15 tests" counts what it fails among the stages reached so far: 15 for steps 1 to 6, then 30, then 45.

One test's prices pass 32 bits, so Java holds them in a long, a 64-bit whole number. Not now: orders with no price, fees, a trader's cash or shares, saving to disk, and two callers at once.

## Step 1: Check a request, then keep the order by its id {#orders}

B1 asks to buy 5 at a price of 0, which must be refused and change nothing. B1 then asks again at 99, which must be accepted, and at 98, which must be refused: the id is taken.

> Think first: Nothing has been placed yet. Then come place(B1, buy, 0, 5), place(B1, buy, 99, 5) and place(B1, buy, 98, 1). What does each answer, and what is kept after each?

Order holds an id, a side, a price and a quantity. OrderBook keeps every accepted order in a map: a lookup from a key to a value, here from the id to the order. It never takes one out, so an id is used for good.

OrderBook's submit checks the whole request first. The id is not empty and not in the map, the side is buy or sell, and the price and quantity are above 0. Only then does it make the Order and store it. A refused request returns nothing (None in Python, null in Java), and the map is as it was.

The tests call Exchange. It passes each call to OrderBook and turns "nothing" into each method's answer, -1 for place. That makes it a **facade**: one small class in front that passes each call on and turns "nothing" into the answer the caller expects.

So calls 2 to 4 answer -1, 0 and -1, and the map holds B1 alone.

{{figure: checks}}

Each table of options judges one option a row: it breaks, works at a cost, or is our pick.

| Option | Verdict |
|---|---|
| A Trader class holding its orders | Works at a cost: a trader is only the text of an id, so the class holds a list and does nothing |
| Buy and Sell subclasses (classes built on Order) | Works at a cost: they differ in one comparison |
| One Order class, one map by id, every check first | Our pick |

Two slips. Store the order whenever its id is new, then check the rest, and call 3 answers -1: the refused call 2 took B1. It fails 1 of the 15 tests. Throw an error for a bad request, and call 2 raises: 3 of the 15.

This picture is a class diagram: a box per class, and a line where one class owns or uses another. It grows with each step.

{{figure: map@orders}}

The map keeps every accepted order, done or not, so memory grows with every order ever accepted, not only the few thousand waiting. Next, S1 offers to sell 2 at 97 while B1 waits at 99, and nothing decides whether they trade.

## Step 2: Trade at the price of the order that waited {#first-trade}

B1 waits to buy 5 at 99, and S1 offers 2 at 97. They can trade, since B1 will pay up to 99 and S1 will take 97 or more. Nothing yet says at which price, or how many.

> Think first: B1 waits to buy 5 at 99, and nothing else waits. Then come place(S1, sell, 97, 2) and trades(). What do they answer, and what is left of B1?

A price on an order is a limit: the most a buyer will pay, the least a seller will take. That makes it a **limit order**, an order whose price is a limit.

A new order trades with a waiting order of the other side when the prices meet or cross. So a buy trades at or above the sell, a sell at or below the buy. The trade is for the smaller quantity left, at the waiting order's price: it was there first, and the new one crossed to meet it.

Trade holds the buy id, the sell id, the quantity and the price, and writes itself as one line, buy id first, whoever arrived. OrderBook keeps the trades in a list, in order, and trades() returns their lines.

{{code: Trade}}

Call 5 crosses: 99 is above 97. Two trade, at 99, so place answers 2, and call 6 gives B1 S1 2@99. B1 has 3 left, still waiting at 99. Step 5 shows the matching code.

{{figure: whose-price}}

Three slips, each failing 6 of the 15 tests. Trade at the new order's price, and call 6 shows B1 S1 2@97, though B1 offered 99 first. Trade only when prices pass each other, and a sell at 99 would wait beside B1 untraded, though both accept 99. Write the new order's id first, and call 6 shows S1 B1 2@99.

{{figure: map@first-trade}}

The trade list only grows, one line per trade. Next, sells wait at 101, 100 and 100, a buy at 101 arrives, and every one of them suits it.

## Step 3: Split the book in two sides, best price first {#best-price}

Sells wait: S2 at 101, then S3 and S4 at 100. B2 wants 2 at 101. Look through the sells in the order they came, and B2 takes S2 at 101, though 100 is on offer.

> Think first: B1 waits to buy 3 at 99. Sells wait, in the order they came: S2 for 4 at 101, S3 for 3 and S4 for 4 at 100, and S5 for 5 at 103. Then place(B2, buy, 101, 2). At what price does B2 trade, and what must the book keep to find it?

The best price must go first: the lowest sell for a buy, the highest buy for a sell. So the book has two sides. Each is a map from a price to the orders waiting at it, and hands out its best price. BookSide is one side, told whether it holds buys.

{{code: BookSide.add}}

Java keeps the prices in a **sorted map**, a map that keeps its keys in order: a TreeMap, reversed for buys, so the best price is its first key. Python's reference keeps a plain dict and takes the max or min of its keys.

{{code: BookSide.best}}

Placing the four sells answers 0 each. B2 asks the sell side for its best price, 100; it suits, so B2 trades 2 there. Which of the two at 100 it takes is the next step's.

{{figure: by-arrival}}

| Option | Verdict |
|---|---|
| One list kept sorted by price, then arrival | Works at a cost: the same answers in every test and the morning; each new order shifts the list |
| A BuySide and a SellSide class | Works at a cost: every method twice, to flip one comparison |
| One BookSide, told which way it ranks | Our pick |

Two slips. Take the first sell that suits in arrival order, and call 11 trades with S2 at 101: 1 of the 15 tests. Rank both sides lowest first, and a sell meets the lowest buy: in a side run with buys at 99 and 102, a sell at 98 traded at 99. That fails 2 of the 15.

{{figure: map@best-price}}

Java's sorted map finds the best price in a few steps; Python's dict looks at every price, a few thousand at most. Next, S3 and then S4 wait at 100, and nothing says which one B2 takes.

## Step 4: At one price, first come, first served {#arrival}

At 100, S3 waits with 3 and then S4 with 4. B2 takes 2 of them. Later B3 wants more than both, and if S3 lost its turn after trading part, S4 would go first.

> Think first: Sells wait at 100, S3 for 3 and then S4 for 4. Then place(B2, buy, 101, 2), and later place(B3, buy, 102, 11). Which sell does B2 trade with, and which does B3 trade with first?

Each price gets its own line: a queue, where orders join at the back and leave from the front. PriceLevel is that line. A new order joins at the back, and matching reads the front.

{{code: PriceLevel.add}}

{{code: PriceLevel.first}}

An order that trades part stays at the front, since it came first. So arrival order needs no field and no sort: the line keeps it. With the best price first, this is **price-time priority**: the best price trades first, and at one price the order that came first.

Call 11 trades with S3, the front: B2 S3 2@100. The line is now S3 with 1, then S4 with 4. When B3 comes at call 13, it takes S3's last 1 first, then S4's 4.

{{figure: line-at-100}}

| Option | Verdict |
|---|---|
| A time stamp on each order, and the line sorted by it | Works at a cost: the same answers in every test and the morning; a field and a sort to say what the line already says |
| A queue per price | Our pick |

Three slips, each run on the morning. Take the newest at one price, and call 11 trades B2 S4 2@100: 2 of the 15 tests. Take the biggest, and S4 again goes first. Send a part-traded order to the back, and B3's trades list S4 before S3; those two fail 0 of the 15 tests, though the morning shows both.

{{figure: map@arrival}}

Joining at the back and reading the front are one step each. Next, B3 wants 11 at 102, the line at 100 holds 5, and nothing carries on to the next price.

## Step 5: Keep trading, then let the rest wait {#sweep}

B3 wants 11 at 102. The line at 100 holds 1 and 4, the line at 101 holds 4, and 103 is too dear. One trade gives B3 only 1, so it must go on, price by price, and what is left must wait.

> Think first: Sells wait at 100 (S3 with 1, then S4 with 4), 101 (S2 with 4) and 103 (S5 with 5). B1 waits to buy 3 at 99. Then come place(B3, buy, 102, 11) and trades(). What does place answer, which trades are added, and where is the rest?

An order's filled is what it has traded so far, and its remaining is its quantity minus filled; step 9 shows Order whole. Matching is one loop on the book:

1. Take the other side's best line. Stop if there is none, or if its price doesn't suit.
2. Trade the line's front order: the smaller remaining, at the line's price.
3. If that order is used up, take it out of its line, and drop the line if it empties.
4. Repeat while the new order has some remaining.

acceptable is the price test. BookSide.remove takes an order out and drops an empty line.

{{code: OrderBook.match}}

match returns the count it traded, which nothing reads: Exchange answers the order's filled, the same thing, since a new order had filled nothing.

What is left then waits at its own price, at the back of its line. That is a **resting order**, one waiting in the book for a later order to trade with it. A used-up order leaves its line but stays in the map.

{{code: OrderBook.rest}}

{{figure: b3-crosses}}

Call 13 answers 9, and call 14 adds B3 S3 1@100, B3 S4 4@100 and B3 S2 4@101. B3's 2 left wait at 102.

| Option | Verdict |
|---|---|
| Trade only within the first line | Breaks: call 13 answers 5, and 6 of B3 wait at 102 while S2 sells at 101. Fails 2 of the 15 tests |
| One loop over the best line, again and again | Our pick |

One trade per order: call 13 answers 1, 3 of the 15. The rest waits at its last trade's price: B3's 2 wait at 101, 1 of the 15. An emptied line left in place: call 13 raises, asking that line for its front, 5 of the 15. An order forgotten once used up: its id is free again, where a test expects -1, 1 of the 15.

{{figure: map@sweep}}

Each pass asks for the best line again, at step 3's cost. Next, buys wait at 102 and 99 and a sell at 103, and nobody outside can see that.

## Step 6: Read the best prices and the depth {#read}

After B3, a trader asks for the best buy price, the best sell price and how much waits at each price. B3 has 2 left of 11 at 102, and B1 3 of 5 at 99. Nothing answers yet.

> Think first: Buys wait at 102 (B3, 2 left of 11) and 99 (B1, 3 left of 5). One sell waits at 103 (S5, 5). What do best_bid(), best_ask(), depth(buy, 5) and depth(sell, 5) answer?

The best waiting buy price is the bid, and the best waiting sell price the ask: together, the **bid and ask**. Each is its side's best line's price, or 0 when the side is empty; bestAsk does the same with the sells.

{{code: OrderBook.bestBid}}

A line's quantity is the sum of what is left on each order in it, worked out when asked. So a partly traded order counts only what still waits.

{{code: PriceLevel.quantity}}

depth walks a side's lines best first and writes each as price x quantity, up to the count asked. OrderBook's depth gives an empty list for a side that isn't buy or sell, or a count below 1. Java's loop stops at the count; Python's sorts every price, through BookSide.ordered, then cuts.

{{code: BookSide.depth}}

Calls 15 to 18 answer 102, 103, 102x2 and 99x3, then 103x5.

{{figure: book-after-b3}}

| Option | Verdict |
|---|---|
| A running total kept on each line | Works at a cost: the same answers in every test, if every change to an order's quantity also changes its line's total |
| Add up what is left when asked | Our pick |

Two slips. Count the orders at each price: call 17 answers 102x1 and 99x1, and 5 of the 15 tests fail. Add up each order's quantity as placed: call 17 answers 102x11 and 99x5, counting what already traded, 4 of the 15.

{{figure: map@read}}

Each depth line walks its line's orders, a few thousand at most. Next, B3 has traded 9 of 11, and nobody can ask how far it has got.

## Step 7: Work out an order's progress, never store it {#progress}

Traders want to know how far an order has got. B3 asked for 11, traded 9 and has 2 waiting. S2 is used up, and S5 hasn't traded. Each answer must agree with the trades.

> Think first: B3 asked for 11 and has traded 9. B1 asked for 5 and traded 2. S2 asked for 4 and traded 4, and S5 asked for 5 and traded nothing. What do status, remaining and filled_qty answer for B3, and status for the other three?

Order stores its quantity and what has filled, and nothing more about its progress. Its status is worked out when asked: filled when all of it has traded, partial when some has, open when none has. Nothing writes a status word, so nothing can forget to. An order that has traded part is a **partial fill**.

The code already has the cancelled line at its top; the next step explains it.

{{code: Order.status}}

Exchange's status looks the order up and asks it, and gives the empty string for an unknown id. Its remaining and filled_qty have the same shape and give -1 there.

{{code: Exchange.status}}

Calls 19 to 25 give partial, 2 and 9 for B3, partial and 3 for B1, filled for S2 and open for S5.

{{figure: four-orders}}

| Option | Verdict |
|---|---|
| Store a status word, set by each fill | Works at a cost: the same answers in every test and the morning, but every method that changes an order must also set the word |
| Store quantity and filled, and work the rest out | Our pick |

{{figure: map@progress}}

The cost is a few comparisons on every ask. Next, B3's trader wants the 2 waiting at 102 taken back.

## Step 8: Cancel what is left, and keep the order {#cancel}

B3's trader cancels the 2 waiting at 102, and the 9 already traded must stay traded. Then S2, already used up, is cancelled too, and someone places B3 again.

> Think first: Buys wait at 102 (B3, 9 traded of 11) and 99 (B1, 3 left). S2 traded all 4 of its quantity earlier. Then come cancel(B3), cancel(B3) again, cancel(S2) and place(B3, buy, 102, 1). What does each answer, and what does status(B3) say?

cancel finds the order by id. If nothing of it waits, the answer is false and nothing changes: an unknown id, an order used up, an order already cancelled. Otherwise it takes the order out of its line, drops the line if it empties, and sets the order's cancelled flag.

{{code: OrderBook.cancel}}

Once the flag is set, remaining answers 0. The order stays in the map, so its id stays used and its trades stay counted, and status says cancelled even after a partial fill. With one call at a time, whichever of a cancel and a trade came first wins.

| Call | Answer |
|---|---|
| 26 cancel(B3) | true; the line at 102 goes |
| 27 to 30: status, filled_qty, remaining of B3; best_bid | cancelled, 9, 0; 99 |
| 31 cancel(B3), 32 cancel(S2), 33 place(B3, buy, 102, 1) | false, false, -1 |

{{figure: cancel-b3}}

| Option | Verdict |
|---|---|
| Set filled back to 0 | Breaks: call 28 answers 0, but B3's 9 trades stand. Fails 2 of the 30 tests |
| Take it out of its line, flag it, keep it in the map | Our pick |

The flag set, the order left in its line: call 30 answers 102, a price with nothing waiting, 4 of the 30. The order deleted from the map: call 27 answers the empty string and call 33 accepts B3 again, 5 of the 30. Partial checked before cancelled: call 27 answers partial, 2 of the 30. A cancel of a used-up order answering true: call 32, 1 of the 30.

{{figure: map@cancel}}

Taking an order out of the middle of its line walks the line, a few thousand orders at most. Next, B1's trader wants to wait for less, without losing its place ahead of a later order.

## Step 9: Lower an order without losing its place {#lower}

B1 has 3 of 5 waiting at 99, and B4 waits behind it with 4. B1's trader wants to wait for only 1. S6 then sells 3 at 99, and if B1 has lost its place, B4 takes all three.

> Think first: B1 waits at 99 with 3 left of 5, as it has traded 2, and B4 waits behind it with 4. Then come reduce_to(B1, 4), reduce_to(B1, 1) and place(S6, sell, 99, 3). What does each answer, and which trades does S6 make?

reduce_to sets what is waiting to a smaller number: only while some waits, and only from 1 up to one less than what waits now, not what was placed. The order stays where it is in its line.

{{code: OrderBook.reduceTo}}

Order's own reduceTo sets its quantity to what has filled plus the new number. Here is Order whole, now finished.

{{code: Order}}

Lowering can't harm the orders behind, so it keeps its place. Raising would take more ahead of them, so it is refused.

| Call | Answer |
|---|---|
| 34 place(B4, buy, 99, 4), 35 depth(buy, 5) | 0, 99x7 |
| 36 reduce_to(B1, 4) | false: not below the 3 waiting |
| 37 reduce_to(B1, 1), 38 depth(buy, 5) | true, 99x5 |
| 39 place(S6, sell, 99, 3) | 3: B1 S6 1@99, B4 S6 2@99 |
| 41 status(B1), 42 remaining(B4) | filled, 2 |

{{figure: lower-b1}}

| Option | Verdict |
|---|---|
| A running total on each line, not changed here | Breaks: call 38 answers 99x7 after B1 is lowered. Fails 1 of the 30 tests |
| Change the order where it stands | Our pick |

Out and back in: B1 goes behind B4, and S6 trades B4 S6 3@99, 1 of the 30. Compared with the quantity placed: call 36 answers true and raises B1 to 4, 1 of the 30. The quantity set to the new number: call 38 answers 99x3, 1 of the 30. Any number of 1 or more: call 36 answers true, 2 of the 30.

{{figure: map@lower}}

The cost is one look-up and one assignment. Next, some traders want an order that never waits, and some want all or nothing.

## Step 10: Let the order's kind decide what happens to the rest {#kinds}

The interviewer asks for orders that never wait. B5 wants 8 at 103 now, with nothing left waiting, and only S5's 5 suit. A word on the call names the kind, and an unknown word, such as stop, must be refused and leave the id free.

> Think first: B4 waits to buy 2 at 99, and one sell waits, S5 with 5 at 103. Then come place_typed(B5, buy, 103, 8, stop), place_typed(B5, buy, 103, 8, ioc), status(B5) and best_ask(). What does each answer?

Every kind matches the same way; they differ in what happens to the rest. So matching stays one routine on the book, and a small class chosen by the kind decides the rest, in one method, submit. Limit lets the rest wait. ImmediateOrCancel, ioc for short, cancels it.

{{code: Limit}}

{{code: ImmediateOrCancel}}

That is the **strategy pattern**: each way of doing one job in a class of its own, picked when the call comes. In Java the kinds share an interface, OrderKind: a promise that a class has these methods. Python's kinds are plain classes with the same method.

```java
interface OrderKind {
    void submit(OrderBook book, Order order);
}
```

```python
KINDS = {"limit": Limit(), "ioc": ImmediateOrCancel(), "fok": FillOrKill()}  # kinds.py
```

Python finds a kind in KINDS; Java's OrderBook has a private switch, kindNamed. OrderBook's submit looks the kind up with the other checks, so an unknown kind uses no id. Exchange's place is place_typed with the kind limit.

{{code: OrderBook.submit}}

| Call | Answer |
|---|---|
| 43 place_typed(B5, buy, 103, 8, stop) | -1; B5 is still free |
| 44 place_typed(B5, buy, 103, 8, ioc) | 5: B5 S5 5@103, then the 3 left are cancelled |
| 45 to 48: status(B5), remaining(B5), best_bid, best_ask | cancelled, 0, 99, 0 |

{{figure: b5}}

| Option | Verdict |
|---|---|
| An if on the kind name inside submit | Works at a cost: the same answers in every test and the morning; each new kind is another branch |
| One class per kind, chosen by name before anything is stored | Our pick |

Three slips. ioc treated as a limit order: B5's 3 wait, and call 47 answers 103, 5 of the 45. Nothing done with the rest: call 45 answers partial and call 46 answers 3, for an order in no line, 4 of the 45. The order stored before its kind is looked up: call 43 takes B5, so call 44 answers -1, 2 of the 45.

{{figure: twist-order-types}}

{{figure: map@kinds}}

A new kind is a new class and its name in KINDS or Java's switch, and it can use only what the book offers. Next, B6 wants 6 at 104, all or nothing, and only 4 suit: matching first would trade those 4 before anyone knows.

## Step 11: Count first, and trade only if all of it is there {#count-first}

Sells wait at 104 (S7 with 4) and 105 (S8 with 4). B6 wants 6 at 104, all or nothing, and only 4 suit its price. Match first, and 4 have traded before we learn it can't be all.

> Think first: Sells wait at 104 (S7, 4) and 105 (S8, 4), and B4 waits to buy 2 at 99. Then come place_typed(B6, buy, 104, 6, fok), depth(sell, 5), place_typed(B7, buy, 105, 6, fok) and depth(sell, 5). What does each answer?

Ask before changing anything. available walks the other side's lines best first, through BookSide.ordered, and adds up what suits. It stops once it has enough or a price doesn't suit, only reads, and never answers more than the quantity asked.

{{code: OrderBook.available}}

FillOrKill matches the usual way if there is enough, and otherwise cancels the order with the book untouched. That is a **fill-or-kill** order: one that trades its whole quantity at once, or not at all. Its id is used either way, and a killed one answers 0.

{{code: FillOrKill}}

| Call | Answer |
|---|---|
| 51 place_typed(B6, buy, 104, 6, fok), 52 status(B6) | 0, cancelled: only 4 suit |
| 53 depth(sell, 5) | 104x4, 105x4 |
| 54 place_typed(B7, buy, 105, 6, fok), 55 status(B7) | 6, filled: B7 S7 4@104, B7 S8 2@105 |
| 56 depth(sell, 5) | 105x2 |

{{figure: b6-b7}}

| Option | Verdict |
|---|---|
| Match, and undo every trade if it comes up short | Works at a cost: the same answers in every test and the morning, but the undo must restore fills, lines and the trade list |
| Add up only the best line | Breaks: call 54 answers 0, though 104 and 105 hold 8. Fails 3 of the 45 tests |
| Count what suits, reading only, then match or cancel | Our pick |

Count every price: B6 trades 4, so call 51 answers 4, 1 of the 45. Trade what you can and cancel the rest: call 51 answers 4, 3 of the 45. Go ahead only on more than enough: none can ever pass, since available never says more than asked, 5 of the 45. Answer -1 for a killed order: call 51, though B6's id is used, 4 of the 45.

{{figure: map@count-first}}

Every fill-or-kill reads its lines twice, once to count and once to trade. This is the final design.

## The final design {#final}

This is the class diagram, whole, with every field and method.

{{figure: map}}

Exchange passes every call on. OrderBook checks every request, keeps every order by id and the trade list, and runs the one matching loop. Each BookSide hands out its best line, each PriceLevel keeps arrival order, and each Order works out its progress. A kind decides only what happens to the rest.

A sequence diagram has a vertical line per class; an arrow is a call, and a dashed arrow an answer. This one follows B3's call 13 through every class.

{{figure: b3-place}}

## In the interview {#interview}

One way to use 50 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: the calls, the units, what is refused |
| 10 | Steps 1 to 3: orders by id, the first trade, two sides |
| 10 | Steps 4 to 6: the line at a price, the loop, reading the book |
| 10 | Steps 7 to 9: progress, cancel, lower |
| 10 | Steps 10 and 11: kinds of order |
| 5 | A twist from Go deeper, or two callers at once |

Write match, cancel and available in full. Short of time, trace B3 across two prices.

What each level should show:

{{levels}}

## Recap {#recap}

1. B1 at a price of 0: check everything, then keep the order by id.
2. S1 meets B1: the smaller quantity, at the waiting order's price.
3. Sells at 101 and 100: two sides, each handing out its best price.
4. S3 and S4 at 100: a queue per price, where a part-traded order keeps its place.
5. B3 for 11: one loop over the best line, then the rest waits.
6. Reading the book: what is left, added up when asked.
7. B3's progress: store quantity and filled, work the status out.
8. B3 cancelled: out of its line, flagged, kept by id.
9. B1 lowered: changed where it stands, against what waits now.
10. B5 never waits: a class per kind decides the rest.
11. B6 all or nothing: count, reading only, before any trade.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### A cancel and a trade at the same moment {#two-callers}

"A cancel and a match arrive from two threads at the same moment. How do you decide who wins?"

The tests make one call at a time, so the reference has no lock. We played its own steps by hand in one bad order, just before S6's call 39.

{{figure: race}}

S6's loop reads B1 as the front at 99. Then cancel(B1) runs whole and answers true. S6 trades B1's remaining, now 0, logs B1 S6 0@99, and fails taking B1 out of a line that no longer holds it. So place throws, yet S6's id is used.

The fix is one lock around each whole Exchange call, readers too. A lock inside OrderBook alone is not enough, since Exchange reads the order's filled after the book returns. In a second hand-played case, another sell traded a just-rested B9 in that gap, and B9's place answered 1 though its call traded nothing.

```java
public synchronized long placeTyped(String id, String side, long price, long quantity, String kind) {
    // the same body; every public method of Exchange is synchronized too
}
```

```python
def place_typed(self, id, side, price, quantity, kind):
    with self.lock:  # threading.Lock(), made in __init__, taken by every method
        ...  # the same body
```

{{figure: race-locked}}

Whoever takes the lock first wins. Cancel first: true, then S6 trades B4 S6 3@99. Place first: 3, then the cancel answers false.

### An order that sleeps until a price is reached {#sleeping-orders}

"A stop order sleeps until the price of the last trade reaches its trigger, then becomes a normal order. How do you add it?"

{{figure: twist-stop}}

Sleeping orders wait in a new StopBook, outside both sides, so matching never sees them. After each submit, the book wakes every stop the last trade price has reached, in arrival order, as a limit order, until none wakes.

In a side run, T1 sleeps to sell 2 at 99 until a trade at 99. S6's trade wakes it, and T1 takes B4's last 2. match is unchanged; submit and Exchange change.

### An order that shows only part of itself {#hidden-size}

"A large order should show only a slice of its quantity and refill the slice as it trades. What changes?"

{{figure: twist-iceberg}}

This is more than a new kind. Order keeps a shown slice, and a line totals only slices. match itself changes: a used slice with more hidden refills and goes to the back of its line.

In a side run S4 shows 2 of its 4, so the sell depth says 100x5, and B3 trades S4's 4 as two trades of 2. The count before a fill-or-kill sees only slices, so it can kill an order with enough hidden.

### Cash and shares that must cover an order {#accounts}

"Traders have cash and shares, and an order must be covered. Where does that go?"

{{figure: twist-accounts}}

A new Accounts class reserves cover when an order is accepted, and frees it on each trade and cancel. Order names its trader. The book returns no list of one call's trades, so Exchange reads the end of the trade list.

In a side run B3 reserves 102 x 11 = 1,122 paise, pays 904, and gets 14 back at its trades and 204 at its cancel. One test buys three billion at four billion, a product past Java's long: check it before reserving.

### What each call costs, and the fix {#costs}

{{figure: costs}}

Java's TreeMap finds the best price in time that grows with the logarithm of the number of prices; Python's dict looks at every price, on every pass. BookSide.ordered copies every line in both, so the count before a fill-or-kill grows with the prices in both.

In a Python side run, one buy sweeping 4,000 prices took under a tenth of a second, and 4,000 cancels at one price under half a second. Sorted prices (bisect) and each line a map by id change no answer in any test.

### In a machine coding round {#coding-round}

A machine coding round is a timed exercise in working code. Write a file per job: Exchange, OrderBook, BookSide with PriceLevel, Order with Trade, and the kinds.

{{timeplan}}

Get matching right before any kind, and leave time for a demo of the morning. The reviewer asks where a new kind goes, why there is no Trader class, whose price a trade takes, and what a refused call changes.

### In an implementation round {#stage-by-stage}

An implementation round gives the work in three parts, each tested before the next: steps 1 to 6, 7 to 9, and 10 and 11.

The tests catch equal prices, the waiting price, an id after its order filled, a cancelled partial's fill and a lowered order's place. None catches a partly traded order losing its place, a sell cancelled, a sell's rest waiting at its last trade's price, or Java summing depth in a 32-bit int.
