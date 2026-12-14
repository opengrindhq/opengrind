## The question {#question}

Fernway is an online shop. Plan its log service. It gathers the lines that thousands of servers write all day, and lets engineers search them in seconds when something breaks.

Recent logs must be fast to search, and old logs cheap to keep. And a team may read only its own services' logs.

{{figure: question}}

Here's the incident we'll follow. Noor is on call for Fernway's checkout service. At 14:00 a bad deploy of the payments service makes checkout fail, and logging triples. At 14:10 the link from Fernway's servers to the log service goes down for an hour.

At 14:12, checkout on a server called Ash writes the line Noor will need: "payment timed out", for a request tagged kite. {{fig:incident}} puts the afternoon on one clock.

{{figure: incident@story}}

Here's one problem to keep in mind. Where is Ash's line at 14:30, and how many times will Noor see it? Step 9 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many servers, and how much does each log? | About {{servers}}, each writing around {{lines_per_server_s}} of roughly {{bytes_per_line}} each. In a bad outage, {{peak_factor}} that. |
| How many services, and how many searches? | About {{services}}. In a bad outage, up to {{search_qps}}. |
| How soon must a line be searchable? | Within seconds. Engineers mostly search the last hour or the last day. |
| How long do we keep logs? | {{retention_days}}. The first {{hot_days}} must be fast. Older logs may be slower, and must be cheap. |
| Can we lose a line? | Not on purpose. The link can be down for {{outage_min}} in the middle of an incident, and nothing written then may be lost. |
| Who may read the logs? | Logs hold personal data. A team reads only the services it owns, and every search is recorded. |
| Can one request be followed across services? | Yes. Every line carries its service's name and a tag for the request it belongs to. |
| What do engineers search by? | Time, service, field filters and words. No query language beyond that. |

So we're building two things. A pipeline takes every line off every server without slowing the application, and loses none when one part fails. A search finds lines fast, follows one request across services, and shows a team only its own services.

We're not building metrics, alerts or dashboards. There's no billing and no query language, and we plan one region for now.

## The numbers that matter {#numbers}

Three numbers shape the design.

- On average, all the servers together write {{avg_bytes_s}}: {{avg_lines_s}} of {{bytes_per_line}} each. Every part takes this steady load.
- In a bad outage, that becomes {{peak_bytes_s}}. The front of the pipeline is sized for it, since the most is written when things fail.
- A day of lines is {{bytes_day}}. Disk, not processing, is the large number, and it decides how the logs are stored.

Every other sum waits until it decides something.

## Step 1: Gather every server's lines in one place {#one-table}

Engineers search the logs of thousands of servers, including one that just crashed.

> Think first: Thousands of servers write logs. What's the simplest way to let Noor search all of them?

Logs left on a server vanish with it. A crashed server can't answer, and a replaced one's disk is gone. So gather every line in one place.

Start with one database table. Every application sends each line as a row, with its time, server, service, level and message. A line written as named fields like this, rather than as free text, is a **structured log**.

{{figure: line-table}}

Noor doesn't know yet which service is failing. So the first search looks for words in every service's lines from the last hour.

```sql
-- Noor's search at 14:30: every service, the last hour
SELECT time, server, service, message
FROM lines
WHERE time >= '13:30'
  AND message LIKE '%timed out%'
ORDER BY time;
```

{{fig:line-table}} shows the catch. A table finds rows fast through an index, a sorted copy of one column, like a phone book. It finds a whole value, or how a value starts, but never a word in the middle of a message.

An index on service would help a search of one service, but Noor's search names none. So the query reads every row in the hour.

An hour of lines is {{hour_bytes}}. One machine reads about {{table_scan_rate}}, so one search of the last hour takes {{hour_scan_min}}.

The table can't insert {{avg_lines_s}} either, or hold many days of lines. We fix search first, and step 3 spreads the writes and the disk.

Noor needs an answer in seconds, during the outage, not in most of an hour.

## Step 2: Find a word without reading every line {#word-index}

One text search of the last hour reads all of it, and takes {{hour_scan_min}}.

{{figure: hour-scan}}

{{fig:hour-scan}} puts an hour of lines beside what one machine reads in {{search_wait_s}}: {{wait_bytes}}. Reading faster won't close that gap. The search has to read less.

> Think first: A text search reads the whole hour. How could it find "payment timed out" without reading every line?

Here are three ways.

| Option | Verdict |
|---|---|
| An ordinary database index on the message | Breaks: it finds a message by how it starts, not by a word in its middle |
| Scan the hour on many machines at once | Works at a cost: every search still reads the whole hour, and an incident brings many searches at once |
| An index of words, one for each hour | Our pick |

The pick is an **inverted index**: a list from each word to the lines that hold it, like the index at the back of a book. A search looks up its words and meets their lists.

Take three lines. L1 is "payment timed out", L2 is "cart saved", and L3 is "payment declined". The index holds payment with L1 and L3, timed with L1, and cart with L2.

{{figure: three-lines}}

A search for "payment timed" takes two lists: L1 and L3, against L1 alone. They meet at L1. {{fig:three-lines}} shows the search reading two short lists, not every line.

Fields go in the index too, as words of their own, such as service=checkout or level=error. So a search that also asks for checkout's lines just meets one more list.

Then cut the index by time: one index for each hour, by the time written on each line. A search of the last hour opens one index, or two at an hour's edge. An old hour leaves by dropping its whole index, as {{fig:hours}} shows.

{{figure: hours@word-index}}

The index costs disk: about {{index_overhead}} of the lines' own size. And the indexes no longer fit on one machine. A single day of lines is {{bytes_day}}.

## Step 3: Spread the recent days over many machines {#search-nodes}

We keep {{hot_days}} searchable in seconds. With the index, and two copies of everything, that's {{hot_stored}}. A search machine, which we'll call a node, fills its disk to a safe {{fill_pct}}. That gives {{node_usable}} a node.

{{figure: three-days-disk}}

> Think first: The first {{hot_days}} need {{hot_stored}} of disk. One node holds {{node_usable}}. How do we split it?

{{fig:three-days-disk}} draws them to scale. Even one day of lines is several nodes' worth.

| Option | Verdict |
|---|---|
| One bigger machine | Breaks: none holds {{hot_stored}} |
| One slice for each service | Works at a cost: checkout in the incident lands on a couple of nodes, and a text search across services still reads every slice |
| Cut each hour's index into slices, spread over every node | Our pick |

Each hour's index is cut into **shards**: slices of one index, each kept on its own machine. We cut an hour into {{shards_per_search}}, at least one for every node, so the current hour's writes reach every node. A line goes to any shard of its hour, spread evenly. Each shard has {{replicas}}, on two different nodes, so a dead node loses nothing.

A query service sits in front of the nodes. It sends Noor's search to every shard of the hours it asks for, then merges their answers in time order.

{{figure: hours@search-nodes}}

How many nodes? Disk decides. {{hot_stored}} over {{node_usable}} a node, plus one spare, is {{hot_nodes}}.

Indexing is not the limit. In a bad outage, each node indexes {{index_load_node}}, copies included, against the {{node_index_rate}} it can do. The same nodes take the writes the one table couldn't.

The cost: a search now waits on many shards. The query service gives them only part of Noor's {{search_wait_s}}. A shard that's slow or down by then is left out, and the answer says how many shards didn't reply.

And this covers only {{hot_days}}. We keep {{retention_days}}.

## Step 4: Keep half a year without indexing it {#two-tiers}

Indexing all {{retention_days}} the same way takes {{all_hot_stored}}. The same lines, compressed into files, take {{cold_stored}}.

> Think first: We keep {{retention_days}}, but engineers search the last day. Where should a six-month-old line live?

{{figure: half-year-disk}}

{{fig:half-year-disk}} draws them to scale. Indexing every day costs {{cold_over_hot}} the disk of the files, for lines almost nobody reads.

| Option | Verdict |
|---|---|
| Index every day | Works at a cost: {{all_hot_stored}}, nearly all of it never searched |
| Files only, read when searched | Breaks: a search for a request's tag or a word anywhere reads every service's file of the hour. At {{search_qps}} in an outage, that keeps {{files_scan_workers}} busy. And the newest minutes aren't in a file yet |
| Index the recent days, keep files for all | Our pick |

So keep two tiers. That's **tiered storage**: recent data on fast, costly disks, and older data on slow, cheap ones. The last {{hot_days}} stay in the index, the hot tier.

Every line is also kept in compressed files in object storage, a cheap store for big files, each found by its name. That's the cold tier: one file per service per hour.

For now, a copy job writes each hour's files from the index, just before the hour leaves it, so late lines are in the copy too. Step 7 replaces this job. The query service picks the tier by the search's time range, as {{fig:read-path}} shows.

{{figure: read-path}}

A search older than {{hot_days}} opens only the files of the services and hours it names, and reads them on many workers. One service's old day is still quick, {{cold_service_scan_s}}. Every service's day takes {{cold_scan_s}}, which is fine for a question about last month.

So far, each application sends its lines straight to the search nodes. In an incident those nodes are busy, and sometimes slow.

## Step 5: Never make the application wait {#agent}

At 14:05 a search node fails. The other nodes slow their writes while they copy its shards again. Checkout's log calls wait for the store, and so do its customers.

{{figure: log-call@waits}}

> Think first: The store slows down for a minute. Why should checkout notice?

It shouldn't. {{fig:log-call}} shows each log call held up while the nodes are slow. Logging must never slow the product.

| Option | Verdict |
|---|---|
| Send from the application in the background, from memory | Breaks: when the store is slow, memory fills, and then the application must wait or drop lines. A crash loses what it held |
| Put a queue between the servers and the store | Works at a cost: the application still waits on its send to the queue, and a slow queue stops it the same way |
| Write a file, and let an agent send it | Our pick |

The application writes its lines to a file on its own disk, and carries on. A **log agent**, a small program on every server, reads the file. It gathers lines into batches of a fraction of a second, and sends them.

{{figure: log-call@file}}

The agent keeps its place in the file: how far it has read and sent. It moves the place only once the store answers a batch. If a send fails or gets no answer, the agent sends again from the same place, as {{fig:agent-place}} shows.

{{figure: agent-place}}

The price is a second or two before a line reaches search. Each server also runs one more program, capped in memory and processor time.

The agent can resend from its place. But how long can it wait?

## Step 6: Keep lines through an hour-long cut {#spool}

At 14:10 the link from Fernway's servers to the log service goes down until 15:10. Checkout keeps writing at the outage rate.

Checkout keeps only its last few log files. It deletes the oldest whenever a new one starts, and doesn't ask the agent.

> Think first: The link is down for an hour, and checkout deletes its old log files as it goes. Where does Ash's 14:12 line wait?

Not in checkout's files. At the outage rate they hold only the last {{rotation_min}}, so by 14:20 the 14:12 line is gone. Dropping lines during the cut won't do either: the hole would land in the hour Noor needs.

So the agent keeps its own copy. Before it sends a batch, it writes it into a **disk buffer**: a store of unsent lines on the server's own disk, which we'll call the spool. It deletes the batch only once it is answered.

The agent's place in the file now moves once a batch is safely in the spool, not when it's answered. So checkout can delete its files freely.

How big? Ash writes {{server_bytes_s}} on a normal day, and {{peak_factor}} that in the outage: {{ash_peak_bytes_s}}. A spool capped at {{agent_buffer}} lasts {{buffer_peak_min}} at that rate. So a cut of {{outage_min}} fits, with some room and no more.

{{figure: ash-disk}}

{{fig:ash-disk}} puts the three side by side. At 14:30, Ash's 14:12 line sits in Ash's spool. It's safe, but nobody can search it yet.

{{figure: incident@waiting}}

This costs {{agent_buffer}} of disk on every server, and lines from the cut can't be searched until it ends. A cut that outlasts the spool would lose lines. So near the cap, the agent stops adding debug lines, then info lines. It writes a marker, and the gap shows in search as "lines dropped here".

All of this assumes Ash's disk survives. A server taken out on purpose sends its spool first. A server that crashes keeps its disk, and its agent picks up where it was. Only a lost disk takes its unsent lines with it.

But a store that is down for longer than an hour, for any reason, outlasts the spool.

## Step 7: Let the store fall behind without losing lines {#queue}

Suppose instead that during the bad deploy, a bad setting makes the search nodes refuse writes for {{stuck_hours}}. At the outage rate, a spool lasts {{buffer_peak_min}}.

> Think first: The search nodes refuse writes for {{stuck_hours}}, longer than any spool lasts. Where should the lines wait?

And until the nodes recover, the backlog sits on thousands of servers. Any of them can be removed mid-incident, spool and all.

| Option | Verdict |
|---|---|
| Bigger spools on every server | Works at a cost: the backlog lives on thousands of disks, and any of them can vanish |
| A queue in the middle, with readers that keep their own place | Our pick |

So put a **message queue** in the middle, such as Kafka. It's a store that keeps every batch, in order, for {{queue_hours}}. Each reader works through it at its own pace.

Agents now send to ingest servers, the queue's front door. We run enough that each uses {{ingest_util}} of its limit at the outage rate. The queue is split into partitions: separate lanes, each kept in order on its own servers.

An ingest server appends each batch to one partition. It answers only once two of the partition's {{queue_copies}} hold the batch.

Two readers keep their own place in each partition, as {{fig:queue-readers}} shows.

{{figure: queue-readers}}

The indexer is the first. It reads batches and writes them into the index. It waits until every live copy of each shard confirms, and only then moves its place. A copy on a dead node is rebuilt later, so one dead node never stalls it.

Why wait? Say it writes a batch with Ash's lines, then crashes before it moves its place. It restarts at its old place and reads the same batch again. Nothing is lost.

{{figure: crash-mid-batch}}

Had it moved its place first, a crash before the write would lose the batch. {{fig:crash-mid-batch}} also shows the price: the batch is written twice.

The archiver is the second reader. It writes the archive files straight from the queue, and replaces step 4's copy job. A slow index never holds up the archive.

We pay with one more system to run: {{ingest_nodes}}, and the queue's own disks. At the outage rate the queue keeps {{queue_peak_hours}}, more than the stuck {{stuck_hours}}.

When the nodes take writes again, the indexer is hours behind. Reading in order, it would hide the newest errors until it caught up. So a second indexer starts at the newest batch and keeps up with live lines. The first fills the hole, oldest first.

Noor sees new lines within seconds, and the stuck hours fill in over {{drain_min}}.

Where the two indexers overlap, a line is written twice. And a whole batch can now arrive twice.

## Step 8: Store a line once when it arrives twice {#line-id}

After 15:10, Ash sends the batch with its 14:12 line. The queue stores it, but the answer is lost on the way back to Ash.

{{figure: lost-ack}}

> Think first: The queue stored Ash's batch, but the answer never reached Ash. What does Ash do, and what does Noor see?

Ash can't tell a lost answer from a lost batch. So it sends the batch again, as {{fig:lost-ack}} shows. Now the queue holds it twice, and Noor would see "payment timed out" twice.

Every line arrives, and some arrive more than once. That promise is **at-least-once delivery**, and it's the honest one here. Sending exactly once would need Ash to know whether the queue kept the batch, and a lost answer hides exactly that.

| Option | Verdict |
|---|---|
| Keep a store of ids already seen, shared by every indexer | Works at a cost: a network call for each of {{avg_lines_s}}, to one more store that must never go down |
| Give each line an id, and let a second write replace the first | Our pick |

So make a second copy harmless. The agent gives each line an id in three parts: the server, a file id, and the line's offset, how many bytes into the file it starts. The file id is a random tag the agent picks when it first sees a new file. It saves the tag beside its place.

A resent batch carries the same ids. The indexer stores each line under its id, so a second copy writes over the first.

Take Ash's batch: three checkout lines, at offsets 0, 180 and 350 of one file. The batch arrives twice. Each id is written twice, and three lines remain.

{{figure: ash-batch}}

Why not the file's name? When checkout's file fills, it's renamed, and a new file starts at offset 0 under the old name. Ids made from the name would clash. {{fig:ash-batch}} shows the new file's line getting an id of its own.

Nor the number the disk gives each file. The disk reuses it once a file is deleted, and checkout deletes files every few minutes. A new line could then replace an old one without a trace.

One thing changes from step 3. A line's shard was picked at random. Now a hash of its id picks the shard: a number worked out from the id, the same every time. So a repeat lands on its first copy and writes over it.

The archive drops repeats by id too, when it merges an hour's small files into one.

Each line now carries a few more bytes. And every write first looks up its id, to replace any copy. That lookup stays inside the one shard the id picks, with no network call.

At 15:10, every agent comes back at once, each with an hour of lines.

## Step 9: Take back an hour of logs from every server {#catch-up}

At 15:10 the link returns. Every agent holds an hour of lines at the outage rate, {{agent_backlog_bytes}}. That's {{peak_backlog_bytes}} in all. Ingest takes {{ingest_capacity}} flat out.

> Think first: At 15:10 every agent comes back with an hour of lines. What happens if they all send at once?

Split evenly, each agent's share of ingest is {{agent_fair_rate}}. If they all go faster than that, ingest falls behind, sends time out, and the retries add to the flood.

{{figure: agents-return}}

| Option | Verdict |
|---|---|
| Every agent sends its backlog as fast as it can | Breaks: ingest is swamped, sends time out, and retries add to the flood |
| Send the backlog first, oldest first, then new lines | Works at a cost: the newest errors, the ones Noor wants now, wait up to {{peak_spool_drain_min}} |
| New lines first, the backlog in the room left, and ingest says slow down | Our pick |

Past its rate, an ingest server answers "slow down" instead of taking the batch. The agent keeps the batch in its spool, and waits a moment. A receiver that pushes back on its senders like this is using **backpressure**.

Agents come back after a random delay of a few seconds, so they don't all start at once. Each sends new lines first. Then it sends its backlog, oldest first, at a capped rate.

This is why each ingest server runs at only {{ingest_util}} of its limit at the outage rate. The rest is room for backlogs. {{fig:agents-return}} shows that room above the live lines. Shared evenly, it gives each agent {{agent_spare_rate}} for its backlog.

{{figure: after-outage}}

So every spool shrinks from the first minute. The whole backlog is in within {{peak_spool_drain_min}}, as {{fig:after-outage}} shows. The indexer keeps up with it; Go deeper has the sums.

Now the problem from the start. Ash's 14:12 line is two minutes into Ash's backlog. At {{agent_spare_rate}}, it reaches the queue {{ash_line_wait_s}} after 15:10, and the index moments later.

{{figure: incident@found}}

So at 14:30, the line was safe in Ash's spool, where nobody could search it. Noor sees it once, a few minutes after 15:10.

What we give up: the outage hour fills in over up to {{peak_spool_drain_min}}, and until then a search of it is missing lines. And while ingest runs flat out like this, it has no room for a second surge.

Noor can find every line now. But the failure crosses services, and Noor searches one service at a time, guessing which lines belong together.

## Step 10: Follow one request across services {#request-id}

The failure starts in payments and shows in checkout. Noor needs every line of one request, whichever service wrote it.

> Think first: Checkout failed because payments did. How does Noor find the payments lines for the same request?

Matching lines across services by time won't work. About {{avg_lines_s}} share each second, and servers' clocks differ a little.

So tag the request. A **request id** is a tag set where a request enters, and carried through every service it touches. The edge service takes requests from customers. It gives this one the tag kite.

Every service passes the tag on in each call it makes, and writes it on every line. The index keeps it as a field. One search for kite returns the lines of edge, checkout and payments, in time order.

{{figure: kite-lines}}

{{fig:kite-lines}} picks kite's lines out from other requests'. Every service must now pass the tag on, and one that drops it breaks the chain there. And the order across services is only as good as the servers' clocks. The tag ties the lines together, not the time.

But that search for kite also returned payments' lines, which hold card details. Noor's team doesn't own payments.

## Step 11: Show each team only its own services {#access-first}

Noor's team may read edge, checkout and cart. Noor searches for kite, then searches payments by name.

> Think first: Noor searches payments, which Noor's team doesn't own. At what moment should the system say no?

| Option | Verdict |
|---|---|
| Run the search, then drop the rows the team may not see | Breaks: the shards already read payments' lines, and one bug in the filter shows them |
| A separate store for each team | Works at a cost: a service read by two teams is stored twice, and edge is read by every team |
| Ask the policy first, and filter inside every shard | Our pick |

{{figure: payments-search}}

Check before reading, as {{fig:payments-search}} shows. Each team sees only what it needs, which is **least privilege**: every person gets the least access their work needs.

The query service asks the access policy before it touches a shard. The policy is a small table of teams and the services each may read.

{{figure: rules}}

The query service sends the allowed services to every shard, as a filter the shard must apply. A search that names payments is refused before anything is read. Archive searches pass the same check. And every search is recorded: who asked, when, and for what.

So Noor's search for kite returns edge and checkout lines. For payments, Noor asks payments' on-call engineer. If the incident can't wait, Noor asks for emergency access instead. A second person approves it, it ends after a few hours, and every search under it is recorded and reviewed.

Every search now depends on the policy. The query service caches its answer, keeping a copy for up to {{policy_cache_s}}, so a removed person keeps access that long.

If the policy can't answer and no fresh answer is cached, the search is refused. A search that can't be recorded is refused too. Either way, Noor sees why.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is one line from checkout on a normal day, end to end.

{{figure: flow-line}}

The second is Noor's search for kite over the last hour.

{{figure: flow-search}}

A search older than {{hot_days}} takes the same check, then reads only the archive files it names.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: losing nothing, and keeping half a year affordable. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how much, how fresh, how long, who may read |
| 10 | Steps 1 to 4: one table, an index for each hour, shards, two tiers |
| 15 | Steps 5 to 8: the agent, the spool, the queue, an id for each line |
| 10 | Step 9: every server back at once |
| 5 | Steps 10 and 11: a request across services, and access |

Don't open with arithmetic. Give the rate and a day's size from the scope, then do each sum when it decides something. Here, that's an hour's scan, the searchable days against one node, half a year indexed, and how long a spool lasts.

Expect a push on one of these. Each is answered under Go deeper.

- How many ingest servers and search nodes do you need, and how much queue disk?
- When may an hour leave the index?
- One service starts logging ten times as much. What happens to the rest?
- How do you keep card numbers out of the logs?
- How would you know lines are missing?
- Why index every word, and not just service and time?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one table, and let each number or failure break it. Each fix is on the final map.

1. One place for every line, then an index of words for each hour.
2. Too much for one machine: shards over many nodes, sized by disk.
3. Half a year: recent days indexed, everything in cheap files.
4. A slow store: an agent reads a file, so the application never waits.
5. An hour-long cut: a spool on each server's disk.
6. A store stuck for hours: a queue in the middle, with readers that keep their place.
7. Batches sent twice: an id for each line, and a write that replaces.
8. Every server back at once: new lines first, and ingest says slow down.
9. One request, many services: a tag carried through every call.
10. Personal data: the policy asked before any shard is read.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### Sizing every tier {#sizing}

Ingest is sized for the outage rate. We run {{ingest_nodes}}, so each uses {{ingest_util}} of its limit then. The room left is what brings a backlog in, as step 9 showed.

The queue keeps {{queue_hours}} at the usual rate, with {{queue_copies}} of each partition. That's {{queue_bytes}} of disk, or {{queue_servers}} on machines like the search nodes.

We cut the queue into {{queue_partitions}}, each taking up to {{partition_rate}}, so ingest flat out fits. The queue only has to outlast a stuck reader, not keep logs for good.

The indexer must outrun ingest, or a backlog would pile up after every cut. Together, the search nodes index {{index_capacity}}, against the {{ingest_capacity}} that ingest takes flat out.

Searches matter too. In a bad outage, {{search_qps}} each read the {{shards_per_search}} of one hour. That's {{shard_reads}} in all, or {{shard_reads_node}} on each node, against the {{node_shard_reads}} a node answers.

That assumes each search covers an hour. A search of a whole day reads every hour's shards. If every outage search did, a node would get {{day_shard_reads_node}}. So the query service runs only a few day-long searches at once, and queues the rest.

### When an hour may leave the index {#age-out}

The archiver writes small part files every few minutes for each service. When an hour is over, it merges them into one file per service per hour, and drops repeated ids as it goes. Thousands of tiny files would make old searches slow; one file an hour keeps them quick.

{{figure: age-out}}

Lines can come late. A spool is capped by size, not time, so a quiet server's spool can hold a line for many hours. So no hour is ever closed for good. A line that arrives after its hour was merged goes into an extra part file, and the archiver merges that hour again.

An hour leaves the index after {{hot_days}}, and only once the archiver has read past it on every partition. A line later than that still reaches the archive.

Now say the archiver falls a day behind. The queue keeps only {{queue_hours}}, so its copy of those batches is gone. The index still holds them, so the archiver reads those hours back from the index. That's why an hour leaves the index only after its archive is complete.

### One service logging far more than the rest {#noisy}

Say a bug in the search service makes it log ten times as much as usual. Without a limit, it takes ingest's room from everyone, and checkout waits behind it.

{{figure: noisy}}

So ingest keeps a limit for each service. Past it, an ingest server says "slow down" to that service's agents only. Other services' batches still go straight in.

The noisy service's agents keep their batches in their spools. Near the cap, they drop debug lines first, and write a marker for the gap. The noisy service loses its own detail, and nobody else loses anything.

### Someone leaves a team mid-search {#revoke}

Say Noor moves off the checkout team with a search open on screen. What's shown stays shown.

{{figure: revoke}}

The next page is a new request. Its cursor holds a place in the results, not a right to read them. So the query service asks the policy again, and refuses.

A cached answer can lag by up to {{policy_cache_s}}. When someone leaves the company, an admin blocks the account at once, and blocks are checked on every request, uncached.

### Keeping personal data out of the logs {#personal-data}

The best personal data in a log is none. Before a line leaves the server, the agent removes known patterns, such as card numbers and email addresses. Removing or masking them like this is **redaction**.

Patterns miss things, such as a name in a request body a developer logged whole. So redaction is a first guard, not the last.

The access check is the second guard, and the search record is the backstop. When something slips through, the record says who could have seen it, and the lines are removed from the index and the archive.

### Which fields to index {#fields}

Some fields are worth indexing as words, such as service, level and status. Each has a few values, and each value's list is long and useful.

A request tag is different: nearly every value is new. How many different values a field has is its **cardinality**. A field with very high cardinality swells the index with millions of tiny lists.

So a tag is stored as a field and looked up exactly, never broken into words. And a team chooses which of its fields are indexed at all.

A line that isn't structured, or fails to parse, is kept raw as one message, still searchable by word. It never holds up its partition.

### How we know lines are missing {#missing-lines}

Losing nothing has to be checked, not assumed. Each agent counts the lines it sends, per server and minute. The indexer counts the different ids it stored, under the same key.

A job compares the two and flags a gap. Counting ids, not writes, keeps repeats from hiding a loss.

Every known gap also has a marker: the spool's "lines dropped here", or a line that failed to parse. So a missing line is either explained or flagged.

Each reader of the queue reports how far behind it is, and an alert fires when the indexer falls minutes back. Then engineers know search is behind before they trust an empty result.

### Other ways and what comes next {#other-ways}

A real rival skips the index of words. It indexes only service and time, and keeps lines in compressed chunks that a search scans on many machines at once. It needs far less disk than {{hot_stored}}.

That rival wins when most searches name one service and a short time range. It loses on searches like Noor's first one, a word across every service in an outage, which read everything.

Alerts can be a third reader of the queue. A rule such as "more than a hundred payment errors a minute" watches lines as they arrive, without searching the index.

A company in several regions can keep logs where they were written, and fan a search out to each region.

Many questions are really counts, such as errors a minute by service. Counting lines as they arrive is cheaper than searching later, and starts a metrics system.

And errors can be kept longer than debug lines, which can be sampled.
