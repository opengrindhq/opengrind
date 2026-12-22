## The question {#question}

A company runs one large language model for its products, and wants its answers sooner. A small, fast model can guess the next few words, and the large one can check them all at once. Build the serving pipeline around that idea.

It must work when the two models are built differently and cut text into different pieces. The answers must have exactly the chances the large model alone would give them. And it has to know when guessing helps, and when to stop.

{{figure: question}}

We'll follow one answer. Ines asks a delivery company's parcel chat when her parcel will arrive. It's two in the morning, and almost nobody else is using the service. Her answer so far reads "Your parcel will arrive", and we'll watch the next few words come.

In the evening Ines asks again, when the service is full. Tomas uses another product of the same company, a report reader. He sends it long documents and asks for summaries. We'll see what a load and a text of another kind do to the same idea.

## What we're building {#scope}

Ask before you design.

| You ask | They say |
|---|---|
| Which models, and on what hardware? | A big model of {{params}} at 16 bits, on {{acc_per_copy}} of {{acc_memory}} each. Small ones of about {{draft_params}}. Some come from the big model's family; others cut text differently. |
| What do we already have? | A service that runs many answers in each step, lets them join and leave at any step, and reads long prompts in slices. When a machine is lost, another carries the answer on from the words already sent. Build on it. |
| What is the traffic? | Chat, with prompts of about {{chat_prompt}} and answers of {{chat_answer}}. And reports, about {{doc_prompt}} in and {{doc_answer}} out. Nearly empty at night, full in the evening. |
| Must the answers be exactly what the big model would give? | Yes. Each must be as likely as from the big model alone, under the request's own settings, up to the machine's rounding. And you must be able to show it. |
| What wait matters? | The whole answer's time, and stalls. No answer may wait more than {{gap_ms}} between two deliveries of words, unless a machine is lost. |
| Do products see any of this? | No. They send a prompt and settings, and get words back. Only the speed may differ. |

A few words first. A **token** is a piece of a word, the unit a model reads and writes. An **accelerator** is a chip built for a model's sums, such as a GPU, with its own fast memory.

The model's **weights** are its learned numbers, one for each parameter. One **copy** is the model loaded on four accelerators that work as one. The answers a copy works on together are its **batch**.

The service we build on already has two parts in front of the copies. A **gateway** holds each person's connection and sends the words on. A **router** picks a copy for each request.

So we let a small model guess a few tokens, and the big model check them in one pass. We keep every answer exactly as likely as before. We decide, pass by pass, whether guessing pays.

How well? An answer comes about twice as fast on a quiet copy. At a steady load, a copy never makes fewer tokens a second than it would without guessing. No gap goes over {{gap_ms}}, on a full copy too, unless a machine is lost.

We leave out training the small models, sharing the fleet between teams, and adding or removing copies. The service we build on does the last two.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{target_step_ms}} for one token.** That's one plain step of the big model, for one answer alone. To write a token, the copy reads every weight from memory and does a few sums with each.

{{figure: step-share}}

Almost the whole step is reading. The sums take a tiny part of it.

**{{accept_chat}} of guesses kept.** On the parcel chat, that's how often the big model agrees with the small one's next token. We measured it on this example's traffic. It decides how much a guess is worth.

**{{gap_ms}} between deliveries.** A pass, guesses included, has to fit inside it on the fullest copy.

**{{peak_batch}} in the evening.** That many share a copy's pass at the busiest time, and then the sums are no longer tiny.

{{all-numbers}}

## Step 1: Check four guesses in one pass {#guess}

Ines is almost alone on her copy, yet each token of her answer takes {{target_step_ms}}. Nearly all of that goes on reading the weights, again for every token.

> Think first: Reading every weight costs the same for one token as for five. How could we use that to speed up one answer?

Put a small model on the same four accelerators. We call it the **draft**, and the big one the **target**. The draft writes four tokens ahead, one at a time. That's quick, because its weights are small.

The target can't write four tokens at once, since each needs the one before it. But when the words are already there, one pass reads them all, as it reads a prompt. After each word it says what it would have written next.

So the target checks all four guesses in one pass. For five tokens, the last one written and the four guesses, the sums fill only {{five_share}} of the time the weights take to read. So the check takes about as long as one plain step.

{{figure: one-pass}}

For now, the parcel chat always takes the target's first choice. So we keep the guesses up to the first one that differs, and write the target's own token there. The guess "noon" came after "before", which is gone, so it goes too. Ines gets "on Friday by", three tokens from one pass.

If all four match, the target has also worked out the token after the fourth, and Ines gets five. If none match, she still gets the target's one. A pass always moves her on.

| Option | Verdict |
|---|---|
| One token a pass, as now | Works at a cost: right and simple, but it reads every weight again for each token |
| Let the small model write the answer | Breaks: these are the small model's answers, and we promised the big one's |
| The small model guesses, the big one checks | Our pick |

This is **speculative decoding**: a small model guesses a few tokens ahead, and the big one checks them all in one pass. It isn't free. The draft's four steps take time, and a guess after the first wrong one is wasted.

Three tokens came out of this pass. Is that usual?

## Step 2: Count what a pass really gives {#count}

A pass with four guesses takes {{pass_ms}}, against {{target_step_ms}} for a plain step. Four guesses don't mean four tokens, so we need to know how many usually count.

> Think first: Each guess is kept three times in four, if the ones before it were. How many tokens does a pass of four guesses give?

First measure how often a guess is kept, given that every guess before it was. That's the **acceptance rate**, {{accept_chat}} on chat.

Now run a hundred passes. The first guess counts in 75 of them. The second counts only if both are kept, which is three quarters of 75, about 56. The third counts about 42 times, and the fourth about 32.

{{figure: falling-chances}}

The target adds one token of its own to every pass. So a pass gives {{tokens_per_pass}} on average, not five.

The pass itself takes about a third longer than a plain step. Divide one by the other, and Ines's answer runs {{speed_one}} as fast. Her whole answer takes {{answer_guess_s}} in place of {{answer_plain_s}}.

One guess a pass gives {{speed_short}} the speed, and eight give {{speed_long}}. Each extra guess counts less often than the last, and still costs a whole small step.

Five or six would be a hair better than four on an empty copy. But every guess is also more to check once the copy fills, so we take four.

The cost: this speed rests on one measured number. On text the draft guesses badly, the same four small steps buy much less.

And so far the chat always takes the target's first choice. Most products don't.

## Step 3: Keep a guess by both models' chances {#keep}

The parcel chat now lets the model choose its words by chance, so answers vary. After "arrive on", the target would say Friday 50 times in a hundred, Monday 30 and Sunday 20. If we keep a guess only when it's the target's first choice, every answer says Friday.

> Know first: A model never gives just one next token. It gives every possible token a chance, and one is drawn. The request's settings shape those chances first, for example by making unlikely tokens rarer.

> Think first: The draft says Friday more often than the target would. How often should we keep a guess of Friday?

Both models give chances for the next token. The draft draws its guess from its own: Friday 70 times in a hundred, Monday 10, Sunday 20.

{{figure: hundred-tries@guessed}}

Now compare the two chances of the token it guessed.

- If the target likes it at least as much as the draft did, always keep it.
- If the target likes it less, keep it that much less often: the target's chance over the draft's.

So all 10 Mondays are kept, and all 20 Sundays. Friday was guessed 70 times, and the target would say it 50 times. So a guess of Friday is kept 50 times out of 70.

{{figure: hundred-tries}}

That's 80 kept and 20 thrown away. This is **rejection sampling**: drawing from one set of chances, and keeping each draw just often enough to match another.

| Option | Verdict |
|---|---|
| Keep a guess when it's the target's first choice | Breaks: every answer says Friday, and Monday is never said |
| Draw the target's own token by chance, and keep the guess if it's the same | Works at a cost: exactly right, but it keeps 42 guesses in a hundred here (35 Fridays, 3 Mondays, 4 Sundays), not 80 |
| Compare the two chances, and keep in that proportion | Our pick |

The cost is some care. The draft hands over its chances with every guess, not only the token. They must be the chances it really drew from, or the comparison is wrong.

Twenty tries have no word yet. And Monday has come out only 10 times, where the target says 30.

## Step 4: Replace a wrong guess from what is left {#replace}

Twenty of our hundred tries lost their guess, and each needs a word. Drawing it from all the target's chances looks right. But half of those 20 would say Friday again. Friday would come out 60 times, where the target says 50.

{{figure: tally@whole}}

> Think first: A guess of Friday was thrown away. Which words may replace it, and how often each?

Draw the replacement only from what the kept guesses left short. For each token, take the target's chance less the draft's. Where the draft gave more, count nothing. Scale what is left to a whole, and draw from that.

Friday needs 50 and has 50, so nothing is left for it. Sunday needs 20 and has 20. Monday needs 30 and has 10. So here all 20 replacements say Monday.

{{figure: tally}}

The totals are 50, 30 and 20, the target's own. What we drew from is the **residual distribution**: what is left of the target's chances once the kept guesses are taken out.

The kept guesses always give each token the smaller of its two chances, and the replacements add exactly what's missing. So this holds for any draft, however bad. A bad draft costs speed, never correctness.

A replacement ends the pass for that answer, since later guesses came after a word that's gone. If every guess is kept, there's nothing to replace. The extra token is drawn from the target as usual.

The cost is in what "exact" means. It's the same chances, not the same words. A request sent twice with the same random seed may read differently, since guessing uses more random draws. And it holds up to the machine's rounding, which already differs a little between a small batch and a large one.

Ines's screen is right. But the copy's memory now holds words that were thrown away.

## Step 5: Take back what a wrong guess left behind {#undo}

The pass read "arrive" and four guesses, and kept notes on all five. "before" and "noon" are gone, and their notes are still in memory. If the next pass reads them, Ines's answer carries on from words she never saw.

> Think first: Two of the four guesses were thrown away. What is in each model's memory now, and what should the next pass read?

Each model keeps a row of notes for every token it has read, so it needn't read the whole text again. That's its **KV cache**: the keys and values, two lists of numbers, that each layer keeps for every token. There are two caches here, one for each model.

{{figure: rows@written}}

Ines's caches each held 1,003 rows: her prompt, and "Your parcel will". The target wrote five more. The draft wrote four, since it never read its own last guess.

So keep a length for each answer in each cache, and set it back to the last kept token. That's row 1,006, "Friday", in both. Rows past the length are never read, and the next pass writes over them. Nothing is moved or copied.

{{figure: rows}}

This is **cache rollback**. "by" gets its row in the next pass, when both models read it. Had all four guesses been kept, the draft would be one row short, and would read "noon" first next time.

Cut both caches, always at the same token. If only the target's is cut, the answer stays right, but the draft goes on guessing after "before". Nearly every later guess then fails, and Ines waits longer than with no guessing at all.

Two more rules follow. The copy sets aside room for a whole pass before it starts, so no answer runs out of memory halfway. And it takes in a new answer only if both caches fit.

Some models keep one running state in place of rows, and can't be cut back. For those, the copy saves the state just before the guesses. When one fails, it goes back to that state and reads the kept tokens again, in front of the next pass's guesses. That adds sums, but no extra read of the weights.

The cost is a second cache for every answer. A chat answer adds {{chat_draft_cache}} to its {{chat_cache}}. Memory would still hold {{chat_fit}}, far more than a chat copy ever runs. Reports are long, and feel it: a copy that held {{doc_fit_plain}} now holds {{doc_fit}}.

One answer on a quiet copy now works from end to end. Then evening comes.

## Step 6: Stop guessing when the copy is full {#stop}

In the evening {{peak_batch}} share each pass. With four guesses each, a pass takes {{peak_pass_ms}}, about three times the {{gap_ms}} we may take. The copy even makes fewer tokens a second than with no guesses at all.

> Think first: At night a pass checks four guesses for almost nothing. What do the same guesses cost when the copy is full?

A pass does two things at once: it reads the weights, and it does sums. It takes as long as the slower one. On a quiet copy that's the reading, so the sums for a few guesses ride along free.

Every answer adds sums, though. There's one token's worth for each guess, and more for new prompts. As answers finish, new ones take their place, and each brings a prompt of {{chat_prompt}} for an answer of {{chat_answer}}. So for every answer token it writes, the copy also reads two and a half prompt tokens.

Those prompts go first, so guessing never delays a new answer's first word. Guesses get what room is left.

Up to about {{free_batch}} on a copy, four guesses each still fit in the reading time. Past that the pass is **compute-bound**: limited by the sums, not by how fast memory can be read. From there a wrong guess is time taken from everyone.

{{figure: quiet-and-full}}

So the copy cuts guesses as it fills, and makes none above {{stop_batch}}. There, even one guess each makes fewer tokens a second than plain steps.

| Option | Verdict |
|---|---|
| Always guess four | Breaks: at the evening's load a pass is about three times too long, and the copy makes fewer tokens |
| Add copies, so each stays light enough to guess | Works at a cost: answers stay fast, for {{evening_extra}} more copies. Go deeper prices it |
| Guess less as the copy fills, then not at all | Our pick: it's right at whatever load arrives |

Guessing changes the bill too. With {{night_batch}} on it, a night copy makes {{night_gain}} the tokens it would without guesses. So each one costs less than half.

A million answer tokens then cost {{cost_night_guess}}. A full copy with no guesses makes them for {{cost_peak}}. Guessing makes a quiet copy faster and cheaper, but it doesn't beat filling it.

The router spreads answers over the copies. Now each copy also tells it how much room is left for both caches, and how long its passes take.

The cost: in the evening, when most people ask, nobody gets the speed.

That limit of {{stop_batch}} holds for chat, at one measured acceptance rate. Neither the load nor the text stays still.

## Step 7: Choose how far to guess on every pass {#length}

A story writer joins the chat traffic at night. It writes in Welsh, which the draft barely learned, so only {{accept_new}} of its guesses are kept. With four guesses, its answers run at {{new_speed}} the plain speed. That's slower than no guessing, on an empty copy.

> Think first: The load changes by the minute, and one product's text is hard to guess. What should a copy look at before each pass?

Let the copy choose again before every pass. It looks at two things it already knows: how many answers are on it, and how often their guesses, taken together, were kept in the last ten seconds.

Count that rate with care. In Ines's pass the target looked at three guesses and kept two. "noon" came after a wrong word, so nobody looked at it, and it doesn't count. If it did, the rate would fall just because we guessed further.

A small table then gives the number of guesses for the pass. For each load and rate it holds the number that makes the most tokens a second, from four down to none. We fill it from measured pass times.

{{figure: length-table}}

This is **adaptive draft length**: choosing before every pass how many tokens to guess. On a copy with only stories the table drops to one guess, and they run at {{new_speed_one}} the plain speed.

On a quiet copy everyone gets that same number. The small steps are taken anyway, so cutting one answer's guesses saves nothing. Above {{free_batch}} the sums set the time. There, an answer whose own guesses keep failing is looked up by its own rate, and gets fewer.

A new answer has no rate of its own yet, so it starts from its product's usual one. Copies send their counts to a **guess log**, which works out that usual rate every day.

Three rules keep the choice safe.

- **A way out.** If passes fill more than {{plan_share}} of the gap, or a small step takes over 10 ms, the copy makes no guesses. That's the plain service, so a dead draft costs only speed.
- **No flapping.** Guessing comes back only after the load has stayed low for half a minute.
- **A way back.** Where hard text, not load, gives none, one new answer in a hundred still gets a guess. Otherwise nobody would see the rate improve.

While nobody guesses, the draft reads nothing. Reading along would cost every full pass a small step, for guesses nobody makes. So before it guesses again, it must read what it missed. For a whole copy at once that's {{catch_up_ms}} of sums, past the gap.

So it reads a few answers a pass, and an answer gets guesses once its draft has caught up. The draft's cache keeps its room meanwhile.

The cost: everyone in a pass waits for the same small steps. A story that shares Ines's quiet pass still runs at about {{new_speed}} the plain speed.

If stories become a steady share, they should have copies of their own. So should Tomas's reports, which the chat's draft guesses badly too.

## Step 8: Give each kind of text its own draft {#pools}

On Tomas's reports, only {{accept_doc_family}} of the chat draft's guesses are kept. Another small model, trained on long documents, has {{accept_doc}} kept. One draft can't be the best at both.

> Think first: The chat's draft guesses reports badly, and another small model guesses them well. How do we use both?

Run two pools of copies, one for chat and one for reports. Each has the same target, and the draft that was measured best on its text.

{{figure: two-pools}}

The router picks the pool from the product and the prompt's length. If one pool is full, it may use the other. Only the target decides what is said, so the wrong pool costs speed, not a wrong answer.

A **pairing table** says what goes together. It has one live row for each pool: which target, which draft, and that pair's table of guess lengths. A copy reads its row when it starts. Then it loads both models from the weight store.

The draft is cut across the same four accelerators as the target, and they swap results in every small step. That's part of the {{fixed_ms}} a step spends besides reading. So a slow link between them would slow the draft most.

| Option | Verdict |
|---|---|
| One draft for all text | Works at a cost: one pool to run, but a report alone runs {{doc_speed_family}} as fast where it could run {{doc_speed}} |
| Both drafts on every copy | Works at a cost: the two take turns in each pass, so everyone waits for both. Long reports also fill the memory and lengthen the pass for chat |
| A pool for each kind of text, with its own draft | Our pick |

That {{doc_speed}} already counts {{doc_steps}} in a pass, not four. The next step shows where the extra ones go.

We choose a draft by how often its guesses are kept on this text, not by its scores on tests of knowledge.

A draft is small: {{draft_bytes}} of weights beside the target's {{weight_bytes}}. What it really costs is a pool to keep filled, since one can be full while the other waits. A copy can change pools, by finishing its answers and loading the other draft.

The documents draft comes from another family. It doesn't cut text into the same tokens as the target.

## Step 9: Let two tokenizers meet on the text {#text}

The documents draft writes "warehouse" as two pieces, "ware" and "house". The target has one token for it. The pieces don't line up, and neither do the two models' chances.

> Think first: The draft wrote "ware" and "house"; the target has one token for the word. How does the target check it?

A **tokenizer** is the part of a model that cuts text into its tokens, and each family has its own. So pass text between the two models, not token numbers.

Tomas's summary so far ends "All stock left the". The draft writes on from there, always its most likely next piece: "ware", "house", "at", "noon", "on", "Mon".

{{figure: pieces@draft}}

The copy cuts that new text into the target's own tokens. This is **retokenization**. It gives "warehouse", "at", "noon", "on" and "Mon".

"Mon" touches the end of the text, so it's held back: with more text it might become "Monday". Offered now, it would mostly be wasted, though the answer would stay exact. The other four are offered as guesses.

Tokens already kept are never cut again, so nothing Tomas has seen can change.

{{figure: pieces}}

Now the rule from step 3 needs a chance for each guess, and the draft has none for the target's tokens. It doesn't need any. This draft never draws by chance: from the same text, it always writes the same words. So each offered token counts as a guess made a hundred times in a hundred.

The same rule then says what to do. The target would say "warehouse" 80 times in a hundred here, so we keep it 80 times in a hundred. Otherwise we draw another token from the target's chances. It's never "warehouse", which had its full share from the kept guesses.

After the pass, the draft goes back to its last whole piece inside the kept text. It reads the rest again, in its own pieces.

The cost is small steps that give no guess. "warehouse" took two, and "Mon" was held back. So four offered tokens took {{doc_steps}}. The draft writes until it has enough, and this pool's table counts small steps and offered tokens separately.

Allowing only drafts from the target's own family would be simpler. But reports would lose the draft that guesses them best.

Every part of this can be slightly wrong, with no error and no odd sentence to show it.

## Step 10: Prove the answers did not change {#prove}

We promised the target's own chances, and that we could show it. Suppose the code draws replacements from the wrong chances. Friday comes out too often, every answer still reads well, and nobody complains.

> Think first: Guessing is on, and the answers read well. How would you show they are as likely as the target alone would make them?

A **pairing checker** tests before users see anything. It sends the same prompts to test copies many times, once with guessing forced on and once with it off. At each place in the answer, it counts how often each token comes out. Then it compares the two counts.

Each answer is cut after five tokens, so most go on into a second pass.

{{figure: two-counts@arms}}

This is a **two-sample test**: counting the same thing on two sides, and asking if they differ by more than luck. Two honest counts always differ a little. So how many answers are enough?

We want to catch a shift of {{test_shift}} in a token's count. The more answers we count, the smaller the part luck plays. With {{test_draws}} a side for each case, that shift is {{test_span}} the usual size of the luck. We raise the alarm at four times.

{{figure: two-counts}}

In this run "Friday" came out 62,480 times with guessing off, and 63,790 with it on. The usual luck is 250, and these are more than five times that apart. That's an alarm.

Luck alone goes past four times about once in sixteen thousand comparisons. One test makes a few thousand: its cases, times five places, times a few dozen common tokens.

So we run an alarming case again. The build fails only if both runs counted together still pass four. A true shift of that size sets off the first alarm about five times in six.

The {{test_cases}} cover each setting a product may use, each number of guesses, and quiet and full copies, each at least once but not in every mix. The common tokens are compared one by one, and the rare ones as a group.

Two more checks fill gaps. A pair of toy models, small enough to work out every chance by hand, checks the rule itself. And five tokens can't show a slip that builds up over a long answer. So a few long ones that always take the first choice are compared word by word, and someone looks at each difference.

| Option | Verdict |
|---|---|
| Read some answers, or score them for quality | Breaks: an answer with Friday said too often reads as well as any other |
| Check that both sides give the same words | Works at a cost: nearly right when a request always takes the first choice, though a near tie can flip by rounding. With choices made by chance, two correct runs differ |
| Count tokens with guessing on and off, and compare | Our pick |

Only a pairing that passes, on the very build that will run it, has its row made live. Copies then change over a few at a time. Each finishes the answers it has, and then loads the new pair.

The cost: one test takes about {{test_hours}} on one test copy, and every new draft, target or build waits for it. Most of that is the quiet cases, where few answers share a pass. Several test copies can split them.

And the test finds a shift of about that size or more. It can't show that a smaller one isn't there.

Each answer now has the right chances. But one pass holds many people's guesses, and each moves on by a different number.

## Step 11: Keep each person's guesses apart {#apart}

Omar, another chat user, shares a pass with Ines. Two of her guesses are kept and none of his. She moves on by three tokens and he by one.

A pass gives back one long row of tokens, and the code cuts it up by each person's count. If hers is wrong by one, the next cut moves, and he reads her word.

{{figure: shared-pass@places}}

> Think first: Two people share a pass, and different numbers of their guesses are kept. Where could one get the other's words?

Without guessing, every answer got one token, so the cuts were always in the same places. Now they move. So give every place in a pass its answer's id. The id goes with it from the guess to the check to the token sent.

{{figure: shared-pass}}

Only checked tokens leave the copy, each with that id and its number in the answer. The gateway holds each person's connection, and drops a token whose id doesn't match it.

Memory gets the same care. A cache's rows are handed out in blocks. A block being written belongs to one answer, and the copy checks that, and each length, before every pass.

A dropped token leaves a hole in its owner's answer. The numbers show it, so the gateway stops that try, and another copy carries the answer on from its last good token. The person sees a short pause.

A failed check on the copy ends the same way. The faulty copy is taken out, and an alarm goes off.

Prompts that open with the same text may share the opening's blocks, but only within one product. A quicker start could tell another product that someone had sent that text. Shared blocks are only ever read, and no length is set back into them. The guess log holds counts, never words.

Then we look for leaks as the service runs. A **canary prompt** is a test prompt holding a secret marker. A prober sends them to both pools, beside real answers, with guessing on. A watcher at the gateway looks for a marker in any answer but its own.

About one answer in a hundred is a test. If a bug moved words between answers at random, and took the marker along, three hundred crossings would show it about nineteen times in twenty.

One crossing could pass unseen. So the checks prevent a leak, and the markers tell us if they've failed.

The cost is a check on every place of every pass, and a small share of each copy spent on tests. This is the final design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

First, Ines's question at night.

{{figure: flow-quiet}}

And the same question in the evening, on a copy that is filling up.

{{figure: flow-evening}}

## In the interview {#interview}

Spend your first half on one answer and one pass. The rule for keeping guesses, and the batch where they stop paying, are what this question is about. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the two models, the traffic, what "exactly" means, the allowed gap |
| 8 | Steps 1 and 2: one pass of guesses, and what it really gives |
| 9 | Steps 3 to 5: keeping, replacing, and both caches cut back |
| 10 | Steps 6 and 7: when guessing stops paying, and choosing on every pass |
| 7 | Steps 8 and 9: a draft for each kind of text, and two tokenizers |
| 6 | Steps 10 and 11: showing nothing changed, and keeping people apart |

Work out the tokens a pass gives on the board, early. It decides how far to guess, and everyone who skips it says "four times faster".

Go deeper answers the pushes the steps don't.

What each level should show:

{{levels}}

## Recap {#recap}

1. Weights read again for every token: guess four with a small model, and check them in one pass.
2. Four guesses aren't four tokens: add up the falling chances, and divide by the cost of a pass.
3. Words chosen by chance: keep a guess by the target's chance over the draft's.
4. A lost guess needs a word: draw it from what the kept ones left short.
5. Rows of words that are gone: set both caches' lengths back.
6. A full copy: sums set the time, so guess less, then not at all.
7. Load and text that change: choose the length again before every pass.
8. Text the chat's draft can't guess: a pool and a draft for each kind.
9. Two tokenizers: pass text, and hold back the last token.
10. An error nobody would see: count tokens with guessing on and off.
11. Answers that move at different speeds: an id on every place, and marked test prompts.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### A copy dies in the middle of a pass {#lost-copy}

Ines's copy stops while four guesses are being checked. Nothing unchecked was ever sent, so her screen holds only good words, and no guess needs saving.

{{figure: resume}}

The gateway keeps her prompt and every token it has sent. After half a second with no word from the copy, it sends both to another copy of the same pool. There both models read them, and the answer goes on from the next token. Ines sees a pause of a second or so.

Each try has a number. If the first copy was only slow, its late tokens carry the old number, and the gateway drops them. If the chat pool has no room, the reports pool can take her. The target is the same, so only her speed suffers.

### Settings, stop words and replays {#settings}

A request's settings change the target's chances before they're compared. **Temperature** makes the choice freer or stricter. **Top-p** drops the least likely tokens. A penalty for repeating words has to count the guesses before this one in the pass as well.

May the draft use other settings, to save time? Yes, if the chances we compare are the ones it really drew from. A guess outside the target's top-p is then always thrown away. The answer stays exact, and fewer guesses are kept.

A stop word can turn up in the middle of a pass. The answer ends there, and the kept tokens after it are dropped before anything is sent.

Some products must replay an answer from a seed. Guessing uses its random draws in another order, so those requests run without it.

### Paying for speed in the evening {#evening-speed}

A product may pay to be fast in the evening too. Keep each of its copies at {{evening_batch}}, two thirds of the stopping batch, with one guess each. An answer then runs {{evening_speed}} as fast as on a full copy.

Most of that isn't the guess. The lighter load alone would give {{evening_light}}. But a copy that light makes far fewer tokens, so without guesses it's an expensive way to be fast. The guess wins most of them back, and the evening needs only {{evening_extra}} more copies.

That sounds low for copies holding under a third as many answers. But each answer also leaves about three times as soon, so fewer are open at once.

### Guessing without a second model {#other-guessers}

The guesses can come from anywhere, since the keeping rule holds for any of them.

- **Copy from the prompt.** Find the last few words in the prompt, and guess what followed them there. It costs almost nothing, and works well only for edits and quotes.
- **Extra heads on the target.** Small added layers guess the next few places from the target's own work. There's no second model or cache, but they have to be trained for each target.
- **Several guesses for one place.** Check a small tree of guesses in one pass, and follow the branch that is kept. It gives more tokens a pass for more sums, so it suits a quiet copy only.

Each goes in the pairing table like a draft, with its own measured rates and its own test.

### When reports fill the memory first {#full-reports}

Chat runs out of sums long before memory. Reports are the other way round. A copy fills at {{doc_fit}}, while guessing would still make a few more tokens a second.

With the copy full and one token offered for each report, a pass takes {{doc_full_ms}}. Offering even one takes three small steps, with a split word and a held-back token. That's just inside the gap of {{gap_ms}}, and one slow pass would break it.

So here the pass time stops the guessing, not the batch: that pass is past the {{plan_share}} of the gap we plan to fill.

If a report pool is always that full, its draft earns nothing. Take it out, and the copy holds {{doc_fit_plain}} again.

### A new version of the big model {#new-target}

A pairing belongs to one version of the target. A new version has no rows, so its first copies run plain. That's slower, and always right.

A draft that guessed the old version well may guess the new one worse, so we never carry a row over. Test copies measure how many guesses are kept and how long passes take, and the table of lengths is filled from those. After the test with guessing on and off, the row is made live.

An answer never changes target halfway. Old copies finish what they have, and then load the new version.
