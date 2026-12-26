## The question {#question}

Ravi taps Pay in a shop's app at 14:05. It usually takes 300 ms. This time it takes 2,100 ms. Behind that one tap, five services called each other before he got an answer.

Tova is the engineer on call. She has to say which service took the time. Design the system that lets her follow one request through every service, and see where the time went and what failed.

{{figure: question}}

We'll follow Ravi's checkout the whole way. Real requests here cross dozens of services. His is a small one, so we can draw all of it:

- the **Gateway**, the first server every request reaches;
- **Checkout**, which runs the purchase;
- **Stock**, which holds the item;
- **Payment**, which is ten years old, and charges the card;
- **Fraud**, which Payment asks whether the charge looks safe.

A sixth, **Email**, sends the receipt later.

## What we're building {#scope}

Two words first. A **trace** is everything recorded about one request. A **span** is one service's record of one call it handled: when it started, and how long it took. So a trace is made of spans.

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How much slower may tracing make a request? | Not so anyone could notice: well under a millisecond on a usual request. And if tracing breaks, the shop must not. |
| Do we have to keep every request? | No. We want the slow and the failing ones, and a few ordinary ones to compare them with. |
| How big is this? | {{peak_requests}} at peak, about half that on average. A usual request makes {{spans_per_request}}. |
| Can we change every service? | Most can take a shared library in their next release. A few are old, and nobody wants to touch them much. |
| How soon must a trace be there to look at? | Within a minute or so of the request ending. Keep it for two weeks. |

So the system must join what every service did for one request into one trace. It must keep the slow and the failing requests, with a small sample of the rest. And engineers must be able to open one trace, or search for slow and failing ones.

We're not collecting log lines, drawing dashboards or waking anyone up. We're also not finding which line of code inside a service was slow.

## The numbers that matter {#numbers}

Three numbers decide most of this design.

- At peak the services make {{span_rate}}. One machine can't receive that, so we need many.
- A whole day of spans is {{bytes_day}}. Nearly all of it describes requests nobody will ever look at, so we keep a small part.
- About {{failing_share}} of requests fail somewhere. That's so few that we can afford to keep every one of them.

{{all-numbers}}

## Step 1: Find every record of one request {#trace-id}

Ravi's checkout touched five services. Each wrote down how long its part took, in its own log, among thousands of other requests in the same second. Nothing says which lines are his.

> Think first: Five services each logged their part of Ravi's checkout. How does Tova find the lines that are his?

{{figure: one-id@no-id}}

Matching the lines by time won't work, because thousands of requests cross the same services at the same moment. Matching by customer won't either. Ravi's app sends several requests at once, and he may tap twice.

So give the request an id at the door. The Gateway makes a long random number, the **trace id**. It sends the id in a header, a labelled line that travels with a call. Each service puts the same id on the calls it makes.

We'll write Ravi's as 7f3a, its last four characters. Here are the same logs, with each line carrying its request's id.

{{figure: one-id@with-id}}

Now each service writes one record for each call it handles, to a shared trace store. For now that store is one database table. A record holds the trace id, the service, the start, how long it took, and whether it failed. The Gateway's record also names the kind of request, here a checkout.

The receipt page shows Ravi the id as a short code, and he sends it to support. Tova types it into the trace viewer, a web page that asks the store for every record with that id.

No central server hands the ids out. A random number of 128 bits is as good as unique, and asking a server would add a call to every request.

The cost is work in every service: read the header, send it on, write a record. And Tova now has a pile of records that don't say who called whom.

## Step 2: See who called whom {#parent-span}

Tova sorts Ravi's records by start time, and they make no sense. Fraud appears twice, and its first record starts 10 ms before he tapped.

> Think first: Sorted by start time, Fraud seems to begin before Ravi tapped. What should each record hold so we can rebuild what happened?

{{figure: tree@by-clock}}

Fraud's server has a clock that runs 100 ms behind. Keeping every clock in step isn't the answer. Real clocks drift apart by more than a short call takes. And even perfect ones can't say which of two calls, running at once, made a third.

So let every record say who called it. A service gives its span an id of its own. When it calls another service, it sends that span id beside the trace id. The other service saves it as its **parent span**.

Why not just save the caller's name? A service called twice in one request has two spans with the same name. The name can't say which one made the call.

{{figure: tree}}

The parents turn the pile into a tree, whatever the clocks say. In {{fig:tree}}, both Fraud records hang under Payment. They have the same service and the same parent, but different span ids.

The lengths are right too, because one clock measured both ends of each span. So the trace viewer draws each span as a bar under its caller. Fraud can't have worked outside the call that asked it to. So the viewer slides its two bars to the right until they fit inside Payment's.

{{figure: waterfall}}

Now {{fig:waterfall}} answers Tova's question. Payment waited for Fraud, gave up after 1,000 ms, and asked again. The two calls to Fraud cover nearly all of Ravi's wait.

How do we know that Payment gave up? Each service also notes, in its own span, every call it makes: when the call went out, and when the answer came or that it gave up. That matters most when Fraud is dead. A dead service writes no span, so Payment's note is the only sign of the failed call.

The cost is one more id in the header and one more in each record. And a bar from another machine is placed by a good guess, not exactly.

For now, we've supposed that every service passes both ids on.

## Step 3: Keep the trace whole across every service {#carry-context}

Payment doesn't pass them on. It's ten years old, and drops headers it doesn't know. So Fraud gets no trace id and starts a new trace. The slow part of Ravi's checkout is missing from his.

> Think first: Payment is old and drops the header. What happens to Ravi's trace, and what's the least we can change?

{{fig:hops}} shows three things Payment may do with the ids.

{{figure: hops}}

1. It passes them on and records its own span. The trace is whole.
2. It only passes them on. There's a gap, and Fraud hangs under Checkout, its nearest recorded caller.
3. It drops them. There are two traces, with nothing to join them.

A gap is a small loss. A split trace is nearly useless. So passing the ids on matters more than recording.

The two ids together are the context, and handing them on with every call is **context propagation**. No team should write that by hand, so a shared library does it. It wraps the code that makes calls and takes them. When a service hands work to another thread, the library hands the context over too.

A queue needs care. Checkout puts a message on a queue, a waiting line that Email works through later. There's no call to carry a header, so the library writes the context into the message itself, as two extra lines.

```text
trace: 7f3a
parent: the id of Checkout's span
```

All the libraries use one agreed format, so services in different languages understand each other.

Payment can't take the library. So what's the least we can do there?

| Option | Verdict |
|---|---|
| Only a proxy beside it: a small program its calls pass through | Breaks: with many requests inside Payment at once, the proxy can't tell which call in caused which call out |
| Rewrite Payment to use the library | Works at a cost: the best trace, once someone has the time |
| A few lines that copy the header, and a proxy beside it | Our pick |

The few lines copy the header from the call Payment received to the calls it makes. The proxy times each call that comes in, and records that as Payment's span. It also puts that span's id in the header before handing the call on.

Payment's own calls go out through the proxy too. The copied header tells it which span each one belongs to, so it can note when the call went out and how it ended. So Payment is timed at both ends, and Fraud hangs under it.

The cost is a library in every service, kept current in every language the company uses. Services join one at a time, and each one that passes the header on helps at once.

One thing is still wrong. Each service writes its span to the store while the customer waits.

## Step 4: Never make the request wait {#never-wait}

Each service writes its span before it answers. At {{write_ms}} a write, a request whose {{spans_per_request}} are made one after another waits an extra {{inline_delay}}. And if the store hangs, every checkout hangs with it.

> Think first: Writing each span to the store takes {{write_ms}}. How do we record them without the customer waiting?

Finish the request first, and send the span later. The library puts each finished span in a buffer, a small space in the service's own memory. That takes about {{span_cost}}. {{fig:added-delay}} compares the two for one request.

{{figure: added-delay}}

Once a second, a background thread empties the buffer in one batch. It sends the batch to an **agent**, a small program on the same machine. The agent passes the batches on, and tries again when one fails.

{{figure: buffer}}

Sending straight to the store would work, at a cost. Every copy of every service would keep its own connection to it, and its own code for trying again.

The buffer has a fixed size, and so does the agent's own queue. When either is full, new spans are dropped and counted. The request never notices.

A buffer that grows as needed sounds kinder. But when the store is down it grows until the service runs out of memory, and then tracing has taken the shop down. Making the request wait for room is just as bad: a broken tracing system would stop customers paying.

So a service that crashes loses up to a second of its spans, and a full buffer leaves holes in traces. We take that over a slow checkout every time, and we watch the count of drops.

Nothing slows Ravi down now. But every span of every request still goes to one store.

## Step 5: Choose which requests to record {#head-choice}

At peak we make {{span_rate}}. A whole day, at about half that on average, is {{bytes_day}}. Nearly all of it describes ordinary requests that nobody will ever open.

> Think first: We can't afford to keep every trace. Who decides which requests to record, and when?

Storing everything can be done, for a huge bill. But nobody opens most of them. So let's record 1 request in 100.

Suppose each service picks 1 in 100 at random, on its own. Then each picks different requests. {{fig:coins}} shows it with four services, four requests, and a coin that keeps half.

{{figure: coins@each-service}}

Every request ends up with some of its spans, and none has all four. So every service must make the same choice for a request.

Let the Gateway decide when the request starts, before any span exists. It puts the answer in the context as a flag, and every service obeys the flag. A request is then recorded by all of them or by none.

{{figure: coins}}

There's a way without a flag. Every service can turn the trace id into the same number, and record the request if that number falls in the lowest 1 in 100. They all agree, as long as they use the same share. We prefer the flag, because then the share changes in one place, as Step 11 will need.

This is **head-based sampling**: the choice is made at the head of the request. It cuts the work everywhere at once, in the services, on the network and in the store. What's left is {{head_span_rate}}. One table can't take that, so we split the trace store over a few machines, each with some of the trace ids.

The cost is that the choice is blind. It's made before anyone knows how the request will go.

And now Tova types in Ravi's code, and finds nothing.

## Step 6: Keep the slow and failing requests {#tail-choice}

Ravi's checkout wasn't picked. Of every 100 failing requests, a blind pick keeps about one. Those are the traces people come here for.

> Think first: Slow and failing requests are the ones we want, and choosing at the start nearly always misses them. When could we choose instead?

{{figure: hundred-failures}}

Picking more at the start doesn't fix this. At 1 in 2, half of the failing requests are still lost, and we store half of everything.

Could a service that sees an error switch recording on? The spans before the error were never recorded, and they show how it came about.

What we want is known only when the request is over, as {{fig:when-chosen}} shows. So decide then.

{{figure: when-chosen}}

The Gateway now flags every request, so every span is recorded and sent. Agents send the spans to a collector, a server that holds each trace in memory until its request is over. Then the collector looks at the whole trace. It keeps the trace if any of these is true:

- any span failed, or a call noted in one did;
- it was slower than the limit for its route;
- it's in a random 1 in 100, kept to compare with.

The rest is thrown away and never reaches the store. This is **tail-based sampling**: the choice is made at the end.

A route is one kind of request, such as checkout, and the Gateway's span names it. Yesterday 99 in 100 checkouts took less than 800 ms, so that's today's limit for a checkout. Ravi's 2,100 ms is well over. A small rules service works out the limits, and the collector keeps a copy.

Is that few enough to store? Add up the ordinary sample, the slow ones and the failing ones. It's at most {{kept_share}} of requests on a usual day. That's more than we kept before, and it's the right ones.

The cost is that the saving now comes later. Every span is made, sent over the network and held in memory. Only the trace store is spared.

One collector can't take every span, though. And with several, whose job is Ravi's trace?

## Step 7: Bring a trace's spans together {#gather}

One collector takes about {{collector_rate}}, so we need many. If agents send to any of them, one collector gets only Ravi's Stock span. It sees 40 quick milliseconds and throws it away.

> Think first: We need many collectors, and each must see whole traces to choose well. How does an agent know where to send a span?

{{figure: scattered@anywhere}}

The collectors could compare notes at the end. But then every trace needs a question to every collector before anyone can decide. Writing all the spans to one shared store first doesn't help either. That store would take the full load we've just kept away from the trace store.

So let the trace id choose. The agent hashes it: a hash turns the id into a number that is always the same for that id. The number picks the collector. The trace id is now the **partition key**, the field that decides which machine a piece of data goes to.

{{figure: scattered@by-id}}

All of Ravi's spans reach one collector, from whatever machine they were made on. No agent asks another. The rules service gives every agent the same list of collectors, and sends a new list when it changes.

The ids are random, so the load spreads evenly. And an agent that gets no reply sends its batch again. Both copies reach the same collector, which keeps one of each span id.

At peak we need {{collectors_needed}}. We run {{collectors}}, so that some can fail or restart.

What does this cost? A collector that dies takes its half-gathered traces with it. And when the list changes, some traces in progress are cut in two. We accept a few holes, and Go deeper shows how to keep them few.

The collector now holds Ravi's spans. How does it know there are no more to come?

## Step 8: Decide when a trace is over {#trace-done}

No span says "I am the last one". Ravi's checkout answers after 2,100 ms, but its spans come from five machines, a second or so apart. The Email queue is backed up, so Email's span comes four minutes later.

> Think first: Some of Ravi's spans have reached the collector. How long should it wait for more before it decides?

Could it wait until every call noted in a span has its own span? That would often end the wait early. But a dropped span never comes, and a dead service never writes one. So it needs a time limit anyway, and we'll start with only that.

| Option | Verdict |
|---|---|
| Decide as soon as the Gateway's span arrives | Works at a cost: less memory, but slower agents' spans are still on their way, and a lost Gateway span needs a time limit anyway |
| Wait for every span, Email's too | Breaks: minutes or hours of every span in memory, for the sake of a few |
| Wait a fixed time, and remember what was decided | Our pick |

The collector waits {{wait_s}} from the first span it sees of a trace, then keeps it or drops it. That's long enough. The Gateway gives up on any request after {{gateway_timeout}}. That request's last spans may then sit in a buffer for a second and need a retry or two, and there's still time.

{{figure: wait-window}}

Email's span is a **late span**: it arrives after its trace was decided. So the collector remembers what it decided for each trace id, kept or dropped, for {{remember_time}}.

{{figure: late-spans}}

7f3a is marked kept, so Email's span is added to the stored trace. A late span of a dropped trace is dropped too, unless it failed.

Dropped ids must be on the list, though they're nearly all of it. Without them, a late span would look like the first span of a new trace. The ids themselves take only {{remembered_bytes}} on each collector.

The waiting spans take more: about {{held_per_collector}} on each. A trace can be found about {{ready_time}} after its request ends, at most. And when an error comes late, in a trace already dropped, the rest of that trace is gone.

Tova found this trace because Ravi sent a code. Most customers just leave.

## Step 9: Find a slow trace without its id {#search}

Tova wants the checkouts that took over a second since 14:00. The store finds a trace by its id and nothing else. So it would have to read a whole hour of kept traces, {{hour_bytes}} at peak.

> Think first: Nobody sent a code this time. How does Tova find the checkouts that took over a second since 14:00?

We could put every field of every span in an index, a sorted list that lets a search jump to its matches. Then any search works. But {{spans_per_request}} go into the index for each trace, and it grows about as big as the traces themselves.

Most searches ask about whole requests. So write one small summary for each kept trace. The collector has the whole trace in hand when it keeps it, so it can work out the row. {{fig:summary}} shows what's in one: when it started, its route, how long it took, whether any span failed, and which service took the most time of its own.

{{figure: summary}}

The summaries go to a **search index**, a store built to filter rows by any of their fields. It's split by hour, because every search names a time. Here's Tova's search:

```sql
-- checkouts over a second since 14:00, slowest first
SELECT trace_id, start, total_ms, longest_in
FROM summaries
WHERE route = 'checkout' AND start >= '14:00' AND total_ms > 1000
ORDER BY total_ms DESC;
```

Tova picks a row, and the viewer reads that trace by its id.

The collector writes the spans first, one row each under the trace id. Then it writes the summary, so a search result always opens. A late span is one more row, and if it failed, the summary is marked failed too. If a span is written twice, the second row has the same trace id and span id, so it takes the first one's place.

If a write fails, the collector keeps it in a queue of fixed size and tries again. Both stores delete what is older than {{keep_days}}.

The cost is that you can search only by what's in the summary. A new field, such as the app's version, works from the day it's added.

All of this is sized for a usual day. The store and the index are built for {{store_rate}}, a bit over twice the usual peak.

## Step 10: Survive the hour when everything fails {#budget}

Fraud goes down, and every checkout fails. Our rule says to keep every failure. So we go from {{usual_kept}} to {{outage_kept}}, and the store takes {{store_rate}}. It falls behind just when people need it.

> Think first: Fraud goes down and every checkout fails. Our rule keeps every failure. What happens, and what do we change?

{{figure: flood}}

More storage would work, at a cost: machines that wait all year for one bad hour, to keep the same failure thousands of times.

So give each collector a **sampling budget**: the most traces it may keep each second. Its share of what the store takes is {{collector_budget}}.

Which ones? Keeping the first to arrive lets the flood take every place. Say one refund also fails, for a reason of its own. Its trace is the one nobody has seen yet, and it would be lost.

Instead, the collector groups the traces it wants to keep, by route and reason, such as "checkout, failed". If they all fit, it keeps them all. If not, it shares the budget evenly between the groups, and what a small group doesn't use goes to the large ones.

{{figure: shares}}

In {{fig:shares}}, one second brings 17 failing checkouts, 2 slow searches and 1 failing refund. There are ten places. The refund and the searches fit in their shares, so all three are kept. The checkouts get the other seven.

Each kept trace also saves how many it stands for. Here, each kept checkout stands for more than two. Go deeper uses that to count from traces.

No collector has to ask another. Trace ids are random, so each collector sees about the same mix.

The cost is that some failing traces are dropped in an outage, so one customer's may be missing. A few thousand of the same failure tell the same story.

The budget guards the store. Nothing guards the collectors yet.

## Step 11: Record less when requests surge {#surge}

The shop starts a flash sale, and nobody told us. Spans arrive at {{sale_span_rate}}, and our collectors together take {{fleet_rate}}. They drop what they can't take, a span here and a span there. So nearly every trace gets a hole.

> Think first: In a surprise flash sale, three times the usual spans arrive, more than the collectors can take. Where should we cut?

Lowering the budget doesn't help. It spares the store, but the collectors still receive every span. Adding collectors is right for a sale we know about. This one comes faster than the minutes they take to start, and each change to the list cuts traces in progress.

So cut at the door. The Gateway's flag is still there, and it can say no again. This is head-based sampling once more, now as a tap we can turn: **adaptive sampling**.

Every few seconds, collectors report their load: how many spans arrive, against how many they can take. When it nears the limit, the rules service lowers the share of requests the Gateway flags. Here it goes to 1 in 3 overall, cutting the busiest routes first.

{{figure: sale-load}}

Requests without the flag make no spans at all. So what does arrive is whole, as {{fig:holes}} shows.

{{figure: holes}}

When the load falls, the share goes back up to every request. It moves in small steps, so that one quiet moment can't open the tap too far. The share travels in the context, so a kept trace still says how many requests it stands for. If the rules service is down, the Gateway keeps the last share it was given.

There are two costs. A failing request without the flag has no trace, though its log lines still carry the trace id. And until the share comes down, in the first seconds of a surge, some traces do get holes. The viewer marks a trace that has a span whose parent never came.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is an ordinary day. Ines buys something the next afternoon, and her checkout takes 1,200 ms.

{{figure: flow-record}}

The second is Tova, looking for slow checkouts.

{{figure: flow-search}}

{{fig:stores}} shows what each part keeps. Two weeks of kept traces come to about {{stored_bytes}}, before copies and the index.

At full budget the trace store takes {{store_span_rate}}, and always finds them by trace id. So it's a key-value store, and the trace id picks the machine. The search index is split by hour, and each hour over several machines. A search asks all of them.

Both keep each row on three machines and count a write once two have it, so one can die and nothing stored is lost.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: keeping a trace whole, choosing what to keep, and bringing its spans together. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how much delay, which requests to keep, how big, which services can change |
| 12 | Steps 1 to 4: an id, a parent, passing them on, never waiting |
| 10 | Steps 5 and 6: choosing at the start, then at the end |
| 10 | Steps 7 and 8: one collector for each trace, and when to decide |
| 8 | Steps 9 to 11: search, an outage, a surge |

Don't open with arithmetic. Do each sum when it decides something: the delay of writing before answering, the spans a second against one collector, the outage against what the store takes.

Expect a push on one of these. Each is answered under Go deeper.

- Two servers' clocks disagree. How do you draw the trace?
- A collector dies with traces in memory. What's lost?
- The trace store is down for ten minutes. Who notices?
- One job makes a million spans. What happens to its collector?
- Can you work out the average checkout time from kept traces?
- A service in another region fails and is asked again there. Do you keep the trace?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one slow checkout, and fixed whatever stopped us from seeing it.

1. Records nobody could match: a trace id, made at the door and sent along.
2. Clocks that disagree: each span names its parent, and the parents make the tree.
3. An old service that dropped the ids: a library, and for Payment a few lines and a proxy.
4. A customer who waited: a fixed buffer, and an agent on the same machine.
5. Too many spans: one choice at the Gateway, and then a better one at the end.
6. Spans on many machines: the trace id picks the collector, which waits a fixed time.
7. No id to search by: one summary for each kept trace.
8. Bad days: a budget shared between groups, and a tap at the Gateway.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Clocks that disagree {#clocks}

Step 2 slid Fraud's bars to fit inside Payment's. Where exactly should they go?

Each call is timed at both ends. Payment's span notes when the call went out and when the answer came. Fraud's span is the time inside Fraud. {{fig:two-ends}} shows the second call to Fraud.

Payment called Fraud twice, so which note goes with which span? Each call gets a number, sent beside the ids, and Fraud's span saves it.

{{figure: two-ends}}

Payment's side is a little longer than Fraud's. The difference is the time on the network, and any wait before Fraud started. We put Fraud's bar in the middle, as if both ways took equally long.

That's a guess. If the way there was slow and the way back was quick, the bar should sit further right. So never read much into gaps this small. The lengths are measured, but the places are not.

### Work that finishes long after the request {#long-work}

Email came four minutes late, and still belongs to Ravi's checkout. A nightly job doesn't. It writes the invoices for a thousand orders at once, so whose trace is it in?

Give it a trace of its own. Then store a **span link** from it to each checkout that caused it: a pointer from one trace to another. Tova can go from the job to a checkout, or back.

{{figure: links}}

The same goes for a queue that is often hours behind. After {{remember_time}}, a collector has forgotten what it decided. A span that comes later looks like a new trace, waits, and is judged alone.

What about a late span that failed, in a trace already dropped? The collector stores that one span, and writes a summary marked as a fragment, so a search can find it. The rest can't come back, but the trace id leads to the log lines.

A fragment takes a place in the budget, and fragments share as a group of their own. Otherwise, in an outage, the late spans of all the traces we had just dropped would flood the store.

### When a collector or the store fails {#collector-lost}

A collector that dies loses the traces it was gathering, about {{wait_s}} of its share. It also loses the kept traces it hadn't written yet. That's very little on a usual day, and up to {{queue_bytes}} if the store is down as well.

Agents see their sends fail within seconds, and the rules service sends every agent a new list.

With a plain hash, a shorter list would move nearly every id, and cut nearly every trace in progress. **Consistent hashing** moves only the dead collector's ids, and shares them out among the others.

{{figure: new-list}}

A trace that was split this way has a span whose parent is missing, so the viewer marks it.

A planned restart is gentler. Agents can't tell a new trace from an old one, so the collector stays on the list for one more wait. It finishes the traces it knows, and passes spans of any other to the collector that will own them next. Then it hands over its decisions and leaves the list.

When it comes back, some ids move to it again, and a few traces in progress are cut.

A dead collector's list of decisions is gone too. The new owners read the last hour's kept ids back from the summaries, slowly, so that searches still work. Dropped ids are written nowhere. So for an hour, a few late spans of dropped traces are judged alone.

Now suppose the trace store is down. Collectors put their writes in a queue and try again, up to the same {{queue_bytes}} each. That holds at least {{queue_min}}, even at the full budget. After that they drop traces and count them.

If only the index is down, traces still open by id, and the summaries wait in the same queue. Tova sees that nothing new has come since the outage began, and the viewer says so. Customers see nothing at all.

### One trace with a million spans {#huge-trace}

A job calls a service in a loop, a million times. Every span has the same trace id, so they all go to one collector. Its memory is meant for thousands of traces.

So limit the spans of one trace, say to {{trace_limit}}. Past that, the collector stores nothing more of it except spans that failed, up to a second small limit. It counts the rest. The viewer says how many are missing, because a trace that looks whole and isn't would mislead.

The library can stop it sooner. A loop of identical calls can be one span that says how many calls it made, and how long they took in all.

### Counting from sampled traces {#true-counts}

The kept traces lean towards slow and failing requests. So their average time is far too high, and their share of failures is wrong.

Count before choosing. The Gateway sees every request, so it counts them by route and by time taken, and sends the counts to the rules service each minute. That's where yesterday's limit for each route comes from. A route with only a few hundred requests a day has no steady limit, so it gets a fixed one that its team picks.

Sometimes you need a count by a field that only traces have, such as the slowest service. Then use the number each trace stands for, and add those numbers up, not the traces.

That number multiplies every choice the trace came through. On a usual day a slow trace stands for itself, and an ordinary one, picked 1 in 100, for a hundred. If the Gateway was recording 1 in 3, both stand for three times as many. If the budget then kept half of a group, double it again.

### Keeping personal data out of traces {#private-data}

Spans pick up more than times. A careless line of code can save an address or a card number in one, and then every engineer can search for it.

The library records only fields on a list. The agent checks again, and removes anything that looks like a card number before it leaves the machine. A field that a team needs is added to the list after someone has looked at it.

The Gateway also ignores any trace header from outside. Otherwise a stranger could send their own trace id, and mix their spans into someone's trace. Or they could set the flag on every request.

### A request that crosses regions {#regions}

A checkout in Europe calls a service in America. Sending every span across the sea to one collector costs a great deal, since we drop nearly all of them.

So each region gathers its own spans. The region where the request started owns the decision, and the context names it. When its collector keeps a trace, it tells the other region, which stores its part. The viewer then reads both.

The owner sees how long the whole request took. But it can't see an error that America met and dealt with itself. So when a span there fails, its collector tells the owner at once, and the owner counts the trace as failed.

The other region must hold its spans a little longer than {{wait_s}}, for that message to come. If the link between regions is down, each side decides alone from what it has. A slow request is then kept where the slowness shows, and the viewer marks the trace as partial.

### Other ways {#other-ways}

A log, such as Kafka, can sit between agents and collectors. It writes the spans to disk in the order they come and keeps them for a while, so a collector that dies can be replaced by one that reads them again. It also has to take every span we make, so it costs about as much as the collectors.

The trace store can be plain files in object storage, a cheap store for large files such as S3. Opening a trace is slower, and much more can be kept.

Or leave the spans on the machine that made them, for a minute. When a request turns out badly, the Gateway asks each of those machines to send its part. The network carries far less, but every service has to be asked in time.

An engineer who is chasing one problem can mark their own request. The mark travels in the context, and the collector always keeps it.
