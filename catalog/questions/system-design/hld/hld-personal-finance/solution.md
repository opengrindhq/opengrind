## The question {#question}

Maya has a card at one bank and an account at another, and she wants one app for both. It brings in what she buys, sorts it into categories, and keeps a monthly budget for each. It also shows two years of trends. Design it.

{{figure: question}}

Here's one problem to keep in mind. Maya has $300 for eating out in June, and she has spent $220. On 12 June she pays for dinner at Olive Table. The bank first shows $50, then $60 two days later, once the tip is in.

{{figure: two-lines}}

An app that adds up every line says $330 of $300. She had one dinner, and she isn't over budget. Which line should go, and how does the app know? Step 6 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Do we connect to every bank ourselves? | No. A data provider, such as Plaid, puts one API in front of the banks. Take it as given. |
| Can the app move money? | Never. It only reads. |
| How fresh must a budget be? | Within {{fresh_min}} of the bank telling us. The bank itself can take days to settle a purchase. |
| How many people, and how much do they buy? | {{people}}, with {{links_each}} each and about 100 purchases a month. |
| How far back do trends go? | Two years. One currency is enough for now. |

So the app must do four things:

- Link a bank or card account, and unlink it.
- Bring in each purchase once, and follow the bank's later corrections.
- Put each purchase in a category, and let its owner change it.
- Show each month's budgets and two years of trends, and warn when a budget reaches 90%.

It must also open at once, even while a bank is down. And a stolen copy of our database must give away no way into a bank, and no merchant names.

We're not building bill payments, investments, loans, or budgets shared by a household.

Two words before we start. A bank calls each line a transaction. We'll say *purchase*, and a refund is a purchase below zero. And "the bank" means the bank with its data provider in front.

## The numbers that matter {#numbers}

Three sizes decide something here.

Everyone together makes {{new_purchases}}. One database can save that many, so speed isn't the problem. Being right is.

One person's month is about {{month_rows}}, few enough to add up again after every change (step 9).

Two years of everyone's purchases take {{stored_bytes}}, more than one database should hold (step 10).

{{all-numbers}}

## Step 1: Show what's left in a budget {#one-table}

Maya wants to know how much of her $300 for eating out is left this month. Start with the least that answers her.

> Think first: What's the least we need to store to show what's left of Maya's eating-out budget?

Keep two tables. One has a row for each purchase: whose it is, the day, the merchant, the amount and a category. The other has a row for each budget. For now, Maya types her purchases in and picks each category herself.

{{figure: budget-table}}

When she opens the app, one query adds up June's rows for eating out.

```sql
-- what Maya has spent on eating out in June
SELECT SUM(amount_cents)
FROM purchases
WHERE person = 'maya'
  AND category = 'Eating out'
  AND day BETWEEN '2026-06-01' AND '2026-06-30';
```

The three rows for eating out in {{fig:budget-table}} come to $220, so she has $80 left. Amounts are whole cents, because fractions of a dollar can pick up small rounding errors in a computer. A refund is a row below zero, so the same sum handles it.

Why not just keep one number, what she has left? If she types one purchase wrong, nothing says what that number was made of, so she can't find it and fix it.

The cost is the typing. Nobody types in a hundred purchases a month, and the bank already has them.

## Step 2: Link a bank without its password {#link-bank}

The purchases are at the bank, behind Maya's sign-in. We need a way in that she controls.

> Think first: The purchases are behind Maya's bank sign-in. How do we get to them?

The tempting answer is to ask for her bank password and sign in as her. Encrypting the password doesn't save us. We'd have to decrypt it to use it, so a break-in still gives it away. Whoever has it can do all she can, including move money.

So send her to the bank's own page. She signs in there and agrees that we may read her purchases. The bank then gives us an **access token**: a long secret that stands for "may read this account". The standard for this exchange is **OAuth**, a set of agreed steps for letting one app into an account at another without the password.

{{figure: sign-in}}

We never see her password. The token can't move money. And she can cancel it at the bank without changing her password, or anything else.

When she opens the app, our server uses the token to fetch her purchases, and the typing is over. A new row arrives with no category, so for now she still picks one.

The cost: we now hold a secret for every linked bank. It can only read, but it can read everything, and step 11 comes back to that. A token can also expire, so now and then she signs in again.

And every time she opens the app, she waits for her banks to answer.

## Step 3: Open the app without waiting for a bank {#pull-ahead}

Maya opens the app. One bank answers in a second. The other is down for the night, so her budget doesn't load.

> Think first: One of Maya's banks is down when she opens the app. What should she see?

She should see her budget, from the last time we heard from each bank. So keep our own copy, and fetch before she asks.

{{figure: two-opens}}

A sync worker does the fetching. It's a program that runs in the background and visits each linked bank on a schedule, say every hour. It saves what's new in our table. The app reads only our table, as on the right of {{fig:two-opens}}.

The worker shouldn't read two years of purchases each time. So it asks the bank, "what changed since last time?" The answer ends with a **cursor**, a bookmark for how far down the bank's list of changes we've read. We save it, and send it with the next pull.

We could still ask the banks when she opens the app, with a short time limit. But then one bank's purchases are missing, and her budget looks better than it is.

So the cost is age. What she sees can be an hour old, and it gets older while a bank is down. The app says so, bank by bank: "updated 40 minutes ago".

But is an hour the right wait?

## Step 4: Pull when something changed {#on-notice}

A budget should be right within {{fresh_min}} of the bank having news. A pull every hour can be an hour late.

> Think first: Pulling every hour mostly finds nothing. How do we pull less, and still be fresher?

Pulling every few minutes isn't the way out. Even once an hour, every link together makes {{hourly_pulls}}. And at least {{empty_share}} of those find nothing new, since a link changes only a few times a day.

So let the bank tell us. A **webhook** is a call that the bank's server makes to ours when an account has something new. It goes to a small server of its own, the notice receiver, which does three quick things:

1. It checks that the call really comes from the bank, by the signature on it: a code that nobody else can make.
2. It puts the link's id on a queue, a waiting line of work that keeps each item until it's done.
3. It answers the bank.

A sync worker takes the id from the queue, and pulls as before. It takes the id off the queue only once the purchases are saved.

{{figure: pull-day}}

{{fig:pull-day}} shows one link over a day. Pulling every hour finds the bank's news twice, both times late. Pulling on a notice finds it at once.

Why not put the purchase in the notice, and save it from there? Then a lost notice would be a lost purchase. And two notices in the wrong order would leave the older amount. Our notice is only a nudge, so a repeated one costs an extra pull and nothing else.

Notices do get lost, though. If we trusted them alone, a purchase could stay missing until the next one happened to come. So the schedule from step 3 stays, and puts each link on the queue once a day anyway. A lost notice then makes a purchase late by a day at most.

Notices also come in a rush, since banks settle purchases overnight. If every link had one in the same {{rush_hours}}, that's {{night_pulls}}, still about a quarter of hourly pulling. The queue holds the rush while the workers catch up.

Now a notice, the daily pull and a retry can all bring the same purchase. And two pulls of one link can overlap. We'll take the repeat first, and the overlap in step 9.

## Step 5: Save the same purchase twice, count it once {#same-twice}

A worker saves the $50 dinner, then crashes before it saves the cursor. The queue hands the link to another worker. It pulls from the old cursor, and saves the dinner again.

> Think first: The worker crashes after saving the dinner and before saving the cursor. How do we stop the dinner counting twice?

Maya sees two dinners and picks Eating out for both. Her budget reads $320 of $300.

Matching on the day, the merchant and the amount looks like a fix. But two $4 coffees from one shop on one day would become one. We need something that names one purchase and no other.

The bank has that: it gives every purchase an id, and the pending dinner is `p-81`. So the table allows one row for each pair of account and bank id. The worker says "insert this, or update it if it's already there".

```sql
INSERT INTO purchases (account, bank_id, day, merchant, amount_cents, state)
VALUES ('maya-card', 'p-81', '2026-06-12', 'Olive Table', 5000, 'pending')
ON CONFLICT (account, bank_id)
DO UPDATE SET amount_cents = excluded.amount_cents, state = excluded.state;
```

{{figure: save-again}}

On the right of {{fig:save-again}}, the second save writes $50 over $50, and nothing changes. The save is now **idempotent**: doing it twice leaves the same result as doing it once. The update also leaves the category alone, so what Maya picked stays.

A correction under the same id now works too, since the update brings the new amount.

Be careful how much this covers. It makes the *same* page safe to save twice. An older page that lands after a newer one is a different problem, and step 9 stops it.

We could also save the rows and the cursor together, all or nothing. That's right for this crash, and step 9 does it. But a bank sometimes starts its list over, and sends every purchase again. Those repeats come on a new page with a new cursor, so only the key catches them.

It costs a quick lookup by key on every save. And we now lean on the bank to keep its ids steady. Often it doesn't.

## Step 6: Follow a purchase when its id changes {#new-id}

On 14 June, the bank swaps the pending dinner, `p-81` at $50, for the final one, `t-204` at $60. To our key, that's a second purchase. This is the $330 from the start.

> Think first: The dinner comes back as `t-204` for $60, and `p-81` is gone. What should happen to our row?

A card purchase starts as a **pending transaction**: the bank has approved it, but the amount isn't final. A day or more later it's *posted*, which means final. The posted one often has a new amount and a new id.

The bank's answer usually says so: `p-81` is gone, and `t-204` replaces it. So give each purchase a row id of our own that never changes. The bank's id becomes a value in that row. It's still unique for the account, so step 5 still holds.

{{figure: dinner-row@new-id}}

The worker finds the row that holds `p-81`. It changes the bank's id, the state and the amount. In {{fig:dinner-row}} it's row 7 all along, so there's one dinner, and what Maya added to it stays. Her total goes from $270 to $280.

Three cases need a rule.

- A pending purchase can go with nothing in its place. A hotel's hold is one: money set aside, then let go. Mark the row removed, and leave it out of every sum.
- A dinner on 30 June can post on 2 July. The row keeps the day she paid, in her own time zone, so the dinner stays in June.
- A bank that starts its list over may send `p-81` again. No row holds that id now, so step 5's insert would add a second dinner. So row 7 keeps its old ids in a list, and the worker checks those lists before it inserts. If `p-81` was replaced, it skips the line.

| Option | Verdict |
|---|---|
| Ignore pending purchases | Works at a cost: right in the end, but the budget runs days behind her spending |
| Delete the pending row, and insert the posted one | Works at a cost: the sum is right, but her category and her note go with the old row |
| Keep our own row, and change the bank's id in it | Our pick |

This needs the bank to say which pending purchase a posted one replaces. Most do. Go deeper covers the ones that don't.

One thing is still done by hand. The budget is right only because Maya picked every category herself.

## Step 7: Put each purchase in a category {#guess}

Take the same dinner again, as it first arrives. The bank's line reads `OLVTBL 0042 SF`. No budget is called that, and Maya won't sort a hundred of these a month.

> Think first: All we get is `OLVTBL 0042 SF` and a number for the kind of shop. How do we choose a category?

Guess, from the surest clue to the weakest.

1. Clean the line up: drop the shop's number and the city, so `OLVTBL 0042 SF` becomes `OLVTBL`. Look that up in a table of known shops, which gives each one a proper name and a category.
2. If it isn't there, use the **merchant category code**. That's a number the card network gives each shop for the kind of business it is.
3. If there's no code either, ask Maya: show "Needs a label". It still counts as spending, but in no budget.

{{figure: clues}}

Olive Table isn't in our table yet. It sells pasta and oil at the front, so its code says it's a grocer. The dinner goes under Groceries. That's wrong, but it's a fair guess.

The sync worker does this as it saves each row. The table of shops fits in its memory, so guessing needs no service of its own.

One more category matters: *Transfer*. Moving money between her own accounts isn't spending.

Could a language model do it all? It reads messy names well. But it costs a call each time for shops we've already seen, and it sends her purchases to one more place. It suits a slower job better: naming new shops for the table.

Some guesses will be wrong, and a wrong guess moves money between budgets. So Maya has to be able to fix one, and it has to stay fixed.

## Step 8: Keep the label Maya chose {#her-label}

Maya moves the pending dinner to Eating out. Two days later it posts at $60. The worker saves the row, and guesses again: Groceries. Eating out drops back to $220, and her fix is gone.

> Think first: Maya fixes the dinner's category, and the next pull undoes it. How do we make her fix stick?

The trouble is one field with two writers. So split it by who owns it.

{{figure: dinner-row@her-label}}

The bank's facts and our guess go in fields that only the sync worker writes. Her choice goes in a field that only Maya writes. This is a **user override**: a value she chose, kept apart from ours, that always wins. The app shows hers if she set one, and the guess if she didn't.

Now the amount goes from $50 to $60, the label stays Eating out, and her total is $280.

Maya may also say "always for Olive Table". That saves a rule of her own. The worker writes that rule's answer in a third field. To show a label, look in this order, and stop at the first one that's filled in:

1. Her choice for this purchase.
2. Her rule for this shop.
3. Our guess.

Two shortcuts look simpler. We could stop updating a purchase once she has edited it, but then the dinner stays at $50 for good.

Or we could guess only once, when the row is first saved. But that's still one field. When our table learns that Olive Table is a restaurant, nothing says which old labels are guesses we may change, and which are hers.

With separate fields, we can. A job, called a backfill, goes back over the old rows, one person at a time. It rewrites the guess, never her choice. A new rule of Maya's starts the same job over her own rows, and fills in the rule's field.

It costs a second field, and every screen and sum must use the same order. And her labels exist nowhere else: a recent purchase can be pulled from the bank again, but they can't.

So far, the app adds rows up only when Maya looks. If a budget runs out while the app is closed, nobody notices.

## Step 9: Update the budget on every change {#re-add}

Maya wants a warning when a budget reaches 90%, even with the app closed. So we must know the total without her asking.

> Think first: The dinner changes from $50 to $60. Do we add $10 to the saved total, or add June up again?

Work the totals out when a purchase changes, and save them. Keep one for each person, month and category, with or without a budget.

There are two ways to change a saved total. One adds the difference: the dinner went from $50 to $60, so add $10. The other forgets the old total, and adds June's rows up again.

{{figure: two-ways}}

Both work in the first two lines of {{fig:two-ways}}. But each kind of change needs a sum of its own: a new amount, a moved label, a removed purchase. One bug that sends the $10 to our guess instead of Maya's label leaves the total wrong. It stays wrong until someone notices.

Adding up again needs no history, so that's what we do. A total is **derived data**: it's worked out from the rows, so it can always be made again from them. And a month of one person's purchases is about {{month_rows}}, which takes milliseconds.

Now the overlap from step 4. A slow worker could write its old $50 over the new $60. Or it could bring `p-81` back as a new row, after row 7 became `t-204`.

So a save first locks Maya's row, which makes her saves take turns. Then it checks the cursor, which catches an old page. All of it is one database transaction, which saves all of its changes or none:

```sql
BEGIN;
-- one save at a time for Maya
SELECT 1 FROM people WHERE id = 'maya' FOR UPDATE;
-- only if the cursor is still the one this pull began from
UPDATE links SET cursor = 'c7' WHERE id = 'maya-card' AND cursor = 'c5';
-- no row changed? Another pull got here first: ROLLBACK, and pull again

-- save the page's purchases, then add up each month they touch
COMMIT;
```

Without the lock, her two banks could save at once, and each add up June without the other's new rows. With both checks, the saved totals always match the saved rows.

When Maya changes a label, the app server does the same: it locks her row, saves her choice, and adds up again. So does the backfill from step 8, for each month it changes. It sends no warnings about past months.

Trends come from the same totals. For each category, the app reads at most {{months_kept}}, one row a month.

{{figure: month-totals}}

A late correction adds up its own month again. In {{fig:month-totals}}, a hotel dinner from 30 May posts in June, $18 higher. So May goes from $245 to $263, and June doesn't move.

If a total reaches the warning line, a warning is saved with it, and a small sender delivers it.

It costs about a hundred rows read to change one. A finished month can also still move. And a new link brings two years at once. The worker saves it a page at a time, adds up each month once per page, and warns only about the current month.

All this works for Maya. Next, everyone else's rows have to fit.

## Step 10: Fit everyone's purchases {#split}

Two years of purchases for {{people}} take {{stored_bytes}}. We'd like one database to hold about {{db_comfort}}, so that a broken one can be copied to a new machine in a few hours.

> Think first: The rows no longer fit one database. What do we split them by?

{{figure: sizes}}

{{fig:sizes}} shows the gap. The size is the reason to split. The load isn't.

Split the rows by person, over {{shard_count}}. Each one is a **shard**: it holds some of the people, and everything of theirs. For Maya, that's her purchases, labels, rules, budgets, totals and cursors.

{{figure: by-person}}

Every screen and every save is about one person. So each one still touches one database, and step 9's save works unchanged. The other splits in {{fig:by-person}} lose something:

| Option | Verdict |
|---|---|
| Split by month | Works at a cost: her cursor and the row we lock belong to no month, so they're on another database than June's rows, and one database transaction can't cover a save. Old months also sit idle |
| Split by bank | Works at a cost: Maya's June is on two machines, so one database transaction can't save a purchase and her total |
| Split by person | Our pick |

Each shard holds {{shard_bytes}}, which leaves room to grow. To add a shard, move some people to it, a small group at a time.

Two parts come with the split. The first is a small lookup database. A notice names a bank link, not a person, so one table says whose link it is. Another says which shard each person is on, so people can move.

This database has a standby, a copy ready to take over, and servers remember its recent answers. If an answer is out of date, that shard has no row of hers to lock, so the server looks again.

And each shard has two standbys of its own. A save counts only once one of them has it too. Maya's labels can't be pulled again, so we can't afford to lose even the last few seconds.

A question about everyone now has to visit every shard, such as "how much goes on eating out?" Those run on a nightly copy, never on the live databases.

But look at what we now hold. These databases and their backups hold what {{people}} buy, and a way into each of their banks.

## Step 11: Make a stolen copy useless {#own-key}

Someone copies one of last week's backups. It holds bank tokens, and it says where a great many people eat, shop and see a doctor.

> Think first: Someone walks off with a backup. What should they be able to read?

Encrypting the disks isn't enough. It stops a stolen disk, and we do it too. But a backup made through the database comes out as plain rows, and so does anything read by someone with a login. So lock the data itself.

| Option | Verdict |
|---|---|
| Lock everything with one key | Works at a cost: the copy is useless without the key, but one leaked key opens everyone |
| A key per person, locked by a master key | Our pick |

Maya's merchant names and notes are locked with a key of her own. Her key is itself locked, with a master key. The master key lives in a key service, a separate system that uses keys for us and never hands them out. Cloud providers offer one, usually called a KMS, for key management service.

Locking the data with one key, and that key with another, is called **envelope encryption**.

{{figure: locked-row}}

Her locked key sits in a small key store, apart from the shards and their backups. So a stolen backup holds locked names, and no key.

To show Maya her purchases, a server does three things.

1. It gets her locked key from the key store.
2. It asks the key service to open it. The service opens keys only for the servers that need them, and logs every request.
3. It opens her merchant names, keeps the key in memory for a few minutes, then forgets it.

Two other things move out of the shards. Bank tokens go to a token vault, a store that only the servers talking to banks can read. They're locked under the key service too, so a stolen copy of the vault is useless as well. And her name and email live apart from her purchases, which carry only a random person id.

This has real costs.

- The database can't search locked names, so our server opens her rows and looks through them. Two years is {{person_rows}}, so that's fine. The backfill from step 8 reads names the same way.
- Amounts, days and categories stay plain, so the database can add them up. A thief still sees those, against a random id.
- "How common is Olive Table?" can't be answered from locked names. So when the worker saves a new row, it also adds one to a count for that shop, with no person in it. The count is approximate, since a retry can add twice.
- If her key is lost, her names and notes are gone. So the key store has a standby that must confirm each new key, and backups of its own.
- If the key store or the key service is down, new purchases wait in the queue. The app still shows totals, amounts and categories, with the names hidden.

And a break-in to a *running* server can still see whatever that server may open. That's why key requests are limited, and a sudden jump in them raises an alarm.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is a new purchase on a normal day: a sandwich from Corner Market.

{{figure: flow-purchase}}

If anything fails before the last line, nothing is half saved, and another worker takes the link. In the second flow, Maya puts the lunch where she wants it.

{{figure: flow-label}}

Here's what each store keeps, and what could be made again if we lost it.

{{figure: stores}}

What Maya made herself, and her key, exist nowhere else. That's what the standbys and the backups are for.

## In the interview {#interview}

Spend your time where the interviewer will push: repeats and changed ids, who owns a label, and how a total stays right. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: who talks to the banks, how fresh, read-only, how many people |
| 8 | Steps 1 to 3: rows, a read-only token, our own copy |
| 12 | Steps 4 to 6: notices, repeats, an id that changes |
| 12 | Steps 7 to 9: the guess, her label, totals that match the rows |
| 8 | Steps 10 and 11: split by person, and lock what would hurt |

Say early that the load is small, and that being right is the hard part. Then take one purchase through every change.

Expect a push on one of these. Each is answered under Go deeper.

- Two workers pull the same link at once. What happens?
- The bank never says what replaced the pending purchase. Now what?
- She pays her card bill. Is that spending?
- Can she get the same warning twice?
- One bank is slow. Does everyone wait?
- She deletes her account. What about the backups?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one dinner from the card to the budget. Each part is there because something happened to it.

1. It had to be stored: a row for each purchase, never just what's left.
2. It had to be fetched: a read-only token, our own copy, and a pull when the bank says so.
3. It came twice: one row for each bank id.
4. Its id and amount changed: a row id of our own, with the bank's id as a value in it.
5. We guessed wrong, and Maya fixed it: a field for our guess, and one for hers.
6. It moved a total: add the month up again, in the same database transaction, and refuse an old page.
7. It wasn't alone: split by person, so all of Maya's data stays together.
8. It's private: a key per person, tokens in a vault, and keys kept away from the backups.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Two pulls at once {#two-pulls}

Step 9 saves a page only if the cursor is still the one its pull began from. Here's that check at work.

{{figure: late-worker}}

The slow worker asked first, got the pending dinner, and stalled. Meanwhile the dinner posted, a notice came, and a second worker pulled and saved. When the slow one wakes, the saved cursor has moved on, so its whole page is refused. Refusing a save once another worker has moved past it is called **fencing**.

The refused worker throws its page away, and pulls again from the cursor that's saved now. So nothing is missed either. If the slow one had saved first, its page would still have been the next one, and the quick one would be refused instead.

The lock on Maya's row does a different job. Her two banks have two cursors, so the check never stops one because of the other.

Hold the lock only for the save, for milliseconds. Never hold it while waiting for a bank, or a slow bank would keep Maya from changing a label.

### When the bank doesn't say what replaced what {#no-link}

Some banks drop `p-81` and send `t-204`, with nothing to connect the two.

First, get the sum right, which needs no guess. Such a bank sends its pending purchases as a full list. Treat that list as the whole truth: a pending row that's no longer on it is marked removed. The dinner is then there once, as `t-204`, and the total is $280.

Then try to save her label. Look for a removed pending purchase from the same merchant, a few days earlier at most. The amount helps, but a tip changes it, so allow the posted one to be somewhat higher where tips are normal. If exactly one row fits, change that row, as in step 6, and her label stays.

If two fit, say two dinners at Olive Table in one week, don't choose. Save a new row, let the guess label it, and offer her old label as a one-tap suggestion.

### Maya links the same bank again {#link-again}

Maya gets a new phone and links her card's bank a second time. The bank gives the account a new id, and new ids to its purchases. Our key has never seen them, so two years come in twice.

So check when she links, before pulling anything. Compare the bank, the type of account and its last four digits with the accounts she already has. If one matches, ask her: "Is this the card you linked before?"

If she says yes, keep the old account, and give it the new token. Now two years of purchases overlap, so match the old rows and the new ones by day, amount and merchant. When several look the same, such as two coffees, pair them up in order. Each old row takes its new bank id, and her labels never move.

### Money that isn't spending {#not-spending}

Maya pays her card bill from her bank account. The dinner was already counted when she bought it. If the bill counts too, her trends show it twice.

{{figure: card-bill}}

The two sides have the same amount, opposite signs, and days close together. When both accounts are linked, pair them and label both *Transfer*. When only the card is linked, the payment arriving on it is a transfer too.

When only the bank account is linked, we never saw the dinner. The bill is the only trace of what she spent, so it counts, under "Card payment". Tell her that linking the card would show what's in it. If she does, the bills whose purchases we now have become transfers.

A refund counts in the month it arrives, as a row below zero. We could move it back to the month of the purchase, but then a finished month changes under her for something that happened today.

### Warn her once {#warn-once}

When Maya moves the pending dinner to Eating out, the total reaches $270. That's 90% of $300, so she should get one warning.

Sending it straight away goes wrong both ways. Send before saving, and a crash leaves a warning about a total that isn't there. Save first, and a crash loses the warning.

So save the warning as a row, in the same database transaction as the total. A message saved with the data it's about, and sent afterwards, is a **transactional outbox**.

{{figure: warning}}

The table allows one warning row for each budget, month and warning line. So the total can cross 90% as often as it likes. If the pending dinner drops out and comes back, the second crossing finds the row and adds nothing.

One repeat is left. If the sender stops after it sends and before it marks the row, the warning goes out again. We'd rather send twice than never. And the phone can hide most repeats, since both carry the same id.

### A bank that's slow, down or wants Maya back {#slow-bank}

One large bank slows down on a busy evening. If every worker is waiting for it, nobody's purchases arrive.

So limit how many pulls run against one bank at a time. Past the limit, its links wait in a line of their own, and the workers move on to other banks.

Each wait has a number.

- A link should wait in the queue for {{queue_wait_min}} at most. That's a target: when waits get longer, we add workers.
- A worker has {{lease_min}} for the whole job. Then the link goes back in the queue for another.
- A bank has {{pull_limit_s}} to answer a pull.

So even when the first worker dies and the link waits a second time, a budget is right in {{worst_wait}}, inside the {{fresh_min}} we promised. A bank that doesn't answer is outside that promise, and the app says how old its data is.

After a failed pull, wait before trying again, and double the wait after each failure. That's **exponential backoff**. When the bank returns, all its links are due at once. Spread them out, or we'll knock it over again.

If one link fails {{max_tries}} in a row while its bank is fine, set it aside and alert an engineer.

An expired token is different, because no retry will fix it. Stop pulling that link, and tell Maya: "Sign in to your bank again." Everything already saved stays, and the new token carries on from the same cursor.

### Unlink a bank, or delete everything {#forget-me}

When Maya unlinks a bank, do three things in order.

1. Mark the link closed on her shard. Step 9's save also requires the link to be open, so a pull that's already running is refused.
2. Delete that bank's purchases, or keep them if she wants her history, and add up her months again.
3. Cancel the token at the bank, then delete ours. If the bank is down, keep trying in the background. Nothing she sees waits for it.

Deleting everything does this for each bank, then deletes her rows, her name and email, and her key. Backups are the hard part. We can't pick her rows out of last week's copy.

{{figure: forget}}

Her names and notes don't need picking out, because they're locked. Once her key is gone, they can't be read by anyone. Deleting data by destroying its key is called **crypto-shredding**.

But the key store has backups too, and they still hold her key. We keep those for {{key_backup_days}}, and backups of her name and email for as long. So that's when her merchant names, and hers, are truly gone.

Amounts, days and categories were never locked. They leave with the last shard backup that holds them, after {{backup_days}}. Tell her both.

Restoring a backup must not bring her back. So keep a list of deleted person ids outside the backups, until the last one that could hold her expires. After any restore, delete everyone on the list again before the store goes back to work.
