## The question {#question}

Many teams in one company need two things from text: a vector that captures its meaning, and a label with a score. Build one shared service that gives them both.

Some teams have a person waiting for the answer, and others send a huge batch every night. Answers must stay fast, no team may starve the rest, and a new model must not break what callers have built on the old one.

{{figure: question}}

We'll follow one shopper on a large shopping site. Noor types "snow boots for kids" and waits. The Search team needs those words as a vector while Noor watches the page.

Other teams share the service. Reviews sends every new review to be labelled for abuse, and hides it when the score reaches 0.80.

At 22:00 Catalog sends every product listing that changed that day. Their vectors are due at 6:00, for Search's *index*, the store that finds the vectors nearest to a query. A team called Ads turns up later.

The model everyone calls is named pebble-2. A better one, pebble-3, arrives near the end.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What do callers send while somebody waits, and how much? | About {{requests_per_day}} from all teams, {{text_tokens}} on average. The busiest hour is {{peak_factor}} the average, and nights fall to {{night_share}} of the busiest hour. A text longer than {{longest}} is cut, and the answer says so. |
| And the large batches? | About {{bulk_tokens}} on a usual night. They arrive at 22:00 and are due at 6:00. |
| How fast must an urgent answer be? | {{target_ms}} for 99 answers in 100, measured at our door, at any hour. |
| Which model, and on what hardware? | One encoder of {{params}}, at 16 bits, so two bytes each. One pass gives a vector, and a score for each label asked for. Accelerators have {{acc_memory}} of memory. |
| What do callers do with the answers? | Search keeps the vectors of all listings in an index, and Catalog's nightly job fills it. Reviews acts when a score passes a threshold it chose. A new model comes a few times a year. |
| What were teams promised? | Each bought a share of the room, and may use what others leave idle. Each is billed for what it used. |

A few words first. A **token** is a piece of a word, the unit a model reads. An **encoder** is a model that reads a whole text at once and gives back numbers, not words. A **pass** is one trip of some text through the encoder, from its first layer to its last.

An **accelerator** is a chip built for a model's sums, such as a GPU, with its own fast memory. The model's *weights* are its learned numbers, one for each parameter.

So we build a service that turns a text into a vector, label scores, or both, for any team. It takes nightly jobs with a deadline, and says at once if the deadline can't be met. It counts what each team used. And it brings in a new model without changing what a caller stored or tuned.

How well? An urgent answer takes {{target_ms}} at most, 99 times in 100, whatever the nightly jobs are doing. One pool of accelerators stays busy by day and by night. And no text ever changes, or shows up in, another team's answer.

We leave out training the encoder, and the index that searches the vectors. The pipeline that keeps a team's vectors in step with its documents is a caller of ours, not a part.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{peak_tokens}} in the busiest hour.** That's every urgent text, counted in tokens. Once we know how fast one accelerator reads them, this says how many we need.

**{{bulk_tokens}} a night.** That's the nightly jobs. Do they need accelerators of their own?

**{{target_ms}} for an urgent answer.** This says how long a pass may hold an accelerator while somebody waits.

**{{corpus_tokens}} already stored.** A new model means reading every one of these texts again, so the old model has to stay for a while.

Two of our inputs are assumptions, and the first thing to measure. We assume that a pass of urgent texts reaches {{urgent_eff}} of an accelerator's best speed, and a full pass of nightly ones {{bulk_eff}}.

{{all-numbers}}

## Step 1: Read the text once, give two answers {#one-pass}

Search needs Noor's words as a vector it can compare with its listings. Reviews needs a label for a review. Start with the least that does both.

> Think first: Search wants a vector for Noor's words, and Reviews wants a label for a review. How many models and how many passes does that take?

One encoder on one accelerator does it. The weights take {{weight_bytes}} of its {{acc_memory}}, so there's room for several versions.

A **gateway**, the service's front door, checks the team's key and cuts the text into tokens. The encoder then reads all the tokens in one pass.

Out comes an **embedding**: a list of numbers that places a text near texts of similar meaning. Search compares it with the listings' embeddings, and the nearest ones are Noor's results. We'll mostly say *vector*.

A label needs little more. A small extra layer, called a *head*, turns the same result into a score from 0 to 1.

{{figure: one-pass}}

So one pass serves both kinds of answer. A call says what it wants, and which version of the model:

```json
{"version": "pebble-2", "want": ["vector"], "text": "snow boots for kids"}
{"version": "pebble-2", "want": ["label:abuse"], "text": "..."}
```

The encoder keeps nothing between calls. So any copy of it can take any text, and a copy that dies loses only the texts it was reading.

Two other ways work, at a cost. A model for each team would leave most accelerators idle most of the day. A second pass for labels would do the same reading twice.

The cost is that a team with unusual texts gets a general model, not one made for it. And so far one text has the accelerator to itself. In the busiest hour, the next one is already waiting.

## Step 2: Take whatever is waiting into the next pass {#waiting}

With one text a pass, the busiest hour would need at least {{solo_pool}} accelerators. The reason is the weights.

They stay in the accelerator's memory, but the part of the chip that does the sums can hold only a little of them. So every pass brings all the weights across again, even for Noor's four words.

> Think first: Three texts wait at one worker. What goes into the next pass, and should it wait for more?

A **worker** is the server program that runs one accelerator. When a pass ends, it takes every text that is waiting, oldest first, and runs them together. The weights are read once for all of them. In a quiet minute, Noor's text runs alone.

{{figure: next-pass}}

Why not wait until a pass is full? Because of where the time goes. Reading the weights takes {{read_ms}}, however many texts share it. The sums run while the weights arrive, so the slower of the two sets the time.

The sums grow with the tokens, and from about {{knee}} they are the slower. Past that point a pass is **compute-bound**: limited by how fast the sums are done, not by reading memory.

Then a pass takes about as long as its tokens need. The work of a text is its tokens, whatever team it comes from.

Holding a pass back with a timer buys little. A fuller pass does its sums somewhat faster, but filling one of {{pass_cap}} would take {{fill_ms}} even in the busiest hour. That's over half of Noor's target.

A short timer of a few milliseconds is no better. On a busy worker, texts already gather while the running pass ends, so its passes grow just when they need to. On a quiet one, the timer only adds delay.

Now we can size the pool. In shared passes one accelerator reads {{urgent_rate}}, so the busiest hour needs {{peak_pool}}.

Each is busy {{plan_use}} of the time. The rest is room for bursts.

With many workers, something must choose one. A **router** sends each text to the worker with the fewest tokens waiting. It counts tokens because a text at the longest is several times the work of an average one.

There are two costs. Texts in one pass finish together, so a short one waits for the long ones beside it. And a pass that has started can't be stopped.

Noor's words also lie beside a stranger's review now. Can either touch the other's answer?

## Step 3: Keep each text blind to its neighbours {#apart}

The worker lays Noor's four words end to end with a review, "arrived broken". The encoder lets every token look at every other, since that's how it finds meaning. So the review's words would shift Noor's vector, and Noor's words would shift the review's score.

> Think first: Noor's words and a stranger's review share a pass. How do you make sure neither changes the other's answer, and how would you show it?

Give each pass an **attention mask**: a table that says which tokens may look at which. A token may look only at tokens of its own text. The encoder also uses where a word stands, so each text counts positions from its own first word.

{{figure: side-by-side}}

Six tokens make a table of six by six. Noor's four look only at each other, and the review's two only at each other. The other sixteen squares are shut.

With the mask, a text gets the same vector alone or in company, to within rounding. It should cost almost nothing, too. The worker works out each text in a block of its own and never touches the shut squares. Working them out and throwing them away would add {{mask_waste}} to the largest passes we'll run.

A second mix-up needs a second guard: a stranger's vector could be handed to Noor. So the worker ties each request's id to its text's place in the pass, and cuts the answers out by those places. The gateway then refuses an answer whose id doesn't match the open call.

Then show that it holds. A **checker** sends each worker a test text every second, inside real passes, and compares its vector with the one it gets alone.

A wrong mask gives no error, only slightly wrong vectors. But it would touch every shared pass, so the checker sees it within seconds. The same goes for answers that are always cut out at the wrong place.

Why not keep each team to its own passes? Most teams have too little waiting to share a weight read. And two users of one team would still need the mask.

One more rule. A vector can give away what its text said, so we guard vectors like texts. Neither is written to our logs.

The test texts take under a thousandth of each worker. But no guard here is sure to catch one odd slip inside a pass: the id would match, and the checker may miss it. We make that unlikely by letting one small, well-tested piece of code lay out and cut up every pass.

One worker is now fast, and safe to share. Then Catalog arrives with a hundred million listings.

## Step 4: Give the nights to the day's accelerators {#one-pool}

Catalog isn't alone. Every night, jobs from many teams bring {{bulk_tokens}}. Give them a pool of their own, and we have {{two_pools}} accelerators.

The new ones would sit idle all day, while the ones we had do little at night.

> Think first: The nightly jobs need many accelerators for a few hours. Where do they run?

On the same pool. That is **backfill**: filling the time that urgent work leaves with work that can wait. Teams put their nightly texts in an **object store**, a service that keeps large files, and workers read them from there.

Does the night fit? A nightly pass is always full, so it uses an accelerator better than the small passes of urgent texts. We assume {{bulk_rate}}, faster than an urgent pass.

{{figure: day-and-night}}

At night, urgent texts keep {{night_urgent}} busy, and the jobs keep {{night_bulk}} busy.

We count on {{fill}} of the pool, since moving files and restarts always cost some time. That's more than by day, because jobs can give way to a burst and shoppers can't.

So the night needs {{night_pool}}. The busiest hour already pays for {{peak_pool}}.

So size one pool for the larger of the two needs. That rule is firm. The count rests on two assumed speeds, so measure them on real texts before you buy.

| Option | Verdict |
|---|---|
| A pool for urgent texts and a pool for jobs | Works at a cost: the nightly pool idles for two thirds of the day |
| Move some workers to jobs at 22:00, and back at 6:00 | Works at a cost: it uses only the room somebody predicted, and a surge at night meets a smaller pool |
| One pool, sized for the day's average | Breaks: the busiest hour needs more than the average, and urgent answers miss their target |
| One pool, for the larger of the two needs | Our pick |

A billion tokens costs {{cost_shared}} on one pool, with its idle time included. On two pools it costs {{cost_two}}.

The jobs are also our standby. When urgent texts surge, a worker doesn't start its next nightly pass, and there's no new machine to wait for.

The cost is that urgent texts and nightly jobs now meet on the same worker. At 22:00, Catalog's listings pour into the same queues that hold Noor's next search.

## Step 5: Run urgent texts first, and end passes often {#urgent-first}

At 22:05 Noor searches again. In one queue, that text stands behind millions of listings. Put it in front, and it can still arrive just after a pass of a thousand listings began. That pass runs for {{big_pass_s}}.

> Think first: A pass can't be stopped. Noor's text arrives just after a nightly pass starts. How long does it wait, and what decides that?

A worker can change its mind only when a pass ends. So passes must end often.

Each worker keeps two lanes, one for urgent texts and one for nightly work. When a pass ends, it runs whatever is in the urgent lane. It starts a nightly pass only when that lane is empty. This is **priority scheduling**: always running the more urgent work next, whenever there is a choice.

And a nightly pass is short. It runs {{bulk_pass_ms}} at most, which is about ten listings.

{{figure: wait}}

Now add up the worst case. Noor's text waits for one nightly pass. Then comes the urgent pass it shares with whatever arrived meanwhile, and we cap that at {{pass_cap}}, or {{cap_ms}}.

Together that is {{worst_ms}} of the {{target_ms}} we promised. The rest is for the network and the gateway.

What if a burst holds more than one urgent pass? The oldest texts go first, and the last to come spill into a second one. They missed most of the nightly pass, so they wait for about two urgent passes, still inside the target.

Short passes waste little. A nightly pass still holds {{bulk_pass}}, far past the size where the sums take over.

Why not stop the nightly pass and throw it away? An accelerator runs a pass to its end once it has it. And if every arrival threw work away, no job would finish.

The cost: at night, a typical urgent text waits for part of a nightly pass that wasn't there before. And in a busy hour, the jobs move much more slowly.

So Noor is safe. Now look at Catalog's side: one job spread over many workers, any of which can die.

## Step 6: Lend each worker a small piece of the job {#shards}

Catalog's job is {{catalog_tokens}}. One worker would need {{catalog_hours}}, and the job is due by morning. So many workers must share it, and some night one of them will stop with its part half done.

> Think first: Many workers share Catalog's job, and one goes silent holding a piece of it. What happens to that piece?

Splitting the job evenly, one part a worker, breaks. Busy workers fall behind, a dead one takes hours of work with it, and the job ends with its slowest part.

Cut it into small pieces instead. A piece is a **shard**, here {{shard_docs}} in one file. A **job service** checks the team's key and keeps the list of shards. A worker whose urgent lane is empty asks it for one.

What the worker gets is a **lease**: the right to work on a piece for a while, which ends by itself when its holder goes silent. The worker renews it as it goes. After {{lease_s}} of silence, the lease ends and the shard goes to someone else, with the next attempt number.

{{figure: shard-list}}

1. Worker 7 takes shard 12 as attempt 1, and stops.
2. A minute later, worker 3 gets shard 12 as attempt 2.
3. Worker 3 finishes, and the job service adds its file to the job's list.
4. Worker 7 wakes up and hands in attempt 1. It is refused, and its file is swept away.

Why refuse it? The same model read the same shard, so the late vectors aren't wrong. But without a rule, shard 12 could be listed twice, and Catalog would pay twice. Or both workers could write over one file, and a reader would catch it half written.

So each attempt writes a file of its own, and only the current holder's file is listed. The job service checks the lease and lists the file in one step, so nothing slips in between.

Results land in Catalog's own folder, which only Catalog's key opens. A lease also carries permission for that one shard, so a worker can't write into another team's job.

The cost: a lost worker's shard is read again from its start, about {{shard_s}} of work. And the job service must keep its list on disk, with a second copy, or a restart forgets the night.

Catalog's job will survive the night. But will it be done by 6:00, with everyone else's jobs in the same night?

## Step 7: Promise a deadline only when the night has room {#deadline}

Jobs already accepted fill {{bulk_tokens}} of the night. At 23:00 Ads asks for twice what Catalog has, also due at 6:00. If we just take it, somebody finds out at 6:00 that it didn't fit.

> Think first: At 23:00 another team brings a large job, also due at 6:00. What do you check before you say yes?

Check at the door. First, how big is the job? A few sample shards give its tokens in seconds.

Then, how much can the night give? The usual day's curve says how many tokens the pool can spare by any hour. We promise {{promise_pct}} of that, which is {{night_room}} for the whole night.

{{figure: night-room}}

Now, for each deadline, add up every token due by then, with the new job's included. If every sum fits, accept. If one doesn't, say no now, and offer the earliest time that fits. With Ads, {{late_total}} would be due by 6:00, so the answer is no.

The morning's gaps would finish the job about {{ads_extra_h}} after 6:00, so we offer Ads 9:00.

Why check every deadline, and not only the new one? Say Ads asked for 3:00 instead. Its own sum fits. But it would run first, and push Catalog past 6:00.

Then keep the promise by order. A free worker picks its shard by **earliest deadline first**: running next the job that is due soonest. An even split would give a job due at 3:00 no more than one due at 6:00. So the early one could be late, though everything fits.

We check again through the night, with what is really done. A team hears as soon as its job looks late. And if a job turns out bigger than its sample said, the extra goes behind the jobs already accepted.

Is a tenth enough to keep back? That lets urgent texts run {{night_rise}} above a usual night, all night, before an accepted job is late. Past that, urgent texts still go first and jobs do run late. Their teams hear it hours ahead.

The cost is that we refuse some work that might have fitted on a quiet night. And for now, whoever asks first gets the night. That isn't fair yet. Neither is the day, as Reviews is about to show.

## Step 8: Give each team a share, counted in tokens {#shares}

Say we limit each team's requests a second. Reviews still sends {{reviews_rps}}, inside its limit. But each one now comes with its whole thread. It's as long as the model reads, {{longest}}.

In the busiest hour, the pool goes from {{plan_use}} busy to {{reviews_use}}. Noor waits behind it.

> Think first: Reviews sends no more requests than yesterday, but each one is now as long as the model reads. Who pays for that?

Requests are the wrong unit. We sell room in tokens a second. The gateway counts a text's tokens before anything runs, and that count is the whole cost. So it's taken from the team's share at the door.

That share is a **guaranteed share**: the room a team has bought, there whenever it asks. All the shares together never pass the *planned load*. That is the {{plan_use}} from step 2, counted in urgent texts only.

| Option | Verdict |
|---|---|
| No limits, first come first served | Breaks: one team's long texts fill every pass, and everyone's wait grows |
| A limit on requests a second for each team | Breaks: a long text counts the same as a short one, at several times the work |
| A hard limit on tokens a second | Works at a cost: safe, but idle room is refused to teams that could use it |
| A guaranteed share in tokens, and idle room lent | Our pick |

{{figure: same-count}}

Reviews bought {{reviews_pct}} of the planned load, which just covered its short reviews. At full length, the same share covers only {{reviews_posts}}.

Texts past the share are marked *borrowed*. In the urgent lane, they stand behind the guaranteed ones.

They are let in only when two things hold. Urgent texts are under the planned load, and the accepted jobs don't need that room to meet their deadlines. The job service tells the gateways how much is left to lend.

When there's nothing to lend, Reviews hears "busy, try again in a second" at once. It can cut its texts, buy more, or label old threads at night. It must also decide what its users see while a review waits.

The night is shared the same way. Each team has its part of the night's room, held for it until 23:00. After that, what nobody has claimed is open to anyone. So a huge job can't take a small team's night just by asking first.

Ads came at 23:00, and what the others had left didn't hold its job. So it was offered the morning.

The costs: the {{target_ms}} promise covers a team's share, not what it borrows. A job larger than its team's part of the night waits until 23:00 for a full answer. And a long text can still sit in Noor's pass, though the cap on a pass bounds that.

Each team now has a share it paid for. At the end of the month, it asks what it used.

## Step 9: Charge a text once, where its answer is accepted {#meter}

A worker dies after reading Noor's text and before answering. The text is sent again, so two workers read it, though Search asked once. And Catalog's hundred million listings came in as a single request. What goes on each bill?

> Think first: A text was read twice because a worker died, and a nightly job came in as one request. How do you count what each team used?

Counting requests fails at once, since a whole night's job is one. Letting each worker charge for what it read charges Noor's text twice, and the failure was ours.

So charge at the one place that accepts an answer. This is **metering**: counting what each team used, to bill it. For an urgent text, that place is the gateway.

{{figure: accepted-once}}

1. The gateway sends Noor's text to one worker as attempt 1, and the worker dies.
2. After {{target_ms}} with no answer, it sends the text to one other worker, as attempt 2.
3. It takes the first answer back, from either attempt, and charges Search four tokens.
4. If the other attempt answers later, that answer is dropped, and charged to nobody.

In an overload every text is slow, and sending them all again would double the load. So a gateway sends at most one text in twenty again.

The others go on waiting. At twice the target, a text with no answer gets a clear error and no charge. Its team may send it again.

For a shard, the place is the job service. It charges Catalog when it adds the shard's file to the list. Shard 12 took two attempts in step 6, and Catalog pays for one.

Both write usage records, and a **usage meter** adds them up. Every minute, a gateway writes one for each team, lane and version:

```json
{"id": "9f2c7b1e4a60d3b8", "gateway": "gw3", "minute": "2027-03-14 14:07",
 "team": "search", "lane": "urgent", "version": "pebble-2", "tokens": 48210}
```

A record may arrive twice, so each gets a fresh random id when it is written, and keeps it when it is sent again. The meter counts each id once.

Tokens also explain a bill. Reviews can see that it sent no more requests, but longer texts. Workers report their busy time apart, so work that nobody accepted shows up as our own overhead.

The costs: a gateway that dies takes its last minute of counts with it. So we may bill a little too little, never twice. And a caller whose text was sent again gets its answer past the target.

The service is fair now, and its bills hold up. Then a better encoder is ready.

## Step 10: Give a new model its own name, beside the old {#versions}

Say we swap pebble-3 in under the same name. Noor's words become a pebble-3 vector, and Search compares it with listings stored by pebble-2. The two models place meanings differently. So the nearest listings are garden hoses, and no error appears.

{{figure: two-spaces@mixed}}

> Think first: A better encoder is ready, and Search has a full index of vectors made by the old one. How do you bring it in?

Every call already names a version. We make it a **pinned version**: an exact model version, which changes only when the caller changes it. We never offer a name that means "the newest". Every answer says which version made it.

Both versions sit in every worker's memory, and take only {{two_versions}} of it. Each pass runs one of them. When urgent texts of both are waiting, the worker runs two passes, one after the other. They share one cap of {{pass_cap}}, so the wait from step 5 still holds.

Search owns the index, so Search decides when to move:

1. It has every stored listing read again by pebble-3 into a second index, as a job with a late deadline.
2. Meanwhile, Catalog's changed listings are read by both versions. The copy for the index in use is due at 6:00. The other is due by the evening.
3. One evening, when the second index has caught up, it switches the index and the queries together. The two deadlines swap.
4. It keeps the old index fed until it's sure, in case it has to go back.

{{figure: two-spaces}}

Why two deadlines? The night in step 7 was nearly full, so it can't hold Catalog's job twice. The day's gaps can hold the second copies, even if every team moves at once. So the index not in use runs some hours behind, and nobody searches it yet.

What does that cost us? All teams have {{corpus_tokens}} stored. If they all moved at once, reading it again would take {{upgrade_days}} of the room we can promise, with the usual jobs running twice. We add no accelerators, and the check from step 7 spreads the teams out.

The other ways break. Swapping at a quiet hour compares new queries with old vectors. Reading everything first and then switching everyone at once fails too. The indexes belong to the teams, and one that isn't ready breaks at the switch or holds up the rest.

The old version can't stay forever. Its end date is months away and agreed with every team, and usage records show who still calls it. A team that can't make the date asks for longer, and pays what the old version costs to run. After that, a call for pebble-2 gets a clear error, never another model's vector.

The costs: we run two models for months, and the waiting texts split into smaller passes. Changed listings are read twice until a team drops its old index. And each team has some work to do.

Vectors are safe now. Reviews keeps no vectors, only a threshold of 0.80. What does it stand to lose?

## Step 11: Put the new scores on the old scale {#scores}

Reviews moves to pebble-3 and keeps its threshold. On the same six reviews, pebble-2 hid two, and pebble-3 hides four. The new model ranks reviews better. But it gives higher numbers, and 0.80 was chosen for the old ones.

{{figure: six-reviews@raw}}

> Think first: Reviews moves to the new model and keeps its threshold of 0.80. What happens to the number of reviews it hides, and what can we do about it?

Translate the scores. Run both versions on the same reviews, and sort each version's scores. The highest new score stands for the highest old one, the second for the second, and so on.

This is **quantile mapping**: showing a new score as the old score that the same share of texts reached.

{{figure: six-reviews}}

On pebble-3, C comes second with 0.93, so it is shown as 0.86, the second old score. B comes third, and is shown as 0.71. So A and C are hidden.

The number hidden stays at two, but which two can change. When people read them, C was abuse and B was only rude, so the new order is better.

The checker makes a *score map* for each team and label, since teams' texts differ. The worker applies it as it makes a score, by day and in nightly jobs, so every score a team gets is on one scale. The answer names its map, and a team can ask for the raw score.

Six reviews show the idea, and are far too few to trust.

How many do we need? Say a label flags {{label_rate}} of texts. We want {{hits_needed}} over the threshold, so that the count is good to about a tenth, 19 times in 20.

That takes {{check_texts}}, which Reviews sends in under a minute. We spread them over a week, since weekends differ from weekdays.

We promised not to keep texts, so we don't. Before Reviews moves, a worker reads a small sample with both versions as it arrives. It keeps only the two scores, and the checker makes the map from those pairs.

| Option | Verdict |
|---|---|
| Tell every team to choose a new threshold | Works at a cost: fine for a team with time and labelled texts, but here the others would hide twice as many |
| Fit the new scores to real labels, so 0.80 means an 80 per cent chance | Breaks: the old 0.80 never meant that, so the number hidden still moves |
| Show each new score as the old one it stands for | Our pick |

The costs: a small team may need months to collect enough texts. Until then it gets a map made from all teams' score pairs, and is told so. It can also stay on pebble-2 until it has checked.

And a map holds for the texts it was made from. If those change, the hidden share moves, as it would have before. This is the final design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

First, Noor's search. It goes in at the gateway, through the router to a worker, and back.

{{figure: flow-search}}

And Catalog's night, on the same workers.

{{figure: flow-catalog}}

## In the interview {#interview}

Start with one text on one accelerator. How long a pass takes, and what it holds, decides most of what follows. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: who waits, who doesn't, what callers keep, what teams were promised |
| 10 | Steps 1 to 3: one pass, whatever is waiting, texts kept apart |
| 12 | Steps 4 to 7: one pool, two lanes, shards, deadlines |
| 8 | Steps 8 and 9: shares in tokens, one charge an answer |
| 10 | Steps 10 and 11: a new version, and its scores |

Count in tokens from the first minute. Leave time for the last two steps: many candidates design a good server, then swap the model under everyone.

Expect pushes on growing jobs, a lost site, shares across many gateways, and repeated texts. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with one shopper's text, and let the others arrive one at a time.

1. Two kinds of answer: one pass through one encoder gives both.
2. A weight read for every text: take whatever is waiting into the next pass.
3. Strangers in one pass: a mask keeps each text to itself, and a checker shows it.
4. Nights that need a second pool: fill the first one's quiet hours.
5. A pass that can't be stopped: urgent texts first, and short nightly passes.
6. A worker lost mid-job: small shards, each lent for a while.
7. A night that can't hold every job: check each deadline at the door.
8. The same requests, but longer: shares counted in tokens, and idle room lent.
9. Work done twice: charge once, where the answer is accepted.
10. A new model under an old name: exact versions, side by side.
11. Thresholds tuned to old scores: show new scores on the old scale.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These are the pushes that come after the core.

### The same version, the same vectors {#same-name}

A team pinned to pebble-2 expects pebble-2's vectors. But a vector can shift with no new model at all. New server software can do it, and so can a new kind of accelerator, or weights stored in 8 bits to save memory.

Keep a fixed set of texts, with the vectors and scores they got when the version was released. Before any such change goes out, read them all again and compare.

{{figure: replay}}

If each vector matches to within rounding, and no score moves by more than 0.01, the change may go out. It goes to one worker first, where the checker from step 3 watches it, and then to the rest.

If the shift is more than rounding, it is a new version, however small the change looked. It gets its own name, and teams move to it as in step 10.

### Remembering texts we have already read {#repeats}

Many shoppers type the same few words, and on one version they give the same vector. Why read them again?

Keep recent vectors in a **cache**, a fast store of answers already worked out. An entry is filed under the team, the version and a hash of the exact tokens. A hash is a long fingerprint, one that two different texts don't share in practice.

An entry is never shared between teams. A faster answer would tell one team that another had just sent the same text. Search is charged for the tokens it sent, at a lower rate.

It helps searches, and hardly helps reviews, which seldom repeat. And it can save only so much. The busiest hour needs {{peak_pool}} and the night {{night_pool}}, and repeats trim the night only a little. So the pool can shrink to somewhat under the night's number. After that, more cache saves time but few accelerators.

### Losing a machine, or a whole site, in the busiest hour {#lost-site}

One lost machine is easy. It's a small part of the pool, the router stops choosing it, and its texts are sent again.

A lost site is harder. Say workers stand in three sites, and one goes dark in the busiest hour. The other two take its texts, and go from {{plan_use}} busy to {{lost_site_use}}.

{{figure: site-lost}}

Most of it gives way by itself. Urgent lanes are seldom empty, so few nightly passes start. The pool is over its planned load, so borrowed texts are refused.

Guaranteed texts are still answered. But at that load the lanes grow, and more than one answer in a hundred misses its target. Say so on a status page, since the promise is broken for that hour.

Two rules keep it from getting worse. The limit on texts sent again stops a slow hour from doubling its own load. And the job service checks every deadline again with a smaller pool, and tells the teams that will be late.

### One share, many gateways {#many-gateways}

There are many gateways, and Search's texts reach them all. How do they hold Search to one share?

A central counter would add a trip to every answer. So each gateway holds a part of the share in its own memory, and counts against that.

The parts move every few seconds, towards the gateways where the traffic is.

In those few seconds, the counts can be a little off. Search may be refused at a busy gateway while its share sits unused at a quiet one. That text is marked borrowed first, so it's refused only when nothing is left to lend.

A gateway that can't reach the others keeps its last part. The parts never add up to more than the share, so the pool stays safe.

### What fills up first, and what a token costs {#growth}

The night fills first. A usual night brings {{bulk_tokens}}, against the {{night_room}} we can promise. So growth shows up as jobs refused at the door, months before urgent answers slow down.

Each accelerator we add lets us promise another {{acc_night}} a night. First ask whether some jobs can take a later deadline, since the day has gaps too. Then buy, before the jobs arrive.

Which of the two needs sets the size depends on our assumed speeds. If urgent passes reach more than {{turn_eff}} of an accelerator's best speed, the busiest hour needs fewer than the night does. Then the night sets the size.

What should each kind of token cost? While urgent texts set the pool's size, they should carry most of its price. Nightly tokens ride on room that is already paid for, so they can be cheap.

Once the night is full, that ends. Every accelerator added for jobs is one that they should pay for.
