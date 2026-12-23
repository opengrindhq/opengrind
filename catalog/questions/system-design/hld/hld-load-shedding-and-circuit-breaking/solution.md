## The question {#question}

A shop runs on many small services that call each other. Checkout, the product pages and a warehouse sync all call one service, Inventory. Some days Inventory breaks. Other days it gets more calls than it can finish. Design the layer that keeps the rest of the shop working on both days.

{{figure: question}}

We'll follow one order. Meera taps "buy" on a blue lamp. Her app asks Checkout to place the order, and Checkout asks Inventory to reserve one lamp. On Tuesday, Inventory stops answering. On Friday, a flash sale doubles every kind of call.

Those two days look alike from outside: calls to Inventory go slow, or fail. Yet the right answer to one makes the other worse. Step 7 shows why.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Which services call Inventory, and do their calls matter equally? | No. Checkout reserves stock, and a lost call is a lost order. Pages reads stock counts. Sync copies stock lists to the warehouse, and can wait an hour. |
| Does every page view need a call? | No. Each Pages server already keeps a count for a few seconds. When there's trouble, a count up to a minute old is fine on a page. Never for a reservation. |
| What's the worst load to plan for? | A flash sale, when every kind of call doubles for an hour. We can't add Inventory servers that fast. |
| How long does a shopper wait? | The app gives up on an order after {{app_wait_s}}. |
| Can we put code in the services? | In our own, yes. Not in the payment provider's, or in Inventory's database. |
| How big is the whole platform? | {{platform_servers}}, making {{platform_rps}} to each other. What we build runs on all of them. |

So the layer has to do four things:

- Notice when a service has stopped working, and stop calling it.
- Bring calls back once it recovers, without knocking it over again.
- Refuse some calls fast when a service gets too many, the least important first.
- Show the people on call what's refused and why, and let them change the rules during an outage.

One failing service must never take down the services that call it. And our layer mustn't become a new thing that takes everything down.

We're not making Inventory faster, or adding servers by itself. And we're not limiting outside clients, such as one app that sends too much. A rate limiter at the front door does that.

## The numbers that matter {#numbers}

At a normal peak, Inventory gets {{inv_peak}}. It can finish {{inv_capacity}}, so an ordinary day fits, with room for a few lost servers.

The sale brings {{sale_rps}}. That doesn't fit, so on Friday the question is which calls to refuse.

And Meera's app waits {{app_wait_s}}. Any answer later than that is wasted work.

{{all-numbers}}

## Step 1: Stop waiting for a silent service {#timeout}

Checkout simply calls Inventory and waits for the answer. On Tuesday, no answer comes. Soon Checkout can't even show past orders, which never touch Inventory.

> Think first: Inventory stops answering. What happens to a Checkout server, and what's the least we can add?

> Know first: a **thread** is a worker inside a server. It handles one request at a time, and while it waits for an answer it can do nothing else. A server has a fixed number of them.

One Checkout server has {{server_threads}} and sends Inventory {{server_rps}}. A healthy call takes {{call_ms}}, so only about 6 threads are waiting at any moment. When Inventory goes silent, each new call takes a thread and never gives it back. All of them are gone in {{threads_gone_s}}.

So give every call a **timeout**: the longest a caller waits before it gives up. We put it in a small piece of code around each outgoing call, which we'll call the guard. It's a library that every service of ours uses.

After {{attempt_timeout}} without an answer, the guard gives up and frees the thread. Checkout tells Meera the order didn't go through. No payment was taken.

How long should it wait? Look at healthy calls. One in a thousand takes up to {{healthy_slow}}, so {{attempt_timeout}} cuts off almost none of them.

Now work out what a silent Inventory holds. Each second brings 140 calls, and each keeps a thread for 0.3 seconds. That's {{held_normal}} at any moment, not all of them. Past orders still load.

{{figure: threads@timeout}}

The cost is doubt. A call that timed out may still have done its work, so a lamp may be held for nobody. That's why a hold that nobody pays for runs out after a few minutes.

And over half the server's threads still wait on a dead service. {{fig:threads}} is a normal peak. The sale brings twice as many calls.

## Step 2: Limit what one service can tie up {#cap}

Say Inventory goes silent during the sale. Now {{held_sale}} would be waiting out the timeout at any moment. The server has only {{server_threads}}, so past orders fail again.

> Think first: In the sale, a silent Inventory would hold {{held_sale}} on a server with {{server_threads}}. How do we keep room for past orders?

| Option | Verdict |
|---|---|
| A shorter timeout | Works at a cost: fewer threads are held, but slow calls that would have worked are cut off too |
| More threads | Works at a cost: idle threads take memory all year, and the number needed grows each time traffic does |
| A cap for each called service | Our pick |

Give each called service a small allowance of the server's threads. This is called a **bulkhead**, after the walls that keep one leak from flooding a whole ship.

At most {{call_cap}} from one Checkout server may be waiting on Inventory. When all are taken, the guard refuses the next call at once.

{{figure: threads@cap}}

Checkout's other calls, such as the one to the payment provider, get caps of their own. Together the caps add up to less than {{server_threads}}. So even if every called service goes silent, some threads are left that no cap can take.

Is {{call_cap}} enough on a good day? Compare it with what healthy calls need. In the sale, 280 calls a second at {{call_ms}} each keep about 11 waiting. If calls take twice as long, it's about 22. So the cap is well above what working calls use, and is reached only when calls pile up.

The cost is one more number to set for every service you call. Set it too low, and it refuses calls that would have worked.

The server now survives. But a call that fails for a passing reason, such as one dropped connection, still loses an order.

## Step 3: Retry a dropped call without a flood {#retry}

Even on a good day, about one call in a thousand is lost to a dropped connection. For Checkout that's {{dropped_orders}}, and a second try would save nearly all of them. But retries are also how a small failure becomes a big one.

> Think first: One call in a thousand is lost to a dropped connection. Should the app, the servers at our front door and Checkout all try again?

Suppose they all do, three tries each. The app tries three times. Each of those reaches the edge, the front servers that pass requests on to our services, and the edge tries each one three times. Checkout tries each of those three times.

One tap becomes {{tries_per_tap}}. If Inventory fails every call with a quick error, it can face {{storm_rps}}, when it can finish {{inv_capacity}} at its best.

{{figure: retries}}

So retry in one place only: the guard next to the failing call. And give it a **retry budget**, a rule that keeps retries to a small share of first tries. Every first try earns a tenth of a token, and a retry spends a whole one. Unused tokens are capped, so a quiet hour can't save up a flood.

Now retries stay near one in ten, however much fails. The same bad day brings {{budget_rps}}, a twentieth of that storm.

Three small rules make it safe:

- An error the guard passes up is marked "already retried", so the edge and the app don't try again.
- It waits a short random time first, so many guards don't retry in the same instant.
- It retries only what's safe to repeat. Reads are. So are reservations, because each carries an order key that Inventory remembers. Go deeper shows how.

There's time for it, too: two tries of {{attempt_timeout}} fit in Meera's second.

The cost: when a lot fails at once, the budget runs out, and some calls that a second try would have saved are lost.

Retries help with a blip. When Inventory is down for ten minutes, first tries alone still wait out the timeout, one after another.

## Step 4: Stop calling a service that's down {#breaker}

On Tuesday, Inventory goes silent for ten minutes. Every order still tries it, holds a thread for {{attempt_timeout}}, and then fails. And most of the usual load keeps landing on Inventory while it's trying to start again.

> Think first: Inventory has been down for a minute. How could a Checkout server know to stop trying, and what should it count?

Each guard keeps a **circuit breaker** for each service it calls. Like the one in a house, it's a switch that cuts the line when something is wrong. While it's closed, calls go through. When it opens, the guard refuses every call to Inventory at once, without sending it.

It counts how the last {{breaker_window}} of calls went. A call is bad if it failed, timed out, or took longer than {{slow_line}}. That slow line matters. A service that answers after a quarter of a second sends no errors, and still ties up threads.

When should it open?

| Option | Verdict |
|---|---|
| On the first error | Breaks: one dropped connection stops every call to a healthy service |
| After five bad calls in a row | Works at a cost: if six in ten fail, a good one keeps breaking the run, so it opens late |
| When half of a window is bad | Our pick |

We also ask for at least 20 calls in the window. Two bad calls out of three prove nothing.

{{fig:window}} follows one Checkout server. Inventory goes silent, and each second a bad bucket pushes out a good one. After about {{opens_after}}, half are bad, and the breaker opens. Until then, the cap limits the damage.

{{figure: window}}

{{figure: states@breaker}}

One detail: a call that the guard's own cap refused isn't counted. It never reached Inventory, so it says nothing about it.

The counts live in the server's own memory. So a decision needs no network call, and there's no shared store that could fail too. The price is that each server judges by its own calls. For a few seconds, some are open and some aren't.

It's also not instant. In the sale it takes about {{opens_after_sale}}, because the cap lets fewer bad calls through to judge by.

Orders now fail in an instant instead of slowly. What do Meera, a product page and Sync do with that?

## Step 5: Give each caller something to show {#fallback}

A refusal comes back at once. But a product page shouldn't be blank because one stock count is missing.

> Think first: The guard refuses a call at once. What should a product page show, and what should Checkout tell Meera?

Agree beforehand what each kind of call does when it's refused. Showing something less, on purpose, is called **graceful degradation**.

{{figure: fallbacks}}

- **Pages** shows the last count that server saw, if it has one under a minute old. If not, it shows the lamp without a count, and says stock is checked at checkout.
- **Checkout** tells Meera plainly that the order didn't go through, and keeps her cart. It can't use an old count: it would sell lamps that are gone.
- **Sync** leaves its lists in its own queue, a line of work kept on disk, and sends them later.

Some tempting answers are worse. Showing "in stock" when we don't know fills carts with items that may be gone. Asking another service for the count moves the whole load there, and it was never sized for it.

Could Checkout take the order now and reserve the lamp later? Yes, at a cost. No order is lost in the outage, but some sell a lamp that's gone and must be cancelled. That's for the shop to choose, and ours said no.

The cost here is attention. Every kind of call needs an owner who decides, and a path that's rarely used has to be tested.

Shoppers now see something sensible. Meanwhile Inventory comes back, and nobody is calling it.

## Step 6: Come back a little at a time {#return}

Inventory restarts with an empty cache, the fast memory where it keeps what it reads often. Until that fills, every call goes to the database and takes twice as long. So it finishes only {{cold_capacity}}, for about half a minute under a normal load.

If every breaker simply waits ten seconds and closes, {{inv_peak}} arrive together.

> Think first: Fifty breakers opened within a few seconds of each other. When Inventory comes back at half strength, how should they start calling again?

Look at what happens if they all return at once. More arrives than Inventory can finish, so in about a second every caller is at its cap. That's {{calls_in_hand}} in Inventory's hands. At {{cold_capacity}}, each one takes {{cold_wait}}, past the timeout. So they fail, every breaker opens again, and the outage repeats.

Letting a few trial calls through, and then everything, isn't enough either. Five calls passing doesn't show that Inventory can take thousands.

So each breaker comes back in three moves:

1. It waits a random time, between 5 and 15 seconds, so the breakers don't move together.
2. Then it goes **half-open**: it lets five real calls through and refuses the rest. If any is bad, it opens again and waits.
3. If all are good, it lets a tenth of its calls through. Then a quarter, then half, then all, holding each share for ten seconds.

{{figure: states@return}}

If calls turn slow at one share, the breaker goes back to the share before. If half are bad, it opens again.

{{figure: comeback}}

Now Inventory sees about 700 calls a second, then 1,750, then 3,500. All of these fit, and its cache fills on the way. If it isn't full when the last share comes, calls turn slow, and the breakers step back to half for a while.

The cost is time. Every call gets through again only 30 to 45 seconds after Inventory is back. And the trial calls are real shoppers' calls, so some will fail.

That's the day Inventory broke. On Friday nothing is broken, and there are too many calls.

## Step 7: Tell a full service from a broken one {#limit}

In the sale, Inventory gets {{sale_rps}} and finishes {{inv_capacity}}. The rest pile up inside it, until every caller is at its cap. Each call then takes {{sale_wait}}, past the breakers' slow line of {{slow_line}}. So every breaker opens on a service that was working at full speed.

> Think first: In the sale every call to Inventory works, but takes {{sale_wait}}. What do our breakers do, and is that right?

It isn't right. Inventory was finishing thousands of calls a second, and now it gets almost none. The breaker did its job: from outside, slow is slow. Only Inventory knows that it's full and not broken, so Inventory has to say so.

| Option | Verdict |
|---|---|
| Let every call wait its turn | Breaks: they all slow down together, and the breakers open |
| Move the slow line higher | Works at a cost: every call still waits in the line, and a stuck service is noticed later |
| Have Pages keep each count for a minute | Works at a cost: this sale may fit, but counts are most wrong while lamps sell fastest, and a bigger rush opens the breakers again |
| A fixed number of calls a second for each caller | Works at a cost: right on a good day, and twice too many on a day when each call takes twice as long |
| A limit on calls at work, and a short wait | Our pick |

Put a shedder in front of each Inventory server: a small piece of code that decides who gets in. It lets {{server_slots}} in at once, the number the server works on at full speed. We'll call those its slots.

A few more calls may wait for a slot, for at most {{line_wait}}. The rest are refused at once with the answer "overloaded", before any work is done. Refusing some calls so the rest stay fast is called **load shedding**.

{{figure: line@limit}}

A call that gets in now takes {{admitted_ms}} at most, waiting included. Even on a day when the work itself takes {{slow_call_ms}}, that's about 130 ms, still under the slow line. So the breakers stay closed.

The guard has to treat "overloaded" as its own kind of answer. It isn't a bad call, so it doesn't count toward opening. It isn't retried, since that would add to the load. And a trial call that gets it settles nothing, so the guard sends another in its place.

{{figure: full-or-broken}}

The cost: {{sale_excess}} are refused in the sale, and a longer wait would have served some of them. The limit has to match what the server can really do. And saying no takes a little work too, so when most answers are "overloaded", a guard should send less. Go deeper covers both.

One problem is left. The shedder refuses whoever comes when it's full, and that may be Meera.

## Step 8: Refuse the least important calls first {#priority}

The shedder must turn away {{sale_excess}}. Picked at random, {{checkout_lost}} of them are Checkout's, and each one is an order. Meanwhile Sync, which can wait an hour, keeps most of its calls.

> Think first: Inventory must refuse {{sale_excess}}. Which ones, and who decides?

Give each kind of call a **priority**, which says how important it is. A reservation is critical, a stock count for a page is normal, and a stock list for Sync is background.

{{figure: line@priority}}

The shedder keeps a short line for each kind, and a freed slot goes to the most important line first. Background calls are turned away sooner, once three quarters of the slots are busy. That keeps room for the others before the server is full.

In the sale, Checkout gets all {{checkout_sale}} it asks for. Pages gets {{pages_served}}. Its other 1,200 a second show the last count, or none. Sync gets next to nothing until the sale ends, and its queue holds the work.

{{figure: who}}

Who decides? Not the caller. If each team marked its own calls, every call would soon be critical, and the mark would mean nothing. The shedder looks the kind up in its rules, by which service is calling and which call it makes. The connection itself proves the service, with a certificate.

Both parts matter. Checkout also reads stock counts, for a banner of other lamps. Those are normal, though they come from Checkout.

You could instead keep a few Inventory servers only for Checkout. That also saves every order, but those servers sit half idle on a normal day.

The cost is that Sync may get nothing for the whole sale. That's the choice we were asked to make.

Meera's call is now first in line. It can still arrive too late to matter.

## Step 9: Drop calls nobody is waiting for {#time-left}

In the sale, a slow address check inside Checkout uses up 950 ms of Meera's order. Her app gives up at {{app_wait_s}}. Yet the guard starts a fresh timeout of {{attempt_timeout}}, and Inventory reserves a lamp for someone who has gone.

> Think first: Meera's call reaches Inventory with 50 ms left, and has to wait for a slot. Should Inventory do the work?

Send the time left with every call. The app starts with {{app_wait_s}}. Each service takes off what it has used, and passes on the rest. This is called **deadline propagation**.

{{figure: clock}}

The guard waits for its timeout or the time left, whichever is smaller. The shedder checks the time left twice:

1. When the call arrives. Meera's has 50 ms left, and a reservation takes about 40, so it may still make it.
2. When its turn comes. It waited 20 ms for a slot, so 30 are left. That's too little, and the shedder drops it.

The slot goes to someone who's still there. Meera's app has already told her that the order didn't go through, and it's true.

Send a length of time, not a clock time such as "until 10:05:01". Two servers' clocks can differ by more than the time left.

The cost is that every service must pass it on. One that forgets starts the clock again for all the services after it. And a call that would have been quicker than usual may be dropped for nothing.

The layer now decides everything by itself. The people on call can't see any of it.

## Step 10: Show operators who is refused and why {#watch}

Orders are failing, and someone's phone rings. They need to see which services are refusing calls, whose, and why.

> Think first: You're on call and orders are failing. What do you want to see first, and what must each server send for it?

A record of every call would answer any question. But our services make {{platform_rps}} to each other, and that's {{every_call_bytes}} of records, for a view that only needs counts.

The guards and shedders already count calls in memory. So every {{summary_every}}, each server sends one summary for each service it calls. It holds calls sent, refusals by kind and by reason, timings, and whether the breaker is open. Over {{platform_servers}}, that's {{summaries_bytes}}.

The first line on the dashboard is the one that matters most: is Checkout being served? Below it, two signs for each service tell the days apart.

{{figure: dashboard}}

- Breakers open in a few callers only. Look at those callers.
- Breakers open in every caller. Inventory is broken, so look there.
- "Overloaded" rising while breakers stay closed. Inventory is full, and the shedder is handling it.

An error rate alone can't show this. A refusal and a crash both look like errors, and they need opposite fixes.

The cost is a delay of up to {{summary_every}}. And you can't look up one single call, except in a small sample kept in full.

They can see what's wrong now. Next, they want to change something, without a new release.

## Step 11: Change the rules during an outage {#steer}

One evening, Inventory's database slows to a quarter of its speed. A call takes {{evening_call_ms}}, past the slow line, so every breaker opens. But Inventory still finishes {{quarter_capacity}}, and Checkout needs only {{checkout_peak}}. Our own rules got this one wrong.

The person on call wants two changes. Raise the slow line to a quarter of a second, and let in only Checkout's calls. Then every reservation fits. But the rules are in each service's code, and a release takes half an hour.

> Think first: Inventory is slow but still working, and every breaker is open. You want a higher slow line, and only Checkout's calls, for fifteen minutes. How does that reach every server, and what if you forget to undo it?

| Option | Verdict |
|---|---|
| Ask a central service before each call | Breaks: {{platform_rps}} each gain a network call, and when it's down, everything is |
| Change the code and release | Works at a cost: safe and reviewed, and too slow for an outage |
| Push rules to copies in memory | Our pick |

So move the rules out of the code: timeouts, caps, slow lines, limits and priorities. A policy service keeps them as numbered versions, and pushes each new one to every guard and shedder. They hold a copy in memory, and one on disk for a restart. No call ever waits for the policy service.

A change made in an outage is an override. It needs a reason and an end time, and it goes to a few servers first.

{{figure: override}}

Would the new line work? A call that waits {{line_wait}} and takes {{evening_call_ms}} is back in about 210 ms. That's under the raised line, and under the timeout.

Two things can go wrong with the policy service, and neither stops a call:

- It goes down in the middle of an outage. Guards and shedders carry on with the last copy. Only new changes have to wait.
- Someone forgets the override. Each server ends it by its own clock, even if the policy service is down.

The cost: for some seconds, servers hold different versions. And a bad rule can now reach everywhere fast. That's why it goes to a few servers first, and why going back one version is a single step.

## The final design {#final}

Here's the whole system. The guard is code inside every caller, and the shedder is code in front of every Inventory server. They're drawn once each.

{{figure: map}}

Two flows run through it. The first is Meera's order in the sale.

{{figure: flow-sale}}

1. Meera's app sends the order to Checkout, with {{app_wait_s}} on the clock.
2. Checkout asks its guard to reserve the lamp. The guard checks its breaker, its cap and the time left, all in memory.
3. The guard sends the reservation to one Inventory server, with the time left and the order key.
4. The shedder looks up the call: critical. No slot is free, so it waits at the front line.
5. A slot frees within a few milliseconds. There's still time, so Inventory reserves the lamp.
6. The answer goes back. The guard counts one good call, and Checkout carries on with the order.
7. In the same moment, a page asks for the lamp's stock count.
8. That call waits {{line_wait}}, gets no slot and is refused. The page shows the last count it has, or none.

The second is Tuesday: Inventory goes down, and comes back.

{{figure: flow-outage}}

1. Inventory stops answering. Each call times out after {{attempt_timeout}}, and the cap keeps the other threads free.
2. After about {{opens_after}}, half the window is bad. Each caller's breaker opens.
3. Guards now refuse at once. Checkout says the order didn't go through. Pages shows old counts, then none.
4. The next summaries show every breaker for Inventory open.
5. The person on call sees it, so they look at Inventory first, and restart it.
6. Each guard, after its own random wait, lets five calls through. They work.
7. It lets a tenth of its calls through, then a quarter, then half, then all.

Almost everything the layer needs is in memory. A guard that restarts begins with a closed breaker and an empty window, and learns again in a few seconds.

{{figure: kept}}

## In the interview {#interview}

Most people know the names here. What interviewers push on is the difference between broken and full, who gets refused, and how traffic comes back. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: who calls, whose calls matter, the worst load |
| 8 | Steps 1 and 2: a timeout and a cap |
| 12 | Steps 3 to 6: retries, the breaker, what to show, coming back |
| 12 | Steps 7 to 9: full or broken, who is refused, the time left |
| 8 | Steps 10 and 11: what operators see and change |

Work out what Inventory can finish early on: servers, times calls at once, over the time per call. Most later choices compare something with it.

Expect a push on one of these. Each is answered under Go deeper.

- A reservation is retried. Can one order hold two lamps?
- Who sets the shedder's limit, and what if the service changes?
- One Inventory server of many goes bad. What does the breaker do?
- The payment provider has no shedder. What protects it?
- Every team says its calls are critical. Now what?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one plain call, and let two bad days break it. The first six fixes live in the caller, because only the caller can stop calling. The next three live at the service, because only the service knows it's full. The last two are for people.

1. A silent service: a timeout frees the thread.
2. Too many threads stuck: a cap for each called service.
3. A dropped call: one retry, in one place, on a budget.
4. A service that's down: a breaker that opens when half a window is bad.
5. A refused call: an answer agreed beforehand.
6. A service coming back: a random wait, trial calls, growing shares.
7. A full service: a limit, a short wait, and an honest "overloaded".
8. Who is refused: the least important first, by rules the caller can't set.
9. Late calls: the time left travels with each one.
10. People in the dark: summaries that tell full from broken.
11. Rules that are wrong today: a pushed change that ends by itself.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Why a repeated reservation is safe {#order-key}

A guard retries because it got no answer. But the first try may have worked, and only the answer was lost. Without care, one order holds two lamps.

So each order carries an **idempotency key**, an id that makes doing something twice have the effect of doing it once. We've called it the order key. Inventory saves three things in one database transaction, so all are saved or none is: the reservation, the key and the answer.

{{figure: repeat}}

A repeat finds the key and gets the saved answer. If two copies arrive at the same moment, the key's column allows each value only once, so one of them loses, and then reads the winner's answer. Inventory also saves a fingerprint of the request. The same key with a different item is a bug in the caller, and is refused.

Keys are kept for a day, far longer than any retry.

### A limit that follows the service {#moving-limit}

Our limit is the {{server_slots}} that one server works on at full speed. It's tempting to use the size of the server's thread pool instead, say 64. But 64 calls at once share the same processor and database. They finish no more than 16 do, and each takes four times as long.

A service also changes: new code, a slower database. So let the limit move. While calls stay fast, raise it by one now and then. When they slow down, cut it by a tenth. A floor keeps it from falling to nothing.

{{figure: moving-limit}}

A limit can't save a server that spends all its time saying no. At ten times the load, that starts to happen. So the guard helps: when most of its answers for one kind of call are "overloaded", it refuses a growing share of them itself. Checkout's calls rarely get that answer, so they're rarely held back.

### One bad server, or a very quiet caller {#one-bad-server}

One Inventory server of {{inv_servers}} fails. That's 4% of calls, so the breaker rightly stays closed: the service works. The guard spreads its calls over the servers, so it also tracks each one, and stops picking a server that keeps failing. It never sets aside more than a few. If most look bad, the problem isn't one server.

The other edge is a caller that makes one call a second. It never sees 20 calls in {{breaker_window}}, so its breaker would never open. For such callers, open on five timeouts in a row instead.

### A service you can't change {#no-shedder}

The payment provider runs its own servers, so we can't put a shedder there. The guard is all there is: the timeout, the cap, the budget, the breaker and the growing shares.

Caps now need more care, because they add up. Each new Checkout server brings its own cap, and together they can pass the limit the provider gave us. So divide that limit over the servers, and shrink each part when servers are added.

If the provider answers "too many requests", treat it as our own "overloaded": not a bad call, and not retried at once. When it's down, the shop may keep the order and charge later, if the shop agrees to the risk.

### When every team says its calls are critical {#all-critical}

Critical works only while it's rare. So the rules put a ceiling on it: all critical calls to Inventory together may be at most what it finishes on a slow day, {{cold_capacity}}. The policy service refuses a rule that goes past that. A new team then has to ask for more capacity, or for a lower kind.

One caller can also crowd out the others of its own kind, for example with a bug that calls in a loop. So within a kind, each calling service gets a fair share of the line.

If critical calls alone are still too many, some orders are refused. The shedder keeps the ones that get in fast, and Checkout tells the rest at once.

### Library, sidecar or gateway {#where-it-runs}

{{figure: places}}

A library is the fastest: no extra hop, and it sees the caller's own threads. But it has to exist in every language you use, and an upgrade means a release of every service.

A **sidecar** is a small proxy that runs beside each service and carries its calls. It works for any language and is upgraded by itself. It adds a little time to each call, and it can't see the caller's threads.

One gateway for everyone is the simplest to run. But every call takes an extra trip, and when the gateway fails, everything does.

We picked the library, because our services share few languages. Whichever you pick, don't share breakers between servers. A shared breaker is one more thing to call, and one server with a bad network could stop everyone.

### Finding out before a real outage {#rehearse}

A breaker that has never opened is a guess. So make Inventory slow or silent on purpose, for a few callers, in a quiet hour. Check that the breakers open, the fallbacks show, and the shares grow back to full.

Test the sale too: send more than the limit to a copy of Inventory, and check that Checkout's calls get through. And run a new rule in a count-only mode first. It reports what it would have refused, and refuses nothing.

### More than one region {#regions}

A region is a group of data centres in one part of the world. Each region decides from its own calls, with its own breakers and limits, and keeps working when cut off from the others.

It's tempting to send one region's calls to another when Inventory fails. That's a fallback like any other, and it needs a cap of its own. Without one, the first region's outage overloads the second. Push new rules to one region at a time, for the same reason they go to a few servers first.
