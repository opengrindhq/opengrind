## The question {#question}

A city wants an app for its buses and trains. Riders see where each one is and when it will reach their stop. They plan journeys with changes, and pay by tapping a phone on and off. Design the system behind it.

{{figure: question}}

We'll follow one rider, Nadia, on one evening. She's going home from Elm Street to Harbour: bus 14 to Central, then a train on the Red line. The 14 is running late, and on the way its mobile link fails.

The link comes back at 18:30. The bus then sends everything it was holding. {{fig:late-pair}} shows two of those messages.

{{figure: late-pair@both}}

Both are old. Can we throw them away? Step 8 answers for the first, and step 10 for the second.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How big is the city? | {{vehicles}} out at rush hour, {{stops}}, and {{riders}} a day. |
| What does a vehicle send us? | Where it is, every {{report_s}}, over a mobile link. The link drops for minutes at a time, sometimes for an hour. |
| How good must an arrival time be? | Within a minute or so when the bus is close. If a time isn't live, say so. |
| What makes one journey better than another? | Getting there first. Fewer changes can come later. |
| How do riders pay? | They tap a phone on a reader as they get on, and again as they get off. A change on the way is one journey with one fare. A day's fares never pass a set cap. |
| Must riders get on when the reader has no link? | Yes, always. A bus can't wait at the stop for us. |
| When must the money move? | By the next morning is fine. The app should show the day so far. |

So we're building live places and arrival times, journeys with changes, one right fare for each journey, and honest answers when a vehicle goes quiet.

An arrivals board opens in well under a second. A reader answers a tap within {{tap_budget_ms}}, link or no link. No tap a reader accepted is lost while the reader survives, and none is charged twice.

We're not writing the timetable, giving walking directions, or selling paper tickets and monthly passes.

## The numbers that matter {#numbers}

Two rates decide this design. Every number here is an assumption about one large city, or worked out from them.

- **Vehicles report {{report_rate}}.** One database can write them all.
- **Riders ask for a board {{board_reads}}.** That's every open app at rush hour, asking again every {{refresh_s}}.

Riders ask far more often than buses report. So step 5 works out arrival times when a bus reports, not when a rider asks.

{{all-numbers}}

## Step 1: Show the next bus from the timetable {#timetable}

It's 17:43. Nadia is at the Elm Street stop, and wants to know when the next 14 comes.

> Think first: What's the least we can build that tells Nadia when the next 14 is due?

The city already has a timetable, so start there. A line is a fixed route, such as the 14's. It runs many times a day, and we call each run a trip.

The timetable is a table with one row per trip per stop. A row is a **stop time**: this trip is due at this stop at this time.

{{figure: timetable-rows}}

Nadia's app asks an arrivals service, which is one server for now. It reads the rows for her stop that are still to come, soonest first.

```sql
-- the board at Elm Street, at 17:43
SELECT line, trip, due
FROM timetable
WHERE stop = 'Elm Street' AND due >= '17:43'
ORDER BY due
LIMIT 5;
```

The answer is 17:44. {{fig:route-times}} has that trip at four of its stops.

{{figure: route-times@timetable}}

Could we track the buses, and drop the timetable? No. A bus that hasn't set off yet has no place on the road, and only the timetable has a time for it. So we'll keep the timetable to the end, and correct it.

But this answer was written weeks ago. It knows nothing about this evening. The board says 17:44, and no bus is in sight. Where is it?

## Step 2: Show where every bus is {#live-map}

Nadia wants to see the bus itself. Each bus has a small computer with a satellite receiver, and can tell us where it is every {{report_s}}.

> Think first: A bus sends its place every {{report_s}}. What do we keep, and when does a new report replace the old one?

A report says which bus, which trip, where it is, and when it measured that. A location service takes the reports and keeps one row per bus. The app asks for the 14s and draws them on a map.

A train underground sees no satellite. There, the line's signals report which stretch of track each train is on. The rest works the same way.

It's tempting to let each new report replace the last. {{fig:two-reports}} shows that going wrong. The first report gets no answer, so the bus sends it again, and it lands after the second. By arrival, the older place wins, and the bus on the map jumps backwards.

{{figure: two-reports}}

So a report replaces the row only if it was *measured* later. The time something happened is its **event time**, as opposed to when we heard about it.

In the statement below, `ON CONFLICT` means "if this bus already has a row, update that row instead".

```sql
-- the report measured at 17:43:00, landing late
INSERT INTO places (bus, trip, place, measured)
VALUES ('B207', 'T81', 'Mill Road', '17:43:00')
ON CONFLICT (bus) DO UPDATE
SET trip = EXCLUDED.trip, place = EXCLUDED.place,
    measured = EXCLUDED.measured
WHERE places.measured < EXCLUDED.measured;  -- 17:43:05 is there already, so nothing changes
```

The check and the write are one statement, so two reports can't both pass the check at once. Satellite signals carry the time too, so a bus's clock is right.

The rate is no trouble. We get {{report_rate}}, and one database takes about {{db_writes}}.

The cost: only the newest place is kept. Anything we want to learn from older ones needs its own home.

Now the map shows a bus at Mill Road. But Nadia didn't ask where it is. She asked when it comes.

## Step 3: Turn a place into an arrival time {#delay}

At 17:43 the 14 is at Mill Road. The board at Elm Street still says 17:44, two stops further on.

> Think first: The 14 is at Mill Road at 17:43. The timetable had it there at 17:38. When will it reach Elm Street, and Central?

Dividing the distance left by the bus's speed won't do. At Mill Road the bus is standing, so its speed is zero, and the answer would be never.

Compare the bus with its own timetable instead. It was due at Mill Road at 17:38, and it's there at 17:43. That gap of 5 minutes is the trip's **schedule deviation**, usually just called its delay. Add it to every stop still ahead.

{{figure: route-times@same-delay}}

One number for the trip corrects the whole rest of its timetable. Between two stops, take the share of the way: a bus halfway there should be halfway between their two times.

The location service works the delay out with each report, and saves it on the bus's row. The arrivals service adds it as it reads. It must sort and filter by the corrected time. By the timetable, this 14 has gone by 17:45, and it would vanish from the board while Nadia waits for it.

This assumes the bus stays exactly this late to the end of the line. It won't. There are roadworks between Mill Road and Bridge Street, and every bus loses more time there.

## Step 4: Learn from the buses just ahead {#last-buses}

The timetable gives 3 minutes from Mill Road to Bridge Street. This evening the last three buses took 5, 6 and 7. So a late 14 is about to get later.

> Think first: The 14 is about to enter the roadworks. What do we already know about how long they take tonight?

{{figure: hop-minutes}}

The buses just ahead have been through the roadworks. So cut the route into **hops**, each from one stop to the next. When a bus reaches a stop, save how long that hop just took, with the day and the trip. Buses of other lines count too, if they go straight from the one stop to the other.

To predict, start from where the bus is and add up the hops ahead, each at what the last few buses took. Between two stops, count only the part still ahead. Here that's 6 minutes to Bridge Street, then the usual 3 to Elm Street. So 17:43 becomes 17:52, not 17:49.

{{figure: route-times@by-hop}}

Only buses that passed in the last half hour count as "the last few", since traffic changes. When none has, use the usual time for that hop at that hour of the day. A nightly job works those out from the saved hop times.

| Option | Verdict |
|---|---|
| Keep the same delay to the end of the line | Works at a cost: good for a stop or two, wrong wherever the road ahead isn't what the timetable expects |
| Add up the hops, at what the last few buses took | Our pick |
| A trained model, fed the same hop times plus weather and crowds | Works at a cost: it can do better further ahead, but must first beat this sum on saved evenings |

The cost is work. Every answer now adds up a list of hops, for each bus on its way to the stop. And Nadia isn't the only one asking.

## Step 5: Answer everyone at every stop {#ready-boards}

At rush hour the open apps ask {{board_reads}}. One database answers about {{db_reads}} of this kind, and each answer now adds up hops.

> Think first: Riders ask {{board_reads}}. Buses report {{report_rate}}. When should we work out an arrival time?

{{figure: reads-reports}}

Everyone at Elm Street sees the same board. It changes when a bus reports, not when someone looks. So do the work once, as each report comes in, and keep every board ready. That's **stream processing**: working each message out as it arrives.

The location service now puts each report on a **log**, such as Kafka. A log is a list of messages that only grows, and each reader works through it in order. Reports are filed by vehicle, so one prediction worker gets all of the 14's reports, in the order they reached us. It remembers what the bus did a moment ago.

{{figure: one-report}}

{{fig:one-report}} shows one report at work. The worker adds up the hops ahead, and writes the 14's row on the board of each stop. A row holds the trip's predicted time, and when the bus was last seen.

A report sent again can still land behind a newer one. So a row follows step 2's rule: only a report measured later may replace it. The check and the write are one step, so two workers can't both pass the check.

Boards live in an in-memory store, such as Redis, which is fast because it keeps everything in memory. The worker also saves the newest place and the hop times now. It holds the hop times of the last half hour itself, and fetches new ones every few seconds.

The arrivals service is several identical servers by now, behind a load balancer, which shares the asks out among them. Each starts from the timetable, which it keeps in its own memory. It takes all of the stop's trips, on the road or not. Then it reads one board, and each row there takes the place of its trip's timetable time.

- A very late bus stays on the board, because its row does.
- A bus that has passed has a row that says so, under the same rule. Otherwise an early bus would come back from the timetable.
- An old row goes by itself, {{row_life}} after its last write. The timetable is still underneath.

| Option | Verdict |
|---|---|
| Copies of the database, to share the reads | Works at a cost: several machines work out the same boards, over and over |
| Keep each stop's answer in a cache, a fast store of ready answers, for a few seconds | Works at a cost: a sound second choice, but each stop ahead adds up the same bus's hops again |
| Work out each bus's times as it reports, and keep every board ready | Our pick |

The cost is many small writes. One report rewrites a dozen or so boards, so that's {{row_writes}} in all. And we make boards nobody is looking at.

Memory is quick enough for it. One such machine takes about {{store_ops}}, reads and writes together. A second holds a copy, ready to take over.

The map costs less. Everyone looking at a line sees the same buses, so each location server reads a line once every {{report_s}} at most, and shares the answer.

Nadia knows when the 14 comes. She doesn't know how best to get to Harbour.

## Step 6: Plan a journey with a change {#plan}

Nadia wants to get from Elm Street to Harbour. Bus 22 goes all the way, slowly. The 14 and the Red line may be faster, if the change works.

{{figure: two-ways}}

> Think first: From Elm Street at 17:43, what's the earliest we can be at Harbour, and how would a program find it?

Start with the timetable alone. The first idea is a map of the lines with a fixed time on each hop, and a search for the way with the smallest total. That's a shortest path, and it breaks at the change.

Miss a train by a minute, and the change costs the wait for the next one. That wait isn't on any map. It depends on the minute you arrive.

So put every hop of the day in one list, sorted by when it leaves. Keep one note per stop: the earliest we can be there. Then read the list once, from 17:43 on. This is a **connection scan**.

For each hop, ask two things:

1. Can we catch it? Yes, if we're already on that trip. Otherwise we must be at its stop before it leaves, with time to change. Getting on at Elm Street, where Nadia is standing, needs no change time.
2. Does it get us somewhere sooner? If it arrives earlier than the note for its next stop, write the new time, and what brought us.

{{figure: scan@plan}}

In {{fig:scan}} each ride is drawn as one hop. The 17:48 train is no use, because we aren't at Central yet. We get there at 17:54, and changing takes 3 minutes. So we take the 17:58.

That's Harbour by 18:13, which beats the 22's 18:35. Every hop after 18:13 leaves too late to help, so stop. Then follow the notes back to read the journey.

One pass is enough. A hop that leaves later can't help us catch one that left before.

The day's list is only {{day_hops_bytes}}, so a planner keeps it in memory. A plan reads about an hour of it, {{hour_hops}} at rush hour, and that takes {{scan_ms}}.

At {{plan_rate}}, that keeps {{plan_cores}} busy. A few machines do, with one to spare.

| Option | Verdict |
|---|---|
| Shortest path, with a fixed time on each hop | Breaks: the wait at a change depends on when you get there |
| Dijkstra's search: always go on from the stop we can reach soonest | Works at a cost: right too, but it jumps around memory for the same answer |
| One pass over the hops, in the order they leave | Our pick |

It gives one answer, the earliest arrival. Fewer changes come under Go deeper. And this list is the timetable's. The 14 isn't running to it.

## Step 7: Plan with the buses as they are {#live-plan}

The plan says Harbour at 18:13. But the 14 will reach Central at 18:02, and the 17:58 train will have gone.

> Think first: The 14 will be 8 minutes late at Central. When does Nadia get to Harbour now?

Keep the same pass, and change the list it reads. Every {{rebuild_s}}, each planner reads the boards. It puts the predicted times in place of the timetable's, for trips on the road, and sorts the next few hours again.

It builds the new list beside the old one, then switches, so no plan reads half of each. Trips that haven't set off keep their timetable times.

{{figure: scan@live-plan}}

The 14 has moved down the list. It gets to Central at 18:02, and with 3 minutes to change, that's 18:05. So Nadia takes the 18:08, and is home at 18:23, still before the 22.

{{figure: change-gap}}

Adding the 8 minutes to 18:13 would give 18:21, and no train arrives then. The bus is eight minutes late and Nadia is ten, because she misses the 17:58 and the next train is ten minutes behind it.

The app asks again while she's on her way. If a change stops working, it tells her.

The cost is a plan that can be {{rebuild_s}} behind the boards. And a time two hours ahead is still mostly the timetable.

All of this trusts that buses keep reporting. At 17:46, the 14 stops.

## Step 8: Stay honest when a bus goes quiet {#quiet-bus}

At 17:46 the 14's link fails, halfway to Bridge Street. No report arrives, so no worker runs, and nothing on the board changes. Nadia looks at 17:50.

> Think first: The 14 was last seen at 17:46. It's 17:50. What should the board at Elm Street say, and who decides to change it?

Leaving the last answer up is a lie in waiting. The bus may have broken down, and the board would still say 17:52, live, at 18:15.

Going straight back to the timetable is worse. It says 17:44, which has passed. So the bus would vanish from the board three minutes before it comes, and Nadia would walk away.

Instead, let the row tell its own age. It already says when the bus was last seen, so the arrivals service picks the words as it answers.

| Last seen | The board says |
|---|---|
| In the last {{live_s}} | The predicted time, marked "live" |
| Up to {{estimate_min}} ago | The same time, marked "estimated, last seen 17:46" |
| Longer ago | The timetable's time, marked "timetable" |
| Any age, once the time to show has passed | "No live data since 17:46", with the next bus under it |

{{figure: elm-board}}

Giving a poorer answer that says it's poorer is **graceful degradation**.

And no program has to notice the silence. That matters when the fault is ours. If every worker stops, the rows grow old. Boards turn to estimates, then to the timetable of step 1.

The planner follows the same rule when it rebuilds its list. So does the map: a bus we haven't heard from in {{live_s}} is drawn in grey, with "last seen 17:46".

At 18:30 the link returns. The bus sends where it is now first, then 44 minutes of old places. Every board row it could touch comes from a newer report, so an old place changes no board. Here is the first of our two messages, settled.

{{figure: late-pair@places}}

The old places still say how long each hop took. A worker never times a hop across a gap in the reports, or 17:46 to 18:30 would look like one very slow hop.

The old places fill the gap. Taken in the order they were measured, they go into the hop times, filed by when the bus passed. That was more than half an hour ago, so they don't count as "the last few buses". They only add to the usual times.

The cost: a quiet bus that turned back or broke down shows a wrong estimate for up to {{estimate_min}}. The label is what makes that honest.

The bus is still cut off when it opens its doors. Nadia holds up her phone to pay.

## Step 9: Let Nadia on without asking us {#tap}

It's 17:53, and the bus has had no link for 7 minutes. Nadia taps. The reader must answer within {{tap_budget_ms}}, with a queue behind her.

> Think first: The bus can't reach us, and Nadia taps. What can the reader check by itself, and what must it keep?

The reader decides alone. It checks that her card is genuine, and that its number isn't on a list of blocked cards it downloaded earlier.

> Know first: keys can come in pairs. What a secret key signs, anyone can check with its public key, and nobody can sign without the secret one. Nadia's phone holds a secret key that never leaves it. The reader sends a fresh random number, the phone signs it, and the reader checks that signature. How does it trust the card's public key? The bank that issued the card has signed it, and the reader downloaded the bank's own public key earlier.

{{figure: reader-alone}}

Then the reader saves the tap on its own disk, and only after that shows green. If it showed green first and lost power, a ride would be gone. A tap is a small record: an id, the card, on or off, the stop, and the time on the reader's clock.

When the bus has a link, it sends its taps, and a tap service stores them. The reader deletes a tap only once the service says it's safe, on two machines. If that answer gets lost, the reader sends the tap again. Its id is the same, so only one copy is kept.

No fare is worked out here. The reader records who tapped, where and when. The money and the rules live with us, in the rider's account. This is **account-based ticketing**.

| Option | Verdict |
|---|---|
| Ask our servers on every tap | Breaks: the link has been down for 7 minutes, and the queue is at the door now |
| Keep a balance on the card, and let the reader take money off it | Works at a cost: every fare rule lives in every reader, and a lost card loses its money |
| Record the tap, and work out the fare later | Our pick |

The cost is some unpaid rides. Someone whose card can't pay keeps riding until the blocked list catches up, so we can lose about a day of their fares.

The bus's taps will also reach us long after the ones from the Red line's gate.

## Step 10: Turn four taps into one fare {#journey}

Nadia taps off at Central at 18:03, taps on at the Red line's gate at 18:06, and is home at Harbour at 18:23. At that moment we hold two of her four taps. The bus's two, which are older, land at 18:30.

{{figure: tap-arrivals}}

> Think first: The Red line's taps are here at 18:23. The bus's taps, which are older, land at 18:30. How do we get one fare of 3.00 dollars?

A bus ride alone is 2.00 dollars and a metro ride 2.40. One journey with a change is 3.00. If we charged each ride at its tap off, Nadia would pay for both, 4.40 in all.

Dropping the late taps would be wrong too. A newer place replaces an older one. But no later tap says that Nadia was on the 14.

{{figure: late-pair@taps}}

So keep every tap as a fact, and never edit it. Don't store "Nadia's current ride" and change it as taps come in. To get her fare, start from all of the day's taps for her card:

1. Sort them by when they were made.
2. Pair each tap on with the next tap off. That's a ride.
3. Join a ride to the one before it if she tapped on within {{change_window}} of the last tap off.
4. Look up the fare of each journey, and stop at the day's cap.

{{figure: pairing@journey}}

When a late tap arrives, do it all again. It's a handful of rows, and the order they arrived in no longer matters. Keeping every event, and working out the present from all of them, is **event sourcing**.

The app's "today so far" is worked out this way each time it's opened, cap included. We take {{tap_rate}} at rush hour, so one database holds the taps, with a second copy.

The cost is a number that moves. The app can show 2.40 dollars at 18:23 and 3.00 at 18:30, which is why it says "so far". So when do we take the money?

## Step 11: Charge each day once {#charge}

Had we charged Nadia's card at 18:23, we'd have to charge it again at 18:30. And a charge can time out, with no word on whether it went through.

> Think first: When do we take the money, and what do we do if the payment provider never answers?

Wait. At 4:00, when the night is quietest, a charge job closes the day. By then nearly every bus is back in its depot, with a link. For each card, the job works out the day's fares from all the taps so far, as in step 10.

It writes one charge row, and marks the taps it counted. The row and the marks are one transaction: both are saved, or neither is. The row's key, the name nothing else shares, is the card, the day and a correction number, which is 0 for now.

{{figure: pairing@charge}}

Both copies of the database must hold the row before any money is asked for. Otherwise a lost machine could take the row with it, and the job might write it again with a different amount.

Then it asks the payment provider for the money, and sends that key along. {{fig:charge-retry}} shows the answer getting lost. We can't tell whether Nadia has paid.

So the job asks again, for the same row's amount and with the same key. The provider has seen the key, and returns its first result.

{{figure: charge-retry}}

A key that makes it safe to ask twice is an **idempotency key**. It covers our own crashes too. A job that starts again finds the row already there, and asks with its key.

Providers forget a key after a while, often a day. So the job repeats a request only while the key is sure to be remembered. After that it looks the charge up at the provider, and a person settles what's still unclear.

The job also keeps a steady pace. One charge for each rider, done in {{charge_hours}}, is {{charge_rate}}, and the provider must agree to take that.

A tap on with no tap off is charged the highest fare on that line, and only now. Until the day closes, the tap off may just be late. If a reader on that line has been silent since, the tap off may be stuck in it, so that card's day waits one more night.

A tap that comes in after the close has no mark. So the next night's job sees it, and works that day out again. It writes a new row for the difference, to charge or to give back.

That row has correction number 1, and so a key of its own. With the first night's key, the provider would only repeat its first answer, and no money would move.

The cost: we carry a day's fares before we know a card can pay. If the bank says no, the card goes on the blocked list until the debt is paid.

## The final design {#final}

Here's the whole system. Every arrival time still starts from the timetable.

{{figure: map}}

Three flows run through it. The first is a report on an evening when every link is up.

{{figure: flow-report}}

The second is a rider's look at one board.

{{figure: flow-look}}

The third is money: the reader's part in under a second, and the rest at night.

{{figure: flow-tap}}

And here's what each part keeps. The planners hold their list of hops in memory, and build it again from the timetable and the boards.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: how a place becomes a time, what the board says when a bus is quiet, and the late taps. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how big, how good a time, how riders pay, taps with no link |
| 5 | Steps 1 and 2: the timetable, and the newest place of each bus |
| 12 | Steps 3 to 5: the delay, the buses ahead, boards kept ready |
| 8 | Steps 6 and 7: a journey with a change, then with live times |
| 5 | Step 8: a bus that goes quiet |
| 10 | Steps 9 to 11: the tap, the fare, the charge |

Expect a push on one of these, all answered under Go deeper.

- A driver picks the wrong trip. What do riders see?
- How do you know your times are any good?
- A prediction worker dies. Who notices?
- Nadia forgets to tap off. What does she pay?
- What about ten times the city?

What each level should show:

{{levels}}

## Recap {#recap}

We started from a timetable, and met one more need at a time.

1. When is the next bus? Read the timetable.
2. Where is it? Keep its newest place, by when it was measured.
3. When will it come? Add its delay, then learn from the buses ahead.
4. Everyone asks at once: keep every board ready.
5. How do I cross town? One pass over the hops, with live times.
6. The bus goes quiet: say how old the answer is.
7. She pays with no link: the reader decides, saves and sends later.
8. Taps come late: work the fare out again from all of them.
9. Money moves once: wait for the night, and send a key.

An old place can be ignored, because a newer one replaces it. An old tap never can.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### The wrong trip, and the bus that never comes {#wrong-trip}

The city's plan says which bus runs which trip, and the driver confirms it at the start.

Satellite places are noisy, so a bus can seem to be in the next street. We move each place to the nearest point on the trip's route, which is called **map matching**. A route can use one street twice, and then we also need its last places, as {{fig:loop-route}} shows.

{{figure: loop-route}}

If a bus stays far from its route for a few minutes, the driver has picked the wrong trip, or there's a detour. The worker stops predicting for it, so its rows age and turn to the timetable. If the places fit another trip that has no bus, the control room is asked to swap them.

A cancelled trip is different. The timetable has it, and no bus will ever report. So the control room marks it cancelled, and that mark hides it from boards and planners.

### Are our arrival times any good? {#good-times}

Save a sample of predictions, and compare each with when the bus came. Group them by how far ahead they were made, since 2 minutes ahead is easier than 20.

A time that's too early costs a rider a short wait. One that's too late costs her the bus. So when unsure, show the earlier time.

Two rules help:

- A bus running early waits at certain stops until it's due. So don't predict that it leaves them before the timetable says.
- A bus runs many trips a day. If it ends this one late, the next can't start on time. So that trip's times start from its bus's predicted end, plus a few minutes to turn round.

### A prediction worker dies, or the boards are lost {#worker-dies}

A worker shows it's alive by coming back to the log for more reports, every second or so. So one that hangs goes silent, just like one that died.

After 20 seconds of silence, the log gives its buses to another worker. That one reads on from the first one's saved position. A worker saves its position only once its writes are in.

{{figure: worker-dies}}

In {{fig:worker-dies}} the second worker has caught up 24 seconds after the first one's last write. That's inside the {{live_s}} we call live, which is why we picked 20.

The first worker may only have been stuck, and wake up. Its late writes carry an older measured time than the row has, and a row takes only a newer one. So they change nothing.

A hop saved twice has the same day, trip and stop, so it's one row. Tomorrow's run of the trip gets a row of its own.

If the board store is lost, its copy takes over. If both are gone, boards show the timetable. Every bus that has a link reports within {{report_s}}, and each report fills the boards ahead of it. Quiet buses show the timetable until they're back, and stay grey on the map.

### Fewer changes, a tight change, or a step-free way {#better-plans}

Nadia may prefer one seat to the fastest way. So find the best arrival for each number of changes, and show both.

{{figure: plan-choices}}

One way is to search in rounds. The first round finds every stop we can reach on one vehicle. The second starts from those and allows one change, and so on. Each round reads whole trips, so staying aboard is free.

A change with one minute to spare is a gamble. Show it, but show the next train too.

A walk between two close stops has no leaving time, so it can't sit in the sorted list. Instead, each time a stop's earliest time improves, try the stops within a short walk too: that time, plus the minutes on foot.

For a rider who can't use stairs, leave out changes at stations with no working lift.

### When Nadia forgets to tap off {#forgot-tap}

A forgotten tap looks the same as a late one. But we know when we last heard from each reader. If one on her line has been silent since her tap on, it may still hold her tap off. Then her day waits one more night, no longer.

If none has, she forgot. So at 4:00 she pays the highest fare on that line. That stops people skipping the tap to pay less.

Two taps on in a row mean the first ride was never closed. It gets the highest fare, and the second starts afresh. A second tap on the same reader within a few seconds isn't a new tap: it shows green again and saves nothing.

Let her fix it. The app asks where she got off, and accepts a few such answers a year without question. A fix is a new record, not an edit, so the next night's job gives back the difference.

### Taps that are stolen, copied or early {#safe-taps}

A stolen reader, or one whose disk dies, takes its unsent taps with it. The city bears that, not the rider. Taps on the disk are encrypted, and readers hold no secret that could make a new card.

Linked readers fetch changes to the blocked list every few minutes. A bus that's cut off keeps its old list, so a blocked card may get a few more rides. If one card taps in two far places at once, block it and ask the bank.

The reader's clock decides when a tap was made, never the phone's, since a rider can change her own. Readers send their clock with each batch, and the tap service corrects any that has drifted.

Taps also say where someone has been. Store a stand-in for the card number, and drop the stops once refunds have closed.

### A new timetable, and buses after midnight {#new-timetable}

Tuesday's last buses run into Wednesday. To riders it's still Tuesday night. So a **service day** runs from 4:00 to 4:00, and the 0:30 bus belongs to the day before.

{{figure: after-midnight}}

That's also why the charge job runs at 4:00.

A new timetable is loaded beside the old one, with the date it starts. Check it before that date: every trip's times go up, every stop exists, and the number of trips is close to last season's. Then switch at 4:00, in every service at once.

Changes on the day, such as an extra bus or a cancelled trip, are rows laid over the timetable. The services pick them up within a minute.

### Ten times the city, and other ways {#ten-times}

Boards split by stop, since a rider reads one stop. At ten times the load they take {{big_ops}}, so at least {{big_stores}}, each with a copy, and one or two to spare. Workers split by vehicle, and one that's lost at rush hour hands its buses to the others.

The newest places outgrow their database: {{big_reports}}, where one takes {{db_writes}}. So move them to an in-memory machine of their own, with a copy. If both are lost, linked buses fill them again within {{report_s}}. Hop times and taps still fit where they are.

Planning grows faster than the rest. Ten times the riders each read a list ten times as long, so it needs {{big_cores}}. Ten separate cities can keep their own planners and lists, and need a hundred.

A big station in a storm is one board that everyone reads. Each arrivals server keeps a copy of it for a second, so the store sees a few reads a second, not thousands.

Could we push each change to the phones instead? That holds a line open to {{open_apps}}. Asking every {{refresh_s}} is simpler, and fresh enough for a board that shows whole minutes. Push suits one thing better: telling Nadia that her change won't work.
