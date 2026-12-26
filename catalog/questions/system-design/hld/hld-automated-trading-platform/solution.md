## The question {#question}

Customers write trading rules, and we run them. A rule watches live prices and places orders by itself, with nobody clicking. A bad one can lose a lot of money in seconds.

So every order must be checked before it leaves. A rule must be easy to stop, and afterwards we must be able to say why it acted.

{{figure: question}}

We'll follow one customer, Ines. She writes a rule for shares of Marlin, a made-up company: buy 100 when it trades at $20 or less, until I hold 300. Sell them all at $21 or more. Her account may never hold over 400.

Here's a problem to keep in mind. Marlin trades at five prices under $20, a few thousandths of a second apart. The exchange takes {{reply_ms}} to answer an order. So each time, the rule sees that it holds 0, and buys 100, as {{fig:five-prices}} shows.

{{figure: five-prices}}

That's 500 shares, from a rule that says 300. What should have stopped the fifth buy? Steps 2 and 3 answer it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Who writes the strategies, and where do they run? | Customers write them as small functions. We run them on our machines. |
| How fast is "very low delay"? | From a price reaching us to the order leaving us, {{budget_ms}} for 99 in 100 orders. Not microseconds. |
| How many strategies, and how fast do prices come? | {{strategies}}. One busy stock can send {{hot_ticks}} when news breaks. |
| What can a strategy see and send? | What a stock last traded at, and the best prices buyers and sellers offer now. It sends orders to buy or sell, each with the worst price it takes. |
| Which limits must hold? | The size of an order, how far its price may be from the market's, the shares held of one stock, orders a second, and the loss in a day. The customer sets them for the account, under a ceiling of ours. |
| May a strategy sell shares it doesn't hold? | No. |
| When a strategy is stopped, do we sell what it holds? | That's the customer's choice. Unless they say so, we keep the shares. |
| What can we rely on from the exchange? | It numbers every price. It answers an order in about {{reply_ms}}, takes each order id only once, and can tell us what became of any order. A new login cuts the old connection, and nothing sent on the old one can arrive after that. |

A **strategy** is a customer's rule while it runs. If nobody will trade at an order's worst price, the order waits at the exchange until someone does, or until we cancel it.

So we're building a platform that does four things:

- Runs strategies on live prices, and checks every order, with no way around the check.
- Stops a strategy at once, by hand or when it loses too much.
- Puts a new version live without risking the account to find out if it works.
- Shows, afterwards, why a strategy did or didn't act.

The limits must hold through any one machine dying. Records are kept for {{retention_years}}.

We're not building trading in microseconds, moving cash in and out, or the exchange itself.

## The numbers that matter {#numbers}

Three numbers decide this design.

- **{{budget_ms}}** from price to order. It decides what may sit between the two.
- **{{reply_ms}}** for the exchange to answer. Many prices come in that time, so a limit must count orders with no answer yet.
- **{{hot_ticks}}** from one busy stock. A slow rule can't look at every one of them.

{{all-numbers}}

## Step 1: Run one rule on live prices {#one-rule}

Ines wants her rule to act on Marlin's price while she does something else.

> Think first: What's the least we need to run Ines's rule without her?

A strategy is a small function. We call it with the newest price and the shares it holds, and it returns the orders it wants. Often that's none. Here's Ines's version 1.

```text
version 1, called with each price:
  if price <= 20 and held < 300:  buy 100
  if price >= 21 and held > 0:    sell all of it
```

"Price" here is what Marlin last traded at. Each order also names the worst price it takes. Ines allows 5 cents either way, so an order usually trades at once.

{{figure: one-call}}

{{fig:one-call}} shows one call. Marlin trades at 19.99, she holds 0, and the function returns a buy of 100 at up to 20.04.

One server, which we'll call a runner, does all of this. It takes the exchange's price feed, a live message for each price. It calls the function each time, and sends any order to the exchange. When some or all of an order trades, the exchange reports a fill, and the runner adds those shares.

The function never fetches a price. It's **event-driven**: called when something happens, here a new price or a fill. A loop that asks for the price every second could act on a price a second old, and we have {{budget_ms}}.

The cost is trust. Whatever the function returns goes straight to the exchange, right or wrong. And version 1 is wrong. Five prices come in before its first buy is answered, and each time it still holds 0.

## Step 2: Check every order before it leaves {#gate}

Version 1 has just ordered 500 shares, and nothing stood between it and the exchange. Fixing this one rule isn't enough, since we run code from thousands of customers.

> Think first: Ines's rule is wrong, and the next customer's may be worse. Where do we put the check, so no strategy can get around it?

| Option | Verdict |
|---|---|
| A checking library inside the strategy | Breaks: the code it checks can skip it, or crash it |
| Watch the trades, and undo the bad ones | Breaks: a trade that happened can't be undone, only traded out of, at a loss |
| A separate service that alone can reach the exchange | Our pick |

So put the check on the only way out, as {{fig:only-way-out}} shows. Each strategy runs in a closed box that can't reach the network. Its orders go from the runner to a separate service, the risk gate.

The gate alone holds the exchange login. The exchange takes orders only from a connection that has logged in, so nobody else can send one.

{{figure: only-way-out}}

The gate runs a **pre-trade risk check**, testing each order against the account's limits before the exchange sees it. It refuses an order that's too big, takes the account over its limit, or comes too soon after too many others.

For now, the gate looks up the shares held in a table, with one row for each account. Each fill updates it.

It costs a hop, one trip over the network, on every order. And if the gate stops, nobody trades.

Now run the five buys through it. Her limit is 400.

{{figure: five-buys@gate}}

Held is always 0, so all five pass. The gate makes the same mistake as the rule.

## Step 3: Count the orders still on their way {#reserve}

The exchange takes {{reply_ms}} to answer. All five buys reach the gate before the first answer, while the shares held still read 0.

> Think first: Held is 0 when all five buys arrive. What should the gate count instead?

Count an order when it passes, not when it fills. For each stock, the gate now keeps three counts: the shares held, the shares in open buys, and the shares in open sells. An open order is one that has passed and isn't finished yet.

A buy passes only if held, plus open buys, plus this order, stays within the limit. The check and the count are one step, so no second order can slip in between them.

That count is a **reservation**: a place under the limit, taken when the order passes and given back if it doesn't fill. {{fig:five-buys}} runs the same five buys again.

{{figure: five-buys@reserve}}

- Buys 1 to 4 pass, and take the open count to 100, 200, 300 and 400.
- Buy 5 would make it 500. The gate refuses it, and tells the rule why.
- Buy 1 fills. Held is 100, and open is 300. The total hasn't moved.

A cancel, or a refusal from the exchange, gives the shares back.

Sells are counted on their own. A sell must fit in what the strategy holds, less its open sells. And open sells never make room for a buy, because a sell may not fill. If only the buys fill, the account would be over.

Ines runs more than one strategy, so the gate keeps these counts for each strategy, and for the whole account. A strategy can have its own tighter limit inside the account's. Its function is given the open counts too, but the limit holds even if it ignores them.

The cost: shares are set aside for orders that may never fill, so a good order can be refused for a while. And an order that's never answered would hold its place for good, until we fix that in step 7.

The limit now holds. But when news breaks, prices come faster than a rule can look at them.

## Step 4: Decide on the newest price {#newest-price}

News breaks, and Marlin sends {{hot_ticks}}. A slow rule takes {{rule_ms}} a call, so it gets through {{rule_rate}}.

> Think first: Prices come twice as fast as the rule can take them. What should it do with the ones it hasn't looked at?

Say they wait in a queue. After {{surge_s}} of news, the rule is deciding on a price {{lag_s}} old, and it's still falling behind.

| Option | Verdict |
|---|---|
| Queue every price for every rule | Breaks: a rule that falls behind trades on prices that are gone |
| Run copies of the rule, and share the prices out | Breaks: two copies decide at once, and neither knows what the other just ordered |
| One slot for each stock, always the newest price | Our pick |

So a runner holds one slot for each stock, and a new price overwrites the old one. When the rule is free, it's called with whatever is in the slot.

{{figure: slot-or-queue}}

This is **conflation**: when a reader can't take every update, it keeps only the newest. The rule in {{fig:slot-or-queue}} is never more than one call behind.

Prices now come in through a new service, the feed handler. It sends each price to the runners that need it, with the number the exchange gave it. It also works out averages and volumes, which need every trade.

An order can still be late, decided on a price that's long gone. To tell, the gate needs the prices too. It remembers when each was replaced by a newer one, and every order names the price it was decided on. If that price was replaced more than {{stale_ms}} before the check, by the gate's own clock, the gate refuses the order.

A call of {{rule_ms}} and the hop to the gate fit well inside that. But a rule that takes over about {{slowest_rule_ms}} can't trade a busy stock at all. Ines sees each refusal, marked "price too old", and has to make her rule faster.

With the prices at hand, the gate checks one more thing. A broken rule may offer $200 for a $20 share, and if few are for sale, it pays far too much. So the gate refuses a buy whose worst price is over, say, 5% above what sellers ask, or a sell that far below what buyers offer.

The cost: a rule doesn't see every price. It misses one that came and went during a single call, and step 10 has to be able to say so.

The price reaches the rule in time. But every order still locks the account's row in the gate's table, and one price move can wake all of an account's strategies at once.

## Step 5: Check limits without waiting in line {#one-owner}

Ines runs {{strategies_per_account}}, and one price move sets them all off. They share one limit, so they share one row.

> Think first: Ten of Ines's strategies want to trade at the same moment, and share one limit. How do we check each without making the last one wait?

Each check locks that row: nobody else may use it until the change is saved, and copied to a second machine. That takes up to {{db_check_ms}}. One order alone fits. But the tenth waits for the nine before it, and can take {{last_wait_ms}}. {{fig:ten-orders}} draws that against the {{budget_ms}} we have for the whole way.

{{figure: ten-orders@row}}

| Option | Verdict |
|---|---|
| Split the database over more machines | Breaks: all ten orders are for one account, so they still queue for one row |
| A shared cache, a fast store in memory such as Redis | Works at a cost: fast enough, but a failed machine can take the last counts with it |
| Any gate takes any order, each with a share of the limit | Works at a cost: with 200 of the 400 on each of two gates, a buy of 300 fits the account and neither gate |
| One gate for each account, counting in memory | Our pick |

Keep the counts in the gate's own memory, and give each account to exactly one gate. All of Ines's strategies send to the same gate, whatever they trade.

That gate handles one order at a time, in one thread, a single line of work inside a program. So the check and the count can't be cut in two, with no lock and no database. This is a **single writer**: one process, and no other, changes these counts.

{{figure: ten-orders@memory}}

All ten checks now finish in {{gate_ten_ms}}. We run several gates, each with its own accounts and its own exchange login. So one gate stopping doesn't stop everyone.

We split by account because the limits are. Split by strategy, and two gates would each allow the whole limit. Split by stock, and no gate could check the account's limit on a day's loss.

One account's orders can't be spread over machines. But our ceiling for an account is {{account_rate}}, and one thread can check {{thread_rate}}. The real cost is that the counts now live in one process's memory. That process will stop one day, with orders out.

## Step 6: Write the order down before it leaves {#write-first}

The gate has passed four of Ines's buys when its machine dies. A new gate starts with empty counts: 0 held, 0 open. It would let her buy 400 more.

> Think first: The gate's counts must survive its machine. Do we write an order down before sending it, or after?

Try both on the fourth buy, with the machine dying in between.

{{figure: gate-dies@write-first}}

Send first, and the exchange has an order that no record of ours knows about. Write first, and the worst we have is a record of an order that never left. That's the safer mistake, because a record can be checked.

So before an order leaves, the gate adds it to a log. A log is a list that only grows. This one is kept on three machines. The gate sends the order once two of them have the record, so any one can die and another still has it.

Refusals, answers and fills go into the same log, in order. A list like this, written before anything is acted on, is a **write-ahead log**. Each gate has its own.

A new gate reads the log, and the same records give it the same counts. To make that quick, a standby gate reads along all day.

Ten orders don't wait for ten writes. The gate checks them one after another, and their records are written together. Each order leaves once its own record is safe.

Does it still fit? Add up every part at its slow end: the feed handler, the hop to the runner, the wait for a call already running, and the rule. Then the hop to the gate, its checks, the log and the send.

{{figure: path-budget}}

That's {{path_ms}} of our {{budget_ms}}, as {{fig:path-budget}} shows, and the log is the biggest part, at {{log_write_ms}}. We also measure the whole way, since parts can all be slow together.

If the log can't take a record, no buy or sell may leave. We'd rather miss a trade than make one we can't account for. A cancel may still go.

But the log can now hold an order that never left. After a crash, "written down" doesn't mean "sent".

## Step 7: Settle an order nobody answered {#ask-exchange}

The new gate has read the log. It shows buys 1 to 4 passed, and fills for 1 and 2. After buys 3 and 4, there's nothing. Did they leave before the machine died? Did they fill?

> Think first: The log says buy 4 passed, and nothing says what happened next. What should the new gate do with it?

| Option | Verdict |
|---|---|
| Assume it never left, and give the shares back | Breaks: if it did fill, the account holds 100 more than we think |
| Send it again with the same id | Works at a cost: the exchange refuses a repeat, but if it never arrived, she now buys on a price seconds old |
| Ask the exchange what became of it | Our pick |

Every order carries our own id, which is in the log, so we can ask about it. But first, the new gate makes sure the old one is finished, as {{fig:after-the-crash}} shows.

{{figure: after-the-crash}}

1. The new gate claims the log. From now on, the log refuses the old gate's records, by a number that Go deeper explains. The old gate writes before it sends, so it can send no new order.
2. It reads what's there: buys 1 to 4, and fills for 1 and 2.
3. It logs in to the exchange with the old gate's login.
4. The exchange cuts the old connection. An order the old gate wrote earlier, and was just about to send, can no longer arrive.
5. The new gate asks about every order with no final answer.
6. Buy 3 filled. Buy 4 was never seen.
7. It counts buy 3 as held, and gives buy 4's shares back. That's 300 held and none open.

Why cut before asking? While the old connection lives, "never seen" may only mean "not yet". Once it's cut, "never seen" is final.

The new gate doesn't send buy 4 again, because the price has moved. The rule will decide afresh. An order still waiting there stays counted as open. A fill reported twice counts once, by the exchange's own id.

Comparing our records with the other side's, and settling every difference, is **reconciliation**.

A healthy gate does it too, for any order with no answer after {{ask_after_s}}. But it hasn't cut its connection, so "never seen" isn't final there. It keeps those shares counted until it is, or logs in afresh first.

The cost is a gap. For about {{takeover_s}}, the accounts on that gate can't trade, not even to sell. Orders already at the exchange can still fill, and the new gate counts them.

That covers our own failures. But Ines's strategy can still do harm, and she can't stop it.

## Step 8: Stop a strategy that no longer listens {#stop}

Another morning, version 1 is running and Marlin jumps to 20.30. Two of its buys now wait at the exchange, below the price. Ines presses stop. And the runner her strategy is on has stopped answering us.

> Think first: Ines presses stop, and the machine running her strategy doesn't answer. How do we make sure nothing more is bought?

Ending the process isn't enough. Orders at the exchange live on without it, and we can't end what we can't reach. A flag is no better, since a stuck strategy never checks it.

So stop at the gate, which every order has to pass.

{{figure: stop-flow}}

1. Ines presses stop. It goes to the control service, which looks after strategies: who runs, where, and with what limits.
2. The control service saves "stopped" in its own database.
3. It tells Ines's gate, again and again until the gate confirms.
4. The gate takes the stop ahead of waiting orders, and writes it in the log. From then on it refuses everything from that strategy.
5. It asks the exchange to cancel the strategy's two open buys.
6. The exchange answers. One is cancelled. The price dipped for a moment, and the other filled while its cancel was on the way.
7. The gate reports that to the control service.
8. Until now, Ines has seen "stopping", because a cancel is only a request. Now she sees "stopped: 1 cancelled, 1 filled".
9. The control service ends the process, as soon as the runner can be reached.

One action that ends a strategy's trading without its help is a **kill switch**. Its order matters. Refuse first, or a new order could slip out behind the cancels. End the process last, when it can do no harm.

What if her gate is down when she presses? A gate that starts up reads the control database before it lets anything out. It refuses the stopped strategy, and cancels what that still has waiting.

The control service has a second copy too. Go deeper says what Ines sees if the first one dies.

A stop ends the trading, not the risk. Ines keeps the shares that filled, and they still rise and fall. If she asks us to sell them on a stop, that's a new order, through the gate like any other.

But somebody had to press it.

## Step 9: Stop a loss nobody is watching {#loss-limit}

Ines writes version 2. It sends one order at a time, which fixes her first mistake. But she types $19 where she meant $21.

```text
version 2, called with each price or fill:
  if an order is open:              do nothing
  else if held > 0 and price >= 19: sell all of it
  else if price <= 20 and held < 300: buy 100
```

> Think first: Every order version 2 sends is fine, and it holds at most 100 shares. What would tell us that something is wrong?

Marlin last traded at 20.00. Sellers ask 20.01, and buyers offer 19.99. So version 2 buys 100 at 20.01. Now it holds some, and the price is over 19, so it sells them at 19.99. Then it holds none, and buys again.

{{figure: small-losses}}

Each round loses 2 cents on each of 100 shares. A round is two orders, and each waits for its answer, so there are {{rounds_per_s}}. That loses {{loss_per_s}}, with every order inside its limits.

A lower limit on shares wouldn't help, and a limit on orders a second only slows the loss. So limit the outcome too. From the fills and the newest price, the gate works out the day's result, for each strategy and for the account.

```text
result today =  what sells brought in
              - what buys cost
              + what the shares held now would sell for
              - what the shares held this morning were worth then
```

Without the last line, shares carried in from yesterday would count as profit.

Valuing what you hold at the price you could sell it for now is called **mark to market**. The gate does it again at every fill and every new price, using the price buyers offer.

When a strategy's loss passes its limit, the gate stops it, with the stop from the last step, and tells Ines. When the whole account's loss does, it stops all of her strategies. Only a person can start them again.

Ines's limit for this strategy is {{loss_limit}}, so version 2 is stopped after {{trip_after_s}}.

But the limit is only a trigger. If the price jumps, the loss can pass it before any order could be sent. A limit set too tight stops a good strategy on a bad morning. And only the trading has stopped. What she still holds can still lose, unless she asked us to sell.

Now Ines asks two things. What did her strategies do, and why? And how does she fix this one without paying to find out?

## Step 10: Explain a decision afterwards {#replay}

Ines looks back over her week. On Tuesday, Marlin touched 19.99 at 14:02, and version 1 bought nothing. She asks why.

> Think first: Ines asks why her strategy did nothing at 14:02. What would we need to have written down?

The gate's log can't say, since no order was sent. Running version 1 again over Tuesday's prices won't do either. With a slot, the rule didn't see every price. So the rerun would buy at 19.99, and the real one didn't.

So record what the function was given, not only what it did. For every call, the runner saves:

- the version that ran;
- the price and its number, with the averages sent beside it;
- the shares held and on order;
- the time, and the notes the function kept from its last call;
- what came back, even when that was nothing.

The feed handler saves every price, so the ones nobody was given are there too.

{{figure: given-and-missed}}

{{fig:given-and-missed}} shows the answer to Ines. At 14:02, Marlin traded at 20.02, 19.99 and 20.01, all within about a millisecond. Version 1 was called with 20.02, and was still busy when 19.99 came and went. Its next call got 20.01. Both are over $20, so it bought nothing.

She can check that. The box gives the function no clock, no random numbers, and nothing to read but what comes with the call. It also clears the function's memory after each call, so its notes are all it carries over. So the same version with the same input always gives the same answer. We can run those two calls again, which is **deterministic replay**.

Most calls order nothing, so their records go to files in batches, off the order's path. A call that does order sends its input too, and the gate writes both in its log.

The files grow by {{call_bytes_day}} a day, on cheap storage. And a runner that dies loses up to its last second of calls that ordered nothing.

If we can run an old version again, we can also run a new one before it touches money.

## Step 11: Put a new version live safely {#deploy}

Version 2 fixed one mistake and brought another. We found out by losing {{loss_limit}} of Ines's money. She now has a version 3, with the $21 back in place.

> Think first: How could Ines have found version 2's mistake before it cost her anything?

| Option | Verdict |
|---|---|
| Swap it in, and watch closely | Breaks: version 2 reached its loss limit in {{trip_after_s}}, with real money |
| Run the old and the new both live, and compare | Breaks: both trade the same shares, and each sells what the other bought |
| Run the new one on pretend money, then switch at the gate | Our pick |

Let a new version trade with pretend money first. It gets the same live prices, but its orders go to a pretend gate. That gate has the same limits, and makes up the fills after the usual wait of {{reply_ms}}.

A pretend buy fills at the price sellers ask, and a pretend sell at the price buyers offer. If both filled at the last trade, version 2 would seem to lose nothing.

{{figure: pretend-run}}

Running a new version on live input while its output changes nothing real is a **shadow deployment**. It also runs over recorded days, on the prices we saved in step 10.

Put version 2 through this on the same prices, and its pretend loss passes {{loss_limit}} after the same {{trip_after_s}}. A version that its loss limit stops here can't go live.

When Ines says go, we switch at the gate. The gate stops the old version, with step 8's stop, and waits for its cancels to be answered. For the first day, the new version gets tighter limits of its own.

The shares and the day's result belong to the strategy, not to a version. So the new version takes over both. Starting again from zero would undo the loss limit. After version 2's {{loss_limit}}, version 3 can't trade today unless Ines raises that limit herself.

Every start gets a new run number, and the gate takes orders from the newest run only. So two copies never trade at once. Going back is the same switch, the other way.

A pretend fill is kinder than a real one, though, since nobody else is racing for the same shares. So a pretend run finds mistakes in the rule, not whether it makes money.

## The final design {#final}

{{figure: map}}

First, one price, one order and one fill.

{{figure: flow-order}}

Then a new version, weeks later.

{{figure: flow-deploy}}

And what each part keeps through a restart.

{{figure: stores}}

## In the interview {#interview}

| Minutes | What to cover |
|---|---|
| 5 | Scope: who writes the rules, how fast, which limits, what a stop does |
| 8 | Steps 1 to 3: a function, a gate, and counting orders on their way |
| 12 | Steps 4 to 6: the newest price, one gate per account, writing first |
| 12 | Steps 7 to 9: unanswered orders, the stop, the loss limit |
| 8 | Steps 10 and 11: explaining a decision, and a new version |

Expect a push on one of these. Go deeper answers each.

- The old gate wasn't dead, only slow. What can it do when it wakes?
- The service that delivers a stop is down. What still protects her?
- Prices stop coming. Is the stock quiet, or is the feed dead?
- The line to the exchange drops. What happens to the orders already there?
- Every strategy wakes at the same moment. How many machines is that?

What each level should show:

{{levels}}

## Recap {#recap}

1. A rule nobody watches: a function, called for each price.
2. A wrong rule: a gate that alone can reach the exchange.
3. Orders with no answer yet: count them when they pass.
4. Prices too fast to follow: keep only the newest.
5. Ten strategies, one limit: one gate for each account.
6. A gate that dies: write each order down first.
7. An order nobody answered: cut the old connection, then ask.
8. A strategy that won't listen: stop it at the gate.
9. A slow leak: a limit on the day's loss.
10. "Why did it do that?": record what every call was given.
11. A new version: pretend money first.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### Running code we didn't write {#hostile-code}

A customer's function may be careless, or hostile. It runs in a **sandbox**, a closed box for code we don't trust. The box has no network and no disk, a fixed share of processor and memory, and one pipe to the runner: calls in, orders out.

The runner ends any call that takes longer than, say, a tenth of a second. After three in a row, step 8's stop ends the strategy's trading.

Many customers don't need code. "Buy under this price, sell over that one" can be a form, run by a function we wrote.

### When the old gate or runner wakes up {#old-one-wakes}

Each gate sends a **heartbeat**, a small "still here" message, every {{beat_s}}. When {{missed_beats}} are missed, the control service starts the standby. With the time to claim, log in and ask, that's step 7's {{takeover_s}}.

But the old gate may only have frozen. So each new owner of a log gets a higher number, a **fencing token**, and the log refuses a record that carries a lower one. {{fig:old-gate-wakes}} calls that number the term.

{{figure: old-gate-wakes}}

Could the old gate log in again, and cut the new one off? A gate writes a record before it logs in, and the old one's is refused.

If it wrote that record just before it lost the log, it may get in once. But a gate sends only orders it wrote after its login, so it can't send anything. The new gate logs in and asks again.

A runner that gets no reply may send the same order twice. So each order carries its run number, its call number and its place among that call's orders. The gate refuses one it has already seen, and so does a new gate, from the log.

When a runner dies, the control service starts the strategy on another one, with a new run number. The gate refuses anything older. The new run gets its counts from the gate, and the function's notes from the last saved call, up to a second old. Orders already at the exchange stay counted.

To move an account to another gate, the old one stops taking its orders, settles the open ones, and writes the final counts as its last record. Only then does the new gate start, from those counts.

### When the control service is down {#control-down}

The control service delivers stops and starts standby gates, so it must survive its own machine too. A second copy stands by. Their database is on three machines, like the log, and a stop is saved once two have it.

A row in that database says which copy is in charge. When its heartbeats stop, the other takes charge, and sends every stop that no gate has confirmed. If both act for a moment, no harm is done: a stop sent twice is one stop, and a log has one owner.

Until then, the gates trade on. Each enforces the limits and stops in its own log, and still stops a strategy at its loss limit. But a stop pressed now isn't in force, so Ines sees "not stopped yet, still trying". And a gate that dies in those seconds waits longer for its standby.

A gate that starts and can't read the database sends nothing, since a stop it hasn't heard of may be waiting there.

### When the prices stop, or the line drops {#feed-stops}

Marlin hasn't traded for a few seconds. Is it quiet, or is the feed dead? An old price looks the same either way.

{{figure: quiet-or-dead}}

So the feed sends a heartbeat every {{beat_s}}, whether or not anything trades. When a gate has missed {{missed_beats}}, it's blind for the stocks on that feed. It refuses new buys, and cancels those waiting, unless the customer asked us to leave them. A sell may still go, since it shrinks the risk.

A second feed handler, on another machine, reads the same feed. Both pass on the exchange's number, so runners and gates take whichever copy comes first.

If our line to the exchange drops, orders already there can still fill, and our cancels can't get through. So we arrange it beforehand. With **cancel on disconnect**, the exchange cancels a login's open orders when its connection drops. A takeover cuts a connection too, so the new gate finds those orders cancelled when it asks, and gives the shares back.

The gate also tries a second line, on another network. Until one works, Ines sees "we can't reach the exchange, and 2 orders may still fill". When a line is back, the gate asks about each.

### Changing a limit {#changing-limits}

Only a person can change a limit, never a strategy, and never past our own ceiling. It's written in the gate's log like an order. So it takes effect between two orders, and a new gate reads the same one.

If Ines holds 300 and lowers her limit to 200, the gate sells nothing. It cancels her waiting buys, refuses new ones, and lets through sells that shrink the holding.

Two of her strategies may meet at the exchange, one buying and one selling. That's a **self-trade**, which most markets forbid. The gate sees both, so it refuses the second.

To stop every strategy at once, the control service sends every gate one stop for everyone.

### How many runners, and how much storage {#sizing}

Over a usual second, {{strategies}} keep only {{cores_avg}} busy. But when the whole market moves, every rule wakes at once. We allow {{wait_ms}} of waiting on the way to an order. To finish every usual rule's call in that time takes {{cores_burst}}.

{{figure: cores}}

With some spare for lost machines and pretend runs, that's {{runners}}. If they're short, strategies take turns, and a late call still gets the newest price.

The gates are fewer. If {{burst_orders}} of the strategies order in that same moment, {{gates}} check them all within {{gate_ms}}. Each has a standby.

Each price is saved once, and a call's record points to it by number. Records still come to {{records_all}} over {{retention_years}}, before we compress them.

### Proving a record wasn't changed {#prove-it}

A regulator may not take our word for it. So records are only ever added, and each carries a fingerprint of the one before. That's a **hash chain**. Change an old record, and the next one no longer matches it.

We could still rebuild the whole chain. So each day's last fingerprint goes to someone outside, who keeps it. A change then shows.

Each evening, we compare our counts with the exchange's list of trades. If an account doesn't match, its strategies stay stopped until a person knows why.

### If milliseconds are too slow {#faster}

Some firms count in microseconds, so most of this path has to go.

- The hops: feed, rule and gate run on one machine, beside the exchange's.
- The wait for the log. A crash can lose the last few records, so we ask the exchange for them.
- Customers' own code. They change settings on a strategy we wrote.

Simple checks can even move onto the network card, with a slower gate beside it to work out the day's loss.
