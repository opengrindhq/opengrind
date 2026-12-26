## The question {#question}

A company wants to break parts of its live systems on purpose, so its engineers find weak spots before customers do. Design the platform that runs these experiments. It must touch only what a team approved, stop at once when asked, and stop on its own when customers are hurt.

{{figure: question}}

We'll follow one experiment. Maya works on Checkout, the service that takes orders in an online shop. Checkout calls another service, Recommendations, to fill the "you may also like" box. Maya believes that if Recommendations gets slow, Checkout gives up on the box and still takes the order.

To find out, she'll make those calls {{delay_s}} slower on one real server, on Tuesday at 14:00. The delay is on, and then something else breaks. Who takes the delay away?

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Why break the live shop, and not a test copy? | Teams try it in the test copy first. Only the live one has the real traffic, settings and customers. |
| What kinds of faults? | Slow or failing network calls, and stopped servers. More can come later. |
| How fast is "at once", when someone presses stop? | A couple of seconds for a server we can reach. Even one we can't reach is back to normal within about {{yes_s}}. |
| What does "only what a team approved" cover? | We never touch a server its owner didn't approve. If the harm spreads to a service that calls the approved one, we must see it and stop. |
| How quickly must it stop on its own? | Within about {{promise_s}} when customers are badly hurt. Milder harm may take a little longer. |
| Who sees the results? | Every engineering team, not only the one that ran it. |

So it must do four things:

- Let a team write down an experiment, get it approved, and run it now or on a schedule.
- Put faults only on approved servers, and on no more of them than agreed.
- Stop when customers are hurt, and when a person says so.
- Save what each run found, and share it.

And one promise covers the platform itself. If any one part of it fails, the fault ends by itself, or its server stops getting shoppers.

We're not building the metrics system, which collects counts from every service. We only read it. Nor are we testing against attackers.

## The numbers that matter {#numbers}

Checkout runs on {{servers}} and gets {{checkout_rate}}. Each request is a shopper placing an order. How bad is it if Maya is wrong?

Then every request waits for the slow reply before it finishes. A server works on a request with a thread, and each has {{threads}}.

Held for {{delay_s}} at a time, they finish {{served_rate}}. But {{server_rate}} arrive. {{fig:full-threads}} shows what happens to the rest.

{{figure: full-threads}}

One order in five is turned away, and the shopper sees "try again". Two numbers follow.

- **{{lost_all_minute}}** in one minute, if every server is slowed. So we never start with every server.
- **{{lost_one_minute}}** in one minute on a single server. That's small, but they're still people. So a fault has to end in seconds, and not when somebody notices.

{{all-numbers}}

## Step 1: Run one planned fault {#write-it-down}

Maya could log in to a server and type a command that slows its calls. Nobody else would know, and nobody could say afterwards whether it went well.

> Think first: What does Maya have to write down before we let her slow a real server?

She writes a plan with four parts, as {{fig:plan-card}} shows.

{{figure: plan-card}}

The last part matters most. It's Checkout's **steady state**: how a service behaves when all is well, in numbers you can check. For Checkout, that's the share of orders that go through.

On an ordinary day about {{normal_failed}} fail, so Maya writes "at least {{stays_true}}". Without that line, nobody can say what the run found.

```json
POST /plans
{
  "fault":  {"kind": "delay", "calls_to": "recommendations", "seconds": 2},
  "target": "checkout-7",
  "start":  "Tuesday 14:00",
  "minutes": 10,
  "stays_true": "at least 98 in 100 orders go through"
}
```

An experiment service takes the plan and saves it in a database. Now someone has to carry it out.

That's the agent, a small program on each server. It keeps asking the service, "any work?" At 14:00 it hears yes, and adds the delay. The first time it asks after 14:10, it's told to undo it.

The delay goes on Checkout's own outgoing calls. Slowing Recommendations itself would hurt every service that calls it.

The cost is a program on every server with the right to change its network. So the agent knows a short, fixed list of faults, and never runs a command someone typed. And because it always does the asking, it has no open port that a stranger could send orders to.

This works when everything works. But the undo at 14:10 is one more message, and it has to arrive.

## Step 2: Make a fault end on its own {#runs-out}

At 14:04, the network between our service and checkout-7 breaks. Shoppers still reach the server. We don't. At 14:10 the undo never arrives, and the delay stays on.

> Think first: The network to checkout-7 is down, and the delay is still on. How can it end without a message from us?

| Option | Verdict |
|---|---|
| Send the undo again and again until it arrives | Breaks: the server may be cut off for an hour, and shoppers are hurt all that time |
| Give the agent a timer for the planned end | Works at a cost: it does end at 14:10, but if things go badly at 14:04, nobody can end it sooner |
| Turn it round: the fault goes on only while the agent keeps hearing yes | Our pick |

The agent doesn't wait to hear "stop". It needs to keep hearing "go on". While the delay is on, it asks every {{ask_s}}, "may I go on?" Each yes lasts {{yes_s}}. When the last yes runs out, the agent takes the delay away by itself, without talking to anyone.

A permission that runs out unless it's renewed is a **lease**. {{fig:yes-timeline}} compares it with waiting for an undo.

{{figure: yes-timeline}}

The last yes came at 14:04:00, and the network broke a second later. The next four questions got no answer. At 14:04:10 the yes ran out, and the delay was gone.

Why not a shorter yes? Because questions get lost on an ordinary day too. This one rides out three lost in a row, since the fourth can still be answered in time.

The agent counts with its own clock, from the moment it sent the question. So a slow reply can't stretch a yes. And it counts the seconds that pass, not the time of day, so a server whose clock is set wrong still ends on time.

Now a broken network, a crashed service and a dead database all have the same result: no yes, so the fault ends. And it stays off. When the network comes back, the agent only reports what it did.

The cost is that a short problem on our side ends a good run too. For a system that does harm on purpose, that's the right way round.

But the agent itself now ends the fault. So everything depends on the agent being alive.

## Step 3: Undo it even when the agent dies {#undo-first}

The agent crashes at 14:02. The delay is a rule inside the server's operating system, which sends all its network traffic. So the rule stays after the program that made it is gone. Nobody is left to count the seconds.

> Think first: The agent crashes while the delay is on. Who takes the delay away, and how do they know it's there?

The next agent does. A server's operating system already has a service manager, a program that restarts other programs when they crash. It starts a new agent within a second or so. But a new agent remembers nothing.

So before the agent changes anything, it writes how to undo it in a small file on the server's own disk. That's an **undo log**: how to undo a change, written on disk before the change is made. Only when the disk has it does the agent add the delay.

The first thing a new agent does is undo everything in that file. It never carries on with the run. It doesn't ask our service either, since the server may be cut off from us at that very moment.

{{figure: crash-points}}

{{fig:crash-points}} lists the agent's four moves and a crash after each of the first three.

1. After writing the undo: the new agent removes a delay that was never added. That changes nothing.
2. After adding the delay: it removes the delay.
3. After removing the delay: it removes it again. That changes nothing.

The order matters. If the agent added the delay first, a crash before the write would leave a delay that nobody knows about.

An agent can also hang: it's still running, but does nothing. So it tells the service manager "still here" every second. After {{hang_s}} without that, it's killed and restarted.

Two cases are left. Perhaps no agent can come back, because its disk is broken. Or the agent is fine, but its undo fails with an error. Either way the delay is still on, so we act from outside.

An agent says "gone" only after it has looked and found no delay. If {{confirm_s}} pass after a server's last yes without that word, the server is taken out of the load balancer, the machine that decides which server each shopper reaches. An agent that reports a failed undo doesn't wait that long: its server is taken out at once.

The fault may still be there, but no shopper reaches it. We do this last because it costs a working server. Whoever is on call is told, and the server goes back in once its agent says "gone".

The cost is that every kind of fault needs an undo that's safe to run twice. Stopping a server has no undo at all, so it gets its own rules in Go deeper.

With any one part broken, the fault now ends, or its server gets no shoppers. A dead agent while our service is down too is two failures at once. This design doesn't cover that, and a person has to.

And nothing yet makes sure that a fault starts on the right server.

## Step 4: Touch only approved servers {#approved}

Servers come and go. So Maya's plan now names the service, Checkout, and we look up its servers when the run starts.

But our list is a day old. Last night, checkout-17 was handed to Payments. We're about to slow a server that takes card payments.

> Think first: Our list of Checkout's servers is a day old, and one of them now belongs to Payments. What stops us from slowing it?

| Option | Verdict |
|---|---|
| Check the approval when Maya saves her plan | Breaks: servers change hands between saving and running |
| Check it in the experiment service as the run starts | Works at a cost: one bug or one old list there still reaches any server in the company |
| Check again on the server, with a proof the experiment service can't make | Our pick |

Start with who may say yes. Checkout's owner approves a scope, a few lines that say what's allowed: which service, which faults, how many servers, which hours. Nothing is approved until its owner says so.

An approval service keeps the scopes. For each server in a run, it checks the scope and signs a small note: this run, this server, this service, this fault, until this time. That's a **signed token**: a note that anyone can check and only its signer can make. The experiment service passes a token on but can't make one, so a bug there can't invent an approval.

The agent adds a fault only if the token is signed, still in time, and names this server and the service it runs.

How does it know which service that is? Not from our list, which is what went wrong. The tool that deploys services writes it in a file on the machine, and the agent reads that file. The file can't be a day old, because the same tool changes both.

{{figure: wrong-server}}

In {{fig:wrong-server}}, both tokens say Checkout, because both came from the old list. The file on checkout-17 says Payments. So its agent refuses, and the run goes on without it.

A token ends at a time of day, so here the server's clock matters. Our service sends the time with each answer, and an agent whose own clock is far off refuses to start.

The cost is one more service, with a signing key to guard.

A scope limits what we touch, not who gets hurt by it. Checkout is approved, and "Checkout" is still all of its servers.

## Step 5: Start with one server {#small-first}

Suppose Maya is wrong, and the delay goes on every Checkout server. One minute fails {{lost_all_minute}}. On one server, it's {{lost_one_minute}}, as {{fig:minute-lost}} shows to scale.

{{figure: minute-lost}}

> Think first: Maya may use any of Checkout's {{servers}}. How many should the first run slow?

One. How much gets hurt if we're wrong is the **blast radius**. Start with the smallest that can teach us something, and grow it only after a good result.

So a run goes in rounds. The first slows one server, the next two, and the last four. Each lasts {{round_min}}, and one bad round ends the run.

A token is good for one round. When its time is over, the agent removes the delay, even if yeses still come. The next round needs new tokens.

The servers are picked at random, so we don't test only the ones we know. The first pick is checkout-7.

{{figure: rounds}}

Checkout's owner set a ceiling in the scope: at most {{ceiling}} slowed at once. But two teams could each ask for four at the same moment. So each token takes one of four places, and the approval service counts the places taken, over every team's runs.

It counts and signs in one database transaction, a group of steps that happen together or not at all. So two runs can't both take the last place.

When does a server give its place back? When its agent says the fault is gone. But a dead server never says so. So a place is also free once the load balancer says the server is out, since no shopper reaches it then. It gets no new token until its agent is back and the fault is gone.

The cost is time: three rounds in place of one. And trouble that shows only when many servers are slow at once won't show here. Going past the ceiling needs a new approval.

Someone has to watch each round, and decide whether the next may start. For now it's Maya, with a graph open.

## Step 6: Stop when customers are hurt {#halt}

Orders start to fail, and Maya is in a meeting. The yes from step 2 keeps coming. So far, all it means is that our service is up.

> Think first: Nobody is watching the graph. What has to be true for an agent to get its next yes?

Customers have to be fine. So change who gives the yes.

A halt checker looks every {{look_s}} at the share of requests that fail. Harm spreads first to whoever calls the broken service. So each run has a watch list: the target and every service that calls it.

For Maya, that's Checkout and the Website. A plan can add more, such as a database Checkout shares.

Each service on the list has a limit. Most already have an **SLO**, or service level objective: the share of requests that must succeed. The run's limit is stricter, so we stop well before that promise is broken. For Checkout, it's {{halt_limit}} failed.

While every service is under its limit, the checker writes a new yes in the database, good for {{yes_s}}. Over a limit, it marks the run stopped. The experiment service reads that row and passes the yes on when an agent asks.

```sql
-- the halt checker, each time it looks and all is fine
UPDATE runs SET yes_until = now() + interval '10 seconds'
WHERE id = 81 AND state = 'running';

-- the experiment service, when an agent asks
SELECT least(yes_until - now(), interval '10 seconds') AS time_left
FROM runs WHERE id = 81 AND state = 'running';
```

An agent gets only the time that's left of the checker's yes, never a fresh {{yes_s}}. If the checker dies, the fault is gone {{yes_s}} after its last write, not twenty. The database's clock decides how much is left.

What's left can be up to {{look_s}} short of a full yes. So an agent now rides out two or three lost questions, not always three.

| Option | Verdict |
|---|---|
| Alert Maya, and let her decide | Works at a cost: a person takes minutes, and shoppers fail all that time |
| A checker that sends "stop" when the numbers are bad | Breaks: if the checker or the metrics are down, no stop is sent, and the fault goes on unwatched |
| A checker that gives the yes, and gives none when it can't see | Our pick |

Missing counts, or old ones, are bad counts: no yes. {{fig:who-says-yes}} breaks the chain at each link, and every break ends the same way.

{{figure: who-says-yes}}

The checker holds back the yes in three more cases. An hour the owner didn't approve. An open incident, when on-call needs one problem and not two. A new version going out to Checkout, whose own mistakes would look like the fault's.

The cost is that one bad minute in the metrics system ends every run. A run also stops for trouble it didn't cause, so its result must say which it was. And harm two calls away isn't seen unless the plan adds that service.

Now replay Maya's run on one server. Nothing stops. One order in five fails there, and the checker says yes for the whole round.

## Step 7: Find the harm the average hides {#control}

checkout-7 fails {{target_failed}} of its requests, and the other servers hardly any. Over all of Checkout, that's {{overall_failed}}. The limit is {{halt_limit}}.

> Think first: One order in five fails on checkout-7, and Checkout's total barely moves. What should the checker compare instead?

Compare servers with servers. The untouched servers run the same code, and get the same kind of traffic in the same minute. They're the **control group**: the ones left alone, to compare with. {{fig:hidden-harm}} puts the two side by side.

{{figure: hidden-harm}}

So the checker gets a second rule. The slowed servers may fail at most {{gap_limit}} more of their requests than the untouched ones. That is, 6 in a hundred if the others fail 1. Both rules look back over the last {{gap_window_s}}.

Keep the first rule, because the gap can miss harm too. A fault may overload a database that every server uses. Then both groups fail alike, and only the total goes up. Either rule ends the run.

{{figure: two-days}}

{{fig:two-days}} shows why we need both. On the first Tuesday, the gap is wide and the total looks fine.

On another day, the card company has trouble and every server fails 4%. There's no gap, so the delay isn't blamed. The total ends the run. Its result is "couldn't tell", because a day this bad hides whatever the delay did.

How long does the first Tuesday take? The threads fill within {{delay_s}}. Then ten orders arrive each second and two are turned away.

The gap passes its limit after {{extra_needed}} more than usual, about nine seconds in all. The counts take up to {{report_s}} more to reach the checker. That's given, since we don't own the metrics system.

Add the checker's next look and the agent's next question. The delay is gone in about {{auto_stop_s}}. On a server that's cut off at the wrong moment, the last yes has to run out, and it takes about {{cut_off_stop_s}}. {{fig:stop-seconds}} lays the parts end to end.

{{figure: stop-seconds}}

Both are inside the {{promise_s}} we promised for heavy harm. About {{shoppers_hurt}} were turned away. That's the price of testing in the live shop, and it's why the first round is one server.

Milder harm takes longer to add up. If the gap is only just over the limit, nearly the whole window has to fill first. That's about {{mild_stop_s}} until the delay is gone, or {{mild_cut_off_s}} if the server is cut off.

A smaller gap never stops a round. So when a round ends, the checker compares the two groups once more, over the whole round. Many more requests allow a stricter limit: a gap over {{round_gap}} ends the run here, and only a clean round starts the next.

So Maya was wrong, and now she can see why. Checkout keeps its connections to Recommendations open and reuses them. Her timeout, the longest it will wait, covered opening a connection and not waiting for the reply. She fixes it.

Next Tuesday, no request fails. But something is wrong that no count shows.

## Step 8: Stop when a person says so {#stop-now}

It's 14:26 the next Tuesday, in the third round, and four servers are slowed. Checkout gives up on the box in time, and every order that's sent goes through. But Lena, on call, hears from shoppers. On phones, the empty box covers the Pay button.

> Think first: Lena presses stop, and one of the four servers can't be reached. What does the button have to do?

It changes one thing: the run's state in the database goes from running to stopped. Anyone may press it, with no approval, because stopping is always the safe choice.

We don't have to find the servers. Each agent asks within {{ask_s}} and gets a no. One that can't ask ends by itself when its last yes runs out, within {{yes_s}}.

{{figure: stop-reach}}

In {{fig:stop-reach}}, three servers are clear by 14:26:02. The fourth, checkout-31, is cut off, and it's clear by 14:26:10. The page says "gone" for a server only when its agent has said so. Until then it names the server, and {{confirm_s}} after its last yes the load balancer drops it, as in step 3.

| Option | Verdict |
|---|---|
| Send a stop to every agent | Works at a cost: it saves a second, but some messages get lost, so we'd need the yes that runs out anyway |
| Change one row that every agent asks about | Our pick |

A stop can't be taken back. {{fig:run-states}} has no line from stopped to running. The checker may write a yes only where the state is still running, in the same update. So a late yes can't revive a stopped run.

{{figure: run-states}}

A second button stops every run in the company. It's one more row, read with every yes. A switch that stops everything at once is called a **kill switch**. An owner who takes back an approval stops their runs the same way.

What if the database is down when Lena presses? Then no new yes can be written either, so the last one runs out within {{yes_s}}. The experiment service reads the row for every question and never repeats an old answer. It tells Lena her stop wasn't saved.

The database has a spare copy on a second machine, which takes over if the first dies. A saved stop must not get lost then, so it's on both before Lena sees "stopped". And the spare's clock may be a little behind, which makes a yes look longer. So the service never passes on more than {{yes_s}}.

The limit of any stop is that it only means "do no more harm". A server that was shut down still has to be replaced.

Lena could stop this run because she knew about it. What if two runs hit the same shoppers?

## Step 9: Keep two runs apart {#safe-moment}

Omar owns Recommendations. His run stops one of its servers, also on Tuesday at 14:00.

Each run is safe alone. Together, Checkout makes slow calls to a service that's a server short. If orders fail, nobody can say which run did it.

> Think first: Maya tests Checkout and Omar tests Recommendations, both at 14:00. What must the platform make sure of before it starts either?

That no service is in two runs. Until now, runs simply started on time. Now a scheduler looks for runs due in the next minute, and takes a lock for each service on the run's watch list. A **lock** is a row that only one run can hold.

{{figure: two-runs}}

In {{fig:two-runs}}, Maya's run needs Checkout and the Website, which calls it. Omar's needs Recommendations and all its callers, and Checkout is one of them. Both need Checkout. Maya's run gets it first, so Omar's takes nothing and tries again at its next time.

A run takes all its locks and becomes "running" in one transaction, or it takes none. Looking first and taking after isn't enough: both could look at the same moment, see nothing, and start.

| Option | Verdict |
|---|---|
| One run at a time in the whole company | Works at a cost: simple, and right for the first months, but later teams with nothing in common wait for each other |
| Lock only the target | Breaks: Maya's target is Checkout and Omar's is Recommendations, so both would start |
| Lock everything on the watch list | Our pick |

The locks don't start a fault. The run still needs its first yes, and during an incident none comes. After a minute without one, the run is over before it touched a server. It gives the locks back, and the plan waits for its next time.

Otherwise the locks are given back when every server is clear. As in step 5, that means its agent has said so, or the load balancer has it out. So a dead server can't hold Checkout's lock for ever. If neither answers, the person on call checks the server and clears it.

The cost is a list of who calls whom, and it can be wrong. It also looks only one call away, so two runs further apart can still meet. Then the halt checker is what stops them. And the Website calls many services, so it's on many lists, and those runs take turns.

Maya's run found a real problem. So far, only Maya knows.

## Step 10: Share what each run found {#results}

Four other services call Recommendations with the same kind of timeout. If only Maya learns that it doesn't cover the reply, each of them finds out in its own outage.

> Think first: Maya's run was halted after a few seconds. What should another team be able to learn from it a month later?

What was tried, what happened, and why. All of it is worked out from records, not from what someone remembers.

During the run, each start, stop and confirmation is added to its history. Lines can be added there, but never changed. So are the counts of both groups, each time the halt checker looks. The metrics system keeps fine detail for only a few weeks, so a link to its graphs would soon show nothing.

When the run is over, a small background program, the report worker, reads the history and gives one of three answers:

- **Held.** Every round ran to its end, and none had a gap over its limit.
- **Didn't hold.** The gap ended it, during a round or after one. Or a person stopped it and said what they saw.
- **Couldn't tell.** Our own platform failed, there were too few requests, or a total passed its limit with no gap. This is never a pass.

That total may be Checkout's or a caller's, such as the Website's. The delay may still have caused it, so the page names the service, and Maya looks into it before the next run.

{{figure: result-page}}

{{fig:result-page}} is the page of Maya's first run. The halt is the finding.

Any team can search these pages, by service or by fault, on the experiment service. The result also goes to the team's chat. If the answer is "didn't hold", it becomes a task for the service's owner.

And the plan runs again every week. {{fig:week-by-week}} shows Maya's first four.

{{figure: week-by-week}}

If a later change breaks the timeout again, we find out within a week, on a few servers.

The cost is that each weekly run is a small risk taken again. And someone has to own the tasks, or the page is only a list.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is a normal one: the first round of Maya's run, on the third Tuesday.

{{figure: flow-run}}

When the last round is over, the report worker writes the result.

The second is a stop. When the halt checker stops a run, it writes the same row, and all that follows is the same.

{{figure: flow-stop}}

When every server is clear, one way or the other, the locks are given back. Here's what is kept where.

{{figure: stores}}

## In the interview {#interview}

Spend your time on how a fault ends. That's where the interviewer will push. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: which faults, how fast a stop, what "approved" covers |
| 10 | Steps 1 to 3: the plan, the yes that runs out, the crashed agent |
| 8 | Steps 4 and 5: approval checked on the server, small rounds |
| 14 | Steps 6 to 8: the halt checker, the comparison, the stop button |
| 8 | Steps 9 and 10: two runs at once, and the results |

Don't open with traffic sums. Work out what one minute of harm costs, and let that size the first round.

Expect a push on one of these. Each is answered under Go deeper.

- How do you stop a fault that has no undo, such as a server that was shut down?
- What if the fault cuts off the agent's own questions?
- How do you know the gap isn't chance?
- What if the agent is the thing that breaks production?
- How do you know the stop works, before the day you need it?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one fault and one message to undo it, and broke each part in turn.

1. A plan says what to break, and what should stay true.
2. A lost undo: the fault needs a yes that runs out.
3. A dead agent: the undo is on disk before the fault.
4. A server that changed hands: its own agent checks a signed token.
5. A wrong guess: one server first, then two, then four.
6. Nobody watching: a checker gives the yes only while customers are fine.
7. Harm that hides in the average: compare with the untouched servers.
8. Harm that no count shows: anyone can press stop.
9. Two runs at once: locks on every service in the watch list.
10. A finding only Maya knows: a result worked out from records, and run again each week.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Faults that have no undo {#stopped-servers}

A delay can be taken away. A stopped server can't be un-stopped by an agent that stopped with it. So the rules move to before the fault.

The agent asks for a yes just before it shuts the server down. After that, nothing can run out. So "stop the run" can only mean "stop no more servers", and the page says so.

Each stopped server keeps its place under the ceiling until its replacement passes its health check, a test request that shows it's working. And the run stops one server at a time, as {{fig:one-by-one}} shows.

{{figure: one-by-one}}

If a replacement never comes up healthy, the run ends there, with one server missing.

### Cutting a server off on purpose {#network-cut}

Some teams want to test a server that loses its whole network. But that also blocks the agent's questions. Its yes runs out, and the test ends after {{yes_s}}, before it shows much.

There are two ways out. The first leaves one path open: the agent's own calls to the experiment service. {{fig:open-path}} shows it. The stop button still works. The test is a little less real, because one address still answers.

{{figure: open-path}}

The second blocks everything, and the owner approves one longer yes in advance, say for two minutes. Then nobody can end it early, and the approval must say that in plain words. Use the first unless the open path would hide what you're looking for.

### How sure is the comparison? {#how-sure}

One server gets few requests, so chance alone makes a gap now and then. How often would a healthy server be stopped?

In {{gap_window_s}}, checkout-7 usually has {{window_usual}}. The gap rule stops the run at {{window_limit}}. {{fig:gap-noise}} shows how far apart those are.

{{figure: gap-noise}}

If failures come one at a time, chance reaches that limit in fewer than one round in a hundred thousand. Real failures sometimes come in clumps, when a server hits a bad patch for its own reasons. Then a good run ends early, which costs us a week.

Over a whole round, there's more to go on. With {{round_requests}}, chance alone passes {{round_gap}} once or twice in a thousand rounds. That's why step 7 uses it as the limit when a round ends.

Two cases need care. The first is a service with little traffic. It may see only a handful of requests in a round, and its answer is "couldn't tell".

And a load balancer may notice the slow server and stop sending it requests. Then no failures come from it, because no requests do. So the checker also gives no yes when a slowed server gets less than half the requests of an untouched one.

### Slow some shoppers, not some servers {#by-request}

One server in Checkout is still a random slice of shoppers. There's a finer way: mark single requests. The Website puts a mark on one request in a thousand, and each service passes the mark on. Any server that sees it slows that request's calls, and no others.

{{figure: marked-requests}}

{{fig:marked-requests}} shows a few marked requests on every server. The first ones can come from test accounts, so no real shopper is touched. The group left alone is every request without a mark.

But one server's threads would never fill up this way. So it shows how a slow call looks to a shopper, and misses the harm that Maya found.

It also needs a library inside every service. Start with servers, and add this when teams ask for smaller runs.

### Bigger experiments {#whole-zone}

Does the shop survive losing a whole data centre? No single server can answer that.

This is a **game day**: a planned day, with the owners and on-call watching together. The fault is mostly moving traffic, not breaking machines. Traffic leaves the data centre in shares, a tenth first, then more, with the same two rules at each stage.

Two things come before the first share. Check that the other data centres have room for all of it at the day's peak. And write down the undo, which is sending the traffic back. That takes minutes, because the caches there, its copies of ready answers, have gone cold. So the shares go back one by one too.

### The agent is the biggest risk {#agent-itself}

The agent runs on {{fleet}} with high rights. A bad version of it could do more harm than any experiment.

So a new version goes out like any risky change: to a few servers first, then more over some days. It holds a fixed list of faults, limits its own use of memory and processor, and any owner can remove it from their servers.

Idle agents must not flood our service. An agent with no work asks every {{idle_ask_s}}, which is {{idle_asks}} for the whole company. Those can be answered from memory, because a stale "no work" harms nobody.

An agent may hear of a run {{idle_ask_s}} late, so plans and tokens go out in the minute before the start. Only the few servers in a run ask every {{ask_s}}, and only their questions read the database and the row that stops everything.

Taking servers out of the load balancer is a risk too. If our service was down for a while, every server in a run looks silent when it comes back. So it waits a full {{confirm_s}} after its own start before it judges anyone.

### Testing the platform's own stop {#test-the-stop}

Every promise here is about what happens when something fails. Those paths hardly ever run, so they can break without anyone noticing.

So once a day the platform runs an experiment on itself. On a few spare servers with no shoppers, it adds a harmless delay. Then it breaks one thing: it cuts the network, kills the agent, makes the undo fail, holds back the counts or presses stop. And it measures how long the delay stays on.

If any of them takes longer than promised, no new run may start until someone has fixed it.
