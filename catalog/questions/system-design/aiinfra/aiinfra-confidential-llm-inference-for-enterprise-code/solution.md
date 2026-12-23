## The question {#question}

Companies with very secret source code want a code assistant. A developer types, and suggestions appear. The code that goes out to get them must never be seen by the people who run the service, never be stored, and never be used for training. Build the service that runs the model, and give each company a way to check those promises.

{{figure: question}}

We'll follow one developer. Mei works at Alder, a bank. At 9:00 she is typing in a file called payments.py. At each short pause, her editor sends us the code around her cursor and gets a suggestion back.

Two more people matter. Omar runs our machines, and has full control of every one of them. He may be curious, careless, or ordered to hand something over. Ines leads Alder's security team. She reads source code, and takes nobody's word.

At each stop, we'll ask: could Omar read Mei's code here?

## What we're building {#scope}

A few words first. A **token** is a piece of a word, or of a line of code: the unit a model reads and writes. An **accelerator** is a chip built for a model's sums, such as a GPU, with its own fast memory. A **host** is the physical machine it sits in. The model's **weights** are its learned numbers.

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Who exactly must not see the code? | Anyone at the provider, with full control of the hosts, the network and the front door, and support staff too. You may trust the chips' maker, its hardware, and the keys it signs with. |
| Does "never stored" rule out holding anything between two requests? | Nothing may reach a disk, a log, or anything that outlives the machine. Holding code in protected memory for up to {{idle_limit}} while a developer types is fine, if you say how it is erased. |
| What must the customer be able to check? | That its code was not read or kept. Its security team reads source and runs checks. It won't accept a promise. |
| How many customers, and how much traffic? | About {{tenants}}. In its busiest hour each has about {{active_devs}} typing, each sending {{dev_req_hour}}. They sit in different time zones, so the fleet's busiest hour carries about half of all their peaks added. |
| How fast must a suggestion start? | Within {{ttft_ms}} of the request leaving the editor. |
| Which model, and what hardware? | One code model of {{params}}, stored at 8 bits. Machines with accelerators of {{acc_memory}} each. Processors and accelerators both have a protected mode. |
| May two customers share hardware? | They want to be kept apart from each other as well as from us. Where the line goes is ours to choose, and to price. |
| Who installs the editor plugin? | We write it. Each customer reads its source and installs it through its own software channel. |

So we take code from an editor and stream a suggestion back. Nobody on our side can read either one. We keep no code once it stops being useful, and send none to training. Customers are kept apart, and each can check all this for itself.

We leave out which files go into a request, how good a suggestion is, and training the model. Attacks that wire a probe into a server, or open a chip, are out too; Go deeper says what we'd do.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{ttft_ms}} to the first token.** This is the **time to first token**: from sending a request to the first piece of the suggestion. Every guard has to fit inside it.

**{{weight_bytes}} of weights.** That's the model at one byte a parameter. It fits on one accelerator, so no traffic between accelerators needs protecting.

**{{tpot_ms}} a step.** An accelerator writes suggestions in steps, one token for each suggestion in a step. Any time a guard takes in each step comes out of this.

**{{tenant_peak_req}} from one customer at its peak.** This says how many copies one customer needs, and so what keeping customers apart costs.

{{all-numbers}}

## Step 1: Hold Mei's context between pauses {#context}

Start with an ordinary service. Each accelerator holds one whole copy of the model. A **router**, our front door, takes every request and picks a copy to answer it. Mei pauses every few seconds, and nearly all of each request repeats the last one.

> Think first: Mei pauses again after typing one line. What does the copy have to read?

Her request carries {{prompt_tokens}} of code, called her context. Only about {{new_tokens}} are new since her last pause. As the model reads, it makes two short lists of numbers for each token, a *key* and a *value*. Later tokens look back at these. Together they are the **KV cache**: the keys and values of every token read so far, kept so they needn't be made again.

We leave Mei's KV cache on the accelerator after her answer ends. The copy also keeps the list of tokens it was made from, in the machine's own memory. It compares the next request with that list, and reads only what comes after the first token that differs.

That only helps if what changes comes last. So her editor puts the steady code first, such as the related files. The code around her cursor goes at the end. It's always a window of about this size, so a huge generated file costs no more than payments.py.

{{figure: pause}}

Her context takes {{ctx_bytes}} on the accelerator, and there is room for {{contexts_per_copy}} like it. Her editor makes up a random session id, and the router uses it to send her requests to the same copy each time. The held context is filed under Mei, and is never looked up for anyone else.

In our mix, {{hit_pct}} of requests find their context still held.

| Option | Verdict |
|---|---|
| Keep nothing, since the code is secret | Works at a cost: the simplest promise, for {{nocache_factor}} the work, and we were allowed to hold it for a few minutes |
| Keep finished suggestions, and reuse them | Breaks: the text around her cursor changes at every pause, so the same request almost never comes twice |
| Keep her context on the accelerator | Our pick |

The cost is awkward. Mei's tokens, and the cache made from them, now stay on our machine after her answer ends. Step 8 puts a clock on both.

This design is fast, but anyone with control of the host can read what it holds.

## Step 2: Run the copy where the host can't look {#machine}

Omar logs in to the host that runs Mei's copy, and copies out its memory. payments.py is in there, as plain text. Nothing stopped him, and nothing tells Alder.

> Think first: Omar has full control of the host. How can the copy work on Mei's code without him reading it?

Encrypting the disks and the network doesn't help, since the model works on code in memory. But modern processors can run a virtual machine, a computer made in software, whose memory is encrypted with a key that never leaves the chip. The host still starts it and stops it. But when Omar reads its memory, he gets noise.

We'll call it a **confidential machine**. The general name is **trusted execution environment**: a place where the hardware's owner can't read a program's memory.

{{figure: host-view}}

Each confidential machine gets one accelerator, switched into its own protected mode. From here on, that pair is what we mean by a copy. The accelerator then refuses the host any access to its memory. That memory is walled off, not encrypted. Data passing between the two chips is encrypted on the way.

| Option | Verdict |
|---|---|
| A contract, access rules and a yearly audit | Breaks: somebody still has full control, and every record that they behaved is one we wrote |
| Compute on the code while it stays encrypted | Breaks: the mathematics exists, but it is far too slow for a model this size to answer while Mei types |
| Install the model in each customer's building | Works at a cost: it settles who can look, but each customer must buy accelerators for its own busiest hour |
| A confidential machine, with a protected accelerator | Our pick |

Omar can still switch the machine off, so this protects secrecy, not uptime. The other cost is time: every hand-off between machine and accelerator is now encrypted. Step 9 measures that.

The copy is now dark to the host. But Mei's request reaches it through our router, and the router opens it first.

## Step 3: Seal the request past our front door {#seal}

Mei's editor uses an encrypted connection, but that connection ends at the router. There her code is plain text again, on an ordinary machine that Omar runs.

> Think first: The copy is protected, but the request passes our front door first. Where should its encryption end?

It should end inside the copy. That is **end-to-end encryption**: locked at the sender, and opened only by the final receiver.

When a confidential machine starts, it makes a **key pair** in its own memory. That's two matching keys: anything locked with the public one opens only with the private one. The public key goes out to editors. The private key never leaves the machine.

{{figure: path}}

Now follow one pause:

1. Mei's editor makes a one-time secret key, and encrypts her {{prompt_tokens}} of code with it.
2. It encrypts that secret key with the copy's public key, and sends both in one envelope.
3. The router reads the session id, and passes on bytes it can't open.
4. The copy opens the envelope in its own memory.
5. The answer comes back token by token, encrypted with the same secret key, for her editor alone.

The router still sees an account, a session id and a size. Even a size can say something, so the editor rounds it up to one of a few fixed sizes.

There's one more hole to close. Anyone can encrypt to a public key. Omar could guess a piece of Mei's code, seal it, and claim to be her. A quick first token would tell him her copy already holds that code, so his guess was right.

So the envelope also holds a **pass**, a short note that names Mei and runs out within the hour. Alder's own sign-in service signs it. A **signature** is a stamp that anyone can check with a public key, and only the private key's owner can make.

The copy checks the pass, and files her context under the name in it. It never trusts the router's word for who is asking.

The costs are small. The router can't filter or repair a request it can't open, and Alder has to run the sign-in that names its developers.

But our service handed Mei's editor that public key, and it has no way to check it.

## Step 4: Ask the chips what is running {#report}

Omar makes a key pair on his laptop, and gives Mei's editor the public key. Her editor seals payments.py to it, and he reads every line.

> Think first: Mei's editor is handed a public key. How can it know that only a protected copy holds the other half?

A certificate, a note signed by our company, doesn't help. It proves the key came from us, and we are the ones Alder doesn't want to trust. A copy's own word doesn't help either, since a dishonest program can say anything.

The chips can say it. Their maker put a signing key inside each one. On request, a chip signs a report on what it is running. This is **remote attestation**: a machine proving to someone far away, by a report its chips sign, which software it runs.

{{figure: proof}}

The report says four things that matter here.

- **The mode.** Protected mode is on, and debugging is off.
- **The image.** It gives a hash of the software image that was loaded. A **hash** is a short fingerprint of some data, and any change to the data gives a different one.
- **The public key.** The copy puts its own key in the report, so nobody can swap in another.
- **A random number.** Mei's editor made it up a moment ago, so the report can't be an old one.

Both chips sign, the processor for the machine and the accelerator for itself. The approved image ties the two together: it checks its accelerator's report, and puts that report's hash inside its own. So Omar can't show an honest machine beside a report borrowed from some other accelerator.

Which hash is the right one? Ines decides. The image's source is open to her. When she builds it herself, she gets the same hash, so she knows exactly what that hash runs. She adds it to Alder's **approved list**, and Mei's editor seals nothing to an image that isn't there.

Now try Omar's tricks again. His laptop has no key from the chips' maker, so it can't sign. A real machine running his changed image signs an honest report, with a hash that isn't on the list. An old report, from an image Ines has since withdrawn, carries the wrong random number. Each time, Mei's editor sends nothing.

The cost is that Ines's team must approve each new image, so our fixes wait for customers. We also trust the chips' maker now, which the question allows.

This works, but every editor checks every copy it meets, while its developer waits.

## Step 5: Check once an hour, not while Mei waits {#key-service}

A check is a trip to the copy and back, then a stack of signatures: {{check_ms}} at best. That's about a third of the {{ttft_ms}} Mei has. And a request sealed to one copy opens nowhere else, so whenever her copy goes away, she waits for a new check.

> Think first: Checking a report takes a large part of Mei's wait. How do we stop paying for it at each new copy?

Give Alder one key pair for the hour, and hand its private half only to copies that pass the check. A **key service** does the checking. Handing out a private key this way is called **key release**: only machines that pass get the key.

{{figure: hour}}

When a copy starts, the key service asks it for its report. It compares the report with Alder's approved list, which only Alder can sign. If all is well, it sends Alder's private key for the hour, sealed to the key pair that copy made inside itself. Mei's editor now seals its requests to the hour's public key, not to one copy's.

But the key service is ours. So it runs in a confidential machine too, from an image on the same list.

Once an hour, in the background, Mei's editor checks the key service's report the way it once checked a copy's. It also checks that Alder signed the list the service follows; the key to check that with came inside the editor, through Alder's own software channel. Then it takes the next hour's public key.

The list also names Alder's sign-in key, so copies can check the passes from step 3.

At 8:50, Mei's editor fetches the key for 9:00 and checks it while she reads. At 9:20, her copy's machine fails. Her next request opens on any other copy that holds Alder's key, with no new check.

| Option | Verdict |
|---|---|
| Check on every request | Works at a cost: a third of the wait at every pause, to learn the same thing again |
| Check every Alder copy ahead of time, and lock each request to all of them | Works at a cost: no key service to trust, but {{editor_checks}} at Alder's peak, and {{active_devs}} have to check again each time a copy joins |
| One key an hour, given only to checked copies | Our pick: one check for each copy, and it can serve all of Alder at once |

A request locked to every copy also opens on any broken one. The editor could lock to just one checked copy, and send again to another if that one dies. Then a broken copy reads less, but every editor still checks every copy that joins.

Our pick has a real cost: the key service is one more part to trust, and it holds every customer's key. And one private key opens all of Alder's requests for the hour. So when the hour ends, every copy erases it, and so does the key service. Requests recorded in that hour can't be opened later.

If the key service goes down before the next key is fetched, and stays down until the hour ends, suggestions stop.

For now, one copy may hold the keys of several customers. And Ines will ask who the key service gave Alder's key to.

## Step 6: Write every key handover where we can't erase {#log}

Ines asks which machines could read Alder's code last Tuesday. We send her a table from our own database. Omar can edit that table.

> Think first: Ines wants proof of which machines held Alder's key last Tuesday. Why isn't our database enough?

Keep the record where a change shows. A **transparency log** is a public record that only grows. Each new entry is hashed together with the hash before it. So the last hash depends on every entry, and changing an old one makes every later hash wrong.

{{figure: history}}

**Witnesses** outside our company, Alder among them, sign the latest hash as the log grows. They refuse to sign if the log ever changes its past. So we can't show Ines one history and Mei's editor another.

Every image goes in the log, with every approved list and every key handover. The key service writes a handover down *before* it sends the key. Mei's editor refuses an hour's key unless it is in a log the witnesses signed within the hour.

Now Ines reads Alder's entries for Tuesday. Each names a copy, its chips, its image's hash and the time. She knows which code could open Alder's requests that day, without asking us.

How does she know nothing was left out? It's complete because the program that hands out the keys always writes first, so no key goes out without an entry. That program is on her approved list, and every editor checks that it's the one running.

The cost is a short wait when a copy starts, since the handover waits for the log. Alder's entries are sealed so that only Alder can read them, or the public would learn who our customers are.

There's a limit, though. The log proves which program could read the code, not that the program has no bugs. So what did it do with the code?

## Step 7: Let nothing but counts leave the copy {#counts}

A line in payments.py trips a bug in the copy. The error message quotes the line, the logger writes it out, and Mei's code is on our disk. The copy was approved, and it still leaked.

> Think first: The approved copy hits an error while reading Mei's code. What may it write down?

Leave the image no way to put code anywhere. The host's disks and logs are Omar's.

{{figure: exits}}

Start with the logger. It accepts an event code from a fixed list, and some numbers. A programmer in a hurry can't log a line of code, because the call has no place for text.

Then the image itself. It has no disk it can write to, and no **swap**, the disk space a system uses when memory runs short. It writes no **core dump**, a copy of a program's memory, saved when it crashes. It has no shell, no console and no debug port, so support staff can't step inside.

Three ways out are left: sealed answers to editors, reports and keys to and from the key service, and counts to us. Ines can see all this in the source. It's also why nothing reaches training: no code ever gets out to train on.

If the copy crashes, its machine is destroyed, and the key to its memory goes with it.

| Option | Verdict |
|---|---|
| Ordinary logs, with a filter that takes code out | Breaks: a filter guesses what code looks like, and one missed field leaks a line |
| Full logs, sealed so only Alder can open them | Breaks: we can't read them, but the code is stored, which we promised not to do |
| Event codes and numbers only | Our pick |

The cost is slower debugging, with made-up code on test machines. Go deeper follows one such bug.

One thing still stays on purpose: Mei's context, on the accelerator since step 1.

## Step 8: Put a clock on the code we do hold {#clock}

Mei goes to lunch. Her context is still on the accelerator, and nothing says when it ends. We were allowed {{idle_limit}} at most, if we can say how it's erased.

> Think first: Mei stops typing at noon. When does the last trace of payments.py leave our hardware, and how?

Give each trace its own clock, and wipe it when time is up.

{{figure: clocks}}

**Her opened request**, pass included, sits in the machine's memory while her answer is written, about {{text_ms}}. The copy writes zeros over it when the answer ends.

**Her context** gets {{idle_limit}} from her last request, and so does the list of its tokens, which could be turned back into code. The two are wiped together. They go sooner if the room is needed. At the busiest hour that comes first: an idle context is pushed out after about {{idle_life_s}}. The limit is for the quiet hours.

**Alder's key** for the hour is a trace too. With it, somebody could open requests they had recorded. That's why it goes when the hour ends.

It isn't enough to mark the space as free. On a quiet copy the numbers can sit there for hours, and a bug could hand them to someone else. So we use **memory scrubbing**: writing zeros over memory before anyone reuses it.

Wiping is cheap. The accelerator reads all the weights in every step, and zeroing Mei's context writes only {{wipe_share}} as many bytes. So we wipe every time.

The cost lands on Mei: after lunch, her first request reads everything again.

Every trace of her code now has an end. What do all these guards do to her wait?

## Step 9: Cross the encrypted channel twice a step {#channel}

An ordinary engine, the program that drives the accelerator, makes about {{naive_crossings}} in each step, most of them small. Each crossing is now encrypted and copied, at {{crossing_ms}} apiece. Together they take {{naive_share}} of the step.

> Think first: Each hand-off to the accelerator now costs a fixed time. How do we keep that from eating the step?

Look at what a hand-off does. The accelerator can't read the machine's private memory. So data waits, encrypted, in a **bounce buffer**: a shared area between the machine and its accelerator, where one side encrypts and the other opens. For a small piece, nearly all the time goes on setting that up, not on moving bytes.

{{figure: crossings}}

So cross less often. The machine packs everything a step needs into one block going in, and takes one block of new tokens coming out. The weights and the held contexts never cross, because they stay on the accelerator. Two crossings take {{channel_share}} of a step.

We can't leave token numbers unencrypted, since the model's word list turns them straight back into code. And buying accelerators to make up the lost time takes over a third more of them, for good.

Now add up Mei's wait.

{{figure: wait}}

The network takes {{net_ms}}, both ways. When her context is held, her first token is back in {{hit_ms}}.

If her context was wiped, the copy reads all of it. Held contexts are read first, so she queues with the other whole reads. That comes to {{miss_ms}} on average. Both are inside {{ttft_ms}}.

An average hides the slow ones. Suppose each wiped request waited at its own copy, with long waits getting rarer at a steady rate. Then {{late_pct}} of them would miss the target, which is {{late_all_pct}} of all requests.

But a wiped request has nothing to come back to. So a copy tells the router which session ids it has dropped, and the router sends the next request to the copy with the shortest queue. Go deeper has two more levers.

A request that is a little late still gets its answer. If Mei has typed on, her editor drops the suggestion. Only a much longer queue is turned away, which step 11 comes to.

Mei's code is guarded from us now, and quick enough. It still shares a copy with code from Brook, a car maker.

## Step 10: One customer to a machine at a time {#tenants}

So far a copy may hold several customers' keys, and answer Mei beside a developer at Brook. We can't read either one. But suppose our own code has a bug, and hands Mei's cache to the wrong answer. Then Alder's code appears at Brook.

> Think first: Alder and Brook are both safe from us. What keeps them safe from each other?

Checking each piece of cache for its owner is worth doing. But the same code does the checking, and its bugs are what we fear.

{{figure: line}}

So we use **single tenancy**: one customer on a machine at a time. A machine gets one customer's key in its life, and the key service refuses it a second.

How many machines is that? One copy works on {{step_tokens}} in a step, so it finishes {{copy_rps}} when full. We plan to use {{planned_load}} of that, to leave room for a surge: {{plan_rps}}.

Alder's peak is {{tenant_peak_req}}, so it needs {{alder_peak_copies}}. In the fleet's busiest hour, an average customer is at half its peak. Copies come whole, so it gets {{hour_copies}}. At its own peak others are quiet, and it gets all it needs.

| Option | Accelerators in use | Verdict |
|---|---|---|
| Everyone together on every copy | {{shared_copies}} | Works at a cost: the fewest, but one bug crosses customers, and every copy holds every key |
| A fixed set for each customer | {{dedicated_copies}} | Works at a cost: each set is sized for its own peak, and sits idle through its night |
| One customer at a time, moved by the hour | {{moved_copies}} | Our pick: customers as far apart as with a fixed set, on fewer accelerators |

{{figure: fleet-size}}

The averages are kind to us. If half the customers were at their peak, and half asleep with two copies each, we'd need {{uneven_copies}}. We own {{fleet_total}}, counting the waiting machines below. So a few customers would run one copy short and a little fuller, with nothing left waiting.

A **fleet manager** moves accelerators from customers going quiet to those waking up.

{{figure: day}}

It lets the old copy's answers end, then destroys the machine. A new machine takes over the accelerator, clears its memory, loads the model, and passes the check like any other. That takes about {{move_s}}, a few times a day.

We don't trust the fleet manager with the wipe. The accelerator can't leave protected mode without a reset that clears it. And the approved image clears the memory itself before it asks for any key. An image that skipped this would have another hash, and get no key.

A customer can't borrow a neighbour's room in a surge. So we keep {{spares}} started and waiting, with the model loaded and no customer's key.

With those included, a million tokens costs {{cost_moved}}, against {{cost_shared}} if everyone shared. Most of the difference is rounding up to whole copies. A small customer still pays for two copies, so that losing one doesn't stop it.

Alder now depends on a handful of copies of its own. One of them will die.

## Step 11: Lose a copy, rebuild from the editors {#failure}

Mei's copy dies in the fleet's busiest hour. Its memory is gone, by design, so there's nothing to recover. If all its developers go to one neighbour, that copy is asked for {{neighbour_load}} of what it can do.

> Think first: Mei's copy dies, and nothing of it can be read. Where does her context come from?

It comes from Mei. Her editor still has payments.py. It seals the whole request again and sends it.

{{figure: lost}}

The work has to spread, too. Alder has {{hour_copies}} this hour, and the dead one held the contexts of {{lost_devs}}. The router spreads those sessions over the {{left_copies}} left, so each runs at {{spread_load}} of what it can do. For the first few seconds it's {{burst_load}}, while every one of those contexts is read again.

Nothing new has to be checked. Each copy left already has Alder's key, and since step 5 Mei's requests are sealed to that key, not to a copy.

Meanwhile one of the waiting machines asks the key service for Alder's key. It's checked, the handover goes in the log, and it joins within seconds. That's a **warm spare**: a machine kept started, model loaded, waiting for work. The others still wait, for all our customers together.

What if there's more work than Alder's copies can do? Queues grow. A suggestion a little late may still help, but one far past the target is no use. So when even the shortest queue is longer than {{busy_ms}}, the router says "busy" at once. Mei sees no suggestion at that pause, and her editor asks again at the next.

The cost: each of those developers loses the suggestion being written, and gets one slower first token. This is the final design.

## The final design {#final}

{{figure: map}}

First, one of Mei's pauses, end to end.

{{figure: flow-suggest}}

Then a copy joining Alder, which is where the checking happens.

{{figure: flow-join}}

And this is the table to draw for Ines: what each part holds, and what ends it.

{{figure: kept}}

## In the interview {#interview}

Follow one request, and at each stop ask who could read it there. One way to use 45 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: whom to trust, what "stored" means, what is checked |
| 14 | Steps 1 to 4: a held context, a protected machine, a sealed request, a signed report |
| 10 | Steps 5 to 7: keys by the hour, the public log, counts only |
| 7 | Steps 8 and 9: clocks and wipes, the time to the first token |
| 9 | Steps 10 and 11: customers apart, a lost copy |

Say early what you trust: the chips and their maker, and nothing else on our side.

Expect to be asked for a sentence you'd sign. "Nobody could have read your code" says too much. This one holds: "Your key went only to programs on your approved list, on chips that reported protected mode. Here is the log."

What each level should show:

{{levels}}

## Recap {#recap}

We followed one piece of code, and closed each place that could read it or keep it.

1. The same code read at every pause: hold Mei's context.
2. A host that can read memory: run each copy in a confidential machine.
3. A front door that opens requests: seal them until they're inside the copy, with a pass.
4. A public key from anyone: a report, signed by the chips, checked against Alder's list.
5. A check in the middle of typing: one key an hour, handed only to checked copies.
6. A record we could edit: a public log, signed by outsiders.
7. An approved copy that leaks: no way out but sealed answers, keys and counts.
8. A context with no end: a clock on each trace, and zeros when it runs out.
9. Many small encrypted hand-offs: one block in and one out, each step.
10. Two customers side by side: one to a machine, moved by the hour.
11. A copy that dies: send again from the editors, spread over every copy.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### When the chips themselves are broken {#broken-chip}

Suppose a chip maker's signing key leaks. Or somebody wires a cheap probe between a server's processor and its memory, as researchers have shown on current chips. Then a machine can fake its report, and be given a key it should never have.

{{figure: exposed}}

The log tells us how bad it could be. Each handover names its chips. So we find every handover to a kind of chip the leaked key can sign for, and tell each customer which hours may have been open.

In the first hour, we refuse those chips at the key service and replace every key. If new firmware fixes the flaw, the list then asks for that version or later. If nothing does, those machines never get a key again.

Some things shrink the damage beforehand. A machine gets one customer's key, so a broken one opens only that customer's requests. But it's handed a new key every hour until we find it. The short key only limits a key stolen once: that opens one hour.

The key service also accepts only chips on a logged list of ours, so a probed chip in a garage gets nothing. And our racks stay locked.

### An urgent fix, and a list we don't sign {#urgent-fix}

The fix for a serious bug is a new image that Alder hasn't approved. We can't run it for Alder, since an unapproved image gets no key. A power to push urgent code would be a power to push anything.

So we keep copies on the old image for customers who haven't signed, and move each one as it does. If the old image is dangerous, we tell Ines, and she can withdraw it. Alder then has no suggestions until she approves the new one.

A customer may choose a middle way: approve any image that has sat in the public log for, say, two days with no objection.

The list itself must not go backwards. If we showed the key service last month's list, a withdrawn image would work again. So every list is numbered and logged. Editors and the key service refuse any list older than the newest one in the log.

### Finding a bug we can't look at {#debugging}

One copy crashes three times in an hour. The engineer on call asks for the request that did it, and can't have it.

She has the counts. They say all three requests were near the largest size, and failed while being read.

So she makes up code of that size, and replays it on a debug image. That image can never get a key, so she can look inside it freely. If that fails, she asks Alder for an example they are happy to share.

A leak nobody noticed is harder. So a tester sends every copy made-up requests with random markers inside, then searches every place outside the copies for them.

{{figure: markers}}

A marker found anywhere means code can get out. Finding none only rules out a leak that happens often, on the paths our tests take.

### What timing and sizes still give away {#timing}

A held context answers sooner. So speed itself carries a secret: this copy has seen this code before.

{{figure: colleague}}

If Alder's developers shared contexts, one of them could paste in a guess, and a quick answer would mean a colleague has that code open. So contexts are filed by the developer named in the pass. When two people have the same file open, it's read twice. It costs no room we need: at the planned load a copy serves about {{copy_devs}}, fewer than the {{contexts_per_copy}} it can hold.

Could Omar replay one of Mei's recorded envelopes, and time that? Each envelope holds the time it was sealed and an id. A copy refuses an old one, or one it has seen. Another Alder copy hasn't seen it, but doesn't hold her context either, so its speed tells him little.

Token lengths would give words away too, so answers go out in frames of equal size, padded with empty bytes. The router still sees when Mei types, and which first tokens were slow. We tell Ines so.

### The slow first request in a new file {#slow-first}

When Mei opens a new file, nothing is held, and her request goes to Alder's shortest queue. A small customer with two copies gains less from that. Two more levers cost something. Planning copies less full shortens every queue, and takes more accelerators. Or the editor sends less code on a first request, so that suggestion knows less but comes in time. We'd try that first.

### When the key service goes down {#keys-lost}

The key service runs as several **replicas**, identical machines that stand in for each other. The hour's keys live only in their memory, never on a disk. A new replica gets them from an old one, and each checks the other's report first.

If all the replicas stop, nothing breaks at first. Copies already have the hour's key, and editors have its public half. Both fetch the next hour's key ten minutes early. An outage after that changes nothing until the next hour ends, though no copy can join meanwhile.

If they all restart, the old keys are gone. The service makes new ones, writes them in the log, and checks every copy again. If it goes down before the next key is fetched, and is still down when the hour ends, there are no suggestions. Nothing is exposed.

### Everyone back from a holiday at once {#surge}

Copies are moved by the hour, from what each customer did last week. Last week was a holiday, so we planned low, and now Alder sends twice that, with no contexts held. The router says "busy" to what won't fit, until the waiting machines join and the fleet manager moves more from quiet customers, within a few minutes. Brook sees nothing, unless it loses a copy while the waiting machines are used up.
