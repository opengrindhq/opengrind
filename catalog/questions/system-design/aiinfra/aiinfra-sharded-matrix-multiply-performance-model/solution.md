## The question {#question}

Training and serving a big language model means multiplying very large tables of numbers. One accelerator is too slow for that, so the work is split across many. There are several ways to split it, and a bad one can take twice as long as a good one. Build a model that predicts how long each split will take, before anyone writes the code.

{{figure: question}}

Meera is planning a new language model. One of its layers multiplies its input, a row of numbers for each token, by a table of numbers the model has learned. She has a machine with eight accelerators, and has to choose how to split the multiply over them.

She asks about two calls that use the same table. A training call has thousands of tokens. A serving step has a few dozen. She also asks whether eight machines would be faster than one.

Beside her calls we keep a tiny multiply, small enough to check every count by hand.

```text
tokens        table         output
[1, 2]   ×    [5, 6]   =    [19, 22]
[3, 4]        [7, 8]        [43, 50]
```

The first answer, 19, is 1 × 5 plus 2 × 7. Two accelerators, A and B, will share this one. A starts with the first token and must end with that token's answer. B has the second.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What is being multiplied, and is it training or serving? | Both, for one layer. Each token comes in as {{in_width}} and goes out as {{out_width}}. A training call has {{train_tokens}}, a serving step {{serve_tokens}}. Every number is 16 bits. |
| What hardware, and how is it joined? | {{group}} to a machine, on a fast link. Between machines the network is about ten times slower. Price one machine first, then {{machines}}. |
| Where does the data start, and where must it end? | In training, each accelerator starts with its own tokens and must end with those tokens' output. In serving, every accelerator has the whole small input and needs the whole output. The weights are stored in equal parts, whichever suit the split. |
| How right must a prediction be? | Within {{err_pct}} of the measured time, on nine runs in ten. People will drop a split without trying it. |
| Can we run anything on real machines? | Yes, on a reserved block of {{machines}}. Enough to measure the hardware and settle a close call, not to try every idea. |
| Do we write the multiply, or the library that sends data? | No. Take both as they are, and predict what they reach. |
| Who asks, and how fast do they need an answer? | A few dozen engineers on one planning team, with nothing to hide from each other. They try many shapes, so an answer takes well under a second. |

A few words first. A **token** is a piece of a word, the unit a language model reads. An **accelerator** is a chip built for these sums, such as a GPU, with its own fast memory. The **weights** are the numbers the model has learned, here the table that every token is multiplied by.

So our model takes the shape of a call, the group and the hardware. For each split it predicts a time, and says where that time goes: sums, reading memory, and sending. It says at what size the sending stops hiding behind the sums. And it rules a split in or out, or says it can't tell.

It must also notice when it has become wrong, before its users do.

We leave out making the multiply or the library faster, choosing the splits for a whole model, and predicting how well a model learns.

## The numbers that matter {#numbers}

Four numbers shape this model.

**{{weight_bytes}} of weights.** If a split needs the whole table, each accelerator must fetch nearly all of it.

**{{train_tokens}} in the training call.** Each weight is used that many times once it's read. So the sums set the time.

**{{serve_tokens}} in the serving step.** The same weights, used only that often. Here reading them sets the time.

{{figure: two-calls}}

**{{err_pct}} of error allowed.** This says how far apart two predictions must be before we may drop one.

{{all-numbers}}

## Step 1: Cut the multiply three ways {#sums}

On one accelerator, Meera's training call is {{one_acc_us}} of sums. She has eight. The simplest prediction counts the sums each one does, and divides by its speed.

> Think first: Meera's multiply can be cut along any of its three sizes. Which cut leaves an accelerator with the fewest sums?

A multiply has three sizes: the tokens, the numbers going in, and the numbers coming out. We can cut any one of them. The part one accelerator works on is its **shard**.

{{figure: cuts@outputs}}

In the **token split**, each accelerator takes some of the tokens and needs all the weights. In the tiny multiply, A makes [19, 22] outright.

In the **output split**, each takes some columns of the weights and needs every token. A makes the first column, 19 and 43.

In the **inner split**, each takes some of the numbers going in, with the weights they meet. A makes a part of every answer: 5, 6, 15 and 18. B's 14, 16, 28 and 32 complete them.

{{figure: cuts}}

Many people call the output split column parallel and the inner split row parallel. We name the size that is cut, so nobody has to remember which way round the table is written.

Now count. A sum is one multiplication, or the addition that goes with it, so here we count multiplications. The tiny multiply has eight, and A does four of them in every split. The total is fixed and the parts are equal, so no cut wins.

One correction before dividing by the speed. No real multiply reaches the speed its maker prints. We start at {{math_eff}} of it, and step 8 measures the true share.

That gives {{sums_us}} for a shard of the training call, whichever way we cut. So a count of sums can't choose between the splits. It also says nothing about what an accelerator must read, or be sent, before it can start. Is it even right for the small serving step?

## Step 2: Take the longer of sums and reading {#memory}

For the serving step, a shard's sums take {{serve_sums_us}}. But an accelerator must first read its part of the weights from its memory. In the output split that takes {{serve_read_us}}, several times longer.

> Think first: The serving step has very few sums. What else keeps an accelerator from finishing?

So count the bytes too. For each split, add up what a shard reads and writes: its tokens, its weights, its answers. Divide by how fast the chip really reads.

Adding that to the sums would be wrong. The chip reads the next weights while it works on the last ones. So the time is the longer of the two, and the shorter one hides.

This is the **roofline model**: the longer of sums and reading, each at the speed a chip really reaches.

{{figure: reuse@serving}}

Which one is longer depends on how often a weight is used after it's read. A weight is two bytes. Each token uses it for two sums, a multiply and an add. So for each byte of weights read, every token brings one sum.

In the time the chip reads one byte, it can do that one sum for about {{turn_tokens}}. With fewer tokens than that, it waits on memory. The serving step has {{serve_tokens}}, so it waits. A chip with faster sums wouldn't help it at all.

{{figure: reuse}}

In the training call each weight serves {{train_tokens}}. Reading takes {{train_read_us}} in the output split, and hides behind {{sums_us}} of sums. The other two splits read more, and still far less than the sums need.

The price is a second speed to know for each chip, and a count of bytes for each split. In training all three splits still tie. But an accelerator can't start on numbers it doesn't have.

## Step 3: Count what each split must send {#sends}

Take the tiny output split. A needs both tokens, and starts with only [1, 2]. It also ends with 43, which belongs to B's token. Our prediction charges nothing for either.

> Think first: A starts with one token and must end with that token's answer. In each split, what does it lack, and what does it hold for B?

Compare where the data starts with what each accelerator needs. Then compare what it makes with where the output must end. The gaps are what must be sent.

The weights are stored to suit the split: by column in the output split, by row in the inner split. In the token split any equal parts will do, and here A has the first column.

{{figure: handoffs@outputs}}

In the token split, each accelerator needs all the weights and has an eighth of them. So everyone gathers the parts they lack. Nothing is sent afterwards.

In the output split, each needs every token, so the input is gathered. Afterwards everyone swaps the answers that belong to others.

In the inner split, each needs one slice of every token, so the input is swapped. Afterwards the partial answers are added up across accelerators, and each keeps the totals for its own tokens.

{{figure: handoffs}}

A move that every accelerator joins is a **collective**, and these three have standard names. An **all-gather** leaves everyone with every part. In an **all-to-all**, everyone sends a different piece to each of the others. A **reduce-scatter** adds up partial answers and leaves each accelerator its share.

In the tiny multiply A sends two numbers in the token split, and three in each of the others. On Meera's call the sizes decide.

| Split | One accelerator sends | Because |
|---|---|---|
| Token split | {{token_send}} | nearly all the weights pass through it |
| Output split | {{output_send}} | the input, then a slice of the output |
| Inner split | {{inner_send}} | its partial answers are the full size of the output |

Nobody picks these moves. They follow from where the data starts and where it must end, so the model has to be told both. We now have bytes, and Meera wants time.

## Step 4: Charge for every round, not only the bytes {#rounds}

After a serving step in the output split, every accelerator needs the whole output, so the parts are gathered. By its bytes alone, that takes {{gather_bytes_us}}. The library's best way takes {{gather_us}}. What did we leave out?

> Think first: How long does it take eight accelerators to share a very small message?

A collective goes in **rounds**. In each round, everyone sends something and waits for it to arrive. A round has a fixed wait however little it carries, {{link_round}} on the fast link.

So the price is the rounds times that wait, plus the bytes over the link's speed. This is the **latency-bandwidth model**.

How many rounds? That depends on how the library passes the parts. Round a ring, each part goes from neighbour to neighbour, so eight accelerators need seven rounds.

{{figure: passing@ring}}

By doubling, each one swaps all it holds with a partner. What it holds doubles every round, so three rounds do it.

{{figure: passing}}

Both send the same bytes. But in a ring only neighbours send to each other. In doubling, far partners send at the same time and may share a link. For a large message that sharing can cost more than the extra waits, so libraries often keep the ring there.

| Option | Verdict |
|---|---|
| Bytes over the link's speed | Breaks: right for large messages, about half the real time for this gather |
| Rounds and bytes, always as a ring | Breaks: charges this gather {{gather_ring_us}}, for a way the library doesn't use at this size |
| Rounds and bytes, for the way the library picks | Our pick |

Now the serving step in the output split has a price. Every accelerator already has the small input, so nothing is sent first. It's {{serve_read_us}} of reading, then the gather, {{serve_us}} in all. Here the two really do add, since the gather needs finished output and the step is too short to cut up.

The cost is two constants for each link, and a table of which way the library picks at which size.

In the training call the messages are huge, and the rounds hardly show. Added to the sums, sending makes that call {{output_added_us}} in the output split and {{token_added_us}} in the token split. But do they really add?

## Step 5: Send while the sums run {#overlap}

Added up, the output split wins, {{output_added_us}} to {{token_added_us}}. But the link and the chip are separate parts, and good code keeps both busy.

{{figure: side-by-side@added}}

> Think first: The link can work while the chip multiplies. In the output split, what part of the sending can never hide?

Let each accelerator work through its shard in {{pieces}}, an eighth of the tokens at a time, as Meera's team does. (That this matches the eight accelerators is chance.) While the chip multiplies one piece, the link brings in the next and sends out the last one's answers. This is **overlap**: sending that runs at the same time as the sums.

{{figure: side-by-side}}

Two bits can't hide. The first piece must arrive before any sums start. The last answers leave after the sums end. Together they are about one piece's worth of sending.

So at best, the output split takes the sums plus one piece of sending. If the whole sending is longer than that, it takes the whole sending. This is exact for Meera's calls. It is too low when one of the two transfers dwarfs the other, and Go deeper has the full rule.

The chip has to start and feed each transfer, and the two share paths inside it. So sums beside a transfer run {{stretch_pct}} slower, and stretch to {{sums_beside_us}}. Step 2's rule doesn't show this, so it's one more constant to measure.

The sending, in pieces, takes {{output_cut_us}}. One piece of it shows, and the call takes {{output_us}}.

The inner split sends far more than fits under its sums, so its call takes {{inner_us}}.

The token split does better still. Its weights are known before the call starts, so they are fetched while the layer before is running. In turn, while this call's sums run, the link fetches the next layer's weights.

We assume those layers are about the size of this one. So each call has one fetch beside it, and takes the longer of its sums and that fetch. Here the fetch hides whole, and the call takes {{token_us}}.

The model asks how long the layer before takes, and charges any of the fetch that doesn't fit under it. With nothing before it, the call is back to {{token_added_us}}.

The order has turned round: the token split now leads. The model prints both parts, what is hidden and what shows, so Meera can see why.

More pieces would leave less showing. But every piece pays for its rounds again, so past some count the sending no longer fits under the sums. And the token split must keep the next layer's weights in memory while it works on this one.

The token split leads because its fetch just fits under the sums. How far does that hold?

## Step 6: Find where the sending stops hiding {#crossing}

Meera asks about a call of half the tokens, so half the sums. But the token split still fetches the same weights. That takes {{token_link_us}}, now far longer than the sums. (The output split's sending took about as long, but only by chance.)

> Think first: Double the tokens in the call. Which split's sending hides better, and which one's hardly changes?

Ask of each part what makes it grow. Sums grow with the tokens. The token split sends weights, and those stay the same size. So its fetch hides only in a call of more than {{hide_tokens}}.

{{figure: growth@weights}}

This is the **crossover point**: the size at which sending stops hiding behind the sums. Meera's full call has {{train_tokens}}, so it's only just past it.

The output split is different. It sends tokens and answers, and their bytes grow with the tokens just as the sums do. More tokens hardly help it. Only the share of its fixed rounds shrinks.

{{figure: growth}}

What does help it? A wider layer. The sums grow with the two widths multiplied together, and what is sent only with each one. More accelerators hurt it, because each has fewer sums and still needs every token.

At half the tokens, the token split can't finish before its fetch does. The output split takes {{half_output_us}}, and leads clearly.

So a pick is good only for the size it was made for. The winner changes a little below the crossover point, since the output split always has a piece showing. The model reports both sizes beside every prediction. Near them, a small change in tokens or in the link's speed changes the winner.

Inside one machine, both of the best splits hide most of their sending. Would eight machines be eight times faster?

## Step 7: Price the slow link and the fast link apart {#machines}

Spread the same training call over eight machines, and each accelerator has only {{wide_sums_us}} of sums. But the parts now cross a network about ten times slower than the fast link.

> Think first: Meera offers eight machines in place of one, and cuts the outputs across all of them. How long does her training call take now?

Price each link by what crosses it. The library works in two levels. First, each accelerator fetches over the network some of the tokens its own machine lacks. The eight in a machine share that work, so each token enters a machine once.

{{figure: two-links@between}}

Then the eight pass those tokens round on the fast link. This is a **hierarchical collective**: a move done in two levels, between machines and inside each one. The library runs one level after the other, so we add the two times, each with its own rounds and speed.

{{figure: two-links}}

| Option | Verdict |
|---|---|
| One price, at the fast link's speed | Breaks: most of the time is on the network, so eight machines look far faster than they are |
| One ring through every accelerator | Breaks: it moves at the pace of its slowest link, several times what the library takes |
| Two levels, each link priced apart | Our pick |

Of the three, the output split sends least here too. It needs {{wide_net_us}} on the network and {{wide_us}} on both links, against {{wide_sums_us}} of sums.

That sending alone is longer than the whole call on one machine, {{token_us}}. So cut one way, eight times the accelerators make it slower, for {{wide_cost}} the accelerator time. Using both links at once would help, but not enough to beat one machine.

The token split is no way out. Fetching the weights across machines takes {{wide_token_us}}.

So cut two ways. Give each machine tokens of its own, and cut the outputs inside it. Then nothing in the call crosses the network, and it takes {{two_way_us}}, more than five times faster than on one machine.

In training that isn't the end. Each machine now has its own idea of how the weights should change, and those changes must be added up across machines. That takes {{grad_net_us}}, longer than the whole call on one machine, however many tokens there are. So in training, more machines pay when each brings many more tokens.

The price of all this is two more constants, for the network. The model must also know which accelerators share a machine. And every speed and wait so far was a starting value.

## Step 8: Measure each constant on its own {#constants}

Suppose the fast link were a quarter slower than we assumed. The token split would take {{slow_token_us}} and the output split {{slow_output_us}}. The two are close either way, but the leader changes. So the pick rests on constants nobody has measured.

> Think first: The pick turns on how fast the link really is. What would you run to find out, and nothing else?

Run small tests that each show one constant alone. Such a test is a **microbenchmark**.

{{figure: small-tests@each}}

A large multiply shows what share of the printed speed it reaches. A multiply with few tokens shows the reading speed. One collective, timed at many sizes, shows a link. A multiply with a transfer beside it shows how much the sums slow down.

The third one gives a line. Where it starts is the rounds' wait. The flatter it climbs, the faster the link. A kink is where the library changes its way.

{{figure: small-tests}}

Say an almost empty gather takes {{empty_gather_us}}. The library doubles at that size, so that is three rounds of waiting, and one round is {{link_round}}. Then time a very large one. The rounds no longer show, and its bytes over its time give the link's speed.

A **runner** starts these tests on the reserved machines, for each kind of chip and each driver. A driver is the software that runs the chip and its links. Only one test runs at a time, so no other traffic is in the timing. A **fitter** turns the timings into a file of constants, with a version.

| Option | Verdict |
|---|---|
| The maker's printed speeds | Breaks: real code reaches a share of them, and the share decides close picks |
| Time every split of every shape | Works at a cost: right for the runs we make, but it waits for a free machine and never says why a split loses |
| Fit every constant at once from whole calls | Breaks: a slow link and a slow chip can give the same total, so one hides the other's error |
| Small tests, one constant each | Our pick |

The cost is machines set aside, and a new set of tests for every chip, link and driver. The constants now match the runs they came from. That says nothing yet about a shape nobody has timed.

## Step 9: Score it on shapes it has never seen {#held-out}

Meera will ask about shapes nobody has timed. She wants nine predictions in ten within {{err_pct}}. A model checked on its own data can't promise that.

> Think first: The constants fit every small test. How do you know the model is right on Meera's new shape?

Time a grid of whole calls: {{grid_shapes}}, each in every split and at four group sizes. That is {{grid_runs}} and costs {{grid_cost}} of machine time, cheap enough to repeat for each driver.

For this we write one small test program, around the multiply and the library as they are. It cuts a call into the same pieces and sends in the background. It runs each call several times over, so the weights of one are fetched behind the one before.

{{figure: shapes-grid@timed}}

Keep half the shapes away from the fitter, with every run of them. This is the **held-out set**. Score the finished model on those alone. A shape with even one run in the other half has already been seen.

The other half checks how the model puts its terms together. The constants stay as the small tests measured them.

Then score three kinds of call apart: those limited by sums, by reading, and by the link. One score for all can look fine while every call limited by the link is wrong. A version is published only when, in each kind, at most one run in ten misses.

{{figure: shapes-grid}}

Say that in the fitter's half, the calls limited by the link all run longer than predicted. It's tempting to lower the link's speed until they fit. First look for a term the model lacks.

Here there is one: step 5's short rule is too low when one transfer dwarfs the other. Adding the full rule fixes the cause.

If a miss in the held-out half leads to a change, those shapes have now been seen. Score the next version on fresh ones.

Is the test big enough? Runs of one shape tend to miss together, so we count shapes. One shape can be limited by sums in one split and by the link in another, so we pick shapes that give each kind at least {{part_shapes}}. Then a model that misses one shape in five fails a kind more than nine times in ten.

A model that misses exactly one in ten is another matter. It passes one kind nearly two times in three, and all three about one time in four. So aim well inside the limit. This is a first gate, and step 11 keeps watching.

The cost is that half the timed shapes never help us improve the model. Shapes outside the grid stay unproven, and are marked so. The model is now within {{err_pct}} on most runs. But the two best splits are nearly that close to each other.

## Step 10: Rule a split out only past the error {#margin}

The output split is predicted at {{output_ratio}} the token split's time. Each prediction may be off by {{err_pct}}. So the true order could be the other way.

{{figure: verdicts@times}}

> Think first: One split is predicted a tenth slower than another. May Meera drop it?

First, drop any split that doesn't fit in memory. For the rest, give a verdict only where the error can't change it.

Take the worst case. The best split is really slower than predicted, and the other really faster, each by the full error. The range around each prediction is its **error band**. Past 1.1 over 0.9, or {{out_ratio}} the best time, a split is still slower even then, so it's out.

{{figure: verdicts}}

The inner split is at {{inner_ratio}} the best, so its bar ends past the line and it's out. The output split is a close call, and the model says so.

For a close call, the runner times both on the reserved machines, with step 9's test program. So nobody writes the real code first. Plain library calls, one after another, would mislead: nothing would hide, and the output split would win, {{output_added_us}} to {{token_added_us}}.

Repeats of one run differ by about {{noise_pct}}, so a few repeats of each can separate a gap of this size. If they can't, the two are a tie, and Meera picks the one that needs less memory.

Once small shapes have passed their own test, the serving step gets its verdict by the same rule. The output split takes {{serve_us}}. The inner split has to add up partial answers and then share them, and takes {{serve_inner_us}}. That is past the limit, so it's out.

The token split reads all the weights for a few tokens each. That is {{serve_token_us}} before it sends anything, so it's out too. The split that leads in training is the worst one in serving.

These verdicts are for one forward call. Go deeper prices the whole training step the same way, and there it stays a close call.

The cost: a close call waits minutes for a machine, in place of a moment. It goes ahead of a grid's next run, so a grid doesn't hold it up.

And one prediction in ten may miss by more than the limit, so a good split can still be ruled out. The next step looks for those.

A shape outside the tested grid is never ruled out. It gets its prediction, marked unproven.

The verdicts are sound today. Then someone updates the driver.

## Step 11: Notice when the model goes out of date {#drift}

A new driver reaches half the machines. Calls between machines now take {{driver_pct}} less time there, and nobody told the model. Its predictions for them are past the error we promised.

> Think first: A driver update makes some calls faster than predicted. How does the model find out, and what may it still say?

This is **model drift**: a model going out of date because what it describes has changed. To see it, log every prediction with the version of its constants. When a call is timed, for a close call or in a real training job, log the timing with its machine and driver. A small job, the **watch**, compares the two.

{{figure: error-rows@before}}

Don't watch one average. Most calls are unchanged, so the average barely moves while one kind is wrong every time. Keep a row of errors for each driver, each kind of limit, and inside or between machines.

{{figure: error-rows}}

Three of these rows stay near zero. In the fourth, the predictions run high, call after call. When five shapes, one after another, miss the same way by more than {{err_pct}}, the row is marked unproven. Its shapes still get a prediction, but none is ruled out.

A smaller change can break our promise too, and seldom gives five misses together. So a slower alarm takes the average error of the row's last {{row_shapes}}. If that moves by more than {{shift_pct}}, the row is marked as well.

A row nobody uses would tell us nothing. So each night the runner times five shapes for every row, on reserved machines with that driver. A large change usually shows within a day or two, a smaller one within about a week.

Half the reserved machines now run each driver, so calls between machines are timed on four at most. For a full grid, all eight move to one driver.

A slow machine looks different. Its errors follow one machine, under any driver. We report the machine and leave the constants alone.

Then repair the row. Rerun the small tests for the new driver, score again, and publish a new version. Keep the old one for machines not yet updated. Last, look in the log for splits the old constants ruled out there, and time them.

One mistake never shows up in a log: a good split we ruled out, so nobody ran it. So each month we time {{spot_runs}} ruled-out splits, picked at random. If none of them wins, we can say with 95% confidence that at most about {{spot_bound}} of our rule-outs are wrong. If one wins, it's a miss in its row: find the cause, and time that row's other rule-outs.

The cost is timings that must come back from real jobs, tagged with their machine and driver. And while a row is unproven, its splits have to be timed. This is the final design.

## The final design {#final}

Here's the model and what surrounds it.

{{figure: map}}

First, Meera's question, from her shape to a verdict.

{{figure: flow-ask}}

And the day the new driver arrives.

{{figure: flow-refit}}

## In the interview {#interview}

Spend your time on one shard before the group, and on the group before the testing. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the shapes, where data starts and ends, the error allowed |
| 10 | Steps 1 and 2: the three splits, and sums against reading |
| 14 | Steps 3 to 6: what is sent, its price, what hides, and where hiding ends |
| 5 | Step 7: two links, and more than one machine |
| 11 | Steps 8 to 11: constants, scoring, verdicts, and going out of date |

Write the tiny multiply on the board early. It answers "what does each split send" faster than any formula.

Expect pushes on the backward pass, on splitting two ways, on why a ring is ever used, on small shards, and on a simulator in place of formulas. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with a count of sums, and added what each prediction lacked.

1. Every split has the same sums, so sums can't choose.
2. A serving step waits on memory: take the longer of sums and reading.
3. Data starts in one place and must end in another: count what each split sends.
4. Small messages cost more than their bytes: charge for every round.
5. Sending hides behind sums: charge only for what shows.
6. Weights stay the same size as calls shrink: find where hiding ends.
7. The network is slower than the fast link: price each apart, and give machines their own tokens.
8. A pick rests on its constants: measure each one alone.
9. A fit proves nothing about new shapes: score on shapes kept apart, by kind.
10. Two predictions within the error: call it close, and time both.
11. A driver changes: watch errors by row, and stop ruling out until it's measured.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These are the pushes that come after the core.

### Price the whole training step {#whole-step}

Training runs the layer forward, then backward. The backward pass is two more multiplies of the same size. One works out how the input should change, the other how the weights should.

{{figure: three-multiplies}}

The same rule prices them. The token split fetches the weights again, then adds up everyone's changes to them, which is as many bytes once more. Both hide behind two multiplies' worth of sums. The output split swaps and adds, the same moves as before in the other direction.

The whole step takes {{step_token_us}} in the token split and {{step_output_us}} in the output split. The gap is narrower than for the forward call alone. It's still a close call, so time both.

### Split two ways at once {#two-way}

Use one split for each link: tokens across machines, outputs inside.

{{figure: grid-of-two}}

Every machine keeps a full copy of the weights, an eighth on each accelerator. The call is small, so it runs in three pieces: more would cost more in rounds than they hide.

After the backward pass, each accelerator adds up its eighth of the changes with the same eighth on the other machines. That takes {{grad_net_us}}. On one machine, the whole training step was {{step_token_us}}. So for this call, eight machines win little.

But that cost depends on the weights, not the tokens. Give each machine twice the tokens of Meera's whole call, and it hides behind the sums of the backward pass.

### Ring, tree or doubling {#small-messages}

A **tree** passes a whole message along branches, from one accelerator to two, then four. It needs few rounds, but it sends the full message in each. A ring sends the fewest bytes, in the most rounds. Doubling has both good sides when the group is a power of two, and its far partners may share a link.

So libraries switch by size and by group. The model needs the switch points, and the kinks in step 8's line show where they are.

### When one transfer is much larger {#lopsided}

Step 5's rule is a floor: the real call is never faster, but it can be slower. Take a call in four pieces. Bringing in takes 40 units of time, the sums 32, and sending out 4.

{{figure: lopsided-call}}

The short rule says 44, all the sending end to end. But the last piece lands at 40, and still has to be multiplied and sent. That takes 9 more, so the call really ends at 49.

So take the longest of four:

- the sums, plus one piece of sending;
- all the sending;
- everything brought in, plus the last piece's sums and sending;
- the first piece brought in and multiplied, plus everything sent out.

We tried every order the link could use on over a thousand random small cases, and the longest of the four was exact each time.

A floor on a losing split is safe: if even its best case loses, it's out. A floor on the best split is not, since it could make a rival look worse than it is. So the model uses the full rule.

### When a part is too small to fill the chip {#small-shard}

A chip hands work to its many units in fixed tiles. A thin serving shard may not have enough tiles to go round, so some units sit idle. The fixed time to start a multiply shows too.

So a share fitted on large shapes is wrong here, and the prediction comes out too fast. Small shapes get their own test and their own share. Until those pass on held-out shapes, serving verdicts stay unproven.

Parts aren't always equal either. If the size doesn't divide by eight, price the largest part, since everyone waits for it.

### What each split holds in memory {#what-fits}

For Meera's training call, the largest thing an accelerator holds is:

- in the token split, a whole layer's weights, {{weight_bytes}}, and as much again for the next layer's;
- in the output split, every token's input, {{in_bytes}};
- in the inner split, partial answers the full size of the output, {{out_bytes}}.

Training adds to all three, since the inputs are kept for the backward pass. The output split may then hold the whole gathered input for every layer. The model adds these up for each split. One that doesn't fit is out before any timing.

### A shared link or a slow machine {#busy-link}

The constants come from quiet machines. If another job shares the link, this call gets only part of its speed. So predict with the share it will really get. If nobody knows that share, mark the prediction unproven and time it there.

Every collective waits for its slowest member. One slow accelerator sets the pace for the whole group, and its error follows it from call to call.

### A simulator or a learned model instead {#other-models}

A **simulator** follows each message through each link. It sees two transfers sharing a link, which our formulas don't. But it takes far longer to answer, and it needs the same measured constants.

A model learned from timings can fit them closely. Outside the shapes it saw it can be badly wrong, and it can't say why a split loses.

Formulas answer a sweep at once and name their terms. Use a simulator for the calls where the formulas keep missing, such as many groups sharing one network.
