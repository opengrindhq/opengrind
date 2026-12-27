## The question {#question}

A shop chain runs thousands of apps. Some are in its own data center in Frankfurt. The rest are on rented servers in Paris, Milan and Virginia, from two cloud companies. Design the system that decides where each app runs, moves it when needed, keeps the company going when a place is lost, and shows everything on one page.

{{figure: question}}

We'll follow one app, Loyalty, which keeps shoppers' points. Asha has 500. Tills in the shops ask Loyalty before they take any off, and so does the online shop, which never closes.

Here's a problem to keep in mind. At 14:02 one day, Paris stops answering. We start Loyalty in Frankfurt, from a copy of its data. But Paris was only cut off, and it's still running.

{{figure: points-twice@cut}}

Both now hold Asha's 500 points. What goes wrong next, and how do you stop it when you can't reach Paris? Step 10 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What counts as a site? | One of our own data centers, or one region of a cloud. We have about a dozen. Each already has a cluster: servers run as one group, by software such as Kubernetes. |
| What do the data rules look like? | Mostly where data may be. Shoppers' data stays in the EU, for example. The legal team writes them. A rule beats price and uptime. |
| When a site is lost, what has to come back, and how fast? | The vital apps, within {{recovery_limit_min}}. The rest can wait for the site, or for room. |
| May an app lose any data? | Never in a move we planned. In a sudden loss, most apps can bear losing the last minute. A few can't bear any. |
| If your system is down, what may stop? | Placing and moving. Nothing that already runs, while its own site is fine. |

The {{recovery_limit_min}} is Loyalty's **recovery time objective**, or RTO: how long an app may be down after its site is lost.

So the system must do four things:

- Place each app in a site its data rules allow, with room for it, at the lowest cost.
- Move an app and its data to another site, and lose nothing.
- Lose any one site, keep the others running, and bring the lost site's vital apps back elsewhere.
- Show on one page what runs in every site, and how old that news is.

There are {{apps}}, and a placement may take a few seconds.

We're not choosing the server inside a site, since its cluster does that. We're not building a database that copies itself, since databases already can. And we don't plan for two unrelated sites lost at once.

## The numbers that matter {#numbers}

These are assumptions, so say them as assumptions. Three of them shape the design.

One sale reads Loyalty's database many times. From another city, those reads take {{road_ms}} on the road alone. So an app and its data belong in the same site.

Loyalty's data takes {{copy_hours}} to copy to another site. So the app must keep running while it's copied.

And the vital apps in Paris, the biggest site, use {{vital_servers}}. If Paris is lost, that much room must be ready somewhere else.

{{all-numbers}}

## Step 1: Place one app {#one-request}

Loyalty's team needs 12 servers. Today they'd learn the tools of all four sites, compare the prices, and pick one by hand.

> Think first: A team needs 12 servers, and four sites have room. What's the least that picks a site and gets the app running there?

One service that knows every site. We call it the orchestrator. The team hands it an **app spec**: a short file that says what to run, on how many servers, and what data it holds.

```text
app:      loyalty
version:  7
servers:  12
data:     shoppers in the EU
```

The orchestrator knows each site's price and free room. It takes the sites with room for 12, picks the cheapest, and asks that site's cluster to run the app.

{{figure: site-choice@one-request}}

The work is split in two. We choose the site. The site's own cluster chooses the servers, and replaces one that dies.

| Option | Verdict |
|---|---|
| Each team picks its own site | Works at a cost: every team learns every site's tools, and nobody sees the whole |
| One big cluster stretched over every site | Breaks: a cluster expects its servers close by, and one cut link leaves the far ones with no manager |
| A cluster in each site, and one service that picks the site | Our pick |

The cost is one more service to run, and every app has to be described in the same way.

For Loyalty, {{fig:site-choice}} makes Virginia the cheapest, at $2,400 a month. But Virginia is in the US.

## Step 2: Never break a data rule {#obey-rules}

Loyalty holds the data of shoppers in the EU, and its rule says that data must stay there. Our orchestrator just sent it to Virginia.

> Think first: Virginia is the cheapest, and the rule forbids it. How should the rule enter the choice?

A tempting answer is to make Virginia look expensive. Add $1,000 to its price, so it costs $3,400. On a normal day that works, because Paris wins at $3,000. Then Paris and Milan fill up.

{{figure: full-sites}}

Frankfurt costs $3,600, so Virginia wins, and the data leaves the EU. A bigger charge only delays this. When all three allowed sites are full, Virginia is the only one left to pick, whatever its price.

So choose in two passes. First remove every site that breaks a rule or has no room. Then rank what's left by cost.

{{figure: site-choice@obey-rules}}

A rule about which places a kind of data may be kept in is called **data residency**. The spec names the kind of data, and the legal team keeps one list of which sites may hold it. App teams can't edit that list. Every decision is saved with the version of the rules it used, so an auditor can check it later.

If no site is left, the app isn't placed. It waits, and the team is told what removed each site: a rule, or a lack of room.

That's the cost. An app can be left waiting while a forbidden site stands empty. It's what the company asked for: a rule beats price and uptime.

With Virginia out, Paris is the cheapest site left. But Loyalty already has a database, and it's in Frankfurt.

## Step 3: Keep an app beside its data {#keep-together}

Say we run Loyalty's servers in Paris and leave its database in Frankfurt. The first sale at a till fails: no answer comes within {{till_limit_ms}}, and the till gives up.

> Think first: Paris is allowed and cheaper. Loyalty's database is in Frankfurt. Can we run just the servers in Paris?

One trip between the cities and back is quick, about {{road_rtt}}. But a sale makes {{reads_per_sale}}: the shopper, her points, the offers she can use. Each waits for the one before. That adds up to {{road_ms}}.

{{figure: many-trips}}

Inside one site the same reads take {{local_ms}}. So place the app and its database as one thing. The orchestrator knows which site holds each app's data, and a site counts only if both the servers and the data can be there.

For an app with no data yet, that changes nothing. For Loyalty, any site but Frankfurt means moving the data first, and we can't do that yet. So Loyalty goes to Frankfurt.

{{figure: site-choice@keep-together}}

| Option | Verdict |
|---|---|
| Servers in Paris, database in Frankfurt | Breaks: {{road_ms}} for each sale, and a cut link stops them all |
| A copy of the database in Paris, only for reading | Works at a cost: most reads are fast, but taking points off must still reach Frankfurt, and the copy can be a little old |
| Servers and data together | Our pick |

This pull has a name, **data gravity**: a large store of data draws the apps that use it to where it is.

It costs $600 a month more than Paris. Here the data decides, not the servers. Next, other teams want the same room in Frankfurt.

## Step 4: Don't promise the same room twice {#hold-room}

Frankfurt has 20 free servers. Loyalty and another app, Returns, ask at the same moment, 12 each. Both requests see 20 free, and both apps are sent to Frankfurt.

{{figure: last-room@both-look}}

> Think first: Frankfurt has 20 free servers. Two apps ask for 12 each at the same moment. What stops both from being sent there?

Handling one request at a time sounds enough. But servers take about a minute to start. If we ask Frankfurt how much is free, it still counts Loyalty's 12 when Returns asks.

So hold the room at the moment of choosing. A room table of our own says, for each site, how many servers are free, held and used. In one transaction, meaning all of it happens or none of it does, we check that 12 are free, mark them as held, and write down who holds them.

```sql
-- one transaction: if fewer than 12 are free, no row changes, and we stop here
UPDATE room
SET free = free - 12, held = held + 12
WHERE site = 'Frankfurt' AND free >= 12;

-- the request is the key: sent twice, it fails here, and all of it is undone
INSERT INTO holds (request, app, site, servers, runs_out)
VALUES ('req-81', 'loyalty', 'Frankfurt', 12, :runs_out);
```

Returns comes a moment later, sees 8, and goes to its next site.

{{figure: last-room@one-holds}}

Room set aside like this is a **reservation**. The hold becomes used just before the app starts, and an app doesn't start without one. A hold nobody uses runs out after {{hold_min}}: its row is deleted, and its servers are free again.

| Option | Verdict |
|---|---|
| One request at a time, asking the site what's free | Breaks: servers about to start still count as free |
| Let the site refuse when it's full | Works at a cost: nothing is overfilled, but the app finds out late and starts over |
| Check and hold in one transaction | Our pick |

In a cloud, the room is what our contract and our limits there give us. The cloud can still say no. Then we release the hold and try the next site.

The cost is that every start must go through our table, or its counts drift. So a job compares it with each site's real count every few minutes, and a person looks at any gap that stays.

The orchestrator now gives each site its orders. What if an order can't get through?

## Step 5: Keep a cut-off site running {#run-alone}

A digger cuts Frankfurt's link. While it's cut, Loyalty's team releases version 8, and the order to Frankfurt fails. The link comes back, and Frankfurt still runs version 7.

{{figure: cut-link@order}}

> Think first: Frankfurt's link is cut while version 8 is released. How does Frankfurt end up on version 8 once the link is back?

We could send the order again until it gets through. But orders pile up during a long cut, and they must arrive in the right sequence. A late "run version 7" would undo version 8.

So stop sending orders. Write down what should run where, in one app list: Loyalty, Frankfurt, version 8, 12 servers. This is the **desired state**: what should be running, written down.

A small program of ours in each site, the agent, reads its part of the list and keeps a copy. Then it compares the site with its copy, again and again, and fixes any difference.

{{figure: cut-link@back}}

Once the link is back, the agent reads the list as it is now. It doesn't matter how many changes it missed.

While the link is cut, the agent works from its copy, and the cluster goes on replacing servers that die. Sales never pass through the orchestrator, so its silence stops none of them. The site also keeps the program each of its apps runs, and can give an app the password its database asks for. Otherwise a restart during the cut would fail.

The cost is that a cut-off site can't get a new version, a new app or a stop until it's back.

The list says what should run. Only the agents know what does.

## Step 6: Show everything on one page {#one-view}

The company wants one page that says what runs in every site. The app list won't do, because it only says what should.

> Think first: Someone opens the page while Milan is cut off. What should Milan's rows say?

Let the agents report. Each one sends every change as it happens: this app started, that one runs with a server missing. It also sends a **heartbeat**, a short "still here", every {{beat_s}}.

Reports are numbered, and the heartbeat repeats the newest number. If we hold report 41 and the heartbeat says 42, we've lost one, and we ask for it again.

The view is a database of the last thing each site said. The page puts three things side by side: what should run, what does run, and when we last heard.

{{figure: view-page}}

After {{stale_s}} of silence, a site's rows turn grey and say "not heard from", with the time. They never say "stopped". We only know that we can't hear Milan, and its apps may be running fine.

Asking every site each time someone opens the page would be fresher. But it's as slow as the slowest site, and a silent one leaves a hole.

Only names, counts and states leave a site. Logs stay where they were written, because they can hold shoppers' data.

The cost is that the page is always a little behind. So the orchestrator never gives out room by what the page says. It uses the room table.

One thing should bother you by now. The orchestrator, its lists and this page all run in Frankfurt.

## Step 7: Keep the orchestrator itself alive {#three-copies}

Frankfurt loses power. The other sites keep running, but the orchestrator was in Frankfurt. So nobody can place an app, move one or see the page, on the day it matters most.

> Think first: The orchestrator runs in Frankfurt, and Frankfurt loses power. How do we keep one orchestrator in charge, with nothing it decided lost?

A spare in Paris, updated a little later, isn't safe. It can miss the last holds and give the same room out again. And if only the link is cut, both the main one and the spare think they're in charge.

So run three copies, in Frankfurt, Paris and Milan: three sites with three different owners. The app list, the rules and the room table sit in a small database that keeps a copy in each, such as etcd. A decision counts only when two of the three have written it down.

{{figure: majority}}

Lose any one site, and at least one of the two left has every decision that counted. They compare, and carry on. Two of three is called a **quorum**: how many copies must agree before a decision counts.

One copy leads and does the choosing. If it goes silent, the other two pick a new leader. If the three are cut into two groups, only one group can have two copies, so only one can decide.

The view needs none of this. If it's lost, the leader starts a new one in its own site. That one asks every agent for a full report, and is right again in seconds.

Is one leader fast enough? It makes one decision at a time, and each waits for another city to write it down. That's {{placer_rate}}.

The worst minute is the loss of Paris. Even with all of its {{paris_apps}} to place again in that minute, we'd need {{evac_rate}}.

The cost: if two of the three sites are lost, nothing can be placed until one is back.

The orchestrator now survives a lost site. The apps in it, and their data, don't yet. Before that, take an easier case: Loyalty wants to move while both sites are fine.

## Step 8: Move Loyalty while the tills are open {#live-move}

Paris would save $600 a month. But Loyalty's data takes {{copy_hours}} to copy. If we stop it, copy and start again, no shop has points for that long.

> Think first: Copying Loyalty's data takes {{copy_hours}}. How do we move it without closing the points tills for that long?

A night is long enough for the copy, but the online shop sells at night too. So copy while Loyalty runs, and pause only for the last changes.

{{figure: two-ways}}

First, Paris is checked against the rules, and its room is held. We start Loyalty's servers and an empty database there at once. So the hold is used, and can't run out halfway through the copy.

The tills also need a way to follow. Until now they called Frankfurt directly. Now they call a front door: a load balancer, which passes each request on to a server.

It runs in several sites, all behind one address, and a request goes to any of them that's alive. So a lost site doesn't take the front door with it.

Each one reads in the app list where every app is, and keeps the answer on its own disk. So it works while we're down, even after a restart.

{{figure: move-flow}}

The short pause is the **cutover**: the old site stops taking changes, the last ones arrive, and the new site starts. In {{fig:move-flow}} it lasts about {{cutover_s}}, and tills sell without points meanwhile.

Its order is the point. Paris takes its first change only after Frankfurt has stopped, and the last one has arrived and been confirmed. So nothing is lost, and Asha still has her 500.

Starting in Paris at once and letting the data follow would break this. Asha's points wouldn't be there yet, so she'd read as having none.

We pay for room in both sites during the copy. And until Paris takes its first change, we can call the move off. After that, going back is another move.

This worked because Frankfurt was alive to send its last changes. Paris may not get that chance.

## Step 9: Have the data somewhere else before you need it {#second-copy}

Weeks later, at 14:02, Paris loses power. The only up-to-date points are on its disks. It's too late to begin a copy.

> Think first: Paris can lose power with no warning. What must already be in place in another site?

A copy that never stops. After the move, Paris keeps sending every change back to Frankfurt, which already has nearly everything.

The app spec now names a second site. It has another owner than the first, and it passes the same rules. A backup is a copy too, so Loyalty's backups can't go to Virginia either.

{{figure: change-gap}}

Paris answers a till as soon as the change is on its own disks, and copies it a moment later. So Frankfurt is up to {{copy_lag_s}} behind on a normal day, and an alarm rings when it falls further back.

In {{fig:change-gap}}, Asha has just bought bread and earned 20 points. That change never crossed. If Paris is gone for good, so are the 20, while her 500 from before are safe.

Points she spent in that gap come back too, because Frankfurt never heard they were spent. She could spend those again.

How much of the newest data an app may lose is its **recovery point objective**, or RPO. Loyalty's is one minute, and the spec says so.

| Option | Verdict |
|---|---|
| A backup every night | Works at a cost: cheap, but a loss at 14:02 loses the whole morning |
| Answer the till only when Frankfurt has the change too | Works at a cost: no answered change is lost, but each one waits for the road, and losing Frankfurt stops Paris |
| Copy all the time, a moment later | Our pick |

The cost is a second database running all day, and the changes that hadn't crossed yet. If the copy was more than half a minute behind when Paris went silent, we don't switch by ourselves. A person decides.

Frankfurt has the data. But all we really know is that Paris went quiet. May Frankfurt take over?

## Step 10: Let only one site write {#one-writer}

This is the problem from the start. From outside, a cut link looks just like a lost site. Suppose Paris is only cut off, and we've just started Loyalty in Frankfurt.

Asha spends her 500 points at a till that still reaches Paris. Then she spends them again in the online shop, which reaches Frankfurt.

{{figure: points-twice@spent}}

> Think first: Paris has gone quiet, and Frankfurt has the data. When is it safe for Frankfurt to start taking points off?

Not when the reports stop, since Paris may be alive. And we can't tell Paris to stop. If we can't hear Paris, it can't hear us.

So Paris must stop by itself. Give it the right to write for a short time only: a **lease**, a right that runs out unless it's renewed. Each lease lasts {{lease_s}}, and the agent in Paris asks for a new one with every heartbeat.

The end of the lease is kept beside the data. The database checks it at the last moment, as it saves each change. So it stops on time even if our agent there has crashed.

{{figure: two-clocks}}

Now we need no word from Paris. When it goes quiet, we wait out the {{lease_s}}, and {{lease_margin_s}} more. Then Frankfurt gets the lease.

Why is that long enough? Paris starts counting when it asks, and we start later, when we answer. The extra {{lease_margin_s}} are for clocks that run at different speeds. So Paris has stopped before Frankfurt starts.

One small hole stays. If the database freezes between that last check and the save, for longer than the margin, that one change still goes through. Those points could be spent twice.

The lease also carries a number. A renewal keeps it, and it goes up by one when the lease moves to another site. If a change from Paris arrives late, marked with the old number, Frankfurt refuses it.

A person could check Paris first, and then switch. That's safe if they really stop it, but it rarely fits in {{recovery_limit_min}}.

This has two costs. First, a cut-off Paris goes on writing until its lease ends, and none of that reaches Frankfurt. With what was already on the way, up to {{loss_max_s}} of changes stay behind on a normal day.

That's inside Loyalty's one minute. It's also why step 9 calls a person once the copy is half a minute late.

Second, step 5's promise gets an exception. A cut-off site keeps running, but an app with a second site stops taking changes there. An app without one needs no lease, and carries on.

There's one weak spot left. Every lease comes from us.

## Step 11: Keep Paris writing when we go down {#second-yes}

We release a bad version of the orchestrator, and all three copies stop. Every site is fine. Yet {{lease_s}} later Loyalty stops taking points, and so does every other app with a second site. We promised that our own failure would stop nothing.

{{figure: three-votes@we-are-down}}

> Think first: The orchestrator is down, and both sites are fine. How does Loyalty in Paris keep its right to write?

Paris can't just carry on when it hears nothing. It can't tell whether we're down or it's cut off itself. If it's cut off, Frankfurt is about to take over.

A much longer lease fails too. A lost site would stay down for that long, and we promised {{recovery_limit_min}}.

So let the second site say yes too. The agent in Paris asks both the orchestrator and the agent in Frankfurt, and one yes is enough.

{{figure: three-votes@second-site}}

Count each yes as a vote. Paris, Frankfurt and the orchestrator have one each, and writing takes two. Paris has its own, and needs one more. To take over, Frankfurt needs its own and the orchestrator's.

The leading orchestrator starts a takeover. Once Paris has been silent for the lease and the margin, the leader's last yes to Paris is over, and it asks Frankfurt. Frankfurt agrees only when its own last yes has run out too, margin included. Otherwise Paris could still be writing on that yes.

From then on, neither says yes to Paris. Only now does the app list say Frankfurt, and the front door turns.

{{figure: three-votes@cut-off}}

What if only the link between Paris and us is cut? Frankfurt still hears Paris and still says yes to it, so it refuses us. Nothing moves, and nothing should: the tills in Paris have their points.

Paris can also be broken for the tills while its agent goes on asking. Then a person forces the move. We and Frankfurt stop saying yes, wait it out, and Frankfurt starts.

Two sides that each think they're in charge, and both write, are called a **split brain**. With three votes it can't happen, as long as clocks and freezes stay inside the margin.

The cost is that agents now talk to each other, not only to us. And if Paris is lost while we're down, Loyalty waits for us. That's two failures at once.

Frankfurt may now take over safely. Does it have 12 free servers, for Loyalty and for everyone else from Paris?

## Step 12: Keep room for the day a site is lost {#spare-room}

The vital apps in Paris need {{vital_servers}} somewhere else, now. Other companies lost Paris too, and they're asking the same clouds for the same servers.

> Think first: Losing Paris means {{vital_servers}} are needed elsewhere within minutes. Where do they come from?

Hold the room before it's needed. Each vital app has room held in its own second site, where the copy of its data already is. Free room anywhere else is no use to it.

In Frankfurt we own these servers. In Milan we pay the cloud to keep them for us.

Then lend it out. A second app, Forecast, guesses next week's sales. It holds nothing personal, and it can stop and start again at any time. On a normal day, it runs on Loyalty's held servers.

{{figure: lent-room}}

When Loyalty needs the room, the agent stops Forecast. Stopping less important work to free its servers is **preemption**.

We plan for one lost site at a time, so the same held servers can stand in for several sites. These holds don't run out.

The test is simple. Take away one site, and the room held in each second site must fit the vital apps that come to it. Then do the same for every other site. We run this test again each night, because apps come and go.

Holding room for everything in Paris would take {{paris_servers}}, most of them for apps that can wait.

Does the whole path fit the promise? {{fig:recovery-line}} lays it end to end, with slow days in mind.

{{figure: recovery-line}}

The wait comes first. If Paris also held the leading orchestrator, the others pick a new leader, about {{elect_s}}. By then the old one has stopped saying yes, because it can't reach another copy.

The new leader doesn't know when the old one last said yes. It may be a moment ago, so it waits out a full lease and the margin.

Then Forecast stops, Loyalty starts, and the front door turns, which the picture counts with the start. That's {{recovery_s}}, under half of {{recovery_limit_min}}.

The cost is that Forecast is late that week, and the other apps from Paris wait. There must also be enough work that can stop, or the held servers stand idle.

What if the whole cloud behind Milan and Virginia fails? The orchestrator still has two of its three copies. Every second site has another owner, so the data is safe.

But the room was held for one lost site, not two. So vital apps start in an order the company chose beforehand, and the last ones may wait. A company that can't accept that runs the test with a whole cloud taken away, and pays for more held room.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is a new app, Coupons, on a normal day. It holds shoppers' data and has no database yet, so nothing ties it to a site.

{{figure: flow-place}}

The second is the bad day.

{{figure: flow-outage}}

The orchestrator is never on the path of a sale. A till talks to the front door and to Loyalty, and nothing else.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: rules against price, the move, and who may write when a site goes silent. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what a site is, the rules, what must come back, what may be lost |
| 10 | Steps 1 to 4: pick a site, filter by rules, stay with the data, hold the room |
| 8 | Steps 5 to 7: agents, the page, three copies of the orchestrator |
| 14 | Steps 8 to 11: the move, the copy, one writer, the second yes |
| 8 | Step 12: held room, and the time from silence to recovery |

Don't draw four separate systems for placing, moving, spare room and the page. Follow one app, and each part arrives when it's needed.

Expect a push on one of these. The steps or Go deeper answer each.

- A rule changes, and running apps now break it. What happens?
- A payment can't be lost. What changes?
- Your orchestrator writes a wrong list. How far does the damage go?
- The move stops halfway. Who carries on?
- Paris comes back. What about the changes it still holds?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one app, and each trouble it met added one part.

1. Many sites, one choice: a service that picks the site, while the site's cluster picks the servers.
2. A rule is a filter, never a price.
3. The app goes where its data is.
4. Room is held in the same transaction that checks it.
5. A list of what should run, and an agent in each site that matches it.
6. A page that shows how old its news is.
7. Three copies of the orchestrator, and two must agree.
8. A move copies first, and pauses only for the last changes.
9. A copy in a second site, all the time.
10. A right to write that runs out by itself.
11. A second site that can say yes when we can't.
12. Held room, lent to work that can stop.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### When the orchestrator is wrong {#bad-change}

A silent orchestrator is safe. A wrong one isn't: every agent does what the list says. Suppose someone deletes half of the list by mistake.

So changes go out slowly. A new version of our own software, or a change that touches many apps, reaches one site first, and the next only when that one stays well.

The agent also has limits of its own. It refuses to remove more than a few of its apps at once without a person's yes. And if the list comes back empty or can't be read, it keeps the copy it has.

### When a rule changes under a running app {#rule-changes}

The legal team removes Milan from the list for shoppers' data. Apps already run there.

Each time a rule changes, the orchestrator checks every running app, second copy and backup against it. It lists the ones that now break the rule. The legal team sets a date, and the affected apps move before it, as in step 8. An app that can't move by then is stopped.

The rule is also checked twice. The agent checks it again before it starts an app or accepts a copy. So one mistake in the orchestrator isn't enough to move data out of the EU.

What if a team names the wrong kind of data? A second person approves that line of the spec.

### An app that can't lose one change {#no-loss}

A card payment can't be among the changes that never crossed. Payments therefore wait for another site before they answer. That's **synchronous replication**.

With two copies, it has a flaw: when Frankfurt is lost, Paris can't answer either. So keep three, in three allowed sites, and answer when two have the change.

{{figure: two-of-three}}

Paris has it at once, so each payment waits for the faster of the other two, one trip of about {{road_rtt}}. A payment writes once or twice, so that's fine. Loyalty's many small steps would feel it.

If Paris is lost, one of the other two has every payment that was answered. The new writer is the one that has the most.

### A move that stops halfway {#half-move}

The leading orchestrator crashes in the middle of Loyalty's move. The stage of each move is written in the app list, so the new leader reads it and carries on.

{{figure: move-stages}}

Until Paris opens, calling the move off is easy: Frankfurt takes changes again, and the copy is thrown away. Opening Paris and calling it off are both one write to the app list, so only one of them can win.

The pause has a limit too. If the last changes haven't arrived within a minute, the move is called off by itself.

Sometimes the copy never catches up, because changes come faster than the link sends them. Then slow the app down for a while, move at a quiet hour, or stay.

Look for state outside the database. Uploaded files are copied the same way. Messages waiting in a queue are worked off before the switch. What an app keeps only in memory is lost, so sessions belong in the database.

### When a move is worth it {#worth-moving}

Prices change every week, and an app that follows them all never settles. A move has a price of its own: servers in two sites during the copy, people's attention, and the **egress fee**, which a cloud charges for data that leaves it.

So move only when the saving over the next months is clearly larger than the move. And once an app has moved, leave it there for some weeks. Without these two limits, two apps can keep swapping places.

A sudden rush is different. When Frankfurt is full for an afternoon, add servers in a cloud for that time only. That suits apps that keep no data, since the others are tied to a site.

### Reaching data safely from any site {#data-access}

Loyalty needs a password for its database wherever it runs. A password in the app spec would be copied to every place the spec goes.

Instead, the agent in each site vouches for the apps it started. That proof is a **workload identity**. With it, Loyalty asks an issuer in the same site for a password that lasts an hour. The issuer is inside the site, so a cut link doesn't stop a restart.

Traffic between sites runs over private links, encrypted. The keys that open EU data are kept in the EU, so a copy that ended up elsewhere couldn't be read there.

### Apps that need each other {#app-groups}

Receipts prints the points on each receipt, so it asks Loyalty at every sale. If Loyalty moves to Paris alone, Receipts gets slow, for the same reason as in step 3.

So a spec can name the apps it needs, and how long a trip to them may take. The orchestrator places them as a group, gives them the same second site, and starts them in order.

{{figure: start-order}}

Some things are needed by everyone, such as Sign-in. If it came back last, nothing else would work. So it runs in several sites all the time, and never waits to be started.

### When Paris comes back {#site-returns}

Paris has power again two days later. Its agent reads the list, sees that Loyalty belongs to Frankfurt, and doesn't start it.

But its disks hold changes that never crossed. They carry the old lease's number, so Frankfurt refuses them. That number is called a **fencing token**. A program lists those changes, such as Asha's 20 points, and a person decides which to add by hand.

Then Paris becomes the second site. It throws away its old changes, catches up from Frankfurt, and nothing moves home by itself. The apps that waited start a few at a time, so a cold database isn't hit by all of them together.

Twice a year, switch a site off on purpose. It's the only way to know that the copies, the held room and the five minutes are real.
