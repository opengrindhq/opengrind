## The question {#question}

Build a forecasting system that predicts how many units of each product a retailer will sell in each store over the next few weeks, so warehouses can stock the right amount. Forecasts feed purchasing, and both shortages and excess stock cost money. I'd like to hear how you frame the problem and the time horizon, which history and calendar signals you would use, how you would validate a forecast over time rather than at random, how forecasts are published each week, and how you track accuracy after they are used.

{{figure: question}}

We'll follow one shelf. Larkmoor is a chain of {{stores}}, supplied from {{warehouses}}. Tomas is a planner at its North warehouse. Every Monday morning, once the weekend's sales are in, he orders from suppliers.

On Monday 1 June he orders for the week of 15 June. One line of that order is 5 kg bags of charcoal for the Riverside store. That week ends in a holiday weekend, 20 and 21 June, and the chain plans a discount on charcoal.

Keep one thing in mind: last year, the same week sold 30 bags, and the shelf was empty from Saturday morning. Nobody counted the people who came on Saturday and left with nothing. Step 2 starts there. Last year's holiday came two weeks later, and step 11 comes back to that week.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What is decided from the forecast? | Supplier orders for each warehouse, placed every Monday once the sales feed closes. Each store draws its stock from the warehouse, day by day, by its own forecast. |
| How far ahead, and how long does an order take? | Each forecast reaches {{horizon_weeks}} ahead, so suppliers can plan. An order takes {{order_lead_weeks}} to arrive, so only the week after next is ordered. |
| What does a mistake cost? | A missing unit costs about {{shortage_cost}}: the lost margin and an annoyed buyer. A spare unit costs about {{excess_cost}}, to hold it and clear it later. |
| What do we know about the future? | The promotion plan, the price plan and the holiday calendar. Plans change after they are written, and the plan tool logs each change with its time. |
| Do we know when a shelf was empty? | Yes. A stock log gives, for each product in each store, the hours it had stock each day. |
| How many products and stores? | {{products}} and {{stores}}. A store carries about {{range_pct}} of the range. |
| How fast must the forecasts be out? | Within {{publish_window_hours}} of the sales feed closing on Monday. |
| Are there new products? | About {{new_products_per_week}}, each with a list of launch stores and no sales yet. |

We'll call one product in one store a shelf. Riverside's charcoal is one shelf, and there are {{series}} of them.

So every Monday we forecast every shelf, for each of the next weeks. We give the number to stock, not only the average week, and each warehouse gets totals it can order from. We learn from what really sold, and we can show whether a new forecast stocks better than the old one.

What does doing well mean? Being close on average isn't it. A forecast can be close on average and short every busy week. We count money: what empty shelves lose, plus what spare stock costs, as {{fig:goal}} shows.

{{figure: goal@online}}

Two promises sit beside that. The forecasts are out by noon on Monday, even when part of the feed is late. And every published number can be traced to the model, the data and the plan it came from.

We leave out the ordering tool itself, with its pack sizes and supplier rules: it reads our table. We read the price and promotion plans, but don't make them. Moving stock from the warehouse to each store, day by day, is someone else's too.

## The numbers that matter {#numbers}

Five numbers shape this design.

**{{target_level}} of weeks.** A missing unit costs three times a spare one. So stock covers three weeks in four, not the average week.

**{{order_lead_weeks}} for an order.** Monday's order stocks the week after next. That week is the one each forecast is judged on.

**{{sparse_series}} sell a unit now and then.** Most shelves have too little history for a model of their own, as {{fig:shelves}} shows. One model learns from all of them.

{{figure: shelves}}

**{{forecast_wall_s}} to score every shelf.** The model is the quick part. The window is spent building its inputs.

**{{history_weeks}} of history.** Each holiday appears in it only twice, so holiday weeks can't be judged on history alone.

{{all-numbers}}

## Step 1: Copy the same week last year {#last-year}

It's Monday 1 June. Tomas needs a number for every shelf, for each of the next {{horizon_weeks}}, within {{publish_window_hours}}. Nothing has been trained, and nobody has decided what a week's demand even is.

> Think first: It's Monday and nothing is trained. What can forecast every shelf by noon?

Start with an answer that needs no training. For each shelf and each week ahead, take what the same week sold last year.

A weekly job does it: a program that runs on a schedule, here every Monday. It reads the sales history, and writes one row for every shelf and week ahead into a forecast table. Each row is found by its key: the shelf, the week, and the Monday it was made. Tomas's ordering tool reads the table.

Why last year? Retail sales follow the calendar. Charcoal rises in summer, school bags in August, and the same thing happens each year. That's **seasonality**: sales that rise and fall with the calendar, the same way each year.

{{figure: last-june@weeks}}

So the forecast for the week of 15 June is the week from 16 June last year, as {{fig:last-june}} shows. It sold {{baseline_bags}}, and Tomas's order stocks that.

{{figure: last-june}}

This is the baseline. Every model we build later has to beat it, and it's the answer we fall back on when something upstream fails.

The average of the last four weeks would work too. It follows this year's level, but misses the rise of summer. A mix of the two is a fine baseline as well.

The copy knows only last year. A holiday that moved, a discount, a new product or a store that changed are all invisible to it.

And thirty bags is what last year's shelf sold. Is it what people wanted?

## Step 2: Count what people wanted, not what sold {#empty-shelf}

Last year's same week sold 30 bags, and the shelf was empty from Saturday morning. Copy 30, and the shelf empties again. It sells 30 again, and next year copies 30 again.

> Think first: Last June's shelf sold 30 and was empty from Saturday. What was that week's demand?

The till only records what it could sell. When a shelf runs empty, sales stop, but people still come. That's **censored demand**: sales cut short by an empty shelf, so they show less than people wanted.

{{figure: empty-weekend@sold}}

We know when a shelf was empty, from the stock log. So what do we learn from?

| Option | Verdict |
|---|---|
| Sales as they are | Breaks: an empty shelf reads as nobody wanting charcoal, the forecast falls, and the shelf empties sooner |
| Leave out every week that ran empty | Breaks: it drops the best sellers' busiest weeks, and keeps only weeks the old stock was enough for |
| Scale up by the days in stock, with a cap, and mark the week | Our pick |
| Treat a cut-short week as a floor in the loss | Works at a cost: more honest, since the model is never charged for going above a floor, but every model and test must handle two kinds of label |

Join each week's sales to the stock log. If the shelf had stock all week, sales are demand. If it ran empty, sales are a floor.

For a cut-short week, we scale the sales up. We divide them by the share of a usual week's sales that fall in the days the shelf had stock. The week is marked as cut short, so later steps can tell.

At Riverside, Saturday and Sunday usually carry {{weekend_pct}} of a week's charcoal. Last June's shelf had stock for the days that carry the rest, and sold 30 bags in them. So the week's demand was about {{june_label}}, as {{fig:empty-weekend}} shows.

{{figure: empty-weekend}}

The scale-up has a cap. A week that lost more than half of a usual week's sales is left out of training, since its label would be mostly guess.

This number, sales or scaled sales, is the label: the answer each past week gives a model to learn from, and every test is scored against it. The baseline now copies the label, so it says {{june_label}}.

It isn't perfect. The scale-up and the cap both assume the empty days were usual days. If they were busier, as on a holiday weekend, the label is still too low, and a week the cap should drop is kept. Nothing in our data says so.

And the cap still drops the very busiest weeks, the ones empty for most of their sales. Step 11 comes back to both.

{{june_label}} is a fair guess at the average for that week. Should Tomas stock exactly that?

## Step 3: Stock for three weeks in four {#three-in-four}

Stock exactly {{june_label}}, and in about half of such weeks, demand is higher and the shelf runs short. Each missing bag costs {{shortage_cost}}. Each spare one costs {{excess_cost}}.

> Think first: A missing bag costs three times a spare one. How many bags should the shelf get?

Think about the bags one at a time. Say we've stocked 50, and we're deciding on the 51st.

If it sells, it saves a missing bag, {{shortage_cost}}. If it doesn't, it's a spare bag, {{excess_cost}}. So it's worth stocking while the chance it sells is more than one in four.

The chance that bag sells is the chance demand reaches it. That falls as we add bags. So we keep adding until demand stays under the stock in three weeks of four: {{target_level}} of them.

That level has a name, a **quantile**: the level a value stays under in a given share of cases. Ours is the {{target_level}} quantile of the week's demand.

{{figure: twenty-weeks@sorted}}

Here's how to find it for Riverside's charcoal. Look back over twenty weeks where we have both the copied week's number and the label, and sort them by how far demand beat the copy.

Demand beat the copy in ten of them, and beat it by more than {{quarter_miss_bags}} in five. So the copy plus {{quarter_miss_bags}} covers fifteen weeks of twenty, as {{fig:twenty-weeks}} shows. For the week of 15 June, that's {{stock_bags}}.

{{figure: twenty-weeks}}

Twenty weeks of one shelf only shows the idea. A week or two of noise would move it a lot. The real level comes from a model trained over every shelf, in step 5.

So the table now holds two numbers for each shelf and week. The middle is the average week's demand. The level is what to stock.

The level isn't the order. The ordering tool takes off the stock on hand and what's already on its way. We give it the level.

We keep the middle for a reason. Averages add up, so totals are made from middles, as step 6 will need. Levels don't add up.

Why not stock enough that it never runs out? That stocks for the record week, and pays for spare bags every other week.

This comes with a price. A model that predicts a level needs a loss that charges a miss below three times a miss above. And the two costs are estimates. When one changes, every level moves, so the business owns them, not the model.

The level comes from past weeks. But the week of 15 June holds a holiday weekend and a discount that no past copy knows about.

## Step 4: Keep the plan as it stood on Monday {#as-planned}

The copied week can't see the holiday weekend, or the 25% off planned for the week of 15 June. A model can read the plan. But last year's plans changed after they were made, and that trips up a model trained the obvious way.

> Think first: Training on last year's holiday week: which discount does its row carry?

The promotion plan, the price plan and the holiday calendar are known before the week. They're the inputs the copied week can't see.

Last year's holiday came two weeks later than this year's, and its week began on 30 June. On its forecast Monday, 16 June, the plan said 20% off. On Wednesday 25 June it was deepened to 30%, as {{fig:plan-versions}} shows.

{{figure: plan-versions@versions}}

Train on the 30% that ran, and the model learns that 20% weeks are the quiet ones, since busy ones got deepened. Then on every Monday that still says 20%, it forecasts too low.

The plan tables can't help either. They hold today's version, so the 20% is gone.

That mistake has a name, **leakage**: training on facts the model won't have when it is used. Nothing fails. The model just looks better in tests than it is on a real Monday.

So each Monday's run saves every input it used, the plan included. It saves one row per shelf, week ahead and Monday, under a forecast id. When the week's label arrives, it's joined to that saved row by the id.

{{figure: plan-versions}}

So training sees what the Monday saw: 20%. A late change to the plan shows up in what sold, not in the row.

That's a lot of rows: {{forecast_rows}} every Monday, and {{saved_rows_year}} a year. We keep the inputs themselves, not every feature worked out from them.

And a new input has no saved history. Either we save it for months before a model can learn from it, or we rebuild it from old plans, where one wrong date leaks the future.

On the very first Monday, nothing has been saved yet. So the first model trains on rebuilt rows: past Mondays' inputs, with each plan read from the plan tool's change log as it stood that day. Rebuilt rows are marked, since one wrong date leaks the future. The first backtests lean on them, and stay weaker until a year of saved Mondays exists.

Now we have honest rows for {{series}}. Most of them sell almost nothing. What learns from those?

## Step 5: Train one model for every shelf {#one-model}

{{sparse_series}} sell a unit now and then. Riverside's cast-iron pan sold 0, 1, 0, 0, 2, 0, 0 and 1 in eight weeks. A model of its own would have nothing to learn from.

> Think first: Most shelves sell a unit now and then. One model each, or one for all?

Fitting a model for each shelf would take {{per_series_wall_h}} on the job's machines. That's a price, not a wall: the fits could run during the week. What breaks it is the data. No fit learns a holiday from four sales of a pan.

So train one model on every shelf at once. That's a **global model**: one model trained on every shelf at once, so thin shelves learn from busy ones.

{{figure: pooled@rows}}

Each training row is one shelf, one Monday and one week ahead, with its saved inputs:

- recent weeks' labels, and the same week last year
- the product's category, price and brand, and the store
- weeks to the next holiday, and how many weeks ahead
- the planned discount, and discounts on similar products in the store

The pan learns from every pan. Charcoal learns from every barbecue product in every holiday week. And a discount on one brand of charcoal, which takes sales from another, shows up in the second one's inputs.

The model is boosted trees: many small decision trees whose answers add up, each one added to fix the mistakes of those before. They're quick to train, they handle a mix of numbers and categories, and they're easy to check.

It gives three numbers for each row. The middle is trained for the average, with a loss made for counts. The level to stock is trained with the lopsided loss of step 3. A high level, the one demand stays under nineteen weeks in twenty, charges a miss below more heavily still, and warns Tomas of a risky week.

{{figure: pooled}}

For Riverside's charcoal, the week of 15 June, the model reads the holiday weekend and the 25% off. It gives a middle of {{store_middle}}, a level of {{store_level}} and a high of 92. The copied week gave {{stock_bags}}.

Training on every saved row would mean {{train_rows}}, and most of them are zeros from thin shelves. So the trainer keeps every holiday week and every week that sold, and a random share of the zero weeks. Each kept zero counts at its weight, the number of zeros it stands for, so the averages stay right.

A deep network over every shelf's history can work too. It's slower to train and harder to explain, so it has to beat the trees in the same test first.

The cost: trees can't go beyond what they've seen. A discount deeper than any before gets the answer of the deepest one. And one model serves every shelf, so a bad model hurts all of them at once.

Tomas orders for the North warehouse, not for Riverside. How does he get a total?

## Step 6: Forecast the warehouse total on its own {#warehouse}

The North warehouse serves {{stores_per_warehouse}}. Say each store's charcoal forecast is the same as Riverside's. Adding their levels gives {{levels_added}}: stock for a week where every store runs high at once.

> Think first: Can Tomas add up his stores' levels to get the warehouse's order?

A store runs high one week and low the next. Across the warehouse's stores, the highs and lows partly cancel. So the total is steadier than any one store.

Middles are averages, and averages add up. The {{stores_per_warehouse}} add up to {{middles_added}}. Levels don't add up.

Each store's level sits {{level_gap}} above its middle. Independent swings partly cancel, so the spread of a total grows with the square root of the number of stores, not with the number. If stores rose and fell independently, the warehouse's level would be about {{warehouse_level}}, as {{fig:forty-stores}} shows.

{{figure: forty-stores@added}}

They don't quite move independently: a holiday lifts every store at once. So the real level falls somewhere between the two.

Adding the middles instead won't do either. A middle runs short half the time, at the warehouse too.

So the warehouse gets its own forecast. It's the same model, with rows for each warehouse, and it learns how much its stores move together. Tomas orders at the warehouse's own level.

{{figure: forty-stores}}

Then the two tables must agree. The warehouse holds the stock, and tops each store up day by day, by that store's own forecast. If the stores' middles added up to more than the warehouse's, it would run out before they did.

So the stores' middles are scaled, all by the same share, so they add up to the warehouse's middle. That's **reconciliation**: adjusting store and warehouse forecasts so they add up.

Each store keeps its own gap above its middle. Riverside may draw up to its level in a busy week, but not every store does in the same week. The warehouse's level is what they draw together, three weeks in four.

It adds {{warehouse_rows}} to forecast and check each Monday, beside the stores' {{forecast_rows}}. And when the store and warehouse forecasts disagree, somebody has to decide which one the scaling follows. We follow the warehouse, since its total has more sales behind it.

We have a model and totals. Is the model better than the copied week, and how would we know?

## Step 7: Test by moving the Monday forward {#roll-monday}

The usual test splits rows at random: most to train on, the rest to test. Do that, and the row forecast on Monday 23 June 2025 lands in training. Its "sales last week" is the week of 16 June, which is the answer to a row in the test.

> Think first: Which weeks may the model train on, when it is scored on a week last June?

The model has seen the answer. It scores well in the test, and worse on every real Monday.

{{figure: mondays@random}}

So test the way the model is used: from a Monday, forward. That's **backtesting**: testing a forecaster from past dates, using only what was known on each.

Pick {{backtest_mondays}}, spread over the last year. For each one, train only on weeks whose labels were final before it. Then forecast the next {{horizon_weeks}}, and score each forecast against its label. In the first year, those Mondays replay the rebuilt rows of step 4.

{{figure: mondays}}

The score is the money. Shortage costs {{shortage_cost}} a unit, excess {{excess_cost}}, at the level we would stock. Each week ahead is scored apart, since the week after next is the one Tomas orders for.

A new model passes the gate when it costs less than the live model, and less than the copied week, on at least 11 of the Mondays.

We also look by kind of shelf: category, region, new products, holiday weeks. With so many kinds, a few lose by chance, so we don't ask for a win on all of them. A kind that loses on most Mondays holds the model back.

Why count Mondays, not rows? There are millions of rows, but the rows of one Monday rise and fall together. So we have only {{backtest_mondays}} tries, and not quite independent ones, since their training weeks overlap.

A model no better than the old one would win at least 11 of 12 by luck about {{luck_pct}} of the time. So that counts. One that wins 7 hasn't shown anything.

A holiday falls in the weeks of a couple of those Mondays at most. So holiday weeks get their own look, in the next step.

The earliest Mondays train on a year with no year before it. Their same-week-last-year input is marked missing, which hurts every candidate alike.

It costs twelve trainings for every candidate. And the test can only replay the stock the old forecasts chose. What a better forecast would have sold on a fuller shelf isn't in it.

The model costs less than the copied week. But does its level really cover three weeks in four?

## Step 8: Check the level covers three weeks in four {#covered}

In the backtest, the level covered demand in 76% of usual weeks. In holiday weeks with a discount, it covered only 61%. A level we read as "three weeks in four" is wrong exactly where it matters.

> Think first: The model says this is the level for three weeks in four. How do we check that it is?

It was trained for that level, but on all weeks together. Holiday weeks are few, so the loss barely noticed them.

A level is a promise about how often it covers demand. So we check that promise for each kind of week. That's **calibration**: checking that a level covers demand as often as it says it will.

We check it by slice: a kind of shelf or week, such as holiday weeks with a discount. For every slice, count the weeks where demand stayed under the level, as {{fig:covered-weeks}} shows. A cut-short week whose floor is already above the level counts as a miss. Any other cut-short week is judged by its scaled label.

{{figure: covered-weeks@before}}

Checking the middle's error instead wouldn't catch this. A middle can be close on average while the level misses every busy week.

Where a slice is off, we fit a correction on the latest backtest weeks. It's the factor that would have covered three in four of that slice's weeks. For holiday weeks with a discount, the level is multiplied by {{slice_factor}}.

That lifts the charcoal's level by more than its whole usual gap above the middle. Holiday weeks swing more than the model thought, and the factor comes from what those weeks really did. The high is lifted by the same factor.

{{figure: covered-weeks}}

Riverside's charcoal, the week of 15 June, is a holiday week with a discount. Its level of {{store_level}} becomes {{corrected_level}}, and that's what the shelf gets.

The week passes. It sells 81, never runs empty, and has 9 left on Sunday night. The uncorrected level would have run empty on the holiday Sunday.

The correction applies to the warehouse's level too, since its holiday weeks fall short as well. So the run corrects every level first, then reconciles the middles.

The same count runs every week on the live forecasts, as each week's labels arrive. But one week of a slice is one draw, not millions: weather or a holiday moves every shelf in it together. So the check reads weeks, not rows, over a trailing window. A sharp drop raises an alarm within a week or two.

A slow slide of {{drift_points}} takes about {{drift_weeks}} to stand out from luck. Refitting the correction weekly catches that, and the model itself is retrained each month.

The holiday slice is the weak spot. It gets labels only a few times a year, all from the same few weekends, so its correction is uncertain. We check it by leaving one holiday out: fit the factor on the others, and count how often it covers the one left out. Planners see holiday weeks flagged.

Those weeks' labels were also scaled with a usual weekend, so the factor is likely still too small. Step 11 comes back to that. And the check waits a week for each label, and longer for weeks far ahead.

The forecasts are good. Now, every Monday, they must reach Tomas's tool for {{series}} by noon.

## Step 9: Publish every shelf by Monday noon {#monday-run}

The sales feed closes at six on Monday morning. Tomas orders after lunch. In between, {{forecast_rows}} must be built, scored, corrected and published.

> Think first: Every shelf, every week ahead, by noon. What takes the time?

Nobody waits on one forecast. Every number is needed every Monday, so a service that answers requests would only add waiting.

So the weekly job does it all at once. That's **batch prediction**: scoring everything on a schedule and storing the answers, rather than on request.

{{figure: monday-morning}}

The run goes in order, as {{fig:monday-morning}} shows:

1. Read the week's sales, stock hours and plans.
2. Build each row's inputs, and save them under the forecast id.
3. Score every row.
4. Apply the corrections, then the warehouse totals.
5. Write a new table for that Monday, and mark it finished.

Tomas's tool reads only a finished table, so he never sees half a run.

Scoring every row takes {{forecast_wall_s}} on {{batch_cores}}. Building the inputs is far bigger work: a week of sales, joined to the stock log and the plans, for every shelf. The job times each stage every Monday, and building the inputs is the one we watch and speed up.

If a store's sales are late, its shelves are published from the copied week plus its usual miss, as in step 3, and flagged. A run that fails leaves last week's table in place, flagged too. Tomas sees the flag beside each such shelf.

Each Monday's table and saved rows are kept for {{history_weeks}}, for training and checks. A flagged fallback is worse than the model, so it has to stay rare, and somebody is told when it isn't.

A new model passed the backtest, and its levels cover three weeks in four. Does it make Tomas's stores lose less?

## Step 10: Test it on whole warehouses {#store-test}

The backtest replays the stock the old forecasts chose. Only a live test shows what a new forecast saves. But the stores of one warehouse share its stock. If half of them order more, the others can get less.

> Think first: The new model wins the backtest. What would you split to test it live, and for how long?

Splitting stores at random fails for that reason. Test and control stores draw on one warehouse's stock, so each changes what the other gets.

So the split is by warehouse, and each warehouse orders from one forecast. That's the **randomization unit**: the thing a live test splits at random, here a whole warehouse.

{{figure: paired-warehouses@stores}}

First, the new model runs in the shadow for two Mondays. It publishes beside the live one, and nobody orders from it. We compare the two orders shelf by shelf, and look hard at any that swing.

Then warehouses are paired by size and region, and one of each pair switches, chosen at random, as {{fig:paired-warehouses}} shows. Each switched warehouse's shortage plus excess is compared with its pair's. Guardrails, such as empty shelves on discounted products, stop the test early.

{{figure: paired-warehouses}}

How long? The test runs {{test_weeks}}. But an order takes {{order_lead_weeks}} to arrive, so the last orders land {{observe_weeks}} after the start. Two weeks would show almost nothing, since the test's first orders haven't reached a shelf yet.

Is that enough? {{pairs}} is few. A warehouse's weekly cost moves by about {{warehouse_week_sd_pct}} on its own. Comparing each switched warehouse with its pair over {{test_weeks}}, the test can see a difference of about {{min_effect_pct}}, four times in five.

A new design is worth rolling out for a gain of a few percent, so that's about the right size. But one warehouse's weeks share holidays and carried-over orders, so they aren't independent. We read each pair's difference over the whole run, against a before period, and {{min_effect_pct}} is a floor, not a promise.

A smaller gain needs a longer test. And a routine retrain, with the same inputs and costs, needs no live test at all: only the backtest and the shadow.

With the shadow Mondays, a new design takes about {{rollout_weeks}}, and a few days for the last labels, before it reaches everyone. Some warehouses run the worse forecast all that time.

Both tests learn from labels. And in the weeks a shelf runs empty, the label is still our scaled guess.

## Step 11: Stock a few shelves extra, at random {#extra-stock}

At the level we stock, about {{miss_pct}} of shelf-weeks still run empty, more in holiday weeks. And they're the busiest ones. Last year's holiday week sold {{holiday_sold}} by Friday night, then was empty all weekend.

> Think first: The shelves that run empty are the busy ones, and their labels are guesses. How would we learn what they could have sold?

Scaled with a usual weekend, that week's label is {{holiday_label_usual}}. The stock log says when the shelf emptied. Nothing says how much more a holiday weekend would have sold.

{{figure: extra-shelves@level}}

More history won't help. It holds more busy weeks stocked at our own level, and every one that ran empty is still a guess.

| Option | Verdict |
|---|---|
| Trust the scale-up rule | Breaks: it assumes the empty days were usual days, and on a holiday weekend they weren't |
| Give extra stock to the shelves most likely to run out | Breaks: we learn about those shelves only, and can't say what share of shelves they stand for |
| Stock every shelf high for a while | Works at a cost: it shows demand, but pays for spare stock everywhere |
| A few random shelves, a little extra, with the chance saved | Our pick |

So keep some shelves from running empty, on purpose. Each week, a random {{random_pct}} of shelves get {{extra_pct}} more than their level. The job saves that chance with the row.

That's **exploration**: acting differently on a random few, on purpose, to learn what our usual choice hides.

{{figure: extra-shelves}}

Those shelves run out far less often, so most of their sales are demand, as {{fig:extra-shelves}} shows. Not all: in a holiday week, {{extra_pct}} more still leaves some empty. Those few are scaled up like any cut-short week, and counted apart, so we know how much is still a guess.

They test the scale-up rule against the truth, kind of week by kind of week. And they give the model a few rows above the level we usually stock.

Each one counts at its weight, {{random_weight}} for every one, since it was drawn with that chance. The draw must be by chance, and logged. Choosing the shelves we think will sell would teach us only about those.

Is it enough? That's {{random_shelves}}, pooled over products. Each kind of week gets thousands of shelves that kept stock all week.

After this year's holiday, the extra-stock shelves that kept stock to Sunday show that a holiday weekend carries {{holiday_weekend_pct}} of the week's charcoal, not {{weekend_pct}}. The busiest of them still emptied, so if anything that share is a little low.

So last year's holiday week is relabelled: about {{holiday_label_true}}, not {{holiday_label_usual}}. Next year's holiday forecast learns from the higher number, and the holiday correction of step 8 is refitted on it.

The extra stock is {{extra_stock_pct}} of all stock. That's a price, paid on purpose, against short shelves every holiday. And what the draw never reaches, such as a product on one shelf in one store, stays a guess.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. First, the Monday run of 1 June, from the feed to Tomas's order.

{{figure: flow-publish}}

Then the week of 15 June comes back, and teaches the next model.

{{figure: flow-learn}}

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on the label, the level and the test, not on the model. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: what is ordered, how far ahead, what each mistake costs |
| 10 | Steps 1 to 3: the copied week, the empty shelf, the level to stock |
| 10 | Steps 4 to 6: the plan as of Monday, one model, the warehouse total |
| 10 | Steps 7 to 9: testing forward, coverage by kind of week, the Monday run |
| 9 | Steps 10 and 11: the live test, and the shelves we stock extra |

Say early that sales aren't demand when a shelf runs empty, even if you only fix it fully at the end.

Expect a push on a new product, a late feed, a heatwave nobody planned, or costs that change. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started by copying last year, and let one shelf of charcoal break each design in turn.

1. Nothing trained: copy the same week last year.
2. An empty weekend: scale sales up by the days in stock, and mark the week.
3. Costs that differ: stock the level demand stays under three weeks in four.
4. Plans that change: save every input as it stood on Monday.
5. Shelves that barely sell: one model for every shelf.
6. A warehouse order: forecast its total on its own, and make the stores agree.
7. A random split that sees the answer: test from past Mondays, forward.
8. A level that misses holiday weeks: count coverage by kind of week, and correct it.
9. A deadline at noon: one weekly run, published whole.
10. Stores that share stock: test on whole warehouses, paired.
11. Labels that are guesses: stock a few random shelves extra.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### A product with no past {#new-products}

Each week brings {{new_series_per_week}} with no sales at all.

{{figure: launch}}

The model already reads the category, price, brand and launch stores. So a new grill pan borrows from grill pans launched before it, at that price, in stores like these.

Its recent-sales inputs are marked missing, not zero. Zero would say "nobody wanted it". Weeks since launch is an input too, so the model learns how launches rise.

Its spread starts wider, so its level is higher than its middle suggests. New products are their own slice in every check, so a model that does badly on launches can't hide in the total.

### When the Monday feed is late {#late-feed}

Step 9 publishes a late store's shelves from the copied week, flagged. Tomas sees the flag beside each one, and can order from it or wait.

If that store's feed lands at ten, the job scores its shelves again. It writes a new version of the table, with those rows replaced, and the tool shows the newer one.

Every table carries its Monday. So an old table never looks fresh, even when a run fails and last week's stays in place.

Either case raises an alarm to a person. And the share of shelves published from a fallback is counted every week, so a slow decline gets noticed.

### A week nobody planned for {#hot-week}

A heatwave arrives on Tuesday. By Wednesday, charcoal sells at twice its forecast in the whole region.

{{figure: heatwave}}

The weekly label won't arrive until next Monday. But daily sales can be compared with the week's forecast, split by each day's usual share. By region and category, a gap that size raises an alarm days before the label.

A planner may raise an order by hand. That change is saved apart from the forecast, with a reason, so we can tell later who was right.

And the week is marked as one-off. Otherwise next year's copy, and the model's same-week-last-year input, would expect another heatwave.

### When a missing unit costs more {#costs-move}

The two costs differ by category, and change with suppliers. Fresh food that spoils has a dearer spare unit. A product with a loyal buyer has a dearer missing one.

When the costs move, the level moves with them. If a missing unit costs four times a spare one, the level covers four weeks in five.

So we train the model for a few levels, and each category picks the one its costs call for. The label doesn't change, and nor does the model's training. The business owns the costs.

### What the backtest scores {#measures}

{{figure: goal}}

The backtest's cost at the level is a known loss. A missing unit costs {{shortage_cost}} and a spare one {{excess_cost}}. That's the **pinball loss**: a loss that charges a miss below a level more than a miss above it. We weigh it by sales, so a busy shelf counts for more than a pan.

Percentage error, the usual first choice, fails here. On a shelf that sells zero, any forecast is an infinite percentage off.

Beside the cost, we read three more. Bias by category, so a model that is always low somewhere gets caught. Coverage by slice, as in step 8. And everything by weeks ahead, since far weeks are always worse.

None of them can show what a fuller shelf would have sold. Only the extra-stock shelves of step 11 do.

### When labels arrive and how often to retrain {#retrain}

A row for three weeks ahead is forecast on a Monday. Its week ends about three weeks later, and its label is final once late store feeds are in, a few days after that.

So each week ahead joins training once its label is final. Training never waits for the slowest week ahead.

The saved and rebuilt rows add up to {{train_rows}}. The trainer keeps every holiday week and every week that sold, and a random share of the zero weeks, each counted at its weight.

We retrain monthly, and refit the correction weekly. The correction catches most of the drift between retrains, for little cost. A retrain passes the backtest and the shadow. Only a new design, such as a new input or a new loss, needs the warehouse test.
