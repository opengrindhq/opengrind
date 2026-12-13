## The question {#question}

Our company sells a public API. A customer on the standard plan may call each route {{plan_limit}} a minute, and every answer says how many are left. The requests land on {{api_servers}}, behind one load balancer. Design the limiter that allows or refuses each request.

{{figure: question}}

Here's a puzzle to keep in mind. Juniper is a small company on the standard plan. Its requests are spread over all our API servers, and each server counts Juniper on its own. Juniper sends {{split_admit}} in one minute, as {{fig:forty-counters}} shows.

{{figure: forty-counters@puzzle}}

Every server sees Juniper at its limit, and none refuses anything. So Juniper gets far past its plan, and nobody notices. Where should Juniper's count live? Step 6 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Who is a limit for, a customer or an address? | A customer on a route, such as Juniper's calls to the reports route. A standard plan allows {{plan_limit}} a minute on a route. Sign-in is called before we know who's calling, so it's limited by address. |
| How much traffic, over how many servers? | {{peak_rps}} at the busiest hour, over {{api_servers}}. Our biggest customer, Orca, has its own contract, far above any plan. |
| How exact must a limit be? | Plans are sold as a number in any rolling minute, and every answer says what's left. Forgetting a request a few seconds before its minute is up is fine. Refusing an honest customer under its limit is not. |
| How much time may the check add? | Customers shouldn't notice. At most {{budget_ms}}, at the slowest. |
| How do limits change? | Our staff change them a few times a week. A change starts at a time we choose, on every server at once, and we can undo it. |

So we're building four things:

- allow or refuse each request against its customer's limit on that route, in any rolling minute;
- limit callers with no key by their address;
- tell every caller its limit and what's left, and tell a refused caller when to try again;
- take a new limit at a stated time on every server, and roll it back.

And it must hold up. One limit, however a customer's requests are spread over servers. An honest customer is never refused because something of ours broke.

We're not building the check of who the caller is: another service checks API keys and hands us the customer and its plan. Nor billing, queueing refused work for later, bot detection, or floods big enough to fill the network. Those are stopped before our load balancer. Limits shared across regions come back under Go deeper.

## Step 1: Count each clock minute {#fixed-window}

Start with one customer, one route and one server. The real plan allows {{plan_limit}}, too many to draw one at a time. So shrink it to 5 a minute.

Juniper sends ten requests, R1 to R10, as {{fig:ten-requests}} lists them:

- R1 at 10:00:12;
- R2 to R5 a second apart, from 10:00:56;
- R6 to R9 a second apart, from 10:01:00;
- R10 at 10:01:10.

{{figure: ten-requests@times}}

> Think first: What's the simplest way to refuse Juniper once it has used its minute?

The limiter is a small library inside the API server. It keeps a hash map from customer, route and clock minute to a count. It knows each plan's limit from a table it reads at start. Each request adds one to its count, and past the limit, the request is refused.

When the clock reaches 10:01, a new count starts at zero. That's a **fixed window**: a count that starts again at each clock minute. One count per customer that never resets wouldn't do. After five requests, Juniper would be refused for good.

Now run the ten through it. R1 to R5 fill the count for 10:00. Then R6 to R10 fill the count for 10:01, so every request gets in.

{{figure: ten-requests@fixed-window}}

It costs one small count per customer and route. It's as cheap as counting gets.

But look at R2 to R9. Eight requests got in, in the seven seconds around 10:01. A plan of five a minute should never allow that.

## Step 2: Refill at the limit's pace {#token-bucket}

R2 to R9 all got in because the count reset at 10:01. Any design that starts again at a fixed moment has the same hole.

> Think first: How can we stop the burst at 10:01 without a count that resets?

Don't reset at all. Give Juniper a **token bucket**: a bucket of 5 tokens that refills at the limit's pace, one every 12 seconds.

A request takes a whole token, or is refused. The limiter keeps two numbers per key: the tokens, and when it last refilled. On each request, it adds what the time since has earned.

{{fig:token-refill}} shows what each request finds. R1 takes one of five, and by R2, 44 seconds later, the bucket is full again. R2 to R5 come a second apart, and each second earns only a twelfth of a token, so they leave about one and a quarter. R6 takes the last whole one.

{{figure: token-refill}}

R7 to R9 find less than one, and are refused. By R10, at 10:01:10, a whole token has grown back, so it gets in.

How big should the bucket be?

| Option | Verdict |
|---|---|
| A bucket of one token | Breaks: R3 is refused at 10:00:57, though Juniper has sent only two that minute |
| A bucket the size of the limit | Our pick: a burst up to the limit at once, then the limit's pace |

The wrong answer people give is that a bucket of five keeps Juniper under five a minute. It doesn't. R1 to R6 all got in during the minute ending at 10:01:00: six, on a plan of five.

{{figure: ten-requests@token-bucket}}

That's what a token bucket promises: a pace, with a burst. Many APIs sell exactly that. But our plans are sold as a number in any rolling minute, and every answer will say what's left of it. A pace can't keep that promise.

## Step 3: Count the minute in buckets {#buckets}

The promise is five in any rolling minute. R1 to R6 in the minute ending at 10:01:00 is one too many.

> Think first: Can we keep five in any minute with a fixed few numbers per key?

The exact way is a sliding log. Keep the time of every request allowed, and count the times in the last minute. It lets R1 to R5 through, and no more.

But it keeps one time per allowed request. Orca's minute alone is {{log_bytes_big}}, against six small counts.

{{figure: log-memory}}

A sliding window counter keeps two counts: this clock minute's, and the last one's. It weights the last one by how much of that minute is still in the window.

At R7, a second past 10:01, almost all of the last minute is still in the window. So the five before 10:01 count as a little under five, and R7 gets in. That's a second after R6 was refused. The counter guessed the last minute was even, but R2 to R5 all came in its last four seconds.

Our pick sits between them. Split the minute into six buckets of {{bucket_s}}, with one count each. A request adds one to the newest bucket. The window is the newest bucket and the five before it.

{{figure: bucket-slide}}

{{fig:bucket-slide}} shows Juniper's buckets. R6 finds R1's bucket still in the window, five in all, and is refused. At 10:01:10, a new bucket starts and R1's whole bucket leaves, so R10 gets in.

That's two seconds before R1's minute is up. The log would have waited until 10:01:12. So a request is forgotten up to one bucket early, never more. This is a **bucketed sliding window**: the last minute kept as a few short buckets of counts, summed on every check.

{{figure: ten-requests@buckets}}

{{fig:ways-to-count}} puts the five ways side by side.

{{figure: ways-to-count}}

| Option | Verdict |
|---|---|
| A sliding log | Works at a cost: exact, but a time per allowed request |
| A sliding window counter | Works at a cost: two numbers, but a burst at the end of a minute is undercounted |
| Six buckets | Our pick: six numbers, and never more than the limit in any span a bucket shorter than the minute |

It costs six counts per key, and a sum of six per check. A request can be forgotten up to {{bucket_s}} before its minute is up, which the question allows.

R6 to R9 are refused. What do they hear back?

## Step 4: Tell the caller when to come back {#refusal}

Every caller must know its limit and what's left. A refused caller must know when to try again.

> Think first: R6 is refused. What exactly does Juniper get back?

Every answer carries three headers. RateLimit-Limit is the limit, RateLimit-Remaining is what's left in the window, and RateLimit-Reset is when the oldest counted requests leave. A refusal is a 429 Too Many Requests. It carries a **Retry-After** header, which says how long to wait, and a fixed code in its body that a client can test.

{{figure: refusal-screen}}

The limiter works out the retry time from its buckets. R6 is told to come back in ten seconds, at 10:01:10, the moment R1's bucket leaves. That's when R10 gets in.

And a refused request is not counted, as {{fig:refused-counted}} shows.

If it were, R6 to R9 would fill the newest bucket. R10 would be refused too, and told to come back at 10:02:00. A client that keeps retrying would never get back in.

{{figure: refused-counted}}

Never answer a refusal with a 500, or by dropping the connection. The client can't tell a limit from a fault, so it retries at once.

It costs three headers on every answer. A client that ignores Retry-After is refused again, cheaply.

Every limit so far needs a customer. But some routes are called before we know who's calling.

## Step 5: Limit callers who have no key {#by-address}

Sign-in and sign-up are called before we know who's calling. They're also what attackers flood.

> Think first: There's no customer on a sign-in request. What do we count?

Key the same buckets by address. The address must be the one our load balancer saw. The load balancer puts it in an **X-Forwarded-For** header that it sets itself, and drops any value the caller sent.

{{figure: trusted-address}}

Trusting the caller's own header breaks at once: an attacker sends a new address with every request. A tight limit per address breaks too. An office, or a mobile network, puts many people behind one address, so a whole office would be refused together. So address limits are generous.

It costs a little fairness. A few honest people behind one busy address can still be refused together.

So far, all of this lives on one server. We have {{api_servers}}.

## Step 6: Share one count across every server {#shared-count}

Here's the puzzle from the start. Each server counts Juniper alone, sees only its share, and never refuses. Together they allow {{split_admit}} a minute.

> Think first: Juniper's requests are spread over every server. Where does its count live?

| Option | Verdict |
|---|---|
| Give each server a share of the limit | Breaks: it works while Juniper's traffic spreads evenly, but our servers come and go every day, and every share would have to change with them, on every server at once |
| Send each customer to one server | Works at a cost: the load balancer must know customers, Orca loads one server, and adding a server moves customers and resets their counts |
| One shared count, checked on every request | Our pick |

Keep each customer's buckets in a shared in-memory store, such as Redis. The limiter stays a library inside each API server. It runs right after the key check, which already knows the customer, so it adds no hop of its own.

{{figure: forty-counters@shared}}

On every request, the limiter asks the store to sum Juniper's buckets and add one, only if there's room. The obvious way, read the count and then write it plus one, has a race. {{fig:race}} shows two servers that each read four. Both allow, both write five, and Juniper gets six.

{{figure: race}}

So the check and the add must be an **atomic operation**: steps that run as one, so nothing else runs between them. The store runs a small script in one step:

```text
check(key, limit, now):
  drop the buckets that have left the window
  total = the sum of the six counts
  if total >= limit: refuse, with the time the oldest bucket leaves
  add one to the newest bucket
  allow, with limit - total - 1 left
```

The limiter sends the limit along with each check, so the store knows nothing about plans. {{fig:check-script}} runs the script for R6.

{{figure: check-script}}

It costs one network call on every request: {{check_ms}} at the slowest, inside the {{budget_ms}} we're allowed.

But now every request of the whole API asks one store.

## Step 7: Split the store by key {#shard-store}

Every request of the API is now a check. One store node serves about {{shard_ops}}, with room for spikes.

> Think first: One node serves about {{shard_ops}}. We have {{peak_rps}}. What now?

| Option | Verdict |
|---|---|
| A bigger store machine | Breaks: checks run out, not memory, and one node's checks a second barely grow with its size |
| Split each key's count over several nodes | Breaks: the sum and the add are no longer one step in one place |
| Split keys over nodes | Our pick |

Split the keys over several store nodes. Use enough of them that the average node is well under what it can serve. Each key lives on exactly one node, so its check is still one step in one place. Checks size the store, not memory: a key's six counts are tiny.

{{figure: node-load@split}}

> Know first: **consistent hashing** places nodes on a ring, at points their hashes pick. Hash a key onto the same ring and walk clockwise: the first node it meets holds it. Add a fourth node to three, and only the keys between the new node and the one before it move, about one in four. With hash mod 3, three keys in every four would move.

{{figure: hash-ring}}

That matters here, because a key that moves to a new node starts its window again from zero. Placing keys by hash mod the number of nodes would reset most customers at once.

It costs more machines to run, and the few keys that move start from zero. So add nodes one at a time, at a quiet hour.

Each key lives on one node, though. So all of Orca's checks land on one node.

## Step 8: Take permits in batches for busy keys {#batches}

Orca alone is {{big_share}} of one node. So its node runs near full, while the others have room.

{{figure: node-load@orca}}

It fits, just. But if Orca grows, or a second customer like it lands on that node, the node overflows.

> Think first: All of Orca's checks hit one node. How do we take most of them away without losing the count?

For a busy key, each server takes permits in batches. A batch is a tenth of a second of that server's own Orca traffic. The node adds the whole batch to the newest bucket in one step, as it would add one. The server spends the permits from memory, and asks for the next batch when half are used, so no request waits.

Such a batch is a **lease**: permits a server takes from the shared count and spends from memory. The node hands out permits only while the sum has room, so the count stays exact.

{{figure: batch-permits}}

Orca's key now costs about {{lease_calls}}, whatever its rate. Only keys that a server sees more often than once a tenth of a second get batches. Juniper is still checked one request at a time.

{{figure: node-load@batches}}

| Option | Verdict |
|---|---|
| Add store nodes | Works at a cost: it thins out the other keys on Orca's node, but Orca's own checks still land on one node, and grow with Orca |
| Batches for every key | Works at a cost: Juniper's few requests leave permits stranded on server after server, counted against it |
| Batches only for keys busy on a server | Our pick |

It costs some exactness at the edges. Near the end of a full window, the last permits can sit on one server while another refuses, for a moment. And a server that dies holding permits leaves them counted until their bucket leaves.

Batches only help requests that get in. A refused key gets no permits, so each refusal is still a check.

## Step 9: Refuse a flood without asking the store {#flood}

That night, a bug in Juniper's sync script makes it loop. It sends {{flood_rps}}, all on Juniper's key.

> Think first: Every one of Juniper's requests is refused. Why is the store still in trouble?

Each request is refused, but each refusal is still a check. They all land on Juniper's node, which serves about {{shard_ops}} for every key it holds. Every other customer on that node slows down.

{{figure: node-load@flood}}

Batches don't help. A key at its limit gets no permits, so each request is still a check.

But the store's refusal already says how long it lasts. So the limiter remembers it, and refuses Juniper from memory until the retry time, with no call. That's a **negative cache**: a "no" remembered for a while, so the same question isn't asked again.

{{figure: remembered-refusal}}

Room can only appear when a bucket leaves, once every {{bucket_s}}. So each server checks again at most once a bucket. The flood now costs Juniper's node about {{flood_calls}}, however hard Juniper floods.

{{figure: node-load@remembered}}

| Option | Verdict |
|---|---|
| Check every request | Breaks: one key sends more checks than its node can serve, and every key on that node slows down |
| Count refused requests too | Breaks: still a check per request, and the client never gets back in |
| Remember each refusal until its retry time | Our pick |

It costs a small table of refused keys on each server. And if room appears early, say when another server gives permits back, a remembered refusal lasts up to one bucket too long.

Every check that does reach the store still needs its node to answer. Later that night, Juniper's node stops.

## Step 10: Keep working when a counter node fails {#store-down}

Juniper's node stops answering. Each node has a copy on another machine, which takes over in seconds. But the limiter has only {{budget_ms}} in all, so it can't wait.

> Think first: Juniper's node stops answering. What does a server do with Juniper's next request?

{{figure: down-options}}

| Option | Verdict |
|---|---|
| Refuse when we can't check | Breaks: honest customers are refused for our outage |
| Allow everything | Works at a cost: no honest customer is refused, but Juniper's looping script gets all {{flood_rps}} through |
| Each server allows a share of the limit | Breaks: Juniper on one long-lived connection is held to {{fallback_split}} a minute, for our fault |
| Each server allows the full limit | Our pick: no honest customer is refused, and a flood is held to every server's limit together |

When a check times out, the limiter counts that key in its own memory. It uses the same buckets, up to the full limit, on that server alone. Letting requests through when the check itself can't run is called **fail open**.

{{figure: failover}}

After a few timeouts in a row, the limiter stops calling the node for a moment. That's a circuit breaker. It tries again now and then, until the node's copy has taken over. Then it goes back to the shared count.

It costs some exactness while a node is down. Its customers can get up to every server's full limit. Only that node's keys are touched, and only until its copy takes over.

Limits so far never change. Our staff need to change them.

## Step 11: Change a limit everywhere at once {#change-limits}

Next week, our staff raise Juniper's limit. It must start at noon on every server, and we must be able to undo it.

> Think first: How does Juniper's new limit start at noon on every server, and how do we undo it?

A limit is never edited in place. Each change is a new version with a start time. A policy service keeps every version, and pushes each new one to every limiter ahead of its start. So at noon, they all switch together.

{{figure: publish-timeline}}

Undoing a change is one more version, with the old limit, starting now.

The limit travels with each check, so the shared counts stay as they are. At the switch, each limiter drops its remembered refusals and its batches, since both were worked out under the old limit. A limiter that missed the push gets the version when it next asks.

The wrong way is to edit the limit, and let servers reload it every minute. They'd switch at different moments in that minute, and nobody could say when the change began.

It costs a little at the edges. A server that missed the push sends the old limit until it asks, for a few seconds. The counts are shared, so at most the difference between the two limits gets through.

That's the final design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is one request, checked.

{{figure: flow-check}}

1. Juniper's request reaches the load balancer, which sets the address it saw and passes it to an API server.
2. The API key check hands the limiter the customer, Juniper, and its plan.
3. The limiter looks up the limit for Juniper on the reports route, from the version it holds.
4. If Juniper is in its table of refused keys, the server answers 429 from memory.
5. If Juniper's key is busy on this server, the limiter spends a permit from its batch.
6. Otherwise it asks the node that holds Juniper's key, which sums the buckets and adds one only if there's room.
7. The server answers with the limit, what's left, and when the window frees up. A refusal carries Retry-After.

The second is a limit changing.

{{figure: flow-change}}

1. Staff publish Juniper's new limit with a start time of noon.
2. The policy service saves it as a new version and pushes it to every limiter.
3. Each limiter says it has it. One that missed it gets it when it next asks.
4. At noon every limiter switches, and drops its refused keys and batches.
5. The next checks carry the new limit to the store. The counts stay as they are.

Here's what's kept where.

{{figure: stores}}

## In the interview {#interview}

Spend your time on the two hard parts: how to count a minute, and how many servers share one count. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: who a limit is for, how exact, how fast, how limits change |
| 12 | Steps 1 to 3: ten requests through each way of counting |
| 5 | Steps 4 and 5: what a refused caller hears, and callers with no key |
| 13 | Steps 6 to 8: one shared count, split by key, and batches for busy keys |
| 10 | Steps 9 to 11: a flood, a node that fails, and a limit that changes |

Draw the ten requests early. Running each way of counting on the same small case beats naming them from memory. Do the sums when they decide something: the servers that multiply a limit, one node against the whole API, and Orca's share of its node.

Expect a push on one of these. Each is answered under Go deeper.

- Where exactly does the check run?
- A customer wants a steady rate with a burst. What changes?
- Sign-in allows five tries a minute. Are your buckets still fine?
- A thousand clients are all told to come back at the same second. Then what?
- A node's copy takes over. What counts has it lost?
- What would you watch and alert on?
- Juniper calls two regions. Whose limit is it?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one count on one server, and let each case and each number break it. Each fix lives somewhere on the final map.

1. A count per clock minute let twice the limit through around 10:01.
2. A token bucket keeps a pace, not a number per minute.
3. Six buckets keep the minute to within one bucket, in six counts.
4. Every answer says what's left, and a refusal says when to come back.
5. Callers with no key are limited by the address the load balancer saw.
6. Many servers share one count, checked and added in one step.
7. The store is split by key, on a ring.
8. Busy keys take permits in batches.
9. A refusal is remembered until its retry time.
10. A server counts alone while a node fails over.
11. Limits change by version, at a stated time.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Where the check runs {#where-it-runs}

The check could run in three places, as {{fig:placement}} shows.

{{figure: placement}}

In the load balancer or a gateway, it adds no hop. But a load balancer sees addresses, not customers, unless it also checks API keys. That moves the key check out of our servers, and the gateway becomes one more fleet to size for {{peak_rps}}.

In a limiter service of its own, the check is one place to change and to watch. But every request makes an extra round trip, and that service must also be sized for the whole API.

As a library in each API server, it runs right after the key check, which knows the customer. It adds no hop beyond the store's. The cost is that every server holds the limiter's code, so a change to it ships with the API servers. We picked the library.

### Token and leaky buckets {#pace-limits}

Some plans are sold as a steady rate with a burst allowance: ten a second, bursts up to fifty. That's a token bucket, sized by the burst. If the burst is too small, an honest client that sends a page's calls at once is refused. If it's too large, a client can send a minute's worth in one go.

A token bucket fits in the same shared store. Keep the tokens and the time of the last refill per key, and refill and take in one script, as the six buckets do.

A **leaky bucket** is different. It's a queue that lets requests out at a steady pace, even when they come in fast. It doesn't refuse a burst, it delays it. It suits work we send to a fragile system, such as calls to a partner's API, more than callers we answer.

### Limits on top of limits {#stacked-limits}

A plan often has more than one limit. A per-second limit stops a burst inside the minute. An account limit caps all of a company's keys together. Some routes cost more than others, so a report might take ten permits and a lookup one.

Each limit is its own key with its own buckets. A request must fit them all. Check them in one script on the store, in one round trip, so a request refused by the second limit doesn't use up the first.

Keys of one request can live on different nodes. Put the customer's id in braces in each key, a hash tag, so the store places them all on one node.

### Sign-in and addresses {#sign-in-limits}

Buckets of {{bucket_s}} are too coarse for a sign-in route that allows five tries a minute. Forgetting a try up to a bucket early is a big share of five. For small limits, use smaller buckets, or keep the request times. Five of them cost almost nothing.

An IPv6 provider usually gives one home a whole block of addresses. Limiting a single address lets one attacker use millions. So limit the block, the first half of the address, not the address itself.

### Clients that retry {#retries}

Say a thousand clients are refused in the same second. All are told to come back at the same moment, and all do. Most are refused again, and the pattern repeats.

So our client libraries add **jitter**: a small random wait on top of Retry-After, so returns spread out. After repeated refusals, they also back off, waiting longer each time.

A client that ignores Retry-After is refused from memory, as in step 9, so it costs us little. If it keeps going for long, support should hear about it.

### Nodes, copies and permits {#failures}

Buckets follow the node's own clock, never the API servers' clocks. Servers' clocks drift apart, and one store clock means one answer to "which bucket is newest".

A node's copy is a little behind the node. When it takes over, it may not have heard of the last few checks, so a customer can get a few extra requests through. That's within what the question allows.

A server that holds permits gives back what it didn't use when its bucket ends, as {{fig:give-back}} shows. A server that dies first can't. Its permits stay counted until their bucket leaves the window.

{{figure: give-back}}

Some routes, such as sending money, should refuse rather than let extra calls through when we can't check. Their policy marks them strict. They answer "unavailable" while a node is down, never a 429, so the client knows the fault is ours.

### What to watch and alert on {#watching}

Watch refusals by route and by customer, so support can explain any one of them. Watch how slow the check is at its slowest, against the {{budget_ms}} budget. Watch timeouts, and how often servers count alone. A rise means a node is in trouble.

List the keys near their limit. Those customers may be about to call us.

Before a lower limit starts, run it as a dry run. Count what it would refuse, and refuse nothing. Then show staff which customers it would hit.

### Limits across regions {#regions}

Juniper may call two regions. Sharing one count between them would put an ocean in every check.

So give each region a share of the limit, as {{fig:regions}} shows. The regions swap their counts every few seconds, and move the shares toward where Juniper's traffic is. Between swaps, a region can't see the other's requests, so a customer can get a little past its limit for a moment.

{{figure: regions}}
