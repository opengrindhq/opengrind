## The question {#question}

Thousands of merchants run their online stores on one platform. Each store has its own products, domain, look and checkout. One store's crowd, or one bad piece of code, must never slow another store or show its data. Design the platform.

{{figure: question}}

We'll follow two stores. Pia sells candles in Wick, a few orders a day. Rally is a sneaker brand with a huge crowd, and its new shoe goes on sale at noon.

Keep this moment in mind. Rally's crowd arrives, and Noor is paying for three candles at Wick. What must be true so that she notices nothing? Step 5 answers most of it.

## What we're building {#scope}

Ask these before you design.

| You ask | They say |
|---|---|
| How big are the stores? | Most are tiny. A handful are big brands whose sales draw a crowd in one minute. |
| Do merchants tell us before a big sale? | The big brands usually do. Sometimes a small store goes viral with no warning. |
| What do outside apps need to do? | Read a store's products or orders. Some change the price at checkout, such as a discount. |
| Who moves the money? | A payment provider does. We call it, and keep the order. |
| How do we charge merchants? | A fee of 2% on each sale, invoiced monthly. Months end at midnight UTC. If a sale is refunded, its fee is too. |

So we're building four things:

- Each merchant gets a store with its own domain, look, products and checkout. No store sees another's data.
- Orders never sell the same item twice, and never charge a shopper twice.
- Merchants can add apps made by others, including ones that change the price at checkout.
- Each merchant is billed for every sale once.

We're not building the movement of money itself, fraud checks, the page editor, shipping, or a search across all stores.

## The numbers that matter {#numbers}

There are {{stores}}. Three numbers decide the design. They're assumptions, so say them aloud.

- **{{peak_views}}** reach the store pages on the busiest evening. That's fifty times what one database answers, so most views must never reach it (step 3).
- **{{pages_left}}** are left when saved copies of pages have answered the rest. That's still more than one database takes, so the stores must be split up (step 4).
- **{{drop_rate}}** come from Rally's crowd alone, at noon. That's more than the machines it shares can serve (step 5).

{{all-numbers}}

## Step 1: Put every store in one app {#one-app}

Pia wants a store at her own domain, and so do thousands of others.

> Think first: Thousands of merchants want a store, and most sell a few things a day. What's the cheapest way to host them all?

| Option | Verdict |
|---|---|
| A server and a database for each store | Works at a cost: nothing is shared, but we run a database for every store, and most sit idle all day |
| One app and one database, with a store id on every row | Our pick: an idle store costs a few rows |

So run one app and one database for everyone. Each store is a **tenant**, one customer of a system that many customers share.

How does the app know which store a request is for? The domain says. Pia's shoppers type wick.example, and one table maps each domain to a store. Every other table, such as products and orders, has a store id on each row.

{{figure: store-rows@one-app}}

Each store counts its own orders, so both have a number 17. Pia's page of recent orders takes one query, a request to the database for rows.

```sql
SELECT number, shopper, total FROM orders
WHERE store = 'wick'
ORDER BY number DESC LIMIT 20;
```

A new store is a few new rows, and one release updates every store.

The cost is that everything is shared now. A mistake, a slow query or a crash can reach every store. And only the WHERE line keeps Wick's orders apart from Rally's.

## Step 2: Never show one store another's rows {#no-leak}

An engineer adds an export of recent orders and forgets the store filter. Pia presses Export, and gets the names and addresses of Rally's customers.

> Think first: One forgotten filter showed Pia the customers of another store. How do we make that mistake harmless?

Reviewing every query won't do, because it takes one miss. Let the database add the filter itself, to every query. That's **row-level security**, a rule inside the database for each table.

One small piece of code handles the start of every request. It opens a transaction, a group of statements that happen together or not at all. Then it works out the store and tells the database.

```sql
-- once, for each table
ALTER TABLE orders ENABLE ROW LEVEL SECURITY;
CREATE POLICY own_store ON orders
  USING (store = current_setting('app.store', true));

-- at the start of each request's transaction
SELECT set_config('app.store', 'wick', true);
```

The setting ends with the transaction. Requests share a few open connections to the database, so the next one on this connection may be for another store.

{{figure: store-rows@no-leak}}

Now the export that forgot its filter gets only Wick's rows, the lit ones here. A request that never named a store gets no rows at all. So a forgotten filter shows no other store's rows.

Who says which store it is? For a shopper, the domain does. For a merchant, it must be a store that the signed-in person belongs to, never just an id typed in the address.

The rule has limits.

- If that one piece of code names the wrong store, the wrong rows come back. Keep it small, and test it hard.
- Some database logins skip the rule, such as the one that owns the tables. The app must not log in as one of those.
- It guards the database only. Anything we keep elsewhere, such as a saved page, must carry the store's name too.

The data is apart now. The machines aren't.

## Step 3: Serve store pages without the database {#pages}

On the busiest evening, the store pages get {{peak_views}}. One database answers about {{db_pages}}.

> Think first: What do most of those page views have in common?

Nearly every view of a product page gets the same page. So build it once, from Pia's design and her products, and keep the copy.

Copies live on a **content delivery network**, or CDN: servers in many places that keep copies of pages near the people who read them. The first shopper causes a trip to our app, and the rest get the copy. All stores share those servers, so each copy's name matters.

{{figure: page-copies}}

Wick and Rally both have a page at /products/new. Kept by path alone, Ada at Rally would see Pia's candle. So a copy's name holds the domain as well as the path.

Carts and checkouts are never copied, because each belongs to one shopper.

The cost is that a page can show an old price or a sold-out item. A copy lives for {{copy_life}}, and a few seconds more while a new one is built. So checkout never trusts it. It reads the real price and stock from the database, and shows the total before Noor pays.

We assume the copies answer {{copy_share}} of all views. The one view in twenty that's left still comes to {{pages_left}}. Every order has to be written too, and all of it lands on one database.

## Step 4: Split the stores into groups {#pods}

{{pages_left}} is more than twice what one database takes. And if that one database stops, every store stops with it.

> Think first: One database can't answer what's left, so the data must be split. What do we split it by?

{{figure: split-ways}}

{{fig:split-ways}} shows one database down. Split by order number, every store loses some orders. Split by store, only the stores on that database stop.

So split by store. We make {{pods}}. A **pod** is a full copy of the system, with its own app servers and its own database, for some of the stores. Each gets about {{stores_per_pod}}.

A store lives whole in one pod. So an order and its stock are in the same database, and one transaction can change both.

How do we choose the pod?

| Option | Verdict |
|---|---|
| Work it out from the store's id, with a hash: a fixed sum that turns any id into a pod's number | Works at a cost: nothing to look up, but we can't choose where one big store lives |
| Look it up in a table | Our pick: one more part to run, and any store can be placed or moved by itself |

That table is the directory. A router in front of the pods reads the domain, looks up the store's pod in it, and sends the request there.

Why so many pods, when {{load_dbs}} would carry the load? With three, a failure stops one store in three. With {{pods}}, it stops one in twenty.

This costs us three things.

- Every pod has idle room of its own.
- A question about all stores now has to ask every pod.
- Every request needs the directory. So each router keeps a copy. If the directory stops, stores stay open, and only new stores and moves wait.

Wick is now safe from trouble in other pods. But Rally is in Pod 7 too.

## Step 5: Stop one store taking every server {#noisy}

At noon, Rally's crowd sends {{drop_rate}} that no copy can answer: carts, checkouts, and stock for the new shoe.

> Think first: At noon Rally wants more than the whole pod has, and Noor is paying at Wick. What protects her?

An app server handles many requests at once, each in a slot called a worker. A request holds its worker until it's answered, for about {{request_ms}}. So {{drop_rate}} keep {{drop_workers}} busy all the time.

{{figure: noon-load}}

Pod 7 has {{pod_workers}} for all its stores. Rally's requests take every one, and Noor's checkout waits behind the crowd. Rally is a **noisy neighbor**: one customer whose load slows the others on the same machines.

| Option | Verdict |
|---|---|
| Add servers when the pod gets busy | Works at a cost: the crowd comes in seconds, and servers take minutes to start |
| Limit each store's requests a second | Works at a cost: if the database slows down, the same number of requests holds far more workers |
| Limit how many workers a store holds at once | Our pick: a slow request counts for as long as it lasts |

Each server has {{server_workers}}, and we let one store hold at most {{cap_workers}} there. Each server counts only the workers on that server, so it never has to ask another machine before it answers. The router spreads each store's requests evenly over the servers.

{{figure: worker-slots}}

When Rally is at its cap, its next request is turned away before it takes a worker. That shopper sees a page that says the store is busy. The page tries again by itself, after a random wait that grows each time. Without that, thousands of refused pages would come back at once.

The limit of {{cap_workers}} is a choice. On the busiest evening, all of Pod 7's stores together leave {{free_workers}} free, and a store at its cap holds a tenth of the pod. So {{loud_stores}} can be that loud at once, and Noor still gets a worker.

A seventh would fill the pod, and the cap no longer protects her. So we keep the big brands we know in different pods. The other cost is that Rally's shoppers are turned away while some workers stand idle.

This is right for Wick. But Rally told us about the sale a week ago, and its day is ruined.

## Step 6: Move a big store while it stays open {#move}

Under the cap, Rally gets about {{cap_rate}} answered. Its crowd sends {{drop_rate}}. Most of its buyers would see the busy page.

> Think first: Rally's sale needs more than Pod 7 has to give. How do we give it more, without closing the store or hurting Wick?

| Option | Verdict |
|---|---|
| Add servers to Pod 7 before noon, and raise Rally's cap | Works at a cost: it fits, but Wick then shares one nearly full database with the crowd |
| Close the store, copy it, open it | Works at a cost: simple and safe, but the store is shut for the whole copy, which can take hours |
| Copy Rally to its own pod while it's open, then switch | Our pick: shoppers wait a few seconds, once |

The first option is tempting. With {{big_servers}}, Pod 7 has workers for everyone. Its database would get {{big_rate}}, and it answers {{db_pages}}.

But the raised cap no longer protects Wick. If the crowd is half as big again, the database is full, and Noor waits.

So Rally gets a pod of its own, built for its crowd: at least {{rally_servers}}, and a few spare. Its one database can answer {{drop_rate}}, since nothing else asks it. Rally needs no cap there, and Wick is out of it.

{{figure: moving}}

The **cutover** is the short moment when the old copy stops taking writes, which are changes to its rows, and the new one starts. It's messages 3 to 6 above. For those few seconds, a checkout at Rally waits and tries again.

One rule keeps it safe: the directory alone decides where Rally lives. A router with an old copy still reaches Pod 7, which answers "moved", so the router looks again.

Suppose the move job dies just after it told Pod 7 to stop. Pod 7 can't simply open again, because the directory may be about to change. Then both pods would sell the same shoes.

So a new job first writes "cancelled" on Rally's move in the directory. The switch works only on a move that isn't cancelled, so it can't happen after that. Only then does Pod 7 take writes again. If the directory already names the new pod, the move is done.

The first job may only have been slow. So each move has a number, and Pod 7 ignores any message from a cancelled one.

The cost is a pod that sits mostly idle between sales, which Rally's plan has to pay for. Copying takes hours, so this helps with a sale we know about. A surprise one gets the cap.

Stores no longer slow each other down. But merchants also install code that other people wrote.

## Step 7: Let an app in, but only so far {#app-access}

Pia installs Threefold, a discount app made by an outside developer, and it asks for her password. With that, the app could read every customer, and change where Wick's money goes.

> Think first: Pia wants Threefold to read her products and set discounts, and nothing else. What do we give the app?

Never the password. She couldn't shut the app out later without changing her own login. One key for the app in every store is no better, because one leak opens them all.

Pia approves a short list of what Threefold may do: read products, and write discounts. Each line is a **scope**.

We give Threefold a token, a secret string it sends with each call to our API. The token names one store and its scopes. OAuth is the usual standard for this: a person approves an app, and never shares a password.

{{figure: token-doors}}

The token starts with the store's name, so the router can find the pod. Our API takes the store from the token too, and tells the database, as in step 2. So the database's own rule covers apps as well. The API then checks the call against the scopes.

We also limit how many calls one app may make for one store. An app stuck in a loop then slows only itself. When Pia removes the app, its token stops working.

The cost is that we control what an app reads, not what it does with it. It may keep a copy after it's removed. So an app that asks for customer data is reviewed first.

But Threefold's discount has to be worked out in the middle of a checkout.

## Step 8: Run an app's code inside checkout {#sandbox}

Noor's cart has three candles, and Threefold decides that the third is free. One version of Threefold has a loop that never ends.

> Think first: Threefold's discount has to be worked out before Noor pays, by code we didn't write. Where does that code run?

| Option | Verdict |
|---|---|
| Call the developer's server during checkout | Works at a cost: every checkout waits for it, in every store that uses the app |
| Load the code into our own server | Breaks: the loop holds our worker forever, and the code can read other stores' data in memory |
| Run it in a closed box, with a time limit | Our pick: a loop costs a discount, not a checkout |

The developer uploads a small program, and we run it in a **sandbox**: a closed place where code runs with no way out and strict limits. It has no network, no files, and no view of any other memory. WebAssembly, a format for small programs that run in such a box, is one way to build it.

The program gets a copy of the cart, and returns a list of discounts. It has {{app_budget_ms}} and a small, fixed amount of memory, and then it's stopped.

{{figure: sealed-box}}

What comes back is only a suggestion. Our checkout works out the total itself, and checks that no discount is bigger than the item's price. Three candles at $20, one free, make $40.

The broken version runs out of time. Checkout goes on without it, Noor sees $60 before she pays, and Pia is told.

The cost falls on developers. Their code can't ask another server for anything, such as a shopper's loyalty points, so the app has to send us those earlier.

And our check stops an impossible discount, not a foolish one. So Pia sets the most an app may take off an order.

The price is settled. Now the stock and the money have to be right.

## Step 9: Sell the last pair once {#last-pair}

It's noon at Rally, now in its own pod. One pair is left in size 42. Ines and Jun press buy at the same moment, and both are told yes.

> Think first: One pair is left, and two shoppers press buy at the same moment. How do we make sure one of them is told no?

{{figure: both-yes}}

Both read 1 before either saved. Reading again before saving only makes the gap shorter.

So make the check and the change one step. That's a **conditional update**: one statement that checks a row and changes it, with nothing able to come in between.

```sql
BEGIN;
UPDATE stock SET pairs = pairs - 1
WHERE store = 'rally' AND item = 'shoe-42' AND pairs >= 1;
-- no row changed? stop here: sold out

INSERT INTO orders (store, number, shopper, state, held_until)
VALUES ('rally', 5012, 'ines', 'held', now() + interval '10 minutes');
COMMIT;
```

{{figure: one-pair}}

The database lets one change touch a row at a time. Ines's goes first and takes the pair. Jun's finds none left and changes nothing, so he's told it's sold out.

The second statement saves a hold: the pair is kept for Ines for {{hold_min}} while she pays. Both statements are one transaction, so a crash can't take the pair and forget who has it.

If she never pays, a job ends the hold. It changes her order from "held" to "ended", only if it still says "held". In the same transaction, it puts the pair back.

Taking the pair after the payment is no good. Both would pay, and one would get a refund for shoes that never existed.

The cost is a queue at one row, since everyone who wants size 42 changes it. Only Rally's shoppers wait there. And a pair held by someone who walks away is off sale until the hold ends.

The item is held, but the money hasn't moved yet.

## Step 10: Charge a shopper once {#pay-once}

Back at Wick, Noor presses Pay. The provider charges her $40, and its reply is lost on the way back. Her page spins, so she presses again. Now she has paid $80 for one order.

> Think first: The provider charged Noor, but its reply was lost, and she pressed Pay again. How do we avoid charging her twice?

Turning the button off after one press isn't enough, since she can reload the page. Treating silence as "no" is worse, because the provider did charge her.

So give each payment try a name that never changes: an **idempotency key**. We make it when the pay page opens, and save it on the order if the order has none yet. A second tab finds it there and gets the same key. So an order has one open try at a time.

{{figure: two-presses}}

A repeat is stopped in two places. Our database refuses a second row with the same key, so Noor's second press waits for the first try's answer. The provider charges once for each key, however often we send it.

What if our server dies, or Noor closes the page? A job looks for tries still open after {{try_wait}}, when a normal answer would long be here. It asks the provider about each key.

- The provider says yes or no: we save the answer.
- The provider never saw the key: the job sends it again, with the same key.

A new key goes on the order only after a clear no, such as a declined card.

Asking late has a catch, and Rally's last pair shows it.

{{figure: late-approval}}

Ines's yes comes after her hold ended, and Jun has bought the pair by then. Marking her order paid would sell one pair twice. So the yes is saved with conditions as well.

```sql
BEGIN;
UPDATE tries SET state = 'yes'
WHERE store = 'rally' AND key = 'B' AND state = 'open';
-- no row changed? stop here: this yes was already handled

UPDATE orders SET state = 'paid'
WHERE store = 'rally' AND number = 5012 AND state = 'held';
-- no row changed? the hold has ended
```

The server and the job may both hear the yes, and the first condition lets only one of them act on it. The second settles the race with the job that ends holds, which also changes the order only if it says "held".

If the hold has ended, the same transaction does one of two things.

- A pair is left: take it, and change the order from "ended" to "paid".
- None is left: save a row that says Ines is owed a refund.

A worker then asks the provider for each refund owed, with a key of its own, and repeats it until the provider confirms. So a crash can delay her money, but not lose it. Her page says the pair is gone and her money is coming back.

The cost is one more write before every payment. And after {{pay_wait}} the server stops waiting for the provider, so the worker is free again. Noor sees "checking your payment" until the job knows.

Noor has paid $40, once. Wick owes us 80 cents for it, and nothing has written that down.

## Step 11: Record the fee with the sale {#meter}

The server marks Noor's order paid, then dies before it tells billing. Wick is never billed, and nobody notices.

{{figure: crash-between}}

> Think first: The server dies right after marking Noor's order paid. How does billing still learn about the 80 cents?

Telling billing first is no better: if the server dies next, Wick pays a fee for an order that doesn't exist. And the server can't try again later, because it's the one that died.

| Option | Verdict |
|---|---|
| Save the order, then call billing | Breaks: a crash in between loses the fee, and nothing says so |
| Count sales from the servers' logs each night | Works at a cost: fine for a chart, but lines get lost when a server dies |
| Save the fee with the order, and send it after | Our pick: a crash can delay a fee, but not lose it |

So write both in one transaction, in the pod's own database. The order becomes paid, and a fee of 80 cents goes into an **outbox**, a table of messages to send. Both are saved, or neither is.

A small worker, the sender, reads that table and passes each fee to billing. Billing is one place that covers every pod.

{{figure: saved-together}}

If the sender dies after sending a fee, but before marking it as sent, it sends it again. That's harmless, because each fee has an id made from what it's for.

- A sale: the store, the order and the word "sale".
- A refund: the store, the order, the word "refund", and the refund's own number.

A copy has an id that billing already has, so billing ignores it. And a refund never looks like a copy of its sale, even when one order has two refunds.

Rally's move is safe for the same reason. A few of its fees had been sent, but weren't marked as sent when they were copied. So the new pod sends them a second time. The ids match, and billing keeps one of each.

The cost is a delay. Billing runs a few seconds behind the sales, or longer if the sender has stopped. The fees wait in the pod until it runs again.

Billing has every fee, once. Then someone returns something.

## Step 12: Make an invoice nobody has to correct {#invoice}

June's invoice has gone out, with Noor's 80 cents on it. On 3 July she returns the candles. If we delete the fee, June's invoice no longer matches what we have.

> Think first: June's invoice has gone out, and in July Noor returns the candles. What do we do with the 80 cents?

Never change or delete a line. Billing keeps a **ledger**: a list of money lines that only grows.

{{figure: fee-lines}}

The return travels the same way as the sale did, through the pod's own table, with an id of its own. It adds minus 80 cents, dated 3 July, so it comes off July's invoice.

An invoice is then the sum of one store's lines dated in that month, in whole cents. June still adds up to what Pia was sent. One running total per store couldn't show her where it came from.

Two details keep it exact.

- **One clock dates each line:** the pod database's, in the transaction that made the order paid. A shopper's phone can be set wrong, and billing may hear of a June sale in July.
- **Each line keeps its rate,** the 2%. If Pia moves to a cheaper plan in the middle of June, only the lines after that change.

The cost is a list that only grows, and a wait. At midnight, a pod may still hold some of June's fees, so billing can't just add up what it has. The final design shows how June closes.

## The final design {#final}

Here's the whole system.

{{figure: map}}

The first flow is Noor's order on an ordinary day.

{{figure: flow-order}}

Wick lives in Pod 7. Noor waits for only one part outside that pod, the payment provider. 

The second is the end of the month. If a pod still holds a fee when the invoices are made, Wick's is wrong. So billing never guesses that June is complete. Each pod says so, with its own numbers.

{{figure: flow-invoice}}

A stopped pod holds up only its own stores' invoices. Go deeper covers a store that moved in June.

Here's what each part stores.

{{figure: stores}}

## In the interview {#interview}

Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: store sizes, what apps may do, how merchants are charged |
| 8 | Steps 1 to 3: one app, the database's own rule, copies of pages |
| 12 | Steps 4 to 6: groups of stores, the cap, moving a big store |
| 7 | Steps 7 and 8: what an app may read, and where its code runs |
| 13 | Steps 9 to 12: the last pair, one charge, the fee and the invoice |

For each thing two stores share, say how one could hurt the other through it. Then share it safely, split it, or limit it. That carries you through the first seven steps. After that, follow one order.

Expect a push on one of these.

- A pod's database fails. What do its shoppers see?
- Everyone in Rally's crowd wants the same size. What gives?
- What else can a loud store fill up, besides workers?
- The provider says yes after the hold has ended. Walk me through it.
- How do you know a month's fees are complete?

What each level should show:

{{levels}}

## Recap {#recap}

1. One app and one database, with a store on every row.
2. The database adds the store filter itself.
3. Copies of pages, named by domain and path.
4. Pods: groups of stores with their own servers and database.
5. A cap on the workers one store may hold.
6. A big store moves to its own pod while it's open.
7. An app gets a token for one store and a short list.
8. An app's code runs in a sandbox.
9. Stock is checked and taken in one statement.
10. Each payment try has a key, and a late yes needs a live hold.
11. The fee is saved with the sale, then sent.
12. The ledger only grows.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### A pod's database fails {#pod-fails}

Each pod has a **standby**: a second database, in another building, that has every change and takes over if the first one fails. We tell a shopper "yes" only after the standby has written the order too.

{{figure: standby}}

Taking over needs about {{failover_s}}. For that long, checkouts in one pod fail and try again, and pages that have copies still open. The old database is cut off before the standby starts, so two never take orders at once. Other pods can't step in, because they don't have these stores' rows.

A standby that copies a moment later would make each order faster. But a failure would then lose the last few orders, and some of those shoppers have paid.

If the standby itself stops, we keep selling and start a new one. Until it's ready, one more failure could lose orders. So some teams run two standbys.

The directory and the billing ledger each have a standby of the same kind. A directory that forgot its last change could forget that a move was cancelled, and then two pods would sell the same stock.

### Rally's crowd at one stock row {#crowd}

Changes to one row happen one after another. Each takes about {{row_change_ms}}, because the standby must write it too. So one row takes about {{row_rate}}.

{{figure: waiting-line}}

A waiting page fits that pace. Shoppers join a line, and we let in as many each second as the row can serve. With {{shoe_pairs}} in one size, it's empty in about {{sell_s}}.

Then everyone still in line hears that it's sold out for now. A few pairs come back as holds end, and go to the next in line.

If that's too slow, split the row. Ten rows of a tenth each take ten changes side by side, and a checkout picks one at random. If its row is empty, it tries the others before it says "sold out".

If Rally outgrows even its own database, read-only copies can serve its product pages, and old orders can move to a second one.

### Other ways a store gets loud {#other-noise}

The cap covers workers. Stores share other things, and each needs a limit of its own.

{{figure: job-turns}}

**Background jobs.** Rally imports a huge list of products just before Wick needs one email sent. In one line, Wick's job comes last. So workers take a job from each store in turn.

**A slow provider.** Every store waits for the same payment provider. When it slows down, each payment holds a worker for the full {{pay_wait}}, and thousands of small stores could fill a pod with none at its cap.

So on each server, at most {{pay_workers}} may wait for the provider. Past that, a shopper is asked to try again in a moment, before anything is charged.

**Slow queries.** One report over years of orders can keep the database busy. So every query has a time limit, and long reports run on a separate copy.

**Page copies.** A copy of a busy page ends, and hundreds of shoppers ask for it at once. The CDN sends one of those requests to us, and the rest get the old copy for those few seconds.

**Apps.** One app may be in thousands of stores, and call for all of them at once. So an app also has a limit within each pod.

### Themes and custom domains {#themes-domains}

A theme is how a merchant's pages look. Merchants write their own, so it's outside code too. We allow only a template with a few safe commands, such as showing a value or looping over products.

A loop inside a loop can still be slow, so building a page has a limit on time and on queries. Past it, the shopper sees an error, and the merchant sees which line was slow.

Pia must prove that her domain is hers, or someone else could claim it. We give her a random string to add to the domain's settings, and look it up.

Each domain also needs a certificate, the file that lets a browser trust it. We get one when the domain is proved, and renew it weeks before it runs out.

### The provider says yes after the hold ends {#late-yes}

Step 10 gives the money back when the pair is gone. A refund can take days to reach Ines. Most providers offer something better: set the money aside first, and take it only once the item is hers.

{{figure: set-aside}}

If the pair is gone, we let the money go, and nothing was ever taken.

If the order is still held, one update changes it to "paying" before we take the money. The job that ends holds leaves such an order alone, so the pair can't be sold in between.

Taking the money has a key of its own, so if our server dies there, the job can send that call again. A yes makes the order paid. A clear no ends it and puts the pair back.

Before the job sends a try again, it checks the hold. If the provider never saw the key and the hold has ended, it doesn't send it. But the first call may only be slow, and still arrive. So the job keeps asking about that key for a day, and lets go of any money it finds.

If Rally moves in the middle of a payment, the open try moves too. Pod 7 refuses to write the answer, and the job in the new pod asks the provider about the key.

### Telling an app about an order {#app-events}

Some apps want to know when an order is paid. So we call the developer's server, a **webhook**.

The message starts in the outbox, saved with the order. If the developer's server is down, we try again, with longer waits, for two days, and then tell the merchant. A repeat has the same id, so the app can ignore it.

Each message is signed with a secret that only we and the app know, so the app can spot a fake.

A new version of an app reaches a few stores first. One switch puts every store back on the old one.

### Working across every pod {#every-store}

**Reports.** For sales across all stores, each pod sends its changes to one separate database for reports, which runs a little behind.

**Releases.** A new version of our app goes to one pod first. If it's bad, a small share of the stores saw it.

**Changing a table.** Old and new versions of the app run side by side for a while, so both must work with the table. Add the new column, release code that writes both, and fill in the old rows. Drop the old column when nothing reads it.

### Closing the month {#month-close}

A sale is dated by the clock at the start of its transaction. So one from just before midnight can be saved just after. We stop any transaction that runs longer than {{txn_limit}}. By {{close_wait}} after midnight, none from June can still be open, and the pod may report.

**A store that moved in June.** Both pods held some of Rally's June fees. So the move copies every fee of the open month, the sent ones too, and no pod deletes a fee until its month has closed.

Only the pod that the directory names reports Rally, so its numbers cover the whole month. A store in the middle of a move reports once the move ends.

**Counts that don't match.** If a fee isn't just late, the job compares the ids on both sides, and a missing fee is sent again. A line that only billing has is a bug, and a person looks.

**A June fee after the invoice.** This would be a bug, since the counts matched. June stays closed, and the fee goes on July's invoice, marked as a correction.

**Part refunds.** Each fee is rounded to a whole cent once, when its line is made. Three part refunds could round to a cent more than the sale's fee. So the last one gives back whatever is left.
