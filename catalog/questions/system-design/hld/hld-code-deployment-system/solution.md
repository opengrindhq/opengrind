## The question {#question}

Cart is the service behind a shop's cart and checkout pages. It runs on thousands of servers, in several regions of the world. Its team ships a new release many times a day. Design the system that puts each release on every server, while people keep shopping.

{{figure: question}}

Here's one problem to keep in mind. Meera's script updates Cart's servers in order, from release 41 to release 42. Her laptop dies during the fourth server.

{{figure: six-servers@stopped}}

Which release is Cart on, and who finishes the job? Step 5 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What do we receive? | One finished package per release, code and settings together. It never changes once built. It passed its tests, but it can still be bad. |
| How many servers? | {{fleet_servers}} for all services. Cart is the largest, with {{cart_servers}} spread evenly over {{regions}}. Each region serves its own shoppers, from its own database. |
| May two releases of a service run at the same time? | Yes, if no user can tell. |
| How many servers can be out at once? | At the evening peak, a region needs {{peak_need_share}} of its servers. Rollouts run at any hour. |
| What does Cart's database allow? | Up to {{conn_limit}} in each region. A busy server on release 41 opens up to {{old_conns}}. |
| How fast must a bad release be gone? | Once its failures show, a few minutes if few servers have it, and about a quarter of an hour at worst. Without waiting for a person. |
| What if a region loses contact? | It keeps serving. It must never be stuck on a release it knows is bad. |

So the system puts a release on every server in a safe order, and no shopper ever notices. It knows which release each server runs. It stops or goes back by itself, even when a region is cut off.

We're not building, testing or approving the release. We're not adding servers, or showing a feature to some users only as an experiment.

## The numbers that matter {#numbers}

Only three sums change this design.

Suppose every server in the company reports in every {{check_in_s}}. That's {{checkins_rate}}, and one small service can take it. So load isn't the hard part here.

Changing one server takes about {{switch_min}}. For all of Cart, one after another, that's {{one_by_one_days}}. So servers change in batches, and step 3 decides how big a batch can be.

One round of batches needs {{copy_batch_min}} just to copy the package. So the copying has to happen earlier, as step 7 shows.

{{all-numbers}}

## Step 1: Put release 42 on every server {#one-script}

Cart starts small, with six servers on release 41. Meera has release 42 ready, and wants it on all six.

> Think first: Cart runs on six servers. What's the simplest way to move them all from release 41 to 42?

Write a script with a list of servers. For each server, it does two things:

1. It copies release 42 from the package store over the old files. The package store is a file store that keeps every release ever built.
2. It restarts Cart, so the new files are the ones running.

For six servers late at night, this works. But the script is always in the middle of something. So in each step we stop it halfway, and look at what's left. Start with one server.

## Step 2: Change a server while nobody is using it {#out-of-traffic}

Asha is shopping, and presses "Pay". Her request is on Server 1 when the script restarts it, so it's cut off. The next shopper gets a page made from half-copied files.

> Think first: Asha is paying on Server 1 when its turn comes. How do we change Server 1 without her noticing?

A quick restart, with her browser trying again, is dangerous. Her payment may have gone through already, so a second try could charge her twice.

Shoppers don't pick a server. They reach Cart through a load balancer, a machine in front that shares requests out over the servers. So before we touch Server 1, we take it out of the balancer's list.

{{figure: one-server}}

1. The script asks the balancer to send Server 1 nothing new.
2. Requests already there get up to {{drain_s}} to finish. Asha's payment does.
3. The script copies release 42, and restarts Cart.
4. It sends Cart on that server a test question, its health check: can you load a cart?
5. Server 1 gives a good answer.
6. Only now does the balancer send it shoppers again.

Letting a server finish its requests before it goes is called **connection draining**. Asha's next click went to Server 2, so she saw nothing. If Server 1 never gives a good answer, it stays out, and the script stops there.

The cost is time: each server is out for about {{switch_min}}, plus the copy. And a request that runs longer than the wait is still cut off. So slow ones, such as uploads, must be safe to send again: twice must do the same as once.

One server is now safe to change. The real Cart has {{cart_servers}}.

## Step 3: Change many servers without running short {#batches}

Cart has {{cart_servers}}. One at a time, {{switch_min}} each, they take {{one_by_one_days}}. The next release is ready long before this one is out.

> Think first: One server at a time takes {{one_by_one_days}}. How many can we change at once?

The spare servers decide. A region has {{region_servers}}, and at the evening peak it needs {{peak_need_share}} of them. The other fifth is spare, as {{fig:spare-servers}} shows.

{{figure: spare-servers}}

| Option | Verdict |
|---|---|
| All servers at once | Breaks: Cart is down until they come back |
| Half at a time | Breaks: at the peak, half a region's servers can't carry its shoppers |
| A fifth at a time, all the spares | Works at a cost: one broken machine at the peak, and the region is short |
| A tenth of each region at a time | Our pick |

So one batch is {{region_batch}} in a region, and another tenth is left for machines that break. All regions change side by side. The next batch starts only when this one is back and healthy.

This is a **rolling update**: a few servers change while the rest keep serving. Ten batches take {{rolling_min}}, before any copying.

The cost is spare servers. A fifth of Cart's servers are extra, half of them for rollouts and half for breakdowns. And for all those minutes, some servers run 41 and some run 42.

## Step 4: Let releases 41 and 42 serve together {#side-by-side}

Release 42 adds a gift note. Asha's cart page comes from a server on 42, so it has a gift note box. She types "Happy birthday" and saves. The balancer sends her save to a server on 41, which knows nothing about gift notes, and drops hers.

{{figure: gift-note@dropped}}

> Think first: Halfway through, Asha's page comes from release 42 and her save goes to 41. How do we stop her losing the note?

| Option | Verdict |
|---|---|
| Keep each shopper on the same server | Breaks: her server changes too, maybe while she types, and every server in the region reads the same database |
| Finish the rollout faster | Breaks: the mix gets shorter, and she can still land in it |
| A second full set of servers on 42, then move everyone at once | Works at a cost: twice the servers, and pages already open from 41 still send their requests to 42 |
| Add first, show it later | Our pick |

We can't avoid the mix, so we make it harmless. Any two releases that meet must understand each other, in both directions. So the gift note ships in two moves.

First, add a gift note column to Cart's database, which 41 simply ignores. Then roll out a 42 that can read and save a note, but doesn't show the box. A flag keeps the box hidden: a setting that servers read while they run.

{{figure: gift-note@hidden}}

When no server runs 41 any more, turn the flag on. Now every server that can receive a note knows what to do with it.

{{figure: gift-note@shown}}

Old things go the same way, later and in reverse: stop using them, then remove them once no running release needs them. This is **expand and contract**: add the new thing first, use it later, and remove the old thing last.

The cost is two moves instead of one, for any change to what releases store or say to each other. Our system can't check this for the team. It can only run a test of 41 and 42 together before the rollout starts.

The flag has to wait until no server runs 41. So far, nothing can tell us when that is.

## Step 5: Write down where every server should be {#targets}

Back to the problem from the start. Meera's laptop died during Server 4. The plan was only in the script, and the script is gone.

> Think first: Meera's laptop dies during Server 4. What should have existed so that the rollout simply carries on?

A safer machine for the script doesn't fix this. It can still die halfway, and only it knows where it was.

So save the plan itself in a database, our record. For each server it holds a target: the release that server should run. This is **desired state**: a saved note of how things should be, which programs keep working towards.

Two programs work from it. A small program on every server, the agent, asks every {{check_in_s}} "what should I run?" and does the work of step 2 itself. A controller, our own service, answers the agents. It moves the rollout on by changing the targets of the next batch.

{{figure: target-loop}}

Here are Meera's six servers again, now with targets.

{{figure: six-servers@targets}}

Suppose the controller dies at the same moment her laptop did. Server 4's agent finds half of 42's files and a target of 42, so it copies again and finishes. A new controller reads the same rows, sees that 1 to 4 are done, and sets Server 5's target to 42. 
The controller could give each server orders instead. But a server that is off would miss its order.

A switch can also fail on one server. The agent gives it {{switch_limit_min}}. After that, or when the health check fails, the server stays out of traffic and uses up a place in the tenth. After {{fail_limit}} have failed in one region, the controller stops the rollout and tells Meera.

The controller itself needs a spare. A second one stands by, and takes over when the first hasn't renewed its row in the database for {{quiet_s}}. But the first may only be slow, and wake up again. So each controller that takes over gets the next controller number, and every write checks it.

```sql
-- controller 3 moves the rollout from revision 7 to 8, and Server 5 with it
BEGIN;
UPDATE rollouts SET revision = 8
 WHERE service = 'Cart' AND controller = 3 AND revision = 7;
-- no row changed? someone else has moved on: undo everything and stop
UPDATE targets SET release = 42 WHERE server = 'Server 5';
COMMIT;
```

The revision goes up by one with each change, so two changes can't build on the same one. The controller number refuses an old controller, even one that reads the newest revision first.

An old controller could still talk to agents. So every answer carries the controller number and the revision, and an agent ignores one with lower numbers than it has already heard. The old controller itself stops when its next renewal is refused, a few seconds after it wakes.

The cost is a short delay: a server hears of a change up to {{check_in_s}} late. And one gap is left. The agent said "done", and the record says 42. Is that what the server runs an hour later?

## Step 6: Know what every server really runs {#reports}

Server 5 said "done" at 10:20. At 10:40 its disk fails, and it comes back from an old copy, running release 39. The record still says 42, so Meera turns the gift note flag on, and notes get lost again.

> Think first: Server 5 told us "done" twenty minutes ago. What could make that wrong now, and how would we find out?

"Done" is about the past, and a target is only what we want. So with every check-in, the agent also says what the server runs now. It looks up which package the running program was started from, and sends that package's **digest**: a short fingerprint worked out from its contents. If one byte of the package differs, so does the digest.

```json
{ "server": "Server 5", "runs": "sha256:9f2c...", "healthy": true }
```

The controller keeps this beside the target, with the time it heard. Every server is then in one of three states:

- Matches: it runs its target.
- Differs: it runs something else.
- Unknown: it has been quiet for {{quiet_s}}.

Half a minute after Server 5 goes quiet, the list shows it as unknown.

{{figure: six-servers@reports}}

Unknown never counts as 42. A rollout is finished, and a flag may go on, only when every server matches or has been taken out of the service for good. An unknown server may be down, so it uses up a place in the tenth too, and batches shrink.

Server 5 then starts again from the old copy, on 39.

{{figure: six-servers@back}}

A server that starts up asks for its target before it takes any shoppers. So Server 5 hears 42, switches, and passes its health check. Only then does the balancer send it shoppers.

If nobody answers, because our own system is down, the agent uses the last target it saved on its disk. So a restarted server can serve even when we can't.

The cost is {{checkins_rate}} from the whole fleet. Nearly all say "no change", so they only update the controller's memory, and a change is written to the database. A new controller learns the rest from the next check-ins.

"Exactly" has a limit: it means as of the last check-in. And a quiet agent isn't a broken server. The balancer's own health check decides who gets shoppers, or an outage of our system would empty all of Cart.

But each server still copies a gigabyte after it leaves traffic.

## Step 7: Copy the package before the switch {#fetch-ahead}

A round of batches pulls {{batch_copies}} of a {{package_gb}} package from one store, while its servers are out of traffic. That takes {{copy_batch_min}}, longer than the switch itself.

> Think first: Copying takes longer than restarting, and servers are out of traffic for both. What can we move out of that time?

So a rollout that should take {{rolling_min}} takes {{slow_rolling_min}}. More stores would only shorten the copy.

The slow part doesn't need the server to be out. So each agent downloads release 42 early, into its own folder beside 41's, and checks its digest. The running release doesn't change.

Copying over the old files early wouldn't be safe: Cart reads its own files as it works, and would find a mix.

{{figure: folders}}

A name on disk, called `current`, points at the folder of the release to run. A name like this is a **symlink**, and it moves from one folder to another in a single step. To switch, the agent takes the server out, points `current` at 42's folder, and restarts. The name points at one release or the other, never at half of each.

{{figure: batch-time@copy-ahead}}

Now a batch is out only for the switch. And 41 is still on the disk, so going back is just as quick.

The cost is disk space for two or three releases. All of Cart's copies take {{copy_all_min}} from one store, in the background, and they're wasted if 42 turns out bad. A server whose copy isn't ready is skipped until it is.

Rollouts are now quick. That's just as true for a bad release.

## Step 8: Try release 42 on a few servers first {#canary}

Suppose 42 passes its health check, but fails one request in 200. Release 41 fails one in 1,000. Twenty minutes later, every server has 42.

> Think first: Release 42 passes its health check, but fails one request in 200. How do we find out before every server has it?

A better health check won't do: a test question can't cover what thousands of real shoppers do. So put 42 on {{canary_servers}} in one region, Mumbai, and wait. These first few servers are a **canary**. They serve real shoppers, and we compare how they do.

But compared with what?

| Option | Verdict |
|---|---|
| Yesterday's failures | Breaks: a busy or broken day makes a good release look bad |
| All the servers on 41 | Works at a cost: they have run for days with warm caches, answers kept ready in memory, so a fresh 42 looks slower than it is |
| As many servers on 41, restarted at the same moment | Our pick |

Both groups are in the same region, at the same minutes, and equally cold. Together they fill one batch. A program called the health gate reads their failures and response times, which every server sends to a metrics store. It has three answers, like a traffic light.

{{figure: gate-answers}}

Are those enough requests? At a busy hour, one server gets {{server_rate}}, so in {{watch_min}} all of them together get {{canary_requests}}.

A release as good as 41 fails about {{normal_fails}} of them, and this one about {{bad_fails}}. Two equally good groups wouldn't fail exactly the same number either. But chance moves such counts by a few dozen, not by hundreds.

{{figure: canary-fails}}

A fault that hits one request in a million wouldn't show here. And at a quiet hour, the same requests take longer to arrive, so the gate waits longer. It waits {{wait_limit_min}} at most. Then the rollout stops where it is, and Meera is told.

The cost is {{watch_min}} on every release, good or bad. Real shoppers do meet a bad one, too. While 42 is on trial, about one Mumbai request in twenty reaches it, and one in a hundred over all of Cart.

Some faults also take longer than that to show.

## Step 9: Go back without waiting for a person {#go-back}

Suppose 42 slowly fills its memory, and fails after forty minutes. It passed its trial at ten. By the time the first servers fail, every server runs 42.

> Think first: Every server runs 42 when the first ones start to fail. What is the fastest safe way back, and what can we skip?

Going back is an ordinary rollout with an old release: set every target to 41. This is a **rollback**, and it can skip what makes a rollout slow. 41 is already on every disk, so there's no copy. It ran for days, so it needs no trial, and no watching between batches.

That isn't quite enough. A tenth of the servers at a time still takes {{undo_tenth_min}}, and we promised a quarter of an hour. So a rollback may take out a fifth of a region at once, twice the usual batch. {{fig:undo-time}} adds the minutes up.

{{figure: undo-time}}

- The gate needs {{detect_min}} of bad readings, so one blip doesn't undo a good release.
- Then come five rounds. In each one, agents hear the new target within {{check_in_s}}, and switch in {{switch_min}}.

With no server broken, that's {{undo_worst_min}}. Caught on the first few servers, it's one round, or {{undo_canary_min}}.

The gate starts this by itself, and watches until the rollout closes, a while after the last batch. It reads the first servers apart from the rest, since they show a slow fault first. Meera hears afterwards, because she'd need minutes to wake up and read.

| Option | Verdict |
|---|---|
| Fix the fault and ship release 43 | Breaks: finding, building and trying a fix takes hours, and shoppers wait |
| Restart every server on 41 at once | Breaks: a bad release becomes a full outage |
| Keep 41 running beside 42 on every server | Works at a cost: going back takes seconds, but every server needs memory for two |
| Set the targets back, a fifth at a time | Our pick |

The cost is that a fifth is all the spares there are. Broken and unknown servers come out of it, so rounds shrink when some are missing. One extra round still fits our quarter of an hour, but with many missing it takes longer.

For those minutes nothing is left for breakdowns, but the bad release is the bigger problem. The gate will also undo a good release now and then, which costs a second try.

This time, the first servers gave us warning. Some faults need many servers.

## Step 10: Finish one region before the next {#regions}

Servers keep a few database connections open and share them between requests. On 41, a busy server opens up to {{old_conns}}. Suppose 42 opens up to {{new_conns}}. Past half of a region's servers, that fills its database, and all five regions get there at the same moment.

> Think first: A fault shows only when half of a region's servers run 42. Which order of servers keeps most shoppers away from it?

Twenty servers add one connection each, far too few to fill a database. A tenth of the region is still too few. So use a whole region as the next trial. Mumbai finishes, and is watched for {{watch_min}}. Then comes Frankfurt, then the other three together.

{{figure: waves}}

How much one mistake can hurt is its **blast radius**. If a fault shows while Mumbai is watched, this order keeps it to one region. The others still run 41.

Now follow the fault through Mumbai's {{region_servers}} at a busy moment. All on 41, they hold {{old_region_conns}}. Each server on 42 adds one.

{{figure: connections}}

With {{full_at}} on 42, all of the database's {{conn_limit}} are taken. The next connection is refused, whichever server asks. So servers on 41 fail too, and comparing the two sides shows little.

The health checks gave no warning. Each server had its check right after its restart, when it needed only one connection and the database still had room.

So the gate also has fixed limits, such as a share of failed requests no release may pass. When a region crosses one in the middle of a rollout, it goes back, whatever the comparison says. The first round off 42 already frees connections.

Fixed limits also cover the moment when Mumbai has no server left on 41 to compare with.

When any region goes back, the whole rollout is called back. Every region returns to 41, finished ones too. If Frankfurt fails after Mumbai passed, Mumbai may only be waiting to meet the same fault. Now and then this undoes 42 where it was fine.

The cost is time. Once the copies are in place, the whole rollout takes {{rollout_min}}. So Cart can take about {{rollouts_a_day}} a day, one after another.

Meanwhile regions run different releases, so anything they send each other follows step 4's rule. The gift note flag goes on after the last region.

A quiet hour hides this fault. Mumbai passes with few shoppers, every region gets 42, and each one fails at its own peak. Two guards help:

- The gate also reads the connections and memory each server uses. If a server on 42 opens more than its share of the database's limit, the release goes back. The first few servers show that, if they're busy.
- A release known to change connections or memory is marked. After Mumbai, it waits until Mumbai has been through an evening peak.

A fault nobody thought to measure can still hide in a quiet region. So the gate keeps watching finished regions until the rollout closes.

One controller now runs all five regions. What if it can't reach one of them?

## Step 11: Let a cut-off region go back, not forward {#cut-off}

Frankfurt is halfway through when its link to the other regions breaks. A minute later, Meera calls 42 back, because its receipts show the wrong tax. Frankfurt can't hear that.

> Think first: Frankfurt is halfway to 42 and can't reach anyone. What may it decide by itself?

First, it must be able to act at all. So give each region its own controller, its own record and package store, and its own health gate with metrics. Above them, a new main controller, with its own standby, keeps the plan for all regions. So what may Frankfurt's controller do alone?

| Option | Verdict |
|---|---|
| Carry on with the last order | Breaks: it spreads a release that was called back |
| Go straight back to 41 | Works at a cost: every break in a link undoes a good release |
| Freeze until the link returns | Works at a cost: a failing region can't help itself |
| Permission to go forward, freedom to go back | Our pick |

The main controller lends each region permission to go forward. It lasts {{permission_s}}, and the region keeps asking for more while its rollout runs. A permission that runs out unless it's renewed is a **lease**.

The region counts it on its own clock, from the moment it asked. Counted from the answer, a yes that took a minute to arrive would last a minute too long.

{{figure: link-lost}}

1. Frankfurt's controller asks whether it may go on.
2. The main controller says yes, for {{permission_s}}.
3. The link breaks, and Meera calls 42 back.
4. That news doesn't reach Frankfurt.
5. The permission runs out. Frankfurt gives no more servers a target of 42.
6. The link returns, and Frankfurt asks again.
7. The answer is that this rollout was called back.
8. Frankfurt sets all its targets to 41.

Going back needs no permission. While it's cut off, Frankfurt's own health gate can still take it back to 41, and so can a person on call there.

"Called back" is a mark on the rollout that either side can add, and nobody can take off. So when Frankfurt and the main controller meet again, there's nothing to settle: if either has the mark, both do, and every region goes back. Only a new rollout moves servers forward again.

The cost shows in this very case. The wrong tax fails no request, so Frankfurt's gate sees nothing. Until the link returns or someone acts there, some of its shoppers still get wrong receipts.

A short break in the link also holds up a good rollout. The other choice is worse: spreading a release that nobody can call back.

## The final design {#final}

Here's the whole system. Each region has its own copy of every part, except the main controller, which stands above them.

{{figure: map}}

Two flows run through it. The first is a normal day, when release 42 is good.

{{figure: flow-forward}}

1. Meera asks for release 42. The main controller opens a rollout, if Cart has none open.
2. Every region's package store gets a copy, and each agent downloads it beside 41.
3. Mumbai's controller sets the first few servers' targets to 42, and their agents switch.
4. The health gate compares them with servers on 41, and says go on.
5. Mumbai's controller moves a tenth of its servers at a time, and each agent reports the digest it runs.
6. Mumbai is watched. Then the main controller lets Frankfurt go, and then the other three.
7. Every server reports 42. The rollout closes, and Meera turns the gift note flag on.

The second is a day when 42 is bad.

{{figure: flow-back}}

1. Halfway through Mumbai, requests start to fail, and the health gate says go back.
2. Mumbai's controller stops the batches and sets targets back to 41, a fifth of its servers at a time.
3. Their agents ask and hear 41. They leave traffic, point the name at 41's folder and restart.
4. The health check passes and they serve again. The next fifth follows.
5. The main controller marks the rollout as called back. No region may go on, and any other with servers on 42 goes back too.
6. Every server reports 41, and Meera gets the readings that decided it.

Here's what each part stores.

{{figure: stores}}

## In the interview {#interview}

Spend your time on what happens halfway: two releases at once, a controller that dies, and the way back. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the package, the servers, the spare share, how fast to go back |
| 8 | Steps 1 to 3: a script, one server out of traffic, batches |
| 12 | Steps 4 to 6: two releases together, targets, reports |
| 12 | Steps 7 to 9: copying ahead, the first few servers, going back |
| 8 | Steps 10 and 11: region by region, and a region cut off |

Don't open with arithmetic. Do each sum when it decides something, such as the size of a batch or how long going back takes.

Expect a push on one of these. Each is answered under Go deeper.

- An urgent fix is ready while another rollout is halfway. What happens?
- Release 42 has written data that 41 can't read. Can you still go back?
- How does the health gate avoid undoing good releases?
- What happens to Cart when your own system is down?
- Why not a second full set of servers?

What each level should show:

{{levels}}

## Recap {#recap}

We started with a script, and kept stopping it halfway.

1. Halfway through a server: take it out of traffic first, and test it before it returns.
2. Halfway through a region: change a tenth at a time, and keep a tenth spare.
3. Halfway through a shopper's visit: two releases must understand each other.
4. Halfway through a crash: save the targets, and let each server work towards its own.
5. Not knowing how far we are: servers report what they run, and quiet ones count as unknown.
6. Slow batches: copy the package first, then switch in one step.
7. A bad release: a few servers first, a health gate, and a quick way back.
8. A fault that needs many servers: finish one region before the next, and if one goes back, they all do.
9. A region cut off: permission to go forward, freedom to go back.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Two rollouts at once, and an urgent fix {#two-at-once}

Cart may have one open rollout at a time. Opening one is a single conditional write: add this rollout, if Cart has none open. If two engineers press the button together, one is refused.

Now release 42 is halfway, and 43 is ready. If 43 can wait, it waits in line. If it's an urgent fix, and 41 has the same fault, then going back won't help. So close 42's rollout where it stands, and open one for 43.

Servers may now run any of three releases, so 43 must work with both others.

An urgent fix may skip the watching between regions, which leaves {{urgent_waves_min}}. If shoppers are being hurt now, a person may also let all regions go together, in {{urgent_min}}. A mistake would then reach everyone. Until the fix arrives, shoppers still meet the fault, unless a flag can turn that feature off.

The fix never skips the first few servers. One written in a hurry is the release most likely to be bad.

Different services roll out side by side. Sometimes their order matters: Cart 42 calls something new in the Payments service. Then Payments ships first, everywhere, and Cart after it.

A rollout can name what it needs, and the controller then holds it until every Payments server reports that release. Going back runs the other way: Cart first, then Payments.

### When going back is not safe {#no-way-back}

Going back assumes 41 can read what 42 wrote. That's step 4's rule in the other direction. A 42 that saves carts in a new form, which 41 can't read, has no way back. So 42 first learns to read the new form, and only 43 writes it.

Once the gift note flag is on, turn it off before going back, so no page offers a box that 41 would ignore. A note saved from a page that is still open may be lost. Notes already in the database stay there, unread, until 42 or its fix returns.

{{figure: column-life}}

Removing a column takes longest. Suppose release 50 stops using the gift note. The column stays, because going back from 50 means running 49, which reads it. Once 51 is out everywhere, nobody goes back past 50, and the column can go.

Some releases can only go forward, such as one that has moved a year of orders to a new table. Mark them before they start. On trouble, the gate then stops the rollout and calls a person.

### How the health gate decides {#health-gate}

Bad news needs {{detect_min}}, and good news needs {{watch_min}}. A big gap shows quickly. In that short time at a busy hour, the first servers on 41 fail about {{detect_normal}}, and those on the faulty 42 about {{detect_bad}}. "Nothing is wrong" takes longer to believe, because small faults need more requests to show.

Failures come in bunches. A slow database can fail hundreds of requests in a second. So the gate compares the same minutes on both sides, and asks for a gap that lasts.

It reads more than errors. A page can load perfectly with the "Pay" button missing. So the gate also counts orders placed for every thousand carts opened. That needs more shoppers, so it helps most when a whole region runs 42.

A service with few requests never collects enough on twenty servers. It can wait hours, or send its own test requests to both sides. Silence never counts as good.

And what if the readings stop? Missing readings are "too little to tell", never "as good". The rollout waits, then stops.

### Getting one package to thousands of servers {#many-copies}

Each region's store takes one copy across its long link, and servers copy from the store next to them. A region's own copies take {{copy_region_min}}, where one store for all of Cart took {{copy_all_min}}.

{{figure: package-tree}}

One store sends {{store_rate}}, which is fine for Cart's {{package_gb}} package in the background. For packages many times larger, servers can pass pieces on to each other, so the store sends only a few copies itself.

Every agent checks the digest when its copy arrives, and fetches a broken one again. That proves the copy is right.

It doesn't prove who made the package, though, and an agent runs whatever it's told. So the build system adds a **signature**, a mark only it can make, using a private key. Agents check it with the public key, and refuse a package without one. Then someone who breaks into the controller can only pick among releases we really built.

### When the deployment system itself is down {#deployer-down}

Cart keeps serving, since no shopper's request passes through our system. Rollouts stand still, and servers stay on what they run.

When a controller restarts, it has heard from nobody, so every server looks quiet. It waits {{quiet_s}} before it judges anyone, or it would take the whole fleet for unknown.

New servers may start in the middle of a rollout. A new server in Mumbai gets the release its group should have: 42 if that region is done, 41 if its turn hasn't come. The record keeps that release for each group of servers, not only for each server.

A server that restarts during our outage uses the target on its own disk. If that disk is an old copy, as Server 5's was, it may serve 39 until we're back.

The main controller's region can be lost too. So a second region holds a copy of the plan, and a write counts only once both have it. Otherwise a fresh "called back" mark could be lost with the region.

The main controller's standby takes the next controller number, as in step 5. Before every yes to a region, the main controller checks its number and the rollout's mark in the plan. So an old one that wakes up can't lend permission for a release that was called back. A yes that was already on its way is counted from when the region asked, so it soon runs out.

Our own agents need updates as well. They go out by the same rules, a few servers first, then region by region. A new agent that can't check in is stopped by the server itself, which starts the old one again.

### Other ways {#other-ways}

**Blue-green deployment** keeps two full sets of servers. The new release starts on the idle set, and one switch moves all traffic, there or back. It costs twice the servers, and every shopper meets a bad release at once, unless traffic moves over bit by bit. The database is still shared, so step 4 still holds.

Instead of changing a server, you can replace it. Build a machine image, a copy of a whole disk, with 42 on it. Start new servers from that, and remove the old ones. But starting machines is slower than restarting a program, and so is going back.

An orchestrator, which runs programs packed in containers over many machines, gives you several steps ready-made. Kubernetes is one: it stores targets, runs an agent on each machine, drains, checks health and changes a few copies at a time.

By itself, it doesn't compare a canary with the old release, go region by region, or go back when shoppers' requests fail. We'd build those on top.
