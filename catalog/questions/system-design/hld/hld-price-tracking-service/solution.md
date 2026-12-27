## The question {#question}

Asha wants a lamp. It costs $80 at a shop called Harbor, and she'd buy it at $70 or less. She sets that target in our app and forgets about it.

We watch the lamp's page. When the price reaches her target, we tell her once, within minutes. We also keep a chart of what the lamp has cost.

{{figure: question}}

Millions of products need the same, at thousands of shops.

Keep one problem in mind. One morning at 9:00, the lamp's page says $8. Is that the best sale of the year, or did someone at Harbor forget a zero? Step 7 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many products, at how many shops? | {{listings}} at {{shops}}. The biggest shop, Harbor, has {{harbor_listings}} of them. |
| Will a shop tell us when a price changes? | No. Assume we have to look. |
| How often may we ask a shop? | Harbor allows {{harbor_limit}}. Its API, the address where programs ask for data, can answer about up to {{batch_size}} in one request. A small shop has only its pages, and gets one request a second from us at most. |
| How soon after a drop must people hear? | Within {{promise_min}} for most alerts. If a shop's limit makes that impossible for some products, show people when we last looked. |
| How far does a price usually fall at once? | Usually by {{near_drop}} or less. Assume {{near_share}} of products are that close to someone's target. |
| If the price keeps falling, do we tell them again? | No, once for each drop below the target. If it goes back up and falls again later, tell them again. |

So we're building three things: a way for people to set a target on a product, one alert for each drop, and a price history without the shop's short mistakes.

We're not matching the same product across shops, tracking coupons or prices that differ by shopper, or guessing when a price will fall.

## The numbers that matter {#numbers}

Three numbers steer the design.

- **Looking takes time.** One program that looks at every product, one at a time, needs {{loop_days}} for a single round.
- **The shop sets the pace.** Harbor allows {{harbor_limit}}. That limit, not our machines, decides how soon we see a drop there.
- **Most looks find nothing new.** Prices change about three times a day, which is {{change_rows}} to keep. We look far more often than that.

The rest are here to look up. The steps explain them.

{{all-numbers}}

## Step 1: Watch a price for one person {#one-loop}

Start with Asha and her lamp. Harbor won't tell us when it changes a price.

> Think first: Harbor won't tell us when a price changes. What's the simplest way to notice that the lamp fell to $64?

We have to keep looking. Asking again and again whether something has changed is called **polling**. One program and one database can do all of it.

The database has two tables. A products table has a row for each product: its shop, and the last price we saw. A watches table has a row for each watch: a person, a product and a target.

Every {{look_every}}, the program goes down the list of products. It reads each price from the shop and saves it. Then it messages anyone whose target that price has reached. One look at the lamp serves everyone who watches it.

How late can we be? Say Harbor lowers the lamp to $64 at 14:03. {{fig:drop-seen}} shows our looks around that moment.

{{figure: drop-seen}}

The 14:00 look still says $80. The 14:10 look says $64, so that's when we find out. We never see the change itself, only the first look after it. So the longest we can be late is the time between two looks.

The cost is that most looks find nothing new. And the program remembers only the last price, while Asha's page has to show a chart.

## Step 2: Keep the price over time {#history}

Is $64 a good price for this lamp? Asha can only tell if she sees what it cost over the past year. Our program keeps just the last price.

> Think first: We look at the lamp 144 times a day, and its price changes about three times. What should we save?

Save the changes, not the looks. A row for every look would be right, but it's {{look_rows}}, and only {{change_rows}} say anything new.

When a look finds the same price as last time, only move the product's "last checked" time forward. When it differs, add a row to a history table: the product, the new price, and when we first saw it.

{{figure: history-rows}}

A row's price and time never change once it's written. A table like that is **append-only**: we add new rows, and leave the old ones as they are. The lamp's price at any moment is in the newest row before it.

Without the "last checked" time, a quiet history could mean two things: the price hasn't moved, or we stopped looking. So Asha's page shows it too: "$64, checked at 14:30".

The cost is a small gap in what we know. A row says when we first saw a price, not when the shop set it. The true moment lies between that look and the one before.

One program still does all of this, one page at a time. And we have {{listings}}.

## Step 3: Look at millions of products {#fetchers}

A look takes about a second, nearly all of it spent waiting for the shop's reply. One after another, {{listings}} take {{loop_days}}. We wanted a round every ten minutes.

> Think first: One look takes a second, and we have millions of products to look at. How do we get through them?

A faster machine would wait just as long. But a machine that's waiting can start something else, as {{fig:waiting}} shows.

{{figure: waiting}}

So split the program into parts.

- A **scheduler** keeps a "next look" time for each product. It puts the products that are due on a queue.
- The queue is a **message queue**: a waiting line of jobs that many machines take from, with each job going to one of them.
- **Fetchers** are the machines that take products from the queue and read their prices.
- A **price checker** compares each price with the last one and saves it. For now, it messages people too.
- An **app server** answers our app: it saves targets and sends charts.

We assume one fetcher can have {{open_requests}} sent and waiting for their replies at once. Then a round of everything in ten minutes would take {{wish_fetchers}}.

What if a fetcher dies? The queue waits a minute for an answer about each product it hands out. If none comes, it gives the product to another fetcher. A look made twice does no harm, since it only reads.

The cost is more parts to run. And we've made a new problem. Fetchers take whatever is next on the queue, and nothing stops them all from asking Harbor at once.

## Step 4: Stay within each shop's limit {#polite}

Harbor has {{harbor_listings}}. A look at each of them every ten minutes would be {{harbor_need}}. Harbor allows {{harbor_limit}}.

{{figure: shop-load}}

The most requests a shop accepts from us in a second is its **rate limit**. If we go past it, Harbor blocks us, and then we see no prices there at all.

Small shops have the same problem. An ordinary one has {{small_listings}} on our list. To see them all in ten minutes takes three requests a second, and we may send one.

> Think first: Harbor allows {{harbor_limit}}. We have many fetchers. How do we make sure that all of them together stay under it?

Give each shop its own queue, and let only one fetcher at a time take from it. We say that fetcher holds the queue. The one that holds Harbor's sends one request every tenth of a second. No other fetcher ever asks Harbor, so there's nothing to add up.

{{figure: shop-queues}}

One fetcher can hold hundreds of small shops, since each allows only one request a second. If a shop slows down or answers "too many requests", its fetcher waits longer before the next one. In {{fig:shop-queues}} the book shop is down. Only its own queue waits.

The scheduler doesn't add a product that's already in the queue. So even a shop that's down for a day can't make its queue grow past its number of products.

| Option | Verdict |
|---|---|
| Run fewer fetchers | Breaks: the ones left can still all ask Harbor at the same moment |
| One shared count for each shop, which every fetcher checks first | Works at a cost: the limit holds, but fetchers keep picking up Harbor's products only to put them back |
| A queue for each shop, held by one fetcher | Our pick |

Don't send from many addresses so that Harbor can't tell it's us. The load on it is the same, and it blocks us once it notices.

The cost is that the shop's limit now decides how fast we see prices. One round of Harbor takes {{harbor_round}}. A round of an ordinary small shop takes {{small_round}}. More machines change neither.

## Step 5: Get more prices from each request {#batch}

At {{harbor_round}} a round, a drop at Harbor could be a day old before we saw it. We promised most people an alert within {{promise_min}}.

> Think first: Harbor counts requests, and we can't send more of them. How can we still see its {{harbor_listings}} sooner?

Read the limit again. Harbor limits requests, not prices. And one request to its API can ask about {{batch_size}}. So its fetcher takes that many from the queue and asks for all of them together.

{{figure: batch-request}}

Putting many small questions in one request is called **batching**. A round of Harbor falls to {{batch_round}}, with no more requests than before.

{{figure: harbor-round}}

It has two costs. If one request fails, every price in it is missing, and all of them go back on the queue. And each big shop's API needs its own small piece of code to read it.

Batching does nothing for a small shop. It has only its pages, with one price on each, so its round still takes {{small_round}}. Both kinds of round are still too long. And both use every request the shop allows, with none left to ask again when a request fails.

## Step 6: Look more often where an alert is close {#near}

In ten minutes, Harbor lets us see {{looks_in_ten}}. It has {{harbor_listings}}. We can't look at all of them every ten minutes, so we have to choose.

> Think first: In ten minutes, Harbor lets us see less than a third of its products. Which ones do we look at?

A look matters most when it could lead to an alert. We were told that a price usually falls by {{near_drop}} or less at once. Call that an ordinary drop.

The lamp costs $80, and a man called Chen watches it with a target of $75. That's the highest target on it, and an ordinary drop reaches it. Now take a sofa at $900, with one target of $400. Only a crash would reach that. {{fig:near-target}} puts the two side by side.

{{figure: near-target}}

So each product stores the highest target on it. If an ordinary drop would reach that target, the product is **close**, and we look at it every ten minutes. All the others are far, and wait {{far_every}}. We work this out again whenever the price or a target changes.

Looking more often where a change matters is called **adaptive polling**.

Does it fit within Harbor's limit? We were told to assume {{near_share}} of products are close. At Harbor, that's {{harbor_near}}.

- The close ones, fifty to a request every ten minutes, take {{near_rps}}.
- The far ones, every two hours, take {{far_rps}}.

{{figure: budget@near}}

Together that's about three quarters of what Harbor allows. The rest is for retries, and for something step 7 needs.

It rescues the small shops too, which batching couldn't. An ordinary one now needs {{small_rps}}, under the one it allows.

Across all the shops, the whole load is small enough for {{real_fetchers}}, spares included. That's fewer than step 3 wished for, because the shops would never have allowed most of those looks.

| Option | Verdict |
|---|---|
| Look at everything equally often | Breaks: a drop can wait up to {{batch_round}} just for its first look, and we promised the alert within {{promise_min}} |
| Look most at the products with the most watchers | Works at a cost: a popular product far above every target can't lead to an alert with an ordinary drop |
| Look most at the products close to a target | Our pick |

The cost falls on the far products. If one of them plunges, we see it up to two hours late, and a shorter sale can be missed. And some shops have only pages, but many times the products of an ordinary one. One request a second is too little there, so their times stretch too. Either way, the page shows when we last looked.

We now see the lamp every ten minutes. But we believe whatever we see.

## Step 7: Look twice before believing a price {#confirm}

Just before 9:00, someone at Harbor types $8 instead of $80, and fixes it two minutes later. Our 9:00 look lands right in between. Everyone watching the lamp gets an alert, and its chart says it once cost $8.

> Think first: Our 9:00 look says the lamp costs $8. How can we tell a mistake from a sale before we wake Asha up?

A single look can't tell us. So a new price has to be seen twice.

The first look that differs only marks the new price as **pending**. The price checker then asks for a second look {{second_look}} later. That look goes to the front of the shop's queue. What it finds decides:

- The same new price: it's confirmed. It becomes the lamp's price and gets its history row, dated from the first look.
- The old price: the pending one is dropped, and the history never had it.
- Some third price: we look once more, {{second_look}} later. If all three looks differ, we confirm the highest of them.

That last rule is for a price that keeps moving, such as $64, $63, then $62. The lamp's page says $64 until later looks catch up. The highest is the careful choice: a lower one might alert people too early.

Only a look made at least {{second_look}} after the last one counts. The queue may hand out one job twice, seconds apart, and the copy mustn't confirm a mistake.

Charts and alerts use only confirmed prices. In {{fig:wrong-look}}, the 9:02 look finds $80, so $8 is dropped. Nobody hears about it.

{{figure: wrong-look}}

Now the real drop. At 14:10 we see $64, and at 14:12 we see $64 again. It's confirmed.

{{figure: real-look}}

Waiting for a value to stay the same for a moment before acting on it is called **debounce**.

| Option | Verdict |
|---|---|
| Ignore any fall of more than half | Breaks: a real half-price sale is the alert Asha wants most |
| Use the average of the last few looks | Breaks: the average of $80, $80 and $8 is a price the lamp never had |
| Look again {{second_look}} later | Our pick |

Do we still keep our promise? {{fig:alert-clock}} adds up the slowest case for a close product. It waits {{look_every}} for a look, {{second_look}} for the second one, and up to {{tell_time}} while we tell people.

{{figure: alert-clock}}

That's {{alert_worst}}, inside the {{promise_min}} we promised.

Second looks cost few requests. They ride at the front of the shop's next one, and ordinary looks fill the rest of it. So Harbor's add only {{second_rps}}.

{{figure: budget@confirm}}

The cost is that every true alert comes {{second_look}} later. One that needs a third look can just miss our promise. A true price that lasts less than {{second_look}} is lost. And a mistake that lasts longer still gets through. Go deeper covers one that lasts an hour.

The lamp is $64, and we're sure. Who do we tell?

## Step 8: Find everyone whose target was reached {#match}

Four people watch the lamp. For four, we can read every watch and compare. But a games console has {{console_watches}}. Its price moves by a dollar, and we read them all, often to find that nobody's target was reached.

> Think first: The lamp is now $64. The console has {{console_watches}}. How do we find the people to tell without reading every watch?

Keep each product's watches sorted by target. A database does that with an **index**: a sorted list it keeps beside a table, so it can go straight to the rows it needs. Ours is on product and target.

{{figure: target-order}}

A new part, the matcher, starts at the lamp's highest target and reads down. Chen's $75 is reached, and so is Asha's $70. Ben's $60 is below $64, so the matcher stops. It never reads Dina's $50.

It writes a row in an alerts table for Chen, and one for Asha. Nothing sends those rows until step 10.

```sql
-- with an index on (product, target)
SELECT id, person FROM watches
WHERE product = 'lamp' AND target >= 64
ORDER BY target DESC;
```

Don't look for targets equal to the new price. The lamp went from $80 to $64 and was never $70, so Asha would be missed.

How does a matcher know there's work? The new history row is the work. Each row carries a mark that says "not matched", until a matcher has finished with it. Nothing else about a row ever changes.

If a matcher dies, the row still says "not matched", and after a short wait another one takes it.

| Option | Verdict |
|---|---|
| Read every watch on the product | Works at a cost: fine for the lamp, but the console reads {{console_watches}} at every small change |
| Let each watch check its own price on a timer | Works at a cost: {{watches}} keep asking, and nearly always for nothing |
| Sort the watches by target, and stop at the price | Our pick |

The cost is that the database updates the index each time someone adds or changes a watch. That's rare next to our looks.

But the matcher can die halfway and start the row again. And tomorrow, at $60, it will find Chen and Asha again before it gets to Ben.

## Step 9: Tell each person once for a drop {#once}

The matcher writes Asha's alert, then dies before it finishes the row. The next matcher starts the row again and finds Asha again. The day after, $60 finds her a third time. That's three alerts for one drop.

> Think first: The matcher dies halfway through the lamp's watches and starts again. How do we avoid a second alert for Asha?

Give each watch a state: **waiting** or **told**. The matcher looks only for waiting watches. When it finds one, it does two things. It turns the watch to told, and it adds the alert row.

Those two must happen together. If the matcher marked Asha as told and then died, there'd be no alert. So both go in one **transaction**: a group of database changes that are all saved, or none are.

```sql
-- one statement, so one transaction
WITH reached AS (
  UPDATE watches SET state = 'told'
  WHERE product = 'lamp' AND state = 'waiting' AND target >= 64
  RETURNING id
)
INSERT INTO alerts (watch, price, seen_at, state)
SELECT id, 64, '14:10', 'to send' FROM reached;
```

The first half turns every watch the price has reached to told, and hands on their ids. The second half adds an alert for each id. A database saves one statement as a whole, so this is one transaction.

Now a crash does no harm. The next matcher takes the same row, and finds nobody left to tell.

{{figure: crash-match}}

The state goes in the index too: product, state, target. So when the console drops by another dollar, the matcher doesn't reread the thousands it has already told. And a product now counts as close or far by its highest waiting target. At $64, that's Ben's $60, since Chen and Asha have heard.

When does a watch wait again? {{fig:told-line}} follows Asha's.

{{figure: told-line}}

The day after the drop, the lamp falls to $60. Asha is told already, so she hears nothing, and Ben gets his alert. Months later the price goes back to $80, and her watch waits again. At $66 there's a new drop, and she gets a second alert.

The same matcher turns watches back. A rise passes the lowest targets first. So it reads the told watches from the lowest target up, turns each one back, and stops at the first the price hasn't passed.

These rows must be handled in order. If the rise to $80 were matched after the fall to $66, Asha would miss that drop. So a matcher may not take a history row while an older one for the same product is still unmatched.

| Option | Verdict |
|---|---|
| Allow one alert for each watch and price | Breaks: $60 is a new price, so Asha is told twice about one drop |
| Allow one alert for each watch, ever | Breaks: the price goes back up, falls again in spring, and she never hears |
| A state on the watch, changed together with the alert | Our pick |

A price that moves between $69 and $71 all day would alert her every time it fell. So a watch waits again only once the price is {{rearm_gap}} above its target. For Asha, that's $73.50.

The cost is that a small rise doesn't count. Nor does a rise that comes and goes between two of our looks. After either, the next fall isn't a new drop.

Asha's alert is now a row in our database. It isn't on her phone yet.

## Step 10: Get the alert to her phone {#send}

A sender is a worker that takes alert rows marked "to send". It passes each one to a push service, which Apple and Google run to reach phones. It passes on Asha's, and her phone buzzes. Then the sender dies, before it writes "sent".

> Think first: The sender dies just after the push service took Asha's alert. The next sender finds a row that says "to send". What should it do?

It can't know whether the first try went out. So it has to pick which mistake to risk: a second buzz, or no alert at all. A second buzz is the smaller one, so it sends again.

What we can do is make the copy do little harm. Every alert gets one id when its row is written, and every try carries that same id. An id that lets the other side recognise a copy is an **idempotency key**.

{{figure: crash-send}}

If the first alert is still showing on her phone, the copy takes its place. She sees one, though the phone may buzz twice. If she has already cleared it, she may see it again.

| Option | Verdict |
|---|---|
| Write "sent" first, then send | Breaks: a crash in between means nobody ever sends it, and Asha never hears |
| Send first, then write "sent", with nothing to tell a copy by | Breaks: after a crash, two alerts sit on her phone for one drop |
| Send first, with the same id on every try | Our pick |

So here's what "exactly once" means in this design. One alert is recorded for each drop: the transaction in step 9 makes sure of that. It's sent at least once, and a copy can be recognised. We can't promise more, because the push service doesn't tell us what the phone showed.

The push service can be down too. Then we keep trying for {{retry_for}}, a little longer apart each time. Until one gets through, the alert shows inside our app.

A late alert can be out of date. So the message says the price and when we saw it: "$64 at 14:10".

And before a late try, the sender reads the lamp's confirmed price again. Say it's $72 now, above Asha's $70. Then it doesn't send. In one transaction, it cancels the alert and turns her watch back to waiting. So if the lamp falls to $69, she gets a new alert.

The watch doesn't need the price to reach $73.50 first, since as far as we know she never heard. Our app shows the cancelled one as "$64 at 14:10, now $72".

If the price is still at or below her target, it sends. After {{retry_for}} it gives up, and the alert stays in the app.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is from a look to a confirmed price.

{{figure: flow-look}}

The second look takes the same path as the first, so the picture leaves it out.

The second flow is from that price to Asha's phone.

{{figure: flow-alert}}

Everything we can't afford to lose is in one database.

{{figure: stores}}

The key of the products table is the shop and the shop's own product number, not the link. Two people can paste two different links to the same lamp. They must share one row, and one look.

The queues aren't on this list. They hold only what's due next, and the scheduler can fill them again from the "next look" times.

## In the interview {#interview}

Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how many products, what a shop allows, how soon, how often to tell |
| 8 | Steps 1 to 3: one loop, a history of changes, a scheduler and fetchers |
| 12 | Steps 4 to 6: the limit, many prices a request, looking where an alert is close |
| 8 | Step 7: a price has to be seen twice |
| 12 | Steps 8 to 10: sorted targets, a state on the watch, sending with one id |

Name the hard fact early: the shops won't tell us, and they limit how often we may ask. Many answers name a crawler, a queue and a notification service, and never say which products to look at next.

Expect a push on one of these. Each is answered under Go deeper.

- A wrong price stays up for an hour. What then?
- The shop changes its page, and we read the wrong number. How do we notice?
- Harbor cuts every price at midnight. What happens to our budget?
- One drop reaches 200,000 people. Does Asha's alert wait behind them?
- She sets a target the price has already reached. Does she hear?
- A fetcher or a matcher freezes, and wakes up a minute later. What can it break?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one program that looked, believed and told, and fixed what broke.

1. Shops won't tell us: keep looking, and be at most one look late.
2. A chart: keep changes, and when we last checked.
3. Millions of products: a scheduler, a queue, and fetchers that wait on many shops at once.
4. The shop's limit: a queue for each shop, held by one fetcher.
5. A round that takes a day: many prices in each request.
6. Still too many products: look most where an ordinary drop reaches a target.
7. A dropped zero: see a price twice before it counts.
8. A crowd of watchers: sort by target, and stop at the price.
9. Repeats: a waiting or told state, changed together with the alert.
10. A crash after sending: send again, with the same id.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### A wrong price that lasts an hour {#long-mistake}

Say the $8 stays up from 9:00 to 10:00. Our second look agrees with the first, so $8 is confirmed, and everyone watching the lamp is told.

We could wait longer before believing a large fall. But that delays every real half-price sale. So we still send the alert, and say what we know: "$8, far below its usual price. Check it before you count on it."

At 10:00 the price returns to $80. A fall of more than half that goes back to the old price within a few hours was probably a mistake. We don't delete its history row. We add a correction that points to it and marks it as wrong.

{{figure: corrected}}

The chart shows a gap there with a note, and "lowest price ever" skips it. In our app, the alert now says "Harbor changed this price back at 10:00". The rise turned everyone's watch back to waiting, so the next real drop still reaches them.

This is a guess. A true one-hour sale at a tenth of the price looks just the same. That's why the note stays on the chart, and the row stays in the table.

### Our own reading of the page breaks {#page-changed}

A shop changes how its pages are laid out. Now our code reads the shipping cost as the price. The second look agrees with the first, because both read the same wrong number.

One product can't show us this, but the whole shop can. On an ordinary day, {{normal_moves}} of our looks at close products find a new price. After a change like this, nearly all of them do.

{{figure: shop-stopped}}

So we watch each shop's last {{share_looks}} at close products. When more than {{stop_share}} of them found a new price, we hold its new prices before they're confirmed. An ordinary small shop gets there in {{trip_s}}, before its first second look.

A shop with few close products gets there later, so its first wrong prices get through. They're corrected like the $8 above.

A big sale crosses that line too, so a program checks two more things. Does the rest of the page still read right: the product's name, the currency? And are the new prices oddly alike, as shipping costs would be? It reads the replies we already have, so it takes seconds and sends the shop nothing.

If the page reads right, it's a sale, and the held prices go through. If not, that shop stays on hold until someone fixes our code. Its charts stop, and the page says "We're having trouble reading this shop. $80 at 14:00."

A single product can also go missing. If its page is gone, or its look keeps failing for a day, its page in our app says "Not found since 12 March". The history stays, and we look once a day for a month. Then we stop, and tell the people who watch it.

### A shop cuts every price at midnight {#sale-night}

On sale night, every look at Harbor finds a new price, and each one needs a second look. That crosses the stop line from the section before within seconds. But the check on the replies passes long before the first second look, so the hold delays nothing.

The requests are the trouble. The close products alone need {{near_sale_rps}}, which is everything Harbor allows.

{{figure: sale-budget}}

So the order in the queue matters. Second looks go first, since a price is waiting on each. Then come the close products, then the far ones. But we keep one request a second for the far ones, or they'd stop completely.

It takes {{sale_close_min}} to see all the close products twice. The last second looks still have to wait, and telling people comes on top. So the last alerts land right at our promise, with nothing to spare. After that, the far products get the room back, and all of them are seen twice within about {{sale_far_h}}.

Until then, their pages show an older price with the time we saw it.

### One drop, 200,000 people {#crowd}

The console falls to its lowest price ever, and nearly everyone watching it is told at once. One transaction over that many watches would hold them all locked, and a crash would undo everything.

So the matcher works in groups of {{group_size}}, each its own transaction. That makes {{crowd_groups}}, and the senders can begin with the first while the rest are matched. If the matcher dies, the next one starts the row again. People already told aren't waiting any more, so it goes on where the first one stopped.

Sending is slower. The push service takes {{push_rate}} from us. In one line, Asha's alert about her lamp would wait behind the whole crowd, for nearly two minutes. That still fits the {{tell_time}} we allowed, but a slightly bigger crowd would make her late.

{{figure: crowd-lanes}}

So we keep {{small_lane}} of the sending for drops that reach few people. Asha's alert goes there and leaves in seconds, however big the crowd is.

The console's crowd takes {{crowd_s}} with the rest. That only just fits, because sending starts with the first group. A bigger crowd needs a higher rate from the push service.

### A watch added as the price falls {#new-watch}

Asha might set a target the price has already reached. No price change is coming, so no matcher will look at her watch. So after saving a watch, the app server reads the confirmed price. If it's at or below the target, the server does the matcher's work: told and the alert, in one transaction.

The harder case is timing. She saves her watch in the same second that $64 is confirmed. The matcher might read the watches just before hers is there, and the app server might read the price just before it changes. Then nobody tells her.

{{figure: new-watch}}

The order of the steps prevents it. Each side saves first and reads second. Whichever save came last, the read after it sees both, so at least one side finds her. If both do, the watch can turn to told only once, and she gets one alert.

This works only if both read the main database. A copy that runs a second behind could hide the other side's save.

A changed target is handled like a new watch. It turns back to waiting, and then the price is read. So is a watch that a sender turned back in step 10. And a product nobody watched before gets its first look straight away.

### When a machine dies or wakes up late {#takeover}

One fetcher holds Harbor's queue. If it dies, someone must take over, but not too soon, or two fetchers would ask Harbor at once.

The hold is a **lease**: it ends by itself after {{hold_s}} unless its owner keeps renewing it. A healthy fetcher renews it every ten. A dead one stops, and another takes the queue.

A fetcher can also freeze and wake up late, still thinking it holds Harbor. So it checks its own clock before every request. If it couldn't renew in time, it stops sending a few seconds before the lease ends. At worst, one request it was already sending slips through.

Matchers need more, since they write. Each claim on a row gets a number, one higher than the last. Every write says which number it's made with, and the database refuses an old one. That number is a **fencing token**.

{{figure: late-worker}}

Looks can arrive late too. Each carries the time it was made, and the price checker drops one that's older than the product's last check.

One scheduler runs, with a second standing by to take its lease. After a gap, many products are due at once, but each shop's queue still empties at the shop's own pace.

The database is the one part we can't rebuild. So a copy on another machine gets every write before we call it saved. If that copy ran behind and took over, it could forget that Asha was told, and she'd hear twice.

### What the database carries {#years}

The scheduler finds due products with an index on the "next look" time. Every few seconds it reads the oldest due ones. So it never scans the whole table.

Every look moves two times in the product's row: "last checked" and "next look". Together that's {{checks_s}}. The checker saves a few hundred at once in one transaction, which one database can take. Losing the last few in a crash only means looking again.

The history grows by {{year_bytes}} a year, index included. It's the only table that keeps growing, so it moves first when one machine is too small. Split it by product, so a chart asks only one machine.

A year of the lamp is about {{chart_rows}}, which is quick to read. A longer chart draws each day's lowest and highest price. An average would hide the $64 that lasted an afternoon.

### Other ways to learn a price {#other-ways}

Some shops do offer more than pages. A few send a file of changed prices each hour, or call an address of ours when a price moves. We treat both as a hint to look now. A call can get lost, so we still look, only less often.

A shopper's browser can report the price it's showing. That's free, but anyone can send us a false one. So a report never counts as a look. It only moves that product to the front of the queue.

Between the parts, a log such as Kafka could carry new prices to the matchers, split by product to keep the order. Here, the history row is already saved and in order, and a second place to keep it could disagree.
