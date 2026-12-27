## The question {#question}

A live game show runs on phones. The host asks a question, and every player has ten seconds to tap an answer. A wrong answer, or none, and you're out. The players still in after the last question share the prize.

Tens of thousands play at once. The question must close for everyone at the same moment, and nobody may be knocked out by mistake. Design the game behind it, including what happens when a server fails mid-question.

{{figure: question}}

Here's one problem to keep in mind. Question 1 asks, "Which planet is the least dense?" The answer is Saturn. The question opens at second 0, and the countdown ends at second 10.

Maya taps Saturn at second 9.8, on a slow train. Her answer reaches us at second 10.3. Is she in or out?

{{figure: on-time@tap}}

Step 3 settles that one. Then we follow her answer all the way to the prize, and in each step something goes wrong with it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many people play at once? | {{players}}, all on question 1. Fewer are left after each question. |
| Does a faster right answer win more? | No. Right and on time is all that counts. |
| Can a player change an answer? | No. The first tap is final. |
| What if a player's own connection drops? | An answer we never received can't count, and the phone must say so. But if the fault is ours, nobody goes out for it. |
| What happens if nobody is left? | The pot moves to the next show. |
| Do we build the video stream? | No, it exists. It can run a few seconds behind, by a different amount on each phone. |

So the game must do four things:

- Show each question to every player, with a countdown that ends at the same moment on every phone.
- Count one answer per player, if it's on time.
- After each question, tell every player whether they're in or out.
- Split the pot between the last players in, and pay each of them once.

It must also keep two promises. Once a phone shows "locked in", the loss of any one machine can't lose that answer. And nobody is knocked out because one of our machines failed. On a normal night, the result shows within a few seconds of the countdown.

We're not building the video, the chat, the host's tools, extra lives or sign-up.

## Step 1: Ask a question and knock players out {#one-server}

Every player gets the same question, has ten seconds to tap, and is then in or out. Start with the simplest design that does that, on a night when nothing goes wrong.

> Think first: What's the simplest way to ask everyone a question, and then know who is still in?

Use one game server and one database. Each phone opens a **WebSocket** to the game server: a connection that stays open, on which either side can send at any time. So the server can send a question the moment it's ready, with no phone having to ask.

Everyone who joins before question 1 is in. The server sends the question with "you have 10 seconds", and each phone counts down. Each tap comes back as a message, and the server adds a row to a table.

```sql
-- one row for each tap
INSERT INTO answers (question, player, choice)
VALUES (1, 'Maya', 'Saturn');

-- when the time is up: who is still in?
SELECT p.name
FROM players p
JOIN answers a ON a.player = p.name AND a.question = 1
WHERE p.still_in AND a.choice = 'Saturn';
```

Five players show how it works: Maya, Priya, Ines, Leo and Omar. Four of them tap Saturn, and Omar taps Jupiter. {{fig:answer-table}} shows their rows, and the ones the query keeps.

{{figure: answer-table}}

The server tells each phone whether its player is in or out. It sends the right answer only then, after the question has closed. If phones had it earlier, to check their own answers, a changed app could read it.

This design trusts every message to arrive, once, and at once. From here on, one of those fails in every step, and we ask who gets hurt.

## Step 2: End the countdown at the same moment {#same-timer}

The question reaches Maya's phone after 0.2 seconds, and Omar's after 1.4. Each phone counts ten seconds from when it got the question. So Omar's countdown ends 1.2 seconds after Maya's.

> Think first: The question takes longer to reach some phones than others. How do all the countdowns end together?

Send the moment, not the length. In place of "you have 10 seconds", the server sends "opens at 20:00:00, ends at 20:00:10". Both times are by the server's clock.

It sends them {{lead_s}} early, so the question is on every phone before it opens. The phone keeps it hidden until then.

{{figure: countdowns}}

A message at second 10 that says "time is up" wouldn't do. It would be late on slow phones too, by as much as the question was. A countdown in the video would be worse, since the video runs behind by a different amount on each phone.

There's one catch: a phone can't trust its own clock. Omar's runs three seconds fast, so his countdown would end at second 7. When he joins, his phone works out how far off it is, by asking the server for the time.

{{figure: clock-check}}

In {{fig:clock-check}}, his phone asks at 5.0 on its own clock, and has the reply at 5.2. The server's reply says that its own clock read 2.1. The server most likely answered halfway through the trip, when the phone's clock said 5.1. So the phone runs 3.0 seconds fast, and it takes that off every time it shows.

That gap is the phone's **clock offset**: how far its clock is ahead of the server's, or behind it. The round trip took 0.2 seconds, so the guess is wrong by 0.1 at most. The phone asks a few times and keeps the quickest reply, because a quick reply leaves the least room for error.

The cost is a small error. Each phone is within half its own quickest round trip of the server's time. That's usually a tenth of a second or so, and more on a slow train. Two phones can differ by the sum of their errors, which people don't notice.

The countdowns now end together. But a last-moment tap still has to travel to us.

## Step 3: Decide which answers are on time {#cutoff}

Maya tapped Saturn at second 9.8, with time still on her screen. Her answer reached the server at second 10.3. By the server's clock, the question was over.

> Think first: Maya tapped at 9.8 and her answer arrived at 10.3. Is she on time, and who says so?

| Rule | Verdict |
|---|---|
| Stop at second 10, by the server's clock | Breaks: Maya tapped in time, and her network knocks her out |
| Trust the tap time the phone sends | Breaks: a changed app can write 9.9 on an answer picked at second 14 |
| Lock the phone at 10, and take answers until 12 | Our pick |

So there are two lines, not one. The phone stops taking taps at second 10. The server keeps taking answers for {{grace_s}} more, and only then works out the result. That extra time is a **grace period**, and we'll call its end the cutoff.

The server's clock decides, by when the answer arrives. Nothing the phone claims about time is used.

{{figure: on-time}}

Maya's answer arrives inside the grace period, so she's on time. Leo tapped Saturn at 9.5, but his own network held it up, and it arrives at 12.1. He's out. His phone never showed "locked in", and it tells him his answer didn't reach us in time.

Why {{grace_s}}? A phone that hears nothing back within {{resend_s}} sends its answer again, on a new connection if the old one is gone. So the grace period covers a slow network, or one lost message.

The cost is that every result waits {{grace_s}}. A changed app that doesn't lock gets those seconds to think, too. That's worth little here: speed earns nothing, and the right answer isn't out yet.

Sending again saves a lost message. It also means that one tap can reach us twice.

## Step 4: Count each player once {#one-answer}

The server saves Maya's Saturn, but her connection drops before the reply arrives. Her phone sends it again. Now the table holds two Saturns from Maya. In the last question, that's one winner counted as two, and a pot split into too many shares.

> Think first: Maya's phone got no reply, so it sends her answer again. How do we count her once?

Telling the phone not to send again won't do. If the first message was the one that got lost, Maya would be out with no answer. The phone can't know which it was, so sending again has to be safe.

Give every answer a key made of the question and the player, and let the table hold one row per key. The first answer to arrive takes the row, and a repeat changes nothing.

```sql
CREATE TABLE answers (
  question int,
  player   text,
  choice   text,
  PRIMARY KEY (question, player)
);

INSERT INTO answers VALUES (1, 'Maya', 'Saturn')
ON CONFLICT (question, player) DO NOTHING;
```

`PRIMARY KEY` is the rule of one row per question and player. `ON CONFLICT ... DO NOTHING` skips a row that would break it.

A key that makes a repeat harmless is an **idempotency key**. The check and the write are one step inside the database. If the server looked first and then wrote, two copies arriving together could both look, both find nothing, and both write.

{{figure: resend}}

The repeat gets the same reply as the first: "locked in, Saturn". Only that reply puts a tick on the phone's screen. Until then it shows "sending", and keeps sending.

A random id for each tap would catch a resend, but not one player who taps on two phones, because the two taps have different ids. The key covers both.

The cost: the first answer to arrive is final, even if a finger slipped. We agreed to that.

Each answer is now one safe write to the database. How many of those come at once?

## Step 5: Take the busiest second {#surge}

Everyone answers the same question, so the answers come in a burst. If half of the {{players}} tap in the same second, that's {{peak_answers}}. Our database saves about {{db_writes}}, one at a time.

> Think first: The busiest second brings {{peak_answers}}, and the database saves about {{db_writes}}, one at a time. What now?

{{figure: answer-rate}}

Letting the database catch up later won't work. Answers would queue past the cutoff, and phones with no tick would send again, which adds more. That leaves three designs.

| Option | Verdict |
|---|---|
| One database, with answers inserted in batches | Works at a cost: the rate fits, but the close and the recovery must be built on that database |
| Several databases, each with a share of the players | Works at a cost: the rate fits, but several machines must agree on when the question closed |
| The open question in one server's memory | Our pick |

The first one is a fair answer in an interview. The cost comes later: the close and a server that takes over must then be built on that database. They'd be transactions, which are writes that happen whole or not at all. And if the database itself fails, its own switch to a copy can take longer than a question.

So our pick is a trade, and nothing forces it. We keep the open question in the game server's memory, as a map from player to choice. The map does the job of the table's key: the first answer takes the slot, and a repeat gets the same reply.

Memory takes this rate easily, because no answer waits for a disk. What we gain is that one machine sees every answer, so it decides the close alone. The database keeps what must last between shows: accounts, questions and winners.

The cost is that memory is gone when the server dies. The batched database would have kept every answer, so now we have to earn that ourselves.

## Step 6: Make "locked in" a promise {#safe-answers}

At second 6 the game server loses power. Priya and Ines both have a tick on their phones, and their answers were only in its memory.

> Think first: The phone shows "locked in". What has to be true before we send that?

The answer must be somewhere that outlives the game server. Its own disk isn't enough: that disk is in the machine that just died.

So write before you promise. The game server adds each answer to a **replicated log**: a list that is only ever added to, kept on several machines in the same order.

Ours is on three machines. The game server sends "locked in" only when two of the three have the entry on disk. Whichever one machine dies, a copy is left.

{{figure: tick}}

The game server doesn't write answers one at a time. Every {{batch_ms}} it sends all that came in as one batch. So the busiest second is only {{writes_per_second}}, of about {{batch_answers}} each.

| Option | Verdict |
|---|---|
| Send to the copies in the background, after the tick | Breaks: the last ticked answers may not be copied when it dies |
| Batches to a database, with a second copy that must confirm | Works at a cost: just as safe, but the close and the recovery must be built on that database |
| A log on three machines, and a tick when two have it | Our pick |

A repeat needs care here. Say Priya's phone sends again while her first copy is still waiting for its batch. Her answer is in memory, but not yet on two machines, so a tick now would be a promise we can't keep. The repeat waits, and both copies get the tick when the batch is safe.

Everything the result depends on goes in the log: who joined, each question with its right answer, and every answer that reaches the server. A game server that restarts reads the log from the start of the show, and has every answer it ever ticked.

The cost is a short wait for the tick: the next batch, then a trip to a second machine. That's tens of milliseconds, which nobody notices.

And if two of the three machines are lost at once, the game stops. We'd rather stop ticking than promise what we can't keep.

The answers survive now. But the log doesn't yet say when the question closed.

## Step 7: Get the same result every time {#one-close}

Leo's Saturn arrives at second 12.1, just after the server has worked out the result, and he's told he's out. But every answer that arrives goes into the log, and so does his. A server that restarts reads it there, with nothing to say it was late. So it counts him as in, against what he was told.

> Think first: The server told Leo he was out, then restarted. Now it finds his answer in the log. How does it give the same result as before?

Write the close in the log too. At the cutoff, the server adds one entry behind every answer it has taken: "question 1 closed". Then it takes no more. Answers before the close count, and nothing after it does.

{{figure: log-entries}}

Leo comes a moment after the close, so he's out. A server that restarts finds the same close, and says the same.

We could stamp each answer with its arrival time, and count those up to second 12. That keeps Leo out. But an earlier answer may still be on its way into the log, and nothing there says the wait for it is over. The close does: everything that counts is before it.

The result is then worked out from the log alone: who was in, the right answer, and the answers before the close. {{fig:verdicts}} does it for our five players.

{{figure: verdicts}}

The same entries in the same order always give the same list, however often we read them. Reading the log again to rebuild what a server knew is called **replay**.

Two rules keep this true. The result is never patched player by player in a table. If the server died halfway through that, some wrong answers would be out and some still in. And no phone hears "in" or "out" until the close is safely in the log, on two machines.

The cost is that every decision must go in the log first, before the server acts on it. The log stays small, since an answer takes a fraction of a kilobyte.

A restarted server gets it right. But starting a replacement machine takes a minute or more, and the question lasts ten seconds.

## Step 8: Carry on when the game server dies {#take-over}

At second 3 the game server dies. Its answers are safe in the log. But nobody is taking new ones, and the countdown ends at second 10.

> Think first: The game server dies at second 3, and the answers are in the log. Who carries on, and what if the old one wakes up?

Two game servers could both take answers. But each could close the question at its own moment, with a different result. Only one may lead.

So keep a standby: a second game server that reads the log as it grows. It always has nearly the same map in memory, and it does nothing else until it's needed.

How does it know that it's needed? The server in charge holds a **lease**, a right to lead that runs out unless it's renewed, which it does every second. The log's three machines grant it, and they give it to one server at a time. If the standby just pinged the old server, it might only be cut off from it, and then both would lead.

When the lease has not been renewed for {{lease_s}}, the standby gets it. It reads the last entries, and opens for answers about {{takeover_s}} after the crash.

{{figure: crash-early}}

{{fig:crash-early}} follows two players. Priya had her tick at second 2, so her answer is in the log, and the standby already has it. Ines tapped at 2.9 and has no tick, so her phone keeps sending.

Both had the countdown on their phones all along. Ines just sees "sending" for longer.

But the old server may only have frozen. When it wakes, it may still believe it's in charge, and try to close the question. So every new leader gets a higher number with its lease, called a **fencing token**. The log refuses any entry that carries an older number.

{{figure: old-server}}

Every decision goes in the log before a phone hears of it. So a server that can't write to the log can't tell a phone anything new.

The cost is a second machine that does nothing on most nights, and about {{takeover_s}} with no ticks. A shorter lease would take over sooner, but it would also replace servers that had only paused.

The standby can die too, or it has just taken over and has nobody behind it. Either way, the leader starts a new machine as the next standby. It reads the log from the start of the show, and is ready in a minute or so. If the leader dies before that, the show waits for the new machine, and nobody is out.

The standby is ready in time. But every phone was connected to the server that died.

## Step 9: Keep the phones connected {#gateways}

All {{players}} lost their connection with the server. One machine can take about {{connect_rate}}, with the sign-in check each one needs. So getting everyone back takes {{reconnect_all_s}}, and the question is long over.

> Think first: The standby is ready in about {{takeover_s}}, but {{players}} were connected to the dead server. What changes?

Take the connections off the game server. Put a row of **gateways** in between: servers that only hold phone connections and pass messages on. They save no answers and decide nothing.

When the game server dies, the gateways ask the log's machines who leads now, and connect to that one. No phone has to reconnect. Each phone sends its answer again after {{resend_s}} without a tick, and that copy reaches the new leader.

When a gateway dies, only its own share of the phones has to move. With {{gateways}}, that's {{players_per_gateway}}.

{{figure: lost-gateway}}

Each of those phones waits a short random moment, so that they don't all knock at once. It connects to another gateway, and asks where the question stands. If it has no tick, it sends its answer again, and the key from step 4 makes that safe.

A gateway can also lose the game server while its phones still hear it. Those phones would stay, and their answers would go nowhere. So after {{give_up_s}} without a word from the leader, a gateway asks the log's machines whether that leader still renews its lease.

- If it doesn't, the game server is down, so the gateway keeps its phones and waits for the standby.
- If it does, or nobody answers, the gateway itself is cut off. It closes its phones' connections, and takes no new ones until it's back in touch. Its phones move to the other gateways, as if it had died.

{{figure: reconnects}}

Gateways help on the way out too. The game server sends each question and result to {{gateways}}, not to {{players}}. Phones now ask their gateway for the time, too. The gateways and both game servers keep their clocks within a few milliseconds of each other, and the leader's clock decides.

The cost is more machines, and one more hop for every message. One machine could hold every connection. We run {{gateways}} so that losing one touches few players.

A dead game server or gateway now costs a few seconds. In the last seconds of a question, that's too late.

## Step 10: Wait when the fault is ours {#hold-close}

This time the game server dies at second 9. The standby is in charge at second 12, just as the cutoff passes. Maya tapped at 9.8. If the standby closes on time, she's out, with everyone else who tapped late.

> Think first: The game server dies at second 9, and the standby is ready at second 12, right at the cutoff. Should it close the question?

| Option | Verdict |
|---|---|
| Close on time anyway | Breaks: players are out because our server died |
| Keep in everyone who has no answer | Breaks: people who never tapped stay in, and share the prize |
| Drop the question and ask a spare one | Works at a cost: fair, but everyone who was right must do it again |
| Hold the close, and take the answers already tapped | Our pick |

The countdown can't wait, but the close can. The question and its timer are already on the phones, so people read, think and tap as if nothing had happened. All that's missing is time for their answers to reach us.

So a new leader that finds a question open always gives it at least {{hold_s}} before the close, counted from when it took over.

{{figure: crash-late}}

In {{fig:crash-late}}, the standby takes over at second 12 and closes at 17. Maya's phone has been sending since 9.8, and her answer lands at 12.3, so she's in. Her countdown still ended at second 10, like everyone's.

While the close waits, the phones say that the last answers are coming in. The host says the right answer only when the close is in the log, so nobody can hear it and then tap.

The same rule covers a gateway. If one is lost while a question is open, the close comes no sooner than {{hold_s}} after we last heard from it. A gateway that stays silent for {{give_up_s}} counts as lost, whether it died or was cut off.

If most of them go silent at once, the leader is likely the one cut off. It gives up its lease, and the standby takes over with a hold of its own.

Why {{hold_s}}? Phones, gateways and the game server exchange a short message every second, so we last heard from a lost gateway at most a second before the fault.

Then come {{give_up_s}} of silence. After that, the phones of a dead gateway give up on it, or a gateway that's cut off closes their connections.

The phones wait their random moment, connect and send. That's up to {{back_s}} from the fault, and {{hold_s}} with the second before it. It isn't a guarantee for a player whose own network fails as well.

Those {{back_s}} also decide how early a question goes out. We send it {{lead_s}} early, so a phone that loses its gateway just then is back before the question opens.

On a normal night, the close needs one more rule, because an answer may have reached a gateway by the cutoff, but not the game server. The game server asks every gateway to pass on the answers it has received, and say when it's done. An answer that reached the gateway before that request counts, and a later one doesn't. So the game server's clock still sets the moment.

The cost is a late result on a bad night, and a few more seconds for a changed app to think. A hold can't go on for ever, either. If the close still can't be written after {{max_hold_s}}, the host drops the question. Nobody is out, and a spare is asked.

Every question now ends with the right people in. After the last one, somebody has to pay them.

## Step 11: Split the pot and pay each winner once {#prize}

Maya, Priya and Ines are the last three in, and share $1,000. The program that pays them sends Maya her money, then dies. It starts again from the top of the list, and Maya is paid twice.

> Think first: The program that pays the winners dies after paying Maya. How do we make sure nobody is paid twice, or missed?

Marking her as paid doesn't fix it alone. Mark after sending, and it can die in between, so she's paid again. Mark before sending, and it can die in between, so she's never paid.

Write down every payment before sending any. That fixes who is owed what before money moves, and shows which payments are still to be made.

First, the shares. The game server works in whole cents, so nothing is rounded: $1,000 is 100,000 cents. Three winners get 33,333 cents each, and one cent is left over. It stays with the show, a rule said in advance.

{{figure: split}}

The winners come from the log, after the last close. The game server saves one row for each of them in a **ledger**, a table of who is owed what. All the rows go in as one transaction.

```sql
CREATE TABLE ledger (
  show_id int,
  player  text,
  cents   int,
  paid    boolean DEFAULT false,
  PRIMARY KEY (show_id, player)
);

INSERT INTO ledger (show_id, player, cents)
VALUES (31, 'Maya', 33333), (31, 'Priya', 33333), (31, 'Ines', 33333)
ON CONFLICT (show_id, player) DO NOTHING;
```

The key is the show and the player. If the game server dies here, the next leader works out the same winners from the log and saves the same rows. Rows that are already there are skipped, so nothing is added twice. An old server that wakes up would change nothing either.

If the database is down, the winners are still in the log. The game server tries again until the rows are saved, and the winners are paid later.

Then a payout worker takes each unpaid row, and sends it to the payment provider with that same key. When the provider confirms, the worker marks the row paid.

{{figure: pay-again}}

The worker can still die between the two, as {{fig:pay-again}} shows. It starts again, finds Maya's row unpaid, and sends it with the same key. The provider sees a key it has already paid, and doesn't pay twice.

So we lean on the provider to remember keys. If it doesn't, or forgets them after a day, the worker must ask "did this go through?" before it tries again.

The cost is that the money arrives minutes after the show. The phone can show the amount at once, because the row is saved.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Priya's answer on a normal night.

{{figure: flow-answer}}

If any message on the way is lost, her phone sends again.

The second flow is the close, the result and the payout.

{{figure: flow-close}}

If the game server dies anywhere in this flow, the standby starts from what the log says. No close there, and it holds the question open, then closes it. A close there, and it works out the same result and sends it again. A phone that hears a result twice shows the same thing.

{{fig:stores}} shows what each part keeps. Nothing that decides a result lives only in memory.

{{figure: stores}}

## In the interview {#interview}

Spend your time on the close and the crashes. The audience fits on a few machines, so scaling is a small part of this question. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how many players, what "on time" means, whose fault a lost answer is |
| 11 | Steps 1 to 4: the simple game, the timer, the grace period, one answer each |
| 11 | Steps 5 to 7: the burst, the log, the close as an entry |
| 12 | Steps 8 to 10: the standby, the gateways, the held close |
| 6 | Step 11: the ledger and the payout |

Name the player who gets hurt before you name the fix. Two sums are enough: the answers in the busiest second, and the time to reconnect everyone.

Expect a push on one of these. Each is answered under Go deeper.

- What if the log itself stops?
- The video runs behind. What does a player see?
- What can a changed app gain?
- The official answer turns out to be wrong. Now what?
- How does this change for a million players?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one server and one table, and let something go wrong in each step.

1. A slow message gave Omar extra time: send a closing time, and correct each phone's clock.
2. Maya tapped in time and arrived late: lock the phone first, and the server {{grace_s}} later.
3. Her answer came twice: one key for each question and player.
4. Everyone taps in one second: keep the open question in memory.
5. Memory dies with its server: tick only when two machines have the answer.
6. A restart changed Leo's result: put the close in the log, and work the result out from it.
7. The server died: a standby takes over, with a lease and a number that shuts the old one out.
8. Every phone was cut off: gateways hold the connections.
9. The crash came in the last second: the countdown ends on time, and the close waits.
10. The payout died halfway: save every payment first, and send each with its key.

If you remember one thing, make it this. The countdown on the phone always ends on time. The close on the server is a separate decision, written down once, and it can wait when the fault is ours.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### When the log can't be written {#log-stops}

Say two of the log's three machines are gone. The game server can't get an entry onto two machines, so it can't tick an answer or close a question. Phones show "sending", then a note from the gateways that the show is having trouble.

Once the close is {{max_hold_s}} late, the question can't be saved fairly. When the log is back, the leader writes one entry: "question 1 dropped". That entry is a decision like any other, so a server that restarts agrees that nobody went out. Then the host asks a spare.

If the log isn't back soon, the show stops. Nobody is out, and the pot is kept for the players who were still in.

The old leader may also have got a batch onto a single machine before it died. Those answers were never ticked, so nobody was promised anything. The log's machines settle on one version before a new leader starts, so the batch is kept or dropped. Phones without a tick send again either way.

### The host's video runs behind {#behind-the-host}

The video reaches each phone a few seconds late, by a different amount. Our question doesn't travel with the video. It follows the server's clock, so it opens on every phone at once.

{{figure: video-delay}}

In {{fig:video-delay}}, the host finishes reading three seconds before the question opens. A viewer two seconds behind has heard it all by then. A viewer six seconds behind is still hearing it while the countdown runs. That viewer loses nothing, because the whole question is on the card.

So leave a gap between the host's last word and the opening, long enough for most viewers' delay. The app can report how far behind its video runs, to set the gap.

We could open the card when each phone's video reaches the question. But then slow viewers would answer later than quick ones, and every close would wait for the slowest video.

### What a changed app can gain {#cheating}

Assume that some players run an app they've changed. It can read the question {{lead_s}} early, and pick an answer up to {{grace_s}} after the countdown. When a close is held, it gets a few seconds more.

We can take back most of the early seconds. Send the question scrambled, and send the short key that opens it at second 0. The price is that a phone on a slow network gets the key late, and loses thinking time.

The right answer is another matter. It never leaves the server before the close is in the log, so no app can read it early. The host waits for the same moment, or a held close would let people hear the answer on the video and then tap it.

One person with many accounts gains more than any of this, by tapping every choice. Limits on accounts per phone and per payment method help. The best check comes at the end: there are few winners, so look at each before paying. The ledger makes that easy, because the payout worker sends only the rows we release.

### The official answer was wrong {#wrong-key}

Suppose the show had the wrong answer on file. Jupiter was marked right, and Saturn players were knocked out.

The log still has every answer, so the result can be worked out again. Add a new entry: "question 1, the right answer is Saturn". Never edit the old one. A server that replays the log then reaches the corrected result, and we can still show what was said at the time.

If it's caught before the next question opens, we send the new result, and the right players are back in.

If it's caught later, those players have missed questions, and only money can fix that. The show can pay a share to those who were wrongly out, as extra ledger rows with their own key. That rule should be set before the first question.

### A million players {#a-million}

One game server decides everything for {{players}}. For {{big_players}}, split the players into groups of that size. Each group gets its own game server, standby, log and gateways: {{big_servers}} in all.

{{figure: split-players}}

A player belongs to one group for the whole show, picked from the player's id. So each answer still has one place to go, and each group closes once, in its own log.

One more server adds up the groups. It waits for every group's result before the host hears how many are left, and it works out the shares of the pot at the end. If it dies, a new one reads the groups' logs and gets the same totals. So a held close in one group holds the whole show for a few seconds.

We don't do this for {{players}}, because one close is far simpler than many.

### Other ways {#other-ways}

**The database as the log.** Insert answers in batches, with a second copy that must confirm, and write the close as a transaction that locks the question, so no answer slips in after it. That's one system fewer to run. But you depend on how quickly the database switches to its copy, and on a check in every write that shuts out an old game server.

**A log inside the game servers.** Three game servers can agree on the order of entries among themselves, with a **consensus** protocol such as Raft. That removes a hop and a separate system. It also puts the hardest code we have inside the game.

**A partitioned log, such as Kafka.** With one partition for the game, it can play the part of our log. The lease then comes from another store, such as etcd, and an old leader's writes must still be refused. With answers spread over many partitions, each one needs its own close, and the result waits for all of them.

**Plain requests for the answers.** Phones could send each answer as an HTTP request, and use the open connection only to receive. That's simple to retry, but a burst of new connections arrives with every question, just when time is short.
