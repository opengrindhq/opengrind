## The question {#question}

Thousands of products across a company call one large language model to answer their users in real time. Build the service that runs the model on a fleet of accelerators, takes requests from many internal teams, and streams each answer back a token at a time. It must keep the accelerators busy, stop one team from starving the others, and never show one user another user's text.

{{figure: question}}

We'll follow one request. Priya is a customer, chatting with the Help team's support assistant. At 9:00 she asks where her refund is.

Help's server sends the model a prompt. It starts with Help's instructions, the same for every Help user, and ends with Priya's own chat. The model writes an answer of a few hundred words, and Priya watches it appear.

At the same minute, the Search team switches on a new feature: summaries of whole pages. Those are long prompts, and a lot of them. We'll see what they do to Priya.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Which model, and on what hardware? | One model of {{params}}, served at 16 bits. Accelerators of {{acc_memory}} each, {{acc_per_machine}} to a machine on a fast link. |
| How much traffic, and how long are prompts and answers? | About {{requests_per_day}}, the busiest hour at {{peak_factor}} the average. An average prompt is {{prompt_tokens}}, and an answer {{answer_tokens}}. Some prompts are far longer. |
| What waits do users notice? | The wait for the first word, and any stall after it. Aim for {{ttft_s}} to the first token of an ordinary prompt, then {{tpot_ms}} between tokens. |
| Who are the tenants, and what were they promised? | Hundreds of internal teams. Each has bought a share of the fleet, and may borrow room nobody is using. |
| What must never happen? | A user seeing another user's text. You must also be able to show that it doesn't. |
| What does a product get back? | The tokens as they are made, then the counts at the end. It sends its own request id, and uses the same one if it has to ask again. Users can press stop, or close the page. |

A few words first. A **token** is a piece of a word, the unit a model reads and writes. An **accelerator** is a chip built for a model's sums, such as a GPU, with its own fast memory. The model's **weights** are its learned numbers, one for each parameter, and every token is worked out from all of them.

So we build a service that takes prompts from many teams and streams answers back a token at a time. It keeps the accelerators busy, since they are the largest cost. It keeps one team's surge or long prompts from starving the others, and it never mixes up two users' text.

How well? The first token arrives within {{ttft_s}} for an ordinary prompt, with {{tpot_ms}} between tokens, even at the peak. A lost machine costs a user a pause, never a broken answer. And we can say what a million tokens costs, and how to bring it down.

We leave out training the model, filtering what it says, and calls it makes to other tools. Routing between several different models is someone else's problem too.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{weight_bytes}} of weights.** That's the model at two bytes a parameter. One accelerator holds {{acc_memory}}, so one copy of the model has to span several.

**{{ttft_s}} to the first token.** This is the **time to first token**, how long a user waits from sending a prompt to its first word. The prompt has to be queued, placed and read inside it.

**{{tpot_ms}} between tokens.** This is the **time per output token**, the gap between one word and the next. Every answer on a copy moves at the pace of one shared step, so this is how long a step may take.

**{{peak_rps}} at the peak.** Once we know how many answers one copy can carry, this says how many copies we need.

{{figure: wait}}

Notice that a token every {{tpot_ms}} is faster than anyone reads. So users don't need it faster. What they notice is a stall, a gap where no word comes.

{{all-numbers}}

## Step 1: Split the model across four accelerators {#split}

Priya's request arrives. The simplest design runs the model on one accelerator. But the weights are {{weight_bytes}}, and one accelerator holds {{acc_memory}}.

{{figure: fit@one}}

> Think first: The weights are bigger than one accelerator. Where does the model run?

We need several accelerators to act as one. A model is a stack of layers, and each layer is mostly big tables of weights. So we cut every layer into slices, one slice per accelerator. For each token, every accelerator works on its slice of the layer, and they swap their partial results before the next layer.

That swap happens dozens of times for every token, so it needs the fastest link we have. The accelerators inside one machine share one. This is **tensor parallelism**: cutting every layer across several accelerators that work on each token together.

How many slices? Here are the choices.

| Option | Verdict |
|---|---|
| One accelerator | Breaks: the weights don't fit |
| Two accelerators | Works at a cost: the weights fit, with {{cache_room_two}} to spare, and every answer will need room of its own |
| Four accelerators | Our pick |
| Layers on different machines, one after another | Works at a cost: needed for a model larger than a machine, but here it adds a slow hop to every token |

Four leave {{cache_room}} beside the weights, once each accelerator keeps a little working space. Step 4 counts what that room is for.

Eight would leave more room, but no more answers per accelerator. Step 7 shows why: a step's sums run out before the room does, and eight accelerators do just twice the sums of four. A bigger copy is also a bigger piece to lose.

{{figure: fit}}

So one **copy** of the model is four accelerators on one machine's fast link, and it's the unit we add. A machine has {{acc_per_machine}}, so it runs two copies, and a dead machine loses both.

Priya's request now has somewhere to run. How does an answer come out of it?

## Step 2: Read the prompt, then write a token a step {#prefill-decode}

Priya waits for her first word, and then for each word after it. To make either wait short, we need to know what the copy does for each.

> Think first: Priya's prompt is in. What does the copy do before her first word, and between each word after it?

An answer comes in two phases, called **prefill and decode**: reading the prompt in one pass, then writing the answer one token a step.

Prefill sends Priya's whole prompt through every layer at once. Each weight is read once and used for all her tokens, so the copy spends its time on sums. It takes about {{prefill_ms}}, and her first word follows.

Then decode writes the answer. Each step is a full pass over the model for one new token. To avoid redoing her prompt every time, each layer keeps two short lists of numbers for every earlier token, called its *key* and its *value*. A step works only on the newest token, and looks back at those.

{{figure: two-phases}}

A **gateway** sits in front of the copy. It holds Priya's connection open, and sends each token on as soon as a step makes it. So she reads the answer as it's written, rather than waiting for all of it.

Now look at the cost of one step. It takes {{solo_step_ms}}, almost all of it spent reading the weights from memory. The sums for Priya's one token keep the copy busy for only {{busy_share}} of that step.

So the most expensive chips we own sit idle for nearly the whole step. One answer at a time wastes almost everything the copy can do.

## Step 3: Share each weight read across many answers {#batch}

With one answer per copy, a copy finishes an answer every few seconds. At the peak, the fleet would need {{solo_accelerators}}, each one idle for nearly every step.

> Think first: The copy is idle for nearly the whole step. How do we use it?

Make many answers share each step. The copy reads each weight once, and uses it for every answer in the step. Priya shares it with Arjun, who is another Help user, with Mia, who uses another product, and with a Search summary. Each answer gets its own token from the same read.

A group of answers that run together is a **batch**.

{{figure: share-read}}

Reading the weights takes {{solo_step_ms}}, the same for one answer or a hundred. So each added answer costs only its own sums, and the reading of its own keys and values. The copy reads and does sums at the same time, so a step takes the longer of the two. The sums for {{free_batch}} take about as long as one read of the weights.

{{figure: step-time}}

In all three bars, the reading is still the longer part. The step for the largest crowd takes less than twice as long as the step for one, and makes a token for every answer in it.

This is what **memory-bound** means: limited by how fast memory can be read, not by the sums. Decode is memory-bound, so batching it is nearly free.

For now, a batch is a group of requests that starts together and runs until every answer in it is done. Each answer in it needs its own keys and values in memory, beside the weights. So how many answers can one copy carry?

## Step 4: Count the KV cache {#cache}

We keep adding answers to the step. Each one keeps keys and values for every token it has seen, and they live in the copy's memory beside the weights.

> Think first: What stops us adding answers to a step forever?

Count them. These keys and values are called the **KV cache**: what each layer keeps for every token so far. A layer looks back in several ways at once, called heads, and each head keeps its own key and value. Over every layer and head, that comes to {{token_cache}} a token.

{{figure: per-token}}

That sounds small, but it adds up. Priya at the end of her answer holds her prompt and her answer, so her cache is {{seq_cache}}.

The room beside the weights holds {{mem_batch}} of her size. While a step only writes answers, that is the limit: memory runs out before the sums do. Step 7 brings prompts into the step, and then the sums count too.

{{figure: memory@parts}}

So the copy admits an answer only when its cache fits. But nobody knows how long an answer will be until it ends. For now, each request reserves room for its prompt and the longest answer a team may ask for.

{{figure: memory}}

Reserved for the longest answer, each request holds nearly twice what Priya uses. Only {{reserved_batch}} fit. Most of the reserved room is never touched, and we come back to that in step 6.

There are many copies, so something must choose one. A **router** in front sends each request to a copy with room, and the gateway streams the tokens back.

A batch that starts together also ends together. Priya's answer finishes long before the longest one in her batch.

## Step 5: Let answers join and leave at every step {#continuous}

A batch runs until its longest answer ends. Priya finishes after {{answer_tokens}}, and her place stays empty until then. Answers vary widely. If every batch holds one of the longest, an average place does work only {{static_use}} of the time.

> Think first: Priya's answer ends early. What happens to her place?

Make the batch up again at every step. This is **continuous batching**: answers join and leave at any step, not as a group.

{{figure: lanes@group}}

An answer leaves the step after its last token, whatever ends it. That can be the model's own end, the length the team asked for, a stop, or the user leaving. A waiting request joins at the next step, as long as its cache fits. Nothing waits for anybody else's longest answer.

{{figure: lanes}}

In the picture, Arjun takes Priya's place on the step after she finishes. Ravi, who uses a third product, takes the place of the short Search summary. The long answer still runs, but it holds only its own place.

Stops matter here too. When a user presses stop or closes the page, the gateway tells the copy, and the answer leaves at the next step. Without that, a copy would keep writing to nobody, holding a place and its cache.

The cost is a scheduler on each copy that builds every step's batch. And memory now comes and goes in pieces of every size, as answers of every length leave. Each place still reserves room for the longest answer.

## Step 6: Hand out the cache in small blocks {#blocks}

Reserving the longest answer leaves room for {{reserved_batch}}, where {{mem_batch}} of Priya's size would fit. Nearly half the room for the cache is reserved and never used.

> Think first: Most reserved room is never used. How can an answer get room only as it grows?

Hand out memory the way an operating system hands out pages to a program. The room is cut into small blocks of {{block_tokens}} each. An answer takes a new block only when its last one fills.

{{figure: blocks@reserved}}

An answer's blocks don't need to sit side by side. Each answer has a **block table**, the list of its blocks in order. When the model looks back at Priya's earlier tokens, it follows her table.

{{figure: blocks}}

This is a **paged KV cache**: the cache handed out in small fixed blocks, found through a table for each answer. Every block is the same size, so a block freed by anyone fits anyone. At most one block per answer is part empty.

Admission changes with it. The copy admits a request when its free blocks cover the prompt, plus a margin for the answer to grow. Answers can still outgrow the margin together.

If the free blocks run out, the copy pauses its newest answer and frees its blocks. Once there is room, that answer comes back ahead of new requests. The copy reads its prompt and the tokens already sent, then carries on. The user sees a pause.

| Option | Verdict |
|---|---|
| Reserve the average answer length | Breaks: many answers run past it, and a long one has nowhere to grow |
| Move an answer's cache when it outgrows its room | Works at a cost: free room breaks into scattered pieces as answers come and go, so other caches must move too, to open one long enough stretch |
| Small blocks, taken as needed | Our pick |

The cost is small. The model follows a table to find each answer's keys and values, a little slower than one long stretch. And a paused answer is read again when it comes back. Now a step carries hundreds of answers, and Search is about to send a prompt ten times the length of Priya's.

## Step 7: Read a long prompt in slices {#slices}

A Search prompt of {{search_prompt}} reaches Priya's copy. Read in one pass, it takes {{search_stall_ms}}. For that long, no answer on the copy gets a token, Priya's included.

> Think first: A prompt ten times the length of Priya's arrives on her copy. What happens to her tokens while it is read?

{{figure: stall@whole}}

Every user on the copy sees that stall, and it comes back each time a long prompt lands.

Give every step a budget instead. In {{tpot_ms}}, the copy can do the sums for about {{step_budget}}. Each answer in the step gets its one token first. What's left of the budget reads the next slice of the prompts waiting to start.

{{figure: stall}}

This is **chunked prefill**: reading a long prompt a slice at a time, beside the running answers. The Search prompt is read over many steps, and every answer keeps its pace.

Which prompt is read first? Ordinary ones, so Priya never waits behind a whole page from Search. Long ones get what's left, and always a small part of each step, so they keep moving.

Slices also fill the sums that decode leaves idle, so prompts are read without steps of their own.

{{figure: step-work}}

Every answer needs its prompt read too, and prompts are twice as long as answers. So at our mix, a full step holds about {{batch}}, a token each, and reads {{slice}} of prompts.

That batch is under the {{mem_batch}} the cache could hold, and blocks fit even more while answers are still short. So at our mix, a step's sums run out before memory does. Eight accelerators would double the sums and the batch together, which is why step 1 stopped at four.

A copy now has two limits: free blocks, and free tokens in its steps. It admits a request only when both have room: blocks for the prompt, and tokens to read it in time. It reports both to the router, which places requests by both. Long answers fill the blocks first, and long prompts fill the steps.

At our planned load, a quarter of each step's budget is kept free. Read in that free room, the Search prompt gets its first token after about {{search_first_s}}. That's the cost: a long prompt waits in proportion to its length. So the first-token target is for ordinary prompts, and long ones get a target that grows with them.

Does Priya meet hers? Even if her prompt gets only that free room, it is read in {{priya_first_ms}}. That leaves more than half the target of {{ttft_s}} for her place in the queue, which the next step keeps short.

Now we can size the fleet. A copy finishes {{copy_rps}}, so the peak needs {{copies}} of four accelerators each. The sum leaves out the swaps between accelerators, the scheduler's own time, and the extra sums of looking back over a long prompt. The quarter kept free covers some of that, and we measure one real copy before buying the rest.

Then Search sends hundreds of these long prompts a second.

## Step 8: Share the fleet by tokens, not requests {#fair}

Search's surge is {{search_rps_pct}} of the peak's requests, which sounds small. In tokens, it asks for {{search_fleet_pct}} of everything the fleet can do. In one shared queue, Priya waits behind all of it.

> Think first: Search sends a small share of the requests and wants most of the fleet. Who gets the next free place?

{{figure: surge@one-line}}

A request is the wrong unit. One Search summary costs {{search_ratio}} what Priya's request does, in tokens read and written. So whatever we share has to be counted in tokens.

| Option | Verdict |
|---|---|
| One queue, first come first served | Breaks: Priya waits behind hundreds of Search summaries |
| A queue per team, one request each in turn | Breaks: each Search turn costs several of Priya's, so Search still takes most of the fleet |
| A fixed rate limit for each team | Works at a cost: safe, but room sits idle while a busy team is refused |
| Shares counted in tokens, with idle room lent | Our pick |

Give each team its own queue. The queues sit between the gateway and the router, and serve every copy. We count what each team uses in tokens, prompt and answer, against the share it bought: Search has {{search_share_pct}}.

Each copy's own scheduler still builds its steps. In front of them all, one **fair scheduler** takes the next request from the team furthest below its share. This is **weighted fair queuing**: serving next the team that is furthest below its share.

{{figure: surge}}

Help is under its share, so Priya's request goes next. Answers end all the time across the fleet, so she waits only a moment for a place.

Room nobody is using is lent to whoever wants it, so Search borrows what is idle. When Search is over its share and nothing is idle, its new requests wait a few seconds, then hear "busy, try again". Search's servers retry later, as the products agreed.

Answers already running are never cut, since that throws away their work. So a request has to be counted when it is admitted, before anyone knows its answer's length. The fair scheduler charges the prompt and an expected answer, from the team's recent average, and corrects the count when the answer ends.

A ledger keeps each team's count for the last few minutes, and older tokens fade out of it. So a quiet night earns Search no credit for the morning. Each request also names its user, and a cap on one user's running tokens stops them taking the whole team's share.

The cost: a team that borrows can hear "busy" a minute later, when the owners come back. And a token is a rough measure. Each new token looks back at every earlier one, so a very long prompt costs more a token, and can be counted as more.

## Step 9: Reuse a prompt's shared opening {#prefix}

Help's instructions are {{opening_share}} of Priya's prompt, and the same for every Help user. Every copy reads them again for every request, and keeps a separate cache of them for every answer.

> Think first: Every Help prompt starts with the same instructions. What can the copy skip?

Keep the blocks of an opening the copy has already read, and point new answers at them. This is **prefix caching**: keeping the cache of a prompt's shared opening, to reuse for the next prompt that starts the same way.

{{figure: shared-opening@twice}}

A block is filed under three things: the team, the model's version, and a cryptographic hash of every token up to the block's end. Such a hash is a long fingerprint that two different texts never share in practice. So a match means the same opening, token for token. Two teams with the very same text still get blocks of their own.

Help marks where its instructions end, and nothing after the mark is shared. Shared blocks are only ever read, never written. Each counts the answers using it, and an unused one is dropped when room is needed.

{{figure: shared-opening}}

Arjun's request has already left Help's instructions in blocks on the copy. Priya's prompt matches them, so the copy reads only her own chat. The sums for her prompt drop from {{prefill_ms}} to {{priya_new_ms}}, and Help is charged only for the tokens read. Her answer takes new blocks only for what follows.

The router helps. It sends requests with the same opening to a copy that already holds it. And sharing stays inside one team, for a reason step 12 gives.

The cost: kept openings take room that answers could use. And sending a team's requests to the same copies pulls against spreading the load evenly. The router weighs both, and sends a request elsewhere when the copy with its opening is full.

## Step 10: Add copies before the busy hour {#scale}

The design now handles the peak hour. But a fleet sized for the peak all day costs {{cost_fixed}} a million tokens, while every copy full would cost {{cost_full}}, counting prompt and answer tokens together. Most of the difference is copies waiting through the night. The rest is the room we keep free.

> Think first: The peak is twice the average. Why not keep the peak's fleet all day, and what stops us scaling at the last minute?

{{figure: cost@fixed}}

Grow and shrink the fleet with demand. An autoscaler adds copies as the morning rises, and drains them at night. Run at the planned load all day, a million tokens costs {{cost_scaled}}. That's a floor: copies kept ready for a surge come on top.

{{figure: cost}}

What it watches matters. The accelerators look busy with one answer or two hundred, since a step always reads the weights. So the autoscaler watches queue waits and the two limits from step 7, free blocks and free tokens in the steps. Those say how full a copy really is.

The catch is the **cold start**: the minutes a new copy needs before it can answer. It needs a machine, and then {{weight_bytes}} of weights read in. From asking to its first answer takes about {{cold_start_s}}.

{{figure: bring-up}}

So the autoscaler can't wait for a queue to grow. It starts copies from the day's usual curve, before the rise, and keeps a few warm spares that can take work at once. The weights take {{load_s}} from the store, and much less from a copy next to it.

A copy that is leaving is drained. It admits nothing new, and goes once its answers end. The cost is spares that cost money while they wait, and a surge faster than a cold start still meets queues for a few minutes.

## Step 11: Lose a machine mid-answer {#failure}

With this many machines, one fails somewhere every {{failure_hours}}. Today it's the machine holding Priya's copy, at her 240th token.

It ran two copies, holding up to {{streams_cut}} and their caches, and all of it is gone.

> Think first: Priya's copy dies at her 240th token. What does she see?

Rebuild each answer elsewhere from what was already sent. The gateway keeps each stream's prompt and every token it has passed on. When a copy dies, the gateway sends the prompt and those tokens, as one prompt, to another copy.

{{figure: resume}}

That copy reads it in slices, like any prompt, and writes token 241. Priya sees a pause, then the answer carries on. She never sees a token twice, because the gateway knows exactly where it stopped. This is **failover**: moving work from a failed machine to a healthy one.

How does the gateway know? A copy sends it a heartbeat with every step, a short "still here". After half a second without one, ten missed steps, the gateway counts the copy as dead. A long prompt still being read, or a paused answer, sends no tokens but doesn't look dead.

The resend goes to the front of Help's queue. It isn't charged again, and it's never refused. The cut answers spread over the free room of the whole fleet, one or two to a copy, so Priya waits a second or two.

A copy that was only slow may still be writing. So each try has its own id. The gateway tells the old copy to stop, and drops any token from the old try. If two resends fail as well, the product gets an error, since the request itself may be what crashes copies.

Health checks find the dead machine and take it out of the router's list, so nothing new goes there. Two warm spares from step 10 replace its copies.

A gateway can die too, and there are many of them. Help's server then asks another one, with the same request id, Priya's prompt and the tokens it has received. The answer carries on the same way. Go deeper says what happens when the fair scheduler dies.

The request id helps with plain retries too. If a product asks again while an earlier try is still running, the fair scheduler stops that one first, so only one keeps writing.

| Option | Verdict |
|---|---|
| Send an error, and let the product retry | Breaks: the retry starts over, and half an answer she has read vanishes |
| Copy every cache to a second machine as it grows | Works at a cost: each step ships every answer's new keys and values, for a failure about once a day |
| Resend the prompt and the tokens sent so far | Our pick |

The cost is a burst of prompt work for the copies that take the cut answers. And the model picks each word with some chance, so the rest may be worded differently from what the lost copy would have written. Now the gateway moves answers between copies. A mix-up there, or in a block table, would show Priya someone else's text.

## Step 12: Show no user sees another's text {#isolation}

A block handed back and reused, an opening shared, an answer resent: each is a place where Priya's text could reach someone else. The company also wants to be shown that it doesn't, not promised.

> Think first: How could Priya's text reach another user, and how would you show the company that it doesn't?

{{figure: crossings@places}}

Close every place first. A private block may appear in one table only, its own answer's. A shared block is read-only, and may appear only in tables of the team that made it.

The copy's scheduler checks exactly that when it builds each step. An answer that fails is stopped and read again in fresh blocks, and an alarm rings.

Openings are shared only within a team, and only the instructions it marked. Otherwise a fast first token would tell one team, or one user, that another had just sent the same text. Every token carries the ids of its stream and its try, and the gateway refuses one that doesn't match the connection it's on.

{{figure: crossings}}

Tests show the cases someone thought of. They prove nothing about the fleet as it runs today. So we watch for a leak in production, with a **canary prompt**: a test prompt holding a secret marker, sent to catch text that leaks.

{{figure: markers@send}}

A prober sends test prompts through the gateway to every copy, all the time, each with its own random marker. A watcher at the gateway looks for markers in every answer. A marker in any answer but its own rings an alarm. Each test also asks for an exact reply, so the prober knows its own answer and can see anything foreign in it.

{{figure: markers}}

The tests have to take every path real requests take. So some use a real team's opening, some run long, and some are paused, stopped or resent.

How sure is it? {{probe_pct}} of the streams on every copy are tests. Say a bug moves text between random answers, tests as often as any, and the whole marker crosses with it. Then about one in every {{probe_gap}} carries a marker.

A bug like that is almost certain to show after a few hundred crossings. A single crossing may not show, nor a bug on a path the tests rarely take. So the checks are what prevent a leak, and the prober may tell us when they've failed.

| Option | Verdict |
|---|---|
| Trust the code and its tests | Breaks: it proves nothing about the fleet today |
| Copies of their own for each team | Works at a cost: right for a team that needs it by law, but most teams fill a fraction of a copy |
| Blocks checked every step, ids checked on every token, and markers that look for leaks | Our pick |

The tests take a small share of every copy. And a marker finds only crossings that move text. A crossed key or value that only nudges an answer is the checks' job to stop. This is the final design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

First, Priya's question, from her screen to her last token.

{{figure: flow-ask}}

And Search's surge, which Priya never notices.

{{figure: flow-surge}}

## In the interview {#interview}

Spend your time on one copy before the fleet. Everything else follows from what one copy can carry: memory, the step, and what shares it. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the model, the targets, the tenants, what must never happen |
| 12 | Steps 1 to 4: four accelerators, prefill and decode, batching, the KV cache |
| 10 | Steps 5 to 7: a batch made every step, blocks, prompts in slices, the fleet's size |
| 8 | Steps 8 and 9: shares in tokens, shared openings |
| 10 | Steps 10 to 12: scaling, a lost machine, showing there's no leak |

Work out the KV cache per token early, on the board. It answers "how many answers share a copy" and most of what follows.

Expect pushes on cost per million tokens, on 8-bit weights, on guessing tokens ahead with a small model, on separate prompt and answer machines, and on several regions. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with one request on one accelerator, and let each number push the design.

1. Weights too big for one chip: split each layer across four.
2. A token a step: read the prompt in one pass, then write a token each step.
3. A copy idle for most of each step: share each read of the weights across many answers.
4. Memory that grows with every token: count the KV cache, and admit only what fits.
5. Places left empty: make the batch up again at every step.
6. Room reserved and never used: hand out the cache in small blocks.
7. A long prompt that stalls everyone: a budget per step, prompts read in slices, and admission by both limits.
8. A surging team: queues per team, with shares counted in tokens.
9. The same instructions read again and again: reuse a shared opening's blocks.
10. Copies idle at night: scale with the day, ahead of slow cold starts.
11. A machine lost mid-answer: resend the prompt and the tokens already sent.
12. Text that could cross: checked blocks, checked ids, and test prompts that look for leaks.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These are the pushes that come after the core.

### Guessing tokens ahead {#speculative}

A decode step reads every weight to make one token. When a copy is lightly loaded, most of that read serves one or two answers. Can one step make several tokens for the same answer?

**Speculative decoding** does it: a small model guesses a few tokens, and the big one checks them all in one step. The big model works out what it would have written at each guessed position, in one pass, like a short prompt. It keeps the guesses up to the first one it disagrees with, and writes its own token there.

{{figure: guess}}

Checking four guesses costs about one step, since the step is mostly reading. If three are right, Priya gets four tokens for the price of one step. The checking rule keeps the text as the big model alone would choose it, so quality doesn't change.

It helps most when the copy has room to spare, and for text that's easy to guess, such as code or a quoted passage. When the step is already full of answers, the sums are busy, and every wrong guess is wasted work. So it suits quiet hours and latency-sensitive teams more than the peak.

### Prefill and decode on separate machines {#split-phases}

Prompts want sums, and answers want memory. Chunked prefill makes them share each step well, but a long prompt still slows the step a little. Some designs give them separate machines, called **disaggregated serving**: prefill and decode on separate machines.

{{figure: two-pools}}

Prompt machines read each prompt and build its cache. Then the cache moves over the network to an answer machine, once. Priya's prompt leaves {{prompt_cache}} to move. Answer machines carry big batches and never read a prompt.

Each pool can be sized and tuned for its own job, and a flood of long prompts can't touch anyone's time between tokens. The cost is two pools to keep in balance, and a transfer for every request. It pays off when prompts are long and the targets for first token and between tokens pull hard in different directions.

### What a million tokens costs, and 8-bit weights {#cheaper-tokens}

A million tokens costs {{cost_full}} with every copy full, and more at the real load, where idle copies, spares and test prompts are in the price too.

A step's sums run out first, so the levers are fewer wasted sums, fewer sums, and faster ones. Fuller copies waste less. Reused openings skip the sums of their tokens. Smaller numbers can make the rest faster.

**Quantization** stores numbers in fewer bits, such as eight in place of sixteen. With weights at eight bits, the model is half the size and fits on two accelerators with room to spare. That alone saves nothing here. Two accelerators do half the sums of four, so they carry half the answers.

The saving comes from the sums. Many accelerators do 8-bit sums up to about twice as fast; that's an assumption to measure on ours. If it holds, two accelerators do the work of four, at about half the cost a token.

That many answers need room, though. A cache at eight bits gives it, since each answer holds half as much. So the cache buys room, and the faster sums buy the saving.

The trade is quality. The model answers slightly differently, and the loss differs by task. So each team measures it on its own tasks before it moves.

### Several regions {#regions}

The company has users on several continents. Each region gets its own fleet, and the gateway sends a request to the nearest region with room. A team whose data must stay in one place is pinned to it.

Caches and stream records never move between regions. When a whole region fails, its gateways go with it. So the product asks the next region, with the same request id and the tokens it received, as for a lost gateway in step 11. A pinned team waits until its own region is back.

Each region keeps spare room for a neighbour's traffic, and the weights are copied to every region ahead of a new version.

### When a gateway or the fair scheduler dies {#lost-parts}

When a gateway dies, its connections close, and the copies drop its answers as if the users had left. Help's server asks another gateway, as in step 11. A product that kept nothing sends only its prompt, and its user sees the answer start again. Saving every stream in a shared store would hide that, for a write with every token, so we don't.

The team queues, the ledger and the fair scheduler run on one machine, with a standby that takes over in seconds. Running answers don't notice, since tokens go straight from the copy to the gateway. Waiting requests aren't lost, because each gateway still has its own and hands them in again. New requests wait those few seconds.

The ledger starts again from nothing. It only covers the last few minutes, so shares are uneven for about that long. The router learns all it needs again from the copies' reports.

### Rolling out a new version of the model {#new-version}

A new version starts on new copies, beside the old. Each team sends a small share of its requests to it, chosen by request id, and the share grows while its quality checks and waits look right.

An answer never switches versions halfway, so the old copies are drained, not stopped. A shared opening's blocks belong to one version, since the keys and values depend on the weights. If anything looks wrong, the router sends everything back to the old copies, which are still loaded.
