## The question {#question}

Product teams want a platform for feature flags and experiments. A feature flag is a named switch in the code: at each request, the app asks it which version this user gets. An experiment shows two versions to two groups of users, and compares what each group does.

The platform turns a feature on for chosen users, brings each change to every running app within seconds, and switches a broken feature off at once. Each user sees one version every time. When an experiment ends, the platform says whether its result can be trusted.

{{figure: question}}

Here's our running example. Larkspur is an online shop. Its checkout team has built a new checkout page. The page sits behind a flag called new-checkout.

The flag has two versions, called variants: old and new.

We'll follow it from staff to a tenth of shoppers, through a bad night, then into an experiment against the old page, judged on purchases. Three people come with it. Noor is a shopper in Portugal. Ines is the engineer on call, who answers alerts that night, and Theo is on her team.

Here's one problem to keep in mind. The experiment's plan says half and half of those in it. On day two, old has {{day_two_old}} and new has {{day_two_new}}.

The gap is only {{srm_gap_share}}. Each group has {{day_two_buyers}}, so new shows a higher share buying: {{new_share_seen}}, against old's {{base_conv}}.

Should the team ship new? Step 9 answers it.

{{figure: day-two@counts}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How often are flags checked, and on how many machines? | {{peak_requests}} at peak, on about {{instances}}. A request checks about {{flags_per_request}}. |
| How fast must a change arrive, and a switch-off? | A normal change within five seconds. A switch-off should feel instant: under a second for apps that are connected. |
| What do teams choose users by? | Lists of users such as staff, things the app knows such as country or plan, and a share of users. No free-form queries. |
| What if the platform is down? | The product keeps working and keeps showing users what they saw. Nobody gets paged for it. |
| Who may change a flag? | The owning team. Showing a feature to more users needs a second person. The engineer on call may switch a feature off alone. Every change is recorded. |
| Must a user always see the same version? | Yes, on every machine, for as long as an experiment runs. |
| Does the platform choose what an experiment is judged on? | No, the team does. The platform counts it and says whether the result can be trusted. |
| Servers only, or phones and browsers too? | Servers first. |

An app instance is one running copy of an app's program, on its own server. The product has {{daily_users}}, each in several experiments at once.

So we're building two halves. The flag half lets teams choose who sees what, and gets each change into every running app fast. The experiment half records who saw which version and what they did, and says whether a result holds.

We're not building sign-in, billing, or a free-form language for choosing users. Phones and browsers come back in Go deeper.

## Step 1: Turn a feature on for chosen users {#staff-only}

The checkout team wants the new page on for staff, and for shoppers in Portugal and Ireland. Everyone else keeps the old page.

A setting in a config file won't do. A change to it needs a deploy, and a setting is one value for everyone, not one per user.

> Think first: What's the simplest way to show the new checkout to staff and to shoppers in two countries?

Keep each flag in a table, the flag store, with a list of rules in order. A **targeting rule** is a condition on the user, and the value it serves when the condition matches. Rule one: the user is on the staff list, so new. Rule two: the user is in Portugal or Ireland, so new.

The first rule that matches decides. If none matches, the flag serves its safe value: the old page, what users got before the flag existed.

```sql
-- the new-checkout flag's rules, tried in this order
SELECT position, condition, serve FROM rules
WHERE flag = 'new-checkout' ORDER BY position;
```

A flag service answers one question: which value does this flag give this user? The app asks it at each check, sending what it knows, such as the user's id and country.

{{figure: flag-rules}}

Noor isn't staff, but she's in Portugal, so rule two gives her new. {{fig:flag-rules}} walks her down the list. Order matters once rules disagree. A rule that keeps one country on old must come before a rule that turns new on for everyone.

Teams change rules through a flag API, a small service in front of the store. It checks that the editor's team owns the flag. It holds any edit that shows the feature to more users until a second person approves. And it records every change: who, when, and who approved.

That's fine for one app. The cost is that every flag check is now a call over the network. So how often does the product check a flag?

## Step 2: Check flags without leaving the app {#every-check}

Count the checks. A request checks about {{flags_per_request}}: which checkout, which search, which banner. The shop serves {{peak_requests}} at peak.

So the flag service would answer {{evaluations}}, from inside every request.

{{figure: rates@every-check}}

It could be built, but every product would wait on a round trip, a message there and its answer back, at every check. And when the flag service failed, every product would fail with it.

> Think first: The product checks {{evaluations}}. Where should a check happen?

| Option | Verdict |
|---|---|
| A faster flag service, with a cache in front | Breaks: a cache is a fast copy of answers, but it still sits across the network. Every check waits, and its outage is every product's |
| One call per request for all its flags | Breaks: still {{peak_requests}} calls, and the same outage reaches every product |
| A copy of the rules in every app | Our pick |

So give each app its own copy. A flag library is code that ships inside every app's program. It holds the rules in memory, and works out each value itself. Working out a flag's value inside the app, with no network call, is **local evaluation**.

The rules one app instance uses come to {{instance_bytes}}, nothing next to a program's memory. Every {{poll_s}}, the library asks the store for anything new. The flag service is gone: libraries read the store directly.

The library also writes its copy to disk. An app that restarts while the platform is away starts from that copy. With nothing on disk, each check serves its flag's safe value.

{{figure: restart}}

We pay twice. There's a library for every language the apps use, and all must give the same answers. And a change takes up to {{poll_s}} to arrive.

Rules on staff and country work from memory. The team's next ask is harder: a tenth of shoppers, picked alike on every machine, with nobody to ask.

## Step 3: Show a feature to a tenth of users {#a-tenth}

The team wants a rollout: the new page for a growing share of shoppers in Portugal and Ireland. First a tenth, then a quarter. One evening, Noor opens checkout twice, and two different machines answer.

> Think first: The library can't ask anyone. How do two machines pick the same tenth of shoppers?

{{figure: noor-twice}}

A random draw at each check, one time in ten, gives Noor new on one machine and old on the next. Turning new on for a tenth of the machines does the same, since her two requests land on two machines. A table of who is in would put a lookup in every check: the flag service again, under another name.

So work the answer out from Noor herself. A hash is a function that turns any text into a number that looks random, and gives the same number for the same text. Hash the user's id, and keep the remainder after dividing by {{buckets}}. That remainder is the user's bucket.

We use SHA-256, a standard hash, and read its first eight bytes as a number. Noor's id, u2300, lands in bucket 780, on any machine, in any library. Placing users this way is **bucketing**: hashing each id into one of a fixed set of buckets, so every machine places them alike.

The tenth replaces rule two. Staff get new; shoppers in Portugal and Ireland whose bucket is below 1,000 get new; everyone else gets old.

Noor's 780 gives her new on both machines, with nothing stored and nothing asked.

{{figure: widen}}

Widening to a quarter takes more buckets from the same end, up to 2,500. Everyone already in stays in. Omar, a shopper in Ireland with id u1160, lands at 1527: out at a tenth, in at a quarter.

The price is exactness. Every library must hash alike, in every language, so each one's tests run a shared list of ids and the bucket each must get.

One thing is left open. Every rollout that hashes the id alone puts the same users first in line, every time. That matters once teams start comparing versions.

## Step 4: Keep experiments from sharing the same users {#two-experiments}

Once the rollout is safe, the team wants proof that new sells more. So it plans an experiment that pits new against old, judged on purchases. Old gets the first {{exp_buckets}}, and new the next {{exp_buckets}}. The search team plans an experiment on the same buckets, called new-search.

> Think first: Checkout and search both run an experiment on the same buckets. Who ends up in both new groups?

With the id hashed alone, a shopper has one bucket for both. Noor is at 780: old checkout and old search. Omar is at 1527: new checkout and new search, like every shopper in new checkout. So each team's result is partly the other team's change.

{{figure: two-experiments@id-alone}}

| Option | Verdict |
|---|---|
| Give each experiment buckets of its own | Works at a cost: only {{exp_slots}} experiments the size of checkout's fit, and dozens run at once |
| Hash a different random string into each experiment | Our pick |

A **salt** is a random string each experiment gets when it starts. The bucket comes from the salt and the id together, so each experiment places users on its own. A shopper's group in one says nothing about her group in another.

With salts, Noor's checkout bucket is 1967, so new, and her search bucket is 672, so old. Omar lands in old checkout, and in neither search range. We show the salts as the words checkout and search so they read easily. A real salt is random.

{{figure: two-experiments@salted}}

The same holds for rollouts. So every flag gets a salt of its own when it's created, rollouts too, and keeps it while it widens. Widening still moves nobody out, and two rollouts don't reach the same users first.

An experiment is a plan saved before it starts: its salt, each variant's fixed range of buckets, and the one metric it's judged on. Users outside both ranges get the safe value, and aren't in it.

Ranges can't move while it runs. Say that a week in, the team stretches new's range into old's buckets. Shoppers who saw a week of old switch to new, and both groups now hold people who saw both pages.

{{figure: range-move}}

To change the split, the team stops the experiment and starts a new one, with a new salt. So a split is fixed for the whole run.

There's an older gap still open. A change takes up to {{poll_s}} to reach every app, and the question asked for seconds.

## Step 5: Bring every change to every app in seconds {#in-seconds}

That gap matters now. A normal change must land in five seconds, and a switch-off in under one. Libraries that ask every {{poll_s}} meet neither.

> Think first: Apps ask every {{poll_s}}. How does a change reach them within seconds?

So push instead of asking. A stream service keeps one connection open to every library, and sends each change down it as it's saved. Holding a connection open and sending each change as it happens is **streaming**.

| Option | Verdict |
|---|---|
| Ask every second, or faster | Works at a cost: {{poll_reads}}, nearly all empty, and still not sure of under a second |
| Send every app its whole set on each change | Breaks: {{full_push}} per change. A stream node takes {{full_node_s}} to send its share, far past five seconds |
| Send only the flags that changed | Our pick |

The stream service runs on servers we call stream nodes. One node holds {{streams_per_node}} comfortably.

So {{instances}} need {{dist_nodes}}, one of them spare.

Every edit is saved as a new numbered revision, a version of the flags that's never changed afterward. The stream sends only the flag that changed, with its revision number. At worst, for a flag every service uses, that's {{delta_push}} across the fleet.

The library builds a whole new set and swaps it in at once. A check sees one revision or the next, never a mix of the two.

{{figure: publish}}

A library that reconnects says which revision it holds, and gets only what it missed. A new instance asks a stream node for a snapshot, its service's whole set at one revision, then gets every change after it.

{{figure: change-timeline}}

{{fig:change-timeline}} shows one change reaching the apps both ways. Asking, the last app waits up to {{poll_s}}. Pushed, every live app has it in a fraction of a second.

We now keep every one of those connections alive. And a switch-off is still an ordinary edit, made in a hurry while others work on the same flag.

## Step 6: Switch a broken feature off now {#off-now}

Back to the rollout at a tenth, before any experiment. At the evening peak, the new checkout starts failing payments. Ines must turn it off everywhere, now. Theo has the flag open in an edit made from revision 41, which still has new on.

> Think first: The new checkout is failing payments right now. What could stop Ines turning it off everywhere?

As an ordinary edit, Ines must load the flag and strip its rules under pressure. The rules are then lost, and must be rebuilt after the fix. Worse, Theo saves his edit from 41, and new is quietly back on.

| Option | Verdict |
|---|---|
| An ordinary edit | Breaks: the rules are stripped and lost, and Theo's older edit can undo it |
| A switch-off call, saved on top of the newest revision | Our pick |

So a switch-off is a call of its own, one press. It needs no loaded revision, serves the safe value ahead of every rule, and leaves the rules as they are. That's a **kill switch**: a call that turns a feature off everywhere at once.

It needs no second person, because it returns users to the page they had before. Turning the flag back on is an ordinary edit, so that waits for a second person.

The store saves the switch-off on top of whatever revision is newest, as revision 42. What stops Theo is a check on every edit. Each edit names the revision it was made from. The store checks that it's still the newest and saves, in one transaction: a step that happens whole or not at all.

{{figure: stale-edit}}

Theo saves his edit, made from 41. The store sees 41 isn't the newest, and refuses it. Theo reloads, sees new is off, and edits from 42.

Reading the newest revision and then saving, as two steps, wouldn't do. Another save can land between them.

Live streams carry the switch-off like any change. The store saves it and the nodes see it in {{commit_s}}. A node then sends it down all its connections in {{fanout_s}}.

So a live app has it within {{kill_live_s}}.

{{figure: off-timeline@off-now}}

In return, people reload more often, since every edit made from an older revision is refused. And all of this assumes the connection is alive. A connection can die without anyone noticing.

## Step 7: Reach an app whose connection has died {#lost-stream}

One machine's connection to its stream node was dropped by the network, without a word. No error came, so the library thinks all is well. Ines's switch-off never reaches it, and it keeps serving the broken page.

> Think first: One app's connection died silently. How does it learn of Ines's switch-off?

Waiting won't do: a connection dropped this way can look open for minutes. So the library needs a way to notice, and the switch-off needs a second way in.

Every {{heartbeat_s}}, each stream node sends every library a **heartbeat**: a tiny message saying the connection is alive, with the newest revision number. A library that hears nothing for {{stale_after_s}} treats its connection as dead, and reconnects.

A node can also be alive but behind, if its own feed from the store stalls. So the store tells each node its newest revision on the same beat. A node sends heartbeats only while the store confirms it's current, so a stalled node goes quiet too.

While it reconnects, the library reads a switch-off list every {{heartbeat_s}}. It's a small signed file in object storage, a plain store for files, apart from the stream. It holds only flags that are off now, each with its revision.

{{figure: quiet-stream}}

| Option | Verdict |
|---|---|
| Wait for the connection to be noticed as broken | Breaks: a silently dropped connection can look open for minutes |
| Every app reads the list each second, always | Works at a cost: {{poll_reads}} of one small cached file is cheap, and it also catches a stalled node |
| A heartbeat, and the list only when it goes quiet | Our pick |

Reading always is a fair choice. We pick heartbeats because a library needs them anyway, to notice a dead stream for ordinary changes. They save the reads; the price is the silence a dead connection waits out first.

The API answers Ines only once the store and the list both hold her switch-off. If the list write fails, she sees "saved, list pending" while the API retries. The API writes the list with a conditional write, which succeeds only if the file hasn't changed since it was read. So two switch-offs can't overwrite each other's entry.

A library keeps switch-offs it learns this way in a small set, checked before any rule and saved to disk with the rules. It drops an entry once it applies a later revision with the flag on.

A library that starts reads the list before serving, since its disk copy may be older than a switch-off. It ignores entries older than the revision it holds.

{{figure: off-timeline@lost-stream}}

So a silent app hears within {{kill_dead_s}}. That's {{stale_after_s}} to notice, then one read.

A cache may serve an old copy of the list for up to {{heartbeat_s}}, and that's counted in.

If an app can reach neither stream nor list, its flags keep their last rules, so users see what they saw. A few dangerous flags are marked off when stale: after {{stale_off_s}} of silence, they serve their safe value.

Flags are safe now. But the experiment has no result, since nothing yet records who saw which page.

## Step 8: Record who saw which version {#who-saw-what}

The bug is fixed, and the experiment starts. To compare old and new, the platform must know who was shown which. Logging every experiment check would be {{raw_exposures}}, nearly all the same shopper seen again: {{raw_exposure_day}} a day.

> Think first: Every result is built on who saw which version. How do we record that without slowing a single request?

Log an **exposure**, the record that one user was shown one variant, only when an experiment chose the value. By default the library notes it at the check.

A page that checks early may ask to note it later, when the page calls "shown". Checkout does, since it checks the flag when the cart loads, before a shopper may reach checkout.

| Option | Verdict |
|---|---|
| Write each exposure before answering the request | Breaks: every request waits on the event pipeline, and fails with it |
| Send every check, later | Works at a cost: {{raw_exposure_day}} a day, nearly all repeats |
| Buffer, drop repeats, send in batches | Our pick |

The library puts each exposure in a bounded buffer in memory, and returns at once. Every few seconds it sends a batch to an event collector. That's a service that appends each batch to a log, a list of events that only grows.

{{figure: buffer}}

Once the collector acknowledges a batch, the library remembers each user and experiment in it for the hour, and drops repeats. Each event carries an id the library made, so a batch sent twice is counted once.

{{figure: rates@kept}}

So the collector takes {{exposure_peak}} at peak: one for each user and experiment, per app instance, per hour. {{fig:rates}} sets that beside the {{raw_exposures}} we avoided.

Purchases don't ride this buffer, since a dropped purchase would change the result. A daily job reads them from the shop's order records, where they're kept anyway. It joins them to exposures by user, and counts a purchase made after the user's first exposure.

{{figure: join}}

When the collector is down, the buffer fills. It drops the oldest events, and counts what it dropped. Shoppers see nothing different, and the result says how much is missing.

An app that crashes loses its buffer and its count, and nobody can report that loss. The check in the next step is the backstop.

Now the results page can count each group. Remember the problem from the start: on day two, the groups were a little uneven.

## Step 9: Check the groups before the result {#uneven-groups}

The plan says half and half, so each variant should have {{day_two_planned}} by the end of day two. Old has {{day_two_old}}, and new has {{day_two_new}}.

Both have {{day_two_buyers}}. So old reads {{base_conv}} buying, and new reads {{new_share_seen}}.

> Think first: The plan said half and half, and new has {{srm_gap_share}} fewer shoppers than old. Do we read the result?

{{figure: day-two@chance}}

Is a gap this small just chance? A chi-square test answers that. It compares the counts with the split the plan expected, and gives a score: here, {{srm_chi}}. Chance gives a score that high in about one experiment in {{srm_odds}}.

Group sizes that don't fit the plan's split are a **sample ratio mismatch**, a sign that users are counted wrongly. So the results page runs this check before any result. When chance would give the gap less than once in {{srm_hold}} experiments, it holds every result until the cause is found.

Here, the cause is where checkout called "shown". Old called it when its page started. New called it only once its page was built, and for some baskets the build failed. Those {{failed_builds}} shoppers left uncounted, and none of them bought.

{{figure: day-two@cause}}

Put them back, and new reads {{base_conv}} too. New's higher share came from the missing shoppers, not from the page. Scaling new up to match old can't repair that, since the missing shoppers aren't a random share.

The fix has two parts. "Shown" is called at one point both variants reach the same way, before they differ: the top of checkout. And the team fixes the build bug.

Noting everyone at the check instead would count shoppers who never reached checkout. That waters down the result, so a later "shown" stays allowed, at a point both variants share.

A held result means a team waits. The experiment starts again with a new salt, so the shoppers who met the broken page aren't all put in new again. Once the sizes fit, when may the team read the result?

## Step 10: Decide in advance when to read the result {#too-early}

The restarted experiment is on day two. The sizes fit, new is ahead, and the usual test calls it significant: a gap chance gives less than one time in twenty.

But the team looks every morning, and would ship at the first win. Checked that way for a week, a test calls a winner in {{peek_false}} of experiments that change nothing. We found that by simulating many experiments with no real change.

> Think first: Day two, the sizes fit, and new is ahead with a significant test. Ship it?

{{figure: daily-looks}}

Each look is another chance for luck to cross the line, and stopping at the first crossing keeps the lucky runs. Checking a result again and again, and stopping at the first win, is **peeking**.

| Option | Verdict |
|---|---|
| Look daily and ship at the first win | Breaks: it calls winners in {{peek_false}} of experiments that change nothing |
| Run one more week, since it nearly won | Breaks: that's looking until it wins, by another name |
| One look, at a length fixed in advance | Our pick |

So the metric and the length are fixed before the experiment starts. The length comes from the smallest change worth finding. Today {{base_conv}} of checkout visitors buy, and the team wants to find a rise of {{min_lift}}.

That needs {{needed_per_variant}} per variant, and Go deeper shows where that comes from.

About {{per_variant_day}} new shoppers join each variant a day. So the experiment needs at least {{days_needed}}.

{{figure: intake}}

The team rounds up to a full week, so every weekday is in it, plus a day for late purchases. The page shows the numbers daily, but no verdict before the end. At the end it gives an interval for the difference, a range the true change likely lies in, not a bare winner.

So teams wait the full week, even when day two looks good. And a change that hurts users runs the whole week too. Waiting is cheap for a win. It isn't for harm.

## Step 11: Stop a change that hurts users early {#harm}

Harm needs no experiment to happen. In the middle of the night, the search team rolls fast-search out to a quarter of shoppers, and their search errors double. A rollout has no exposures and no planned end, and nobody is looking.

> Think first: A rollout doubles errors in the middle of the night, with no planned end and nobody watching. How does the platform notice, and what does it do?

So name the measures a change must not make worse, such as errors, refunds and latency: how long a request takes. Each is a **guardrail metric**.

The app tells the library each guarded request's outcome and time. For each guarded flag and each value it served, the library keeps counts and a latency histogram: requests counted by how long they took. It sends them with its batches. Refunds come days later, so they join in the daily job.

{{figure: harm-stop}}

| Option | Verdict |
|---|---|
| Wait for the planned end | Breaks: a rollout has none, and an experiment would hurt users for a week |
| Alarm the moment any guardrail looks worse | Breaks: across every guardrail, every minute, in dozens of changes, something looks worse by chance every day |
| Check guardrails every minute, and stop only on lasting harm | Our pick |

A minute job compares the flag on against off, every minute. It uses a test built to be checked often. Its bar is much stricter, set so it stays valid however often anyone looks.

A harm that holds for {{harm_min}} stops the change. A severe one switches the flag off through the same call Ines used. The rest page the flag's owner. Any guardrail clearly worse also blocks a ship verdict at an experiment's end.

Harm may stop a change early, when a win may not, because the two mistakes cost differently. A false stop delays a launch by a day. A missed harm hurts users all week.

This comes at a cost. Each change's budget for false alarms is split across its guardrails, so a small harm takes longer to catch. And only severe guardrails act alone, because a wrong switch-off costs a launch day.

## The final design {#final}

Here's the whole platform.

{{figure: map}}

Three flows run through it. The first is Noor opening checkout during the experiment, on a normal evening.

{{figure: flow-check}}

1. Noor's request reaches an app. Its library checks new-checkout from memory.
2. It looks in the switched-off set first. The flag isn't there.
3. It tries the rules in order. The experiment's rule matches.
4. It hashes the experiment's salt with Noor's id, and her bucket is in new's range.
5. It notes one exposure in its buffer, unless the collector took one for Noor this hour, and answers new.
6. Every few seconds, the buffer goes to the collector in a batch.
7. Noor buys. Her order is saved in the shop's order records, as always.

The second is Ines switching the new checkout off.

{{figure: flow-off}}

1. Ines presses switch off. No second person is needed.
2. The store saves it on top of the newest revision.
3. The API writes it to the switch-off list, then answers Ines.
4. The stream nodes see the new revision.
5. They send it down every live connection, and each library adds it to its switched-off set.
6. A library whose connection went quiet reads the list, and serves old too.

The third is the experiment's result.

{{figure: flow-result}}

1. Every minute, the minute job compares the guardrails on new and old.
2. Each day, the daily job joins the shop's orders to exposures by user.
3. It checks the group sizes against the plan, and holds every result if they don't fit.
4. It writes each group's counts to the results.
5. At the planned end, the page shows the difference in purchases, with its interval.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push. That's a check that never leaves the app, one variant per user everywhere, a switch-off that reaches every app, and counting you can trust. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: checks a second, how fast a change and a switch-off must land, who may change a flag |
| 10 | Steps 1 to 4: rules, the check in the app, buckets, a salt per experiment |
| 12 | Steps 5 to 7: pushed changes, the switch-off, a connection that died |
| 13 | Steps 8 to 11: who saw what, group sizes, when to read, harm |
| 5 | One push from Go deeper |

Don't open with arithmetic. Give the checks a second from the scope, then do each sum where it decides something. Here, that's the checks a second, the cost of pushing whole sets, the exposures to keep, and the users an experiment needs.

Expect a push on one of these. Each is answered under Go deeper.

- Two checkout changes clash on one page. Can both run at once?
- A stream node dies at the peak. What do its libraries do?
- The event collector is down for twenty minutes. What does the result say?
- A rule needs the country, and the app doesn't know it. What's served?

What each level should show:

{{levels}}

## Recap {#recap}

We started from a table of rules and one service the app asked, and met one requirement at a time.

1. Chosen users: rules in order, a safe value, and an API that checks the owner and records every change.
2. {{evaluations}}: every check works from rules in the app's own memory.
3. A tenth, alike on every machine: hash the id into buckets.
4. Experiments that don't share users: a salt for every flag and experiment, and ranges fixed for the run.
5. Seconds, not every {{poll_s}}: stream only the flags that changed, as numbered revisions.
6. A switch-off now: its own call, saved on the newest revision, with stale edits refused.
7. A connection that died: heartbeats, and a switch-off list read when they stop.
8. Who saw what: exposures buffered, deduplicated and batched, with orders joined later.
9. Trust the counts: test the group sizes against the plan before any result.
10. Trust the timing: fix the metric and the length in advance, and look once.
11. Harm: guardrails checked every minute with a stricter test, and a switch-off for severe harm.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Two experiments on one page {#layers}

Say the checkout team wants a second experiment, one-tap-pay, on the same page. With separate salts, a shopper can be in both new variants at once. If the two changes clash on screen, some shoppers see a broken page, and neither result is clean.

So the two share a **layer**: one salt, one set of buckets, and ranges that don't overlap. A shopper in new-checkout's ranges is never in one-tap-pay's. Experiments that can't clash stay in separate layers, and overlap freely.

{{figure: layer}}

The cost is traffic. Each experiment in a layer gets only its share of the buckets, so each runs longer. When the team truly wants to know how the two changes combine, it runs one experiment with all four combinations instead.

### One user, one variant, everywhere {#same-variant}

The **assignment unit** is what's kept in one variant. A user id keeps a shopper in one variant on every device, once she's signed in. Before sign-in, a device id is all there is, so a shopper on two devices may see both.

Checkout uses the user id, since buying needs sign-in.

The hash must match exactly in every language: the same text, the same byte order, the same remainder. The shared test list of ids and buckets catches a library that drifts. Teams also run checks with two identical variants. Any difference those show is a counting bug.

### Two services see a change mid-request {#one-request}

A checkout request crosses two services: the page, then the payment service. If new-checkout changes between the two checks, the page may show new while payment acts as if old.

So the first service works the value out once, and passes it along with the request. The second service reads the value it was given, instead of checking again.

### A stream node dies, or an app is cut off {#stream-fails}

When a stream node dies at the peak, its libraries stop hearing heartbeats. After {{stale_after_s}}, each reads the switch-off list, then reconnects to another node.

{{figure: node-dies}}

Each library waits a random moment before reconnecting, and says which revision it holds. So it gets only what it missed. If all of them reloaded whole sets at once, the surviving nodes would be flooded.

With several regions, each region has its own stream nodes and its own copy of the list. The store sends each revision to every region. A switch-off reaches a far region a little later: the time a message takes between regions, still well under a second.

A region cut off from the store keeps its last rules, and its apps keep serving them. Flags marked off when stale switch to their safe value after {{stale_off_s}}.

If the store is down when Ines presses, the API writes the switch-off to the list alone, marked with the last revision it knew. Only the on-call role may do that. When the store is back, the API saves the switch-off as a revision, so streams carry it too.

If the API itself is down, the on-call engineer has a separate, regularly tested tool that signs and writes the list directly.

Some features can't simply be switched off, such as one that has already written data in a new format. Those need a safe value that still reads the new data, planned before the rollout.

### The collector is down for twenty minutes {#collector-down}

Within minutes, each library's buffer is full. From then on, it drops the oldest exposures, and counts what it dropped.

{{figure: collector-down}}

When the collector returns, libraries send what's left, each after a random wait and at a capped rate. The result names the missing window, and how many events were dropped.

Purchases aren't affected, since they come from the order records. A purchase can arrive before its exposure; the daily join waits a few hours before it closes a day.

### Where the users needed come from {#users-needed}

The users needed per variant come from a standard formula. Take p, the share buying today, and d, the smallest rise worth finding. Each variant needs about {{power_factor}} times p times one minus p, divided by d squared.

The factor {{power_factor}} gives a four-in-five chance of finding a real rise of d, with one false alarm in twenty. A metric that varies more, such as revenue per shopper, needs many more users. Capping huge orders helps, since one enormous order can swing a result.

Teams watch other metrics too, such as time on the page. Those are for understanding, not verdicts. Checking many metrics and shipping on whichever wins is peeking by another route.

An interval that straddles zero means the experiment can't tell new from old. That's a result too: new doesn't help enough to find.

The guardrails use a **sequential test**: a test built to be checked often without raising its false alarms. It pays for that with a stricter bar at each look.

### Missing values, huge lists and old flags {#rule-edges}

A rule on a value the app doesn't know never matches. A shopper with no country skips the country rule, so the next rule or the safe value decides.

A list of a million users is too big to put in every flag's rules. It's kept as its own versioned file, which libraries fetch once and then update with changes.

Flags tend to stay long after they're done. Each flag gets an owner and an expiry date, and the platform reminds the owner to remove it from the code.

### Phones and browsers {#phones}

A phone can't hold every rule and user list, since they're large and some are private. So an edge service, a server near the user, works out one user's values and sends just those.

The phone keeps them until the app next opens. The hash is the same everywhere, so a phone and a server agree on each user's variant.
