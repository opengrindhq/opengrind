## The question {#question}

A large online shop shows its best sellers. Open Kettles, and the kettle that sold the most units this week is first. Open Juno's own page, and it says "1st in Kettles". Design the service behind those ranks.

{{figure: question}}

We'll follow one order. On Tuesday at 14:20, Ilse buys three Juno kettles for her office. Here is Kettles just before her order, by units sold in the last 7 days.

| Kettle | Units |
|---|---|
| Arc | 41 |
| Juno | 39 |
| Tern | 35 |
| Pip | 12 |

Her three kettles take Juno to 42, and to first place. That's one addition. But then four things happen, and each can make a rank wrong:

- The web shop sends her order twice.
- On Thursday, two of the kettles come back.
- A week later, the order is too old to count.
- Juno has a place in three other categories too.

We take them one at a time.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Units sold over what time? | The last 7 days, moving forward every hour. New sales should show without waiting for the hour. |
| How close to live? | A sale or a return shows on the page within {{fresh_s}}. |
| And when something of ours breaks? | Keep showing the last ranks. The counts may catch up afterwards. |
| When does a sale count? | When it's paid. If it's cancelled or sent back, those units come out again. |
| Do a red kettle and a blue one rank apart? | No. All colours and sizes count as one product. |
| Does a sale in Kettles also count in Kitchen, the category above it? | Yes, at every level up. And a product can sit in more than one category. |
| Where do people see a rank? | On each category's ranking page, and on the product's own page. |

Sales reach us from many order systems: the web shop, the app and the stores. They come as **order lines**. An order line is one product in one order, with its units. Ilse's is "three Junos".

We're not building filters such as brand or price, a way to spot sellers who buy their own products, or a ranking for one shopper.

## The numbers that matter {#numbers}

Four sizes decide the design.

- **{{lines_day}}** on a normal day. That's few beside the pages people open, so we can count every one exactly.
- **{{peak_changes}}** at the peak of a sale day. A change is a new, returned or cancelled line.
- **{{home_ranked}}** that sold this week in Home, one of the shop's biggest departments.
- **{{page_views}}** for the busiest category, when a deal sends a crowd there.

These are assumptions. Agree on them first.

{{all-numbers}}

## Step 1: Rank one category with one query {#one-table}

The Kettles page shows kettles in order of units sold in the last 7 days. Start with the simplest design that does that.

> Think first: What's the simplest way to show kettles by units sold in the last 7 days?

Each order system sends us every paid line. An intake service, a small program that takes messages in, saves each one as a row. The row holds the product, the units and the time sold. {{fig:sales-table}} shows four rows.

{{figure: sales-table@week}}

Another table says which category each product is in. To show the page, a page server, which answers shoppers' browsers, adds up each kettle's rows from the last 7 days, and sorts.

```sql
-- the first 50 kettles, by units sold in the last 7 days
-- date_trunc cuts the time now back to the start of its hour
SELECT s.product, SUM(s.units) AS units
FROM sales s
JOIN product_categories c ON c.product = s.product
WHERE c.category = 'Kettles'
  AND s.sold_at >= date_trunc('hour', now()) - INTERVAL '7 days'
GROUP BY s.product
ORDER BY units DESC
LIMIT 50;
```

The store's row is nine days old, so it isn't added. One running number on each product couldn't do that, because it can't say which sales were from this week.

This is a good first answer. It costs a week of adding up on every page load, and step 4 comes back to that. First, each line has to be in the table exactly once.

## Step 2: Count a sale once when it's sent twice {#count-once}

The web shop sends Ilse's line. We save it and say yes, but the yes gets lost on the way back. So the web shop sends the line again. Now two rows of three make Juno 45, and it sold 42.

> Think first: The web shop sends Ilse's order line twice. How do we know the second is a repeat, and not another sale?

When our answer is lost, the web shop can't tell whether we have the sale. If it doesn't send again, we may miss one. So repeats will come, and we have to recognise them.

> Know first: a table's **key** is the column, or the few columns, that name a row. The database keeps one row for each key.

| How to spot a repeat | Verdict |
|---|---|
| Drop a line that looks like the last one: same product, units and minute | Breaks: two shoppers can each buy three Junos in the same minute |
| Have the sender send only once | Breaks: it can't know whether we heard |
| Name each order line, and keep one row for each name | Our pick |

Every order line already has a name of its own: the order system, the order number, and the line's number in the order. Ilse's is "web shop, W-1001, line 1". We make those three the key of the sales table.

{{figure: sent-twice@count-once}}

In {{fig:sent-twice}}, the second message finds the row already there. It adds nothing, and the web shop gets the same yes. A name like this, which stays the same when a request is sent again, is an **idempotency key**.

The order system is part of the key because each one numbers its own orders. The web shop and the app can both have a W-1001.

It costs a lookup by key on every save. It also needs every order system to name a line the same way each time.

But the same line can also come again for a good reason. On Thursday, two of the kettles come back.

## Step 3: Take returned units out again {#returns}

On Thursday, Ilse sends two of her three kettles back. If the web shop says "minus 2 for Juno", and says it twice, Juno drops by 4.

> Think first: On Thursday, Ilse returns two of her three kettles. What should the web shop send us?

It should send what is true of the line now, not what to subtract: "W-1001, line 1, sold Tuesday at 14:20, 1 unit kept, version 2".

The version is a **version number**: a number the order system raises each time the line changes. The sale was version 1, and the return is version 2. We replace the row only if the new version is higher. In the SQL, `ON CONFLICT` says what to do when the key is already there.

```sql
INSERT INTO sales (system, order_no, line_no, product, sold_at, units, version)
VALUES ('web', 'W-1001', 1, 'Juno', 'Tue 14:20', 1, 2)
ON CONFLICT (system, order_no, line_no)
DO UPDATE SET units = EXCLUDED.units, version = EXCLUDED.version
WHERE sales.version < EXCLUDED.version;
```

{{figure: sent-twice@returns}}

One rule covers every case:

- The return is sent twice. The second has the same version, so nothing changes.
- The return overtakes the sale on the way. Version 2 is saved first, and version 1 is ignored when it comes.
- The whole order is cancelled. That's the same message with 0 units kept.

The row keeps its time sold, and that matters. Say we saved the return as a row of its own, dated Thursday. {{fig:return-day}} shows both rows on the days after her order.

{{figure: return-day}}

The sale leaves the week on the next Tuesday. The return stays until Thursday. For two days, Juno's count is 2 too low. With one row, the units come out of Tuesday, where they were counted.

The cost falls on the order systems. Each must number a line's changes, and send the time sold every time. One that can't needs a small adapter in front.

Now every line is right. But every page load still adds them all up.

## Step 4: Keep each product's total ready {#ready-total}

Kettles is small, so adding it up is quick. Home is a whole department, with Kitchen and hundreds of other categories inside. One load of its page adds up {{home_week_lines}}. A database that reads {{scan_rate}} needs {{scan_s}} for that, each time.

> Think first: Every load of the Home page adds up a week of sales. What could we keep ready instead?

Do the adding when a line changes, not when a page loads. Keep one total for each product. When a line changes, work out the difference between its new units and its old ones, and add that to the total.

{{figure: difference}}

In {{fig:difference}}, Ilse's sale takes the line from 0 units to 3, so the total goes up by 3. Her return takes it from 3 to 1, so the total goes down by 2. A repeat has the same version, so there's no difference and nothing moves.

Adding the message's units instead would break on the return. It says "1 unit kept", and adding 1 would take Juno to 43.

The line and the total must change together. Say we save the line, and the server stops before it changes the total. The web shop sends the line again, but we already have that version, so we skip it. The total stays wrong.

So both changes go in one **transaction**: several changes that are all saved, or none of them are. It has four parts:

1. Lock Juno's product row: any other change to Juno waits until this one is done.
2. Read the old row for the line. Stop here unless the new version is higher.
3. Save the new row.
4. Add the difference to Juno's total.

The page now reads one number for each product. It still sorts them all, which is slow for Home, and step 8 fixes that.

The cost is a second row to change for every line, in the same database as the first. And there's a gap: the total changes only when a line does, but the week moves on by itself.

## Step 5: Let last week's hour go {#hour-leaves}

Ilse bought at 14:20 on a Tuesday. Say Juno stands at 40 again the next Tuesday, just before 15:00. At 15:00, the hour she bought in is a week old. Nobody buys or returns a Juno, and still its total must fall.

> Think first: A week after Ilse's order, nobody buys a Juno. Why must its count still change, and what changes it?

The last 7 days are a **sliding window**: a stretch of time that moves on with the clock. Every hour, it gains a new hour and loses its oldest.

To take an hour out, we have to know what's in it. So the transaction from step 4 now changes a third row: the product's units for the hour of the sale. Ilse's sale and her return both change Juno's count for Tuesday 14:00. With her one kept kettle and three from other shoppers, that hour holds 4.

{{figure: week-strip}}

A sweeper is a small job that runs just after every hour. It looks for hourly counts that are now over a week old. For each, one transaction takes its units off the product's total, and deletes it. In {{fig:week-strip}}, Juno goes from 40 to 36.

So one rule always holds: **a product's total is the sum of the hourly counts we still keep**. That rule settles the awkward cases.

- The sweeper stops halfway. It runs again, and finds only the hourly counts still there.
- Ilse returns her last kettle on the tenth day. The hour is gone, so the line changes and the total doesn't.
- A sale reaches us nine days late. There's no hourly count for it any more, so we save the line and count nothing.
- A change comes for an hour that is just over a week old. If its hourly count is still there, we apply the change, and the sweeper takes the hour out as it stands.

"A week old" is always by the clock of the database that holds the product. Then the sweeper and the sales always agree on which hours are in.

We could add up the whole week again for every product, every hour. But most products didn't sell in the hour that left, so nearly all of that work changes nothing.

An average hour leaves up to {{leaving_rows}} to remove, one for each product that sold in it. The sweeper makes at most {{sweep_rate}}, so it doesn't hold up new sales. That takes about {{sweep_min}}, and for those minutes some products have lost the old hour and others haven't.

A week after a sale day, far more leaves at once. If all {{products_ranked}} sold in one hour, taking it out lasts {{sale_sweep_min}}. The sweeper keeps its limit, so counts stay a little high for longer, and the next hours wait their turn.

If the sweeper misses an hour, counts stay a little high until its next run. An alarm goes off when it falls two hours behind.

We now have one number for each product, right once each sweep finishes, all in one database. Then comes a sale day.

## Step 6: Split the counting on a sale day {#by-product}

On a normal day, one database is plenty. At the peak of a sale day, {{peak_changes}} arrive. Each one is a transaction that changes several rows, and one database takes about {{db_changes}}.

{{figure: sale-day}}

> Think first: One database takes about {{db_changes}}. A sale day brings {{peak_changes}}. How do we split the work?

We need several databases, and a rule for which one each line goes to. Sales arrive as orders, so {{fig:homes}} tries splitting by order.

{{figure: homes@by-order}}

Ilse's order is in one database, and another shopper's Juno order is in the other. Juno's total can only be in one of them. So for one of the two orders, no single transaction covers both the line and the total.

| Split by | Verdict |
|---|---|
| Order | Breaks: a line and its product's total land in different databases |
| Category | Works at a cost: Juno is in four categories, so each sale is saved and checked four times, and moving it means counting again |
| Product | Our pick |

So the product's id picks the database, and its lines, its hourly counts and its total all live there.

{{figure: homes@by-item}}

The field that decides where a row lives is the **partition key**. Here it's the product's id.

We run {{databases}}. That's twice what the peak needs, so each one is half busy. The room is for the sweeper, for products that sell unevenly, and for catching up after a failure.

An order with five products becomes five lines, in up to five databases. Each line counts by itself, so that's fine.

Two problems remain. If one database stops, the sales of its products can't be saved. And the kettles are now spread over all of them, so none can rank them.

## Step 7: Hold the sales while a database is down {#hold-sales}

In the middle of the sale day, Juno's database stops. It has a standby, a second copy on another machine. The standby takes over in {{standby_s}}. Until then, {{held_changes}} for its products can't be saved.

> Think first: Juno's database stops for {{standby_s}} on a sale day. What happens to the sales that arrive meanwhile?

They aren't lost. Order systems send again when they hear nothing. But every order system then has to store minutes of sales, and send them all on top of the peak. We'd rather take that job on ourselves.

So we put a **log** in front of the databases. A log is a list of messages that only grows, kept on several machines. Kafka is a well-known one. A reader works through it in order, and can go back and read again.

The intake service now checks each message, puts it on the log, and stops there. It says yes to the order system once the log's copies have the message, and not before. A yes from memory alone would be a promise we can't keep if that server restarts.

Count workers read the log, and run the transaction for each message. The log is split by product too, into {{log_parts}}, and each part belongs to one database. So when Juno's database is down, only its parts wait. The rest carry on.

{{figure: outage}}

{{fig:outage}} follows one failure. The order systems hear yes the whole time. Juno's count stands still, then works through what waited in about {{catch_up_s}}. Shoppers see the last ranks meanwhile, a few minutes old at worst.

A worker notes how far it has read after each transaction. If it stops before that, the next worker reads some messages again, and the version numbers make that harmless.

One bad message could block its part of the log for good. So if the database is up but the same message fails a few times, the worker moves it to a table of failed messages, raises an alarm and carries on. Once we've fixed the cause, we put it on the log again.

This costs one more system to run, and a little more time on the way. And each save has to wait until the standby has it too, or a failure would lose the last ones.

The counts are now right, and safe. But no database holds all the kettles, so none of them can say who is first.

## Step 8: Find a product's place among millions {#ranked-list}

A product's place is how many products sold more, plus one. In Kettles that's easy to count. Home has {{home_ranked}}. A product in the middle has half of them above it, spread over all the databases.

> Think first: Home has {{home_ranked}}. How do we find the place of one in the middle, quickly?

| Option | Verdict |
|---|---|
| Ask every database for its best 50, and merge them | Works at a cost: fine for the first page, but a place needs a count from every database |
| One table of totals, with an index on category and units | Works at a cost: a place in the middle still reads every row above it, and every change lands on one database again |
| One ordered list for each category, that knows its own counts | Our pick |

We can't just store each product's place next to its total. When one product moves up, every product it passes needs a new place too.

So give each category one list, in memory, on one machine, always in order. That's a **sorted set**, such as Redis has. When Juno's total changes, the count worker sets the new total in the list, and Juno moves to its new spot.

{{figure: kettle-list}}

How does the list find a place without reading everything above it? It keeps shortcuts, called skips, that jump over many products at once. Each skip knows how many it jumps over.

{{figure: find-place}}

In {{fig:find-place}}, one long skip passes 4 products, and one short one passes 1 more. So 5 products sold more than 52 units, and its place is 6. With skips of many lengths, Home's list finds any place in about {{list_steps}}. It jumps to any page the same way.

Two products with the same total have the same number above them, so they share a place. A product that sold nothing this week isn't in a list, and has no rank.

The cost is that the totals now live twice. The databases are the truth, and a lost list can be built again from them.

Juno has its place in Kettles. The Kitchen page and the Home page want it too.

## Step 9: Rank in every category above {#every-level}

Kettles sits under Kitchen, and Kitchen under Home. Juno is also listed in Gifts, which sits under Home as well. A Juno sale counts in all four.

> Think first: Juno is in Kitchen and in Gifts, and both are under Home. What's Juno's count in Home?

The tempting way is to add up the children. Kitchen has Juno at 40, and Gifts has Juno at 40, so Home gets 80. {{fig:levels}} shows it.

{{figure: levels@added-up}}

But those are the same 40 kettles, counted twice. Units belong to the product, not to a category: Juno sold 40 this week, whichever page you're on. So we take Juno's one total, and set it in the list of every category it belongs to, at every level.

{{figure: levels@one-total}}

One change that is written to many places is called **fan-out**. The names of Juno's four lists are kept on its product row, each once.

They come from the shop's catalogue, the system where staff put products into categories. It sends them down the same road as the sales, to Juno's database. It numbers each product's changes too, so an old message can't put Juno back in a category it has left.

Moving a product is easy too. Its total comes out of one list and goes into another, and nothing is counted again.

Can one server hold Home's list? It holds every product under Home, so take the worst case: a sale day when every change is in Home, while the sweeper runs at its limit. That's {{busiest_list}} for one list. A list server takes about {{list_server_rate}}, so it stays under half busy.

All the lists together get {{list_writes}}. We run {{list_servers}}. Home's list gets one to itself, the other lists share the rest, and each list stays whole.

The cost is several writes for one change, on several servers. For a moment, Kettles can be ahead of Home. And a count worker now saves a total, then sets four lists. What if it stops in between?

## Step 10: Keep the lists in step with the counts {#keep-in-step}

A worker saves Juno's 42, and stops before it sets the lists. The database says 42, and Kettles says 39.

The next worker reads the message again, but finds the line already saved at that version. It sees nothing to do. Juno stays in the wrong place until its count next changes.

> Think first: A worker saves Juno's new total, then stops before it updates the lists. Who fixes the lists?

| Option | Verdict |
|---|---|
| Set the lists first, then save the total | Works at a cost: a list server that is down now stops the counting |
| Set the lists on every read, even a repeat | Works at a cost: one list server that is down still holds up every product behind Juno on the log |
| Save a "to send" row with the total, and send it separately | Our pick |

We save the news with the count. The transaction that changes Juno's total also writes one more row: "send Juno, 42, to these four lists". A row like that, saved together with the change it describes, is an **outbox**. Either both are there, or neither is.

{{figure: missed-list}}

In {{fig:missed-list}}, a relay does the sending. It reads the waiting rows of each database every {{relay_s}}. It marks a row sent only when every list has said yes, and only if Juno hasn't changed since. A sent row is deleted {{resend_min}} later, in case a list server is lost.

Messages can overtake each other, so a list might get 42 first and an older 39 after it. So each total carries a version of its own, kept on Juno's product row and raised with every change. The list server remembers the version it last set. It compares and sets in one step, and refuses an older one.

When a product's total reaches zero, it leaves its lists. The list server keeps its version for a day, so an old total that arrives late can't bring it back.

There's one waiting row for each product, not for each sale. So however many Junos sell in {{relay_s}}, the lists get one new total. The sweeper's changes go out the same way.

The relay can stop too, and it's the only way to the lists. So we watch the age of the oldest waiting row. Past half a minute, an alarm goes off and a spare relay takes over. If both end up sending, the versions make that harmless.

The cost is a short delay: a list runs a few seconds behind its count. If a list server is down, its rows wait and its lists stand still, but the counting goes on.

Then a crowd opens one of the lists.

## Step 11: Serve the page of a busy category {#first-pages}

A deal sends a crowd to one category: {{page_views}}. Its list is on one server, which reads out about {{page_reads}}, as {{fig:page-load}} shows.

{{figure: page-load}}

> Think first: Everyone opens the same category at once, {{page_views}}. Must each of them read the live list?

No. They all see the same page, so read the list once for all of them.

Once a minute, a page builder, another small job, copies the first {{saved_places}} of every list that changed. It puts them in a **cache**, a fast store that keeps answers ready. Page servers answer from there, and add each product's name, photo and price from the catalogue.

In front of them we put a CDN: servers close to the shoppers that keep a copy of each page. Ours keep a page for {{cdn_s}}. So most of the crowd never reaches our page servers.

A few cases need an answer:

- **A quiet category.** Its list didn't change, so its last copy stays. Copies are replaced, and never just run out.
- **A missing copy.** The cache restarted, say, and a crowd arrives. The first page server to notice builds the copy, and the others wait for that one. Otherwise they'd all ask the list server at once.
- **The page builder stops.** Shoppers keep seeing its last copies until a spare takes over.
- **Far down the list.** Few people go past the first {{saved_places}}. For them, the page server reads the live list.

A product's own page needs its place too: "2nd in Kettles". The page server asks each of Juno's lists, and keeps the answer for a minute.

Across the shop, about {{place_asks}} still have to ask. Even if every one of them asks Home, its server gets {{home_requests}} with the writes. That's still under half of what it takes. The other servers get about {{other_requests}} each.

The page builder reads the lists too. It spreads them over the minute, each at its own fixed moment. With {{categories}}, that's {{builder_pages}} across all the servers, a small part of what they can read out.

The cost is age. A page can be a minute old, so we add up the whole way from a sale to the page.

{{figure: freshness}}

In a slow case, {{fig:freshness}} comes to {{sale_to_page_s}}, inside the {{fresh_s}} we promised.

One thing got worse, though. The copy changes every minute, and people take longer than that to read a page.

## Step 12: Turn to page 2 without a repeat {#same-moment}

It's the Tuesday when Ilse's order left the count, at 15:01. To keep it short, say a page holds two kettles. You open Kettles and read page 1: Arc 41 and Juno 36. While you read, Tern sells 8 and goes from 35 to 43.

> Think first: You read page 1 for two minutes, and the list changes. How do you turn to page 2 without a repeat or a gap?

{{figure: paging@live}}

In {{fig:paging}}, page 2 of the newest list starts with Juno again. And Tern, now the best seller, is on neither page you saw. It jumped over the place where you were.

So we give each copy the minute it was made, and keep the last few. A copy of a list as it stood at one moment is a **snapshot**. The link to page 2 names the same minute as page 1, so both come from one snapshot.

{{figure: paging@one-moment}}

Now page 2 is Tern at 35, and Pip. It's a few minutes old, but it fits the page you just read. Asking for "the products after Juno at 36" would stop the repeat too. But Tern is above Juno now, so it would still be missed.

When a new snapshot comes, the old one stays for {{snapshot_keep_min}} more. After that, a link to it gets the newest one. A category's newest snapshot never expires, however quiet the category is.

The cost is a few copies of each busy category in place of one. And past the first {{saved_places}} we read the live list, so a product there can still show twice or be missed.

## The final design {#final}

Here's the whole system. The sales side gets one number right, the units a product sold this week. The shoppers' side shows where that number puts it.

{{figure: map}}

Three flows run through it. The first takes a sale of one Arc kettle on a normal day, from the till to the count.

{{figure: flow-sale}}

The order system waits only until the line is on the log. The counting can take its time.

{{figure: flow-rank}}

The relay and the page builder never wait for each other.

{{figure: flow-page}}

Most page loads end at the CDN.

Here's what each part stores. The first four sit in the sales databases, split by product.

{{figure: stores}}

## In the interview {#interview}

Spend your time on the two halves: keeping a count true, and turning it into a place. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: which days, how live, returns, category levels |
| 13 | Steps 1 to 5: one table, repeats, returns, a ready total, the hour that leaves |
| 9 | Steps 6 and 7: split by product, and hold sales on a log |
| 10 | Steps 8 to 10: the ordered list, every level, and lists that stay in step |
| 8 | Steps 11 and 12: the busy page, and page 2 |

Start with one table and one order, and break it with a repeat and a return before you talk about scale. Many jump to a sorted set, and never say how its numbers stay right.

Expect a push on one of these. Each is answered under Go deeper.

- One product sells thousands a second. What breaks?
- A list server dies. What do shoppers see?
- A product moves to another category. What happens to its rank?
- How would you notice a sale you were never sent?
- You find a bug in the counting. How do you get the right totals back?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one order from the till to the page, and added a part each time it got stuck.

1. Sent twice: one row for each order line, by its key.
2. Partly returned: the units kept now, with a version.
3. Too much to add up: a total for each product, moved by the difference.
4. A week old: a sweeper takes the hour out.
5. A sale day and a dead database: split by product, behind a log.
6. A place among millions: an ordered list for every category, at every level.
7. A worker that stops halfway: a row to send, saved with the count.
8. A crowd on one page: a copy a minute, named by its minute.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### One product sells thousands a second {#hot-product}

A new games console goes on sale, at {{console_rate}}. Every one of those sales locks the same product row. If a change holds the lock for {{row_ms}}, there's room for {{row_rate}}. The rest pile up in the console's part of the log, and so do the other products in that part.

The console lives in one database, so adding more doesn't help. We have to do less for each sale.

{{figure: console}}

The worker reads {{batch_lines}} at once. In one transaction it saves every line, keeping only the newest version of each. Then it adds up the differences, and changes the hour and the total once. That's {{console_saves}} in place of thousands.

Its database now saves about {{console_lines}}. Our limit of {{db_changes}} was for one transaction each. Hundreds of lines saved together cost far less, so it keeps up.

A worker does this whenever it falls behind, so nobody has to guess which product will be next.

### Losing a list server {#lose-a-list}

All the lists together take about {{list_bytes}}, so they'd fit on one machine. We run several to share the writes.

Each list server has a copy on another machine. Writes reach the copy a moment later, so when the server dies, the copy may lack the last few. The relay has had its yes for those, and wouldn't send them again.

{{figure: list-loss}}

This is why a sent row stays for {{resend_min}}. When a copy takes over, the relay sends those rows again, and the versions sort out what's new. Until then, a few products show the place they had a moment ago.

If a server and its copy are both lost, we build its lists again from the totals in the databases. At half speed that takes about {{rebuild_min}}. The page builder skips a list until it's whole, so the saved pages keep serving, and shoppers see ranks that have stopped moving. Places on product pages, and pages far down, are left out until the list is back.

### Moving a product, or a whole branch {#move-product}

The shop moves Juno out of Kettles and into Travel, another department. One transaction in Juno's database changes the lists on its row, raises its version, and writes the row to send.

{{figure: move}}

That row names the lists to set, and also the ones to clear. If another sale comes before it's sent, the new row keeps the names to clear. A list that clears Juno remembers the version, so an old total that arrives late can't put Juno back.

Moving all of Kitchen under another department changes the lists of every product in it. We do that slowly, after live sales. The new department's list fills over some minutes, and we keep serving its old saved page until it's complete.

### Ties, and the long tail {#ties}

In a big category, millions of products sold one unit this week. They all share a place: the number that sold more, plus one. The page still needs one fixed order, or products would swap around on each load. So tied products are ordered by their id.

Our design can give a product's place anywhere in a list. But a place in the millions tells a shopper little. Ask the interviewer whether product pages may leave it out, or say "in the top half" there.

### A sale we were never sent {#missed-sales}

An order system can save an order and stop before it sends the line. It needs what our count worker needed in step 10: a row to send, saved with the order.

Some won't have one, and bugs happen. So every night, we compare. Each order system gives its units for each product and each day sold, and we add up our lines the same way.

{{figure: nightly-check}}

Where the two differ, we ask for that product's lines again. The key and the version make that safe, however many come.

Times need a check too. The intake service refuses a line sold more than a few minutes in the future, and sends it back with the reason. If we counted it, it would stay in the total for more than a week.

### Counting again after a bug {#count-again}

A bug in the count worker makes some totals wrong. We fix the code, and then need the right totals.

The log keeps {{log_days}} of messages. That's enough. A line sold in the last 7 days can only have been sent, returned or cancelled since then. So every message about it is still in the log, and the two extra days are time to notice the bug.

The live counts carry on. The catalogue sends every product's categories again, to a second, empty set of databases. A second set of workers then reads the log into them from its oldest message.

On as many machines as the live ones, {{log_days}} of normal sales take about {{replay_h}}. The new set has its own sweeper. When it has caught up, we compare the two.

Then the new set's relays fill a fresh, empty set of lists, and we point the page servers and the page builder at those. The old lists would keep mistakes: a product whose true total is zero has nothing to send, so its wrong place would stay.

Older lines don't need keeping for the ranks. Once an hour has left the week, a late message about it changes no count.

### Other ways {#other-ways}

**Sort each category once an hour.** A batch job reads the week's lines and writes every ranking. It's simple and exact, and it's the right answer if an hour's delay is fine. Ours has {{fresh_s}}.

**Use a stream processor,** such as Flink. It can keep the hourly counts and the sliding week for us, in place of the count workers and the sweeper. Late returns and moved products still need the same rules.

**Estimate the counts.** Small summaries can stand in for exact counts when there are millions of events a second. We have thousands, and a return must take out exactly what the sale put in.
