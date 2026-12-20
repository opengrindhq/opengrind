## The question {#question}

Build a search system for a video platform where people type a phrase and get back the moment in a video where it is said or shown, not just the video title. Videos are long, uploaded constantly, and vary in language and quality. Cover the goal and what a good result looks like, how you would extract searchable information from video and audio, how you would rank moments against a query, how you would evaluate results, and how new uploads become searchable quickly.

{{figure: question}}

We'll follow one search. Ana's washing machine has stopped mid-wash, full of water, with E21 on its display. At 20:00 she types "washing machine E21 not draining".

At nine that morning, Ravi uploaded a twenty-minute repair video, filmed in a noisy laundry room. At 0:30 he describes her problem in her own words: "my washing machine shows E21 and it is not draining".

At 7:40 he kneels, opens a small door at the bottom, and unscrews the pump filter. He says "open this, turn it slowly, keep a towel ready". A sticker on the door reads PUMP FILTER.

Ana wants 7:40. We'll build her page with every design, and watch where she lands.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What does a result look like? | A moment: a video, the second it opens at, and a thumbnail from that second. A page shows {{results_per_page}}. |
| How many searches and videos? | About {{searchers_per_day}} search on a usual day, {{searches_per_day}} in all, over {{videos}}. Uploads come to {{uploads_per_day}}. |
| How fast must a page come back? | Within {{latency_budget}}, inside our servers. |
| How soon must a new upload be searchable? | By its speech within {{speech_ready_min}}, and fully within {{visual_ready_hours}}. |
| Which languages, and how good is the audio? | Many languages, and poor audio is common. For about {{low_resource_pct}} of uploads, the speech text can't be trusted. |
| What exists today? | Word search over titles and descriptions. It returns whole videos. |
| Can people grade results, and can we test on real searchers? | A small team grades {{rated_pairs_per_day}}. Experiments may use a share of searchers, for as long as needed. |

So we build a search that returns the moment inside a video that answers the phrase, opened at its second. It finds moments that are said, written on screen, or only shown. A new upload becomes searchable soon after it arrives. And the search learns what a good moment is from what searchers do, and tests a new ranker safely.

What does doing well mean? A click isn't the goal, since a good thumbnail gets clicks on a bad moment. We want searchers who land on the right second and keep watching, as {{fig:goal}} shows.

{{figure: goal@online}}

A page comes back in time, even at the busiest hour. And poor audio or a less common language still gets found, through other text and pictures.

We leave out building the speech recogniser itself. Recommendations, ads and the home page are someone else's, and so are the upload pipeline and its policy checks.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{latency_budget}} for a page.** Only cheap work can touch many moments. The costly model reads a few hundred at most.

**{{segments_total}} in the library.** Step 2 cuts each video into short moments, and there are that many. No model can read them all for one search. So cheap paths find candidates first, and the indexes are split over many machines.

**{{speech_ready_min}} until a new upload is found.** An upload can't wait for a nightly build. New moments need an index that takes them at once.

**{{low_resource_pct}} of uploads with speech text we can't trust.** Speech can't be the only source of words, and every word has to carry how sure we are of it.

{{all-numbers}}

## Step 1: Search titles and descriptions {#titles}

Ana types "washing machine E21 not draining", and a page must come back within {{latency_budget}}. Nothing has been trained yet. The logs say which video was clicked, never which second answered.

> Think first: Nothing has been trained yet. What can answer Ana's search today, and what does she get?

Start with the search the platform already has. It keeps an **inverted index**: a list, for each word, of the places that hold it. Here a place is a video, and the words come from its title and description.

The search service looks up each of Ana's words. It scores each video by how many of her words it holds, with rare words counting more. It adds a little for how popular the video is, and returns the top ten.

There are {{videos}}, but reading a few words' lists is cheap. So this fits the page's time with room to spare.

Ravi's title is "Washing machine not draining? Fix it at home". It holds four of Ana's five words, all but E21, and it comes third. She taps it.

{{figure: lands-at-start}}

The video opens at 0:00. The fix is at 7:40 of twenty minutes, so she drags the slider and guesses.

This search needs no training, and anyone can see why a video came back. It stays to the end of this design, for two jobs. It's the fallback when a later part is down, and it's the bar every later design must beat.

But its answer is a whole video, opened at its start. Only the few words in a title or a description can be found. Nothing in a title says where in the video the answer is, and most of what Ravi says is never searched.

## Step 2: Cut each video into moments {#moments}

Ana lands at 0:00, and the fix is at 7:40. The answer she wants is spoken inside the video, and a title can't point at a second.

> Think first: The answer is spoken at 7:40. How does a search return that second instead of the whole video?

Make the result a moment, not a video. Speech recognition turns each upload's audio into words. It also keeps the second each word was said, which gives a **time-aligned transcript**: the words of the audio, each with the second it was said.

Then we cut the video into segments of about {{segment_seconds}}, each ending where a sentence ends. A segment is one moment. Its words go into the same kind of inverted index, under a key made of the video and the second the segment starts. Like the title index, it's built in a batch.

{{figure: ravi-minutes}}

A result is now a video, the second it opens at, and a thumbnail from that second. Ravi's video becomes 60 segments. All five of Ana's words sit in the 0:30 segment, where Ravi describes her problem.

So she lands at 0:30, seven minutes closer than before. But that's the complaint, not the fix. The 7:40 segment holds none of her words.

Why not cut every video into one-minute pieces? It works, but a cut can split a sentence, and a minute can hold several answers. And storing the whole transcript with the video doesn't help: the words match, but the result still opens at 0:00.

The price is size and work. The index now holds {{segments_total}}, instead of one entry a video. Every upload must be transcribed too, which keeps accelerators, the chips that run the models, busy all day.

And the audio at 7:40 is poor. Under the noise of the machine, the recogniser heard "turn the cat".

## Step 3: Read the screen, and doubt what was heard {#screen-text}

For about {{low_resource_pct}} of uploads, the speech text can't be trusted. Noise, music, accents and languages the recogniser knows badly all spoil it. Ravi's 7:40 is one of these: its text says "turn the cat", and the most useful words there are on a sticker.

> Think first: The speech text at 7:40 is mostly wrong. What else can tell the index what that segment is about?

Gather a segment's words from every source, and keep how sure we are of each. The recogniser gives every word a confidence, a number for how sure it is. A word it was unsure of counts for little in the index.

Text on the screen is a second source. A frame is taken every few seconds, and **OCR** reads it: software that reads printed letters in a picture. Ravi's sticker says PUMP FILTER, and OCR reads it clearly.

The title and description are a third source. They belong to every segment of their video, at a low weight. So a word's weight in the index comes from where it was found, and from how sure we are of it. It takes the place of step 1's plain count.

{{figure: minute-seven}}

Now the 7:40 segment holds "pump filter", sure, and "turn the cat", unsure. A search for cats counts it for little. A video in a language the recogniser barely knows still has its title, and whatever is written on screen.

Why not trust the transcript like any other text? Then wrong words match the wrong searches, and the right ones are missing. And leaving poor-audio uploads out would hide about {{low_resource_uploads}}, most of them in the languages the recogniser knows worst.

Reading frames is more accelerator work for every upload. And title words sit on all 60 segments alike, so they can't choose a second by themselves.

One gap is left. Ana never typed "filter". The words at 7:40 now describe her answer, and they still share none of her words.

## Step 4: Find moments by meaning, not only words {#meaning}

Ana typed "not draining". At 7:40 the words are "pump filter" and "towel", and the picture is water pouring out. It's her answer, and the word index never returns it.

> Think first: The right moment shares none of Ana's words. How could a search still find it?

Add a second path that matches meaning. An **embedding** is a list of numbers, a vector, that a model makes from a piece of text or a picture. Texts that mean the same get vectors that lie close together.

Two models make these vectors, one for text and one for pictures. They're trained together, so both land in one shared space, the space of meaning. A search's words can then sit close to a picture of the answer.

A segment's word vector and its frames' vector are averaged into one. So each segment gets one vector, and each search gets one from its words. The text model is trained on many languages, so a search in one can land near a moment spoken in another.

Comparing Ana's vector with every segment's would take far too long. So a vector index finds the {{path_candidates}} closest to hers without comparing every one. It links each vector to a few close ones, and a search walks those links. It's approximate: it skips most of the library, and misses a few close ones.

The word path still returns its own {{path_candidates}}. Then the two lists are merged, and a moment found by both is kept once.

| Option | Verdict |
|---|---|
| Words only | Breaks: it never returns 7:40, or any moment that answers in other words |
| Meaning only | Breaks: a vector matches a code like E21, a part number or a name only loosely. Exact words find those far more reliably |
| Both paths, merged | Our pick |

Once Ravi's video is in the vector index, Ana's vector lands near 7:40, among the fixes in other videos. The word path brings 0:30 and other complaints.

{{figure: two-lists}}

Merged, about {{merged_candidates}} go on, and both of Ravi's moments are among them.

Synonyms added to the query would help a little. A list can link "drain" and "empty". But no list links "not draining" to "pump filter", or to a hand on a cap.

The cost is memory and time. The index, words and vectors together, fills {{index_served_bytes}} with every serving copy, the copies kept to share the load. It's split over many machines, each holding one part, called a shard.

And linking {{segments_total}} vectors to their neighbours is a long batch job, so the vector index is built once a night, and the word index with it. Each build is made on spare machines and swapped in, so that room is paid for too.

Ravi uploaded this morning, and tonight's build hasn't run. So neither of his moments can be found yet.

## Step 5: Make an upload searchable within minutes {#fresh}

Speech search must work within {{speech_ready_min}} of an upload. With a nightly build, Ravi's morning video waits until tomorrow, and so does every clip of today's news.

> Think first: Ravi uploaded at 09:00, and the indexes are rebuilt each night. How does Ana find 7:40 at 20:00?

Keep a small fresh index beside each big one, and send every search to both. That's a **delta index**: a small index beside the big one, that takes new entries at once.

As an upload's audio arrives, it's transcribed in chunks. Each finished segment goes straight into the small word index, and a vector made from its words goes into the small vector index.

Speech comes first, because it's cheap and holds most of the words people search for. An average video takes {{speech_work_s}} of accelerator time to transcribe. Frames are read later, within {{visual_ready_hours}}, and then the segment's vector is replaced by one from its words and frames.

Each night the day's segments move into the big indexes, and the small ones start empty.

{{figure: upload-day}}

Ravi's twenty minutes of speech take under half a minute of accelerator time. By 09:05 his 60 segments are in the small indexes, by words and by a vector from words alone.

By 10:00 his frames are in too. At 20:00, Ana's search finds 7:40 in the small vector index.

Why not rebuild the vector index every hour? Each build relinks all {{segments_total}} just to add an hour of uploads. And even an hourly build misses the {{speech_ready_min}} target.

Why not add new vectors straight into the big vector index? Some vector indexes take inserts, but each one links into a web of {{segments_total}} while it serves searches, and deletes leave holes. Its quality drifts until the next rebuild. A small index that empties each night keeps that work small.

Why not wait for the frames before indexing anything? Speech is ready in minutes and frames within the hour, so every upload would hide for longer than it needs to.

Every search now asks twice as many indexes. The small ones grow to {{fresh_index_bytes}} by the end of a day, all kept in memory. And for its first hour, a segment's vector knows only its words.

Now both 0:30 and 7:40 are among Ana's candidates. One comes with a word score, the other with a distance. Which goes first?

## Step 6: Say what a good moment is {#good-moment}

Ana's list holds 0:30, found by words, and 7:40, found by meaning. A word score and a distance can't simply be added. Any blend we write by hand gets some searches wrong, so to learn the order, we need to know which results worked.

> Think first: Ana opened 0:30, left, and found 7:40 herself. What should each of those moments teach the next ranker?

Here's Ana's evening, on a page ordered by a blend we wrote by hand. 0:30 is first. She opens it, leaves after six seconds, drags to 7:40, watches three minutes, and closes the app.

{{figure: ana-watch@session}}

What should count as a good result?

| Option | Verdict |
|---|---|
| A click on the result | Breaks: it says the thumbnail worked, and nothing about where she landed |
| Minutes watched in the video | Breaks: autoplay and long videos win, whatever second they opened at |
| Graders only | Works at a cost: clean, but far too few to train on, and slow to follow new searches |
| Kept watching from the moment, with no new search | Our pick |

So a moment is good when the searcher opens it, keeps watching for {{good_watch_seconds}} or more from where it opened, and doesn't search again. That watching is the **dwell time**: how long someone keeps watching after they land.

A moment is bad when it was opened and left quickly, followed by a new search, or shown and never opened. Bad rows are many, so training keeps {{negatives_per_positive}} for each good one, drawn at random.

When someone drags inside the video and settles, the second they settle on is good too, even if it was never on the page.

{{figure: ana-watch}}

A click label calls 0:30 a success. Ours calls it bad, and calls 7:40 good, though that was never on her page.

The search saves what it knew about each moment it showed. It also saves the other candidates from the same videos, since a second she drags to, like 7:40, was never on the page.

All of it is saved under the search's request id, an id given to each search. Once the session ends, the label joins that record. Go deeper shows what goes wrong when these numbers are looked up later instead.

A small team also grades {{rated_pairs_per_day}} pairs of a search and a moment. That's a clean set to check against, though far too small to train on.

Labels exist only for moments people met. An answer that takes five seconds, such as a name, looks bad under this rule; Go deeper covers it. And the label waits for the session to end.

We now get about {{good_clicks_per_day}} from pages, and more from drags, each with what the search knew. Nothing learns from them yet.

## Step 7: Learn the order from watches {#learn-order}

The labels say 7:40 beat 0:30 for Ana. A blend written by hand can't learn that from millions of searches. A model can.

> Think first: We have labelled rows. What model orders Ana's list, and what does it read?

Train a model to put good moments above bad ones for the same search. That's **learning to rank**: training a model to put good results above bad ones for the same search. Each row is one moment for one search, with what the search knew then and its label.

The model reads a few dozen numbers about each moment:

- the word score and the vector distance
- how sure the speech was
- where the moment sits in its video
- whether its language matches the search
- how past searchers watched from it

It also reads the place the moment was shown at, since place one gets opened more, whatever it holds. When serving, that input is set to one value for every moment, so the place can't lift a moment. A dragged-to second was never shown, so its row gets that same value. Go deeper says more.

The model is boosted trees: many small decision trees whose answers add up, each one fixing the mistakes of those before. They score a moment in a few hundredths of a millisecond, so the whole merged list fits.

Why learn from pairs instead of scoring each moment alone? A score that's right on average can still put two moments in the wrong order for one search. And the order is all the page shows.

Now run the trees on Ana's list. Ravi uploaded this morning, so almost no watches from 0:30 or 7:40 are counted yet. The trees lean on the word score, and 0:30 comes first.

{{figure: tree-order}}

7:40 is close by meaning, but its speech is unsure and nobody has watched it yet. It comes fourteenth, off the page.

The trees see each fact as a number. They can't read "not draining" beside "unscrew the cap", so a new video depends on scores made for words. And every row still comes from a moment someone met.

Something has to read Ana's words and the moment's together. Models that do are far slower than trees.

## Step 8: Spend the slow model on the best few {#two-stages}

A model that reads the search and the moment together can tell a fix from a complaint. It costs {{heavy_score_ms}} for each moment.

On the whole merged list, that's {{reader_all_ms}}, shared over the {{rank_parallel}} one search's ranking gets.

Ranking has {{ranking_budget_ms}}. More cores would make it fit: {{reader_all_parallel}} for each search.

But every search pays for them. At the busiest hour, ranking would need {{reader_all_cores_planned}}. And a search spread over more cores waits on the slowest of them.

> Think first: The reader ranks Ana's list best, but on the whole of it, it's slow and costly. Where does it go?

Rank in stages, each cheaper per moment than the next. That's **cascade ranking**: a cheap model on many, and a costly one on the few it keeps.

The trees score every moment of the merged list, and keep the best {{rerank_count}}. The reader, a small model, reads the search's words beside each moment's words and frames, and scores only those. A larger model teaches it offline, so it's quick enough for that many.

Last comes a short set of page rules, such as at most two moments from one video, or from copies of one video.

| Option | Verdict |
|---|---|
| The reader on the whole merged list | Works at a cost: it fits only with more cores a search, and needs {{reader_all_cores_planned}} at the busiest hour |
| The trees alone | Works at a cost: fast, but new moments like 7:40 stay off the page until watches pile up |
| The trees on everything, the reader on their best few | Our pick |

{{figure: funnel-time}}

Each stage takes a count in, a count out and some core time. Shared over the cores one search gets, the whole of ranking now takes {{ranking_wall_ms}}.

For Ana, 7:40 is fourteenth for the trees, well inside the reader's share.

The reader has learned from millions of other searches that a search for what's wrong is answered by hands at work. So it puts 7:40 first. 0:30 comes second, and the page rules allow it.

Why not skip the paths, and run the reader on every segment? One search would need {{full_scan_cores}}. And a reader made small enough for the whole list fits, but loses the reading that put 7:40 first.

A moment the trees put below their cut never meets the reader. So on a small sample of searches, the reader also scores the whole merged list offline. We count how often its best moment was inside the trees' cut. The reader also learns only from moments the trees passed on.

Ranking needs about {{ranker_cores_planned}}, planned with room for the busiest hour. That's a fraction of what the reader on everything would need.

One gap is left. A moment low in the reader's order is never shown, so it never gets a row.

## Step 9: Show a few moments the ranker wouldn't {#never-shown}

Rows come only from moments that were shown, or dragged to. Picture a fix like 7:40 in another video, with no complaint before it to land on first. The ranker puts it thirtieth, nobody meets it, and no row ever says it was good. The next ranker learns from the same rows, and puts it thirtieth again.

{{figure: below-the-page@hidden}}

> Think first: A moment the ranker always puts thirtieth may be the best one. How would we ever find out?

Give a few places away by chance. On {{exploration_pct}} of searches, one moment from places 11 to 50 of the reader's order is drawn at random. It's swapped into a random place on the page, and the chance of that draw is saved with the page.

That's **exploration**: showing a few results by chance, to learn about the ones we would never show.

| Option | Verdict |
|---|---|
| Wait for more data | Breaks: more data holds more of what the ranker showed, and still nothing about the rest |
| Have graders grade the whole merged list | Works at a cost: clean, but {{rated_pairs_per_day}} is far too few to cover the moments that are never shown |
| Swap in the eleventh, the one just below the page | Breaks: we learn about the edge of the page, and nothing about the thirtieth |
| Swap at random, and save the chance | Our pick |

A swapped moment's row is weighted by one over its chance. Over many searches, the swapped rows then count as if every moment in places 11 to 50 had been shown.

One row's weight is large, so it's noisy. In training that weight is capped, so one odd row can't swing the model. Tests count it in full.

{{figure: below-the-page}}

Here's one. A fix with noisy audio sits thirtieth, and it's drawn into place seven. A searcher watches four minutes of it, and its row counts as {{swap_weight}}.

Its place is saved too, and the place input of step 7 takes its share.

The draw must be chance alone. Swapping in the ones that look nearly good teaches us only about those. The same swaps also move moments between places, which shows how much the place alone adds. Go deeper uses that.

Some pages are a little worse. If no swapped-in moment were ever watched, the swaps would cost about {{explore_watches_at_risk}}, the watches of an average shown moment. A swap into the top places costs more than that. Beside the {{good_clicks_per_day}} that pages bring, that's small.

Swaps only reach the reader's order. Below the trees' cut, step 8's sample and the graded pairs of step 10 keep watch.

A new reader, trained with these rows, beats the old one on the graded pairs. Do we switch everyone to it?

## Step 10: Let real searchers judge a new ranker {#live-test}

The new reader wins on the graded pairs. But graders judge whether a moment answers, not whether people stay. And most graded pairs are in a few languages. Switched on for everyone, it could hurt searches in Tamil, and the average would hide it.

> Think first: The new reader wins on graded moments. What could still go wrong on real searchers, and how would we see it?

Judge it offline first, on graded pairs drawn from the whole merged list, not only the page. Are the moments graded best higher in its top ten? Replaying old pages can't answer that, since they hold only what the old ranker chose.

Then test it on searchers, before everyone gets it. That's an **A/B test**: an experiment that gives two groups of people two versions, and compares them.

A stable hash of the account puts each searcher in one arm for the whole test, so one person never meets both rankers. Each arm takes {{arm_pct}} of searchers. We compare successful searches per searcher, and watch guardrails, numbers that must not get worse:

- searching again
- time to the first good watch
- page time
- results by language and by audio quality
- how often new uploads reach a page

Searching again is also part of the label the reader trained on. So it can't judge alone, and the graded pairs decide beside it.

Over {{experiment_days}}, each arm sees about {{experiment_searches}}. In total the new reader wins: more successful searches per searcher, and fewer searches tried again.

{{figure: arm-results}}

Split by language, Tamil searches are tried again more often in its arm. Tamil is a small share of each arm, so that gap is read once the whole run is in, and it holds. The new reader goes back for more Tamil graded pairs, and the old reader keeps serving.

Why not split searches at random, instead of searchers? Then one person meets both rankers in one evening, and their second search is shaped by the first.

Not every change needs an experiment. A routine retrain, with the same inputs, passes the offline gates and a shadow run, where it scores live searches beside the live ranker without serving. A new model or a new path also needs the live test.

The test runs whole weeks, since people search differently on different days of the week. The total is clear well before that. Smaller slices than Tamil, such as a rare language on poor audio, need the whole run or longer.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. First, Ana's search that evening.

{{figure: flow-search}}

Then Ravi's upload, that morning.

{{figure: flow-upload}}

And Ana's evening teaches the next ranker.

{{figure: flow-learn}}

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on what makes this search different from any other. That's what a result is, where its words come from, what a good moment is, and what the ranker never sees. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: a moment as the result, the time for a page, how fast uploads must be found |
| 10 | Steps 1 to 3: titles, moments, screen text and doubtful speech |
| 9 | Steps 4 and 5: meaning, and new uploads within minutes |
| 10 | Steps 6 to 8: the label, the trees, the reader |
| 10 | Steps 9 and 10: swaps by chance, and a live test |

Say early that a good result is a second, not a video, and that a click isn't a good moment.

Expect a push on a feature looked up too late, on a new vector model, on a surge of uploads, or on answers that take seconds. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with the title search, and let Ana's search break each design in turn.

1. Nothing trained: an inverted index over titles, which returns whole videos.
2. The answer is a second: cut videos into moments, with a time-aligned transcript.
3. Poor audio: read the screen, and keep how sure we are of each word.
4. No shared words: a second path that finds moments by meaning.
5. A nightly build: a small fresh index beside each big one.
6. Which result worked: a good moment is one people keep watching, with no new search.
7. Two scores that can't be added: trees that learn the order from those labels.
8. A reader too slow for the whole list: rank in stages.
9. Moments nobody meets: swap a few in by chance, and save the chance.
10. A ranker that wins on graded pairs: test it on searchers, slice by slice.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### Rows built from what the search knew {#as-served}

Every number in a training row is the one the search used, saved under its request id. It's never looked up when the row is built.

A week after Ana's search, Ravi's video is popular. Look its watch count up then, and her row says 7:40 was already well watched when she searched. The model learns to trust watch counts more than it should, and new videos lose.

The way a number is counted can change too. So each day we take a sample of searches, work out their numbers again as of their own time, and compare. A number now counted another way shows up as a gap.

### Where a moment was shown {#place-effect}

A moment shown first gets opened more than the same moment shown eighth. That's **position bias**: people open the first places more, whatever they hold. So a moment shown first looks better in the rows than it is.

Training gives the model the place each moment was shown at, so the place takes the blame for its share. When serving, that input is set to one value for every moment.

How much does a place add? The swaps of step 9 answer it. The same kind of moment lands at different places by chance, so the difference in good watches between places is the place's own effect.

### Testing on graded moments {#offline-tests}

The first gate is offline, on graded pairs. **NDCG** is a score for a ranked list that counts good results more the higher they sit. We read it on the top ten, since that's what a page shows.

{{figure: goal}}

We read more than one number:

- how often each path, and the merged list, holds the graded best moment
- how far the second a result opens at is from the second the grader chose
- every number by language and by audio quality, since an average hides harm

The graded pairs are drawn from the whole merged list, not only the page. Pairs drawn from pages would only grade what the old ranker chose, and favour it.

### Changing the vector model {#new-encoder}

A better model for vectors arrives. Its vectors can't be compared with the old ones: a search vector from one and a segment vector from the other mean nothing together.

So the new index is built beside the old, and memory doubles while both stand. The model that turns searches into vectors and the index it matches switch together, in one step.

Redoing the library needs no speech recognition. The new model reads each segment's stored words and frames. On the accelerators the speech fleet leaves idle, that takes about {{backfill_days}}.

Each segment keeps the version of the model that made its vector, so one the work missed shows up before the switch. Until then, new uploads get a vector from both models.

### When uploads surge or a part is down {#surge}

A big event doubles uploads for a day. Uploads wait in a queue, a line of work for the fleet to take in order, and speech goes first. Frames wait, since a segment is already searchable by its words.

The fleet is planned for the busiest hour: {{speech_accels_planned}}, against {{speech_accels}} busy on average. An alarm watches the age of the oldest upload in the queue, not its length.

If the vector index is down, the search answers from word matches alone, and the page still comes. If the ranker is down too, the word matches come in the title search's order. The searcher sees fewer good moments, never an empty page.

### Answers that take seconds {#short-answers}

Some answers are short. A search for a person's name is answered in five seconds, and then the searcher leaves happy. Under our rule, that looks like a bad moment.

For such searches, no new search is the stronger sign. A searcher who leaves and doesn't search again probably found it. Graders cover these searches too, so we can see if the rule misjudges them.

Autoplay is the opposite trap: a video that runs on while nobody watches. A watch counts only while the app is in front, and the searcher has touched it lately.
