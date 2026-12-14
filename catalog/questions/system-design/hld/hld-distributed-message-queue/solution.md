## The question {#question}

A payments company runs many services that talk through messages. The payments service sends one for every charge and every refund. Billing, Fraud and Ledger each need every one of them, each at its own pace.

Design the message queue between them: a service that holds messages from senders until readers take them. It must carry millions of messages a second.

{{figure: question}}

Here's one problem to keep in mind. Marlow Bakery sells a cake by card, then refunds it minutes later. The payments service sends the charge, then the refund. Ledger keeps Marlow's balance, and it runs on two machines, A and B, that share the work.

Say the queue splits Ledger's messages into two piles, one per machine. Step 3 shows why it has to. The charge lands in A's pile, a thousand messages behind. The refund lands in B's, which is idle.

{{fig:marlow-order}} shows the two lines. Which does Ledger apply first? Step 4 answers it.

{{figure: marlow-order@two-lines}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What order do readers need? | All messages about one account, in the order they were sent. Two accounts' messages may mix in any order. |
| How many services read the same message? | A few on average, and each wants every message. A service runs many instances that share the work. |
| How long are messages kept? | A week. A reader may be down for hours, or need yesterday again after shipping a bug. |
| Once a sender hears "accepted", what may still lose the message? | Only losing a whole region. One machine or one zone dying must not. |
| May a reader see a message twice? | Rarely, after a crash. Never lose one. For payments, each must take effect once. |
| How fast must a send be answered? | In a few milliseconds. A reader that keeps up sees a message well within a second. |
| Does the queue look inside messages? | No. It carries bytes. Routing by content, and priorities, are out. |

"Accepted" is the queue's answer to a send: it has the message. An instance is one running copy of a service's program. A zone is one building of a cloud region, with its own power and network. A region is a few zones close together.

So senders send messages to a named **topic**, such as payments. Every reading service gets every message, and each account's messages are read in order.

An accepted message survives one machine or one zone dying. A reader that crashes or stops picks up where it left off. Messages are kept a week, and capacity grows by adding machines.

"Never lose one, rarely see one twice" is called **at least once**. On top of it, we'll make each payment take effect once.

At peak, {{peak_msgs}} arrive. The busiest topic, payments, takes {{big_topic}} of them.

We're not building several regions, routing by what's inside a message, priorities, or messages held back until a set time.

## Step 1: Hand a message from one service to another {#one-server}

The payments service sends Marlow's charge, and Ledger must get it. But Ledger may be busy, or down for a minute.

> Think first: What's the simplest way to get Marlow's charge from the payments service to Ledger, without either waiting for the other?

The payments service could call Ledger directly. Then a slow Ledger slows every payment, and a Ledger that's down loses the charge.

So put one server between them, holding a list for each topic. The payments service is the producer, the side that sends. It pushes the charge onto the back of the payments list, and moves on.

Ledger is a consumer, a side that reads. It pops messages off the front when it's ready: it takes the oldest one and removes it from the list. Neither side waits for the other.

A server like this is a **broker**: a server that holds messages between the services that send them and the services that read them.

{{figure: three-readers@pop}}

The trouble shows at once in {{fig:three-readers}}. A pop removes the message. Once Ledger has the charge, nobody else can read it. But Billing and Fraud need the charge too.

## Step 2: Let every service read every message {#every-reader}

Billing, Fraud and Ledger each need every message. And a team that ships a bug wants to read yesterday again, once it's fixed.

> Think first: Three services need every message, and one may want yesterday again. What does reading have to stop doing?

Reading has to stop removing. There are three ways to get there.

| Option | Verdict |
|---|---|
| A separate list per service, each holding a copy | Works at a cost: each message is written once per reader, a new service starts empty, and a pop still can't go back |
| Track each message's delivery for each service, and delete it once all are done | Works at a cost: a write per message per reader, and once deleted, nobody can read yesterday again |
| One log, and one place in it per reader | Our pick |

Keep a log instead of a list. A log is a file that only grows: each message is added at the end and never changed. A message's place in the log is its **offset**, counted from zero.

Billing, Fraud and Ledger each keep the offset of the next message they'll read. Reading copies bytes and changes nothing. So a fourth reading service costs what the first did: one more number.

{{figure: three-readers@offsets}}

Reading yesterday again means moving an offset back. A new service starts at the beginning, or at the end, as it likes.

For now, nothing is deleted, so the log only grows. Step 10 comes back to that. And everything still sits on one server.

## Step 3: Split a topic so many readers share it {#split-topic}

One server and one log won't carry the load. Ledger runs as several instances, on different machines. One instance processes {{consumer_rate}}. The busiest topic takes {{big_topic}}.

> Think first: The busiest topic takes {{big_topic}}, and one Ledger instance processes {{consumer_rate}}. How do many instances share it?

{{fig:reader-rate}} draws the two to scale. One reader can't come close.

{{figure: reader-rate@rates}}

The server is struggling too. Each message is read by three services on average, so at peak the readers fetch {{read_out}}. One machine sends about {{broker_net}}.

| Option | Verdict |
|---|---|
| A bigger server | Breaks: Ledger still reads one log, one message after another, at {{consumer_rate}} |
| Let Ledger's instances take turns on one log | Breaks: each grabs the next message, so one offset can't say what's done; the log must track every message. And two instances can hold one account's messages at once |
| Split the topic, one reader for each piece | Our pick |

Split each topic into pieces, each one a **partition**: its own log, with its own offsets. Partitions sit on many servers, which we now call brokers. A service gives each partition to exactly one of its instances, so each instance reads its partitions in order.

{{figure: split-topic}}

In {{fig:split-topic}}, payments has four partitions, numbered zero to three, on three brokers. Ledger A reads zero and one, and Ledger B reads two and three. The real busiest topic needs {{big_needed}}, each read by its own instance, to keep up at peak. That's just enough, with nothing spare.

{{figure: reader-rate@shared}}

A service gains nothing from more instances than partitions: an extra one has nothing to read. For now, producers spread messages evenly over the partitions.

What we give up is order. It now holds inside a partition only. Two messages in two partitions can be read in either order, and that's the problem from the start.

## Step 4: Keep each account's messages in order {#by-account}

Here's that problem again, now with partitions. Marlow's charge landed in partition one, behind Ledger A's backlog. The refund landed in partition two, and idle Ledger B applied it first.

{{figure: marlow-order@spread}}

> Think first: Marlow's refund reached Ledger before its charge. How do we send both to the same instance?

For a while, Marlow's balance was below zero. Three ways to stop that:

| Option | Verdict |
|---|---|
| One partition for the whole topic | Breaks: one reader at {{consumer_rate}} can't keep up with {{big_topic}} |
| Number each account's messages, and let readers put them back in order | Works at a cost: Ledger's instances would wait on, and hold, each other's messages |
| Pick the partition from the account | Our pick |

The producer hashes Marlow's account id: it turns the id into a big number that looks random. It divides that by the partition count, and the remainder, what's left over, is the partition. The account id is the **partition key**, the field that decides where a message goes.

Marlow's id hashes to 4,738. Divide by four, and two is left over. So the charge and the refund both go to partition two, and Ledger B reads them in order.

{{figure: marlow-order@one-partition}}

Every message about Marlow now lands in one partition, read by one instance, in the order it was sent. Step 9 makes sure a resend can't jump that line. Order across accounts is given up, and nobody asked for it.

The count must then stay fixed. {{fig:more-partitions}} grows the topic to six partitions. Divide 4,738 by six, and four is left over. So Marlow's next refund goes to partition four, while an older charge still waits in partition two.

{{figure: more-partitions}}

Most accounts move like that when the count changes. So a keyed topic gets room to grow from the start. The busiest topic gets {{big_partitions}}, twice what it needs today.

An account busier than one reader can't be split either, which Go deeper takes up. Order now holds while every instance stays up. What happens when one crashes?

## Step 5: Pick up after a reader crashes {#reader-crash}

Ledger B fetches a batch, the messages one fetch returns, from Marlow's partition. Halfway through it, B crashes. Who reads partition two now, and from which offset?

> Think first: Ledger B crashes mid-batch. How does whoever takes partition two know where to start?

Ledger's instances form a **consumer group**: the instances of one service, sharing a topic's partitions so each partition has one reader. One broker acts as the group's coordinator. It hands out the partitions, and it knows who's alive by heartbeat: a small "still here" message each instance sends every few seconds.

Each instance saves its offset for each partition with the coordinator, every {{commit_s}}. Should it save when it fetches a batch, or after it has processed it? {{fig:commit-order}} crashes an instance both ways.

{{figure: commit-order}}

| Option | Verdict |
|---|---|
| Save the offset when a batch is fetched | Breaks: a crash before the work is done skips those messages for good |
| Save after every message | Works at a cost: a write to the coordinator for every message |
| Save after processing, every few seconds | Our pick |

Here's the crash, saving after the work. B saved offset 41 for partition two, processed on, then crashed.

The coordinator hears nothing from B for {{session_s}}, then hands B's partitions to A. A starts at B's last saved offset.

{{figure: crash-handover}}

So A does again what B did after its last save: up to {{redelivered}}, a few seconds of B's work. Nothing is lost, and a little is repeated. That's at least once, as the scope asked.

One more case: B wasn't dead, only stalled. It wakes after A took over, and might save a later offset over A's.

So the coordinator keeps a generation number, a count that goes up each time the members change. Every save carries its generation. B's is old, so its save is refused.

The price: a crash repeats up to {{redelivered}}, and nobody reads the crashed instance's partitions for {{session_s}}. Readers now recover. But Marlow's partition lives on one broker, and brokers die too.

## Step 6: Survive a broker dying {#copies}

An accepted message must survive one machine or one zone dying. Right now, Marlow's partition lives on one broker.

> Think first: Marlow's partition lives on one broker. What survives if that machine dies?

A write lands in the broker's memory first. Flushing it forces it onto the disk itself.

| Option | Verdict |
|---|---|
| Keep one copy, flushed to disk | Breaks: a dead disk loses it, and a dead machine or zone takes it offline |
| Copies on other disks of the same machine | Breaks: a dead machine or zone takes every copy offline at once |
| Copies in two other zones | Our pick |

Keep each partition on three brokers, one in each zone. Each copy is a **replica**. One replica is the leader: it takes every write, and serves the reads. The other two are followers.

Each follower fetches from the leader, in order, and writes what it gets to its own log. So its copy is the leader's log, a moment behind.

{{figure: three-zones}}

Each broker leads some partitions and follows others, so the work spreads out. The coordinator's saved offsets are kept the same way, in a log copied like any partition. So if the coordinator's broker dies, another broker takes over the group, and no offset is lost.

In exchange, every byte written crosses the network twice more, and takes three times the disk. Step 10 counts what that means. And one question is open. The leader answers the producer, but at that moment, which copies have the charge?

## Step 7: Decide when a message is safe {#safe-ack}

The leader of Marlow's partition writes the charge, answers "accepted", and dies a millisecond later. Neither follower had fetched it yet. The charge is gone, though the payments service was told it was safe.

> Know first: a producer doesn't send each message alone. It gathers a partition's messages into a batch, and sends the batch once it's full, or after {{linger_ms}} at most. Followers fetch, and leaders answer, a batch at a time.

> Think first: When may the leader tell the payments service that Marlow's charge is safe?

{{fig:ack-rules}} lays out three rules. The first just lost the charge. The second waits for every copy, so a slow follower slows every write on its partitions, and a dead one stops them.

{{figure: ack-rules}}

Our pick sits between. Track the copies that are keeping up: the **in-sync replicas**. The leader is always one of them. A follower more than {{lag_s}} behind drops off the list, and rejoins once it catches up.

The leader answers once every copy on the list has the batch, and the list still holds at least two. Below two, it refuses new writes, and a batch still waiting fails. So an answered batch is always on two machines, in two zones.

On two machines, though perhaps only in their memory. We don't flush every batch: it's slow. If every zone lost power at once, the last writes could go. We count that as losing the region.

The list must outlive the leader, because the next step picks a new leader from it. So the list lives in the cluster's record: a small store of facts about the cluster, kept outside the leader and copied across zones.

The order of the two moves matters. To drop a copy, the leader writes the record first, then stops waiting for it. To add one, it starts waiting first, then writes the record.

Either way, the record never lists a copy that might lack an answered batch. And it refuses changes from a leader that has been replaced.

Readers need a rule too. A reader sees only what every listed copy holds. In {{fig:read-limit}}, the leader holds A to F, but the listed follower holds only A to E. So readers stop at E.

{{figure: read-limit}}

If the leader dies now, F may vanish. But no reader ever saw it, and the producer was never told it was safe.

The cost is time. A send waits for a follower to fetch, about {{ack_ms}} in all, inside the few milliseconds asked for. A slow or dead follower holds up its partitions' writes for up to {{lag_s}}, until it drops off.

And with one copy left, writes are refused. The payments service's sends wait, then fail. It must keep the payment and try again, and Go deeper says where it keeps it.

An accepted message is now on two machines. But Marlow's leader still dies. Who takes its writes?

## Step 8: Hand a partition to a new leader {#new-leader}

The leader of Marlow's partition dies. The follower in zone B is on the list. The one in zone C is behind.

> Think first: Marlow's leader dies with one follower on the list and one behind. Which copy leads now, and what happens to the old leader's last writes?

Picking whichever copy is up breaks. Zone C's copy lacks messages the producer was told were safe, so they'd be lost. The new leader must come from the in-sync list.

Someone has to pick. One controller, a process elected among the brokers, watches them all by heartbeat. When a leader is silent for {{broker_timeout_s}}, the controller reads that partition's in-sync list from the cluster's record. It picks a listed copy, here zone B's.

It also raises the partition's **leader epoch**: a number that goes up with each new leader. The record holds it too, which is how it turns away an old leader's changes. Producers and readers ask any broker who leads now, and go there.

{{figure: leader-dies}}

Follow {{fig:leader-dies}}. The old leader was number 7. It wrote offset 1204, which no follower had fetched, and died.

The controller makes zone B's copy the leader, under number 8. The payments service resends its unanswered batch there.

Later, the old leader comes back. It sees the newer number, and asks the new leader where number 7's writes ended. Before 1204, says B. So the old leader cuts its log back to there, and follows B.

What it cut never reached every listed copy. So the producer was never told it was safe. It either sent it again, as here, or reported a failure.

What this costs: Marlow's partition takes no writes for {{broker_timeout_s}} and a moment more, while producers wait and retry. Every partition the dead broker led moves at once. A shorter wait would switch sooner, but then a broker that stalls briefly loses all its leaders for nothing.

One resend still hurts. Say the first try was written, and only its answer was lost. Then the message is in the log twice.

And a crashed reader repeats work too. Ledger must not refund Marlow twice.

## Step 9: Apply each payment once {#apply-once}

The leader writes Marlow's refund, and the answer is lost on the way back. The payments service times out and resends, so the refund sits in the log twice. And from step 5, a crashed Ledger instance does a few seconds of work again.

> Think first: The refund is in the log twice, and Ledger may also repeat after a crash. How do we refund Marlow only once?

| Option | Verdict |
|---|---|
| Deliver each message exactly once | Breaks: a reader can always crash between doing the work and saving its offset |
| Have the queue keep every message id ever seen, and check each one | Works at a cost: a table in the queue that grows without end, checked on every message for every reader |
| Number the producer's batches, and record each charge's or refund's id with the result | Our pick |

Make every repeat harmless, at both ends. An action that's safe to repeat is **idempotent**: doing it twice has the same effect as doing it once.

At the producer's end, the payments service gets a producer id when it starts. Each batch carries that id, and a sequence number per partition that goes up by one. The leader remembers the last few numbers from each producer, kept in the log so a new leader has them too.

{{figure: lost-answer@twice}}

A resent batch carries a number the leader has seen. So the leader writes nothing, and answers with the first offset, once every listed copy has that first write.

{{figure: lost-answer@caught}}

The numbers also keep order. A producer may have a few batches in flight at once. If the first is lost and resent, the second could land ahead of it: the refund before the charge.

So the leader takes only the next number. A batch that skips ahead is refused, and the producer resends from the gap. It never has more batches in flight than the leader remembers.

At Ledger's end, the payments service gives each charge and each refund its own id when it makes one. A resend carries the same id. Ledger adds the refund's id and changes Marlow's balance in one database transaction, which writes several things, all or none.

The id is unique in that table, so a repeat fails to add it. The transaction rolls back, undoing all its writes, and Ledger skips the message.

{{figure: ledger-apply}}

Ledger's table of ids grows without end too. But Ledger keeps a row per charge and refund anyway, as its record of what it applied.

The unique id catches every repeat the numbers miss. An instance that crashed reads a few seconds again. A stalled instance wakes after its partitions moved. Or the payments service restarts with a new producer id, and resends.

Ledger could also save its offsets in its own database, in the same transaction as the balance. That covers its own crashes. But a restarted producer's resend sits at a new offset, and only the id catches it. So Ledger keeps saving offsets with the coordinator, after the work, and a repeat costs one lookup, not a second refund.

Delivery is still at least once. Only the effect is once, and only where the reader checks an id in the same transaction as its result. A call to an outside service, such as a card network, needs an id that stays the same on every retry. And every message is still kept forever, as step 2 left it.

## Step 10: Keep a week of messages {#keep-week}

Nothing has been deleted since step 2. Kept forever, the log grows by {{day_bytes}} a day, one copy.

> Think first: Nothing has been deleted since step 2, and readers need a week. What do we delete, and how many brokers does a week take?

A week with three copies is {{stored}}, and one broker holds {{broker_disk}}. Deleting is overdue.

| Option | Verdict |
|---|---|
| Delete a message once every service has read it | Breaks: the slowest reader decides the disk, and nobody can read again |
| Delete message by message, as each turns a week old | Works at a cost: files are rewritten all day |
| Delete whole files by age | Our pick |

Write each partition as a series of files, and start a new one once a file is about a gigabyte. Each file is a **segment**. Delete a whole segment once its newest message is over a week old, by the broker's own clock, whether anyone read it or not.

{{figure: segment-files}}

Now size the cluster. We leave some room on each disk, so a week of every copy takes {{brokers}}, the same number in each zone.

The network asks far less. Copies to followers and reads by services, together, need only {{brokers_for_net}}. {{fig:cluster-size}} draws both.

{{figure: cluster-size}}

So disk, not network, sizes the cluster, and the spare network helps in the next step. One limit remains: once a reader is more than a week behind, it misses messages, deleted before it gets to them. Short of that, a reader can stop for hours. What happens when Ledger does?

## Step 11: Catch up after hours behind {#catch-up}

Ledger's database goes down for {{outage_h}}, so Ledger stops reading. The busiest topic keeps arriving.

> Think first: Ledger is back after {{outage_h}}, with {{backlog}} waiting on the busiest topic. How does it catch up?

The messages wait on disk, and the week leaves plenty of room. Ledger comes back at its saved offsets. Say the topic holds at {{big_topic}} all along, so {{backlog}} wait.

Ledger's {{big_needed}} instances only keep pace with what arrives. So the backlog never shrinks, as {{fig:backlog}} shows.

{{figure: backlog@down}}

| Option | Verdict |
|---|---|
| Run more instances than partitions | Breaks: each partition has one reader, so the extra instances sit idle |
| Add partitions now | Breaks: accounts move, so order breaks, and the backlog stays in the old partitions |
| An instance on every spare partition | Our pick |

The spare partitions from step 4 pay off. Run an instance on every one of the {{big_partitions}}.

Together they process twice what arrives. So the spare half clears the backlog in about {{catchup_h}}.

{{figure: backlog@full}}

That assumes accounts spread evenly. If they don't, the partition with the most waiting finishes last. A partition holding one account at {{hot_rate}} never catches up at all, which Go deeper takes up.

Two more things must hold. Ledger's database must take twice its usual writes for those hours. If it can't, more instances don't help. And the brokers must serve the reads.

Catch-up reads come from disk. Brokers keep recent messages in memory, but at peak that reaches back only {{cache_min}}. So the brokers cap each group's reads, in bytes a second. Ledger's cap is twice its usual rate: enough to catch up, and low enough to leave the disks for the readers that kept up.

How far a group is behind is its **consumer lag**: how far its saved offsets trail the end of the log. An alert fires when the oldest message a group hasn't read gets old, long before the week runs out.

The bill: a few hours of Ledger running behind, capped reads, and a database that must take the extra writes.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Marlow's charge, from send to safe.

{{figure: flow-send}}

1. The payments service hashes Marlow's account id to pick a partition, and adds the charge to that partition's open batch.
2. Within {{linger_ms}}, it sends the batch, with its producer id and number, to the partition's leader.
3. The leader checks the number is the next one, and appends the batch to its newest file.
4. The two followers, in the other zones, fetch the batch and write it.
5. Once every listed copy has it, the leader moves the readers' limit forward and answers. The charge is safe.

The second is Billing and Ledger reading it.

{{figure: flow-read}}

1. Billing's instance for Marlow's partition fetches from its offset, up to the readers' limit, and gets the charge.
2. It records the charge, and every {{commit_s}} saves its offset with the coordinator.
3. Ledger's instance fetches the same charge from its own offset.
4. It records the charge's id and Marlow's new balance in one database transaction.
5. Every {{commit_s}}, it saves its offset with the coordinator, after the work.

A week later, the file holding the charge is past its age, and is deleted whole. Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: order and partitions, when a write is safe, and crashes on both sides. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: order, readers, how long messages are kept, what "accepted" must survive |
| 5 | Steps 1 and 2: a broker, then a log with an offset per reader |
| 10 | Steps 3 to 5: partitions, the partition key, a group and its saved offsets |
| 15 | Steps 6 to 9: copies, when a write is safe, a new leader, repeats |
| 10 | Steps 10 and 11: a week of disk, and catching up |

Don't open with arithmetic. Give the rates from the scope, then do each sum when it decides something. Here, that's the busiest topic against one reader, a week of copies against one disk, and the backlog against the spare partitions.

Expect a push on one of these. Each is answered under Go deeper.

- One merchant sends more than one reader can process. What now?
- How does a broker find an offset in a file without reading all of it?
- One message always fails. Does its partition stop?
- Every listed copy is down. Do you wait, or lose data?
- The controller dies. Who picks leaders?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one server and a list, and met the requirements one at a time. Each fix lives somewhere on the final map.

1. Neither side waits: a broker holds a list per topic.
2. Every service reads every message: a log, and an offset per reader.
3. One reader can't keep up: partitions, one reader each.
4. Order per account: hash the account to pick the partition, and keep the count fixed.
5. A reader crashes: a group, with offsets saved after the work.
6. A broker dies: three copies, in three zones.
7. Safe means every listed copy has it, and at least two are listed.
8. A new leader comes from the list, with a number the old one can see.
9. Repeats: batches numbered in order, and each charge's or refund's id checked in the same transaction.
10. A week of messages: whole files deleted by age, and disk sizes the cluster.
11. Hours behind: spare partitions, and capped reads from disk.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### One account busier than a reader {#hot-account}

Marlow is small. A big merchant might send {{hot_rate}} on its own. One Ledger instance processes {{consumer_rate}}.

{{figure: hot-account}}

All of the merchant's messages hash to one partition, so that partition is a **hot partition**. Splitting it would break the merchant's order. So make its reader faster: apply many of its messages in one database transaction. Ledger adds each id, skips the ones already there, and changes the balance only for the new ones.

Or use a finer key, such as merchant and store, if order only matters per store. It's worth asking what order really needs. A balance needs each account's order. A fraud check may not.

### Adding brokers, and outgrowing the partitions {#grow-cluster}

New brokers start empty, so copy whole partitions onto them. A new copy fetches from the leader, slowed so it doesn't starve producers. It joins the in-sync list once it catches up, and only then does an old copy leave.

Accounts never move, since the partition count stays the same.

A keyed topic can still outgrow its spare partitions. Then make a new topic with more of them. Stop every producer's sends to the old topic first, then start them all on the new one. If one wrote new while another wrote old, an account's messages would split across both.

Each group reads every old partition to its end before reading any new one. So Marlow's older messages still come first.

{{figure: grow-topic}}

A reader that keeps an account's state in memory must keep it outside instead. In the new topic, that account may go to another instance.

### How a broker finds and serves a message {#fast-disk}

Appending to the end of a file is a sequential write: each byte goes right after the last, which disks do quickly. Nothing already written is changed in place. Recent messages also sit in memory, in the operating system's cache of recent file data. So readers that keep up never touch the disk.

To find an offset, each segment has a small index: every few kilobytes, an offset and its place in the file. The broker looks up the nearest entry, then reads forward. Another index, of times, gives the offset for a moment. That's how a group sets its offsets to "Tuesday at nine" and reads again.

Readers pull: each fetches a batch from its own offset when it's ready. A broker that pushed would need to know each reader's speed, and would swamp a slow one. Pulling also lets a reader that's behind take big batches.

### A message that always fails {#poison-message}

Say a refund names an account Ledger can't find. Every try fails. Ledger can't move past it, so every message behind it in the partition waits.

So retry a few times, then copy the message to a **dead-letter topic**: a side topic for messages that keep failing. Move on, and alert. Someone fixes the cause and replays the side topic.

For a balance, skipping one message breaks that account's order. So Ledger also sends that account's later messages to the side topic until the fix. It records each held account in its database, so an instance that takes the partition over keeps holding them. Other accounts keep flowing.

### Pauses while a group reshuffles {#group-pauses}

When an instance joins or leaves, the coordinator moves some partitions. That's a **rebalance**. In the simplest way, every member stops, gives up all its partitions, and takes a new share. A deploy that restarts instances one by one pauses the group again and again.

Two fixes help. Move only the partitions that must move, and let the rest keep reading. And give each instance a name that survives a restart. Then a quick restart keeps its partitions, and nothing moves.

### A slow follower, or every listed copy down {#copies-behind}

A follower that's slow, not dead, slows every write on its partitions for up to {{lag_s}}. Then it drops off the list, and writes go on with two copies. Once it catches up, it rejoins. A replaced broker refills from the leaders, slowed so it doesn't starve producers.

If every listed copy is down, the partition stops. Either wait for a listed copy to come back, and lose nothing. Or let a copy that was behind lead, and lose what it lacks.

For payments, wait. A topic of page clicks might choose the other.

While writes are refused, the payments service must not drop the charge. Keeping it in memory isn't enough: a crash before the send loses it.

So it saves the charge and an outgoing-message row in one database transaction. A separate sender sends unsent rows, then marks them done. If it crashes in between, it sends again, and Ledger's unique id catches the repeat.

The readers' limit from step 7 has a standard name: the **high watermark**, the last offset every listed copy holds.

### The controller dies, or an old leader is cut off {#controller-dies}

The controller is one process, so it can fail too. A small group of voters, three or five brokers, keeps the cluster's record. A change counts once a majority, more than half of them, has written it. They elect a new controller in a few seconds.

An old leader cut off from the others may still think it leads. It can take a batch, but it can't get the batch onto the listed copies, which now follow the new leader. Nor can it change the list, since the record turns away its old number.

So it never answers that the batch is safe, and readers never see it. When it reconnects, it sees the newer number and cuts back, as in step 8.

### Other ways {#other-ways}

Producers can outrun the brokers. Give each producer a quota, a cap on bytes a second. A broker over quota answers more slowly, so the producer's batches back up. When its buffer is full, sends wait, then fail.

Some topics hold current state, such as each account's settings. Clean those by key instead of by age, and keep only the newest message for each key. That's **log compaction**. An empty message marks a delete, and is itself removed later.

{{figure: latest-per-key}}

For several regions, copy each topic to another region in the background. A failover, a switch to the other region, then loses the last seconds not yet copied. And offsets differ between the regions.

Old segments can move to object storage, the cloud's cheap store for files, keeping only recent ones on the brokers. Then disk no longer sizes the cluster.

A database table can be the queue for a small app. But taking a lock on each row, and deleting it after, can't reach millions of messages a second. And a second reader needs its own column.
