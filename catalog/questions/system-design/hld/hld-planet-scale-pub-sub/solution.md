## The question {#question}

A large company runs dozens of services in data centres around the world. When something changes in one of them, the others need to hear about it.

Build the service that carries that news. A service that has news publishes an event. Every service that asked for that kind of event gets it, wherever it runs.

The company's data centres are grouped into **regions**, such as Frankfurt or Singapore. Any region may **go dark**: everything in it stops, or can't be reached. Still, no event may be lost, or arrive out of order.

{{figure: question}}

Here's one problem to keep in mind. The company's People service publishes who may use what. In Frankfurt, Ines lets Theo, a contractor, into the company's systems. Five seconds later in Singapore, Omar shuts him out.

Wiki runs in São Paulo, and keeps its own copy of who may come in. The link from Frankfurt is slow that morning. {{fig:theo-order}} shows what Wiki sees.

{{figure: theo-order@two-arrivals}}

Wiki applies each event as it comes. May Theo in now? Step 4 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Which events must stay in order? | Events about the same key, such as one person. Two people's events may mix any way. |
| If two regions publish about one key, whose order counts? | Any order, as long as everyone sees the same one. But an event sent after another was accepted comes after it. |
| Where do a key's events come from? | Nearly all from one region, near the people who use it. Now and then from another. |
| What must an accepted event survive? | The loss of any one region, for good. If two go at once, you may stop accepting, but never guess. |
| May a subscriber see an event twice? | Rarely, after a crash or a move. It must never miss one without being told. |
| How far back can it read again? | A week. |
| What does a producer do while we can't accept? | It gets an error, or no answer. It keeps the event, and sends it again. |

A **producer** is a service that publishes, and a **subscriber** is one that reads. A subscriber can join, leave, come back, or read again from a point in time.

An event should be accepted within {{accept_goal}} in the region its key belongs to, when another region is close by. On a normal day, every region sees it within a second or so.

We're not building one order for every event together, or a way to filter events by what they contain.

## The numbers that matter {#numbers}

The times and rates are assumptions for one imagined company. Trips are there and back, on a slow day. Three numbers decide the design.

- **Singapore to Frankfurt and back takes {{far_trip}}.** That's more than the whole time we may take, so events can't all go to one region.
- **Frankfurt to Dublin and back takes {{near_trip}}.** That's short enough to wait for a second region before we say yes.
- **One topic, meaning events of one kind, gets {{home_rate}} from Frankfurt alone.** One ordered list can't take that, so it must be split.

{{all-numbers}}

## Step 1: Keep every event in one numbered list {#one-log}

Wiki and Payroll each need every event about Theo, in order. Payroll is quick and Wiki is often slow. Neither should hold up the other.

> Think first: What is the simplest way to get both of Theo's events to Wiki and Payroll, in order, when either may be slow?

Start with one region, Frankfurt. A topic is a named stream of events, such as "access changes". For each topic, Frankfurt keeps a **log**: a list on disk that only grows at the end.

Each new event gets the next number, called its **offset**: how far it is from the start of the log. Theo's "in" is 41 and his "out" is 42. A subscriber reads in order, and remembers the number it wants next. {{fig:one-list}} shows two of them at work.

{{figure: one-list}}

Reading removes nothing. So Wiki can be an hour behind, and Payroll never notices.

| Option | Verdict |
|---|---|
| The People service calls each subscriber itself | Breaks: one that is down holds up the event, or misses it |
| A queue for each subscriber, emptied as it's read | Works at a cost: a copy of every event for each one, and nothing left to read again |
| One log, read by number | Our pick |

The log must survive a broken machine too. A region has three zones, which are separate buildings, and each keeps the log. The producer hears "yes, accepted" once two zones have saved its event.

The list keeps growing, so old events must go some day. We keep a week, and step 11 comes back to that.

This works well for anyone near Frankfurt. Everyone else reads and publishes across an ocean.

## Step 2: Let every region read from its own copy {#local-copies}

The busiest topic carries {{topic_bytes}}. In Singapore, {{near_readers}} read it, each from Frankfurt. The same events cross the ocean that many times, {{ocean_bytes}} in all, and we pay for each trip. If Frankfurt stops, so does all reading.

> Think first: {{near_readers}} in Singapore all read the same topic from Frankfurt. What would you change?

Keep a **replica**, a full copy of the log, in each region that has a subscriber. The copy pulls every event across the ocean once. Singapore's services then read that copy, a short trip away.

{{figure: ocean-pulls}}

The copy keeps the numbers the events already have. Event 42 is Theo's "out" in Frankfurt, and it's 42 in São Paulo too. So a copy that has 40 and is handed 42 knows that it's missing 41, and asks for it.

| Option | Verdict |
|---|---|
| Keep reading from Frankfurt | Works at a cost: we pay for each trip, and all reading stops with Frankfurt |
| Copy the events, and number them again in each region | Breaks: Frankfurt's 42 may be 17 in Singapore. A copy that restarts can't tell if it already has it, so it repeats some events or skips some |
| One copy in each region, with Frankfurt's numbers | Our pick |

There are two costs. A copy runs a moment behind Frankfurt, and more when a link is slow. And each region stores a week of every topic it reads.

Reading is local now. Every publish still goes to Frankfurt.

## Step 3: Accept events close to their producer {#every-region}

Omar's team in Singapore publishes all day about its own staff. Each event goes to Frankfurt and back, which takes {{far_trip}}. We have {{accept_goal}} to accept it.

> Think first: Singapore's events about Singapore's staff all go to Frankfurt first. How do we accept them faster?

Give every region a log of its own that takes new events. In each region, a **gateway** is the server that takes them in. A producer sends its event to the gateway nearby, which adds it to that region's log.

{{figure: publish-trip}}

As {{fig:publish-trip}} shows, a save in Singapore fits easily. Every region now takes new events, not only one. That is called **active-active**.

Each region's log is copied to every region that wants it, just as in step 2. So Wiki in São Paulo now reads one log for each region. For now, an event goes on the log of the region where it was published.

Two other ideas come up.

- Move the one log somewhere in the middle. Some continent is always an ocean away.
- Say yes in Singapore, then pass the event on to Frankfurt. That yes is for an event with no number yet. If it gets lost on the way to Frankfurt, no log has it, and its producer thinks it's safe.

The cost is order. Each log has its own numbers, and between two logs there is no order at all. Ines's event is on Frankfurt's log, and Omar's is on Singapore's. That's the problem from the start.

## Step 4: Give each key one region that decides its order {#one-home}

Theo's "in" is on Frankfurt's log, and his "out" is on Singapore's. Frankfurt's link is slow, so Wiki sees "out" first and "in" second. Theo keeps his access for good.

> Think first: Ines publishes in Frankfurt and Omar in Singapore, both about Theo. How do we make every subscriber see the same order?

Let one region decide. Each key gets a **home region**, the only one that may add its events to a log. Theo's record was made in Frankfurt, so his key was made to start with `fra`: it's `fra-theo`. Any gateway can read his home from that first part.

Omar's event goes in at Singapore's gateway, which sends it on to Frankfurt. There it lands after Ines's, as 42.

{{figure: theo-order@one-home}}

Every copy follows Frankfurt's order. However slow the link is, Wiki sees 41 and then 42.

| Option | Verdict |
|---|---|
| Stamp each event with the time, and let subscribers sort | Breaks: two regions' clocks disagree, and Wiki can't know that nothing earlier is still on its way |
| Subscribers keep the event with the highest version | Works at a cost: one place must still hand out Theo's versions, and every team must get the check right |
| Say yes near the producer, and let the home put events in order later | Breaks: Omar hears yes, Ines then lets Theo in again, and her later event can be put first |
| One home for each key | Our pick |

The cost falls on whoever publishes from somewhere else. Omar waits {{far_trip}} more, for the trip to Theo's home. Few events pay that, because most of a key's events start in its home. Singapore's own staff have their home in Singapore, so step 3 still helps them.

One log in each region still has to take everything that region publishes.

## Step 5: Split a busy topic without mixing up a key {#split-topic}

In Frankfurt alone, the busiest topic gets {{home_rate}}. One log is read in order by one machine, which does some work for each event. It manages about {{log_rate}}.

> Think first: Frankfurt gets {{home_rate}} on one topic, and one log manages {{log_rate}}. How do we split it and keep Theo's events in order?

Order is only promised for each key, so one log can become many. Split each region's part of a topic into **partitions**, each a log with its own numbers.

The gateway picks the partition with a hash of the key: a fixed scramble that turns the same key into the same number every time. So all of Theo's events land in one partition, in order.

{{figure: key-to-partition}}

In {{fig:key-to-partition}}, Mia shares Theo's partition. That's fine, since many keys share each one. Spreading events evenly wouldn't work, because Theo's two events could land in two logs.

A subscriber's machines share the partitions out between them. Each partition is read by one machine at a time, so its events are applied in order.

Frankfurt needs {{partitions_needed}} at today's peak, and we make {{partitions_made}}, so the topic can double first. The count is hard to change later. A new count would send Theo to a new partition, while his older events may still be unread in the old one.

There are two costs. A number now means a place in one partition, so a subscriber keeps a number for each of them. And one key can never be busier than one partition.

If a key is busier, its producer can split it into several keys, but only if those events don't need one order. Otherwise the gateway answers some of them with "slow down", so the other keys don't suffer.

Theo's partition has its home in Frankfurt. What if Frankfurt goes dark?

## Step 6: Say yes only when a second region has it {#second-region}

Frankfurt saves Theo's "out" as 42, tells Omar yes, and goes dark a moment later. No other region had pulled 42 yet. It's gone, and Omar was told it was safe.

> Think first: Frankfurt says yes to Theo's "out" and goes dark. When is it really safe to say yes?

Give each partition two backup regions. For Theo's, they are Dublin and Virginia. The home sends each event to both, and waits for the faster one.

An event is accepted once two of the three regions have saved it. Those two are a **quorum**: enough of the copies that any two such groups share at least one. Only then does the producer hear yes.

{{figure: wait-for-dublin}}

A backup may save an event before it's accepted. But no copy gives it to a subscriber until the home says it's accepted. Otherwise Wiki could act on an event that an outage then takes back.

| Frankfurt says yes | Verdict |
|---|---|
| Once Frankfurt has it, in every zone | Breaks: the whole region can go dark, with every zone in it |
| Once one fixed backup has it too | Works at a cost: safe, but nothing is accepted while that one region is down |
| Once every region has it | Breaks: any one region going dark stops all publishing |
| Once the faster of two backups has it | Our pick |

From Frankfurt, the trip to Dublin and back takes {{near_trip}}. With the gateway and a save in each region, a yes takes {{accept_time}}.

If Dublin is down it waits for Virginia, and takes {{accept_slow}}. That's over our goal, but still safe.

{{figure: wait-chart}}

Singapore's nearest backup is Mumbai, {{mumbai_trip}} away and back. So a yes there takes {{accept_mumbai}}, just inside the goal.

Some regions can't meet it. Cape Town's nearest neighbour is {{lonely_trip}} away and back, so its events miss the goal every day. No design that keeps our promise avoids that. To outlive a region, an event must first have left it.

Theo's "out" is safe in Dublin now. But Frankfurt is dark, and nobody is taking his events.

## Step 7: Pick a new home when a region goes dark {#new-home}

Frankfurt is dark, and one of its backups must take over. For Theo's partition, Dublin has events up to 42. Virginia's link was slower, so it only has 41. Pick Virginia, and Theo's "out" is lost after all.

> Think first: Frankfurt is dark. Dublin has Theo's events up to 42, Virginia only up to 41. Who takes over, and how do they find out?

First, someone has to decide. A small **home map** says which region is home for each partition. It's kept in five regions, and any change needs three of them to agree. So the map still works with one region dark, and two halves of the world can't each make one.

When Frankfurt has been silent for {{silent_s}}, the map starts a **failover**: it moves the home to a backup.

1. It tells both backups to stop taking events from Frankfurt.
2. They compare logs, and the one that is further on becomes the new home. Here that's Dublin.
3. The new home sends the other backup whatever it lacks, here 42. Only then does it take new events.

{{figure: three-logs}}

Every accepted event is in Frankfurt and in at least one backup. So between them, the two backups have it, but we can't tell which one. Asking only Virginia would miss 42. Choosing the nearest region could miss it too.

The gateways learn the new home from the map. Theo's key still says `fra`. That picks his partition, and the map says where that partition's home is now.

The cost is a pause. Nobody can publish to Frankfurt's partitions for about {{takeover_s}}, so producers hold their events and send them again. Reading in the other regions carries on. A shorter wait would move homes each time a link hiccups.

Until a third region joins, each yes also waits for Virginia. Go deeper shows how one joins.

But silent isn't the same as dead. Frankfurt may only be cut off, and still think it's home.

## Step 8: Refuse the old home when it comes back {#old-home}

Frankfurt was only cut off. It's back, and still thinks it's home. While it was alone, it saved an event of its own as 43: Mia joins Wiki. Dublin has already given 43 to a newer event about Theo.

> Think first: Frankfurt comes back and still thinks it is home, with an event 43 nobody else has. What stops it?

In step 7, the backups were told to stop listening to Frankfurt. That was only an instruction, and it's easily forgotten. A machine restarts, or a message turns up late.

So number the homes. Each failover raises the partition's **epoch** by one. Frankfurt was home in epoch 1, and Dublin is home in epoch 2.

A home sends its epoch with every event. A backup saves the newest epoch it has heard of to disk, and refuses anything older.

{{figure: two-homes}}

Dublin and Virginia have both saved epoch 2, so both refuse Frankfurt. With no second region, it can't accept anything, by step 6's rule. It never told Mia's producer yes, so that producer still has the event, and sends it again.

Once told about epoch 2, Frankfurt drops its own 43. It copies Dublin's log, and becomes a backup.

| Option | Verdict |
|---|---|
| A home stops by itself when it can't reach the map | Works at a cost: a useful extra, but a frozen machine can wake and send before it looks at its clock |
| Keep both 43s, and merge the logs | Breaks: that's two orders for one partition |
| Number the homes, and refuse an older one | Our pick |

Leftovers like that 43 make a log longer, not better. So step 7's rule changes. Each region also saves the last epoch whose home its log has caught up with. From now on, the backup with the newest of those takes over, and only a tie goes to the longest log.

That isn't the same as the newest epoch it has heard of. Frankfurt hears of epoch 2 before it has dropped its own 43.

The cost is that a cut-off region takes no events for its partitions, even from a producer next door. Its subscribers see old news until the link is back. We'd rather refuse an event than accept one we might lose.

Mia's event never got a yes. What if an event was accepted, and only the yes got lost?

## Step 9: Count a resent event once, in its place {#resent-event}

That happened to Omar. Theo's "out" was accepted as 42, but Frankfurt went dark before his side heard the yes. A producer sends its next event without waiting for the last yes. So Omar's next one, "Theo may read", is already in as 43.

Now his side sends "out" again. If it lands as 44, the last word on Theo is "out" again, and he loses what Omar just gave him.

> Think first: Omar's side never heard back about Theo's "out", and sends it again. What should Dublin do with it?

Let each producer count its own events for each partition. That count is a **sequence number**. For the People service in Singapore, "out" was its 7, and "may read" was its 8. It knows the partition, because it hashes the key just as the gateway does.

{{figure: resent-revoke}}

The home keeps the last count it took from each producer. That catches two things.

- A repeat: a resent 7 is already in Dublin's log. Dublin says yes once a second region has that event, and adds nothing.
- A gap: if 8 comes and 7 never did, Dublin refuses 8 until 7 arrives. So no event can overtake one that got lost.

The count is saved with each event, in every copy of the log. So Dublin knew the counts the moment it took over. The last one is kept even after its event is a week old and gone.

| Option | Verdict |
|---|---|
| Never send again | Breaks: an event that didn't get in is lost, and nobody is told |
| Remember the id of every event for a day | Works at a cost: it catches the repeat, but not the gap |
| Count events for each producer, and take them in turn | Our pick |

The cost is on the producer. It must keep each event, with its count, until it hears yes, even through a restart. Go deeper shows how.

Publishing now survives the outage. But Payroll was reading in Frankfurt. Where does it carry on?

## Step 10: Join, leave, and carry on in another region {#join-leave}

Payroll ran in Frankfurt, and had applied 41, Theo's "in". Its team starts it again in Dublin. If it starts from now, it never sees "out", and Theo stays on the payroll system.

> Think first: Payroll was reading in Frankfurt and starts again in Dublin. Which event should it read first?

It needs a place to start. A **subscription** is one saved number for each partition: the next event to read. To join, a subscriber saves the newest number, or the oldest we keep. To leave, it deletes them.

Every {{save_s}}, once the work is done, Payroll saves its place, even if nothing new came. Saved places are copied to the other regions.

{{figure: payroll-moves}}

Event 42 is the same event in every region. So Payroll asks Dublin's copy for 42, and gets Theo's "out". That's what one order bought us. Starting from the oldest event would also work, but Payroll would read a week to catch up on a few seconds.

A saved place can be a few seconds old, so some events come twice. To spot them, Payroll keeps one more thing with its own data: the last number it applied in each partition.

For each event, it checks that number, makes the change and moves the number on. All three are one **transaction**: either all of it is saved, or none. An event at or below the number is a repeat, and is skipped.

That same check stops an old machine. If a Payroll machine is silent for {{silent_s}}, its partitions go to another one. It may only have been stuck, and wake up holding event 41. Its write is refused, since the number has already passed 41.

Two cases need care. If Payroll's data in Dublin is older than its saved place, it starts from the number kept with the data. And if Dublin's copy hasn't reached 42 yet, Payroll waits. It never jumps ahead.

A place that nobody has saved for a week is deleted. That doesn't happen just because a partition is quiet, since Payroll still saves the same number. If a subscriber comes back to a deleted place, or to events we no longer keep, it gets an error. It's never moved to the newest event without being told.

Payroll knows its number. A team that shipped a bug at two o'clock only knows the time.

## Step 11: Read again from a point in time {#replay}

At 14:00, Wiki shipped a bug that ignored every "out". It's fixed now, and Wiki needs all events since 14:00 again. But 14:00 is a different number in every partition.

> Think first: Wiki needs every event since 14:00 again. How does it find where to start in each partition?

The home stamps each event with its own clock as it adds it. It never stamps earlier than the event before, even just after a failover. So inside one partition, time never goes back. Each copy keeps an **index**, a short list that turns a time into a number.

{{figure: time-to-number}}

Wiki asks for 14:00. For each partition, it gets the first event stamped then or later, as in {{fig:time-to-number}}. It reads on from its local copy. Reading old events again like this is a **replay**, and it never slows a publish.

Why not use the time the producer wrote? An event held back by an outage has an old time and a late place. A search by that time would skip it.

In practice, Wiki asks for a little earlier. Regions' clocks differ a little. And Wiki reads a moment behind, so its bug also hit events stamped just before 14:00.

A minute covers both on a normal day. If Wiki was an hour behind, it goes back an hour more.

It shouldn't replay onto its live data, because that takes the data back in time. Say Mia was let in at 15:00 and shut out at 17:00, after the fix. The replay would let her in again until it reached 17:00.

{{figure: replay-beside}}

So Wiki makes a second copy of its data, and sets that copy's numbers back to the ones it was given. It replays onto the copy, and moves people across once it has caught up.

This works because each event says how things are now. A service that keeps running totals must start from data saved before the bug.

How long we keep events is the log's **retention**. Ours is {{keep_days}}. For the busiest topic, that's {{week_bytes}} in each region that reads it, so we don't keep more. Ask for something older, and the answer is an error, never a quiet skip.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is one event on a normal day.

{{figure: flow-publish}}

The producer hears yes at line 7. The copies come after that, so a slow region never holds up a publish.

The second is a subscriber that joins, reads and saves its place.

{{figure: flow-read}}

{{fig:stores}} shows what each part keeps, and what happens when a region holding it is lost.

{{figure: stores}}

The question asks what must never happen. {{fig:nevers}} has the list. Each line is a promise that one or two steps keep.

{{figure: nevers}}

## In the interview {#interview}

Spend your time where the interviewer will push: who decides the order, when it's safe to say yes, and who takes over. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: what stays in order, what must survive, how far back |
| 9 | Steps 1 to 3: one log, local copies, a log in every region |
| 9 | Steps 4 and 5: one home for each key, and partitions |
| 13 | Steps 6 to 8: two regions before a yes, a new home, the old one refused |
| 8 | Steps 9 to 11: resent events, moving a subscriber, replay |

State the promise about order early: for each key, not for everything. Then say what "accepted" means before you draw a second region.

Expect a push on one of these. Each is answered under Go deeper.

- A second region goes dark. What now?
- The home map itself is down. What still works?
- The producer crashes between its own save and the publish.
- A new subscriber needs people added years ago.
- How do you know that nothing went missing?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one list in one city. Distance broke it first, and then an outage did.

1. One numbered log lets every subscriber read at its own speed.
2. Far readers get a copy that keeps the numbers.
3. Far producers get a log in their own region.
4. One home for each key gives it one order.
5. A hash of the key splits a busy topic, and keeps each key whole.
6. A yes waits for a second region.
7. When a home goes dark, its backups compare logs, and the better one takes over.
8. Epochs keep the old home out.
9. A producer's own count catches repeats and gaps.
10. One order means one number, so a subscriber can carry on in any region.
11. The home's clock turns a time into a number.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### A second region goes dark {#second-outage}

Frankfurt is still dark, and now Virginia goes too. Dublin is alone, so no event can reach two regions. We refuse new events, and producers keep them. Subscribers can still read everything accepted so far.

{{figure: second-outage}}

The better answer comes earlier. If Frankfurt stays dark for an hour, replace it. Paris already has a local copy, so it's only a moment behind.

Paris catches up first. Then the map swaps it in for Frankfurt, under a new epoch. Dublin and Virginia save that epoch first, so Frankfurt can no longer count as one of the three. Swap one region at a time.

Some topics don't need this promise. Their owner may choose a yes after one region has the event, which is faster. An outage can then lose the last few events, and the topic's page says so.

### What a new home checks before it opens {#takeover-detail}

A new home needs answers from two of the three regions. Every accepted event is in two of them, so any two that answer have it between them.

Then newest comes before longest. Say Frankfurt is back but hasn't caught up, and now Dublin is lost.

{{figure: longest-log}}

Frankfurt's log is longer, but its last two events were never accepted. Frankfurt has heard of epoch 2, but its log last matched epoch 1's. Virginia's log has caught up with epoch 2, so Virginia wins.

Dublin may also find an event that only it has. It can't tell whether Frankfurt had said yes to it, so it keeps it. If the producer sends it again, the count catches the repeat.

If the home map is down, homes and gateways carry on with what they know. Only moves must wait. A gateway with an old map gets refused, or no answer. It asks the map again, and tries the new home.

Going back to Frankfurt is planned. Frankfurt catches up, Dublin stops taking events and sends the last ones, and the map changes. That pause is short, because nobody has to wait out a silence.

### Save the change and its event together {#change-and-event}

A People machine saves Theo's change in its own database, then crashes before it publishes. Nobody ever hears.

So it writes both in one transaction: the change, and a row in an **outbox**, a table of events waiting to be sent. Any machine can read that table and send what's waiting.

{{figure: outbox}}

The event's count is given in that same transaction. So if two machines send the same row, both send the same event with the same count, and one is a repeat.

A producer may have nothing to say in one partition for months. So the home keeps its last count there long after the event itself is gone. That's one small number for each producer and partition, saved and copied with the partition.

So after a quiet year, a new 9 is still taken after 8, and an old 8 is still a repeat. The home forgets a count only when the team retires that producer. A retired name is never used again.

### A new subscriber that needs everything {#full-state}

A new service wants to know who may use what today. Some people were let in years ago, and the log only keeps a week.

So each partition also has a **compacted log**: a copy that keeps only the last event for each key.

{{figure: compacted}}

The new service loads the short copy, which says how far it was made. Then it reads the log from the next number, and nothing falls between the two. When a person leaves the company, their last event says "removed". The short copy keeps that event for a week before it goes, so anyone still catching up sees it.

This only suits events that say how things are now. Events that say what changed, such as "add 5", need every one of them.

### Theo moves to Singapore {#move-key}

Moving a whole partition's home is easy. It keeps its events and its numbers, and the map changes. Moving one key is harder, because its events change logs.

Theo's key keeps its name, or subscribers would take him for someone new. So the home map gets an exception: `fra-theo` now lives in Singapore, in partition 8. Gateways and producers look for one before they use the key.

1. The old home adds "closed" as Theo's last event there. Once that's accepted, it refuses his key, and so does any later home of that partition.
2. The map saves the exception.
3. The new home adds "open", with the number where the old one closed. Only then does it take Theo's events.

{{figure: move-key}}

A subscriber that reaches "open" checks how far it has read the old partition. If it hasn't passed 951 yet, it holds Theo's events until it has.

Say Omar's gateway still has the old map, and sends an event to Frankfurt after "closed". Frankfurt doesn't add it. It notes that count in the log as "moved", so later events from Omar's side don't wait for it, and a resend gets the same answer.

Omar's side reads the map again, and sends the event to Singapore. There it gets the next count for that partition, or 1 if this is its first.

Changing the number of partitions needs the same care for every key at once. So we make more partitions than we need, and rarely change them.

### A subscriber stuck on one event {#bad-event}

Wiki gets an event it can't process, and fails on it again and again.

| Wiki could | Verdict |
|---|---|
| Skip it, and tell nobody | Breaks: that's a lost event by another name |
| Stop the partition until someone fixes it | Works at a cost: every other key in it waits |
| Set aside that key's events, and carry on with the rest | Our pick |

The pile is a table in Wiki's own database. One transaction saves the event there and moves Wiki's number on, so a crash loses nothing. Every later event for that key goes to the same pile, so its order holds.

When the bug is fixed, Wiki works through the pile in order. It doesn't check these against its number, which has long passed them. One transaction makes the change and removes the event from the pile, so each counts once. When the pile is empty, the key is off the list.

Someone must hear about it in time. We warn a team when its place is a day behind, long before the week runs out.

### Room to lose a region {#spare-room}

When Frankfurt goes dark, its events are already in other regions. What moves is the work: taking new events, sending them on, and serving the subscribers that moved.

If Dublin backed up every partition, all of that would land on Dublin. So Frankfurt's partitions use different pairs of backups.

{{figure: spare-room}}

Shared evenly by {{spare_regions}}, that's {{spare_rate}} more each for this topic. It won't come out even by itself, since the backup that's further on takes over. A tie goes to the less busy region, and planned moves even out the rest. So leave more room than the even share.

That room stands empty on a normal day. It's what surviving a region costs.

Then the held events arrive. During {{takeover_s}} of pause, {{held_events}} pile up. We made twice the partitions that the peak needs, so the new homes work through them in about {{drain_s}}. Producers also wait a random moment before sending again, so they don't all arrive at once.

### Knowing that nothing went missing {#prove-it}

First, add up the longest path. Omar publishes about Theo in Singapore, and Wiki reads it in São Paulo.

{{figure: delivery-time}}

On a slow day, that's {{delivery_ms}}, well inside our second. Then measure it. From every region, we publish a test event each second, and time its arrival in every other.

Four more checks run all the time.

- Each copy watches its numbers. A gap that stays open is an alarm.
- For every thousand events, each copy works out a checksum, a short number made from their contents. If two copies disagree, one of them is wrong.
- Copies can agree and all lack the same event. So every hour, each producer reports the last count it heard yes for in each partition. If the home's count is lower, an accepted event is gone.
- Every few weeks, we take a region down on purpose. A failover that was never tried isn't one to count on.
