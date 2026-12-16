## The question {#question}

Build an email service for millions of people. It takes mail from our users and delivers it to other mail servers. It receives mail from those servers, keeps out spam, and sorts the rest into mailboxes. And each mailbox looks the same on every device a person uses.

{{figure: question}}

Every mail is a promise. A lost invoice does real harm, and so does a password reset sent twice. So we'll follow one mail through everything that can go wrong with it.

Maya runs a small bakery and keeps her mail with us. On Monday morning she sends an invoice to Theo, whose address is at Larkmail. Larkmail is a big mail provider that takes {{domain_share}} of all the mail we send out. Later, Theo pays and replies, and Maya reads his answer on her phone, laptop and tablet.

Here's one problem to keep in mind, shown in {{fig:two-devices}}. Theo's reply sits in Maya's inbox, and every device shows it. On the train, offline, her phone marks it read. A minute later, on her laptop, she deletes it.

{{figure: two-devices@case}}

Then the phone gets signal and sends its read mark. The phone's clock runs two minutes fast, so its mark carries a later time than the delete. What should each device show? The last step answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many accounts, and how much mail? | About {{users}}. Each sends {{sent_per_user}} and receives {{received_per_user}} it wants. Only {{legit_pct}} of what reaches us is wanted; the rest is spam. |
| How bad is a lost mail? And one sent twice? | A lost invoice does real harm, so a mail we've accepted must not be lost. A password reset sent twice harms too, so duplicates must be rare. Say how rare. |
| What if the other mail server is down? | Keep trying for {{give_up_days}}, then tell the sender it failed. |
| How many devices does a person use? | {{devices_per_user}}, and a phone may be offline for days. A read or a delete on one shows up on the others. |
| How big is a mail? | Take {{message_bytes}} on average. Attachments sit in an object store, once. |
| What can we leave out? | Calendars, contacts, building the search index, attachment previews, the editor, billing and mailing lists. |

So we're building sending and retrying, receiving with a spam filter, and sync across devices.

Two promises run through all of it. A mail we've said we accepted survives the loss of any one machine; losing a whole region is out of scope. And duplicates are rare, with a number for how rare.

We're not building shared team mailboxes, mailing lists, search, or several regions. Go deeper says where search and regions fit.

## The numbers that matter {#numbers}

Four numbers shape the design, each worked from the scope.

Sending is modest: {{users}}, each sending {{sent_per_user}}, make {{outbound_qps}} on average. The hard part of sending is failure, not load.

Receiving is bigger. Wanted mail comes in at {{inbound_legit_qps}}, but that's only {{legit_pct}} of what arrives. Everything arriving comes to {{arriving_qps}}, and that sizes the receiving side, as {{fig:arriving}} shows.

{{figure: arriving}}

Mailboxes change faster than mail is sent. Every new mail, Sent copy, read mark, move and delete is a change: {{change_qps}} in all. That's what devices must follow.

Storage is big but simple. A year of bodies is {{storage_year}}, each written once and read by its id. So bodies go in an object store, which keeps big files cheaply and reads each by its name.

## Step 1: Send a mail while the user waits {#send-now}

Maya presses Send on her invoice, and it has to reach Theo's mail server at Larkmail. Start with the simplest design that does that.

> Think first: What's the simplest way to get Maya's invoice to Theo's mail server?

Maya's app sends the mail to our submit server, whose one job is taking mail from our users. The submit server looks up which server takes Larkmail's mail. Then it connects to that server and hands the mail over.

Mail servers hand mail to each other with **SMTP**, the protocol every mail server speaks. A protocol is a fixed back-and-forth. We say who the mail is from and who it's for, send the body, and the other side answers. Once it answers "got it", Larkmail holds the mail and is responsible for it.

The submit server also keeps a copy in Maya's Sent folder, as a row in our mailbox store, the database that holds every mailbox. When Larkmail answers, the app shows "Sent".

Why not let the app connect to Larkmail itself? The phone would have to hold the connection, and retry, on a train. And Larkmail would see mail from millions of phones, not a few servers it knows.

{{figure: send-wait}}

The catch shows in {{fig:send-wait}}. Maya's send takes as long as Larkmail's answer. And if our server dies halfway, the mail may or may not have gone.

## Step 2: Accept the mail before delivering it {#slow-server}

Today Larkmail is slow. It takes half a minute to answer, and Maya's phone waits the whole time. If the train drops the connection, she doesn't know whether the invoice went.

> Think first: Larkmail takes half a minute to answer. When can Maya's phone show "Sent"?

Split accepting a mail from delivering it. The submit server accepts the mail and answers Maya at once. Delivery happens later, with nobody waiting.

Accepting means three writes: the body, a job and the Sent copy. The body goes to a message store, an object store keyed by our message id. The job goes on an outbound queue, one per destination, the mail server a mail goes to; it holds the address and where the body is.

Delivery workers are servers that take jobs from the queue and hand each mail over. If Larkmail is slow, a worker waits, not Maya. So when may Maya see "Sent"?

| Option | Verdict |
|---|---|
| As soon as the submit server has the mail in memory | Breaks: a crash right after the answer loses a mail Maya was told was sent |
| Once the job is on one disk | Works at a cost: a lost disk loses accepted mail |
| Once a majority of the queue's copies hold the job | Our pick |

{{figure: accepted@in-memory}}

The queue keeps several copies of each job, on different machines. It confirms a new job only once a majority of them hold it, say two of three. One machine can then die, or lose its disk, and the job survives.

A queue like this is a **durable queue**: it keeps each job on disk, on several machines, until the job is done. Maya sees "Sent" only once it confirms, which costs a few milliseconds.

{{figure: accepted@on-copies}}

The body stays out of the queue. A job is a few hundred bytes, while a body is {{message_bytes}}, so at {{outbound_qps}} the queue stays small and fast.

What did we give up? "Sent" now means we've accepted the mail, not that Theo's server has it. And the train is still a problem: if Maya's phone never gets our answer, it sends again.

## Step 3: Make a repeated send harmless {#resend}

The job is safe on the queue, but our answer never reached the phone. So the app sends the invoice again. Now the message store holds two bodies, the queue two jobs, and Sent two copies. Theo gets two invoices.

{{figure: resend@two-jobs}}

> Think first: The phone sends Maya's invoice twice. How does our side know it's the same send?

Comparing bodies won't do. Maya may mean to send the same invoice twice, and two real sends must make two mails. We need a name for one press of Send.

So the app makes a key once per press of Send, and reuses it on every retry of that send. This is an **idempotency key**: a key that makes a repeat of one action happen only once. We'll call it the request key. Our message id is made from Maya's account and the key, so a retry gets the same id.

Then every write is keyed so that a repeat lands on the same spot:

- The body is written under the message id. Writing it again only puts back the same bytes.
- The jobs are unique on sender, key and destination. The queue adds a send's jobs in one atomic insert, which the uniqueness can refuse.
- The Sent copy is unique on message id.

Atomic means all or nothing, never a read and then a write. Two copies of a request could both read "not there", and both add a job.

{{figure: resend@one-job}}

Here's the jobs table. Maya also copied her accountant, whose mail server is Fernbank, so one send makes two jobs.

{{figure: jobs-table}}

```sql
CREATE TABLE jobs (
  sender      text,
  request_key text,
  destination text,
  message_id  text,       -- made from sender and request_key
  recipients  jsonb,      -- each address there, with its own answer
  state       text,       -- waiting, done, ...; a done row is kept
  accepted_at timestamp,
  attempt     int,
  next_try    timestamp,
  PRIMARY KEY (sender, request_key, destination)
);

-- Maya's send, or any retry of it: one statement, all or nothing
INSERT INTO jobs (sender, request_key, destination, message_id,
                  recipients, state, accepted_at, attempt, next_try)
VALUES ('maya', 'A', 'larkmail', :id, :theo, 'waiting', now(), 0, now()),
       ('maya', 'A', 'fernbank', :id, :accountant, 'waiting', now(), 0, now())
ON CONFLICT DO NOTHING;
```

The primary key is the columns no two rows may share. `ON CONFLICT DO NOTHING` skips a row whose key is already there, so a retry adds nothing.

The three writes go in order: body, then jobs, then the Sent copy. A crash between two leaves a body nobody points at, or jobs without a Sent copy. Maya hasn't seen "Sent", so the app retries and fills in what's missing.

The queue is split into partitions, and a hash of sender and key picks each send's partition. A hash turns any text into a number that looks random. Each partition keeps its copies on several machines, as in step 2, and every repeat of one send reaches the same partition.

A finished job isn't deleted. Its row stays, marked done, for {{key_days}}, so a phone offline for days still finds it when it retries. The app asks Maya before retrying anything older.

The key comes from the app, since only the app knows two requests are one press of Send. Our price is a key and a unique index on every job, plus a cleanup job for bodies a crash left behind. Our users' retries are now safe; our own come next.

## Step 4: Survive a worker that dies mid-delivery {#worker-crash}

Say a worker takes Maya's job and hands the mail to Larkmail. Larkmail answers that it has it. Then the worker dies, before it marks the job done.

> Think first: The worker dies after Larkmail took the mail and before it marked the job done. What happens to the job, and to Theo?

The worker could mark the job done first, then send. But a crash in between loses a mail we accepted. A lost mail is worse than a duplicate, so we mark it done after.

Then the job must come back if its worker dies. So a worker takes a job with a **lease**: a claim on the job that runs out by itself after {{lease_min}}. The job row records when it ends, and after that the job is due again.

{{figure: crash@crash}}

Each new lease raises the job's attempt number, a count of times it was handed out. A worker's "done" or "try later" applies only while the job still holds that worker's number, checked in one atomic step. So a worker that comes back late can't undo a newer attempt.

A worker cuts off a whole delivery, connection and answer, at {{send_timeout_min}}. That's under the lease, so a slow delivery gives up before its claim runs out.

{{figure: crash@comes-back}}

So delivery is at least once: no accepted mail is dropped, and a few go twice. A crash between Larkmail's "got it" and our "done" sends the mail again, as {{fig:crash}} shows. So does an answer lost or past the cut-off. Some servers drop a repeat of a message id they've seen, but we can't count on that.

How rare is a duplicate, then? Say {{crashes_per_day}} worker crashes a day, each worker with up to {{inflight_per_worker}} under way. That's at most {{dup_candidates}} a day at risk, one mail in {{dup_one_in}}. Lost or late answers add some, which we measure.

That covers our side failing. Next, the other end fails: Larkmail goes down.

## Step 5: Retry a server that's down for hours {#server-down}

On Monday morning, Larkmail goes down for {{outage_hours}}. Every try gets no answer, so each job must be tried again later. Its mail piles up to {{backlog_msgs}}, {{domain_share}} of everything we send in those hours. Maya's invoice is among them.

> Think first: Larkmail has been down for {{outage_hours}}. How often should each queued job try again?

Try the simplest answer: retry every job every {{base_retry_min}}. Now look at the moment Larkmail comes back. Every job retries within those first minutes, so the backlog hits it at {{flat_retry_qps}}.

{{figure: retry-rates}}

Larkmail takes at most {{domain_limit}} from us, so that's {{flat_over_limit}} too much. It refuses most of them, and they come back again. Flat retries also waste the outage: over {{give_up_days}}, a job would make {{flat_attempts}}, nearly all against a dead server.

So grow the wait after each failure. It starts at {{base_retry_min}} and doubles each time, up to a cap of {{retry_cap_hours}}. That's **exponential backoff**: waiting twice as long after each failure, up to a cap. A job now makes {{total_attempts}} over {{give_up_days}}.

{{figure: waits}}

{{fig:waits}} follows Maya's invoice through an outage from 9:00 to 15:00. Accepted at 9:10, it's tried at 9:15, 9:25, 9:45, 10:25, 11:45 and 14:25. Larkmail is back at 15:00, but the invoice waits for its 18:25 try.

Each wait also gets a random spread, say up to a tenth either way. Jobs that failed together then don't come back together.

Who keeps the time? The worker sets the job's next try and lets it go. Then the queue machine holding the job compares that with its own clock. Workers' clocks drift apart, so they never decide.

The weak spot shows in that figure. A job reaches the cap only after {{ramp_hours}} of failing. Mail queued early, like Maya's, waits up to {{retry_cap_hours}} after Larkmail is back. Mail queued late still has short waits, so it comes back in a rush.

There's a bigger waste, though. All through the outage, every new mail to Larkmail still makes its first try.

## Step 6: Stop knocking on a server that's down {#dead-server}

A server that's down often doesn't answer at all. So each try waits out the whole timeout, {{connect_timeout_s}}, before it gives up. A timeout is how long we wait for an answer before we stop.

> Think first: Larkmail doesn't answer at all. Why should mail to other servers care?

Take the busiest hour, when traffic runs at {{peak_factor}} the day's average. New mail for Larkmail still makes its first try, and each try holds a connection for the whole timeout. That's {{tied_slots}} open at once, all waiting on Larkmail.

A normal delivery takes {{deliver_s}}, so all the healthy mail needs only {{healthy_slots}}, as {{fig:tied-up}} shows.

{{figure: tied-up}}

The workers are shared. While they wait on Larkmail, mail to every other server waits for a free worker, so Larkmail's outage slows everyone.

| Option | Verdict |
|---|---|
| A shorter connect timeout | Works at a cost: less waste, but every new mail still tries, and a slow, healthy server gets cut off |
| More workers | Works at a cost: {{extra_workers}} more, whose only job is to wait on a dead server |
| A cap on connections to each destination | Works at a cost: Larkmail holds only its share, but every new mail still waits out a timeout and fails |
| A down mark for each destination, with a probe | Our pick |

So keep a mark for each destination: up or down. The marks live in a pacer, a small service between the queue and the workers. A worker asks the pacer before it connects, and tells it how the try went.

After a run of failed connections, the pacer marks Larkmail down. It then hands out none of Larkmail's jobs. They wait in the queue and make no tries at all.

Every {{probe_s}}, the pacer lets one job through as a probe. When a probe is accepted, it marks Larkmail up again. This is a **circuit breaker**: a switch that stops calls to a part that keeps failing, and tests it now and then.

{{figure: probe}}

Each check and each mark is one atomic step in the pacer. The pacer reads its own clock; a worker never sends it a time.

It isn't free: a wrong "down" mark delays mail by up to one probe interval. Backoff stays, for a server that's up but refuses one mail for now. And when the probe gets through, every held job for Larkmail is due at once.

## Step 7: Let a destination recover gently {#recovery}

At 15:00 a probe gets through, and {{backlog_msgs}} held jobs are due at once. Say it's the busiest hour, so new mail for Larkmail also comes at {{peak_domain_qps}}. Larkmail takes at most {{domain_limit}} from us, and Maya's invoice is somewhere in that pile.

> Think first: Larkmail is back. How do we deliver its backlog fast without knocking it over again?

| Option | Verdict |
|---|---|
| Release every held job at once | Breaks: Larkmail refuses most of them, and may treat us as a flood |
| Each worker sends Larkmail at most the limit divided by the workers | Works at a cost: an idle worker's share is wasted, and a new limit means telling every worker |
| One pacer with a limit for each destination, oldest first | Our pick |

The pacer gets a limit for each destination, beside its mark. It lets through at most {{domain_limit}} to Larkmail, however many workers ask. That's a **rate limit**: the most we send one destination in a second.

A limit a second isn't the whole answer. Step 2's Larkmail was slow but answering, at {{slow_answer_s}} a mail; sent its whole limit, it would hold {{slow_inflight}} open. So the pacer also caps deliveries under way to each destination. Each slot runs out by itself, so a dead worker's slot comes back.

{{figure: destination-state}}

The limit moves. When Larkmail starts answering "try later", the pacer lowers it, and raises it slowly once answers are good. Each grant, a yes to one worker's request for a turn, is one atomic step on the pacer's clock.

A worker first asks the pacer which destinations may run, then leases due jobs only for those. Held jobs are never touched while they wait. Go deeper shows the index on each queue machine that makes this cheap.

Once Larkmail is released, each queue machine hands out its oldest jobs first, and ignores their next try. Maya's invoice, held since 9:10, goes early. With new mail at peak, the limit leaves {{drain_qps}} for the backlog, which is gone after {{drain_hours}}.

{{figure: drain}}

Newest first, Maya's invoice could wait that whole time. Oldest first has its own price: a new mail to Larkmail waits for the pile ahead of it, up to {{new_wait_min}} for one sent at 15:00.

The pacer can fail, too. A worker whose call to it times out falls back to a small, fixed share of each limit. It can't see a lowered limit or a down mark, so the share is set low on purpose.

Some mail never gets through at all. Who tells Maya?

## Step 8: Tell the sender when mail can't arrive {#undeliverable}

Maya mistypes Theo's address, and Larkmail answers that there's no such user. Other servers don't come back within {{give_up_days}}.

> Think first: Larkmail refuses Maya's mail. When do we tell her, and how?

Read the class of each answer. Every SMTP answer starts with a three-digit code. A code starting with 2 means taken, with 4 means try later, and with 5 means never. {{fig:answers}} lists the ones that matter.

{{figure: answers}}

Giving up on the first refusal of any kind would be wrong. A server busy for a minute would fail every mail sent in that minute.

A refusal that means never bounces at once. A **bounce** is a report back to the sender that a mail couldn't be delivered. We write it straight into Maya's own inbox, as a mail from us that says which address failed and why. Its id is made from the job, so a worker that dies after writing it, before marking the job, can't write it twice.

A job still undelivered {{give_up_days}} after we accepted it bounces too. We count that by the job's age, not its tries, since a job held while Larkmail was down made no tries. A sweeper on each queue machine finds old jobs by accepted time, held ones included.

{{figure: job-life}}

{{fig:job-life}} shows every state a job can be in. Two rules keep bounces safe. A bounce goes only to our own user, who signed in to send, so it can't hit a stranger. And a bounce is never bounced.

An address that answered "no such user" goes on a list of refused addresses. Big providers trust a sender less when it keeps mailing dead ones. The entry lapses after some months.

One gap stays. A server that answers "try later" for what is really permanent costs {{give_up_days}} of tries before Maya hears. So after a few hours, we tell her we're still trying.

Mail going out is done. Now Theo replies, and his mail comes to us.

## Step 9: Receive mail from other servers {#receive}

Theo replies. Larkmail's server needs to find a server of ours that takes mail, and connect to it.

> Think first: Theo's reply reaches our receiving server. When may it tell Larkmail "got it"?

Our receiving servers are listed for our domain, so other servers can find them. That listing is an **MX record**: the entry in a domain's listing that names the servers that take its mail. Larkmail looks it up and connects to one of ours.

Wanted mail comes in at {{inbound_legit_qps}} on average. For each mail, the receiving server writes the body to the message store and a row into Maya's mailbox. It answers "got it" only once a majority of each one's copies hold it. Answer first and then crash, and the mail is lost, since Larkmail has already let it go.

{{figure: receive-order@stored}}

If the write fails, we answer "try later", and Larkmail keeps the mail and retries. A failure on our side costs a delay, never a lost mail.

The mailbox store is split across many machines. Each slice is a shard, and the mailbox id picks it, so all of Maya's rows live together.

If our answer was lost, Larkmail sends the mail again. Every mail carries a Message-ID, a name the sender wrote into it. But the sender picks it, so two different mails can share one, by mistake or on purpose.

{{figure: receive-order@repeat}}

So we don't store by it alone. The body goes under our own id, made from the sender, the Message-ID and a hash of the body. The mailbox row is unique on mailbox and that id, and points at the body. A true repeat finds both already there, and lands once.

A repeat whose body changed on the way, say with a header added, lands twice. That's rare, and harmless. The bigger problem is what connects to us: only {{legit_pct}} of it is mail anyone wants.

## Step 10: Turn away spam before reading it {#spam}

Only {{legit_pct}} of what arrives is wanted, so everything arriving comes to {{arriving_qps}}. Say scanning one body takes {{scan_core_ms}} of processor time. At the busiest hour, with machines {{target_util}} busy, scanning every body takes {{no_early_cores}}, most of it spent on spam.

> Think first: Most of what arrives is spam. What could we decide before reading a single body?

| Option | Verdict |
|---|---|
| Accept everything and scan every body | Works at a cost: {{no_early_cores}} at peak, most of it on spam |
| Accept, then bounce what turns out to be spam | Breaks: spam forges its sender, so the bounce floods innocent people |
| Judge the sender first, then scan what's left | Our pick |

An SMTP conversation has an order. The other server says hello, then who the mail is from, then who it's for. Only then does it send the body. So we can judge the sender before the body comes.

{{figure: conversation}}

First we look at the connecting address and its **sender reputation**, a score built from what it sent before. Then we check it may send for the domain it claims, from the list of senders that domain publishes. An address we don't have, or a full mailbox, is refused at the recipient line.

Turning away {{early_reject_pct}} of the unwanted mail before the body leaves {{scanned_qps}} to scan. That takes {{scan_cores}} at peak.

{{figure: scan-cores}}

Once the body has come, we check its signature. A good one proves only that the signing domain sent it, unchanged, and a spammer can sign with a domain of its own. So the signing domain must match the From line, the sender Maya will see.

Then the scanner scores the body. The worst are refused in the same conversation, doubtful ones go to Maya's Spam folder, and her own rules sort the rest. If the scanner is down, we answer "try later", and the other server keeps the mail.

We refuse during the conversation, never accept and bounce later. A refusal is only an answer to the server still connected; we send nothing ourselves. A bounce would go to the forged From address, and land on someone innocent.

The trade-off: a wanted mail from a sender with a poor name is refused for now. A good server tries again; a careless one doesn't.

Theo's reply passes and lands in Maya's inbox. Her phone, laptop and tablet all need to show it.

## Step 11: Keep a mailbox the same on every device {#devices}

Theo's reply lands. Maya's laptop is open, her tablet is asleep, and her phone was offline for a day. Each must end up showing the same inbox.

> Think first: Maya's phone was offline for a day. How does it learn what changed, without reading her whole mailbox?

Mailboxes change a lot: {{change_qps}}, counting new mail, reads, moves and deletes. A device could fetch the whole mailbox and compare, but that cost grows with the mailbox, every time.

Instead, give each mailbox one numbered list of changes, a **change log**. Every change gets the mailbox's next number: a new mail, a read mark, a move, a delete. The number is written in the same transaction as the change, one all-or-nothing write, so both happen or neither does.

One leader writes each mailbox. The mailbox is kept on a few machines, and the leader is the one copy that takes writes. With one writer, the numbers come in order, with no gaps.

A device remembers the last number it saw, and asks for what came after.

{{figure: change-list@list}}

Maya's list is at 41. The laptop has seen 41, and the phone 38. Theo's reply becomes change 42, and the laptop gets it. The phone comes back, asks for everything after 38, and gets 39 to 42.

{{figure: change-list@phone}}

When nothing is newer, what should a device do? Online devices come to {{connections}}. If each asked every {{poll_s}}, that's {{poll_qps}}, nearly all answered "nothing new".

So the request waits instead. If nothing is newer, it stays open at a gateway, a server that holds device connections, until a change comes. After {{hold_min}} with no change, the gateway answers "nothing new" and the device asks again. This is often called long polling.

{{figure: poll-load}}

Those timeouts make only {{reask_qps}}, as {{fig:poll-load}} shows.

Before it waits, the gateway asks the mailbox's leader to tell it of the next change. Then it checks the latest number once more, so no change slips in between, as {{fig:waiting-request}} shows.

{{figure: waiting-request}}

One gateway holds {{conn_per_gateway}}, and we run it at {{target_util}}. So {{connections}} need {{gateways}}.

A change is shown only once a majority of the mailbox's copies hold it, so a failed leader can't take back a change a device saw. The list is kept for {{sync_days}}, {{changelog_bytes}} for every mailbox together. A device away longer reads its mailbox whole, once.

That leaves one leader per mailbox, which caps how fast one mailbox can change. And now the problem from the start: two devices change one mail, and one of them was offline.

## Step 12: Settle two devices that change one mail {#two-devices}

Theo's reply came in as change 42, and the phone synced to it. Then, on the train, the phone marked it read. A minute later the laptop deleted it. The phone comes back and sends its read mark, which carries a later time than the delete.

> Think first: The phone's read mark reaches us after the laptop's delete, with a later time on it. What does the mailbox hold?

Keeping the change with the later time fails. The phone's clock runs two minutes fast, so its mark, made first, looks newest. It wins, and the deleted mail comes back. Applying changes in the order they arrive fails the same way, since the mark arrives last.

{{figure: two-devices@by-clock}}

Clocks can't decide. What decides is what each device saw when it made its change.

So give each mail a version, a number that goes up with every change to it. Theo's reply arrived at version 1. A device sends each change with the version it saw, and the mailbox checks it in one atomic step. This is **optimistic concurrency**: a change goes through only if what it was based on hasn't changed since.

Three rules settle a flag, a move and a delete:

- A delete applies at any version. It's the last word on a mail. It stays in the list as a marker, so a device that catches up learns of it, and the body goes later.
- A flag, such as read or a star, or a move to another folder, is refused on a deleted mail.
- A flag or a move sent from an older version is refused too. The device catches up, decides again, and sends it once more. So if the phone marks a mail read and the laptop stars the same mail, both stand.

Back to Maya. The laptop's delete was change 43, and it made the mail version 2. The phone sends "read, from version 1", and the mailbox refuses it, since the mail is deleted. The phone asks for changes after 42, gets 43, and drops the mail.

{{figure: two-devices@by-version}}

Every device shows the mail gone. All it costs is that a device sometimes has to catch up and try again.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. The first is Maya's invoice on a normal day.

{{figure: flow-send}}

1. Maya presses Send. The app makes a request key and sends the mail to the submit server.
2. The submit server writes the body to the message store, adds the job to the queue, and a copy to her Sent folder.
3. Once a majority of the queue's copies hold the job, Maya sees "Sent".
4. A worker takes the job with a lease, and asks the pacer for a turn with Larkmail.
5. It hands the mail to Larkmail. Larkmail answers that it has it.
6. The worker marks the job done, under its attempt number.

The second is Theo's reply coming in.

{{figure: flow-receive}}

1. Larkmail looks up our receiving servers and connects.
2. We check the sender before the body. Larkmail passes.
3. The body comes. Its signature checks out, and the scanner scores it as wanted.
4. We write the body and a row in Maya's inbox; the change gets number 42.
5. Only then do we tell Larkmail we have it.

The third is the reply reaching Maya's devices, on a day with no delete.

{{figure: flow-sync}}

1. The laptop's waiting request wakes with change 42.
2. The phone comes back and asks for everything after 38.
3. Maya reads the reply on the phone. The phone sends "read, from version 1".
4. Nothing else changed the mail, so the mailbox applies it as change 43, and the laptop's request wakes with it.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: a repeated send, a crashed worker, a server that's down, spam, and two devices. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how much mail, how bad a loss or a duplicate, how many devices |
| 5 | Steps 1 and 2: send while Maya waits, then accept and queue |
| 10 | Steps 3 and 4: the request key, the lease, how rare a duplicate is |
| 12 | Steps 5 to 8: growing waits, the down mark, the limit, bounces |
| 6 | Steps 9 and 10: receiving, and judging the sender first |
| 7 | Steps 11 and 12: the change list and versions |

Don't open with arithmetic. Give the rates from the scope, then do each sum where it decides something. Here, that's the backlog against Larkmail's limit, the connections a dead server holds, the cores spam would cost, and the requests a timer would make.

Expect a push on one of these. Each is answered under Go deeper.

- A worker stalls past its lease, then wakes. What happens?
- A mailbox's leader fails. Can a device see a change vanish?
- One of our accounts is hijacked and sends spam. What protects the rest of our mail?
- How does search keep up with reads and deletes?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one invoice out and one reply back, and let each hop break. Each fix lives somewhere on the final map.

1. Sending while Maya waits: accept first, on a durable queue, and deliver later.
2. A phone that sends twice: a request key, with every write keyed by it.
3. A worker that dies: a lease and an attempt number. Delivery is at least once, and we know how rare a repeat from crashes is.
4. A server down for hours: growing waits, a down mark with a probe, and a limit that drains the backlog oldest first.
5. Mail that can't arrive: a bounce into the sender's own inbox, decided by the job's age.
6. Receiving: store before "got it", and judge the sender before the body.
7. Devices: a numbered change list per mailbox, a request that waits, and versions, so an old change can't undo a newer one.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### A worker that stalls past its lease {#stall}

A worker can stop without dying: a long pause, a frozen machine. Its lease runs out, so a second worker takes the job with the next attempt number. The second worker delivers and marks the job done.

Then the first wakes and tries to mark the job done too. Its "done" names the old attempt, so the queue refuses it.

{{figure: stall}}

The stalled worker may also send its copy of the mail when it wakes, one more case of at least once. The cut-off keeps it rare. A delivery stops at {{send_timeout_min}}, well inside the {{lease_min}} lease, so a worker that's merely slow gives up before anyone else starts. Only a pause longer than the lease leaves two.

### A mailbox leader fails {#failover}

Each mailbox has a leader and a few copies. The leader numbers each change and sends it to the copies. It answers the device, and shows the change to other devices, only once a majority hold it.

Say the leader numbers Maya's star as change 44, then fails before any copy gets it. The copies pick a new leader, the one holding the most changes, here up to 43. The star never reached a majority, so no device saw 44, and the new leader can give 44 to the next change.

{{figure: failover}}

The device that sent the star hears nothing back. It times out and sends again, and the star becomes the new 44. Copies kept without waiting for a majority would be faster, but a failover would lose the last changes. A device could then have seen a number that later means something else.

### The biggest destination and the busiest mailbox {#biggest-destination}

Larkmail takes {{domain_share}} of our mail. Its jobs are spread over every partition by the hash of sender and key, so no machine holds all of them. One shared limit at the pacer keeps the total under {{domain_limit}}.

How do millions of held jobs stay out of the way? Each job row carries its state, accepted time and lease end. Each queue machine keeps an index on destination and accepted time, a sorted list that finds those rows without reading the rest. A worker leases only for destinations the pacer allows, so held jobs are never read until released.

On release, each machine walks that index from the oldest, skipping the backoff's next try. The order is oldest first on each machine, and close to it overall.

The pacer is small: a few numbers per destination, and a few thousand grants a second at peak. Run it with a standby that takes over, and let the workers' low fallback share cover the gap.

The busiest mailbox is the other side: a shop's order address that gets hundreds of mails a second. Its one leader takes every change. Group its changes in batches, one number per batch, and wake devices once per batch, not once per mail.

### A device offline longer than the kept changes {#long-offline}

Say Maya's phone sits in a drawer for two months. The list keeps only {{sync_days}}, so the number the phone asks from is gone. The gateway answers "too old", and the phone reads the mailbox whole, once, with its latest number. From then on it asks for changes as usual.

{{figure: resync}}

A gateway can die too, and drop thousands of waiting requests at once. Each device reconnects to another gateway after a random pause, so the others don't get the whole crowd in one second. Each still asks from its own number, so nothing is missed.

### Keeping our own name clean {#our-reputation}

Other servers judge us the way we judge them. If one of our accounts is hijacked and sends spam, Larkmail may start refusing all our mail.

So each account gets a sending limit per hour and per day, lower for new accounts. A sudden jump, or many bounces, pauses the account until its owner signs in again. We sign every mail we send, so others can prove it came from us. Bulk mail, such as newsletters, goes out from its own sending addresses, which keeps its name apart from personal mail.

### Searching a mailbox {#search}

Search keeps an index per mailbox: for each word, the mails that hold it. The index is fed from the change list, like any device. It remembers the last number it saw and asks for what came after, so a deleted mail drops out of search within seconds. Splitting the index by mailbox id, like the mailbox store, keeps each search on one machine.

### Big attachments and many recipients {#big-mail}

An attachment is stored once in the object store, and the mail points at it. A mail to five people at Larkmail is one job, since one conversation can name several recipients.

Larkmail may take one and refuse another, so the job keeps each recipient's answer. It's done when every recipient has a final answer, and a refused one bounces alone. A mail to thousands goes at the pacer's pace, and counts against the sender's limit.

### Other ways and next steps {#other-ways}

Did my mail arrive? "Got it" means the other server took responsibility, and that's all we can know. A mail can still bounce later from inside Larkmail, and that bounce comes to Maya as a new mail. Read receipts aren't ours to promise.

Mail between two of our own users still goes through a job and the same checks. But the worker writes it straight into the other mailbox, the way a receiving server would, with no SMTP hop.

Mail that must arrive within a minute, such as a sign-in code, can get its own queue and workers. It also needs a small share of each destination's limit kept for it, or a backlog draining to the same server still holds it up.

Several regions: each mailbox lives in one home region, so its change list keeps one leader. Sending can run in every region, with the pacer's limits split between them.

When people mark mail as spam, that feeds the sender checks. An address that many people mark loses its good name.
