## The question {#question}

Thousands of developers want a language model inside their own apps, and don't want to run one. Build the platform they call. It takes prompts and sends each answer back a word at a time. One customer's burst must not slow the others, keys will leak, and the machines are expensive.

{{figure: question}}

We'll follow one app. Imke runs Fernbed, a small app that plans gardens. On Monday at 9:00 Osk asks it what to plant beside his tomatoes. Fernbed's server makes one call to us, and the plan appears on his screen word by word.

That's the good day. Then Imke's key ends up in public code. Haldrake, an archive with millions of court records, sends whole files at once. On the first warm Sunday every app is busy together.

And on one bad morning, Fernbed's server restarts in the middle of an answer, and then the machine writing it fails too. Each break gives us one rule.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Who calls us, and how much? | Programs of outside developers, from one person to large companies. About {{requests_per_day}}, the busiest hour at {{peak_factor}} the average. |
| How long are prompts and answers? | A usual prompt is {{prompt_tokens}} and a usual answer {{answer_tokens}}. A caller may ask for up to {{max_answer}}. |
| What does the model side give us? | One model. A copy of it takes {{acc_per_copy}}. How a copy works inside is a separate design. |
| What waits do people notice? | The first word. Aim for {{ttft_s}}, nine times in ten in the busiest hour, for a usual call. Then {{tpot_ms}} between tokens. |
| What does a developer pay for? | The prompt once, and each answer token made. They check the bill against their own counts. |
| What may each account use? | A limit a minute, set by its tier. The limits we sell add up to far more than we can do, since few use all of theirs at once. |
| Do keys leak? | Every week, in public code or inside an app that anyone can open. The owner pays for what a stranger spends. |
| What must never happen? | A customer seeing another's text, or paying for another's call. |

A few words first. A **token** is a piece of a word, the unit a model reads and writes. An **accelerator** is a chip built for a model's sums, such as a GPU. A **copy** is the model loaded on a few of them, ready to answer. A **key** is a long secret text that a program sends with each call, to say whose call it is.

We need one unit for how much a call uses. A prompt token is one token of work. An answer token counts {{answer_weight}}, because it holds its place on the copy for {{tpot_ms}}. A copy gets through {{copy_rate}}, and we sell a million of them for {{price_work}}.

So a developer can make a key and stop it, send a prompt, and get the answer as it is made. An answer finishes once and is billed once, even when a connection or a machine is lost.

We leave out how a copy shares its memory between answers, signing up and paying, checking what people ask for, and choosing between several models.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{call_work}} in a usual call.** More than half of it is the answer, and we don't know the answer's length when the call arrives.

**{{copies}} of the model.** That covers the busiest hour, with a quarter of each copy kept free. It says how much one customer can take, and what the whole thing costs.

**{{wait_left_ms}} for everything we add.** The first word should come within {{ttft_s}}. The network and the reading of the prompt take the rest.

{{figure: first-second}}

**{{max_answer}} in the longest answer.** A usual answer is far shorter, but any call may turn out this long.

{{all-numbers}}

## Step 1: Answer one call, a token at a time {#one-call}

Osk taps Plan. Fernbed's server has a prompt, and needs an address to send it to. The whole answer takes {{answer_s}} to make, and Osk won't look at a blank screen for that long.

> Think first: The answer takes {{answer_s}} to make. What does Osk see in that time, and over what connection?

Put a **gateway**, a server that faces the internet, in front of the copies of the model. Fernbed's server sends it the prompt and its key. The gateway passes the prompt to a copy with room, and keeps Fernbed's connection open.

The copy makes the answer a token at a time. The gateway sends each token on, as a small event on that same open reply.

{{figure: open-reply}}

These are **server-sent events**: one ordinary web request whose reply arrives in pieces. The last event says why the answer ended and how many tokens were counted.

How many copies do we need? A usual call is {{call_work}}. A copy planned at {{plan_use}} full handles about four of those a second. So the busiest hour needs {{copies}}.

Where does the first second go? After the network, a copy reads Osk's prompt in the part of its time that is free, which takes {{read_ms}}. That leaves {{wait_left_ms}} for everything we add from here on. So each check on this path must take a few milliseconds.

The cost is the open connections. At the peak that is {{open_streams}} at once, over {{gateways}}, two of them spare.

The gateway took Fernbed's key and looked it up in a list. Where is that list, and what if somebody else gets to read it?

## Step 2: Keep a key's hash, never the key {#hashed-key}

A backup of our key list is copied by someone who shouldn't have it. If the list holds the keys themselves, that person can now call as any of {{active_keys}}, Fernbed's included.

> Think first: Somebody copies our whole key list. How do we store keys so that this opens nothing?

Make a key in two parts: a short id that anyone may see, and a long random secret. Show the secret once, when Imke makes the key.

We store the id, the account it belongs to, what the key may call, and a **key hash**. That is a short code worked out from the secret, that can't be turned back into it.

{{figure: two-parts}}

When a call arrives, the gateway looks up the id, hashes the secret it was sent, and compares the two codes. The id is safe in logs and on a screen, so Imke can tell her keys apart. An account can have several keys, so she can bring in a new one before she stops the old.

A key is checked on every call, {{peak_rps}} at the peak. Asking a database each time would add a trip before every first word, and stop everyone when it's down. But all the records together are only {{keys_memory}}. So every gateway keeps the whole list in its own memory, and checks a call without asking anyone.

Passwords are usually stored with a hash that is slow on purpose, because people pick short ones that can be guessed. Our secret is long and random, so a fast hash is enough.

The cost: a lost secret can't be shown again, only replaced. And {{gateways}} now hold a copy of the list, each of which can be out of date.

The list is safe. But Fernbed's own code holds the real key, and a helper has just put that code online.

## Step 3: Tell every gateway when a key stops {#stop-key}

A stranger has used Fernbed's key since 3:00. At 8:00 Imke sees it and presses Stop. Those hours may have cost her {{thief_night}}. The key store marks the key at once, but {{gateways}} still have it in memory as good.

> Think first: Imke presses Stop, and {{gateways}} still have the key in memory. When may we tell her it is over?

Send the change to the gateways, and wait for each to say it has it. Stopping a key for good is called **revocation**.

{{figure: change-out@pressed}}

1. Every change in the key store gets the next number. Imke's is 48,841.
2. It goes out to every gateway at once.
3. A gateway applies it, cuts any answer still being sent for that key, and reports the number back.
4. Imke's page says Stopped when every gateway has reported. That usually takes {{push_s}}.

What if a gateway is cut off and never hears? The key store also says "still at this number" every few seconds. So a gateway can tell a quiet night from a broken line. After {{expire_s}} of silence it stops trusting its list, takes no new calls, and closes the ones it has.

{{figure: change-out}}

Here the last gateway is silent at 48,840. Imke's page says so, and waits. After {{expire_s}} that gateway has shut itself, and the page says Stopped.

But if our key store goes silent for everyone, this rule would close the whole platform. So a silent line makes a gateway ask the others first. If most hear nothing either, they all keep serving on the old list and call a person. Imke's page then says "not confirmed", which is the truth.

| Option | Verdict |
|---|---|
| Each gateway reads the whole list again every {{expire_s}} | Works at a cost: simple, but the stranger gets up to a minute every time, not only when something is broken |
| Each gateway asks every {{push_s}} what changed after its last number | Works at a cost: the same idea, asked for instead of sent, and its question is its report. It asks all day for changes that rarely come |
| Send each change once and forget it | Breaks: a gateway that missed it goes on taking the key, and nobody knows |
| Send, count the reports, and distrust a list that is too old | Our pick |

The cost: a gateway that is cut off turns callers away, though nothing else is wrong with it. And while the key store is silent for everyone, a stopped key goes on working.

Imke has a new key, and Fernbed works again. But how much may an honest key use? At 19:00 Haldrake starts sending whole files.

## Step 4: Limit tokens of work, not calls {#count-work}

Haldrake always sends {{big_calls}}, and tonight is no different. But each prompt is now a whole file of {{file_tokens}}. Together with everyone else, that is {{both_use_pct}} of what the fleet can do. A limit on calls sees nothing unusual.

> Think first: Haldrake sends as many calls as every night, and the fleet can't keep up. What should its limit have counted?

Limit what is scarce, which is the work. One of tonight's calls is {{file_ratio}} the work of a usual one. So count a call's prompt tokens, and count each answer token {{answer_weight}} over.

{{figure: same-calls}}

With short prompts, Haldrake uses {{big_usual_pct}} of the fleet. With whole files it asks for {{big_fleet_pct}}, and the busiest hour leaves only a quarter free.

Now give each account a bucket. It fills at the rate of the account's limit, and holds {{burst_s}} of it. A call takes its work out. If there isn't enough, the call is refused, and told how soon there will be.

This is a **token bucket**, a limit that allows a short burst and still holds over time.

Where does the bucket live? A customer's calls spread over all the gateways, so a bucket in each would give it that many limits. There is one bucket for each account, on a small **counter server** that every gateway asks. Checking and taking are a single step there, so two calls can't both take the last of it.

Haldrake's limit is {{big_limit_min}}. So {{limited_calls}} of its files get in, and the rest hear when to try again. Fernbed notices nothing.

A file that gets in still takes about {{file_read_s}} to read. So the first-word target is for usual prompts, and long ones get a target that grows with them.

The cost is one trip to the counter server on every call, a millisecond or two. And an honest customer hears no in the middle of its work.

We subtract the work when a call arrives. But the answer isn't written yet. How much work is that?

## Step 5: Hold the longest answer, give back the rest {#hold-back}

Haldrake's next job sends short records, as fast as its limit lets it, and asks for a long report on each. Say we take the prompt out of the bucket now, and the answer when it ends. A report can run for {{longest_s}}. By then {{late_calls}} are open, and none of them has been counted.

If they all run that long, they need {{late_fleet_pct}} of the fleet. Only a quarter is free, so everybody's answers slow down.

> Think first: A call arrives, and nobody knows how long its answer will be. What do we take out of the bucket, and when?

Take the most it could be, up front. A call says how many answer tokens it will accept at most. Before it starts, the gateway takes the prompt and that whole answer out of the bucket, and it stops the answer there. When the answer ends, the unused part goes back.

This is **reserve and settle**, as a hotel holds an amount on your card and charges the real bill later.

{{figure: bucket}}

Fernbed never set a maximum, so each of its calls holds {{hold_work}}, enough for the {{max_answer}} the model allows. Osk's plan uses far less, and {{back_work}} go back when it ends.

A bucket can now never be overspent. But look what it does to Fernbed. Its full bucket covers only {{fern_held}} like that. One more gardener at that same moment is refused, and told to try again in {{fern_wait_s}}.

So Imke sets the most at {{careful_answer}}, and {{fern_careful}} fit. Asking for less costs nothing, and lets more calls start together.

| Option | Verdict |
|---|---|
| Take the answer when it ends | Breaks: long answers pile up, and nothing counts them |
| Take each answer token as it is made | Breaks: too many calls start, and then the bucket runs dry with all of them half written |
| Hold a guess, from this customer's usual answers | Works at a cost: more calls fit, but on the day the answers change, the limit is overspent before anyone knows |
| Hold the most it asked for, and give back the rest | Our pick |

Each hold carries its call's id, so giving back twice changes nothing. A hold whose call is lost runs out by itself, a little after the longest answer would have ended.

The cost falls on a developer who asks for far more than they need. Every reply shows what is held and what is left, so they can see why.

Each account is now inside its limit. But we sold limits that add up to more than the fleet: {{big_fill}} like Haldrake, all at their limits, would fill the quarter we keep free.

## Step 6: Choose who waits when the fleet is full {#who-waits}

On the first warm Sunday, every app is busy at once: {{surge_times}} the usual peak. That asks for {{surge_use_pct}} of what the fleet can do. Nobody is over their limit. It is thousands of small apps that rise together.

> Think first: Everyone is inside their limit, and the fleet is full. Who gets the next free place?

In one line, first come first served, Osk waits behind the accounts that send most, until his first word is late.

{{figure: next-place@one-line}}

Put a **scheduler**, a server that hands out places, between the gateways and the copies. A copy has room when it has finished reading its last prompt and can carry one more answer, and it says so.

A call that finds no room waits in a short line of its own account. The next free place goes to the account that is using the smallest part of its own limit right now.

{{figure: next-place}}

Fernbed has a few calls running, far below its limit. Haldrake is at its usual, close to its own. So Osk's call came last and goes next.

How long may a call wait? No longer than {{wait_left_ms}}. A copy that lets a prompt in reads it at once, in {{read_ms}} or less, so a call that waited its full time still makes its first second. After that it would be late anyway.

So the call is refused. It hears "we are full, try again", its hold is given back, and no copy has done any work on it. Turning calls away early to keep the rest quick is called **load shedding**.

On this Sunday about {{refused_pct}} of the work is turned away, mostly from accounts near their limits. The two refusals differ. "Over your limit" says when the bucket will have enough. "We are full" says to try again after a short random wait, so that the retries don't all come back together.

The cost is plain: customers inside their limits are refused, on our busiest day. Selling fewer limits would avoid that, and leave most of the fleet idle on most days.

Osk's calls get their place. Now for the bad morning.

## Step 7: Let the app name each call {#call-name}

Osk's plan is at token 120 when Fernbed's server restarts, and the connection is gone. Two seconds later it's back, and does what any program does: it sends the call again. We start a second answer, and Imke pays for two.

{{figure: second-try@unnamed}}

> Think first: Fernbed's connection broke in the middle of an answer, and it sends the call again. How do we know it is the same one?

The same prompt doesn't prove it. Two gardeners may ask the same thing, and each should get an answer. Only the app knows whether it's trying again.

So let the app give each call a name before the first try, and send the same name with every retry. This is an **idempotency key**: however often you send it, the work is done once.

{{figure: second-try}}

We keep a list of calls. The first try writes plan-7 and its prompt in it, in a single step that works only if the name isn't there yet. A later try finds the name, so it starts nothing and holds nothing. It asks about the call that is already running.

The list keeps a hash of the prompt too. The same name with a different prompt is a mistake in the app, and gets an error.

One gap is left. A gateway may write the name and then die, before any copy starts. Every retry would wait for an answer nobody is writing. So the scheduler watches the list, and starts any call that has had no copy for {{silence_s}}.

A call that is refused gives its name back, so a later try can use it. Other names are kept for a day, longer than most apps keep trying.

The cost: developers must make a name and keep it over a restart, or a retry is a new call. And one shared list is asked on every call.

The second try has found its answer, still being written. But tokens 121 and on went to a connection that is gone. Where are they?

## Step 8: Number each token, and keep it for a while {#kept-stream}

Fernbed has the tokens up to 120. The copy has reached 160. The ones in between were sent to a server that wasn't there, and the gateway that sent them kept nothing.

{{figure: missed-tokens@away}}

> Think first: Fernbed is back, and has the tokens up to 120. Where do the ones it missed come from?

We can't have the model write them again. It picks each word with some chance, so the new plan wouldn't match what Osk has already read.

Keep the answer outside both ends of the connection. The copy no longer sends tokens straight to a gateway. It adds each one to a list kept for this call, with its number in the answer, and the gateway follows that list. The list is the **stream log**.

Fernbed sends no prompt this time, only the name and the last number it has: "plan-7, I have 120". Any gateway can read the log from there. It sends 121 to 160 in one go, then each new token as it is made. Osk sees the plan pause, jump ahead, and carry on.

{{figure: missed-tokens}}

A lost gateway loses nothing either: Fernbed calls another one.

Can we afford a write for every token? At each step a copy sends just one message, with the next token of each of its answers. The whole fleet sends {{log_messages}}, and the texts kept come to {{log_bytes}}. A few servers hold that in memory, each with a second copy on another.

When the reader is gone, the copy keeps writing, since most callers come back. After {{grace_s}} with nobody reading it stops. A usual answer is over before then, so this only saves work on long ones. A caller who wants to stop can say so.

The log and the prompt are deleted {{keep_min}} after the end. A retry after that hears the count, and that the text is gone.

The cost is a millisecond or so for each token, against the {{tpot_ms}} between two. We also hold customers' text for those minutes. And tokens made while nobody was reading are still billed.

The answer survives its reader. At token 200 it loses its writer: the copy dies.

## Step 9: Carry on from the last token on another copy {#second-copy}

With {{copies}}, one fails somewhere every {{failure_hours}} or so. Up to {{cut_answers}} are cut with it. This time plan-7 is among them, at token 200.

{{figure: two-writers@silent}}

> Think first: The copy writing Osk's plan goes silent at token 200. How does the plan get finished, with no token twice?

Let another copy take over from the log.

1. A copy says it is alive with every token, and also while it reads a prompt. After {{silence_s}} of silence, the scheduler starts a second attempt on another copy, ahead of every waiting call.
2. That copy gets the prompt, which was kept with the call's name. It reads the 200 tokens so far from the log.
3. It writes token 201, and carries on.

One danger is left. The first copy may only have been slow. It wakes a moment later and offers its own 201, in other words. Now two copies are writing one answer.

So each attempt has a number. Before the second copy starts, the scheduler writes attempt 2 in the log, in one step. From then on the log takes tokens from attempt 2 only. This number is a **fencing token**: it shuts out a writer that has been replaced.

{{figure: two-writers}}

The first copy's 201 is refused, and that copy stops. A gateway sends only what the log took, so Osk never sees the late one. His screen stands still for about {{pause_s}}, then the plan goes on.

The cost: the prompt and the answer so far are read twice, and we pay for that, not Imke. After three attempts we give up and say so, since the call itself may be what breaks copies. Fernbed keeps what it has, and pays for that.

One answer now has two attempts, on two copies, and each reports what it did. What does Imke owe?

## Step 10: Bill each call from one row {#one-row}

Add up the reports for plan-7, and the bill is wrong. The dead copy never sent its last one. The second copy sent its last one twice. And both copies read the prompt.

{{figure: reports@arriving}}

> Think first: Two copies worked on plan-7, one never reported, and one reported twice. How do we count it once?

Keep one row for each call in a **usage ledger**, the table bills are made from. The row holds the account, the prompt's tokens, the highest answer number so far, and whether the call has ended.

A report says "plan-7 has reached this number", never "add this many". Writing it keeps the higher of the two numbers. So a report that comes twice, late or in the wrong order changes nothing.

{{figure: reports}}

At token 100 the first copy reports 100. It dies at 200, and the scheduler reports 200 from the log. The second copy reports the last number and "ended", twice.

The row says a prompt of {{prompt_tokens}}, an answer of {{answer_tokens}}, ended. That is {{call_work}}, once.

Where does the number come from? From the stream log, which has each token once, whoever wrote it. What was read again is our cost.

Reports travel through a queue, a waiting line kept on disk, so a slow ledger never slows an answer. They hold counts, never text.

The cost is that the ledger is some seconds behind, and so is the page Imke looks at. A call whose last report is lost stays open until a nightly check finds it.

The bill is right. But we have kept calls, holds, tokens and rows under a name an outsider chose. Fernbed isn't the only app that counts its plans.

## Step 11: File everything under the account {#whose-call}

Bramhurst, a landscaper's app, also counts its plans. Its own plan-7 was lost on the way to us. So it comes back and says "plan-7, I have nothing yet". The name is in the list, and Bramhurst is sent Osk's garden.

{{figure: labels@as-sent}}

Had it sent its prompt again, the hash would have caught it. But coming back sends no prompt, so nothing notices.

> Think first: Another customer has a plan-7 too, and asks to carry on with it. What does it get?

Put the account in front of every name. The gateway takes the account from the key it has just checked, never from anything the caller wrote.

Then everything we keep is found by both: the call in the list, its hold, its stream log, its row in the ledger. A copy may also keep the opening of a prompt it has read, to read the next one faster. That is kept under the account too.

{{figure: labels}}

No lookup exists that takes a name alone, so a forgotten check can't open one. Keeping each customer's data from every other is called **tenant isolation**. Bramhurst now asks for "Bramhurst, plan-7". There is no such call, so it sends its prompt again and gets its own plan.

How would we show that this holds? Two test accounts of our own run all day.

1. One makes a call with a secret marker in it.
2. The other asks for that call by its exact name, at each gateway, in every way a caller can. It must hear "no such call".
3. It also sends the first one's prompt. A quicker first word, or a count of tokens found, would mean that a kept opening crossed over.

Anything else calls a person, and shuts that way in.

The tests find a door open to everyone, not a fault that strikes one lookup in millions. There's another cost too. Text is gone after {{keep_min}}, so a customer who asks about yesterday's odd answer has to bring it.

The platform now keeps its promises. Does the price of a call cover what it runs on?

## Step 12: Sell the quiet hours for less {#quiet-hours}

With every copy full all day, a million tokens of work would cost us {{cost_full}} in accelerators. But the fleet is sized for the busiest hour, and over the whole day it is {{avg_use_pct}} busy. So it really costs {{cost_real}}.

{{figure: one-day@live}}

> Think first: The fleet is sized for the busiest hour, and over a day it is {{avg_use_pct}} busy. How do we make a call cheaper?

Growing doesn't help: twice the calls need twice the copies, with the same quiet nights. Running fuller at the peak doesn't either, since the quarter we keep free is what reads Osk's prompt in time.

So fill the hours we already pay for. Offer a second way to call: hand in a pile of work, and get it back within a day, for {{batch_price}} a million. That's half the usual price. These cheaper calls that may wait are a **batch tier**.

{{figure: one-day}}

These calls wait in a line of their own. The scheduler gives them a place only while the fleet is below its planned load, and none while a live call waits. So they run at night, and stop starting as the morning rises. They use the same names, holds and rows as every other call.

Haldrake's old records can wait until tomorrow. They move into the night, and Haldrake pays half. If such work filled the day up to the planned load, a million tokens of work would cost {{cost_filled}}. That is the best case: it takes as much waiting work as all the live work together.

| Option | Verdict |
|---|---|
| Set the price from what a full copy costs | Breaks: it loses money every day, since the fleet is never full all day |
| Give machines back at night | Works at a cost: good for what we rent by the hour, but a year's rent is cheapest and surest |
| Sell the quiet hours to work that can wait | Our pick |

The cost: it works only as far as customers have such work. And on a day when the quiet hours don't come, a pile may be late. So we stop taking piles we can't finish.

This is the final design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

First, Osk's question on a good day.

{{figure: flow-plan}}

And the same kind of call on the bad morning.

{{figure: flow-bad}}

## In the interview {#interview}

Trace one call that works in the first ten minutes, then break it. Say what fails, give the rule, and move on. Here's one way to use 50 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: who calls, the limits, what must never happen |
| 10 | Steps 1 to 3: one streamed call, keys kept as hashes, stopping a key. Step 2 needs only a minute |
| 14 | Steps 4 to 6: limits in work, holding the longest answer, who waits |
| 14 | Steps 7 to 10: names, the kept stream, a second attempt, one row |
| 6 | Steps 11 and 12: whose call it is, and what it costs |

Settle the unit of work early. Limits, the fleet and the price are all counted in it.

Expect pushes on a customer who must never be refused, and on an app that always asks for the longest answer. Others are a quicker first word, and a counter server that stops. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We traced one call that works, then broke it at each place in turn.

1. A long answer and a blank screen: keep one reply open, and send each token as it is made.
2. A copied key list: keep hashes, in every gateway's memory.
3. A stolen key: number each change, wait for every report, and distrust an old list.
4. The same calls with far more work: a bucket for each account, counted in tokens of work.
5. An answer of unknown length: hold the longest, give back the rest.
6. A full fleet: the next place goes to the account using least of its limit, and the rest hear no early.
7. A call sent twice: the app names it, and the name starts one answer.
8. A lost reader: number the tokens, and keep them outside the connection.
9. A lost writer: another copy carries on, and the old attempt is shut out.
10. Reports missing and doubled: one row, which keeps the highest number.
11. Two apps, one name: the account in front of everything.
12. Idle nights: sell them to work that can wait.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These are the pushes that come after the core.

### Notice a stolen key before its owner does {#stolen-key}

Imke found the stranger after five hours. At Fernbed's limit a stranger can spend up to {{thief_hour}} an hour, so sooner is better.

{{figure: odd-night}}

Compare each key with its own past: new networks, new hours, far more work than usual. When several change at once, hold it to its usual rate and tell the owner. Don't stop it on a guess. A launch in a new country looks just as odd, and we would break our customer's own app.

Two habits limit the harm. An owner sets a spending cap, and calls stop when it is reached. And a key never goes inside a phone app, where anyone can read it. The developer's server gives the app a short-lived key instead, one that lasts minutes.

### The customer who must never hear we are full {#promised-room}

A hospital's app can't be told to try again on a warm Sunday. So sell it a rate of work that is held back for it, and paid for whether it is used or not.

All the promised rates together, plus spare copies for lost machines, are taken out of what everyone else shares. Room that a customer isn't using is lent to calls from the batch tier, since they can stop starting at once. When the owner comes back, the next free places are its own.

Work above the promised rate goes the usual way, at the usual price and with the usual refusals. A promise is cheaper only for steady use. A customer busy for one hour a day pays for all the others.

### A quicker first word {#first-word}

Three things shorten the first second. A gateway near the caller shortens each trip, and a connection kept open between calls saves the greeting at the start of each one.

The largest is the reading. Many calls from one account open with the same instructions. A copy keeps what it worked out for that opening, and the next call that starts the same way skips it. The scheduler prefers a copy that has it, and we charge less for those tokens.

It is kept for that account only, as step 11 says. Less reading also frees work, so the fleet can shrink.

### The app that always asks for the longest answer {#always-longest}

Suppose a top-tier app keeps five hundred calls running, and each asks for the longest answer. What does it see?

At first, refusals: each call holds far more than it will use, so the bucket empties before all five hundred have started. But every hold comes back when its answer ends, after about {{answer_s}}. The bucket keeps filling too. After about half a minute all five hundred are running, and calls then start as fast as others end.

So over an hour it gets the same work done, and loses only how many can start together. A small account never gets there, because its limit is far below five hundred calls. Nobody else is touched either way, since the holds sit in that app's own bucket. A maximum near its usual answer fixes it.

### When the counters, the log or the changes stop {#lost-parts}

**The counter server.** It has a standby, a second server that takes over in seconds. Until then each gateway allows each account a small part of its limit. An account may go somewhat over or under for that time, and the fleet's free quarter takes it.

**A log server.** Each has a second copy on another server. If both are lost, their answers end with an error. The app keeps what it has, and is billed to the highest number reported. We would rather lose those than send tokens nobody has kept.

**The key changes.** When they stop for everyone, most gateways say they have heard nothing. So all serve on the old list, and a person is called. A gateway that is alone in its silence copies what it missed from a neighbour. If it can reach no neighbour, it shuts.

### Prove yesterday's bill {#nightly-check}

Every night, before a day is closed, compare two lists that were made apart. Every call that got a hold must have one ended row in the ledger, and every row must have such a call.

A call with no end is closed from the last number the log's servers reported. A row with no call is never billed, and a person looks at it. Then add up the day's rows, and compare them with the work the copies say they did. The difference should be only what we read again after lost copies.

If the queue sends an hour of reports again, nothing changes, since a row only keeps the higher number. A closed day is never edited. A correction is a new line, with its reason, that the customer can see.

### What to charge for a prompt and for an answer {#call-price}

One price for a token of work gives two prices on the page. A prompt token costs one, and an answer token {{answer_weight}} that, since it holds its place on a copy for longer.

{{figure: cost-bars}}

A million tokens of work costs {{cost_real}} in accelerators and sells for {{price_work}}. What's left pays for the gateways, the people, the lost copies and the tests. Filling the quiet hours widens that, even at half the price.

Very long prompts are the exception. Each new token looks back at all the earlier ones, so a token in a whole file costs more than a token in a short question. Many platforms charge a higher rate above some length.

### Changing the model under thousands of apps {#new-version}

A better version of the model answers differently, and an app tuned to the old one may break. So an app names an exact version and keeps it. A plain name with no version may move to the newest, and its page says so.

The new version starts on new copies, beside the old. As calls move over, copies move too. A call never changes version between attempts, because the second copy must carry on in the first one's words.

An old version costs copies that are hardly used. So it gets an end date, months ahead, and we tell the accounts whose keys still call it.
