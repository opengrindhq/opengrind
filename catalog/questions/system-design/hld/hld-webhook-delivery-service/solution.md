## The question {#question}

Bramble is a small bookshop. It takes payments through Fernpay, a payment company. When Ada buys a book, Fernpay knows at once that she paid. Bramble's shop needs to know too, so it can ship the book.

We run the service in between. Senders like Fernpay post us events: short messages that say something happened, such as a payment going through. Customers like Bramble register web addresses for the events they want.

We post each event to every address that wants it. A post like that, from our servers to a customer's address, is a webhook. Design the service that delivers them.

{{figure: question}}

Here's one problem to keep in mind. Oxbow, a big marketplace on the same service, owns {{hog_share_pct}} of all deliveries, spread over {{hog_endpoints}}.

At the busiest hour, every one of them stops answering. Each post to Oxbow then waits until we give up, after {{timeout_s}}.

Bramble's address is fine. Does Ada's payment still reach Bramble within seconds? Step 7 answers it.

{{figure: oxbow-case@crowd}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many events come in, and how many addresses does each reach? | About {{events_per_day}}, each matching {{subs_per_event}} on average. {{endpoints}} are registered. |
| What does "once and quickly" mean? | Quickly means the first try goes out within seconds. On "once", tell us what you can honestly promise. |
| What counts as delivered? | Any success answer within {{timeout_s}}. Anything else is a failure, and we try again. |
| How long do we keep trying a failing address? | For {{retry_window_h}} from when the delivery was made. Then the delivery is marked failed, and the customer can resend it by hand. |
| How does a customer know a request is ours? | Each address gets its own secret when it's registered: a random value only we and the customer know. Decide how it's used. |
| Does order matter? Are some customers much bigger? | Order isn't promised. And yes, a few customers own a large share, and any address can be slow, down or hanging. |

So we're building a service that does six things:

- Takes an event from a sender, and answers only once the event can't be lost.
- Lets a customer register an address for the event types it wants, and sends each event to every address registered for its type.
- Tries a failed delivery again, with waits, for the whole retry window.
- Lets a customer check that a request really came from us.
- Keeps one customer's slow or hanging addresses from delaying anyone else.
- Shows each customer every try, and lets it resend a delivery.

The busiest hour brings {{peak_factor}} the average. A healthy address gets its first try within seconds, even when other addresses misbehave.

{{fail_pct}} of first tries fail. A try takes {{avg_latency_s}} on average, slow answers and timeouts included.

Customers can read their tries for {{attempt_keep_days}}.

We're not building delivery in order, changing an event on the way, billing, or a limit on how fast a sender may post. Order and sender limits come back under Go deeper.

## Step 1: Send each event to the addresses that want it {#send-now}

Fernpay posts a payment.succeeded event. Bramble registered an address for it, and ships Ada's book when the event arrives. Start with the simplest design that gets it there.

> Think first: Fernpay posts one event, and Bramble wants it. What's the simplest thing that gets it there?

There are two calls. Bramble registers an address and the event types it wants. Fernpay posts an event with its type and body.

```text
Bramble registers:  address = Bramble's shop address
                    types   = payment.succeeded
Fernpay posts:      type    = payment.succeeded
                    body    = Ada paid for her order
```

We keep each registration as a row in a table. The row is a **subscription**: an address registered for one or more event types.

When Fernpay posts, our server looks up every subscription for payment.succeeded. It posts the event to each address, waits for every answer, and then answers Fernpay.

{{figure: inline-wait}}

{{fig:inline-wait}} shows the trouble. Fernpay waits as long as the slowest address. If Bramble's address hangs, we give up after {{timeout_s}}, and Fernpay waits all that time. Fernpay sends many events a second, so its own servers soon fill with waiting requests.

Why not let Fernpay call Bramble itself? Then every sender needs retries, secrets and a list of addresses. That's the service we're here to build.

Two more things break. If Bramble is down, Fernpay's post fails, though we did get the event. And if our server dies halfway, some addresses got the event and some never will.

## Step 2: Keep every event the sender was told is safe {#accept}

Step 1 made Fernpay wait on every address. Answer Fernpay first, then, and send later. But when, exactly, can we answer?

> Think first: When can we tell Fernpay its event is safe?

| Option | Verdict |
|---|---|
| Answer Fernpay at once, store after | Breaks: a crash between the answer and the write loses an event Fernpay thinks is safe |
| Send to every address, then answer | Breaks: Fernpay waits on the slowest address, as in step 1 |
| Store the body, add its id to a copied log, then answer | Our pick |

{{figure: answer-order@first}}

{{fig:answer-order}} shows why the order matters. Say we answer first, and crash before the write. Fernpay thinks Ada's payment is safe, so it never sends it again. Bramble never ships the book.

So store first, answer after, and send later. Fernpay sends each event with a key: a value it picks for that event, and sends again if it retries. Our ingest server, the server that takes events in, makes the event id from Fernpay's sender id and that key.

It writes the event's body to a body store under that id. Then it adds the id to a **log**: a list that only grows at the end, kept on disk and read in order, such as Kafka. Only then does Fernpay hear "accepted".

A write counts only once a second machine holds a copy. That goes for the log, the body store and every store in this design, so losing one machine loses nothing.

{{figure: answer-order@after}}

Now a crash can land after the copy but before the answer. Fernpay never heard "accepted", so it posts again with the same key. The second post makes the same event id, and writes the same body under it. The event exists once.

Sending happens later, from the log, and Fernpay never waits for a customer. The log holds only ids, so it stays small and quick to read. It's split into parts by event id, so many readers can read it at once.

We now run a body store and a log. And if both of Fernpay's posts reached the log, the id is in it twice. The next step has to make that harmless.

## Step 3: Turn one event into one job for each address {#match}

An event in the log is still one event. It must reach every address registered for its type: {{subs_per_event}} on average, or {{peak_first_qps}} at the busiest hour.

> Think first: Ada's event is in the log, and three addresses want it. How does it become three sends?

Ada's event matches three subscriptions: Bramble's shop, Bramble's accounts tool, and Larkpost, a shipping partner.

A matcher, a program that turns events into deliveries, reads each part of the log in order. For each event, it finds the subscriptions for its type. There are {{endpoints}}, at {{sub_row_bytes}} each, so all of them together take {{sub_bytes}}. That fits in memory, so the matcher keeps them there and reloads them when they change.

One event turned into a delivery for each address that wants it is **fan-out**.

For each address, the matcher makes a delivery id from the event id and the address's id. It writes a delivery record under that id, but only if none exists yet. The record holds the event id, the address id, when it was made, its status and its tries. It's listed by address and time, so Bramble can find its deliveries later.

Then the matcher puts a job on a job queue: a list of work that workers take from, oldest first. The job holds just the delivery id. Retries, resends and the failed state all hang off the record in later steps.

{{figure: one-to-many@jobs}}

Why make the id from the event and the address, and not at random? The matcher saves how far it has read in the log every so often. Say it dies before saving. The next matcher reads Ada's event again, and finds the three records already there.

It queues the three jobs again anyway, since the first may have died before queueing them. They carry the same three delivery ids. A random id would have made a second delivery, with its own record and its own tries.

{{figure: one-to-many@again}}

The same holds when the log holds Ada's id twice. A repeated job can still be sent twice, though, if two workers take both copies before either marks the record done. Bramble sees one delivery, but the second request is real. Step 8 deals with it.

## Step 4: Size the workers by requests held open {#workers}

Workers take the jobs and post them. {{fail_pct}} of first tries fail, and each of those takes about {{retries_per_failed}} more. Counting those, workers make {{peak_attempt_qps}} at the busiest hour. How many workers is that?

> Think first: Workers post jobs at {{peak_attempt_qps}}. What should we count to know how many workers we need?

First, what a worker does with one job, as {{fig:one-try}} shows.

{{figure: one-try}}

The queue only lends the job. The job leaves the queue when the worker reports it finished. If the worker goes quiet for a set time, the queue gives the job to another worker. The worker checks the record first, so a job whose delivery is already done is dropped.

Now, what does a worker run out of? Not requests a second. A worker sends a request over a connection, an open line to the address, and holds it until the answer comes. So it runs out of open connections.

Take a busy address that gets ten requests a second, and answers each in {{avg_latency_s}}. About four are open at once. If it hangs instead, each stays open for {{timeout_s}}. Then a hundred are open at once, for the same ten a second.

{{figure: open-requests}}

That's **Little's law**: things in progress at once equal their rate times how long each takes.

Across the fleet, all our workers together, {{peak_attempt_qps}} at {{avg_latency_s}} each means {{slots_needed}} open at once. That average already counts today's slow answers and timeouts.

One worker holds {{slots_per_worker}}. It could wait on far more, but each open connection holds memory and an encrypted session, and a worker that dies drops them all. We keep workers modest instead, and add more. We plan to use {{target_util}} of each, to leave room for short spikes.

We add one spare worker, so one can fail. That's {{workers}}, holding {{fleet_slots}} in all.

The fleet is sized for answers that come back quickly, though. A request that hangs holds its connection for {{timeout_s}}, so hangs eat the spare room fast. Step 7 comes back to that.

## Step 5: Let a failed delivery wait without a worker {#failures}

Sizing assumed most tries succeed. Now Bramble's address goes down, and its tries fail. Each failed delivery must wait minutes or hours before its next try. Where does it wait?

> Think first: Bramble's address fails. Ada's delivery must be tried again later, maybe hours later. Where does it wait?

{{failing_day}} fail their first try. Most get through within minutes, but a few dead addresses wait out the whole window. We size high on purpose, as if each failed delivery spent {{avg_pending_days}} waiting in all. That's {{pending_retries}} waiting at any moment.

| Option | Verdict |
|---|---|
| The worker sleeps through the wait, then tries again | Breaks: the waits live in its memory, so a restart loses every waiting retry |
| Put the job back on the queue with a delay | Works at a cost: a job due in hours sits among jobs due now, so the queue blocks behind it or hands it round again and again |
| A row with a due time, and a scheduler | Our pick |

A sleeping worker holds no connection, so its count of waits isn't the trouble. Where they live is. All {{pending_retries}} would sit in workers' memory.

We restart the workers on every deploy of new code, and lose those waits.

Instead, a failed delivery becomes a row in a retry store: a database table of waiting deliveries. The row holds the delivery id, the address id and a due time. It has two indexes, sorted lookups: one by due time, so the next due rows are quick to find, and one by address and due time.

The worker adds one to the record's tries and writes the row. Only then does it report the job finished. A worker that dies in between leaves the job on the queue, so nothing is lost.

{{figure: delivery-states@life}}

A scheduler, a program that puts due jobs back, reads the rows that are due. Due means by the store's clock, so every scheduler agrees on the time. At the busiest hour, about {{peak_retry_qps}} come due. That's too many for one machine, so the retry store is split into parts by address id, and several schedulers share the parts.

Two schedulers must never take the same row. A scheduler claims a row with a **lease**: a claim that runs out by itself unless it's renewed. The claim is one conditional write, a write the store makes only if a check passes: take this row if nobody holds it, or the last lease ran out. The store checks and writes in one step, so two schedulers can't both win.

{{figure: due-rows}}

Then the scheduler puts the job back on the queue, and deletes the row. If it dies in between, its lease runs out, and another scheduler queues the job again. It's the same delivery with the same id, so that's harmless. The queue's loan of a job in step 4 is a lease too.

Once {{retry_window_h}} have passed since the delivery was made, the record is marked failed, and no row is written.

That buys restarts for free, at the price of a store and some schedulers to run. If a scheduler dies, its retries wait for its leases to run out, plus one pass over the due rows. The waiting rows take {{pending_bytes}}, small for one store.

## Step 6: Space out the tries at an address that's down {#down-hour}

The waits now live safely in rows. Bramble's address is down from 10:00 to 11:00, during a sale. How long should each wait be?

> Think first: Bramble is down for an hour. How often should we try each of its deliveries?

Say every wait is {{first_wait_s}}. Then each waiting delivery hits Bramble {{fixed_tries_hour}} in that hour, as {{fig:wait-times}} shows.

{{figure: wait-times@fixed}}

Worse, each delivery keeps its own beat. Deliveries that failed in the same second come back in the same second, every time. At 11:00, the whole pile reaches Bramble within one {{first_wait_s}}, just as it comes back up.

So make each wait twice the last: {{first_wait_s}} first, then double, up to {{wait_cap_h}}. A short blip costs a short delay.

A long outage gets fewer and fewer tries: about {{growing_tries_hour}} in Bramble's hour.

{{figure: wait-times@growing}}

Doubling alone doesn't part Ada's delivery from Theo's, which failed in the same second. Both double from the same start, so they still land together. The fix is to cut each wait at random, to between half and all of itself.

{{figure: wait-times@spread}}

Now Ada's and Theo's tries drift apart, by seconds at first, then by minutes. Each wait twice the last, up to a cap, cut at random, is **exponential backoff**. With these waits, at least {{max_retries}} fit in {{retry_window_h}}, and more when the cuts run deep.

Ada's tries fail until Bramble is back. Her first try after that goes out at 11:48 and succeeds, and Ada's book ships.

That gap is the price. Once waits are long, a delivery can sit a while after its address is back, up to {{wait_cap_h}}. Go deeper shows how an address that comes back pulls its waiting retries forward.

Bramble failed fast, though. Oxbow doesn't fail at all. Its addresses just never answer.

## Step 7: Keep one customer's hang to itself {#oxbow}

Back to the problem from the question. At the busiest hour, every Oxbow address hangs until we give up after {{timeout_s}}.

> Think first: Every Oxbow address hangs, at the busiest hour. What happens to Ada's delivery to Bramble, and how do we stop it?

Count the connections. Just the first tries to Oxbow need {{hog_slots}} open.

Everyone but Oxbow still needs {{others_slots}}. Together, that's {{shared_over}} what the fleet holds.

{{figure: oxbow-bars@shared}}

Each second, more work arrives than the fleet can start, and the extra piles up in the queue. Ten minutes in, the pile holds that extra share of ten minutes' work. Ada's job waits behind all of it: {{shared_wait_s}}, as {{fig:oxbow-case}} shows. Bramble asked for seconds.

{{figure: oxbow-case@shared}}

| Option | Verdict |
|---|---|
| Add workers for the worst hang | Works at a cost: {{extra_workers}} more, idle on every normal day, and two hanging customers break it |
| Cut the time limit to a second | Breaks the scope: customers were promised {{timeout_s}}, so an honest slow address would fail every try |
| Move slow addresses to a slow pool | Works at a cost: an address shows it's slow only after hanging a while, and Oxbow then starves every other slow address |
| A queue and workers for each customer | Works at a cost: most sit idle, and one hung address still starves its customer's other addresses |
| A shared count for each address, in a store every worker checks | Works at a cost: two store trips per request, and a worker that dies holding a count leaves it stuck |
| One owner for each address, with a small limit each | Our pick |

Give each address a small limit: at most {{endpoint_cap}} open at once. A hung Oxbow address then holds a handful of connections, not dozens. And Oxbow as a whole holds at most {{capped_slots}}.

The limit holds only if one place counts each address's open requests. So we split the job queue into parts by address id, many more parts than workers. Every job for one address lands in the same part.

One worker owns each part, under a lease that now covers the whole part, not one job. A small lease store, copied to a few machines, grants those leases.

The owner reads its part in order. It keeps a lane for each address: a short list of that address's jobs, in the owner's memory. It starts a job only while the address is under its limit. {{fig:lane-check}} shows its choice for each job.

{{figure: lane-check}}

When a lane is full, the owner parks the job. It writes a row to the retry store with a due time a little later, and moves on. A park isn't a try: the record counts parks apart from tries. A hung address never blocks the other addresses in its part.

{{figure: oxbow-case@capped}}

Now Oxbow holds {{capped_slots}} at most, and the fleet runs at {{isolated_util}}. Ada's delivery to Bramble goes out at once.

{{figure: oxbow-bars@capped}}

A limit like this is a **bulkhead**: a wall that keeps one part's trouble from taking every shared resource. The name comes from the walls inside a ship's hull.

Why each address, and not each customer? A limit per customer lets one hung address fill its customer's whole limit. That customer's healthy addresses would wait.

Oxbow pays for this. Its lanes empty far more slowly than they fill, so about {{hog_backlog_hour}} are parked in an hour of hang.

Each parked job comes round again, and each trip is a write and a read on the retry store. To keep those trips rare, each time a job is parked again, its wait doubles, up to {{park_cap_min}}. The retry window still runs from when the delivery was made. A job is marked failed only if Oxbow's hang outlasts it.

Crashes need one more rule. The owner saves how far it has read in the part, but only up to the oldest job not yet done or parked. After a crash, the next owner reads a little of the part again, and the records drop what's done.

## Step 8: Survive a crash after the customer said yes {#crash-after-yes}

A dead owner's part goes to another worker, which reads on from the saved place. Usually that's harmless. Here's when it isn't.

> Think first: The worker dies right after Bramble said yes. What happens next, and how does Bramble avoid shipping twice?

A worker posts Ada's event. Bramble answers with success, and ships the book. Then the worker dies, before marking the record done.

{{figure: lost-record@crash}}

Its part's lease runs out. The next owner reads from the saved place, finds the record not done, and sends the job again. Bramble ships a second book.

{{figure: lost-record@again}}

Could we mark the record done before sending? Then a crash after the mark and before the send loses Ada's event for good.

From our side, a crash after a yes looks exactly like a lost reply. Either way we heard nothing, so either we send again, or we risk losing the event. Nobody can honestly promise exactly once here.

So we promise **at least once**: we keep trying each delivery until it succeeds or its window ends, and some may arrive twice. Then we make a repeat easy to spot. Every request carries the event id and the delivery id, and neither changes across tries.

Bramble keeps the event ids each of its addresses has handled. It drops a request whose event id it has already seen at that address.

{{figure: lost-record@dropped}}

The check and the shipping must be one step on Bramble's side. It saves the event id under a unique key, in the same transaction that books the shipment. Otherwise two copies arriving together could both pass the check.

How long must Bramble keep the ids? At least {{payload_retention_days}}, since a resend can come that late. The delivery id is for support: it names the record in our history.

That puts the work on the receiver. One that doesn't will act twice, and we can't make it check. We say so plainly, in the guide we give customers.

## Step 9: Prove a request came from us {#stranger}

The event id stops our own repeats. But anyone can post to Bramble's address. A stranger posts a payment.succeeded for an order nobody paid for. It looks just like ours, so Bramble ships the book.

> Think first: Anyone can post to Bramble's address. How can Bramble tell our requests from a stranger's?

| Option | Verdict |
|---|---|
| A fixed token in a header, a labelled line sent before the body | Breaks: one copied request gives it away, and it says nothing about the body |
| Only send from our own network addresses | Works at a cost: it helps, but proves nothing about the body, and our addresses change |
| A signature over the request, made with a secret | Our pick |

We post only to https addresses, so each request is encrypted on the way. That hides it, but anyone can open an https connection to Bramble, so it proves nothing about who sent it.

Each address gets its own secret when it's registered. Only we and the customer know it. We keep the secrets in a store of their own.

We sign each request with an **HMAC**: a short code worked out from the secret, the request's ids and its body. Bramble works out the same code from what it got, and compares the two.

A plain compare stops at the first wrong character. A stranger could time it, and guess the code one character at a time. So Bramble compares in constant time, taking as long for any wrong code.

{{figure: signed-request@forged}}

A stranger without the secret can't make a code that matches. A changed body or a changed id fails too. And the secret itself is never sent.

Signing costs a little work per request, and a store of secrets to guard. And a real request can still leak, from a log or a proxy, a server that passes requests on. A copy of it carries a good signature.

## Step 10: Make a copied request go stale {#old-capture}

Someone copied our request for Ada's payment last month, and sends it to Bramble today. The signature is good. Bramble keeps event ids for only {{payload_retention_days}}, so the id looks new. Bramble ships again.

> Think first: A copied request is sent again a month later. Its signature is good. What stops it?

Sign the time too. Each request carries a timestamp, and the signature covers the event id, the delivery id, the timestamp and the body. Bramble checks the signature, then refuses anything older than {{sign_tolerance_min}}.

{{figure: signed-request@stale}}

Changing the timestamp breaks the signature, so an old copy can't be made young. Every piece has to be signed. If the timestamp sat outside the signature, the copier would change it, and the signature would still pass. If the event id did, a copy with a new id would slip past Bramble's id check.

Every try gets a fresh timestamp and a fresh signature. A retry hours later isn't refused for its age.

A copy sent again within {{sign_tolerance_min}} passes the age check. But Bramble keeps event ids for {{payload_retention_days}}, far longer, so the id catches it. {{fig:capture-age}} shows which check catches a copy, by when it arrives.

{{figure: capture-age}}

Sending a real request again, copied on the way, is a **replay attack**.

Clocks must now roughly agree. A receiver whose clock is far off refuses every request. We record each refusal as a failed try, and the next step shows where Bramble sees it.

## Step 11: Show customers what was delivered and what failed {#history}

Bramble asks what happened to Ada's payment. It wants every try: the answer, the time it took, and when the next try is due. And it wants to resend one that failed.

> Think first: Bramble wants to know what happened to Ada's payment, and to resend it. What do we keep, and where?

Every try becomes a row in an attempt log: the answer, the time taken, and when. Rows are stored by delivery id, so the tries of one delivery sit together. A worker that dies mid-try writes no row, so that try never shows. The next one does.

A portal lists Bramble's delivery records by address and time, and shows each one's tries. It's a web page for people, with the same calls open to programs.

{{figure: attempt-list}}

A worker's memory or its own files wouldn't do: a restart wipes them, and Bramble can't read them.

A delivery whose window has run out is marked failed. That failed record, kept aside to be seen and resent, is a **dead letter**.

{{figure: delivery-states@resend}}

A resend first sets the record back to waiting, with a fresh retry window. Then it puts a new job in the part for that address, with the same event id, through the same limit as any other job. A resend that posted straight to Bramble would skip the limit, and a customer resending thousands would flood its own address.

Since the event id is the same, Bramble drops a resend of an event it already handled. Resends are for deliveries that failed.

Every try is a row, so the attempt log is our biggest store, and the main price of this step: {{log_store}} for {{attempt_keep_days}}. Older tries are gone.

Bodies take {{payload_store}}, kept for {{payload_retention_days}}.

{{figure: store-sizes}}

A resend needs the body, so it reaches back {{payload_retention_days}}, not {{attempt_keep_days}}. An older delivery shows its tries, but can't be resent.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Ada's payment on a normal day.

{{figure: flow-event}}

1. Fernpay posts a payment.succeeded event with its own key.
2. The ingest server writes the body under the event id, adds the id to the log, waits for the copy, then answers "accepted".
3. The matcher reads the id, finds Bramble's subscription, writes the delivery record, and puts a job in the part for Bramble's address.
4. The worker that owns that part checks the record, sees room under Bramble's limit, and reads the body.
5. It signs the ids, the timestamp and the body, and posts.
6. Bramble checks the signature, the age and the event id, ships the book, and answers with success.
7. The worker writes the attempt, marks the record done, and moves its place in the part on.

The second is Bramble down, then back.

{{figure: flow-retry}}

1. The post to Bramble fails. The worker writes the attempt and adds one to the record's tries.
2. It writes a row to the retry store, with a due time doubled and cut at random.
3. When the row is due, a scheduler claims it with a lease, puts the job back in the part for Bramble's address, and deletes the row.
4. The try goes out with a fresh timestamp and signature, and succeeds.
5. Had the window run out, the record would sit as failed in Bramble's portal, ready to resend.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where interviewers push: the hanging customer, the crash after a yes, and the copied request. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how many events, what "once" means, how long to keep trying |
| 8 | Steps 1 to 3: store before answering, a log, a record and a job for each address |
| 10 | Steps 4 to 6: requests held open, a retry store, waits that grow |
| 10 | Step 7: one hanging customer, and a limit for each address |
| 8 | Steps 8 to 10: repeats, signatures and timestamps |
| 4 | Step 11: what customers see, and resends |

Don't open with arithmetic. Give the sizes from the scope, then do each sum where it decides something. Here, that's the requests held open, and the hanging customer's connections against the fleet.

Expect a push on one of these. Each is answered under Go deeper.

- An address fails for hours. Do you keep sending?
- A customer registers an address inside your network. What happens?
- A worker stalls instead of dying. Can an address see more than its limit?
- A customer needs its events in order.

What each level should show:

{{levels}}

## Recap {#recap}

We started with one server that posted and waited, and broke it one way at a time. Each fix lives somewhere on the final map.

1. A sender that mustn't wait: store and copy first, answer, send later.
2. Several addresses per event: a matcher writes a record and a job for each, with ids that repeat safely.
3. Answers that take time: size the workers by requests held open.
4. Failures that wait for hours: rows with due times, claimed with leases.
5. An address down for an hour: waits that double, cut at random.
6. A customer that hangs: a part per set of addresses, one owner, a small limit each.
7. A crash after a yes: at least once, with ids the receiver drops.
8. Strangers and copies: a signature over the ids, the timestamp and the body.
9. Customers who ask what happened: an attempt log, a portal and resends.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Pausing an address that keeps failing {#pause}

An address that fails every try still costs us. A fast error frees its connection at once, but its retries keep coming. A hang holds a connection for the whole {{timeout_s}}.

So after a run of failures, we pause the address. New jobs for it go straight to due rows, and nothing is sent. After a wait, one probe, a single test request, goes out. If it fails, the pause goes on, and if it succeeds, the address opens again.

{{figure: pause-resume}}

This switch is a **circuit breaker**. A paused address shows in the portal, so the customer knows why nothing arrives.

When Bramble comes back, its waiting retries may be due hours away, since waits grow to {{wait_cap_h}}. So on resume, we find its rows by the address index and make them due now. They go out at Bramble's limit, a few at a time, not in a flood.

### Setting each address's limit {#lane-limits}

A limit of {{endpoint_cap}} caps a healthy address too. Answering in {{avg_latency_s}}, it can take at most {{endpoint_max_rate}}.

One Oxbow address gets {{hog_endpoint_rate}} at the busiest hour, which fits, but not by much.

Each address gets its own limit instead, from its own rate and how long it takes to answer. That's Little's law again, with room to spare. A customer with a busy address can ask for more.

A customer with thousands of hanging addresses could still hold {{endpoint_cap}} on each of them. Each customer needs a cap on its total too. But its addresses sit in many parts, so no one owner sees the total. We split the customer's cap into a share for each owner, by how many of its addresses that owner holds.

How long does Oxbow's backlog take to clear? A parked job waits at most {{park_cap_min}}, so all of them come back soon after Oxbow answers again. Its limits then let jobs out far faster than new ones arrive. An hour of backlog clears in about {{hog_catchup_h}}.

That short cap has a price. An hour into the hang, re-parking Oxbow's jobs writes about {{park_writes}} to the retry store. A longer cap writes less, but leaves the backlog waiting after Oxbow is back.

### A worker or scheduler that stops halfway {#half-done}

A worker can stall instead of dying, say on a long pause or a slow disk. An owner renews its part's lease with a heartbeat, a short message sent every second or so. A worker waiting on a slow answer still sends heartbeats, so it keeps its part however long the answer takes.

A stalled worker sends none. Its lease runs out after {{lease_s}}, and another worker takes the part. That's also how long jobs wait when an owner dies.

{{figure: stalled-worker}}

The stalled worker may still have requests open. So for a moment, Bramble can see twice its limit: the requests the old owner still has open, plus the new owner's. A worker checks its lease before it starts any request, so twice is normally the most. A stall can land between the check and the send, though, so it isn't a promise.

A scheduler can die after putting jobs back and before deleting their rows. Its leases run out, and another scheduler queues the same jobs again. Each copy is the same delivery. The worker that takes it finds the record done, or sends a repeat that Bramble drops by its event id.

### Rotating a secret {#rotate-secret}

A customer rotates its secret, perhaps after a leak. For a while, the old and new secrets are both valid. We sign each request with both, and send both signatures.

The customer accepts either, then retires the old one. A leaked secret is retired at once, and the customer accepts only the new one. Secrets live in their own store, encrypted, and workers read them only to sign.

### An address that points inside our network {#inside-address}

A customer could register an address that leads to one of our own machines. Our workers would then post from inside our network, past its outer walls. That's **server-side request forgery**.

So at send time, we look up the network address the name leads to, and refuse private and internal ones. Then we connect to the address we checked, not the name, since a name can change where it leads between the check and the send. And we follow no redirects, answers that send us on elsewhere, since one could lead inside.

### Resending an event whose body is gone {#old-resend}

Bramble tries to resend a delivery from three weeks ago. Its tries are still there, kept for {{attempt_keep_days}}. But the body was dropped after {{payload_retention_days}}.

So the portal shows the tries, says the body is gone, and offers no resend. A customer who needs to go further back can keep events on its own side when they arrive.

### A customer who needs events in order {#in-order}

We don't promise order. Retries on their own change the order: a failed event comes back after later ones. Parking does too.

A customer who needs order gets an ordered list for each address, kept in a store. Its owner sends only the head of the list, and the next only once the head succeeds. Only the head is retried, and nothing behind it is parked.

The cost: one stuck event holds up every event behind it, for up to the whole retry window. Most customers do better with a time on each event, and ignore anything older than what they hold.

### What breaks first, and a sender that floods us {#breaks-first}

Watch these, each with a number on a dashboard:

- Many addresses slowing at once. Watch open connections against the fleet's {{fleet_slots}}.
- One customer's backlog: parked jobs for each customer.
- The schedulers falling behind: rows past their due time.
- The attempt log's growth, our biggest store.
- Receivers that don't drop repeats. Watch for customers who report things done twice.

One sender can flood us too. So each sender gets a limit on how fast it may post, with a clear "slow down" answer so it backs off and tries later. That limit is about ingest, so keep it apart from the limits on delivery.
