## The question {#question}

A company runs a large fleet of delivery vans that drive themselves. Nadia is an operator. From her screen she gives a van its stops, watches where it is, and can pause it, reroute it or recall it. The vans reach us over the mobile network, which often drops.

Design the platform in between.

{{figure: question}}

Here's one problem to keep in mind. At 14:05 Van 17 drives into Hill Tunnel, where there is no signal. Nadia presses pause, then reroute. Then she presses recall, because a crate on board holds the wrong medicine.

When the van comes out, it hears recall, then pause, then reroute, as {{fig:three-presses}} shows. It obeys each one as it arrives.

Where does Van 17 go now? And what does Nadia think it's doing? Steps 3 and 6 answer them.

{{figure: three-presses@heard}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many vehicles, and is there a driver? | {{fleet}} out at once, in several cities. They drive themselves. A computer on board carries out what we send. |
| Does our platform steer or brake? | No. The van keeps itself from hitting things, with or without us. We tell it where to go, and when to stop. |
| What do pause and recall mean? | Pause is "pull over at the next safe place and wait". Recall is "skip every stop and come back to the depot". |
| How fast must a stop reach a van? | Normally within {{reach_s}}, when the van has a signal. |
| And when it has none? | The longest tunnel on our routes takes {{tunnel}}. A van mustn't drive on for many minutes with nobody able to reach it. |
| Can two operators change the same van? | Yes. There are {{operators}}, and they help each other out. |
| How fresh must the map be? | A few seconds old is fine, as long as it says how old. |

So we're building four things.

- Give a van a mission, which is a list of stops and a route, and change it while the van drives.
- Pause, reroute or recall any van. Never lose the command, and never apply it to another van.
- Keep one agreed plan for each van, whoever changes it and whenever the link drops.
- Show where each van is, what it's doing, and whether it has heard the last command.

A command that the screen calls saved must also survive the loss of any one machine or building.

We're not building the driving itself, the choice of which van gets which mission, software updates for the vans, or live video.

## The numbers that matter {#numbers}

Three numbers decide the shape of this design. Each rests on assumptions you would agree with the interviewer.

- **Commands are few.** {{fleet}} get about {{changes_day}} of plan each in a working day. That's about {{command_rate}}, and even a rush many times that is small. One database can hold them all.
- **Reports are many.** Each van says where it is every second, so {{report_rate}} arrive. That's far more than one database can write. They will need a different path.
- **Silence has a limit.** A van may drive for {{silence_limit}} without hearing from us. That bounds the worst case, when no command can get through. Step 7 shows where it comes from.

{{all-numbers}}

## Step 1: Send Van 17 its plan {#link}

Nadia gives Van 17 a mission: five pharmacies, by way of Mill Road. But we can't ring the van. The mobile network lets a van call out, and blocks calls from outside.

> Think first: We can't ring a van through its mobile network. How does a command reach it the moment Nadia presses?

So the van calls us. There are two ways to do it.

| Option | Verdict |
|---|---|
| The van asks for its plan every few seconds | Works at a cost: a stop waits for the next ask, so a fast stop means asking all day for news that rarely comes |
| The van opens one connection and keeps it open | Our pick: we can send the moment Nadia presses |

A connection that stays open like this is a **persistent connection**. Either side can send on it at any time. We'll call it the van's link.

Nadia presses save. Our control server writes the plan to a database, one row per van, and sends it down the link. The van saves the plan on its own disk, and drives. From now on it needs us only when the plan changes.

The cost is one open link per van, all day. And this works only while the link works. At 14:05 Van 17 drives into Hill Tunnel.

## Step 2: Keep a recall the van can't hear {#confirm}

At 14:05:50 Nadia recalls Van 17, which is in the tunnel. The server sends the recall. The link still looks open, so nothing reports an error, and the recall is gone.

> Think first: The recall left our server and the connection looked fine. How do we know whether Van 17 has it?

We don't, until the van says so. Nothing warns the server that the other end is in a tunnel. A link can look open for minutes after it has died.

So save first, then send until the van confirms. The confirmation is an **acknowledgement**, a short reply that says "I have it".

{{figure: unheard}}

{{fig:unheard}} shows two rules at work. The screen says "saved" only once the recall is in the database, so a crash of our server can't lose it. And the van writes the recall to its own disk before it confirms. If its computer restarts a moment later, it still knows.

Each command has its own timer. If no confirmation comes within {{resend_s}}, the server sends that command again.

This has two costs. When a confirmation is lost, the van gets the same command twice. And the timers aren't in step, so an older command can arrive after a newer one. Step 3 fixes both.

## Step 3: Tell a new command from an old one {#numbered}

Van 17 comes out of the tunnel with three commands waiting. The timer for recall fires first, so the van hears recall, then pause, then reroute. It obeys each one, and the last thing it hears is "avoid Mill Road, and drive on". It carries the wrong medicine to the pharmacies.

> Think first: Van 17 hears recall, then pause, then reroute. How can it know that recall was the last one pressed?

Here are four ways.

| Option | Verdict |
|---|---|
| Put the time on each command, and let the latest win | Breaks: a server's clock can be set back between two presses, and then the older command looks newer |
| Send one at a time, and wait for each to be confirmed | Works at a cost: the recall waits behind a pause and a reroute, and the van acts on both first |
| When the van is back, send everything in order over its new link | Works at a cost: a copy still on its way down the old link can land after a newer one, and the van can't tell |
| Number each van's commands | Our pick: in whatever order they land, the van can tell which is newest |

Each van gets a **command log**: a list of its commands that only grows, each with the next number. Van 17's mission was a command too, and it got 41. So pause is 42, reroute is 43 and recall is 44. The database hands out the number in the same write that saves the command, so no two commands share one.

The van remembers the highest number it has taken, on disk. Anything above it is new. Anything at or below it is old news: the van confirms it, and does nothing.

{{figure: three-presses@numbered}}

Van 17 has 41. It hears 44, recall, and takes it. Then 42 and 43 turn up. Both are below 44, so they change nothing.

Van 17 is on its way to the depot, which is what Nadia pressed last. A command that arrives twice is caught the same way.

That costs one number per van, in the database and on board. But Van 17 dropped 43 without reading it, and 43 held news: Mill Road is flooded.

## Step 4: Catch up after the tunnel {#whole-plan}

Van 17 took 44, "come back to the depot", and dropped 43 as old. Its shortest way home is Mill Road. Only 43 said that Mill Road is flooded.

> Think first: Van 17 has 41 and missed 42, 43 and 44. What exactly should we send it?

One answer is to send all three in order, and let the van obey each. It works, at a cost. The van pulls over, sets off again, and then turns round, long after each step made sense. And if 42 is lost, the recall waits behind it.

The better answer is to send the whole plan, not the change. Each entry in the log holds everything the van needs: where to go, which roads to avoid, and whether to wait or drive. This is the **desired state**: all that we want now, not the steps that led to it.

{{figure: log-entries}}

Entry 44 is 43's plan with the stops taken out and the depot put in. So it still says to avoid Mill Road. {{fig:catch-up}} shows the difference.

{{figure: catch-up}}

When the van connects again, it says "I have 41". The server looks in the log, and sends 44 alone. It marks 42 and 43 as replaced. The newest entry is always enough, whatever the van missed.

A whole plan must not repeat work. So each stop has an id. The van keeps the ids of the stops it has finished on its disk, and skips them in any later plan. It never goes back to a pharmacy it has served.

The cost is a bigger message: a whole plan rather than one word. And some commands aren't a plan, such as "unlock the door once". They get a rule of their own, under Go deeper.

One danger is left. A whole plan replaces everything before it, and two people may be writing one.

## Step 5: Stop a colleague undoing the recall {#two-operators}

Omar works beside Nadia. At 14:05:40 he opens Van 17, and sees plan 43. Ten seconds later Nadia recalls it. At 14:06:00 Omar saves a new order of stops, built on 43.

It becomes 45, the newest plan, and the recall is gone. Neither of them is told.

> Think first: Omar's change was made from plan 43, and Nadia's recall is 44. What should happen when Omar presses save?

| Option | Verdict |
|---|---|
| The last save wins | Breaks: Omar's save wipes out a recall he never saw |
| Lock the van while someone edits it | Breaks: Omar opens it and goes for lunch, and Nadia can't recall it |
| Check which plan the change was made from | Our pick |

This is **optimistic locking**: let anyone edit, and check for a newer version at the save. Omar's change says "made from 43". The database adds it only if 43 is still the newest.

```sql
-- Omar's change to Van 17, made from plan 43
INSERT INTO commands (van, number, plan)
SELECT 17, 44, :plan
WHERE 43 = (SELECT MAX(number) FROM commands WHERE van = 17);
-- the table allows one row for each (van, number), its primary key,
-- so two saves can't both become 44
```

{{figure: two-saves}}

The check and the save are one step in the database. If two changes are saved at the same moment, one gets the number and the other is refused.

Pause and recall skip the check, because refusing a stop over an old screen would be worse. The server builds them on whatever plan is newest. If another save takes the number first, it reads that plan, builds the stop again on top, and retries until it's in. So stopping is always accepted, and setting off again is always checked.

It costs Omar some work, since he must look again and redo his change. And a recall doesn't start a parked van. If Van 17 was paused, it stays paused until someone looks at the newest plan and says "drive on".

The log now holds the right plan. Nobody has asked whether Van 17 is following it.

## Step 6: Show what the van is doing, not what we sent {#two-plans}

It's 14:06:00, and Nadia's screen says "Recalled". Van 17 is in the tunnel. It still follows plan 41, and it's still heading for a pharmacy. Nadia believes her screen, and turns to another van.

> Think first: Nadia pressed recall ten seconds ago. What should her screen say about Van 17?

Keep two facts for each van: the plan we want, and the plan it says it follows. The second is its **reported state**.

Every second the van sends a report. It says where the van is, what it's doing, which stops it has finished, and the number of the plan it follows. The screen shows both numbers, and the age of the last report.

{{figure: wanted-followed@two-plans}}

"Recalled" was wrong, because the van was still driving to a pharmacy. "Failed" would be wrong too, since the recall is saved and will be taken at the end of the tunnel. So the screen says what we know.

It changes to "returning to depot" only when the van says so. If the two numbers still differ after {{unconfirmed_s}}, the screen calls for Nadia.

A report also does the work of a confirmation, because it names the plan the van has. If its number is old, the server sends the newest plan again. So the timers from step 2 can go.

The cost is a report from every van, every second. And operators now see doubt, so they need to be told what to do about it. Nadia can see that a van hasn't heard her. She still can't stop it.

## Step 7: Stop a van we can't reach {#silence}

Van 17 left the tunnel, took the recall, and is on its way home. At 14:20:00 it reports a wheel warning, and then its radio dies. Nadia presses pause, which becomes 45. We save it.

No report comes, so there's nothing to answer. Nothing on our side can stop that van.

> Think first: Van 17's radio is dead, and Nadia needs it to stop. No command can arrive. What can stop it?

| Option | Verdict |
|---|---|
| Keep the pause saved, and wait for a report | Breaks: a dead radio never reports, and the van drives on for as long as its plan lasts |
| Fit a second radio on another network | Works at a cost: gaps get rarer, which is worth having, but a tunnel or a power fault silences both |
| The van stops by itself when it hasn't heard us | Our pick |

Agree the rule before the link fails. The server sends a short answer to every report, and the answer lets the van drive for {{silence_limit}}. The van counts on its own clock, from the moment it sent that report. So each answer says which report it's for.

When the time runs out, it pulls over at the next safe place, by itself. A permission that runs out unless it's renewed is a **lease**. If the van's computer restarts, its permission is gone, and it needs a new answer before it drives on.

Say a parked van hears us again, with a recall waiting. It mustn't set off on its old plan first. So each answer names the van's newest plan, and it's permission only for a van that holds that plan.

How long should the limit be? Longer than an ordinary gap, and shorter than we can bear. At ten seconds, healthy vans would pull over at every bridge. At ten minutes, a van nobody can reach crosses half a city.

{{silence_limit}} covers our longest tunnel, {{tunnel}}, with room to connect again. {{fig:permission}} shows both.

{{figure: permission}}

We know the limit too. We last heard Van 17 at 14:20:00, so its permission ends by 14:22:00 at the latest. It may need up to {{pull_over}} to find a place. So it's normally parked {{unheard_stop}} after its last report, and the screen can say when.

{{figure: wanted-followed@silence}}

The screen says "should be", because a van in a jam inside a tunnel drives to the far end first. Someone is sent to look.

The cost is that a healthy van in a long gap stops for nothing. It drives on once it hears us and holds its newest plan. There's a bigger cost. Silence now stops vans, and if our one server dies, every van we have hears silence.

## Step 8: Survive losing the server with the links {#gateways}

One control server holds every link. If it dies and stays down for {{silence_limit}}, all {{fleet}} pull over. Nothing was wrong with any of them.

> Think first: One server holds every link, and it has just died. What happens to the fleet, and how do we make that harmless?

A standby server would work at a cost. Every failure, and every update, would cut off the whole fleet. Then every van would come back to one machine at once.

So split the control server in two. A **connection gateway** is a server whose only job is to hold links. It takes reports, answers them and sends plans down.

The command service, which saves commands, runs apart, on two machines. So each can be updated alone.

A van may use any gateway. It carries a list of them, renewed each time it connects, and picks one at random. A full gateway says so, and the van tries the next. The one that takes it reads the van's newest plan from the log.

A load balancer, a machine that spreads connections over servers, could pick instead. But then every link would depend on it.

{{figure: gateway-dies}}

When a gateway dies, its vans stop hearing answers. A van that hears none for {{notice_s}} picks a random wait of up to {{spread_s}}, and connects again. The random wait keeps thousands of vans from arriving at once. A van that lost its own signal skips the wait, and connects as soon as the signal is back.

One gateway holds {{gateway_links}}, so five would do. We run {{gateways}}: one may fail while another is being updated. A cut-off van is back within {{rejoin_s}}, far inside its permission. So no van pulls over.

A ready-made message broker, such as one that speaks MQTT, a simple protocol for small devices, can play the gateways' part. The numbers, the whole plans and the silence rule are still ours to build.

The cost is that a command can wait up to {{rejoin_s}} for its van to come back. And there's a new question. The command service saves a recall, and it doesn't know which gateway holds that van.

## Step 9: Get a recall to the right gateway {#find-gateway}

Nadia recalls Van 22, which has a good signal. The command service saves it as plan 13. Van 22 is on one of {{gateways}}, and nobody has told the service which.

> Think first: Nadia recalls Van 22. It could be on any gateway. How does the recall find it?

| Option | Verdict |
|---|---|
| Keep a list of which gateway holds which van | Works at a cost: one more store to keep right, and it's wrong just when a van has moved |
| Put the plan in the answer to the van's next report | Works at a cost: the recall waits up to a second more |
| Every gateway hears every command | Our pick |

There are only about {{command_rate}}. So every gateway can hear all of them, and ignore the ones for vans it doesn't hold. Each one follows the database's **change feed**: every new entry, in the order it was saved.

{{figure: every-gateway}}

Why not let the answer carry the plan? It already does, when a report shows an old number. But that's for a plan that was lost on the way.

From Nadia's press to the van's disk, the slow case takes {{budget_total}}. Waiting for the next report makes it {{wait_total}}, over the {{reach_s}} we promised.

There's one gap to close. A van connects just as its recall is saved. So its gateway first starts watching for the van in the feed, and then reads its newest plan from the log. Whichever moment the recall lands, one of the two finds it.

The cost is a new danger. A gateway that has lost the feed, or missed an entry on it, would keep giving permission while deaf to a recall. So it stops giving permission until it's sure again, and its vans try another gateway. "When our own side goes quiet", under Go deeper, says how it knows.

Links now come, go and move all day. What if a plan goes down the wrong one?

## Step 10: Refuse a command meant for another van {#right-van}

A gateway numbers its open links, and calls each one a line. Van 17's link was line 9 on Gateway 2. When its radio died, line 9 went to Van 71. A bug left the old row in the gateway's table of its own lines.

So Van 17's pause, number 45, goes down line 9. Van 71 is on plan 30. To it, 45 looks new, so it pulls over.

> Think first: Van 17's pause, number 45, goes down a line that now belongs to Van 71, whose newest plan is 30. What stops Van 71 from obeying?

The number can't help, because each van has its own numbers. Fixing the gateway's table is worth doing, but every later hop can make the same kind of mistake. So the last check belongs in the van.

Every plan names its van, by the number stamped on the chassis. The van's computer reads that number from the vehicle itself, at each start. If the plan names another van, it drops the plan, and says so.

{{figure: line-nine}}

This is an **end-to-end check**. It's made at the last point before the wheels, so it covers every delivery mistake before it. Reports and answers carry the chassis number too. So Van 71 can't confirm for Van 17, and an answer meant for Van 17 can't let Van 71 drive on.

What if a mechanic moves the computer itself, from Van 17 to Van 71? Its disk holds Van 17's plan, and its highest number, 44. It would drop Van 71's plan 30 as old.

So the computer keeps the chassis number beside the saved plan. If the van's own number differs at a start, it forgets that plan. It stays parked until it has fetched this van's plan.

It costs a few bytes in each message. And it can't catch an operator who picks the wrong van. So a recall asks Nadia to confirm the van's name and street first. A pause doesn't ask: it's easily undone, and it may be urgent.

Next come the reports, which are almost all of the traffic.

## Step 11: Take a report from every van, every second {#reports}

So far, each report updates a row in the database that also holds the recalls. That's {{report_rate}}, and the database takes about {{db_writes}}. {{fig:two-paths}} draws them to scale.

{{figure: two-paths}}

> Think first: The reports are five times what our database can write. Do they need the same care as a recall?

They don't. A lost report is replaced a second later. A lost recall is never replaced. So give the reports a path of their own.

Splitting the database over several machines would work, at a cost: a safe disk write per report, for a value replaced a second later. Reporting once a minute would be cheaper still. But then the map is a minute old, and so is the news that a van took its recall.

Gateways put each report on a **stream**, such as Kafka: a list of messages that only grows, which each reader works through at its own pace. Two kinds of reader take them from there.

- A live map server keeps the newest report of each van in memory. It also follows the change feed, so it has both of step 6's numbers.
- A history writer gathers a minute of reports into one file, in cheap storage. We delete files after {{keep_days}}, so they stay near {{history_kept}}.

The newest report of every van is only {{live_bytes}}, which fits in any server's memory. We assume one server applies {{map_rate}} in memory, well above what arrives. We run two, each reading every report, so one can fail.

The database is left with the commands alone. A flood of reports can no longer slow a recall.

This has a cost. Memory is lost in a restart, and the vans that matter most, those in a tunnel or with a dead radio, won't report again. So each live map server saves a copy of its memory to the files once a minute, with a note of how far it had read in the stream. After a restart it loads the copy, and reads on from there.

A recall saved since that copy would be missing. So it also follows the change feed again, and then reads the number of every van's newest plan from the database.

## Step 12: Draw only the vans on the screen {#live-map}

{{operators}} have a screen open, and each refreshes every second. Sending the whole fleet to each would be {{all_screens}}. Nearly all of it is off the edge of the screen.

> Think first: The live map server has the whole fleet in memory. What should it send to each operator's screen, every second?

Cut the map into squares. Each has a short code, called a **geohash**, and nearby squares often share the first letters of theirs. The live map server keeps a list of the vans in each square. Once a second, a screen asks for the squares it shows.

{{figure: map-squares}}

A screen shows about {{screen_vans}}, so all of them together take {{seen_screens}}. Zoomed out, a screen gets a count for each square in place of the vans.

| Option | Verdict |
|---|---|
| Send every screen the whole fleet | Breaks: nearly all of it is never drawn |
| Push each move to a screen the moment it arrives | Works at a cost: the server must track who is watching what, to save less than a second |
| Each screen asks for its own squares, once a second | Our pick: a few hundred small requests a second, and nothing to remember between them |

Each van comes with the age of its report. After {{unconfirmed_s}} without one, its dot turns grey and stays where it was: "last seen at Hill Tunnel". A dot that vanished would hide the van that needs Nadia most. The screen also names the vans she has just commanded, so it gets those wherever they are.

The cost is a small delay. A van is up to a second from its last report. The report is up to a second on its way, and the screen up to a second from its last ask. So a moving dot is at most about {{map_age}} behind.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is a recall to a van with a good signal.

{{figure: flow-recall}}

The second runs for every van, every second.

{{figure: flow-report}}

The gateway answers from memory, so a slow database doesn't slow the answers. Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: what happens when the link is down, when two people press, and when our own side fails. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the fleet, what pause and recall mean, how fast, what happens with no signal |
| 10 | Steps 1 to 4: a link, confirm, numbers, whole plans |
| 8 | Steps 5 and 6: two operators, and what the screen may say |
| 13 | Steps 7 to 9: the silence rule, gateways, and finding the right one |
| 9 | Steps 10 to 12: the wrong van, then reports and the map |

Say early that commands are few and reports are many, and so need different care. Don't spend the first ten minutes on the map. It's the easy half.

Expect a push on one of these. Each has its answer under Go deeper.

- The database fails just after it says "saved". Is the command safe?
- What does the whole fleet do when your own side is down?
- Where do the two seconds go?
- How do you recall every van in one city?
- How do you send "unlock the door"?

What each level should show:

{{levels}}

## Recap {#recap}

We followed a few commands to one van, and broke each step in turn.

1. The van opens the link, because we can't ring it.
2. Save first, then send until the van confirms.
3. Number each van's commands, so old ones are dropped.
4. Send the whole plan, so the newest is always enough.
5. Check what a change was made from, and always accept a stop.
6. Show the plan we want beside the plan the van follows.
7. Let silence stop the van, with a permission that runs out.
8. Spread the links over gateways, so our own failure doesn't stop the fleet.
9. Let every gateway read every command.
10. Let the van check that a plan is its own.
11. Give reports a path of their own.
12. Send each screen only its squares.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### The database dies just after a save {#lost-number}

A database usually keeps a second copy, ready to take over. Often that copy is made a moment later.

Van 22's recall is saved as 13, and the van takes it. Then the first copy dies. The second never saw 13, so it gives 13 to the next command, a pause. Van 22 already has a 13, and drops the pause as old.

{{figure: same-number}}

So a save counts only when two of three buildings have it. Two of three is a **quorum**: any two such groups share a building, so whichever takes over has seen every saved command.

Only then does the entry go on the change feed. And gateways read plans only from the copy that takes the saves, since another may be behind.

While the database switches over, no command can be saved for about {{db_switch}}. The screen says "not saved, trying", never "saved". Its retries carry the same request id, so a command that did get through isn't added twice.

### When our own side goes quiet {#our-silence}

A gateway must know that its feed is still alive. Few commands come, so a quiet feed can be normal. The database therefore saves a tick every second, in two buildings like any entry, with its own time on it. That's a **heartbeat**.

A gateway looks at how old the newest tick is, because a feed that runs late still ticks. Once the newest tick is over {{feed_quiet}} old, the gateway's answers carry no permission. A van that gets {{db_switch}} of such answers tries another gateway.

This compares two clocks. We assume our servers' clocks agree to within a second. A server that can't check its clock against the others gives no permission.

A fresh tick doesn't prove that nothing was missed. So each entry on the feed has a position, one above the last, and a gateway that reconnects goes on from its own. If a position is missing, or the feed can't go back that far, it stops giving permission. It follows the feed from now, reads all its vans' newest plans, and only then starts again.

A live map server checks its feed the same way. Until it's sure, the screen says that the wanted plan may be out of date.

A database switch of {{db_switch}} fits inside the {{silence_limit}} that an answer gives. A van just out of a long tunnel has less left, and may pull over for a moment. A longer outage parks the whole fleet. We'd rather pay that price than let vans drive where no stop can reach them.

Afterwards, the vans come back at random moments, take their newest plans, and drive on. A van waits longer after each failed try.

The stream can stop or run late on its own. Gateways still answer, so the vans drive on, while the map shows old news. "Should be parked by" would then be false.

So each gateway also puts a tick, with the time, in every part of the stream each second. A silent van may have moved to any gateway. So if even one gateway's newest tick is over {{feed_quiet}} old, the map marks silent vans "out of date", and promises nothing about them. Once that gateway has caught up, or we've shut it down, the map counts the full {{unheard_stop}} again from then.

### Where the two seconds go {#two-seconds}

Add up the slow case of every hop, not the usual one. Our own side has four: the press reaches us, two buildings save it, the feed carries it, and a gateway sends it. Together they take {{our_hops}}. The mobile network then takes {{hop_mobile}}, and the van's disk a little more.

{{figure: time-budget}}

That's {{budget_total}}, and most of it isn't ours. So we protect the radio link. A plan goes ahead of anything else waiting on it, such as reports a van saved up in a tunnel.

The van also reports at once when it takes a plan. So Nadia sees "returning to depot" within about {{confirm_s}}, before her screen would call out.

The promise has exceptions. If the message is lost on the air, the plan goes again with the answer to the next report. If the van's gateway has just died, it waits up to {{rejoin_s}}. During a database switch, the command isn't saved yet, and the screen says so.

In every case, the silence rule is the limit.

### Recall a whole city at once {#whole-city}

A storm closes a city, and Nadia must recall every van in it. One press becomes a list of vans, fixed at that moment and saved first. Then each van gets its own entry in its own log, added in batches. If the command service dies halfway, another copy reads the list and goes on with the vans that have no entry yet.

Her screen counts three groups: confirmed, waiting, and "should be parked by".

A van may be given a mission there a minute later. So the closed area is also saved as a rule, which the command service applies to every new plan. And because one press now stops hundreds of vans, a second person confirms it.

### Commands that must happen once {#once-only}

"Unlock the door" isn't a plan. Sent again an hour later, it opens a van in the street. So it doesn't go in the plan at all. It gets its own id, an **idempotency key**, and expires after a few seconds.

The van writes the id to disk before it acts. A second copy with the same id does nothing. But its computer may crash between the note and the lock.

Then it can't know whether the door opened. So it reports "not sure", and doesn't try again. An operator looks, and sends a new command.

### Give Van 17's mission to another van {#hand-over}

Van 17 is stuck, and one of its stops is a collection it hasn't made yet. Nadia gives that stop to Van 22. But Van 17 may still be driving towards it. Two vans could arrive.

So first take the stop out of Van 17's plan. Then wait until Van 17 confirms the new plan, or its permission has run out. While the map says "out of date", we can't know that, so keep waiting. A van with no permission only looks for a place to stop. It makes no collections.

Only then does Van 22 get the stop. If Van 17 is heard again later, it must take its newest plan before it may move.

### Who may stop a van {#who-may}

Each operator can command only the vans of their own cities. The command service checks that, and the log keeps who pressed what, and when.

A gateway faces the outside, so assume that one may be broken into. The command service puts a **digital signature** on each plan, a mark that only it can make. The van checks the signature before it obeys. So a stolen gateway can't invent a recall, or send a van somewhere new.

It can still hold a plan back, and go on giving permission. The van signs its reports too, so Nadia's screen shows it on the old plan, or silent, and calls out. We then shut that gateway, and its vans go elsewhere.

One lie is left. A stolen gateway can hide a van's reports while it lets the van drive, and then "should be parked by" is false. The command service could sign each permission too, but then every answer waits for it. We accept the risk, and someone is sent to look.

### The ninety seconds in the tunnel {#late-reports}

Van 17 kept driving in the tunnel, and its reports had nowhere to go. It keeps them on its disk. Once it's out, it sends the newest first, and then the old ones slowly, after any plan.

Old reports carry the time they were made. The history writer files them under that time. So when someone asks where Van 17 was at 14:05:30, the answer is there, though a minute or two late.

The live map server compares times too. An old report never moves a dot backwards.
