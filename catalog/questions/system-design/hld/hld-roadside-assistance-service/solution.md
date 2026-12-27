## The question {#question}

A driver's car stops on the road. She presses a button, in the car or in an app, and a person helps her. That person is an agent, who can talk her through the problem, unlock her car, or send a truck. Design the service between the button and the help.

{{figure: question}}

We'll follow one driver. It's 6:10 on a rainy evening, and Leila's electric car has just died in a live lane. Her phone shows one bar of signal, and she speaks Portuguese best.

Things keep going wrong before a truck reaches her, and each one adds a part to the design. Say she's on the line with an agent, and her signal drops. What should she still have when it comes back?

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What can an agent do for a driver? | Talk her through the problem, unlock her car from the desk, or send a truck. |
| Is this the emergency number? | No. If someone is hurt, the agent hands the driver to the emergency services at once. |
| Who drives the trucks? | Partner garages. Each truck carries our app, reports its position while on duty, and may say no to a job. |
| How many agents are there, and how long does a case take one? | {{agents_on_duty}} on duty in the evening, and about {{talk_min}} a case. |
| How busy does it get? | {{calm_requests}} on a normal evening. A storm brings about five times that. |
| What counts as a fast answer? | A person on the line within {{target_s}} of the press. In a storm, drivers in danger still come first. |

So the service must:

- connect a driver who presses the button to an agent who can help her;
- show that agent who she is and where the car is, and send a truck when one is needed;
- carry on with the same case when the call drops, the phone goes quiet or a truck doesn't come;
- track how long drivers wait, for an agent and for help to arrive.

It has to work on one bar of signal. And the phone never says help is coming until we have her request.

We're not building memberships, payments to the garages, or a way to know that a car will fail before it does.

## The numbers that matter {#numbers}

The computers have an easy time: even a storm brings only about {{storm_per_second}}. One database, the program that stores our records, can hold every open case. Screens and trucks that keep checking in add many more small requests, and Go deeper shows that those fit too.

People are the hard part. An agent helps one driver at a time, for about {{talk_min}}. With {{calm_requests}} arriving, that keeps {{agents_busy}} busy at any moment on a normal evening.

That's most of the agents we have. So for each choice, ask what it does to an agent's time.

{{all-numbers}}

## Step 1: Put a driver through to an agent {#one-case}

Leila presses the button. She needs a person who knows who she is, and what she drives.

> Think first: Leila presses the button. What's the simplest way to get her talking to an agent who knows who she is?

The button could dial a phone line that holds callers in order. But on one bar of signal, the call can drop while she waits. Then she goes to the back, and nobody knows where she is.

So the press doesn't start a call. It sends a small request: her account, her car and her position. The case service, the server program that takes these requests, saves it as a **case**. A case is one row in a database: who she is, where, and what has happened so far.

{{figure: call-or-case}}

When an agent comes free, his screen takes the oldest waiting case. He sees her name and her car, and rings her. She holds no call while she waits, so there's nothing to drop.

If she needs a truck, he phones garages from a list until one says yes.

The cost is that she stands by a road, waiting for a phone to ring. So the app must show two things: that we have her case, and about how long the wait is.

All of it starts with her request reaching us. On one bar, it may not.

## Step 2: Get the press through a weak signal {#press-once}

Leila's first request never leaves her phone. The second one reaches us and is saved, but our reply is lost. Her phone can't tell the two apart, so it sends again. Now there could be two cases for one car.

> Think first: Our reply to Leila's phone is lost, so it sends her request again. How do we avoid opening a second case?

The phone has to keep trying, waiting a little longer each time. So the server must be able to tell a repeat from a new press.

The phone makes an id for the press, once, and saves it. Every send carries the same id. The database refuses a second row with that id, and the case service answers with the case it already has. An id used this way is an **idempotency key**: a repeat of the request has no second effect.

{{figure: press-retry}}

Couldn't we just allow one open case per car? A copy that arrives after the case is closed would open a new one. We keep the rule anyway, because a driver may press both the car's button and the app's.

Sometimes the data connection never comes. After {{text_after_s}}, the press goes by text message too, with the same id. A text is so small that it often gets through where data can't.

A car can send that text itself. A phone won't let an app send texts unless its owner agrees to each one. So the app opens a text already filled in, and Leila taps send.

Until we answer, the screen says "Not sent yet". It offers the text, and it shows the emergency number. With no signal at all, nothing we build can reach her.

We have her case now. But "where is she?" has more than one answer.

## Step 3: Find the car, not just a dot on a map {#best-fix}

Leila's phone sends three positions in three minutes, and two of them are vague.

> Think first: Leila's phone sends three positions, each off by a different amount. Which one should the agent see?

At 6:10:00 the phone knows only its nearest cell tower, so it may be off by 900 metres. Half a minute later it finds satellites, and it's within 12 metres. At 6:13 she shelters in an underpass, the satellites are gone, and it's back to 600 metres.

{{figure: three-fixes}}

Each of these is a **GPS fix**: one measured position, with its time and how far off it may be. So a position is a circle, not a dot.

A taxi app wants the newest fix, because the passenger is moving. A broken-down car stays where it is. So we want the tightest circle, even if it's a few minutes old.

Try each rule on her three fixes. "Keep the first" can send a truck to the wrong junction. "Keep the newest" swaps 12 metres for 600. "Keep the tightest" keeps the one from 6:10:30.

The phone keeps sending fixes until it has a good one, and one more each time the signal returns. The case keeps them all. The agent sees the best one, drawn as a circle, with its age beside it.

A better fix can arrive while they talk. So the agent's screen asks the case service every second whether anything has changed, and the circle shrinks in front of him.

One thing no circle can tell him is which side of the road she's on. So the agent always asks that, and which way she was going.

The cost comes when the car moves after all. If it's pushed or rolls, the tightest circle is the wrong one. When later fixes keep landing somewhere else, the screen says so, and the agent asks her.

We know who she is, and where. Which agent should ring her?

## Step 4: Match her to an agent who can help {#right-agent}

Leila speaks Portuguese and drives an electric car. An agent called Jonas can help with both. His colleague Ana speaks only English, and our rule gives the oldest case to whoever is free. That could be Ana.

> Think first: Leila needs an agent who speaks Portuguese and knows electric cars. How do we find one without leaving other agents idle?

Suppose we keep a line for each skill. Jonas sits in the Portuguese line with nobody waiting. Four drivers wait in the English line, and he speaks English too.

{{figure: lines-or-tags}}

So keep one line, and put tags on both sides.

A case needs some, taken from the driver's account and the car: Portuguese, electric. An agent has some. A free agent gets the first case he can handle. This is **skills-based routing**.

If several free agents could take a case, it goes to the one with the fewest other skills. That way Jonas isn't spent on a call Ana could take.

Sending her to any free agent, who may pass her on, is worse. She explains twice, and two agents spend time on one case.

A small worker called the matcher does the pairing. It runs when a case arrives or an agent comes free. It also looks over the whole line every few seconds, in case it missed one.

Two copies of the matcher run, so that one can die. That means both could pick Jonas in the same moment, for two different drivers. So each write checks first, inside a transaction, a group of writes that all happen or all don't.

```sql
-- pair Leila's case with Jonas
BEGIN;
UPDATE cases  SET state = 'ringing', agent = 'Jonas'
 WHERE id = 'p-leila' AND state = 'waiting';
UPDATE agents SET state = 'busy', case_id = 'p-leila'
 WHERE name = 'Jonas' AND state = 'free';
COMMIT;   -- or ROLLBACK, if either update changed no row
```

The case is taken only if it still waits, and Jonas only if he's still free. If either check fails, neither change stays, and the matcher tries again.

The line itself is just the waiting rows in the database. So a matcher that restarts has lost nothing: it reads the line and carries on.

The cost falls on drivers with rare needs. Someone behind Leila can be answered first, because more agents can help him.

An agent still gets the oldest case he can handle. Is that the one that matters most?

## Step 5: Answer the driver in danger first {#danger-first}

It's a rainy rush hour, and all the agents are on calls. Omar's car won't start at his house, and he pressed at 5:45. Priya is stuck in a lay-by, and Leo is safe at work. Leila stands beside a live lane, and she pressed last.

> Think first: Omar is safe at home and has waited 25 minutes. Leila just stopped in a live lane. Who does the next free agent ring, and what stops later drivers passing Omar all night?

The next agent should ring Leila. So we need to know who's in danger, before anyone has talked to them.

Right after the press, the app asks one question, with three big buttons. Are you in danger, stuck, or somewhere safe? The car helps when it can: an airbag that has fired always means danger.

Some drivers never answer. The signal is too weak, or the press came as a text. Until they do, their case counts as stuck, the middle group.

The line is now sorted by group first, and by the time of the press within each group. A line sorted by what matters, and not only by who came first, is a **priority queue**.

{{figure: line-order}}

By danger alone, Omar has a problem. New stuck drivers keep arriving, and every one of them would pass him. He might wait all night.

So a safe case that has waited {{age_min}} joins the stuck group, and keeps its old press time. For Omar that's 6:15. His 5:45 is earlier than Priya's 5:55, so he's now ahead of her.

From then on, only drivers in danger can pass him. A long run of danger cases could still hold him back. We accept that, because such cases are few, and the agents' team lead sees a list of the longest waits.

People can also say "danger" when they aren't. The agent can change the answer at any moment, and we watch how often he has to.

Jonas comes free and rings Leila at 6:11. Four minutes later, the line goes dead.

## Step 6: Keep the case when the call drops {#call-drop}

It's 6:15. Leila and Jonas are talking when her signal goes. If she has to start again, she joins the line and tells it all to someone new.

> Think first: Leila's call drops while she is talking to Jonas. What should happen to the case, and to Jonas?

The call must belong to the case, and not the other way round. So Jonas no longer dials her himself. Each call becomes a room on our side, and the room rings both of them.

That room is a **conference bridge**. It joins Jonas's headset and Leila's phone. When her side drops, his side stays, with her case still open on his screen.

{{figure: dropped-call}}

The bridge rings her back at once, and again a little later, for up to {{hold_min}}. In {{fig:dropped-call}} she answers the second ring, and they go on mid-sentence.

If she doesn't answer in that time, Jonas is set free for the next driver. Her case is marked "lost touch". It keeps his notes, the best fix and its place. The same happens if she never picks up the first ring.

We also send her a text, which waits in the phone network until she has signal. When her phone reaches us again, the case goes to the front of its group. Jonas takes it if he's free. If not, any agent with the right tags can read his notes.

But a lost case can't just sit there. Leila was in a live lane. So {{lost_danger_min}} after we lose a driver in danger, an agent gives her best fix to the emergency services. The bridge keeps ringing her.

Anyone else gets one more call from an agent after {{lost_calm_min}}. If she doesn't answer that either, and no truck is on its way, he closes the case. A text tells her how to open it again.

Why does Jonas wait {{hold_min}}, and not until she's back? She may have no signal for an hour, and he would help nobody. We assume most drops last seconds, and we'd check that against real calls. It's about a fifth of a normal case, a small price for not starting again.

Sometimes a voice can't get through at all. Then they type to each other. A typed message can wait and be sent again, and speech can't. And if Jonas already knows enough, he sends the truck without her.

The cost is that every call now goes through a bridge we have to run or rent.

She's back, and Jonas knows the fault. The battery is dead, and she needs a flatbed, a truck that carries the whole car.

## Step 7: Find a truck without the agent {#send-truck}

Jonas could phone garages one by one until someone says yes. Half of all cases need a truck, and phoning adds {{phoning_min}} to each of those.

> Think first: Leila needs a flatbed. Jonas could phone garages until one says yes. What does that cost, and who should do it instead?

Half of the cases would take twice as long, so the average case takes half as long again. A normal evening would then keep {{agents_phoning}} busy, and we have {{agents_on_duty}}. The line would never empty.

{{figure: agents-needed}}

So take the search away from the agent. Jonas says what's needed, a flatbed at this position, and takes his next case. A worker called the dispatcher finds the truck.

Trucks on duty report their position every few seconds, and we store the last one. The dispatcher takes the closest free flatbeds in a straight line, then asks a maps service how long each would take by road. It ranks them by that time. If the maps service is down, the straight line has to do.

Then it offers the job to the best three at once, in their app, for {{offer_s}}. The first yes wins.

{{figure: truck-offers}}

| Option | Verdict |
|---|---|
| One truck at a time | Works at a cost: three garages that don't answer cost her three full waits |
| Every truck in the area | Works at a cost: dozens stop to read a job only one can have, and soon ignore the next |
| The best three, and the first yes wins | Our pick |

Two trucks can say yes in the same second. And one truck can say yes to two different jobs. Both must be impossible to get wrong, so the yes is checked and written in one transaction. Each round of offers also has a number, its try, and a yes counts only for the current one.

```sql
-- Truck 7 says yes to Leila's job
BEGIN;
UPDATE cases  SET truck = 'Truck 7'
 WHERE id = 'p-leila' AND truck IS NULL AND try = 1;
UPDATE trucks SET state = 'busy'
 WHERE name = 'Truck 7' AND state = 'free';
COMMIT;   -- or ROLLBACK, if either update changed no row
```

A write that happens only if the row still says what we expect is a **conditional update**. The matcher in step 4 does the same. The second truck finds that the case already has one, and is told the job has gone.

If nobody says yes in time, the dispatcher starts a new try with the next three. After {{offer_rounds}} it looks in a wider area. If that fails too, the case goes back to an agent, and Leila is told the truth: no truck yet, and a person is on it.

The cost: some truck drivers stop to look at a job they won't get. And Jonas isn't there when it goes wrong.

Truck 7 says yes at 6:21. A yes is only a promise.

## Step 8: Notice when a promise is broken {#overdue}

It's 6:26. Truck 7 said yes five minutes ago, and it still reports from its own yard. Nobody is looking. Jonas is on another call, and Leila thinks it's on its way.

> Think first: Truck 7 said yes, and then nothing happened. Who notices, and when?

Every time a case waits on someone, we write down by when we must hear back. That time goes in the case itself. A restart forgets a timer in a program's memory, and those cases would wait for ever.

{{figure: deadlines}}

A **watchdog** is a small worker that looks for things that should have happened by now. Ours asks one question every few seconds: which cases are past their time?

```sql
SELECT id, state, try FROM cases
WHERE hear_back_by < now()
ORDER BY hear_back_by;
```

It doesn't fix a case. It puts the case back where someone will. If an agent hasn't picked up within {{ring_s}}, the case goes to the front of its group. In the same write, he's marked away until he taps that he's back. Otherwise the matcher could hand him the same case for ever.

If a truck hasn't moved within {{move_min}} of its yes, the job goes back to the dispatcher. That truck is marked away too, until its driver answers. Otherwise it could be offered the job it has just lost.

An agent's laptop can also die in the middle of a call. After {{screen_quiet_s}} of silence from both his screen and his headset, he's marked away, and his case goes to the front of its group. The driver stays in the room, and hears that we're finding her someone else.

The watchdog can die too. So two copies of it run, and two of the dispatcher, like the matcher. Every take-back is a conditional update. It works only if the case is still on the same try and still past its time. So two copies can't take a job back twice, and a truck that moves at the last second keeps its job.

{{figure: truck-gone}}

{{fig:truck-gone}} follows her evening. Truck 7 had until 6:26 to move, so the watchdog takes the job back. The case moves on to try 2, and Truck 7 is told. Truck 12 says yes at 6:28. Then, at 6:30, the driver of Truck 7 finally taps "on my way".

That late tap must not change the case. It belongs to try 1, and the case left that at 6:26. So it's refused, and its driver is told that the job has gone. Leila sees the new truck and the new time.

All this is for a truck still in its yard. One that goes silent on the road, or is late, may be close to her. It keeps the job while the dispatcher looks for a second, as Go deeper explains.

The cost: now and then two trucks turn up. We'd rather pay for two than leave her with none.

Truck 12 reaches her at 7:02. Leila's case can no longer be forgotten. What about a thousand at once?

## Step 9: Get through a storm {#storm}

The storm brings {{storm_requests}}, five times a normal evening. The servers hardly notice.

> Think first: A storm brings five times the drivers, and no more agents. What do we change?

Start with a sum. The drivers who arrive each minute, times the minutes each one takes, is how many agents are busy. That's **Little's law**. For the storm, it gives {{agents_storm}}, and we have {{agents_on_duty}}.

The rest wait. After one hour, the last driver in line would wait {{storm_wait}} for an agent.

So only two things can help. Fewer drivers must reach an agent, or each must take less time. More servers change neither.

| Option | Verdict |
|---|---|
| Call in more agents | Works at a cost: we do it, but they take an hour to log in, and by then thousands are in line |
| Turn new requests away when the line is full | Breaks: they're stranded people with nowhere else to go |
| Cut every call to five minutes | Works at a cost: it halves the agents needed, which is still twice what we have, and faults get missed |
| Send clear, safe cases straight to the truck search | Our pick |

Many storm cases need no diagnosis. A car in a snowbank needs a truck, and a talk with Jonas wouldn't change that.

So when the wait passes {{storm_switch_min}}, the app asks everyone in line a few more questions, with big buttons. What's wrong? What do you need? Do you want to talk to someone?

{{figure: who-needs-agent}}

A driver who isn't in danger, with a clear problem and a good fix, can go straight to the dispatcher. Anyone in danger, anyone unsure and anyone who asks for a person stays in line for an agent. Among them, the order from step 5 still holds.

In a storm, most cars are stuck and not broken. So we assume four in five clearly need a truck and can go straight. That leaves {{agents_after}} busy, the same as on a normal evening.

{{figure: storm-line}}

{{fig:storm-line}} also shows what happens if we're wrong. If only half go straight, the line still grows by {{half_growth}}, though much more slowly than before.

The price is trucks. On a normal evening, only half of all cases need one. If storm cars were no different, {{wasted_jobs}} would go to cars that a call could have fixed. That's why a driver skips the agent only when her answers clearly call for a truck.

And the line may only move, from agents to trucks, because no software adds a truck. So trucks are given out in danger order too. A truck that comes free is offered the first case in line nearby.

In step 7, a case with no truck went back to an agent. In a storm, that would fill the agents' line again, so the case waits for a truck instead.

Its driver sees an honest time. Each new one asks "Still safe?", and a button gets her a person. If she's now in danger, she goes to the front.

The night is over. Did we do well? The first report says yes. It's wrong.

## Step 10: Measure the wait the driver felt {#measure}

Five drivers pressed. Three were answered, after 20, 30 and 40 seconds. One gave up after 6 minutes. One has waited 9 minutes, and still is. The report says the average wait is 30 seconds.

> Think first: Three drivers were answered in about 30 seconds, one gave up and one is still waiting. How do we report the wait?

The average counts only the calls that were answered. It leaves out the people we failed.

{{figure: five-waits}}

So ask a different question. Of the drivers who needed an agent, what share had one within {{target_s}}? Call centres call this the **service level**. Here it's three in five.

This question also handles the driver who's still waiting. She's past the target, so she's already a miss. We don't need to know how her wait ends. A driver who cancels before the target is left out of the share, and we report how many did.

The clock starts at the press, and nothing restarts it. The phone says how long ago she pressed, so a press that took a minute to reach us has already waited a minute.

That's the first clock, from the press to an agent. A second one runs from the press until help is at the car. In {{fig:case-history}}, Leila's reads 52 minutes, with Truck 7's lost time inside it.

{{figure: case-history}}

A storm driver who went straight to the truck search never waited for an agent. Only the second clock counts her. Otherwise she'd count as a miss, or as an instant answer, and neither is true.

Both clocks come from the case's history. Every change of a case is saved with its time, in the same transaction as the change itself. So the history can't disagree with what happened, and a small report worker can count from it.

Report the danger group on its own. Otherwise a good evening for drivers who are safe at home hides a bad one on the motorway.

The cost: a share hides how bad the misses were. A minute late and an hour late count the same. So the lead's page also lists the longest waits right now, by name.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Her press reaches the case service, by data or by text, and becomes a row in the case database. The matcher, the dispatcher and the watchdog never talk to each other. Each one looks for rows that need it, changes them, and moves on.

Two flows run through it. It's the next morning, and Sofia's car won't start in a car park. The first flow takes her to an agent.

{{figure: flow-agent}}

The second gets her a van.

{{figure: flow-truck}}

Here's what the database holds.

{{figure: stores}}

## In the interview {#interview}

Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what an agent can do, how many there are, what a fast answer is |
| 8 | Steps 1 to 3: a saved case, a press that gets through, a good position |
| 9 | Steps 4 and 5: the right agent, and danger first |
| 13 | Steps 6 to 8: the dropped call, the truck, and the broken promise |
| 10 | Steps 9 and 10: the storm, and how you measure the wait |

Say early that the computers have little to do, and that agents are what run out. Then size the agents twice: once for phoning garages, and once for the storm.

Expect a push on one of these. Each is answered under Go deeper.

- Can one database really take all of this?
- How do you find the free trucks nearby?
- What if your own service is down when she presses?
- Nobody who's free speaks her language. Now what?
- A truck goes silent on the road. Do you send another?

What each level should show:

{{levels}}

## Recap {#recap}

Each time she got stuck, we added a part.

1. A dropped call loses her place: save a case, and ring her.
2. A press can be lost or repeated: one id, sent until we answer, and a text as the backup.
3. Three positions: keep the tightest, not the newest.
4. An agent who can't help: one line, with tags on both sides.
5. A driver in danger at the back: danger first, then who has waited.
6. A dropped call: a room that stays open for a short time.
7. An agent stuck phoning garages: a dispatcher that asks three trucks at once.
8. A truck that never moves: a time to hear back by, and a watchdog.
9. A storm: clear cases go straight to the truck search.
10. A flattering report: the share answered in time, counted from the press.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

Read these once the core makes sense.

### Why one database is enough {#one-database}

What adds up is everyone asking "anything new?"

In a long storm, about {{open_cases}} are open at once. Each phone asks every {{phone_poll_s}}, and each agent's screen asks every second. Together that's {{all_reads}}, each reading one row by its id. A database takes about {{db_reads}} of that kind.

Writes are fewer. The trucks report {{truck_writes}}, and each report replaces the last one. Each time an agent's screen asks, we also save that it did, so step 8 can tell when it goes silent. With the changes to cases, it comes to about {{all_writes}}, against {{db_writes}} that one database takes.

Each change to a case also waits until a second site has it. That makes those writes slower, but there are few of them.

We could hold a connection open to each screen and push changes to it. That's quicker, but asking works the same after every drop.

Queue products are made for lines that run first in, first out. Ours is sorted by danger, filtered by tags, and changed while people wait. A database query does all three.

A second country gets its own copy of everything. Its agents, its languages and its garages are its own.

### Finding the free trucks nearby {#near-trucks}

The dispatcher needs the free flatbeds around Leila, out of {{trucks_on_duty}} on duty.

Cut the map into squares, and give each a short code, a **geohash**. With each truck's last position, we store the code of its square, and an index on it. An index is a sorted copy of a column that makes looking things up fast. The dispatcher reads Leila's square and the eight around it.

{{figure: near-trucks}}

Why the eight around it? She may be at the edge of her square, with the closest truck just over the line. If the nine squares hold too few trucks, it reads a wider ring.

From those, it takes the {{shortlist}} closest in a straight line, and asks the maps service for their driving times. In {{fig:near-trucks}}, the closest truck on the map is across a river, so another one gets there first.

Positions go stale. A truck that hasn't reported for a few minutes isn't offered jobs, because it may be far away or off duty.

### When our own service is down {#our-outage}

A driver called Kim presses while our whole site is down. The press can't be lost, because her phone still holds it.

We run a second site, with a copy of the database. We tell a phone "we have it" only once both sites have the case. If only the first had it, a case could vanish with that site after she'd been told we had it.

{{figure: site-lost}}

When the first site dies, the second takes over. That's **failover**. It takes a minute or so, since we must first be sure the first site is really gone. Two sites that both think they're in charge could send Jonas to two drivers.

So a small watcher runs in a third place. The second site takes over only when it and the watcher have both lost the first one. A first site that can reach neither of them stops by itself before then. If the second site dies, the first still has the watcher, so it carries on, and an alert says we have no copy.

Kim's phone keeps sending all this time, and her press lands once the second site is up. The watchdog starts by giving every open case a fresh time, because the silence was ours.

The bridge runs apart from both sites, so calls that are already joined keep going. If only the bridge dies, every call drops, but no case is lost. We keep a second bridge, from another supplier, and it rings both sides again.

As a last resort, the app and the car show a plain phone number that reaches the agents.

When we come back, thousands of phones may be sending. Each waits a random time between tries, so they arrive spread out.

### When the car isn't where the fix says {#moved-car}

A fix that says "within 12 metres" is right about two times in three. Many phones report it that way. So the agent never reads the circle as a promise.

Cars move, too. One can roll, or be pushed to a safer place. If the tightest fix is old, and several later ones agree on another place, the screen shows both.

{{figure: moved-car}}

It doesn't choose by itself. A phone can walk away from its car: Leila went to an underpass. So the agent asks one thing: "Are you with the car?"

A fix from the car's own system settles it, because the car can't walk off. When there is one, it wins over the phone's.

And the truck driver can call her on the way, through the bridge, so neither sees the other's number.

### When nobody free speaks her language {#rare-skills}

Must Leila's agent speak Portuguese? Split the tags into needed and wished for. Knowing electric cars is needed, because a wrong word could hurt her. Portuguese is a wish.

After {{wish_s}} with nobody free, the matcher lets the wish go, and any agent who knows electric cars can take her. That still leaves time to answer her within the target. For a driver in danger, it lets go of a wish at once.

She still has to be understood. The bridge can hold three people, so an interpreter joins the call. It's slower, but it works.

We can also keep one rare agent back. If Jonas is the last one free with Portuguese, he gets an English case only when nobody else can take it soon.

### Unlocking a car from a desk {#unlock}

An agent who can open any car from a desk is also a risk. So the unlock is hard to misuse.

First, the driver proves who she is. A press from her signed-in phone or her car counts for a lot. If neither is there, the agent asks for a code sent to the phone on her account.

Second, the permission belongs to the case. Jonas can unlock the car on his open case, and no other. When the case closes, so does the permission. Every unlock is recorded, and so is everyone who looked at her position.

Third, the command expires. Suppose the car is in an underground car park with no signal. The command waits for it.

{{figure: late-unlock}}

Twenty minutes later the car comes back into signal, perhaps with nobody near it. An old command would open its doors in the street. So each one is good for {{unlock_s}}, and the car ignores it after that. The agent sees "not opened", and can send another.

### Lost, or only out of signal? {#quiet-truck}

A truck that was moving, and then goes silent, is harder than one that stays in its yard. It may have broken down, or be in a valley ten minutes from her.

{{figure: quiet-truck}}

After {{quiet_min}} of silence, the dispatcher starts looking for a second truck, while the first keeps the job. Offers go out as usual. The swap happens only when a second truck says yes. One transaction checks that the first still has the job, and writes the second with a new try number.

If the first starts reporting again before that, the offers are withdrawn. If a second has already said yes, the first is told that the job has gone, as soon as it can hear us. If both arrive, we pay both.

A truck that's still reporting, but past the time it promised, is treated the same way. Leila sees its new time while we look.

The stranded driver is told the truth: "We've lost touch with your truck, and we're looking for another in case."

### When the trucks run out too {#trucks-short}

On a normal evening, about {{calm_trucks}} are out on jobs at any time, and we have {{trucks_on_duty}}. The storm would keep {{storm_trucks}} busy, with so many cases going straight to the search. So after an hour of it, the last driver waits {{truck_wait}} for a truck.

What if storm cars need trucks only as often as usual? Then {{need_trucks}} would do, and the rest are wasted trips. Going straight is still quicker for her than waiting {{storm_wait}} for an agent.

Software can't close that gap, but it can use each truck better.

- Give trucks out by danger, and by age within each group, as in step 5.
- Send one truck to several cars close together. A van that can start cars may do three in one car park.
- Ask garages from the next region, where the storm hasn't arrived.
