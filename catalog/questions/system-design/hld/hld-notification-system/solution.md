## The question {#question}

A company wants a notification system. Other teams ask it to send messages about orders, reminders and account activity. It sends them by push, a message that pops up on a phone, by email and by text. Each person chooses what they get and how.

A failed provider, an outside company that delivers messages for us, is retried without sending twice. Security codes go ahead of marketing. Design it.

{{figure: question}}

We'll follow one person, Noor. At 23:40 her time she signs in to the shop's app, and the sign-in team asks us to text her a code. The same evening the orders team tells her a parcel has shipped. And the marketing team sends its Spring Sale to {{campaign_users}}.

Here's one problem to keep in mind. A sender, a process that calls a provider, sends Noor's parcel text to Provider A, one of our two text providers. Then the sender crashes before Provider A answers, as {{fig:timed-out}} shows.

Did Noor get her text? And should the next sender send it again? Step 6 answers it.

{{figure: timed-out@lost}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Who sends, and how many? | Dozens of teams, for orders, reminders, account security and marketing. About {{requests_day}}, and the busiest hour runs at {{peak_factor}} the day's average. |
| How fast must each kind arrive? | A security code within {{code_deadline}}, or the person gives up signing in. An order update within a minute or so. Marketing can take hours. |
| What can a person choose? | For each category of message, such as orders or offers, which channels they want, or none. And a stretch of night when they don't want to be woken. Codes can't be turned off. Marketing needs consent, and a reply of stop to a text must stop texts. |
| Which is worse, a message twice or a message missed? | For a code, missing it; a second copy of a code is harmless. For anything else, twice is worse, and a second text is paid for twice. |
| Do we deliver the messages ourselves? | No. Pushes go through the push service each phone's maker runs. For email and texts there are two providers each, under contract. |
| What do the providers allow? | A text account accepts about {{sms_account_rate}}, and an email account about {{email_account_rate}}. They refuse calls over that. You can ask them about a send by a reference you gave them. |
| How big do campaigns get? | The largest goes to an audience of {{campaign_users}}. A team can cancel a campaign while it runs, or schedule a message for later. |
| Does a team need to know what happened? | Yes. It looks up whether each send went out, was delivered or failed. |

So we're building a service that takes a request for one person, or a campaign for an audience, and answers at once with an id. It sends each message on the channels the person allows, at times they allow. It retries a failed provider without sending twice, puts codes ahead of marketing, and lets a team look up each send.

At peak that's {{req_peak}}. We hand a code to a provider well inside {{code_deadline}}, whatever else is running. No provider account goes past its rate, and a team's call never waits on a provider.

We're not writing the messages themselves, building an inbox inside the app, measuring which messages people open, or running in several regions.

## Step 1: Send a code when a team asks {#send-in-call}

The sign-in team asks us to send Noor a code by text. Start with the simplest thing that works.

> Think first: What's the simplest way to get Noor her code?

Give teams an API, a web address their services call. The sign-in team calls it with Noor's id, a template and the code.

A template is a message's fixed wording with a gap, such as "Your code is ___". Our API looks up Noor's number, fills the gap, and calls Provider A. When Provider A says yes, the API answers the team.

Pushes and emails work the same way, through the push service or an email provider.

That's one box and one call, and it works while every provider is fast. But the team's call now takes as long as the provider's, and nothing is written down. A slow or failing provider reaches straight into every team that calls us.

## Step 2: Answer teams without waiting on a provider {#accept-first}

One evening the email provider takes several seconds to answer, for an hour. Every team's call to us waits just as long, so their own pages slow down. And if our API crashes mid-call, the request is gone.

> Think first: The email provider is slow for an hour. What do the teams calling us see, and how do we stop that?

{{fig:slow-email}} shows a team's call while the provider is slow. The team waits for the whole provider call.

{{figure: slow-email@waiting}}

A shorter timeout doesn't fix it. The team still waits up to the timeout, and a request that timed out may or may not have gone out. Retrying inside the call makes the team wait longer still.

So write the request down first. The API stores it in a request store, a database. Then it puts the request's id on a **message queue**: a line of messages that workers take from one at a time. Ready-made queues such as SQS or Kafka do this.

Now the API answers the team with the id. It doesn't wait for a worker. A worker takes the id later and calls the provider.

{{figure: slow-email@stored}}

The team hears yes once the request is stored and queued, so nothing we accepted is lost. Answering first and storing second would break that. If the API crashed in between, the team would hold a yes for a request we never kept.

The API might die after storing but before queuing. So a sweep, a job that runs every minute, finds stored requests that were never queued, and queues them. The API also checks each team's own rate, so one team's bug can't flood the queue. For now, assume the queue gives each id to one worker, once.

In return, a team no longer learns at once whether its message went out, so it asks later. A slow provider now backs up the queue, not the teams. But our yes can still be lost on its way back.

## Step 3: Make a team's retry harmless {#team-key}

We stored Noor's code request and answered, but the answer was lost on the network. The sign-in team's call timed out, so it called again.

> Think first: The sign-in team never got our yes, so it sends the same request again. How do we give Noor one code?

{{figure: team-retry@twice}}

Now there are two requests, as {{fig:team-retry}} shows, and Noor gets two codes. Our own id can't fix this. The team could send it back on a retry, but it never saw it: our id was in the answer that was lost.

Dropping a request whose words match one from the last few minutes works, at a cost. Two real reminders with the same words merge into one, and a retry after those few minutes gets through.

Instead, the team sends its own key with each request, such as the id of Noor's sign-in attempt. This is an **idempotency key**: a key that makes a repeat of the request do nothing new. The request store keeps one row per team and key.

{{figure: team-retry@once}}

```sql
-- the sign-in team's request for Noor's code
INSERT INTO requests (id, team, key, content_hash, template, person, expires_at, state)
VALUES ('n-58c1e', 'sign-in', 'signin-7f3a91', 'h-91ab', 'login-code', 'noor',
        now() + interval '5 minutes', 'accepted')
ON CONFLICT (team, key) DO NOTHING;
-- nothing inserted? Return the first row's id, if its content_hash matches.
```

The insert does nothing when the pair is already there, and the repeat gets the first id back. The store also keeps a hash of the content, a short fingerprint of it. So the same key with different content is refused, not merged.

A repeat can also mend a crash. If the first request was stored but never queued, the repeat queues it again. A request queued twice is harmless once the next two steps are in place.

{{figure: request-rows}}

Each row also says when the request expires, set by its template: a code after a few minutes, a sale when it ends. Nothing goes out after that. The database's own clock, `now()`, sets the time, so every server agrees.

What it costs is a unique index on team and key: a lookup table that refuses a second row with the same pair. It lives as long as the requests do. And so far each request goes out on one fixed channel, though Noor chose her channels herself.

## Step 4: Send on each channel the person chose {#plan-sends}

Noor wants her codes by text, her order updates by push and by text, and offers by push only.

> Think first: Noor chose text for codes, push and text for orders, and push for offers. Who turns one request into what is sent?

The teams can't pick the channels. They don't know Noor's choices, and every team would have to keep a copy.

So a planner turns each request into sends. It reads the person's settings from a settings store, and picks the channels allowed for the request's category. Then it makes one send for each channel and address. Turning one request into many sends is called **fan-out**.

{{figure: noor-choices}}

In {{fig:noor-choices}}, the orders team's parcel update becomes two sends for Noor: a push to her phone and a text to her number. The template fixes the category, so a team can't send offers as order updates. Texts go only where the person chose them, since each one costs money.

Each send's id is the request's id plus the channel and the address. So a planner that runs twice makes the same ids, not new ones. A random id would make two sends nobody could tell apart.

The planner queues the sends and marks the request planned last. A planner that dies is replaced by one that makes the same sends again.

Each request becomes about {{per_request}}, so at peak the service makes {{deliv_peak}}, as {{fig:peak-load}} shows. Every one is a provider call.

Texts are few, {{sms_peak}}, but they cost {{sms_spend}}.

{{figure: peak-load}}

Each send now waits on a queue for a sender. And a queue may hand a send to two senders.

## Step 5: Stop a send that is handed out twice {#claim}

The first sender takes Noor's code from the queue. A queue keeps each message until a worker says it's done, and this sender is slow to say so. The queue decides the sender is gone, and hands the same send to the second sender. Both call Provider A.

> Think first: The queue hands Noor's code to two senders. What stops the second one?

{{figure: two-senders@twice}}

Noor gets two texts, paid for twice. Our queues give **at-least-once delivery**: each message is handed out once or more, never zero times. A queue that promises once doesn't help. A sender that crashes before it says done still gets its send handed out again.

So keep one record per send in a delivery log, a database that finds each record by the send's id. The planner writes each record as queued, with an insert that does nothing if the record exists. A rerun can't reset a sent record to queued.

A rerun also queues every send whose record isn't finished. So a crash between writing a record and queuing its send loses nothing.

Before calling a provider, a sender claims the send with one conditional write on the log: a write that succeeds only if the row is in the state it expects.

```sql
-- the second sender tries to claim Noor's code
UPDATE deliveries
SET state = 'claimed', claimed_by = 'sender-2'
WHERE id = 'd-41a7' AND state = 'queued';
-- one row changed: ours to send. None: claimed or finished, so read it and decide.
```

Reading the record first, then sending if it says queued, fails. Both senders can read queued before either writes. The single write lets only one of them in.

{{figure: two-senders@claimed}}

A copy that finds the send finished is dropped. A copy that finds it claimed goes back on the queue with a delay. The sender records sent before it tells the queue it's done. {{fig:send-row}} shows a record, and the team's status call reads these records.

{{figure: send-row}}

The cost is writes. A send writes its record about {{writes_per_delivery}}: queued, claimed, sent and delivered. That's {{log_writes}} at peak, so the delivery log is our busiest store.

We split it across machines, and the request part of the send id picks the machine. So a team's status call for one request reads one machine.

One gap is left. The first sender claims Noor's parcel text, calls Provider A, and crashes before the answer comes. Its claim stands forever.

## Step 6: Retry a provider without sending twice {#lost-answer}

This is the problem from the start. The first sender called Provider A with Noor's parcel text, and crashed before the answer came. Provider A had sent it. The claim still stands, so nobody else may touch the send.

> Think first: The first sender crashed mid-call with Noor's parcel text, and its claim still stands. What has to happen next?

First, a claim must end on its own. A claim that ends after a set time is a **lease**. Ours lasts {{claim_s}}, timed by the database's clock, and each claim adds one to the send's attempt count. The queue hands the send out again after the same time, since the dead sender never said done.

```sql
-- the second sender claims Noor's parcel text once the first lease has ended
UPDATE deliveries
SET state = 'claimed', claimed_by = 'sender-2',
    attempt = attempt + 1, claim_until = now() + :lease
WHERE id = 'd-41a7'
  AND (state = 'queued' OR (state = 'claimed' AND claim_until < now()))
RETURNING attempt;
-- a later attempt with no outcome written: an earlier try may have reached Provider A.
```

A sender calls a provider only while its lease has at least a call's timeout, {{call_timeout}}, left. So a live sender always gives up on a call before its lease ends.

If a live sender's call times out, it asks the provider itself. Before any resend it renews its lease, with a conditional write that names its own attempt. If another sender has claimed meanwhile, the renewal fails, and it drops the send.

Now, what should the next sender do? Sending again gives Noor two texts. Marking it failed loses every text Provider A never got. Over a day, up to {{unknown_day}} end with no answer, and up to {{sms_unknown_day}} of those are texts.

So the next sender asks. Its claim comes back as a later attempt, with no outcome written. It asks Provider A about the send by its id, which we gave as the reference. It resends only if Provider A never saw it.

{{figure: timed-out@asked}}

In {{fig:timed-out}}, the second sender asks Provider A, which takes about {{lookup_s}}. Provider A says sent, so the second sender records sent and nothing goes out. The text is settled about {{settle_s}} after the first try, well inside the minute an order update may take.

{{figure: lost-timing}}

There's a catch: our timeout ends our wait, not Provider A's work. Say the first call sits in a backlog at Provider A. The lease ends at {{claim_s}}, the lookup finds nothing yet, and we resend. Then Provider A reaches the first call and sends that too.

So a rare double remains. Sending exactly once across a provider can't be done, since our record and its send aren't one step. We send at least once, and stop every repeat we can.

Codes are different. A second code is harmless, and Noor has only {{code_deadline}}. So a code with no answer is never looked up: it goes again at once, through Provider B.

Push services can't be asked either, so a push with no answer is sent again. It carries the send's id as its replace key, a tag that tells the phone to show a new copy in place of an old one. If the first copy is still waiting or on screen, Noor sees one, though the phone may buzz twice.

In exchange, a send with no answer waits for a lookup, and we choose email and text providers that can be asked by our reference. And every send so far still shares one line.

## Step 7: Send codes ahead of a sale {#codes-first}

The Spring Sale goes out: {{campaign_sends}} queued, after people's choices. Noor's code is queued a moment later, behind them.

> Think first: The Spring Sale is queued a moment before Noor's code. When does her code go out?

An account is our paid line with a provider, with its own rate. We hold {{email_accounts}} with each of the two email providers, so together the accounts take {{all_email_rate}}.

In one line, Noor's code waits for every email ahead of it: {{hol_wait}}, nearly half an hour. It has {{code_deadline}}.

{{figure: sale-and-code@one-line}}

{{fig:code-wait}} draws the two to scale. A slow item at the front holding up everything behind it is **head-of-line blocking**.

{{figure: code-wait}}

A priority field on one queue lets the code jump the line. But it still waits for a free sender. When the email provider is slow, every sender is stuck on sale emails, so the code waits anyway. A queue for each channel doesn't help either: a code sent by email still waits behind the sale on the email queue.

So give each class its own line. A class says how fast a message must go: codes, everyday notifications such as order updates, and marketing. Each category belongs to one class, and the template fixes both, so no team can mark its own messages urgent.

Requests get a queue per class, with planners for codes alone. Sends get a queue per channel and class. Codes get senders of their own that never work on anything else. And the sweep from step 2 looks for unqueued codes every couple of seconds, not every minute.

{{figure: sale-and-code@own-queues}}

Codes run at only {{codes_peak}}, so their queues, planners and senders cost a few processes, idle most of the time. That's the price: more queues to run and watch. And codes and the sale still call the same provider accounts.

## Step 8: Stay under each provider account's rate {#pace}

Our senders together can make {{send_capacity}}. Both providers' email accounts take {{all_email_rate}}. When the Spring Sale starts, its senders call as fast as they can.

> Think first: Our senders can call far faster than the provider accounts accept. What keeps them under each account's rate?

{{figure: calls-vs-limit}}

Calls are refused in bursts, and retrying what's refused only adds to the burst. An account that keeps going over is throttled, slowed on purpose by the provider, or suspended.

Each sender could pace itself to an even share of the account. That works at a cost. An idle sender wastes its share, and adding a sender changes everyone's share.

Our pick is a **token bucket** for each provider account: a bucket of tokens that refills at a steady pace. It refills at the account's rate, {{email_account_rate}} for an email account. Every sender using the account takes one token before each call, and waits when the bucket is empty.

{{figure: account-rate}}

The buckets live in a shared store, such as Redis, an in-memory store. Taking a token runs as one small script inside the store, and nothing else runs in the middle of it. So two senders can't take the last token at once. The store's clock times the refill, so senders' clocks don't matter.

A sender takes its token before it claims the send. So its lease doesn't tick away while it waits for a token.

The bucket also sets who goes first, as {{fig:one-account}} shows. Codes may take any token. Everyday sends stop when only the codes' part is left, {{code_floor}} of the bucket. Marketing also needs a token from a second bucket, refilled at {{bulk_cap}} of the account's rate, so it can't use more.

Senders serve the everyday queue first, and take marketing only when it's empty.

{{figure: one-account}}

Each provider has {{email_accounts}}, enough to carry the peak alone. With both providers up, marketing gets at most {{bulk_email_rate}}.

So the Spring Sale takes {{campaign_min}}, at marketing's limit.

The cost is a call to the shared store before every provider call, {{deliv_peak}} at peak. If the store is down, each sender falls back to an even share. And one long job still turns the Spring Sale into sends.

## Step 9: Turn a campaign into millions of sends {#campaign}

One job walks the Spring Sale's whole audience, {{campaign_users}}, on one machine. It dies partway.

> Think first: The campaign job dies partway through the audience. What happens when it starts again, and how do we stop that?

{{figure: big-audience@one-job}}

Started again, it either reads every setting it already read, so the sale finishes late, or it has lost its place. Fixed ids and claims stop double sends, but not the wasted work. Saving the job's place now and then helps, but one machine still reads every setting.

Worse, the job queues sends far faster than they leave. The marketing queue fills with an hour of sale. A person who unsubscribes is already queued, and a cancel leaves millions of emails waiting.

So freeze the audience into a list when the campaign starts, and cut it into {{campaign_pages}} of {{page_size}}. Each page is a task on a page queue.

{{figure: big-audience@pages}}

A planner takes a page and reads its people's settings in one batch. It skips anyone who hasn't agreed to offers. It queues the rest with ids built from the campaign, the page, the channel and the address.

The page part spreads a sale's records across the log's machines. A page run twice queues the same ids, and the claims stop the copies.

A planner takes a new page only while the marketing queue holds less than a few minutes of sending. So the campaign is planned as fast as it leaves, no faster. A full later stage slowing the stage that feeds it is **backpressure**.

Before each marketing send, the sender checks that the campaign is still live and the person still agrees. That's up to {{bulk_email_rate}} checks, too many for the settings store. So senders read a cache, a copy kept in fast memory, of recent unsubscribes and cancels. Each one updates the cache as it's written.

{{figure: sale-cancel}}

A cancel is cheap, as {{fig:sale-cancel}} shows. Planning stops, and the few minutes of sends already queued are dropped at the sender, recorded as cancelled. An unsubscribe is seen by the next page, or at the sender.

We pay with a frozen list to store and pages to track. And everything so far assumes the providers work.

## Step 10: Survive a provider that fails {#failures}

At the evening peak, Provider A starts refusing and timing out on most calls. And a push to Noor's old phone comes back: that phone no longer has the app.

> Think first: Provider A starts failing most calls at the peak, and Noor's old phone no longer has the app. What does each sender do?

Retrying every failure with a growing delay fails three ways. An address that's gone fails on every try, a provider that's down takes every retry, and a code waits past its {{code_deadline}}. So what a failure says decides what we do.

> Know first: backoff with jitter. A refused call waits, then tries again, and each wait doubles. A random part is added, so sends refused together don't all come back together.

A refusal for now, such as "too many calls", goes back on its queue with that growing delay, until the send expires. A code that fails or is refused never waits: it goes at once through Provider B.

A permanent failure isn't retried. A push can name a dead device token, the address of the app on one phone. An email can bounce, sent back by the receiving mail server as undeliverable. The address is marked dead in the settings store, and later sends skip it.

{{figure: old-phone}}

In {{fig:old-phone}}, the push service says Noor's old phone is gone. The sender marks that token dead. Her order updates also go by text, which already went, so nothing else is needed. We don't add a channel she never chose.

Providers also report outcomes later, by calling our API back. The part of the API that takes these reports, the receipt handler, records each one in the delivery log: delivered, bounced, or a reply of stop. A bounce marks the address dead, and a stop marks the number stopped for texts that need consent.

When a provider keeps failing, each account gets a **circuit breaker**: a switch that stops calls to a part that keeps failing. It opens when more than half its calls fail over ten seconds. Senders then send new texts through Provider B. After thirty seconds it lets a few calls through, and closes when they succeed.

{{figure: provider-down}}

Provider B has {{sms_accounts}}, enough for all {{sms_peak}} alone. So each provider is paid for enough accounts to carry the peak alone. While one carries everything, campaigns on that channel pause. Sends with no answer stay tied to Provider A until it can be asked, except codes.

{{fig:send-life}} gathers every state a send can be in.

{{figure: send-life}}

Everything now reaches Noor, at any hour. Some of it shouldn't wake her.

## Step 11: Let people sleep {#quiet-hours}

At 23:40, in Noor's night, three arrive at once: her code, her parcel update, and the Spring Sale.

> Think first: At 23:40 Noor gets her code, a parcel update and the Spring Sale at once. What happens to each?

{{figure: three-at-night@arrive}}

Holding everything until morning holds her code, so she can't sign in. Dropping everything loses her parcel update. Noor's **quiet hours**, the stretch of night when she doesn't want to be woken, need one rule per class and channel.

A code goes now, since she's awake and waiting for it. An everyday push goes now, with no sound, and an everyday text waits for the morning, if its template allows.

A marketing email goes now, since email makes no noise. A marketing push or text is held.

{{figure: three-at-night@decided}}

{{figure: night-rules}}

A timer holds each held send until the night ends in her time zone, the one her phone last reported. Then it puts the send on its queue, or drops it if it has expired. The timer keeps held sends in a store, so a restart loses none. It also holds a send that a team scheduled for later.

In the time zone with the most people, {{held_zone}} wait for the morning. Most are marketing, which leaves through its own paced queue.

But {{held_texts}} are everyday texts, and they share the text accounts with every new order text.

Both providers' text accounts take {{all_sms_rate}}. Let out at once, the held texts would fill them for {{held_drain_s}}.

{{figure: morning-wave}}

A new order text would wait behind them, past its minute. Pushes and emails would not, since they use other accounts. So held sends are let out over {{release_min}}, soonest to expire first, and the held texts go at {{release_rate}}.

For held marketing the spread is a courtesy: phones don't all buzz at once. All it costs is more rules to explain.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Noor's code, end to end.

{{figure: flow-code}}

The second is one page of the Spring Sale.

{{figure: flow-sale}}

Here's what each part keeps.

{{figure: stores}}

Requests and send records are kept a month past their expiry, for status calls, then deleted. The request store is split across machines by request id. That id is made from a hash of the team and its key, so a repeat lands on the machine that holds the first.

## In the interview {#interview}

Spend your time where the interviewer will push: repeats, the lost answer, and codes behind a sale. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: who sends, how fast each kind, what a person chooses, twice or missed |
| 8 | Steps 1 to 4: accept first, the team's key, the planner |
| 12 | Steps 5 and 6: the claim, and the lost answer |
| 10 | Steps 7 and 8: a line per class, and each account's rate |
| 10 | Steps 9 to 11: campaigns, failing providers, and the night |

Don't open with arithmetic. Give the request count from the scope, then do each sum where it decides something: the code's wait behind the sale, the senders against the accounts, the morning wave.

Expect a push on one of these. Each is answered under Go deeper.

- A sender pauses, then wakes after its claim ended. What stops its late write?
- The provider's lookup is down. What happens to the sends with no answer?
- The delivery log is down. Do codes stop?
- A push service slows down. What happens to codes by push?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one call to a provider, and let each failure break it. Each fix lives somewhere on the final map.

1. A slow provider: store the request, queue it, answer.
2. A lost answer to the team: the team's own key, once per team.
3. Noor's choices: a planner makes one send per channel and address, with fixed ids.
4. A send handed out twice: a record per send, and one conditional write to claim it.
5. A sender that dies mid-call: a claim that ends, and a lookup before any resend.
6. A sale ahead of a code: a line per class, with senders of its own for codes.
7. Senders faster than an account: a shared bucket per account.
8. A campaign of millions: pages, planned only as fast as they leave.
9. A failing provider: read each failure, and switch providers on a breaker.
10. The night: one rule per class and channel, and a timer.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### The four limits {#four-limits}

Four limits guard the system, and each lives in one place, as {{fig:four-limits}} shows.

{{figure: four-limits}}

Each team's rate is checked at the API. A team over it is refused, and retries later with the same key. Each person has a **frequency cap**: the most messages of one kind they may get in a day, such as two offers.

The planner keeps, per person and day, the set of send ids it has counted. Adding an id and checking the count is one script on the store. A rerun adds an id already there, so its own first try never pushes it over. A send over the cap is recorded as skipped.

Each provider account has its bucket from step 8. Large mail services also slow senders who send too fast, so each gets a bucket of its own. On a busy email account, a sender takes tokens in batches of a few dozen, to call the shared store less.

The codes' part is sized for texts, the tightest channel. If every code went by text through one provider, each text account would carry {{codes_per_sms_account}}. Its codes' part is {{code_floor_texts}}, so it covers them.

### A sender that pauses, not dies {#paused-sender}

A sender can stop for a while without dying, say for a long pause to free memory. Its lease ends, and the second sender claims and settles the send. Then the first sender wakes and writes sent. That late write must not undo the second sender's work.

So a write of sent must name the attempt it came from, the count each claim raises in step 6. Used this way, the count is a **fencing token**: a number each new claim raises, so a write from an older claim is refused.

{{figure: late-write}}

In {{fig:late-write}}, the first sender's write names attempt one, but the record is on attempt two. The write is refused, and the first sender drops the send.

The token refuses a late write, not a late call. A sender checks its lease just before calling, but a pause between that check and the call can still send a copy. That rare double stays.

### The provider can't be asked {#lookup-down}

At the evening peak, Provider A's lookup goes down while it still sends. Thousands of texts with no answer can't be settled.

Codes are untouched, since they never wait for a lookup: they go again through Provider B. A text or email with no answer waits, and asks again with a growing delay. It never resends blind.

If it expires first, it's recorded as failed with its outcome unknown. A team's status call shows exactly that, so the orders team can decide whether to tell Noor some other way.

Some providers take our send id as their own idempotency key, and drop a second send with the same id. With those, the next sender resends at once, with no lookup and no double.

### The delivery log is down {#log-down}

Without the log, no sender can claim. Codes skip the log while it's down: the codes planner queues a code without its record, and the codes sender sends it without a claim. A second code is harmless, and a missing one locks a person out. Everything else waits on its queue until the log is back.

The log keeps copies on other machines, called replicas. If a copy lags behind the confirmed writes, a failover loses the last ones. A lost sent leaves a record that looks claimed, whose queue message is already gone. A lost claim looks queued, and the send goes again blind.

So the log confirms a write only once a replica has it, at the cost of slower writes. The other stores fail more simply. With the request store down, the API refuses new requests, and teams retry later with the same key. With the settings store down, planning waits on its queue, except codes, whose planners keep a cached copy of each person's code address.

### A push service slows down {#push-slow}

Push has no second provider: each phone platform has one push service. When one slows for an hour, the pushes waiting on it are sorted by class, as {{fig:push-crawl}} shows.

{{figure: push-crawl}}

A code by push also goes by text, where the person has a number. It's the one time we use a channel the person didn't pick. Codes can't be turned off, and someone who can't sign in is worse off than someone who gets a text.

An everyday push waits, and is dropped only if it expires first. A running campaign's push queue stops draining, so its planners stop taking pages on their own.

### Campaign pages that fail {#bad-pages}

A page that fails every time, say on a bad address, would block a planner forever. So after a few tries it moves to a **dead-letter queue**: a side queue for tasks that keep failing, kept for a person to look at.

A running campaign reads settings at {{page_reads}}, one batch read each. That's light for the settings store, and a cap on pages in flight keeps it light. The consent check before each send is far heavier, so it reads the cache from step 9 instead.

### A team's bug repeats a reminder {#same-reminder}

A team's bug can send the same reminder many times, with a new key each time, so the key can't help. Instead, the planner keeps a short-lived entry keyed by a hash of the template, the person and the content. The entry also holds the id of the request that made it.

A planner that finds another request's entry from the last few minutes skips the send. One that finds its own request's entry is a rerun, and goes on. It guards against bugs only, since real repeats are rare.

### What we would build next {#next}

An inbox inside the app is one more channel, with its own store of messages per person. Digests bundle a person's everyday notifications into one message, on the timer. A second region runs the whole system twice, with each person's requests planned in one region, so the claims still see one record.
