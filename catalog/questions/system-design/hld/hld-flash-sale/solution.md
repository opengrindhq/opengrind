## The question {#question}

Orla, a sneaker brand, sells its new Comet at 10:00, on a minute announced days ahead. A few thousand pairs go on sale, and hundreds of thousands of shoppers press buy in the same second. Design the system behind the sale.

{{figure: question}}

Here's one problem to keep in mind. Maya presses buy at the opening, and a few seconds later her page says sold out. Her friend Leo pressed a hundredth of a second after her. A few minutes later, Leo's page says a pair is his.

{{figure: two-pages@later}}

Was Maya's page wrong? Step 8 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many shoppers, and how many units? | About {{shoppers}} are on the sale page when it opens. There are {{units}} of one product, every unit the same. |
| When do they press buy? | Right away. About {{first_second_pct}} press in the very first second, and {{in_window_pct}} within the first few. Pages retry, and people double click. |
| What does fair mean? Is it first come, first served? | Orla wants real fans to get the units, not resellers' scripts, and not whoever lives next to the data centre. Beyond that, it's yours to decide. |
| How many may one person buy? | One each. Resellers run thousands of accounts, so one each must mean one per person, as near as you can tell. |
| Must shoppers sign in? Is the minute known ahead? | Yes to both. Accounts can be checked in the days before. |
| How long does a winner have to pay? | Long enough to type a card. About {{abandon_pct}} of winners never pay. What happens to their units is yours to decide. |
| How do we take money? | A payment service can set money aside on a card, take it later, or release it. Each call carries a key, an id we choose. A retried call with the same key is one payment. |
| What else runs during the sale? | The whole store. Its normal peak is {{store_rps}}, and it must not slow down. |

So the sale must do six things:

- Take every press made at the opening, from the whole crowd.
- Decide fairly who gets a unit, and keep it for them while they pay.
- Never sell more than the stock, whatever crashes or retries.
- Tell every shopper the outcome within seconds.
- Sell the units whose winners never pay.
- Keep the rest of the store as fast as on any day.

At the opening, {{shoppers}} are waiting, and the first second brings {{peak_rps}}.

We're not building how a sale is set up, shipping, returns, or prices that change during the sale. Sizes, several products and several regions come back as practice.

## Step 1: Sell the last pair on a quiet day {#quiet-day}

Start with the store's normal checkout, on a day with no sale. One pair of Comets is left, and two shoppers, Ada and Ben, press buy at the same moment.

> Think first: Two shoppers press buy on the last pair at the same moment. How do we make sure only one gets it?

A stock row in the database keeps the count. A buy lowers it and writes an order, in one transaction: a group of changes that all happen or none do.

```sql
-- Ada buys a pair of Comets
BEGIN;
UPDATE stock SET in_stock = in_stock - 1
WHERE product = 'comet' AND in_stock > 0;
-- no row changed: sold out, stop here
INSERT INTO orders (account, product) VALUES (:ada, 'comet');
COMMIT;
```

{{figure: one-buy}}

The check and the lowering are one statement. The tempting way is two: read the count, then lower it if it's above zero. Then Ada and Ben both read one, both lower it, and the last pair is sold twice.

With one statement, the database takes a **row lock**: a lock on the row, so another change waits until the first commits, or saves for good.

Ada's update gets the lock first. Ben's waits, then finds the count at zero and changes nothing. He's told sold out.

{{figure: one-row@lock}}

Each buy keeps the row's lock for about {{row_lock_ms}}, so one row takes {{row_rate}}. That's plenty for a normal day.

One thing is awkward. This checkout charges the card before the transaction commits, so Ada pays inside the buy. A card takes a minute to type, and some shoppers never finish.

## Step 2: Give a winner time to pay {#hold}

That minute of typing would keep the row locked for everyone. And about {{abandon_pct}} of winners never pay at all.

> Think first: A winner needs a few minutes to type a card. What do we keep for them meanwhile, and for how long?

Here are three ways.

| Option | Verdict |
|---|---|
| Take the money with the press, then look for a unit | Breaks: everyone who presses is charged, and nearly all need a refund |
| Keep the unit until the winner pays or cancels | Breaks: a winner who closes the tab keeps it for ever |
| Keep the unit until an end time | Our pick |

A buy now writes a **hold**: a unit kept for one shopper while they pay, until an end time. The database's own clock sets that time, {{hold_min}} after the buy. One clock decides, so servers whose clocks differ slightly never disagree about whether a hold is still live.

```sql
-- Ada's buy, in one transaction
UPDATE stock SET in_stock = in_stock - 1
WHERE product = 'comet' AND in_stock > 0;
-- no row changed: sold out, stop here
INSERT INTO holds (id, account, state, ends_at)
VALUES (:hold_id, :ada, 'held', now() + :hold_time);
```

Writing a hold lowers the count, and ending one raises it again. {{fig:hold-life}} shows a hold's states.

{{figure: hold-life}}

Paying runs through checkout, a service the shopper's page calls. Each change to the hold is one statement that does nothing if the hold has moved on:

1. Ada presses pay. If her hold is still held and live, it turns to paying and gets at least {{pay_grace_s}} more.
2. Checkout asks the payment service to set the money aside. The key is the hold's id plus a try number, so a retry is one payment and a second card is a new one. A declined card turns the hold back to held.
3. Checkout turns the hold to sold, only if it's still Ada's and still paying.
4. Only then does it take the money, and mark the hold "money taken".

If step 3 changes nothing, Ada's time ran out. Checkout releases the money, and her page says her time is up. Because the money moves last, nobody pays for a unit they no longer hold.

A sweeper, a job that runs every few seconds, ends holds past their time and raises the count, so the units go back on sale. If checkout dies midway, the sweeper finishes for it with the same keys. It takes the money for sold holds not marked taken, and releases it for holds that ended while paying.

{{figure: holds-table@basic}}

The cost: a unit nobody pays for is stuck until its hold ends. And on a quiet day, the first buy wins. At the opening, the whole crowd presses in the same second. Who should be first?

## Step 3: Choose among presses a moment apart {#fair-draw}

At 10:00, three presses reach the database within a third of a second. Quickflip, a reseller, runs a script on a server near ours. Ada is on a fast line. Maya is on her phone, far away.

{{figure: three-presses@arrival}}

The row serves whoever arrives first: the script.

> Think first: Three presses land within a third of a second. Who should get the unit, and did any of them earn it?

None of them did. In the first second, distance and software set the arrival order, not anything a fan did. The time on the shopper's phone is no help either, since the shopper controls that clock.

So every press that reaches the database within {{window_s}} of the opening counts the same. The database writes the time on each press, so one clock decides. Each account gets one entry, however often it presses.

When the window closes, the entries are shuffled into an order by chance. The first entries in that order win, one for each unit. This is a **lottery**: every on-time entry put in an order by chance, so a press a moment sooner earns nothing.

{{figure: three-presses@chance}}

Here it is on a small sale: two units, six on-time entries, and Dev, who pressed after the window. First come, the script and Ada would win. By chance, the order is Cy, Ada, Leo, Ben, the script, Maya. So Cy and Ada win, and the script's head start bought nothing.

{{figure: small-draw@by-chance}}

| Option | Verdict |
|---|---|
| First come, first served | Breaks: distance and scripts decide, so Quickflip wins |
| Draw names days ahead, from shoppers who sign up | Works at a cost: a different sale, with no fixed minute, and shoppers wait days to hear |
| On time within a window, then ordered by chance | Our pick |

For now, each entry is a row in the database, one per account. At the close, a job we call the decider shuffles the entries and writes a hold for each winner.

The shuffle starts from a seed, a number that fixes the whole order. We make the seed from a secret chosen before the opening, so nobody can pick the order after seeing the entries. Go deeper shows how anyone can check that.

The window holds {{entries}}, so each has a {{win_chance}} chance. A press before the opening is refused with "not open yet".

In exchange, nobody hears anything until the window closes. And every press is still a write to the database.

## Step 4: Take every press without touching the database {#gate}

Every press writes an entry row, and most land at once. With retries and double clicks, the first second brings {{peak_rps}}. That's {{peak_over_db}} what one database writes.

{{figure: first-second@database}}

> Think first: The first second brings {{peak_rps}}, and the database writes {{db_writes}}. What does a press really need to do?

Look at what a press decides now: nothing. The winners are known only when the window closes. So a press needs no write to the stock, and no write to the database.

| Option | Verdict |
|---|---|
| A bigger database, or one split into many | Works at a cost: one main database can't write {{peak_over_db}} as fast. Split into many it can, but it buys writes that decide nothing |
| A count in memory, lowered for each press | Breaks: that's arrival order again, which we just threw out, and nothing needs a count before the close |
| A waiting room that lets shoppers in to buy at a rate | Works at a cost: every unit is the same, so nearly everyone waits minutes in line only to hear no |
| A gate that only takes presses, and one decision at the close | Our pick |

The gate is a fleet of servers that only takes presses. First it reads the shopper's session, the proof of sign-in their browser sends. The session is signed with a key only our servers hold, so the gate can check it alone.

Then the gate stamps the time and appends the press to a **log**. A log is a list of messages that only grows, which readers work through at their own pace and can read again.

The gate answers "entered" once the log has stored the press on more than one machine. With it comes an entry id made from the sale and the account. So a reload, or a press from a second phone, gets the same entry.

{{figure: one-press}}

At the close, the decider reads the log, keeps one entry per account, and orders them. It writes holds for the winners only, {{claim_s}} of writes. The same transaction adds a "sale closed" row, which the database allows once per sale. So a second decider running at once is refused, and the stock row has no work left.

How does the decider know the log is complete? After its last on-time press, each gate writes a mark into the log. The decider starts once every gate's mark is in.

The first second needs {{gate_nodes}}, one of them spare. They start before the opening, since no server can start in time once the crowd arrives. Each gate stamps with its own clock, so their clocks are checked against each other before the sale.

If the log can't store a press, the gate never says "entered", and the page tries again. Go deeper covers a slow gate, a dead one, a log outage and a late press.

The price is a fleet that sits idle the rest of the year. And every press still goes into one log, read by one decider.

## Step 5: Split the sale into parts {#parts}

One log takes about {{key_ops}}. The first second is {{peak_over_key}} that.

{{figure: first-second@one-log}}

> Think first: One log takes {{key_ops}}, and the first second is {{peak_over_key}} that. How do we split the work without making the draw unfair?

The log has to split, and we split it by a hash of the account. A hash turns the account's id into a number, and that number picks the part. Every press of one account lands in the same part, so that part alone can keep one entry per account. Each gate now writes its mark into every part.

One decider could still read every part, since ordering {{entries}} takes well under a second. But the whole sale would wait whenever that one machine stalled. So we split the stock too.

Each part gets its own **stock bucket**: its own share of the stock, with one owner. That's {{tokens_per_bucket}} in each part. Units are numbered across the whole sale, so no two parts share a number. The owner is a keeper, a server with a standby: a second server ready to take over.

{{figure: split-stock@units}}

The order is by chance, so a part needs nobody else's entries. At the close, each keeper orders its own part. Its first winner gets its first unit, its second winner its second unit, and so on.

A few parts would carry the log. We take {{buckets}}, for room to spare, and so one failure holds up only a small share of the sale. A keeper's work is small, so several share a machine.

One thing changes. An entry's chance now depends a little on how crowded its part is. Parts' crowds differ by about {{bucket_spread}}, so your chance moves by about that much of itself, up or down. A small chance stays nearly the same small chance.

| Option | Verdict |
|---|---|
| Split the log, and let one decider read every part | Works at a cost: it fits, but one machine holds up the whole sale if it stalls |
| Share units out at the close, by each part's crowd | Works at a cost: every part waits for every other's count, to fix a difference of about {{bucket_spread}} |
| A thousand parts | Works at a cost: only a handful of units each, so a part's luck swings far more |
| {{buckets}}, each with units fixed before the opening | Our pick |

We pay for a keeper and a standby in each part. Every part now knows its winners, but how does each waiting page hear?

## Step 6: Tell every page its result {#results}

Say every waiting page asks our servers for its result every {{refresh_s}}. That's {{lookups}}, nearly all to hear the same no.

{{figure: edge-reads@asking}}

A cache could take these reads. But nearly every answer is the same, so there's a cheaper way.

> Think first: Almost everyone will hear no. What's the cheapest way to tell all of them at once?

Each part publishes a small file of its winners' entry ids. The file is served from an **edge cache**: servers near the shopper that keep copies of files, so most reads never reach us.

The page learned its part and its entry id from its press, even a late one. So it fetches its part's file, and looks for its own id.

{{figure: result-file}}

Each edge site, one of the places the cache runs, fetches each file from us at most once a second. So however many pages ask, our servers see at most {{origin_reads}}.

{{figure: edge-reads@files}}

A part marks its file final only after its holds are stored, and a page says sold out only from a final file. So a slow part shows "still working", never a wrong no.

The file holds entry ids, not names. An entry id is a keyed hash: the sale and the account, hashed together with a secret key that only the gates hold. That key isn't the draw's secret, and it's never published. So the file names nobody, and nobody can work out someone else's id.

| Option | Verdict |
|---|---|
| Each page asks our servers | Works at a cost: {{lookups}} for one answer, though a cache could take them |
| Keep each press open, and answer down it | Works at a cost: hundreds of thousands of open connections on the gate, and a reload loses the answer |
| A file for each part, at the edge | Our pick |

A winner who closed the tab never fetches the file. So each winner also gets a message, by email or on their phone, with a link back to pay.

The trade: an answer can be up to a second old. With every gate alive, the files are final about {{answer_s}} after the opening. A silent gate adds up to {{gate_silent_s}}, while the keepers make sure it's dead.

But a file names winners a keeper chose in memory. What if the keeper dies before its holds are stored?

## Step 7: Never sell a unit twice through a crash {#exact}

Part seven's keeper orders its entries, writes half its holds, and dies. Its standby takes over a few seconds later.

> Think first: The keeper dies halfway through writing its holds. What does its standby believe, and how does it avoid selling a unit twice?

The keeper's memory is gone, and with it what it gave out. So memory can decide who, but only the database decides whether. A unit counts as given only once its hold row is stored.

Each hold now carries its unit number, and the database gets two rules, each a **unique constraint**: a database rule that refuses a second row with the same values. Among holds not ended, there's one per unit number and one per account. In SQL, each rule is written as a unique index.

A hold's id is made from the sale and the entry, so writing the same hold twice is one hold.

```sql
CREATE UNIQUE INDEX one_per_unit ON holds (sale, unit) WHERE state <> 'ended';
CREATE UNIQUE INDEX one_per_account ON holds (sale, account) WHERE state <> 'ended';

-- each winner's hold; writing it again changes nothing
INSERT INTO holds (id, sale, unit, account, state, ends_at)
VALUES (:sale_entry, :sale, :unit, :account, 'held', now() + :hold_time)
ON CONFLICT (id) DO NOTHING;
```

{{figure: holds-table@unique}}

Before its first hold, the keeper stores the part's close record: the entry count, a digest, and the log position it read up to. A digest is a short hash of the whole list. The database keeps one record per sale and part. A second insert changes nothing, so the writer reads back the stored row and works from that.

Here's what the standby does:

1. It reads the close record from the database.
2. It reads the part's log up to the stored position, and checks the entries against the count and the digest.
3. It orders them with the same seed, so it gets the same order and the same unit numbers.
4. It writes every winner's hold. The first half are already there, so those writes change nothing.

{{figure: takeover@redo}}

Without the record, a standby might read a different set of entries and pick different winners. The close record keeps it to one set.

The database has a risk of its own. It keeps a copy, a second database that repeats its writes and takes over if it crashes. That takeover is a failover, and a copy kept a moment behind loses the last writes. Say Ada's hold turns to sold and checkout takes her money, then the database dies before copying the change.

{{figure: copy-behind}}

So every write is stored on the main database and a copy before it counts. Only then is a hold done, and only then may a file name it. That costs a few milliseconds a write, a small price for {{claim_s}} of holds.

We keep two copies, and either may confirm, so one can be down and writes go on. A failover picks a copy that has every confirmed write.

| Option | Verdict |
|---|---|
| A count in an in-memory store with a copy | Breaks: the copy is behind, so after a failover it hands out the last units again |
| The keeper's memory alone | Breaks: a dead keeper takes what it gave out with it |
| The database as the record, one hold for each unit and each account | Our pick |

Now each unit is held exactly once. But about {{abandon_pct}} of winners never pay, and their holds end. Who gets those units?

## Step 8: Pass on units nobody pays for {#line}

About {{abandon_pct}} of winners never pay, so {{returns}} come back as their holds end. So far, each goes back on sale. Each one then starts a small rush of its own, which scripts win.

> Think first: Units come back from winners who never pay, while thousands who lost still want one. Who gets each one?

Use the order we already have. At the close, each part cuts a **waitlist**: the shoppers right after its winners, in order, who get the units that come back. We keep two for each unit we expect back, {{waitlist}} in all. The keeper stores its line beside the close record, so a standby has it too.

Each final file now lists its part's winners and its line. Everyone else, {{told_no}}, is told sold out at once, and can stop waiting.

{{figure: small-draw@with-line}}

In the small sale, Cy and Ada win, and Leo and Ben are the line. The script and Maya are told sold out. Cy never pays. When Cy's hold ends, the unit goes to Leo, with a hold of {{offer_min}}, and Leo pays.

Each keeper now does the sweeper's job for its part, since its file must change with each offer. Every few seconds, it offers each lapsed unit to the next in its line: the first shopper there with no hold yet.

```sql
-- one transaction: end Cy's hold only if its time is up
UPDATE holds SET state = 'ended'
WHERE id = :cy_hold AND state IN ('held', 'paying') AND ends_at < now();
-- only if that changed a row: Leo's hold on the same unit
INSERT INTO holds (id, sale, unit, account, state, ends_at)
VALUES (:leo_hold, :sale, :unit, :leo, 'held', now() + :offer_time);
```

While Cy's hold is live, the update changes nothing, and nothing is offered. Once it ends, the keeper publishes its file again. Leo's page sees the offer on its next check, and Leo gets a message too, in case he closed the tab.

{{figure: comeback@offers}}

Two for each unit covers the first round of offers, and the few of those that lapse again. If the line pays about as often as winners do, nearly every unit is paid for after {{settled_min}}.

A shopper in the line who walked away just lets the offer lapse, and the next one gets it. If a line runs out, the units left go on sale at an announced time, through the gate.

| Option | Verdict |
|---|---|
| Put each returned unit back on sale | Breaks: a small rush for each unit, won by whoever is fastest |
| A new draw for each returned unit | Works at a cost: nobody can stop watching, so the whole crowd keeps checking for minutes |
| A line cut at the close | Our pick |

Now the problem from the start. Maya's page said sold out, and Leo bought a pair minutes later. Her page was right.

Sold out meant she was neither a winner nor in the line. The order was fixed at the close, and Leo was ahead of her in it.

Shoppers in the line wait minutes for their turn. And a gap remains. One each still means one per account, and Quickflip runs thousands of accounts, each with its own entry.

## Step 9: Keep units for real fans {#resellers}

One each must mean one per person. Quickflip runs {{bot_accounts}}, and the draw gives every one of them an entry.

> Think first: Quickflip runs {{bot_accounts}} with scripts. With the draw by chance, how many units does it get, and what's left to stop?

Chance already took away speed. First come, Quickflip's scripts would take {{bot_fcfs_share}} of the sale. By chance, it expects {{bot_draw_units}}.

To do as well as first come, it would need about {{bot_accounts_needed}}.

{{figure: reseller-share@chance}}

So accounts are all a reseller can buy more of, and we make them costly. The rule is a **purchase limit**: one each, kept by account, card and address.

- In the days before, we build an eligible list of the accounts allowed to enter. It draws on checked phone numbers, order history and a risk score, our guess at how likely an account is fake. It's copied into every gate.
- A doubtful account gets a challenge when it loads the page, never at the press. A challenge is a test a person passes easily and a script doesn't.
- Pressing pay writes two more things into the hold. One is the card's fingerprint, an id the payment service gives each card number. The other is the delivery address, cleaned up so one flat written two ways reads the same. The database allows each once among holds not ended.

{{figure: holds-table@card}}

This must be a database rule. A look-up in code races: two accounts paying with one card at once would both pass it.

A shopper refused there sees "this card already has a pair in this sale". They may try another card while their hold lasts. If they don't, the hold ends unpaid, and its unit goes to the line like any other.

| Option | Verdict |
|---|---|
| A challenge at the press | Works at a cost: it slows real fans in the second that matters, and people paid to solve challenges pass it |
| Look up other holds for the card, then write | Breaks: two accounts paying in the same moment both pass the look-up |
| Eligible accounts, and one each by account, card and address, as database rules | Our pick |

What it costs: a family sharing one card gets one pair. So do flatmates at one address, even with different cards. And the list must be built before the sale. What's left is the store itself.

## Step 10: Keep the store up during the sale {#own-path}

The first second is {{peak_over_store}} the whole store's normal peak of {{store_rps}}. And the store must not slow down.

{{figure: first-second@store}}

> Think first: At the opening second, someone buys a kettle elsewhere in the store. What does their request share with the sale's presses?

More store servers won't help. The store's database and load balancers, which spread requests over servers, are still shared. A storm of retries there slows the kettle buyer too.

So the sale gets a path of its own, from the edge down. This is a **bulkhead**: walls between parts of a system, so a flood in one can't sink the others.

{{figure: two-paths}}

- The sale page is a file at the edge, so shoppers waiting never reach a server.
- Presses go to their own host name and load balancers. Behind them is the gate, started half an hour before.
- Sessions are signed before the sale, and the eligible list is copied in. So a gate asks the store nothing to take a press.
- Behind the gate sit the sale's own log, keepers, checkout and database. The store keeps its own.

The sale shares two things with the store, and caps both. Payments get a quota for the sale: a cap on how many calls a second it may make. And the edge is built for far more than one sale's crowd.

| Option | Verdict |
|---|---|
| Start more store servers for the day | Breaks: its database, balancers and limits are still shared, so a storm of retries slows everyone |
| Refuse what's over a limit at the store's front door | Breaks: the store's own shoppers are refused along with the sale's |
| A path of its own, sharing only payments and the edge | Our pick |

This means a second fleet that sits idle most of the year. Before each sale, we rehearse against a fake crowd, to see the gate, the log and the keepers keep up.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Ada's press, on a normal sale, from the opening to her pair.

{{figure: flow-win}}

1. Ada's sale page comes from the edge. At the opening she presses buy.
2. A gate checks her signed session and the eligible list from memory, stamps the time, and appends her press to her part of the log.
3. Once the log has stored it on more than one machine, the gate answers "entered", with her entry id and her part.
4. When every gate has closed, her part's keeper stores its close record and orders its entries by chance. Ada is near the top.
5. The keeper writes her hold, stored on the main database and a copy, then publishes the part's file and marks it final.
6. Her page fetches the file from the edge and finds her entry id among the winners.
7. She presses pay. Checkout turns the hold to paying, sets the money aside, turns the hold to sold, then takes the money.

The second is a unit nobody paid for.

{{figure: flow-return}}

1. Cy's hold passes its end time.
2. Cy's keeper offers the unit to Leo, first in the line, in one transaction that ends Cy's hold and writes Leo's, for {{offer_min}}.
3. The keeper publishes its file again. Leo's page sees the offer on its next check.
4. Leo pays, the same way Ada did.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: fairness, the count through a crash, and what the store shares. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the crowd, the stock, fair, one each, time to pay |
| 5 | Steps 1 and 2: one stock row, and holds that end |
| 10 | Steps 3 and 4: on time counts the same, and a gate that only appends |
| 10 | Steps 5 to 7: parts, files at the edge, and the record through a crash |
| 10 | Steps 8 and 9: the line, and resellers |
| 5 | Step 10: the sale's own path |

Don't open with arithmetic. Give the crowd and the stock, then do each sum where it decides something. Here, that's the first second against one database and one log, the chance to win, and the reseller's take.

Expect a push on one of these. Each is answered under Go deeper.

- How can anyone check the order wasn't chosen?
- When does a part close, if one gate is slow?
- An old keeper wakes up after its standby took over. What can it break?
- Payments slow down mid-sale. What do shoppers see?
- What breaks first as sales grow?

What each level should show:

{{levels}}

## Recap {#recap}

We started with the store's own checkout, and let each requirement and number change it. Each fix lives somewhere on the final map.

1. One stock row, lowered in one statement, never oversells.
2. Holds that end by the database's clock give a winner time to pay.
3. Presses in the first seconds count the same, and are ordered by chance.
4. A gate appends each press to a log, and one decision happens at the close.
5. The log and the stock split into parts, each with a keeper.
6. Each part's file at the edge tells every page at once.
7. The database's rules, and a copy that confirms each write, keep each unit given once.
8. A line cut at the close takes the units nobody pays for.
9. One each by account, card and address keeps units for fans.
10. A path of its own keeps the store fast.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Proving the draw was fair {#seed}

A shopper who lost may ask whether the order was really by chance. So we make it checkable.

Before the opening, we choose a secret, and publish its hash. That's a **commitment**: publishing a secret's hash before it's used, so nobody can change the secret later. A hash can't be turned back into its secret, and any other secret gives a different hash.

At the close, each part's seed is the hash of the secret and the digest of that part's closed entries. The secret was fixed before anyone pressed, so we can't swap in one that suits us.

But we do see the entries before the secret comes out. So at the close, before anything else, we publish each part's digest and its entry ids. Every shopper can find their own id there, so a dropped entry would be noticed.

{{figure: seed}}

After the sale, we publish the secret. Anyone can hash it, compare it with what we published, rebuild each seed, and order the entries again.

This can't prove we added no entries from accounts of our own. That part rests on trust, and on checks of the accounts.

### When does a part close? {#closing}

Step 4 starts the decision once every gate's mark is in. That's a **close mark**: a mark each gate writes into every part of the log after its last on-time press.

A slow gate may still be appending on-time presses. The keeper waits for its mark. Once every mark is in, it seals its part of the log, so a later append is refused, and the gate never says "entered" for it.

{{figure: close-marks}}

A gate that dies sends no mark. So each gate also writes a mark every second while it's alive. A gate silent for {{gate_silent_s}} counts as dead, and the keeper closes without it. Every press that gate answered "entered" is already in the log, so it counts.

The gates' clocks are checked against each other before the sale. A gate whose clock is off by more than a few milliseconds is taken out of the fleet. A press that close to the end of the window may fall either side of it.

A press after the window gets "entries closed", with its entry id and part. The page still checks its part's file. So a shopper whose earlier press was stored, but whose answer got lost, still finds out.

If the log can't store a press, the page shows "still trying" and sends it again, stamped when it lands. So if a log outage runs past the end of the window, the presses still retrying miss it, however short the outage. We'd then open a new window at an announced time, rather than close on what we have.

### A keeper that wakes up late {#late-owner}

A keeper can stall, for a long pause or a slow network, and its standby takes over. Then the old one wakes up and carries on.

Each part has a lease in the database: the right to own the part for a few seconds, renewed while the keeper is alive. The standby takes the part only when the lease runs out, and raises the part's epoch. That's a **fencing token**: a number that rises with each new owner, so a write from an old owner is refused.

{{figure: old-owner}}

The old keeper's holds are the same holds the new one writes, so they change nothing. Its file carries the old epoch, and the publish is refused. Its offers to the line carry the epoch too, and are refused the same way.

### Payments slow down mid-sale {#slow-payments}

Winners pay over the {{hold_min}} of their holds, about {{checkout_rate}} on average, but most in the first minute. The sale's quota with the payment service is sized for that burst, apart from the store's own.

Checkout gives each payment call a timeout of {{pay_timeout_s}}, well inside a paying hold's grace. A call that times out is asked again with the same key, so it's still one payment.

If the payment service itself goes down, ending holds would strip every winner, then the whole line, and sell nothing. So a breaker watches the calls. It opens when half the calls in the last ten seconds fail or time out. While it's open, the keepers end no holds and make no offers, and pages say "payments are slow, your pair is kept".

While open, the breaker lets one call through every few seconds. It closes once a few in a row succeed. Then every live hold gets back the time the outage took.

A shopper elsewhere in the store doesn't notice. The sale's quota stops it from taking more than its share of payments.

### What breaks first as sales grow {#breaks-first}

| What | The sign | The fix |
|---|---|---|
| The gate | Rehearsal shows servers near their limit | More gate servers, started earlier |
| The log | A part's appends slow in rehearsal | More parts |
| Payments | The quota fills in the first minute | A bigger quota, or holds that start in waves |
| The line | Half the winners abandon, and lines run out | A longer line, cut from the same order |
| Fairness | One card or address behind many entries | A stricter eligible list |
| The close | Holds take longer than a second to write | Batch the inserts, or split the database by part |

### Other sales {#other-sales}

If there are fewer shoppers than units, everyone on time wins, and the draw changes nothing.

With sizes, each size has its own small stock, split into parts the same way. A shopper enters for one size, and a sold-out size says so at once.

Several products at once work as several sales, each with its own parts and files.

Across several regions, the stock is split between regions in advance. The units a region doesn't sell move to the others' lines after its close.
