## The question {#question}

Design the list of events an app shows each person in a city: concerts, meetups, matches and classes. It should suggest what they can get to and would go to. Events are gone within two weeks, and many people have little history.

{{figure: question}}

We'll follow one person through one week.

Ayla moved to Port Arlen three weeks ago. She lives in Saltmarsh, has no car and takes the tram. At signup she picked indie music and board games. She has been to one event through the app, a board-game night on her street.

On Monday at 10:00 the Tallow Birds, an indie band that has never played the city, list a gig at the Granary. It's on Saturday at 20:00, with 300 seats. On Tuesday at 12:30 Rafe buys a ticket. He's her colleague, a friend she has linked in the app, and he shares his plans.

Ayla opens the app on the tram home on Tuesday at 19:05. By then 180 seats are left. We'll build her 19:05 list with each design, and watch the gig move.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Where does the list appear, and how fast? | On the app's home screen: {{shown_per_list}}, within {{list_ms}} inside our servers. |
| How many people and events? | About {{people_day}} open the app on a usual day, {{lists_per_person}} each. {{new_events_day}} are listed, each open about {{open_days}} before it starts, across every city. |
| What should go up if this works? | People going to events they found in the app, and coming back. Taps alone are not success. |
| What do we see after a list is shown? | We sell the tickets and take the RSVPs, so we see buys, refunds and door scans. Free events check people in with a tap at the door. Scans are all in by noon the next day. |
| Where is the person, and how do they get about? | Their home area from the profile, and their live position when the app is open and they allow it. A routing service gives travel times by tram, bus, car and on foot. |
| Can we use friends? | People link friends in the app. A friend's ticket may be used only if that friend shares their plans. |
| What runs today? | The events in the person's city, soonest first. |
| Can we test on real people? | Yes, on a share of people, for as long as you need. |

So we build a service that fills each home screen in time, and learns from who really went. It must never show an event that has started, has no seats left, or carries the policy flag. It must rank an event listed a minute ago, and serve a person with little history. A new version proves itself before everyone gets it.

What does doing well mean? People out at events they found here, and coming back. {{fig:goal}} splits that into what we watch live, what a model predicts, and what we check before a release.

{{figure: goal@online}}

We leave out ticket prices, payments and organisers' tools. Spam listings are someone else's job: a policy flag already marks what may not be shown. Search and notifications are out too.

## The numbers that matter {#numbers}

Five numbers shape this design.

**{{list_ms}} for a list.** That's time for a cut by place and time, a shortlist and one small ranker. Nothing heavier fits.

**{{reach_events}} in reach.** Of every open event, only this many are where and when one person could go. A rule can cut the pool before any model runs, as {{fig:funnel}} shows.

{{figure: funnel}}

**{{buys_per_event}} through the feed.** That's how often an average event is bought from a list in its whole life. Nothing can be learned about one event alone, so it has to be known by what describes it.

**{{pending_tickets}} waiting.** That many tickets and RSVPs are bought and waiting for their night, at any moment. Whether someone went is always days behind whether they bought.

**{{buy_pct}} of showings end in a buy.** Nearly every event a list shows is passed over, so nearly every row we could learn from says no.

{{all-numbers}}

## Step 1: Show the city's events, soonest first {#by-date}

Ayla opens the app on the tram home at 19:05. The home screen needs {{shown_per_list}} within {{list_ms}}, and nothing has been learned yet.

> Think first: Ayla opens the app and nothing has been learned. What can fill her list today?

Start with what runs today. The app asks the list service, which asks the event index. The index holds every open event with its place, start time and seats left. The service takes the events in her city, soonest first.

It drops any event that has started, has no seats left or carries the policy flag. Then it returns the first {{shown_per_list}}.

{{figure: tuesday-list}}

At 19:05 her list is tonight. The Rovers play at Kestle Park, 70 minutes away by two buses. There's a quiz across the river, and a jazz night in the old town. Everyone in Port Arlen gets the same list.

The Tallow Birds play on Saturday. So the gig sits behind every event of the next four days, thousands of places down.

This list needs no training, and anyone can say why an event is there. It stays to the end of the design as the fallback when a learned part is down.

But it knows nothing about taste, travel or friends. Tonight's events win because they are tonight, and most of them can't be reached in time.

Could a model do better? It would need to know which list would have been better for Ayla, and nothing yet says what a good list is.

## Step 2: Count a night out, not a tap {#went}

Last month three events were each shown 20,000 times.

A silent disco on a river boat got 1,800 taps. A free startup meetup got 240 RSVPs. A gig at the Granary got 160 tickets. Which one did the list serve best?

> Think first: The boat got the most taps and the meetup the most RSVPs. Which event did the list serve best?

Count them three ways, as {{fig:three-events}} does.

{{figure: three-events}}

| Count | Verdict |
|---|---|
| A tap | Breaks: the boat wins on its poster, and few who tapped went |
| A ticket or an RSVP | Breaks: the free meetup wins, but an RSVP costs nothing, and most who RSVPed stayed home |
| A ticket or an RSVP, then the door | Our pick |

By people at the door, the gig wins: 136, against 96 for the meetup and 34 for the boat.

About {{paid_go_pct}} of paid tickets are scanned, and only {{free_go_pct}} of RSVPs to free events are checked in.

So say what a good showing is before anything learns. Every event a list shows becomes one row. It's a yes when the person buys a ticket, or RSVPs to a free event, within {{buy_window_h}} of the showing, and is then scanned or checked in at the door. Otherwise it's a no.

That yes or no is the **label**: the answer a past showing gets, for a model to learn from.

The app already logs taps and buys. We add the list's id to each, and credit a buy to the last list that showed the event. Then we join the door scans by ticket.

So an earlier showing of the same event stays a no. A buy more than {{buy_window_h}} after every showing credits none of them. Her chance to buy always means within {{buy_window_h}} of this showing.

About {{buy_pct}} of showings end in a buy, and {{go_pct}} of buyers go. So the yes is rare, {{buys_day}} across the app, and fewer still reach the door.

And it's slow. The door answer comes only after the night. Ayla's row from Tuesday at 19:05 gets its answer on Sunday. What does a model learn from until then?

## Step 3: Learn the buy now, and the door after the night {#two-clocks}

It's Thursday. Ayla's row from Tuesday has its buy, on Wednesday at 08:40. Did she go? The gig is on Saturday.

Across the app, {{pending_tickets}} are bought and waiting for their night. If every row waited for its door answer, the newest rows we could train on would be about {{full_rows_ready_days}} old.

> Think first: On Thursday Ayla has a ticket for Saturday. Is her row a yes or a no?

Neither yet. The two halves of the answer arrive at different times, as {{fig:gig-week}} shows.

{{figure: gig-week@buy}}

| Option | Verdict |
|---|---|
| No scan yet means a no-show | Breaks: on Thursday every ticket for Saturday is a no-show, so the newest rows teach that buyers never go |
| Wait until every row's door answer is in | Works at a cost: honest, but rows wait up to {{full_rows_oldest_wait_days}}, and a change in what sells shows weeks late |
| Two parts, each trained when its own rows are final | Our pick |

So split the row where its answers arrive. The buy part is final when the window closes: {{buy_window_h}} after the showing, or when the doors open, if that comes sooner.

The door part is asked only of rows with a buy. It's final at noon the day after the night, once late scans are in.

{{figure: gig-week}}

Each part trains as soon as its own rows are final. The buy part learns from rows {{buy_rows_ready_days}} old, and the door part from last night's events. Answers that come long after the decision they judge are called **delayed feedback**.

Two kinds of row are left out. A row whose answer isn't in yet is left out, never counted as a no. So is a row with no buy whose event sold out less than a day after the showing: that person may not have had time to decide.

Follow Ayla's row through the week:

- Tuesday 19:05: shown.
- Wednesday 08:40: bought, so the buy part is a yes.
- Thursday 16:20: the gig sells out, and someone shown it at 15:10 who hadn't bought is left out.
- Thursday 19:05: her window closes, and the row can train the buy part.
- Saturday 19:52: scanned.
- Sunday noon: the door part is a yes.

The price is two parts on two schedules. The door part learns only from people who bought, so it can't say whether someone who never bought would have gone. And leaving out rows cut short by a sell-out drops only no's, so the fastest sellers look a little easier to buy than they are. Go deeper weighs that.

We know what to learn, and when. But Ayla's list still opens with a match she can't reach in time.

## Step 4: Keep only what she can reach in time {#reach}

Ayla's list opens with the Rovers' match: 9 km away, 70 minutes by two buses.

Across the app {{open_events}} are open. Only {{reach_events}} are in a place, and at a time, that one person could get to.

> Think first: The match is 9 km away and the quiz 2 km. Which can Ayla reach, and how do we know before any model runs?

Cut by place and time before anything learns. Every night a routing job works out the travel time between each pair of the city's areas, for each hour of the week, by tram, bus, car and on foot. That's one small table per city, kept in the list service's memory.

An event is in reach when three things hold. The trip from where she is, at the hour she'd leave, fits her limit. She can arrive before it starts. And it starts within {{open_days}}.

Where she is means her live position if she shares it, and her home area if not. Her limit is the time most of her past trips fit in. Someone with few trips gets a default. The same cut drops events that have started, have no seats or carry the flag.

{{figure: travel-zones@distance}}

Ayla has no car and few trips, so her limit is the default, 40 minutes. She doesn't share her position, so trips start from Saltmarsh.

The Granary is 5 km away and 25 minutes on one tram: in.

The quiz across the river is 2 km away, but it takes 45 minutes, since the nearest bridge is downstream: out. The match is out too. A 5 km circle would have kept the quiz and the Granary alike, as {{fig:travel-zones}} shows.

{{figure: travel-zones}}

This is a rule, not a model, so it's never wrong about taste. A model could learn distance too, but it would score the whole city to throw most of it away. The rule makes the pool {{reach_cut}} smaller first.

It has a cost. An event worth a long trip, say a favourite band an hour away, is never shown. And the table is a night old, so a closed tram line shows up the next day.

Her reach holds {{reach_events}}, and most have sold little. Which few hundred are worth ranking?

## Step 5: Find a few hundred by what describes them {#shortlist}

On Monday at 10:00 the gig is listed with no sales, by a band that has never played here. By Tuesday evening it has sold 120 seats, but that's the rare case. An average event is bought {{buys_per_event}} through the feed in its whole life.

So for most events, nothing about the event alone can be learned before it's over.

> Think first: On Monday at 10:00 the gig has sold nothing, and most events never sell more than a handful. How does it reach people like Ayla?

Know an event by what describes it, and a person by what they chose. Two small models, called towers, each turn one side into a vector, a short list of numbers.

The event tower reads the category, the performer's tags and text, the venue, the day and hour, and the price. The person tower reads signup picks, events attended, and events opened this week. For someone with nothing yet, it starts from signup picks and area.

The towers are trained on past rows that ended at the door. They learn to put a person near the events that people like them went to. That's an **embedding**: a short list of numbers for a person or an event, placed so that close means alike.

{{figure: near-taste@vectors}}

A new event gets its vector the minute it's listed. Ayla's picks, her board-game night and two indie gigs she opened this week put her vector near small indie shows. The gig's description, an indie band in a hall of 300 on a Saturday night, puts it close. It did on Monday morning too, before its first sale.

Her vector is compared with each of the {{reach_events}} in reach, which takes about a millisecond. The nearest join a shortlist of {{shortlist}}, with two more sources: events her friends are going to, and events popular in her area this week. Rafe's ticket brings the gig in a second time.

{{figure: near-taste}}

Why not something simpler?

| Option | Verdict |
|---|---|
| A vector learned for each event id | Breaks: a handful of buys over a life teach it nothing, and a new event has none |
| Rank by sales so far | Breaks: it feeds itself. A new event starts at zero, behind every event that has sold, with {{reach_per_slot}} for each slot. So it's barely shown, and stays at zero however good it is |
| Rank every event in reach | Works at a cost |
| Nearest by description, plus friends and popular nearby, then rank the shortlist | Our pick |

Ranking every event in reach is a price, not a wall. It takes {{reach_core_ms}} of one core for each list, so the work is split over several cores to fit in time. At the evening peak that's {{reach_cores_sized}}, against {{short_cores_sized}} for the shortlist, and {{reach_reads_peak}} of event records. The shortlist buys back nearly all of it.

The ranker that comes next sees only the shortlist, so it never judges what the sources left out. The vectors know descriptions and old choices, not seats left, a friend going or the hours until it starts. And the towers learn only from events that old lists chose to show, which step 9 takes up.

The shortlist holds the gig, a Thursday board-game night and a Sunday pottery class. Which comes first?

## Step 6: Rank on her chance to buy and to go {#two-chances}

The shortlist holds a free board-game night on Thursday at 19:00, at the Kiln Street café, like the one Ayla went to. It also holds the gig. She is twice as likely to RSVP to the board games as to buy the gig. Is that the one to show first?

> Think first: Ayla is twice as likely to RSVP to the board games as to buy the gig. Which comes first?

Predict both parts of the label, and multiply. The ranker is two models. One gives the chance she buys if shown the event, trained daily on rows past their window. The other gives the chance she goes if she buys, trained daily on tickets whose night is over.

Their product is the chance she goes from this list, and the list is ordered by it. {{fig:board-or-gig}} shows the two events.

{{figure: board-or-gig@buy}}

The board games: {{board_buy_pct}} times {{board_go_pct}} is {{board_both_pct}}.

The gig: {{gig_buy_pct}} times {{gig_go_pct}} is {{gig_both_pct}}. An RSVP costs nothing, so the board games' second chance is low, and the gig comes first. The pottery class comes third.

{{figure: board-or-gig}}

Adding the two chances with weights would be wrong. Going needs both, so an event she'd never buy could win on going alone. One model on the whole label works, but then every row waits for its night, which step 3 avoided.

Each model is a set of **boosted trees**: many small decision trees whose answers add up, each fixing the mistakes of those before it. They weigh many inputs together, and score a few hundred events in milliseconds.

Both read the same inputs when the list is built:

- about her: her vector, her limit, her past buys and nights out
- about the event: its vector, price, free or paid, hours to start, seats left, sales in the last hour
- about the pair: travel minutes at that hour, how close the vectors are, friends going

The event index lists events, with seats a few minutes old. So an event store, held in memory and updated within seconds by each sale, keeps seats and sales. A small store keeps each person's friends' shared plans. The list service reads both in one batch for the whole shortlist.

The cost is two models on two schedules, and one more read on every list. And the values the ranker read at 19:05 change all week. By Friday the gig has no seats and three friends going.

## Step 7: Keep what the list read at 19:05 {#as-shown}

On Friday the buy model trains on Ayla's row. Look the gig up then, and it has no seats left, three friends going and no sales in the last hour, since it's sold out. At 19:05 on Tuesday it had 180 seats, one friend and 12 sales in the last hour.

Trained on Friday's values, the model learns that sold-out events get bought.

> Think first: The buy model is about to learn from Ayla's row. Where do the gig's inputs come from?

Not from the event store. It describes the gig as it is now. {{fig:two-rows}} shows the same row both ways.

{{figure: two-rows@looked-up}}

No list will ever meet that second kind of row, because a sold-out event leaves every list. A model fit to one world and used in another is worse than its tests say, and nothing fails. That gap is called **training-serving skew**: training on values that differ from what the live system read.

So save the inputs as the ranker read them, and train on those. The list service writes every value it read, for every event it showed, into the list log under the list's id. When the answers arrive, they join that log by list id and event. Training sees what serving saw.

{{figure: two-rows}}

The way a value is counted can change too. Suppose someone changes what "sales in the last hour" means in the event store. That is skew too. So a daily job rebuilds a sample of rows from raw sales and scans, and compares them with the log.

The reads cost {{short_reads_peak}} at the busiest moment. They come in batches, from memory, so a few memory servers carry them. The log keeps every value.

And a new input starts with no past. The buy part can learn it within days, but the door part waits up to {{full_rows_oldest_wait_days}} for its first rows.

Now the rows are honest. But the buy model trains on rows where only {{buy_pct}} end in a buy, so nearly the whole table is one more no.

## Step 8: Keep a sample of the no's, and undo it {#undo-sample}

Nearly every row is a no, and after the first pile they teach little. So the buy model's table keeps every buy and {{keep_pct}} of the rest, drawn at random.

In that table a buy is no longer rare, so every buy chance it learns comes out too high. Now the buy model says Ayla buys the gig {{gig_raw_buy_pct}} of the time. Multiply by her chance to go, and the Sunday pottery class jumps above the gig. She rarely pays for a class, but nearly everyone who pays comes.

> Think first: The buy model says Ayla buys the gig {{gig_raw_buy_pct}} of the time. Should we believe it?

No. We caused this, and we know by how much.

Picture ten thousand showings of the gig to people like Ayla. They hold {{gig_example_buys}}, and all are kept. Of the rest, the table keeps {{gig_example_kept_no}}.

{{figure: kept-table@table}}

In that table, the gig is bought {{gig_raw_buy_pct}} of the time. The model learned the table correctly. The table just isn't the world.

So put the no's back, on paper. Each kept no stands for {{odds_factor}}. Count each one at that weight, and the gig's chance is its real one again.

{{figure: kept-table}}

The odds are buys against no's. In the table they're {{gig_example_buys}} to {{gig_example_kept_no}}.

Divide the odds by the weight, and the same buys stand against {{gig_example_real_no}}. That's the gig's real chance, {{gig_buy_pct}}.

It's one division, and it runs on every score. The order of the events doesn't change, only what each score means.

But the product's order does change. Raw, the class scores {{class_raw_both_pct}} against the gig's {{gig_raw_both_pct}}. Undone, the class is back to {{class_both_pct}}, behind the gig. Sampling squashed every high buy chance together, so the class's high chance to go won.

Then check it on later rows nobody sampled. Of the showings given the gig's chance, about that share should be bought, city by city. If not, a small fix is fitted to them.

That's **calibration**: making a score match how often the thing really happens. The door model trains on every ticket, so it needs only the check.

Keeping every row would leave nothing to undo, on a table many times larger for little gain.

The check needs later rows, so it runs days behind, and a small city is checked over weeks. When tastes shift, the order of the scores often holds longer than their meaning.

There's a bigger gap. Every row so far comes from a list the old feed built, in the places it chose.

## Step 9: Let chance fill one slot {#random-slot}

In the logs, small venues are bought far less often than big ones. But the old lists put them low, and an event they never showed has no row at all. How much of a low rate is the venue, and how much is where it sat?

> Think first: Small venues are bought less in the logs. How much is the venue, and how much is where it sat?

We can't tell from these rows. That's **selection bias**: learning only from the cases our own lists chose to show. A boost for small venues wouldn't help. We'd guess its size, and still learn nothing about events never shown.

So let chance pick a little. In {{random_pct}} of lists, one slot, chosen at random, holds an event drawn at random from the shortlist, from below the top {{shown_per_list}}. The slot and the chance of the draw are saved with the row.

Now every kind of event lands in every slot. So the drop in buys from slot to slot belongs to the slot: we call it the slot's pull.

{{figure: slot-pull@logs}}

Training reads the slot as one more input. Serving scores every event as if it were in the first slot, so the order compares events, not where they sat.

Over a month, drawn events at small venues in slot 2 are bought about as often as drawn events at big venues in slot 2. Their low rate in the old logs was mostly their slots.

{{figure: slot-pull}}

Is that enough to know? Each slot gets {{slot_buys_week}} of drawn events, so its pull is known within {{slot_noise_week_pct}} after a week at best, and within {{slot_noise_4wk_pct}} after four.

One given event is drawn for one person only once in {{draw_one_in}}. So the draw teaches about kinds of events, never one event.

The draw must be chance alone. If we drew the events the ranker likes best, every drawn row would be the kind it already likes. The drawn rows are the only ones no ranker chose, so they also become the test set for kinds of events the ranker buries. They all come from below the top, so they say nothing about the chances at the top.

Those lists are a little worse. About {{random_goes_lost_day}} fewer get to the door each day, {{random_lost_pct}} of buys. And an event outside the shortlist still never gets a row.

A retrained ranker is ready now, with some rows that no ranker chose. Is it better?

## Step 10: Judge a new ranker on events it never saw {#next-week}

People must not be a new ranker's first test. It has to show offline that it's better on events it never trained on.

> Think first: The new ranker scores better on a shuffled fifth of last month's rows. Is it better?

Not yet proven. A shuffle puts rows of one event on both sides.

| Option | Verdict |
|---|---|
| Shuffle all rows and hold out a fifth | Breaks: the test rewards remembering an event, not judging a new one |
| Replay old lists only | Works at a cost: plenty of rows, but it can only reorder what the old ranker chose |
| The week after, whole events, on old lists and drawn rows | Our pick |

So split by time and by event. Train on rows shown before a cut day. Test on events listed in the week after it, once their nights are over, so no test event has a training row.

{{figure: time-split}}

For each test list where someone went, the new ranker reorders the {{shown_per_list}} that list showed. We score how high the event they went to lands, counting a place near the top for more. That score is **NDCG**: a score for a ranked list that counts a good item near the top for more. We do the same for the live ranker.

On old lists this is only a screen. The old ranker chose those ten, and each one's slot still pulled on what was bought. The drawn rows add what no ranker chose: does the new ranker score the drawn events people went to above those they passed over?

Judging by the buy chance alone would mislead: a ranker can raise buys with free RSVPs nobody turns up to.

Then the chances. Are they right for each kind of event, each city, and people with no history? The drawn rows come from below the top {{shown_per_list}}, so they check low scores only.

The chances near the top set the order, so they're checked on the shown rows, as in step 8. Each row's chance, times its slot's pull, should match how often it was bought, score band by score band.

Each part of the gate reads its own rows:

- Better than the noise overall: NDCG on old lists, and the drawn rows.
- No slice worse by more than twice its noise. Of {{slices}}, one can cross that by chance, so it's read again on fresh weeks.
- Chances still right: shown rows for the top scores, drawn rows for the kinds the ranker buries.
- Lists within {{list_ms}}.

Is there enough to decide? A test week holds {{test_week_goes}}, so the overall gap is clear. Shown rows are thick too: a slice holds about {{shown_buys_slice_week}} in one week.

The drawn rows are thinner. Four weeks hold {{drawn_buys_4wk}}, and cut into {{slices}}, each holds about {{drawn_buys_slice}}.

So a slice's rate is known within {{drawn_slice_noise_pct}}, enough to see a chance that is off by a tenth of itself. A small city holds far fewer, and is read over months.

A ranker trained today is judged on a week whose last answers take up to {{full_rows_oldest_wait_days}}. And no test on old rows can show what people do when their list changes.

## Step 11: Test on people, until their nights are over {#live-test}

The new ranker passes offline. Only real people can show that it gets more of them to the door, without more hides (a tap that takes an event off your list), refunds, or lists with nothing in reach.

> Think first: The new ranker wins offline. What must happen before everyone gets it, and how long does it take?

Split people, not lists. Split by list, and one person meets both rankers in an evening, and a ticket can't be credited to either.

A stable hash of the person's id and the test's name puts {{arm_pct}} on the new ranker, and as many on the old. Each person meets the same ranker every time, and the name changes the split from one test to the next. This is an **A/B test**: a live test that splits people at random between the old version and the new one.

The main measure is the share of people who go to at least one event they found in the app. Guardrails, measures that must not get worse, sit beside it: hides, refunds, taps on sold-out events, lists with nothing in reach, and time to answer.

{{figure: test-clock}}

The test shows lists for {{test_days}}, then waits. Tickets bought on its last day are for nights still to come. So the main read comes {{read_day}} after the start.

Read it on the last day of lists, and tickets for nights still to come count as no-shows. An arm whose people buy further ahead has more of those, so it looks worse than it is. A guardrail can stop the test sooner.

Is that enough people? Each arm holds at least {{arm_people}}. If {{went_share_pct}} of them go, the test sees a lift of {{min_lift_rel_pct}}.

For people with no history, the smallest lift it sees is {{no_history_min_lift_rel_pct}}, and larger in truth, since fewer of them go. A small city sees only {{small_city_min_lift_rel_pct}}, so it is pooled with cities like it, or read over longer.

The cost is weeks from start to read. Seats are shared, so an arm that sends its people to one gig can sell it out for the other.

And friends sit in both arms. Rafe may be on one ranker and Ayla on the other, and his ticket still shows on her list. Go deeper measures both.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. First, Ayla opens the app.

{{figure: flow-list}}

Before that, the gig was listed.

{{figure: flow-event}}

After the night, her row teaches the next ranker.

{{figure: flow-learn}}

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on what bends the usual recommender: going rather than tapping, answers that wait for the night, reach in minutes, and events with no past. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: what success is, what we see after a list, where people are |
| 9 | Steps 1 to 3: today's list, the yes, and its two clocks |
| 10 | Steps 4 to 6: reach, the shortlist, the two chances |
| 9 | Steps 7 and 8: what the list read, and the sampled no's |
| 11 | Steps 9 to 11: the random slot, the offline gate, the live test |

Say early that a buy is not the goal; going is.

Expect a push on a part that is slow, on a venue whose scanners were off, on a person with nothing yet, or on friends in two arms. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with today's list, and let one gig's week break each design in turn.

1. Nothing learned: the city's events, soonest first.
2. Taps and free RSVPs that don't mean going: a yes is a buy, then the door.
3. A door answer that comes after the night: two parts, each trained when its rows are final.
4. A match she can't get to: a cut by travel time at the event's hour.
5. Events with no past: vectors from what describes them, and a shortlist.
6. A free RSVP that beats the gig: multiply the chance to buy by the chance to go.
7. Values that change all week: save what the list read, and train on that.
8. A score that's far too high: keep a sample of the no's, and undo it.
9. Rows only where old lists put events: one slot filled by chance.
10. A new ranker: judge it on the week after, whole events only.
11. Real people: split them, and wait until their nights are over.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### When a part is slow or down {#slow-part}

The {{list_ms}} is shared out in order: the reach cut, the shortlist, the batch read, the ranker, and a little to spare. Each call has its own limit, and the list goes on without what is late.

{{figure: budget}}

Here's what Ayla sees each time:

- No ranker: the shortlist in vector order, still in reach and still her taste.
- No towers: what is popular in her area.
- No event store: the index's seats, a few minutes old, and the ticket page checks again before she pays.
- No new travel table: last night's.

If everything learned is down, she gets step 1's list, cut to what she can reach.

### The last seats, and rows a sell-out cuts short {#last-seats}

Sales reach the event store within seconds, and a sold-out event leaves the next list. A list already on her screen may still show the gig. Tapped, it says sold out, and that tap is a guardrail in the live test.

Rows with no buy, shown less than a day before a sell-out, are left out of the buy model. That flatters fast sellers a little, because only their no's go. The other choice counts a no for someone who had no chance to say yes, which is worse.

### A venue whose scanners were off {#dark-doors}

One Saturday the scanners at one venue are off. Every ticket there looks like a no-show, and the door model would learn that its events are skipped.

{{figure: scans}}

A daily check compares scans with tickets sold, venue by venue. A venue far below its usual share is flagged, and its rows for that night are held out of the door model as unknown, never trained as no-shows.

Free events with no check-in at all never get a door answer. They teach the buy model only.

### A person with nothing yet {#first-open}

{{no_history_pct}} of people who open the app have been to nothing yet. Their vector starts from signup picks and their area, and friends' plans weigh most. Their first opens move the vector within the visit.

Their slice is judged apart, offline and live, so a gain for regulars can't hide a loss for them.

### Friends and seats across two arms {#friends-arms}

Rafe is on the new ranker, and Ayla on the old. His ticket shows on her list, so the new ranker reaches into the old arm.

{{figure: two-arms}}

To measure it, compare people on the old ranker who have friends on the new one with those who don't. If the gap matters, assign whole friend groups or whole cities to one arm. That gives far fewer units, so the test sees only far larger lifts.

Seats are shared too. If the new arm fills a gig, the old arm meets it sold out. The sold-out guardrail shows how often.

### What to watch before the doors open {#drift}

A festival week, summer, a new venue or a closed tram line changes what people buy. The door part lags by the nights, so watch what needs no answer: the inputs, the kinds of event in lists, and buys within two days. When those move, retrain sooner, and check the travel table against real trips.

Watch the shortlist too. Some tickets are bought through search or a shared link, not a list. For each, ask whether that event was in the person's shortlist that day. A falling share means the sources miss what people want, before the ranker can be blamed.

### Organisers who buy their own tickets {#own-tickets}

An organiser may buy their own tickets to climb the lists. It shows as a sales spike with few scans, and many buyers on new accounts.

So popularity and sales inputs count scanned tickets where they exist, and each organiser has a cap in one list.

### Counting a row placed by chance {#random-rows}

Each drawn row counts as one over its chance in every test. One drawn once in {{draw_one_in}} stands for many.

A weight that large lets one odd row swing training, so training caps it, and the chances are checked again at full weight. A list with no draw saves a chance of zero, so no test mistakes its rows for drawn ones.
