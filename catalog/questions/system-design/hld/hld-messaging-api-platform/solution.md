## The question {#question}

Many businesses want to send chat messages to their customers. They share one platform: a business calls our API, and we get the message to the customer's phone.

At 10:00, someone cancels at Lark Clinic. The clinic offers the free slot to its patient Ravi: "Hi Ravi, a slot opened today at 16:00. Reply YES to take it." The same morning Bazaar, a big shop on the same platform, sends its sale to 3 million people.

{{figure: question}}

We'll follow Lark's message out to Ravi's phone, and his YES back. Then we'll see what Bazaar's sale does to the next one.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Who carries the messages to people's phones? | A chat network we don't own. We call its API. It takes {{network_rate}} from us, for all our businesses together. |
| What may a business send? | To start a chat, only a template the network has approved, with the blanks filled in. After the customer writes, free text for a day. |
| What must a business know about each message? | For each person: sent, delivered, read or failed. |
| If we call the network twice with one message, does it drop the repeat? | Don't count on it. But we may attach our own id to a message, and every receipt for it carries that id back. |
| How soon must a single message go out when a big sender is busy? | Within {{send_goal}} while the network is healthy. A sale may take longer. |
| What does a plan limit? | How fast a business may hand us messages, and how many it may send in a month. |
| Does a bigger plan get more when the network is busy? | Yes, a bigger share of the network when several businesses are waiting. |

So a business can send a template message to one person, or to each person on a list, and see the status of each one. A customer's reply reaches the right business, in the right chat. And a message we said yes to is kept, whatever crashes, until it's sent, failed or out of time.

We're not building the screens where people write templates and read replies. We leave out pictures and files, invoices, and a strict order between two messages to one customer.

## The numbers that matter {#numbers}

Three numbers decide the design. We assume all three.

- **{{network_rate}}** is all the network takes. More machines on our side can't change it, so the businesses must share it.
- **{{sale}}** go out in one big sale. That's how long the line gets when one business writes to everyone it knows.
- **{{businesses}}** share the platform. That's how many may want a turn at once, so it decides how long a turn takes to come round.

{{all-numbers}}

## Step 1: Send one message {#one-message}

Lark wants to offer Ravi the free slot, with one call. But the network carries a first message only if it's built from a template: a fixed text with blanks, approved in advance.

> Think first: Lark wants to offer Ravi the slot. What must its call carry, and what do we do with it?

The call names an approved template and gives the values for its blanks.

```json
POST /messages
Authorization: Bearer <Lark's secret key>

{
  "template": "slot_offer",
  "values": {"name": "Ravi", "time": "16:00"},
  "to": ["<Ravi's number>"]
}
```

Our API server, the machine that answers these calls, looks up who owns the key, a secret string. It fills the template's blanks, as {{fig:template-fill}} shows. It saves a row in the message store, a database: the business, the customer, the text and a status. Then it calls the network, and answers Lark.

{{figure: template-fill}}

A business that shares a system with others is called a **tenant**. Every row carries its tenant, so no business can ever read another's messages.

A call may also carry a list of up to {{call_max}}. Then each person gets a row of their own. Ravi may have read his message while another patient's phone is off, and one status can't be true for both.

For now, every message leaves from one phone number, ours. And Lark's call stays open until the network has answered ours. So Lark waits exactly as long as the network makes us wait.

## Step 2: Answer without waiting for the network {#accept-first}

One morning the network takes ten seconds to answer, not a fraction of one. Every call to us stays open for ten seconds too. The API servers fill up with waiting calls, and Lark's next call can't get in.

> Think first: The network takes ten seconds to answer. How do we stop Lark from waiting with us?

| Option | Verdict |
|---|---|
| Add API servers to hold the waiting calls | Breaks: Lark still waits as long as the network does, and a slower network fills the new servers too |
| Answer first, and save and send afterwards | Breaks: a server that crashes after its answer loses a message we said yes to |
| Save the row, put its id in a waiting line, then answer | Our pick |

So we split taking a message from sending it. The API server saves the row with the status "accepted", and puts the message's id on a **queue**. That's a waiting line of work: one part adds to it, and another takes from it. Only then does it answer Lark: "accepted", with our id. Lark can ask for the message's status by that id at any time.

Senders, a group of workers, take ids off the queue and call the network. If the network is slow, a sender waits, and Lark doesn't.

{{figure: slow-call}}

An id can end up on the queue twice, so two senders may pick up the same message. That's why a sender first claims the row. It turns the status from accepted to sending in one atomic update, meaning nobody can get in between the check and the change. Only one sender can win.

```sql
UPDATE messages SET status = 'sending'
WHERE id = :id AND status = 'accepted';
-- 1 row changed: it's ours to send. 0 rows: someone else has it.
```

The row is the truth, and the queue only says what to look at next. A queue can lose an id, and a sender can die after its claim. So a small job, the sweep, looks for rows that have sat too long, and puts them back on the queue or settles them. Go deeper shows how.

"Accepted" is a promise to try. It isn't "sent", so Lark must learn the rest later. And if the server crashes before it answers, Lark hears nothing at all. It doesn't know whether to call again.

## Step 3: Make a repeated call harmless {#once}

We save Lark's offer, but our answer is lost on the way back. Lark's software sensibly calls again. Now there are two rows, and Ravi gets the same offer twice.

> Think first: Lark never got our answer, so it calls again with the same offer. How does Ravi get it only once?

We could look for the same text to the same person. But two honest reminders can have the same words, and a retry can come hours later. Only Lark knows whether a call is a repeat, so Lark has to tell us.

It puts its own reference on each message, such as offer-418, and sends the same one when it calls again. A reference that makes a repeat harmless is called an **idempotency key**.

The store keeps one row for each business, customer and reference. A unique index does this: a rule in the database that refuses a second row with the same values. A list call has one reference, and each person on it still gets one row.

{{figure: called-twice}}

Looking the reference up first, then inserting, isn't enough. Two calls at the same moment both look, both find nothing, and both insert. With the index, the insert itself is the check.

Two details remain. If the row is still only accepted, we put its id on the queue again, in case a crash skipped that. The claim makes the extra id harmless. And the same reference with different text is a mistake, so we refuse the call.

The cost is small: a reference on every message, and one more index to update. But this covers only calls to us. Our own call to the network can lose its answer too, and Go deeper takes that case.

The offer has left, once. Now Lark wants to know what became of it.

## Step 4: Follow each message to the phone {#receipts}

The network tells us about Ravi's message a piece at a time: delivered, then read. The two pieces travel separately. "Read" arrives first, and "delivered" lands after it. If we save each one as it comes, Ravi's row goes back from read to delivered.

> Think first: "Read" reaches us before "delivered". What should Ravi's row say after both?

First, how a receipt reaches us. We give the network a **webhook**, a web address it calls when something happens. A small service there, the receiver, finds the row by the id we attached when we sent the message.

It saves the change before it answers. If it crashes first, the network gets no answer, and posts the receipt again.

Now the order. A status may only move forward, in this order: accepted, sending, sent, failed, delivered, read. The check and the change are one statement again. Here `step_of` gives a status's place in that order.

```sql
UPDATE messages SET status = 'delivered', posted = false
WHERE id = :id AND step_of(status) < step_of('delivered');
```

{{figure: status-order}}

So a late or repeated receipt changes nothing. The sender's "sent" follows the same rule, since a receipt can beat it to the row.

Most messages skip "failed". It sits before "delivered" because the network can be wrong: it may report a failure, and the message arrives after all. Then "delivered" still wins. Only we ever move a row back, to try a send again. That's step 11.

Lark hears the news the same way. It gives us a webhook of its own, and a worker called the notifier posts each change there.

The write that changes the status also marks the row "not yet posted", so a crash between saving and telling can't drop the news. The notifier looks for marked rows, and one post can carry many of them. Once Lark answers, it clears each mark, but only if that status hasn't moved on since.

The cost is writes. Each message now writes its row about {{writes_per_message}}. Five are its statuses, from accepted to read. The other three clear the mark, once Lark knows of sent, delivered and read.

Lark may also hear the same news twice, if its answer to us is lost, so each change carries an id that Lark can check.

And "delivered" is only what the network tells us. A phone that hides read marks stays at delivered for good.

A receipt finds its row because it carries our id. A customer's reply is new, and carries no id of ours.

## Step 5: Bring a reply to the right business {#replies}

Ravi types YES. But every business sends from our one number, and at 10:02 Bazaar's sale reached him from it too: "Reply YES for 10% off." Whose YES is it?

> Think first: Ravi types YES. Both Lark and Bazaar wrote to him this morning. How do we know whose YES it is?

| Option | Verdict |
|---|---|
| Share one number, and give the reply to whoever wrote last | Breaks: Bazaar wrote last, so Lark's YES goes to the shop |
| Share one number, and read which message the reply quotes | Works at a cost: it's right when Ravi taps "reply" on the message, and a guess when he just types |
| A number for each business | Our pick |

{{figure: whose-yes}}

With a number for each business, the reply itself says where it belongs. The number it was sent to names the business. The number it came from names the customer. The pair is the **conversation**: everything between one business and one customer.

The receiver saves the reply in that conversation, and only then answers the network. The network may post the same reply twice, so a unique index on its id for the reply keeps one copy. The reply is marked "not yet posted", and the notifier takes it to Lark just like a receipt. If Lark's server is down, the reply waits in the store.

The cost: each new business needs a number registered with the network before its first message.

The round trip is done. Now Bazaar's sale uses the same parts.

## Step 6: Split the message store {#split-store}

While Bazaar's sale goes out at the network's full speed, every message writes its row about {{writes_per_message}}. That's {{store_writes}}. One database takes about {{db_writes}}.

> Think first: The rows must be split over several databases. What should decide which one a message goes to?

{{figure: store-load}}

So we split the rows over several databases, called shards. We need {{shards}}, each run at most half full. The spare half is for busy moments, such as a sale handed to us faster than it goes out.

What picks the shard for a row is the **shard key**.

| Split by | Verdict |
|---|---|
| Business | Breaks: the whole sale lands on Bazaar's shard, which is the overload we started with |
| Message id | Breaks: a repeated call gets a new id, lands on another shard, and is saved twice |
| Conversation | Our pick |

We take the business and the customer together, turn the pair into a number with a hash, and that number picks the shard. A hash always gives the same number for the same input, and spreads different inputs evenly. So Bazaar's sale spreads over every shard, and Ravi's chat with Lark sits whole on one.

{{figure: find-the-shard}}

The checks from the earlier steps still hold. A repeated call names the same business and customer, so it reaches the same shard, and meets the same unique index. A receipt names only our id, though. So we start the id with a short piece of that hash, enough to find the shard, as {{fig:find-the-shard}} shows.

A shard can die, and we promised to keep what we accepted. So each shard has a full copy on two other machines, and a write counts only once one of them has it too. When a shard dies, the copy with the newest writes takes over, and has every message we said yes to.

That safety has a price: every write waits a few milliseconds more for a second machine. The split has one too. "How many of the sale were read?" now has to ask every shard.

The store keeps up. The network still takes only {{network_rate}}, and the sale is in the queue.

## Step 7: Keep one sale from blocking everyone {#fair-share}

Later that morning, Lark has another free slot, and offers it to another patient. Bazaar has just handed in its sale, so {{sale}} are in the queue ahead of it. At the network's rate, Lark's offer waits {{sale_wait}}. We promised {{send_goal}}.

> Think first: Lark's one message is behind {{sale}} from Bazaar, and the network won't go any faster. What do we change?

One user of a shared system who slows down everyone else is called a **noisy neighbor**. More senders won't help, because the network takes the same number a second however many of us call it.

| Option | Verdict |
|---|---|
| Cap every business at an equal part of the network | Works at a cost: Lark never waits, but the sale takes {{capped_sale_days}}, even while the network sits idle |
| Send urgent messages first | Breaks: each business says what's urgent, so a shop can mark its whole sale urgent |
| A queue for each business, served in turns | Our pick |

Give each business a queue of its own. One new part, the dispatcher, goes round the queues that have something waiting. It takes one message from each, and hands it to a sender. It never goes faster than the network's rate.

Say ten messages are waiting. Bazaar has six, B1 to B6. Pip Games, a small studio, has three, P1 to P3. Lark has one, L1.

{{figure: waiting@turns}}

In one queue, L1 goes 10th. With a queue each, L1 goes 3rd, and Bazaar's six still all go out.

Now Lark's wait depends on how many businesses are waiting, not on how much they send. Even if all {{businesses}} have something waiting, a full round is one message from each. At {{network_rate}}, that takes {{round_wait}}. An empty queue is skipped, so when only Bazaar is sending, Bazaar gets the whole network.

The dispatcher runs as one copy, with a second one ready to take over. The queues hold only ids, so they can be built again from the rows. The cost falls on the sale, which takes longer whenever others are sending.

For now, every business gets the same turn, whatever it pays.

## Step 8: Give a bigger plan a bigger share {#weights}

Bazaar pays for a bigger share of the network when it's busy. But when Pip Games sends a long list of its own, equal turns give both the same speed.

> Think first: Bazaar pays for a bigger share than Pip Games. What's the smallest change to the turns that gives it one?

Serving the bigger plans first is too much. While the sale is waiting, nobody on a small plan would send anything.

Instead, let a plan set how many messages a business may send in one turn, its weight. Bazaar's weight is 3. Lark's and Pip Games' are 1. Going round in turns is called round robin, so this is **weighted round robin**.

{{figure: waiting@weights}}

The order starts B1, B2, B3, P1, L1. So L1 now goes 5th: two places later than with equal turns, and still five ahead of the single queue.

A queue that runs dry gives up the rest of its turn, and saves nothing for later.

The cost is a slightly longer round for everyone. With {{big_plans}} on the big plan, the longest round is {{weighted_round}}. Add a fraction of a second for the call itself, and Lark is still well inside {{send_goal}}.

Weights must stay small. With a weight in the thousands, Lark would wait behind thousands of Bazaar's messages again. And a weight buys a share of the network, never a finishing time.

The network is shared fairly now. The API and the store in front of it aren't.

## Step 9: Limit how fast a business may call {#rate-limit}

Pip Games ships a bug. Its new release calls us in a loop, each time with a full list and new references. That's {{loop_rate}}, and each one is a new row, so one write.

> Think first: Pip Games' bug sends us {{loop_rate}}. The turns at the network are already fair. What still breaks, and where do we stop it?

While a sale goes out, the store has room for {{store_spare}} more. The loop needs more than that. So the store falls behind for everyone, and Lark's own call slows down. Fair turns don't help, because every message is saved before it ever joins a queue.

So we check at the front door, before anything is saved. Each business has a **token bucket**: a limit that refills at a steady rate, and holds only so much. A message takes one token. With too few tokens left, the API answers 429, the standard code for "too many requests", and says when to try again.

{{figure: bucket}}

In {{fig:bucket}}, six calls for one person each come at once. Five get in, and the sixth is told to wait a second.

The bucket counts messages, not calls. The loop is only {{loop_calls}}, which looks harmless, but each call carries {{call_max}}, and takes a token for each. That sets a smallest size too: a bucket that holds less than one full call would refuse that call forever.

Pip Games' plan refills {{small_limit}}. After one bucketful, that's all of the loop that gets in.

Every API server must see the same bucket. So the buckets live in the limits store, a fast store kept in memory, such as Redis. Reading the bucket and taking from it is one atomic step there. If that store is down, each API server keeps a rough limit by itself, so calls still get in.

The plans' limits add up to far more than the platform takes, so that quiet hours aren't wasted. That's why fair turns are still needed.

But several sales handed in at once could fill the store. So one more bucket covers all the list calls together, and refills {{list_rate}}. No plan's own bucket refills faster than {{big_limit}}, so one business can't drain the shared one. If several do it together, a list call gets a 429, and a call for one person still gets in.

One thing gets past every bucket. A slow, steady sender never empties its own, and can still send far more in a month than it paid for.

## Step 10: Stop at the month's limit {#quota}

Lark's plan is 1,000 messages a month, and it has used 999. Two of its calls arrive together, at two API servers, A and B. Each reads 999, sees room for one more, and says yes. Lark ends the month at 1,001.

> Think first: Lark has one message left this month, and two of its calls arrive at the same moment. How do we let exactly one through?

Counting this month's rows on every call doesn't help. Both counts find 999, for the same reason.

Instead, take the message out of the month before accepting it. Each business has one counter for the month, kept beside its bucket. "Add this many, if the total stays within the plan" is a single atomic step. The first call makes it 1,000, and the second is refused.

{{figure: last-one}}

Taking your share before you use it is a **reservation**. It comes after the bucket and before the row. It's given back:

- when the row was already there, because the call was a repeat;
- when the message fails. Only the update that turned the row to failed gives it back, so a repeated receipt can't do it twice.

There's a trap here. Say the call that took the last message loses its answer, and Lark repeats it. The counter is full, so the repeat looks like one too many. Before refusing, the server looks for a row with that reference, and answers with it.

The counter only guards the door. What Lark is billed for is counted from its rows.

The two can drift apart. A server that crashes after reserving leaves the count too high, by up to one whole call. The limits store has a copy too, but it's filled a moment later. So after a crash the counter may miss the last second's adds.

So each day has a tally of its own. Every add goes to it, and every give-back comes off the day it was reserved in. Once a day is over, a job counts that day's rows, without the failed ones. It adds the rows minus the tally to the month's counter.

Say a message was reserved, and then failed. Its give-back came off both, so rows and tally agree at 0, and nothing is taken off twice. After a crash with no row saved, the tally says 1 and the rows say 0, so the counter drops by 1.

If the limits store is down, calls still get in without a reservation, and the same job adds them later. If the counter is lost, we count it again from the month's rows. Until it's right, a business may stop a little early, or go over its plan.

Every shared thing now has a guard, while the network keeps its usual speed.

## Step 11: Slow down when the network does {#slow-network}

The network has a bad hour, and can only take {{slow_rate}}. Nobody tells us. Our dispatcher still releases {{network_rate}}, and the rest pile up in calls that are already open. That's past the point where turns are taken.

If no call ever timed out, {{pile_up}} would be ahead of Lark's next one after a minute. Clearing them takes {{pile_wait}}. A timeout is no cure: a call that timed out may still have been sent.

> Think first: The network can suddenly take only {{slow_rate}}, and nobody tells us. Where should the waiting messages wait?

| Option | Verdict |
|---|---|
| Call again when a call times out | Breaks: a network that can't keep up gets still more calls, and Ravi may get the offer twice |
| Stop all sending until the network is well | Works at a cost: right when it's down, but here it wastes what the network can still carry |
| Limit the calls open at once | Our pick |

The messages should wait in their businesses' queues, where turns are still taken. So we limit how many calls to the network may be open at once.

A call normally takes {{call_time}}. At the full rate, that means {{open_calls}} are open at any moment. We set the limit at {{open_limit}}, so a small delay doesn't hold us back.

The senders share those calls out between them, and a sender asks for a message only when one of its calls is free. The dispatcher still never goes faster than the network's usual rate.

{{figure: open-calls}}

When the network slows, each call takes longer to finish. So calls come free more slowly, and we release more slowly, without being told. A slow part that makes the parts before it slow down too is called **backpressure**.

The network may also refuse a send at once, with "not now". That's a clear answer: Ravi doesn't have the message. So the sender sets the row back to accepted, and writes on it when to try next, a wait that grows each time. Then the sweep puts its id back on Lark's queue.

Quick refusals never fill the open calls, so they slow the dispatcher directly. It halves its rate at once, then climbs back a little each second, to find out how much the network takes now. An error that will never clear, such as a number that doesn't exist, marks the message failed.

In the bad hour, if every business is waiting, Lark's message can take {{slow_wait}}: {{slow_round}} for its turn, and {{slow_call}} for the call. The turn is slow because the same round now goes at {{slow_rate}}. That's about twice {{send_goal}}, but the promise was for a healthy network. Without the limit it was minutes, and growing.

Bazaar's sale takes far longer, and its queue grows. So each plan has a longest queue. Bazaar's holds {{queue_max}}, so its sale fits. A call that would go past that gets a 429, so the slowness reaches the business that causes it.

And Lark may give a message a last useful time. An offer for a slot at 16:00 is no use at 17:00. If the time has passed at the claim, the sender marks the message failed, and Lark is told.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. The first is Lark's call.

{{figure: flow-accept}}

None of what Lark waits for here is the network. The second flow starts when Lark's turn comes round.

{{figure: flow-send}}

The third brings the news back.

{{figure: flow-reply}}

And here's what each part keeps. Only the message store has to survive a crash whole. The queues and the counts can be built again from it.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: a repeated call, a reply that could be for two businesses, and one sale beside one small message. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: who owns the network, what it takes, what a plan limits |
| 10 | Steps 1 to 3: one call, answered early, safe to repeat |
| 8 | Steps 4 and 5: receipts out of order, and whose reply it is |
| 14 | Steps 6 to 8: the split store, fair turns, bigger shares |
| 8 | Steps 9 to 11: the front door, the month's count, a slow network |

Don't open with arithmetic. Give the network's rate and the size of a sale, then do each sum when it decides something. Here that's the wait behind the sale, the row writes, and the calls open at once.

Expect a push on one of these. Each is answered under Go deeper.

- The network never answered. Did Ravi get the message?
- The queues are lost. Are the messages?
- Bazaar's login codes wait behind Bazaar's own sale. Now what?
- A customer says STOP while a sale is going out.

What each level should show:

{{levels}}

## Recap {#recap}

We followed one offer out and back, then let a sale share the platform with it.

1. A row for each person, saved and queued before we answer.
2. A reference that makes a repeated call harmless.
3. A status that only moves forward, and a mark that stays until the business is told.
4. A number for each business, so a reply names its own conversation.
5. A store split by conversation, so a sale spreads and a repeat is still caught.
6. A queue for each business, served in turns, with more in each turn for a bigger plan.
7. A bucket at the front door, and a month's count taken before accepting.
8. A limit on open calls, so the waiting stays where the turns are taken.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### The network never answered {#lost-answer}

A sender calls the network, and no answer comes for {{call_timeout}}. Or the sender dies right after its claim. Either way the row says "sending", and nobody knows whether Ravi has the offer.

A receipt can settle it. If the network took the message, a receipt with our id usually comes soon, and moves the row forward. So the sweep gives it {{receipt_wait}} more before it acts.

{{figure: no-answer}}

If none has come, we must guess, and each guess can be wrong. Sending again may give Ravi the offer twice. Marking it failed may mean he never gets it. Exactly once isn't on offer.

So the business chooses for each message. A login code is worth sending twice. A payment reminder may not be.

One danger is left: a sender that was only slow, and wakes up after another took the row. So each claim adds one to an attempt number on the row, and every write by a sender names its attempt. A write with an old number changes nothing.

### The dispatcher or the queues are lost {#queues-lost}

The dispatcher runs as one copy, holding a **lease**: a right that runs out by itself unless its holder keeps renewing it. If the dispatcher dies, its lease runs out within {{lease}}, and the standby takes over. Until then nothing goes out, so Lark's offer can miss its {{send_goal}}. A shorter lease would switch sooner, but also when the dispatcher was only slow.

For a moment there may be two dispatchers. They may hand out the same id twice, but only one sender can claim it. They may also go over the network's rate, so a few sends are refused and tried again.

The queues sit in a fast store with a copy that's filled a moment later. After a crash, the copy may miss the newest ids. In {{fig:rebuild}}, the row for message 42 is there, but its id is gone, and the queue is empty.

{{figure: rebuild}}

The sweep finds it, with two rules:

- If the queue is empty, any row still accepted after {{sweep_wait}} was lost.
- If newer messages have joined since, the queue still runs in order. So an accepted row older than the first id in its queue was skipped.

Either way, the id goes back to the front of its queue. If it wasn't lost after all, the claim makes the extra id harmless. A refused row counts from its next try, so it isn't put back early. And if the queues are lost completely, the sweep builds them again from the accepted rows.

### A login code behind the same business's sale {#urgent}

Fair turns help between businesses, not inside one. When a Bazaar customer asks for a login code, that code joins Bazaar's queue behind the sale.

So give each business two queues, urgent and bulk. They share the business's one turn, and urgent goes first inside it.

{{figure: two-queues}}

A business can't cheat with this. If Bazaar marks its whole sale urgent, it delays only its own login codes. Its turn is no bigger, so Lark notices nothing.

### Posts that fail, and posts that lie {#business-down}

Lark's server is down for an hour. The notifier tries again after a second, then two, then four, up to a few minutes apart. After a day it stops posting. The replies stay in the store, and Lark can fetch what it missed through the API.

A dead server mustn't hold up the others, so each business may have at most {{posts_open}} open at a time.

That must still carry a sale. Sent, delivered and read make {{changes_rate}} for Bazaar. So a post carries up to {{post_max}}, and {{post_rate}} are enough. A business that answers in half a second keeps up.

Now the lies. Our webhook is a public address, so anyone could post a false "delivered" or a false YES to it. So the network signs each post with a secret that only the two of us share, and the receiver drops a post whose signature doesn't match. We sign our posts to Lark in the same way.

### A customer says STOP, or a sale is called off {#opt-out}

Ravi writes STOP to Bazaar. The receiver saves the reply, and marks the conversation stopped in the same write. The API then refuses new template messages to him from Bazaar.

But the rest of a sale may already be waiting, with a message to Ravi in it. So the check also happens at the last moment, when a sender claims the row. The conversation sits on the same shard, so this is one read in the same place. A stopped message is marked failed. Lark's messages to Ravi still go out, because a stop belongs to one conversation.

The same check stops a sale. Say Bazaar sees a wrong price after a thousand messages have left, and calls off the sale by its reference.

Each shard keeps a row for the sale, and we mark it called off on every shard before we answer. A sender reads that row at the claim, and marks the message failed. A restart doesn't lose the mark. A message already with the network can't be called back.

### Counting how a sale is going {#sale-progress}

"How many of the sale were read?" asks about millions of rows on every shard.

One counter for the sale would be simple to read, but every change would write that one row. Each must wait a few milliseconds, until the change before it has reached a copy. So one row takes a few hundred changes a second. A row that everyone needs is called a hot row.

One tally for each shard is still too hot: at full speed it would take {{tally_rate}}. So each shard keeps {{tally_rows}} for the sale, and the message's id picks one. That's about {{tally_row_rate}} each.

The tally changes in the same transaction as the message's row, meaning both change or neither does. A receipt that changes no status changes no tally, so repeats are never counted.

{{figure: tallies}}

To show how the sale is going, we add up the tally rows of every shard. {{fig:tallies}} does it for two shards with two rows each. The price is one more write for each change, so the store grows from {{shards}} to {{tally_shards}}.

### A template changes while messages wait {#template-change}

Lark edits its offer while old ones are waiting. Each row keeps the filled text and the template's version, so it goes out as it was accepted. The edit is a new version, which the network must approve first.

The blanks are checked when the call comes in. If one is missing, we refuse the call.

The network can also withdraw a template. The first send it refuses for that reason marks the template as withdrawn. After that, the API refuses new calls that use it, and senders mark the waiting ones failed.

Free text is allowed for a day after the customer last wrote. The conversation keeps that time, and we check it at the call and again at the claim.

### Other ways, and what comes next {#other-ways}

**A limit on each number.** The network may also limit each business's own number. Then the dispatcher keeps a bucket for each number too, and skips a business whose bucket is empty.

**A second network.** It could carry messages when the first is down. But the customer sees another app, and the reply comes back through there. So let the business choose it for each message, and count both as one conversation.

**Strict order for one customer.** Two messages to Ravi may be sent at the same moment, and arrive in either order. To keep them in order, send the second only once the first is delivered. Then one stuck message holds up the next.

**More shards later.** The id holds a piece of the hash, not the name of a shard. We cut the hash into many pieces from the start, and a small table says which shard holds each piece. Adding a shard moves some pieces, and no id changes.
