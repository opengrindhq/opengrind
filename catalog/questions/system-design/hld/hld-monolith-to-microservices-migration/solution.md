## The question {#question}

An online shop runs as one big app with one database. Every team works in it, and all their changes are released together. The company wants to split it into services: smaller apps, each released by its own team and each owning its own data. Customers must be able to order and pay the whole time.

{{figure: question}}

We'll follow one small thing through the move, a product review. Asha buys a blue lamp and gives it 5 stars. Weeks later the lamp cracks, and she changes her review to 2.

Here's a problem to keep in mind. Two days after reviews move to a new service, it starts to fail, and we want the old app back. Where are the reviews people wrote in those two days? Step 10 answers it.

## What we're building {#scope}

Ask before you design. Two words first. A **transaction** is a set of changes that all happen, or none do. A database's log is its own list of every change it makes, in order.

| You ask | They say |
|---|---|
| What hurts today? Why split at all? | Every team ships in the same release. One team's mistake sends everybody's work back. |
| May the shop close, even for an hour? | No. Customers order and pay the whole time. Saving a review may wait a few seconds, once. |
| Must the old app go away completely? | Yes, over a few years, a piece at a time. Take first what teaches us most for the least risk. |
| How does the Buy button work today? | One transaction saves the order and takes the item from stock. Then the app charges the card through an outside card provider, which won't charge twice for the same order id. |
| Do reviews have web addresses of their own? | Yes. The product page asks for its reviews in a separate request. |
| Can we read the old database's change log? | Yes. |
| Does any other page need the reviews? | The list page. People sort lamps by their stars, and the list must still show when reviews are down. |

So the design has to do four things:

- Move the old app's features into services released on their own, a piece at a time.
- Make each service the only owner of its data.
- Let customers order and pay during the whole move.
- Let a piece that misbehaves go back to the old app, without losing what customers saved.

The first piece is large: {{review_rows}}. And when the owner of the data changes, nobody may wait more than {{handover_limit}}.

We're not redesigning the shop. The new services do what the old app did, and improve later.

## The numbers that matter {#numbers}

Three numbers decide something here. They come from assumptions you'd agree with the interviewer.

The first says why to split. The app goes out with about {{changes_per_release}} at a time. Even if only one change in a hundred is bad, {{bad_release}} of releases have one in them.

The second says why a copy isn't enough. Copying every review takes {{copy_hours}}. People post reviews all that time, so the copy is out of date before it's finished.

The third is about going back. In two days, people save {{two_day_reviews}}, new or changed. The old app needs all of them before it can take over again.

{{all-numbers}}

## Step 1: Start from the shop as it is {#one-app}

Today one app and one database do everything, and customers can order and pay. The trouble is the release: one team's mistake sends everybody's work back. Before splitting anything, look at what we have.

> Think first: One app, one database, many teams. What does the shop get for free from that, and what does it pay?

All the shop's features live in one program, a **monolith**, with one database behind it. {{fig:two-gifts}} shows what that gives us for free.

- A join: a page can combine any tables. The list of lamps, sorted by their average stars, is one query.
- A shared transaction: an order and the lamp it takes are saved together, or not at all.

{{figure: two-gifts}}

Now the price. About {{changes_per_release}} from every team go out together. A release is good only if all of them are. With one bad change in a hundred, {{bad_release}} of releases hold a mistake, and then all the work in them goes back.

A part released on its own carries about {{small_changes}}, so it goes back {{small_release}} of the time. And only its own team waits, as {{fig:one-release}} shows.

{{figure: one-release}}

Splitting doesn't make mistakes rarer. Each one just stops fewer people. For that we give up the join and the shared transaction, and we'll pay for both later.

Traffic isn't the reason here: more copies of the same app can take more of it. So we want parts that are released on their own. How do we get there with the shop open?

## Step 2: Replace it a piece at a time {#front-door}

The obvious plan is to write a new shop and switch over in one night. Say that takes two years. The old shop keeps changing all that time, so the new one is always behind. And its first real order comes on the night when every order depends on it.

> Think first: Why not write the new shop beside the old one, and switch over in one night?

Testing doesn't save this plan, because an old app is full of small rules that nobody remembers. {{fig:two-plans}} compares the two plans by when real customers first use the new code.

{{figure: two-plans}}

So we go piece by piece, and that needs a place to choose. Put a front door before the old app: a layer that every request passes through. It looks at the address, such as `/products/blue-lamp/reviews`, and picks who answers.

On its first day it sends everything to the old app, so nothing changes for anyone. Later it sends one kind of request to a new service, then another. When nothing reaches the old app any more, we switch it off. This is the **strangler fig pattern**, named after a plant that grows around a tree until the tree is gone.

To undo a step, send the request to the old app again. That works while every change is still saved in the old app. Step 10 handles what comes after. The addresses that customers use never change.

The cost is one more hop for every request. And if the front door stops, the shop stops, so it runs as several copies on different machines.

## Step 3: Choose the first piece {#first-piece}

Only one piece goes first, and nobody here has done this before. The wrong choice puts every order on a path we've never tried.

> Think first: Reviews, Stock, Payments or Help pages. Which would you move first, and what would you look at to decide?

Look at the data, not the code. Ask three questions about each area:

1. Who else uses its tables?
2. Does it share a transaction with the checkout?
3. What do customers lose if it fails?

{{figure: who-touches}}

Payments is valuable, but every order waits for it. Our first mistake there would cost money. Help pages are the easiest, but they hardly change. They'd try out the front door, and teach us nothing about moving live data.

Reviews is our pick. Only a page, a script and a report use its tables, and the checkout doesn't. If it fails, people can still buy. And its data changes all day, so it teaches us the whole path.

A good piece also keeps one business idea whole, with its own words, rules and data. That edge is called a **bounded context**. Splitting by layer instead, with one service for pages and one for data, misses it. One change to reviews would then need both released.

The business sees little from this first piece. What we get is a path we trust. But three other parts of the app reach straight into the review tables. They'd break on the day the tables move.

## Step 4: Draw the line inside the old app first {#line-inside}

The list page joins its lamps to the review tables. A nightly script hides spam in them, and a month-end report reads them. Move the tables today and all three break. The report would tell us weeks later.

> Think first: The list page, a nightly script and a month-end report all use the review tables directly. What do you do before moving anything?

Move nothing yet. First find everyone who touches those tables. Searching the code is a good start, but it misses scripts and reports kept somewhere else. So turn on the database's own record of queries, which names the program behind each one. Keep it on until a month-end has passed.

Then put all the review code behind one module with a short list of calls, such as "save this review" and "hide this review". The script and the report now call the module.

The list page still needs a join, to sort by stars. So for now the module gives it one read-only view, with each product and its average. Step 11 replaces it.

{{figure: inside}}

Last, make the line hold. The whole app shares one database login, the name and password it connects with. So the module first gets its own. Then take away every other login's right to the review tables.

A new shortcut then fails at once, in testing. And a yearly job that we missed fails on the day it runs, while the fix is still easy.

An app cut like this is a **modular monolith**. Each part keeps to its own tables, but they are still released together.

It costs weeks of work that customers never see. But a mistake here is cheap, because everything is still in one place. And now something new can stand on the other side of the line.

## Step 5: Give the service its own database {#own-database}

We build a Reviews service, and let it use the review tables that are already there. Then its team renames the column `stars` to `rating`. The old app still asks for `stars`, and reviews fail on every product page.

> Think first: The new Reviews service needs the reviews. Why not let it read the tables that are already there?

{{figure: renamed-column}}

The two would have to be released at the same moment, which is what we wanted to end. So Reviews gets a database that only it can touch, and everyone else asks the service. That's called **database per service**.

| Option | Verdict |
|---|---|
| Both use the old tables | Works at a cost: fine for a short while, but neither side can change a table alone |
| The service asks the old app for its data | Works at a cost: the names are hidden, but the service is only up when the old app is |
| A database of its own, filled by a copier | Our pick |

From here on, one rule holds for every piece. One side owns the data and takes all its writes. The other side holds a copy, which can be thrown away and made again. For now, the old app is the owner and the new database is the copy.

A copier fills it. It reads the old reviews in small batches from a standby, a spare copy of the old database, so the shop doesn't slow down. On the way it changes the old layout into the new one, so the old names stop there.

The cost is two copies of the same data, and time. Copying {{review_rows}} takes about {{copy_hours}}. Asha changes her review while it's running, just after hers was copied.

## Step 6: Keep the copy up to date {#follow-changes}

The copy takes {{copy_hours}}, and people post reviews all day. Asha's was copied with 5 stars, and now says 2. Nothing tells the new database.

> Think first: Asha changes her review after it was copied. How does the new database find out?

The old app could save each review in both databases. But if it crashes between the two saves, they differ, and no error is left behind. Copying everything again each night is simple, but the copy is then up to a day old.

The old database already writes every change to its log, to recover from a crash. So the copier reads that log too, and repeats each review change in the new database. This is **change data capture**.

The copier starts on the log before it reads the first batch, so no change falls between the two. It saves its place in the log, so a restart carries on from there.

Now a slow batch and a newer change can reach the same review, in the wrong order. A number settles it. Each entry in the log has a position, a number that only goes up. Each row we save carries one.

- A change from the log carries its own position.
- A batch carries how far the standby had applied the log just before the batch was read. The old database may be further on. Its position would be too high, and make an old row look new.

The new database takes a row only if its position is higher than the one it has. The check and the write are one step.

{{figure: late-batch}}

In {{fig:late-batch}}, the standby had reached 315 when the copier read Asha's 5 stars. Her change to 2 is at 318, and it arrives first. Then the batch comes with 315, which is lower, so it's refused.

A deleted review leaves a small marker with its position until the first copy is done. Without it, a late batch would bring the review back.

This copy is always a moment behind. And while the copier is stopped, the old database must keep its log for it. A long stop could fill the disk, so an alarm goes off well before that.

The copy now has every review. Does the new service say the same things about them as the old app?

## Step 7: Compare the answers before anyone sees them {#compare-answers}

Every row was copied correctly. The old app says the blue lamp has 4.0 stars. The new service says 3.4.

> Think first: All the rows are copied correctly. How do you find out whether the new service gives the same answers as the old code?

{{figure: two-answers}}

The lamp has four reviews that people can see: 2, 5, 5 and 4 stars. That's 16 over four, or 4.0. A fifth review, with 1 star, was hidden by the shop as spam.

The old code skips hidden reviews. Nobody had written that rule down, so the new service counts all five: 17 over five, or 3.4.

Comparing rows can't find a rule that lives in the code. Real requests can: the front door sends each read to both sides. The customer gets the old answer. The new one is compared in the background and thrown away. This is **shadow traffic**.

A difference may also be a change that's still on its way. So we ask both sides again a little later, and keep only the differences that stay. Each one is a bug to fix in the new service, or an old bug we agree to leave behind. The copier also walks through all the rows on both sides, because some reviews are never asked for.

Every read is now done twice, for some weeks. No page waits for the second answer, and it's dropped when the new service is slow.

Only reads are doubled, because a save sent twice could email the seller twice. The code for saving gets a rehearsal of its own before step 9, on recorded saves and a throwaway database. Go deeper shows how.

The answers agree. But no customer depends on the new service yet.

## Step 8: Send a few readers first {#move-reads}

Suppose we send every product page to the new service at once, and it slows down at the evening peak. Every customer has the problem at the same moment.

> Think first: The answers match. How do you let real customers depend on the new service, and still limit a mistake?

Add stage settings: one small record for each piece. It says which stage the piece is at, and what share of customers read from the new service. The front door reads it every few seconds, and keeps the last one it read.

Start with one customer in a hundred, then ten, then fifty, then everyone. This is a **canary release**. Choose people by customer id, or by a cookie for visitors who haven't signed in. Then each one stays on one side. If we chose requests at random, the stars could change each time you reload the page.

{{figure: read-share}}

Going back is one change to a setting, with no release. If the service hasn't answered within {{read_timeout}}, the front door asks the old app. The reader still nearly always gets the reviews within {{page_budget}}. The old app is still the owner, and keeps enough machines to answer every read.

When does the share grow? At every share, count in blocks of {{canary_loads}}. On a normal day {{usual_fails}} in a block fail or are too slow. Chance moves that by about five, up or down.

- Near {{usual_fails}}, the share may grow.
- From {{hold_fails}}, it stays where it is, and someone finds out why.
- At {{trip_fails}}, it goes back to zero at once, without waiting for a person. If nearly everything fails, that takes only a few hundred requests.

The cost is that the copy runs a moment behind. Asha could post a review, reload, and not see it. So the reply to a save sets a cookie with the time, which any copy of the front door can read. For the next {{own_read_time}}, her reads go to the old app.

That's longer than the copier may lag. If it falls more than {{lag_limit}} behind, everyone reads from the old app until it catches up. Only on another phone, without the cookie, may she see her change a little late.

Everyone now reads from the new service. Every new review is still saved by the old app.

## Step 9: Hand over the writes, with one owner {#hand-over}

Moving the writes with that same setting goes wrong. The copies of the front door don't all see it at the same moment. One sends Asha's new words, "it cracked", to the old app. Another sends the shop's reply to the new service.

> Think first: The copies of the front door learn about the change at slightly different times. How do you make sure only one side takes a review?

{{figure: two-owners}}

Each database now holds a change that the other lacks. Copying either row over the other loses one. So we need a **single writer**: at any moment, at most one side takes review writes.

Close one side before opening the other. Each database keeps a small record that says whether it takes review writes. The old one says open, and the new one closed. Every save checks the record of its own database, in the same transaction.

```sql
-- every review save, in the old database
BEGIN;
SELECT state FROM owner WHERE piece = 'reviews' FOR SHARE;  -- go on only if 'open'
UPDATE reviews SET body = 'It cracked.' WHERE customer = 'Asha' AND product = 'blue lamp';
COMMIT;

-- closing the old side
UPDATE owner SET state = 'closed' WHERE piece = 'reviews';
```

`FOR SHARE` takes a shared lock: many saves can hold it at once, each until it commits. Closing needs the record to itself. So it waits for the saves already under way, and any later save finds the side closed.

Closing is a change too, so it leaves an entry of its own in the log. That's our mark. The log lists transactions in the order they commit, so the mark comes after the last review.

{{figure: mark}}

Now the hand-over, run by a small job once the copier is less than a second behind:

1. The job writes "handing over" in the stage settings, and closes the old side.
2. The copier works through the log in order, and reaches the mark. The new database now has every review.
3. The job writes "taken over" in the settings, and only then opens the new side.

For a moment neither side takes reviews, and never do both. A front door with an old setting does no harm, because the closed side refuses the save. The front door holds that save, reads the settings again and retries. A customer has one review per product, so saving it twice changes nothing.

The copier may stop, or the job may die, with both sides closed. So a second job on another machine, the watcher, looks every second. If a hand-over is older than {{call_off_after}} by the clock of the settings' database, the watcher writes "called off" and opens the old side again. That leaves time to spare inside the {{handover_limit}}.

But the first job may be taking over at that very moment. So "taken over" and "called off" change the same record, each only if it still says "handing over". Only one of them wins.

A customer who saves a review in those seconds waits. If the time runs out, the page keeps the text and asks them to try again. Orders and payments never notice.

Every product page now reads from the service, Asha's too, because it's the newer side. The module in the old app passes its own writes on, such as hiding a review. But the list page and the report still read the old tables, and those have just stopped changing.

## Step 10: Keep the way back open {#way-back}

Two days later the new service starts to fail every evening. Suppose the old tables had stopped at the mark. Going back now would lose {{two_day_reviews}}.

> Think first: The new service has been the owner for two days, and tonight you want to go back. What must already be in place?

A backup won't help, because last night's has the same gap. Having the service save to both databases brings back the crash from step 6.

So turn the copier round, as part of the hand-over itself. From the moment the new side opens, the copier reads the new database's log. It writes each change into the old tables, which stay closed to everyone else. Now the old tables are the copy, and this is **reverse replication**.

{{figure: turned-round}}

Going back is then the same hand-over in the other direction. Close the new side, let the mark travel, and open the old one. Nothing that was saved is lost, as long as the new database can still send its log. If its disk is gone, the last moment of changes goes with it.

Two details are easy to miss. First, copied rows don't move a table's id counter. So before a side opens, set its counter past the highest id, or a new review could get an id that's taken. Second, the copier starts on each side's log where that side opened, so it never sends its own writes back.

The list page and the report gain too, because the old tables they read keep changing.

Keeping the way back has two costs. While it is open, the service may only store what the old tables can hold, so reviews with videos have to wait. And going back doesn't repair a wrong row, because that was copied back as well. Go deeper takes that one up.

Until the old tables go, we keep two databases for one set of reviews.

## Step 11: Move the last readers and delete the old tables {#last-readers}

The list page sorts every lamp by its stars, and must show even when Reviews is down. It still joins to the old review tables, and we want to delete them.

> Think first: The list page sorts every lamp by its stars, and must show even when Reviews is down. The review tables are about to go. Where does the page get the stars?

Here we pay for the lost join. Asking the service about each of the {{lamps_shown}} on a page, in turn, takes {{calls_time}}. The whole page has {{page_budget}}.

One call for all of them is quick. But the page can't sort the whole shop by an answer about the lamps it shows. And when Reviews is down, it has no stars at all.

So the old app keeps a small table of its own, with the average and the number of reviews for each product. It also has a version, a number that goes up with every change. It's a **read model**, a copy shaped for one reader.

First the Reviews service starts to send a message whenever a product's stars change. It goes on a queue, a list that holds messages until the reader takes them. Then, to fill the table, it sends every product's stars once, with their versions.

{{figure: small-copy}}

The old app updates a row only if the message's version is higher, so the order they arrive in doesn't matter. The service saves each message in the same transaction as the review, so none is lost. The list page joins to the small table in place of the view, and makes no calls. The month-end report gets a file from the service.

Now nobody reads the old tables, as far as we know. Delete them in three moves:

1. Take away every right to them but the copier's.
2. Wait {{quiet_time}}. A month-end always falls inside that. So anything we forgot that runs monthly or more often fails while the tables can still be opened again.
3. Store an archived copy for the yearly jobs, then delete the old tables and the old review code. The copier is free for the next piece.

During the wait we can still go back, with one step more. The small table hears only from the service, so its stars would stop changing. So first give the rights back, and point the list page and the report at the old tables again. Then hand over.

The stars on a list can now be a few seconds old. And deleting closes the way back, so it's a decision with a name and a date on it. From then on, if Reviews is down, a product page shows the lamp without its reviews, and Buy still works.

One piece is out. But Reviews never shared a transaction with the checkout, and Stock does.

## Step 12: Cut the checkout's transaction in two {#split-checkout}

Stock takes the same path. But the checkout saved the order and took the lamp in one transaction, and now they sit in two databases. Asha orders a second lamp, the last one. The app saves order 7001, calls Stock, and hears nothing.

> Think first: The order is saved, the call to Stock gets no answer, and there is one lamp left. What do you do?

Cancelling is wrong, because Stock may have taken the lamp for an order that no longer exists. So make asking again safe. Every call carries the order id, and a repeat with the same id changes nothing.

{{figure: no-answer}}

One transaction becomes a chain of small ones, each with a way to undo it. That's a **saga**. The undo of a hold is to let it go, and the undo of a charge is a refund.

{{figure: chain}}

Stock holds one lamp for order 7001. The hold keeps two buyers apart: Ben's order 7002 asks for one, and Stock says none is free. Then Asha's card is declined. Her order is cancelled, the hold is let go, and Ben can buy the lamp.

{{figure: last-lamp}}

Nobody may cancel an order while its card is being charged, or Asha pays for nothing. So before it calls the card provider, the app changes the order from "pending" to "charging", in one step. From then on, only the provider's answer can cancel it.

The app can also die between any two steps. So each order keeps the answer to every step, including Stock's answer to "sold" or "let it go". A job looks for orders older than {{stuck_after}} whose last step has no answer, and carries on from there. An order that's paid, but whose sale never reached Stock, is found the same way.

| Option | Verdict |
|---|---|
| One transaction over both databases, with a coordinator that tells both when to save | Works at a cost: exact, but both sides keep rows locked while they wait, and a stopped coordinator stops the sales |
| Leave Stock and Orders in one piece | Works at a cost: often right for a long time, but the two teams still share a release |
| Small steps, each with an undo | Our pick |

We change the checkout like this before the move, while Stock is still a module in the old app. Then Stock moves. The front door never sees a call to Stock, because it comes from inside the old app. So here the stock module reads the stage settings and calls the service.

During Stock's hand-over every Buy waits, up to {{handover_limit}}, so pick a quiet hour and tell the shop first. No order is lost: one is cancelled for lack of an answer from Stock only after {{stuck_after}}.

The cost is that an order can be seen half done. The page says "we're confirming your order" until it's paid. And someone has to write and test every undo.

The other pieces follow, with the checkout last. Then the old app is switched off.

## The final design {#final}

Here is the whole system, with Reviews and Stock out. Stock's way back is still open, so the copier keeps its old tables up to date.

{{figure: map}}

The first flow is an ordinary order.

{{figure: flow-buy}}

The second is the path every piece takes.

{{figure: flow-piece}}

At each stage, one table answers who does what, and how to go back.

{{figure: path}}

## In the interview {#interview}

Spend your time on how the data moves, because drawing the services is the easy part. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: why split, no closing, how the Buy button works |
| 7 | Steps 1 to 3: what we have, the front door, the first piece |
| 10 | Steps 4 to 6: the line inside, the new database, the copy |
| 13 | Steps 7 to 10: checking, readers, the hand-over, the way back |
| 10 | Steps 11 and 12: the last readers, and the checkout |

Follow one piece all the way, and say how you'd undo each step.

Expect a push on one of these. Each is answered under Go deeper.

- Would you split at all?
- How do you test the new service's saves?
- The hand-over stops halfway. Who owns the data?
- The new service saved wrong rows for a day. What now?
- The card provider doesn't answer. Is the order paid?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one piece out of the old app, and added a part wherever it got stuck.

1. A front door picks who answers, so pieces can leave one at a time.
2. Reviews goes first: real data, few ties, and a failure that doesn't stop sales.
3. A line is drawn inside the old app before anything moves.
4. The service gets its own database. A copier fills it and follows the log.
5. Both answers are compared, then readers move a few at a time.
6. One side closes before the other opens, and the copier turns round.
7. A small copy of the stars replaces the join, and the old tables go.
8. The checkout is cut into small steps, each with an undo.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Is it worth splitting at all? {#worth-it}

Often it isn't. For a small company, the modules of step 4 can be the right place to stop: clear lines, without the network. A split costs more machines, calls that can fail, and joins that are gone for good.

Split a piece when its team is held up by everyone else's releases. After Reviews, sort the pieces by how much their teams gain and how many ties they have. The checkout goes last: it has the most ties, and by then the path is well tried.

### Trying the writes before the hand-over {#try-writes}

Shadow traffic tries only reads. The code for saving would meet every customer at once. So give it a rehearsal.

For one day, the review module in the old app records every save it's asked for, the spam script's too. It does so in the same transaction as the save, so the log gives their exact order.

We start a trial copy of the service with a throwaway database, filled as the day began. It has emails and messages switched off. Then the recorded saves run through it, in that order.

{{figure: rehearsal}}

At the end we compare its rows with the ones the old app saved. A difference is a rule we missed, such as a limit on length. The hand-over waits until a whole day's saves give the same rows.

### A hand-over that gets stuck {#stuck-handover}

The copier stops while the mark is still on its way, or the job dies there. The old side is closed and the new one isn't open yet. Who may decide?

Only the record in the stage settings, as in step 9. The watcher calls the hand-over off after {{call_off_after}}, unless the job has taken over first, as {{fig:one-winner}} shows.

A side opens only after the record says so. If the job dies just after changing it, the watcher reads the record and opens the right side. Two copies of the watcher are safe, since only one change can win.

{{figure: one-winner}}

A late "close" or "open" from an old try could still do harm. So every try takes the next number, and so does calling one off. A database refuses an order with a lower number than the last one it saw. The mark carries the number too.

If the settings themselves can't be reached, both sides stay closed. People can read reviews, but not save them, until the settings are back.

### When the new service saved wrong rows {#wrong-rows}

A bug makes the service cut every long review short. Going back changes who answers. It doesn't change what was stored, and the short texts were copied back too.

So keep every change, before and after, in files for as long as the way back is open. The copier sees them all, so it can write them.

To repair, list the rows the bad version wrote. For each one, take the value from before, or run the save again with the fixed code. Send the repair through whichever side is the owner now. Skip any review that its customer has changed since.

### Messages that can't be lost {#safe-messages}

The service saves Asha's 2 stars, then crashes before it sends the message. The list would show the old average until the lamp's next review.

So the message is saved as a row, in the same transaction as the review. A separate sender reads that table and puts each message on the queue. This is a **transactional outbox**.

{{figure: outbox}}

The sender may crash after sending and send again, or two messages may arrive the wrong way round. The version for each product takes care of both. The service raises it in the same transaction, and the old app ignores any version it already has. To build the small table again, the service sends every product's stars once more.

The same trick works in the other direction. The Reviews service shows the reviewer's name, and whether they bought the lamp. It keeps a small copy of both, from messages the old app sends. A new name may take a few seconds to show.

### A checkout that stops halfway {#half-checkout}

The card provider doesn't answer. Asha may have paid, so don't cancel. The order says "charging", and the job sends the same charge again until there's an answer. The provider won't charge twice for one order id. Until then the lamp stays held.

Could the job cancel an order just as the first request starts to charge it? Both changes need the order to still say "pending", so only one wins. If the job wins, the request stops, and never calls the provider. As a last check, a daily job compares the provider's charges with our orders, and refunds any on a cancelled order.

If Stock is down when we ask for the hold, the order hasn't been charged yet. After {{stuck_after}} the job asks once more, then cancels it, and the customer is told. The job still tells Stock to let the lamp go, because the first call may have reached it.

That "let it go" may even arrive before the late "hold". So Stock keeps a note for the order id, and refuses a hold that comes after it. An alarm lists holds that are too old.

If Stock goes down later, the lamp is already held. The order is paid, and the job repeats "sold" until Stock answers.

### Running several moves at once {#many-moves}

After the first two pieces, other teams want to start. The path becomes a tool they share. The stage settings let a piece go only to the next stage or the one before.

Each stage has checks that must pass first. Before a hand-over, the copier is close behind, no difference is open, and the rehearsal was clean. The team has also tried the way back once, on purpose.

Keep the number of pieces on the move small. Each one runs twice, and holds features back while its way back is open.

A new service also needs a few things before its first customer: alarms, a time limit on every call, and one id that follows a request through every service. With that id, you can see which service made a page slow.
