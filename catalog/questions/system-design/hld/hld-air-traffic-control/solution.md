## The question {#question}

An aviation authority runs a country's sky. Its controllers sit at screens, watch every aircraft, and tell pilots which height and route to fly. Design the system behind those screens. It must show where every aircraft is, pass instructions to pilots, and warn when two aircraft will come too close. It must keep doing so when parts of it fail.

{{figure: question}}

Two flights will take us through the whole design. It's 10:05. Heron 12 flies east at 33,000 feet. Its controller is Ines. Kite 7 flies west at 34,000 feet, towards Heron, and its controller is Omar.

They are 85 miles apart. The air is rough, so both pilots ask for 36,000 feet.

{{figure: side-view@flights}}

Ines and Omar each check that nobody is at 36,000. Each sees that it's free, and at the same moment both press Clear. What stops two aircraft from meeting there? Step 4 answers it.

## What we're building {#scope}

Ask before you design.

| You ask | They say |
|---|---|
| What tells us where the aircraft are? | Radars, each turning once every {{radar_turn}}. And most aircraft broadcast their own GPS position about once a second. That's called ADS-B. |
| How close is too close? | Under {{too_close}} apart and, at the same time, under 1,000 feet apart in height. Miles here are nautical miles. |
| Who decides what an aircraft does? | A controller. Each one has a part of the sky, called a sector. The system checks, records and warns. It never sends an instruction by itself. |
| How do instructions reach a pilot? | As a text message over a data link, or by voice on the radio. The radio is always there. |
| Can "never miss a warning" be a promise? | Not for every sky. Promise that no single failure stops the check, and that controllers know within seconds if it isn't running. |
| What may stop when the primary fails? | New instructions through the system may pause for a few seconds. The picture and the warnings may not. |

So the system must do four things:

- Show every aircraft once, in one picture, with its flight plan.
- Give clearances, which are permissions to fly a height and a route. They come in one strict order, and no two conflict.
- Warn controllers when two aircraft are heading too close.
- Keep controllers working when the primary system fails.

At the busiest time, {{aircraft_count}} are in the air. When both aircraft fly straight, the warning should come {{lookahead}} before they get too close.

We're not building the collision unit on board each aircraft. It works from aircraft to aircraft, needs nothing from us, and is the last safety net. We also leave out runways, route planning and the radio itself.

## The numbers that matter {#numbers}

The data here is small. Three numbers still decide something.

- **{{report_rate}}** reach us at the busiest time. One server can take that. So no part of this design is there to share out load.
- **{{closing_speed}}** is how fast Heron and Kite close on each other. The space we must keep between them is gone in under 20 seconds. So we warn on where aircraft will be, not on where they are.
- **{{clearance_rate}}** is the whole country's need. One place can check and order every one of them.

So this isn't a question about size. It's about parts that fail quietly. At each point we'll ask what happens if this goes wrong and nobody notices.

{{all-numbers}}

## Step 1: Put every aircraft on one screen {#one-screen}

Ines can't keep Heron away from anything she can't see. So first, put every aircraft on her screen.

> Think first: What's the least we need to show Ines every aircraft in her part of the sky?

One server is enough. Every radar and every receiver on the ground sends it reports. A report says which aircraft, where, how high, and when it was measured.

The name comes from the aircraft's **transponder**, a radio unit that answers radar with the aircraft's code and height. A radar echo alone would only say that something is there.

```json
{ "aircraft": "Heron 12", "source": "radar", "mile": 40.9, "feet": 33000, "measured_at": "10:05:03" }
```

The server keeps the latest report for each aircraft in memory. It looks up the flight plan in a database: where the flight is going, and by which route. Once a second, it sends each controller's console, the screen and keyboard at the desk, the dots in that sector. Each dot has its flight number, its height and its route.

Is that true for a whole country? {{aircraft_count}} send {{report_rate}}, and each report is a few numbers. A server handles that with room to spare.

Splitting the aircraft over many servers could put two that are close on different ones, and those are the two we need to compare.

Everything now rests on one server. Step 9 comes back to what happens when it dies. There's a nearer problem. The newest report wins, whoever sent it, and radar and Heron's own broadcast don't agree.

## Step 2: Merge the reports into one position {#one-track}

At 10:05:03, radar puts Heron at mile 40.9 of its route. A moment later its own broadcast says 40.55. On the screen, Heron flies backwards.

> Think first: Radar and Heron's own broadcast put it in two places. Where do we draw it?

{{figure: two-reports@newest}}

Neither report in {{fig:two-reports}} is wrong. Radar measures from far away, so it's rough. A broadcast comes from GPS, so it's finer. Here are three ways to use them.

| Option | Verdict |
|---|---|
| Show the newest report | Breaks: the dot jumps back and forth, and nobody can read its speed or direction |
| Use only the broadcasts, which are finer and come more often | Breaks: an aircraft with no broadcast disappears, and one with a faulty GPS is drawn in the wrong place with nothing to contradict it |
| Merge both into one track | Our pick |

A track is our best estimate of where an aircraft is, how fast it moves, and which way. We keep one for each aircraft.

When a report comes in, we do two things. First, move the track forward to the time the report was measured. Then pull it part of the way towards the report. A report we trust more pulls harder.

Radars and receivers all set their clocks by satellite, so their times can be compared. A report older than the track is first moved forward to the track's time. One that's many seconds late is dropped.

{{figure: merge-track@broadcast}}

Here's Heron in {{fig:merge-track}}. At 10:05:00 its track is at mile 40.0, moving {{cruise_speed}}.

1. Three seconds later, it should be at 40.4. So we move it there.
2. Radar says 40.9, which is 0.5 further on. Say we trust it a tenth of the way, so the track moves to 40.45.
3. The broadcast says 40.55, which is 0.1 further on. We trust it half the way, so the track moves to 40.50.

Here the dot doesn't jump back. How hard should each report pull? A **Kalman filter** works that out each time, from how unsure the track is and how unsure the sensor is.

The part that does all this is the tracker. A report far from where the aircraft could possibly be isn't merged. The console shows it as a disagreement, so a person looks at it.

The cost is that a track is an estimate. When an aircraft turns, its track runs straight on for a report or two before it follows.

Ines can see now. Next, she has to tell a pilot what to do.

## Step 3: Check a clearance before it's sent {#check-clearance}

Kite's pilot asks to climb from 34,000 to 36,000 feet. Omar has to know that nobody else will be up there.

> Think first: Kite wants to climb to 36,000 feet. What should we check it against?

Checking where other aircraft are now isn't enough. Heron is 85 miles away now. At {{closing_speed}}, the two meet in about five minutes. So check against where every aircraft is *allowed* to be.

A clearance gives an aircraft the right to a piece of sky: a path, the heights on it, and the times. We keep every clearance that's in force. A new one is compared with all of them, with {{too_close}} and 1,000 feet kept around each path. This is a **conflict probe**, a check of a new clearance against every other one, before it's sent.

{{figure: side-view@held}}

In {{fig:side-view}}, Heron is cleared for 33,000 and Kite wants 36,000. They pass at about 10:10 with 3,000 feet between them. So Kite's climb is fine. If Heron already held 36,000, the two would be at the same height at the same time, and Kite would be refused.

If nothing overlaps, the clearance service saves the clearance first and sends it to the pilot second. The other way round, a crash in between leaves a pilot flying a clearance we have no record of. If something does overlap, Omar sees which flight is in the way, and nothing is sent.

Flight plans change in the air too, around a storm for instance. A new route goes the same way: checked, saved, and sent to the pilot as a clearance. Then every console with that flight draws it.

The space we keep around each path is generous, so some safe requests are refused. The controller picks another height. The times are estimates as well. When a flight runs early or late, we move the space it holds, check it again, and tell the controller about any new overlap.

This assumes that everyone flies what they were cleared for. Step 6 deals with one who doesn't. It also works only for one request at a time, and Ines and Omar don't take turns.

## Step 4: Two controllers clear the same height at once {#one-order}

This is the question from the start. At 10:05:00 Ines clears Heron to 36,000, and Omar clears Kite to 36,000. Each check runs before the other clearance is saved. So both checks pass, and both pilots are told to climb.

> Think first: Ines and Omar both press Clear for 36,000 feet at the same moment. Both checks pass. How do we stop that?

| Option | Verdict |
|---|---|
| Lock the aircraft while its clearance is checked | Breaks: Heron and Kite are two aircraft with two locks, so both checks still run at once |
| Lock the pieces of sky the path goes through | Works at a cost: one long path needs many locks, and two paths can each wait for the other |
| Let the database run each check and save as if alone, and undo one of two that clash | Works at a cost: it's correct, but we still need one numbered order for the pilots, the consoles and the backup |
| One place, one at a time, in one log | Our pick |

So send every clearance through one place, one at a time. The clearance service takes a request and checks it against everything in force. If it's fine, the service adds it to the end of a log, a list that only grows. Then it takes the next request. Check and add are one action, so nothing can slip in between.

{{figure: same-moment@one-at-a-time}}

In {{fig:same-moment}}, Kite's request is taken first and becomes entry 42. Heron's is then checked with Kite's already there, and it's refused.

Each entry has the next number, and that number is the order. Every reader of the log sees the same one. This is a **total order**. No clock decides it. The two consoles' clocks differ a little, so "the earlier time wins" could pick the request that arrived second, after the first one was already sent.

Can one place keep up? Each aircraft gets a new clearance about every two minutes. For the whole country that's {{clearance_rate}}, or {{clearance_slot}} for each. One check, against flights held in memory, takes far less.

The cost is that every clearance waits for one place. If it stops, nobody can give one through the system. Step 10 deals with that.

Kite's clearance is first in the log, and it's sent. That doesn't mean the pilot has it.

## Step 5: The pilot doesn't answer {#no-answer}

Kite was sent 36,000 and has said nothing. At 10:05:20, Ines asks for 34,000 for Heron, the height Kite is meant to leave.

> Think first: Kite hasn't answered. Can Ines have the height it's meant to leave?

Silence has two causes. If the message to the pilot was lost, Kite is still at 34,000. If the pilot's answer was lost, it's already climbing. We can't tell which.

So don't guess. Hold every height Kite may be at: the old one, the new one, and those between. Two things free them.

- The new clearance is confirmed by the pilot. The pilot repeats it, which shows it arrived and was understood. That's a **readback**. It carries the clearance's number, so we know which one it answers.
- The old height is freed by the track. Kite must be 1,000 feet above a height, the space we always keep, before anyone else can have it.

{{figure: held-heights@freed}}

{{fig:held-heights}} shows how it goes.

1. At 10:05:20, Ines's request for 34,000 is refused, because Kite may still be there.
2. After {{reply_wait}} with no answer, the console tells Omar to call Kite by radio.
3. At 10:05:35, Kite's pilot reads back 36,000 and starts to climb.
4. At 10:06:05, Kite's track passes 35,000. Now 34,000 is free.
5. At 10:06:10, Heron is cleared to 34,000.

The {{reply_wait}} tells a person to act. It never frees a height. A timer that did would hand out 36,000 while Kite may be on its way there.

Sending the clearance again is safe, as long as it carries the same number, so the cockpit shows it once. But until an answer comes, we still don't know which height to free.

A pilot can also answer "unable", because the aircraft is too heavy to climb, for instance. Then it's the other way round. The new height is freed, and the old one stays held.

Each of these goes in the log too: a readback, a refusal, and every height that comes free. So anyone who reads the log knows what is held.

One more rule: until a clearance is answered, or its controller settles it by radio, the next one for that aircraft isn't sent over the data link. So a pilot can't read two in the wrong order.

The cost is that a quiet aircraft takes up more than one height, and its neighbours wait.

Every clearance now fits with every other. But an aircraft can still do something it wasn't cleared to do.

## Step 6: Warn before two aircraft are too close {#look-ahead}

Heron was cleared to 34,000, and its pilot read that back. But the pilot set 36,000, the height first asked for. Kite is there. The two fly at each other, closing at {{closing_speed}}.

> Think first: Heron and Kite are at the same height, flying at each other, 37 miles apart. When should we warn?

Look at the miles between them in {{fig:closing-gap}}. By the time they are {{too_close}} apart, they pass {{gap_gone}} later. No controller can call a pilot, and no pilot can turn, in that time.

{{figure: closing-gap}}

So warn on where aircraft will be. Every second, a conflict checker takes two tracks and runs both forward {{lookahead}}. It uses their present speed, direction and rate of climb. If they'd be {{too_close}} apart or less, at about the same height, both controllers get a warning, with the time left. This is a **short-term conflict alert**.

Heron starts to climb at 10:06:15, and is level at 36,000 by 10:07:45. At 10:08:00 it's at mile 64, and Kite is at mile 101. That's 37 miles.

In two minutes they close 32 of them, which leaves 5. So the warning fires now, at 10:08, for 10:10.

| Option | Verdict |
|---|---|
| Warn when two aircraft are under {{too_close}} apart | Breaks: they pass {{gap_gone}} later, too late for a call and a turn |
| Warn when an aircraft leaves its cleared height | Works at a cost: it catches Heron sooner, but says nothing about an aircraft with no clearance from us |
| Run both tracks forward and warn early | Our pick |

The check uses tracks, since a wrong height is exactly what a clearance doesn't show. And the system only warns. Ines decides what to do, and turns Heron by radio.

The check in step 3 has the same blind spot. Heron holds 34,000 there, but it's flying at 36,000. Another aircraft could be cleared straight into its path. So an aircraft that's off its clearance, or has none, also holds the height its track is at and the path ahead of it. It holds them until its controller puts it right.

Is {{lookahead}} enough? Add up the worst usual case, as {{fig:time-budget}} does.

{{figure: time-budget}}

- An aircraft seen only by radar can be a full turn old: {{radar_turn}}.
- Merging, checking and drawing take {{our_delay}} more.
- The controller's call and the pilot's turn take about {{people_time}}.

There's still room for one missed radar turn. Warning ten minutes ahead would be worse. Few aircraft fly straight for that long, so most warnings would be false, and controllers would stop heeding them.

The cost is mistakes both ways. A turn the checker can't foresee brings a late warning. A turn it doesn't know is planned brings a false one.

That's one pair. The sky has thousands of aircraft.

## Step 7: Check every pair that matters, every second {#near-pairs}

Compare every aircraft with every other, and {{aircraft_count}} make {{all_pairs}} to check every second. One processor core checks about {{pair_rate}}. So a few cores can do it today.

> Think first: Thousands of aircraft make millions of pairs each second. Which pairs can we skip without ever skipping one that matters?

But nearly all those pairs are hundreds of miles apart. And twice the aircraft is four times the pairs. So there's a lot of work to skip.

| Option | Verdict |
|---|---|
| Compare every pair | Works at a cost: fine today, but the work grows much faster than the traffic |
| Compare only aircraft in the same sector | Breaks: Heron and Kite are in two sectors, and meet at the line between them |
| Compare within a grid square and its neighbours | Our pick |

Lay a **spatial grid** over the map: squares {{cell_miles}} wide. Each second, put every aircraft in its square. Then compare it only with aircraft in its own square and the eight around it.

{{figure: sky-grid}}

In {{fig:sky-grid}}, Kite is in the square next to Heron's. The line between their sectors makes no difference.

For the width, take two of the fastest aircraft, flying straight at each other at {{top_speed}} each. They can be at most {{reach_miles}} apart and still get within {{too_close}} in {{lookahead}}. The squares are wider than that. So any such pair is in the same square, or in two that touch.

The grid leaves about {{near_pairs}}, a hundredth of the work. That leaves room for traffic to grow.

The cost is a rule to remember. If the top speed grows, or we look further ahead, the squares must grow first.

The check is right, and it's fast. But what if it isn't running?

## Step 8: Tell a safe sky from a stopped check {#silent-check}

Say the checker hangs at 10:07:55. At 10:08, Ines's screen shows no warning. That's also what a safe sky looks like.

> Think first: No warning on the screen. How does Ines know the sky is safe, and the checker hasn't just stopped?

{{figure: quiet-screens@with-heartbeat}}

A monitor that asks each program whether it's alive isn't enough. A checker can answer that question while its work is stuck.

So make quiet mean something. Every second, the checker sends each console a **heartbeat**, a short regular message that says it's working. This one carries the outcome of the work itself:

- how many aircraft were checked;
- how old the tracks were;
- the warning for a test pair.

The test pair is two made-up aircraft on a collision course. Controllers never see them. Their reports go in ahead of the tracker, like any others, so the pair tests the whole path from report to warning.

Now each kind of stop shows. If the checker hangs, no heartbeat comes. If the tracker hangs, the checker goes on comparing old positions, but the heartbeat gives their age away. If the test warning is missing, the checker is running and not finding.

The console does the watching. After {{silence_s}} without a good heartbeat, it sounds an alarm and shows "Not checking". Aircraft get the same rule. A dot with no fresh report is drawn as old, not as normal.

A console can hang too. So its screen shows a clock that ticks. If the clock stands still, the controller moves to the next desk.

A good heartbeat doesn't prove that every pair was judged right. It proves that fresh reports are going in and that warnings can come out.

The cost is one more thing that can raise a false alarm, on a slow network for instance. Missing a stopped check is worse.

Ines now knows within seconds that nobody is checking. But she still has nobody checking.

## Step 9: Keep seeing when the primary dies {#two-sites}

At 10:08, the site that runs all of this loses power. Call it site A.

> Think first: Site A loses power at 10:08. How do Ines and Omar still get their warning?

A spare server that starts from nothing has no tracks. A single radar report gives a place, not a speed. So for an aircraft seen only by radar, it takes {{cold_start}} to start up and learn how fast it moves. Two aircraft that close like Heron and Kite are {{cold_miles}} nearer by then, and nobody was warned.

| Option | Verdict |
|---|---|
| Start a spare when the primary dies | Breaks: a track needs a few turns of the radar before its speed is known, and nobody is warned until then |
| Copy the primary's tracks to a spare | Works at a cost: the spare starts quickly, but a primary that has gone wrong copies its wrong tracks too |
| Two sites, each working from the reports | Our pick |

So run it all twice, all the time. Radars and receivers send every report to two sites in different cities. Each site keeps its own tracks and runs its own checks. Neither asks the other. Two copies that both do the full work, all the time, are called **active-active**.

{{figure: spare-timeline}}

Both sites send dots, warnings and heartbeats to every console, over separate lines. The console draws site A's picture, and shows a warning if *either* site raises one. As {{fig:spare-timeline}} shows, nothing has to start or catch up.

The console judges each site by its own heartbeat. After {{silence_s}} without a good one from A, it draws B's picture and shows that A is down. So a site that still talks, but whose tracks have gone old, is dropped as well. "Not checking" now sounds only when neither site has a good heartbeat.

Don't wait for both sites to agree on a warning. When one is down, no warning would ever show.

Airlines file each flight plan with both sites too. And every console can draw any sector, so the next desk can stand in for a dead one.

We pay for twice the machines and lines. The two pictures differ by a hair, so a borderline warning can come from one site alone. We show it.

Two sites can both see. Can both of them give clearances?

## Step 10: Keep one order when sites lose touch {#one-primary}

Seeing twice is harmless. Clearing twice isn't. Say the line between A and B is cut, and both still run. B thinks A is dead and takes over. Now two new requests for 38,000 feet reach different sites, and each passes.

> Think first: B can't hear A. Should B start giving clearances?

A cut line and a dead site look the same from B. So B can't decide alone.

| Option | Verdict |
|---|---|
| B takes over when it can't hear A | Breaks: there can be two leaders at once |
| A person decides when to switch | Works at a cost: it's safe if they first make sure A is off, but it takes minutes |
| Two of three sites must save each clearance | Our pick |

Add a third, small site that only keeps the log. One site leads, which is A for now. Only the leader checks clearances and adds them. And a clearance counts, and is sent, only once two of the three sites have saved it.

Two of three is a **quorum**: enough of the sites to decide. Pick any two of the three, twice, and at least one site is in both picks. So two sides of a cut can't both have a quorum.

{{figure: cut-line@two-of-three}}

In {{fig:cut-line}}, only the line between A and B is cut. B asks the small site whether it may lead. The small site still hears A, so it says no. A goes on, saving each clearance at home and at the small site.

If A is really dead, the small site has stopped hearing it too. Then it agrees. A leader whose own tracks go old also gives up the lead. Three rules make the change safe:

1. Each new leader gets a number, higher than the last leader's. Every save and every message carries it.
2. Once the small site has agreed to B's number, it refuses A's saves.
3. Before its first clearance, B copies whatever it lacks from the small site. So it starts with every clearance that was ever sent. Then it gives the data link its number, and the link refuses any lower one.

So if A comes back and still thinks it leads, it can't save or send anything.

A changed flight plan is an entry in the same log. So the copies of the plans follow the same order.

What about a request in flight? Omar presses Clear just as A dies, and hears nothing. His console asks B, with the same request id.

If two sites had saved it, B has it by now, and says so. If not, B checks it as a new one. Either way, it's in the log once. If B can't tell whether the pilot got it, that's step 5 again: hold the old height and the new one, and ask.

Each clearance now waits for a trip to another city, a small part of a second. That doesn't slow the rest. The leader checks each request against its own log, including entries that no other site has saved yet. Then it takes the next one. Only the sending waits.

The bigger cost comes when A dies. New clearances pause for about {{takeover}} while B takes over. The picture and the warnings don't pause, and an urgent instruction goes by radio. If two of the three sites are lost, no clearance goes through the system until one is back.

Sites A and B run the same program. So they have the same faults.

## Step 11: Survive a fault that's in both sites {#plain-backup}

A repaired radar sends one report in a form that nobody tested. Site A's tracker crashes on it. Site B gets the same report, runs the same program, and crashes too.

> Think first: One bad report crashes site A, then site B. What do Ines and Omar work with now?

One cause that takes down every copy at once is a **common-mode failure**. More copies don't help.

| Option | Verdict |
|---|---|
| A third copy of the same system | Breaks: it gets the same report, and crashes the same way |
| Set aside a report that crashes the tracker, and restart | Works at a cost: worth doing, and we do, but it only helps with faults that crash on one bad message |
| A plain, separate system | Our pick |

Keep a third way of working that shares as little as it can. It's a small, plain system: other code, by another team, on its own machines, with its own lines from the radars. It has its own small screens at each desk, so a fault in the consoles can't reach it.

{{figure: same-fault@plain-one}}

It shows dots and heights. It doesn't look ahead, so it warns when two are still far more than {{too_close}} apart. That distance matches the wider space controllers keep while they use it. It has no flight plans and gives no clearances. It runs all day beside the real system, so it's never started cold.

If both sites go quiet, controllers turn to those screens. They hold new departures and move aircraft further apart. They give clearances by radio, and write them on paper. A printer at each desk prints every clearance as it's given, all day, so the last ones are already on paper.

It's a second system to build, test and practise with. Other code makes a shared fault unlikely, not impossible. And far fewer aircraft can fly while it's in use.

## The final design {#final}

Here's the whole system. Site B holds the same parts as site A: a tracker, a checker, a clearance service and a log. It's drawn as one box to keep the picture small.

{{figure: map}}

Three flows run through it. The first is a clearance on a normal day. Another flight, Tern 4, wants 38,000 feet.

{{figure: flow-clearance}}

The second is a report that ends in a warning.

{{figure: flow-warning}}

The third is the primary site failing.

{{figure: flow-failure}}

Here's what each part keeps. Tracks live only in memory. Fresh reports rebuild them within a minute or so. The log is on disk at three sites.

{{figure: stores}}

## In the interview {#interview}

Spend your time on what fails quietly. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what sees the aircraft, how close is too close, what may pause |
| 8 | Steps 1 and 2: one screen, one track |
| 12 | Steps 3 to 5: checking a clearance, one order, no answer |
| 8 | Steps 6 to 8: looking ahead, nearby pairs, a check that may have stopped |
| 12 | Steps 9 to 11: two sites, one leader, a plain backup |

Say early that load isn't the problem. Then say the split that matters most. Seeing and warning need no agreement, so they run twice and never pause. Giving clearances needs one order, so it may pause for a few seconds.

Expect a push on one of these. Each is answered under Go deeper.

- An echo has no name. Whose is it?
- How do you cut false warnings without missing a real one?
- An aircraft drops off radar. What do you show?
- How does a failed site come back?
- How would you know the system misses nothing?

What each level should show:

{{levels}}

## Recap {#recap}

At each point we asked what could go wrong quietly.

1. Reports that disagree: merge them into one track, and trust each by how good it is.
2. Clearances that may conflict: check each against all the others, one at a time, in one log.
3. A quiet pilot: hold every height it may be at, and let its track free them.
4. An aircraft that does the wrong thing: run tracks forward, and warn while there's time to turn.
5. A check that stops: send the outcome of the work every second, and treat silence as an alarm.
6. A site that dies: two sites both see all the time, and two of three agree on who gives clearances.
7. A fault in every copy: a plain system that shares as little as it can.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

Read these once the core makes sense.

### Echoes with no name, and broadcasts that lie {#nameless}

A transponder can fail. Then radar still gets an echo from the aircraft, but with no name and often no height. The tracker has to work out whose it is.

{{figure: which-track}}

It asks which track could have moved there. In {{fig:which-track}}, the echo is close to where Heron is due, and too far for Tern. So it goes to Heron.

Sometimes two tracks fit. Then the tracker keeps both choices open for a turn or two, and the next echoes settle it. While it's unsure, the console says so.

An echo that fits no track starts a new one, marked as unnamed. The checker still warns about it when it's near someone. With no height, it assumes the worst: that the two are at the same height.

The opposite problem is a broadcast that's wrong. A faulty GPS, or someone faking an aircraft, can send any position. Radar is the check. If the broadcast and the echo stay apart for a few turns, the tracker stops merging the broadcast and tells the controller.

### Fewer false warnings, without missing a real one {#false-alarms}

Say Heron climbs towards 34,000, with Kite level above it at 36,000. The checker draws a straight line on through Kite's height, and warns. But Heron will level off. {{fig:level-off}} shows both lines.

{{figure: level-off}}

We know the cleared height, so we can use it. But step 6 showed a pilot who went past it. So a cleared height may hold back a warning only while there's still time to act on one. Step 6 added that up. With a missed radar turn it comes to {{warning_needed}}, so we round up. If the two would be too close within {{hold_back}}, warn anyway.

That holds back only the earliest warnings, so some climbs still bring a false one. It's the price of catching a pilot who doesn't stop.

The cleared height also gives us a second warning, about one aircraft. If a track goes a few hundred feet past the height it was cleared for, tell its controller. That catches Heron about a minute sooner than the pair check does.

Before you change any setting, count both mistakes on recorded days: warnings that were false, and warnings that came late.

### An aircraft drops off radar {#lost-aircraft}

Reports stop for an aircraft behind a mountain, or one with a failed unit. Removing its dot would be the worst answer, because the aircraft is still there.

So the tracker moves the track on by its last speed and direction. That's called **coasting**. The console draws it as old, with the time since its last report.

The longer it coasts, the less we know. So the track carries a space the aircraft may be in, which grows every second. The checker uses the edge of that space, so it warns earlier. A big space can reach past the squares of step 7, so we put the aircraft in every square its space touches.

After a few missed turns, a person takes over. The controller calls the pilot, and keeps others away from every height the aircraft may use. Its clearances stay in force until someone closes them.

### Handing an aircraft to the next controller {#hand-over}

Heron leaves Ines's sector and enters the next one. Only one controller at a time may clear it, or two could give it different heights.

So the hand-over is an entry in the same log. Ines offers Heron, the next controller accepts, and the entry says who has it from now on. The clearance service refuses a request from anyone else. If nobody accepts, Ines still has it, and her console reminds her before Heron reaches the line.

A neighbouring country has its own system and its own log. We send it the flight, its height, and when it will cross. The flight stays ours until they say yes.

### An urgent turn, and the unit on board {#urgent-turn}

When a warning fires, Ines can't wait for a check. She turns Heron by radio at once, and enters the turn after. The service saves it even if it overlaps with something, because it has already happened. Then it warns about each overlap.

The unit on board may speak up too. It talks to the unit in the other aircraft, and tells one pilot to climb and the other to descend. If a controller says something different at that moment, the pilot follows the unit. It sees both aircraft now, and the controller's picture is a few seconds old.

The pilot tells the controller by radio, and the service holds every height the two may use until they report level.

### Bringing a failed site back {#site-returns}

Site A gets its power back. It doesn't lead again by itself. It may fail again, and each change of leader costs a pause.

1. It copies the log entries it missed. An entry that only A had saved never counted, so it's dropped.
2. It builds its tracks from the live reports. Its console link stays off.
3. It compares its tracks and its warnings with B's for a while.
4. When they match, it sends to consoles again, and saves log entries.
5. People hand the lead back at a quiet time, or leave it with B.

A new version goes in the same way, one site at a time. The other site stays on the old version for days. So a new fault takes down one site.

### One log, or one for each region {#one-log-or-many}

One log is enough for the load. We'd split it only for failure: one log that stops holds up new clearances for the whole country. With a log for each region, a failure stops one region.

The price is the flights that cross a line. A path through two regions needs both logs to hold its space before it's sent. If the second never answers, the first lets go, and the flight is cleared only as far as the line.

Start with one log.

### How we would know it misses nothing {#prove-it}

No design can promise that. We can look for misses, and make each one count.

- **Record every report.** Replay whole days through a new version before it goes live, and compare its warnings with the old one's.
- **Look for misses in the records.** Find every pair that did get too close, and check when the warning came. No warning, or a late one, is an incident, even if nobody was hurt.
- **Practise the plain backup.** Teams work on it at quiet times.

Some things stay unproved. Recorded days hold very few real conflicts. And two sites that agree may share a mistake. That's why the controller's own eyes, and the unit on board, stay part of the design.
