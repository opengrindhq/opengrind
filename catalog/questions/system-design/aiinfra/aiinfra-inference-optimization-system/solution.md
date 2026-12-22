## The question {#question}

Teams across a company train models and serve them to many users. Design the system that takes a trained model and a target, such as a lower wait or a lower cost, and hands back a version that runs faster. The new version must answer the way the original does. The team must be able to show that it does, and to catch a slower or different version before it reaches production.

{{figure: question}}

We'll follow one model. Meera runs the assistant on an insurance company's Claims team. It answers customers and reads long claim documents, on {{fleet_now}} at its busiest hour.

She hands us her model with one promise to keep: no more than {{target_ms}} between one word and the next. We'll make several faster versions of it, and most of them lose, each for a different reason.

Omar, on the Fraud team, will use the same machines after her. He must never see a claim.

## What we're building {#scope}

A few words first. A **token** is a piece of a word, the unit a model reads and writes. A **step** is one pass over the model, which writes one token for every answer it's working on.

An **accelerator** is a chip built for a model's arithmetic, such as a GPU, with its own fast memory. The model's **weights** are its learned numbers, each stored in 16 bits to begin with.

Now ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What kind of model, and what traffic does it get? | Mostly language models. Take one of {{params}}, handed over at 16 bits. An average prompt is {{prompt_tokens}} and an answer {{answer_tokens}}. The fleet reads new prompts a piece at a time, in the same steps that write answers. |
| What does a team ask for? | A target. This team wants the most answers from each accelerator, with no more than {{target_ms}} between tokens, even for the slowest one in a hundred. |
| What hardware do we have? | Two kinds, and more will come. The large one has {{acc_memory}} and costs {{price}}. The small one has {{small_memory}}, reads and computes far slower, and costs {{small_price}}. Both do arithmetic twice as fast at 8 bits as at 16. |
| What counts as the same answers? | That's yours to propose. Teams give you prompts they care about. A version that's better on average and worse at one thing they do isn't acceptable. |
| How many models, and how much may a search spend? | About {{versions_day}}, from many teams, and {{models_active}} in service. Each may spend {{budget_h}} of accelerator time on each kind of hardware. |
| What changes after a version ships? | Every few weeks a new runtime comes: the compiler, the driver and the low-level code together. It touches every model. The model registry, the service that ships releases, will ask you first. |

So we build a service that takes a model and a target, and hands back a faster version for each kind of hardware, or says why none is worth it.

It shows that no group of prompts got worse. It keeps every result while it still holds, and stops a slower or different version before users meet it.

How well? In every group of prompts, a new version may differ from the original on at most {{bar_pct}} of tokens. A speed we report must come out the same on another day and another machine, within a spread we state. One team's weights and prompts are never readable by another.

We leave out rolling a version out across the fleet, and how the fleet batches requests. We also leave out guessing tokens ahead with a second, smaller model, and judging whether a different answer is a better one.

## The numbers that matter {#numbers}

Five numbers shape this design.

**{{target_ms}} a token.** That's how long one step may take. We judge every version by how many answers it fits in that time.

**{{weight_bytes}} of weights.** A step reads all of them, however few answers it writes. It also says which accelerators can hold the model at all.

**{{bar_pct}} of tokens.** This is the bar: how different a version may be, in every group of prompts, before we refuse it.

**{{run_spread}} between runs.** Time the same version twice, with everything held still, and the results still differ by about this much. It says how small a gain we can trust.

**{{budget_h}} a search.** A full trial of one version takes hours, so we can only afford a few. Which ones come first is most of the design.

{{all-numbers}}

## Step 1: Split one step into its parts {#alone}

Meera wants her model faster, and there are a dozen known tricks. We can't pick one until we know what the model spends its time on.

Start with one answer, alone on one accelerator, and time one step.

{{figure: one-step@sixteen}}

> Think first: One answer is being written, a token a step. What does each step wait for?

Two things fill the step. First come gaps. The model runs as hundreds of small pieces of work, and the accelerator waits a moment between them. Together that costs {{gap_ms}}.

Then it reads every weight from memory, {{weight_bytes}} of them, in {{weight_read_ms}}. The arithmetic runs while the weights arrive. For one answer it's done almost at once, so it never shows.

So the whole step takes {{solo_step_ms}}, and most of that is waiting for memory. A faster calculator wouldn't help at all.

**Quantization** attacks exactly that: storing each number in fewer bits. Weights stored in 8 bits rather than 16 are half as much to read.

{{figure: one-step}}

The read halves and the gaps stay. The step is {{solo_gain}} as fast, and not twice, because only one of its parts shrank.

The cost is accuracy. Rounding each weight to 8 bits moves every answer a little, and we have no way yet to say how much is too much. For now we try it out.

The 8-bit version goes to a test copy of Meera's fleet, under full traffic. The gain is gone. It writes hardly more tokens a second than before.

## Step 2: Count the answers that fit in one step {#full}

8-bit weights gained nothing in service. But Meera's fleet never runs one answer. Each accelerator writes dozens at once, and a step does work for all of them.

> Think first: Dozens of answers share each step, up to the target. Which changes let more of them fit?

Add answers until the step takes {{target_ms}}, the most Meera allows. Three kinds of work fill it, besides the gaps:

- The weights are read once, whoever shares the step.
- Each answer adds its own arithmetic, {{stream_math_ms}}. That includes the new prompts being read beside it.
- Each answer adds a read of its own **cache**, the notes a model keeps on every earlier token, {{stream_cache_ms}}.

Arithmetic and the weight read run side by side, so only the longer one counts. The cache is different. A model is a stack of layers, and each reads its own part of the cache with little arithmetic beside it. So the cache reads come on top, and so do the gaps.

{{figure: full-step@now}}

As handed over, {{fit_now}} fit. Their arithmetic takes {{math_now_ms}}. The weights arrive during that time and are done first, so reading them costs nothing extra. That's where the gain went: we halved a part nobody was waiting for.

The parts that add up to the step are its **bottleneck**, what the work is really waiting for. A **recipe**, one set of changes to a model, gains only when it shortens one of them. So we can count what every recipe fits before we build it.

At 8 bits, two of them are easy to mix up. With 8-bit weights, the numbers are only stored that way. They're widened back to 16 bits before each calculation, so just the read gets shorter. 8-bit arithmetic calculates on the 8-bit numbers directly, which is faster, but also rounds the values flowing through the model.

{{figure: full-step}}

| Recipe, each on top of the last | Verdict |
|---|---|
| Compile the step: join the small pieces of work into one program | Works at a cost: the gaps nearly vanish, for {{fit_compiled}}. Safe, but a small gain |
| 8-bit weights | Breaks: the read is already hidden, so halving it adds no answers |
| 8-bit arithmetic as well | Works at a cost: the arithmetic halves, for {{fit_math8}}. Large values inside the model round badly |
| An 8-bit cache as well | Our pick to build first: both parts that count are halved, for {{fit_cache8}} |

Four-bit weights would do no better. They shrink the same hidden read further, with the most rounding of all.

These are sums, not measurements. They assume a full, even step, and arithmetic that really doubles at 8 bits. So they give an order to try things in, and never a speed to promise.

Everything at 8 bits more than doubles the answers on paper. Does it still say what Meera's model says?

## Step 3: Compare the two models word for word {#replay}

We ask both models about the same claim. Meera's writes "Your claim is approved". The 8-bit one writes "Your claim has been approved". From there no two words line up, though nothing is wrong.

{{figure: same-words@free}}

> Think first: The new version words things a little differently. How do you count real differences, and not the ones that follow from them?

Don't let the new version write its own answer. Give it the prompt, then the original's own answer, one token at a time. At each place, ask which token it would have picked next. Then carry on from the original's token anyway.

This is **teacher forcing**: making a model follow an answer it's given.

{{figure: same-words}}

Take each word as one token. The original wrote "Your claim is approved for 450 dollars", seven words. Fed those, the new version would pick "has" in the third place, and agrees on the other six, the amount included. That's one place in seven.

One difference can't push the rest out of line now. The share of places where the two differ is the **disagreement rate**. It needs no list of right answers, so any prompt Meera cares about can count.

| Option | Verdict |
|---|---|
| Compare the finished texts | Breaks: one harmless difference early on changes every word after it, so nearly every recipe fails |
| Score both on questions with known answers | Works at a cost: it measures what users feel, but most of Meera's prompts have no answer key |
| Feed it the original's answer, and count where it would differ | Our pick |

The replay has to go a step at a time, as real serving does. In one fast pass, the version would never read its 8-bit cache back, so the cache's rounding would never show.

The cost: this check says "different", never "worse". A version with a better answer is refused as if it were a bad one.

Over all of Meera's prompts, the all-8-bit version differs on 1.1% of tokens. The bar is {{bar_pct}}. It looks safe to ship.

## Step 4: Judge every group of prompts on its own {#groups}

The all-8-bit version differs on 1.1% of tokens overall. On long claim documents alone, it differs on 3.1%. They are {{slice_prompts}} of {{set_prompts}}, so the average hides them.

{{figure: group-rates@whole}}

> Think first: The new version passes on average. What could it still have broken, and how small a group can you judge?

Freeze Meera's prompts into a set that no recipe is ever tuned on. Label each prompt with its group: everyday questions, code, other languages, long documents. A **slice** is one such group, judged on its own. Every slice must pass the bar of {{bar_pct}} by itself.

A small slice is also a noisy one, since one odd prompt moves its average. So it must land under the bar by a margin.

The margin comes from the **standard error**: how far an average moves by luck, from one sample of prompts to the next. It shrinks as the slice grows. We ask for {{strict_se}} standard errors.

Each prompt gets its own rate, and a slice's rate is their average. So the margin depends on how many prompts there are, not how many tokens. The tokens of one bad answer go wrong together, so five hundred of them can be one accident.

One prompt's rate usually lies about {{prompt_spread}} from its slice's average. We took that from past versions, and fixed it before this check. Long documents have {{slice_prompts}}, so their margin is {{slice_margin}}, and they pass at {{pass_line}} or less. The all-8-bit version measures 3.1%, and is refused.

{{figure: group-rates}}

Why long documents? An 8-bit cache rounds the notes on every earlier token, and a long document has thousands of them.

So we build one more, the **mixed version**. It keeps the cache at 16 bits in the half of the layers where rounding did the most harm. We find those layers on long documents outside the frozen set. The rest stays at 8 bits.

The mixed version measures 1.1% on long documents, and passes everywhere. It still fits {{fit_mixed}}.

Why so strict a margin? We judge many slices of many versions, so luck gets many tries. At {{strict_se}} standard errors, a slice that truly sits at the bar passes less than once in a hundred times.

The price is that good versions near the line get refused. If the mixed version's true rate on long documents is 1.1%, another draw of prompts would refuse it about one time in six. And each slice needs a few hundred prompts. A rare use has to be merged into a larger group, where it can still break unseen.

On paper the mixed version fits {{gain_mixed}} as many answers. Nobody has timed it yet.

## Step 5: Measure the speed users will get {#load}

We time the mixed version with as many answers as memory holds. Tokens a second look fine, but each user waits {{peak_ms}} for a token, and Meera promised {{target_ms}}. Nobody will ever be served at that speed.

> Think first: At which load do you measure a version, so that the speed is the one Meera's users get?

Measure at the promise. A **bench machine**, one that only runs measurements, sends the version requests with the prompt and answer lengths of Meera's traffic. They arrive at random moments and never wait for earlier ones to finish, because real users don't.

The load rises in steps, {{loads}} in all, set around the speed our sums predict. At each one we record the **tail latency**. Here that's the time between tokens that only the slowest one in a hundred exceeds.

{{figure: rising-load}}

At 4,400 tokens a second, the slowest waits are 28 ms. At 4,600 they are 33 ms. A straight line between the two crosses {{target_ms}} two-fifths of the way along, at 4,480 tokens a second. That's the speed we report.

The original, measured the same way, gives 2,460. So the mixed version writes 1.8 times the tokens, close to what the sums said. Both land a little under their sums, because real requests come in bunches.

One setting matters here: how large a piece of a prompt each step may read. Large pieces make the slowest steps. So each version runs with the piece size that suits it, as part of its recipe.

The cost is time. Every load has to run for minutes.

The next day we measure the same version again, to be sure. It comes out more than a tenth slower.

## Step 6: Make a second run agree {#steady}

The same mixed version reads 4,480 tokens a second on Monday and 4,020 on Tuesday. That gap is larger than the whole gain from compiling. With runs like these we can't rank anything.

{{figure: eight-runs@loose}}

> Think first: Two runs of the same version differ by a tenth. What do you hold still, and what do you do about the rest?

Hold everything still except the version:

- The machine runs one job and nothing else.
- Its clock is fixed at the speed production machines settle to, since a chip slows down as it warms up.
- The first minute of each load is thrown away, while caches fill.
- Before each session, the machine times a **reference model** whose speed we know. If the result is off, the machine leaves the pool. Whatever it measured since its last good check is done again elsewhere.

Even healthy machines differ a little, and that shifts every run on one of them the same way. So we divide each run by how fast its machine usually is on the reference model, compared with the rest of the pool. Past measurements show that two machines then agree as well as two runs on one machine do.

Then repeat. We do {{repeats}} at each load, half of them on each of two machines, and keep the average. One run still lies about {{run_spread}} from it.

{{figure: eight-runs}}

Before, eight runs lay between 3,900 and 4,810. Now they lie between 4,270 and 4,700, and their average is 4,480.

From that spread comes the **noise band**, the smallest difference between two results that luck rarely explains. We compare two averages of {{repeats}} each, and ask for {{strict_se}} standard errors again.

That gives a band of {{band_pct}}. A difference of 2% could be luck. One of 6% almost never is.

Why not keep the best run? It's the luckiest one, and more tries would make any version look faster.

The cost adds up. {{loads}}, {{repeats}} at each and {{point_min}} a run make {{bench_h}} of accelerator time for one version. The machines can't serve anyone meanwhile. And the band has a blind spot: a real loss of just that size is missed half of the time. Luck hides it as often as it adds to it.

We trust the number now, on this kind of accelerator. Meera asks whether the small, cheap kind would do.

## Step 7: Start again on each kind of accelerator {#kinds}

The small accelerator costs less than a third as much an hour. But it holds {{small_memory}}, and Meera's weights are {{weight_bytes}}. The original doesn't even load, so nothing we measured carries over.

> Think first: The mixed version won on the large accelerator. What do you know about the small one?

Very little. So treat each kind of hardware as its own contest. It gets its own sums, its own versions, and its own pool of bench machines with their own reference and spread. Quality is checked on each kind too, since its low-level code rounds in its own way.

{{figure: small-kind}}

At 8 bits the weights fit in the small one's memory. But reading them takes about {{small_w8_ms}}. That's the whole of the target, with no room left for answers. So 4-bit weights, which gained nothing on the large kind, are the only way in here.

With them, and 8-bit arithmetic, the sums fit {{small_fit}}. Is that worth it? Only one thing can be compared across kinds: what a million answer tokens cost, at the target.

By the same sums, that's {{cost_small}} on the small kind and {{cost_mixed}} for the mixed version on the large one. The accelerator is cheaper, but it writes so little that each token costs more.

We build and measure one version to test the sums. Even at twice the speed they predict, the small kind would still lose. So the search there ends, and the report says why.

A model with little traffic can come out the other way. It can't fill even one accelerator, so the cheaper one wins. That's why we ask again for each model.

The cost is that every kind needs its own bench machines, and every model a search on each kind it might run on.

For Meera we picked versions by hand. About {{versions_day}} arrive, on every kind, and someone has to decide what to try.

## Step 8: Spend the budget on the best bets {#search}

A recipe is compiled or not. It treats weights and arithmetic in one of four ways: both at 16 bits, 8-bit weights alone, both at 8, or 4-bit weights with 8-bit arithmetic. Its cache is at 16 bits, at 8, or mixed.

That makes 24 recipes. Judging one fully takes {{candidate_h}}, so all of them take {{grid_h}}. A model gets {{budget_h}}.

> Think first: There are 24 recipes, and time to judge a handful. Which do you try first, and when do you stop?

Let a **planner** choose the order. For each recipe it works out the extra answers it would fit, as we did in step 2. Then it multiplies by the chance that such a recipe passes the quality check, taken from past searches. That's its **expected gain**, and the highest goes first.

If a team's target is a shorter wait or less memory, the planner counts milliseconds or bytes saved instead.

Here is Meera's search again, as the planner would have run it.

{{figure: best-bets}}

All-8-bit would add 91 answers, and half of such versions pass, so it scores 45.5. The mixed version adds 63 at seven in ten, for 44.1. The two are close, and a failed check costs about an hour, so their order hardly matters.

Each version is built, then checked, and only then measured. A build takes {{build_h}}, finding the layers that need a 16-bit cache included. A check takes {{check_min}} and a measurement takes hours, so a version that will be refused should be refused early. All-8-bit fails its check, and is never measured.

One failure teaches us more. The planner strikes off every recipe that rounds all that the failed one rounded: all-8-bit without compiling, and all-8-bit with 4-bit weights. The mixed version is a close relative, so its chance drops to six in ten. At 37.8 it's still next.

It passes, and is measured. The search stops when the budget is spent, or when nothing left could beat the best by more than the noise band. The version with a 16-bit cache adds only 43 even if it passes, so it can't beat 63. The search ends after {{search_h}}, the original's own answers and measurement included.

| Option | Verdict |
|---|---|
| Try every recipe | Works at a cost: nothing is missed, for over four times the budget |
| Let each measurement suggest the next recipe | Works at a cost: needs no sums, but spends measurements learning what the sums already say |
| Extra answers times the chance of passing, highest first | Our pick |

Many teams share the bench machines. {{versions_day}} at a full budget each keep nine machines of a kind busy, so a pool holds {{bench_pool}}, a quarter of it spare. We share it by accelerator-hours, not by models sent, so a team that sends a dozen waits behind its own share.

The cost: a recipe that the sums get wrong is tried late or never. So we compare each result with its sum. A kind of hardware that keeps missing gets its sums corrected.

Was it worth it? At the busiest hour, Claims now needs {{fleet_after}}, not {{fleet_now}}. At that load, the accelerators set free make up for a full budget in {{payback_h}}.

Next week, Meera sends a retrained model under the same name.

## Step 9: Name a result by everything that made it {#names}

Meera's retrained model is still called "claims". A lookup by name finds last week's results, and says the mixed version passed. It never saw these weights.

> Think first: A retrained model comes in under the old name, and next month a new runtime. Which old results still hold?

Ask what a result depends on, and put all of that in its name, and nothing else:

- Every result: the weights, the recipe with the settings it runs at, the kind of hardware, and the runtime.
- A quality check adds the frozen prompts.
- A speed measurement adds the traffic's lengths and the target.

The weights go in as a **content hash**, a short fingerprint worked out from the bytes. Two different sets of weights get different fingerprints, whatever people call them.

Each result is a row in a database, and it's never changed. A new measurement adds a new row. The planner keeps its plans there too. The built files are stored under their own hash, so what was checked, what was measured and what ships are the same bytes.

Now what changed says what to redo.

{{figure: what-changed}}

New weights mean a new search. New prompts mean only a new check, since no speed has them in its name. New lengths or a new target mean new sums and new measurements, and the order of recipes may change.

A new runtime touches all {{models_active}}. But it rarely changes which recipe wins. So for each model we rebuild, check and measure only the version we chose.

We start at the two loads on either side of the speed it reported last time. If both break the target, or both keep it, we step down or up until one does each.

That takes about {{recheck_all_h}} on one kind of hardware, a little more when speeds have moved. Searching every model again would take {{research_h}}, mostly to pick the same recipes.

The cost is what we forget. Anything left out of the name gives a stale answer that looks right. A few old results are measured again each week to catch that. And a recheck alone misses a recipe that the new runtime has made the best.

Then runtime 8 arrives. The mixed version is rechecked on it. It reads 4,210 tokens a second, where it used to read 4,480. Does it ship?

## Step 10: Stop a release that is really slower {#gate}

On runtime 8 the mixed version is 6% slower. That one is easy to see, so Claims stays on 7. Runtime 9 repairs most of it, and ends 2% under runtime 7.

Then 10, 11 and 12 each lose about 2% more. Each loss is small enough to be luck. Together they come to 8%, and nobody ever said yes to that.

{{figure: five-releases@one-drop}}

> Think first: A new runtime makes the version a little slower. When is that a reason to stop it?

Before the registry ships anything, it asks a **regression gate**: a check that refuses a release that is slower, or different, than what we have. The gate compares with two results.

The **last good result** is the latest version that passed and really went into service. A release slower than that by more than the noise band, {{band_pct}}, is blocked.

The **anchor** is the speed on the day the recipe was chosen. It doesn't move by itself. A release more than {{drift_pct}} below it is blocked too.

One band of that is noise. The other is the slow loss we accept before paying for a fresh search.

{{figure: five-releases}}

Runtime 8 reads 4,210, too far under 4,480, and is blocked for this model. Other models that pass move to it.

Runtime 9 is compared with 7, the last one in service. It reads 4,390 and passes. Then come 4,310, 4,220 and 4,120, each within the band of the one before. The last is 8% under the anchor, so the gate stops it, and Claims gets a fresh search.

The quality check runs again as well, since a new runtime rounds differently. If the gate can't get an answer, the release waits. An owner may accept a known loss. That moves the anchor, with a name and a reason on the row.

| Option | Verdict |
|---|---|
| Block anything 1% slower than the last run | Breaks: two results for the same version often differ by more, so good releases fail at random |
| Compare with the last good result only, beyond the band | Breaks: each small loss passes and becomes the next one's starting point, so they add up without end |
| The last good result beyond the band, and an anchor for the slow slide | Our pick |

The cost: with {{models_active}} to judge, luck blocks a good one or two at each runtime. We measure those again and average both results, never picking the better one. That second look also lets a few more real losses through, and the anchor has to catch them as they add up. And a model may sit on an old runtime for weeks.

All of this ran Claims' weights and customers' words on machines that Omar's Fraud team uses an hour later.

## Step 11: Keep each team's model and prompts apart {#teams}

Meera's frozen prompts hold real customers' claims, and her weights learned from them. A checker holds both while it works, and Omar's job runs next on that machine. The company must be able to show that he can't read either.

{{figure: one-machine@claims}}

> Think first: Omar's job runs on the machine Meera's just left. How do you show that he can't read her prompts?

Give each job only what it needs, and only while it runs. That rule is **least privilege**: no more access than the job requires.

A job starts in a fresh, sealed environment. The planner hands it a key that opens one team's folder and stops working when the job ends. Then the accelerator's memory and the local disk are wiped before the next job.

Bench machines hold only her weights. They get the lengths of her prompts and never the prompts, since random text of the same length takes the same time to serve.

{{figure: one-machine}}

Omar's job starts with a key to Fraud's folder. It asks for Claims' prompts and is refused, and the refusal is logged with the job and the team.

Now say Omar sends in weights with the same hash as Meera's. He gets a new search, not her results. An instant reply would tell him that Claims has that exact model. So a result is found only by the team that owns it, unless the model is one every team may read.

| Option | Verdict |
|---|---|
| Trust the workers' code | Breaks: recipes run compilers and teams' own model code, and one mistake reads any folder the worker can |
| Separate machines for each team | Works at a cost: right where the law asks for it, but otherwise most of them sit idle |
| A short-lived key for each job, a wipe between jobs, and probes that look for leaks | Our pick |

How do we show it works? We plant marked text in one team's folder and in a job's memory. A **probe job** then runs as another team, on every machine, every day. It tries to read both, and must find nothing.

The cost is a little time on every job, for the wipe and the fresh start. Two teams with the same private weights pay for two searches. And a probe finds only the kinds of leak we thought to look for. This is the final design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

First, Meera's next model, from the day she sends it to the day it's ready. One checker goes quiet on the way.

{{figure: flow-search}}

And a new runtime, one model at a time.

{{figure: flow-release}}

Nothing a user touches waits on any of this. If the whole system stops for a day, every version in service keeps running, and new ones wait.

## In the interview {#interview}

Start with one step of the model, before any box. What the step waits for decides which recipes are worth building. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the model, the target, the hardware, what "the same answers" means |
| 9 | Steps 1 and 2: the parts of a step, then the answers that fit in it |
| 9 | Steps 3 and 4: replaying the original's answers, a bar for every group |
| 9 | Steps 5 to 7: speed at the target, runs that agree, the other hardware |
| 7 | Steps 8 and 9: which recipe first, and what a result is named by |
| 6 | Steps 10 and 11: the gate, and keeping teams apart |

Draw the full step early, with the weight read hidden under the arithmetic. It explains why a famous trick gains nothing here.

Expect pushes on a tighter target, smaller models, harmless differences, and a fleet slower than your bench. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with one step for one answer, and let each version of Meera's model fail in its own way.

1. A dozen tricks and no way to choose: split one step into its parts.
2. A gain that vanished under load: count the answers that fit in the target.
3. Two answers that drift apart: feed the new version the original's words.
4. An average that hid long documents: a bar and a margin for every group.
5. A speed nobody is served at: raise the load until the slowest waits meet the target.
6. Two runs that disagree: hold the machine still, repeat, and state the band.
7. A cheap accelerator: new sums, new checks, and a price for a million tokens.
8. More recipes than hours: the best expected gain first, and the check before the measurement.
9. A new model under an old name: name each result by everything that made it.
10. Small losses that add up: compare with the last good result and with an anchor.
11. Two teams on one machine: a key for each job, a wipe after it, and probes that look for leaks.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### When the order of recipes changes {#other-targets}

The order in step 2 belongs to one target. Say Meera halves hers. Now few answers fit in a step, and their arithmetic no longer covers the weight read.

{{figure: half-target}}

As handed over, only {{half_now}} fit. Compiling, a small gain before, takes that to {{half_fit}}. 8-bit weights, worth nothing before, take it to {{half_fit8}}.

The planner does the same sums with the new target.

The first token is another case. Reading a prompt is nearly all arithmetic, so only faster arithmetic helps it.

Now say Meera's prompts are about to double in length. Each answer then reads nearly twice the cache, and an 8-bit cache rounds nearly twice the notes. So collect a group of the longer prompts first, and check the version on it before the change goes live. If it fails, the version with a 16-bit cache is ready.

### Beyond counting different tokens {#right-answers}

A token count treats "has" for "is" like "denied" for "approved". Two more measures help.

The first is how sure the version is: at each place, compare how much chance both models give to the original's token. A drop there shows trouble before the picks change.

The second uses prompts with a known answer. Count them in pairs: right before and wrong now, against wrong before and right now. If the first count is clearly larger, the version is worse, not just different.

The original isn't perfectly steady either. Answers that share a step in a different mix can round differently, so it may differ from itself on a few tokens in a thousand. No bar can sit below that.

If a version fails a slice narrowly, add fresh prompts to that slice and judge all of them together. Never judge the fresh ones alone and keep the better result.

### When a worker stalls or the planner restarts {#lost-work}

A worker holds each job on a **lease**, a claim that runs out unless it's renewed. The worker renews it every minute. A checker that goes quiet for five minutes loses the job.

{{figure: late-report}}

The planner gives the job out again as attempt 2. If the first checker was only slow, its report arrives later with attempt 1 on it. The planner accepts a report only from the current attempt, in one atomic update, so the late one is dropped. Each attempt writes its own files.

The planner saves its plan in the results database before it starts. After a restart it reads the plan, sees which jobs have rows, and carries on. What's lost is the job in flight, at most a few hours of bench time.

### Sharing the bench machines {#bench-pool}

Each bench machine has one accelerator, and a quarter of the {{bench_pool}} is spare. That covers machines out for repair, uneven days, and rechecks.

After a new runtime, a full recheck fills the spare hours for about {{recheck_days}}. So order matters there too. Models with a release waiting go first, then the ones with the largest fleets. The rest stay on the old runtime until their turn.

A security fix can't wait that long. Then searches pause and the whole pool does rechecks, which takes {{recheck_rush_days}}. The models most exposed to strangers go first.

### When the fleet is slower than the bench {#fleet-slower}

Meera's fleet writes fewer tokens a second than we reported. Check three things, in this order.

First, is it the same thing? Compare the hash of the files and the runtime in service with those on the result's row.

Second, is it full? A fleet that keeps spare room runs below its limit, so each accelerator writes fewer tokens and nothing is wrong. Compare the wait between tokens at the load it really carries with the bench's wait at that load.

Third, has the traffic moved? Longer prompts mean more arithmetic and more cache for each answer. A hot machine room can also hold clocks below the bench's.

If the lengths moved, take new ones and measure again. They're in the measurement's name, so the old row stays true for the old traffic.

### Pruning and smaller models {#new-weights}

Two more ways to a faster model need training. **Pruning** removes weights that matter least, then trains the rest a little to recover. **Distillation** trains a smaller model to copy the large one's answers.

Both can gain far more than rounding, since a smaller model does less of everything. Both also make new weights, so the result comes in as a new model, with its own hash and training budget. It meets the same check and gate.

Expect it to differ on far more tokens than a rounded version does. Then the bar of {{bar_pct}} is the wrong test, and prompts with known answers have to decide.

The training data must share no prompt with the frozen set. Otherwise the model has seen the exam.

### A loss too small to see in one model {#small-slips}

Say a new runtime makes every model 2% slower. That's inside the noise band, so all {{models_active}} pass the gate. The company still pays for 2% more accelerators.

Average the change over all the models rechecked on one kind of hardware. The noise of that average falls with the square root of how many there are, so a loss of 2% stands out after a dozen or so.

A loss in every model is the runtime's fault. Its owners fix it, or someone accepts it by name.
