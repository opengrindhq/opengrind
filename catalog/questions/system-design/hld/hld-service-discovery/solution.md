## The question {#question}

A company's backend is split into services: small programs that call each other over the network. Each service runs as many copies, called instances, on many machines. Instances come and go all day. Design the system that tells one service where another is running right now.

We'll follow one pair. The orders service calls the accounts service to learn who a customer is.

{{figure: question}}

Keeping a list of addresses is easy. The hard part is every moment the list is wrong. An instance loses power without a word. Another runs, but can't do its work yet. A caller holds an old copy.

So we'll start with a plain list, and fix one such moment at a time.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many instances are there, and how much do they call each other? | {{services}} with {{instances}}, in one region of three zones. At peak they make {{calls}}. Accounts takes {{accounts_calls}} of those, and a call to it takes about {{call_ms}}. |
| How often do instances come and go? | All day. An instance lives about {{life_h}}. A rollout, which puts out a new version, replaces every accounts instance in {{rollout_min}}. |
| How soon must a dead instance be off the list? | Within about half a minute, on a normal day. But a new call shouldn't fail because of it, even before that. |
| How soon should a new one get calls? | Within about {{hear_s}} of being ready, and never before. |
| If callers can't reach the registry, which matters more: a fresh list, or calls that keep working? | Calls that keep working. A list that's a little old is fine. |
| Can every service link a library we give them? | Nearly all. A few old ones need another way in. |

A zone is a separate building with its own power and network, so one can fail while the others run. The registry is the part we're about to build: whatever keeps the list.

So it must do four things:

- Let an instance add itself when it can work, and leave without failing a call.
- Take an instance that died off the list.
- Give each caller the current list of every service it calls.
- Keep calls working when the registry, or its link to a zone, is down.

And finding an address must not cost a network trip during a call.

We're not building the balancing of requests from outside the company, the tool that deploys services, or a check that a service's answers are right.

## The numbers that matter {#numbers}

Three numbers steer the design.

- **{{calls}}** between services. That decides whether a call can stop to ask the registry for an address.
- **{{registry_bytes}}** for the whole list, one short row per instance. It fits in one machine's memory, so we never split it. More machines will only be there to survive a failure.
- **{{accounts_instances}}** of accounts, the service nearly everyone calls. That decides how much a rollout has to tell everyone.

{{all-numbers}}

## Step 1: Keep one list of who runs where {#one-registry}

One caller, orders-3, needs an accounts instance. It can't have the addresses written in its code. Every rollout gives accounts a whole new set of them.

> Think first: accounts has {{accounts_instances}}, and their addresses change with every rollout. What's the simplest way for orders-3 to find one?

Keep the addresses in one place that instances update themselves. That's a **service registry**: a server that keeps the list of every running instance and its address.

It holds one table, with one row per instance. When accounts-7 starts, it adds its row. When it shuts down, it removes it. Callers ask for a service by name.

```text
add     accounts  accounts-7  10.0.1.7  zone a     when accounts-7 starts
list    accounts                                   before orders-3 makes a call
remove  accounts-7                                 when accounts-7 shuts down
```

{{fig:rows}} shows a few rows. orders-3 asks for accounts, gets the matching rows, picks one at random, and calls that address.

{{figure: rows}}

A settings file wouldn't do. One rollout changes every accounts address, and the file is wrong until every caller gets a new one.

The cost is a second trip. Every call now goes to the registry first, and then to accounts. So the registry answers a question for every call in the company.

## Step 2: Stop asking on every call {#every-call}

A lookup before each call means {{calls}} at the registry. One machine answers about {{registry_reads}}. And if the registry is down for a second, so is every call.

> Think first: Every call asks the registry first. How often does the answer really change, and what follows from that?

Hardly ever. Across the whole company, on an ordinary day, there is about {{replaced_rate}}. We ask a million times to hear the same thing.

So each caller keeps its own copy of the lists it needs, in memory and on its disk. A small library inside orders-3 picks an address from the copy, with no network trip. This is **client-side discovery**: each caller keeps its own copy of the list, and picks an address itself.

Every {{poll_s}}, the library asks the registry for anything new, and mostly hears "nothing new". That's {{asks}} in all. {{fig:lookup-load}} shows how small that is.

{{figure: lookup-load}}

If the registry doesn't answer, the library keeps using the copy it has. If orders-3 restarts just then, it reads the copy on its disk.

The library still has to find the registry. That takes a few fixed names in its settings, which no rollout ever changes.

| Option | Verdict |
|---|---|
| Ask on every call, and run ten or more registry machines | Works at a cost: every call still waits for a lookup, and stops when lookups do |
| A load balancer, a server in front of each service that passes each call on | Works at a cost: an extra hop on every call, through machines that can fail too |
| Publish each service as a name in DNS, the internet's own address book | Works at a cost: every language can use it, but some programs keep an old answer long after it expires |
| A copy in each caller, picked from by a library | Our pick |

The cost is that every service must link the library, and a copy can be up to {{poll_s}} old. And the copy is only as true as the registry's list. So far, nothing takes a dead instance off it.

## Step 3: Remove an instance that crashed {#crash}

The machine under accounts-7 loses power. It never runs its shutdown code, so its row stays. Every fresh copy still lists it, as {{fig:truth}} shows.

{{figure: truth@crash}}

> Think first: accounts-7's machine loses power. Who removes its row, and when?

A machine without power can't remove anything. So let silence do it. Registering gives accounts-7 a **lease**: a row that lasts a fixed time, unless its owner renews it.

The lease lasts {{lease_s}}, and accounts-7 renews it every {{renew_s}}. When no renewal comes for {{lease_s}}, the registry removes the row. Only the registry's own clock counts, so a wrong clock on accounts-7 does no harm.

{{figure: lease-clock}}

In {{fig:lease-clock}}, the last renewal came at 14:02:20 and the power went three seconds later. The row goes at 14:02:50, a full lease after that last renewal. How long a crash stays listed depends on when it came between two renewals: from {{removal_min_s}} to {{lease_s}}.

| Option | Verdict |
|---|---|
| Remove a row at its first missed renewal | Breaks: one lost message takes a healthy instance off every list |
| The registry calls every instance to check on it | Works at a cost: as many messages, and the registry must be able to reach into every machine |
| A lease three renewals long | Our pick |

Why three? After each renewal, two more are due before the lease runs out. So one can be lost with no harm. A shorter lease would remove a crash sooner, but also a healthy instance that only paused for a while.

A healthy instance can still freeze for longer than its lease, and lose its row. When it wakes, its renewal is refused, and it registers again.

The registry takes {{renewals}}. It keeps them in memory only, since they change nothing a caller reads.

But a renewal only says that the process is running. It doesn't say it can do its work.

## Step 4: List only instances that can work {#ready}

A new instance, accounts-8, starts, registers at once, and renews on time. But it needs {{warmup_s}} to load its data. Until then, every call to it fails.

{{figure: truth@ready}}

> Think first: accounts-8 is running and renewing, but every call to it fails. What should have kept it off the list?

Its own test. A **readiness check** is an instance's own test that it can do its work, not just that it runs. The instance adds its row only once the check passes. For accounts-8, that means its data is loaded and it can answer a test request. {{fig:start-line}} shows the difference.

{{figure: start-line}}

The check keeps running afterwards. If it fails later, accounts-8 marks its row "not ready", and callers skip it.

What should the check cover? Only what this process owns. Say it also tested the database that accounts uses. One slow database would then mark every accounts instance not ready at once, even for calls that never touch it.

Waiting a fixed minute before registering is a guess. It's too short on a slow day and wasted on a fast one. And it's no help when the instance breaks later.

This has two costs. The instance is its own judge, so it can't see a broken path between a caller and itself. And a check that flips back and forth would keep changing the list. So a row that turned not ready stays so for at least {{lease_s}}.

The list is now right about starts. But a ready instance that dies is still listed for a while, and calls still go to it.

## Step 5: Step around an instance that fails {#failed-call}

Each accounts instance takes {{accounts_calls_each}}. So when accounts-7 loses power, up to {{dead_calls}} can be sent to it before its lease runs out.

> Think first: accounts-7 is dead, but stays listed for up to {{lease_s}}. How do we stop calls failing until then?

The caller is the first to know. orders-3 tries to connect to accounts-7, and nothing answers within {{connect_ms}}. The call itself was never sent, so the library can safely try another instance at once. It tries three at most. {{fig:second-try}} follows one such call.

{{figure: second-try}}

1. The library picks accounts-7 from its copy.
2. It tries to connect. Nothing answers within {{connect_ms}}.
3. It sets accounts-7 aside in its own copy for {{aside_s}}. After that, one call may try it again.
4. It picks accounts-9 instead, and sends the call there.
5. The answer comes back, a little late.

Setting an instance aside after it fails is called **outlier ejection**. It's one caller's opinion, so the caller tells nobody else. If it could take accounts-7 off the registry's list, one caller with a bad network card would remove healthy instances for everyone.

A bad card misleads its own caller too: every instance looks dead to it. So the library never sets aside more than half of a list. When more than half fail, the fault is probably on its own side.

One case is easy to miss. The library usually keeps connections open between calls, to save time. When the power goes, nobody closes them, so the connection to accounts-7 still looks fine. So before using one that has carried nothing for a second, the library sends a ping, a tiny test message. It waits {{connect_ms}} at most for the answer.

That puts one more round trip on nearly every accounts call. A caller makes about {{caller_rate}} to accounts, spread over all its instances. So it comes back to the same connection only about every {{meet_again_s}}. The trip is tiny beside the {{call_ms}} the call takes, so we pay it.

Some calls can still fail. About {{in_progress}} were already on accounts-7 when the power went, and a few more may be written to a busy connection just after. Any of them may have run.

So the library repeats such a call only if the service says repeating it is safe. Otherwise it fails, and the code that made it has to decide.

With so many accounts instances to pick from, the second try does nearly all the work. Setting aside matters more for a small service, where a caller would meet the same dead instance every few calls.

Why not a three-second lease instead? It would take ten times the renewals, and short pauses would remove healthy instances. And calls would still fail for those seconds.

A new call now gets past a crash, {{connect_ms}} late. But copies are still up to {{poll_s}} old, and that's too slow for good news.

## Step 6: Tell callers at once {#sooner}

It's a busy evening. accounts is overloaded, and 50 more instances are ready. We promised them calls within about {{hear_s}}, but callers only look every {{poll_s}}.

> Think first: Fifty new accounts instances are ready, but callers won't look again for up to {{poll_s}}. How do they hear sooner?

Turn it round, and let the registry do the telling. Each caller's library keeps one connection open to the registry, and names the services it calls. When the accounts list changes, the registry sends the new list down every connection that asked for it. That's a **watch**: an open connection on which the registry sends each change as it happens.

{{figure: news-delay}}

While lists change rarely, 99 in 100 callers now hear within {{hear_s}}, as {{fig:news-delay}} shows. When no list changes, nothing is sent. So a caller can't tell a quiet day from a lost message. For now, it also keeps its question on a timer, until step 8 finds something better.

Asking every second would be nearly as quick. One machine can even answer it: {{fast_asks}}. But nearly every answer would be "nothing new".

Nearly every instance calls something, so the registry now holds {{instances}} worth of open connections. One machine can do that. The larger cost is the sending. Nearly every instance calls accounts, so one new list goes to nearly all of them. That's {{one_push}}, more than a second of work for one network card.

For a change now and then, that's fine. But 50 lists in a row would take a minute. So the registry waits {{gather_ms}} after a change, and sends whatever came in that time as one list. Our 50 are ready together, so they go out in one.

A rollout is harder. It changes the list again and again, and step 8 comes back to that.

First, there's a problem at the other end of an instance's life. One that shuts down still leaves in the middle of its calls.

## Step 7: Stop an instance without losing a call {#planned-stop}

A rollout stops accounts-8 while it has {{in_progress}} in progress. If it just exits, they die with it. Over the whole rollout, that's {{rollout_lost}}.

> Think first: A rollout stops accounts-8 while it is answering calls. In what order should it leave?

It should tell people first, and leave last. **Draining** means taking no new work, while finishing the work already there. {{fig:stop-order}} shows the order.

{{figure: stop-order}}

1. accounts-8 marks its row "draining", and callers stop picking it as they hear.
2. It keeps answering for {{drain_s}}, since a late caller hasn't heard yet.
3. Then it refuses new calls with a plain "not taken", and finishes the ones it has.
4. Only then does it remove its row and exit.

Trying again elsewhere, as after a crash, isn't enough here. A call that was already sent may have run, so many can't be repeated.

Is {{drain_s}} long enough? When lists change rarely, yes: 99 in 100 callers hear within {{hear_s}}. During a rollout that isn't true yet, so more callers will come late.

Those late calls are still safe. A "not taken" answer means the call didn't run, and a refused connection means it was never sent. Either way, the library tries another instance.

Each stop takes {{drain_s}} longer, plus as long as its last calls need. Most need well under a second. A call still running after {{drain_max_s}} is cut off, so one stuck call can't hold up a rollout.

There's a second cost. Each replacement now changes the list three times: one instance added, one draining, one removed. And each change goes to nearly everyone, as a whole list.

## Step 8: Send only what changed {#big-rollout}

During a rollout of accounts, its list changes {{rollout_changes}}. The changes come one by one, too far apart to share a list. Each time, nearly every instance gets every row again. That's {{full_push}}, and one machine's network card sends {{card_rate}}.

> Think first: A rollout of accounts would send {{full_push}}, more than the registry's network card can. What do we send instead?

Send a **delta**: only what changed, in place of the whole list. One row to everyone is {{change_push}}, as {{fig:rollout-bytes}} shows.

{{figure: rollout-bytes}}

That's only safe if a caller can tell when it missed one. Otherwise its copy stays wrong, and nothing tells it. So the registry numbers each service's changes in order.

{{figure: missed-change}}

Follow orders-3 in {{fig:missed-change}}. It holds change 41. Then 42 arrives, and it applies it.

Next comes 44, so 43 is missing. It doesn't apply 44, because 43 may be about a row that 44 builds on. It holds 44 back, and asks for everything since 42.

It asks the same way after a lost connection. The registry keeps the last hour of changes for this. A caller further behind than that gets the whole list.

One gap is left. If the lost change was the last one, no later number shows it. So the registry now also sends each caller the latest numbers every few seconds, even when nothing changed.

Those regular messages do a second job: a connection that goes quiet for longer than that is dead, and the caller opens a new one. So the question on a timer can go.

| Option | Verdict |
|---|---|
| Gather for a whole second, then send the whole list once | Breaks: still {{gathered_push}}, more than the card sends |
| Share the sending between several registry machines | Works at a cost: five could carry it, but most of each card would send rows that didn't change |
| Send each change without a number | Breaks: a caller that missed one stays wrong, and doesn't know it |
| Send each change, numbered | Our pick |

Now news is small, even in a rollout, so the promise of {{hear_s}} holds there too.

But one machine keeps the rows and hands out the numbers. When it dies, nobody can join.

## Step 9: Survive losing a registry machine {#registry-dies}

The registry's one machine dies halfway through a rollout of accounts. Calls go on, since every caller has its copy. But no new instance can register, and the copies get older by the minute.

> Think first: The one registry machine dies in the middle of a rollout. What still works, what stops, and how do we fix it?

Run {{registry_machines}}, two, two and one across the three zones. Together they keep one log, a list of changes in order. One of them, the leader, takes every write and gives it its number.

A change counts once three of the five have it. That's a **quorum**: more than half of the machines, enough to make a change count. So we can lose any two machines, or any one zone, and at least one machine left has every change that counted.

{{figure: five-machines}}

All five send changes to callers, so the open connections are shared between them. If a caller's machine dies, its library connects to another, and asks for everything since its last number.

If the leader dies, the others elect a new one, in about {{election_s}}. But only the old leader knew when each instance last renewed. That was in its memory.

So the new leader gives every lease a full {{lease_s}} again. Treating every lease as run out would be a disaster. It has heard from nobody yet, so it would remove every healthy instance at once.

| Option | Verdict |
|---|---|
| One main machine, and a second that takes over | Works at a cost: changes the second hadn't received are lost, and if the two only lose touch, both may take charge |
| Several machines that each take writes, and swap them later | Works at a cost: any machine still up can register an instance, but there's no one order, so our numbers stop working |
| Five machines that agree on one log | Our pick |

Letting several machines take writes is a real choice, and some registries work that way. We can afford one strict order because callers keep copies. Calls don't stop when the registry can't take a write.

What it costs:

- A write waits for three machines to have it.
- For about {{election_s}} after a leader dies, nothing can register.
- A brand-new machine has no copy on its disk. If it starts while the whole registry is down, it waits before its first call.
- An instance that crashed just before the leader did can stay listed for up to {{worst_removal_s}}, not {{lease_s}}. {{fig:new-leader}} shows why. Callers step around it meanwhile.

{{figure: new-leader}}

The registry can lose a machine now. But it can also lose its hearing, and then healthy instances look dead.

## Step 10: Doubt a whole zone's silence {#silent-zone}

Someone changes a firewall rule by mistake. It blocks zone c's instances from every registry machine. So {{zone_instances}} stop renewing at the same moment, though callers can still reach all of them.

{{figure: truth@silent-zone}}

> Think first: Every instance in zone c stops renewing at the same moment. What do you think happened, and what should the registry do?

If the leader does nothing special, then in {{lease_s}} it removes a third of every list. Nothing is wrong with those instances. And the accounts instances left would each go from {{accounts_calls_each}} to {{accounts_calls_after}}. That uses up the room they keep for a zone that really dies.

Think about how things really fail. Crashes mostly come one at a time. A broken link silences thousands together. So when many go quiet at once, the likely fault is the link, and the leader should doubt its own hearing.

The rule is this. An instance is quiet when its renewal is {{overdue_s}} late.

When more than {{pause_line}} of a zone's instances are quiet at once, the leader stops removing that zone's rows. This is called **self-preservation**. It marks each quiet row "unheard", and pages an operator, a person on call.

{{figure: quiet-line}}

{{fig:quiet-line}} shows that it acts in time. A silent zone crosses the line after about {{pause_after_s}}. The first of its leases runs out {{removal_min_s}} after the break. A single crashed machine silences only the few instances on it, far under the line, so step 3 still removes those.

Callers keep using the unheard rows, and find out for themselves which ones answer. Other zones carry on as normal. When renewals come back, the marks go, and each lease starts from full. If the zone is really gone, the operator removes it.

| Option | Verdict |
|---|---|
| Remove them all when their leases run out | Breaks: every list loses a third for nothing, and the instances left take half as many calls again |
| Make every lease ten minutes | Works at a cost: rides out a short break, but every crash stays listed for ten minutes |
| Stop removing when many go quiet together | Our pick |

It has a cost. During the pause, an instance in zone c that really died stays listed, and callers must step around it. A new instance in zone c can't register until the link is back. And callers in zone c work from copies that are getting old.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. The first is a new instance, up to its first call.

{{figure: flow-start}}

1. accounts-8 starts, loads its data, and passes its own check.
2. It registers with the leader, and gets a lease.
3. The change gets the next number, and counts once three registry machines have it.
4. Every registry machine sends that one change to the callers connected to it.
5. The library in orders-3 checks that the number follows its last one, and adds accounts-8 to its copy.
6. It picks accounts-8 from its copy, and calls it directly.

The second is a rollout stopping an instance.

{{figure: flow-stop}}

1. accounts-8 marks its row draining.
2. Callers hear, and stop picking it.
3. It keeps answering for {{drain_s}}, then refuses new calls.
4. It finishes the calls it has, removes its row, and exits.

The third is a crash, seen first by a caller and then by the leader.

{{figure: flow-crash}}

1. The library in orders-3 picks accounts-7, and nothing answers within {{connect_ms}}.
2. It sets accounts-7 aside, and calls accounts-9 instead.
3. The leader hears no renewal for {{lease_s}}, and few others are quiet, so it removes the row.
4. The change goes out with its number, and every caller drops accounts-7.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on the moments the list is wrong. A registry and a copy in each caller take ten minutes. The rest of the round is what happens when an instance, a message or the registry fails. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: how many instances, how often they change, how fast a dead one must go, and what matters when the registry is down |
| 12 | Steps 1, 2 and 6: one list, a copy in each caller, news as it happens |
| 14 | Steps 3, 4, 5 and 7: crashes, slow starts, failed calls, planned stops |
| 13 | Steps 8, 9 and 10: big rollouts, a lost registry machine, a silent zone |

It's fine to tell callers at once as soon as you give them a copy. The steps here wait for a reason to do it.

Expect a push on one of these.

- What happens to calls between a crash and the row's removal?
- How does a caller know it missed a change?
- Why be strict in the registry, when it could always accept a registration?
- A frozen process wakes up after it was replaced. What can it break?
- This time, the zone really lost power. What do callers see?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one list, and fixed one wrong moment at a time.

1. Addresses that change: one registry, where instances add themselves.
2. A lookup on every call: a copy in each caller.
3. A crash: a lease that runs out in silence.
4. A slow start: an instance tests itself before it registers.
5. Calls to a dead instance: the caller tries another, and sets the first aside.
6. Late news: the registry tells callers at once.
7. A planned stop: say so, keep answering, finish, then go.
8. A big rollout: send numbered changes, not whole lists.
9. A dead registry machine: five that agree on one log.
10. A silent zone: stop removing, and ask a person.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Which instance to pick {#which-one}

Picking at random is a fair start. It needs no counting, and over many calls each instance gets about the same number. But calls aren't all the same size, so some instances fall behind.

A better rule is the **power of two choices**: pick two at random, and use the less busy one. The library counts its own calls in progress to each.

{{figure: two-choices}}

In {{fig:two-choices}}, the two picks have 9 and 7 calls in progress, so the one with 7 gets the call. It isn't the least busy of all. But the busiest never wins, and that's what keeps the queues short.

Why not always take the least busy one? Many callers would see the same quiet instance, and all send to it together.

A caller also prefers its own zone, since a call that stays there is quicker. When few instances in its own zone are usable, it sends a share of its calls to the other zones. Otherwise the ones left at home would be buried.

A new instance starts cold, with empty caches. So the library gives it a smaller share for its first half minute.

### A caller doesn't need every instance {#fewer-connections}

Nearly every instance calls accounts. If each kept a connection open to every accounts instance, one accounts instance would hold {{instances}} worth of connections. That's a lot of memory for connections that are mostly idle.

So give each caller a fixed few, say {{subset_size}}. This is **subsetting**. Each accounts instance then holds about {{open_to_each}}.

{{figure: subset}}

The few must be shared out evenly. Random picks would leave some accounts instances with far more callers than others. Instead, put the accounts instances in a shuffled order, and let callers take the next few in turn, by their own number.

If several of a caller's few are gone, it takes the next ones in the order. And with fewer connections, each is used more often, so a dead one is noticed sooner. Most calls still need the ping from step 5, since a few seconds pass between two calls on the same connection.

### An instance that answers, but with errors {#errors}

A bad version of accounts-8 starts, passes its own check, and then fails real calls. It connects fine, so step 5's second try never starts.

One caller can't judge it. orders-3 makes about {{caller_rate}} to accounts, over all its instances. So it meets the same one about once every {{meet_again_s}}. One failed call says nothing.

Many callers together can. Each library sends the registry its counts of calls and errors for each instance, every ten seconds. {{fig:error-counts}} adds up ten seconds of calls to accounts-8.

{{figure: error-counts}}

When many callers agree that one instance fails far more than its neighbours, the registry marks it, and callers skip it. There's a limit: it marks one instance in ten at most. If most of a list looks bad, the fault is probably something they share, such as a database, and skipping instances won't help.

A bad version is a rollout's problem too. So a rollout starts with a few instances, waits for these counts, and stops if they look worse than the old version's.

### An old process wakes up {#old-process}

The name accounts-8 belongs to a place, not to one process. When a process dies, its replacement takes the same name.

Picture this: accounts-8 freezes for longer than its lease. The registry removes its row, and a replacement registers as accounts-8. Then the old process wakes up.

If it renewed "accounts-8", it would keep its replacement's row alive. Worse, if it shut down cleanly, it would remove that row.

{{figure: old-process}}

So each lease has an id of its own, and every renewal and removal carries it. The old process still sends k3, and the row now belongs to k9. The registry refuses it.

Refusing a message from an owner that has been replaced is called **fencing**. On being refused, the old process stops taking calls, and tries to register again as in step 3. But its name is taken now, so it exits.

The caller has the same problem the other way round. orders-3 may hold an old address that now belongs to a different service. So each instance has a certificate, a signed file that proves its service's name. The library checks it when it connects. If the name is wrong, it sends nothing, and tries another instance.

### A leader that is cut off, or frozen {#cut-off-leader}

The five registry machines can split into two and three, with the old leader on the smaller side.

{{figure: cut-off-leader}}

The three choose a new leader. The old one must not go on as if nothing happened. So a leader checks that at least two others still answer it, and steps down if they haven't for a few seconds.

In those few seconds it could still answer a renewal. But it can't remove a row, because a removal is a change, and a change needs three machines.

A machine that can't hear the leader has the same problem in small. Its rows are getting old. So it stops sending to its callers, and they connect to another machine.

A leader can also freeze. Say it stops for forty seconds and wakes up. Every lease now looks run out, though the instances renewed on time and it simply didn't hear them.

So a leader measures the gap between its own ticks. After a gap of more than a few seconds, it acts like a new leader: every lease starts from full. If a new leader was chosen meanwhile, the old one's changes are refused anyway.

### Thousands of callers reconnect at once {#reconnect}

A registry machine restarts, and its {{machine_callers}} move to the other four in the same second. If each asked for the whole accounts list, that's {{reconnect_bytes}}, once. One network card sends that in under a second, and four machines share it.

But callers follow many lists, and a wider fault can bring back all {{instances}} together. Three things keep even that small. Each library waits a random second or two before it reconnects. That's **jitter**: a small random delay, so thousands of machines don't act at the same moment.

Then it asks only for changes since its last number, which is usually nothing. And each registry machine sends a limited number of whole lists at once. The rest wait, and use the copy they have.

One trap is left. A machine that has just restarted may be behind. If a caller holds change 44 and the machine only knows 42, it must not answer "nothing new". It catches up with the leader first, and then answers.

### This time the zone really died {#zone-gone}

Zone c loses power. The leader sees what it saw in step 10, a third of the instances quiet at once, so it does the same thing. The rows stay, marked unheard. Here's what one caller of accounts goes through, if it picks from all zones.

{{figure: zone-gone}}

At first, one pick in three is dead. A second try fails too for {{two_dead}} of calls. All three tries fail for {{three_dead}}, and those calls fail.

The first marks reach the caller after about {{marks_at_s}}. The rest follow one by one, as each instance's renewal falls due and doesn't come. A first try may still pick a marked row, but a second try never does. So fewer calls fail each second, and by about {{all_marked_s}} every dead row is marked and calls stop failing.

If the leader was in zone c, this takes some seconds longer, since a new one has to be chosen and then listen for a while.

The caller also goes one step further. When three unheard instances in a zone fail in a row, it skips all of that zone's unheard rows, and any marked later. Then even its first try is safe from them.

Skipping them is safe because two separate views agree: the registry can't hear them, and the caller can't reach them. When only the registry's link is broken, as in step 10, the calls go through and nothing is skipped.

The instances left now take {{accounts_calls_after}} each, up from {{accounts_calls_each}}. No registry can help with that. So accounts must always run with room to lose a zone.

Where should the line be? {{pause_line}} of a zone is far above any normal day's crashes, and far below a whole zone.

That line can miss a smaller fault. Say a bad library version makes every instance of one small service stop renewing. That's a tiny share of a zone. So the leader keeps a second line for each service, and stops removing when half of one goes quiet together. It applies only to a service with ten instances or more. In a smaller one, a crash or two could be half of it, and step 3 must still remove those.

### Old services, and other regions {#other-callers}

A few old services can't link the library. There are two ways in for them.

A small DNS server can read the same lists as any caller, and answer names from them. The old service asks for "accounts" and gets a few addresses. Its news is slower, and it doesn't set failing instances aside.

Or run a **sidecar**: a helper process beside the service that does the library's job. The old service calls the helper on its own machine, and the helper picks the instance and makes the call. That gives it everything here, for one more process on each machine.

For a second region, run a separate registry there. Each region then keeps working when the other is down. Some services will want to call across, when their own region has no healthy instance. For them, each registry keeps a read-only copy of the other's lists, a little older than its own.
