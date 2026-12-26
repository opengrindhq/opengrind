## The question {#question}

A ticketing company runs concerts and conferences. Its staff create an event, open the sale, change the date, and sometimes cancel. Buyers see the event and buy tickets. Design the service behind this.

{{figure: question}}

One concert will take us through the whole design. It's called Night Harbour, at Pier Stadium, on Friday 12 June. Dana and Felix run it.

On 2 June at 14:00, Dana cancels the show. In the same moment, a buyer called Leo presses Buy. He must not get a ticket if the show is already canceled. But what does "already" mean when both happen at once? Step 3 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| A buyer and a cancel arrive in the same moment. Who wins? | Whichever our system records first. After the cancel is recorded, no ticket is sold. Any sale recorded before it is refunded in full. |
| Where is an event shown? | On our own pages, in our search, and on partner sites that keep their own copy. Partners only list the event. Their Buy button opens our page. |
| How soon must a new date show up? | Within a minute on our own pages. Partners get it as soon as their system answers. |
| What can a buyer do when the date changes? | Keep the ticket, or ask for a full refund. The same goes for a new venue. |
| Can a canceled event come back? | No. Staff create a new event. |
| Do buyers choose seats? | Not now. Every ticket is the same, at one price. |

So the service must do five things:

- Create an event, and move it from draft to on sale, sold out, finished or canceled.
- Never sell a ticket for a canceled event, and never sell more tickets than there are.
- Get every change to each place that shows the event, and to everyone who holds a ticket.
- Keep every past state, so support can see what a buyer was promised.
- Let two staff members work on one event without losing either one's change.

Staff should also see their cancel confirmed within a second or so, even during a big sale.

We're not building seat maps, reminders or door scanning. The price stays fixed once the sale is open, and a new venue holds as many people as the old one. We assume a signed-in staff member may edit the event.

## The numbers that matter {#numbers}

This question is mostly about order, not size. Only two numbers change the design.

The first is the opening of a sale. A stadium show has {{tickets}}.

When its sale opens, {{opening_buyers}} press Buy in the first few seconds, which is {{opening_buys}}. This decides whether one row in a database can take every sale, in step 11.

The second is how many people are owed money when a show is canceled. Night Harbour has {{orders_sold}} by then. This decides whether Dana can wait while everyone is refunded, in step 10.

{{all-numbers}}

## Step 1: Create an event and sell tickets {#one-row}

Staff create Night Harbour and open the sale. Buyers see it and buy.

> Think first: What's the least we need to store so that staff can create an event and a buyer can buy a ticket?

One service and one database are enough. An event is one row in a table: its name, venue, date, price, stage and tickets left. The stage is a word, such as "draft" or "on sale". Dana's form writes this row, and the buyers' page reads it.

{{figure: event-row}}

On 10 May, a buyer called Ines buys two tickets. {{fig:event-row}} shows what changes: two tickets come off the count, and a new row goes into the orders table.

Those are two writes, and a crash between them would hurt. The order could be saved while its two tickets are still for sale.

So both writes go in one **transaction**: a group of writes that are all saved together, or not at all.

We leave payment out until step 4. And nothing yet stops two buyers from taking the same last tickets, which step 3 deals with. First, a smaller problem: the stage is only a word, and any code can write any word there.

## Step 2: Allow only the moves that make sense {#legal-moves}

Felix has a page open for an event that was canceled last week. The page still shows a menu of stages, and he picks "on sale". The row takes it, and buyers can buy again.

> Think first: What should stop Felix from putting a canceled event back on sale?

Write down the stages, and the only moves allowed between them. That's a **state machine**, and {{fig:stages}} shows ours.

{{figure: stages}}

- A draft can go on sale.
- On sale and sold out go back and forth, as tickets run out and come back.
- An event that is on sale or sold out can finish.
- A draft, an on-sale or a sold-out event can be canceled.
- Finished and canceled are the end. Nothing leaves them.

Where should this list be checked?

| Option | Verdict |
|---|---|
| Hide the wrong buttons on the staff page | Breaks: a page left open since last week still shows them, and other code never sees the page |
| A yes/no column for each stage, such as `is_on_sale` and `is_canceled` | Breaks: nothing stops a row that is both on sale and canceled |
| One stage column, and one function in the service that checks the list | Our pick |

Every move goes through that one function, whoever asks for it: a person, a sale, or a clock.

Each stage also says what a customer may do, as {{fig:stage-rules}} lists. A canceled event stays visible, so people who hold tickets can see what happened.

{{figure: stage-rules}}

A new date isn't a stage. The event stays on sale, with a different date.

The cost is that a cancel is final, so the page asks twice. And one gap is left. The function reads the stage, and then acts on it. Something else can happen in between.

## Step 3: Never sell a ticket after a cancel {#cancel-race}

It's 2 June, 14:00. The service reads "on sale" for Leo. Then Dana's cancel is saved. Then the service saves Leo's order, for a canceled show.

{{figure: race}}

> Think first: The service checked that the show was on sale, and it was. How did Leo still get a ticket to a canceled show?

The check was true when it ran, and false by the time the order was saved. Checking again just before the save makes the gap smaller, but the cancel can still land in it. Asking another service for the stage takes longer, so the gap gets wider.

So put the check inside the write. The sale becomes one update: take two tickets from this event, if it's on sale and two are left.

```sql
-- Leo's buy
UPDATE events SET tickets_left = tickets_left - 2
WHERE id = 7 AND stage = 'on_sale' AND tickets_left >= 2;
-- one row changed: insert his order in the same transaction, and commit
-- no row changed:  no order; read the row to tell him why
```

This is a **conditional update**: a write that checks the row as it changes it, and changes nothing when the check fails. Dana's cancel is an update of the same row.

```sql
-- Dana's cancel
UPDATE events SET stage = 'canceled'
WHERE id = 7 AND stage IN ('draft', 'on_sale', 'sold_out');
```

A database locks a row for one transaction at a time, and the others wait their turn. So one of the two is first, and there are only two ways it can end.

{{figure: one-first}}

- Leo is first. His order is saved, the show is canceled, and his order is refunded.
- Dana is first. Leo's update waits, then checks the row as it is now. It changes nothing, and Leo is told the show is canceled.

Now "already canceled" has one meaning: the cancel reached the row first. We never compare the clocks on Leo's phone and Dana's laptop, which don't agree.

The same update settles two buyers who want the last two tickets. The second one finds fewer than two left, and changes nothing. Every move from step 2 is written this way too, naming the stages it may move from. So a late "sold out" can't overwrite a cancel.

The cost is that the stage and the count must stay in one row, and so in one database. And a cancel waits in the same line as the sales.

That line moves fast while each sale is short. But Leo also has to pay.

## Step 4: Take the money without holding up the sale {#slow-card}

Leo presses Buy at 14:00:00. His bank takes {{bank_s}} to answer. Dana's cancel lands in between.

> Think first: The bank takes a few seconds to answer. When should we check that the show is still on sale?

If we check only before going to the bank, the cancel is missed. But a card payment comes in two halves, and we can check between them.

A payment provider, the company that talks to the banks, can **authorize and capture**. To authorize is to have the bank set the money aside. To capture is to take it, in a second call.

So we do it in this order:

1. Ask the provider to set Leo's money aside. No row is locked while we wait.
2. When the bank says yes, run the sale from step 3. It looks at the stage as it is now.
3. If the sale went through, take the money.
4. If it didn't, release the money. Leo is told the show is canceled, and that he wasn't charged.

{{figure: card-time}}

In {{fig:card-time}}, charging first leaves Leo paying for a show that's off. Setting the money aside first leaves nothing to pay back.

| Option | Verdict |
|---|---|
| Lock the event's row until the bank answers | Breaks: one sale every three seconds, and the cancel waits too |
| Take the tickets, then charge | Works at a cost: every declined card hands its tickets back, and they look sold until then |
| Charge, then take the tickets | Works at a cost: Leo pays for a canceled show, and waits days for his money |
| Set aside, sell, then take the money | Our pick |

The cost is an odd moment for some buyers: the bank says yes, and we still say no. Some banks keep showing the money as set aside for a few days.

A crash between these calls has its own answer, under Go deeper. Buyers and the cancel are now in order. Two staff members aren't.

## Step 5: Keep both changes when two staff edit {#two-staff}

On 20 May, Dana moves Night Harbour to Saturday 13 June. Felix opened the same form a few minutes earlier, to change when the doors open. He saves his whole form, with Friday still in it.

{{figure: two-forms@overwritten}}

The show is quietly back on Friday, and nobody is told.

> Think first: Felix only wanted to change the doors time. How did his save move the show back to Friday, and how do we stop it?

His form was a copy from before Dana's change, and saving it wrote the old copy over the new one. So a save has to say which copy it was made from.

Give each event a version, a number that goes up by one with every change to its details or its stage. Both forms were opened at version 2.

```sql
-- Dana's save, from a form opened at version 2
UPDATE events SET show_date = '13 June', version = 3
WHERE id = 7 AND version = 2;
```

Dana's save finds version 2, and makes it 3. Felix's save also asks for version 2, finds 3, and changes nothing.

{{figure: two-forms@refused}}

His page then shows him what changed. He keeps his doors time, and saves again on top of version 3. The event is now at version 4, with both changes in it.

This is **optimistic locking**: let everyone edit, and refuse a save made from an old version.

| Option | Verdict |
|---|---|
| Lock the event while a form is open | Works at a cost: Felix goes to lunch with his form open, and Dana can't cancel the show |
| Save only the fields each person changed | Works at a cost: Felix never learns the date moved, and changes that clash both go in |
| Refuse a save made from an old version | Our pick |

A sale doesn't raise the version, or no form could be saved during a busy sale. The one exception is the rare move to sold out. It changes the stage, so it raises the version, and can refuse a form. A cancel raises it, but checks only the stage. Whatever else changed since Dana opened the page, the show is off.

The cost is that the second person has to look and save again. That's rare, since few people edit one event. Now staff can't save over what they haven't seen. A buyer can still buy what they haven't seen.

## Step 6: Sell only the date the buyer saw {#old-page}

On that same day, Leo opens the event's page at 11:50. It says Friday. At 12:00 the show moves to Saturday. He presses Buy at 12:05.

> Think first: The show is on sale and Leo presses Buy, but his page is 15 minutes old. What could be wrong with this sale?

The sale goes through. Leo thinks he's going on Friday, and his ticket is for Saturday. His page was a **stale read**: a copy that was true when it was read, and isn't now.

So the page carries the version it shows, and the buy sends that version along. But we can't refuse every buy made from an old version. Felix's new doors time raises the version too, and that shouldn't stop a sale.

The row keeps one more number: the version at which the date or the venue last changed. Call those two the terms, and the number `terms_version`. Dana's new date set it to 3. The sale's update gets one more condition.

```sql
UPDATE events SET tickets_left = tickets_left - 2
WHERE id = 7 AND stage = 'on_sale' AND tickets_left >= 2
  AND terms_version <= 2;   -- the version Leo's page showed
```

{{figure: old-page}}

In {{fig:old-page}}, Leo's page says 2, which is older than the move. His sale changes nothing, his money is released, and he is shown Saturday and asked again.

Another buyer's page says 3. By the time she buys, Felix's doors change has made the event version 4. But her page is no older than the last change of terms, so her sale goes through. The order also keeps the version its buyer agreed to.

The cost is one more question for a few buyers. And we had to decide which fields are terms. If the price could change, it would need a number of its own: a new price should stop an old page, but it shouldn't open refunds.

Leo decides to think about it. Ines can't: she bought ten days ago, for Friday.

## Step 7: Keep every past version of the event {#history}

A friend tells Ines about the new date, and she can't come on Saturday. She asks support for a refund, and says she bought tickets for Friday. The event's row only says Saturday now.

> Think first: Ines says she bought tickets for Friday. How can support be sure?

Every new version also adds a row to a history table: the version's number, the whole event as it was then, who changed it, when and why.

{{figure: versions}}

That row goes in the same transaction as the change, so there is never a change without its row. The table is **append-only**: rows are added, and never edited or deleted.

Ines's order says version 2, and in {{fig:versions}} that's Friday 12 June. So support can see what she was promised.

The service can decide the refund without a person. An order may be refunded when `terms_version` is newer than the order's version. Here 3 is newer than 2, so the refund is hers if she wants it.

| Option | Verdict |
|---|---|
| Write "Dana changed the date" to a log file | Breaks: a crash can lose the line, and the event has to be pieced together from many lines |
| Store only the changes, and work out the event from them, called **event sourcing** | Works at a cost: a sale still needs one row to check, so you keep today's copy as well |
| Keep a whole copy for every version | Our pick |

The cost is a whole copy for every change. An event is a few kilobytes and changes a few dozen times, so that's small. We now know every version. Search and the partner sites only know the one they were last told.

## Step 8: Tell every place about a change {#listings}

Night Harbour has moved to Saturday. Our pages are served from a cache, a fast store of ready-made copies, and that copy says Friday. So do our search and three partner sites. And we never told Ines. She heard it from a friend.

> Think first: Dana's new date is saved. How do we make sure search and every partner hear about it, even if our server crashes now?

We can't call each place while Dana waits: one partner that's down would block her, or be skipped. Saving first and sending a message after has a gap. If we crash between the two, nobody is ever told.

{{figure: tell@saved-apart}}

Step 1 had a gap like this between its two writes, and the answer is the same. The transaction that changes the event also adds a row to an **outbox**, a table of messages still to be sent.

{{figure: tell@relayed}}

A small worker, the relay, reads the outbox. It puts each message on several queues. A **queue** is a list of messages that keeps each one until its reader is done with it. The relay marks the row as sent only after the queues have it, so a crash can't lose it.

Each place has a queue of its own, and a worker that updates that place from it. A partner that's down holds up nobody else, and gets its messages when it's back.

One more queue feeds a mail worker. When the date or the venue moves, or the show is canceled, it writes to everyone who holds a ticket. That's how Ines should hear about Saturday, and that she may have a refund.

That can be thousands of mails, and the worker may stop partway. So it marks each order with the version it has mailed about, and after a restart it skips those. The one mail it was sending may go out twice, which does little harm.

The cost is that the places are seconds behind. That's safe, because every buy still comes to our row, and the row decides. But the relay sends again whenever it isn't sure. So a message can arrive twice, or after a newer one.

## Step 9: Ignore old news that arrives late {#old-news}

Just before Dana's cancel on 2 June, Felix fixes a spelling mistake. That's version 5, and a partner doesn't answer the message. The cancel is version 6, and the partner takes it.

A minute later, version 5 is sent again. Now the partner's page says "on sale".

{{figure: late-message}}

> Think first: The partner heard about the cancel, and then showed the event as on sale again. What happened, and how could it have known?

When no answer comes back, we can't tell whether a message arrived. If we don't send it again, it may be lost. So we have **at-least-once delivery**: a message is sent until it's confirmed, and it can arrive twice, or late.

The place that receives it has to cope. So every message carries the version, and the whole event rather than just what changed. A place remembers the version it shows, and takes a message only if its version is higher.

{{figure: late-dropped}}

When the repeat of version 5 arrives, 5 isn't higher than 6, so it's dropped. The check and the write are one update there as well, for the same reason as in step 3.

If a message is skipped, a later one makes up for it, since each holds the whole event. A place must also keep the canceled listing, with its version. If it deleted the listing, the late message would find nothing to compare with, and put the show back on sale.

The cost is that every place has to store a version and check it. Some partners won't. We send those one message at a time, always the newest version. While one is unanswered, no newer one can overtake it.

If we give up waiting, a late one can still slip through, until a daily check compares their page with our row. Even then, their Buy button opens our page, so nobody buys.

Every page now says canceled. The buyers still haven't had their money back.

## Step 10: Pay every buyer back once {#refunds}

Dana's cancel leaves {{orders_sold}} to refund. Each refund is a call to the payment provider. One after another, they'd take {{refund_one_by_one}}.

> Think first: The show is canceled and thousands of orders need a refund. What does Dana's button do, and what happens after?

Dana's button only cancels. The cancel is final when its row is saved, and she sees "canceled" at once. The outbox message that tells the listings also goes on one more queue, to a refund worker.

The worker goes through the event's orders. For each one, it asks the provider for the refund, then marks the order as refunded. With {{refund_lanes}} running at the same time, sending them all takes {{refund_time}}.

It can trust its list. Since step 3, no order can be saved after the cancel, so the list can't grow.

Several copies of the worker share the list, each taking a batch of orders. Say one asks for the refund of a buyer called Tom, and dies before it marks his order. A batch takes about {{batch_s}}. So if it isn't finished after {{batch_lease_min}}, another worker takes it over.

{{figure: refund-list}}

The new worker can't tell whether Tom was paid, so it asks again. That's safe because each call carries an **idempotency key**: an id sent with a call, so that a repeat has no second effect. We make it from the order's id, so the provider pays Tom once.

Three cases need a rule of their own:

- A much later retry. A provider remembers a key only for a while, often a day. After that, the worker first asks for the refund's status, and calls again only if there is none.
- Money that was set aside but not taken. That order is released, not refunded.
- A refund the provider declines, say because the card is closed. The order is marked for support, who find another way to pay.

If the button refunded everyone first and canceled last, the show would stay on sale while the refunds ran.

The cost is a wait. Some cards see the money days later. Until then, the order says "refund on its way".

Now everything rests on one row for each event. When a big sale opens, everyone wants it at once.

## Step 11: Survive the first seconds of a big sale {#rush}

Go back to 4 May, when Felix opened Night Harbour's sale. {{opening_buys}} arrived.

Each sale holds the event's row for {{row_lock_ms}}, until it's saved on two machines. So one row takes {{row_sales}}.

{{figure: row-load@gap}}

> Think first: One row takes {{row_sales}}, and {{opening_buys}} arrive. If we split the count over several rows, what happens to the cancel?

The database itself isn't the problem. It saves about {{db_commits}} when they touch different rows, twice what we need. That includes the few small writes that go with each payment. A bigger one wouldn't help, since the sales would still wait at one row.

So split the count. Night Harbour's tickets go into {{count_rows}}, each with its own share of the tickets. A sale picks one row at random, so many sales run side by side. This is a **sharded counter**: one count split over several rows, so that many writers don't wait for one another.

But our promise from step 3 lived in the row we just split. If a sale reads the stage from the event's row and then takes tickets from a count row, the gap is back. If it locks the event's row, the line is back.

So the rules go with the count. Each count row also says whether the sale is open, when it ends, and at which version the terms last changed. The sale is the same update as before, on one count row.

```sql
UPDATE count_rows SET tickets_left = tickets_left - 2
WHERE event_id = 7 AND row_no = 31      -- picked at random
  AND open AND sales_end > now()
  AND tickets_left >= 2 AND terms_version <= 2;
```

{{figure: count-rows}}

A cancel changes the event's row and closes every count row, all in one transaction. A sale that got to its count row before the cancel is saved, and refunded. A sale that comes after finds its row closed. A new date is written to every count row in the same way: the new `terms_version`, and the new time the sale ends.

{{rows_needed}} would just carry the opening. We use twice as many, so each is about half busy. A random pick never spreads sales evenly, and a machine can be slow on the day.

More would add nothing, because these already take as much as the database can save, as {{fig:row-load}} shows.

{{figure: row-load@split}}

| Option | Verdict |
|---|---|
| Keep one row, and let buyers in at its speed | Works at a cost: the simplest and safe, but the last buyer waits {{one_row_wait}} |
| Count the tickets in memory, in a store such as Redis | Works at a cost: fast, but the count and the order are in two places, and a crash can leave them apart |
| Split the count, with the open mark on every count row | Our pick |

The cancel pays for this. It locks the count rows one after another, always in number order, so two changes can't each hold a row the other needs. At each one it waits behind the sales already there. In the rush that adds up to about {{cancel_wait}}, inside the second we promised Dana.

Some shows draw far more buyers than tickets. We shouldn't send them all to the bank only to say "sold out".

So each copy of the service keeps the event's stage in memory, at most a second old. It turns buyers away before the bank if the show is sold out or canceled. That look is only a hint, and the update still decides.

A crowd can also be more than the database or the payment provider can take. Then buyers wait in a line in front, and are let in at the rate those two can take.

That's the whole design. Small events keep a single count row, and the same code.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is a normal buy, on 10 May.

{{figure: flow-buy}}

The second is Dana's cancel, from the button to the last refund.

{{figure: flow-cancel}}

Here's what's stored where.

{{figure: stores}}

## In the interview {#interview}

Spend your time on the moments where two things happen at once. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: who wins a tie, where events are shown, what a new date means for buyers |
| 6 | Steps 1 and 2: one row, the stages and their moves |
| 12 | Steps 3 and 4: the cancel against the buy, then the slow bank |
| 9 | Steps 5 to 7: two staff, old pages, the history |
| 8 | Steps 8 to 10: telling every place, late messages, refunds |
| 5 | Step 11: the opening of a big sale |

Start from a cancel and a buy arriving together, and build from there. Keep the sum for one row's sales until you reach it.

Expect a push on one of these. Each is answered under Go deeper.

- The database fails right after a cancel. Can it sell again?
- We crash after the sale, before the money is taken.
- The show moved to Saturday. What does Friday's timer do?
- What if tickets are sold by another team's service?

What each level should show:

{{levels}}

## Recap {#recap}

We started with two people acting on one event at once. That shape kept coming back: someone acts on a copy that may be old, and a small check at the moment of writing settles it.

1. One row, and only the listed moves between stages.
2. A buy and a cancel go through that row, so one of them is first. The bank is asked before.
3. A form saves only on the version it was opened at. A buy goes through only for the date it showed.
4. Every version is kept, and every change is saved with its message.
5. A place takes a message only if it's newer.
6. Each refund carries a key, so a repeat pays once.
7. The count is split over rows, and each row carries the rules.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### The database fails right after a cancel {#failover}

A database keeps a **standby**, a second machine with a copy, ready to take over. Often the copy is made a moment after each write. If the first machine dies in that moment, the standby takes over without the cancel. The show is on sale again, and Dana was told it's off.

So a write counts as saved only once a standby has it too. That's the "two machines" in step 11, and its time is already in the {{row_lock_ms}} we counted.

Run two standbys, and wait for whichever answers first. Then one can fail without stopping sales.

When the first machine dies, ask both standbys, and let the one that is further ahead take over. A confirmed write is on at least one of them. If only one can be asked, it may be the one that missed the cancel, so stay stopped until the other answers.

While we're stopped, or if no standby confirms our writes, buyers are told to try again in a few minutes. A short pause is better than selling tickets to a canceled show. And if the old machine comes back, it can't confirm a sale, since no standby answers it.

### A crash between the sale and the money {#payment-crash}

A crash can come between any two calls of step 4. So each call is written down before it's made, and a worker finishes what was left.

Before the call to the bank, the service saves a request, marked "open". Leo may press Buy twice, so his page makes one id for the purchase and sends it both times. The requests table allows each id once, and the call to the bank carries it as its key. So his money is set aside once.

Next comes the sale. Its transaction also moves the request from "open" to "ordered". The worker takes requests that are still open after five minutes, long after a slow bank has answered. It moves them to "released", then releases the money, and asks again until the provider confirms it.

Both are conditional updates of one row, so only one wins. If the service was only slow, its sale finds "released" and saves nothing. Leo is asked to try again.

Then the money. The order starts as "to pay". Whoever takes the money, the service or the worker, first moves it to "paying" in one conditional update. The call's key is made from the order's id, and once it succeeds, the order says "paid".

If an order stays unpaid for a minute, the worker asks the provider what happened to that key, and finishes the job.

A cancel can land here too, and the same row settles it. If the refund worker finds "to pay", it marks the order canceled and releases the money. If it finds "paying", it waits for the result, then refunds.

If the provider refuses to take the money after all, the order is canceled, its tickets go back on the count, and Leo gets a mail.

### Who says the event is sold out? {#last-tickets}

Near the end, the last tickets sit on different count rows. A buyer who wants two may land on a row with one, or none.

{{figure: last-tickets}}

The sale then looks for a row with two left. If there is none, it takes one from each of two rows in one transaction, locking them in number order.

No single row knows the last ticket is gone. So when a sale finds its row short, it asks for a check.

Thousands may ask at once. So an event gets one check at a time, the next one starts at least {{check_gap_s}} later, and the other requests are dropped. If tickets were still left, the next short sale asks again.

The check first adds up the count rows without locking them. Only if that comes to zero does it lock the event's row, then the count rows in number order, and add again. A second zero moves the event to sold out. When a refund brings tickets back, the same check moves it back to on sale.

So a cancel waits behind one check at most. That's short, because with no tickets left, no sale is holding a count row.

Until that move, buyers keep going to the bank. Take a show that {{crowd}} want to see. With no hint, {{turned_away}} would have money set aside for nothing.

With the hint, only those who press in the last few seconds before it says "sold out" are caught. If they press as fast as Night Harbour's buyers, at {{opening_buys}}, that's about {{late_holds}}. If that's still too many, take the tickets before the bank for such a show, the second option in step 4.

### Ines asks for her money back {#one-refund}

Ines presses the refund link in the mail about Saturday. One transaction decides it.

It locks the event's row, and checks that `terms_version` is 3 and her order says 2. Then it moves her order from "paid" to "refunding", puts her two tickets back on a count row, and adds an outbox message. Pressing twice changes nothing the second time, since the order is no longer "paid".

The message reaches the refund worker even if we crash now. It calls the provider with the same key it would use after a cancel. So if the show is canceled a second later, the worker meets the same order with the same key, and she's paid once.

We set a last day for asking, such as the day before the show, so her tickets can be sold again.

### Moves made by the clock {#clock-moves}

A sale opens at a set time, and a show finishes when it's over. A job looks each minute for events whose time has come, and makes the move.

A new date is where this goes wrong. A timer set for Friday still fires after the show has moved to Saturday, and would close a sale that has a day to run.

{{figure: friday-timer}}

So the job never trusts the timer. Its update says: finish this event, if its end time has passed. The end time in the row is Saturday, so nothing changes.

The job can also be late. So the sale's update checks the end time on its count row, by the database's clock. A new date rewrites that time on every count row, in the same transaction. The date itself is kept in the venue's own time zone, wherever the staff are.

### How soon the new date shows {#new-date-speed}

We promised a new date on our pages within a minute. Add up every wait on the way, in a slow case, not an average one.

{{figure: date-path}}

The last wait is easy to forget: servers near the buyer keep each page for {{page_age_s}}. The whole path comes to {{date_total_s}}, which leaves some room. A growing queue uses that room up first, so watch the age of its oldest message.

Partners have no such promise. When one doesn't answer, we wait a little longer before each try, up to an hour. Once a day, a job compares the version each place shows with our row, and sends again whatever is behind.

### When sales live in another database {#two-databases}

Sometimes another team already sells the tickets, in a database of its own. Then one transaction can't cover both the stage and the count, and the cancel takes two steps.

{{figure: close-first}}

First the event is saved as "canceling", and the sales side is asked to close it. That closes every count row, in its own transaction. Only when it answers "closed" do we save "canceled" and say so.

If it doesn't answer, Dana sees "canceling, not confirmed yet", and a worker keeps asking. Closing twice does no harm. The promise holds, because nobody hears "canceled" while a sale is still possible. What's lost is speed.
