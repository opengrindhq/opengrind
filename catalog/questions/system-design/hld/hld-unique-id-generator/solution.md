## The question {#question}

Many services at Fernhill, an online shop, need new ids all the time: for an order, a payment, a chat message, a new user. Design the service that hands them out. Every id must differ from every id ever issued, and the ids should roughly follow the order things were made in. Calls come from many machines, and the service must never stop answering.

{{figure: question}}

Here's the example we'll follow. At 10:00:00.007, Mina buys a lamp. The Orders service asks for an id for her order, and one for its payment. In the same millisecond, Tomas at the help desk sends a chat message, and the Chat service asks for one too.

{{figure: same-ms@asks}}

Keep one problem in mind as you read. The machine that made Mina's ids makes another id at 10:00:00.010. Then time sync, the service that keeps every machine's clock right, steps its clock back to 10:00:00.007.

Ravi signs up just then. What id does he get? Step 8 answers it.

{{figure: clock@readings}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many ids a second, and from how many callers? | About {{peak_ids}} at peak, the busiest time of day. They come from about {{instances}} of our services, each a running copy of one service. A bulk import, a job that loads many rows at once, sometimes asks for {{burst_ids}}. |
| How big may an id be? | It's the primary key of busy tables, the column that names each row. It must fit one integer column of {{word_bits}}. |
| How sorted must the ids be? | Sorting by id should give roughly the order things were made, so recent rows sit together. Nobody needs the order of two things made a few milliseconds apart. |
| How long must they last, and may there be gaps? | At least {{years_needed}}. Gaps are fine; nobody counts on ids being consecutive. |
| How fast must a call be? | Well under a millisecond inside a zone, one of the separate buildings we run in. A service should never notice asking. |
| Can a machine's clock be wrong? | Yes. Machines sync with time servers and stay within about {{clock_gap_ms}} of each other. But a sync can move a clock backwards, and now and then a clock is minutes out. |
| How many zones and regions? | One region, a group of zones in one area, with {{zones}}. It must keep working with a zone lost. |
| Who reads the ids? | Web pages show them and send them back. Inside the company an id may show its time. Links customers see carry a separate random token, a string nobody can guess. |

So we're building one service with three promises. Every id differs from every id ever issued, by any machine. Ids sort roughly in the order things were made. And the service keeps answering when a machine or a whole zone fails.

We're not building several regions that must work while cut off from each other, ids nobody can guess, or ids half the size. The practice room brings back the first and the last as variants.

## The numbers that matter {#numbers}

Five numbers decide this design. Each comes back in the step where it matters.

| Number | What it decides |
|---|---|
| {{peak_ids}} at peak | How many ids share one millisecond, so whether random bits repeat, and how many machines make ids. |
| {{word_bits}} in an id | How few bits the time, the machine and the counter each get. |
| {{years_needed}} of ids | How many bits the time needs. |
| {{instances}} calling | Whether every caller makes its own ids, or asks a few machines. |
| {{clock_gap_ms}} between clocks | How sorted we can promise the ids are. |

## Step 1: Hand out ids from one counter {#one-counter}

Start with the simplest thing that works.

> Think first: What's the simplest thing that gives every new row a different id, in order?

Keep one number in a database, and add one to it for every id. Databases have this built in: a sequence, a number the database hands out and moves on.

```sql
CREATE SEQUENCE ids;
-- Mina's order, her payment, then Tomas's message
SELECT nextval('ids');  -- 1041
SELECT nextval('ids');  -- 1042
SELECT nextval('ids');  -- 1043
```

{{figure: same-ms@counter}}

Every id differs, and a later id is a bigger number. Can one database keep up with {{peak_ids}}? Yes. A sequence lives in memory, and the database logs it to disk in batches, not once per id.

The trouble starts when that machine fails. Every create in the company waits on it: orders, messages, sign-ups. A standby, a second copy of the database kept ready, takes about {{failover_s}} to take over. In that time about {{failover_ids}} fail, and Mina's checkout shows an error.

{{figure: counter-outage}}

There's a quieter risk too. Say the standby is copied asynchronously, so it trails the main database by a moment. It may miss the last numbers handed out, and hand them out again once it takes over. Two orders then share an id, unless it skips well ahead first.

One part whose failure stops the whole system is a **single point of failure**. The question says the generator must never stop answering, and one machine can't promise that.

## Step 2: Put the time first {#time-first}

So no single machine may sit on every id's path. Each machine that needs ids should make them alone, asking nobody.

> Think first: No machine may sit on every id's path. How can each machine make ids alone and still keep them sorted?

| Option | Verdict |
|---|---|
| Machines take blocks of ids from the database, and hand them out from memory | Works at a cost: they ride out a failover, but two machines' blocks sort out of time order, badly when traffic is low and a block lasts long |
| Two databases, one handing out odd numbers and one even | Works at a cost: each still writes for every id, and when one hands out numbers faster, the ids stop sorting by time |
| A random id twice the size | Breaks: it doesn't fit the column of {{word_bits}}, and a fully random one doesn't sort either |
| The time first, random bits below | Our pick |

Put the time in the highest bits of the id. Count it in milliseconds since a start date we choose, such as the day the service went live. That start date is the **epoch**.

Why the highest bits? Two numbers compare by their highest bits first. So an id made in a later millisecond is always the bigger number, whatever the bits below hold.

{{figure: layout@time}}

{{time_bits}} of milliseconds last {{span_years}}, past the {{years_needed}} asked for. We keep the top bit at zero, so the id is never negative. That leaves {{random_share_bits}} below the time, and for now we fill them at random.

Our three asks pass. Mina's order, her payment and Tomas's message share 10:00:00.007, and their random bits differ.

{{figure: same-ms@random}}

But they differ by luck. At peak, about {{tick_ids}} share every millisecond. Each picks from the same values, and two picks can land on one.

{{figure: random-bits}}

In one millisecond a repeat is rare. But a day holds tens of millions of milliseconds. If the peak lasted all day, about {{random_clashes}} would repeat an earlier id. Each is an order saved over another, or a message lost.

The bits below the time must differ by how they're made, not by luck.

## Step 3: Split the rest between machine and counter {#three-fields}

Look again at Mina's order and Tomas's message. Both are made at 10:00:00.007, on two machines: the Orders machine and the Chat machine. Their low bits must differ every time, not almost every time.

> Think first: Mina's order and Tomas's message share a millisecond on two machines. What could the low bits hold so they always differ?

Two things tell two ids apart within one millisecond: which machine made them, and which ask it was on that machine. So split the bits below the time in two.

The first part is a machine number, {{worker_bits}}, that no two live machines share. It's often called a **worker ID**.

The second is a counter, {{seq_bits}}. A machine starts it at zero each millisecond, and adds one for every id. If the counter fills, the machine waits for the next millisecond.

{{figure: layout@fields}}

```text
id = (ms_since_epoch << (machine_bits + counter_bits)) | (machine << counter_bits) | counter
```

Run our three asks through it. Mina's order gets 10:00:00.007, the Orders machine's number, counter zero. Her payment gets the same time and machine, counter one. Tomas's message gets 10:00:00.007, the Chat machine's number, counter zero.

{{figure: same-ms@fields}}

Two machines' ids always differ in the machine number. One machine's ids in one millisecond differ in the counter. So uniqueness follows from the fields themselves: nobody keeps a record of what was issued, and nobody checks.

Are the fields big enough? {{worker_ids}} is far more than we'll run. A counter of {{seq_values}} a millisecond lets one machine make {{node_max}}, far past what one machine can answer. Calls, not the counter, limit a machine.

The fields lean on two things they can't promise alone. No two live machines may ever hold the same number. And a machine's time may never go back to a millisecond it has used. The rest of the story keeps those two promises.

## Step 4: Choose which machines make ids {#generator-nodes}

Which machines should make ids? Every caller could make its own, but then each of the {{instances}} needs a number. That takes {{lib_bits}}, which give {{lib_numbers}}, one bit more than we gave the machine.

> Think first: {{instances}} instances call for ids, and we have {{worker_ids}}. Which machines should make ids?

{{figure: numbers-needed}}

That's tight, not broken. A deploy starts new copies while the old ones still hold their numbers, so for a while it needs twice as many: {{deploy_bits}}. Take two bits from the counter, and every caller fits. So this choice is a trade.

| Option | Verdict |
|---|---|
| Make ids inside every caller, each with its own number | Works at a cost: it fits in {{deploy_bits}}, but every deploy takes and drops thousands of numbers, and every service, in every language, must carry the number and clock rules |
| One generator machine | Breaks: it's step 1's single point of failure again |
| A few generator nodes in every zone | Our pick |

The rules for numbers and clocks are the hard part, as the next steps show. Our pick keeps them in one small service, written once. It costs a network call per id, which the next step makes cheap.

A generator node is one machine of that service. One node answers about {{node_calls}}, so the peak needs {{nodes_for_load}}.

We run in {{zones}}. A zone is a separate building of machines, with its own power and network. With a zone lost, the rest must carry the whole peak. That takes {{per_zone}} in each zone, {{fleet}} in all.

{{figure: zones@all-up}}

With a zone lost, each of the rest makes {{node_ids_down}}, well inside what it answers.

{{figure: zones@zone-lost}}

Running more machines than the load needs, so losing some changes nothing, is **redundancy**. From here on, the nodes are Node A to Node F, and a node's machine number is just its number. Mina's ids come from Node A, and Tomas's from Node B.

## Step 5: Get an id in one hop {#one-hop}

Every id now costs a call across the network. That call must still take well under a millisecond, and a node that dies must not stop any service.

> Think first: A service needs an id for Mina's order. How does the ask reach a node, and what if that node is down?

| Option | Verdict |
|---|---|
| A load balancer, a machine that spreads calls over servers, in front of the nodes | Works at a cost: a second hop on every id, and one more thing that can fail |
| Each caller fetches a stock of ids ahead, and hands them out from memory | Works at a cost: an average caller uses {{caller_ids}}, so a stock of {{stock_ids}} lasts {{stock_s}}, and its last ids carry a time that old |
| An id client with open connections to its zone's nodes | Our pick |

Each service runs an id client: a small library inside the service, not a separate machine. The client keeps an open connection to every generator node in its own zone, and sends each ask to the next one in turn. A caller that picks the server itself, with nothing in between, is doing **client-side load balancing**.

The node answers from memory. It reads its clock, builds the id and replies, with no disk, no store and no other machine. Inside a zone that takes a fraction of a millisecond, and it's the normal case.

{{figure: issue@call}}

Now say Node A stops answering. The client waits {{timeout_ms}}, then sends the ask to Node B. If every node in its zone fails, it tries another zone, with a longer wait of {{zone_timeout_ms}}. So a slow node costs one ask a short wait.

{{figure: issue@retry}}

After three timeouts in a row, the client stops sending to that node for five seconds. Then it lets one ask through, to see if the node is back.

Asking again is safe. Maybe Node A made an id and only the answer was lost. That id is never used, so it's a gap, and gaps are fine. Only if every node fails does Mina's checkout show an error and ask her to try again.

For now, each client's list of nodes comes from its settings. That leaves two questions: where does each node get its number, and who keeps that list?

## Step 6: Give each node a number no one else holds {#claim-number}

Node C dies. A new host, Node G, starts in its place with a new host name. What machine number does it use?

> Think first: Node G replaces Node C with a new host name. How does it get a machine number nobody else holds?

| Option | Verdict |
|---|---|
| Set each node's number by hand, in its settings | Breaks: a copied setting gives two nodes one number, and nothing notices until ids repeat |
| Use the deployment's index for the copy, or the low bits of its address | Breaks: during a restart or a network split, an old copy with that index or address may still be running |
| Work the number out from a hash of the host name | Breaks: with {{fleet}}, two share a number with a chance of {{hash_share}}; over {{replacements}}, the chance is {{replace_clash}}, and nothing notices |
| Claim a number from a small store | Our pick |

A hash turns a name into a number that looks random. Two names can land on the same one, and the two nodes would never know. Our {{fleet}} make {{fleet_pairs}}, each matching with a chance of one in {{worker_ids}}. Every replacement draws again, so the chances pile up.

{{figure: same-hash}}

Our pick is a small store that agrees by majority, such as etcd, a key-value store built for this kind of job. It runs on a few machines across the zones, and a write counts once most of them have it. That way it keeps working with a zone lost. It holds one row per machine number: who holds it, and until when.

{{figure: number-rows}}

Node G claims the lowest free number in one conditional write: a write that succeeds only if the row hasn't changed since Node G read it. Two nodes starting at once can't both win. A read and then a plain write would let both read "free", and both write.

```text
read number 2              -> free, version 17
write number 2: holder node-g
    only if number 2 is still version 17
yes -> Node G holds number 2
no  -> another node got there first; try the next free number
```

Why free numbers at all? Every replacement and every deploy takes one. Over {{years_needed}}, fresh numbers would run out, so a number whose holder is gone must come free.

A node therefore renews its claim every {{renew_s}}. A claim not renewed for {{lease_s}}, by the store's own clock, lapses, and the number is free again. A claim that lasts a set time unless it's renewed is a **lease**.

The same rows tell id clients where the nodes are. Each client reads its zone's rows every few seconds, and keeps its last list if the store is down. While the store is down, no new node can start, but running nodes go on.

Here's where a plain lease breaks. Node B is cut off from the store, but not from Chat. Its renewals stop arriving, so its claim lapses after {{lease_s}}. Node H, started in its place, claims the lowest free number: B's.

{{figure: takeover}}

Node B can't hear the store, so it doesn't know. Chat still reaches it, so it keeps making ids. A minute later, both make ids with the same number, in the same milliseconds.

## Step 7: Keep an old holder and a new one apart {#cut-off}

Node B and Node H hold one number, and both make ids.

> Think first: Node B is cut off from the store but still answers Chat, and its number goes to Node H. How do we keep their ids apart?

Two easy fixes fail. Node B can't stop when its claim lapses, because it never hears that it did. And Node H can't just wait a few seconds, because Node B may run for minutes.

Instead, we move the deadline into the ids. Each renewal now writes an end: a time {{reserve_min}} past the node's own clock. The node puts no time past its end into an id, and checks before every id. This end replaces step 6's lapse, so a row no longer runs out on its own.

{{figure: claim-end@renew}}

A number is free only once its end has passed, and the clock that decides is the one on the node that wants it. That node may claim the number only when its own clock is past the end, and it never puts the end, or any earlier time, in an id.

Watch Node B now. It renews at 10:00:06 and is cut off at 10:00:12. It keeps answering Chat until its ids reach 11:00:06, its end. Then it refuses every call, and Chat's id clients send their asks to other nodes.

{{figure: claim-end@cut}}

Node H starts at 10:01. Under step 6, B's claim would have lapsed by then. Now B's end is still ahead of H's clock, so H takes another free number. Whoever later takes B's number puts only times after 11:00:06 in its ids.

{{figure: claim-end@next-holder}}

Now every id of Node B has a time at or before the end, and every id of the next holder a time after it. They can't meet, even if both run at once and their clocks disagree. Each compares the times in its own ids with the same written end, so no clock has to be right.

Keeping an old holder that may still be running from overlapping the new one is **fencing**.

Every write stays conditional, as in step 6. A claim writes the new holder and its first end only if the row hasn't changed since it read the old end. A late renewal from Node B, once someone else holds the number, is refused for the same reason.

A renewal never lowers the end: the node writes the later of its current end and its clock plus {{reserve_min}}. It uses a new end only after the store says yes.

A restarted node needs no memory. It leaves its old number, whose end is still ahead, and claims a free one whose end has passed.

How long should the end be? Renewing every {{renew_s}} with {{reserve_min}} ahead means the store can be down for {{outage_cover}} before any node stops. Past that, nodes reach their ends and refuse calls, and checkouts start to fail. New nodes can't start while the store is down either.

The price is idle numbers. A dead node's number waits until its end, up to {{reserve_min}}. With {{worker_ids}} and only {{fleet}}, that costs nothing.

The dead node's row stays that long too. So id clients list only nodes that renewed in the last {{lease_s}}.

A node that freezes past its end, in a long pause, refuses on waking and claims afresh. One promise is kept. The other leans on the node's own clock, which brings us back to the problem from the start.

## Step 8: Never let a node's time go back {#clock-back}

Node A made Mina's order at 10:00:00.007, counter zero, and her payment, counter one. It made another id at 10:00:00.010. Then time sync stepped its clock back to 10:00:00.007, and Ravi signs up.

> Think first: Node A's clock reads .010, then .007 again. What should Ravi's id carry?

Trust the clock, and the node compares .007 with the millisecond it last used, .010. They differ, so it starts the counter at zero. Ravi gets 10:00:00.007, Node A, counter zero: Mina's order's id.

{{figure: clock@trusting}}

Time sync usually corrects a clock gently, by running it a little slow. But it may step one back, and a person can set one by hand. "The clock was corrected, so it's right now" misses the point: right or not, .007 has been used.

So the node keeps the last millisecond it used. For each id, it takes the later of that and its clock. Here that's .010, so Ravi gets 10:00:00.010, Node A, counter one. When the clock passes .010, the node follows it again.

{{figure: clock@ravi}}

```text
with the lock held:
  now = max(clock_ms(), last_ms)
  if now > end: refuse                       # step 7
  if now == last_ms: counter = counter + 1   # full: wait for the next ms, or refuse if the clock is behind
  else: counter = 0
  last_ms = now
```

Many calls arrive at once, on many threads. So one lock covers the clock read, the end check and the counter. Without it, two calls could read the same last millisecond and counter, and get one id.

On a fresh claim, the node starts its last millisecond just past the number's old end. Then even a clock that steps back early can't put an id at or before that end.

Machines also have a **monotonic clock**: a clock that only goes forward, counting time since the machine started. Ids built on it alone wouldn't line up across nodes, and it starts again at every restart. You could read the synced clock once at start and add monotonic time. That never steps back, but it ignores time sync's later fixes, so a wrong start stays wrong until a restart.

Our rule keeps the synced clock, and adds the one thing we need: the time in the ids never goes back.

While the clock is behind, the node counts on in one millisecond. At its share of the peak, {{node_ids}}, the counter lasts {{freeze_cover}}. If it fills while the clock is still behind, the node refuses calls until its clock passes that millisecond, and id clients ask another node.

Do we need to save the last millisecond to disk? No. A restarted node takes a fresh number whose end has passed, as in step 7, so nothing it makes can meet its old ids.

## Step 9: Handle a clock that jumps far back {#clock-jump}

Step 8 handles a step of a few milliseconds. Now take a big one.

Node E's clock ran {{jump_min}} fast, after a bad answer from a time server. Its ids carried times {{jump_min}} ahead. Then time sync finds the error, and steps the clock back.

> Think first: Node E's clock steps back {{jump_min}}. Holding its time still covers {{freeze_cover}}. What now?

{{figure: big-step}}

Step 8's rule holds the time still and counts on, which covers {{freeze_cover}}. Then Node E sits out the rest of the step: one of our {{fleet}} gone for minutes, and more load on the others.

| Option | Verdict |
|---|---|
| Hold the time still and count on | Breaks: the counter runs out in {{freeze_cover}}, and then the node waits out the rest |
| Refuse calls until the clock catches up | Works at a cost: fine for a second or two, but one node out for {{jump_min}} |
| When the counter fills, move on to the next millisecond anyway | Works at a cost: no stall, and still unique within the end, but new ids sort up to {{jump_min}} ahead |
| Wait out a small step, take a fresh number for a big one | Our pick |

A fresh number gets the time right at once, which is why it beats moving on.

Step 8's rule stays, with a limit. If the clock is behind by up to {{wait_max_s}}, the node counts on, then refuses calls until the clock catches up. Id clients send to the other nodes, so with one node out, nobody notices.

If it's further behind, the node gives up its number. It claims a fresh one whose end its new clock has already passed, and starts its last millisecond just past that end. Every id ever made with that number has a time at or before that end, and Node E's new ids all come after it. Nothing can repeat.

{{figure: node-e}}

What about Node E's old number? Its end was set from the fast clock. No node may claim it until its own clock passes that end, so step 7 covers it.

A step that big also raises an alert. Somebody should find out why a clock was {{jump_min}} out.

Some steps hit every node at once. A leap second, an extra second added now and then to keep clocks in line with the Earth, can step every clock back together. So can a bad shared time source. Then every node refuses together, an outage as long as the step, up to {{wait_max_s}}.

For leap seconds, we have time sync smear them. It spreads the extra second over hours, running clocks a little slow, and no clock steps.

The cost is order, not uniqueness. Ids Node E made while its clock was fast carry times up to {{jump_min}} ahead, so they sort after ids made since. And if the new time were the wrong one, the fresh number would still be unique, but its ids would sort badly until someone fixed the clock.

## Step 10: Say what the ids promise {#how-sorted}

Uniqueness holds now, whatever the clocks do. What about order? Two healthy clocks can be {{clock_gap_ms}} apart.

> Think first: Chat's automatic reply comes a few milliseconds after Mina's question, on another node. Does its id sort after hers?

Mina asks the help desk about her lamp at .040, and her question's id is made on Node A. Chat sends an automatic reply at .043, and its id is made on Node B. Node B's clock runs a few milliseconds behind, so the reply's id carries .036. It sorts before her question.

{{figure: order}}

We define "roughly sorted" with a number instead. Ids made further apart than the clocks' gap, {{clock_gap_ms}}, always sort right. Closer ones may not. At peak, about {{skew_ids}} are made within one gap, and those may sort in any order.

Within one millisecond, ids sort by machine number, then counter, not by who asked first. How far apart two machines' clocks read at the same moment is their **clock skew**.

Ids are not a true order of events, then. A conversation that needs its exact order numbers its messages in the one place that owns it: Chat's own store for that conversation. Syncing the clocks harder gives a smaller gap, never none.

Nor should a reader page through new rows by "id greater than the last one seen". A row whose id was made a few milliseconds earlier may be saved a moment later, and the reader skips it.

The promise holds only for clocks that time sync keeps close. A node whose clock is far out breaks it, as Node E did. That's why a big step raises an alert.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is one id on a normal day, end to end.

{{figure: flow-ask}}

1. Orders asks its id client for an id for Mina's order.
2. The client sends the ask to Node A, a generator node in its zone, over an open connection.
3. Node A takes the later of its clock and the last millisecond it used, and the next counter.
4. It checks that this time is not past its claim's end.
5. It builds the id from the time since the epoch, its machine number and the counter, and answers from memory.
6. Orders saves Mina's order with the id as its key.
7. Had Node A not answered within {{timeout_ms}}, the client would have asked another node.

The second is a node starting.

{{figure: flow-start}}

1. A new node finds the lowest number whose end its clock has passed, and claims it in one conditional write.
2. It starts its last millisecond just past that number's old end.
3. It starts answering, and id clients find it in the store's rows.
4. Every {{renew_s}} it renews, moving its end {{reserve_min}} past its clock.

Here's what each part keeps. It's very little: the store holds one row per number, and a node holds a few values in memory.

{{figure: stores}}

## In the interview {#interview}

The layout is quick to draw, and every interviewer knows it. Spend your time on what it leans on: how a node gets a number nobody else holds, and what it does when its clock moves. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how many ids, how big, how sorted, how long, how clocks behave |
| 10 | Steps 1 to 3: one counter, the time first, then machine and counter |
| 10 | Steps 4 and 5: generator nodes per zone, and the id client |
| 12 | Steps 6 and 7: claiming a number, and a node cut off |
| 8 | Steps 8 to 10: a clock that steps back, and what the order promises |

Don't open with arithmetic. Give the peak and the column size, then do each sum when it decides something. Here, that's the years the time lasts, the repeats with random bits, the nodes per zone, and how long a held counter lasts.

Expect a push, a follow-up that tests one part, on one of these. Each is answered under Go deeper.

- What would you change to run more machines, or last longer?
- A whole zone's time servers go wrong. What happens?
- A bulk import wants {{burst_ids}} at once. How?
- A retried call gets two ids. Is that a problem?
- Why not send ids to a web page as numbers?

What each level, from mid to staff engineer, should show:

{{levels}}

## Recap {#recap}

We started with one counter, and broke each design on the same three asks. Each fix lives somewhere on the final map.

1. One counter was unique and sorted, but one machine stopped everything.
2. The time in the high bits kept ids sorted with nothing shared.
3. A machine number and a counter made uniqueness follow from the fields.
4. A few generator nodes per zone kept the hard rules in one place.
5. An id client with open connections made each id one hop, with a quick retry.
6. A small store handed out numbers with conditional writes.
7. An end written ahead kept an old holder and a new one apart.
8. The last millisecond used kept a node's time from going back.
9. A big step back took a fresh number.
10. The order promise has a number: the clocks' gap.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Choosing the bits {#bit-budget}

Our split isn't the only one. Each bit moved from one field doubles another and halves the first.

{{figure: splits}}

More machine bits suit a big fleet with a light load per machine. More counter bits suit a few busy machines. Fewer time bits shorten the life, and the last row falls short of the {{years_needed}} asked for.

A departed node's number sits out until its end, up to {{reserve_min}}. So numbers run short only if more than {{worker_ids}} claims land within {{reserve_min}}, as in a restart loop.

The time runs out {{span_years}} after the epoch. Long before that, widen the column, or read it as unsigned, which hands the time the top bit and doubles the span. Where keys may be twice the size, a wider id removes every squeeze, at the cost of bigger indexes, the lookup tables a database keeps for each key.

### A whole zone gets a bad time {#zone-bad-time}

Say a zone's time servers hand out a time hours wrong. Every node in the zone jumps at once. A jump back is step 9's case, on every node together.

A jump forward is worse, since nothing in step 9 sees it. A node whose clock jumps ahead makes ids that sort hours late. So we check each claim and renewal against a second clock. An end more than {{end_slack_s}} past that clock plus {{reserve_min}} is refused.

etcd can't compare a write with its own clock. This check takes a small claim service in front of the store, or a store that can.

{{figure: zone-time}}

A refused node stops answering and alerts. Callers in that zone see slower asks, since their id client goes to another zone and waits up to {{zone_timeout_ms}}. The zone's nodes claim afresh only once their time is fixed, since the check would refuse them again.

The same check would have caught Node E's fast clock at its next renewal. Step 9 told that story without it, and the check can't see a step back, so step 9's rule still matters.

### A bulk import {#bulk}

A bulk import wants {{burst_ids}} at once. One ask per id would be as many calls. So the id client can ask for a count, and the node answers with a range of counters.

One node's counter gives {{seq_values}} a millisecond, so the import takes {{burst_ms}} of one node's counter. So the client asks in batches well under one millisecond's counter, spread across the zone's nodes. A bigger batch would hold a node for several milliseconds. Its other callers would wait past {{timeout_ms}}, and their clients would pause the node.

A big stock held by the caller sorts badly, as step 5 showed. Asking for exactly what the import needs, when it needs it, keeps the ids fresh.

### Unique ids don't make a request happen once {#once}

Mina's checkout times out, and her phone sends it again. The Orders service asks for a fresh id each time, so her order could be saved twice, with two good ids.

Unique ids don't stop that. The caller needs its own key for the request, made once on her phone and sent with every try. The Orders service saves the key with the order, and a second request with the same key gets the first answer. That's an **idempotency key**.

The id from the first try may never be saved. That's fine: an unused id is a gap.

### Splitting tables by id {#split-by-id}

A big table is often split across databases by a remainder: an id divided by the number of databases. If that number is a power of two, the remainder is just the id's lowest bits, which are the counter, and the counter is mostly small.

At night, a node makes one id in most milliseconds, so the counter is zero and every id has the same low bits. Nearly every row lands on one database. Even at peak, counters stay in the low tens, so the higher remainders get little.

A store split by ranges of id has the opposite problem: every new row lands in the newest range. So hash the whole id first, and split by the hash.

### More than one region {#regions}

Give each region its own range of machine numbers, and its own claim store. Two regions then never share a number, even when they're cut off from each other, and each keeps making ids alone.

Order across regions is only as good as the clocks across regions, which sit further apart than in one. Rows from two regions in the same second may sort either way.

### Ids that web pages and customers see {#public-ids}

A web page reads numbers in JSON as floating-point numbers, which hold only {{js_bits}} exactly. Our ids pass that {{js_safe_days}} after the epoch. Past it, the page rounds an id to a nearby number, and sends back the wrong one.

{{figure: browser-round}}

So pages get ids as text, and send them back as text.

An id also shows things. Its time says when the row was made. The counter starts again every millisecond, so it shows little about how busy the shop is.

Still, links customers see carry a separate random token, made from a secure random source, one built so nobody can predict it. And knowing an id never grants access: a page still checks that the viewer may see the row.
