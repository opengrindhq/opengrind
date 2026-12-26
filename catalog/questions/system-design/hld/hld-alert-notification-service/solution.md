## The question {#question}

At 03:02 a checkout page starts failing, and a monitoring system raises an alert. Several teams' tools want it. One wakes the engineer on call, one opens a ticket, and one posts in a chat room. Design the service in the middle, which takes each alert and gets it to every tool that wants it.

{{figure: question}}

Here's one problem to keep in mind. Our service calls the Paging Tool, and Priya's phone rings. It calls the Ticket Tool, which doesn't answer. Then our service stops, as {{fig:three-rows}} shows, and Payments Chat was never called.

{{figure: three-rows@halfway}}

Send the alert to everyone again, and Priya is woken twice. Don't, and the payments team never hears. What should we have written down? Step 5 answers it.

To get there, we follow this one alert from the monitor to all three tools. Each time it gets stuck, we add a part.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Do we decide when something is wrong? | No. Monitoring systems do that, and send each alert to us. |
| Who receives alerts, and do we ring phones ourselves? | Other teams' tools, each at a web address we call. A paging tool rings the phone. |
| How does a tool say what it wants? | Each alert carries labels, such as "service: checkout". A tool saves a filter that says which labels it wants. |
| What does a monitor do if we don't answer? | It sends the alert again, with the same labels and start time, until we say yes. |
| How bad does an incident get? | About {{storm_alerts}} for ten minutes. If it's worse, don't lose any. |
| Is a repeat better than a miss? | Yes. Never miss one. But a repeat wakes people, so keep them rare. |

We'll call a tool that receives alerts a **consumer**. So we're building three things.

1. Every alert we accept reaches every consumer whose filter fits it, or we tell that consumer's owner we couldn't.
2. A slow consumer never delays the others.
3. Each consumer gets each alert once, as far as a network allows.

A critical alert should reach a healthy consumer within {{promise_s}}, unless a machine of ours dies on the way. And once we say yes to a monitor, losing a machine, or a whole data centre, loses no alert.

We're not deciding what counts as a problem, keeping on-call rotas, or finding the one cause behind many alerts.

## The numbers that matter {#numbers}

Three sizes shape this design. All of them are assumptions to agree on with your interviewer.

- In a storm, a burst of alerts during a big incident, {{storm_alerts}} arrive. So accepting one must be a quick, safe write, with everything else done later.
- Each goes to about {{consumers_each}}, so {{storm_deliveries}} go out. Sending is the bigger load, and it needs its own machines and storage.
- Consumers have saved {{saved_filters}}. We can't read every one of them for every alert.

{{all-numbers}}

## Step 1: Send one alert to everyone who wants it {#one-loop}

The checkout monitor raises an alert. Three tools should hear about it.

> Think first: What's the least we can build that takes one alert and tells every team that wants it?

Start with one service and one database. Each consumer saves a **subscription**: a filter on the alert's labels, and the web address to call. A label is a name with a value, such as region west.

```json
{
  "consumer": "Paging Tool",
  "filter": { "service": "checkout", "severity": "critical" },
  "address": "/alerts on the Paging Tool's server"
}
```

The monitor posts its alert. The service reads the subscriptions and keeps those whose filter fits. It calls each address in turn, then answers the monitor.

{{figure: filters@fits}}

{{fig:filters}} shows our alert next to four filters. A filter fits when every label it asks for is on the alert. So the alert goes to the Paging Tool, the Ticket Tool and Payments Chat. The Search Desk asked for another service.

Why not send everything to everyone, and let each tool choose? The Paging Tool would then ring Priya for other teams' problems.

On a quiet day, with quick consumers, this is enough. But the monitor waits until the last call ends. The slowest consumer sets the pace for everyone.

## Step 2: Accept an alert before delivering it {#accept-first}

One night the Ticket Tool hangs: it takes our call and never answers. The monitor gives up waiting and sends the alert again. We start the loop again, and Priya is rung again. Payments Chat still waits behind the hang.

> Think first: When is it safe to tell the monitor yes?

The monitor doesn't need every consumer to know. It needs to know that we won't lose the alert. So split accepting from delivering.

| Option | Verdict |
|---|---|
| Say yes at once, and deliver from memory | Breaks: the monitor stops sending, and a crash loses the alert |
| Save each alert in a database table, then say yes | Works at a cost: saves, state changes and workers asking "what's new?" all share one machine's limit |
| Add it to a log with copies in three zones, then say yes | Our pick |

The **front door** is a set of servers that take alerts in. Each alert goes on a **durable log**, such as Kafka: a file that only grows, kept on several machines, that workers read in order.

Ours keeps copies in three zones, which are separate data centres in one region. We say yes once two of them hold the alert. With one copy, losing that zone would lose it. Waiting for all three would stop us whenever one zone is down.

{{figure: safe-yes@write-first}}

{{fig:safe-yes}} shows the same crash with each order. Say yes first, and nobody holds the alert any more. Write first, and another worker can read it.

A worker reads the log and runs the loop from step 1. One worker can't keep up with {{storm_alerts}}. So the log is split into parts, called **partitions**, and each is read by one worker.

A worker keeps note of how far it has read. It saves that place only when an alert's loop ends. If it dies, another worker starts from the saved place.

Our yes now means "we have it", not "they know". Each yes waits a few milliseconds for a second zone. If two zones are down, we refuse alerts, and the monitors send them again. So until our yes the monitor holds the alert, and after it we do.

That leaves the yes itself, which can be lost on its way back.

## Step 3: Recognise an alert sent twice {#same-alert}

We stored the 03:02 alert, but our yes never reached the monitor. So it sends the alert again. Now the log holds it twice, and Priya's phone will ring twice.

> Think first: Our yes was lost, so the monitor sends the 03:02 alert again. How do we know it's the same one?

Give the same alert the same id. The front door makes the id from what never changes between two sends: the labels, the start time, and whether the alert is starting or over.

It mixes them into one short code with a hash, a function that always turns the same input into the same code. An id like this, the same each time one thing is sent, is an **idempotency key**.

The start time matters. If checkout recovers and fails again at 03:40, that's a new alert, and it must get through.

Now the workers need to spot the repeat. The id picks the partition, so both copies reach the same worker, one after the other. Two workers could each look, find nothing, and both call everyone. The worker keeps a row for each id in an alert store, a database, and marks it finished when its loop ends.

{{figure: lost-yes@caught}}

In {{fig:lost-yes}}, the worker finds the first copy's row, marked finished. So it drops the second.

A worker may add the row and die before it calls anyone. If any row were enough to drop a copy, that alert would never be sent. So the worker drops a copy only if the row says finished. If not, it does the job again.

This costs a write and a look-up for each alert. We keep a row for 30 days, since a monitor that was cut off from us may send an old alert again days later.

Copies from the monitor are now caught. But a worker that dies halfway through its loop still runs the whole loop again. Before we fix that, the loop has a slower part.

## Step 4: Find the matching filters fast {#find-matches}

Every alert is still checked against all {{saved_filters}}. In a storm that's {{filter_checks}}.

> Think first: We have {{saved_filters}}, and a handful fit each alert. How do we find them without checking them all?

A processor core does perhaps {{core_checks}}, so this keeps {{check_cores}} busy. And nearly every check says no.

| Option | Verdict |
|---|---|
| Read the filters from the database for each alert | Breaks: thousands of full reads of the table every second |
| Keep them all in memory, and check every one | Works at a cost: {{check_cores}} busy in a storm, and more with every new filter |
| Look filters up by label | Our pick |

Think of the index at the back of a book. You look up a word, and it lists the pages. An **inverted index** does the same here: you look up a label, and it lists the filters that ask for it.

{{figure: label-lists@checked}}

Each filter is filed once. If it names a service, it's filed under that service, because there are many services and only a few regions or severities. That keeps each list short. If not, it goes under another of its labels.

{{fig:label-lists}} has five filters. Our alert carries three labels: service checkout, severity critical and region west. Nothing is filed under critical, so it finds two lists, with four filters on them.

The list already says the service fits, so the matcher checks only a filter's other labels. The Stock Team wants checkout in the east, so it's dropped. The Search Desk's filter is never touched.

From here on we call the workers **matchers**. Each keeps the whole index in memory. The subscriptions database holds the master copy, and sends each change to every matcher. So a new filter works within seconds, not at once.

Some filters have no exact label to file under, such as "service is not search". Those are checked for every alert, so we allow only a few.

The matcher still calls its consumers one after another.

## Step 5: Track each consumer's delivery separately {#own-delivery}

Back to the problem from the start. The Paging Tool was called, the Ticket Tool hung, and the worker died. Payments Chat was never called.

> Think first: The worker died after calling the Paging Tool, before Payments Chat. What must we have written down to finish without waking Priya again?

One alert to three consumers is three deliveries, and each can succeed or fail alone. So give each its own row, in a new database, the delivery store. Turning one alert into many deliveries is called **fan-out**.

| Option | Verdict |
|---|---|
| Run the whole loop again | Breaks: Priya is woken again each time any other consumer fails |
| Remember on the alert how far we got | Works at a cost: Payments Chat must wait until the Ticket Tool answers |
| One row per consumer, each with its own state | Our pick |

The matcher stops calling anyone. For each alert it does three things, in this order.

1. It saves the list of matching consumers on the alert's row.
2. It adds one delivery row for each consumer on the list.
3. It marks the alert finished.

```sql
-- the delivery's id is the alert plus the consumer
INSERT INTO deliveries (alert_id, consumer, state)
VALUES (:alert, 'Paging Tool', 'waiting')
ON CONFLICT (alert_id, consumer) DO NOTHING;
```

Say a matcher dies after adding two of the three rows. The next one reads the alert again, and uses the saved list. The two rows that exist are left alone, and the third is added.

Once an alert is marked finished, nobody reads it again, so its rows mustn't be lost. Both stores treat a write as the log does: it counts only once two zones hold it.

Separate workers, called **senders**, pick up waiting rows, oldest first. A sender calls the consumer, and marks the row done when it hears yes.

{{figure: three-rows@carry-on}}

{{fig:three-rows}} answers the problem. The Paging Tool's row says done, so nobody calls it again. The other two say waiting, and a new sender picks them up.

The cost is writing, and each write waits a few milliseconds for a second zone. A storm brings {{storm_deliveries}}, more than one database takes. So the store is split over several databases, by consumer. A row holds only ids and a state, and the alert's text stays in the alert store, once.

All the senders still share one list of waiting rows, whoever they're for. What happens when one consumer never answers?

## Step 6: Keep a slow consumer from blocking the rest {#own-line}

A storm is on, and the Ticket Tool hangs. Each call to it waits until we give up. Soon every sender is stuck on it, and Priya's page waits too.

> Think first: The Ticket Tool hangs in the middle of a storm. Why does Priya's page stop too, and how do we prevent it?

The Ticket Tool wants one alert in five, a thousand a second. Each call stays open for {{call_timeout}}. So before the first one gives up, {{stuck_calls}} would be open. All our senders together can hold {{call_slots}}.

| Option | Verdict |
|---|---|
| Add senders | Breaks: the next hung consumer fills those too |
| Give up on a call after two seconds | Works at a cost: a slow consumer that would have answered gets the alert again, and a few hung ones still fill the senders |
| A line and a limit for each consumer | Our pick |

The waiting rows are already stored by consumer. So make each consumer's rows its own **line**. One sender at a time looks after a line, and keeps at most {{consumer_cap}} open to that consumer.

A healthy Ticket Tool answers in {{call_ms}}, so a storm keeps about a hundred open. We allow twice that.

{{figure: call-slots@walls}}

{{fig:call-slots}} shows both. With one shared line, the stuck calls take every place. With a limit, the Ticket Tool fills its own {{consumer_cap}}, and its line grows. The Paging Tool's line keeps moving, and Priya's phone rings.

A wall like this is a **bulkhead**. The name comes from ships, where walls keep a leak in one part.

The senders must now agree on who looks after which line, and hand it over when one dies. "Go deeper" shows how. And the walls have a limit of their own: {{hung_to_fill}} hung at once would still fill every sender. Step 8 stops calling a consumer that's down, which frees its places.

For now, the Ticket Tool's calls fail on their own. When do we try them again?

## Step 7: Retry a failed call {#retry}

The Ticket Tool restarts. For half a minute it answers every call with an error. Each of those alerts still has to reach it.

> Think first: The Ticket Tool answers with an error. When should we call it again?

| Option | Verdict |
|---|---|
| At once, a few times | Breaks: every try is used up within a second, and the restart takes thirty |
| Every second until it works | Works at a cost: thousands of failed alerts come back every second, at a tool that is struggling |
| Double the wait each time, with some randomness | Our pick |

A failed delivery stays in its line, with a time for its next try. The first wait is a second, then two, then four, up to {{retry_max_wait}}. Doubling the wait like this is **exponential backoff**.

{{figure: waits@tries}}

{{fig:waits}} follows one delivery. Five tries fail during the restart, and the sixth gets through.

Each wait is also moved by a random amount, called jitter. Alerts that failed in the same second would otherwise all come back in the same second.

The next try's time is saved on the row. So a waiting retry holds no call open, and it survives a sender's restart.

We can't try forever. After {{give_up_h}}, we move the row to a **dead-letter list**, a list of deliveries we gave up on, and tell the consumer's owner. We do the same at once if the consumer says the call itself is wrong, since a repeat can't help.

So our promise has an end, and we should say so. An alert on that list waits until someone sends it again. A retried alert can also come up to {{retry_max_wait}} after the consumer recovers. Newer alerts don't wait for it, so it may arrive after them.

Each delivery now waits on its own. That suits a few failures. What if the consumer is down for a whole storm?

## Step 8: Let a recovering consumer catch up gently {#ease-back}

The Ticket Tool is down for the whole ten minutes of a storm. {{ticket_backlog}} wait in its line. Every try is a wasted call, held open until it times out. Then it restarts, and everything hits it at once.

> Think first: The Ticket Tool comes back with {{ticket_backlog}} waiting. How do we send them without knocking it over again?

Each delivery has its own backoff, but no wait is over {{retry_max_wait}}. With this many waiting, thousands come due every second. So the Ticket Tool gets its full limit of calls the moment it's up. That's {{line_rate}}.

Just after a restart, before its caches (the data it keeps in memory) are full, it takes about {{cold_rate}}. So it falls over again, as {{fig:comeback}} shows.

{{figure: comeback@all-at-once}}

It's the consumer that is down, not each delivery. So control the whole line with one switch, a **circuit breaker**. It decides how many calls the line may have open.

1. When more than half of the last 20 calls fail, the line stops, with no calls open. No more are wasted.
2. Every ten seconds, the sender tries one waiting delivery.
3. When one gets through, the line starts again, one call at a time. The rows' own retry times no longer matter.
4. While calls succeed, the limit doubles every ten seconds, up to {{consumer_cap}}. That gives the tool about a minute to warm up.
5. When some calls time out, the limit halves. From then on it climbs by one every five seconds, and halves again when calls time out.

{{figure: comeback@gently}}

The limit goes one, two, four and so on. This time, calls start to time out at 128. So it drops to {{ramp_back}} and creeps up again. It keeps rising and falling around what the Ticket Tool can take, and the tool stays up.

At {{ramp_back}} open, it gets {{back_rate}}. The storm is over by now, and few new alerts come. So even if the limit stayed there, the line would be empty in about {{drain_min}}. If the storm were still on, the line would shrink only once calls finish faster than alerts arrive.

A consumer can also ask for time: "slow down, wait 30 seconds". The sender obeys. It keeps the limit in memory, and a sender that takes over a line starts again from one call.

The cost is up to ten seconds before we notice it's back, and a slow first minute. A stopped line also holds critical alerts. Those go to the consumer's backup address too, if it gave one.

There's a catch in all this retrying. Some calls that looked failed had in fact worked.

## Step 9: Stop a retry from paging twice {#same-page}

We call the Paging Tool. It rings Priya, but its answer is lost on the way back. To us, the call timed out. So we retry, and her phone rings again.

> Think first: Our call to the Paging Tool timed out. Did Priya's phone ring?

We can't know. A lost call and a lost answer look the same from here.

| Option | Verdict |
|---|---|
| Never retry a call that timed out | Breaks: if the call was lost, Priya sleeps through the outage |
| Mark the row done before calling | Breaks: a sender that dies between the two leaves an alert that was never sent |
| Retry with the same id, and let the consumer drop repeats | Our pick |

So we always retry, and an alert may arrive twice. That's **at-least-once delivery**: we keep sending until we hear yes.

The repeat is then stopped at the other end. Every try carries the delivery's id, which never changes. The Paging Tool remembers the ids it has taken.

{{figure: lost-answer@again}}

In {{fig:lost-answer}}, the second try brings a known id, so it rings nobody. The same id covers a sender that died after calling, before it marked the row done.

What about a queue that promises "exactly once"? It covers putting a message in the queue and taking it out. Our call to the Paging Tool comes after that, so it isn't covered.

So we need the consumer's help. We ask each one to remember ids for two days, longer than the {{give_up_h}} we keep trying. One that can't, such as a chat room, may now and then show an alert twice.

Every alert is still one call, though. In a storm, some consumers can't take that many.

## Step 10: Send many alerts in one call {#batch}

Payments Chat allows {{chat_rate}}. In the storm, {{chat_storm}} match it. One call each, those ten minutes would take {{chat_backlog}} to post.

> Think first: Payments Chat takes {{chat_rate}}, and {{chat_storm}} match it. How does every alert still get there?

Put many alerts in one call. This is **batching**. The question is how long to wait for a batch to fill.

| Option | Verdict |
|---|---|
| Post the first few, and drop the rest | Breaks: the alert that matters may be among the rest |
| Always wait 30 seconds, and send what gathered | Works at a cost: fewer calls, but the first page of every incident is late |
| Send at once when idle, and gather while busy | Our pick |

When a line is idle, an alert goes out at once. While the consumer is busy, or has had its one call for this second, new alerts gather in its line. The next call takes everything waiting, up to {{batch_max}}.

{{figure: gather@calls}}

{{fig:gather}} shows four calls. The first alert goes alone, at once. The next call takes the three that came during that second. So calls get fuller only when they need to, and a quiet night has no added wait.

The most in one call follows from the storm. At one call a second, anything under {{chat_storm}} would fall behind. The rest is room to catch up.

Each alert in a call keeps its own delivery id. The consumer can say yes to some and no to others, and only the others are retried. Payments Chat posts one message: how many alerts, the critical ones first, and a link to the full list.

A consumer must be able to take a list. One that can't gets one alert a call, and falls behind in a storm. And a big call that times out is sent again whole, so the ids matter even more.

The consumers now keep up. Can our own matchers?

## Step 11: Get critical alerts through any storm {#urgent-first}

One night a data centre loses power. Thousands of services ran there, and it was one of our own three zones. {{big_storm}} arrive for ten minutes, and the matchers we have left handle {{match_rate}}.

> Think first: Alerts arrive at {{big_storm}}, and our matchers handle {{match_rate}}. What should give?

The front door does one small write per alert, so we can afford to build it and the log for this rate, even with a zone lost. The log keeps every alert. But {{fig:storm}} shows the wait growing. By the end, a new alert waits {{storm_wait}} for a matcher.

{{figure: storm@one-line}}

| Option | Verdict |
|---|---|
| Build everything for the worst storm | Works at a cost: over three times the matchers and delivery storage, nearly always idle, and a bigger storm still beats it |
| Add matchers when the log grows | Works at a cost: they take minutes to start, and the delivery store behind them can't grow that fast |
| Let the log hold the storm, and send critical alerts first | Our pick |

So we lose nothing, and choose what waits. Critical alerts go first all the way through. A line where the most urgent goes first is a **priority queue**.

The front door puts critical alerts in a log of their own. Matchers empty that one before they read the other. And each consumer's line sends its critical alerts first.

{{figure: storm@critical-first}}

In that storm, {{big_critical}} are critical, well within what the matchers handle. So they never wait behind the backlog.

The first half minute is worse. The lost zone was reading some partitions, looking after some lines, and running some databases. The other zones take these over in about half a minute, and until then a page can be that late. After that, Priya is paged within {{promise_s}} again.

"Critical" means something only while it's rare. So each team may send only so many critical alerts a minute. Those over the limit still arrive, through the ordinary log.

That log needs protecting too. One team's broken monitor could fill it with warnings, and every team would wait. So past a set rate, the front door refuses a team's ordinary alerts. Its monitor holds them and sends them again.

This breaks something from step 3. Say the first copy of an alert goes to the critical log. By the second copy, the team has used up its critical alerts, so that one goes to the ordinary log. Now two matchers each hold a copy.

The first to save its list of consumers on the alert's row wins, and the other uses that list. Both then add the same delivery ids, only if they aren't there. So each row still exists once.

The cost is that other alerts wait: in this storm, a warning can be {{storm_wait}} late. And past what the front door can take, it refuses. The monitors hold those alerts and send them again. We never say yes to one we can't keep.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. The first turns one alert into three deliveries.

{{figure: flow-alert}}

The second sends one of them.

{{figure: flow-send}}

The third is a consumer going down and coming back.

{{figure: flow-down}}

Here's what each part stores.

{{figure: stores}}

## In the interview {#interview}

Spend your time on what happens when something fails: the crash halfway, the hung consumer, the comeback and the storm. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: who receives alerts, what a monitor does without an answer, how big a storm is |
| 10 | Steps 1 to 4: the loop, the log, repeated alerts, matching |
| 14 | Steps 5 to 8: a row per delivery, a line per consumer, retries, the comeback |
| 11 | Steps 9 to 11: the second page, batches, critical alerts first |
| 5 | One question from Go deeper |

Do each sum when it decides something. Here, that's the calls a hung consumer holds, the calls a restarted one can take, and the wait in a big storm.

Expect a push on one of these. Each is answered under Go deeper.

- What does a consumer see when the alert is over?
- A sender freezes, then wakes up. What goes wrong?
- The delivery store goes down. What do people notice?
- Who tells you when this service is down?
- How do you add up the time for a critical alert?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one alert, and added a part wherever it got stuck.

1. The monitor waits on a hung tool: store the alert, then say yes.
2. The same alert twice: an id made from what doesn't change.
3. Too many filters to check: look them up by label.
4. A crash halfway: a row for each delivery.
5. A hung consumer: a line and a limit for each.
6. A failed call: wait longer each time.
7. A consumer coming back: stop the line, then start with one call.
8. A lost answer: retry with the same id, and the consumer drops the repeat.
9. A consumer with a low limit: many alerts in one call.
10. A storm we didn't plan for: the log holds it, and critical alerts go first.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### When the alert is over {#alert-ends}

Checkout recovers at 03:09, and the monitor says so. This end is an alert too, with the same labels and start time. It has its own id, since the id says whether an alert is starting or over. It takes the same path.

But it mustn't arrive first. A chat room that hears "it's over" and then "it's failing" is misled. So each end row names the delivery of its start. The sender holds the end back until that start is done, or until it can send both together.

If the start is given up on, its end joins it on the dead-letter list, and a resend sends the two as one.

{{figure: start-and-end@told}}

In {{fig:start-and-end}}, the Ticket Tool was down all along. When it's back, both rows are waiting. The sender merges them into one item: it began at 03:02 and ended at 03:09. A paging tool rings nobody for an item like that.

An end whose start we never saw is sent alone, after waiting a minute for the start.

### Two monitors, one problem {#two-monitors}

Many teams run two copies of a monitor, so one can fail. Both see checkout fail, a few seconds apart. Two start times make two ids, and Priya is paged twice.

One fix is to ignore the start time while an alert with the same labels is open. The second monitor's alert joins the open one. The risk is an alert left open by a monitor that died: it would swallow the next real problem.

So each monitor also sends us, once a minute, one short list of the alerts it has open. A new alert joins an open one only if some monitor listed that one in the last few minutes. And it's over only when no monitor lists it.

The other trouble is **flapping**: an alert that starts and stops again and again within minutes. Each start has a new time, so each one pages.

We can wait for a few quiet minutes before we say it's over. A start in that time is then the same alert, so people are woken once.

### When a page can't get through {#nobody-answers}

A stopped line is fine for tickets. It isn't for a page. So a consumer can give a backup address, such as a second paging tool or a text message service. {{fig:backup}} shows it in use.

{{figure: backup@other}}

The sender uses it for critical alerts only, when the line is stopped or a critical alert has failed for half a minute. The alert also stays in its own line. So Priya may be told twice, once by each tool. That beats nobody hearing.

If both addresses fail, we tell the consumer's owner through a different consumer, such as a chat room.

The dead-letter list keeps each delivery with its last error. Its owner fixes the cause, then presses resend. The rows go back in the line with the same ids, critical first, and the line starts from one call.

### When a sender or a store dies {#sender-dies}

A sender holds each of its lines with a **lease**: a claim that runs out unless it's renewed. The lease lasts {{lease_s}}, and the sender renews it every five. If it dies, another sender takes the line once the lease runs out. Its waiting rows are all in the store.

Nobody hands lines out. The leases are rows in the delivery store, beside their lines. Every few seconds, a sender with room looks for lines whose lease has run out, or that never had one, and claims some. A claim is one atomic step, so two senders can't both win.

For new rows, a sender asks the store what's due on its lines a few times a second.

A frozen sender is worse. It wakes up believing it still holds the line, as {{fig:handover}} shows.

{{figure: handover@refused}}

So each lease comes with a **fencing token**, a number that goes up with every new lease. The store refuses a write with an older number. That protects the rows. It can't take back a call the frozen sender had already started, so the consumer may get that alert twice, with the same id.

What if the delivery store goes down? It keeps copies in three zones, and another takes over in about half a minute. Every write was in two zones, so the new one has every row and lease number. Until then, matchers can't add rows for the consumers on that database, so they stop and the logs grow.

Monitors still hear yes. People see pages up to half a minute late, and then all of them.

The alert store is the same. Matchers can't tell a repeat from a new alert, so they wait rather than guess.

### Changing a filter safely {#filter-changes}

A change goes to every matcher as a numbered message. A matcher that misses number 41 sees 42 come, and asks for the gap. If the last change is the one that's lost, no later number shows it. So each matcher also asks for the latest number every few seconds.

A matcher that restarts reads the whole table before it takes any alert.

An alert matched just before a change keeps its old list. That's fine: the list says who wanted it at the time.

A typo can make a filter match nothing, and the team finds out during an outage. So when a filter is saved, we run it on last week's alerts and show how many fit. "None" and "nearly all" both get a warning.

Teams also want to silence alerts during planned work. A silence is a filter with an end time, because people forget them. The matcher checks it just before it adds rows. The alert is still stored, marked silenced, so the team can see what it missed.

### Who alerts us when we're down? {#watch-us}

If this service stops, no alert arrives, just like on a quiet night. So we send a test alert through the whole path every minute: front door, log, matcher, sender. It ends at a small watcher that isn't part of our systems, in another company's data centre if we can. When two in a row don't come, as in {{fig:heartbeat}}, the watcher rings our own on-call engineer directly.

{{figure: heartbeat@missed}}

The watcher must not depend on what it watches. The same goes for us. If we stored our leases in a database that alerts through us, that database's failure would silence its own alert.

We also watch two ages: the oldest unread alert in each log, and the oldest waiting row in each line. A growing age shows trouble before anyone misses a page.

A lost region takes all three zones. So we run a second copy in another region, and monitors try it when the first doesn't answer. The two don't share their stores, so a consumer may get some alerts from both. It drops the repeats, since both regions make the same id for the same alert.

### Sizing, and the time promise {#sizing}

The log is cheap. The whole big storm is {{storm_log}}, which fits on one disk, in each zone.

The delivery store is not. It must keep up with the matchers' {{match_rate}}, and each delivery is written twice, when it's added and when it's done. That's at least {{delivery_dbs}}, before copies. Reads, retries and leases come on top, so build more.

The front door, matchers and senders must carry their full load with one of three zones lost. So the two zones left must be enough, and we build half as much again.

One consumer may match every alert. Its line sits in one database, and at one alert a call it can't keep up. Batches fix the calls. For the writes, a very big line is split in a few parts by alert id, which share the consumer's limit.

Now the promise. A critical alert must arrive within {{promise_s}}, so add up its path with one call lost on the way.

{{figure: time-budget}}

{{fig:time-budget}} uses a slow case for each part. Our own work takes {{path_ours}}.

A lost call can't wait the usual {{call_timeout}}, so a critical alert's call gives up after {{critical_timeout}}. Then come the first wait and a second call. In all that's {{critical_total}}, inside the promise.

One case breaks it. If a sender dies holding the alert, its lease must run out first, and that alone is {{lease_s}}. A shorter lease would hand lines over each time a sender paused. So the promise covers lost calls, not our own machines dying, and we say so.

### Other ways {#other-ways}

**A managed topic with a queue for each consumer.** A cloud service can copy each message to many queues, some with simple filters and retries. A small company should start there. You still build the gentle comeback, the batches and the critical-first order.

**A log for each consumer.** Reading is fast, but one delivery that fails holds up all those behind it, unless failed ones are moved aside. Rows let us skip it.

**Consumers that fetch.** Each could ask us for its alerts, and take only what it can. But every team must run something that keeps asking, and a page waits until it next asks.

**Grouping.** One broken database can raise a thousand alerts. Putting related ones in a single page helps people most, but it needs to know what depends on what. That's a design of its own.
