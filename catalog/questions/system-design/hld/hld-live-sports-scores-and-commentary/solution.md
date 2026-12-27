## The question {#question}

A sports site shows live scores and commentary for thousands of matches. Millions of fans keep a match open on their phones, and expect a goal to appear within seconds. If a score turns out to be wrong, it has to be put right just as fast. Design the system behind those pages.

Here is one match to keep in mind. Larkfield are playing Stonebridge, and Nadia follows it on her phone, on a train. {{fig:question}} shows her screen three times.

{{figure: question}}

A goal went in, and ninety seconds later the referee took it away. How does each screen get there? And if one phone among millions never heard about the ruling, how would anyone know?

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How fast must a goal reach a fan? | Within {{promise_s}} of a feed telling us, for nearly everyone with the page open. How fast the feed is, we can't control. |
| How big is a busy day? | About a thousand matches live at once. Millions of fans, and half of them may be on one match. |
| Where do the events come from? | Our own scouts at the big matches, and data providers for the rest. Big matches have both. Our writers add the commentary. |
| What should a fan see when a score is corrected? | The right score, quickly, and what changed. A score that jumps back with no reason looks like a bug. |
| Which sports? | Football first. Other sports count points their own way, on the same system. |

So the system does four things:

- It takes in each match's events from scouts, data providers and our writers.
- It shows the score, the play-by-play and the commentary live, to anyone with the page open.
- It opens the page quickly, even when everyone opens it at once.
- It puts a wrong score right on every screen, and shows what changed.

There is one more promise. A screen that can't be sure its score is current says so.

We're not building video, fans' own comments, or betting, which has its own rules about delay and disputed results.

## The numbers that matter {#numbers}

These are assumptions to agree with the interviewer. Four of them shape the design.

- **Writes are few.** All the matches together make {{updates_rate}}. One database takes that easily, so nothing on the writing side needs splitting.
- **Readers are many.** {{peak_fans}} have a live page open at the busiest moment. No one server can hold that many connections, so copying each update out to them is the real work.
- **They arrive together.** After a goal in the biggest match, we get {{spike_rate}}. The page must open without asking our database each time.
- **The clock is short.** {{promise_s}} has to cover the whole path, a repair included.

{{all-numbers}}

## Step 1: Show the score to anyone who opens the page {#one-score}

Tom, our scout, sees a goal in the stadium. Nadia, on a train, wants to know the score.

> Think first: What's the least we need so Nadia can open a page and see the score Tom is reporting?

One service and one database. The score service is a program that takes in events and answers pages. The database has a row for each match, with each team's goals, and a table for the lines of commentary.

At 15:46 Duarte scores for Larkfield. Tom taps "Goal, Larkfield" on his tablet, and the service adds one to Larkfield's goals.

```sql
UPDATE matches SET home_goals = home_goals + 1
WHERE match = 'larkfield-stonebridge';
```

{{figure: match-row}}

Priya, one of our writers, types a line about the goal, and the service saves that too. When Nadia opens the page, the service reads the row and the latest lines.

A queue and a database split over many machines would solve a problem we don't have. All the matches together write {{updates_rate}}.

The cost is hidden in the row. It holds the score, but not which goals it counted. That's fine while every tap arrives once and every goal stands.

## Step 2: Work the score out from events {#match-log}

Tom's tablet sends the goal, loses the reply, and sends it again. The row goes from 1–1 to 2–1, then to 3–1. Then the referee rules the goal out, so we take one off: 2–1. The real score is 1–1.

> Think first: The tablet sent the goal twice, and then the goal was ruled out. The row says 2–1, and it should say 1–1. What should we have stored?

Nothing in the row can tell us what went wrong, because "add one" leaves no trace. So stop editing the score, and keep what happened. The match log is a table with one row for each event, only ever added to. Each row gets the next number in its match.

The tablet gives every tap an id of its own. Tom's goal is `A-19`, and the resend is `A-19` too, so the log refuses it. A ruling is a row as well, and names the row it cancels. The score is then the number of goals that nobody cancelled.

{{figure: score-row}}

Keeping every event, and working the current state out from them, is called **event sourcing**.

Two taps can arrive at the same moment. So taking the next number, checking the id and adding the row are one transaction: either all of it happens, or none of it does.

```sql
BEGIN;
UPDATE matches SET last_no = last_no + 1
WHERE match = 'larkfield-stonebridge'
RETURNING last_no;                       -- hands back 42
INSERT INTO match_log (match, no, kind, team, event_id)
VALUES ('larkfield-stonebridge', 42, 'goal', 'Larkfield', 'A-19');
COMMIT;                                  -- undone if A-19 is already there
```

The match's row now holds the last number given out, not the score. The service counts the goals inside the same transaction, so each score belongs to exactly one number.

The cost is a count where we used to read one row. A match has a few hundred events at most, so it's quick.

One hole is left. An id stops the same tablet sending a goal twice. It can't help when two different sources report it.

## Step 3: Take each match from one feed at a time {#many-feeds}

We can't send a scout to every match, so data providers, companies that sell match events, send us theirs. Each source's stream of events is a feed, and big matches have two. Tom's goal arrives as `A-19`, and the provider's as `B-507`. The ids differ, so the log counts two goals: 3–1.

> Think first: Two feeds cover the match, and each reports Duarte's goal with its own id. How do we count it once, without waiting?

| Option | Verdict |
|---|---|
| Match the two reports by minute and scorer, and keep one | Works at a cost: feeds disagree on both in the first seconds, so some goals count twice and some vanish |
| Wait until both feeds report the goal | Works at a cost: every goal is as late as the slower feed, often {{feed_lag_s}} behind, which is past our promise |
| One lead feed for each match, the other on standby | Our pick |

Each match has one lead feed, and only the lead's events go into the match log. The other feed is a standby, there to take over if the lead fails. We save all it sends in a feed store, a second database, next to the lead's own events. But it doesn't change the score.

{{figure: one-goal}}

Every feed has its own format, team names and match ids. So each feed gets an **adapter**, a small program that turns what it sends into our form. A new provider then means one new adapter, and nothing after it changes.

Priya's commentary comes from our own desk. It's the only source of written lines, so it can't clash with anything.

The cost is trust. For now, a mistake by the lead feed is our mistake, and if it goes silent, so do we. The last two steps deal with that.

First, there's a nearer problem. The goal is in the log, and Nadia's page still says 1–1.

## Step 4: Send the score without a refresh {#push}

The goal is in the log at 15:46:05. Nadia's page says 1–1 until she refreshes it. She should see 2–1 within {{promise_s}}, without touching the phone.

> Think first: The goal is in our log. How does it get onto Nadia's screen without her touching the phone?

| Option | Verdict |
|---|---|
| The page asks again every {{poll_s}} | Works at a cost: {{poll_rate}} in all, and {{poll_empty}} of them find nothing new |
| A WebSocket, a connection both sides can send on | Works at a cost: it does the job, but fans send nothing here, and we'd write the reconnecting ourselves |
| Server-sent events | Our pick |

Asking on a timer can keep the promise. The longest wait is {{poll_s}}, and the save and the phone's network fit in what's left. So it's a fair answer. But a goal waits for the next request, as {{fig:ask-or-listen}} shows, and nearly all the requests are wasted.

{{figure: ask-or-listen}}

So Nadia's page opens one connection and listens. The other end is a gateway, a server whose job is to hold connections. When the log gets update 42, the score service hands it to the gateway, with the new score in it. The gateway writes it to every open connection for that match.

Fans only listen here, so **server-sent events** fit. That's an ordinary web request whose answer never ends, with each update added to it as it comes. Browsers know how to open one, and to open it again when it breaks.

A new connection needs a starting point, since the last goal may be long past. So the gateway's first message is always the score as it stands. For now, it reads that from the match log.

Push is a trade. It saves the wait and the empty requests. It pays with a connection held open for every fan, even when nothing happens. And one gateway can hold only so many.

## Step 5: Reach every fan of one huge match {#many-gateways}

This match alone has {{big_match_fans}}. One gateway can hold {{conn_capacity}}.

> Think first: One gateway holds {{conn_capacity}}. This match has {{big_match_fans}}. How does one goal reach them all?

Run many gateways, and let any fan connect to any of them. A load balancer, a machine that spreads new connections over the servers behind it, picks one. We plan to fill each gateway only partly, so there's room when one dies. For every match together, that takes {{gateways}}.

Now one update has to reach every gateway that has a fan of this match.

| Option | Verdict |
|---|---|
| The score service sends to every fan itself | Breaks: it would have to hold every connection, or know where each one is |
| Each gateway asks the log for new updates every second | Works at a cost: it fits our numbers and there's no channel to run, but each goal waits up to a second longer |
| Publish once, to a channel for the match | Our pick |

The score service saves the update to the log, then publishes it once, to that match's channel. A channel is a named stream of messages that servers can listen to. Every gateway with a fan of the match has subscribed to it, so each gets a copy.

This is **pub/sub**, short for publish and subscribe. Redis, an in-memory store, has it built in, for example.

{{figure: two-layers}}

So the copying happens in two layers: one update becomes one message for each gateway, and each gateway writes it to its own fans. Writing to the log is light, at {{updates_rate}}. Writing to millions of connections is heavy, and that's now spread over all the gateways.

Pub/sub is a trade as well. It buys back up to a second on every goal, and costs one more part to run.

It has a weakness too. A channel keeps nothing. A gateway that isn't listening at that moment misses the update, and nothing tells it so. Step 10 comes back to that.

## Step 6: Survive everyone opening the page at once {#refresh-spike}

That covers fans with the page already open. A goal also brings in everyone else. Omar hears the cheer and opens the page, and so does a crowd of others: {{spike_rate}}.

The gateways have room, since we counted this crowd in the busiest moment. But one database answers about {{db_reads}}.

> Think first: A goal brings {{spike_rate}}, all for the same match. How much of that should our database see?

They all want the same page, so make it once. A **snapshot** is the match as it stands: the score, the last {{recent_n}}, and the number of the newest one. A small snapshot service builds it from the log.

{{figure: spike}}

Copies of a page belong near the fans. A CDN is a set of servers in many cities that keep copies of our pages. It answers each fan from the nearest city, and keeps each snapshot for {{hold_s}}.

When that second is up, the city needs a new copy. It lets the first request through to us, and the others wait for the answer. Without that wait, the whole crowd would come through while the new copy is made.

{{figure: one-goes-through}}

So however big the crowd, one match brings us at most {{edge_rate}}, one from each city. The snapshot service keeps its last answer for a second as well, so the database sees fewer still.

The gateways mustn't read the log for each new fan either. Each one now remembers the last score it sent for every match, and starts new connections with it.

| Option | Verdict |
|---|---|
| Add read copies of the database | Works at a cost: {{read_copies}} at least, all working out the same page, and idle until the next goal |
| Keep the page in the CDN, and clear it on every update | Works at a cost: every city's copy goes just as the crowd arrives, and a clear that fails leaves an old score up |
| Keep each snapshot for {{hold_s}}, and let one request through | Our pick |

The cost is age. A snapshot can be up to {{stale_s}} old when it leaves the CDN: a second there, and a second in the snapshot service. After that it still has to cross the phone's network.

So Omar gets the score twice: in the snapshot, and in the first message on his connection. They may not agree.

## Step 7: Never let an old score replace a new one {#newest-wins}

Omar's page opens its connection, and the first message says 2–1. A moment later the snapshot arrives. It was made just before the goal, so it says 1–1. The page shows whatever came last, and the goal vanishes.

{{figure: two-answers@arrival}}

> Think first: Omar's page has 2–1 from the connection. Then the snapshot arrives and says 1–1. Which should it show, and how does it know?

It can't know from the scores alone. "Keep the higher one" works here, but goals can be taken away. When Duarte's goal is ruled out, that page would stay on 2–1.

The time each message was sent doesn't help either. It says when the message left, not how old the score inside it is. A snapshot made before the goal can be sent after the goal's message.

So every copy of the score says how new it is. Each message and each snapshot carries the whole score, never "add one", and the score's **version**. The version is the number of the newest update counted in it. The page remembers the version it shows, and ignores any score with a lower one.

{{figure: two-answers@numbered}}

Omar's connection brought 2–1 at version 42. The snapshot brings 1–1 at version 41, which is lower, so 2–1 stays. Ninety seconds later the ruling brings 1–1 at version 45. That's higher, so the score goes down, as it should.

The numbers come from the match log, which hands them out one at a time. So no two clocks are ever compared, and the order two messages arrive in stops mattering.

The cost is a few more bytes in each message. One new message is now enough to put any score right. The commentary isn't so lucky.

## Step 8: Give a fan the lines she missed {#missed-lines}

Not every phone was listening when the goal went out. Nadia's train entered a tunnel at 15:46:00, and leaves it at 15:46:45. Her page connects again, and the first message says 2–1. The score is right. But 42 and 43, the goal and Priya's line about it, never reached her.

> Think first: Nadia's phone was in a tunnel for 45 seconds. What does it have to tell us when it's back?

A score needs only the newest message, but commentary needs every line. The lines are numbered, so 44 straight after 41 shows that two are missing. Her page keeps two of these numbers:

- the version of the score it shows, which is now 42 or higher;
- the last line it has with no gap before it, which is still 41.

It puts the second one in the request that opens the connection.

```text
GET /live/larkfield-stonebridge?after=41
```

{{figure: tunnel}}

The gateway sends everything after 41 before anything new. Sending someone the updates they missed is called **backfill**.

The gateway can answer from memory. It already remembers each match's last score, and now it keeps the last {{recent_n}} instead. When its first fan of a match arrives, it subscribes to the channel, and only then reads those from the log. In the other order, an update that came between the two would be lost.

If Nadia was away for longer than that, the page loads a fresh snapshot instead. Older lines load as she scrolls back.

A gap can open at other times too, when 44 arrives before 43. The open connection only runs one way, from us to her. So the page waits a moment for 43, then asks for it with an ordinary request.

The cost is one short list in each gateway for each match its fans follow. A queue of unsent lines for each fan would be millions of queues, all holding the same lines.

## Step 9: Show the goal being taken back {#take-back}

Everything so far carries a goal out to the screens. At 15:47:35 it's ruled out, and has to come back. The score drops to 1–1. But further down the page, a line still says "Goal, Duarte", and a fan can't tell which to believe.

> Think first: The goal is ruled out. What should change on Nadia's screen, besides the score?

{{figure: ruled-out}}

| Option | Verdict |
|---|---|
| Send only the new score | Breaks: the goal's line stays on the page, and disagrees with the score |
| Remove the goal's line | Works at a cost: the page agrees with itself, but a fan who saw the goal is left wondering |
| Keep the line, crossed out, with the reason | Our pick |

The ruling travels the same road as the goal: the log, the channel, the gateways, the snapshot. It has a number of its own, `no`, and `cancels` names the goal's.

```json
{"no": 45, "score": "1-1", "kind": "ruling", "cancels": 42, "line": "Ruled out, offside"}
```

So a page does two things with update 45. It shows the new score. And it finds line 42, crosses it out, and puts the reason beside it. A fan who opens the page later gets a snapshot with the line already crossed out.

Any correction works this way. A wrong scorer is a new update that names the old one. If the ruling itself was a mistake, the goal goes in again as a new update.

Why not delete row 42 from the log? The numbers would have a hole. And a page that already shows the line would never hear that it's gone.

There are two costs. A page must keep a ruling whose goal it hasn't loaded yet, and cross out the line when it comes. And no line may have the score typed in its text. "Larkfield lead 2–1" would stay on the page, wrong, after the ruling.

## Step 10: Find every screen that missed the ruling {#lost-ruling}

At 15:47:30 Nadia's gateway loses its link to the channel for 20 seconds. It misses 45, the ruling, and 46, half-time. Then nothing happens for 15 minutes. No gap shows, and {{gateway_match_fans}} on that gateway look at 2–1.

> Think first: A gateway missed the ruling, and it's half-time, so no more updates are coming. How does anyone find out?

The next update is the second half, so waiting for it won't do. Some channels, unlike ours, store their messages, and one of those would cover the dropped link. But it can't cover an update that was saved and never published, or a phone that lost its own connection.

So don't wait for news. Check. Every {{check_s}}, each gateway asks the match log for the newest number of each match it follows. If the log says 46 and the gateway has 44, it reads 45 and 46 and sends them on.

{{figure: half-time}}

One query covers every match a gateway follows, {{matches}} at most, because each match's row holds its last number. So that's {{check_rate}} in all, which the database hardly notices.

The check reads the log, not the channel. So it also finds an update that the score service saved, then crashed before publishing.

The last stretch is from the gateway to the phone. Every {{beat_s}}, the gateway sends each fan a **heartbeat**: a small "still here" message, with the newest number it has checked. The page has three cases.

- Its last line without a gap is lower than that number, so it asks for the rest.
- The gateway has had no answer from the log for {{beat_s}}, as the check fails or hangs. The heartbeat says so, and the page marks its score "unconfirmed".
- No heartbeat comes for {{grey_s}}. The page turns its score grey, says "reconnecting", and connects again.

So within {{grey_s}}, a screen has either been checked, or says that it hasn't. Asking every phone to confirm every update would mean millions of replies.

The cost is a trickle of small messages to every fan. And a phone whose connection dies without a sign can show an old score until those {{grey_s}} are up.

Every screen now agrees with the log, or says it isn't sure. But the log believes one feed.

## Step 11: Notice when the lead feed goes silent {#silent-feed}

It's the second half. At 16:20:00 Tom's tablet loses its signal, and three seconds later Stonebridge score. Every screen agrees with the log, and the log says 1–1. From here, a dead feed looks just like a quiet match.

> Think first: No updates have come from Tom's tablet for a while. Is the match quiet, or is the feed dead?

A long wait with no events proves nothing. Half-time is 15 minutes without one. So ask the feeds for heartbeats too, one every {{beat_s}}. Now silence means something.

The adapters save each heartbeat in the feed store, stamped by the store's own clock. So a tablet whose clock is wrong can't look dead, or alive. A small feed watcher reads them there. When the lead has been silent for {{silent_s}} and the standby hasn't, the watcher makes the standby the lead, in the match's row.

{{figure: two-clocks}}

A standby taking over like this is a **failover**.

If both feeds are silent, there's nothing to switch to, and the fault may be ours. So the watcher calls a person. It also has one more update added to the log, and every page then says "updates paused" beside the score. Another update clears it when a feed is back.

Then Tom's tablet comes back, and sends the taps it saved. If they counted, Stonebridge's goal could go in twice, under two ids. So the log checks who leads, in the same transaction that takes the next number.

```sql
UPDATE matches SET last_no = last_no + 1
WHERE match = 'larkfield-stonebridge'
  AND lead_feed = 'A'                    -- B leads now, so no row changes
RETURNING last_no;
```

No row matches, so nothing is added. Tom's late taps still go to the feed store, where they'll be useful. Updates from our desk and from the watcher skip this check, since they come from no feed.

The cost is that we learn of a dead feed {{silent_s}} late. A shorter wait would switch feeds at every small break in the signal. And a match with only one feed can't switch at all. When that feed is silent, its page says "updates paused".

One thing is still wrong. The provider leads now, but it reported Stonebridge's goal at 16:20:11, while it was still the standby. So the goal is in the feed store, not in the log. Every screen says 1–1, and the score is 1–2.

## Step 12: Settle it when the two feeds disagree {#feeds-differ}

The new lead has a goal that the log lacks. The opposite can happen too: a lead that's still talking can give a goal to the wrong team. Nothing so far would notice either one.

> Think first: The provider has a goal that the match log doesn't. How do we find every goal like that, and what do we do with it?

We can't copy all the provider's goals into the log. Most are there already, under Tom's ids, and they'd count twice.

So pair the goals up, and act on whatever doesn't match. The feed watcher does this every few seconds. Two goals make a pair when they're for the same team, in the same order, and within a minute or two of each other. Feeds run seconds apart, and a team rarely scores twice that fast.

Ruled-out goals are paired as well. If they weren't, one feed's third goal could line up with the other's second.

{{figure: pairs@added}}

Each pair keeps both feeds' ids. So if the provider later rules out `B-507`, we know that means update 42.

Pairing also guards the switch itself. Suppose Tom's tablet logs a goal and goes silent, and the provider reports it only after taking over. The id is new, so the log would count it again.

So for a few minutes after a switch, the score service looks for a pair before it adds a goal. If the old lead's goal is in the log, still without a partner, the two pair up and nothing is added.

That leaves three cases.

First, the new lead has a goal and the log doesn't. That's Stonebridge's goal. The score service adds it as update 64, and every screen goes to 1–2.

Second, one feed has a goal and the other doesn't. That's normal right after a goal, because one feed always hears before the other. So the watcher waits {{differ_s}}. At 16:24 the provider reports a goal for Larkfield, and Tom's tablet, now the standby, has none.

{{figure: pairs@doubt}}

After {{differ_s}}, the watcher raises it. The lead's score stays up, and a new update says on every page that this goal is "being checked".

Somebody at our desk looks, and decides. Their answer is one more update, and it settles the matter: the goal stands, or it's cancelled. This one is cancelled, and the score goes back to 1–2. If the missing report comes late but in time to make a pair, the mark comes off by itself.

Third, both feeds have the goal, but only one has ruled it out. The lead may have missed the ruling. So this gets the same wait, the same mark and the same person.

| Option | Verdict |
|---|---|
| Believe the standby as soon as the two differ | Breaks: they differ for some seconds after every goal |
| Let the lead win every time | Works at a cost: no person needed, but the lead's mistakes stay up until it corrects them itself |
| Pair the goals and rulings, wait {{differ_s}}, then ask a person | Our pick |

Comparing two records of the same thing, and settling what doesn't match, is called **reconciliation**.

The cost: a lead's wrong goal looks like any other for its first {{differ_s}}, and stays up, marked, until a person decides. Somebody must be at the desk while matches are on. And a match with one feed has nothing to compare.

## The final design {#final}

{{figure: map}}

The match log is the one place that's right. Every other score in the picture is a copy, and carries the number of the newest update it was made from.

Two flows run through it. The first is a normal goal, Larkfield's equaliser at 16:31.

{{figure: flow-goal}}

Two things in this order matter. The log is written before anything is published, so nobody sees a goal we could lose. And if the third arrow never happens, the gateways' check brings the goal instead.

The second is Omar opening the page.

{{figure: flow-open}}

The first two arrows leave together, and either answer may come first. The versions make that safe.

{{fig:stores}} shows what each part keeps. Only the first three have to survive a restart. The rest is rebuilt from the log.

{{figure: stores}}

## In the interview {#interview}

Spend your time on the way out to millions of fans, and on wrong or lost updates. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how fast, how many, where events come from, what a correction looks like |
| 8 | Steps 1 to 3: one score, the match log, one lead feed |
| 13 | Steps 4 to 6: push, many gateways, the crowd after a goal |
| 11 | Steps 7 to 9: versions, missed lines, the ruling |
| 8 | Steps 10 to 12: a lost ruling, a silent feed, feeds that disagree |

Expect a push on one of these. Each is answered under Go deeper.

- A server dies while it's taking a goal in. Is the goal lost?
- Can you show that the seconds add up?
- A gateway dies in the middle of a match. What do its fans see?
- The match log's machine fails. What happens to the numbers?

What each level should show:

{{levels}}

## Recap {#recap}

If you remember one thing, make it this: keep one record that's right, number everything in it, and let every copy say how far it has got.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews.

### A part dies while a goal is coming in {#crash-halfway}

A goal passes through the adapter, the feed store and the score service before anyone sees it. Any of them can stop halfway.

The adapter saves first and answers second. It tells the feed "got it" only once the feed store has the event. If the feed hears nothing, it sends the event again, with the same id. A provider that never resends has a list of recent events instead, and the adapter reads that list when it starts.

The score service is harder. It can die after the goal is in the feed store and before it's in the log. The feed is alive, so nothing looks wrong.

{{figure: stuck-goal}}

So the score service runs as several copies. Every {{check_s}}, one of them looks in the feed store for events the lead has sent since it took over that aren't in the log, alone or in a pair. It adds them in the order they came. Right after a switch, it looks for a pair first, as in Step 12.

If two copies try at once, the log's id check refuses the second.

A crash after the log and before the channel needs nothing new. The gateways' check finds it.

The feed watcher can die or hang too, so two copies of it run, each doing the whole job. Both may switch the lead at once. So a switch names the lead it replaces: `SET lead_feed = 'B' WHERE lead_feed = 'A'`. The second one finds no such row, and changes nothing.

### Where the five seconds go {#budget}

Add up the whole path, with each part at its slow end:

1. Saving it in the feed store and the log: {{save_slow}}.
2. The channel: {{channel_slow}}.
3. One gateway writing to all its fans: {{write_slow}}.
4. The phone's network: {{phone_slow}}.

That comes to {{path_total}}. The bars in {{fig:time-spent}} have the parts in this order.

Now let the channel lose the update. The gateway finds it at its next check, up to {{check_s}} later, and the total is {{repair_total}}. That still fits, and it's why the check runs so often.

{{figure: time-spent}}

Real goals are usually faster. To know we keep the promise, a few test phones of our own listen to live matches. Each one compares the time a goal was saved with the time it appeared.

### A gateway dies, or they all fill up {#full-gateways}

When a gateway dies, its {{fans_per_gateway}} lose their connections. If they all came back in the same instant, they could knock over the next one. So each page waits a random time first, up to {{rejoin_s}}, with its score marked "reconnecting".

{{figure: gateway-lost}}

Spread over the others, that's about {{extra_fans}} each. We only fill the gateways partly, so {{spare_gateways}} could die before the rest were full. The new gateway answers from its memory, so the log doesn't notice.

A final could still fill every gateway. Then new pages ask the CDN for the snapshot every {{poll_s}} instead.

The promise isn't kept in this mode. Step 4's timer could keep it, because a gateway has the newest score in memory. Here the snapshot's age comes on top of the wait. Together they can reach {{fallback_s}}, before the save and the network.

Such a page hears no heartbeats, so it needs another way to doubt its score. Each snapshot says when the log was last read. If that time stands still for {{grey_s}}, the page turns its score grey, like any other.

### The match log's machine fails {#log-machine}

The log's database has copies on other machines, ready to take over. The question is when an update counts as saved.

Suppose we answer as soon as the first machine has it, and a copy catches up later. The first machine saves 45, the ruling, sends it out, and dies. The copy takes over without it, and gives 45 to the next event.

{{figure: number-reused}}

Pages that have the old 45 ignore the new one. Others never hear about the ruling. One number now means two things, and every rule we built on numbers fails.

So an update counts as saved only when a second machine has it too, and it's published after that. This adds a little time to each write, and we have few writes. We keep two copies, so losing one doesn't stop the writing, and the copy that's furthest ahead takes over.

Taking over still takes a while, perhaps half a minute. Nobody can add to the log until then, so adapters keep saving to the feed store, which has a database of its own.

Gateways can't check the log, so their heartbeats say so, and scores are marked "unconfirmed". The connections stay open. Closing them would bring millions of fans back at once, just as the database returns.

### Today's scores on one page {#all-scores}

Many fans keep a page open with fifty matches on it. They want scores, not commentary.

So the score service publishes to a second channel, for the whole day. It carries only what changes a score: goals and rulings. The page has its own snapshot in the CDN, with every match's score.

Each match keeps its own numbers, so this page keeps one version for each match. 42 in one match says nothing about 42 in another.

The gateways' check needs a change. The log's newest number is often a line of commentary, which this page never gets, so it would always look behind. So each match's row also keeps the number of its last score change. The check and the heartbeat use that one here.

### Fans on the other side of the world {#far-away}

A gateway should be near its fans, so each region gets its own. But the log stays in one place. Two logs would both hand out 42.

If every far gateway subscribed to our channel, each update would cross the ocean once for each of them. So one relay in each region subscribes, and passes updates on to a channel of its own. A second relay runs beside it, and repeats are dropped by number.

The far gateways check a copy of the log in their own region. The main database writes the time into it every second. If the ocean link fails, that time stands still, and the region's heartbeats say "unconfirmed".

### Goal alerts on a locked phone {#alerts}

Some fans want an alert when their team scores, with the page closed. An alert travels through the phone maker's own service, and once shown, it can't be unsent.

It can be replaced. An alert with the same tag takes the old one's place, so we tag each one with the match and the goal. The ruling then turns "Goal, Duarte" into "Ruled out". The alert carries the version too, so the app can drop one that arrives late.

Waiting a few seconds would avoid some false goals. But it makes every alert late, and a ruling can take minutes, so we send at once.

### After the final whistle {#after-match}

When a match ends, the last update says so. Pages show the final score and close their connections, and the CDN can keep the snapshot for hours instead of a second.

Corrections still come. The next day, Stonebridge's goal may be given to another player. That's one more update in the log, naming update 64. The score service then builds a new snapshot, and tells every CDN city to drop its copy.

A clear can fail in one city. So the long copy still ends after some hours, and the correction gets there then.
