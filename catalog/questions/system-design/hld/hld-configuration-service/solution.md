## The question {#question}

Engineers need a configuration service. They store settings in it, such as timeouts and the addresses of other systems, and running services pick up a change without a redeploy. A bad setting can take a service down in seconds, so every change must be safe and quick to undo.

Design how settings are stored and how a running service gets a change. Then design how a change reaches a few servers first, and how a service keeps working when the store is down.

{{figure: question}}

Here's our running example. Checkout, the payment service of an online shop, runs on {{service_instances}}: copies of one program, each on its own server. Its payment provider has become slow.

So Priya, an engineer on the checkout team, raises two timeouts together. The connect timeout is how long a call may wait to open a connection. She raises it from 500 ms to 1,500 ms.

The request timeout is how long the whole call may take, connecting included. She raises it from 1,000 ms to 2,000 ms.

Here's one problem to keep in mind. A running checkout process takes in Priya's change one setting at a time, connect first, as {{fig:two-writes}} shows. A request reads both timeouts between the two writes: what pair does it see? Step 4 answers it.

{{figure: two-writes@writes}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many services, and how many running copies? | About {{services}}, running as about {{instances}} in all. |
| How often are settings read, and changed? | The fleet serves {{peak_requests}} at peak, and a request reads a handful of settings. Engineers make about {{changes_per_day}}. |
| What kinds of settings? | Timeouts, retry counts, limits, addresses of other systems, simple on and off switches, and pool sizes: how many connections a process keeps open. Passwords and keys live in a separate secrets store. |
| How fast must a change arrive? | A normal change can take a while if that makes it safe. Undoing a bad change must take seconds. |
| What if this system is down? | Services keep running on the settings they had. Changes can wait until it's back. |
| Who makes changes? | Engineers on the owning team, from a console or a script. A production change needs a second person to approve it. Auditors want who changed what, and when. |
| One region or several? | Start with one. Staging and production are kept apart. |

So we're building two sides. The change side keeps every service's settings and their history. It checks each change, sends it to a few instances before the rest, and undoes a bad one in seconds.

The read side gets a change into running processes without a redeploy. While the change side is down, it keeps them running on the settings they had.

The read side takes {{setting_reads}} at peak, and none of them may fail or wait. A request must always see one whole, checked set of settings, never half of a change.

We're not building secrets, experiments that put users in groups and measure them, or code deploys. One region for now; Go deeper covers several.

## Step 1: Change a setting without a redeploy {#no-redeploy}

Priya needs longer timeouts now, while checkout runs. If they sit in a file inside the package checkout deploys, every change is a deploy, and so is every undo. An environment variable is no better. A process reads it once, at start, so a change still needs every process restarted.

> Think first: A deploy takes longer than Priya has. Where should the timeout live?

Keep settings outside the code, in one store: a database that holds only settings. Each service owns a **namespace**: its own group of settings, kept together. Checkout's connect timeout is one row in checkout's namespace. A service also reads a few shared namespaces, such as the addresses of common systems.

{{figure: settings-rows}}

An engineer edits a row from a console. A service reads the row whenever its code needs the value.

```sql
-- a checkout request needs its connect timeout
SELECT value FROM settings
WHERE namespace = 'checkout' AND name = 'connect_timeout_ms';
```

{{figure: read-path@through-store}}

Priya edits one row, and the next request reads 1,500 ms. There's no deploy and no restart.

The price is a network call to the store on every read. And settings are read on nearly every request of every service.

## Step 2: Read settings on every request {#every-request}

So count the reads. The fleet serves {{peak_requests}} at peak, and each request reads about five settings. That sends the store {{setting_reads}}.

Engineers make {{changes_per_day}}, a small fraction of one each second. Divide reads a second by changes a second: {{read_ratio}} at peak for every change.

> Think first: A setting is read {{read_ratio}} for every change. Where should a read go?

{{figure: reads-changes}}

{{fig:reads-changes}} draws the two on a log scale, where each step up is ten times more. Two things break. Every request waits on a network call to the store. And when the store is down, every service is down with it.

| Option | Verdict |
|---|---|
| A faster store, with copies to share the reads | Breaks: every request still waits on the network, and the store's outage is still every service's outage |
| A shared cache, a fast copy held on other servers | Breaks: still a network call per read, and the cache is now what takes every service down |
| The settings in each process's own memory | Our pick |

A setting changes so rarely that each process can keep its own copy. A small library inside every service process, the config agent, does this. It loads the process's namespaces when the process starts, then answers every read from memory, with no network call. A copy like this, in the process itself, is a **local cache**.

An instance, one running copy of a service, reads about four namespaces of a few hundred settings each. That's {{instance_bytes}} in all, nothing next to a process's memory.

{{figure: read-path@in-memory}}

Now a read is as fast as reading a variable, and it works with the store down. The store only sees processes starting and engineers changing things. We pay with a library in every service, and a copy of its settings in every process.

But the copy is loaded once, at start. When Priya saves her change, the running processes never hear of it.

## Step 3: Get a change to a running process {#reach-running}

Priya saves, and checkout's {{service_instances}} still hold the old timeouts. An undo must reach every one of them in seconds.

> Think first: Priya saves. How does a checkout process that's already running find out, within seconds?

Keep the store out of this, since it's the one part we want quiet and careful. Instead, put a distribution service between the store and the agents. It reads each namespace's settings from the store, and keeps them in memory. It runs on a few servers, called nodes.

Now, how does a change get from it to an agent?

| Option | Verdict |
|---|---|
| Each agent asks every {{poll_s}} | Works at a cost: only {{slow_poll_rate}}, but an undo takes up to {{poll_s}} to reach the last instance |
| Each agent asks every second | Works at a cost: {{fast_poll_rate}}, nearly all answered "nothing new" |
| Each agent asks, and the answer waits until something changes | Works at a cost: as fast as a stream, but each answer ends the request, so the agent asks again every time |
| One open stream to each agent | Our pick |

The third row is often called long polling. It comes close, since news arrives as soon as there is any. But a stream simply stays open, so nothing is asked twice.

Each agent opens one stream when it starts: a connection to the distribution service that stays open, so either end can send at any time. It covers every namespace the agent reads. When a namespace changes, the distribution service sends the change down every stream that reads it, in about a second. Nothing is sent while nothing changes.

A request that stays open and gets each change as it happens is a **watch**.

{{figure: undo-arrival}}

{{fig:undo-arrival}} shows an undo arriving both ways. Asking every half minute, the last instance waits up to {{poll_s}}. With a stream, every instance has it in about a second.

One node holds about {{streams_per_node}}, so {{dist_nodes}} hold every stream in the fleet with one spare. If a stream drops, the agent reconnects and catches up on what it missed.

The nodes hear of a save the same way: each keeps a watch on the store. That's only {{dist_nodes}} watchers, so the store stays quiet. A node whose watch drops re-reads every namespace when it's back, so a gap loses nothing.

So the fleet holds a stream open for each of {{instances}}, on a few servers. And the change itself raises a problem. Priya's change holds two settings that belong together, and requests keep reading while the agent takes them in. Remember the problem from the start.

## Step 4: Change two settings together {#two-timeouts}

The agent gets Priya's two timeouts, and writes them into the live set one at a time, connect first.

> Think first: A request reads both timeouts between the agent's two writes. What does it see?

{{figure: two-writes@mixed}}

It sees connect 1,500 ms with request 1,000 ms. A call may now wait longer to connect than the whole call may take. So it gives up before its connection is even allowed to finish. Nobody saved that pair, and no check ever saw it.

Writing faster doesn't help. However short the gap, some request lands in it.

So the agent never edits the set that requests are reading. It copies the namespace's current set, applies the whole change to the copy, and checks it. Then it changes one pointer, the address of the set in use, from the old set to the new one.

Each request takes the current set of every namespace it reads, once, when it starts. It reads every setting from those sets.

{{figure: two-writes@swapped}}

A request that's already running keeps the set it started with, and the next one gets the whole new set. Every request sees the old pair or the new pair, never a mix. Replacing a whole set by changing one pointer is an **atomic swap**.

| Option | Verdict |
|---|---|
| Write each changed setting into the live set | Breaks: a request between two writes sees a pair nobody saved |
| Swap in a new set, but look up the pointer on every read | Breaks: a request that reads connect before the swap and request after it still sees a mix |
| Lock the set while writing, so reads wait | Breaks unless each request holds the lock from start to end. Then one slow request holds up the change, and a waiting change holds up new requests |
| Build a new set aside, swap it in, and let each request hold one set | Our pick |

Only one namespace swaps as a whole. So settings that must change together belong in one namespace.

The cost is a second copy of one namespace in memory, {{namespace_bytes}}, until the last request holding the old set finishes. And something is lost now. The agent threw the old set away, and the store overwrote its rows. If the new timeouts turn out wrong, what were the old ones?

## Step 5: Know what the settings were before {#old-values}

An hour after Priya's change, checkout's errors climb. Omar, on the same team, asks what the connect timeout was before, who changed it, and when. The row was overwritten, so the store can't say.

> Think first: Checkout's errors climb an hour after a change. What would you need the store to tell you?

Asking Priya won't do. She may be asleep, and an undo typed from memory is a new, unchecked change.

A log of edits beside the rows says what changed. But to see a whole past set, you'd replay the log up to that moment. And an agent still couldn't say which set it holds, since sets have no names.

So never overwrite. Every save makes a new numbered version of the whole namespace, and a saved version is never edited. That's an **immutable version**.

Say checkout stood at version 73, v73, before Priya's change. Her save made v74.

{{figure: change-history@first}}

Each version records the version it was made from, who saved it, and when. It also keeps a hash of its values: a short fingerprint that any copy can be checked against. The namespace's current version is a pointer to one of them.

Now an agent holds a version, not just values. After a dropped stream, it tells the distribution service "I hold v73", and gets what changed since.

Versions take space. A namespace is {{namespace_bytes}}, so keeping each version whole costs {{history_year}} a year. One ordinary database server holds that, and versions older than a year can move to cheaper storage.

The store now keeps anything it's given. Nothing stops a value that's wrong on its face.

## Step 6: Refuse a change that is wrong on its face {#bad-value}

Omar opens checkout's settings at v74, and raises the connect timeout to 3,000 ms. That's above the request timeout of 2,000 ms. So a call could give up before its connection is allowed to finish, and the store would save it anyway.

> Think first: Omar saves a connect timeout above the request timeout. What should catch it, and when?

Health checks, the probes that ask each instance whether it's serving, catch it too late. By then every instance runs it. A value that's wrong on its face should never be saved.

| Option | Verdict |
|---|---|
| Accept anything that parses | Breaks: a timeout of zero, or connect above request, parses fine |
| Check each setting on its own | Breaks: 3,000 ms is a fine connect timeout alone; only the pair is wrong |
| Check the whole new version, built from its base | Our pick |

So every change goes through a change API, one service that all saves pass through. A save sends only the settings it changes, and its base: the version it was made from. The API builds the whole new version from that base.

Then it checks the version against each setting's rule. A rule gives a type and a range, and the owning team can declare rules between settings, such as connect below request. Checking a change against declared rules like these is **schema validation**.

{{figure: checkout-rules}}

Omar's connect timeout is in range. But his version would hold it above the request timeout, so the rule between them fails. Nothing is saved, and Omar sees why.

{{figure: omar-edit}}

> Know first: two engineers may save from the same base. So the API saves a version only if its base is still the current version, in one conditional write on the store, often called compare-and-set. If someone saved first, the save is refused, and the engineer redoes the change on the newest version.

A person checks too. A saved version is released only once a second engineer approves it, and the version records both names.

So a namespace now has two pointers. Its current version is what the next change builds on. Its released version is what the distribution service sends to agents.

Who may do what is set per team. Engineers sign in, and each namespace's team roles say who may save, approve or only look. Agents prove which service they are with a certificate, a signed identity issued to that service. Each gets only the namespaces its service may read.

This costs rules to write and keep, and an approval for every production change. In return, every released version is valid. But every process still needs the store to start, and stores go down.

## Step 7: Start a process while the store is down {#store-down}

The store is down for twenty minutes. Running instances don't notice, since they read from memory. But a distribution node restarts in that time, and has nothing to load. Then a checkout instance restarts too, and its memory is empty.

> Think first: The store is down and a checkout instance restarts. Where does it get its settings?

| Option | Verdict |
|---|---|
| Start on defaults written in the code | Breaks: defaults drift from what production runs, so it may point at the wrong system and still look healthy |
| Wait for the store | Breaks: a store outage stops every deploy and every restart |
| The distribution service, then the disk, then a packaged copy, else refuse | Our pick |

So the agent keeps a copy on the machine. Each time it applies a set, it writes it to the local disk, whole, with its version and hash. Once the process has served on that set for a few minutes, the agent marks it proven. A set that crashes the process never gets that far; Go deeper shows why that matters.

The newest proven set, kept where the process can start from it, is its **last known good** set.

{{figure: cold-start}}

A starting agent looks in this order.

1. It asks the distribution service, and waits {{ask_timeout_s}} at most. Usually this answers, since the running nodes keep what they read in memory.
2. Without an answer, it loads its last known good set from disk, and checks the hash.
3. With nothing on disk, it takes the copy built into its deploy package, if that copy is under an age limit.
4. If all three fail, it refuses to start.

Why not the disk first? It needs no network, but the set on disk may be hours old, or one that was just undone. So the agent asks briefly first. Once its stream connects, it catches up either way.

Refusing sounds harsh. But a process on guessed settings can serve wrong answers and still look healthy. The instances already running keep serving, so one refusal costs one instance, not checkout.

Many refusals at once would hurt, though. A deploy starts many instances together, often in fresh containers: packaged processes that start with an empty disk. So deploys pause while the store is down. And the agent keeps its disk copy on the host machine, outside the container, where a new container finds it.

The trade: a process may start on settings hours old, though each was valid once. And in a long outage, a brand new machine with nothing on disk and an old package won't start.

Every version that reaches a process is now valid. But a valid value can still be wrong for today's traffic.

## Step 8: Send a change to a few servers first {#slow-provider}

Omar sets the connect timeout back to 500 ms, as v75. Every rule passes. But the provider is slow today, so payment calls now fail.

> Think first: Omar's timeout passes every rule and still breaks checkout under today's traffic. How do you limit the damage?

Checkout serves {{service_requests}}, and alarms take {{detect_s}} to get a person acting.

Say v75 reaches every instance at once. At worst, every payment call fails: {{failed_all}} before anyone acts.

No rule can stop it. 500 ms is a fine timeout on most days, and no rule knows the provider is slow today. Staging, a copy of the system kept for testing, helps. But staging doesn't call today's slow provider with real traffic.

So saving and releasing become separate acts. A rollout controller releases a version in waves: {{wave1_instances}} of checkout's {{service_instances}} first, then a quarter, then all. Each wave is watched before the next. A small first wave that gets a change before the rest is a **canary**.

{{figure: failed-requests}}

{{fig:failed-requests}} draws both to scale. With the same alarms, the first wave fails {{failed_wave}} at worst.

The plan is one row in the store: the stable version, the new one, and the share of instances that run the new one. An instance is in the share if a hash of its id falls inside it. So an instance that starts mid-rollout lands in the wave or outside it by the same rule.

Each agent gives its instance id when it connects. The distribution service sends it the version the row picks for it, stable or new, and never one still waiting for approval. The agent reports what it applied. The distribution service hears of a row change as it hears of a save, through its watch on the store.

The data center is split into zones, parts with their own power and network. The rule applies within each zone, so every zone has instances in the first wave. A fault in one zone shows early.

{{figure: release-timeline@waves}}

A namespace has one rollout at a time, so everything outside the wave runs the stable version. The change API also holds new saves until the rollout ends. A save made now would be built on v75, which may yet be halted.

Waves take time. A normal change reaches every instance after {{last_wave_min}}, and its rollout ends after {{rollout_min}}, which the question allowed. And somebody has to decide each wave is fine. A person watching graphs is slow, and gets paged, called by an alarm, for every change.

## Step 9: Stop a bad wave without waiting for a person {#slow-day}

That afternoon the provider is slow for everyone, and checkout's errors rise on every instance. A fixed error limit would now halt any change, good or bad. A timer would let Omar's through, unless someone is watching.

> Think first: The provider slows down for everyone while Omar's change is in its first wave. How does the system tell a bad change from a bad afternoon?

Comparing before and after fails too. The provider changed in between, so the after looks worse for every instance.

| Option | Verdict |
|---|---|
| A person watches each wave | Works at a cost: slow, and someone is paged for every change |
| Move on after a timer, or under a fixed error limit | Breaks: a slow day looks like a bad change, and a bad change on a quiet day passes |
| Compare the wave with the rest, at the same moment | Our pick |

Every instance already reports its metrics: counts such as errors and how long requests take, tagged with the version it runs. So the controller compares the wave with the instances still on the stable version, at the same moment. They share the traffic, the hour and the slow provider. Comparing a first wave's health with the rest's like this is **canary analysis**.

{{figure: slow-afternoon}}

In {{fig:slow-afternoon}}, one request in a hundred failed before the slowdown. Now the rest fail three in a hundred, because of the provider. The wave, on 500 ms, fails nine. The gap is v75's doing.

The controller checks errors, latency, crashes, and agents that refused the change. It looks every few seconds, for {{bake_min}} per wave. As soon as the wave is clearly worse, it halts the rollout. If not, the next wave starts.

{{figure: release-timeline@halt}}

The last wave would leave nobody on the stable version to compare with. So it holds a few instances back until its check ends.

A shared namespace needs the same care, since one bad value in it reaches every service. Its waves take instances from across the fleet. Each service's wave is compared with that service's own stable instances.

A service with only a few instances makes a weak comparison; Go deeper covers it.

The halt stops v75 spreading. But stopping isn't undoing: {{wave1_instances}} still run v75, and are failing payment calls right now.

## Step 10: Undo a change in seconds {#undo-now}

The scope asked for an undo in seconds. {{wave1_instances}} of checkout run v75, and their payment calls fail.

> Think first: The first wave runs Omar's bad timeout. How does it go back, and why can that skip the waves?

Typing the old value back in relies on memory under pressure. It's also a new change, so it waits for the rules, an approval and the waves, for something those instances ran minutes ago. Redeploying checkout takes as long as a deploy, and the settings aren't in the package anyway.

The rollout's row already names its stable version, v74, and the rest of checkout runs it right now. So the controller halts and points the wave back in the same write: the row now says the wave runs v74. No person is needed.

The distribution service sends v74 to those agents. An agent runs whichever version it's told, even an older one. It builds the set and swaps it in, as in Step 4. Moving instances back to a version they ran before is a **rollback**.

{{figure: halted-wave}}

There are no waves this time. v74 isn't new: the rest of checkout is running it. The halt also moves the namespace's current version back to v74, so the next change is built on v74, not v75. A person who presses undo during a rollout takes the same path.

The catch: this works only while the rollout runs. Once the last wave is done, the rollout is over, and an undo is a new change. That matters for a change that hurts only later, after someone else's change on top.

## Step 11: Undo a change after a later one {#evening-peak}

Omar's next change, v76, cuts payment retries from three to one. A retry is a second try at a call that failed. v76 passes every wave on a quiet morning. Then Priya's v77 raises the cart's item limit.

At the evening peak, the provider drops a few calls. One retry isn't enough, and checkout fails.

> Think first: Omar's change breaks checkout hours after its last wave, and Priya has released another change since. How do you undo only Omar's?

The waves didn't fail. A fault that shows only at the evening peak can't be caught by waves run on a quiet morning. The history shows what changed. The failures are dropped payment calls, and v76 cut retries.

{{figure: change-history@later}}

v75 was halted, so v76 was made from v74. Pointing back at v75 is impossible, since it's the bad one. Pointing back at v74 would undo Priya's v77 too, which nobody asked for.

So the change API makes a **revert**: a new version that sets back only one earlier version's settings. Here it's v78, built from the newest, v77, with retries back at three.

{{figure: change-history@revert}}

A revert is checked like any change. If one of v76's settings has changed again since, the revert is refused, and a person decides. With nothing saved after v76, the same revert simply sets v76's settings back.

| Option | Verdict |
|---|---|
| Point everything back at v74 | Breaks: it quietly undoes Priya's v77 too |
| Revert v76 through the normal waves | Works at a cost: safe, but the instances in the revert's last wave keep failing for {{revert_wait_min}} until it reaches them |
| Revert v76 on the fast path | Our pick |

During an incident, a revert takes a fast path. It needs a second approver and passes every rule, but skips the waves, so it lands in seconds. If another rollout is running, the fast path halts it first, and builds the revert on the stable version.

The fast path has no wave to catch a mistake in the revert itself. So it's kept for when the bad version hurts now. Outside an incident, a revert takes the normal waves.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Priya's change on a normal day, end to end.

{{figure: flow-change}}

1. Priya opens checkout's settings at v73 and raises both timeouts.
2. The change API builds v74 from v73, checks every rule on the whole of it, and saves it only if v73 is still current.
3. Omar approves v74, and Priya starts its rollout. Stable is v73.
4. The rollout controller writes the rollout's row, with {{wave1_instances}} in the first wave, some from every zone.
5. The distribution service sends each of their agents the two changed settings, from v73 to v74.
6. Each agent copies its set, applies the change, checks the hash, swaps it in, writes v74 to disk, and reports it.
7. The controller compares the wave with the rest for {{bake_min}}, then widens, until all {{service_instances}} run v74.
8. A checkout request takes the current set, and reads the connect timeout from memory: 1,500 ms.

The second is a new instance starting, then serving.

{{figure: flow-start}}

1. A new checkout instance starts during a deploy.
2. Its agent asks the distribution service for checkout's settings, and gets the released version, v74, well inside {{ask_timeout_s}}.
3. It checks the hash, swaps the set in, writes it to disk, and the process starts serving.
4. The stream stays open. A request reads the request timeout from memory: 2,000 ms.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: reads that never leave the process, a change that's never half applied, and a release that limits and undoes damage by itself. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: reads against changes, what happens when this system is down, who approves |
| 10 | Steps 1 to 3: a store, reads from memory, a stream to every agent |
| 12 | Steps 4 to 7: one swap, versions, checks, a start with the store down |
| 13 | Steps 8 to 11: waves, comparing the wave, undo, revert |
| 5 | One push from Go deeper |

Don't open with arithmetic. Give the reads and the changes from the scope, then do each sum where it decides something. Here, that's reads against changes, the streams per node, and the requests a bad change fails.

Expect a push on one of these. Each is answered under Go deeper.

- A new version crashes the process. What happens on restart?
- Which settings can't change while the process runs?
- A distribution node dies. What do its agents do?
- The code that reads a new setting isn't deployed yet. Now what?

What each level should show:

{{levels}}

## Recap {#recap}

We started from a table of settings, and met one requirement at a time. Each fix lives somewhere on the final map.

1. A change without a redeploy: settings in a store, a namespace per service.
2. {{read_ratio}} for every change: every read from the process's own memory.
3. A change must reach running processes in seconds: a stream from a distribution service.
4. Two settings that change together: build a new set aside, swap it in, and let each request hold one set.
5. The old values: every save is a new version, never edited.
6. Values wrong on their face: check the whole new version, and a second engineer approves.
7. The store down at a restart: the distribution service, then the last known good set on disk, then the package, else refuse.
8. Valid but wrong: waves, with a few instances from every zone first.
9. No person watching: compare the wave with the rest at the same moment.
10. Undo now: the halt points the wave back at the stable version.
11. Undo later: a revert of one version, on a fast path in an incident.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### A version that crashes the process {#crash-loop}

Suppose v75 crashes the process within a minute. On restart, the agent asks the distribution service, which still answers v75. It would crash again, forever.

So the agent looks at its disk before it asks. There it finds v75, written but never proven. Something stopped the process before v75 served a few minutes.

One such crash may have another cause, so v75 gets one more try. After a second, the agent marks v75 bad.

{{figure: crash-restart}}

Now, when it asks, it names v75 as bad, and gets the stable version, v74. It refuses v75 from any source, the disk and the package too.

It also reports the crash. During a rollout, crashes count against the wave, and the controller halts it. After the last wave, there's no stable version to send, so the agent starts on its last known good set. An alarm goes to a person, who reverts v75.

### Settings that can't change live {#live-or-restart}

A timeout swaps at once: the next request reads the new value. Not every setting works that way.

An address of another system needs new connections. The process opens connections to the new address, moves traffic over, then closes the old ones. A pool size or a thread count is read once, at start. Changing it means a restart, and those restarts go in waves too.

Each setting's rule says which kind it is. The agent reports a change as applied only once it really is. So the controller never judges a wave that's still on old connections.

### Distribution nodes die {#node-dies}

A change message carries only the settings that changed. One changed setting sent to every instance is about {{delta_push}}. A whole shared namespace sent to every instance would be {{full_push}}.

When a node dies, its agents lose their streams, and keep serving from memory. Each waits a random few seconds, so they don't all arrive at once, then reconnects to another node. It names the version it holds, and gets only what changed since. Reloading everything would send {{reconnect_full}} for one node's agents alone.

{{figure: node-failover}}

A stream can also die quietly. So every few seconds the node sends a **heartbeat**: a small message showing the stream is alive. It also names the version each agent should run, so an agent that missed a message notices.

If every node is down, running processes keep their memory, and new ones start from disk. Normal changes wait, and so does an undo. That's why the distribution service runs as several nodes across zones, with a spare.

### The store or the controller fails {#control-fails}

The store keeps {{store_replicas}} of its data, spread across three zones. A write counts once a **quorum**, a majority of the copies, has it. If the store's leader fails mid-incident, a new one is chosen in seconds, and no acknowledged write is lost.

The rollout controller keeps no state of its own. The rollout's row is its state, and each move, such as widening a wave or halting, is one conditional write on the row. If a controller stalls and a new one takes over, the old one's late write finds the row changed, and is refused. If metrics stop arriving, the controller holds the rollout where it is, rather than widening blind.

### Code and settings out of step {#code-and-settings}

A new setting may reach processes before the code that reads it, or after. So code never assumes a setting exists. The rule declares a default, and the agent returns it for a setting the namespace doesn't hold yet.

A code rollback can bring back code that reads an old setting. So a setting is removed in two steps. First the code stops reading it, and only once that deploy has settled is the setting deleted.

Some switches can't be undone by a setting, such as one that turns on a new data format. Its rule marks it, and its release needs a second approval even outside production.

### Services with a few instances {#small-services}

A service with three instances can't send a twentieth of them anywhere. Its first wave is one instance. Comparing one instance with two is weak, since noise looks like a signal. So a small service gets a longer check per wave, and leans on hard signals, such as crashes and agents refusing a change, rather than error rates.

### A library or a sidecar {#sidecar}

The agent here is a library, so each language the company uses needs one. The other way is a **sidecar**: a small process that runs beside each service and does one job for it. It holds the stream, and writes the current set to a local file that the service reads.

A sidecar is one piece of code for every language. But the service must still swap sets whole, by reading a new file in one step. And only code inside the process knows when a request starts, so it can hand each request one set. A common mix is a library for the main languages, and a sidecar for the rest.

### Several regions, and switches for some users {#other-ways}

With several regions, each runs its own distribution service. A rollout then treats regions as waves: the first wave in one region, then that region, then the next region.

A region may need its own value, such as a nearby address. Keep that as a layer: a small namespace per region that overrides a few settings of the main one.

A **feature flag** is a setting that turns a piece of code on or off. A flag for everyone fits here as it is. A flag for some users, such as a tenth of them, starts to need user groups and measurement. That's an experiment system, which we left out.
