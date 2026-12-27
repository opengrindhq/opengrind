## The question {#question}

A shop hands out discount codes. Some are open to everyone, some work for one order, and some stop after a total number of orders. Design the service that makes the codes, mails them out, checks them in the cart, and takes the money off once.

{{figure: question}}

Here's one problem to keep in mind. Lumo, a homeware shop, mails Ines a code for 20 dollars off one order. She forwards it to her brother Theo. At 8:00 they both press Pay on the same kind of lamp, and both carts say the code is good.

Who gets the money off, and what does the other one see? Step 2 answers that, and step 5 adds a card that is declined.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What kinds of codes are there? | Three: open to anyone, good for one order, or capped at a total. |
| Can a customer pass a code on? | Yes. A mailed code works for whoever spends it first. |
| May we go over a cap by a few? | No. The shop budgets for the cap and pays for each order. |
| What if the order isn't paid, or is cancelled? | The customer keeps the code. After the parcel ships, a return doesn't bring it back. |
| How sure must we be that one person has two accounts? | Don't turn away real customers to catch every cheat. Make cheating not worth the trouble. |

So we follow three codes, one of each kind:

- **SPRING10** takes 10% off for anyone, as often as they like, until Sunday.
- **K7QM-2XRD-9HWT** is Ines's. It takes 20 dollars off one order.
- **NOON15** takes 15 dollars off the first {{noon_cap}}, one for each customer.

It must do this well:

- A cart hears back within 50 milliseconds, 99 times in 100.
- A code is never spent twice, whatever crashes or is sent again.
- A shopper hears a no before their card is charged.

We're not charging cards. Lumo's own checkout service takes orders and does that, and we work beside it. We're also not choosing who deserves an offer, or building gift cards.

## The numbers that matter {#numbers}

Three sizes change the design. They're our assumptions, so say them aloud and let the interviewer correct them.

- **{{batch_codes}}** go out in the biggest mailing. Writing them is a long job, and it will be interrupted (step 8).
- **{{check_rate}}** come from carts at a busy hour. Carts look far more often than they buy, so a look must be cheap (step 9).
- **{{hot_redeems}}** arrive when NOON15 reaches every phone at noon. They all add to one count (step 10).

{{all-numbers}}

## Step 1: Take money off with a code everyone shares {#open-code}

Lumo puts SPRING10 on its front page. Anyone who types it gets 10% off until Sunday.

> Think first: Anyone can use SPRING10, as often as they like. What do we need to store, and who works out the discount?

Start with one server, a machine that runs our program, the coupon service. Beside it is one database, which keeps tables of rows. We need two tables. A **campaign** is one offer: what it takes off, the smallest order it works for, and when it starts and ends. A code is just a word that points to a campaign.

{{figure: code-tables}}

A mailing has millions of codes and one offer. When Lumo moves the end date, it changes one campaign, not millions of codes.

The cart sends the code and its items. The coupon service finds the code, reads its campaign, and answers with the money off.

```sql
SELECT c.takes_off, c.smallest_order, c.starts, c.ends
FROM codes JOIN campaigns c ON c.campaign = codes.campaign
WHERE codes.code = 'SPRING10';
```

Ines's lamp costs 80 dollars. SPRING10 takes off 8, so her cart shows 72.

Our server works that out, never her phone. A phone can be made to send anything, so an app that sends the total lets people name their own price. When she presses Pay, checkout asks us again, and charges the price we give it.

This costs two small reads for each cart that asks, one for the code and one for its campaign. But nothing remembers that a code was used. That's fine for SPRING10, and not for Ines's own code.

## Step 2: Let one code be spent once {#one-use}

At 8:00, Ines and Theo press Pay with the same code. Checkout asks "is it unused?" for each of them, hears yes twice, and marks it used twice. Lumo has given 20 dollars away twice.

> Think first: Ines and Theo press Pay at the same moment with the same code. How do we make sure only one of them gets the 20 dollars?

{{figure: two-reads}}

The trouble is the gap between asking and marking. Theo's order fits into it. So asking and marking must be one act.

Checkout now sends us a redeem when Pay is pressed, before it charges the card. A redeem is one statement, a single instruction to the database: mark this code used by this order, but only if no order has it.

```sql
UPDATE codes SET used_by = :order
WHERE code = 'K7QM-2XRD-9HWT' AND used_by IS NULL;
-- 1 row changed: the code is yours.  0 rows: someone else has it.
```

This is a **conditional update**: a change that only happens if a condition still holds. The database locks a row while a statement changes it, so a second one must wait. Then it looks at the row again.

{{figure: one-statement}}

So Ines's statement changes the row. Theo's, a moment later, finds the code taken and changes nothing. He sees "this code has just been used, your total is 80 dollars", and nothing has been charged.

| Option | Verdict |
|---|---|
| Read the code, then mark it used | Breaks: both read "unused" first |
| Lock the code in a separate lock service first | Works at a cost: one more service on the way to Pay, and a lock can run out while its owner is stalled |
| One statement that marks it only if it's unused | Our pick |

From here on there are two calls. A **check** looks, and may be wrong a second later. A **redeem** decides. Theo's cart wasn't lying: the code was free when it looked.

The cost is that a shopper can hear no at Pay after a yes in the cart. And one mark on one row can say who spent one code. NOON15 needs more than that.

## Step 3: Apply every limit, or none {#every-limit}

NOON15 has two limits: {{noon_cap}} in all, and one for each customer. Our mark on a code records only one thing. Say we keep two counts, and change one after the other.

> Think first: NOON15 has a total limit and a limit for each customer. A redeem passes one and fails the other. What should be left behind?

Theo has used his NOON15 already, and tries again. The total goes from 42 to 43. Then his own limit says no.

{{figure: limit-rows@apart}}

He got nothing, but the total still says 43. One of Lumo's uses is gone, and no order has it. We could take one off again, but a server can die just before it does.

First, give every limit the same shape: a row with a count and a ceiling, the most that count may reach. There's one row for everybody together, and one for each customer who uses the campaign.

A single code like Ines's gets a row too, with a ceiling of 1. It replaces the mark from step 2. SPRING10 has no limits, so it has no rows.

Using a limit is the statement from step 2 again: add one, only if the count is below the ceiling. A customer's first use has no row yet, so we create it at 0 if it's missing, then add one.

Next, put all of a redeem's changes in one **transaction**: a group of changes that all happen, or none of them do.

```sql
BEGIN;
INSERT INTO limits VALUES ('NOON15', 'customer Theo', 0, 1)
  ON CONFLICT DO NOTHING;                      -- the row, if it's missing
UPDATE limits SET used = used + 1
  WHERE campaign = 'NOON15' AND counts = 'everybody' AND used < ceiling;
UPDATE limits SET used = used + 1
  WHERE campaign = 'NOON15' AND counts = 'customer Theo' AND used < ceiling;
INSERT INTO redemptions (order_id, code, customer, dollars_off)
  VALUES (:order, 'NOON15', 'Theo', 15);
COMMIT;   -- or ROLLBACK, if either UPDATE changed no row
```

{{figure: limit-rows@together}}

Now Theo's second try leaves the total at 42, and he hears which limit stopped him: "you've already used NOON15". The last statement writes a redemption: a row that says which order used which code, and for how much.

The cost is that every NOON15 order changes the same "everybody" row, so they queue for it. That's fine on a quiet day, and step 10 comes back to it.

The database now decides correctly. But its answer travels back over a network, and answers get lost.

## Step 4: Give a repeated request the same answer {#resend}

Ines's redeem works, and the reply is lost on the way back. So checkout asks again. The code is already used, and Ines is told that someone else has spent it. It was her.

> Think first: The redeem worked, but checkout never heard back, so it asks again. What should the second request hear?

{{figure: lost-reply}}

It should hear the first answer again. So we must tell a repeated request from a new one. Checkout saves the order and gives it an id before the first redeem. It sends the same id each time it retries. An id like that is an **idempotency key**: it makes doing something twice have the effect of doing it once.

The redemption row is keyed by that id, and it's now the first thing the transaction writes. If the row is already there, the transaction stops, changes nothing, and sends back the saved answer.

{{figure: same-answer}}

In {{fig:same-answer}}, Ines's second request finds her order's row and hears the same yes. Theo's order has another id. It finds no row, tries the code, and still hears no.

If we recognised the customer instead of the order, Ines could put one code on two orders. A no saves nothing, since the whole transaction is undone. If checkout asks again after a no, we simply look again.

The cost falls on checkout, which must keep one id for an order through every retry. A changed cart is a new order, with a new id.

So far, a code is used up the moment Pay is pressed. The card hasn't been charged yet, and it may be declined.

## Step 5: Keep the code while the card is charged {#reserve}

Ines's card is declined, and she closes the page. Her code says used, no order was paid, and neither she nor Theo can ever spend it.

> Think first: Should the code be spent before the card is charged, or after?

| Option | Verdict |
|---|---|
| Mark it used at Pay, and leave it so | Breaks: a declined card burns the code |
| Charge first, then redeem | Breaks: Ines and Theo are both charged the lower price, and one of them has no code to cover it |
| Reserve it, charge, then confirm or release | Our pick |

So a redeem gets two halves, with the card between them. Pay makes a **reservation**: the code belongs to this order for now, and nobody else can take it.

Then checkout charges the card. If the order is paid, checkout confirms, and the code is used. If the order is cancelled, checkout releases, and the code is free again.

{{figure: code-states}}

That's how it goes on the morning of the lamp:

- **8:00.** Ines's order reserves the code. Theo hears "another order is using this code". Her card is declined, and she leaves.
- **8:15.** Checkout cancels her order, because it cancels any order left unpaid for {{order_deadline}}. The code is free.
- **8:20.** Theo tries again. His order reserves the code, his card works, and the code is used.

Where an order stands is kept on its redemption row: reserved, then used or released. Requests still get sent twice, so each change checks the state first. A confirm moves reserved to used, and nothing else. A release moves reserved to released, and only then lowers the counts.

```sql
BEGIN;
INSERT INTO redemptions (order_id, state) VALUES (:order, 'released')
  ON CONFLICT DO NOTHING;     -- only if its redeem hasn't arrived
UPDATE redemptions SET state = 'released'
  WHERE order_id = :order AND state = 'reserved';
-- only if that changed a row, take one off each limit this order counted against
COMMIT;
```

Without that check, a release sent twice would lower each count twice, and let one order too many past the cap. With it, the second release changes nothing.

A release can also overtake its own redeem, when that redeem is slow on the network. Then there's no row to change. So the release writes one, already released, and lowers no count. When the redeem turns up, it finds that its order has ended, and hears no.

The reservation follows the order, not the card. If Ines tries a second card on the same order, the code is still hers. If she changes her cart, checkout cancels her old order and releases it first, then redeems under the new id. It can't cancel while the bank still owes an answer about a charge. Then she's asked to wait, because that charge may yet go through.

The cost is that someone who never pays can tie up a code for {{order_deadline}}. NOON15 can also look full, then open again as orders are cancelled.

All of this works only if checkout comes back to confirm or release. A server that dies says nothing.

## Step 6: Settle a code nobody came back for {#settle}

Now say Ines's card works. Checkout charges it, and the checkout server dies before it confirms. Her code stays reserved.

> Think first: A code has been reserved for an hour, and checkout never said how the order ended. What do we do with it?

| Option | Verdict |
|---|---|
| Release every old reservation | Breaks: Ines paid with the code, it goes free, and Theo spends it again |
| Mark every old reservation used | Breaks: shoppers who walked away lose their code, and NOON15 fills up with orders nobody paid for |
| Ask how the order ended | Our pick |

The coupon service can't know, and mustn't guess. The order knows. So we add a sweeper: a small job that runs every minute. It finds reservations older than {{order_deadline}}, and asks checkout how each order ended.

- **Paid:** confirm it.
- **Cancelled:** release it.
- **Still open:** leave it, and ask again in a minute.

{{figure: silent-server}}

In {{fig:silent-server}}, Ines's order was paid at 8:01, and we don't know it. At 8:16 the sweeper asks, and the code becomes used. Comparing two systems' records and settling what doesn't match is called **reconciliation**.

It's safe because a cancelled order stays cancelled. Checkout never takes one from cancelled to paid. If the bank hasn't answered about a charge, the order stays open until it does, even past its deadline. And if checkout and the sweeper both release an order, the second one changes nothing.

Nobody has to wait for the sweeper, either. When a redeem finds its code reserved by another order, we can ask checkout about that order straight away. If it has ended, we settle it and try again. If it's still open, it keeps the code.

The cost shows when checkout is down. Old reservations wait, and their codes stay tied up. None of them is spent twice.

One code now survives everything around it. Next, Lumo wants to mail millions of them, each worth 20 dollars to whoever types it.

## Step 7: Make codes nobody can guess {#guess}

Say {{live_codes}} are out there, waiting to be used. A script types random codes into a cart, at {{guess_rate}}.

> Think first: Someone writes a script that tries random codes in a cart. What decides how often it finds a real one?

What counts is how rare a real code is among all the codes someone could type. All the possible codes are the **keyspace**. We draw each character at random from 31 letters and digits. That leaves out 0 and O, and 1, I and L, because people mix them up.

{{figure: code-lengths}}

With {{short_length}}, the script finds a working code about every {{short_hit}}. Each extra one makes a lucky guess 31 times rarer. With {{long_length}}, the same script waits about {{long_hit}}.

| Option | Verdict |
|---|---|
| Count up: LUMO-000001, LUMO-000002 | Breaks: one code tells you all the others |
| A short random code | Breaks: too many real codes among the possible ones |
| A code that carries its own signature, so no list is needed to check it | Works at a cost: it's longer to type, and we still need a row to know it was spent |
| Three random groups of four | Our pick |

The characters must come from a cryptographic random generator, one made for secrets. An ordinary one can be worked out from a few of its codes.

We also count wrong codes for each account and each network address, and make them wait after a few. That slows a script down, but a script can spread over thousands of addresses. The length is what holds. The counts sit in memory, and a restart that loses them gives a guesser a few more tries.

The cost is a longer code to type. Most people never do: they tap a link in the mail that fills it in.

These are good codes, made one at a time. A mailing needs millions, each in the right hands.

## Step 8: Give everyone on a list one code {#mailing}

Lumo brings a list, and asks for {{batch_codes}}, one for each customer. The job takes a while, and its server can die in the middle.

> Think first: The job dies halfway through the list. How does it carry on without giving anyone two codes, or none?

Starting again from the top gives a second code to everyone already served. So the job must know where it got to.

First, save the list, so it can't change under the job. Then cut it into chunks of {{chunk_codes}}. For each chunk, one transaction draws the codes, writes a row for each customer, and marks the chunk done.

{{figure: chunks@first-run}}

The rows and the mark go in together, or not at all. So half a chunk can't stay behind. The mark is a **checkpoint**: a saved note of how far a job has got. After a crash, a new server starts at the first chunk not marked done.

{{figure: chunks@after-a-crash}}

The database takes one code for each customer in a campaign, so a customer who is on the list twice is skipped. And if a random code already exists, it's refused, and we draw another.

Only then does a separate mail sender send the mails, reading the codes from the rows. The mail provider may take a mail just before the sender dies. Then that customer gets the mail twice, and both mails show the same code.

| Option | Verdict |
|---|---|
| Make a code as each mail goes out, and save it after | Breaks: a crash in between leaves a customer with a code our database has never seen |
| Write the whole mailing in one transaction | Works at a cost: a crash near the end throws every code away |
| Chunks, each marked done with its rows, and mail afterwards | Our pick |

Writing the rows takes about {{batch_time}}. We could go faster, but people are paying while the job runs, and they share the database. The mail takes longer still, at whatever pace the provider allows.

Now millions of people have a code. They open their carts, and every cart asks us if it's good.

## Step 9: Answer carts from memory {#quick-check}

A cart asks again each time it changes, which makes {{check_rate}}. Each check looks up three things: the code, its campaign, and the customer's own limit. That's more than one database can serve.

> Think first: Carts ask far more often than people pay. Which answers may be a few seconds old, and which may not?

{{figure: read-load}}

{{fig:read-load}} shows {{check_reads}} against the {{db_reads}} that one database serves. But a check only looks. The redeem decides. So a check may be a little out of date, and we can answer it from memory.

- **Campaigns.** There are few, and every cart needs them. Each coupon server keeps them all in its own memory, and reads them again every {{full_age}}. It also reads whether each has reached its cap.
- **Codes and customers' limits.** There are many, and each matters to one cart. They go in a **cache**, a fast store in memory that all the coupon servers share, such as Redis. An entry stays for a minute or so.

A cart's first check loads its code and limit from the database, and its next ones find them in the cache. That leaves about {{miss_reads}} for the database. A cached answer takes a few milliseconds. Even one that has to read the database fits easily in our 50.

| Option | Verdict |
|---|---|
| Read from copies of the database | Works at a cost: more machines, for answers that rarely change |
| Mark codes used in the cache too | Breaks: a cache may lose what it holds, and then a spent code is free again |
| Checks from memory, redeems in the database | Our pick |

How bad is an old answer? That depends on which answer it is.

{{figure: old-answers}}

An old yes is put right at Pay. Nothing puts an old no right: the shopper gives up on a good code and closes the page. So before we say no about a single code or a customer's own limit, we read the database. That adds a read for each no, wrong guesses included.

The cost is that a cart can say "20 dollars off" and Pay can say no, before any charge.

If the cache itself is lost, every check would fall back on the database. That's {{fallback_reads}}, all it can serve, with nothing left for Pay. So we let only some of those checks through. The other carts show "we'll check this code when you pay".

Looking is cheap now. Redeeming still goes to the database, and at noon a crowd redeems one code.

## Step 10: Let a crowd redeem one code {#split-count}

NOON15 reaches every phone at noon, and {{hot_redeems}} follow. Each one adds to the same row, the count for everybody. They wait in line for it, and Pay hangs.

> Think first: The crowd sends {{hot_redeems}} for one code, and its count is one row that takes {{row_rate}}. What do we change?

One redeem locks that row for about {{lock_ms}}, until its transaction is saved. So the row takes {{row_rate}}, one after another, and the line grows by {{queue_rate}}.

{{figure: row-load}}

The crowd makes {{rush_writes}} in all, counting two rows an order that step 11 adds. We assume one database takes {{db_writes}}. So the database has room. The one row doesn't.

So give everybody's limit many rows. One count kept in many rows is a **sharded counter**. We cut the cap into {{cap_parts}}, each with its own count and its own share of the {{noon_cap}}.

A redeem picks a part at random, and adds one if that part has room. If it's full, it tries another.

{{figure: parts-of-a-cap@three-parts}}

{{fig:parts-of-a-cap}} has a cap of 6, cut into three parts of 2. Five redeems have landed 2, 2 and 1. The sixth tries the first part, which is full, then the second, also full, and finds room in the third. The seventh finds every part full, and hears no.

{{figure: parts-of-a-cap@nearly-full}}

No part passes its own share, and the shares add up to the cap. So the cap holds, however the crowd falls. Together the parts take {{parts_rate}}, twice what this crowd sends. We want that spare room because random picks don't spread evenly.

Three details make it work:

- The transaction changes the crowd's count last, so it's locked only briefly.
- A redemption remembers its part, so a release gives the use back to the right one.
- A server that finds every part full marks the campaign full in its own memory. From then on it looks only for the order's own row, so a repeated request still hears its yes, and tells new orders no. The other servers learn it when they next read the campaigns.

That's an old no, the kind step 9 warned about. We accept it here. If a use comes back, some shoppers hear no for up to {{full_age}} more. In return, a crowd that's too late stays off the counts.

A bigger machine wouldn't have helped, since the wait is for one row. One count in a memory store such as Redis is fast enough, but after a failure it may give the last uses out again. Go deeper says when that's fine.

The cost of the parts comes near the end, when a redeem may try several before it finds room.

Every limit holds now. But "one for each customer" counts accounts, and an account is free.

## Step 11: Count people, not accounts {#one-person}

Dex opens 40 accounts and uses NOON15 on each of them. To our limit of one for each customer, he is 40 customers.

> Think first: Dex has 40 accounts, so he looks like 40 customers. What could we count that he can't make for free?

{{figure: forty-accounts@by-account}}

An account costs nothing, so count what costs something. To gain from a coupon, Dex must pay with a card and have a parcel arrive somewhere. By the time he presses Pay, checkout knows both.

So a redeem adds two more limit rows beside the customer's: one for the card, and one for the delivery address. They're the same rows as in step 3, in the same transaction, given back the same way.

- **A card gets one use,** like a customer. We never see the card's number. We know it by its **card fingerprint**, an id the payment provider gives it, the same whichever account the card is typed into.
- **An address gets {{address_limit}},** because families and flatmates share one. We put it in one standard form first, so "Flat 4" and "#4" count together. Thousands of real customers share a pick-up point, so we don't count those.

{{figure: forty-accounts@by-card-and-address}}

Dex's 40 accounts share 5 cards and one address. The cards alone would stop him at 5 uses, and the address stops him at {{address_limit}}. That's 45 dollars, not 600.

To take more, he needs new cards and more addresses. At a pick-up point only the cards hold him, so there he gets 5.

Mara, an honest shopper, may switch cards after a decline. Checkout tells us about the new card before charging it. In one transaction, the new card's count goes up, the old card's goes down, and the redemption records the change. If the new card has had its use, she hears no, and nothing is charged.

| Option | Verdict |
|---|---|
| One use for each network address | Breaks: a whole office shares one, and Dex can change his in a second |
| Ask for an identity document | Works at a cost: it nearly ends farming, and most customers leave rather than show one for 15 dollars |
| One for each card, a few for each delivery address | Our pick |

This limits farming, and doesn't end it. Someone with many cards and many addresses still gets through. The same card saved in a phone wallet can look like a different card. And in a shared house, a fourth real customer hears no, and support has to let them through.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is a mailing.

{{figure: flow-mailing}}

The second is Mara's order. She typed NOON15 a minute ago, for one cushion. Now she adds a second, so her cart asks again.

{{figure: flow-order}}

If checkout never sends that confirm, the sweeper asks it how the order ended.

Everything that decides who gets money lives in one database. What sits in memory only makes carts fast, and all of it can be lost without giving a cent away.

Redemptions also need two indexes, side lists that find rows by something other than their key. One goes by code, to see which order holds it. The other goes by state and time, for the sweeper.

{{figure: stores}}

## In the interview {#interview}

Get one code right before you talk about scale. The interviewer will push hardest on the tie, the declined card and the crowd. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the kinds of codes, strict caps, what a cancelled order does |
| 10 | Steps 1 to 3: offers and codes, one statement that decides, every limit or none |
| 10 | Steps 4 to 6: repeated requests, a declined card, a silent checkout |
| 8 | Steps 7 and 8: codes nobody can guess, and a mailing that survives a crash |
| 12 | Steps 9 to 11: carts from memory, the crowd at noon, one person with many accounts |

Do each sum when it decides something. Here that's the guesses against the length of a code, the checks against one database, and the crowd against one row.

Expect a push on one of these. Each is answered under Go deeper.

- The database dies just after a redeem. Is the code spent?
- Why not keep the cap in Redis?
- A shopper uses two codes on one order.
- An item comes back. How much do you refund?
- Lumo wants to stop a campaign right now.

What each level should show:

{{levels}}

## Recap {#recap}

We started with two people and one code, and fixed what could go wrong around it.

1. A code points to a campaign, and our server works out the price.
2. Two orders at once: one statement asks and marks together.
3. Two limits at once: every count changes, or none does.
4. A lost reply: the same order id gets the same answer.
5. A declined card: reserve first, then confirm or release.
6. A silent checkout: ask how the order ended.
7. A guessing script: codes too rare to find.
8. A crash halfway through a mailing: rows and their mark, one chunk at a time.
9. Busy carts: answer from memory, but never say no from memory alone about one person's code.
10. A crowd on one count: many rows, each with a share of the cap.
11. One person with many accounts: count cards and addresses too.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### When the database or the service is down {#failover}

A redeem must outlive the machine that took it. So the main database sends each change to a second copy in another building, called a replica, and answers only once that copy has it.

{{figure: copy-first}}

In {{fig:copy-first}}, the main database dies before its yes arrives. The second copy takes over, usually within a minute. Checkout asks again with the same order id, and finds its saved answer there. If the main one had answered first and copied later, the last few redeems would be gone, and their codes free again.

Waiting for the copy is most of the {{lock_ms}} that a count's row stays locked. That's the price of not losing a spent code.

If that copy is down or slow, every redeem waits with it. So keep two copies, and answer when either one has the change. If the main database dies, the copy that has more of the changes takes over.

Until the copy takes over, nobody can redeem. Checkout waits {{redeem_wait}}, asks once more, then gives the shopper a choice: pay the full price now, or keep the cart for later. Paying full price is a new order with a new id, and the old one is cancelled. So if the first redeem did get through, its code comes back.

### Keeping the cap in memory instead {#count-in-memory}

A store such as Redis can check and add in one step, far more often than a row in a database can change. It's a fair answer, if you say what it costs.

The count and the redemptions are now two records. A crash between them leaves a use counted that no order has. And a copy of the store usually runs a moment behind. When it takes over, it has missed the last few uses, and gives them out again.

You can repair the count from the redemption rows, a little later. If a shop can live with going over by a few, that's the simpler design. Lumo said no.

### Two codes on one order {#two-codes}

Each campaign says which others it may join. Say SPRING10 and Ines's code go together. 10% off the lamp and then 20 dollars off comes to 52 dollars. The other way round, it's 54. So pick a rule, such as percent first.

Then reserve both or neither, in one transaction. A redemption is now keyed by the order and the code, and a release names both codes.

Two such orders can each lock the row the other one needs next. That's a deadlock. The database notices after a while and undoes one of them, and that shopper waits at Pay for a second try.

{{figure: crossed-locks}}

If every redeem takes its rows in the same order, one of them waits and the other goes on. First come the rows that few people share: the code, the customer, the card and the address, one campaign after another. The crowds' parts come last, in the same order of campaigns.

### Cancelled orders and returns {#returns}

A paid order can be cancelled before it ships. The use then comes back.

Our row may still say reserved, if the confirm was late or lost. So a release works from reserved or from used, and lowers the counts once. Released is final: a second release changes nothing, and nor does a late confirm.

A return after shipping doesn't give the code back, but how much money does? Mara buys a lamp and a vase with 20 dollars off, then returns the lamp. If Lumo refunds the full 80 dollars, she has paid nothing for the vase.

{{figure: split-refund}}

So share the discount over the items by price when the order is made, and save each share with it. The lamp carried 16 of the 20 dollars, so she gets 64 back. Cents that don't divide go to the last item, so the shares always add up.

### Stopping or changing a live campaign {#change-campaign}

Lumo typed 50% where it meant 15%, and wants to stop now. Carts read campaigns from memory, so for up to {{full_age}} they still show the offer. But a redeem reads the campaign from the database, inside its transaction. So a stop holds at Pay from the moment it's saved.

Orders already reserved keep the price they were promised.

Raising a cap adds to the shares of the parts. Lowering one takes from them, and no part's ceiling can go below its own count. So the new cap may land a little higher than asked, and the shop's screen should say so.

### Finding farms afterwards {#find-farms}

Limits stop the cheap tricks. A careful farmer uses twenty cards and seven addresses, and passes them all. That shows up later, when you put many orders side by side.

{{figure: linked-accounts}}

A job runs every few hours, and links accounts that share a card, an address or a device. Two people at one address, each with their own card and phone, look like a family. Five new accounts with a card each, all used from one phone, are worth a look before the parcels ship.

A farm loses its discounts, not its orders: each buyer may pay the full price or cancel. Count how many held orders turn out to be real customers, and loosen the rules when that number climbs.

Cards and addresses are personal. Store them only as keyed hashes, scrambled with a secret so that equal ones still match, and delete them some weeks after the campaign ends.

### More than one database, or region {#more-databases}

By our numbers, one database has room. If many shops shared the service, split it by campaign. A campaign's codes, counts and redemptions then live together, so a redeem is still one transaction on one machine. The first characters of a code can say which.

Two codes from two databases can't share a transaction. Reserve one, then the other, and release the first if the second says no.

With a region in Europe and one in America, give each its own parts of the cap.

{{figure: two-regions}}

Each region then decides without asking the other. When one runs low, an empty part moves: it's taken off one side first, then added to the other. A crash in between leaves that part unused, never counted twice.

A single code still lives in one region. So does each customer's limit, and each card's and address's, or one card would get a use on both sides. So some redeems must cross the sea.
