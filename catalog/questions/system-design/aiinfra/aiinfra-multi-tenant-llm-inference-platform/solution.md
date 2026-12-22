## The question {#question}

Many companies that don't know each other send prompts to one large language model, and we run it for all of them. Build the platform. It streams each answer back a token at a time, shares costly machines fairly, and reuses work between prompts. No company may slow another down, or learn anything about another's prompts.

{{figure: question}}

We'll follow two customers that have never met. Wrenlow repairs sewing machines, and runs a small help chat. A question comes from it every {{wren_gap_min}}: 10:00, 10:10, 10:20. Dunmarrow, a chain of home stores, is our largest customer.

Both bought the same ready-made repair instructions. Each puts them at the start of every prompt, before the person's own question. We'll call that fixed start the **opening**.

At 10:00 Signe asks Wrenlow why her machine skips stitches. At 10:10, seconds after Wrenlow's next question, Dunmarrow starts to send the same instructions too. At 10:30 it adds each shopper's order number to its first line. At 11:59 it opens a sale.

Each time, we ask one thing: how long does Wrenlow's next person wait for a first word?

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Who are the customers, and how much do they send? | About {{customers}} companies. Together {{peak_rps}} at the busiest. The largest sends {{big_share_pct}} of that, and can jump to {{burst_times}} its usual within a minute. |
| What does a request look like? | {{opening_tokens}} of instructions the customer always sends, {{user_tokens}} from its user, and an answer of {{answer_tokens}}. Customers can mark where the fixed part ends. |
| How often is an opening one you've just seen? | About {{found_pct}} of requests. The rest bring something new, such as a user's own document. |
| Which model, on what hardware? | One model of {{params}}, at 16 bits. An accelerator has {{acc_free}} free. A machine has {{acc_per_machine}}, beside {{host_memory}} of ordinary memory. |
| What waits do people notice? | The first word. Aim for {{ttft_s}} with a customer's usual instructions, nine times in ten at the usual peak. Then {{tpot_ms}} between tokens. |
| What was each customer promised? | A rate it bought, a share of the fleet's work. It may go over when there's room. |
| Is all of it urgent? | No. Some customers send work due by tomorrow, at a lower price: {{later_rps}}, averaged over the day. |
| What must never happen? | A company learning anything about another's prompts, by any route. And you must be able to show that it doesn't. |

A few words first. A **token** is a piece of a word, the unit a model reads and writes. An **accelerator** is a chip built for a model's sums, such as a GPU, with fast memory of its own. The model's **weights** are its learned numbers, one for each parameter.

So we build a service that takes prompts from many companies through one address, and skips work it has already done for a customer. It lets no company find, read or time another's text.

It grows and shrinks with demand, and can say what a million tokens cost for each customer. A request we can't serve in time hears so at once.

One running model already works through many answers side by side, and reads long prompts in slices between their tokens. We take that as given. We also leave out serving many different models, signing customers up, and training.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{ttft_s}} to the first token.** This is the **time to first token**, how long a person waits from sending a prompt to its first word. It limits how much of a prompt we may read first.

**{{opening_tokens}} in every opening.** Only {{user_tokens}} of a prompt are new. So most of the work is the same each time.

{{figure: prompt-parts}}

**{{opening_cache}} to keep one opening.** That's what the model leaves behind when it has read one. It decides how many we can keep, and so who loses theirs when memory is full.

**{{peak_rps}} at the peak.** Once we know how much of each request is already done, this says how many machines we need.

{{all-numbers}}

## Step 1: Put every customer on the same copies {#together}

The simplest safe design gives each company a copy of the model for itself. That's at least {{customers}} copies. Wrenlow's would answer one question every {{wren_gap_min}}, and stand idle in between.

> Think first: Wrenlow asks one question every ten minutes. Does it get a copy of the model to itself?

{{figure: apart@own}}

Size one copy first. The weights are {{weight_bytes}}, more than one accelerator's {{acc_free}}. So a **copy** is {{acc_per_copy}} that work as one, with {{cache_room}} left beside the weights.

A copy works through {{copy_rate}}, reading or writing. A request makes it work through {{work_full}}: the opening, the question and the answer.

Plan each copy to be {{plan_use}} busy at the peak. Then {{copies_none}} are enough for everybody together, about half a copy for each company.

{{figure: apart}}

So we run one fleet, and put a **gateway** in front, the server every request reaches first. It checks the customer's API key, the password its programs send. It writes the customer's name on the request, and streams the tokens back. Behind it, a server called the **router** sends each request to any copy with room.

A customer on machines it shares is called a **tenant**.

| Option | Verdict |
|---|---|
| A copy for each customer | Works at a cost: nobody shares anything, and we pay for at least {{customers}} copies, most of them idle |
| A process for each customer on the same accelerators | Breaks: each process holds its own {{weight_bytes}} of weights, so two don't fit |
| One fleet, any request on any copy | Our pick |

The cost is that strangers now share memory and time.

Signe's question reaches a copy where no other prompt is waiting. Even there, her first word comes too late.

## Step 2: Keep an opening once it is read {#keep}

Signe's prompt is Wrenlow's opening and then her own {{user_tokens}}. A copy with no other prompt waiting, busy only with its running answers, reads it all in {{first_full_s}}. She should wait {{ttft_s}}.

> Think first: Reading Signe's prompt takes too long, even with no other prompt waiting. Where can we save the time?

{{figure: same-start@first}}

The instructions are the same every time, so read them once. As a copy reads, it makes two short lists of numbers for each token, a *key* and a *value*. The model looks back at these when it reads or writes the tokens after it.

A token's key and value depend only on that token and the ones before it. So for the same opening they are the same, whoever asks next. When Signe's answer ends, we keep the opening's keys and values, cut into small blocks in order.

{{figure: same-start}}

The next request that starts with the same tokens points at those blocks. The copy reads only what follows. This is **prefix caching**: keeping the keys and values of a prompt's opening, to reuse for the next prompt that starts the same way.

Blocks can be reused up to the first token that differs, and not one after it. And we keep only the part the customer marked as fixed. A person's own question is never kept.

Wrenlow's next person, on the same copy, waits {{first_kept_s}} in place of {{first_full_s}}. The answer is no different. It ends with a count of the prompt's tokens, and of how many we found already read.

The fleet shrinks as well. If {{found_pct}} of requests find their opening, a request makes a copy work through {{work_avg}} on average. Then {{copies}} do the work of {{copies_none}}.

The cost is memory. A kept opening is {{opening_cache}}, so the room beside the weights holds a few dozen. We have thousands of customers.

At 10:10 Wrenlow asks again. Seconds later Dunmarrow sends its first prompt, with the same instructions. By luck it reaches the same copy, which finds them.

## Step 3: Give every customer a secret of its own {#own-keys}

Dunmarrow has never sent this text before. Yet its first word comes after {{first_kept_s}}, and its count says {{opening_tokens}} were already read. So somebody else here sends exactly this. Once was enough to learn it.

> Think first: Two companies open their prompts with the same text. Should the second find what the first left behind?

{{figure: same-text@one-shelf}}

Nobody saw anybody's text. But a company could guess a rival's instructions, send each guess, and watch the clock. Learning a secret from how long an answer takes is called a **timing side channel**.

So make a kept opening findable only by the customer who sent it. The gateway keeps a secret for each customer. It cuts each prompt into tokens, and files each block of the opening under a code made with that secret.

{{figure: same-text}}

The code is a *keyed hash*: a short fingerprint of some text that nobody can make without the secret. It covers the model's version, the code of the block before, and the block's own tokens. So a block's code stands for everything up to its end.

{{figure: block-codes}}

The same text from two customers gets two different codes, and they never meet. As a second lock, the copy checks every block it finds. Is it this customer's, and are the tokens the same? If not, it reads the text again and raises an alarm.

Now Dunmarrow's prompt finds nothing, and is read whole in {{first_full_s}}. Neither company can tell from this that the other sends the same text.

| Option | Verdict |
|---|---|
| File openings by their text, for everyone | Breaks: one request tells Dunmarrow that somebody sends this text |
| Share them, but hold back every first word and report none found | Works at a cost: copies still save the work, but everyone waits {{first_full_s}} and no bill shows the saving |
| File them under a secret of each customer, and check every block found | Our pick |

The cost is that text two customers share is kept twice, and there's a secret for each customer to guard. If one leaks, the customer gets a new one, and its openings are read again once.

Wrenlow's opening is private now. It sits on one copy, and there are {{copies}}.

## Step 4: Send a request where it can start soonest {#soonest}

Wrenlow's 10:20 question goes to whichever copy is least busy. Its opening is on one of {{copies}}, so it almost never lands there. It's read whole, in {{first_full_s}}.

> Think first: Wrenlow's opening is on one copy out of hundreds. Where should its next request go?

{{figure: pick-copy@ask}}

The router has to know where openings are. So each copy tells it which ones it keeps, and it holds the list, the **directory**.

For each request, the router looks at the copies that keep the opening, and at the least busy ones that don't. For each it adds up two waits. One is the queue of prompts already there. The other is what that copy must read of this prompt: the new part alone, or all of it.

{{figure: pick-copy}}

We'll say a request *starts* when its first word comes. Copy c1 keeps Wrenlow's opening and has two prompts waiting, so the request would start there after {{home_wait_s}}. Copy c2 has none waiting, but must read everything, which takes {{first_full_s}}. It goes to c1.

The router picks the smallest sum, and counts the request in that copy's queue from then on. This is **cache-aware routing**: sending a request where it starts soonest, counting what each copy already keeps.

Dunmarrow's copies often have a long queue. Once waiting there takes longer than reading the opening again, its next request goes to a copy with no queue. That copy then keeps the opening too. So the set of copies that serve Dunmarrow grows and shrinks with its traffic.

| Option | Verdict |
|---|---|
| The least busy copy | Breaks: queues are even, but only the largest customers find their opening, by luck. The fleet drifts toward {{copies_none}} |
| One fixed copy for each opening | Works at a cost: always found, but Dunmarrow's usual requests alone fill {{big_homes}} |
| The copy with the soonest first token | Our pick |

The directory may be a moment old, and send a request to a copy that has just dropped the opening. Then it's read again. It never gets a wrong one, because the copy checks.

The cost is that a customer's requests bunch up on a few copies, so queues are less even.

Now Wrenlow's requests go to the right copy. After {{wren_gap_min}} of silence, is its opening still there?

## Step 5: Move idle openings to the machine's own memory {#shelf}

It isn't. A copy has room for {{openings_fast}} beside its weights and running answers. Openings in steady use, several for each customer, take most of that.

New ones push the rest out, so an unused one lasts about {{fast_s}}. Wrenlow comes back after {{wren_gap_min}}.

> Think first: Wrenlow's opening is pushed out within a minute. What can we do besides read it again?

Don't throw an opening away. Move it down. A machine also has ordinary memory, far larger than the accelerators' own, and slower.

{{figure: ladder}}

When a copy needs a place, the opening unused for longest moves to ordinary memory. When its customer asks again, it's copied back over the link inside the machine. This is **cache offloading**: idle keys and values move to larger, slower memory, and come back when they're needed.

Each copy gets {{host_room}} of its machine's memory, room for {{openings_host}} more. With both kinds, an unused opening lasts about {{both_min}}. So Wrenlow's is there.

Another machine can fetch an opening too, over the network. A copy fetches while it reads the prompts ahead. So the router counts whichever takes longer, the queue or the fetch, and then the new part.

{{figure: four-starts}}

From ordinary memory, a request starts after {{host_start_s}}. From another machine it's {{net_start_s}}, only just inside the target. Reading it again misses the target.

The code and the check travel with each block. So moving one changes nothing about who may find it.

| Option | Verdict |
|---|---|
| Never drop a customer's opening | Breaks: new ones come every second, and soon no memory is left for running answers |
| Keep every opening in a store on the network | Works at a cost: each request waits for the network, and even with no queue barely makes the target |
| Move idle ones to the machine's own memory | Our pick |

The cost is most of each machine's ordinary memory, and a machine that dies takes both kinds with it. This memory fills up as well. An opening left alone for much longer is lost, and read again.

Wrenlow's lasts just long enough. At 10:30 Dunmarrow adds each shopper's order number to its first line.

## Step 6: Let a customer push out its own openings first {#own-room}

Blocks match only up to the first token that differs, and now that's in the first line. No shopper's opening matches another's. Every Dunmarrow request leaves a new opening behind that nobody will use.

These fill the fleet's memory. An unused opening now lasts {{flood_min}}, and Wrenlow comes back {{wren_gap_min}} after its last question. At 10:40 its opening is gone.

> Think first: Dunmarrow leaves a new, useless opening behind with every request. Whose openings should go when memory is full?

{{figure: places@pushed-out}}

Dropping the one unused for longest sounds fair. But Dunmarrow's useless ones are always the newest, so everyone else's go first.

Instead, give each customer an amount of room, in line with the rate it bought. Wrenlow's part would be less than one opening, so nobody gets less than a few. Even for {{customers}} customers, that's a small part of the fleet's places.

The router's directory already says who keeps what. So it adds up each customer's openings over the whole fleet, and tells the copies who is over.

{{figure: places}}

A copy that needs a place looks first for openings of a customer that's over its room. It drops the one unused for longest among those. Only if it finds none does it look at everyone's. Such a limit is a **cache quota**.

While memory has places nobody wants, anyone may use them.

Dunmarrow bought {{big_share_pct}} of all the work we sell, so it gets that part of the places: room for {{big_room}}. Its useless ones fill that in under three minutes. From then on, each new one drops one of its own.

For everyone else, an unused opening lasts about {{room_min}} again. So Wrenlow's is still there.

| Option | Verdict |
|---|---|
| Drop the opening unused for longest | Breaks: every useless new one is the freshest there, so the useful ones go first |
| Keep an opening only once it has been seen twice | Works at a cost: it stops this flood, but every real new opening is read twice. And shoppers who ask a second question bring the flood back |
| A fixed part of each copy's memory for each customer | Works at a cost: nobody can push anyone out, but {{customers}} slices are too thin to hold one opening each |
| Room for each customer over the whole fleet, lent while it's idle | Our pick |

Room also closes a side channel like the one in Step 3. Without it, a company could tell how busy strangers are from how soon its own openings vanish. Inside its room, it rarely loses one to a stranger.

The cost is that a customer over its room loses openings it may want back. And the counts reach the copies a second or so late.

Room doesn't take away the extra work, either. Reading Dunmarrow's openings again keeps the fleet {{flood_use_pct}} busy. Step 8 limits that at the door.

Dunmarrow's count says none were found, which is how it notices. It moves the order number behind the mark. At 11:59 its sale opens, and its prompts arrive {{burst_times}} as fast.

## Step 7: Take turns inside each step {#turns}

By noon every copy has a queue. On c1, {{burst_prompts}} of Dunmarrow's wait, and every other copy's line is as long. The last of them would start just inside the target, so the router was right to send it.

Then Wrenlow's noon question arrives. Read in order, it starts after {{line_s}}. We promised {{ttft_s}}.

> Think first: A line of Dunmarrow's prompts is ahead of one from Wrenlow on the same copy. In what order should they be read?

{{figure: step-turns@in-order}}

A copy works in steps, one every {{tpot_ms}}. Reading the weights and the running answers' keys and values takes {{step_read_ms}} of that. The chip calculates at the same time, and that takes the whole step. So calculating is what runs short, and what we have to share.

In each step, every running answer gets its next token first. The rest of the step reads waiting prompts, a slice at a time. Share that rest evenly between the customers who have a prompt waiting, not between the prompts.

{{figure: step-turns}}

With two customers waiting, each gets half. If one has less to read than its half, the other takes what's left.

Wrenlow's request is read from the moment it arrives, and starts after {{turns_s}}. The copy does the same work in the same time. Only the order changes.

Turns are equal, whatever each customer bought. Longer turns for large customers would slow the first words of small ones. And ten accounts of one company must count as one customer.

One customer slowing another on the same machine is called a **noisy neighbor**. Turns keep the noise in the neighbor's own line.

| Option | Verdict |
|---|---|
| In the order they came | Breaks: whoever sends most gets most of the copy |
| Send Wrenlow to another copy | Breaks: every other line is as long. A copy with no queue could fetch the opening, but in the sale there is none |
| Each step shared evenly between customers | Our pick |

The cost is Dunmarrow's. Its last prompt slips from {{last_in_line_s}} to {{line_s}}, past the target. And the more customers wait on one copy, the smaller each one's part.

A turn on one copy says nothing about all the others. Dunmarrow now waits on nearly every copy, and gets its turn on each.

## Step 8: Lend spare room, and say busy early {#spare-room}

Noon is also our busiest hour. With the whole sale on top, the fleet would need {{burst_use_pct}} of what it can do. Turns keep Wrenlow quick, but they only choose who waits. Every minute adds {{grow_s}} of reading to each copy's queue, all of it in Dunmarrow's own line.

> Think first: The sale asks for more than the fleet can do. Whom do we turn away, and when?

{{figure: tank@all-in}}

A request we can't serve in time should hear so at once. So decide at the door, for the whole fleet. The router counts each customer's work over the last few seconds, on every copy together. It counts tokens a copy really works through, so an opening that's found adds almost nothing.

{{figure: tank}}

A customer within the rate it bought is always let in. Above it, a customer borrows, and only while the fleet is under {{lend_pct}} busy. Past that line, its extra requests hear "busy, try again", before any copy reads a token.

Each busy answer names its own wait of a few seconds, so they don't all come back together. This is **admission control**: deciding at the door which requests to let in, before any work is done for them.

The rates we sell add up to no more than that line. So requests within them fit, even when everyone uses all of theirs.

At its peak the fleet is planned at {{plan_use}} busy. Up to the line it can take {{lend_rps}} more like Dunmarrow's, and the sale adds {{extra_rps}}.

The first of those are inside the rate it bought. Dunmarrow's opening is nearly always found, so each of its requests is about half the work of an average one. Its usual traffic then uses about half its rate.

The next are borrowed. If two customers borrow at once, they share the spare room in line with the rates they bought. The rest hear busy at once.

Why not lend nearer to full? Requests come in clumps, and the fuller a copy, the longer a clump takes to clear. What we don't lend also covers a lost machine, and customers who come back to the rate they bought. The line is a choice, to check against real waits.

| Option | Verdict |
|---|---|
| Let everything in, and rely on turns | Breaks: Dunmarrow's own line grows for as long as the sale lasts |
| A fixed limit for each customer | Works at a cost: safe, but on a quiet morning Dunmarrow is refused while copies stand idle |
| Count requests, not work | Breaks: a request whose opening isn't found makes {{work_ratio}} the work of one that is |
| Always let in the bought rate, and lend the rest up to a line | Our pick |

The router charges a request when it lets it in, before the answer's length is known. It charges the usual length, and corrects that at the end. Several routers share the counts every second or so, so a sudden surge runs a little over the line first.

The cost is that our largest customer hears busy during its sale. It would gladly pay for more copies. How soon can it have them?

## Step 9: Keep spare copies ready, openings and all {#spares}

The sale grew within one minute. A new machine is of no use for {{ready_new_min}}. It has to arrive and start, load the weights, and fetch the openings its customers use.

> Think first: The surge arrives within a minute, and a new machine takes several. What do we have ready?

{{figure: getting-ready}}

So keep copies that are already running. Some customers send work due by tomorrow, at a lower price: {{later_rps}} on average. We run it on {{spare_copies}} spare copies, with the same model on the same kind of machine. That many bring the fleet back to {{lend_pct}} busy with the whole sale let in.

{{figure: sale-spares@before}}

When the fleet nears its line, that work stops, to be done again later. Each spare fetches Dunmarrow's opening from a machine that has it. Only then does it take Dunmarrow's requests.

{{figure: sale-spares}}

This is a **warm pool**: copies that are already running and loaded, kept for a surge. Within a few seconds, the busy answers stop. The same spares stand in when a machine dies.

Why must the opening be there first? A copy without it works through {{work_full}} for each request, in place of {{work_kept}}. A spare that starts empty adds far less room than the router thinks.

Why can we afford so many? The work that waits more than fills the spares, and the rest of it runs at night, on the fleet's own idle copies. Its lower price has to cover what the spares cost.

Dunmarrow was never promised its surge. Without that work, we'd hold a few spares for lost machines, and the sale would hear busy.

| Option | Verdict |
|---|---|
| Start machines when the copies get busy | Works at a cost: cheapest, but Dunmarrow hears busy for the first {{ready_new_min}} |
| Enough copies for the largest surge, idle until it comes | Works at a cost: always ready, and {{spare_cost_h}} an hour for copies that do nothing |
| Spares that do work that can wait | Our pick |

The cost is that the size rests on that work. And two surges at once are more than the spares hold. Then the line at the door holds again.

The sale is over. Dunmarrow and Wrenlow both ask what they owe, and why.

## Step 10: Charge each customer for the work it caused {#bill}

This morning Dunmarrow's order number sat in its first line for a while. It sent as many tokens then as it did after, and got as many back. But a copy worked through {{work_full}} for each request, and only {{work_kept}} once it was moved. One price a token hides that, and Wrenlow helps pay.

> Think first: Two customers send and get back the same number of tokens. Do they cost us the same?

So charge for what the copies did. After every step, a copy writes down how many tokens it worked through for each customer, and how many a full step would have held.

{{figure: split-step}}

A **meter**, a program that reads those lines, charges each customer for its tokens, at what a token costs in a full step. The unused rest of the step goes on a line of our own. Then it adds them up by customer and hour. This is **cost attribution**: splitting what the machines cost between the customers who caused it.

Tokens found kept aren't worked through. So a customer with a steady opening pays less, and the count on each answer shows why. The room comes with the rate.

Our own line also takes idle copies, and work done again after a machine died or a spare was called away. An opening read again after a long silence is its customer's. Every hour, all the lines together must equal what the fleet cost. If they don't, the meter is wrong.

{{figure: three-bills}}

A million tokens worked through costs {{cost_work_m}}. A customer whose opening is never found costs us that for every million in and out. One whose opening is always found costs {{cost_kept_m}}. Only the work differs.

The price is another matter, because it has to cover our own line too. A quarter of each copy is unused even at the peak. So a million tokens worked through must sell for {{charge_m}} or more.

The cost is a line from every copy in every step. And some steps are held up by memory, not calculating. Those need another rule, which Go deeper gives.

We promised two things we haven't shown. No company can find another's opening, and a sale doesn't slow a stranger.

## Step 11: Try to find another customer's opening, all day {#try-to-cross}

Next month, a change leaves the customer out, both where block codes are made and where found blocks are checked. Every answer is still right, and first words come sooner. Nothing looks broken. But any company can find any other's opening again.

> Think first: Every answer still looks right. How would we know that one customer could find another's opening?

So be the customers who try. We run two test customers, East and West, through the same gateway as everyone. Each test names one copy, and one of the three places an opening can come from. The router sends it to that copy, and the copy looks nowhere else.

{{figure: east-west@east}}

East sends that copy an opening no one has ever sent. The opening is moved to the place under test, and East sends it again. This time it must be found, or the test proves nothing.

Finding it brings it back into the copy's own memory. So it's moved to the place under test once more. Then West sends the same text to the same copy, and must find nothing.

{{figure: east-west}}

Why the same copy and place? Anywhere else, West would find nothing even with the rule broken. The test would pass for the wrong reason.

If West finds a single token, the copy is taken out and a person is called. This is an **isolation test**: customers of our own that try, all day, to find each other's openings.

One test is judged by the count of tokens found, since so short a text saves little time. Over many, West must also wait as long as for a text nobody has sent.

Every copy is tested every {{probe_gap_s}}, in the next of the three places each time. So a copy that has stopped caring whose block it is gets caught within {{probe_catch_min}}. The tests take {{probe_work_pct}} of its work.

The other promise gets a test too. A third test customer asks the same small question every second, each time on another copy. We take the wait that nine in ten of them stay under, in a stranger's surge and in a quiet hour.

One stranger in the line may double it, since two then share each step. If it triples, turns or the line at the door aren't doing their job, and a person is called.

| Option | Verdict |
|---|---|
| Watch for wrong answers | Breaks: the answers are right. Only the count and the wait give it away |
| Test before each release | Breaks: it misses a setting changed on a few live copies, or a path used only under load |
| Count failed checks on the copies | Works at a cost: worth doing, but a change that breaks the check also stops it from counting |
| Test customers that try, on every copy | Our pick |

The cost is what they miss. A fault that strikes one lookup in millions may slip past for a long time. The check on every block prevents a crossing, and the tests show when that check has broken.

This is the final design.

## The final design {#final}

{{figure: map}}

First, a Wrenlow question, from its server and back.

{{figure: flow-question}}

And Dunmarrow's sale, which Wrenlow never notices.

{{figure: flow-sale}}

## In the interview {#interview}

Spend your time on the kept opening. Who may find it, where it lives, who loses it and who pays for it are most of this question. One way to use 45 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: the customers, a request's shape, the first word, what must never happen |
| 8 | Steps 1 and 2: one fleet, and openings kept |
| 12 | Steps 3 to 5: a secret for each customer, the router, the machine's memory |
| 10 | Steps 6 to 8: whose opening goes, turns, the line at the door |
| 10 | Steps 9 to 11: spares, the bill, and showing that nothing crosses |

Work out early what one kept opening weighs, and what it saves.

Go deeper answers the pushes that come next, such as a new model version or a lost machine.

What each level should show:

{{levels}}

## Recap {#recap}

We started with two companies that never met, and let each clash between them add a rule.

1. A copy each, mostly idle: put everyone on one fleet.
2. A first word that comes too late: keep an opening once it is read.
3. A stranger who can tell what you sent: file openings under a secret of each customer, and check every one found.
4. An opening on one copy of hundreds: send each request where it starts soonest.
5. Openings pushed out in seconds: move idle ones to the machine's own memory.
6. A flood of useless openings: let a customer push out its own first.
7. A line of one customer's prompts: share each step between customers.
8. More work than the fleet can do: lend up to a line, and say busy early.
9. New machines that take minutes: spares at work that can wait, with the opening fetched before they count.
10. One price that hides who costs what: charge for tokens worked through.
11. A broken rule that nothing shows: test customers that try to cross it, all day.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These are the pushes that come after the core.

### Which openings are worth a place {#worth-keeping}

A copy can remember an opening's code the first time, and keep the opening only when the code comes again. One-off openings then never take a place. But a real new one is read twice before it's kept. So we ask to see it twice only from a customer over its room.

Which of a customer's own openings should go first? The one that saves least: its expected uses, times the cost of getting it back. One that's also in ordinary memory comes back in a moment, so it's cheap to drop from the copy.

### Copies that join and leave with the day {#come-and-go}

Most mornings look alike. So we order machines ahead of the morning rise, not when queues grow. The spares cover what the forecast gets wrong.

A new copy first fetches the openings in steady use. The router's sum then sends it requests for those, since any other would start later there.

A copy that leaves takes no new requests. It hands on the openings only it holds, and goes when its running answers end.

We watch the work asked of the fleet, not how busy the chips look. A copy reads all its weights in every step, for one answer or for thirty.

### Changing the model without emptying every copy {#new-version}

The model's version is in every block's code, because keys and values made by one version are wrong for another. So a new version starts with nothing kept. That's safe, and it's expensive.

At the planned load, if the share of requests that find their opening falls to {{tip_found_pct}}, the fleet is completely full. Changing every copy at once would go far below that.

{{figure: version-steps}}

So change a few copies at a time, and let the spares cover the extra reading. Each changed copy reads the openings in steady use before it counts, since it can't fetch them from the old version. Customers move over one by one. If something looks wrong, they move back.

### When a machine or the router dies {#lost-parts}

A machine takes four copies with it, and every opening on them. The gateway still has each prompt and the tokens it has already sent. It gives both to another copy, which reads them and carries on. The person sees a pause, and we pay for the second read.

If the gateway dies, its answers break off, and each customer's program has to send the prompt again.

Lost openings come from another machine where one has them, or are read again. Wrenlow's was on one machine only, so its next person waits {{first_full_s}}, once.

If the router dies, a standby takes over and asks each copy for its list of openings, which takes a few seconds. Until then it sends requests to the least busy copy, so many openings are read again, and more requests hear busy.

### The customer that wants its own machines {#own-copies}

A law or a contract may ask for it. Then the customer gets a pool with its name on it: the same software, but no other customer's request is ever sent there.

It pays for whole copies, idle or not, and for spares of its own, because it can't borrow ours. A customer the size of Dunmarrow fills many copies anyway, so it pays only a little more than for sharing. What it gives up is room to borrow in a sale.

### A customer's own users, and how long text stays {#inside-one}

A customer's users share its opening. So one user of Wrenlow could time another, if the two sent different things in the fixed part.

Usually they don't. When a customer does put one user's data there, it sends that user's id with the request. The id goes into each code beside the secret, and only that user's next request finds the block.

The same id lets a long chat keep its earlier turns. The next message then reads only what's new, and nobody else can find the rest.

How long does any of it stay? Keys and values are a customer's text in another form, and somebody who got hold of them could work much of it back out. So they're encrypted in ordinary memory and between machines, and never written to a disk. Unused ones are pushed out within minutes when we're busy, and a time limit, such as an hour, clears them on a quiet night.

When a customer asks us to delete its text, we replace its secret. From then on, nothing it left can be found. Then every copy frees that customer's blocks, and reports that it has.

### Who pays when memory runs out first {#memory-bill}

In most steps, calculating is what runs short, so the meter goes by tokens worked through. Sometimes it's memory. A customer with a few very long answers holds a lot of it and asks for little calculating.

So a step in which the copy had to turn an answer away for lack of room is split another way: by how much of that memory each customer held. Each step is charged once, by one rule or the other, so the lines still add up to what the fleet cost.

Memory needs a limit as well as a price. While another customer waits, no customer's running answers may hold more than their even part of a copy's room.

### What a clean day of tests proves {#clean-day}

The fleet runs {{checks_day}} in a day, a third of them on each of the three places. Say none of them finds anything. What do we know?

Not that crossings never happen. When a number of tests all pass, the true rate is very likely below three in that number. So a clean day means, 19 times in 20, that fewer than about one lookup in {{clean_one_in}} crosses in any one place. The real fleet does far more lookups than that, so a rare fault could still strike.

So the tests aren't what keeps customers apart. The secret in every code and the check on every block do that. The tests tell us, within minutes, when a change has broken them for everybody.
