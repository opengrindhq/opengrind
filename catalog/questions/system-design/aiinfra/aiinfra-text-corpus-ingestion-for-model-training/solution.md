## The question {#question}

A company trains large language models on text. Build the pipeline that turns raw text from many sources into a clean training corpus. It holds trillions of tokens, and is cut again every few days as sources change and rules improve. Training runs read it fast. The team must know where every document came from, and must be able to build any past snapshot again.

{{figure: question}}

A few words first. A **token** is a piece of a word, the unit a model reads; a tokenizer turns text into token ids, small whole numbers. The **corpus** is all the text a model trains on. A **snapshot** is one cut of it, the exact sequence of token ids a run reads. A **training run** is one model learning from a snapshot, on accelerators, chips built for a model's arithmetic. A **batch** is one delivery from one source.

We'll follow one news article. Harbourline is a news group with a large archive, and one of the sources that deliver a batch of documents every day. Batch sizes vary; a million documents is a typical one. On Monday, Harbourline's batch holds an article: the old lighthouse at Penhallow opens again.

The same article reaches us twice more. Wirefold, a feed that resells news, sends it with its own header, menu and footer. A mirror site sends it with a third frame. The extractor that pulls text out of a page often misses parts of a frame, so the three texts are not quite the same.

Ravi, on the data team, cuts a new snapshot of the corpus a few times a week. Kestrel is a training run on thousands of accelerators, and it reads one snapshot for weeks. Later, Tinkerboard, a forum, sends a delivery with its text encoding broken, and one of its users asks for a post to be removed.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What are the sources, and how much is there? | Web crawl output, public code, licensed books and papers, forum dumps. The raw store holds {{raw_docs}}, about {{tokens_per_doc}} each. {{sources}} each deliver about one batch a day, typically {{batch_docs}}. |
| How often is the corpus cut? | A few times a week, more when the data team is trying new rules. A cut takes in everything accepted up to the day before. |
| Does rebuilding a snapshot mean the same documents, or the same bytes? | The same bytes, except that anything removed since comes back as blanks. Two runs are compared on it, and an audit may ask for a snapshot from a year ago. |
| Can a document have to come out after it is in? | Yes, when a licence ends or a person asks. It must leave future cuts, and every snapshot still being read, within a week. |
| Who reads the output, and how? | Training runs on thousands of accelerators. They want token ids in a fixed shape, and must stop and resume at an exact place. |
| How much of the text is copied? | About a quarter of documents are exact copies of another. Many more are the same page in a different frame, and some page templates repeat millions of times. |
| What do compute and storage cost? | A core-hour is {{core_price}}, and the batch pool has {{pool_cores}}. An accelerator-hour is {{accel_price}}. A terabyte kept a month is {{tb_month_price}}. All round figures. |

So we build a pipeline that takes each delivery in once and keeps it as it came, with a record of where every document came from.

It removes exact copies and near copies, scrubs personal details, and filters for quality and safety. It writes snapshots as files of token ids that any later build makes again, byte for byte, apart from blanks where something was removed since. It catches a bad batch before any run reads it, and removes a document without breaking runs already reading.

How well? A cut finishes in hours, so Ravi can cut a few times a week. Every document a run read can be traced to its source and to the rule that kept it. A removal reaches every snapshot still read within a week.

We leave out crawling the web, whose output is just one more source. How a run weighs one source against another is the training team's choice; a cut can carry weights they give. How fast readers pull files onto accelerators, and images, audio and video, are out too.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{raw_docs}} in the raw store.** Far too many to compare in pairs, or to run a large model over each one.

**{{annotate_core_h}} to read them all once.** Pulling text out of every raw page and measuring it is days of the whole pool. So it is done once and kept, never once per cut.

**{{kept_tokens}} in a snapshot.** After every filter, this is what Kestrel reads. Its size decides whether we keep copies of old snapshots or build them again.

**{{batch_docs}} in a typical batch.** A batch that large barely moves its averages by chance. So when a batch's averages move, it is rarely chance.

{{all-numbers}}

## Step 1: Keep every delivery as it came, once {#raw}

Harbourline's fetcher sends Monday's batch, loses the reply, and sends it again. A year from now someone will want Kestrel's snapshot back, and the lighthouse page may be gone from the web by then.

> Think first: Harbourline's delivery arrives twice, and next year the page may be gone. What do we store, and how do we know it is the same delivery?

{{figure: resend@twice}}

Keep everything as it came. The raw store is an object store, a service that keeps files by name, cheaply and for good. We name each object by a hash of its bytes, a short fingerprint that two different files never share in practice.

The same object sent twice gets the same name, so it is stored once. This is a **content hash**: a hash of an object's bytes, used as its name.

The delivery itself is a row in the catalog, a small database. The row is unique on Harbourline's own delivery id, and it keeps the source, its licence, the fetch time, and the hashes of the objects. Here's what happens:

1. Delivery 2291 arrives at 06:00. The fetcher stores each object under its hash.
2. It commits batch row 2291 in the catalog.
3. The retry arrives at 06:04. Its objects already exist under the same names.
4. Committing row 2291 again finds the row, so the retry stops there.

{{figure: resend}}

Raw is never changed, and never deleted except by a removal (step 11).

| Option | Verdict |
|---|---|
| Keep only the cleaned text | Breaks: a better extractor next month has nothing to read, and the page may be gone |
| A new batch for each arrival | Breaks: the retry becomes a second batch, and every document in it counts twice |
| Raw objects by hash, one row per delivery id | Our pick |

The cost is the biggest standing bill we have. The raw store is {{raw_store_bytes}}, {{raw_month_cost}} a month.

And it grows: {{raw_day_bytes}} a day, about {{raw_growth}} a year.

Raw pages are HTML, PDFs and files, not text. Every cut needs the text, and facts about it.

## Step 2: Read each document once, and keep the facts {#measure}

The simplest cut reads the whole raw store, pulls the text out and cleans it. That takes {{annotate_core_h}}, which is {{pass_hours}} on the whole pool. Ravi cuts every two or three days, so cuts would run into each other.

> Think first: Reading the whole raw store takes days. What does a cut actually need from it, and what can it reuse?

A cut doesn't need the pages. It needs the text, and a few facts about it to decide with. So we read each raw document once, with an annotator, and store what it finds.

The annotator pulls out the text and scrubs personal details, such as emails and phone numbers. It hashes the text, and stores it with facts: its language, its length, its share of symbols, its share of repeated lines. This is **annotation**: facts measured once about each text and stored, never a kept-or-dropped verdict.

Facts are keyed by the text's hash. A text that arrives a thousand times is measured once, so exact copies fall out here, a quarter of everything. A day of deliveries takes {{daily_minutes}} of the pool.

{{figure: facts@row}}

The facts are measures, never verdicts. We store "4% of its lines repeat", not "kept". A verdict is a rule applied to a measure, and rules change every cut.

Ravi's rule on Wednesday drops texts with more than a third of their lines repeated. Friday's rule says a quarter. Both read the same stored number for the lighthouse article, and neither touches the page again.

{{figure: facts}}

| Option | Verdict |
|---|---|
| Run the whole pipeline again each cut, on more machines | Breaks: pays the full pass every cut |
| Store each document's verdict, kept or dropped | Breaks: Friday's rule needs the measure behind Wednesday's verdict |
| Store text and measures once, and let each cut decide | Our pick |

The cost: the text and facts are kept, {{text_bytes}} of text for one extractor version. A new extractor version means a new pass over raw, {{annotate_cost}}.

Exact hashes find exact copies only. Wirefold's copy of the lighthouse article has a different header, so its hash differs.

## Step 3: Give each text a short signature {#signature}

The three copies of the lighthouse article differ only in their frames, and their hashes all differ. To find them, we'd compare texts. But every text against every other is {{all_pairs}}. Even at ten million comparisons a second on each core, the pool would take {{pairs_years}}.

> Think first: Wirefold's copy has a different header. What could it share with Harbourline's that a whole-text hash can't see?

First, make one comparison cheap. Cut each text into runs of five words in a row, called shingles. Two texts are alike in the share of runs they share, out of all the different runs between them.

Take two sentences: "the old lighthouse at Penhallow opens again on Saturday", and the same ending "on Sunday". Each has 5 runs. They share 4 of 6 different runs, so they are two thirds alike.

{{figure: runs@sentence}}

{{figure: runs}}

The real copies are {{article_words}} of article with about {{frame_words}} of frame left on each. Two copies are {{copy_sim}} alike. But a text has hundreds of runs, and comparing run lists is slow.

So we keep a short **MinHash** signature of each text instead. A hash function turns a run into a number that looks random. A seed is a starting value; each seed gives a different hash function. Take {{sig_hashes}} seeds. For each, hash every run of the text and keep the smallest number. The signature is those {{sig_hashes}} smallest values.

Why does it work? Go back to the two sentences and their 6 different runs. Under one hash function, each of the 6 is equally likely to get the smallest number of all. In 4 cases of 6 it is a shared run, and then both sentences keep that same value. So each value agrees with a chance equal to how alike the texts are, and the share that agree estimates it.

{{figure: signature}}

The annotator works out the signature in the same pass, and stores it: {{sig_bytes}} for every unique text.

| Option | Verdict |
|---|---|
| A hash of each paragraph | Breaks: a template with one product name changed in each paragraph matches nothing |
| Embeddings from a model | Works at a cost: an accelerator per text, and still pairs to compare; kept for paraphrases (Go deeper) |
| A signature of runs of words | Our pick |

The cost: a signature is an estimate, with an error. Paraphrases and translations share few runs, so they are missed. The run length and the seeds belong to the annotator's version.

A signature makes one comparison cheap. There are still {{all_pairs}} of them.

## Step 4: Group texts by parts of the signature {#bands}

Comparing two signatures is quick. Comparing every pair still takes centuries. We need the texts that are likely copies to find each other, without meeting the rest.

> Think first: How do we find the texts that share most of their signatures without comparing every pair?

Split each signature into {{bands}} of {{rows}} values. Hash each band, with its number, into a key. Two texts become candidates when any one of their keys matches. This is **locality-sensitive hashing**: hashing parts of a signature into keys, so alike texts share a key.

{{figure: buckets@keys}}

Finding matching keys is one big sort. Every text puts out its {{bands}} keys, the keys are sorted, and texts with the same key land in one bucket. No text is compared with every other.

{{figure: buckets}}

The sort moves {{band_bytes}}, a key and an id for each band of each unique text. A modest cluster sorts that on local disk.

Why bands? A band matches only if all {{rows}} of its values agree, which is likely only for texts that are very alike. With {{bands}} chances, a pair that is alike usually gets one. So the chance a pair is found climbs steeply around {{threshold}}, the copies we aim at.

{{figure: lsh-curve}}

A pair {{sim_high}} alike is found {{p_high}} of the time. One {{sim_mid}} alike is found only {{p_mid}} of the time.

More rows per band make the climb steeper; more bands move it lower.

Harbourline's and Wirefold's copies are {{copy_sim}} alike, so they share a key almost surely.

| Option | Verdict |
|---|---|
| Candidates when the whole signature matches | Breaks: copies {{copy_sim}} alike almost never agree on all {{sig_hashes}} values |
| Candidates when any single value matches | Breaks: even texts barely alike share some value most of the time |
| Candidates when one band of {{rows}} matches | Our pick |

The cost: pairs below the aim are found less often, and a few above it are missed. Bands are cheap to change. A new split of the same stored values makes only new keys; signing every text again is for a new run length, new seeds, or more values.

And one shop's product page template appears {{big_cluster}} times. All of them land in one bucket.

## Step 5: Link each copy to an anchor, not to every other {#anchors}

Inside a bucket, the obvious move is to compare every member with every other. For the template's {{big_cluster}} copies, that's {{naive_pairs}}. Stored as links, two ids each, they take {{naive_link_bytes}}, more than the whole raw store.

> Think first: Ten million copies of one template share a bucket. How do we group them without pairing them?

{{figure: template@pairs}}

We don't need every pair. We need to know which texts belong together. So we link each member to one anchor.

First, give documents an order that never changes. When a batch is accepted, its documents get ingest numbers, handed out in the catalog in one transaction, a step that can't half happen. They are unique, never reused, and larger than every number before. Harbourline's lighthouse copy gets 20,041,000,118.

Inside a bucket, sort members by ingest number. The first is the anchor. Each later member is checked against the anchor on the whole signature. If at least {{confirm_cut}} of the values agree, it is linked to the anchor.

{{figure: template}}

Why {{confirm_cut}}? The share that agrees is an estimate from {{sig_hashes}} values. A cut-off right at the aim would turn away half the pairs sitting there. The estimate is rarely off by more than about twice its typical error, two standard errors. So we set the cut-off that far below.

A member that doesn't confirm, because it shared a key with the anchor by chance, becomes a second anchor. Later members are tried against each anchor in turn, and a bucket has at most four. A bucket of n members makes at most n links, never n squared.

The groups are then the **connected components** of the links: texts joined by links, directly or through others. We find them in rounds, each pointing every text at the smallest ingest number it can reach, until nothing changes.

Linking runs one batch at a time, in ingest order. A new batch doesn't sort everything again: a table maps each band key to its bucket's anchors, a few terabytes, about one entry per key. Each new text looks up its {{bands}} keys there. So every link points back, to an older text. The groups as of any past moment are just the links below it, and they never change.

Wirefold's copy and the mirror's come after Harbourline's, confirm against it, and link to it. The three are one group, named by its smallest number.

| Option | Verdict |
|---|---|
| Pair every member of a bucket | Breaks: one template alone makes {{naive_pairs}} |
| Link each new member to the most recent one | Breaks: chains grow as long as the group, so grouping takes far more rounds, and the last member may be hardly like the first |
| Link to the earliest anchor it confirms against | Our pick |

The cost: linking goes in order, a batch after another, so a cut waits until linking has caught up with the batches it takes in. A member that confirms against none of four anchors gets no link in that bucket, though another bucket may link it. And links chain: A like B, B like C, can join A and C, which are not alike.

The group is found. Which of its three copies goes into the snapshot?

## Step 6: Keep the same copy in every build {#keeper}

Ravi builds the same cut twice, once on more machines. If each build keeps whichever copy a worker reached first, one build keeps Wirefold's copy and the other the mirror's. The two snapshots differ, and neither can be built again.

> Think first: The lighthouse group has three copies. Which is kept, and does a second build keep the same one?

{{figure: keeper@copies}}

Choose the keeper by a fixed order, with nothing random. Among copies that pass the cut's rules, the highest source rank wins. Then the lowest ingest number.

Ranks are the data team's, written into the rules: a publisher above a feed, a feed above a mirror. A copy that fails a rule never wins, so a copy whose extractor left half its menu in can't push out a clean one.

{{figure: keeper}}

Harbourline is a publisher, Wirefold a feed, and the mirror is unranked. All three pass, so Harbourline's copy is kept. The choice reads only stored facts and the rules, so every build keeps it, on any number of machines.

| Option | Verdict |
|---|---|
| Whichever copy the job reaches first | Breaks: depends on how many machines ran, so two builds differ |
| The longest copy | Breaks: often the one with the biggest menu and footer |
| Highest rank that passes, then lowest ingest number | Our pick |

The cost: ranks are a judgement the data team must keep up. And a group keeps one copy, so a better copy that arrives later wins only in a later cut.

The copies are gone. Nothing yet says whether the kept text is any good.

## Step 7: Score quality with a small model, last {#scorer}

Rules on facts can't tell a fluent article from fluent spam. A large model can. But reading each of the {{keepers}} whole costs {{judge_cost}}, {{judge_accel_h}}, weeks even on a hundred accelerators.

> Think first: Billions of texts need a quality score. Which model, on which texts, and how often?

Two moves bring it down. The first is order. Run the filters cheapest first, so the most expensive one sees the fewest texts: rules on stored facts, then one copy per group, then a model.

{{figure: cascade}}

The second is a cheaper model. Have the large model label {{judge_sample}}, and train a small scorer of {{clf_params}} on its labels; parameters are the numbers a model learns. This is **distillation**: training a small model on a large model's labels.

The small scorer reads up to three windows of a text, stretches of {{clf_tokens}}, not all of it. It gives two scores: quality, and unsafe text. Over all {{keepers}} it costs {{clf_cost}}.

{{figure: scorer-cost}}

Scores are stored once per scorer version, and never worked out again. So moving the scorer's threshold costs nothing. A cut scores only texts with no stored score: new ones, and old ones that a rule change now lets through.

| Option | Verdict |
|---|---|
| The large model on every text | Breaks: {{judge_cost}}, paid again for every change of prompt |
| Rules on facts only | Works at a cost: cheap, but can't tell fluent spam from an article |
| A small scorer taught by the large one, run last | Our pick |

Each cut also reports, per source, what each filter removed. A source that suddenly loses half its texts to one rule is worth a look.

The cost: the small scorer inherits the large model's taste and its blind spots. Its thresholds need a sample labelled by people (Go deeper). And the keeper is chosen before the score, so a kept copy that scores badly takes its whole group out with it.

Ravi now has every choice a cut makes. What exactly is a snapshot, so that Kestrel's can be built again in a year?

## Step 8: Write a snapshot down as a definition {#snapshot}

Ravi cuts {{cuts_per_year}} snapshots a year, each {{snapshot_bytes}}. Kept as copies, after a year they cost {{copies_month_cost}} a month, more than the raw store. And a copy still says nothing about why any document is in it.

> Think first: In a year someone wants Kestrel's exact data back. What do we write down, and what must we keep?

{{figure: versions@row}}

Write a snapshot down as one row in the catalog, before the cut starts. It holds four things:

1. An **ingest watermark**: the highest ingest number the snapshot takes in.
2. The rule version: a frozen rule file, named by a hash of its contents.
3. A seed, for the order in step 9.
4. The version of the removal list in force.

The rule file names everything else a cut uses: the annotator, link, scorer and tokenizer versions, the source ranks and the thresholds. Kestrel's row is: up to ingest number 20,052,000,000, rules r-41, seed 7, removals v12.

{{figure: versions}}

Nothing below the watermark ever changes: raw is kept, text, facts and links are written once, and scores are stored. So the row, with those stores, decides every document's verdict.

The row is written before the cut. The snapshot's **record** is written after it: every shard with its checksum, a hash of its bytes, and its index of which document starts where (step 9). That gives us two things. A rebuild runs the cut again from the row, and proves it by matching every checksum in the record. And asked why the lighthouse article is in Kestrel's snapshot, we apply rules r-41 to its stored facts and read off the answer.

Why a watermark and not a date? "Everything up to last Friday" fails on a batch accepted late with an older fetch time. It lands on one side in the first build and the other in a rebuild.

A cut spends most of its time turning text into token ids, {{cut_hours}} on the pool. So a rebuild costs about {{rebuild_cost}}, against {{snap_month_cost}} a month to keep one snapshot's files. A new cut costs that plus scoring the texts that came in since the last, {{cut_score_cost}}.

{{figure: keep-or-rebuild}}

So we keep the records, indexes and all, and drop a snapshot's files once no run has read them for a while.

The cost: everything below the watermark must be kept. Text is kept only for extractor versions that a snapshot whose files we still keep uses. A rebuild of an older version must pull its kept documents' text out of raw again, {{reextract_cost}} more.

The definition fixes which documents are in. Parallel writers still put them in a different order on every build.

## Step 9: Lay the tokens into fixed-size shards {#shards}

Kestrel reads for weeks, and stops and resumes many times. It must resume at the exact token it stopped at. But if writers each write their part as they finish, the lighthouse article lands somewhere else on every build.

> Think first: Kestrel stops on day nine. What does it save, and how does it find its place again?

Order the kept documents by a hash of the seed and each document's ingest number. The order is fixed by the row alone; no writer needs to finish first.

Turn each document into token ids, and lay them end to end with an end marker after each. Cut the stream every {{shard_tokens}}. Each piece is a **fixed-size shard**: one file of token ids, every one the same length.

{{figure: pack@order}}

Writers run in parallel, so each must know where its tokens start. The hash values are split into ranges, one per writer, and a writer takes the documents whose hash falls in its range. It turns them into ids and counts them, keeping the ids on local disk so nothing is tokenized twice. A running total over the ranges tells each writer its first token's place. Then they write.

1. Writers turn their ranges into ids and count them.
2. A running total gives each range its start.
3. Each writer writes its ids into its part of the shards.
4. Each shard gets an index of where its documents start.
5. The record of the snapshot, every shard with its checksum, is written last.

{{figure: pack}}

Kestrel's snapshot is {{shards}}. A run's place is one number, the tokens read so far, and its shard and offset come by division. Kestrel saves that number and resumes from it after a restart. The lighthouse article sits at the same token number in every build.

A snapshot with no record was never finished, and a loader, the code a run reads shards with, refuses it. A writer lost mid-cut is just run again: its part is fixed by the row, so the new try writes the same bytes.

| Option | Verdict |
|---|---|
| Each writer writes its files as it finishes | Breaks: order follows which writer finished first |
| Save the place as a file name and line | Breaks: files are split differently with more writers |
| Seeded order, fixed-size shards, place as one number | Our pick |

The cost: a document may straddle two shards. And every rebuild must use the tokenizer version the rule file names.

Tinkerboard's next delivery arrives with its text encoding broken. Nothing yet stops it reaching a cut.

## Step 10: Hold a batch that doesn't look like its source {#hold}

Tinkerboard's delivery has its encoding broken, so every accent turned into strange symbols. Each text is still long, and broken accents barely change its length or repeated lines, so most rules pass it. Kestrel's next snapshot would train on it for days.

> Think first: Tinkerboard's delivery passes most rules. How do we know it is broken before a run reads it?

Check each annotated batch before it gets ingest numbers. A checker compares the batch's averages with its own source's last thirty accepted batches: pass rates, language mix, bytes a token, length.

Over {{batch_docs}}, chance moves a pass rate by only {{batch_se}}. That is far smaller than how much a source really varies from day to day. So we hold a batch that sits more than five times the source's own spread from its usual; the spread is how far its batches normally sit from their average.

{{figure: batch-check@history}}

Tinkerboard's batches usually run about 4.1 bytes a token. This one runs 1.9, far outside its spread. A broken accent becomes odd symbols the tokenizer barely knows, so it cuts them into tiny tokens of a byte or two each.

{{figure: batch-check}}

It is held: **quarantine**, a batch stored but never used until a person accepts it. A person reads samples, and the source sends it again.

A held batch stays in the raw store, but gets no ingest numbers, so no watermark reaches it. If it is accepted later, it gets new numbers above every earlier one. No past snapshot, built or rebuilt, changes.

| Option | Verdict |
|---|---|
| Compare each batch with the one before | Breaks: a slow drift makes each batch look like the last |
| Watch the training loss, the run's error score | Breaks: finds it after a day of accelerators trained on it |
| Each source against its own last thirty batches | Our pick |

The cost: a good batch is sometimes held, and waits for a person. A new source has no history, so its first batches wait for a person too. And a slow drift can still pass, so we also keep a fixed reference batch per source and compare against it.

A forum user asks for a post to be removed. Kestrel has read past it already.

## Step 11: Remove a document without moving any token {#remove}

The post must leave within a week. Kestrel has saved its place a third of the way into its snapshot, past the post. Cutting the post out would move every token after it, so Kestrel's saved place would point at different text.

> Think first: A post must go from a snapshot Kestrel has read past. What happens to Kestrel's saved place?

Put the document on the removal list. What else goes depends on why. A person's request takes the post's text hash and every copy that confirms directly against the post. Not its whole group: links chain, so a group can hold unlike texts, and a template's group holds millions. A licence end takes only that source's copies, and the next cut keeps another copy of the group.

The list keeps each removed document's ingest number and its length in tokens. Future cuts never select anything on it. For each snapshot still being read, the shard indexes say which shards hold it.

{{figure: pad@before}}

Write a new version of only those shards. The post's tokens are replaced by **padding**: ids a run skips. Its length stays the same, so no other token moves, and Kestrel's place still points at the same text.

{{figure: pad}}

The new version is checked against its own new checksum and becomes current. Runs switch to it at their next shard. The post sits in one shard, or two if it straddles a boundary, and the rest of the {{shards}} keep their versions.

The raw object and its stored text are deleted. The old shard version is deleted once no run reads it, within hours.

What about a rebuild? It applies the removal list as it stands now. Where a removed document stood, as the record's indexes show, it writes padding of the length the list keeps. So it matches the snapshot's newest record, padding and all, not the first one.

| Option | Verdict |
|---|---|
| Cut its tokens out and rewrite the snapshot | Breaks: every later token moves, and every run's place is wrong |
| Remove it only from future cuts | Breaks: runs still read it past the week allowed |
| Pad it in place, in a new version of its shard | Our pick |

The cost: old snapshots keep holes. And what a model has already learned from the post is the owners' decision, not the pipeline's.

That is the core. How thresholds are set, and copies that are paraphrases, come in Go deeper.

## The final design {#final}

Here's the whole pipeline.

{{figure: map}}

First, Harbourline's delivery, from its arrival to its links.

{{figure: flow-in}}

Then Ravi's cut, from the row to the record Kestrel reads.

{{figure: flow-cut}}

## In the interview {#interview}

Follow one article through the pipeline, and let each number push you. The two big ideas are reading once and deciding many times, and finding copies without pairs. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the sources, how often cuts run, same bytes, removals |
| 8 | Steps 1 and 2: raw by hash, a batch row, read once and keep facts |
| 14 | Steps 3 to 6: signatures, bands, anchors, the keeper |
| 5 | Step 7: filters by cost, a small scorer last |
| 13 | Steps 8 to 11: the snapshot row, shards, holding a batch, removing a post |

Work out the pairs early, on the board. {{all_pairs}} is what rules out the obvious answer, and the rest of the copy steps follow from it.

Expect pushes on how thresholds are set, on a better copy arriving months later, on a worker that stalls, and on rebuilding a very old snapshot. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We followed one article from a delivery to a training run, and fixed each place it got stuck.

1. A delivery sent twice, and pages that vanish: raw by content hash, one row per delivery.
2. A cut that would read everything again: read once, and keep measures, not verdicts.
3. Copies whose hashes differ: a short signature of runs of words.
4. Too many pairs: bands of the signature, hashed into keys.
5. A bucket of ten million: link each copy to an anchor, in ingest order.
6. Two builds keeping different copies: a fixed order of rank, then ingest number.
7. A large model too dear: filters by cost, and a small scorer last.
8. Copies of snapshots piling up: a snapshot is a row.
9. Writers in any order: seeded order and fixed-size shards.
10. A broken batch: compare it with its own source, and hold it.
11. A post to remove: pad it in place.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These are the pushes that come after the core.

### Setting thresholds on labels people made {#thresholds}

The scorer gives a number. Someone must choose where "good enough" starts, and say how sure they are. That takes labels from people, not from the large model the scorer learned from.

People label a few thousand texts each round, drawn across sources, with extra near the threshold, where the choice is made. On those we read two shares: of what is kept, how much is good; and of what is good, how much is kept. Each comes with its error, which a few thousand labels make a couple of points.

One source's own sample is too small to set its own threshold. So thresholds are set per language family, and each source's shares are reported with their wider errors.

When two people disagree on a quarter of one forum's texts, the labelling guide doesn't fit that kind of text. Their labels are left out until the guide has examples for it, and that source is labelled again.

### Unsafe text and personal details {#safety}

The scrub in the annotator replaces emails, phone numbers and similar details with a marker before any text is stored. It is a pattern match, so it misses details written in odd forms. What it misses can be found later by the same scorer and removed like any post.

Unsafe text is the scorer's second score. To know how much it misses, people label the texts the large model found riskiest until a few hundred unsafe ones are found. A clean result on those bounds how much the scorer misses, with a known chance of being wrong.

### An annotator that stalls and wakes up {#late-worker}

An annotator takes a batch, then stalls for ten minutes. A second worker takes the batch over. Then the first wakes up and finishes too.

Each worker holds a lease on its batch in the catalog, a claim that lapses unless renewed, and renews it every minute. A sweeper hands a lapsed batch on with the next try number. Files are named by batch and try, so two tries never write the same file. The finished mark counts only from the current try, and a late worker's files are ignored and cleaned up.

### A better copy arrives months later {#late-better-copy}

Six months on, Harbourline delivers its licensed archive. It holds an article we already kept from Wirefold's feed.

The archive copy gets a new, larger ingest number and links back into the same group. The next cut ranks Harbourline first and keeps the archive copy. An old snapshot rebuilt sees only documents below its own watermark, so it keeps Wirefold's copy, exactly as before.

### Paraphrases, translations and test sets {#paraphrases}

Runs of words can't see a paraphrase or a translation. Embeddings from a model can: lists of numbers that land close together for texts that mean the same. They cost an accelerator per text, so we run them only on what survives the other filters, and search only within each pair of languages.

The same band keys do one more job. Texts that share a key with an evaluation set, the tests a model is scored on, are dropped. Otherwise a model would be scored on text it trained on.

### Rebuilding a snapshot from fourteen months ago {#old-rebuild}

An auditor asks for a snapshot from fourteen months ago. The extractor has had three releases since, and that version's text was dropped.

The snapshot's rule file names its annotator version, which names the old extractor's sealed image, a frozen copy of its code. Its record's shard indexes list exactly which documents it held, so only those are read from raw again, for {{reextract_cost}}, checked against their stored text hashes.

The rebuilt shards match the snapshot's newest record. Removed documents become padding of the lengths the removal list keeps. So the shards differ from the first record only where padded since. The auditor gets the record, the matching checksums, and each document's source on request.
