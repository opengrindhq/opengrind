## The question {#question}

A company sells an API that summarises documents. Many customers share it, and each pays for the words it writes. Every customer has a plan, which says how much it may call, and a cap, the most it will spend in a month. Design the layer in front of the API. It lets each call in or refuses it, and it counts what each customer owes.

{{figure: question}}

Here's one problem to keep in mind. Maple, a small software firm, has 10 cents left under its cap. Five calls start at the same moment. Each may cost up to 4 cents, and we learn the real cost only when a call finishes. How many of them may run? Step 5 answers it.

{{figure: ten-cents@five-calls}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What does a plan say? | A steady rate, a burst after a quiet spell, how many calls may run at once, and a monthly cap the customer sets. The standard plan is {{plan_rate}}, with a burst of {{plan_burst}}. |
| When do we know what a call costs? | When it finishes, since we charge for the words it writes. But each call can be told the most words it may write, so its cost has a top: {{max_cost}}. A call that fails on our side is free. |
| How strict is the cap? | Strict. Nobody is billed above it. If calls slip past, we pay for them. The rate can be a little loose for a moment. |
| How long may the check take? | At most {{check_budget}}, even for the slowest 1% of calls. A typical call takes {{call_s}}. |
| Do customers send a call again when they get no answer? | Yes. We can require a request id on every call, and our client library already repeats the same one. |
| How fresh must the usage page be? | A couple of minutes old is fine, if the page says so. |
| May we refuse calls when our own layer breaks? | A few seconds of "try again" is better than calls nobody pays for. |

So the layer has four jobs:

- Let in or refuse each call, by its customer's rate, calls at once and monthly cap.
- Bill every answered call once, and never above the cap.
- Keep one customer's heavy work from taking the API away from the others.
- Show each customer what it has used and what it costs, minutes after the calls.

We're not building payments, tax, sign-in or API keys. Each call arrives with a key that names its customer. An answer is sent whole, not word by word. And we start with one region.

## The numbers that matter {#numbers}

Five numbers decide the design.

- **{{peak_calls}} at the busiest hour.** One machine can't check them all. Once there are many, no single one sees all of a customer's calls.
- **{{check_budget}} for the check.** That's room for one trip to a store in memory nearby, not for a chain of trips.
- **{{harbor_heavy}} at once from one customer.** Harbor, a large insurer, sends {{harbor_rate}}. When its documents get long, each call runs for {{heavy_call_s}} instead of {{call_s}}. The whole API has room for {{api_room}}.
- **{{harbor_updates}} to one database row.** That's what Harbor's calls need if the database checks its money on every call. It's more than one row takes.
- **{{month_records}} in a month.** That's Harbor alone, if it kept its full rate. It's too many to add up each time someone opens the usage page.

{{all-numbers}}

## Step 1: Hold each tenant to its plan's rate {#plan-rate}

A broken script at Maple sends {{script_rate}}. Its plan allows {{plan_rate}}, and nothing in front of the API stops it.

> Think first: The plan says a steady {{plan_rate}}, and {{plan_burst}} at once after a quiet spell. What do we count for each customer?

Put a gateway in front of the API: one server that every call passes through. We call a paying customer a **tenant**. The gateway finds the tenant from the call's key. It reads the tenant's plan from a database, and keeps a copy in memory.

For each tenant, the gateway keeps a **token bucket**: a store of tokens that refills at a steady rate. Maple's bucket holds up to {{plan_burst}} tokens, and refills at the plan's rate. A call takes one token. With no token left, the call is refused with a 429, the standard "too many requests", and a time to try again.

{{figure: bucket}}

Maple's bucket is full when the script starts. In the first second {{first_second}} get through: the ones saved up, and the ones that second adds. From then on only the refill gets through, as {{fig:bucket}} shows. Harbor has its own bucket, so nothing changes for it.

| Option | Verdict |
|---|---|
| Count calls in each clock second | Works at a cost: a tenant that was quiet for a minute gets no burst, and two seconds' worth can land around one tick |
| A token bucket | Our pick: its two numbers are the two numbers in the plan |

It costs a few numbers in memory for each tenant. When the gateway restarts, every bucket is full again, so a tenant may get one extra burst.

One gateway can't carry {{peak_calls}}, though. And if it stops, the API is gone for everyone.

## Step 2: Share one count across every gateway {#one-count}

The peak needs {{gateways}}. A load balancer, which spreads calls over servers, sits in front of them. So each gateway sees only {{script_share}} of the script's calls. That's under the plan's rate, so none of them refuses, and the whole script gets through.

> Think first: Maple's calls now land on {{gateways}}, each with its own bucket. How many calls a second can Maple send, and what do we change?

With a bucket on each, Maple's real limit is {{split_rate}}. The gateways need one count between them.

| Option | Verdict |
|---|---|
| Give each gateway an equal part of the rate | Breaks: a tenant with few connections lands on one gateway, and gets a twentieth of its plan |
| Send all of a tenant's calls to one gateway | Works at a cost: no trip is needed, but Harbor's whole traffic sits on one gateway, and buckets move whenever a gateway is added or lost |
| One store that every gateway asks | Our pick |

So the buckets move out of the gateways into a quota store: a store in memory, such as Redis. For each call, the gateway makes one trip to it. The store refills Maple's bucket by its own clock, checks it, and takes a token.

{{figure: gateway-counts@shared}}

The refill, the check and the take are one **atomic step**: nothing else can come between them. If a gateway read the count and then wrote it back, two gateways could both take the last token.

The trip stays inside our region. It takes {{check_ms}} for the slowest 1% of calls, inside the {{check_budget}} we have.

The cost: every call waits for that trip, and none gets in without the store. One node, meaning one machine of the store, takes {{store_node_steps}}. Step 3 adds a second step to every call, which leaves too little to spare. So we split the store by tenant over {{store_nodes}}, each with a copy. All of a tenant's counts stay together on one node.

A rate counts how often calls arrive. It says nothing about how long each one runs.

## Step 3: Limit how many calls run at once {#at-once}

One afternoon Harbor's documents get long. It keeps to its rate of {{harbor_rate}}, but the API fills up, and everyone's calls slow down.

> Think first: Harbor stays exactly at its rate, but each call now takes {{heavy_call_s}}. How much of the API does it hold, and what limit stops that?

Calls running at once are the rate times the time. When each call takes {{call_s}}, Harbor has a thousand running at any moment. When each takes {{heavy_call_s}}, it has {{harbor_heavy}}.

{{figure: room}}

The API can run {{api_room}}. A normal peak leaves {{spare_room}} of that spare. Harbor's long calls are 19,000 more than usual, so they take all the spare room and still want more.

So each plan also says how many calls may run at once. That's a **concurrency limit**. The quota store keeps the count next to the bucket. In the same atomic step that takes a token, the call takes a slot. If either is missing, it's refused and takes neither. When the call ends, the gateway gives the slot back.

Harbor's limit is {{harbor_at_once}}. Now its long calls take a thousand of the spare slots and no more. The rest get a 429.

A gateway can die before it gives a slot back. So each slot frees itself after {{call_limit}}, the longest a call may take. The API stops a call that reaches that limit.

It costs Harbor something: with long calls, it gets only a tenth of its rate. And the gateway now talks to the store twice, before the call and after it. Only the first trip makes the caller wait.

Each tenant now has a limit. But we sell more slots than the API has.

## Step 4: Share the API when it is full {#take-turns}

On the last afternoon of the quarter, all {{large_tenants}} send long documents. Each keeps to its limit of {{harbor_at_once}}. Together they want {{sold_slots}} at once, and the API can run {{api_room}}.

> Think first: Every tenant is inside its limits, and the API is still full. Maple sends one call. Who should get the next free slot?

Calls must wait now, so the order matters. Take a tiny server with four slots. Harbor runs four calls there and has three waiting. Then one call from Maple arrives. In order of arrival, Maple waits for three of Harbor's calls to start first.

{{figure: turns}}

So each API server keeps a line for each tenant. When a slot frees, it goes to the waiting tenant that is using the least of its share. This is **fair queuing**. Maple has nothing running, so in {{fig:turns}} its call goes next.

A tenant's share comes from its plan. Harbor pays for ten times Maple's limit, so it gets ten times the slots while both have calls waiting. When Maple has none, others use its share.

| Option | Verdict |
|---|---|
| Sell no more slots than the API has | Works at a cost: nobody waits, but tenants seldom use their whole limit, so most of the servers stand idle |
| Keep some servers for each large tenant | Works at a cost: Harbor's servers do nothing on its quiet days |
| A line for each tenant, and the smallest share goes next | Our pick |

A real server runs {{server_slots}} at once. Even when it's full of {{heavy_call_s}} calls, a slot frees every {{slot_free_s}} on average. A call that has waited {{queue_wait}} is refused with a 503, "busy, try again", and costs nothing.

The cost: a running call is never stopped, so even the next in line waits for a slot. Each server knows only its own calls, so shares are right on average, not exactly. And if the API stays full, tenants above their share are slow until we add servers.

The API is safe. But no part of the design knows what a call costs, and Maple has set a cap.

## Step 5: Hold the most a call can cost {#hold-first}

Back to the problem from the start. Maple has 10 cents left, and five calls start together. Add each cost when its call finishes, and all five see 10 cents free. All five run, and they come to 15 cents.

> Think first: Maple has 10 cents left. Five calls start at once, each costing up to 4 cents, and we learn the real cost at the end. How do we keep Maple under its cap?

{{figure: ten-cents@at-finish}}

Do with money what step 3 did with slots: take it before the call, and give back what wasn't used. Setting money aside like this is an **authorization hold**, or a hold for short. A hotel does it with your card.

The database keeps a row for each tenant and month, with its cap, what's spent and what's held. One `UPDATE` checks and holds in a single step, so two calls can't both take the last cents.

```sql
-- before the call: hold 4 cents, only if they fit under the cap
UPDATE tenant_month SET held = held + 4
WHERE tenant = 'maple' AND month = '2026-06'
  AND spent + held + 4 <= cap;

-- after the call: it cost 3 cents
UPDATE tenant_month SET held = held - 4, spent = spent + 3
WHERE tenant = 'maple' AND month = '2026-06';
```

If the first `UPDATE` changes no row, the call doesn't fit. It's refused with a 402, "payment required", so Maple can tell the cap from the rate. A call that is let in carries the most words it may write, so the API can't go past the hold.

{{figure: ten-cents@held}}

Two calls hold 8 cents, and the other three are refused. The two finish at 3 cents each, so 6 are spent and 4 are free. One more call fits, and costs 3. Now 9 are spent, and the last cent buys nothing.

How bad was counting at the finish? It goes over by at most the calls Maple can run at once: {{maple_at_once}} at {{max_cost}} each, or {{finish_over}}. That's small against a cap of 500 dollars. But some tenants set a cap of 20 dollars, thousands may be near theirs, and we pay for whatever slips past.

There are two costs. Near the cap, we refuse calls that would have fitted. And the check is now two trips, since every call waits for a write to the database too.

For Maple, that's fine. Harbor has only one row too, and there the wait alone can break the {{check_budget}}.

## Step 6: Take money from the database in larger pieces {#hand-out-credit}

Harbor's calls each write its row twice, so they need {{harbor_updates}}. A write locks the row for {{row_commit_ms}}, until a second machine has it too. So writes to one row go one after another, and the row takes {{row_updates}}.

> Think first: Harbor's money sits in one database row that takes {{row_updates}}. Its calls need {{harbor_updates}}. How do we keep the cap strict?

{{figure: row-writes}}

| Option | Verdict |
|---|---|
| Split the database by tenant over more machines | Breaks: all of Harbor's writes still go to one row |
| Split Harbor's money over eight rows | Works at a cost: the writes fit, but near the cap one row is empty while another has money, and each call still waits for the database |
| Keep the balance only in the quota store | Breaks: its copy runs a few milliseconds behind, so when a node stops, its last holds are forgotten |
| Hand the quota store a piece of the money at a time | Our pick |

The database gives Harbor's quota node {{lease_dollars}} of credit, good for {{lease_life}}. That's a **lease**: a piece of the tenant's money that one holder may use for a limited time. The database counts it as spent when it hands it out, and hands out only what still fits under the cap.

{{figure: lease}}

Holds now come out of the lease, inside the quota store, in the same atomic step as the token and the slot. So the check is one trip again. When a call ends, the unused part of its hold goes back into the lease.

A busy tenant's next lease is fetched before this one runs out. Once the last call of the old lease has ended, the quota node reports what was spent. The rest goes back under the cap.

A lease belongs to one month. It ends at midnight UTC at the latest, by the quota node's clock, and July's calls need a July lease.

How often does Harbor's row get a write now? Even if every call costs the most it can, a lease lasts {{harbor_lease_s}}. So the row gets a write or two every few seconds.

The cap still holds, by a short chain. All leases fit under the cap, all holds fit in their lease, and no call costs more than its hold.

The costs are at the edges:

- The database's "spent" runs a lease or two ahead of the truth.
- A lowered cap stops new leases at once, but the open one runs on for up to {{lease_life}}.
- The first call after a quiet minute finds no open lease. That one call waits for the database, and can miss our time limit.

A tenant with less than {{lease_dollars}} left gets a lease of whatever is left.

We now know how much money is left. We don't have a list of the calls that used it, and an invoice needs one.

## Step 7: Write down each call before answering it {#record-first}

An API server sends Maple its summary. Then it dies, before it writes down what the call used. Maple has its answer, and we have nothing to bill.

> Think first: A machine can die between any two steps. Which should happen first, the answer to Maple or the record of what it used?

Turn the order around: the record first, the answer second. The API server knows how many words it wrote. Before the answer leaves, it writes a usage record to a **durable log**, such as Kafka. That's a list that only grows, kept on three machines, so losing one loses nothing.

{{figure: who-knows}}

A record looks like this:

```json
{"tenant": "maple", "request_id": "M8", "let_in": "2026-06-26T14:05:02Z",
 "words": 300, "price": "1 cent per 100 words", "cost_cents": 3,
 "lease": "maple-2026-06-0412"}
```

The answer goes out only when the log says "saved".

A log write can also get stuck and land much later, when the caller has long given up. So a record has a deadline. The log stamps each record with the time it was saved. It counts only if that's within {{call_limit}} of the call being let in. After that no answer goes out, and the call is free.

| Option | Verdict |
|---|---|
| Count from the gateways' access logs | Breaks: a line is written after the answer, on one machine's disk, and is lost with that machine |
| Add each call to a running total | Breaks: a total can't show Maple which calls it paid for, and a wrong one can't be worked out again |
| One record for each call, saved before the answer | Our pick |

Each call waits a little longer: {{log_ms}} for the slowest 1%, on a call that takes {{call_s}}. If a server dies before the record is saved, the work is lost and nobody is billed. We pay for it. And if the log can't be written at all, no answer goes out, and callers see a 503.

Every answered call now has a record. But a record can be saved, and its answer lost on the way.

## Step 8: Bill a resent call once {#same-id}

Maple's call M7 ran and its record was saved. Then the connection dropped, and the answer was lost. Maple's client sends the call again. It runs again, and now there are two records for one summary.

> Think first: Maple got no answer, so its client sends the call again. The first one did run and was recorded. How do we bill it once?

Only the client knows that the second call is the first one again. So it puts a request id on each call, and repeats that id when it tries again. That id is an **idempotency key**: many copies, one effect. An id made by our gateway wouldn't help, since the second copy would arrive as a new call.

The quota store looks at the id first, in its atomic step:

- **A new id** is marked as running. The call takes its token, its slot and its hold.
- **A copy of a running call** takes nothing, and is told to ask again shortly.
- **A copy of a finished call** takes nothing either. The gateway sends the saved answer.

The API server saves each answer under its id, just before it writes the record. So an answer that was billed can be fetched again.

{{figure: resend}}

When M7 comes again in {{fig:resend}}, its id is marked as finished. Maple gets the saved answer, with no new hold and no new record.

The log can still hold two records for M7. A server that hears nothing back from the log writes its record again. Or a mark is lost with its node, and the call runs twice. So the record carries the id too, and whoever counts records counts each id once.

Ids and answers are kept for {{resend_h}}. After that, an id counts as a new call. The answers of one busy day can reach {{answers_day}}, so they go in a store on disk that drops them by age, not in memory.

The cost is that store, and a call without an id is refused. If the server running a call dies, the id stays marked until its slot frees, after {{call_limit}}. Until then the client is told to wait, and then the copy runs.

The log now has everything an invoice needs. But Maple can't see any of it.

## Step 9: Show each tenant what it has used {#minute-totals}

Harbor opens its usage page to see the month so far. The log can hold {{month_records}} from it. Adding them up on every page load means reading billions of records.

> Think first: Harbor wants its spend this month, now. The log has {{month_records}} from it. What do we keep so that the page is quick?

A worker we call the meter reads the log as it grows. For each tenant, it keeps one row a minute, with that minute's calls, words and cost. Small totals built ahead of time from many records are a **rollup**. A month is at most {{month_minutes}} for each tenant, so the page adds them up quickly.

{{figure: usage-page}}

The log is split by tenant, so every copy of an id reaches the same meter. It remembers each id for {{resend_h}}, and counts it once. In {{fig:usage-page}}, the second M8 is skipped.

| Option | Verdict |
|---|---|
| Add up the records when the page opens | Works at a cost: a database built for sums can do it, at billions of records a load for the largest tenants |
| Show what the quota store has taken from the leases | Breaks: it counts holds for running calls, so the number goes down as they finish, and it can't say which days or calls it was |
| Totals for each minute, built from the log | Our pick |

A call counts in the minute it was let in. Its record may come up to {{call_limit}} later, so a minute isn't complete until that long after it ends. The page says how far it has counted. On 26 June, Maple's says "$430, up to 14:05".

So the page runs about {{page_lag}} behind. That's fine for reading, and wrong for refusing. At its full rate, Maple could spend {{lag_over}} in that time. So the cap never reads these totals. It uses the leases.

And the leases sit in the memory of one quota node, and nodes stop.

## Step 10: Keep the cap when a quota node stops {#node-stops}

Go back to Maple's last 10 cents, now all in one lease. Two calls hold 4 cents each. Then their quota node stops. Its copy runs a few milliseconds behind, and has seen only the first hold. It shows 6 cents free. Let one more call in, and the three can cost 12.

> Think first: The quota node with Maple's lease stops, and its copy missed the last hold. What may the copy do about money?

A copy taking over for a machine that stopped is a **failover**. This copy takes over, but it doesn't trust the lease it was copied. It asks the database for a new one.

{{figure: copy-behind}}

The database still counts the whole old lease as spent. So what it hands out now is money that no lost hold could have touched. That holds even if the old node is only cut off, and still running. It can spend its own lease and nothing more.

The old lease is settled later, from the records:

1. The lease takes no new holds after its {{lease_life}}. Its last call's record counts only if it was saved within {{call_limit}} of that.
2. Once the meter has read the log past that time, no more can come. A meter that is behind settles later, but never wrongly.
3. The meter adds up the records that name the old lease. The database puts that sum in place of the whole lease, and the rest is free again.

Maple's two calls cost 3 cents each. So the lease settles at 6, and 4 cents are free.

| Option | Verdict |
|---|---|
| Let the copy carry on from the holds it has | Breaks: the newest holds are missing, so their money is used twice |
| Let every call in, unchecked, until the copy is ready | Works at a cost: nobody is refused, but one node's calls can cost up to {{open_cost}} in that time, and we pay for any that pass a cap |
| Refuse for a few seconds, then start from a new lease | Our pick |

For about {{failover_s}}, until the copy takes over, the tenants on that node get a 503, "try again". A tenant near its cap may wait longer, since its last money can sit in the old lease for about {{lease_stuck}}. Buckets and slot counts can be a few calls out for a moment, which we agreed is fine.

The month ends tonight, and an invoice can't change once it's sent.

## Step 11: Work out the invoice from the records {#close-month}

It's midnight on 30 June. One of Maple's calls started at 23:59:50 and is still running, so the page's total isn't final. And that total was added up once, by one worker. If it ever skipped a record, nothing would show it.

> Think first: It's midnight on 30 June. The usage page has a total for Maple. Can we send it as the invoice?

Don't bill from the live totals. Wait until June can't change, then count it again.

First, which month is that late call in? A call belongs to the month whose lease paid for it. Maple's was let in on a June lease, so it's a June call, even though it ends in July. No June lease runs past midnight, and a record counts only within {{call_limit}} of its call. So a minute after midnight, June is fixed.

{{figure: month-end}}

The log's records are also kept as files, in cheap storage for large files. The month closes {{close_h}} after midnight, once the files that hold that last hour are complete. Then the invoice job reads June's records and counts them again.

```sql
-- June, counted again from the files
WITH counted AS (
  SELECT *, LAG(saved_at) OVER (PARTITION BY tenant, request_id
                                ORDER BY saved_at) AS copy_before
  FROM record_files   -- from 31 May on: an id is good for 24 hours
  WHERE saved_at <= let_in + INTERVAL '60 seconds'
)
SELECT tenant, SUM(cost_cents)
FROM counted
WHERE lease_month = '2026-06'
  AND (copy_before IS NULL OR copy_before < saved_at - INTERVAL '24 hours')
GROUP BY tenant;
```

It leaves out records that came too late, and keeps the first record of each id. Each cost uses the price written in the record, so a price change can't rewrite June.

Then it compares its sum with the minute totals, and with the cap. Checking two separate counts against each other is a **reconciliation**. If they agree, the invoice goes out. If not, a person looks first.

The cost: invoices go out hours after the month ends, and we keep every record. Until then the page calls June "not final". An invoice that was sent never changes. A mistake found later goes on the next one, as a line of its own.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is one call on 26 June, end to end.

{{figure: flow-call}}

1. Maple's client sends call M8 with its key and its request id to a gateway.
2. The gateway finds Maple's plan in memory, and makes one trip to Maple's quota node.
3. In one step, the node marks M8 as running, takes a token and a slot, and holds 4 cents of Maple's lease.
4. The gateway sends the call to an API server, with the most words it may write. The call waits in Maple's line if the server is full.
5. The API server writes the summary, saves the answer under M8, and writes the usage record to the log.
6. The answer goes back to Maple.
7. The gateway tells the quota node the call cost 3 cents. The slot is free, and 1 cent goes back to the lease.

The second takes that record to the page, and to the invoice.

{{figure: flow-month}}

1. The meter reads M8's record, sees the id for the first time, and adds it to the minute it was let in.
2. The usage page adds up Maple's minutes, and says up to which minute it has counted.
3. The log's records are also kept as files.
4. {{close_h}} after the month ends, the invoice job counts the files again, one record per id.
5. It compares its sums with the minute totals and the cap, and sends the invoice.

Here's what each store holds, and what happens when it stops.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: the cap under calls that start together, and the records behind the invoice. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what a plan says, when a cost is known, how strict the cap is |
| 8 | Steps 1 and 2: a bucket for each tenant, and one shared count |
| 8 | Steps 3 and 4: calls at once, and turns when the API is full |
| 12 | Steps 5 and 6: holds, then leases |
| 12 | Steps 7 to 11: records, resends, the page, a lost node and the invoice |

Say early that the rate and the cap are different problems. The rate may be a little loose. The cap may not, and it needs a cost nobody knows yet.

Expect a push on one of these. Each is answered under Go deeper.

- A gateway dies in the middle of a call. What happens to the slot and the money?
- The check can't be made. Do you refuse, or let calls in?
- A customer is refused at the cap, but its page shows money left. Why?
- The usage log stops. What do callers see?
- How do you run this in two regions with one cap?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one gateway and a count for each tenant, and let each problem break it.

1. A script that never stops: a bucket for each tenant.
2. Many gateways: one shared count, changed in one step.
3. Long calls: a limit on how many run at once.
4. A full API: a line for each tenant, and the smallest share goes next.
5. Calls that start together: hold the most each can cost.
6. One busy row: hand out the money in leases.
7. A server that dies: save the record, then answer.
8. A call sent again: one id, counted once.
9. A page over billions of records: a row a minute.
10. A lost quota node: a new lease, and the old one settled from the records.
11. An invoice that can't change: wait, count again and compare.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### A gateway dies in the middle of a call {#lost-finish}

The gateway tells the quota node when a call ends. If it dies first, nobody does.

{{figure: lost-finish}}

The slot frees itself after {{call_limit}}. The money can't simply come back then, because the call may have run and cost something. So a hold with no finish counts at its most. Its lease is settled from the records, just like a lost node's. If a record names the call, that's what it cost. If none does, the call was free.

The same rule covers a server that can't tell whether its record was saved. It sends no answer, and reports no cost. The records decide.

A finish can also come late, or twice. Each one names its request id, and the first removes the hold. After that there's nothing left to change.

### When the check can't be made: refuse or let in? {#open-or-closed}

The gateway waits {{check_budget}} for the quota store, then gives up. What it does next differs for the rate and the cap.

For the rate, letting calls in is fine for a few seconds. Each gateway keeps a small bucket of its own for each tenant, so the API stays protected.

For the cap, letting calls in means we may pay for them. One node's calls can cost up to {{open_cost}} before its copy takes over. We refuse with a 503, because we agreed that's better than unpaid calls. A product that sells uptime might let in tenants whose last known spend was far from their cap, and accept the bill.

The database can stop too. Then no new leases come. Open ones run on, so busy tenants notice within seconds, and quiet ones within {{lease_life}}. A second machine has every write, so the database is usually back sooner than that.

### Changing a cap, a plan or a price {#change-plan}

A raised cap works on the next lease. If Maple is being refused, the quota node asks the database again every few seconds, so it notices.

A lowered cap stops new leases at once, and the open one runs out within {{lease_life}}. Calls that already ran are still owed.

Warn before the cap, not at it. When the database hands out a lease that takes a tenant past 80% of its cap, it sends one mail.

Each plan has a version number, and a gateway sends its version with each check. If the quota store has seen a newer one, it answers "read the plan again".

A price stays the one from when the call was let in, and is written in the record.

### When the page and the refusals disagree {#page-moves}

Maple is refused at its cap, but the page shows 40 cents left. Both are right. The page runs about {{page_lag}} behind, and some money is held for calls that are still running. So the refusal says so: "500 dollar cap reached, counting calls in progress".

How does the meter know a minute is complete? Once a second, the log itself gets a tick in every part. When the meter reads a tick saved more than {{call_limit}} after 14:05 ended, no record for 14:05 can still count.

{{figure: complete-through}}

If the page reads from two copies of the totals, a refresh can show a smaller number. So the browser sends back the minute it last saw, and a copy that is behind that minute isn't used.

A meter that restarts must not count twice. It saves its rows, the ids it has seen and its place in the log in one transaction. So after a restart it carries on from exactly there.

### When the log stops, and when answers stream {#log-stops}

The log keeps each record on three machines, and says "saved" once two have it. Losing one changes nothing.

If two are gone, no record can be saved, so no answer may go out. Calls that were running get a 503 and cost nothing. Gateways refuse new calls early, before the API does work nobody can be billed for. Answering anyway would cost us every call's price until the log is back.

Suppose answers were sent word by word, as they're written. Then one record at the end is too late, since most of the answer has already gone. The server saves a record for each piece before that piece goes out, with the piece's number beside the id. A caller who hangs up half way pays for the pieces sent.

### Sizing the quota store, and floods {#store-size}

Each call takes two steps, one before it and one after. At the peak that's {{store_steps}}, against the {{store_node_steps}} one node takes. One node could just carry it, with nothing left for a flood or a restart. Over {{store_nodes}}, each runs at a fifth of what it can take.

Ids need the memory. If the peak lasted all day, a day of ids would take {{marks_node}} on each node. That still fits on one machine.

A script that ignores its refusals still costs a trip each time. So when a bucket is empty, the gateway remembers it until the retry time, and refuses by itself. The worst flood then costs the store one trip per gateway for each retry time, not one for each call.

### How much of the API to promise {#how-much-to-sell}

Add up what each plan is sure of when everything is full. That must fit in the API with one group of servers lost, at the peak. The limits on calls at once can add up to more, because tenants seldom use them all together.

How much more? Watch how long calls wait in tenants' lines. If the slowest 1% wait more than a second on an ordinary day, we've sold too much. Add servers, or lower the limits of new plans.

### Several regions, one cap {#regions}

Each region gets its own quota store, so the check stays short. The money keeps one home. Each region's store takes leases from the tenant's one row, in its home region.

{{figure: regions}}

A far region asks earlier for its next lease, since the trip is longer. Near the cap the leases get smaller, so one region doesn't hold the last money while another refuses calls.

The rate is split by where calls arrive, and moved every few seconds. For a moment, a tenant can get a little more or less than its plan. An id is checked only in the region that ran it, so a client sends its resend to the same region. The records of all regions still meet in one meter, which counts each id once.

A region cut off from the home row runs on its open leases, then refuses billable calls until the link is back.
