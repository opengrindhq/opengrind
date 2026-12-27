## The question {#question}

An online shop runs on one shared cluster: 500 machines that run the programs of many teams. A pod is one running copy of a program. Early one afternoon, baskets start to time out.

Ines is on call. Design the system that helps her find the cause fast, and change something without making it worse.

{{figure: question}}

Four services matter here, each run by a different team. Cart keeps shoppers' baskets, and Search finds products. Ledger keeps the accounts. Resizer shrinks the photos that sellers upload.

{{fig:puzzle}} shows one machine, called Ash, at 14:00. It has a pod of each, and its other pods use almost nothing.

Cart is failing and restarting, and Resizer looks healthy. Which of the four should Ines touch? Step 7 answers it.

{{figure: puzzle}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How big is the cluster? | {{nodes}}, and about {{pods}}, from many teams. |
| Do we build new signals, or use what's there? | Use what the cluster and its machines already report. A small program on each machine is fine. |
| How fast must it point at a cause? | Within {{page_target}} of customers being hurt, Ines should have a page with suspects and evidence. |
| May it change the cluster on its own? | No. It suggests a change and checks it. A person says yes. |
| Does every team say how much CPU it needs? | Yes, that's required. But many teams guessed, and never went back. |

So it must do four things:

- tell Ines that customers are hurt, and which services are failing them;
- say whether the trouble is in some machines or in one service;
- name the likeliest cause and its team, with the evidence beside it;
- offer a change, check it first, and undo it if it doesn't help.

It also has to keep working while the cluster it watches is overloaded.

We're not hunting for bugs inside a service's own code, or searching every service's logs. We hand its team the evidence, and link to the logs.

## The numbers that matter {#numbers}

Four numbers decide something here.

- There are {{pods}}. Nobody can read that many by eye, so the system has to cut the list down.
- One saved reading is a sample, and the pods give {{sample_rate}}. One large server can store that, so we never split the data.
- The cluster deletes its own record of what happened after {{event_life}}. So we keep a copy.
- A new machine takes {{node_start}} to join. That's too slow to be the first fix.

{{all-numbers}}

## Step 1: Ask the cluster what's wrong {#ask-cluster}

At 14:00 Ines hears that baskets are timing out. She needs to see the cluster, and the simplest tool is a terminal.

> Think first: Baskets are timing out and you have a terminal. What three things do you ask the cluster first?

A cluster is a set of machines, called nodes. Each node runs pods, many teams' side by side. The cluster's front desk is the **API server**. It knows every node and pod, and every change goes through it.

Ines asks it three things. Who is busy? What restarted? What just happened?

{{figure: terminal}}

The API server doesn't measure CPU itself. A small metrics add-on, which most clusters run, gives it each pod's CPU use. It holds only the current value.

For a cluster of three nodes, this is the whole design. Ines can read three short lists.

Don't restart Cart's pods yet. They come back on the same busy nodes, and what they could have told us is gone.

The cost is that she reads long lists by eye, and each one shows only this moment. She sees Resizer using 10 cores on Ash. Is that a lot for Resizer? The list can't say.

## Step 2: See what was normal before {#keep-history}

Resizer uses 10 cores on Ash. Without the past, Ines can't tell a sudden jump from an ordinary Monday.

> Think first: Resizer uses 10 cores on Ash right now. What do you need before you can call that a problem?

She needs the hour before it. {{fig:before-now}} shows how much that changes.

{{figure: before-now}}

So we add a collector, a program that asks every node for its numbers every {{scrape_every}}. It gets the CPU and memory of the node and of each pod. From the API server, it reads restarts and each pod's record: its node, its service, its team, and how much CPU the team asked for.

It saves all this in a metrics store, a database of numbers over time. One number saved again and again, such as the CPU of Resizer's pod on Ash, is a **time series**.

Does one server hold it all? Each pod gives {{series_per_pod}}, read every {{scrape_every}}. Over all the pods, that's {{sample_rate}}. One large server takes about {{store_rate}}, so we don't split the data.

A second server collects the same numbers for itself, so losing one leaves no hole in the charts.

The cost is that a chart is up to {{scrape_every}} old, and a shorter spike can be missed. And a chart can say that Cart's pods restarted, but not why.

## Step 3: Keep the reasons too {#keep-events}

Three of Cart's pods have restarted. The count is the same for a crash and for a slow answer, so it can't tell Ines where to look.

> Think first: Three of Cart's pods have restarted. The count is the same for a crash and for a slow answer. Where do you get the reason, and how long do you have?

The cluster writes the reason down. It keeps notes, called events, but deletes them after {{event_life}}. That's too soon for a long incident, or for the review the next day.

So a watcher follows the API server and copies three things into an event store:

- events, such as "a check failed" or "no node had room";
- the last reason each pod stopped;
- every change to a service, such as a new version or a new number of copies, and who made it.

Each reason tells Ines where to look next.

{{figure: reasons}}

Cart's reason is "liveness probe failed". A **liveness probe** is a regular check. The node asks the pod "are you alive?", and restarts it if the answer comes too late.

So Cart answered too late. That may be a bug in Cart. But a healthy pod that gets too little CPU also answers late.

Events have a cost: the cluster treats them as extras. A busy node may drop them to save work, so a missing event proves nothing. Read the counts and the reasons together.

Being slow is a symptom, then, not a cause. And Cart's restarts aren't the only ones on the screen.

## Step 4: Start from the customers who are hurt {#failing-calls}

At 14:00 the screen is red all over. Nodes are hot, a dozen services have restarts, and a report job keeps retrying. Most of it hurts nobody.

> Think first: Dozens of lines are red at once. Which should wake Ines, and which should only be there when she looks?

Begin with the harm. {{fig:red-screen}} shows the wall of red, and the two lines that customers feel.

{{figure: red-screen}}

Every customer call comes in through the gateway, the cluster's front door. It already counts calls, failures and slow answers. It counts them for each service, and for the pod that got the call. And it keeps counting when a pod dies.

An alert rule is a check that runs every {{rule_every}}. It reads the last {{signal_window}} of calls from the metrics store, and pages Ines when a service breaks its promise to customers.

An alert like this, on harm and not on a busy machine, is a **symptom-based alert**. A rule also needs enough calls to judge by, so a single failed call pages nobody.

The page names Cart and Search, and says the harm began at 13:58. Hot nodes and restarts page nobody. They wait on the page as evidence.

The next steps add a list of suspects to the page. The rules wait up to {{triage_time}} for it, then send the page anyway, and the suspects follow.

Add up the longest each part takes. A collection takes {{scrape_every}}, the window {{signal_window}}, and the next rule run {{rule_every}}. The suspects and the send add {{triage_time}} each. From harm to page is at most about {{page_delay}}, just inside our {{page_target}}.

The cost is that work with no customer call behind it stays silent. Resizer needs its own promise, such as how long the oldest photo has waited.

Now Ines knows who is hurt, and since when. She doesn't know that Cart did anything wrong.

## Step 5: Tell a node problem from a service problem {#node-or-service}

Cart is slow on Ash and Birch, and fine on Cedar and Elm. The same code runs on all four, so "Cart is slow" isn't the whole story.

> Think first: Cart is slow on two nodes and fine on two others. What would you compare to tell a bad node from a bad Cart?

Compare Cart with its neighbours, the other services on the same nodes. Draw a grid, with a row for each node and a column for each service. Then mark the slow cells.

{{figure: slow-grid}}

Today, two rows are marked. Different teams' services are slow on the same nodes, so look at those nodes.

On another day, one column is marked. Cart is slow on every node, and its neighbours are fine. Then look at Cart: its last release, its own limits, and what it calls.

If every cell is slow, look at something they all share, such as a database or the network.

A new part, the triage service, draws this grid when an alert fires. The gateway's counts say which pod was slow, and the pod's record says which node it's on.

An average would hide all this. Two slow pods and two fine ones average to "a bit slow", and the pattern is gone.

The cost is that a grid needs something to compare. A service with one pod fills one cell, so its neighbours on that node have to decide it. Real grids are also untidy, so the page shows the odd cells too.

The trouble sits on some nodes, Ash among them. But what are those nodes short of?

## Step 6: Find what the node is short of {#what-is-short}

Ash's CPU reads 100%, and Cedar's reads 97%. Both are red on a chart, yet nothing on Cedar is slow.

> Think first: Ash is at 100% CPU and Cedar at 97%. Pods are slow only on Ash. What would you measure to see the difference?

Busy isn't the same as short. A node is short when work is ready to run and has to wait. {{fig:busy-or-short}} shows the two nodes again, with the waiting work drawn in.

{{figure: busy-or-short}}

Linux already measures this, and calls it pressure: the share of time that some work waited for CPU, for memory or for the disk. A small agent on each node reads it, for the node and for each pod, and the collector picks it up.

On Ash, work waits for CPU 45% of the time. On Cedar it's 3%. So Ash is short of CPU, and Cedar is only well used. Work that has to wait because something has run out is called **saturation**.

So don't alert at 90% CPU. Cedar is above that, and hurts nobody.

There's a catch. A pod can have a CPU limit, a ceiling its team set. A pod held at its own limit also waits, even on an idle node.

So the triage service calls a node short only when both are true: it's nearly full, and work is waiting. It also reads how long each pod was held at its limit.

Ash is short of CPU, and four big pods share it. Who took it?

## Step 7: Tell the culprit from the victims {#who-took-it}

Here is the puzzle from the start. On Ash, Cart fails at 4 cores. Resizer looks healthy at 10. Ledger uses the most, 14.

> Think first: Cart uses 4 cores and is failing. Resizer uses 10 and looks healthy. Ledger uses 14. What two more facts about each would settle it?

Look at how each service's use changed, and at what its team asked for. {{fig:who-took-it}} adds both.

{{figure: who-took-it}}

When Ash filled up, Cart fell from 6 cores to 4. It wanted more and got less, so it's a victim, and so is Search. Ledger didn't move. Resizer rose from 3 to 10, past the 5 it asked for.

> Know first: a **CPU request** is what a team asked for, for each pod. The cluster uses it to choose a node for the pod. When a node is full, pods that want more share the spare CPU, roughly in proportion to what each asked for. The limit in step 6 is different: that's a ceiling.

Now the numbers on Ash make sense. Ledger asked for 14 cores, wants no more, and gets them. The other three share the 18 that are left, by what they asked for.

Resizer asked for 5, and Cart and Search for 2 each. That's 9 in all, so each core asked for brings 2. Resizer gets 10, and Cart and Search get 4 each.

Cart had been using 6, but it asked for only 2. The rest was spare CPU that nobody had promised it. Resizer took the spare.

Every simpler rule picks the wrong one:

| Blame | Verdict |
|---|---|
| The one with the most errors | Breaks: that's Cart, whose CPU fell |
| The one using the most CPU | Breaks: that's Ledger, which hasn't changed |
| Whoever is above its request | Breaks: Cart is above its request on every quiet day |
| Whoever grew the most | Breaks: at month's end Ledger climbs from 6 to 14, all inside what it asked for. It takes only what it was promised |
| Whoever grew the most and is above its request | Our pick |

"Before" needs care. We use the half hour that ends ten minutes before the harm began: 13:18 to 13:48. Resizer had begun to climb a little before the harm, and we don't want that in "before".

A release also replaces pods, so the pod on Ash now may have no "before". So compare by service on each node, and count old and new pods together. A service that wasn't on the node counts from 0.

This is evidence, not proof. If a request was a bad guess, the wrong service can look greedy. So the page shows the three likeliest suspects, each with its numbers.

And this is only one pod on one node. Resizer has 40.

## Step 8: Find the service and the team behind it {#which-team}

Resizer runs on 40 nodes, one pod on each. Delete its pod on Ash, and the cluster starts another, on Ash or somewhere else. So the answer has to be about the service.

> Think first: Resizer's pod on Ash is one of 40. How would you check that Resizer as a whole is the cause, and not just that one pod?

Add it up. The triage service makes step 7's comparison on every short node, then adds the growth by service. Resizer comes out first.

Each pod's record also names its namespace, a team's own area of the cluster. Resizer's belongs to the Media team. So the page can name a team to call.

Then test the answer against the nodes that are fine.

{{figure: nodes-with-it}}

In {{fig:nodes-with-it}}, 31 nodes are short, and every one runs Resizer. None of the nodes without Resizer is short. The other 9 that run it had CPU to spare, so Resizer could grow there and hurt nobody.

The second half of that test matters. Every short node also runs the log copier, but so does every healthy one. That tells us nothing.

A service that takes so much of a shared machine that the others suffer is a **noisy neighbour**.

The test needs a clear split. A service that runs on every node leaves no nodes to compare with, so there we go by what came first, as the next step does.

And one thing is still odd. Resizer ran quietly for months. What made it jump today?

## Step 9: Find what set it off {#what-changed}

Resizer used about 3 cores a pod for months. Something changed today, and undoing that is the real cure.

> Think first: You have every change made today, and the minute the trouble began. Which changes could have caused it?

Only those made before it. The event store has every change, with its time. So put the changes on the same clock as the charts.

{{figure: one-clock}}

At 13:52 the Media team released a new Resizer, which makes more sizes of each photo. At 13:54 its CPU climbs, and at 13:56 work waits on Ash. At 13:58 baskets fail.

The latest change on the list came at 13:59, when Search got more copies. An autoscaler made it: a part of the cluster that adds copies when a service is busy. That change came after the trouble, because of it. So "blame the latest change" picks a symptom.

Coming first isn't proof either. On a busy day, three teams may release in the same ten minutes. Then step 8's split tells them apart: which release went to the short nodes, and not to the others?

Ines now has a service, a team and a change. She still has to do something, in a cluster with little room.

## Step 10: Pick the fix that can't spread the trouble {#safe-fix}

The first idea is to empty Ash. But most nodes are nearly as full as Cedar. {{fig:empty-the-node}} shows where Ash's pods go.

> Think first: You know it's Resizer. You could empty Ash, add Cart pods, add nodes, or hold Resizer back. What does each do in a cluster this full?

{{figure: empty-the-node}}

Resizer moves too, and takes the spare CPU on its new node. The shortage moves with it. A pod moves by stopping here and starting there, so Ledger restarted for nothing too.

So act on the culprit, not on its victims. And choose a small change, one that's quick to undo.

| Option | Verdict |
|---|---|
| Empty Ash | Breaks: the shortage moves with Resizer |
| Add Cart pods | Works at a cost: a new one can land on Ash, and there it helps Cart by taking from Search |
| Add nodes | Works at a cost: {{node_start}} to start, and running pods don't move to them |
| Take the release back | Works at a cost: the real cure, but it restarts every copy, and the Media team must say the old version is safe |
| Hold Resizer to what it asked for | Our pick: works in seconds, and restarts nothing |

A new Cart pod can land on Ash because the cluster places pods by what was asked for, not by what is used. On Ash, the four asked for 14, 5, 2 and 2. That's 23 of the 32 cores, so there seems to be room. But a new pod would push Search down to about 3.3 cores.

So we lower Resizer's CPU limit from 16 cores to the 5 it asked for. The node then makes it wait once it has used its 5. That's **throttling**.

{{figure: after-cap}}

Now everyone fits: 14, 5, 6 and 5 make 30 of Ash's 32 cores. The triage service does this sum for every short node before it suggests the cap.

The fix needs a second half. Held back, Resizer falls behind, and its autoscaler would add copies to catch up. Each copy would take spare CPU on another node. So the fix also holds the number of copies where it is.

It has costs:

- Photos wait longer. Sellers see "processing" for a while.
- It's for CPU only. Set a memory limit below what a pod already uses, and the pod may be killed.
- In an older cluster, changing a pod's limit means restarting it. There, take the release back at once.
- On some node, the sum may not fit even with the cap. Then the page suggests cordoning the node, which closes it to new pods, and stopping its Resizer pod. The new one starts elsewhere with the old limit, so cap that one too.

Emptying a node is right in one case: when the node itself is broken. Then the cause stays behind.

Later the Media team takes the release back, with no shopper waiting. But for now all we have is a sum. It could be wrong, and so could the suspect.

## Step 11: Try it on one node, and undo it if it fails {#one-node-first}

If Resizer is the wrong suspect, capping it on 40 nodes at once is a second incident. The fix must not make things worse.

> Think first: You're fairly sure capping Resizer will help. How do you find out without betting all 40 nodes on it?

Try it on one node. Ines presses yes, and a new part, the change runner, does the work. It writes down the old settings, holds the copy count, and caps Resizer on Ash only. Birch stays as it is, to compare with.

A small part that gets a change first, so that a mistake stays small, is a **canary**.

{{figure: trial}}

Judge the trial by the victims. Do Cart's and Search's pods wait less on Ash than on Birch? Have their slow and failed calls dropped there? Each pod takes thousands of calls a minute, enough to tell.

Resizer itself will wait more, because we're holding it back. That's expected.

If the victims are better after {{watch_time}}, the runner caps the other nodes, a few at a time. If they aren't, it puts the old settings back and tells Ines.

Why that long? A change takes about {{settle_time}} to show, and we leave some room. The cap doesn't restart Cart, but a Cart pod may be in the middle of a restart, and has to warm up. Then a full window of calls has to pass, and the collector has to read it.

A pod that keeps failing waits longer before each restart, up to {{restart_wait}}. That can outlast the trial. So the runner judges only pods that are running, Search's too, and doesn't count a pod still waiting to restart as "no better".

The runner caps each pod where it runs. Editing the service's template, the form new pods are made from, would restart all 40. So a new Resizer pod still starts with the old limit, and the runner caps that one too.

Three more rules keep it safe:

- Only one change is open at a time, which means being tried or rolled out. The plans store checks and saves that in a single step. So if two engineers press yes together, one has to wait. Otherwise nobody would know which change helped.
- The plan is saved before anything is touched. The runner at work holds a claim, a note in the plans store that says "I'm in charge", and renews it within {{claim_time}}. If it dies, a second runner takes the claim, reads the plan, and finishes it or undoes it.
- The first runner may only have frozen, and wake up later. So each claim gets a number, one higher than the last. The plans store refuses anything from a lower number.

Pods need that protection too. The runner writes its claim number on each pod, and on the copy count, before it changes them. A new runner first writes its own number on everything in the plan.

Now suppose the old runner wakes with a change half made. The API server refuses a change based on an old copy, so this one fails. The old runner looks again, sees a higher number, and stops.

Once every node is capped, the change is no longer open. It's saved as standing, with the way to undo it. The cap may stay for hours, until the release is taken back, and another fix can start meanwhile. The runner still caps each new Resizer pod.

The cost is time: shoppers on the other nodes wait {{watch_time}} more. If nearly everything is failing, Ines can skip the trial. The page says what she gives up.

One problem is left. All of this ran on the cluster that was overloaded.

## Step 12: Keep the tools up when the cluster isn't {#outside}

Suppose the collector was a pod on Birch, and had asked for too little CPU. At 13:56 it starves, just as Cart does. The charts go blank as Ines opens them.

> Think first: Where should the collector and the stores run, if the cluster they watch is the one that's failing?

Keep the watcher away from what it watches.

{{figure: blank-chart}}

Asking for enough CPU would save the collector from a noisy neighbour. It wouldn't save it when the cluster's own network or API server is in trouble. So the collector, the watcher, the stores, the rules, the triage service and the runners get a small cluster of their own.

On the map below, the boxes marked "in the shop's cluster" stay where they were. Our other boxes move. The outside check belongs to neither cluster.

Things that go down together share a **failure domain**. Our tools and the shop should not share one.

Only the agents stay on the busy nodes, because they measure them. Each has a little CPU set aside. And engineers read our stores, not the API server, so twenty worried people don't load it too.

Who notices when our own tools stop? The alert rules send a signal every minute to a check that runs outside both clusters. When the signal stops, that check pages Ines.

The cost is a small cluster to pay for and look after. And a node in real trouble can still go silent. Then the page says "no data from Birch since 13:57", and never shows a zero. Silence is a clue too.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first goes from failing baskets to a page.

{{figure: flow-page}}

The rules don't wait long for the triage service. If it's slow, the page goes without suspects. A late list is better than a late page.

The second starts when Ines says yes.

{{figure: flow-fix}}

Shoppers' baskets work again as each node is capped. Sellers still wait for their photos until the release is taken back. {{fig:stores}} shows what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on two things: telling the culprit from the victims, and a fix that can't spread the trouble. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how big, which signals, may it act alone |
| 8 | Steps 1 to 3: the terminal, a history, the reasons |
| 10 | Steps 4 to 6: customers first, node or service, what is short |
| 10 | Steps 7 to 9: the culprit, its team, its change |
| 12 | Steps 10 to 12: the safe fix, the trial, tools that stay up |

Don't recite a list of metrics. Say what each one rules out. After every step, the list of suspects should be shorter.

Expect a push on one of these. Each is answered under Go deeper.

- What if it's one bad service, and the nodes are fine?
- What if one node is broken, and no service is to blame?
- What if the nodes run out of memory, not CPU?
- What if the API server itself is overloaded?
- What if nothing changed today?
- Why not let the system fix it alone?

What each level should show:

{{levels}}

## Recap {#recap}

We followed Ines from a complaint to a safe fix, and each stop made the list of suspects shorter.

1. Three questions at a terminal, then a history, then the reasons.
2. Harm to customers decides who gets paged. The rest is evidence.
3. Slow rows mean nodes. A slow column means a service.
4. A node is short when work waits, not when it's busy.
5. The culprit grew, and went past what it asked for. The victim's CPU fell.
6. The nodes without the suspect, and the clock, test the answer.
7. Hold the culprit back, on one node first, and be ready to undo it.
8. The tools live away from the cluster they watch.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### When it's the service, not the node {#sick-service}

Step 5's grid can show one slow column. Then the nodes are fine, and the service is the place to look. {{fig:service-branch}} asks the cheapest questions first.

{{figure: service-branch}}

A service can be held at its own CPU limit on an idle node. The sign is the held-back time from step 6, high on every node. Raise the limit, if its nodes have room.

It can run out of memory at its own limit. The reason says "out of memory", and use climbs to the same height before each restart. Raise the limit to buy time, and give the team the chart. A steady climb usually means a leak.

It may have a bad release. The new pods fail and the old ones don't, so take the release back.

If it's none of these, look at what the service calls. When a database is slow, everything that waits for it looks slow too, with little CPU used. More copies of the service would only send the database more work.

### When the node itself is sick {#sick-node}

Step 5's grid can also show one slow row where no pod grew. Then no service took anything, and the node is the suspect. Check three things:

- Its disk or network. Work waits for the disk, or messages get lost, while the pods do what they always do.
- A program outside the pods. The node uses far more CPU than its pods add up to. Something in the machine's own system has run away.
- Its kubelet, the program on each node that starts pods and reports to the API server. When it's stuck, the node goes quiet, or its pods can't be restarted.

Here, emptying the node is right. In step 10 the cause was a pod, and it moved too. Now the cause stays behind.

Go gently. Cordon the node, so nothing new lands on it. Check that other nodes have room for what its pods really use. Then drain it: move the pods off a few at a time, so no service loses many copies at once.

Last, hand the node to the platform team, who look after the machines.

If many nodes turn sick together, don't drain them all, because there's no room for that. Look for what they share, such as a system update that morning.

### When memory runs out instead {#memory-short}

CPU can be shared thinner, and everyone gets slower. Memory can't. When it runs out, something is killed.

A node that runs low stops some of its pods so the rest can live. That's **node-pressure eviction**. It starts with pods that use more than they asked for. Among those, the least important go first, by a priority each team's pods carry.

{{figure: memory-order}}

If memory runs out too fast for that, Linux kills a program at once. Then the reason is "out of memory", even for a pod under its own limit.

The same rule finds the culprit: who grew, and went past what it asked for. The fix is different, because a tight memory limit may kill the pod. Take the release back if there was one. If not, free some memory.

If the culprit is batch work, such as Resizer, run fewer copies, or pause it. Stopping its pods one by one doesn't help: the cluster replaces each one, perhaps on the same node. For any other service, cordon the short nodes before you stop their least important pods. The new ones then start elsewhere, or wait if there's no room.

### When restarts feed themselves {#restart-loop}

A starved pod answers its check too late, and is restarted. Then it warms up, which burns CPU. Meanwhile fewer copies take the calls, so each of those gets slower too.

{{figure: restart-loop}}

This loop can go on after its trigger is gone. So look at the clock. If waiting began before the first restart, the restarts are a result.

To break the loop, make the check more patient: allow more late answers before a restart. That change does restart the pods, a few at a time, so do it once there's CPU to start them.

Retries feed the loop too: a call that times out is tried again, so Cart gets more calls than shoppers made. Limit retries, and let the gateway turn some calls away early, so the rest succeed.

A liveness probe should ask only "is this program stuck?". A separate check, whether the pod is ready for calls, can take a slow pod out of use without killing it.

### When the cluster's own brain is overloaded {#control-plane}

The API server can be the thing that's overloaded, or the database behind it. A program that lists every pod again and again is a common cause.

Pods that are already running mostly keep serving. But nodes can't report in, so healthy nodes look dead. New pods don't start, and changes don't take.

Three signs tell this apart. The API server's own answers are slow. Many nodes go quiet at once. And customers' calls are mostly fine.

The API server can keep a log of its requests, with who sent each one. Find the sender that grew, just as in step 7, and slow it down there. Our runner can't cap anything while the API server is out. The page says so, and the runner doesn't keep retrying.

Don't restart the nodes that look dead. Their pods are still serving.

### When nothing changed, or the suspect is wrong {#nothing-changed}

Sometimes nobody released anything. Then the culprit is often outside.

- **A real rush of customers.** Calls at the gateway rise first, then CPU, in many services. Nobody is greedy. Add nodes, and pause the least important work until they're ready.
- **A slow leak.** Use rises a little each day, so the half hour before looks normal. The triage service also compares with the same hour last week.
- **Many small growers.** Ten services each grew by one core. The page says no single service explains the growth, and shows the total.
- **Two causes at once.** The trial helps, but only partly. Roll the first fix out and leave it standing. Then run step 7 again on what's left, and try the second fix the same way.

A wrong suspect shows up in the trial. Resizer is capped on Ash, and Cart waits as much there as on Birch. So the runner undoes it, and Ines tries the next name on the list.

### What may act without a person {#act-alone}

We agreed that a person says yes. In time, some fixes could run alone: those that are small, quick to undo, and aimed at batch work. Capping Resizer is one. Emptying a node isn't.

Even then, set limits. Only one change is open at a time, and the runner touches a few nodes, not all. It stops and calls a person when a trial fails. And nothing acts alone when data is missing.

Other programs also change the cluster. A release tool may put Resizer's old limit back, because its files still say 16. So the runner checks that its cap is still there, and tells Ines when something removed it.

A language model can help Ines read. It can turn the evidence into three sentences, each linked to its chart. It shouldn't choose the fix. A wrong guess costs minutes, and the rule in step 7 can be checked by hand.

### Stop it happening again {#prevent}

This began with a guess. Cart asked for 2 cores and used 6. So the cluster thought Ash had 9 cores free, when on a quiet day it had 4.

{{figure: honest-requests}}

Set requests from what each service really uses, measured over a normal week with its busy hours. Ash still fits all four of its big pods, at 30 of its 32 cores. Now Cart's 6 cores are its own share, and Resizer can't take them.

Give each team a **quota**, a ceiling on what all its pods may ask for together. Otherwise everyone asks for too much, and nodes sit idle.

Keep batch work apart. Give Resizer a low priority, or its own nodes, so photos wait before baskets do.

Should every pod have a CPU limit? A limit stops a noisy neighbour, but it also holds a pod back when the node is idle. Many teams set limits on batch work only, and rely on honest requests for the rest.
