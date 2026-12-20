## The question {#question}

Build a system that shows a person a short list of listings similar to the one they are viewing on a home-rental or product marketplace. Similar here means the buyer would also consider it, not that it shares a few words. Cover the goal and what similarity means for the business, which listing details and behaviour you would use, how you would represent listings so that comparison stays quick, how you would judge the results offline and in a live test, and how new listings are handled before anyone has viewed them.

{{figure: question}}

We'll take the rental side. The buyer is a renter, and a listing is a flat. A product marketplace works the same way.

Kavya is moving to Bengaluru for a new job. This evening she opens the Lakeview flat: two bedrooms in Indiranagar, on a quiet lane near the lake, at {{viewed_rent}}. Below it sits a strip of flats she might also write to the owner about.

Twenty minutes earlier, an owner three streets away posted the Mango Tree flat: two bedrooms, 29,000 rupees. Nobody has opened it yet. Keep it in mind. Today's strip shows it first, and the design we build must not lose it.

Two older flats help along the way. The Skyline is a three-bedroom on the main road at 26,000, with bright, wide photos. The Domlur flat, in the next area, has one bedroom and a study, at 27,000.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What should go up if this works? | Renters writing to owners about a flat. An opened flat that nobody writes about hasn't helped. |
| Where is the strip, and how fast? | Below the flat being viewed, {{shown_per_strip}}, within {{strip_ms}} inside our servers. |
| How big is this? | About {{renters_per_day}} a day, each opening about {{pages_per_renter}}. {{new_per_day}} are posted, and a flat stays up about {{listing_life_days}}. |
| Are there rules a result must never break? | Within {{radius_km}} of the viewed flat, rent within {{band_pct}} of its rent either way, still on the market, never the flat itself, nothing hidden by policy. |
| What runs today? | Flats that pass the rules, newest first. |
| What about a flat posted a minute ago? | It must be able to appear within minutes, with no views at all. |
| What do we log? | What was shown, and what renters did: opens, saves, messages. You may add what you need. |
| Can we test on real renters? | Yes, split by renter, for as long as you need. |

So we build a strip that keeps every rule, and puts first the flats a renter would also write about. It places a new flat within minutes, before anyone opens it. It learns from what renters did with past strips, and proves a new version better before everyone gets it.

Success is messages to owners. Opens alone aren't the goal, since a bright photo gets opened whether or not the flat suits. A flat that has been let leaves strips within minutes, and the strip comes back in time even when a part is slow.

We leave out search results and the home page. A policy service already marks what may be shown, so checking listings for fraud is someone else's. So are messaging and the owner's side of the conversation.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{strip_ms}} for a strip.** That's time for one pass over the flats that keep the rules, and a small model over a few hundred of them. Nothing heavier fits.

**{{views_first_hour}} in a new flat's first hour.** That's an average flat. A new one sits high on today's newest-first strips, so it may get a few times that. Even so, it has almost nothing to learn from, and a good one is let within days. So it has to be placed by its details, as {{fig:first-hour}} shows.

{{figure: first-hour}}

**{{contacts_per_day}} from strips.** Messages are rare for any one flat, but plentiful overall. There is enough to learn from without counting opens.

**{{contact_wait_days}} before we know.** A renter may write days after seeing a strip. So we only know whether a showing worked a week later, and freshness has to come from the facts the model reads, not from retraining.

{{all-numbers}}

## Step 1: Show the newest flats nearby {#newest-nearby}

Kavya opens the Lakeview flat, and the page needs a strip within {{strip_ms}}. Nothing has been learned yet, and every result must keep the rules.

> Think first: A renter opens a flat and nothing has been learned yet. What can fill the strip today, and what must it never break?

Start with what runs today. A strip service takes the viewed flat. It asks the listings database, which holds every flat and its status, for the flats that keep the rules:

- within {{radius_km}} of the Lakeview
- rent from {{band_low}} to {{band_high}}
- still on the market
- not the Lakeview itself, and nothing the policy service hides

It sorts them newest first, and shows the top {{shown_per_strip}}. The rules are part of the query, so the strip never breaks them.

{{figure: newest}}

Kavya's strip has the Mango Tree first, posted twenty minutes ago, then seven more posted today. A four-bedroom at 39,000 sits beside a studio at 25,000. The Domlur flat, posted nine days ago, isn't there. It was on strips like this in its first days, until newer flats pushed it off. Nothing older than today is left.

This strip needs no training, and anyone can say why a flat is there. It stays to the end of the design, as the fallback when a learned part is down.

But newest isn't the same as "would also consider". The strip fills with whatever went up today, whether renters would weigh it with the Lakeview or not. Is Kavya's strip any good? Nothing yet says what a good strip is.

## Step 2: Count a message, not a click {#contact}

In its first days on newest-first strips, the Skyline was shown 1,000 times, and 90 renters opened it. Only 1 wrote to the owner.

The Domlur flat, shown as often in its first days, was opened 40 times and written about 8 times. Which one did the strip help?

> Think first: The Skyline is opened often and rarely written about. Was it a good suggestion?

{{figure: two-flats@opens}}

By opens, the Skyline wins easily. Its main road and its wide-angle photos get the click, and the visit ends there. By messages, the Domlur flat wins.

{{figure: two-flats}}

So say what a good suggestion is before anything learns. Here are the choices.

| Option | Verdict |
|---|---|
| An open from the strip | Breaks: bright photos and a low rent get opened whether or not they suit, so the Skyline wins |
| A save | Works at a cost: closer, and quick, but some renters save a dozen flats in an evening as bookmarks |
| Time on the page | Works at a cost: a tab left open overnight counts as deep interest |
| A message to the owner within a window | Our pick |

A shown flat is a yes when the renter opens it from the strip and writes to its owner within {{contact_wait_days}}. Anything else is a no. That yes or no is the **label**: the answer a past showing gets, for a model to learn from.

Every flat a strip shows becomes one row: which flat was viewed, which was shown, in which slot, and later, the label. The app already sends opens and messages to an event log. We add the strip's id to both, so they join to the showing.

About {{contact_pct}} of showings end in a message, {{contacts_per_day}}. That's rare for one flat, and plentiful overall.

The price is the wait. Every label waits {{contact_wait_days}} to be final, since a renter may write days later. And a message isn't the whole truth: a renter may write once to an owner who never answers.

We know what a good strip is now. Nothing in the newest-first strip tries to make one.

## Step 3: Learn which flats renters weigh together {#together}

On paper the Skyline is the Lakeview's twin: same area, a similar rent, more rooms. But renters who open the Lakeview rarely open it. They open the Domlur flat, with fewer rooms in another area, about one visit in five.

> Think first: The Skyline matches the Lakeview on area, rent and rooms. Why don't renters weigh them together, and what would tell us?

Comparing the details gets this backwards. It calls the Skyline a twin and the Domlur flat a stranger, the opposite of what renters do. Details can't see a noisy main road or a quiet lane.

Renters' visits can. A visit is one renter's run of opens in one sitting. Flats opened one after another in the same visit are flats someone is weighing up. Here are three visits from this month.

{{figure: visits@visits}}

One renter opens the Lakeview, then the Domlur flat, then a flat by the lake. A second opens the Lakeview and the Domlur flat. A third opens the Skyline and two other flats on the main road.

A nightly job, the visit trainer, reads every visit: {{pages_per_day}}. It gives each flat an **embedding**, a short list of numbers, chosen so that flats often opened together get lists that are close. We'll call that list the flat's vector.

{{figure: visits}}

Across the month, about one Lakeview visit in five reaches the Domlur flat, and about one in fifty reaches the Skyline. So training pulls the first pair close, and leaves the second apart. A strip can now show the flats whose vectors are nearest the viewed one.

Why not count how often two flats are opened together, and rank by that? It works for well-visited pairs. But most pairs are seen once or never, and the vector fills those gaps: two flats each opened with a third end up near each other.

The cost: a flat's vector is only as good as its visits. One opened a handful of times sits wherever chance puts it.

The vectors exist. How do we find the nearest ones that keep Kavya's rules, inside the time?

## Step 4: Search inside the rules {#inside-rules}

Take the eight flats whose vectors are nearest the Lakeview's, across Bengaluru. Then drop the ones that break Kavya's rules. One is nine kilometres away, two are over 40,000, and one was let this morning. Four are left.

> Think first: The nearest flats by vector often break the renter's rules. Where do the rules go, and can we afford to compare exactly?

| Option | Verdict |
|---|---|
| Nearest first, rules after | Breaks: most of the nearest break a rule, so the strip comes back short, and worst in a small town |
| An approximate index over every flat, rules checked inside | Works at a cost: faster on huge sets, but it misses some flats and must be rebuilt as flats come and go |
| Rules first, then compare with each flat one by one | Our pick |

Fetching more, say the nearest fifty, doesn't fix the first. In a tight rent band, fifty may still leave fewer than eight, and nobody knows how many to fetch.

So apply the rules first, then compare. A strip machine is one of the servers that build strips. Each keeps a city table in memory: every live flat in the city, with its vector and the facts the rules read. Memory is fast to read, so nothing waits on a disk.

The rules are a **hard filter**: a rule every result must keep, applied before anything is compared. They pick the flats within {{radius_km}}, in the rent band, still on the market: {{rules_max}} at most, in the busiest area.

{{figure: funnel}}

We compare the Lakeview's vector with every one of them, exactly, in {{rules_ms}}. We keep the closest {{candidates_kept}}, and pass them on.

Is exact too slow? An approximate index finds close vectors without comparing every one.

Without the rules, one strip would compare against every live flat in the country. That takes {{country_ms}} on one core, over the {{compare_ms}} we allow. So each strip's comparison would be split across several cores.

At the busiest moment, all strips together would need {{country_cores}}, with twice the peak's cores so there is room to spare. That's a price, not a wall, and the rules make it far smaller.

So we need no index, and nothing to rebuild when a rent or status changes. The tables cost memory on every strip machine, {{table_bytes}} for the whole country. Each change reaches every copy within a minute.

A product marketplace has no distance rule, so one strip might keep a hundred times as many items. That's {{grown_ms}} on one core, over the {{compare_ms}}. Split over two cores it still fits, so even then an index is a trade. Go deeper says when it pays.

The Mango Tree passes every rule, yet it isn't among the closest {{candidates_kept}}. It isn't compared at all: it has no vector.

## Step 5: Place a flat nobody has opened {#new-flat}

A new flat gets about {{views_first_hour}} in its first hour. The Mango Tree has had none. So it has no vector, and it's never compared. Never compared means never shown, never opened, and so never a vector.

> Think first: The Mango Tree was posted twenty minutes ago. How does it get a place among the others?

Waiting for a few visits doesn't work: it gets about one an hour, and the best flats are let in days. Keeping newest-first for new flats shows them whether or not they suit, as step 1 did.

This is the **cold start**: placing a flat that has no visits yet, from its details. A second model, the details encoder, reads a flat's photos, description, rent, rooms and place, and gives a vector.

It's trained on flats with plenty of visits, to land where their visit-learned vectors are. So for a flat with no visits, it guesses where renters would put it.

{{figure: mango-place@details}}

At 7:20 pm the Mango Tree goes up. Its photos, its two bedrooms, its rent and its lane by the lake put its vector near the Lakeview's. It joins the Bengaluru table within a minute.

At 7:40 pm Kavya opens the Lakeview. The Mango Tree is among the closest {{candidates_kept}}.

Each night the two vectors are blended. The visit part is weighted by how many visits the flat has had, so a flat moves from its guessed place to the one renters give it.

{{figure: mango-place}}

Why not use the details vector for every flat? It calls the Skyline a twin again. Once a flat has visits, they must win.

Details can't see taste. Two flats with the same photos and rooms can differ in light, noise or the owner, and the guess doesn't know it until visits come in. And {{new_per_day}} must each pass through the encoder, a small, steady job.

The closest {{candidates_kept}} are all flats renters might weigh with the Lakeview. Which eight does Kavya see, and in what order?

## Step 6: Order the closest by the chance of a message {#rank}

Among Kavya's closest {{candidates_kept}}, the very closest is the Banyan flat, whose owner hasn't answered a message in three weeks. Another is well above the rents she has opened tonight. The vector knows what renters weigh together, not who will write.

> Think first: The closest flats are all ones renters weigh together. How do we pick the eight Kavya will write about?

Showing the eight closest can't see an owner who never answers, or a rent this renter won't pay. So we add a ranker, a model that scores each of the {{candidates_kept}} by its chance of a yes from step 2. Putting a short list in order, with a model trained on past lists, is called **learning to rank**.

The ranker reads three kinds of fact:

- the pair: the vector distance, and the rent gap
- the flat: its photos, the owner's reply rate, its age, its messages so far, its opens in the last hour
- the renter: the rents she has opened tonight

The live counts come from a store of flat counts that the events keep up to date, a minute or so behind.

{{figure: three-candidates}}

The Banyan flat, closest by vector, drops to the bottom. The Domlur flat, whose owner replies within hours, comes third. The Mango Tree has no history, but its age tells the ranker that no messages yet is normal, and it comes second.

The ranker is a set of boosted trees: many small decision trees whose answers add up, each added to fix the mistakes of those before. They're cheap on mixed facts like these.

We give the ranker {{rank_ms}}, which is {{per_candidate_us}} a flat. Trees need a small part of that, so the time is a ceiling, not a measurement. Sized for all of it, with room to spare, that's about {{rank_cores}} at the busiest moment.

The top eight make the strip. The ranker also keeps a ninth as a spare, in case one of the eight turns out to be let at the last moment.

A deep model over every fact might find more. It has to beat the trees on new flats, inside {{rank_ms}}, before it earns the place.

It trains on past rows whose labels are final. It keeps every yes, and {{negatives_per_contact}} no rows drawn at random for each, since the rest add little.

That sampling has a price. Keeping one no in many makes a yes look far more common than it is, so the score runs high. It's only an order: anything that read it as a chance would have to undo the sampling first.

Only the eight shown flats become rows. The other candidates never get a label, so the ranker learns nothing about flats it never shows.

Offline, the ranker looks astonishing, and its strongest fact is messages so far. Live, messages don't move, and new flats sink. Something in the training rows is wrong.

## Step 7: Train on the values the ranker saw {#as-used}

Kavya saw the Mango Tree with no messages so far. The training row, built a week later from the listings database, says six, and one of the six is hers. The model learns that flats with many messages get messages.

> Think first: The label for Kavya's strip is final. Where do the facts about the Mango Tree come from?

{{figure: mango-row@looked-up}}

That's **leakage**: a training row holding facts that only came after the moment it describes. Offline it looks wonderful, because the answer is inside the row. Live, every new flat has no messages, and the ranker has never learned what that means.

So write down what the ranker read, at the moment it read it. For every strip, the strip service logs each flat's facts under the strip's id and slot, in a strip log. When a label is final, training joins it to those logged values, never to the tables as they are today.

{{figure: mango-row}}

The Mango Tree's row, logged at 7:40 pm, says no messages so far, no opens in the last hour, and twenty minutes old. The same row looked up a week later says 6 messages, 160 opens, and seven days old. The first is what the ranker will meet for every new flat. The second has the answer inside it.

Training now sees exactly what serving saw, including a missing value, or a count a few minutes old. Logging only the score isn't enough: the next ranker needs the facts behind it, not the old ranker's opinion.

A count can also start being computed another way. So each day a job takes a sample of strips, works their facts out again from the raw events as of each strip's time, and compares.

The log is large. Every shown flat's values wait for their label, so {{pending_rows}} rows sit there at any moment, {{pending_bytes}}. And a new fact starts with no history, so it must be logged for weeks before a ranker can learn from it.

The rows are honest now. Before renters meet a new ranker, how do we know it's better than the old one?

## Step 8: Test on the week after {#next-week}

A ranker trained last night is ready. Renters must not be its test. It has to show it's better on strips it never trained on.

> Think first: A new ranker is ready. What test, on what data, must it pass before any renter sees it?

| Option | Verdict |
|---|---|
| Shuffle all rows and hold out a fifth | Breaks: the same renter's visit and the same flat land on both sides, and the test peeks at days after training |
| Train on past weeks, test on the week after | Our pick |
| Judge how well it scores every row, yes or no | Works at a cost: a useful check, but most rows are easy no's; the strip only shows eight, so what matters is the order at the top |

So split by time. Train on {{train_days}} of strips up to a cutoff day, and test on the week after, once its labels are final, {{contact_wait_days}} later.

A strip shown the day before the cutoff may get its message in the test week. That overlap is small. A gap of {{contact_wait_days}} between training and test removes it, at the cost of a week's freshness.

{{figure: weeks}}

For each test strip that got a message, the new ranker reorders its eight shown flats. We count how often the flat written about lands in the top {{top_k}}. That's **recall at k**, here recall at three.

A random order scores {{random_recall}}. We work out the same for the live ranker, on the same strips.

The gate has three parts:

1. The new one wins by more than the noise. The week holds {{contacts_week}}, so the overall gap is clear.
2. No slice is worse: new flats, each city, each rent band. A small slice holds a few hundred messages, so it's pooled over weeks.
3. It scores inside {{rank_ms}}.

A gain on old, busy flats can hide a loss on new ones, the case this question is about. That's why the slices are part of the gate.

The cost: a model trained today is judged on a week at least {{contact_wait_days}} old. And every row comes from the strip that ran then. The replay can only reorder the eight it chose.

The first ranker passes easily. But in the old newest-first logs, the newest flat always sat in slot 1. Did it get messages for being new, or for being first?

## Step 9: Shuffle a few strips at random {#shuffle}

The first ranker learned from newest-first strips, where a new flat nearly always sat at the top. In those logs the first slot drew about three times the opens of the last, whatever was in it. So the ranker learned "new gets messages", partly because new meant first.

> Think first: In the old logs, the top slot got far more opens. How much was the flat, and how much the slot?

{{figure: slots@logged}}

The model can't tell from these logs. If it ignores the slot, it learns which flats sat at the top, and a new ranker learns to agree with the old one.

So for {{shuffle_pct}} of strips, take the ranker's top {{shuffle_pool}}, and show eight of them drawn at random, in a random order. The draw's chance and the slot are logged with each row.

In those strips a flat's slot is pure chance. So the drop from the first slot to the last is the slot's own pull. That pull is **position bias**: a slot's own pull, which gets the top flat opened whatever it is.

We measure it on opens. They're plentiful, and a renter writes only after opening a flat, so a slot that loses opens loses its messages with them.

{{figure: slots}}

The shuffled drop is smaller than the logged one. The rest of the logged drop was the flats themselves.

The logged strips can't separate the two, since there the slot follows the old ranker and the flat's age. So the slot's pull is fitted on the shuffled rows alone. In training, every row gets that pull as a fixed part of its score, and the ranker learns only the rest, the flat's own pull.

When it serves, every flat is scored as if it sat in the first slot. Then the order comes from the flats alone.

The Domlur flat shows why it matters. On newest-first strips it showed only in its first days, mostly low down, as newer flats went in above it. In shuffled strips, where it lands in every slot equally, it's written about more often than most flats near it. It was a good flat in a bad place.

Is a share this small enough? The shuffled strips hold {{shuffled_contacts_week}} a week.

Take the share of those messages whose flat a ranker puts in its top three, near a half. Its noise is about {{noise_pts}}, so a gap of a point shows in a week. New flats alone hold a fifth of them; pooled over four weeks, their noise is {{new_noise_pts}}.

Shuffling every strip would cost every renter a worse strip, when a small share is enough. Even so, shuffled strips are worse for those who get them, so we lose a few messages on purpose. And flats outside the top {{shuffle_pool}} are still never shown, so the ranker still learns nothing about them.

In return, these strips are the one test set no ranker ordered, so step 8's gate runs on them too.

A new ranker beats the old one on the shuffled strips as well. Offline still can't show what renters and owners do next.

## Step 10: Test on whole renters {#live-test}

The new ranker passes every offline gate. It also puts cheaper flats higher. Offline can't say whether renters write more, or whether owners of cheap flats get flooded and stop answering.

> Think first: The new ranker wins on every offline test. What could still go wrong with real renters, and how would we see it?

So let real renters decide, in an **A/B test**: a live test where renters are split into two arms that see different rankers.

{{figure: two-arms@split}}

A stable hash of the renter's id puts {{arm_pct}} of renters on the new ranker, and as many on the old, for {{test_days}}. One renter always meets one ranker. Splitting strips instead would show Kavya both rankers in one evening, and her message couldn't be given to either.

Before that, the new ranker scores beside the old for a day, showing nothing, to check its speed.

{{figure: two-arms}}

The main measure is messages per renter, read once the last labels are final. Each arm collects {{arm_contacts}}. A few renters write to many owners, which widens the noise. Even so, a lift of about {{min_lift_pct}} shows.

The guardrails must not get worse, by more than limits the product team sets before the test starts:

- strips shorter than the full eight
- owners' reply rate
- replies that say the flat is already let
- time at the slowest requests

Kavya's id hashes into the new arm. Every strip she sees for the two weeks comes from the new ranker, the Mango Tree's included. Her message the next day counts once, for that arm.

All this takes {{test_days}} and the label wait, with two rankers running side by side. So a routine retrain with the same facts skips it: it passes the offline gate and the guardrails, and goes out in steps. A new fact, a new label or a new rule gets the full test.

Both arms compete for the same flats, so an arm that lets more leaves fewer for the other. Go deeper says when that matters.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. First, Kavya opens the Lakeview flat.

{{figure: flow-strip}}

Twenty minutes before that, the Mango Tree went up.

{{figure: flow-new}}

A week later, Kavya's message helps to teach the next ranker.

{{figure: flow-learn}}

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on what similar means and on the data, not on the model. Say early that a message is the goal, that the rules come before the comparison, and that a new flat needs a place before anyone opens it. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: the goal, the rules, the scale, new flats |
| 10 | Steps 1 to 3: the newest-first strip, the message as a yes, vectors from visits |
| 10 | Steps 4 and 5: rules first and an exact comparison, and placing a new flat |
| 9 | Steps 6 and 7: the ranker, and the facts it saw |
| 10 | Steps 8 to 10: the week after, the shuffled strips, the live test |

Expect a push on a flat let a minute ago, a slow part, an index, copies of one flat, and owners who fake visits. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with the newest flats nearby, and let each demand bring one part.

1. Nothing learned yet: the newest flats that keep the rules.
2. A flat opened and never written about: a message within a week is the yes.
3. A twin on paper that renters ignore: vectors learned from visits.
4. Nearest flats that break the rules: rules first, then an exact comparison.
5. A flat nobody has opened: a vector from its details, blended with visits as they come.
6. An owner who never answers: a ranker over the closest, by the chance of a message.
7. A count that holds the answer: train on the facts the ranker logged.
8. A new ranker: test it on the week after, by slice.
9. A top slot that wins by being on top: shuffle a few strips, and learn the slot's pull.
10. Offline can't see owners: split renters, with guardrails.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### When a part is slow or down {#slow-part}

Each part of the strip has a share of its time. Together they're allowed {{path_ms}}, which leaves {{spare_ms}} for the network and slow moments.

{{figure: budget}}

The facts are read side by side, each with a short limit. A fact that is late is marked missing, never filled with a normal-looking zero. Zero messages so far says "new and quiet", and the ranker treats that as a sign; a missing mark is one it has met in training.

If the ranker is down, the strip shows the closest by vector. If the vectors are down, it shows the newest nearby, as in step 1. Kavya sees a strip either way; it's just less suited. The strip log records which path ran, so those rows can be set apart in training.

If fewer than eight flats keep the rules, the strip is short. Showing fewer is right: a flat that breaks a rule is never added to fill the gap.

### When an approximate index pays {#index-pays}

Exact comparison costs a full pass over the items that keep the rules. A product marketplace with no distance rule might keep a hundred times as many: {{grown_ms}} on one core, over the {{compare_ms}} we allow.

{{figure: index-cost}}

Split over two cores, that still fits. But the cores grow with every item and every strip.

The other way is an **approximate nearest-neighbour index**: a structure that finds close vectors fast by not comparing every one, and so misses a few. A graph index, where each vector links to its near neighbours, is the usual kind. The rules are checked as it walks, so it doesn't fill up with flats it must throw away.

It has two prices. It misses some of the closest flats. And as flats come and go, it must be rebuilt, beside the old one so that strips keep coming, which needs twice the memory while it runs.

So the trade is cores against misses and rebuilds. The index pays once the rule sets reach millions, or a split no longer fits the time. A strip whose rules leave only a few thousand flats is still compared exactly, even then.

### A flat let a minute ago {#let-today}

The owner marks the flat let, and the listings database changes at once. The change reaches every city table within a minute. A strip in that minute may still see it as up.

{{figure: let-flat}}

So the last step before showing is a status check against the listings database, for the eight flats and the spare. A let flat is dropped, and the spare moves up. It costs a few milliseconds of the {{finish_ms}} we allow.

Some owners forget to mark a flat let. Replies that say "already let" show it, and so does an owner who hasn't answered in weeks. Both make the ranker show the flat less, through the owner's reply rate.

### Switching to new vectors {#new-vectors}

Vectors from two trainings can't be compared: the numbers mean different things each time. A flat placed by last week's encoder sits nowhere sensible among this week's visit vectors.

{{figure: one-version}}

So the visit vectors, the details encoder and the ranker's distance fact move together, under one version. A city table holds one version at a time, and the strip log records it with each row. The old version stays loaded, so we can go back at once.

### What changes before the messages come {#drift}

Messages take {{contact_wait_days}}. But some changes show the same day. In the move-in season, rents rise and flats go faster. A new city opens with almost no visits.

{{figure: watch}}

So we watch what needs no label, against the same day in past weeks. That's opens from strips, short strips, the share of new flats shown, and each fact's spread against training.

When a fact's spread moves far, an alarm goes to the team that owns the ranker. When short strips jump in a city, the rules or the tables have gone wrong there. Then the strip falls back to the newest nearby for that city until it's fixed.

### Fake visits, copies and an echo {#fake-visits}

An owner can open their own flat beside a popular one, again and again, to pull their vector close. Visits from accounts made this week are counted apart, and so are visits that open one flat many times.

We also cap the pairs any one renter adds in a day. That trims a few real heavy browsers too, which costs little, since their visits repeat each other.

A broker may post one flat several times. The copies' vectors sit together, so they could fill a strip. Before the top eight are taken, flats with near-identical photos and details are grouped, and only the best of each group is shown.

The same pass keeps the eight from all being one building or one owner's flats. It costs a little of the order the ranker chose, for a strip with more to choose from.

The visit vectors carry an echo. Many visits started from a strip, so flats the old strip showed together got opened together. Visits that began with a strip click are weighted down when the vectors train.

### Two arms, one pool of flats {#shared-flats}

A flat let through one arm is gone for the other. At {{arm_pct}} each, that leak is small: few flats are written about from both arms.

A big change, such as a new ranker that sends many more renters to cheap flats, can make it matter. Then we check with a test split by city and week, where a whole city meets one ranker. Messages stay the main measure, not lets, since a flat is let once, often off the app.

### A faster label, and adding two chances {#faster-label}

A save comes within a day, long before the message wait ends. So the ranker can give a second output, the chance of a save, and learn from it while messages are still coming in.

{{figure: two-chances@trained}}

To mix the two into one score, both have to be real chances. The message output was trained on sampled rows, so its score runs high: the Mango Tree's {{mango_raw}} is really {{mango_msg_pct}}.

{{figure: two-chances}}

So we undo the sampling first, and check it against what happened, slice by slice. The weight between the two chances is the product's choice, and a live test sets it.
