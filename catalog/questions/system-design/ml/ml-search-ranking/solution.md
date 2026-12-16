## The question {#question}

Design the ranking model for a general web search engine. For each search, it puts the pages that match in order, so the best ones come first. A page built only to rank must never beat a clearly better one for a common search.

{{figure: question}}

We'll follow one search. Nila finds her bike chain covered in rust, and searches for "remove rust from bike chain". Five pages matter:

- The trick page promises to remove rust in seconds, says almost nothing, and sells a spray.
- The shop page has a short, useful answer, which also shows under its title in the results.
- Omar's guide walks through the whole job.
- The club page has one useful line in a long list.
- Ines's page is clear and complete. She's a mechanic, and published it days ago. But she writes "corroded drivetrain", and no other site links to her yet.

Today's order puts the first four on the first page, with the trick page on top. Ines is at place 41.

Keep one problem in mind. Nobody sees Ines's page, so nobody opens it, so nothing ever says it's good. {{fig:nobody-sees}} shows the circle. Step 7 breaks it.

{{figure: nobody-sees}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Is my part finding the pages, or ordering them? | Ordering them. For each search you get about {{candidates}} that match, in words or in meaning. The first page shows {{shown}}. |
| How many searches, and how long may ranking take? | About {{searches_per_day}}. Ranking gets {{rank_budget}} of each one. |
| What orders the results today? | A formula with weights set by hand. It adds up how well the words match and how trusted the page is. |
| Does anyone judge the results? | Yes. Trained raters grade pages by written guidelines: {{graded_queries_per_week}}, the top {{pages_per_graded_query}} for each. |
| What do we log? | Every search, the results shown, and every click with its time. You can add what you need. |
| How much does spam matter? | A lot. People build pages only to rank. |
| Is it one language? | Many languages and countries. Quality must not drop in the smaller ones. |
| Can we experiment on real searches? | Yes, on a share of searches or of searchers. |

So we build the part that orders the matching pages, and the loop that keeps improving it. It learns from what raters say and from what searchers do. It keeps spam off the first page, and tests a new version before that version takes over.

What does doing well mean? Not more clicks: the trick page gets plenty. We count searches that end well, where the person finds an answer and doesn't have to ask again. {{fig:goal}} sets that beside what must not get worse.

{{figure: goal@live}}

We leave out finding the pages, the short text under each result, ads, and pages that must be removed by law.

## The numbers that matter {#numbers}

**{{candidates}} for each search.** Only a handful are read, but every one needs a score. So we pay a model's cost for one page a thousand times.

**{{rank_budget}} to rank them.** That's all the work we can do while the person waits.

**{{peak_qps}} in the busiest hour.** A core is the part of a processor that does one thing at a time. At this rate, each millisecond of work in a search keeps more than a hundred cores busy.

**{{graded_per_week}}.** Two raters read each page. That's enough to see a gap of about a point in the average over all searches, but not in a small language or a rare kind of search. And it's far too few to teach a model every search: for each graded page, searchers are shown {{shown_per_graded}}.

{{all-numbers}}

## Step 1: Order pages with a formula {#formula}

Nila has typed her search, and about {{candidates}} match. She'll look at a handful, so something has to decide which come first.

> Think first: About a thousand pages match, and we have nothing to learn from. What could order them today?

Start with the formula that runs today. It gives each page two scores. One counts the words of the search in the page's title and text, and a rare word such as "rust" counts for more than a common one such as "from". The other is about trust: how many sites link to the page, and how trusted they are.

Each score gets a weight, set by hand. Add the two up for every page, and sort.

{{figure: formula-scores}}

The matching pages come out of the index, a huge list of which pages hold each word. It's split over many machines, and each part is called a shard. Each shard scores its own pages. The front end, the server that builds the page of results, merges the best of them.

The formula is fast, and anyone can read why a page came first. We keep it to the end, as the order every later ranker has to beat. A ranker is whatever puts the pages in order.

But it rewards using the words, not answering the question, and anyone can put words in a title. Nila opens the trick page, and is back in 6 seconds.

We could change the weights. But is this order bad, or only bad for Nila?

## Step 2: Say how good an order is {#grades}

We raise the weight on links, and Omar's guide moves up for Nila. Some other search gets worse. With no way to score an order, nobody can say whether that was a good change.

> Think first: Two formulas give Nila two different orders. How do we say which is better?

Counting clicks won't do, since the trick page is opened most of all.

Let careful people say what good means instead. Raters are trained to read a page for a search and grade it, from 0 for no use to 3 for a full answer. Omar's guide gets the only 3, and the trick page gets nothing. They read only the top {{pages_per_graded_query}}, so Ines has no grade.

Then score the whole order. A result earns its grade, and a grade counts for less the further down it sits, because fewer people get there. All of it counts in first place, about six tenths in second, and half in third. These shares are a fixed convention, the same for every search, so that scores can be compared.

{{figure: order-score}}

Add up what the first page earns, and divide by what the best possible order would earn. The best one here puts Omar first, then the shop, then the club. The formula's order earns {{formula_score}}, mostly because first place goes to a page that's no use.

This measure is called **NDCG**: an order's score against the best possible one, with the top places counting most. Raters grade {{graded_queries_per_week}}, drawn from common and rare ones alike. We work it out for each, and take the average.

It has limits. Raters are slow and cost money, so most searches are never graded. A page without a grade counts as no use. And a rater isn't Nila, with a rusty chain in one hand.

Still, we can now tell a better order from a worse one, so we can go looking for one.

## Step 3: Learn the order from graded pages {#learn-order}

Two weights can't say all that a rater sees. Links matter less for a news story. Words matter less when a page says "corroded" for "rust". There are dozens of signs like these, too many to balance by hand.

> Think first: We have graded pages and dozens of signs. What exactly should a model learn to get right?

Let a model find the weights. A model is a program that takes facts about a page and gives back a score, with settings that come from examples instead of from us. It starts with poor guesses, and we show it graded pages until its guesses improve. That's training.

The facts it reads are called signals:

- how well the words match, in the title and the text
- how close the two are in meaning, as judged by a small model that has read a lot of text
- links from trusted sites
- the page's age, its language, and the kind of search

What should it learn to get right?

| Learn this | Verdict |
|---|---|
| The chance of a click | Breaks: the trick page is opened most of all |
| Each page's grade, on its own | Wasteful: it works hard to tell a 0 from a 1 far down, where nobody looks |
| Which of two pages is better, every pair equal | Closer: it learns an order, but a mistake at place 90 counts as much as one at the top |
| Which of two is better, with mistakes near the top counting most | Our pick |

So take two graded pages for one search, and teach the model to score the better one higher.

How much does a pair count? Swap the two pages, and see how far the score of step 2 moves. Near the top it moves a lot, and at place 90 hardly at all. So the model works hardest where a mistake costs Nila most.

{{figure: pairs}}

Learning an order this way is called **learning to rank**: training a model to put a list in the right order. An interviewer may ask which loss you use, the measure of error that training brings down. Ours is pairwise, built from pairs. Its extra weight on the top makes it act much like a listwise one, which judges the whole list at once.

Our model is made of boosted trees. A decision tree is a chain of yes-or-no questions about a page, such as "do trusted sites link to it?", that ends in a number. We add up many small trees, and each new one is built to fix the mistakes of those before it. They mix counts and ages well, and they're quick.

To keep the test fair, earlier graded weeks teach the model, and the newest week only judges it. Nila's search is in the newest, so the model has never seen it.

It puts Omar first, the trick page second, then the shop and the club. That earns {{learned_score}}, up from {{formula_score}}, though the trick page is still far too high.

{{figure: graded-order}}

Ines climbs from 41 to 34, because the model reads meaning. But her page is new and has no links, so it's still below what Nila sees, and below what raters read.

The cost is upkeep. Daily jobs work out every page's signals, and the signal store, a table kept in memory so that reads are quick, holds them. A model is also harder to read than a formula, and it learns best in the biggest languages, where most grades are.

It also does far more work than adding two numbers, and does it for every page that matched.

## Step 4: Spend the best model on the best pages {#too-slow}

Scoring every page that matched takes the model {{one_pass_ms}} on one processor core. All of ranking has {{rank_budget}}. Nila would wait, mostly for pages she'll never see.

> Think first: The model needs {{one_pass_ms}} for one search, and we have {{rank_budget}}. What do we do?

We could split the pages over several cores, and that does meet the limit. But the work is the same, only shared out. In the busiest hour that keeps {{one_pass_cores}} busy, nearly all on pages that nobody will see.

Instead, rank in two passes. First a light model, a few small trees, scores every page and keeps the best {{kept}}. It runs on the shards, right beside the pages, and reads only the small signals kept there. Then the full model orders only those.

{{figure: narrowing}}

This is called **cascade ranking**: cheap models narrow a list before a dearer one orders it. Both passes fit well inside the time, and the busiest hour now keeps {{two_pass_cores}} busy, about a sixth. We'd run them at about half, to leave room for a surge, so either plan buys twice its number.

{{figure: time-cost}}

We don't judge the light model on its order, since the full model orders the pages again. Its one job is to not lose a good page.

So on a sample of searches, let the full model score every page, and look at its top ten. Did all ten survive the light model's cut? We want that in nearly every search. If not, we keep more pages or train it again.

Ines survives the cut, because the light model also reads how close a page is in meaning.

The price: a page that the light model drops is gone, however good it is. And two models now have to be trained, checked and released together.

The ranker is fast enough. But all it knows comes from a few graded searches.

## Step 5: Learn from what searchers did {#clicks}

Most of what people type is never graded, but we log everything they open. Could clicks teach us? On the formula's page, the trick page is opened more than twice as often as Omar's guide. Take clicks as votes, and the trick page is the best one.

> Think first: Here's everything Nila did on the page. Which of the four results were good, and how can you tell?

{{figure: one-visit@visit}}

Don't ask what was clicked. Ask how the visit went. Every search gets an id. Under it, the event log, a running record of what happened, keeps the results, the clicks, how long before the person came back, and their next search. That stay is the **dwell time**.

A day later, each result gets a label, our best guess at whether it helped:

- Good: opened, stayed on for at least {{good_stay_s}}, and no second search in other words.
- Bad: opened and left at once.
- A weak no: passed over, and a result further down was opened.
- Unknown: below the last one opened, since perhaps nobody saw it.

{{figure: one-visit}}

Labels can teach, just as grades did. In one search, a good visit beats a bad one or a weak no, and that makes a pair. Raters' grades stay in the mix, and each counts for far more than a visit.

We store each shown result as a training row: the search, the page, its signals and its label. For now we look up the signals when we make the row, a mistake that step 8 finds.

Now count good visits instead of opens. Many people type Nila's search, so a daily job adds up tens of thousands of them.

{{figure: opens-stays}}

The rules can be wrong. The shop's short answer helped Nila, and she gave it a weak no. Someone who opens a page, finds a quick fact and leaves looks like a bad visit. So where labels and raters disagree on some kind of search, we trust the raters and fix the rule.

The trick page is down. But the shop, with 11 good visits, now beats Omar's guide, with 10, and the raters say Omar is better. Something else is in those counts.

## Step 6: Allow for where a page was shown {#place}

In one test, Omar's guide was shown first to some people and third to others. In first place, 30 in 100 opened it. In third, only 12 did, and it's the same page.

Part of every count is the place, and the old formula chose the places.

{{figure: same-page-moved}}

> Think first: The shop, in second place, has 11 good visits. Omar's guide, in third, has 10. Which page is better?

We can't say until we know what a place is worth. So measure it. On a small share of searches, toss a coin, and swap two neighbours on the page.

{{figure: swap}}

After many swaps, each of the two places has held the same mix of pages. If the lower one still gets fewer opens, the place did it, not the page. That's **position bias**: a result gets more clicks for being high on the page, however good it is.

People look at a result first, and only then decide to open it. We can count opens, but not looks. Still, the swapped pages keep their titles and short texts, so a place with half the opens must have had half the looks.

There are other ways to deal with the place:

| Option | Verdict |
|---|---|
| Use the counts as they are | Breaks: pages the formula put high win, so the model learns to copy the formula |
| Give the model the place as one more signal | Not enough alone: the formula chose every place, so good pages and high places come together, and the model can't tell which one did it |
| Show the whole page in random order, now and then | Hard on searchers: it measures every place at once, but the best answer often lands at the bottom |
| Swap two neighbours, now and then | Our pick |

The swaps say that second place is looked at half as often as first, and third four fifths as often as second. Multiply down from the top, and third gets {{third_place_look}} of the looks that first gets. The shares of step 2 were a convention. These are measured.

Now take the place out. If only half the people looked, each good visit stands for two. So a good visit counts for one, divided by how often its place is looked at: double in second place, and {{third_place_weight}} in third. The shop's good visits become {{shop_fair}}, and Omar's become {{omar_fair}}.

{{figure: count-again}}

Omar is ahead, as the raters said. The two are close, and only a count over tens of thousands of searches can separate them. On a rare search such a gap could be luck, and the raters' grades decide. The count can't say why people opened a page either: a better title earns visits too.

A few people see a slightly worse page, and that's the cost. Phones and laptops are measured apart, since their screens show different amounts. And a visit from a place that one person in a thousand looks at would count a thousand times. So we set a ceiling: no visit counts for more than a fixed amount.

We can correct for a page that's seen rarely. Ines's page is never seen at all, and whatever we multiply nothing by, it's still nothing.

## Step 7: Show a page nobody has seen {#unseen}

Ines wrote one of the best answers to Nila's search, and it's never on the first page. Nobody opens it, so no label says it's good, so it stays where it is.

> Think first: Nobody has ever been shown Ines's page. How could the ranker find out that it's good?

We could put every new page on the first page for a while. But far more pages appear each day than there are places, and the trick page's owner can make new ones all day.

Give pages from further down a small chance instead. On {{explore_pct}} of searches, draw one page at random from those the full model ranked below the first page, and show it in ninth place. Save that it was drawn, and what its chance was. This is **exploration**: showing something we're unsure of, to learn how it does.

{{figure: deep-page}}

Over a week, Ines's page turns up for a handful of people, across all the searches it matches. Most never scroll that far. One opens it, and stays. On its own, that proves nothing.

But {{explored_per_day}} show a page from further down, and some of those pages are new, like hers. So the model learns about kinds of pages, not about one. New ones with no links, close to the search in meaning, do well when people see them.

The next model stops holding a lack of links against a page a few days old. It puts Ines second for Nila, right below Omar.

Such a visit counts for its place and nothing more. The draw was rare too, but dividing by that as well would take one visit far past the ceiling of step 6. Go deeper works it out.

Some drawn pages are poor, so a decent result gives up ninth place for them, though never a top one. And a draw can't reach a page that the light model dropped. For those we rely on the raters, who now grade some pages from deeper down too.

Ines's good visit is now waiting to become a training row. By the time we make the row, the page itself has changed.

## Step 8: Train on the day it was shown {#shown-day}

When Ines's page was shown, it was six days old, and nobody linked to it. A month later a cycling forum has found it, and 300 sites do. Make the row now, and it says that a page with 300 links did well. The lesson about new pages is gone.

{{figure: two-days@looked-up}}

> Think first: We train this week on a search from last month. Which link count goes into Ines's row?

The one the ranker used, so save it. When the full model scores a page, it writes the signals it read into the event log, under the search's id. When we make the training row, we put the label beside those saved signals, matched by the id. Nothing is looked up again.

{{figure: two-days}}

Using today's value for an old search lets the future into the past. That's **data leakage**: training on facts that weren't known at the time. Nothing crashes, so it's easy to miss. The model scores well on old searches and disappoints on live ones, where the future hasn't happened yet.

Only the saved row can teach the model about the next new page, which won't have links either. {{fig:example}} shows Ines's beside two others.

{{figure: example}}

We log every page that's shown, and on {{logged_pct}} of searches every page the full model scored, so we can see what it passed over. Even so, that's {{log_bytes_per_day}} a day, the largest thing we store. And a new signal starts with no past: it has to be logged for some weeks before a model can learn from it.

The ranker now learns honestly from visits, and the owner of the trick page has noticed.

## Step 9: Set a limit no score can cross {#limit}

The trick page now spreads one tip over many slow screens, so people stay a minute before they give up. Its owner has also bought links from a hundred new sites. Both signals look healthy, and the page is back in third place for Nila.

> Think first: The trick page's owner now knows that long visits and links count. What keeps it off the first page?

Whatever the model rewards, somebody will fake. So a learned score can't be the only guard.

Add a separate spam check. Every day it looks at each page and site: who links to it and since when, text copied from elsewhere, sudden changes. The hundred sites that link to the trick page are all a few weeks old, and they all link to the same thirty pages. Honest pages don't look like that.

How should its findings be used?

| Option | Verdict |
|---|---|
| Let the ranker learn it from visits | Breaks: it did, and the owner learned too, so each new trick wins until enough visits go wrong |
| Give the model the check's result as one more signal | Half an answer: it helps on average, but enough good signals can still outweigh it |
| A signal for a suspicion, and a hard limit for a clear case | Our pick |

A suspicion goes into the signal store with the page's other signals. A clear case gets a flag, and a flagged page can't be on the first page, whatever its score. The limit runs after every model, so nothing learned can undo it.

{{figure: trick-returns}}

The random draw of step 7 skips flagged pages too.

Two last rules run after the limit. One drops near copies, since many pages repeat the same answer word for word. The other caps how many results come from one site, or one site could fill the first page.

A wrong flag buries an honest page, and its owner may never know why. So only clear cases are flagged, people review a sample of them, and an owner can appeal. That lets some spam by.

Put all this together, and we have a new ranker that should beat the live one. We want to know that before anybody meets it.

## Step 10: Look behind the average {#groups}

Which ranker is live? Still the model of step 3, taught by grades alone, in the two passes of step 4. The new ranker has also learned from visits, drawn pages and saved signals, and nobody has been shown its order yet. The spam limit runs after both.

On the newest graded week, the new one is better on average. But for Nila's search it scores {{new_score}}, where the live one is perfect. All it did was bring up Ines's page.

> Think first: The new ranker's average score is higher than the live one's. Is it ready for real searches?

Not yet. One average can hide two things.

The first is missing grades. The raters read that week's lists, before Ines rose, so nobody graded her page. The measure counts it as no use, and marks the new ranker down for finding it. So before we decide, its ungraded top results go to the raters.

{{figure: missing-grade}}

One gives Ines a 3. Now the new order is perfect, and the live one earns {{live_regraded}}.

The second is who lost. Most graded searches are in the largest languages, and they carry the average. So we also read the score of each **query slice**, a group of searches such as one language, rare searches, or news.

{{figure: by-group}}

Over every search, the score is up. In Konkani, the language Nila's grandmother searches in, it's down. The new signal for meaning was learned mostly from English.

A clear drop in any slice stops the launch, whatever the average says. A set of known spam is checked the same way.

Rare searches and small languages get extra grades, or their scores would be mostly luck. Those take days and cost money. And with many slices, one will look worse by chance alone, so a small drop is graded again before it stops anything.

We fix the signal, as Go deeper shows, and no slice drops. The raters now prefer the new order. But raters are paid to read pages, and searchers aren't.

## Step 11: Let searchers pick the better ranker {#live-test}

A new ranker has to meet real people before it takes over. Give it to half of them, and half of everyone tries something untested. Give it to a small share, and that share is taken for a week while other new rankers wait.

> Think first: Raters prefer the new order. How do we find out, soon and at little risk, whether searchers do too?

First comes a dry run: the new ranker scores copies of live searches and shows nothing, which proves it's fast enough and doesn't crash.

Then let both rankers fill one page. They take turns, each adding its best page that isn't there yet, and a coin decides who goes first in each round. A good visit is a point for the ranker that placed the result. This is called **interleaving**.

Nila searches again. In round one, the live ranker goes first and places Omar, and the new one adds Ines. In round two, the new one places the shop, and the live one adds the club. Nila sees one ordinary page.

{{figure: shared-page}}

She opens Ines's page and stays, so the new ranker gets the point.

In an ordinary test, two groups of people type different searches, and that blurs a small gap. Here both rankers meet the same person and the same search, so a winner shows with far fewer searches.

That shows which order people prefer, but not what a whole day with it is like. So the winner goes on to an ordinary experiment: a small share of searchers gets it alone, for at least {{experiment_days}}, weekend included.

There we count searches that end well, and watch what must not get worse: quick returns, slow answers and complaints. {{fig:goal}} now holds every measure we've used.

{{figure: goal}}

If it wins, it goes to everyone but a few, who stay on the old ranker because some harm shows only over months.

A new design takes weeks this way. The daily retrain, the same design taught again on fresher rows, can't wait that long. It takes a shorter road: the checks of step 10, a small share for a day, then everyone. One day can't show a weekend, so the version before it stays ready to go back to.

## The final design {#final}

Here's the whole system. One part is new: the query service, which reads the search first and works out its language, its spelling and what kind of answer it wants.

{{figure: map}}

First, follow an ordinary search. Priya asks why her bread won't rise.

{{figure: flow-search}}

What she does next teaches the next model.

{{figure: flow-learn}}

And a new design earns its place.

{{figure: flow-release}}

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Say what a good result is before you name a model. Most of this round is about where the truth comes from, and how each source misleads. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: which part is yours, the time limit, who judges results |
| 9 | Steps 1 to 3: the formula, a score for an order, a model that learns one |
| 6 | Step 4: the cost of the best model, and two passes |
| 13 | Steps 5 to 8: visits as labels, the place, unseen pages, saved signals |
| 11 | Steps 9 to 11: spam, checks group by group, live tests |

Doubt clicks out loud, early. Many candidates use them as they come, and everything after that learns the old ranker's order. Expect pushes on a part that's late, on fresh news, or on raters who disagree. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

Each step fixed what one search showed was wrong.

1. Nothing learned yet: match the words, weigh the links, and sort.
2. No way to compare two orders: people's grades, with the top counting most.
3. Too many signs to weigh by hand: learn which of two pages is better.
4. A model too dear to run on every page: a light one first, then the full one on the best.
5. Too few grades: learn from how each visit went, not from clicks.
6. Counts that depend on the place: swap neighbours, and take the place out.
7. Good pages nobody sees: show a few by chance, and learn about their kind.
8. Pages that change later: save the signals as they were used.
9. Owners who copy whatever wins: a flag that no score can outweigh.
10. An average that hides things: grade what's missing, and read each slice.
11. Raters who aren't searchers: let two rankers share a page, then run an experiment.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### When a part is late {#late-parts}

The shards and their light model get at most {{light_limit}}, and the full model gets {{full_limit}}. That leaves {{last_ms}} for the last rules and slow moments.

If the full model isn't back in time, we stop waiting. The front end already has the light model's order, so it uses that. The spam limit still applies, because it runs after every model. Nila gets a slightly worse page, on time, and we count the miss.

{{figure: timeout}}

If a shard is slow, we ask its copy on another machine. If that's late too, we answer without it, and its pages are missing from that one search.

If the full model is late on most searches for several seconds, we stop calling it for half a minute. Then we try a few searches, and bring it back if they're answered.

### A model that reads the page {#reads-text}

Our trees read signals about a page. A large language model can read the page itself, beside the search. It's the best we have at meaning, and by far the dearest.

It can be a third pass, on the top few pages only. Its time has to come out of the full model's {{full_limit}}, and it needs special processors at every peak.

Or it can work where nobody waits. Let it grade millions of old results overnight, check it against the raters, and teach our trees from its grades. Try that first. Either way, it has to win its own live test.

### News that is an hour old {#fresh}

A bridge closes, and people search for it. The best page was written an hour ago. It has no links and no visits, so every signal we trust holds it down.

When searches for the same words jump, and new pages about them appear, the query service, which works out what a search wants, marks it as wanting fresh pages. That mark is a signal, and so is a page's age. The trees learn that age matters when the mark is there. A rusty chain never gets it.

A count that doesn't exist yet is marked missing, never zero, because zero says "nobody cared". And age runs from the last real change to the text, since anyone can print a new date. The light model has to read age too, or it drops the new page first.

### One ranker for many languages {#small-languages}

A model for each language sounds fair, but Konkani has too few grades and visits to teach one. So we share one model, and give it the language as a signal. Words differ between languages, but "opened and stayed" means the same in all of them. The signal for meaning must work across languages, so that "rust" in one sits close to "rust" in another.

That's what broke in step 10. The new meaning signal had seen little Konkani text. We trained it again on pairs of pages that say the same thing in two languages, and bought extra Konkani grades. A language gets its own model only if a test shows that it wins.

### When raters disagree {#raters}

Two people grade each page. When they're close, we take the average. When they're far apart, a third one settles it.

If raters keep disagreeing on one search, the search itself may be unclear. "Chain" could mean a bike, a shop, or a necklace. Such a search counts for less in the score.

Guidelines change as well, so we keep the version with each grade, and never compare scores across two versions.

When grades and visits disagree over a whole kind of search, people read a sample. Either our rule for a good visit is wrong there, or the guidelines are.

### A page's past feeds its future {#past-visits}

How a page did in the past is one of the best signals there is. But pages the ranker put high were visited more.

So don't give the model the raw count. Give it good visits divided by what those places would usually earn. A page in third place that does as well as third places usually do scores one. Cap it for pages with few visits, and mark it as missing for new ones.

The ceiling of step 6 is a trade. One over the chance of being drawn would make a visit count {{draw_weight}}, and one lucky visit could swing the whole model. So drawn pages count for their place alone.

They can still be compared, since each had the same chance and the same place. The price is that the model believes rarely seen pages less than it should.

Save every chance when the page is shown. Once the ranker has changed, nobody can work it out.

### A spam trick nobody has seen {#new-trick}

A new trick has no name, so no check looks for it. What shows first is its shape: many pages from young sites climb at once, for common searches, and people come straight back.

An alarm on that goes to reviewers. They read a sample, and write a rule the same day, with an owner and an end date. The pages they found join the set of known spam, so every later model is tested on them.

Honest pages get caught too, so people check a sample of each rule's flags by hand. In small languages reviewers are few, so tricks last longer there. Say so, instead of promising the same everywhere.

### When the model goes stale or wrong {#going-stale}

Words, pages and tricks move on, so we train the same design again each day. Each day we also compare the live signals with those in training: how they're spread, and how many are missing. A signal that moved a lot is often the first sign of trouble.

If the logs stop, searches carry on as before. But no new model goes out, since its rows would have a gap.

If a new model is wrong, the charts show it in minutes. Its scores bunch up, or the results change far more than they did in testing. Then the rankers load the version before it, light and full together.

{{figure: roll-back}}
