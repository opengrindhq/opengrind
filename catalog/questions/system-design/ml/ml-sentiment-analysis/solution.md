## The question {#question}

Build a system that reads customer reviews and labels each one as positive, negative or neutral, so a product team can see how people feel about a new release. The team reads a daily summary, and wants trends it can trust.

{{figure: question}}

We'll follow one number. A large online shop gets reviews in twelve languages. Every morning, each product's team reads a page: yesterday's share of positive, neutral and negative reviews.

The Mivo team's new earbuds, Mivo 2, went on sale on Monday. Its reviews arrive at about {{release_reviews_per_day}}. On Thursday morning the team reads Wednesday's share and asks one question: do people like Mivo 2 less than they did on Tuesday?

Four of Wednesday's reviews travel with us. Lucía writes in Spanish, Arjun in Hindi and English mixed, Kenji in Japanese and Marta in Polish. We show their words translated, except Arjun's, which we show as he wrote them.

Each design we try, we run on Mivo 2's Wednesday, and ask what it would print. The finished model scored the real week. So the early steps build it, and the later ones read its chances.

Here's the thing to keep in mind. The team doesn't read reviews; it reads a share, and a share is a sum. Small errors that lean one way add up instead of cancelling, and the team acts on a change of two points.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Who reads the summary, and what do they decide? | Each product's team, every morning. They judge a release: is it liked less than the last, and is it getting worse? They may hold a rollout or fix a fault. |
| What do positive, negative and neutral mean? | Those three labels, for how the writer feels about the product. What neutral and mixed reviews count as is for you to decide. |
| How many reviews, in which languages? | About {{reviews_per_day}}, in {{languages}}, very unevenly. The smallest, Polish, has {{small_lang_pct}} of them. |
| Do reviews carry stars? | {{stars_pct}} do, the ones written on the product page. Quick reviews in the app have none. The teams say stars aren't what they want: people complain in five-star reviews. |
| Can people rate reviews for us? | Yes. A one-off budget of {{starter_rated}} to start, then {{rated_per_week}}. Ratings come back {{rater_days}} after a draw. |
| How fresh must the summary be? | The page each morning covers the day before. Reviews may be scored as they arrive. |
| How many reviews does a new release get? | A popular one, like Mivo 2, about {{release_reviews_per_day}} in its first days. |

So we build two things. A service labels every review in every language as it arrives. A job writes each product's shares every morning. Behind them, people rate a few reviews each week, and those ratings both teach the model and test it.

What does doing well mean? The team wants to judge a release in time, and to trust what it reads. So the page shows a share of each label, and how far to trust it, as {{fig:goal}} shows.

{{figure: goal@page}}

One promise sits beside those. Days on the page stay comparable, even when the model behind them changes.

We leave out feelings about each part of a product, such as the battery or the sound. Finding fake or paid reviews is another system's job. So are the review form and the page's own design. And we don't say why buyers feel as they do: reading the reviews for causes is the team's work.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{reviews_per_day}}.** That's about {{peak_rate}} at the busiest hour.

A small model scores that on {{small_cores_peak}}. So speed doesn't pick the model, and we don't need a cheap first stage in front of a costly one.

**{{small_lang_pct}} in Polish.** A random draw of rated reviews leaves Polish almost nothing to learn from or be judged on. So each language gets its own quota.

**{{rated_per_week}}.** That's about {{rated_per_language}} for each language. One language in one week is too few to judge a model on.

**{{release_reviews_per_day}} for a new release.** A day this small moves its share by {{day_moe}} by chance alone, even with a perfect model.

{{all-numbers}}

## Step 1: Count the stars {#stars}

The shop has never had anyone rate a review, so there is nothing to train a model on. Yet Mivo 2's team wants Wednesday's page on Thursday morning.

> Think first: Nothing is rated yet. What can fill Mivo 2's page for Wednesday?

Start with what the reviews already carry. Most have stars. One or two stars count as negative, three as neutral, and four or five as positive.

A **job**, a program that runs on a schedule, starts after midnight. It reads the day's reviews from the reviews **database**, where every review is kept with its text, stars and product. It counts each product's reviews by their stars, and writes the three shares to the page.

It needs no training, and anyone can check it. It stays to the end of this design, as the fallback when the model is down.

Run Wednesday's four reviews through it.

{{figure: by-stars@reviews}}

Lucía gave five stars, so her complaint counts as positive. Kenji gives three stars to anything good, so his happy review counts as neutral. Marta's two stars are for a late parcel, so a review about delivery counts as negative.

{{figure: by-stars}}

Arjun wrote in the app, which has no stars. His review isn't counted at all, and nor are {{release_no_stars}} of Mivo 2's that day.

So stars say how a buyer rated the purchase, by their own habit, and often not what the text says. And the reviews without them, the short ones from the app, drop out of the share.

Lucía's review is a complaint. Says who? Nobody has written down what negative means.

## Step 2: Write down what each label means {#guide}

Three people read Lucía's review. One says positive, for the wonderful sound. One says neutral, since it praises and complains. One says negative, since the earbud fails.

Each is reasonable. So a label means whoever happened to read it, as {{fig:three-raters}} shows.

{{figure: three-raters@alone}}

> Think first: Three raters give Lucía's review three different labels. Who is right?

None of them yet, because nobody has said what a label is for. The team has to decide, and we write it down before anyone rates. That's the guide: what each label means, with worked examples.

- A review that reports a fault is negative, whatever else it praises.
- A complaint only about the delivery says nothing about the product, so it's neutral.
- A question or a plain description is neutral.
- Sarcasm counts by what it means, not by its words.

Each review gets {{raters_per_review}}. The majority wins, and a three-way split goes to a senior rater.

{{figure: three-raters}}

How do we know the guide is clear? We count how often the raters agree. That's **inter-annotator agreement**: how often people who label the same item give it the same label.

On a pilot of 300 reviews, all three raters agree on 6 in 10 without the guide. With it, 8 in 10 agree.

That pilot holds too few reviews in each language to compare languages. So it settles the guide as a whole, and the weekly draws keep counting agreement by language.

Where raters still split often, the guide is unclear there. So we fix the guide, not the raters.

Under the guide, Lucía's review is negative, Arjun's and Kenji's are positive, and Marta's is neutral. The stars rule got all three of the reviews it counted wrong.

This costs money. Three people for every review triples it. Mixed reviews stay the hardest, even with a guide. And a guide changed later changes what every earlier label meant, which Go deeper covers.

We know what a label means. Which reviews should people rate?

## Step 3: Choose which reviews people rate {#draw}

We can pay for {{starter_rated}} to start. Suppose we draw them at random from all reviews. Polish, with {{small_lang_pct}} of them, gets {{random_small_lang}}.

Only {{random_small_neg}} of those are negative. That's too few to judge Polish on, and few to learn its words from, as {{fig:two-draws}} shows.

{{figure: two-draws@random}}

> Think first: We can pay for a starter set of rated reviews. Which ones?

| Option | Verdict |
|---|---|
| A random draw from all reviews | Breaks: Polish gets {{random_small_lang}}, so small languages can be neither learned nor judged |
| Only reviews with stars, to compare with them | Breaks: the app's reviews, short and often in two languages like Arjun's, are never rated, so the model is never taught or tested on them |
| Reviews where the stars and the words disagree | Breaks: the set fills with odd cases, and a score on it says nothing about an ordinary day |
| A random draw within each language, with its weight saved | Our pick |

So we draw at random inside each language, with the same quota for each: {{quota_per_lang}}. That's a **stratified sample**: a random draw made separately inside each group, with a quota for each.

{{figure: two-draws}}

We draw from every review, with stars or without. A model never chooses: there is none yet, and a test chosen by a model flatters it.

Each rated review saves its weight: how many reviews of its language it stands for. A Polish review stands for far fewer than an English one. So any figure over all languages counts each review by its weight, or English counts for too little.

Then we split by time. This starter set trains the first model. From then on, a fresh draw of {{rated_per_language}} per language every week is the test. That's {{weekly_ratings}} every week.

A draw tests first. It joins training only once newer draws have taken its place, so no model is judged on reviews it learned from.

A small language costs as much to rate as a big one. And every overall figure must count by weight, which is easy to forget.

We have rated reviews in twelve languages now. The model reads numbers. How does Kenji's sentence become them?

## Step 4: Turn each review into pieces {#pieces}

Kenji's review is Japanese, written with no spaces between words. Arjun's mixes Hindi and English in Latin letters, and the app tagged it English. Split on spaces and looked up in one language's word list, neither finds much, as {{fig:cut-up}} shows.

{{figure: cut-up@spaces}}

> Think first: How does Kenji's sentence, with no spaces, reach the model?

Cut every review into pieces from one vocabulary, learned from plenty of text in all twelve languages. Common words stay whole. Rarer ones split into common parts, so a word the model never saw, such as Mivo, still becomes pieces it knows.

These pieces are **subword tokens**: pieces of words from one learned vocabulary, so a rare word becomes common parts. Each piece becomes a number, its place in the vocabulary.

{{figure: cut-up}}

Split on spaces, Kenji's sentence is one long word nobody has seen. Cut into pieces, it's a handful of common ones. Arjun's review gets the same pieces whatever tag it carries, so the model can learn "mast", slang for great, from other reviews written like his.

The **scorer**, a service that takes each review as it's posted, does this cutting. A few more choices go with it:

- It works out the language from the text itself, with a small detector trained on text whose language is known. It keeps the language beside the score, since the site's tag can be wrong.
- It keeps emoji. A thumbs-down says a lot.
- It cuts a review at {{max_pieces}}, which covers nearly all of them. A longer one keeps its start and its end, where people often sum up, and loses the middle.

The detector errs too, most on short, mixed reviews. It calls Arjun's Hindi. Quotas, weights and each language's score all use the detected language. So an error moves a review to another language, and never loses it.

The model reads the text and nothing else. The product, the stars and the buyer stay out, kept beside the score for counting. Give the model the product, and it learns each product's usual share; a release that turns sour then still scores like the last one.

The cutting code ships inside the model, so training and scoring cut every review the same way.

There's a cost. A language the vocabulary favours less splits into more pieces, so its reviews are longer for the model, and slower. And a long review loses its middle, which sometimes holds the complaint.

The reviews are numbers now. What reads them?

## Step 5: Train one model for every language {#one-model}

Reviews come in {{languages}}, each with {{quota_per_lang}} rated, and Arjun's belongs to two at once. A model per language could learn from that. But it means twelve models to test and rescore each time one changes, and a choice of which one reads Arjun.

> Think first: Twelve languages, each with its own rated reviews. One model per language, or one for all?

| Option | Verdict |
|---|---|
| A word list per language | Breaks: it misses "not great", sarcasm and every new word |
| A simple model on pieces, one per language | Works at a cost: a fair second baseline, but twelve models to run, and none learns from the others' rated reviews |
| Ask a large general model about each review | Works at a cost: no training, but far more computing per review, chances that may not mean what they say, and answers that change when its maker updates it |
| A large multilingual model | Works at a cost: a few points better per review, on far more cores |
| A small multilingual encoder, trained on every language at once | Our pick |

Start from a small multilingual encoder. An encoder is a model that turns text into numbers that carry its meaning. This one was already trained on a great deal of text in many languages, and places words that mean the same near each other, such as "wonderful" and the Polish "wspaniały".

We train it once more on all {{starter_rated}} together. That's **fine-tuning**: training a model that already reads text a little further, on your own labelled examples. A small last layer gives three raw scores, one per label, and turns them into three chances that add to one.

{{figure: one-encoder@inputs}}

Its labels are the raters' labels under the guide, never the stars. Trained on the stars of millions of reviews, it would learn the stars, and call Lucía's complaint positive again.

What it learns from Spanish complaints helps it read Polish ones. Polish gains most, since the encoder read far less Polish than English before we began. And Arjun's mixed sentence needs no router to pick a model.

{{figure: one-encoder}}

It scores {{small_rate}} on one core, one of a machine's processors. We keep each core at most {{core_load_pct}} busy, so a burst or a lost machine has room.

At that load, the peak needs {{small_cores_peak}}. A large model would need {{large_cores_peak}}. That's a price, not a wall, and step 11 shows where it really hurts.

So we give up a few points per review against a large model. And a fine-tuned model is often far too sure of itself, which step 8 fixes.

It gives Lucía's review three chances. Is it any good, and in every language?

## Step 6: Judge every language on its own {#each-language}

On its first four weekly test draws, the model gets 86 reviews in 100 right. Polish alone gets 74.

And a model that calls every review positive would get {{all_positive_acc}} right without reading a word.

> Think first: The model gets 86 reviews in 100 right. Is it ready?

Not yet. That 86 is accuracy, the share of reviews it labels right, and it hides two things.

The first is a small label. Negatives are few, so a model can miss most of them and still look good. So we score each label on two things. Recall is the share of that label's reviews the model finds. Precision is how often it's right when it says that label.

F1 joins the two into one score. **Macro-F1** is a score for each label, averaged, so a rare label counts as much as a common one. Macro-F1 decides; accuracy is only for talking.

The second is a small language. We score each language apart, on its own test draws, which no model has trained on.

How big is one language's test? One week gives it {{rated_per_language}}, and its score moves by about {{acc_moe_week_lang}} by chance alone.

{{figure: by-language}}

So a language is judged on its last {{window_weeks}} together. That's {{pooled_per_language}}, and the score moves by about {{acc_moe_pooled}}.

Is that enough? Pooled, a language still holds only {{neg_per_lang_pooled}}. So the model's recall on negatives is known to about {{recall_moe_pooled}}, which is coarse.

Two things help. Comparing two models on the same reviews only counts the reviews where they differ, which is far less noisy. And a language where a few points matter gets a bigger quota.

An overall figure counts each review by its weight. Now we have a gate: a new model replaces the live one only if, on the same test reviews, no language gets worse by more than its noise.

This costs time and money. Small languages are judged a month late. And Polish at 74 needs a bigger Polish quota, paid for every week. Those reviews test first and train later.

The model reads every language well enough. But the team doesn't read reviews. It reads a share. How do we count a day?

## Step 7: Count a day by adding chances {#add-chances}

Take four of Mivo 2's reviews from Wednesday. By the guide, one is negative: Lucía's.

The model's chances of negative are 0.4, 0.2, 0.1 and 0.3, and none of the four has negative on top. Counting top labels finds no negatives at all.

{{figure: four-reviews@chances}}

> Think first: Four reviews, none with negative on top. How many negatives did the day have?

Add each review's chance of each label, and divide by the day's reviews. That's an **expected count**: a total made by adding each item's chance, not counting its top label. The four chances of negative add to one, one review in four, as the guide says.

{{figure: four-reviews}}

Top labels say two positive, two neutral and no negative. Added chances say 1.75, 1.25 and 1. The guide says two, one and one.

Four reviews could be luck. But the model leans the same way on thousands of them: a mild complaint like Lucía's is seldom top negative. So counting top labels loses negatives every day, and the loss doesn't cancel. Adding chances keeps the part of each review that a top label throws away.

Why not lower the bar for negative until the count looks right? Because the right bar moves with each day's mix. And it changes the label of every review, which other people read too.

A sum of chances is only right if each chance is. A 0.4 must mean that 4 such reviews in 10 are negative. Does it? A fine-tuned model is often far too sure of itself.

## Step 8: Make a chance mean what it says {#honest-chances}

Take last month's test draws, and the reviews the model gave about 0.9 positive. In English, 87 in 100 of them were positive. In Polish, {{calib_n}} got about 0.9, and only 72 in 100 were positive.

Were the chances right, they would land within {{calib_moe}} of 90, so the gap is no accident.

The model is too sure, most of all in Polish, and its sums lean toward the top label again.

{{figure: said-and-seen@raw}}

> Think first: The model gives a review 0.9 positive. How do we know that means 9 in 10?

We make the chances honest. That's **calibration**: making a chance match how often the thing really happens.

The simple way is temperature scaling. Before the model's raw scores become chances, we divide them by one number. A number above one softens them, and below one sharpens them. It never changes which label is on top, only how sure the model is.

{{figure: said-and-seen}}

One number for all languages won't do: English fills the fit, and Polish stays too sure. One per language jumps about, since a small language has few rated reviews. So we fit one per group of languages. Each big language gets its own, and the small ones share, with each review counted by its weight.

Fitting a scale isn't training. The model stays as it is, and only one number per group is chosen. Still, a test must never grade its own fitting.

So each weekly draw does three jobs, in order. In its first month it tests. In its second, it fits the scales. After that, it joins training, as step 3 said.

After rescaling, Polish reviews given about 0.9 positive are positive about 9 times in 10, and so are English ones.

A Polish review the model was sure of comes out less sure, and its top label stays. Spanish was nearly right already, so Lucía's chances, the ones we added, barely move.

Two checks now join the gate. Of reviews given 0.9, about 9 in 10 should be positive. And each language's chances should add to about the raters' count.

A group of small languages is fitted only roughly. And the scales are fitted on ordinary weeks. When a release truly moves the mix, the chances lean back toward the usual one, which Go deeper covers.

Mivo 2 was 15% negative on Tuesday and 17% on Wednesday. Is that news?

## Step 9: Tell a trend from noise {#noise}

On Thursday morning the page says Mivo 2 was 17% negative on Wednesday, up from 15% on Tuesday. The team asks whether to stop shipping.

Wednesday had {{release_reviews_per_day}}.

{{figure: daily-band@days}}

> Think first: Negative went from 15% to 17% in a day. Do we tell the team it's worse?

Even a perfect model only reads the reviews that came in. On another day, other buyers write. A day of {{release_reviews_per_day}} at about {{negative_pct}} negative moves by {{day_moe}} by chance alone.

That range is a **confidence interval**: the range a number could move within by chance alone, 95 times in 100. Two days each have one, so they can differ by up to {{two_day_moe}} by chance.

So the page draws a band around each share, and calls a trend only when a change clears it, as {{fig:daily-band}} shows.

{{figure: daily-band}}

Wednesday's rise is inside {{two_day_moe}}, so Thursday's page says "not yet".

Friday's page shows Thursday at 19%, and Saturday's shows Friday at 20%. Each is further above Tuesday than that. The team looks every morning, and with that many looks, one day clears the band by luck now and then. Two days running outside it is far less likely.

The band rules out chance, not who writes when. In a release's first days, buyers with a problem write first, as Go deeper shows. So the page also draws the team's last release at the same days since launch. It stayed flat over those days, and Mivo 2 rises.

Now it's a trend, and the team looks at the earbud fault.

To compare days, the job keeps every product's daily shares in a store of their own, each with its band, its count and its model version.

The band covers which reviews happened to come in that day. It doesn't cover the model's own lean, which only rated reviews show.

A small product's band is wide, so a real change takes days to show. Pooling days narrows the band, and slows the alarm. A weekly share alone would be steadier, but a real fault would wait a week to show.

The trend is real. But is 20% the right size? The weekly test draws hold about {{release_in_weekly}} of Mivo 2's a week: one or two.

## Step 10: Notice when the model stops reading well {#watch}

By Friday, Mivo 2's buyers have a word for the fault: "the left bud keeps ghosting". The model has rarely seen it used this way, and spreads these reviews between neutral and negative.

The test draws can't tell us. They hold about {{release_in_weekly}} of Mivo 2's a week, and come back {{rater_days}} after the draw.

> Think first: Mivo 2's buyers start using a word the model has rarely seen. What tells us before any rating comes back?

Not the shares themselves. A release is supposed to move them: that's the team's news, not an alarm about the model.

Watch what needs no label instead. When live reviews move away from the ones the model learned from, that's **drift**, and some of it shows the same day.

The summary job checks each product and language every night. A product with history is checked against its own same weekday in past weeks. Mivo 2 has no past weeks, so it's checked against other products in its languages that day, until it has weeks of its own.

The main check is the unsure share: reviews whose top chance is under one half. It's usually {{unsure_pct}} of a day's reviews.

On a day of {{release_reviews_per_day}}, chance moves that by {{unsure_moe}}. So a real jump shows the next morning.

Thousands of product and language pairs are checked, so some clear a 95-in-100 band every night by chance. An alarm needs a pair outside its band two nights running, or more than twice the band's width away in one night. Pairs too small for a band are checked by the week.

{{figure: unsure-share}}

We also watch the mix of languages, review length, and how many pieces are rare. A share that moves is news for the team. An unsure share that moves is an alarm for us.

Mivo 2's unsure share rises from {{unsure_pct}} to {{unsure_mivo_pct}}, while other products stay where they were. That's far outside its band, so the alarm fires on Saturday morning.

On an alarm, the job asks for a rush draw. It sends {{rush_rated}} random reviews of that product to a paid, faster lane of raters, back in {{rush_days}}.

Raters find {{rush_raters_pct}} negative, and the model's chances add to {{rush_model_pct}}.

The raters' share is known to {{rush_moe}}, and the gap is wider. So the page marks Mivo 2's share, and the team hears that it's worse than it looks.

The rated reviews go into the next model's training. They never test it: they were chosen because of an alarm, not at random.

An alarm says that something changed, not what. A rush draw costs ratings meant for the weekly draws. And until a new model learns the word, the marked share stays low.

## Step 11: Change the model without breaking the trend {#switch}

A new model, trained with the rated "ghosting" reviews, reads the word. Each model leans its own way, and this one calls fewer mild complaints neutral, for every product. On its first day, every product's negative share jumps about 2 points. To every team, it looks as if their product got worse overnight.

{{figure: switch-day@jump}}

> Think first: A better model is ready. What does the team see on the day we switch?

Keeping the old model isn't the answer either: it keeps reading "ghosting" as neutral, and Mivo 2's share stays too low.

First, the new model runs beside the live one for {{shadow_days}}. Both score every review, and only the old one feeds the page. That doubles the scoring cores for that week.

It must pass the gate, which is judged on the raters' labels: each language on the pooled test draws, and its chances against the raters. Its daily shares are set beside the old ones, product by product. A gap there isn't a failure, since a better model should move them. Each gap is explained, and a big one is checked with raters.

Then we score the last {{backfill_days}} of reviews again with it, before the page switches. That's a **backfill**: scoring past data again with a new model, so old and new days match. Every day on the page then comes from one model.

{{figure: switch-day}}

Each score keeps its model version, and the page notes the day of the switch. Shares the team has already read change a little, so the note says what changed and why. A new guide forces the same, and more.

How long does it take? Rescoring means {{backfill_reviews}}, on {{backfill_cores}} lent for the run.

The small model takes {{backfill_hours_small}}, so the page switches the morning after the run. A large model would take {{backfill_days_large}}, and every change would hold the page back nearly a week.

That's the price that keeps the model small. It can change whenever the data asks.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. First, Lucía's review arrives.

{{figure: flow-score}}

Then, after midnight, Wednesday becomes Thursday's page.

{{figure: flow-morning}}

And each week, a draw becomes the next model.

{{figure: flow-learn}}

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on what a label means and how a day is counted, not on the model itself. The model is a small encoder; the decisions around it are the round. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: who reads the page, what each label means, the rating budget |
| 10 | Steps 1 to 3: the stars, a written guide, which reviews to rate |
| 9 | Steps 4 to 6: pieces, one model, each language judged on its own |
| 10 | Steps 7 to 9: adding chances, honest chances, a band on every share |
| 10 | Steps 10 and 11: watching without labels, and a model change |

Say early that the team reads a share, not a label. Everything after follows from it.

Expect a push on a release that changes the mix, on who writes in the first days, on a guide that changes, or on a language nobody tested. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with the stars, and let Mivo 2's Wednesday test each design in turn.

1. Nothing rated: count the stars.
2. Three raters, three labels: a written guide, and agreement counted by language.
3. Polish almost missing: a quota per language, with each review's weight saved.
4. A sentence with no spaces: pieces from one vocabulary.
5. Twelve languages: one multilingual model, trained on all of them.
6. A good average that hides Polish: macro-F1, each language on four pooled weeks.
7. No top negatives in a day with one: add the chances.
8. Chances that are too sure: rescale them, per group of languages.
9. A two-point rise: a band on every share.
10. A new word for a fault: watch the unsure share, and rate a rush draw.
11. A jump on the day of a switch: run it beside the old one, gate it, then rescore history.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### When a release moves the mix {#mix-moves}

The scales were fitted on ordinary weeks, when about {{negative_pct}} of reviews are negative. A release with a real fault has far more. A model rescaled on ordinary weeks then leans back toward the usual mix, so the added chances show fewer negatives than there are.

{{figure: mix-pull}}

The rush draw measures the gap: Mivo 2's chances added to {{rush_model_pct}}, and raters found {{rush_raters_pct}}. That's the main fix. Rated reviews from the product itself say how big the gap is.

Another fix corrects the count with the raters' table of which label the model confuses with which. It needs that table for each language and each mix, and small languages can't fill it. So we add chances, and let rush draws measure what's left.

Between draws, the mix can be estimated again from the chances themselves, then checked with raters. And the page marks any share far from the mix the scales were fitted on, so the team knows to read it as a floor.

### Who writes reviews, and when {#who-writes}

The share is of reviews, not of buyers. Buyers with a problem write first. A week after delivery, the shop's reminder brings calmer reviews.

{{figure: first-week}}

So a release's first days look worse than its month, for every release. Compare a release with the last one at the same days since delivery, not on the same dates. And the page shows the count beside the share, so a small, early day reads as one.

### When the guide changes {#guide-change}

Each guide has a version, and every rating keeps it. When the guide changes, a slice of old reviews is rated again under both versions, and the model is retrained and history rescored, as in step 11.

Agreement is counted by language and by rater team. Reviews with settled labels are mixed into each batch, unseen by the raters, so a team that drifts from the guide shows up. A senior rater re-rates a share of a new team's work.

### Scoring as reviews arrive {#arrive}

About {{peak_rate}} arrive at the busiest hour, and {{small_cores_peak}} score them at half load. A shadow model doubles that for a week.

A review scored twice keeps one row, by review id. An edited review is scored again, and stays on its first day. A deleted one leaves the count. The summary job waits for the scorer to catch up with yesterday before it counts.

{{figure: fallback}}

While the model is down, the stars rule scores each review, and the row says so. Those reviews are rescored once the model is back, and the page marks the day until then. Reviews with no stars wait for the model.

### A language the model was never tested on {#new-language}

Suppose the shop opens in a thirteenth language. The shared encoder already reads it, a little. It borrows the scale of its nearest group. It gets a full quota from its first week, and its shares are marked provisional until {{window_weeks}} of draws are rated.

### Rating what the model is unsure of {#unsure-slice}

Reviews the model is unsure of teach it the most. So a second draw can pick them, apart from the weekly test. Each keeps the chance it had of being picked, and counts at one over it, so it can't tilt a figure.

These train, and never test: a test chosen by the model flatters it. A large general model may draft labels for raters to check, which saves their time. It never replaces them, since its labels follow no guide we wrote.
