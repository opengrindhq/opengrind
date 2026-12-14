## The question {#question}

An events company wants a system where organizers create events and sell tickets, and attendees register and get reminders. Walk through the main flow, from creating an event to checking guests in at the door. Show how registrations are counted accurately, how event pages stay quick when a big sale opens, and how reminders reach the right people on time.

{{figure: question}}

We'll follow one ticket through it. Lena runs Lantern Night, a concert at Riverside Arena on Saturday at 20:00, with Standing and Balcony tickets. Priya buys two Standing tickets, for her and her friend Ana. Tom buys too.

Here's one problem to keep in mind. Lantern Night sells out in seconds, yet minutes later the page shows tickets again, and Tom's friend buys two. Is that a bug? Step 9 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many orders a day, and how big is the biggest sale? | About {{daily_orders}}, over many events. The biggest has {{big_capacity}} on sale. About {{fans_at_open}} are on its page at the opening, and {{buyers_at_open}} press buy in the first {{burst_s}}. |
| Are seats numbered? | No. Each ticket type has a capacity, and a buyer asks for a number of one type. |
| Free or paid, and how long may a buyer take to pay? | Both. Paid orders go through our payment service, which makes a retried charge safe. A buyer has {{pay_min}} to pay. |
| What if a buyer's app retries after a reply is lost? | It happens. A retry must never take tickets twice or charge twice. |
| Who gets reminders, and how exact must they be? | Every guest, by email, and by push too if they use our app. A day before and an hour before. The hour-before one must arrive within minutes. |
| How is check-in done? | Staff scan a code at the door. The venue may have poor signal. |

So we're building five things. Organizers create events with a date, a venue and ticket types, and see and add to the guest list. Attendees register, free or paid, and get a confirmation with a code per guest.

An event page shows the tickets left. Each guest gets two reminders, and staff check guests in by scanning their code.

It must never sell more tickets than a type has, whatever retries or fails. It must never keep a card charged without tickets: a charge that slips through is refunded.

A big sale's crowd must never slow the rest of the site. The reminder an hour before must arrive within minutes, and once, bar a rare crash. And check-in must work when the venue's signal drops.

We're not building numbered seats, which come back in Go deeper. Nor resale, refunds, payouts, event search or accounts.

## Step 1: Sell tickets from one table {#one-table}

Lena creates Lantern Night, and Priya asks for two Standing tickets. Start with the simplest design that does that.

> Think first: What's the least we need to let Lena sell tickets and Priya buy two?

One service and one database will do. A service is a program on our servers that the apps call over the network.

Lena's app calls the ticket service to create the event. It writes one row to an events table, and one row per ticket type to ticket_types. Each type has a capacity and a remaining count, as {{fig:tables}} shows.

{{figure: tables}}

Priya's buy reads remaining for Standing. If at least two are left, it writes the lower count. Then it inserts an order, and one registration per guest: one for Priya, one for Ana.

Each registration stores the guest's email, which the buy form asks for, so Ana gets her own ticket and reminders. It also gets a random code, which staff will scan at the door.

```sql
-- Priya asks for two Standing tickets
BEGIN;
SELECT remaining FROM ticket_types WHERE id = 'standing';
-- the service checks that remaining is at least two
UPDATE ticket_types SET remaining = :remaining - 2 WHERE id = 'standing';
INSERT INTO orders (id, buyer, type_id, quantity, status)
  VALUES (:order_id, 'priya', 'standing', 2, 'unpaid');
INSERT INTO registrations (order_id, guest, email, code)
  VALUES (:order_id, 'Priya', :email_one, :code_one),
         (:order_id, 'Ana', :email_two, :code_two);
COMMIT;
```

All these writes go in one **transaction**: a group of writes the database makes all together, or not at all. So a crash never leaves a lower count with no order, or an order with no tickets.

A paid order begins unpaid. After the commit, the service charges Priya's card through our payment service, and marks the order confirmed. A free order is confirmed in the same transaction. Either way, no card is charged before the tickets are set aside.

The event page reads the same rows. Lena's guest list is a query on the registrations of her event's confirmed orders. When she adds a guest by hand, that's a buy at no charge, so it takes from the same count.

Is one database enough? An ordinary day brings {{orders_per_s}} on average, and {{peak_orders}} in its busiest hour. One database takes that without noticing.

So we don't need a cache yet, a fast copy kept in memory, nor a queue, a line of work done later. The opening of a big sale brings the numbers that do.

But the read and the write are two statements. Between them, another buyer can read the same count.

## Step 2: Never sell the last tickets twice {#last-tickets}

Three Balcony tickets are left. Priya and Tom each ask for two, in the same millisecond.

> Think first: Three Balcony tickets are left and Priya and Tom each ask for two at once. Where must the check and the change happen?

Run step 1's code for both. Priya and Tom each read three, see enough, and write one. Both are told yes, and four tickets are sold from three, as {{fig:two-buyers}} shows. This is a race: two requests whose result depends on which runs first.

{{figure: two-buyers@race}}

Didn't the transaction stop this? Not under the setting most databases start with, called read committed. A read there sees what others have committed, and takes no lock. Neither buy has committed yet, so both reads see three.

Here are the ways out.

| Option | Verdict |
|---|---|
| Read, check and write inside one transaction | Breaks: under read committed, both reads see three before either writes |
| Read a version number, and write only if it hasn't changed | Works at a cost: the loser reads and tries again, and with thousands on one count, the retries become the load |
| A counter, or a lock, in a cache such as Redis | Breaks: it lives apart from the orders, and a cache that fails over can lose the last decrements or a held lock |
| One statement that checks and changes | Our pick |

So the check and the change become one statement.

```sql
UPDATE ticket_types SET remaining = remaining - 2
WHERE id = 'balcony' AND remaining >= 2;
-- one row changed: the tickets are Priya's
-- no row changed: roll back, order row and all
```

This is a **conditional update**: a write that happens only if a check on the same row still passes. The database runs it under the row's lock, a mark that makes other writers of that row wait. Tom's statement waits for Priya's to commit. Then it checks the committed row, finds one left, and changes nothing.

{{figure: two-buyers@one-statement}}

The unpaid order goes in the same transaction, so the count and the order change together. When no row changes, the service rolls the whole transaction back, order row and all, and tells Tom "too few left". As a backstop, the column refuses any value below zero.

Locking the row as you read it, with `SELECT ... FOR UPDATE`, also works. It keeps the lock for one more round trip, one message to the database and its answer.

The price: every buyer for a type waits for the same row's lock, one at a time. That's fine today, and step 8 meets it at the opening. A new problem comes first. Priya's phone may never hear the yes.

## Step 3: Make a retried buy safe {#lost-reply}

Priya asks for two Standing tickets on a train. The database takes them for her, but the reply is lost in a tunnel. Her app sends the same call again.

> Think first: The reply to Priya's buy is lost and her app sends the same call again. How many tickets does she have?

Four. As far as the service knows, the second call is a new buy. Telling the app never to retry is worse. Priya would have two tickets she doesn't know about, and no answer.

Checking first whether Priya already has Standing tickets fails too. It's a read then a write again, and she may really want two more for friends.

Instead, the app makes a random order id when the form opens, and sends it with every try. The order id is the primary key of the orders table: the column that names each row, so no two rows can share it. The buy inserts the order first. `ON CONFLICT DO NOTHING` tells the database to skip the insert if that id is already there.

```sql
INSERT INTO orders (id, buyer, type_id, quantity, status)
VALUES (:order_id, 'priya', 'standing', 2, 'unpaid')
ON CONFLICT (id) DO NOTHING;
-- a row inserted: take the tickets, in the same transaction
-- no row inserted: a retry, so return the order that's there
```

On a retry, the insert finds the id taken, and the service takes no tickets. If the order is Priya's, it returns it, as {{fig:lost-reply}} shows. If it's someone else's, it refuses.

{{figure: lost-reply}}

The order id is an **idempotency key**: an id sent with a request, so that sending it again does nothing new. It comes from a secure random source, so nobody can guess another buyer's. The payment service makes a retried charge safe the same way. Its key is the order id plus a try number, for a reason Go deeper shows.

The cost is small. The app must keep the id until it hears back, and a new form means a new order. But Priya now has two tickets and hasn't paid. What if she never does?

## Step 4: Give back tickets nobody pays for {#holds}

A buyer has {{pay_min}} to pay, and nobody may be charged without tickets. Tom tries again and gets two Standing tickets, then closes the tab.

> Think first: Tom has two Standing tickets and closes the tab. How do they come back, even if a worker is down?

A timer per order, which puts the tickets back when it fires, won't do. A restart loses the timers, and those tickets stay out for ever. Charging the card before taking tickets is worse. When taking them then fails, someone has paid for nothing.

So the end time goes in the row. A paid order is born held, with held_until set by the database's own clock to now plus {{pay_min}}. That's a **hold**: tickets set aside for one buyer until a set time. A free order skips it, and is confirmed in the buy's own transaction.

One clock decides. If each server passed in its own time, two servers a few seconds apart would disagree about which holds have lapsed.

A sweeper, a small job that tidies up on a timer, runs every few seconds. In one transaction, it marks lapsed holds released and adds their tickets back to remaining. Two sweepers can run at once, because each change starts from the state it expects.

```sql
UPDATE orders SET status = 'released'
WHERE status = 'held' AND held_until < now()
RETURNING type_id, quantity;
-- then, in the same transaction, add each quantity back to its type's remaining
```

{{figure: walk-away@held}}

Now Priya pays. Before charging, the service turns her hold to paying, and pushes its end later by more than the slowest answer the payment service gives. A charge call times out after half a minute, so the end moves two minutes on. That statement works only while the hold is live, so an order that lapsed a moment ago is never charged.

When the charge goes through, the confirm changes the order only if it's still paying. Each change is a conditional update on the order row, under its lock. So a payment and a lapse can't both win. Whichever commits first, the other changes nothing.

{{figure: walk-away@paying}}

One case needs care. The service charges Priya's card, then crashes before confirming, and her order lapses while still paying.

So the sweeper never releases a paying order blind: it first asks the payment service about that order. If the card was charged, it confirms the order. If not, it cancels the order's charge there, so a late answer can't take money, and only then releases it.

The cost: tickets come back only when the sweeper runs. If it stops, lapsed tickets stay out of the count until it starts again. The page can say "gone" while tickets are free, but nothing is sold twice.

So far, Priya's yes lives on one database machine. What if that machine fails?

## Step 5: Keep a yes when the database fails {#failover}

A database machine can fail. So we keep a copy: a second machine that replays every write, and takes over when the first one fails. By default, the copy is updated in the background, a moment behind.

> Think first: The database said yes to Priya and then failed. What must be true for the copy that takes over?

The database tells Priya yes, then fails before its copy has her order. The copy takes over with her two tickets still on sale, and sells them again, as {{fig:primary-fails}} shows. Here, a lost write is a ticket sold twice.

{{figure: primary-fails@behind}}

A backup every few minutes doesn't help: a restore loses every order since the backup. The copy must have each order before the buyer hears yes.

The fix: each commit waits until a copy has it. This is **synchronous replication**: copying each write to another machine before saying it's done. When the main machine fails, the copy takes over with every order it ever confirmed.

{{figure: primary-fails@in-step}}

Waiting for one named copy has its own trap: when that copy dies, every commit waits, and sales stop. So we keep two copies, and each commit waits for whichever answers first. When the main machine fails, the copy holding every confirmed write takes over, and the other follows it. One copy can fail, and sales go on.

An old main machine that was only cut off can't say yes either: every commit needs a copy, and both now follow the new main.

We pay a millisecond or two on every commit. The count row's lock is held that much longer, which step 8 meets. But first, Priya has paid. How does she hear about it?

## Step 6: Tell every buyer, even after a crash {#confirmation}

Priya's payment is confirmed and committed. The service crashes before it sends her email. Nothing else knows she bought.

> Think first: Priya's payment commits and the service crashes. How does she still get her confirmation?

Sending the email after the commit loses it, if the crash comes between the two. Sending it before the commit is worse: a commit that then fails leaves an email for a ticket nobody has. Writing to the database and to a queue in the same call doesn't help. They are two systems, and one can succeed while the other fails.

So the news is written with the sale. The confirm's transaction also inserts a row in a changes table: Priya's order is confirmed. The change exists exactly when the sale does. This is an **outbox**: a table of changes written in the same transaction as the data, and sent on later.

{{figure: crash-after-pay}}

A relay, a small job that passes rows along, reads the changes not yet sent. It appends each one to a log, then marks it sent. A log, such as Kafka, is a list of messages that only grows. Each reader keeps its own place in it, and reads at its own pace.

A notifier, the job that sends our emails and pushes, reads the log. It emails Priya and Ana their confirmations, each with its ticket code. Later steps read the same log, such as the scheduler in step 10. A free order's confirm writes its change row the same way.

In return, the email comes a second or so after the commit, and the relay is one more job to watch. A relay can also die after appending a change and before marking it sent. Restarted, it appends the change again, and Priya gets a second email. That's rare, and step 11 stops it.

Now Lantern Night opens to a crowd.

## Step 7: Keep the page fast when a big sale opens {#big-page}

{{fans_at_open}} are on Lantern Night's page when the sale opens, and each reloads every {{refresh_s}}.

That's {{rush_rps}}, and every one reads the database that decides the count.

> Think first: {{fans_at_open}} reload Lantern Night's page every {{refresh_s}}. What should a reload reach?

{{fig:opening-reads}} draws those reads to scale. Every one lands on the machine whose count row the buyers are waiting for.

{{figure: opening-reads@before}}

More page servers don't help, since they all read the same database. Read copies of the database work, at a cost: many machines, each paid for, all serving a page that's the same for everyone.

That's the clue. The page is the same for every fan, so we cache it. This cache isn't step 1's memory on our own machine: it's copies kept on servers near the fans. Those servers are a **CDN**: servers near the readers that keep copies of files and answer for us.

We call them the edge. A copy lives there for a minute, then the edge fetches it again.

Caching the whole page has a catch. The count of tickets left is then as old as the page. A short life sends more reads through, and a long one shows a wrong count.

So the one thing that changes goes in a small file apart from the page. It holds the tickets left per type, and a sold-out flag. A small count job reads the count rows every second, and writes that file. The edge keeps the file for a second, and Priya's app reads it every few seconds.

{{figure: page-and-count}}

The count job reads the rows themselves, not the change log. So sales, lapsed holds and returned tickets all show in the file.

{{figure: opening-reads@after}}

The edge answers {{cdn_hit}} of reads, so only {{origin_rps}} reach us, and none of them touches the count. What we give up is freshness: the count is a second or two old. Priya can see tickets left, press buy, and be told too few. The database decides, not the page.

The page is cheap now. But pressing buy still reaches the count.

## Step 8: Split the count of a big ticket type {#count-rows}

{{buyers_at_open}} press buy in the first {{burst_s}}. Every try is a statement on one count row.

> Think first: Every try waits on one count row that takes {{row_txn}}, and tries come at {{rush_tps}}. What do we change?

That's {{rush_tps}}. Every buy waits for the row's lock, and each commit holds that lock while it waits for a copy. So one row takes {{row_txn}}, as {{fig:count-row}} shows.

{{figure: count-row@one}}

Dropping the wait for a copy would make commits faster. But it brings back the failover that sells Priya's tickets twice. Letting through only what one row takes works, but then the sale runs far below what the database takes.

Our pick is to split a big type's count over {{count_rows}}, each holding a share of the tickets. This is a **sharded counter**: one count split over several rows, added up to read. A buy picks a row at random and takes from it. Different buys mostly lock different rows, so they rarely wait on each other.

{{figure: count-row@split}}

Why that many? Together they reach what the whole database takes, {{store_txn}}, so more would buy nothing. A small event keeps one row.

The next step lets in only half that, so each row runs about half busy. That slack soaks up random picks that land unevenly.

Near the end, a row can run short. Replay step 2's last three Balcony tickets, now one in each of three rows, with the fourth row empty. Priya asks for two, and her random row has one. So her buy locks the type's rows in row order, in one transaction, and takes one from each of two rows.

Now one ticket is left in total, in the row Priya didn't use. Tom asks for two, checks every row, and finds just that one. He hears too few, and nothing changes.

{{figure: count-row@last}}

Every buy that walks the rows locks them in the same order. So two such buys never wait on each other in a circle. The order records each row it took from, and how many, so a lapsed hold goes back to the rows it came from. The count job adds the rows up for the file.

Near the end, though, a buy can lock every row of the type, and "too few" needs every row checked. And the rows together take {{store_txn}}, while the tries still come at {{rush_tps}}.

## Step 9: Let in only what the count can take {#opening}

Tries come at {{rush_tps}}. The split rows bring one event up to what the whole database takes, {{store_txn}}. And every other event's sales share that machine.

> Think first: Tries come at {{rush_tps}} and the database takes {{store_txn}}, for every event. What reaches it?

{{figure: opening-buys}}

More servers in front don't help, since every try still ends at one database. Queueing every try and answering each in turn works, at a cost. Most buyers wait minutes, only to hear the tickets are gone.

So the ticket service lets tries through at a planned rate, and refuses the rest early. This is **admission control**: letting in only the work a system can take, and turning the rest away early.

The plan is one budget for all big sales together: half of what the database takes, {{store_plan}}. Lantern Night opens alone, so it gets all of it. If two big sales opened in the same minute, each would get half. The other half is for small events' buys, the sweeper, the count job, and each admitted order's paying and confirm writes, which spread over the minutes buyers take to pay.

Each copy of the ticket service takes an equal share of the plan. Why not one shared tally of tries? Every try would wait on it, and it would become one more hot row like the count we just split.

A refused buyer hears "try again", with a random wait, so the retries spread out. Once the count file says sold out, the service answers "sold out" at once, without asking the database. It ignores a flag more than a few seconds old, in case the count job has died.

The planned rate is a guess, so the service lowers it when the database's load climbs.

Now the problem from the start. At {{store_plan}}, Lantern Night's tickets are all taken in {{sell_out_s}}, and the page says sold out.

{{figure: sale-minutes@rush}}

But a hold lasts {{hold_over_sell}} as long as the sale took, and some buyers walk away. About {{back_orders}} end unpaid. As each one lapses, the sweeper gives its tickets back. The count job sees them, the flag clears, and Tom's friend buys two.

{{figure: sale-minutes@return}}

So it isn't a bug. It's the holds doing their job, and the page says "sold out for now: tickets may come back".

One unfairness remains: most buyers hear "try again", and apps that retry hardest win more often. Go deeper shows a fairer line. Meanwhile, Priya has her tickets, and Lantern Night is on Saturday. She and Ana must be reminded.

## Step 10: Find the reminders that are due {#reminders}

Each guest gets two reminders, a day before and an hour before. Priya's are due on Friday at 20:00 and on Saturday at 19:00. So are Ana's.

> Think first: How would you find the reminders due right now without reading the ones that aren't?

A scheduler could look every {{scan_s}} through every registration, for the ones due. But registrations are kept for years, and there are {{rows_kept}}. Each look would read them all to find a few thousand. A timer for each reminder is no better: a restart loses them, and a lost timer is a reminder that never goes.

Instead, the reminders get a table of their own, in due-time order. The scheduler, the job that decides when each reminder goes, reads the change log too. For each confirmed ticket, it writes two rows to a reminder store, a database of its own.

Each row holds the event, the order and the registration, the kind of reminder, and its due time. It also holds the guest's email, and a push address if they use our app. A row already past due, like the day-before one for a ticket bought on Saturday, is never written.

An **index** keeps them in order: a sorted list the database keeps beside a table, to find rows without reading them all. Here it sorts by due time. A look starts at the oldest unsent row, and stops at now.

{{figure: finding-due}}

Every {{scan_s}}, the scheduler claims the rows that are due, in one statement on the database's clock. To claim a row is to stamp it "mine until" a time, so no other scheduler takes it.

```sql
UPDATE reminders SET claimed_until = now() + interval '2 minutes'
WHERE id IN (
  SELECT id FROM reminders
  WHERE due_at <= now() AND handed_out = false AND claimed_until < now()
  ORDER BY due_at LIMIT 5000
  FOR UPDATE SKIP LOCKED)
RETURNING id, order_id, registration_id, kind, email, push_address;
-- claimed_until is NOT NULL DEFAULT '-infinity', so a new row passes the check
```

`SKIP LOCKED` tells the database to pass over rows another scheduler is claiming right now, rather than wait for them. A look repeats the statement until a batch comes back short of the limit, so it takes everything due.

The scheduler puts each claimed reminder on a reminder log, then marks it handed out. That log is apart from the change log, with notifiers of its own, so a sale's flood of confirmations never sits in front of a reminder. If a scheduler dies, its rows are taken again when their claim lapses.

One job per event, which sends all its reminders, works for the event. But a job that dies halfway has no record of who was sent.

How late can a reminder be? Lantern Night's hour-before reminders all fall due together. Each guest gets an email and, with our app, a push too: up to {{big_reminder_msgs}}.

The provider, the outside service that delivers them, takes {{send_rate}}, so it sends them all in {{big_reminder_s}}.

With the wait for a look, the last one is at most {{reminder_late_s}} late, against a lead of {{lead_min}}.

{{figure: reminder-time}}

That holds for one big event. Several at the same hour share the provider, and the scheduler hands out the soonest due first. But a scheduler can die after handing a reminder out, before marking it.

## Step 11: Send each reminder once {#send-once}

The scheduler puts Priya's Saturday 19:00 reminder on the reminder log, and the notifier sends the push. Then the scheduler dies before marking the row. Its claim lapses, and the next look hands the reminder out again.

> Think first: The reminder went out, and the scheduler died before marking it. The next look hands it out again. What stops a second message?

{{figure: send-twice@crash}}

Marking the row before handing it out trades this for a worse problem. A crash in between, and Priya is never reminded. Making it happen exactly once isn't possible either. The provider and our records are two systems, and a crash between them leaves one not knowing.

So the notifier keeps a record of each send. A send record holds the registration, the kind and the channel. The kind is confirmation, day before or hour before; the channel is email or push. A unique key on the three allows one row per message, so a failed push can be retried without a second email.

The notifier checks for the record before sending, and writes it once the provider accepts.

{{figure: send-twice@record}}

Now a repeat finds the record and is skipped, wherever it came from. It may be a reminder handed out twice, or a change the relay appended twice in step 6.

But two copies arriving together could both check, both find nothing, and both send. So each log is split into parts by order id. Every message about one order, its confirmation and its guests' reminders, goes to the same part. One notifier reads each part, one message after another, so the second copy checks only after the first is recorded.

One gap is left: a notifier can crash after sending and before recording, and then the repeat goes out. We accept that, rarely. This is **at-least-once delivery**: sending that may repeat a message but never drops it. Recording before sending would trade a rare second message for a rare missing one, and a missing reminder is worse.

Saturday, 19:30. Priya reaches Gate B, and the arena's signal is weak.

## Step 12: Check guests in with poor signal {#door}

Staff at Gate B scan Priya's code. The signal comes and goes, and the line must keep moving.

> Think first: The arena's signal drops while Priya's at Gate B. How does the scanner decide?

Asking the server for every scan fails here: when the signal drops, the line stops. Letting guests in and checking later is worse. A copied code gets in as many times as it is shown.

Our answer: before the doors open, each scanner downloads the whole guest list for the event, every confirmed ticket's code. A scanner is the handheld reader staff hold at the gate.

It decides each scan on its own. It marks the code used, on its own storage so the marks survive a restart, and refuses a second scan of it. Whenever it has signal, it sends its marks to the check-in service and pulls new tickets.

This is **offline-first**: working from a local copy, and syncing when the network is back.

{{figure: door}}

Is the list small enough? It's {{list_bytes}} for the biggest event, easy for any scanner. And the door's busiest minutes bring {{checkin_rps}} over all gates, which the check-in service takes easily when it can be reached. The codes are random, from a secure source, so nobody can guess a valid one.

What's left: two scanners cut off from each other can each let in the same code once. Nobody sees the second entry until they sync, or swap their marks, so the gap lasts as long as they stay apart.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Priya's buy, on the day the sale opens.

{{figure: flow-buy}}

The second is a reminder, then the door.

{{figure: flow-remind}}

Here's what each part stores.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: the last tickets, the opening, and the reminders. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the sizes, free and paid, retries, reminders and the door |
| 5 | Step 1: one service, one database and its tables |
| 12 | Steps 2 to 6: the last tickets, retries, holds, failover and the confirmation |
| 13 | Steps 7 to 9: the page, the split count and the planned rate |
| 10 | Steps 10 to 12: finding due reminders, sending once, and the door |

Don't open with arithmetic. An ordinary day is small, and sizing it decides nothing. The minute that matters is the opening: the reloads against the database, and the tries against one count row.

Expect a push on one of these. Each is answered under Go deeper.

- Apps that retry hardest win. How would you make the line fair?
- The edge restarts as the sale opens. What happens?
- A charge comes back after the order was released. What does Priya see?
- Seats are numbered. What changes?
- Lena moves the event. What happens to the reminders?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one ticket, and let each stage of its life break the design. Each fix lives somewhere on the final map.

1. One database sold tickets, and one statement made the check and the change together.
2. A lost reply: an order id made by the app, as the order's key.
3. A buyer who walks away: a hold that lapses on the database's clock, and a sweeper.
4. A failed machine: commits that wait for a copy. A crash: the news written with the sale.
5. The opening: the page at the edge, the count split over rows, and a planned rate for big sales.
6. Reminders: a schedule in due-time order, and a record of each send.
7. The door: the guest list on every scanner.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### A fair line for the opening {#fair-line}

With a planned rate and "try again", an app that retries more often wins more often. A program that retries every few milliseconds beats a fan who presses once.

Three things even it out. The app honours the random wait the service sends, and a try that comes early is refused. The service lets each account try once a second. And for the biggest sales, there's a waiting room: buyers join a line before the sale opens, and the service hands out turns at the planned rate, in line order.

{{figure: waiting-room}}

A turn is a short-lived pass, signed by the service so it can't be forged, and a buy must carry one. The cost is one more part to run. In return, the page can say where a buyer is in line, not just "try again".

### The edge restarts as the sale opens {#cold-edge}

An edge server that restarts has no copy of the page. Neither does one whose page changed a moment before. Every fan's read then misses at once, and all of them come to us.

So the edge merges misses. The first miss for a page comes to us, and the others wait for its answer, as {{fig:cold-edge}} shows. A cold page then costs one read per edge server, not one per fan.

{{figure: cold-edge}}

Before a big sale, we also warm the edge. We load the page into it a few minutes before the opening, and don't change the page in the last minute.

### A charge slower than the grace {#slow-charge}

First, a declined card. The order goes back from paying to held, and Priya can try another card in her time. Each try sends its own key, the order id plus a try number. With the same key, the payment service would just replay the old decline.

Step 4 moves a paying order's end on by more than the slowest answer the payment service gives. But once in a long while, a card network answers later still. By then the sweeper has asked, heard "not charged", cancelled the charge and released the order. Its tickets may already be someone else's.

A cancel can lose the race too, when the card network had already said yes. So the confirm finds the order released, and changes nothing. And a check a while later asks the payment service about every order released while paying.

Any charge it finds is refunded, with the order id as the refund's key, so a retried refund is safe too. Priya sees that her payment was refunded and the tickets weren't kept. It's rare, and nobody stays charged without tickets.

### Numbered seats {#numbered-seats}

With a seat map, a count isn't enough. Each seat is a row, with its status and, once taken, the order that has it. A buy names its seats, and one statement takes only free ones.

```sql
UPDATE seats SET status = 'held', order_id = :order_id, held_until = now() + :hold
WHERE event_id = :event_id AND seat IN (:seats) AND status = 'free';
```

If fewer rows change than seats asked for, the transaction rolls back, so it's all or nothing. The same end time, sweeper and order id apply.

At an opening, many buyers want the same best seats. Each seat row takes them one at a time, and every loser's statement changes too few rows and rolls back. The loser then picks again from a fresh map. The page shows which seats are free from a file, like the count file.

### Lena moves the event {#moved-event}

Lena moves Lantern Night to the next Saturday. Every unsent reminder must move with it. The move commits with a change row, like any sale, and the scheduler reads it from the log. Each reminder row carries its event id, so one statement shifts every unsent reminder for the event by the same amount.

A reminder already sent stays sent. In its place, the notifier sends each guest a short notice of the new date. The notice is its own kind in the send records, so it goes once.

### The scheduler is down before the doors {#scheduler-down}

Say every scheduler is down from 18:50 to 19:05 on Saturday. When one comes back, the hour-before reminders are overdue. Its next look finds every row that is due and unsent, oldest first, so it catches up in order.

An overdue reminder still has a last useful moment. An hour-before reminder is useless once the event starts. So a look marks a reminder skipped, rather than sending it, once its event has started. Running two schedulers keeps one failure from stopping the schedule.

### A copied code, and no signal at all {#copied-code}

A screenshot of Priya's code works as well as the real one, once. The first scan marks it used, and that scanner refuses a second scan. Another scanner refuses it once the marks have synced. While two scanners are cut off, a copied code can get in once at each.

If the venue has no internet at all, the scanners share marks over the venue's own network, such as its wifi. If even that fails, each scanner stands alone. Staff can then send each ticket type to one gate, so a code has only one scanner that would let it in.

A cut-off scanner also lacks tickets bought after its last download, and refuses them. Staff send that guest to a gate whose scanner has signal.

### What breaks first {#breaks-first}

As load grows, here's what gives way first, how you'd see it, and what you'd do. A dead count job is the quiet one: its sold-out flag goes stale. Since the service ignores an old flag, tries reach the database again, and returned tickets still sell.

{{figure: breaks-first}}
