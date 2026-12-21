## The question {#question}

Design the system that sets the price of a hotel room for each night. It should earn more than the hotels' own price lists, without driving guests away. Every price is charged to real guests, to the cent, so a bad one has to be stopped before anyone sees it.

{{figure: question}}

We'll follow one night. A hotel group runs {{hotels}} in {{cities}}. One of them, the Quayside, has {{rooms}}. Saturday 13 June goes on sale {{days_on_sale}} ahead, and on a usual day its price is seen about 30 times.

The Quayside's own price for a June Saturday is 140 euros. The three hotels nearby charge about 150.

Then, 45 days before the night, at 10:00, a stadium concert is announced for that Saturday. Fans start searching at once. Within the hour, the hotels nearby charge about 290. Every design in this story meets that morning.

Beside it stands a usual June Saturday, with no concert. It shows where the old way of pricing was already right.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What should go up, and what must not get worse? | Room revenue for each night, counted from guests who stay. Guests must keep booking with us, and no price may look like taking advantage of them. |
| What exactly do we price? | The standard room of each hotel for each night, up to {{days_on_sale}} ahead. One price per hotel, night and moment, the same for every guest. Other room types follow at gaps the hotel sets. |
| How big is it? | {{hotels}} in {{cities}}, about {{rooms}} each. Guests see a price about {{views_day}}. |
| What runs today? | Each hotel's rate table: a price by season and weekday, raised {{table_step}} once {{table_full}} of the night's rooms are booked. |
| Is the price a guest sees a promise? | Yes. It's held for {{hold_minutes}} once shown, and charged to the cent. |
| Who owns the rules around a price? | A revenue team owns the table, the lowest and highest prices, and the fairness rules. No price may depend on who the guest is. |
| What do we see after a guest sees a price? | Whether they booked, whether the booking was cancelled, and whether they arrived, which we know only on the night. A feed gives the prices of hotels nearby, a few times a day. |
| Can we try prices on real guests? | Yes: small changes between the lowest and highest prices, and tests that run for weeks. |

The question also allows rides and seats. We take hotel rooms, and the same design carries over.

So we build a pricing system. It sets a price for every hotel and night each hour, learns how bookings change with the price, and stops a bad price before a guest sees it. It also has to test a change before every hotel gets it, and watch prices once they're live.

What does doing well mean? A full hotel isn't the goal: any price low enough fills it. We count room revenue from guests who stay, and watch that guests keep booking, as {{fig:goal}} shows.

{{figure: goal}}

Payments, tax and the booking system itself are someone else's. We call them, and they charge what we tell them. Packages, group sales and member rates are left out.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{days_on_sale}} on sale.** A night is priced for three months. Its last answer, whether the guest really stayed, comes only on the night itself.

**About {{views_before}} for one night.** That's a few dozen guests a day looking at one hotel's night. Far too few to learn that night's own habits, so the rows of many nights must be pooled.

**{{hotel_nights}} to price.** Every hotel-night is priced again each hour. That's cheap to compute. The hard part is the data the prices leave behind.

**{{hold_minutes}} of promise.** The price a guest sees is held for this long. So it must be checked before it's shown, and stored to the cent.

{{all-numbers}}

## Step 1: Price from the hotel's table {#table}

Every hotel and night needs a price every hour. But no price a guest saw was ever kept beside what the guest did next, so there's nothing to learn from yet.

> Think first: Every hotel and night needs a price each hour, and nothing has been learned yet. What sets it today?

Start with what hotels already do. Each hotel's revenue team keeps a rate table: a price for each season and weekday, raised {{table_step}} once {{table_full}} of the night's rooms are booked.

A pricing job, a program that runs on a timer, reads the table and the booking counts each hour. It writes one price for each hotel and night into a price table, and search reads from there.

It needs no training, and anyone can read why a price is what it is. It stays to the end of this design, as the fallback when something breaks, and as the yardstick for the highest price.

We judge every design by one number for a night: **revenue per available room**. That's the night's room revenue from guests who stay, divided by all the hotel's rooms, sold or not. Selling every room cheap scores badly, and so does a high price that leaves rooms empty.

On a usual June Saturday the table does well. At 140, about enough guests book over the {{days_on_sale}} to fill the {{rooms}}.

Now the concert night. By the news, {{booked_before}} are booked at 140. Fans arrive at once, and book the next rooms at 140 too.

Part-way through that morning, {{table_full}} of the rooms are booked, and the step lifts the price to 168. The Quayside is full {{sell_out_after}} after the news, as {{fig:sell-out}} shows.

{{figure: sell-out}}

The hotels nearby were charging 290. For six weeks, every guest who looks finds the Quayside full. Many of them would have paid far more than 168.

The table sees one thing, how full the hotel is. It can't tell a night when guests would pay more from a night when they wouldn't. What would the concert crowd have paid? The logs hold only the table's prices, and nobody kept what each guest saw.

## Step 2: Turn every price shown into a row {#one-view}

To learn what guests do at a price, we need each price a guest saw beside what they did. The booking system keeps bookings. A guest who saw 140 and left leaves no trace.

> Think first: What does one row stand for, and when is its answer known?

Write a row each time a guest is shown a hotel's price for a night. Call it a view. The search service logs the view with an id, the hotel and night, the price and the time. It also logs what the pricing job knew then: rooms booked, days to the night, views in the last day, and the market's price.

The market is the hotels nearby, and a feed reports their prices. Why save those values, and not look them up later? By the time we train, the counts include bookings made after the view, and the market has moved.

What should a row's answer be?

| Option | Verdict |
|---|---|
| Rooms sold | Breaks: a hotel fills at any price low enough. The concert night filled at 140 while the hotels nearby charged 290 |
| Revenue per booking | Breaks: it's highest at a price almost nobody pays. One booking at 900 beats a full hotel at 140 |
| Wait for the night, then write one row | Works at a cost: exact, but a view made {{days_on_sale}} out waits that long for an answer whose first half was ready in half an hour |
| Two answers: booked within the hold, and stayed on the night | Our pick |

So each view gets a **label**: the answer a past view gets later, for a model to learn from. Ours has two parts, joined to the row by the view's id. Booked means the guest booked within the {{hold_minutes}} hold, known when the hold ends. Stayed means the booking wasn't cancelled and the guest arrived, known only on the night.

A booking later cancelled is booked, and not stayed. Revenue counts stays only. A guest who looks again within the hold sees the same price, and makes no new row.

Take day 50, which means 50 days before the night. The Quayside's 13 June is seen about {{views_before}} at 140, and we pick four of those views to show each kind of answer. {{fig:four-views}} follows them.

{{figure: four-views}}

A guest who looks at 09:10 books at 09:16, and arrives on the night. One at 12:40 books at 13:02, and cancels on day 20. One at 15:05 and one at 19:30 leave. Each booked answer is known when its hold ends, the last at 20:00.

Whether the two bookings stayed is known only on 13 June, 50 days later.

The price itself needs care too. Sums leave fractions of a cent, so the job rounds the price once, to whole cents. The row and the quote, the price held for the guest, carry those cents and the same id. Checkout charges the quote, never a price worked out again.

If two services rounded on their own, a guest could be charged a cent off what they saw.

This costs a row for every view, about {{views_day}}, booked or not. And the stayed answer lags by up to {{days_on_sale}}, so anything learned from it is weeks old.

Now the rows hold prices and bookings side by side. Can we read off how bookings fall as the price rises?

## Step 3: Nudge the price at random {#nudges}

Fit bookings against price on the table's logs, and the answer comes out backwards. Views at 168 booked {{busy_share}}. Views at 140 booked {{quiet_share}}. A line through them says a higher price sells more, as {{fig:two-kinds}} shows.

{{figure: two-kinds@logs}}

> Think first: On the table's logs, higher prices come with more bookings. Why, and which rows could show what a price change does?

The table raised the price exactly when a hotel was filling fast. So busy nights carry both high prices and many bookings. Demand drives both, and the logs can't say which one brought the bookings. This is **confounding**: a hidden cause, here demand, that moves both the price and the bookings.

Adding rooms booked as an input helps, but not enough. The table also moved on things nobody logged, such as a manager's change after a call from a tour group. The price still carries demand we can't see.

So we make some price changes for a reason that has nothing to do with demand: chance. Call the price the table, or later the optimizer, chooses the planned price. For each hotel, night and {{block_hours}} block, the pricing job multiplies it by a nudge drawn at random.

The nudge is down 6%, down 3%, none, up 3% or up 6%, one chance in five each. Every guest sees the same price in that block. A random price for each guest would let two friends see two prices for the same room at the same minute. And the price may never depend on who is looking.

The planned price, the nudge and its chance are saved on every view. Rows alike in all but the draw differ only by chance, so the gap in their bookings is the price's doing.

{{figure: two-kinds}}

Take last week's views across the group. Most were on nights priced, like the Quayside's usual Saturday, a little under their market. Views nudged down {{nudge_size}} booked more often than views nudged up {{nudge_size}}: a price about 13% higher loses about {{nudge_fall}} of its bookings. The logs had said the opposite.

Is a week enough to say so? Each nudge level gets about {{level_bookings}} across the group, so the fall between levels is known to within about {{all_margin}}. Bookings clump by hotel and night, so the true margin is somewhat wider, and still small.

Nudges cost something. A guest sometimes pays 6% more than planned, and a room sometimes sells 6% cheaper. Go deeper works out how little that is. And nudges teach only within 6% of the prices we charge.

A usual night of the Quayside gets only a handful of views a block, far too few to read its own curve from. How do all the hotels' nudges make one?

## Step 4: Learn how bookings fall as the price rises {#slope}

The Quayside's concert night gets about {{night_block_views}} in a block, one or two bookings. Its own nudges would take months to show how bookings fall with the price, and the night is gone in six weeks.

> Think first: A night sees a few dozen views in a block. How do we learn its curve?

Learn one curve for every hotel and night: the chance a view books, given its price and what was known then. A trainer fits it each night on the rows of every hotel, all but the newest week, which Step 9 keeps for judging.

The curve is boosted trees: many small decision trees whose answers add up, each one added to fix the mistakes of those before it. They read days to the night, the share of rooms booked, views in the last day, the market's price, weekday, season and city. They also read the planned price and the nudge.

Why both? Take two blocks of one night, both planned at 140. One drew down 6%, the other up 6%. Everything else about them is alike, so the gap in their bookings is the price's doing.

So the curve has two parts. One gives the chance at the planned price, from the night's facts and the planned price, which carries whatever demand the planner saw. The other gives how steeply the chance falls off that price, learned only from the nudges.

Feed in the price alone, and the curve credits the price with the demand the planner reacted to, and the busy-night tangle comes back.

The chance is forced to fall, or stay level, as the price rises. Without that, thin data can leave a bump, and the price-setting would find it and charge there.

How fast bookings fall, in percent for each 1% on the price, is the **price elasticity**. On a usual June Saturday at 140, a 1% rise costs about {{usual_slope}} of bookings. On the concert night near the market's price, at 280, it costs about {{concert_slope}}, twice as much.

{{figure: curve}}

A second, simpler model gives the stay chance, the chance a booking stays: about {{stay_usual}} on a usual night. It learns from the stayed answers of nights that have passed.

To set a price, we try each whole-euro price and keep the one that earns most per view. That's the price times the chance a view books and then stays. To score a price, the curve takes this hour's facts, with the last price written as the planned one, and follows its fall to the price tried. On a usual Saturday {{usual_best}} wins, and on the concert night {{concert_best}}.

A neural network over each hotel's history might catch patterns over seasons. It has to beat the trees on the nudges first, and Step 9 says how we judge that.

The curve is sure only within 6% of prices we have charged. Further out, it carries on the fall it measured, and that's a guess. So a price far from the last one is reached over several runs, each bringing its own nudges, and Step 6 checks the chance against real bookings.

Trees are also harder to explain than a table, so each price keeps the inputs that moved it most, for the revenue team.

Per view, {{usual_best}} beats the table's 140 on a usual Saturday. Does the hotel earn more at {{usual_best}}?

## Step 5: Price against the rooms left {#rooms-left}

It doesn't. At {{usual_best}}, a usual June Saturday sells its last room {{usual_early}} before the night. The guests of those days would have paid 140, and find nothing.

On the concert night, {{concert_best}} fills the last rooms in {{concert_best_days}}. Each price was best per view, and the rooms ran out.

> Think first: Per view, {{concert_best}} earns most on the concert night. Why isn't it the price?

A room has one night to sell, and there are only so many. A room sold now at a low price is one a later guest, who might pay more, can't have. What that later sale would have earned is the **opportunity cost**.

| Option | Verdict |
|---|---|
| The best price per view | Breaks: it never looks at the rooms, so it sells out early whenever rooms are short |
| A price that fills the hotel | Breaks: any price low enough fills it. Full says nothing about what each room fetched |
| Keep some rooms back, release them later | Works at a cost: hotels do, with fixed shares. A price that rises as rooms run short does the same job without guessing the share |
| The best revenue from the stays still needed and the views to come | Our pick |

So each hour, for each hotel and night, an optimizer does a small sum. It takes the stays still needed: the rooms, less the stays expected from bookings already made. Some of those bookings will cancel, so their rooms come back.

It takes the views still to come from a forecast by days left. The forecast is refreshed each night from recent views and past years, and checked each morning against the views that came.

For each price, expected stays are the views to come, times the booking chance, times the stay chance. Revenue is the price times the smaller of expected stays and stays needed. The optimizer keeps the best.

When rooms are short, the winner is about the price whose expected stays just fill them. When they aren't, it's the best price per view.

On a usual June Saturday on sale for {{days_on_sale}}, the price whose expected stays fill {{rooms}} is about 140. So the table was right on ordinary nights.

Now the concert night, on the morning after the news. Take the curve's chances as true for now; Step 6 checks them. {{booked_before}} booked before the news, and {{burst_sold}} in the {{burst_hours}} after it.

Some will cancel. A usual booking stays with chance {{stay_usual}}. Fans often hold two hotels and drop one, so theirs stay less, about {{stay_fans}}. The Quayside has no passed concert night, so the stay model reads this one like the big-event nights it has seen across the group.

So about {{to_sell}} more stays are needed, and {{views_left}} are still to come.

{{figure: three-prices}}

At {{concert_best}}, expected stays far outrun the rooms. At {{clear_price}}, they just fill them. Higher still, fewer stay, and rooms are left empty.

Each hour the optimizer runs again, so a night that sells slower than expected gets cheaper. The forecast is a guess, though. If the views don't come, rooms stay empty until the hourly run lowers the price. And a concert guest now pays far more than the table's price.

The price that fills the rooms rests on the curve's chance being right. And the optimizer now asks prices the table never charged. Is the chance right there?

## Step 6: Make the booking chance true at every price {#true-chance}

Saturday 27 June is a usual night that sold faster than its forecast. With {{last_days}} to go it needs {{last_rooms}} more, from about {{views_before}}. At {{last_clear}}, the curve says {{raw_at_last}} of views book. Views priced that far above their market really book {{true_at_last}}.

Believing the curve, the optimizer asks {{raw_price}}, where only two in three of those stays would come. Each hourly run then finds the rooms selling slower than it planned, and lowers the price a little. But it lowers it only as the days run out, so the last rooms go late and cheap, or not at all.

> Think first: The curve ranks prices well. Can the optimizer trust its {{raw_at_last}} at {{last_clear}}?

The optimizer multiplies the chance by the views to come. So the chance must mean what it says: of views given one chance in 40, about one in 40 should book. Getting the order of prices right isn't enough.

Why is it off here? The nudges measured the fall only within 6% of prices charged, and the table never priced a usual night above 168. At {{last_clear}}, far over the market, the curve carries on the fall it measured lower down. Real guests there turn away faster than that.

The fix is **calibration**: making a chance match how often the thing really happens. Each week we group last week's views by the curve's chance and by the price as a share of the market's. In each group we compare the chance with the share that booked, as {{fig:said-and-booked}} shows.

{{figure: said-and-booked@raw}}

A correction maps one to the other. It's fitted on last week and checked on this week. We fit it by price band. Prices far above the market are a sliver of all views, so one correction over all of them would barely notice the band that's wrong.

{{figure: said-and-booked}}

Last week's views priced between 1.2 and 1.5 times their market: the curve said {{raw_over}} the share that booked. The correction divides it back. Saturday 27 June is priced at {{last_clear}} again, where expected stays fill the rooms.

Is a week enough? To know a band's share to within a tenth takes a few hundred bookings. At that band's chance, the check has them each week if about {{band_nights}} across the group spend their last days there, 1 in {{band_one_in}}. In a week with fewer, the band pools the weeks before it.

The check sees only prices that were charged. When the optimizer moves into a new band, its views fill the band, and the check catches up. Until then, a price there rests on small steps.

Bookings answer within half an hour, so this check is fresh. The stay chance gets the same check on nights that have passed, so its check is weeks behind.

The chance is now true. On the concert night, {{clear_price}} is right for revenue. A guest would pay that for a room the table sells at 140. Should they?

## Step 7: Cap what a night can cost {#cap}

For revenue, the concert night costs {{clear_price}}, more than two and a half times the table. Fans pay it. Next spring some of them search for a weekend away and see the Quayside's name. And the same rule would charge most on a night when a storm closes the roads.

> Think first: Fans would pay {{clear_price}}. Why not charge it?

Some costs never show in a night's revenue. A guest who feels taken advantage of books elsewhere next year. That's mixed in with every other reason people choose a hotel, so no curve can learn it, and no row can say this price lost that guest.

People decide it. For each night, the revenue team's **reference price**, the price a night is held against, is the table's price.

A price may never pass twice the reference. Nor may it fall below three quarters of it, which stops a race down with the hotels nearby. On a declared emergency, no price rises above the reference.

{{figure: ladder}}

Nudges apply between the floor and the cap. A nudge that would cross either is left out of the draw, so at the cap the draw is down 6%, down 3% or none. The chance saved on the view is that of the smaller draw, one in three at the cap.

No input says who is looking, so every guest sees the same price at the same moment. Charging loyal guests less on such nights would break that rule too.

The rule sits in the pricing job, apart from the curve. The team can change it without a new model, and its cost is shown to them in money each week.

The Quayside's reference for 13 June is 140, so the cap is {{cap_price}}. At {{cap_price}}, far more guests would stay than are needed, so the {{to_sell}} go in about {{cap_days}}. The night earns about {{cap_given_up}} less than at {{clear_price}}. That's the price of the cap, paid that night.

The cap costs revenue on the busiest nights, and the guests who search first get the rooms. Its level is a judgment that no test of a few weeks can check, as Go deeper explains.

Floor, cap and optimizer all live in the pricing job. What stops a broken input from setting a wrong price between them?

## Step 8: Check every price before a guest sees it {#checks}

Day 42, 14:00. The job that counts views runs, finds its input empty, and writes zeros for the whole city. The optimizer sees no guests to come. Fewer views to come means a lower price fills the rooms, so every price in the city drops as far as it may.

The Quayside's concert night wants {{floor_price}} where it was {{cap_price}}. Floor and cap both let it through.

> Think first: A broken input drops every price in a city to the floor, which the floor allows. What catches it, and when?

Before the job writes a price, a price check service looks at it. Such a check, kept apart from the model, is a **guardrail**: it stops a price from moving too far or too fast.

{{figure: before-publish@usual}}

The checks run in order.

1. The inputs. A feed older than its limit, or missing, is marked missing, never read as zero. The curve was trained with gaps, and reads a missing input as unknown. But a count of zero passes, because a quiet hour is real.
2. The move. A price may move at most {{step_limit}} in one run. A bigger move is cut to the limit, and counted as clamped.
3. The city. If more than 1 in 10 of a city's prices are clamped in one run, the city's whole run is held. Its last good prices stay, and the engineer on call is paged.
4. The write. Prices that pass go into the price table, in whole cents.

If no good run comes within six hours, the city falls back to the table. A real surge across a city, such as a festival, clamps many prices too, and is held the same way. The engineer paged checks the views and lets the run through, so the city isn't left on the table when demand is highest.

{{figure: before-publish}}

So on day 42 the zeros pass the first check, and the prices give them away. The Quayside's {{floor_price}} is cut to {{clamped_price}}, clamped. Nearly every price in the city is clamped the same way, so the run is held, the 13:00 prices stay, and someone is paged.

Why not let the model clip its own prices? It could, but the model is retrained every night, and its rules would move with it. A check kept apart changes only when people change it. And a check on inputs catches the faults we thought of, where a check on prices catches any fault that moves them.

This has a cost. A real jump of more than {{step_limit}} takes several runs, so the price lags it, and Step 11 meets that. A held run leaves prices an hour or more old.

A new curve is trained every night. How do we know it's better before it sets a single price?

## Step 9: Judge a new curve on the newest nudges {#new-curve}

Say an engineer adds the market's prices for each room type. On last month's views, the new curve predicts bookings better overall. But it says a price about 13% higher loses 9% of bookings, where the nudges say {{nudge_fall}}.

That curve is too flat. If bookings barely fall as the price rises, a higher price looks almost free. So it would price higher on every night with rooms to spare.

> Think first: A new curve predicts bookings better on last month's views. Is it better for setting prices?

Most of that better prediction is telling busy nights from quiet ones. The fall with price, which sets the price, can still be wrong.

So judge a curve by what the optimizer uses: the fall in bookings between nudge levels, and the chance at each level. We measure both on the newest week's views, which it never trained on. That's a **backtest**: judging a model on recent data it never trained on, before it acts. Ours reads the newest nudges, not a replay of old prices.

The rule: overall, the curve's fall from down 6% to up 6% must lie within the measured fall's 95% margin, and so must its share at each level.

A good total can hide a bad city, so each city's fall is checked too, though not its share at each level. With {{cities}} checked at the usual margin, about two would fail by luck each week, and a good curve would nearly always be stopped. So each city gets a wider margin, set so that a good curve fails somewhere by luck in only about {{city_luck}} of weeks.

{{figure: slices}}

A week gives each nudge level about {{level_bookings}}, so the overall fall is known to about {{all_margin}}. A city gets about a fortieth of that. Its wider margin, {{city_margin}}, catches a curve that is badly flat, not one a few points off. A hotel's margin is {{hotel_margin}}, more than the fall itself, so a hotel is marked undecided, and doesn't block.

The new curve's fall is 9%; the nudges' is {{nudge_fall}}, give or take {{all_margin}}. It fails, and the live curve stays.

Why not replay old prices instead? A replay can't say what a price nobody charged would have done. The nudges speak only to prices within 6% of those charged, and that's where the optimizer moves.

A curve that passes then prices beside the live one for a day, without writing. If more than 1 in 20 hotel-nights would move by more than 10%, a person looks first. A routine refresh goes live this way. A change to the optimizer or the rules goes to a test by city.

That week is kept out of training for this check, so a curve goes live a week behind its newest rows. And a city a few points off shows only later, when the stays come in.

Now the curve passes. A new optimizer, with the rooms rule and the cap, changes what guests pay everywhere. How do we test it on real guests?

## Step 10: Test new prices on whole cities {#city-test}

Give half the guests the new prices, the other half the old design. Two guests look at the Quayside's concert night at the same minute. One sees the table's 168, the other {{cap_price}}.

The first books at 168, and that's one room fewer for the second, who would have paid more. So the old prices take rooms from the new prices' arm, and the new prices look worse than they are.

And the two may be friends comparing screens.

> Think first: Two guests look at the Quayside's concert night at the same minute. Why can't they be in different arms?

The arms share the same rooms. What one arm books, the other can't have. That's **interference**: one arm of a test changing what the other arm gets.

Guests looking at one city share its rooms, so we split by city, not by guest. Hotels are tempting, with more pairs and a sharper answer, but hotels in one city share guests, so a cheaper hotel takes bookings from its pair.

{{figure: two-splits@guests}}

The cities are paired by size and season, and a coin picks which of each pair gets the new prices: {{pairs}}. The other keeps the old design, and nudges run in both.

{{figure: two-splits}}

The test runs {{test_weeks}}. A night is on sale for {{days_on_sale}}, so a night early in the test was mostly sold before the test began. We judge the nights of the last six weeks, which spent the most of their sale under the new prices. We read them once the last one has passed and its stays are known.

The measure is revenue per available room on those nights. For each pair, take each city's change against the same nights last year, and subtract the old design's change from the new one's. Side measures are read weekly: the share of views that book, cancellations, complaints, and how often prices sit at the cap.

The new prices ship when the gap's 95% interval is above zero and no side measure passed its limit. Early reads can stop the test. They can't ship it.

How big a lift can it see? Two matched cities' change over six weeks differs by about {{pair_gap_sd}}. With {{pairs}}, the test sees a lift of {{smallest_lift}} on the judged nights 80 times in 100.

Those nights were on sale under the new prices for only about {{test_share}} of their days. So that's a lift of about {{lift_on_new}} on what was sold at the new prices, if the days sold before the test gained nothing. A region of five pairs needs a lift twice as large, so regions are shown, not judged.

It's a long test with few units, and half the cities keep the old design for ten weeks.

The design is live everywhere. Then, on day 45 at 10:00, the concert is announced, and nothing in it has seen a morning like that.

## Step 11: Catch a change before the forecast does {#first-hours}

Day 45, 10:00. Fans give the Quayside {{burst_views}} in {{burst_hours}}, where the forecast says about one an hour. The hotels nearby rise within the hour, but the market feed, read a few times a day, still shows 150.

With the old forecast and the old market, the hourly runs keep the price near 140. By 13:00, when the feed shows 290, {{burst_sold}} are booked, nearly all near 140.

> Think first: The concert is announced at 10:00. What can tell us within minutes, long before any stay?

The nightly forecast is far too slow: by morning those rooms are sold. The stays answer comes on the night. So watch what needs no stay answer.

A monitor compares each hotel-night's views in the last hour with its forecast. When they reach 3 times the forecast and at least {{alarm_views}}, it raises an alarm for that night. The night is then priced again every 10 minutes while the alarm lasts, and each run still keeps the {{step_limit}} limit and the cap.

The alarm also refreshes two inputs. For the next day, the forecast takes the pace it sees, then eases back to its own. And the pricing job asks the feed for a fresh read of that city's market, so the curve stops reading the morning's 150.

{{figure: pace@views}}

Why the bar of at least {{alarm_views}}? Without it, a night that expects about one view an hour sees four by luck quite often. Across every hotel-night, that's about {{lax_alarms}}. With the bar, even if every hotel-night expected {{busy_hour}} an hour, as the concert night does after the news, chance alone would set off about {{busy_false}}.

Why keep the limit, when views jump? A broken view counter could then move prices as freely as a real crowd, and only the cap would stand.

On day 45, views pass {{alarm_views}} by 10:15. With the pace and the fresh market, the optimizer's answer is above the cap. So the price climbs {{step_limit}} a run, every 10 minutes, and reaches the cap half an hour later.

In those {{burst_hours}}, only about {{alarm_at_table}} go at 140 instead of {{burst_sold}}, and most of the morning's other bookings pay {{cap_price}}.

{{figure: pace}}

Guests acting in a way the curve has not seen is **drift**. Views are the fastest sign of it. Each hour the monitor also watches three slower ones, and each goes to someone:

- how many prices sit at the cap or the floor, which goes to the revenue team
- how old the market feed is, which pages the engineer on call
- the curve's chance against bookings, which answer within half an hour, and start an early correction

The alarm has a cost. A guest who saw 140 at 10:05 sees {{cap_price}} by 11:00, though the quote they hold keeps 140 for {{hold_minutes}}. A burst of false views, from a crawler, raises prices for a while, within the cap. And the bar misses small events: a quiet night that jumps tenfold, to a dozen views an hour, never alarms, and waits for the nightly forecast.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. First, the Quayside's price for the concert night, on day 40, at 11:00.

{{figure: flow-price}}

Then Nadia, a fan who wants the concert night, books it.

{{figure: flow-book}}

Then her view teaches the next curve.

{{figure: flow-learn}}

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on the data the prices leave behind, not on the model. Prices set by people tangle with demand, rooms run out, and a wrong price reaches every guest at once. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: what's priced, what counts as success, what we see after a price |
| 9 | Steps 1 to 3: the table, a row for every view, random nudges |
| 10 | Steps 4 to 6: the curve, the rooms left, a true chance |
| 9 | Steps 7 and 8: the cap, and checks before a price is written |
| 11 | Steps 9 to 11: judging a curve, a test by city, the first hours of a change |

Say early that the table's logs read the price backwards, even if you only fix it with nudges a few minutes later.

Expect pushes on prices that chase a rival's, on what the nudges cost, on rooms that come back, and on a night like no other. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with the hotel's own table, and let one concert night break each design in turn.

1. Nothing learned yet: the hotel's table, judged by revenue per available room.
2. No record of what guests saw: a row for every view, with two answers.
3. Logs that read the price backwards: random nudges every guest shares.
4. Too few views for one night: one pooled curve, forced to fall as the price rises.
5. The best price per view sells out early: price against the stays still needed.
6. A chance that runs high where the table never priced: a correction by price band.
7. A price no guest should pay: a cap set by people, apart from the curve.
8. A broken input inside the limits: checks before any price is written.
9. A new curve that predicts better and prices worse: judge it on the newest nudges.
10. Two arms that share rooms: a test by pairs of cities.
11. A morning no forecast saw: an alarm on views, within the limits.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### Prices across the street {#market-prices}

The market feed is hours old, and sometimes missing. Its age is an input to the curve, and missing is marked, never read as zero.

The market is context for the curve, never a target. Suppose two hotels each follow the other. One rises, so the other rises, and around it goes.

{{figure: chase}}

The limits bound the chase. Each run moves a price at most {{step_limit}}, the cap stops the climb, and the floor stops a race down.

### What the nudges cost {#nudge-cost}

Suppose every down-nudged room were sold cheap, and nothing came back for it. Averaged over the five levels, that's about {{nudge_cost_bound}} of revenue. It leaves out the bookings the up nudges lose.

It's far less in practice. The up nudges earn more on the rooms they sell, which nearly makes up for the bookings they lose, and the hourly run makes up for a cheap block.

Near the cap only three nudges are allowed, so a draw there has a chance of one in three, not one in five. A sum over views, such as the fall between levels, weighs each view by one over its draw's chance: three near the cap, five elsewhere. Otherwise the nights near the cap count too much.

Why not a bandit, a learner that shifts toward the prices that pay as it sells? The nudges already explore the way a bandit would: at random, logged, and the same for every guest. A policy learned end to end, by reinforcement learning, would still need the rooms left, the cap, the step limit and the checks. And it's far harder to explain to the revenue team.

### Rooms that come back, and selling a few more {#rooms-come-back}

A cancellation returns the room. That's why the stays still needed count the bookings expected to cancel.

A late cancellation, or a guest who never arrives, leaves a room empty that the night can't resell. Hotels answer by selling a few more rooms than exist, which is called overbooking. The cost of being wrong is moving a guest to another hotel, and paying for it. How many extra to sell weighs the chance of a no-show against that cost, and the revenue team sets it.

### Stays that haven't happened yet {#stays-not-in}

A booking for a night still ahead is neither stayed nor cancelled. So the stay chance trains only on nights that have passed.

It's tempting to call such a booking "not cancelled so far", and count it as a stay. That makes recent bookings look loyal, because their cancellations haven't arrived yet.

### Reading a price in a search {#serving}

The price table sits in a cache, a fast store kept in memory, read in a few milliseconds. Pricing {{hotel_nights}} each hour is a few minutes on one machine.

{{figure: serve}}

If the pricing job is down, the last good prices stay for six hours, then the table takes over. Quotes live in their own store, with their cents, so a search never has to work a price out again.

### A new hotel, or a night like no other {#new-hotel}

A new hotel starts on its table, with nudges. The curve pools it with hotels like it, by city, size and season.

A night unlike any in training stays near its planned price at first. The step limit and the alarm move it only as guests show up.

### Two nights, and other rooms {#two-nights}

A stay over the concert night is priced night by night, so the Friday before can rise too. A guest who books two nights is a view for each.

Other room types keep the gap the hotel set from the standard room.

### Trust that takes a year to show {#slow-trust}

Return visits and complaints are watched every month, by how far a price sat above its reference. They can't be read as cause: concert guests rarely return anyway.

So the revenue team reviews the cap each season, with these numbers and with the money the cap cost.
