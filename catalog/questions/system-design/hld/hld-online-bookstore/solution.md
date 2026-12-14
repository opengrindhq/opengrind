## The question {#question}

Build an online bookstore. Readers browse a catalog of a few hundred thousand titles, search by title or author, and buy copies. Most visitors only read pages.

Take me from a search to a placed order. Then show how pages reach many readers at once, how each page shows stock, and how the site stays quick as the catalog grows.

{{figure: question}}

Here's one problem to keep in mind. Lanterns of Wexmoor has one copy left. Mira and Tomas both click Buy in the same second, as {{fig:last-copy}} shows.

Each server reads the stock, sees one, writes an order and sets the stock to zero. Two orders, one book. Step 3 answers it.

{{figure: last-copy@two-clicks}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Do readers need an account to browse? | No. Anyone can browse and search. You sign in to buy. |
| How exact must the stock on a page be? | A few seconds old is fine. But we must never sell a copy we don't have. |
| What happens while someone is paying? | Paying can take a few minutes. Don't sell their copy to someone else meanwhile. |
| Who takes cards and ships books? | A payment provider takes cards. Our warehouse ships. We tell both. |
| What should search match? | Words from the title or the author's name, in any order. Small typos would be nice. |
| Are there busy days? | Sales, and big new releases. A sale day brings about {{sale_factor}} the usual traffic. |

So we build a page per book with its price and stock, and search by title or author words. Orders never sell a missing copy or charge a card twice, and every paid order reaches the warehouse.

It must also stay quick under load. A sale day brings {{sale_pages}}, most of them reads. A popular book's page shows within {{page_target}}, wherever the reader is. Stock on a page is a second or so old, and the catalog can grow {{growth}} with no change of design.

We're not building reviews, ratings or recommendations. No e-books, and no other sellers listing their own copies. There's one warehouse; more come back in Go deeper.

## The numbers that matter {#numbers}

A few numbers decide this design. Each comes back in the step it decides.

- The whole catalog is {{catalog_bytes}}. It fits on one machine, even grown {{growth}}, so we never split the catalog by book.
- A sale day sends {{sale_queries}} at the database, more than one database serves. So book pages come from a copy kept in memory.
- Even on a sale day, orders write only {{order_writes}}, far under one database's limit. So stock and orders stay together.
- A reader on another continent waits {{far_page_ms}} for a page from our one region. So pages are kept in cities near readers.
- A big release sends {{launch_orders}} at one book, more than one stock row takes. So that book's stock is split across rows.

## Step 1: Sell books from one database {#one-database}

Readers open book pages, search, and buy. Start with the least that does all three.

> Think first: What's the least we need for a reader to find a book and buy it?

Put web servers behind a load balancer, a box that hands each request to any free server. The servers keep nothing between requests, so any one can serve anyone. Behind them sits one relational database, such as PostgreSQL, with a table each for books, authors, stock and orders.

{{figure: tables}}

A book page is a few queries by the book's id: the book, its author, its stock. Search is a LIKE query, which looks for the typed letters inside a column. Buy changes two tables at once. Here's Mira buying Lanterns, with one copy left.

```sql
BEGIN;
SELECT copies FROM stock WHERE book_id = 'lanterns';   -- 1
INSERT INTO orders (id, reader_id, book_id, price)
  VALUES (8301, 'mira', 'lanterns', 14.00);
UPDATE stock SET copies = 0 WHERE book_id = 'lanterns';
COMMIT;
```

These statements run as one **transaction**: a group of database changes that all happen or none do. COMMIT is the moment they all become permanent. If the server dies before it, the database undoes the insert, so an order never exists without its copy taken.

Does the catalog fit? {{titles}} at about {{book_bytes}} each is {{catalog_bytes}}.

Even grown {{growth}}, it's {{grown_catalog_bytes}}, well inside one machine's {{machine_memory}} of memory. {{fig:catalog-size}} draws them to scale.

{{figure: catalog-size}}

So the catalog never needs splitting across databases. Splitting it buys nothing yet, and an order for two books could then cross machines. Counting stock on each web server fails too: each would keep its own count, and a restart loses it.

What this costs is load: every page view is several queries on the one database. And search only finds the exact letters typed, in the order typed.

## Step 2: Find a book by title or author {#find-by-words}

That second cost bites first. Mira types "penhale lanterns". The title and the author's name sit in different columns, and her words come in another order.

> Think first: How do we find "penhale lanterns" when one word is in the author column and one in the title?

LIKE looks for "penhale lanterns", in that order, inside one column. No column holds it, so it finds nothing, as {{fig:two-words}} shows. Later she types "wexmor", a letter short of Wexmoor. That finds nothing too.

{{figure: two-words@scan}}

We could run LIKE once per word, joined with OR. That finds books, but every search scans every book, and ranking is crude. A long title that happens to contain "lanterns" ranks no lower than Mira's book. And it still misses "wexmor".

So turn the search around. Instead of reading every book for the words, keep a list of books for every word. That's an **inverted index**: for each word, the list of books that contain it.

{{figure: two-words}}

A search looks up each word's list, and keeps the books on both. Lanterns of Wexmoor is on the list for "penhale" and on the list for "lanterns", so it comes first. Books on one list only come after.

| Option | Verdict |
|---|---|
| LIKE once for each word, joined with OR | Breaks: it scans every book, ranks crudely, and misses typos |
| The database's own full-text search, a word index kept inside it | Works at a cost: it fits our size, but it shares the database with orders, and its typo matching is weak |
| A search engine fed from the database | Our pick |

A search engine such as OpenSearch keeps the index. It also matches a word a letter off, so "wexmor" finds Wexmoor. A worker, a small program running in the background, copies every changed book into the engine every {{poll_s}}.

In exchange we keep a second copy of the catalog, and a new price reaches search up to {{poll_s}} late. Mira finds her book. One copy is left, and Tomas wants it too.

## Step 3: Sell the last copy only once {#last-copy}

Now the problem from the start: Mira and Tomas click Buy on that last copy in the same second.

> Think first: Both servers read one copy left, and both sell it. What has to change?

Each server runs step 1's transaction. Both read the stock and see one. Both write an order, and both set the stock to zero. {{fig:last-copy}} shows the two side by side.

{{figure: last-copy@race}}

The result depends on who reads before the other writes. That's a **race condition**, a bug where the result depends on which of two requests gets there first.

The transaction doesn't stop it. A database's isolation level sets what one transaction sees of another. At the usual default, read committed, a statement sees only committed changes. So each server reads one before the other has written.

Make the check and the change one statement. Lower the stock by one, only where it's still at least one.

```sql
UPDATE stock SET copies = copies - 1
WHERE book_id = 'lanterns' AND copies >= 1;
-- one row changed: write the order
-- no row changed: sold out
```

The update locks the row until its transaction commits, so the two run one after the other. Mira's goes first: it changes one row, and her order is written. Tomas's waits for her commit, then reads the row again. It finds zero and changes nothing, so his server shows "Sold out".

{{figure: last-copy}}

That re-read is what read committed does. At serializable, the strictest level, transactions act as if run one at a time. The database cancels one of the two, and its server retries.

| Option | Verdict |
|---|---|
| Check the stock in the web server first, then buy | Breaks: both checks pass before either buys |
| Check again just before writing | Breaks: it's still a read then a write, and the other can slip in between |
| Lock the row with a read, then update it | Works at a cost: correct, but two trips to the database while holding the lock |
| Lock the whole stock table | Works at a cost: one order at a time, for every book in the store |
| One conditional update | Our pick |

Two buyers of one book now wait on each other for a moment, and buyers of different books never do. But Buy takes the copy the instant it's clicked, and paying takes Mira minutes.

## Step 4: Hold a copy while the reader pays {#hold-copy}

Those minutes are the next problem. Mira clicks Buy, and the copy is taken. She spends three minutes on her card, then closes the tab. Nothing ever gives the copy back.

> Think first: Paying takes minutes, and some readers never finish. When should Mira's copy stop being for sale, and when should it come back?

{{fig:mira-checkout}} follows her copy for half an hour. Tomas comes back at 10:20, and sees "Sold out" for a book nobody paid for.

{{figure: mira-checkout@no-end}}

Taking the copy later doesn't help. If we take it only once she has paid, Tomas can buy it while she types. Then her card is charged for a book we don't have. Taking it when she adds it to her cart is worse, since carts sit for days.

So the copy is taken at checkout, and the taking must end on its own. That's a **reservation**: a copy set aside for one reader for a few minutes, and given back if they don't pay. We call it a hold.

The order row itself is the hold. Checkout writes it in state held: the order id, Mira, the book, the quantity, the price, and when the hold ends. For now an order is one book; several books come back under Go deeper.

```sql
BEGIN;
INSERT INTO orders (id, reader_id, book_id, quantity, price, state, hold_ends)
  VALUES (8301, 'mira', 'lanterns', 1, 14.00, 'held', now() + interval '10 minutes');
UPDATE stock SET copies = copies - 1
WHERE book_id = 'lanterns' AND copies >= 1;
-- no row changed: roll back, sold out
COMMIT;
```

The stock update comes last, so its row lock lasts only until the commit right after it. The end comes from the database's clock, `now()`. Web servers' clocks differ a little, so one clock decides.

A unique index, a rule that no two rows share a value, allows one open order per reader per book. If Mira opens checkout in a second tab, it finds the same order. She can't hold or pay for two by mistake.

A job runs every {{sweep_s}}. It finds held orders whose end has passed, and ends each one in its own transaction.

```sql
BEGIN;
UPDATE orders SET state = 'ended'
WHERE id = 8301 AND state = 'held' AND hold_ends < now();
-- only if one row changed: give the copy back
UPDATE stock SET copies = copies + 1 WHERE book_id = 'lanterns';
COMMIT;
```

The copy goes back only if the order was still held. If Mira paid a moment earlier, the first update changes nothing, and the job leaves the stock alone.

{{figure: mira-checkout}}

{{fig:order-states}} shows an order's states so far: held, then paid or ended. The next step adds a state for paying, which moves the order out of held. So the job never ends an order mid-payment, even past its hold's end.

{{figure: order-states@hold-copy}}

The price: a copy someone walked away from is off sale for up to {{hold_minutes}}, plus one run of the job. Tomas sees "Sold out" meanwhile, then the copy comes back.

## Step 5: Charge the card only once {#pay-once}

Mira does pay, and that brings its own trouble. She clicks Pay. The provider charges her card, but its answer is lost on the way back. Our server gives up, and Mira clicks Pay again.

> Think first: The charge went through but the answer was lost. How does a second click not charge Mira twice?

{{fig:pay-twice}} plays it out. To the provider, the second charge looks new, so it charges her again.

{{figure: pay-twice@again}}

Asking first, "was she charged?", doesn't help. The first charge may still be on its way. The provider says no, we charge again, and then the first one lands as well.

So make the repeat harmless. Every charge carries an **idempotency key**: a key sent with a request, so that sending it again changes nothing more. The provider remembers each key for a while, often a day, and we settle every attempt well inside that. A charge with a known key gets the first answer back, and no new charge.

The key must be the same on both clicks, so it comes from the order, not the click. Before charging, one update moves the order from held to paying, and stores an attempt number.

```sql
UPDATE orders SET state = 'paying', attempt = attempt + 1
WHERE id = 8301 AND state = 'held' AND hold_ends > now();
```

The key is the order id with that attempt number, stored before the charge goes out. A second click finds the order already paying, so it resends with the stored key. A new key per click would fail: the provider would see two charges, and take both. A new card after a decline is a new attempt, though, with a new key.

{{figure: pay-twice}}

The server waits up to {{pay_timeout_s}} for an answer. If none comes, the order stays paying, and Mira sees "Confirming your payment". The provider calls us back when the charge settles, and a job asks it by key until it knows.

- Yes: one update sets the order paid, only where it's still paying with attempt one. The waiting request, the callback and the job may all hear yes, but only the first changes a row.
- No: the same kind of update moves it back to held, and she can try another card while the hold lasts. If the hold has ended, the order ends and the copy goes back.
- The provider has never heard of the key: our server died before sending it. We pick a provider that can refuse a key before it arrives, and the job asks it to. Then it ends the order and gives the copy back.

Without that kind of provider, the order stays paying until a late request can no longer arrive. Any charge that still lands is refunded.

{{figure: order-states}}

The job from step 4 only ends held orders, so it skips paying ones. A payment can outlast the hold, and the copy stays Mira's while it does. Never retrying isn't an answer either: a lost answer would leave Mira not knowing whether she paid.

So an order can sit in paying for a while. Once it's paid, though, the warehouse and Mira's inbox must hear about it, even if a server dies.

## Step 6: Tell the warehouse about every paid order {#tell-warehouse}

Here's how that goes wrong. The server marks Mira's order paid, then crashes before it sends the order to the warehouse. She is charged, and her book never ships.

> Think first: The order is committed, and the server dies before telling the warehouse. How do we make sure it still ships?

{{figure: order-crash@lost}}

The commit and the message are two writes to two places, and a crash can fall between them. Swapping their order doesn't help, and nobody is left to retry.

| Option | Verdict |
|---|---|
| Send to the warehouse, then commit | Breaks: if the commit fails, an unpaid order ships |
| Commit, then send | Breaks: a crash between them loses the order |
| Retry the send until it works | Breaks: the server that would retry is the one that died |
| Write the message in the same transaction, send it after | Our pick |

So write the message into the database itself. In the transaction that marks the order paid, insert a row into an outbox table: Mira's order is paid. That's a **transactional outbox**: a table the message is written to in the same transaction as the change, and sent from after.

A crash before the commit loses both writes, and a crash after it loses neither. The outbox row is written only if the paid update changed a row, so a second "yes" adds nothing.

A relay, a small program of its own, reads new outbox rows in order and puts each one on a log, such as Kafka. A log is a list of messages that only grows. Each service that reads it keeps its own place, and works through it at its own pace.

Each message, an event, is tagged with the book's id, so one book's events stay in order. The warehouse, the email sender and the search worker each read the log.

{{figure: order-crash}}

Every change others need to hear about writes an outbox row too: a hold, a copy given back, a book's new price. A declined or ended order writes one as well, so the email sender can tell Mira either way. The search worker stops polling the database, and reads book changes from the log instead.

The relay marks a row sent once the log has it. If it dies before marking, it sends the row again.

So each event carries its outbox row's id, and each service skips an id it has seen. The warehouse also skips an order it has already shipped. If the log is down, rows wait in the outbox until it's back.

Having the warehouse poll our order table also works, but every new service would need its own poll.

The warehouse now hears a second or so later, and every service must handle an event arriving twice. The flow is right for one reader. Now the crowd.

## Step 7: Serve book pages on a sale day {#cache-books}

A usual peak, the busiest hour of a normal day, sends {{peak_queries}}. One database serves that.

A sale day is another matter. It brings {{sale_pages}}, and each page makes {{queries_per_page}}. That's {{sale_queries}}, against {{db_reads}} for one database.

> Think first: A sale day sends {{sale_queries}} at a database that serves {{db_reads}}. Most are the same books' pages. What do we do?

{{fig:sale-load}} draws them to scale.

{{figure: sale-load@sale}}

| Option | Verdict |
|---|---|
| A bigger database | Works at a cost: a big machine might serve it, but every sale is a bet on one machine's ceiling |
| Copies of the database for reading | Works at a cost: {{replicas_needed}}, each a little behind, each still running every query of every page |
| A cache in front of the database | Our pick |

A book rarely changes, and a sale day's views go to the same books again and again. So keep each book's page data in a cache: a fast store in memory, such as Redis. Each entry is keyed by the book's id, and holds the book and its stock count.

A page view reads the cache first. On a miss, when the entry isn't there, the server reads the database, builds the entry and stores it. That's **cache-aside**: the server looks in the cache first, and fills it from the database on a miss.

{{figure: book-read}}

With {{hit_rate}} of views found in the cache, misses send {{miss_queries}} to the database, well under {{db_reads}}.

The catalog is small enough that one cache node, one machine of the cache, holds all of it. A node takes {{cache_ops}}, so one node covers the day, with a standby, a second node ready to take over.

{{figure: sale-load}}

Next, keep the entries fresh. Every change to a book or its stock already writes an outbox row, so it reaches the log.

A cache worker reads the log. For each change, it reads the book's current values from the database, and rewrites the entry. It never adds or subtracts, so a repeated event does no harm.

Order matters, though. Say a reader misses on Lanterns, and reads the old price. Staff change the price, and the worker writes the new entry. Then the slow reader puts the old entry back.

So each entry carries a version. The book row and the stock row each keep a counter that every change raises. The entry holds both, so its version is their sum, which rises whenever either changes.

A small script, a few lines the cache runs as one step, writes an entry only if its version is higher than the one there. So an old entry can't overwrite a newer one. If the newer one was already evicted, the old one can land, and expiry clears it. Deleting the entry on a change instead would still race with that slow reader.

Entries expire after {{book_ttl}}, in case a change is missed. Search results are cached too, by their words, for {{search_ttl}}. The search engine also gets replicas, copies of it that share the searches.

Writes stay on the database: on a sale day, orders write {{order_writes}}, far under the {{db_writes}} it takes.

A change now reaches the cache a second or so late. Pages are fast for readers near our servers. Readers far away still wait.

## Step 8: Bring pages close to every reader {#near-readers}

How long do they wait? Our servers sit in one region, one area of the world with its own data centers. Each round trip, a message out and its answer back, takes {{far_rtt}} from another continent.

A new connection needs {{round_trips}} before the page shows: to find our address, to connect, to set up encryption, and to fetch the page. That's {{far_page_ms}}, against {{page_target}}. Even if the address lookup is answered nearby, the far trips left still miss the target.

> Think first: Our servers are in one region. How does a reader on another continent get a page within {{page_target}}?

Faster servers won't help: the wait is the distance. A full store in every region works, at a cost: stock and orders must then agree across regions. Pages alone are enough.

Use a **CDN**: servers in many cities that keep copies of pages and answer readers from nearby. We call those cities the edge. A book page is the same for every reader, so the nearest city keeps a copy for up to {{cdn_ttl}}, and a far reader gets it in {{edge_page_ms}}.

Anything personal, like the cart, comes in its own small call. Popular searches are kept at the edge too, briefly.

{{figure: round-trips}}

A rarely viewed page isn't in that city yet. The reader's {{round_trips}} go to the city, and the city fetches the page from us.

The city keeps a connection to our region open, so that fetch is one far round trip. The total is {{miss_page_ms}}, still inside the target. {{fig:round-trips}} draws all three waits.

When a book changes, its page at the edge must go. The cache worker from step 7 rewrites the cache entry first, then tells the CDN to drop the page. If the drop came first, the city could refetch the old entry, and keep it for another {{cdn_ttl}}.

The catch: a page at the edge is as old as its copy, and so is its stock. Lanterns' page in one city still says "Only one left" after Tomas bought it.

## Step 9: Show stock on a cached page {#stock-band}

That stale stock is the next fix. Until the city's page expires, every reader near it is offered a copy we no longer have.

> Think first: The page is copied to the edge for minutes. Stock changes with every sale. How does the page show stock?

{{figure: stale-page@stale}}

Dropping the page at the edge on every sale would work, but a busy book would be dropped every few seconds, so the edge keeps missing. Reading the stock row for every view is worse: {{sale_pages}} would land on a database that serves {{db_reads}}.

So split the page in two. The page itself, the same for everyone, still comes from the edge. The stock comes on its own: the browser asks our servers, and the CDN forwards that call without keeping a copy.

Our servers answer from a small stock entry in the cache, one per book, with the stock row's version. The cache worker rewrites it on every hold, ended hold and returned copy. The book's entry now keeps only the book.

{{figure: stale-page}}

The stock entry expires after {{stock_ttl}}, in case a change is missed, and a miss reads the stock row. A quiet book's entry often expires between views, so its view costs one read by key. Popular books' entries stay warm.

The page shows a band, not a count: In stock, Only a few left below {{few_left}}, or Sold out. A band changes far less often than a count, and a second-old "Only a few left" is usually still true. A search page asks for all its books' bands in one call.

{{figure: page-parts}}

That's **eventual consistency**: copies may be a little behind, and catch up soon after a change. The band is usually a second old, and at most {{stock_ttl}} if a change is missed.

That's fine, because the band never decides a sale. Stock can change between seeing the page and clicking Buy anyway. So Mira can see "Only a few left" and find it sold out at checkout. Step 3's update decides, she sees "Sorry, it just sold out", and nothing is charged.

The page is no longer the busy part. A crowd buying one book at once is.

## Step 10: Sell a new release to a crowd {#launch-day}

At nine, The Glass Orchard goes on sale, and {{launch_orders}} arrive for that one book. Every hold locks the same stock row until its transaction commits. So one row takes about {{row_rate}}, even with the stock update last.

> Think first: {{launch_orders}} want The Glass Orchard at nine. Each one locks the same row. What breaks first, and what do we do?

First check the pages. The book gets {{launch_page_views}}. The page comes from the edge, and its band from one cache entry. One cache node takes {{cache_ops}}, so even this book's band fits on one node.

The stock row is the problem. {{fig:launch-load}} draws the launch against one row.

A row that more requests want to change than its lock lets through is a **hot row**. A faster database won't help, since the limit is one row's lock, not the machine.

{{figure: launch-load}}

So split the book's stock across rows. We run each row at half its limit, which leaves room for bursts and for holds moved off empty rows. Twice {{launch_orders}}, at {{row_rate}} a row, needs {{launch_buckets}}.

The launch has {{launch_copies}}, so each row starts with {{copies_per_row}}.

A hold picks a row at random, and runs step 3's conditional update on it. If that row is empty, it tries another, and each try is its own conditional update.

{{figure: orchard-stock}}

The order stores which row it took from, and a copy given back goes to that row. The band adds the rows up, and the stock entry's version is the sum of theirs. Once the entry reads zero, a hold checks it first and says "Sold out", without probing every empty row.

Every one of those holds is an event for the same book. So the cache worker takes events in batches, and reads each book once per batch, not once per hold.

The writes fit too. Each order makes {{writes_per_order}} from hold to paid, counting the relay's marks, so the launch writes {{launch_writes}}, under {{db_writes}}.

| Option | Verdict |
|---|---|
| A faster database | Breaks: the limit is one row's lock |
| Count the copies in the cache, and write orders later | Works at a cost: the count and the orders live in two places, and a cache that fails over can lose the last sales and sell them again |
| One row per copy, each hold passing over rows another has locked | Works at a cost: a row per copy, and a database that can pass over locked rows, as PostgreSQL can |
| Split the stock into a few rows | Our pick |

A queue that takes orders one at a time would also hold. But readers would wait without knowing whether they got a copy.

What's left: the last few copies may take a few tries to find, and the rows only mean something added up. That's the final design.

## The final design {#final}

Here's the whole store.

{{figure: map}}

Two flows run through it. The first is Mira's order, from her search to the warehouse.

{{figure: flow-buy}}

1. Mira types "penhale lanterns". The search engine returns Lanterns of Wexmoor first, and the page asks for each book's stock band.
2. Her browser gets the book page from the nearest CDN city, and its band, "Only a few left", from our servers.
3. She clicks Checkout. One transaction writes her order in state held, ending by the database's clock, takes a copy only if one is there, and writes an outbox row.
4. She clicks Pay. The order moves to paying with attempt one, and the server sends the charge with the order id and attempt as its idempotency key.
5. The provider says yes. One transaction marks the order paid, since it's still paying, and writes an outbox row.
6. The relay puts the outbox rows on the log. The hold's row rewrites the book's stock entry in the cache, and the paid row reaches the warehouse and the email sender.

The second is a change: staff lower Lanterns' price.

{{figure: flow-price}}

1. Staff change Lanterns' price. One transaction updates the book, raises its version and writes an outbox row.
2. The relay puts the change on the log.
3. The cache worker reads the book's current values from the database.
4. It rewrites the book's entry, which the cache keeps only if its version is newer.
5. Then it tells the CDN to drop the page.
6. The search worker updates the search engine.
7. A reader whose cart shows the old price sees the new one at checkout, which reads the price from the database.

Here's what each part keeps.

{{figure: stores}}

The database decides every sale. Everything else is a copy that serves readers, and every copy is fed from the same outbox and log.

## In the interview {#interview}

Spend your time where the interviewer will push: the last copy, the hold, the double charge, and stock on a cached page. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: browsing without an account, how fresh stock must be, who takes cards |
| 5 | Steps 1 and 2: one database, and search |
| 15 | Steps 3 to 6: the last copy, the hold, one charge, the warehouse |
| 15 | Steps 7 to 9: the cache, the CDN, stock on a cached page |
| 5 | Step 10: a launch |

Don't open with arithmetic. Say the catalog fits on one machine, then do each sum where it decides something. Here that's a sale day's reads, the far reader's wait, and a launch against one row.

Expect a push on one of these. Each is answered under Go deeper.

- The database fails on a sale day. What's lost, and what do readers see?
- A busy cache entry expires. What happens to the database?
- The payment provider is down. What does checkout do?
- A reader buys three books at once. What changes?
- The launch crowd is bigger than the rows can take. Now what?
- Orders outgrow one database. How do you split them?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one database, and let each requirement and each number change it. Each fix lives somewhere on the final map.

1. One database, with one transaction per order.
2. Words in any order, and typos: a search engine with a list of books per word.
3. Two buyers, one copy: one conditional update.
4. Readers who walk away: a hold that ends by the database's clock.
5. A lost answer: one key per payment attempt.
6. A crash after the commit: an outbox row in the same transaction, sent through a log.
7. A sale day: a cache kept fresh from the log, with versions.
8. Far readers: copies of pages in cities near them.
9. Stock on a cached page: a band fetched on its own.
10. A launch: the stock split across rows.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### The database fails on a sale day {#failover}

One database decides every sale, so it needs a standby: a second database that copies every write. What matters is when it copies.

With **synchronous replication**, the main database waits for a standby to confirm each write before the commit returns. So every hold and every paid order a reader was told about is on the standby too. When the main fails, the standby takes over, and nothing confirmed is lost.

{{figure: failover}}

A copy that lags, updated after the commit, would lose the last second of writes on failover. Here that means held copies sold again, and paid orders the warehouse never hears of, since their outbox rows are lost too. So only a synchronous standby takes over. Copies that lag are fine for reading pages, never for orders.

A single standby that dies would stall every commit. So keep two, and wait for either one. Before promoting a standby, cut the old main off, so it can't come back and take writes of its own.

Waiting adds a round trip inside one region to each commit, a millisecond or two. That wait sits inside every row lock, so {{row_rate}} already counts it.

The switch takes seconds, and checkout pauses meanwhile. Pages and search still work from the edge, the cache and the engine. Mira sees "Checkout is busy, try again in a moment". Her own order page reads from the main database, so a placed order never seems to vanish.

### A busy cache entry expires {#stampede}

The Glass Orchard's entry expires during the launch. Every server misses at the same moment, and all of them read the database for the same book. That's a **cache stampede**: many requests missing one entry at once, and all rebuilding it from the database.

{{figure: stampede}}

So let one server rebuild. The first server to miss takes a short lock in the cache, a key that only one server can set. It reads the database and writes the entry. The others get the old entry, kept a little past its end for this, or wait a moment and read again.

A whole cache node can die too. Then every view misses, and {{sale_queries}} head for a database that serves {{db_reads}}. So each node has a replica that takes over in seconds. Refills from the database are capped, so a cold cache warms up over a minute instead of flattening the database.

### The payment provider is slow or down {#provider-down}

Checkout waits up to {{pay_timeout_s}} for the provider, well inside a hold. If the provider stops answering, every checkout waits that long, and they pile up.

So a **circuit breaker** sits in front of the provider: a switch that stops calling a failing service for a while, then tries one call. It opens when half the charges in the last minute have failed or timed out.

While it's open, Pay answers at once: "Payments are slow. Your copy is held, so try again in a minute." After half a minute, one test charge goes through, and if it works, the breaker closes.

Holds wait out the outage. A held copy stays Mira's until its end, and a paying order stays paying until the job hears from the provider. Nothing is charged twice, since every retry carries its key.

Card numbers never touch our servers either. The browser hands them straight to the provider, and we keep only a token, a stand-in the provider gives us for that card.

### Where the cart lives {#cart}

A guest's cart lives in the browser, as a list of book ids. When a reader signs in, the browser sends the list to a carts table keyed by the reader, so it follows them to their phone.

The cart holds no copies, because carts sit for days. Prices in the cart are only shown. Checkout reads the price and the stock from the database, and the hold starts there.

A cart with three books becomes one order with a line per book. Checkout runs the conditional update for each line, all in one transaction.

It takes the rows in book id order, so two orders can't deadlock, each waiting for a row the other holds. If one line fails, none is held. One charge covers the order, and a line holds at most a few copies.

### Better search {#better-search}

The engine forgives typos by matching words a letter or two off. Short words get no slack, so "the" never matches "she".

Ranking can mix how well the words match with how well each book sells. A worker counts paid orders per book each day from the log, and writes the count into the engine.

Suggestions as you type use a second index of the starts of titles and names. Filters by genre or price are fields in the engine, beside the words.

### A launch bigger than the rows {#waiting-room}

Split, The Glass Orchard's rows take {{split_rate}}. If the crowd sends more, holds queue on the rows' locks, and checkout slows for everyone.

So put a **waiting room** in front of that book's checkout: a queue that lets readers in at a pace the stock rows take. Each reader gets a place in line, and a page that says how long. When their turn comes, they get a short-lived pass to check out.

{{figure: waiting-room}}

A limit per reader, such as two copies, stops one buyer taking a box. The waiting room is also where bots slow down: one place in line per signed-in reader, and a check before joining.

### Stock in more than one warehouse {#warehouses}

With two warehouses, each book has stock rows in each. Checkout picks the nearest to Mira that has a copy. The order stores the warehouse and the row, and the paid order goes to that warehouse.

The band adds up every warehouse's rows, so a reader sees "In stock" if any has a copy. Delivery dates differ, so the page asks for a date once the reader gives an address.

### Orders outgrow one database {#orders-grow}

Orders grow forever, while the catalog stays small. First, move old orders out. A year after delivery, an order moves to cheap storage, and the main table keeps the open and recent ones.

If even that outgrows one machine, split the orders by book, and keep each book's stock rows with its orders. Each slice is a shard, and one machine holds it. A one-book hold's transaction still touches one machine; a multi-book order spans shards and needs more care.

A reader's list of their own orders now spans many shards. So a worker builds it from the log. Every paid order adds a line to that reader's list, in a table split by reader.
