## The question {#question}

Our company sells a public API. A customer on the standard plan may call each route {{plan_limit}} a minute, and every answer says how many are left. The requests land on {{api_servers}}, behind one load balancer, the machine that spreads requests over them. Design the limiter that allows or refuses each request.

{{figure: question}}

Here's one problem to keep in mind. Juniper is a small company on the standard plan. Its requests spread over all our API servers, and each server counts Juniper on its own. In one minute Juniper sends {{split_admit}}, as {{fig:forty-counters}} shows.

{{figure: forty-counters@problem}}

Every server sees Juniper under its limit, so none refuses anything. Juniper gets far past its plan, and nobody notices. Where should its count live? Step 6 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Who is a limit for, a customer or an address? | A customer on a route, such as Juniper's calls to the reports route (a route is one kind of call our API offers). A standard plan allows {{plan_limit}} a minute on a route. Sign-in comes before we know the caller, so it's limited by address. |
| How much traffic, over how many servers? | {{peak_rps}} at the busiest hour, over {{api_servers}}. Our biggest customer, Orca, has its own contract, far above any plan. |
| How exact must a limit be? | Plans are sold as a number in any rolling minute: any minute-long span, whenever it starts, not just a clock minute. Every answer says what's left. Forgetting a request up to {{bucket_s}} before its minute is up is fine. Refusing an honest customer under its limit is not. |
| How much time may the check add? | Customers shouldn't notice. At most {{budget_ms}}, at the slowest. |
| How do limits change? | Our staff change them a few times a week. A change starts at a time we choose, on every server at once, and we can undo it. |

We're building four things:

- allow or refuse each request against its customer's limit on that route, in any rolling minute;
- limit callers with no API key (the secret an app sends to say who's calling) by their address;
- tell every caller its limit and what's left, and a refused caller when to try again;
- take a new limit at a stated time on every server, and roll it back.

It must also hold up: one limit per customer, however its requests spread over servers, and no honest customer refused because something of ours broke.

We're not building the check of who the caller is: another service checks each API key and hands us the customer and its plan. Nor billing, queued retries, bot detection, or floods big enough to fill the network, which are stopped before our load balancer. Limits shared across regions come back under Go deeper.

## Step 1: Count each clock minute {#fixed-window}

Start with one customer, one route and one server. The real plan allows {{plan_limit}}, too many to draw, so shrink it to 5 a minute.

Juniper sends ten requests, R1 to R10, as {{fig:ten-requests}} lists them:

- R1 at 10:00:12;
- R2 to R5 a second apart, from 10:00:56;
- R6 to R9 a second apart, from 10:01:00;
- R10 at 10:01:10.

{{figure: ten-requests@times}}

> Think first: What's the simplest way to refuse Juniper once it has used its minute?

The limiter is a small library inside the API server. It keeps a hash map: a table in memory that finds a value by its name. Each entry maps a customer, a route and a clock minute to a count.

The customer and route together are the count's key.

The limiter reads each plan's limit from a table at start. A request that fits adds one to its count. Past the limit, a request is refused and adds nothing, as step 4 explains.

When the clock reaches 10:01, a new count starts at zero. That's a **fixed window**: a count that starts again at each clock minute. A count that never resets wouldn't do. After five requests, Juniper would be refused for good.

Now run the ten through it. R1 to R5 fill the count for 10:00. R6 to R10 fill the count for 10:01, so every request gets in.

{{figure: ten-requests@fixed-window}}

It costs one small count per customer and route. But eight requests, R2 to R9, got in during the seven seconds around 10:01. A plan of five a minute should never allow that.

## Step 2: Refill at the limit's pace {#token-bucket}

R2 to R9 got in because the count reset at 10:01. Any design that starts again at a fixed moment has the same hole.

> Think first: How can we stop the burst at 10:01 without a count that resets?

Don't reset at all. Give Juniper a **token bucket**: a bucket of 5 tokens that refills at the limit's pace, one every 12 seconds. A request takes a whole token, or is refused. The limiter keeps two numbers per key, the tokens and when it last refilled, and on each request it first adds what the time since has earned.

{{fig:token-refill}} shows what each request finds. R1 takes one of five, and by R2, 44 seconds later, the bucket is full again. R2 to R5 come a second apart, and each second earns only a twelfth of a token. They leave about one and a quarter, and R6 takes the last whole one.

{{figure: token-refill}}

R7 to R9 find less than one, and are refused. By R10, at 10:01:10, a whole token has grown back, so it gets in.

The bucket's size is the burst it allows.

| Option | Verdict |
|---|---|
| A bucket of one token | Breaks: R3 is refused at 10:00:57, though Juniper has sent only two that minute |
| A bucket the size of the limit | Our pick: a burst up to the limit at once, then the limit's pace |

Even so, a bucket of five doesn't keep Juniper to five a minute. R1 to R6 all got in between 10:00:12 and 10:01:00, in under a minute: six, on a plan of five.

{{figure: ten-requests@token-bucket}}

A token bucket promises a pace with a burst, which many APIs sell. But our plans are a number in any rolling minute, with what's left in every answer, and a pace can't keep that promise.

## Step 3: Count the minute in buckets {#buckets}

Our promise is five in any rolling minute, and R1 to R6, all in under a minute, is one too many.

> Think first: Can we keep five in any minute with a fixed few numbers per key?

The exact way is a sliding log. Keep the time of every request allowed, and count the times in the last minute. It lets R1 to R5 through, and no more.

But it keeps one time per allowed request, and Orca's minute alone is {{log_bytes_big}}.

{{figure: log-memory}}

A sliding window counter keeps two counts: this clock minute's, and the last one's. The window is the minute a check looks back over, ending at the check. The last minute counts only for the share of it still inside.

At R7, a second past 10:01, almost all of the last minute is still inside, so the five before 10:01 count as a little under five. R6 added nothing, so R7 gets in a second after R6 was refused. The counter guessed the last minute was even, but R2 to R5 all came in its last four seconds.

Six buckets sit between the two. Split the minute into six buckets of {{bucket_s}}, with one count each. A request adds one to the newest bucket. The window is the newest bucket and the five before it.

{{figure: bucket-slide}}

{{fig:bucket-slide}} shows Juniper's buckets. R6 finds R1's bucket still in the window, five in all, and is refused. At 10:01:10, a new bucket starts and R1's whole bucket leaves, so R10 gets in.

That's two seconds before R1's minute is up. The log would have waited until 10:01:12. So a request is forgotten up to one bucket early, never more. This is a **bucketed sliding window**: the last minute kept as a few short buckets of counts, summed on every check.

The early forgetting can add up. At worst, a full limit comes just before a bucket ends, and another the moment it leaves. That's twice the limit in one rolling minute, the same worst as a token bucket's. But any span a bucket shorter than the minute holds at most the limit, and the question accepts that.

{{figure: ten-requests@buckets}}

{{fig:ways-to-count}} puts the five ways side by side.

{{figure: ways-to-count}}

| Option | Verdict |
|---|---|
| A sliding log | Works at a cost: exact, but a time per allowed request |
| A sliding window counter | Works at a cost: two numbers, but a burst at the end of a minute is undercounted |
| Six buckets | Our pick: six numbers, and at most the limit in any span a bucket shorter than the minute |

The price is six counts per key, and a sum of six per check. A request is forgotten up to {{bucket_s}} early, which the question allows.

Now R6 to R9 are refused, and Juniper has to be told.

## Step 4: Tell the caller when to come back {#refusal}

Every caller must know its limit and what's left. A refused caller must also know when to try again.

> Think first: R6 is refused. What exactly does Juniper get back?

A header is a named line at the top of an HTTP answer. Every answer carries three of them. RateLimit-Limit is the limit, RateLimit-Remaining is what's left in the window, and RateLimit-Reset says how long before there's room again.

A refusal has the status 429 Too Many Requests, the HTTP code for a caller over its limit. It carries a **Retry-After** header, which says how long to wait. Its body holds a fixed error code, rate_limited, that a client's code can test.

{{figure: refusal-screen}}

The limiter works out the retry time from its buckets. It walks them oldest first, and finds the moment enough have left to make room. For R6, R1's bucket is enough. It leaves at 10:01:10, so R6 is told to come back in ten seconds, which is when R10 gets in.

A refused request is not counted, as {{fig:refused-counted}} shows. If it were, R6 to R9 would fill the newest bucket, and R10 would find eight in the window. Room would appear only when that bucket leaves, so R10 would be refused too, and told to come back at 10:02:00. A client that keeps retrying would never get back in.

{{figure: refused-counted}}

Never answer a refusal with a 500, or by dropping the connection. The client can't tell a limit from a fault, so it retries at once.

A client that ignores Retry-After is refused again, cheaply.

Every limit so far needs a customer, but some routes are called before we know who's calling.

## Step 5: Limit callers with no API key {#by-address}

Sign-in and sign-up are called before we know who's calling, and attackers flood them.

> Think first: There's no customer on a sign-in request. What do we count?

Count the same buckets by address, so the address is the key. It must be the address our load balancer saw. The load balancer puts it in an **X-Forwarded-For** header that it sets itself, and drops any value the caller sent.

{{figure: trusted-address}}

Trusting the caller's own header breaks at once: an attacker sends a new address with every request. A tight limit per address breaks too. An office or a mobile network puts many people behind one address, so a whole office would be refused together. So address limits are generous, which costs a little fairness: a few honest people behind one busy address can still be refused together.

An attacker who changes address often also makes a new key with each one. So every key expires one window after its last request, and costs nothing after that.

All of this still lives on one server, and we have {{api_servers}}.

## Step 6: Share one count across every server {#shared-count}

Back to the problem we kept in mind. Each server sees only its share of Juniper's requests, so none refuses, and together they allow {{split_admit}} a minute.

> Think first: Juniper's requests are spread over every server. Where does its count live?

| Option | Verdict |
|---|---|
| Give each server a share of the limit | Breaks: it holds only while traffic spreads evenly, and servers come and go every day, so every share must change on every server at once |
| Send each customer to one server | Works at a cost: the load balancer must know customers, Orca loads one server, and adding a server moves customers and resets their counts |
| One shared count, checked on every request | Our pick |

Keep each customer's buckets in a shared store, such as Redis. It keeps its data in memory, not on disk, so a check takes well under a millisecond. For now, the store is one machine, a node.

The limiter stays a library in each API server, right after the API key check, so it adds no hop of its own.

{{figure: forty-counters@shared}}

On every request, the limiter asks the store to sum Juniper's buckets and add one, only if there's room.

The obvious way, read the count and write it plus one, has a race. {{fig:race}} shows two of Juniper's requests reaching two servers at the same moment. Each server reads four. Both allow, both write five, and Juniper gets six.

{{figure: race}}

So the check and the add must be an **atomic operation**: steps that run as one, so nothing else runs between them. The store runs this script in one step:

```text
check(key, limit):
  now = this node's clock
  drop the buckets that have left the window
  total = the sum of the six counts
  if total >= limit:
    refuse, with the time enough buckets leave, oldest first, to make room
  add one to the newest bucket
  allow, with limit - total - 1 left
```

The limiter sends the limit along with each check, so the store knows nothing about plans. The script reads the node's own clock, so one clock decides which bucket is newest. {{fig:check-script}} runs the script for R6.

{{figure: check-script}}

The price is one network call on every request: {{check_ms}} at the slowest, inside the {{budget_ms}} we're allowed.

But now every request of the whole API asks one store.

## Step 7: Split the store by key {#shard-store}

Every request of the API is now a check, and one store node serves about {{shard_ops}}, with room for spikes.

> Think first: One node serves about {{shard_ops}}. We have {{peak_rps}}. What now?

| Option | Verdict |
|---|---|
| A bigger store machine | Breaks: checks run out, not memory, and one node's checks a second barely grow with its size |
| Split each key's count over several nodes | Breaks: the sum and the add are no longer one step in one place |
| Split keys over nodes | Our pick |

Use enough nodes that the average one is well under what it can serve. Each key lives on exactly one node, so its check is still one step in one place.

{{figure: node-load@split}}

> Know first: a hash turns a name into a number that looks random, but is always the same for that name. **Consistent hashing** places nodes on a ring, at points their hashes pick. Hash a key onto the same ring and walk clockwise: the first node it meets holds it.

{{figure: hash-ring}}

Add a fourth node to three, and only the keys between the new node and the one before it move, about one in four. In practice each node takes many points on the ring, not one, so the keys spread evenly.

The plain way, the hash's remainder after dividing by the number of nodes, hash mod 3, would move three keys in every four. That matters here, because a key's counts don't follow it to a new node. A moved key starts its window again from zero, so most customers would reset at once.

The price is more machines to run, and the few keys that move start from zero. So add nodes one at a time, at a quiet hour.

Still, each key lives on one node, so all of Orca's checks land on one node.

## Step 8: Take permits in batches for busy keys {#batches}

Orca alone is {{big_share}} of one node, so that node runs near full while the others have room.

{{figure: node-load@orca}}

It fits, just. If Orca grows, or a second customer like it lands there, the node overflows.

> Think first: All of Orca's checks hit one node. How do we take most of them away without losing the count?

A permit is the right to let one request in. For a busy key, each server takes permits in batches, each a tenth of a second of that server's own Orca traffic.

The node adds the whole batch to the newest bucket in one step, as it would add one, and only while the sum has room, so the count stays exact. The server spends the permits from memory, and asks for the next batch when half are used, so no request waits.

Such a batch is a **lease**: permits a server takes from the shared count and spends from memory.

{{figure: batch-permits}}

Whatever Orca's rate, each server asks for a batch about once a tenth of a second. Over all the servers, Orca's key now costs about {{lease_calls}}.

A batch is capped at a quarter of a server's even share of the key's limit. Without the cap, a flood on a key with a small limit would hand all of it to the first two servers. Only keys whose batch would hold two permits or more get batches, so Juniper, at a few requests a minute, is still checked one request at a time.

{{figure: node-load@batches}}

| Option | Verdict |
|---|---|
| Add store nodes | Works at a cost: it thins out the other keys on Orca's node, but Orca's own checks still land on one node, and grow with Orca |
| Batches for every key | Works at a cost: Juniper's few requests leave permits stranded on server after server, counted against it |
| Count on each server, and send the counts to the store every tenth of a second | Breaks: as few calls, but between sends nobody knows the true count, so a key at its limit gets a tenth of a second more on every server |
| Batches only for keys busy on a server | Our pick |

Batches cost some exactness at the edges. Near the end of a full window, the last permits can sit on one server while another refuses, for a moment.

What's left is less exact too. A server spending a batch can't see the shared count, so it reports the permits it still holds, never more than the truth. For Orca, what's left is close, not exact.

Batches only help requests that get in. A refused key gets no permits, so each refusal is still a check.

## Step 9: Refuse a flood without asking the store {#flood}

That night, a bug in Juniper's sync script makes it loop. It sends {{flood_rps}}, all on Juniper's key.

> Think first: Every one of Juniper's requests is refused. Why is the store still in trouble?

Each refusal is still a check, and they all land on Juniper's node, which serves about {{shard_ops}} for every key it holds. Every other customer on that node slows down.

{{figure: node-load@flood}}

Batches don't help, since a key at its limit gets no permits.

But the store's refusal already says how long it lasts. So the limiter remembers it, and refuses Juniper from memory until the retry time, with no call. Each answer says nothing is left, and gives that retry time. That's a **negative cache**: a "no" remembered for a while, so the same question isn't asked again.

{{figure: remembered-refusal}}

Room can only appear when a bucket leaves, once every {{bucket_s}}. So each server checks again at most once a bucket. The flood now costs Juniper's node about {{flood_calls}}, however hard Juniper floods.

{{figure: node-load@remembered}}

| Option | Verdict |
|---|---|
| Check every request | Breaks: one key sends more checks than its node can serve, and every key on that node slows down |
| Count refused requests too | Breaks: still a check per request, and the client never gets back in |
| Remember each refusal until its retry time | Our pick |

Each server now keeps a small table of refused keys, capped so an attacker with many keys can't fill its memory. If room appears early, say when another server gives permits back, a remembered refusal lasts up to one bucket too long.

Every check that does reach the store still needs its node to answer. Later that night, Juniper's node stops.

## Step 10: Keep working when a counter node fails {#store-down}

Each node has a copy on another machine, which takes over in seconds. But the limiter has only {{budget_ms}} in all, so it can't wait.

> Think first: What does a server do with Juniper's next request?

{{figure: down-options}}

| Option | Verdict |
|---|---|
| Refuse when we can't check | Breaks: honest customers are refused for our outage |
| Allow everything | Works at a cost: no honest customer is refused, but Juniper's looping script gets all {{flood_rps}} through |
| Each server allows a share of the limit | Breaks: if all of Juniper's requests reach one server, over one connection it keeps open, Juniper is held to {{fallback_split}} a minute, for our fault |
| Each server allows the full limit | Our pick: no honest customer is refused, and a flood is held to every server's limit together |

A check waits at most {{timeout_ms}} for its node. On a timeout, the limiter counts that key in its own memory. It uses the same buckets, up to the full limit, on that server alone. Each answer says what's left of that server's own count.

Not refusing when the shared check can't run is called **fail open**. Ours has a guard: each server still holds the key to the full limit.

{{figure: failover}}

After about three timeouts in a row, the limiter stops calling the node for a moment, so later checks don't each wait out the timeout. That's a circuit breaker. It tries again now and then, and goes back to the shared count once the node's copy has taken over.

The price is some exactness while a node is down. Its customers can get up to every server's full limit, but only that node's keys are touched, and only until its copy takes over.

The local counts aren't added to the shared count when it comes back, so a customer can use its limit locally, and then again on the shared count, once.

So far, limits never change. Our staff need to change them.

## Step 11: Change a limit everywhere at once {#change-limits}

Next week, our staff raise Juniper's limit. It must start at noon on every server, and we must be able to undo it.

> Think first: How does Juniper's new limit start at noon on every server, and how do we undo it?

A limit is never edited in place. Each change is a new version: a saved copy of the limit, never changed after, with a start time. A policy service, a small service of ours, keeps every version and pushes each new one to every limiter ahead of its start.

At noon they all switch together. Their clocks agree to within a few milliseconds, and that's the only gap.

{{figure: publish-timeline}}

Undoing a change is one more version, with the old limit, starting now.

The store doesn't keep limits. Each check carries one, so a change needs no change to the counts.

At the switch, each limiter gives back the permits it hasn't spent. Then it drops its batches and its remembered refusals, since both were worked out under the old limit.

The wrong way is to edit the limit and let servers reload it every minute. They'd switch at different moments, and nobody could say when the change began.

There's a small gap at the edges. A server that missed the push sends the old limit until it next asks, a few seconds later. The counts are shared, so at most the difference between the two limits gets through.

## The final design {#final}

{{figure: map}}

Two flows run through it. The first is one request, checked.

{{figure: flow-check}}

1. Juniper's request reaches the load balancer, which sets the address it saw and passes it to an API server.
2. The API key check hands the limiter the customer and its plan.
3. The limiter looks up Juniper's limit on the reports route, from the version it holds.
4. If Juniper is in the table of refused keys, the server answers 429 from memory.
5. If Juniper's key is busy on this server, the limiter spends a permit from its batch.
6. Otherwise it asks the node that holds Juniper's key, which sums the buckets and adds one only if there's room.
7. The server answers with the limit, what's left, and when the window frees up. A refusal carries Retry-After.

The second is a limit changing.

{{figure: flow-change}}

1. Staff publish Juniper's new limit with a start time of noon.
2. The policy service saves it as a new version and pushes it to every limiter.
3. Each limiter says it has it. One that missed it gets it when it next asks.
4. At noon every limiter switches, gives back unspent permits, and drops its refused keys and batches.
5. The next checks carry the new limit to the store. The counts stay as they are.

Here's what's kept where.

{{figure: stores}}

## In the interview {#interview}

Spend your time on the two hard parts: counting a minute, and sharing one count across servers. Here's one way to spend 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: who a limit is for, how exact, how fast, how limits change |
| 12 | Steps 1 to 3: ten requests through each way of counting |
| 5 | Steps 4 and 5: what a refused caller hears, and callers with no API key |
| 13 | Steps 6 to 8: one shared count, split by key, and batches for busy keys |
| 10 | Steps 9 to 11: a flood, a node that fails, and a limit that changes |

Draw the ten requests early, and run each way of counting on them. Do a sum when it decides something, such as the servers that multiply a limit, or Orca's share of its node.

Expect a push on one of these. Go deeper answers each.

- Where exactly does the check run?
- A customer wants a steady rate with a burst. What changes?
- Sign-in allows five tries a minute for each account name. Are your buckets still fine?
- A thousand clients are told to come back at the same second. Then what?
- A node's copy takes over. What counts has it lost?
- What would you watch and alert on?
- Juniper calls two regions. Whose limit is it?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one count on one server, and let each case and number break it. Each fix lives on the final map.

1. A count per clock minute let eight through in seven seconds around 10:01.
2. A token bucket keeps a pace, not a number per minute.
3. Six buckets forget a request at most one bucket early, in six counts.
4. Every answer says what's left, and a refusal says when to come back.
5. Callers with no API key are limited by the address the load balancer saw.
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

In the load balancer, or a gateway, a proxy in front of the API servers, it adds no hop. But a load balancer sees addresses, not customers, unless it also checks API keys. That moves the key check out of our servers, and the gateway becomes one more fleet to size for {{peak_rps}}.

A limiter service of its own is one place to change and to watch. But every request makes an extra round trip, and the service must also be sized for the whole API.

A library runs right after the API key check, which knows the customer, and adds no hop beyond the store's. The cost is that a change to the limiter ships with the API servers. We picked the library.

### Token and leaky buckets {#pace-limits}

Some plans are sold as a steady rate with a burst allowance: ten a second, bursts up to fifty. That's a token bucket, sized by the burst. Too small, and an honest client that sends a page's calls at once is refused. Too large, and a client can send a minute's worth in one go.

It fits in the same shared store. Keep the tokens and the time of the last refill per key, and refill and take in one script, as the six buckets do.

A **leaky bucket** is different. It's a queue that lets requests out at a steady pace, even when they come in fast. It delays a burst instead of refusing it, so it suits calls we send to a fragile system, such as a partner's API, more than callers we answer.

### Limits on top of limits {#stacked-limits}

A plan often has more than one limit. A per-second limit stops a burst inside the minute, and an account limit caps all of a company's keys together. A costly route can take more permits: ten for a report, one for a lookup.

Each limit is its own key with its own buckets, and a request must fit them all. Check them in one script on the store, in one round trip, so a request refused by the second limit doesn't use up the first.

Place each key on the ring by the customer's id alone, not the whole key. Then all of a customer's keys share one node, and one script can check them.

### Sign-in and addresses {#sign-in-limits}

Sign-in needs two limits. Per address, it stays generous, as step 5 says, so an office can sign in. Per account name, it's small: say five tries a minute, so no one can guess one account's password.

Buckets of {{bucket_s}} are too coarse for five a minute, since forgetting a try up to a bucket early is a big share of five. For small limits, use smaller buckets, or keep the times of the requests. Five times cost almost nothing.

IPv6 is the newer, longer kind of address. A provider usually gives one home a whole block of them, so limiting a single address lets one attacker use millions. Limit the block, the first half of the address, instead.

### Clients that retry {#retries}

Say a thousand clients are refused in the same second. All are told to come back at the same moment, and all do. Most are refused again, and the pattern repeats.

So the limiter adds **jitter** to Retry-After: a random extra wait, up to a fifth more, so returns spread out. It must come from our side, since most callers don't use our client libraries. The steps leave it out to keep the times plain. Our libraries also wait longer after each repeated refusal.

A client that ignores Retry-After is refused from memory, as in step 9, so it costs us little. If it keeps going for long, support should hear about it.

### Nodes, copies and permits {#failures}

Buckets follow the store node's own clock, never the API servers' clocks. Servers' clocks drift apart, and one store clock gives one answer to "which bucket is newest".

A copy that takes over reads its own clock instead. Each bucket is stored with the time it began, and store clocks agree to within milliseconds, so the buckets still line up.

A node's copy is a little behind the node. When it takes over, it may have missed the last few checks, so a customer can get a few extra requests through. The question allows that.

A node that restarts with no copy loses its counts, and its customers start from zero for at most one window, as a moved key does.

A server gives back the permits it didn't use when its bucket ends, as {{fig:give-back}} shows. One that dies first can't, so its permits stay counted until their bucket leaves the window.

{{figure: give-back}}

Some routes, such as sending money, should refuse rather than let extra calls through when we can't check. Their policy marks them strict. They answer "unavailable" while a node is down, never a 429, so the client knows the fault is ours.

### What to watch and alert on {#watching}

Watch refusals by route and by customer, so support can explain any one. Watch how slow the check gets at its slowest, against the {{budget_ms}} budget, and watch timeouts and how often servers count alone. A rise means a node is in trouble.

List the keys near their limit, since those customers may be about to call us.

Before a lower limit starts, run it as a dry run: count what it would refuse, and refuse nothing. Then show staff which customers it would hit.

### Limits across regions {#regions}

Juniper may call two regions. Sharing one count between them would put an ocean in every check.

So give each region a share of the limit, as {{fig:regions}} shows. The regions swap their counts every few seconds, and move the shares toward where Juniper's traffic is. Between swaps, a region can't see the other's requests, so a customer can get a little past its limit for a moment.

{{figure: regions}}
