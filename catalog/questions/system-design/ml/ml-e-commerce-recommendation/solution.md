## The question {#question}

Design the part of an online shop that suggests products. It fills two lists: one on every product page, and a short reminder beside the basket. The shop is large, and most shoppers buy only a few times a year.

{{figure: question}}

We'll follow one shopper. Leela is going camping for the first time. She opens the page of the Ridge tent, puts it in her basket, and looks at the basket before paying. A small list there says "Did you forget these?".

Here's a puzzle to keep in mind. We try two products in that reminder, 1,000 showings each. From those, 40 people buy and keep the sleeping bag. Only 25 buy and keep the groundsheet, the sheet that goes under a tent.

Leela has already looked at the sleeping bag twice today. Which of the two belongs in first place? Step 11 answers it.

{{figure: one-place}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What should go up if this works? | The money the shop keeps from each shopper, after returns. More clicks alone isn't success. |
| Where are the lists shown? | On every product page, {{page_places}}. Beside the basket, before paying, {{basket_places}}. That short list is the reminder. |
| How big is the shop? | It sells {{products}} and takes {{orders_per_day}}. |
| How well do we know each shopper? | Hardly at all. A usual shopper orders {{orders_per_year}}, and for many different reasons. |
| How fast must a list come back? | Within {{latency_budget}}, inside our servers. |
| What runs today? | Both lists show the best sellers of the department the product is in. |
| What is saved, and may we test on real shoppers? | Product pages opened, baskets, orders and returns. Nobody saved what the lists showed, but you can add that. And yes, you may test on a share of shoppers. |
| What must we never show? | Anything sold out, anything blocked by policy, and anything already in the basket. |

It must:

- fill the list on a product page, and the reminder beside the basket;
- work for a shopper we know nothing about, and for a product listed today;
- learn from what people bought and kept;
- show, with a fair test, that the lists add sales and don't only collect them.

And it should answer in time, never with an empty list, even when a part is down.

We're not building search, prices or discounts, the payment, or emails and ads outside the shop.

## The numbers that matter {#numbers}

Four numbers decide the shape of this system.

- A usual shopper orders {{orders_per_year}}. That says very little about a person, so we start from the product in front of them.
- Half of the products sell {{tail_sales}} or less. Counting baskets alone would leave them without a list.
- The shop lists {{new_per_day}}. Each needs a way onto the lists before anyone has bought it.
- A list is due within {{latency_budget}}. In that time, a careful model can look at a few hundred products out of millions.

{{all-numbers}}

## Step 1: Show what sells in the department {#best-sellers}

Leela opens the tent's page, and a list is due within {{latency_budget}}. Nothing has been counted or trained yet.

> Think first: Leela opens the tent's page, and nothing has been trained yet. What can the list show that is better than nothing?

Start with what the shop has today. Once an hour, a job counts the week's sales in each department, and keeps the top products. When a page asks, the list service looks up the product's department and takes that list.

Then it applies the rules. It takes out what is already in the basket, what policy has blocked, and what is sold out, checked against live stock. What is left goes on the page.

This needs no training, and it's never empty. So it stays to the end as the fallback, what we show when something better is missing. The rules stay too, as the last check before any list goes out.

On the Ridge tent's page, Leela sees mostly other tents. That helps a little, since she's still choosing. Then she puts the tent in her basket, and {{fig:four-tents}} is her reminder.

{{figure: four-tents}}

The list knows the department and nothing else. A person who has just chosen a tent is offered another one.

So what does go with a tent? People in the shop could pick by hand for a few famous products, but not for millions. They don't have to. Thousands of people have already bought one, and their baskets say what else they needed.

## Step 2: Count what people buy together {#count-together}

Past baskets would do better than four more tents: people who bought this one also bought a groundsheet.

> Think first: How could we learn what goes with a tent, for a shopper we have never seen before?

| Option | Verdict |
|---|---|
| Find shoppers like Leela, and show what they bought | Works at a cost: a usual shopper orders {{orders_per_year}}, so people match mostly on best sellers, and Leela's orders hold no tent |
| Start from the tent, and count what shares a basket with it | Our pick: one tent has thousands of baskets behind it, even when each shopper has a handful |

Relating products to products is called **item-to-item filtering**, and it works for a shopper we've never met. {{fig:twelve-baskets}} does it by hand, with twelve past baskets.

{{figure: twelve-baskets@baskets}}

Four of them hold the tent. Look at what else is in those four, and count.

{{figure: twelve-baskets}}

In the real shop, a counting job does this every night, over a year of paid orders. For every two products in the same basket, it adds one to that pair's count. Then it stores a list for each product: what was bought with it, most often first.

When the basket page asks, the list service looks up the tent's stored list, and the rules run as before. The slow work was done before anyone asked.

A stored list keeps far more products than a page shows. If one sold out since last night, the next one moves up.

A list can be a day old. Worse, a count says what is common, which isn't the same as what goes together.

Batteries come first for the tent. Run the same count for a lamp, a toy or a kettle, and batteries come first there too.

## Step 3: Take away what chance would give {#chance}

Batteries top the tent's list, and nearly every other list. They don't go with a tent. They're in nine baskets out of twelve, whatever else is in there.

> Think first: Batteries are in three of the four tent baskets, more than anything else. Do they go with a tent?

Ask how often the two would meet by luck. Nine in twelve is three baskets out of four. So three of the four tent baskets would hold batteries even if the two had nothing to do with each other. And three is exactly what we saw.

{{figure: by-chance@batteries}}

So divide what we saw by what chance alone would give. That's the **lift**: how many times more often two things meet than luck explains. At one, the two ignore each other. For batteries, it's three over three, which is one.

Now the groundsheet. It's in two of the twelve baskets, so chance puts it in two thirds of one tent basket. We saw it in two. Two divided by two thirds is three, so its lift is three.

{{figure: by-chance}}

The sleeping bag is in three of the twelve, so chance gives one tent basket. We saw two, and its lift is two. The groundsheet moves to the top, and batteries fall away by themselves.

Why not simply drop best sellers from every list? That clears the batteries, but it also hides them beside a lamp, where they do belong.

Lift has a cost. A best seller that really goes with the tent scores lower than a rarer thing that is just as useful. And lift is a ratio, so when chance gives almost nothing, one basket makes it huge.

Look at the red teapot. It was bought once in twelve baskets, and that basket held a tent. Chance gives it a third of a basket, so its lift is three as well. It ties with the groundsheet.

## Step 4: Don't trust a pair seen once {#evidence}

In the real shop, it's worse than a tie. Over a year, the tent and the groundsheet share {{sheet_seen}}, {{sheet_times}} as many as chance gives.

The teapot hardly ever sells, so chance gives almost nothing. It met a tent once, and that's {{pot_times}} as many.

{{figure: one-odd-basket@before}}

One odd basket puts a teapot first in Leela's reminder.

> Think first: The teapot was bought once, with a tent, and it beats the groundsheet. What would you change in the sum?

Make every pair start from "no connection", and let baskets move it. Before dividing, add {{extra_baskets}} to both sides: to the baskets we saw, and to the baskets chance would give.

- The groundsheet: we saw 400, and chance gives {{sheet_chance}}. Add five to each, and 405 over 7 is {{sheet_fair}}.
- The teapot: we saw one, and chance gives almost nothing. Add five to each, and 6 over 5 is {{pot_fair}}.

{{figure: one-odd-basket}}

A pair seen once hardly moves from one. A pair seen hundreds of times hardly notices the extra five. This is **smoothing**: pulling a figure that rests on little evidence back towards what is normal.

The counting job does this for every pair, and orders each list by the result. We call that the pair's score.

Dropping every pair seen fewer than five times would stop the teapot too. But then four baskets count for nothing, and five count in full. Waiting doesn't help either: new products come every day, so there are always new pairs seen once.

Five isn't a law. Try a few values on older baskets, and keep the one whose lists best match what people bought in the month after.

That's the cost: a true pair of two slow sellers looks the same as luck, and has to wait. Half of the products are slow sellers, and now their lists are nearly empty.

## Step 5: Keep alternatives and add-ons apart {#two-kinds}

The Fell tent sells {{tail_sales}}. So after smoothing, almost nothing is left on its list. But people open its page about {{tail_views}}.

> Think first: People who open this tent also open the Dome tent. Should the Dome tent be in Leela's reminder?

No. She has chosen a tent. People open one tent and then another because they're choosing, and hardly anyone buys both. Those are alternatives, also called **substitutes**.

{{figure: two-counts@viewed}}

People buy a tent and a groundsheet together because they need both. Those are add-ons, also called **complements**.

{{figure: two-counts}}

So the counting job counts page views as well, one for each time a product's page is opened. Two products opened in the same visit, one trip to the shop, make a pair. It's scored in the same way, and the two counts never mix. There are about {{views_per_sale}} for every sale. Add them together, and the tents people compare would drown what they buy together.

Each product now keeps two lists. The tent's page shows both, each in a row of its own. The reminder shows add-ons only.

And a slow seller can borrow. The Fell tent has too few baskets for add-ons of its own. People compare it with the Ridge and the Dome, and both of those have a groundsheet.

{{figure: borrow}}

We pay with two counts to run. And a borrowed product can be wrong in the details, such as a groundsheet cut for a tent of another size.

Still, a page view needs a visitor. The shop lists {{new_per_day}}, and one listed this morning has no page views and no sales.

## Step 6: Place a new product by its description {#new-product}

The Drybase groundsheet was listed this morning. Nobody has opened it or bought it, so it has no pairs. So it's on no list.

{{figure: new-sheet@alone}}

> Think first: A groundsheet was listed this morning. Nobody has seen it or bought it. How does it get onto the tent's list?

A product with no history is called a **cold start**.

| Option | Verdict |
|---|---|
| Wait until people find it by searching | Breaks: until then, the old groundsheet keeps its place, however good the new one is |
| Show every new product to everyone for a day | Breaks: there are {{new_per_day}}, far more than the places, and most shoppers aren't buying camping things |
| Let it stand in for the products it most resembles | Our pick |

Use what we know before the first sale: the words and the picture. A model turns each product's title, description and photo into a short list of numbers, called an embedding. Products that read and look alike get numbers close together.

When a product is listed, a small job makes its numbers and finds the nearest older products. Comparing it with all {{products}} would be slow, so it uses an approximate nearest-neighbour search: an index that checks only the likeliest few.

The new one then stands in for them. It borrows their lists for its own page, and it joins the lists they're on. Its score is marked down, because it's only a guess.

{{figure: new-sheet}}

The Drybase reads and looks like the old groundsheet, which is on the Ridge tent's list. So within minutes it's on that list too, a little lower. Leela may see it this afternoon. As its own page views and baskets arrive, its own counts take over.

A description says what a product is, and nothing about whether it's any good. A poor photo or a careless title puts it beside the wrong things.

Every product has a list now. But the lists come from different sums: some from baskets, some from visits, some from a guess. Which product should go first in a row? To let a model decide, we must first tell it what a good result is.

## Step 7: Say which sale counts {#kept-sale}

Show three products beside the tent, 1,000 times each. Trail boots get the most clicks, so by clicks they're the best thing we could show.

{{figure: three-ways@clicks}}

But few of those people buy the boots, and many who do order two sizes to send one back.

> Think first: Boots get the most clicks beside the tent. Are they the best thing to show?

Follow the money the shop keeps.

| 1,000 showings | Clicks | Sold | Sent back | Kept | Price | Money kept |
|---|---|---|---|---|---|---|
| Trail boots | 120 | 12 | 7 | 5 | 4,000 | 20,000 rupees |
| Groundsheet | 50 | 26 | 1 | 25 | 1,000 | 25,000 rupees |
| Sleeping bag | 90 | 42 | 2 | 40 | 2,000 | 80,000 rupees |

{{figure: three-ways}}

Clicks put the boots first, and the money kept puts them last. So choose what counts before choosing a model.

From now on, the list service saves what each list showed. Each product shown gets a label, the answer a model will learn to guess. What should it be?

| Option | Verdict |
|---|---|
| They clicked it | Breaks: boots win on curiosity, and a click pays for nothing |
| They put it in the basket | Works at a cost: it's quick, but many baskets are never paid for |
| One label: bought and kept | Works at a cost: it's the right goal, but every row waits {{return_wait_days}} |
| Two labels: bought, and sent back | Our pick |

The first label asks: was it bought within {{bought_days}} of being shown, whichever way the shopper got to it? That limit is the **attribution window**: how long after a showing a sale still counts for it.

The second label sits on sales only: was it sent back within {{return_days}}? We keep the two apart because they settle at different times, as {{fig:two-waits}} shows.

{{figure: two-waits}}

A showing can teach the first guess after a week. Only the sales have to wait the full {{return_wait_days}} to teach the second.

One thing is missing here. The label says the sale came after the showing. It doesn't say it came because of it. We accept that for now, and step 10 comes back to it.

We know what happened after each showing. To learn why, a model needs the facts about the product, and those change from day to day.

## Step 8: Save what the shopper saw {#as-shown}

Last Saturday the groundsheet was on sale for 600 rupees, and it sold very well. Today it's back at 1,000.

Look up its price now to build a training row, and the row says that people rushed to buy it at full price.

{{figure: saturday@looked-up}}

> Think first: We are building a training row from a list shown last Saturday. Which day's price goes in it?

Saturday's. Today's price was never on the shopper's screen.

Write the facts down when the list is made. With each list, under its own id, the service saves what it knew about every product on it:

- the price, and whether it was on sale
- the stock at that moment
- the pair's score, and whether it was borrowed
- how often this shopper had opened it, or been shown it
- the place it stood in

A week later, sales join the saved list by shopper and product. One row then holds what she saw and what she did.

{{figure: saturday}}

The two rows differ only in the price. From today's, a model learns that price hardly matters. From Saturday's, it learns what a sale does.

Training on facts that differ from the ones the live system used is called **training-serving skew**. Nothing crashes. The guesses are only worse. So once a day, a job works out a sample of the facts again and compares.

A price history could give us Saturday's price, but no history table holds the score, the stock and the page views of that minute.

The saved lists are big: billions of rows a day, nearly all "not bought". For training, we keep every sale and a random share of the rest. Keep 1 in every 100 unsold rows, say, and count each as 100. Otherwise sales would look nearly 100 times more common than they are.

A new fact has no past, so it must be saved for some weeks before a model can use it.

The rows are honest now, and nothing learns from them yet.

## Step 9: Order each list by money kept {#one-order}

On the tent's add-ons, the old groundsheet has a score of {{sheet_fair}}, from hundreds of baskets. The Drybase has a score that's only a guess. And any score says how closely two things go together, not whether Leela will buy one and keep it.

> Think first: Some add-ons were counted, some are borrowed, and some are only a guess. What should decide their order?

Let a model judge them all by one thing: the money we expect to keep. We call it the ranker. It's made of boosted trees: many small decision trees whose answers add up. Trees suit facts that sit in a table, and they're quick.

Could the ranker score every product in the shop, and skip the lists? It gets {{rank_ms}} for a list, and takes {{per_score_us}} for one product, with every guess it makes about it. At that speed, the whole shop would take {{catalogue_scan_min}}, and sharing the work over a thousand machines still leaves seconds.

{{figure: closer-look}}

So it can look at {{ranked_per_request}} at most for one list. The stored lists pick those, and we call them the candidates. Finding them cheaply first is **candidate retrieval**.

It makes two guesses for each candidate, from the two labels: the chance of a sale, and the chance that a sale comes back. The second learns only from rows at least {{return_wait_days}} old. Then we order by the money we expect to keep. That's the chance of a sale, times the chance it's kept, times the price.

{{figure: money-kept}}

Each showing of the sleeping bag is worth about 80 rupees, and the groundsheet about 25. The bag goes first.

Each list is filled from its own candidates. The reminder takes add-ons only. The tent's page shares the {{ranked_per_request}} between its two rows, and each row has a fixed share of the places, say eight for add-ons and four for alternatives. Both rows are ordered in expected rupees, so a count of page views never meets a count of baskets.

Where Leela has a past, such as opening the bag twice, that's one more fact to read. A deep model, a much larger one that works out its own facts from each shopper's history, can win where people buy every week. Here the histories are short, so it has to beat the trees first.

This has two costs. At the busiest hour, the ranker keeps about {{rank_cores}} busy. Each core does one task at a time, and a few dozen machines hold that many. And its guesses are multiplied by money, so they must be right as chances, not only in the right order. Every day we compare guessed sales with real ones.

On later days it never trained on, the ranker places what people bought higher than the old order does. Will it make the shop any money?

## Step 10: Test on the whole shop's money {#live-test}

The ranker goes live for some shoppers, and sales from the lists rise by a tenth. The team wants to celebrate. But a "sale from the lists" is any sale that came after a showing.

> Think first: Sales from our lists went up by a tenth. Is the shop better off?

We can't tell from that number. Nor can we compare with the month before. The shoppers are mostly the same people, but holidays and weather move camping sales far more than any list does.

So run an **A/B test**: two groups split by chance, with one difference between them. Of all the shoppers we meet in the test, {{test_pct}} get the new ranker. An equal group keeps the old order, to compare with. Everyone else sees the old order too.

{{figure: two-groups}}

A fixed rule on the shopper's number picks the group, so Leela meets one version on every page and every visit. Split by visit instead, and one shopper's money belongs to both groups.

Then compare everything each group spends and keeps: through a list, a search or anything else. Run it for {{test_days}}, so each weekday counts twice and the first curiosity wears off. Returns take another {{return_days}}, so the final answer comes after {{test_read_days}}.

{{figure: two-tills}}

The money kept from each shopper, across the whole shop, is level. One way this can happen: the new order puts sleeping bags in front of more people who were buying one anyway. Then more of those sales are credited to a list.

Could we have missed a gain? Each group has {{test_shoppers}}. But what one shopper spends varies by about six times the average: most buy nothing, and one buys a fridge. Bigger groups and steadier spending leave less to luck. With ours, 95 times in 100, luck alone moves the result by up to {{test_margin_pct}} either way.

The lists touch about a fifth of all sales. If that whole extra tenth were new sales, the shop would be up by {{would_show_pct}}, and we'd have seen it.

A real gain is smaller, because some of the tenth was always coming. Below about {{test_margin_pct}}, two weeks can't decide, so we run longer.

That margin shrinks with the square root of the number of shoppers, so halving it takes about four times as many. Later weeks mostly bring back the same shoppers, who add less than new ones, so a larger share in each group helps sooner.

If the shop won't wait, the ranker may go out as a routine refresh, with no claim to a gain. Even that takes good results on saved lists, and none of the measures below getting worse.

Those measures are the share sent back, the time a list takes, and how many different products get shown. {{fig:goal}} puts everything we measure in one place.

{{figure: goal}}

So testing one idea takes about six weeks, and the shoppers on the new ranker may get the worse lists meanwhile.

This time, the lists got better at standing next to sales that were coming anyway. How do we find the products people wouldn't have bought without us?

## Step 11: Show what would not have sold anyway {#extra-sales}

Back to the puzzle. Out of 1,000 showings, 40 people buy and keep the sleeping bag, and 25 the groundsheet.

But Leela has looked at the bag twice today. She was going to buy it. Nobody told her that the ground is wet.

{{figure: with-and-without@shown}}

> Think first: Out of 1,000 showings, 40 bags are bought and kept, and 25 groundsheets. What else must we know before the bag gets first place?

We need the other half: what happens when we don't show it.

| Option | Verdict |
|---|---|
| Never show what she has already looked at | Works at a cost: the bag goes, but some people do need the reminder |
| Count a sale only after a click on the list | Works at a cost: it's stricter, but a shopper who wants the bag clicks it there because it's there |
| Compare shoppers who saw the bag with those who didn't | Breaks: the ranker showed it to likely buyers, so the two sets differed from the start |
| Leave some out by chance, and compare | Our pick |

When a list is ready, a draw leaves out {{holdback_pct}} of the products that would have been on it. The next one moves up. A product left out for Leela stays out of all her lists for {{bought_days}}, and we note whether she buys it anyway. We save the draw and its chance with the list.

It must be pure chance. Then the showings and the left-out cases differ in nothing else.

What if she was shown the bag on Monday, and Wednesday's draw leaves it out? Monday's row was promised a full week and didn't get one, so we drop it from training. Wednesday's row stays, with "shown on Monday" among its facts.

{{figure: with-and-without}}

Now take 1,000 showings and 1,000 left out, all with the tent in the basket.

- The sleeping bag: 40 kept when shown, 36 when left out. Showing it adds 4, worth 8,000 rupees.
- The groundsheet: 25 kept when shown, 5 when left out. Showing it adds 20, worth 20,000 rupees.

The groundsheet takes first place. The boots can't catch it: they keep 5 in all, so at the very best they'd tie.

That difference is the **uplift**: the extra sales a showing makes. The left-out cases become training rows too, marked "left out". So the ranker now guesses a kept sale twice, once as shown and once as left out. Both fit in the same {{per_score_us}}, which goes mostly on preparing the facts, and those are shared. We order by the difference, times the price.

Is that enough data? The draw empties {{held_per_day}}. Say half of those are one product coming up again for the same shopper that week, which leaves half as many real draws. Over {{learn_days}}, a couple of hundred thousand of those left-out products are still bought. With no repeats, it would be {{held_sales}}.

That's plenty to learn which kinds of product, and which kinds of visit, need no help. It's far too little to judge each pair alone, so the ranker learns from facts such as "opened twice today".

The sum counts half of all sales after a showing as coming anyway. That's an average: for the bag it's nine in ten, and for the groundsheet one in five. The returns still take their time: a left-out row is settled, kept or not, {{return_wait_days}} after its draw.

The draw costs us a little of what the lists add. And the difference of two guesses is shakier than either one, so we treat small differences as none.

The new order has to win the test of step 10, like any other. Its gain may well be under the {{test_margin_pct}} that two weeks can show. Then we run longer, and look at the left-out rows: did the products it calls helpful really sell less when left out? If they didn't, it doesn't go out, not even as a refresh.

Leela opens her basket. The first thing in the reminder is a groundsheet.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. First, Leela opens her basket.

{{figure: flow-reminder}}

Then the groundsheet she buys becomes a row to learn from.

{{figure: flow-row}}

And every night, the lists and the ranker are made again.

{{figure: flow-night}}

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on what counts as a good result, not on the model. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: what should go up, how little we know of each shopper, what must never be shown |
| 12 | Steps 1 to 4: best sellers, pairs, chance, and too little evidence |
| 7 | Steps 5 and 6: alternatives, add-ons and new products |
| 11 | Steps 7 to 9: which sale counts, saved facts, the ranker |
| 9 | Steps 10 and 11: the whole shop's money, and sales that were coming anyway |

Say early that a sale after a showing may have been coming anyway, even if you only fix it at the end.

Expect a push on a product that sells out at noon, on the place in the list, or on one sale claimed by two lists. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with the best sellers, and let one tent show what each design gets wrong.

1. Nothing counted yet: best sellers, with the rules checked last.
2. A shopper we don't know: start from the product, and count what shares its baskets.
3. Batteries on every list: divide by what chance would give.
4. A teapot seen once: add a few baskets to both sides.
5. Two kinds of pair: page views give alternatives, purchases give add-ons.
6. No history at all: let a new product stand in for the ones it resembles.
7. Clicks that pay for nothing: label what was bought, and what was sent back.
8. Facts that change: save them with the list.
9. Scores that can't be compared: the lists find, and one ranker orders each of them by money kept.
10. Sales credited to a list that were coming anyway: test on the whole shop's money.
11. Products that need no help: leave a few out by chance, and order by what showing adds.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### Sold out at noon, and parts that fail {#sold-out-at-noon}

The tent's list was built at midnight, and the sleeping bag sold out at noon. So the last thing we check is live stock, and the next product moves up.

{{figure: noon}}

Of the {{latency_budget}}, the ranker may use {{rank_ms}}. The rest is for reading lists and facts, the rules, and slow moments. Each part has its own short limit, and a page never waits for a broken one:

- The stock check is slow: use the last known count. If that is older than a few minutes, or close to zero, leave the product out.
- The ranker isn't done in its {{rank_ms}}: keep each row in the order of its pairs' scores.
- The stored lists can't be read: show best sellers, with the rules still applied.

Leela sees a plainer list, never an empty one.

### First place, last place and never shown {#first-and-last}

The same groundsheet sells more in first place, because more people see it there. Train on that without care, and the ranker learns to love whatever the old order put first. That's **position bias**.

{{figure: same-sheet}}

We saved the place with each list, so the ranker reads it in training. When it scores, every candidate gets the same place, and the place can't help any of them.

That can't fix a product no list ever shows, because it has no rows at all. So in a small share of lists, one place goes to a candidate drawn at random, with its chance saved. In every later test, that row counts for all the ones it stands for.

The pair counts behind the stored lists lean the same way, because people open and buy what the old lists showed them. These random places and the left-out rows of step 11 are the fairer counts, since chance picked them and we saved that chance.

This draw puts a product on a list, to learn about things we never show. The draw in step 11 takes one off, to learn what sells without us.

### How many places new products get {#new-places}

The ranker knows few facts about the Drybase, so it may keep it low for good. Hold one place on some pages for a new product that fits.

{{figure: held-place}}

How many pages? The first day says little, since new products sell worse at first. Judge the place by what those products sell in the weeks after, against new products that got no such place. Somebody owns the budget: how much money the shop gives up each week to try things.

A limit for each seller stops anybody from listing the same thing fifty times to win places.

### Two lists, one sale {#two-lists-one-sale}

Leela saw the groundsheet on the tent's page on Monday, and in the reminder on Wednesday. On Thursday she bought one. If both showings count as a sale, one groundsheet teaches the ranker twice.

{{figure: one-sale}}

The last showing before the sale gets it. The earlier one is left out of training. Calling it "not bought" would be false, because it may have helped.

An order that's cancelled or never paid is no sale. A gift sent back by someone else is still a return.

The live test needs none of these rules. It compares all the money each group spent, so it doesn't matter which list gets the credit.

### Price, profit and the cost of a return {#price-or-profit}

Ordering by price favours what is expensive, and the shop only keeps the profit. If it will share that, use it in place of the price, with a cap so one product can't win on profit alone.

A return isn't free either. So take away the chance of a return times what handling one costs.

Suppose the new order sells more, and returns rise too. Look at which products moved. Often one department, such as shoes, has a return guess that's too low. So we compare the guess with what really came back, department by department.

### Rules a good list still needs {#page-rules}

The ranker scores each product alone. Four groundsheets can each deserve a place, and Leela needs one.

{{figure: one-of-each}}

So a last pass picks from the top, and allows one or two of a kind, and only so many from one brand. A few more cases need a rule:

- A basket of ten things: gather what each one points to, and add up the scores of a product that several point to.
- Things bought again: batteries may come back next month. A second tent may not, so take out what she bought lately.
- Private things, such as medicine: never show one because of an earlier purchase.

These live in the rules, so people can change them without training anything.

### When the lists go stale {#stale-lists}

What goes with what changes. Tents go with fans in May and with warm socks in October. So recent baskets count more than old ones.

A bundle offer does worse. A phone and a speaker are sold together for one day, and the pair looks strong for a year.

{{figure: bundle-day}}

So count the days a pair was seen on as well as the baskets, and ask for several days. A trader's basket of 300 things would make thousands of pairs at once, so leave such baskets out.

A product's two lists together hold up to {{ranked_per_request}}, all the ranker can look at. For the whole shop, that takes {{lists_bytes}}. Each night's lists are built beside the old ones and swapped in together, so leave room for two copies, {{lists_two_copies}}.

Before the swap, compare two counts with last night's: products with no list, and lists whose first product changed. If either jumps, keep the old lists and call someone. Lists that are one more day old do little harm.

### Judging a change before shoppers see it {#old-lists}

A live test is slow, so first use the newest saved days, which no model has trained on. Take the products people went on to buy, and ask two questions. Were they among the candidates, which is the stored lists' job? And how high did the ranker put them?

{{figure: lost-where}}

Those days hold mostly the same shoppers as the training rows. That's fair, since live it meets them again too. But read new shoppers and new products on their own, because the total hides them.

Saved lists favour the order that made them: a product nobody showed had less chance to be bought. So a win here earns a live test, and nothing more. A routine retrain, with the same facts and the same goal, needs only these checks and a small share of shoppers first.

The left-out rows let us check the uplift too. Sort them by the ranker's guess. Where it says showing adds a lot, the shown products should outsell the left-out ones by a lot. Where it says nothing, the two should sell alike.
