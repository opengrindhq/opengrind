## The question {#question}

An online shop tells its customers how their orders are getting on: paid, packed, shipped, delivered. Each customer chooses how to hear: by email, by text, or by a push message on the phone. Once the parcel has come, the buyer can review the item with stars and a few words. Other shoppers see the average and the newest reviews.

{{figure: question}}

We'll follow one order the whole way. Ines buys a desk lamp called Heron, and it's order 4812. She wants an email for every step, and a text as well when it's shipped and when it's delivered.

Here's one small problem to keep in mind. We ask a text provider to send "Your lamp has shipped". No answer comes back. Did Ines get it, and should we send it again? Step 4 answers that.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Who tells us that an order moved? | Payment, the warehouse and the carrier each report to the order service. Sometimes a report comes twice, or late. |
| How soon should a notice arrive? | Within a minute on a normal day. |
| If we can't tell whether a text went out, do we send it again or stay silent? | Send it again. A rare double is better than silence. |
| A notice is held up, and the order has moved on. Does the customer still want it? | No, the newer notice is enough. Except paid: that one is also the receipt, so it always goes. |
| Can someone review an item they sent back? | Yes. They received it. One review per buyer for each item, and they can edit it. |
| How fresh must the rating on a page be? | A couple of minutes is fine. But the writer should see their own review at once. |

So we tell customers about each step, on the channels they chose for it. We take a review only from someone who received the item. We show each item's average, its count of each star, and its newest reviews. And we keep spam and abuse off the page, and out of the average.

We're not building payment, packing or the choice of a carrier. We only hear the results. Marketing messages, and photos in reviews, are for later.

## The numbers that matter {#numbers}

Three numbers shape the design.

At peak, orders make {{changes_peak}}. We'll write four rows in the order database for each one, so that's {{order_writes}}.

One database takes about {{db_writes}}, so the orders fit on one. The first half of this question isn't about size. It's about what happens when a machine dies.

Reviews turn that around. People post {{reviews_peak}} at most, and open {{item_loads}}. So the rating must be ready before a page asks for it.

With so few reviews, we can also check each one, and update the rating as it's published.

{{all-numbers}}

## Step 1: Tell Ines that her order moved {#send-in-call}

Monday, 11:00. The carrier reports that order 4812 has shipped, and Ines should hear about it.

> Think first: The carrier reports that Ines's order has shipped. What's the least we need to email her?

One order service and one order database. The service saves the step, then calls an email provider: a company that delivers email for us. When the provider answers, we answer the carrier.

{{figure: order-steps}}

{{fig:order-steps}} gives each step a number: paid 1, packed 2, shipped 3, delivered 4.

The database keeps two things about an order. One is its history: each step, with the time it happened. The other is the order's own row, which holds the step it's at now.

Two things can go wrong with reports.

*The same report comes twice.* The history holds each step of an order once. So a second shipped changes nothing, and no second email goes out.

*A report comes late.* Say packed reaches us after shipped. The order must not go back. So its row changes only if the new step is higher:

```sql
UPDATE orders SET step = 2
WHERE id = 4812 AND step < 2;   -- the row says 3, so nothing changes
```

This is a **conditional update**: a change that happens only if a test on the row still holds. The database runs the test and the change as one act.

The late step still joins the history, and a step that is new to the history is still told to Ines. For paid, that matters: the notice is her receipt, however late the report comes. A late packed notice is only old news, and step 5 adds a rule that drops it.

The cost: the carrier has to wait until the email provider has answered. And the save and the email are two separate acts. What if the server dies between them?

## Step 2: Keep a notice when a server dies {#outbox}

The service saves shipped, then dies before it calls the provider. Ines never hears that her lamp is on its way.

{{figure: crash-between}}

The carrier got no answer, so it reports shipped again. But the history already has shipped, so the report looks like a repeat, and nothing happens.

> Think first: The server saved shipped, then died before it called the provider. How do we make sure that Ines still hears?

| Option | Verdict |
|---|---|
| Send first, then save the step | Breaks: Ines can hear of a step that was never saved |
| Save the step, then hand a message to a queue, a waiting line that workers take from | Breaks: the server can die between those two as well |
| Save the step and a row that says "tell Ines", together | Our pick |

Both things live in one database, so that works. A transaction is a group of changes that the database saves all together or not at all. So we put the need to send in the same transaction as the step. It's a row in a new table, the outbox: the notices that still have to go out.

```sql
BEGIN;
INSERT INTO order_steps (order_id, step, happened_at)
VALUES (4812, 3, '11:00');             -- a repeat fails here, and stops
UPDATE orders SET step = 3 WHERE id = 4812 AND step < 3;
INSERT INTO outbox (order_id, step, done) VALUES (4812, 3, false);
COMMIT;
```

Saving the outbox row together with the step it tells about is called a **transactional outbox**.

{{figure: one-transaction}}

Now the service answers the carrier as soon as this is saved. A separate worker, the notifier, looks for rows that aren't done, once a second. For now there's one of it. For each row it sends the email, then marks the row done.

If the notifier dies, the row is still there when it starts again. Every step that is new to the history gets its row this way, even a late one.

It costs one more row for each change, and up to a second before the notifier sees it. There's still a hole: if the notifier dies after the email and before its mark, the email goes twice. We agreed that a double is better than silence, and step 4 makes it rare.

First, something simpler is missing. Ines wants a text too.

## Step 3: Send on each channel she chose {#each-channel}

For shipped, Ines chose email and text. The notifier sends the email, then the text fails. If it runs the whole row again, she gets a second email.

> Think first: Ines wants an email and a text. The email works and the text fails. What should we have written down?

Give each message a row of its own.

{{figure: channel-sends}}

The notifier reads a change, looks up what Ines chose for that step, and writes one send for each channel. Each has its own state, so the text can be tried again while the email stays sent. Turning one event into a piece of work for each place it must reach is called **fan-out**.

Other workers, the senders, take the sends and call the providers. Each channel has senders of its own, so a slow text provider holds back no email. Push would be one more channel, with its own senders and provider.

The sends live in a second database, the notices database, with each customer's choices. Each send is written three times: planned, taken by a sender, and marked. With a row for each change, that's {{notice_writes}} at peak.

The order database already takes {{order_writes}}. Together they're more than the {{db_writes}} that one database can do, so we keep them apart.

But two databases can't share a transaction. The notifier can save the sends, then die before it marks the outbox row done. Then it reads the same row again.

So, in the same transaction as the sends, it saves a row whose key is the order and the step. A key is a value that only one row may have. The second time, the database refuses that row, and the sends in the same transaction with it. So the notifier plans nothing twice, and only marks the outbox row.

Her choices are read once, when the sends are planned. If she turns texts off a second later, that counts from the next step.

Now the text has a row of its own, and we can try it again. Is that safe?

## Step 4: Try again without sending twice {#sent-twice}

This is the problem from the start. A sender asks the provider to send Ines's text, and the provider sends it. Then the sender dies before it marks the row. The row still looks unsent, so another sender takes it, and her phone buzzes twice.

> Think first: The provider sent the text, but our sender died before it noted that down. What should the next sender do?

The provider isn't ours, so its send and our mark can't share a transaction. That leaves three choices.

| Option | Verdict |
|---|---|
| Mark the row sent, then call | Breaks: die in between, and nobody ever sends the text |
| Call, then mark, and call again if in doubt | Works at a cost: nothing is missed, but a lost answer may mean a second text |
| Call, then mark, with the same id on every try | Our pick |

Every send's row has an id, and each call for it carries that id. A provider that has seen the id answers "already sent", and sends nothing. An id that lets the other side tell a repeat is an **idempotency key**.

{{figure: lost-mark}}

Two senders must not work on one row at once. So a sender claims the row before it calls: it writes its own name there, for {{claim_life}}. If it dies, the claim runs out, and another sender takes the row.

A sender waits only {{call_timeout}} for the provider. So a claim outlasts any call, and a sender that's still working keeps its row. If no answer comes, it writes a later time on the row and lets go of it. The wait grows with each try.

A sender can also freeze, and wake up after its claim has run out. By then another sender may hold the row. So the mark is a conditional update too: it changes the row only if the claim is still the sender's own.

All this works only while the provider remembers the id. Some keep it for a limited time, and some take no id at all. There, we agreed that a rare double beats silence. For a push message, the push service can replace the earlier one that has the same id.

So a machine of ours that dies may now and then cost Ines a second text, but not her only one. Next, the provider has a bad day.

## Step 5: Drop a notice that the order has passed {#overtaken}

On Monday the email provider is down from 09:00 to 14:00. Order 4812 is packed at 09:10 and shipped at 11:00, and both emails wait. At 14:00 the shipped email gets through. At 14:03 Ines reads that her lamp has been packed.

> Think first: The email provider was down all morning. Shipped has just gone out, and the packed email is still waiting. What should happen to it?

{{figure: late-packed}}

We could hold shipped back until packed has gone. But then one stuck email delays the news she wants.

We agreed that the newer notice is enough. So a sender makes one more check, just before each call. Is a higher step planned for this order, on this channel?

```sql
-- the packed email is about to go; is a newer email planned?
SELECT 1 FROM sends
WHERE order_id = 4812 AND channel = 'email' AND step > 2;
```

There is one: shipped. So the sender marks packed as skipped, and calls nobody. Only paid is never skipped, because it's the receipt.

"On this channel" matters. Say a customer hears about shipped only by text. If we looked at every channel, her packed email would be skipped for a text that may never arrive.

The rule also settles the late packed report from step 1. Its email is planned, but the sender finds shipped above it, and skips it.

The cost: Ines may never get the packed email, though her order page still shows the step. And the check and the call are two acts. A sender may check packed just before shipped is planned, then call just after shipped has gone out. So two steps that come seconds apart can still arrive the wrong way round, and each message gives the time of its step.

On Wednesday at 15:20 the lamp is delivered. Ines gets an email and a text, and now she may write a review.

## Step 6: Share the delivered change with reviews {#second-reader}

Only someone who received an item may review it. So the reviews side has to hear about every delivery. But the notifier marks each outbox row done, and then it's gone for anyone else.

> Think first: The notifier marks the delivered row done. How does the reviews side hear about the same delivery?

| Option | Verdict |
|---|---|
| Have the notifier call the reviews side too | Works at a cost: when reviews are slow, notices are slow |
| Give the outbox a done mark for each reader | Works at a cost: fine for two, but each reader keeps asking the order database |
| Copy the changes onto a log, a shared list, and let each reader remember how far it has read | Our pick |

A **log**, such as Kafka, is a list that only grows at its end. Reading takes nothing out of it. Each reader remembers its own place, so one can be far ahead of another.

{{figure: two-readers}}

In {{fig:two-readers}}, the notifier has reached the newest change. The slower reader still has Ines's delivery ahead of it.

A small worker, the relay, now reads the outbox. It copies each row onto the log, and marks it done once the log has stored it. The notifier reads the log instead of the outbox, and does the same work as before.

The second reader is the purchase recorder. It picks out the delivered changes and saves "Ines received Heron" in a third database, for reviews. Each change carries the buyer and the items, so the recorder has nothing to look up.

The relay can die after it copies a row and before it marks it. Then the change is on the log twice.

Every reader has to cope with that, and both of ours do. The notifier finds its key for this change taken. The recorder saves the same buyer and item again, and that changes nothing.

The log keeps a change for {{log_days}}. A reader that's down for longer has missed some, and must read the orders' history to catch up.

## Step 7: Take a review only from a real buyer {#real-buyer}

Someone who never bought the lamp opens Heron's page and sends one star. Nothing stops them.

> Think first: Ines taps "Write a review" seconds after her parcel arrives. How do we know that she received the lamp?

Asking for the order number in the form proves nothing, since anyone can type a number.

So the reviews service takes the buyer from the sign-in, and looks in its own rows for "Ines received Heron". If the row is there, it saves the review. A review whose writer is on record as having received the item is a **verified purchase**.

{{figure: buyer-check}}

If there's no row, that doesn't prove much. The delivery may be so fresh that the recorder hasn't saved it yet. Or it's older than the rows we keep. So the service asks the order service once, and lets that answer decide.

| The order service says | What Ines sees |
|---|---|
| Delivered | Her review is saved |
| Not delivered | "We haven't heard that this has arrived yet" |
| Nothing, because it's down | "Try again soon", with her words kept in the browser |

So a missing row in our copy alone never refuses anyone. The middle answer can still be wrong for a while, if the parcel is in her hands and the carrier hasn't reported it. She can post once it does.

Reviews are so rare that we could ask the order service about every one. But then nobody could post while it's down. With our own rows, most buyers still can.

The rows cost {{purchase_year_bytes}} a year. A year fits on one database, so that's what we keep. For anything older, we ask the order service.

The review's key is the buyer and the item. So Ines can't have two reviews of Heron. If she posts again, she edits the first.

## Step 8: Show the average without reading every review {#star-counts}

Heron had five reviews: three of 5 stars, one of 4 and one of 1. Ines adds a sixth. The page has to show the new average.

That's six rows. But take a best-selling kettle with {{hot_reviews}}, whose page is opened {{hot_loads}}. Adding up its stars each time would read {{hot_rows}}. One database reads about {{db_rows}}.

> Think first: The kettle has {{hot_reviews}} and its page is opened {{hot_loads}}. How do we show the average?

An index, a sorted list that finds rows quickly, would find the kettle's reviews faster, but every load would still read all of them. So keep the answer ready instead.

Storing just the average isn't enough. From Heron's 4.0 alone, nobody can tell what one more 5 makes it. So each item gets one row with five counts, one for each star.

{{figure: star-row}}

Before Ines, that's 20 stars over 5 reviews: 4.0. Her 5 adds one to the first count. Now it's 25 over 6, shown as 4.2.

A total that's kept up to date like this, so nobody adds it up on reading, is a **precomputed aggregate**. The five counts also draw the bars that shoppers look at.

The count changes in the same transaction as the review. So they can't drift apart. If Ines later edits her 5 to a 4, one count goes down and another goes up.

The cost is that every review also writes to its item's row, so two reviews of one item take turns. With {{reviews_peak}} across the whole shop, the turns are short.

Each page is now a small read. But there are a lot of pages.

## Step 9: Serve busy item pages from memory {#ready-card}

At peak, shoppers open {{item_loads}}. Each page needs two small reads: the five counts, and the newest ten reviews. That's {{card_reads}}, and one database serves about {{db_reads}}.

> Think first: We serve {{item_loads}} at peak, and most show the same rating that someone else saw seconds ago. Where should it come from?

Copying the database for reading would take {{copies}}, all answering the same small questions again and again.

But everyone who opens Heron needs the same thing: the counts, and the newest ten reviews. Call it Heron's card. We keep each card in a **cache**, a fast store in memory such as Redis, for {{card_life}}.

{{figure: item-card}}

The first load builds the card from the database. Every load reads memory until the card runs out, and the next one builds it again.

People open many different items in a busy minute, so {{card_misses}} still build a card. {{fig:card-load}} shows the reads that leaves, and one database can take them.

{{figure: card-load}}

When a review changes, we do nothing. The old card is gone within a minute, and that's fresh enough. Deleting it on every change would be fresher, but it can go wrong. A load may have read the old rows just before the change, and put the old card back just after the delete.

But Ines should see her own review at once, and the card is the same for everyone. Asking the database about each shopper on every load would bring back the reads we just removed.

So when she posts, her browser keeps a mark, "I reviewed Heron", for as long as a card lives. A load with the mark also reads her one row, and puts her review above the card on her screen alone. Only people who have just posted cost us that read.

Now whatever is saved shows to everyone within a minute, even a review that shouldn't.

## Step 10: Check a review before it shows {#check-first}

Vic sells a rival lamp. He buys a Heron, receives it, and posts one star with a link to his own shop. Heron drops from 4.2 to 3.7.

> Think first: Vic really bought the lamp, and his review is an advert for his own shop. When should we catch it?

Buying proves who may write. It says nothing about what they write.

So a review is saved as pending first. Nobody else sees it, and its star isn't counted. A worker called the checker takes pending reviews, with a claim, as the senders do.

It runs simple rules, such as looking for links and phone numbers. Then a model, a program trained on reviews that people have judged, scores the text for spam and abuse.

{{figure: review-states@check-first}}

A low score is clearly fine, and the review is published. A high score, or a link like Vic's, is refused, and the writer is told why. The rest wait in a **moderation queue**, the reviews that a person, a moderator, has to decide. In the database those are still pending.

The star now counts when a review is published, not when it's posted. It's still one transaction:

```sql
BEGIN;
UPDATE reviews SET state = 'published'
WHERE buyer = 'Ines' AND item = 'Heron' AND state = 'pending';
-- go on only if that changed a row
UPDATE star_counts SET five = five + 1 WHERE item = 'Heron';
COMMIT;
```

The test on `pending` matters. If two checkers judge the same review, the second finds it already published, and counts nothing.

| Option | Verdict |
|---|---|
| Check while the writer waits | Works at a cost: nobody can post when the model is down |
| Show it at once, and take it down if someone reports it | Works at a cost: until then, everyone sees the advert and the wrong average |
| Save it as pending, and publish after the check | Our pick |

Most reviews are up within seconds. Ines sees hers at once, marked "being checked", and her account lists it until it's decided. If the checker is down, reviews wait and pages carry on.

The cost is the unsure ones: {{human_checks}}, which takes {{moderators}}.

The checker looks at one review at a time, and some fakes look fine that way.

## Step 11: Catch fakes that arrive together {#fake-burst}

A phone cable has 20 reviews, averaging 2.5, and gets one or two a day. Its seller pays 30 people to buy it and write five stars. Each one reads well, and each comes from a real order.

They land in one hour, and 2.5 would become 4.0.

> Think first: Thirty real orders and thirty well-written reviews of one cable, all five stars, all within an hour. What gives them away?

Placing fake orders to earn reviews from real buyers is called **brushing**. A better model wouldn't help, since each review reads like an honest one. A limit for each account wouldn't either, since each posts only once. What's odd is that there are thirty.

So the checker also looks at the group. Before it publishes, it counts the reviews that the item got in the last hour. It puts the item on hold only if two things are true: there are at least {{burst_min}}, and that's many times the item's usual. The same count would be normal for a best-seller.

{{figure: cable-hour}}

On hold, new reviews of the item stay pending. A moderator sees the reviews of that hour together: new accounts, the same address, the same phrases.

In {{fig:cable-hour}}, the first nine were already published, so the cable shows 3.3 for a while. The tenth sets off the hold. The moderator removes the nine, and refuses the ones that wait.

{{figure: review-states@fake-burst}}

Removing is one more change of state. It takes the star back out in the same transaction, and only if the review is still published. So if two people remove the same review, its star is taken out once. The cable is back at 2.5, and the page shows it within a minute.

Shoppers can report a review too, to the same desk.

We hold and don't refuse, because a sale can bring an honest burst. Then the moderator lifts the hold, and the reviews are only late. But holds and reports are extra work, and our {{moderators}} were only enough for the unsure reviews.

Spread evenly over four hours, the same thirty fakes would stay under {{burst_min}} an hour. So the checker makes the same test on the last day, against the item's usual day.

It still won't catch everyone. A patient seller who buys two fakes a day passes both tests. And checkers working side by side can let one or two more through before the hold, but the moderator sees those as well.

## The final design {#final}

Here's the whole system. The log joins its two halves, the notices and the reviews.

{{figure: map}}

Two flows run through it. The first starts on Wednesday, when the parcel arrives.

{{figure: flow-notice}}

The same change then opens the second half. Dev, who is still choosing a lamp, sees the result.

{{figure: flow-review}}

{{figure: stores}}

## In the interview {#interview}

This looks like two questions. Say early that the delivered change is where they meet. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: which steps and channels, double or silence, what makes a buyer |
| 5 | The three numbers, and step 1 |
| 15 | Steps 2 to 5: the crash, a row for each channel, the lost answer, the old notice |
| 7 | Steps 6 and 7: the log, and the real buyer |
| 8 | Steps 8 and 9: the counts and the cards |
| 5 | Steps 10 and 11: checking, and fakes that come together |

Spend the most time on steps 2 to 4. "Exactly once" is where interviewers push. Don't promise it. Say which crash can still cause a double, and why you chose that over silence.

Expect a push on one of these. Each is answered under Go deeper.

- Can the relay miss a row?
- What if the phone number is dead, or a provider is down for hours?
- How many senders does a sale day need?
- What does "shipped" mean when half the order has shipped?
- What if Ines edits her review while it's being checked?
- What if the order database itself dies?
- How would you know that a notice was missed?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one order, and added a part wherever it got stuck.

1. A repeat or late report: each step once in the history, and a row that only moves up.
2. A server that dies: the notice is saved with the step.
3. Two channels: a row for each message.
4. A lost answer: call again with the same id.
5. An old notice: skipped if a newer one is planned on its channel.
6. A second reader: the changes go on a log.
7. Who may review: our own rows, then the order service.
8. The average: five counts, changed with the review.
9. Busy pages: a card in memory for a minute.
10. Spam: checked before it shows or counts.
11. Bought reviews: judged together, not one by one.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

Read these once the core makes sense.

### A relay that skips a row {#relay-gaps}

Outbox rows have growing ids. The relay could remember the last id it copied, and ask for what comes after.

That can lose a notice. A row gets its id when it's written, but the relay sees it only when its transaction commits. Two servers can commit in the other order.

{{figure: late-commit}}

In {{fig:late-commit}}, row 42 commits first. The relay copies it and moves on. When row 41 commits, the relay is already past it. So our relay asks for rows that aren't done, whatever their ids.

One relay runs, and a second stands by. The running one holds a claim that it keeps renewing. If the claim runs out, the other takes over. Both may copy for a moment, and the readers cope.

Rows that have been done for a day are deleted, so the table stays short.

A log is cut into parts, called partitions, so that many machines can read it side by side. Order holds only inside a part. So we pick the part by the order's number, and one order's changes stay in line.

### When a channel stops working {#dead-channel}

{{fig:fall-back}} shows what a sender does with each thing a provider can say.

{{figure: fall-back}}

No answer means wait and try again: {{first_wait}}, then twice as long each time, up to a few minutes. Each wait is cut by a random amount, so thousands of sends don't come back at the same moment. After a day the news is old, so we try her other channel and stop. If it was the receipt, a person is told.

"No such number" won't get better, so we stop at once. If Ines has no email planned for this step, we plan one, and we ask her to check her number.

"Accepted" isn't "delivered" either. A provider may tell us hours later that a message bounced. That report names the send's id, and takes the same path.

When a whole provider is down, every waiting send would keep trying, and each try writes to our database. A **circuit breaker** stops that. After a run of failures, the senders pause the channel and let one call through every few seconds. When those work, the channel opens again, a little at a time.

In a long outage, a second provider can take over. But it doesn't know the first one's ids, so a send that may already have gone out could arrive twice. We move the sends that were never tried first.

### Enough senders for a sale day {#sale-day}

At peak we make {{sends_peak}}. When a provider is slow, a call takes about {{slow_answer}}. So about {{open_calls}} are open at once. With {{sender_slots}} on each machine, that's {{sender_machines}}.

Each channel has machines of its own, so each also needs a spare.

If every provider hung, each call would stay open for the full {{call_timeout}}, and we'd have {{hung_calls}} open. We don't buy machines for that. The circuit breaker pauses the channel, and its sends wait in their rows. The other channels carry on.

Each provider also limits how many calls a second it takes. Ask for a limit above our peak before the sale, and have the senders keep under it.

{{fig:minute-path}} adds up a notice's whole path when one answer is lost.

{{figure: minute-path}}

The relay, the notifier and the sender each add up to a second. Then a call gets no answer, the sender waits, and the second call works. That's about {{notice_path}} of the minute we agreed. If the sender itself dies, the claim has to run out first, and that notice comes a little after the minute.

When a line does form, take the newest sends first, so that new news is on time. Many of the old ones will be skipped anyway, and the receipts catch up as the line shrinks.

If the shop grows, split both databases by the order's number. Everything we save together belongs to one order, so each transaction stays in one place. Customers' choices don't, but they're only read here, so every part can keep a copy.

### An order in two parcels {#two-parcels}

Say an order holds a lamp and a shade. The lamp has shipped, and the shade is still being packed. What step is the order at?

{{figure: parcel-steps}}

Keep a step for each parcel, not for the order. Then every key made of order and step becomes order, parcel and step. That's the history, the outbox row, the notifier's planned row, the sends and the hourly check below. Miss the planned row, and the shade's shipped finds its key taken by the lamp's. Nobody would hear about the shade.

The skip check also looks at one parcel only, so news of the lamp never drops news of the shade. Paid comes before there are parcels, so it's saved once, for the whole order.

Each notice says what's inside. The delivered change names only the items in that parcel, so the lamp can be reviewed before the shade.

A cancelled order doesn't fit a line of numbered steps. Give cancelled the highest number. Like paid, it's for the whole order and always sent. So the skip check looks for it as well as for the parcel's own steps, and a waiting packed or shipped is dropped.

### Editing a review while it is checked {#edit-review}

A review can pass, and then be edited into an advert. So an edit is checked too.

The new words are saved as a pending draft, beside the published ones. Until the draft passes, the page shows the old words and counts the old star. When it passes, the words and the star change in one transaction.

But Ines may edit her review while the checker is still reading it.

{{figure: edit-race}}

A verdict that only said "publish Ines's review" would publish words that nobody checked. So every edit raises a version number, and the verdict names the version it read. The update from step 10 tests that number as well as `pending`. If a newer version has come, it changes nothing, and the new version is checked like any other.

### When a database or the cache dies {#lost-store}

If the order database's machine dies for good, the saved steps go with it. No later check could say which notices were missed.

So each of our three databases has two standbys, machines that hold the same rows. A save is answered only when at least one standby has it too. The standby with the newest rows takes over, so it takes two machines dying together to lose a saved step. The cost is a slightly longer wait on every save.

The log does the same. It says "stored" once several machines have the change, and only then does the relay mark the row done.

The switch may take a minute. Meanwhile:

| What is down | What they see |
|---|---|
| Order database | The carrier gets an error, and reports again later. A repeat does no harm |
| Notices database | Notices wait, and go out late |
| Reviews database | Writers read "try again soon". Cards serve until they run out, and then pages show no reviews |

The cache holds nothing that can't be built again. But if it restarts empty, every load goes to the database at once: {{card_reads}}, against the {{db_reads}} it serves.

So limit how many cards may be built at one time. A load over the limit shows the page without its reviews, and says that they're loading. Building a busy minute's cards then takes about {{warm_time}} at best.

A copy of the cache on a second machine makes this rare. On normal days, cut each card's life by a few random seconds, so they don't all run out together. When a busy item's card runs out, one load builds it while the others wait.

### Checking that nothing was missed {#audit}

A bug, a deleted row or a reader that was down too long can still lose a notice. So compare the two ends.

Once an hour, a job takes each step that joined the orders' history an hour or two ago, and looks for its planned row in the notices database. A step without one is planned again, and somebody is told.

Once a night, another job counts each item's published reviews and compares them with its five counts. It reads both as they stood at one moment, so a review that comes in between can't confuse it.

Watch four graphs: the oldest outbox row that isn't done, the oldest waiting send on each channel, the share of sends skipped, and how long reviews stay pending. A line that climbs says which part is stuck.

### Paging and sorting reviews {#more-reviews}

The card holds ten reviews. For the next ten, don't ask for "reviews 11 to 20". If someone posts meanwhile, everything shifts by one, and the shopper sees a review twice.

Instead, the page sends the time and id of the last review it showed, and an index gives the ten before it.

"Most helpful" needs a count of votes on each review, and an index sorted by it. Showing only the one-star reviews needs an index with the star in it. Each index is one more write for a review, and those are rare.

When reviews outgrow one database, split them by item. An item's reviews and its counts stay together, so publishing is still one transaction.
