## The question {#question}

Marlow, an online shop, opens its spring sale at 8 pm. Its servers build each product page from a backend database. A cache in front of the backend keeps popular values in memory, so most reads never reach it.

{{figure: question}}

Design that caching layer. When a popular entry runs out, or is pushed out to make room, thousands of requests miss it at once. They must not all reach the backend. And when the backend is slow or failing, the requests waiting on it must not pile up.

We'll follow the Wren lamp, the sale's best seller, all the way. Server A and Server B are two of the servers that call the cache.

Here's one problem to keep in mind. One request loads the lamp page, and the rest wait for its answer. What should they do when a backend read takes {{slow_s}}? We answer it once the backend gets slow.

## What we're building {#scope}

Ask before you design. These answers shape every step.

| You ask | They say |
|---|---|
| How many reads, and how many does the cache answer? | About {{peak_reads}} at peak, from {{app_servers}}. The cache answers {{hit_rate}} of them. |
| What does a backend read cost, and how much can it take? | About {{backend_ms}} when it's healthy, and about {{slow_s}} when it's ill. It serves {{backend_qps}} at most, split over {{backend_shards}}. |
| How uneven are the reads? | Very. During the sale the lamp page takes {{key_reads}} on its own, and about {{hot_keys}} are far above the rest. |
| How old may a value be? | Product pages should be refreshed about every {{fresh_s}}, and {{stale_s}} older is fine. Stock counts must never be served old once a write is confirmed. |
| How long will a caller wait? | Each read has a deadline of {{deadline_ms}}. After that, the caller has given up. |
| What can I change, and how do I hear about writes? | You own the cache fleet and a client library in every server. The backend stays as it is. It publishes each committed write, with its key and version. |
| Does the backend fail, and can the cache lose everything? | The backend can be down for minutes. The cache can come back empty after a restart, at peak. |

So two kinds of data share the cache. Loose kinds, like a product page, may be a little old. Strict kinds, like a stock count, may not be once a write is confirmed.

We'll follow one key of each kind: the lamp page, and the lamp's stock count, the number of lamps left. The page shows the count, so the count is read as often as the page.

Thousands of misses of one key reaching the backend at once is a **cache stampede**, also called a thundering herd. It happens to a **hot key**: one key read far more often than the rest, like the lamp page.

We're building the layer that stops it. It must:

- turn many misses of one key into one backend read, across the whole fleet;
- keep hot entries fresh without making callers wait for the refresh;
- stop one hot key from swamping the cache node that holds it;
- bound how long, and how many, requests wait when the backend is slow or failing.

It does well if every read is answered, refused or told "not found" within its deadline. No product page is older than {{served_age}}, and no stock count is served old after a confirmed write. A slow backend may cost old values or fast refusals, but never failures for keys with a value we may serve.

We're not building how values are made, or the backend's own scaling. Placing keys on cache nodes is the cache fleet's job.

## The numbers that matter {#numbers}

Two numbers decide most of what follows.

The cache answers {{hit_rate}}, so the backend takes {{misses_normal}}.

That's {{backend_use}} of what the backend serves. It has room for the misses, but not for a burst on top of them.

The backend keeps each value as a row, one record. The rows are split over shards: a shard is a slice of the rows, on its own machine. A shard runs {{shard_inflight}} at once, and every burst on one key meets that number, not the whole backend's.

## Step 1: Answer most reads from a cache {#plain-cache}

Start with the simplest thing that works, and see where it breaks.

> Think first: Marlow makes {{peak_reads}} at peak, and the backend serves {{backend_qps}}. What's the simplest thing that works?

The backend can't take every read. So put a cache beside it: a fast store that keeps values in memory. A server asks the cache first. If the cache has the key, the name the value is stored under, that's a hit, and the backend never hears of it.

If not, that's a miss. The server reads the backend, answers, and stores the value in the cache. Each value is stored with a **time to live**: how long the cache keeps it before dropping it. A short one means a changed price shows up soon.

{{figure: entry-life@ttl}}

The cache is a fleet of nodes, machines that each hold a share of the keys. The fleet decides which node holds which key, and each key lives on one node.

| Option | Verdict |
|---|---|
| Add copies of the backend | Works at a cost: a fleet of databases, answering the same few keys over and over |
| A cache in front, with a time to live | Our pick: the cache answers {{hit_rate}}, so the backend sees {{misses_normal}} |

So the backend is sized for the misses, not the reads. Now look at one key. The lamp page's entry runs out mid-sale, while {{key_reads}} still want it.

## Step 2: Load a hot key once for the whole fleet {#one-load}

The entry for the lamp page expires, and the next read misses. Its backend read takes {{backend_ms}}, and every read in that time misses too.

> Think first: The lamp page expires and thousands of requests miss together. How do we make the backend see one read?

At {{key_reads}}, one reload brings {{herd}}, all the same read of the same row.

That row lives on one shard, which runs {{shard_inflight}} at once.

{{figure: herd@every-miss}}

The hit rate is an average, and this burst hides inside it. The shard queues the reads, and every read on it slows. A slower reload lets in more misses.

So let one request load, and make the others wait for its answer. Where should that choice live?

Try each server first, on a tiny case. Four servers each have three requests, all missing the lamp page.

{{figure: tiny-herd}}

With no merging, that's twelve backend reads. Merging inside each server makes it four, one per server. But Marlow runs thousands of servers, so each expiry still sends a read from each, all to one shard.

So the cache node that holds the entry decides. On a miss, it checks that no one is loading the key, and records a claim for the caller: a mark that says "this server is loading it". The server holding the claim is the loader.

The node does both in one atomic step, which nothing else can split: a small script that runs on the node. A read and then a write would let two servers both see no claim.

The node tells the loader to load. It parks every other get for the key, holding it unanswered. When the value is set, the node stores it and answers them all, as {{fig:cold-path}} shows.

{{figure: cold-path}}

Each server still merges its own requests, so the node gets one call per server. The backend sees one read. Making many requests share one load like this is **request coalescing**, also called single flight.

{{figure: herd}}

| Option | Verdict |
|---|---|
| Merge misses inside each server | Breaks: {{per_server_loads}} identical reads for each expiry. With the misses the shard already serves, that's {{row_over}} what it runs at once |
| A lock service apart from the cache | Works at a cost: a second system on every miss, and a lock that says "loading" while the entry says "fresh" |
| A merging proxy tier in front of the cache | Works at a cost: an extra hop on every read, and another fleet that every read depends on |
| A claim on the cache node, plus merging in each server | Our pick |

The price is a little logic on the node, and every caller waits for the one load. Worse, the loader can freeze. Then who clears its claim?

## Step 3: Free the key when its loader freezes {#claim-ends}

So far, a claim lasts until its loader sets the value.

> Think first: The server holding the claim freezes mid-load, still connected. What do the next readers of the lamp's stock count do?

Take the stock count this time. Server A claims it on a miss, and freezes mid-load: a long pause in its runtime, or a stuck disk. Its connection stays open, so the node can't tell frozen from slow.

Nobody clears the claim, so every reader is parked for a load that never comes. Clearing it when the loader finishes is no help, since a frozen loader never finishes.

Instead, give the claim an end time, set by the node's own clock. One clock decides, so a server whose clock is wrong can't stretch a claim. After the end time, the next miss takes a new claim. A frozen loader then costs one claim's length, and no more.

{{figure: claim-life}}

How long? Long enough for a load and its trip back. A healthy load takes {{backend_ms}}.

| Part | Length | Why |
|---|---|---|
| The load's timeout | {{fg_timeout_ms}} | room for a slow load, while the caller still waits |
| The claim | {{fg_claim}} | the timeout plus the trip back; it's the caller's deadline too |
| A claim of a few milliseconds | breaks | a second loader starts while the first still reads |

{{figure: budgets@claim}}

A claim that ends by itself at a set time is a **lease**. We'll keep calling it a claim.

A frozen loader still holds its claim to the end. If the key has no value to serve, readers who come early in the claim wait out their whole deadline and get nothing. And a claim can now end while its loader is only slow. What if that loader comes back?

## Step 4: Refuse a loader that comes back late {#late-loader}

A loader that pauses doesn't know its claim has ended. When it wakes, it carries on.

> Think first: A loader's claim ran out while it was paused, and another loader stored a newer value. What stops the first one's value replacing it?

Each backend row has a version, a number the backend raises with every change. Here's how a late loader goes wrong, as {{fig:late}} shows:

1. Server A claims the stock count, reads version 41 with 12 lamps left, and pauses.
2. Its claim ends. Server B claims, reads version 42 with 11 left, and stores it.
3. Server A wakes and sets its 12. If the node takes it, shoppers see a lamp that's gone.

{{figure: late}}

So the node gives each claim a token, a value it never hands out twice. A got token K, and B got M. The node stores a set only if it carries the live token. M is live, so A's set is refused.

A value like this is a **fencing token**. On its own it isn't enough, because a live loader can read the row a moment before a sale.

So each value also carries its row's version. The backend publishes each committed write on a change stream, a list of messages read in order. A small worker, the change reader, passes each write's key and version to the key's node.

The node remembers the newest version it has heard of, and never stores an older one. For a stock count, it also drops the value it holds. {{fig:version-race}} shows the case the token misses:

1. Server B claims the stock count with token M, and reads version 41.
2. A sale commits version 42, and the change reader tells the node.
3. B sets its count. Its token is live, but its version is older than the newest the node knows.

{{figure: version-race}}

So the node refuses it, and the reader after it loads version 42.

Yet the version alone would refuse A's older count too. The token earns its place in a quieter case. Had no sale landed during A's pause, both would read the same version, and A's late set would pass the version check. It would end B's claim, and give an old count a new time to live.

So the token keeps one writer per claim, and the version keeps older rows out. The stream can lag, so a server that sells a lamp also clears the count itself before it confirms. Go deeper covers that, in "A write to a stock count".

We pay with a token and a version on every entry, and a reader of the backend's writes. Each key now has at most one live claim, so at most one new load per claim's length, whatever its loaders do. But the lamp page's readers still wait {{backend_ms}} at each expiry.

## Step 5: Answer with the old value during a reload {#serve-old}

Each time the lamp page expires, its readers still wait {{backend_ms}} for the one load.

> Think first: The backend is safe now, but every reader waits at each expiry. Does every reader need the new value?

No. A shopper is fine with a lamp page a few seconds old. So give each loose entry two times, instead of one time to live.

| On each loose entry | Length | What it means |
|---|---|---|
| Fresh until | {{fresh_s}} after the load | the value is served as it is |
| Old until | {{stale_s}} after that, so {{max_age}} after the load | the value is still served, and one refresh starts |
| The refresh's timeout | {{bg_timeout_s}} | nobody waits for it, so it may take longer |
| The refresh's claim | {{bg_claim}} | the timeout plus the trip back |

The first read past the fresh time gets the old value, and a claim to refresh it in the background. Every read after it gets the old value too. Nobody waits, and the backend still sees one read.

{{figure: entry-life@windows}}

{{fig:old-path}} walks through two reads just past the fresh time.

{{figure: old-path}}

Serving the old value while one request refreshes it is **stale-while-revalidate**.

This is for loose kinds only. A stock count has no old time, so its expired entry takes the waiting path. A write to a loose key now marks its value old, instead of dropping it, so a write never causes a miss on a product page.

Longer lives wouldn't help: each expiry would still make everyone wait, only less often. And old values can't be served forever, or a long outage would show wrong pages nobody can spot. A later step bounds that.

The cost: shoppers may see a lamp page up to one refresh old. Nothing loose is served older than {{max_age}}. But the stock count has no old value, so its readers still wait at every expiry.

## Step 6: Refresh hot keys before they expire {#refresh-early}

The lamp's stock count is read {{key_reads}}, as often as its page, and it may never be served old. So at every expiry, all its readers wait.

> Think first: A hot stock count can't be served old. How do its readers avoid waiting at each expiry?

Refresh it before it expires. A refresh may take up to {{bg_timeout_s}}. So once a hot value has less fresh life left than that, the next read takes a background claim. Everyone else keeps the value, which is still fresh, and the new one lands before it runs out.

{{figure: entry-life@early}}

Reloading a value shortly before it expires is **refresh-ahead**. Done for every key, it reloads values nobody reads again, since most keys are quiet. So it's for hot keys only.

Something must decide which keys are hot. Say a key is hot above a hot line, a read rate we pick. Each server sees only its share of the reads, so a key at the line is {{threshold_per_server}} on each server, too few to tell from noise.

{{figure: counts}}

So the cache node decides: it sees every read of its keys. It counts its busiest keys in a small table. For any key over the line, it adds a hot flag to its replies, a mark that says the key is hot.

| On the node | Value |
|---|---|
| Counted over | the last {{window_s}} |
| A key is hot above | {{hot_threshold}}, which is {{threshold_node_share}} of what a node serves |
| Early refreshes for all hot keys | {{one_load_rate}} |

Below that line, a key costs its node little, and refreshing it early buys little.

| Option | Verdict |
|---|---|
| Refresh every key early | Works at a cost: loads for the long tail of keys nobody reads again |
| Each reader refreshes early by chance, more often near the end | Works at a cost: no claim, but with {{app_servers}} reading, several win at once |
| Refresh keys the node flags hot, under a claim | Our pick |

It costs a few extra loads, and a flag that comes only after a whole counting window. On a healthy backend, neither lamp key waits now; a refresh that outlasts its timeout still ends in a miss. And the page's reads alone take {{key_node_share}} of the node that holds it.

## Step 7: Take a hot key off its cache node {#copy-in-server}

The lamp page alone takes {{key_node_share}} of what one cache node serves, before any of its other keys.

> Think first: The lamp page takes most of one cache node on its own. How do we take its reads off that node?

{{figure: node-load@alone}}

More nodes won't help: the lamp page still lives on one. Copies of the key on several nodes would work, but every write must then reach every copy.

Instead, each server keeps its own copy. A server that sees the hot flag keeps the value in memory for a short life. Its requests read the copy, and it sends one get each time the copy runs out.

| The copy | Value |
|---|---|
| One node serves | {{node_reads}} |
| A copy lives | {{near_s}} |
| The node then sees, for the key | {{near_node_reads}}, one get per server per copy |

A short copy like this, in each server's memory, is a **near cache**. The node now sees about {{near_node_reads}} for the key, however hot it gets.

{{figure: node-load@copies}}

Only loose kinds are copied. A copy can't hear about a write, so the stock count is never copied, and it still takes {{key_node_share}} of its own node. That fits; Go deeper shows how to split a strict key that doesn't.

A product page gains up to one copy's life of age, so the oldest a shopper sees is {{served_age}}.

There's a catch: the copies push the node's count of the lamp page below the hot line. With one line, a loop starts. The flag drops, so servers stop copying, and then the full rate brings the flag back.

So a flag drops only below a much lower line. Go deeper, in "Keeping the hot flag steady", says where that line sits and why.

The lamp page fits on its node alone, so this is a trade. It buys room for the node's other keys, and for a key twice as hot.

All of this assumes a healthy backend. When it slows, the readers waiting on a load start to pile up.

## Step 8: Stop waiting requests from filling a server {#wait-budget}

Now the problem from the start. The backend turns ill, and a read takes {{slow_s}}. That's longer than a load's timeout, so every load of a key with no value fails.

> Think first: Backend reads now take {{slow_s}}. How many requests does a server hold for the lamp's stock count, and what happens to everything else?

The lamp page is fine: it has an old value, and its refresh has a longer timeout. But each sale clears the stock count, and then its loads time out, one after another. Its readers wait until their callers give up.

A server can hold {{server_slots}} open at once, one slot each. The stock count alone holds {{pile_per_key}} of them on every server, each waiting out its deadline.

{{figure: pileup@no-budget}}

One key fits. But {{keys_to_fill}} like it, cleared at once, would fill every slot. So would quieter keys, once a server's reads of keys with no value pass {{fill_rate}} in all. Then the server refuses requests even for cached keys.

So we bound the waiting, as a trade: the bound holds however many keys go empty. Followers are the requests that wait on another request's load. Each follower waits within a budget, and the budgets nest.

| Budget | Length | Ends |
|---|---|---|
| A follower's wait | {{wait_ms}} | before the load's timeout, and covers a healthy load |
| The load's timeout | {{fg_timeout_ms}} | before the claim ends |
| The claim | {{fg_claim}} | at the caller's deadline |
| Requests waiting on one server | {{wait_cap}} | all keys together |

{{figure: budgets}}

Past either limit, a request gets the old value if its kind allows one. If not, it gets a fast refusal, with a time to retry.

{{figure: pileup}}

The cap is the guard: however slow the backend gets, the other slots stay free for cached keys. The wait gives an early answer, so the page can show its fallback before the deadline. Refusing some requests quickly, so the rest are still served, is **load shedding**.

| Option | Verdict |
|---|---|
| Wait until the caller gives up | Breaks: {{keys_to_fill}} like the lamp's stock count fill a server, and cached keys fail too |
| Never wait; refuse at once | Works at a cost: on a healthy backend, each reload of such a key refuses {{local_waiters}} on every server |
| Queue the loads in front of the backend | Breaks: a queue in front of a slow backend is the same pile-up, one hop later |
| Wait within a budget, with a cap per server | Our pick |

What we give up: when the backend is slower than the wait, keys with no old value are refused, quickly, with a time to retry. A slow backend is now bounded. A backend that fails is next.

## Step 9: Stop a failed load being retried by everyone {#failed-load}

The backend goes down for minutes, and every load fails. A failed load frees its claim. So the next miss claims at once, and tries again.

> Think first: The backend refuses every read. How many tries does it get for the lamp page in the next second?

One after another, back to back, for every key. That keeps a struggling backend down. Having each waiting request retry after a fixed delay is no better: they all retry in the same burst.

{{figure: tries@at-once}}

So the node remembers the failure. A failed load sets a retry time on the key, and until then the node gives out no claim. Readers get the old value if its window allows, or a fast refusal with the retry time.

The record holds no value, just the retry time and a count of failures, and it lasts as long as the longest wait. So it outlives an old value dropped at {{max_age}} or pushed out.

Each failure in a row doubles the wait, up to one fresh life. A small random spread keeps hot keys from retrying in step. Waiting twice as long after each failure in a row is **exponential backoff**.

{{figure: tries}}

| Option | Verdict |
|---|---|
| Retry at once from the next miss | Breaks: a load per miss, back to back, for every key |
| Each waiting request retries after a fixed delay | Breaks: they all retry in the same burst |
| One shared wait per key, kept on the node, that doubles from {{backoff_start_s}} | Our pick: at the longest waits, {{one_load_rate}} for all hot keys |

A stock count has no old value to fall back on, so its wait stops at {{bg_timeout_s}}. That's a choice: it comes back sooner, at up to {{strict_retry_rate}} if every hot key were strict.

Other keys that expire in the outage each keep their own wait, so the tries grow with the keys. The gate in the last step caps them, since it counts failed loads too.

Each server also has a circuit breaker, a switch in front of the backend. After several load timeouts in a row it opens, and the server refuses loads at once. After the current wait, one probe goes through. If it succeeds, the breaker closes.

When a try succeeds, the entry is fresh again, and its count of failures goes back to zero.

Old values still stop at {{max_age}}, even while the backend is down. Past that, a product page is refused too. So an outage shows up as refusals, never as wrong prices nobody can see.

{{figure: age-bands}}

The cost: it can take up to one fresh life to notice that the backend is back. Old values cover that for product pages. And a load can succeed but find no row at all. Then there's nothing to store, and the next miss loads again.

## Step 10: Remember a key that doesn't exist {#missing-key}

The Wren lamp sells out, and Marlow removes it. Its page is still read {{key_reads}}, from links and old tabs. The backend answers "no such row", and there's nothing to store.

> Think first: A removed product is still read thousands of times a second. What does each read do?

So every read misses. The claim keeps it to one load at a time, but there's one load after another. Every reader waits {{backend_ms}} to hear "not found". Nothing is copied into servers, and with a slow backend, every read runs into the wait cap.

{{figure: not-found}}

So store the not-found like a value, with a short life: as long as a refresh may take. Readers get "not found" from the cache, at cache speed. Storing "not found" like this is **negative caching**.

Putting the lamp back on sale is a write, and its version clears the not-found at once. Only if that write never reaches the cache does the lamp stay hidden, and then for {{bg_timeout_s}} at most.

Every fix so far is about one key. What if every key misses at once?

## Step 11: Survive a cache that comes back empty {#empty-cache}

The cache fleet restarts at peak, and comes back empty. Now nearly every read misses, each on a different key, so merging can't help.

> Think first: The whole cache comes back empty at peak. Merging can't help with different keys. What protects the backend?

That's {{cold_over}} what the backend serves. Let every missing key load, and the backend falls over, taking the refill with it.

{{figure: refill@misses}}

So the client in each server, the library that talks to the cache, gets a gate: a cap on that server's backend reads. Together the gates use most of the backend, and keep a margin. A load that finds no room is refused at once, never queued. Letting in only the work a system can finish, and refusing the rest at the door, is **admission control**.

{{figure: refill}}

| Option | Verdict |
|---|---|
| Let every missing key load | Breaks: {{cold_key_misses}} missing, and the backend falls over |
| Queue what the gates can't let in | Breaks: the queue grows by {{queue_growth}}, so waits pass the {{deadline_ms}} deadline, and the backend works on loads whose callers have left |
| A gate in each server of {{per_server_budget}}, {{gate_share}} of the backend in all | Our pick: for a while, about {{refused_share}} of missing keys are refused |

Hot keys come back first anyway. Each is one load for the whole fleet, and it's read the most. Flags return once the restarted node has counted for one window.

A server may hold a claim when its gate is full. It then tells the node it won't load. The node ends the claim, and the next server to miss takes it.

A shopper on a refused page gets a fast error. A retry a moment later finds it cached.

The gate counts every load, failed ones too, so an outage's retries stay under it. It also bounds a flood of reads for different keys that don't exist, which a stored not-found can't help with. The client can refuse ids that can't exist, such as ones outside the range in use, before it asks the cache.

There's one more trap. Keys filled in the same second would all expire together, a fresh life later.

> Know first: adding a little randomness to a time, so that what started at once doesn't all end at once, is called jitter.

So each value's fresh life is drawn at random from a band, a short range of lengths at the end of a fresh life. Keys filled together expire spread over that band, and no value lives longer than before.

{{figure: expiries}}

That's the whole design.

## The final design {#final}

Here's the whole layer.

{{figure: map}}

Every read follows the same few rules. {{fig:decide}} shows what a get does with the entry it finds.

{{figure: decide}}

Two flows run through it. The first is a read of the lamp page near the end of its fresh life, on a normal evening.

{{figure: flow-hot}}

The second is a cold miss: a quiet product's stock count, read for the first time in a while.

{{figure: flow-cold}}

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

The interviewer will push on three things: one load per key across the fleet, the claim when things go wrong, and waiting requests when the backend is slow. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the read rates, how old a value may be, the caller's deadline |
| 5 | A plain cache, and the burst one expiry brings |
| 15 | One load per key on the cache node, the claim's end time, the token and the version |
| 10 | Old values during a reload, early refresh, copies in each server |
| 10 | A slow backend, a failed one, a missing key, an empty cache |

Don't open with arithmetic. Give the read rate and the lamp page's share, then do each sum when it decides something: one reload's misses against one shard, and waiting requests against a server's slots.

Expect a push on one of these, each answered under Go deeper:

- A sale changes a stock count. How is the old count never shown after "confirmed"?
- The node holding a claim dies. What happens?
- How does the hot flag not flap?
- Why not refresh early by chance, with no claim?
- Callers retry their refusals. How is that not a new burst?

What each level should show:

{{levels}}

## Recap {#recap}

We started with a plain cache, and let each step break the last. Each fix lives somewhere on the final map.

1. A cache answers most reads, so the backend is sized for the misses.
2. A hot key's expiry: one claim on its cache node, for the whole fleet.
3. A loader that freezes or comes back late: an end time, a token and a version.
4. Waiting at each expiry: old values for loose kinds, early refresh for hot keys.
5. One node swamped by one key: a short copy in each server.
6. A slow backend: nested budgets, and a cap per server.
7. A failed backend or a missing key: a shared retry time, and a stored not-found.
8. An empty cache: a gate in each server, and spread expiries.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### A write to a stock count {#strict-writes}

A shopper buys a lamp. The sale commits, and the row for the stock count moves to version 42. Once the shopper sees "confirmed", nobody may see the old count.

The change stream can lag, so it can't promise that. Instead, the server that makes the write clears the stock count on its node, and confirms only once the clear is answered. The clear also records version 42 as the newest the node knows.

{{figure: strict-write}}

That version matters. Server B may be mid-load, holding version 41. When its set arrives, the node refuses it. A plain delete would forget 42, and let B's older count back in.

The node keeps such a mark for a claim's length plus the stream's worst lag, then drops it. By then, no load that read before the write can still hold a live claim. The marks are tiny, so none is pushed out sooner.

If the node can't be reached within the write's deadline, the sale isn't confirmed yet. The shopper sees it as pending until the clear lands. That's the price: while a node is out, sales of its stock counts wait.

If the writer dies between the commit and the clear, the change reader clears the key moments later. It retries each clear until the node answers.

Loads of strict kinds read the backend's primary, the copy that takes writes. A replica, a copy updated a moment later, could still hold the old version.

A stock count that changes several times a second is cleared just as often, and each clear means a miss. For such a key, the writer puts the new count into the cache instead, with its version. Writing the new value into the cache as part of the write is **write-through**.

### A cache node dies during a load {#node-dies}

Each cache node has a second copy on another machine, which takes over if it dies. The copy runs a moment behind, so a failover can lose the last few sets. Each lost set costs a miss and one load.

Claims and parked gets live only in memory, so they're lost. The parked gets fail, and their servers retry against the new owner, where the first retry claims and loads.

The copy may also be behind on tokens. So each token carries the node's failover count, which the new owner raises when it takes over. An old loader's token can never match a new claim, so its set is refused.

A failover can also lose the newest versions the node had heard of, or a writer's clear. So the new owner treats its stock counts as missing until the change reader replays the last few seconds of writes.

A claim also ends at once when its loader's connection drops. That frees the key quickly after a crash.

### Keeping the hot flag steady {#steady-flag}

Copies drop the node's count of the lamp page to about {{near_node_reads}}. That's under the line that flagged it, {{hot_threshold}}.

{{figure: flag-lines}}

With one line, the flag would drop within a counting window. The copies would stop, the full rate would return, and the flag would come back. It would flip on and off every few seconds.

So the flag starts to go only below {{hot_exit}}, under what the copies leave, and only after a whole fresh life there. A higher line to switch on and a lower one to switch off is **hysteresis**. A flagged key is also kept from eviction.

### Refreshing early by chance {#by-chance}

Each reader can refresh early by chance, with no claim at all. The nearer the value is to its end, the likelier a reader is to refresh it.

That suits a server's own copy. On the node, with {{app_servers}} reading, several win at about the same moment, so it makes a few loads, not one.

### A key hot before it is flagged {#sudden-hot}

A key that turns hot in an instant runs at full rate on one node until it's flagged, {{window_s}} later. The lamp page's node has room for that, but a much hotter key wouldn't fit.

Marlow knows its sale's keys, so it can mark them hot before 8 pm. A strict key too hot for one node can be split: stored under several keys on different nodes, each server reading one, and each write updating all.

### Callers that retry {#retries}

Every refusal carries a time to retry. Callers that all retry at once would bring the burst back.

So the client spaces retries with randomness, and keeps a retry budget, such as a tenth of its requests. Past that, the shopper sees an error. One retry is usually enough.

### What breaks first, and what to watch {#what-breaks}

Watch these, by kind of key:

- backend reads per miss: near one means merging works;
- requests waiting, and refusals, per server: the cap shows here first;
- the oldest value served, which must stay under {{served_age}};
- claims that ran out before a set, from frozen or slow loaders;
- flags that come and go, which mean the lines need moving;
- the change stream's lag, and breakers that open.

In a long outage, the old window of product pages runs out first, at {{max_age}}. After that, shoppers see refusals.
