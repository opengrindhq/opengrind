## The question {#question}

A bank gives people credit cards. When someone pays at a shop, anywhere in the world, the bank must say yes or no in under a second. Days later the real charge arrives, and once a month the customer gets a bill. Design the backend behind all of that.

{{figure: question}}

Here's one account to keep in mind. Elena and Tom share it. They have two cards and one limit of 1,000, and they owe 600.

On Friday Elena's dinner is approved for 80. On Sunday the restaurant charges 92, the dinner and a tip.

In {{fig:question}} it's Saturday, in between. How much can this account still spend? Step 1 answers it, and step 5 closes it.

## What we're building {#scope}

Ask before you design. These answers shape the design.

| You ask | They say |
|---|---|
| Who talks to us when a customer pays? | The card network. It passes on the shop's question. It gives each purchase an id, and puts that id on everything that follows. |
| How long do we have to answer? | Aim for under {{answer_target}}. The network waits {{network_wait}}, then tells the shop no, and sends us a second message to call the purchase off. |
| If we're down, may the network approve for us? | No. Without our answer, the purchase is declined. |
| Can the final charge differ from what we approved? | Yes, with a tip or a tank of fuel. Pay it, even past the limit. But never approve past the limit. |
| Can the same message or charge reach us twice? | Yes. A question sent again keeps the purchase's id. Each final charge also has an id of its own, and keeps it. |
| Does each card have its own limit? | No. A family can hold several cards on one account, with one limit. |
| Who decides whether a purchase looks like fraud? | Another team's service gives a score. Ask it, but don't wait long. |

So we're building five things:

- Approve or decline purchases, never past the limit.
- Turn approved purchases into charges, each recorded once.
- Match those charges with the money the network takes.
- Bill every customer each month.
- Carry a disputed charge to its end.

An approval must survive the loss of a machine. Any bill must be explainable years later, charge by charge.

We're not building the fraud score, account opening, rewards or several currencies. Amounts arrive in the account's currency.

## The numbers that matter {#numbers}

We assume {{purchases_per_day}}, on {{accounts}}. Four sums from that decide something later.

- One account sees {{purchases_per_account}}. It's quiet, so its purchases can wait for each other.
- All accounts together make {{peak_auths}} at peak. One database takes about {{db_txn}}, less than half of that.
- The day's charges arrive in files. Loading them adds {{load_rate}}, nearly as much as the shops at their busiest.
- A year of purchases leaves {{year_bytes}}. That's too much to keep on the busy databases forever.

One more sum is about time. The slowest answer, to the far side of the world and back, takes {{far_total}}. That fits in {{answer_target}}, and step 10 leans on it.

{{all-numbers}}

## Step 1: Approve a purchase that isn't charged yet {#hold}

On Friday the restaurant asks for 80. The real charge comes on Sunday. If we only say yes, nothing remembers the promise, and on Saturday we can promise the same 80 again.

> Think first: The restaurant asks for 80 on Friday and charges on Sunday. What must we save when we say yes?

First, who's who. The shop asks the card network. The network asks us, the bank that gave out the card. We answer yes or no, and no money moves yet.

An approval server takes the question. It checks that the card is real and not blocked. It asks the fraud service, another team's, how risky the purchase looks, with a cap on the wait. Then it finds the account and works out what is free.

If 80 fits, the server saves an **authorisation hold**: room set aside for a purchase that is approved but not charged yet. Then it says yes.

```sql
-- what's free: the limit, less what is owed, less the open holds
SELECT a.credit_limit - a.owed
     - (SELECT COALESCE(SUM(h.amount), 0) FROM holds h
        WHERE h.account = a.id AND h.state = 'open') AS free
FROM accounts a
WHERE a.id = 'family-7';
```

{{figure: account-bar@hold}}

{{fig:account-bar}} shows the account before and after. It started with 400 free. The hold takes 80, so 1,000 - 600 - 80 = 320 is free. That's Saturday's answer.

| When we say yes | Verdict |
|---|---|
| Save nothing | Breaks: the same room is promised again |
| Add 80 to what she owes | Breaks: the charge may come as 92, or never come |
| Save a hold, and count it against the limit | Our pick |

A cache with a timer won't do either. A cache is a fast store in memory. If it restarts, the promise is forgotten.

The cost is room set aside for money that may never be charged. Elena sees 80 as pending, and can't spend it.

But we read what is free, decide, and then save. Two purchases can read at the same moment.

## Step 2: Stop two cards spending the same room {#two-at-once}

Suppose Tom buys a bicycle for 340 in the same second as Elena's dinner. Each server reads 400 free, and each says yes. That's 420 promised out of 400.

> Think first: Both servers read 400 free. How do we make sure only one of the two purchases gets through?

{{figure: two-buyers}}

Reading again just before saving doesn't help. In {{fig:two-buyers}}, neither server has saved yet, so both can still read 400 the second time.

The check and the hold must be one step. So keep the total of open holds in the account's own row, beside the limit and what is owed. Then one statement checks the room and takes it.

```sql
-- in one transaction with the hold's own row
UPDATE accounts
SET held = held + 80
WHERE id = 'family-7'
  AND credit_limit - owed - held >= 80;
-- one row changed: yes. No row changed: no.
```

This is a **conditional update**: one statement that changes a row only if a condition still holds. The database lets one update at a time touch a row. The second one waits, then checks against the new total.

{{figure: one-update}}

Elena's update runs first, and 80 fits in 400. Tom's runs next. It finds 320 free, 340 doesn't fit, and his bicycle is declined. In the other order, Tom gets the bicycle, and the dinner is declined.

| Option | Verdict |
|---|---|
| A lock for the account, in a separate lock service | Works at a cost: one more system in every answer, and a server that stalls can outlive its lock |
| Lock the row as we read it (`SELECT ... FOR UPDATE`), decide, then save | Works at a cost: just as right, but the row stays locked for one more trip to the database |
| One conditional update | Our pick |

The cost: purchases on one account go one at a time. An account sees {{purchases_per_account}}, so two at once is rare. The second waits only as long as one save.

The update is right for each message it sees. But it can't tell a new purchase from a message sent twice.

## Step 3: Count a resent purchase once {#resend}

We approve the dinner, and the connection drops before our yes gets back. The network sends the question again. We hold another 80, and now 160 is set aside for one dinner.

> Think first: The same question arrives twice. How do we know it's one dinner, and what do we answer the second time?

We could look for the same card, shop and amount within a few minutes. But two real coffees in a row look like that too, and one of them would never be paid for.

The network already gives us what we need. The dinner has one id, and every resend carries it. An id like this is an **idempotency key**: it stays the same when a request is sent again, so the work is done once.

Save the id with the hold, in a column that must be unique for the account. Save our answer in the same row. Now the transaction starts by adding that row.

```sql
BEGIN;
INSERT INTO holds (account, purchase_id, amount, state, answer)
VALUES ('family-7', 'D-1', 80, 'open', 'yes')
ON CONFLICT (account, purchase_id) DO NOTHING;  -- the id is here already: add nothing
-- no row added? It's a repeat: send back the saved answer, and stop.

UPDATE accounts SET held = held + 80
WHERE id = 'family-7' AND credit_limit - owed - held >= 80;
-- no row changed? It doesn't fit: in the new row, save 'declined' and the answer 'no'.
COMMIT;
```

{{figure: resent}}

In {{fig:resent}}, the second question finds the dinner's id already there. We change nothing, and send back the saved yes. A no is saved too. Otherwise a resend could turn a no into a yes, once some room comes free.

Two copies can reach two servers at once. The id must be unique, so the database makes the second insert wait for the first. Then it finds the first one's row. Looking the id up first, and adding it if it's missing, would let both copies through.

The cost is one more index, and a row for every question asked, declined ones too. We keep them for months, since a late charge or a dispute can name the id. Step 9 counts what that takes.

But sometimes no charge will ever come, and we still hold the room.

## Step 4: Free the room when no charge is coming {#late-answer}

On Saturday Tom buys a lamp for 50. Our server stalls, and our yes leaves after {{network_wait}}. The network has already told the shop no, and Tom walks out without a lamp. But 50 of his room is still held.

> Think first: The shop was told no, but our hold on 50 is there. How does Tom get his room back? And what if nobody ever tells us?

It happens without any fault of ours, too. A hotel asks for 200 from another customer, as a deposit, and never charges it. That hold would stay open forever.

So a hold with no charge coming ends in one way: we release it. One transaction marks the hold released and takes its amount out of the held total. It does this only if the hold is still open. Two things ask for a release.

1. The network tells us. It sends a **reversal**, a message that calls a purchase off, with the lamp's id.
2. Or nobody tells us. A sweeper, a small job that runs all day, releases any hold left open for {{hold_days}}. The hotel's deposit ends this way.

{{figure: late-yes}}

Because a release needs an open hold, repeats do no harm. A reversal can arrive twice, or at the same moment as the sweeper. The room still comes back once.

The reversal can even arrive first, while our stalled server is still asleep. Then there is no hold to release. So we save a row for the lamp's id, marked released, with the answer no.

{{figure: cancel-first}}

When the server wakes, it tries to add its hold. The id is already there, so it holds nothing. The unique id from step 3 does the work.

Could the server just check the clock before it answers? No: an answer can leave in time and still arrive late.

And if our server loses its database halfway, it can't know whether the hold was saved. A yes might have no hold behind it. After a no, the network would send no reversal, and a saved hold would stay. So the server says nothing, the network gives up, and the reversal cleans up.

{{figure: hold-life@late-answer}}

The cost is a wait. When nobody cancels, the room comes back only after {{hold_days}}, and a very late charge can find its hold gone.

These holds end without a charge. The dinner should end with one, and it comes as 92, not 80.

## Step 5: Charge the final amount {#charge}

On Sunday the restaurant charges 92 for the dinner: 80, and a tip of 12. We hold 80.

> Think first: We hold 80, and the file says 92. What do we change on the account?

The charges don't come one by one. Each day the network sends a file of final charges, each with its purchase's id. This second stage is called **clearing**. A file loader, a job of ours, reads the file line by line.

For the dinner, it finds the hold by the purchase's id. Then one transaction does three things.

1. Mark the hold charged, only if it's still open.
2. If that changed the row, take its 80 out of the held total.
3. Add the real 92 to what is owed.

{{figure: account-bar@charge}}

{{fig:account-bar}} shows the account after Sunday. It owes 692, nothing is held, and 308 is free. The tip took 12 more than we had set aside.

| When 92 comes for a hold of 80 | Verdict |
|---|---|
| Charge the 80 we approved | Breaks: the network takes 92 from us, and 12 is missing from our books |
| Hold a fifth more at restaurants, in case of a tip | Works at a cost: fewer surprises, but it locks room most people never use |
| Close the hold and add the real amount | Our pick |

Why check that it's open? A reversal or the sweeper may have released the hold a moment before, and its row is still there. Take the 80 out a second time, and we free room that another purchase was promised.

If the hold was released, or never existed, only what is owed changes. We can't refuse the charge, because the network has already paid the shop. So what is owed can pass the limit, by a tip for example. An approval never does: with nothing free, the next purchase is declined.

{{figure: hold-life@charge}}

The cost is a small surprise: Elena sees 80 turn into 92.

There's a new risk, too. What is owed is one number, and a file with millions of lines changes it. If the loader dies in the middle, the number can't say which lines it already includes.

## Step 6: Post each charge once, and prove it {#ledger}

Sunday's file has Elena's dinner, 92, and charges for two other customers: a coffee, 4, and a book, 30. The loader dies after two lines. Run the file again, and Elena pays for dinner twice. Don't, and nobody pays for the book.

> Think first: The loader died partway through the file. How can we run it again without charging anyone twice?

Keep a **ledger**, a list of money movements that only grows. Each final charge has an id of its own. Posting a charge writes an entry under that id, which must be unique.

The entry is written in the same transaction that closes the hold and changes what is owed. So either all three happen, or none.

Now a second run is safe. It starts from the top, and skips every charge whose entry is there.

Nobody has to notice. A scheduler, the program that runs our jobs, starts a file again when its loader has made no progress for a few minutes. If the first loader was only slow, two run at once, and the unique ids keep that safe too.

{{figure: file-rerun}}

{{fig:file-rerun}} shows both runs. After the first, our entries add up to 96, and the file says 126. The second run skips two lines and posts the book.

That sum is worth doing every day. The network takes the money for the file from our bank: its total, less a small fee that we keep. This is called settlement.

So a daily check adds up our entries for the file, and compares them with the file's total. If they differ, someone looks the same day.

Each check catches its own kind of mistake. The unique id catches a charge that would be posted twice. The daily sum catches one that was never posted.

| Option | Verdict |
|---|---|
| Load the whole file in one transaction | Breaks: it locks millions of accounts for hours, while shops wait for answers |
| Save the last line we finished | Works at a cost: it must be saved with every charge, and it can't see the same charge in a second file |
| One entry per charge, with a unique id | Our pick |

The cost: every charge now writes an entry as well as the account's row, and entries are kept for years.

Every charge is now recorded once. Elena still has to be asked to pay.

## Step 7: Send a bill that never changes {#bill}

The June bill closes on Saturday night. The dinner was on Friday, but its charge comes on Sunday. And other charges can post at the very moment we add up the bill.

> Think first: The dinner was on Friday, the bill closes on Saturday, and the charge comes on Sunday. Which bill is it on?

It's on July's. A bill lists what was charged, not what was bought. On Saturday nobody knows if the dinner will cost 80 or 92.

Each account has a **billing cycle**, its own month, which ends on its closing day. The account's row says which bill is open. Every entry is stamped with the open bill: its month is saved in the entry as it's posted.

To close June, a billing job runs one short transaction on the account's row. If June is still the open bill, it saves what is owed as June's total, 600, and opens July. If the job runs twice, the second run finds July open, and changes nothing.

Posting a charge changes that same row, and the database lets one of them at a time touch it. So each entry falls cleanly on one side. An entry posted just before is in June, and one just after is in July.

{{figure: closing-line}}

{{fig:closing-line}} shows the dinner. On Saturday night it's a hold, so it isn't on the June bill. On Sunday the 92 is posted, stamped July.

The document can be made later, because June's entries can't change. Early in July Elena pays the 600. Her payment is one more entry, and it lowers what is owed.

| Option | Verdict |
|---|---|
| Add up purchases by the day they happened | Breaks: the dinner becomes 92 on a bill we already sent |
| Add up entries by the time they were written | Breaks: one written just before midnight can be saved just after we add up, and lands on no bill |
| Stamp each entry, and close the bill in one step | Our pick |

The cost is a surprise for some customers: a purchase just before the closing day is on the next bill.

The July bill goes out with the 92 on it. Elena reads it, and says she left no tip.

## Step 8: Handle a charge the customer disputes {#dispute}

Elena wants 12 back. The restaurant's bank must be asked, and the answer takes weeks. Her bill has already gone out.

> Think first: Elena disputes 12 of a charge that's already on a bill. What do we write down?

Never edit the 92. The bill she holds says 92, and so does the network's file. Change our entry, and it matches neither.

Open a case instead: a row that points at the charge and says where the dispute stands. Then add entries as it moves.

1. Give her 12 back now, as a temporary credit. It's a new entry, on the bill that's open.
2. Claim the 12 from the restaurant's bank, through the network. That claim is a **chargeback**.
3. If we win, the network pays us 12, and the credit stays. If we lose, one more entry charges her the 12 again, with the reason.

{{figure: dispute-entries}}

In {{fig:dispute-entries}}, the first entry never changes. Here the restaurant can't show a receipt she signed for the tip, so we win. Elena's dinner cost her 80.

| Option | Verdict |
|---|---|
| Change the charge from 92 to 80 | Breaks: our books no longer match her bill or the network's file |
| Wait for the answer, then credit her | Works at a cost: the books stay right, but we ask her for money she disputes |
| A temporary credit now, and one more entry if we lose | Our pick |

Each entry's id is the case and its stage, so a retry can't pay her twice. Every stage has a due date set by the network. A daily job warns our staff before one passes, because a late claim is lost.

The cost: we lend her the 12 while we wait.

One purchase is now right, from Friday's question to July's dispute. But all of it runs on one database.

## Step 9: Take every card's purchases {#split}

At peak we get {{peak_auths}}, and one database takes about {{db_txn}}. The daily files add another {{load_rate}}.

> Think first: One database can't take every purchase. What do we split by?

{{figure: load-bars}}

In {{fig:load-bars}}, each load is too much for one database, and both can come at once. We also keep each database half idle, so a busy evening or a restart doesn't tip it over.

That comes to {{shards}}. A **shard** is one of several databases that each hold a part of the accounts. Copies that only serve reads wouldn't help, since every approval writes a hold.

{{figure: by-account@by-card}}

A card is in every message, so splitting by card is tempting. But {{fig:by-account}} shows Elena's card on one shard and Tom's on another. Each sees half of the spending, and nobody guards their one limit.

So split by account. Everything about an account lives on one shard: its row, holds, entries, bills and cases.

{{figure: by-account@by-account}}

Every transaction on an account still touches one database. Only the daily check has to ask them all: each shard adds up its own share of a file, and the check adds the shares.

A message names a card, not an account. So a small card directory says which account and shard each card belongs to. It rarely changes, so every approval server keeps a copy.

Whether a card is blocked is saved with the account, and checked in the hold's transaction. So a block works at once.

Size is the other limit. A purchase leaves about {{purchase_bytes}}, and a year of them is {{year_bytes}}. So the shards keep the last {{online_days}}, about {{shard_bytes}} each.

That's long enough for a late charge, a resend or a dispute to find its id. Declined purchases are kept as long.

Older closed months move to cheap storage that is only read. Any bill can still be explained from there, years later, just more slowly.

The costs fall on the file loader. It sends each charge to its account's shard, and slows down when a shard is busy, so shops come first. A file older than {{online_days}} goes to a person, since its ids have left the shards.

These shards all sit in one region of the world, say Europe. Shops are everywhere.

## Step 10: Answer a shop on the other side of the world {#abroad}

Late in July, Elena buys a camera for 500 in Tokyo. Her account sits in Europe, and the trip there and back is slow. The answer is still due in {{answer_target}}.

> Think first: Elena pays in Tokyo, and her account sits in Europe. Should Asia approve from its own copy, or ask Europe?

Try the copy first. The June bill is paid, so the account owes only the dinner without its tip, 80. That leaves 920 free. As Elena buys the camera, Tom buys a sofa for 600 in Lisbon.

{{figure: two-regions@two-copies}}

In {{fig:two-regions}}, each region reads 920 in its own copy, and both say yes. That's 1,100 promised out of 920.

So is one place really too slow? Add up the slowest answer, from the question reaching us to our answer leaving.

- Finding the card and its fraud score: {{checks_ms}}, capped.
- The trip to Europe and back, on a slow day: {{far_trip_ms}}.
- Saving the hold: {{commit_ms}}. That already counts the second copy that step 11 adds.

{{figure: time-budget}}

{{fig:time-budget}} lays them end to end. The total is {{far_total}}, half of our target. So nobody needs a second copy that can approve.

Each account gets one **home region**, the only place where its purchases are approved.

The network hands a question to the approval server nearest to it. That server looks up the card in the directory, which now also lists each account's home. It asks for the fraud score, and sends the question home. The block is checked there, with the hold.

{{figure: two-regions@one-place}}

The camera gets its yes. The sofa then finds 420 free, and is declined.

| Option | Verdict |
|---|---|
| A copy in every region, each approving on its own | Breaks: two regions promise the same room |
| Give each region a share of the limit | Works at a cost: never over the limit, but the camera is declined when the room is in Europe's share |
| One home region for each account, and pay for the trip | Our pick |

Where home is, is a choice. Near the customer, the usual purchase takes about {{near_total}}. The target doesn't need that, but people at a till notice it.

The cost is more than time. If the link between two regions is cut, customers who are away from home are declined until it's back. And we counted the {{shards}} for the whole world at once. Now each region counts its own, for its own busy hour, so there are a few more in all.

Everything about an account now depends on one shard, at home.

## Step 11: Keep every hold when a database dies {#failover}

The camera's 500 is approved, and a second later the account's shard dies. It's one machine, so every hold on it is gone.

> Think first: A second after we approved the camera, its database dies. What must have happened before we said yes?

The usual first fix is a replica, a second machine that copies the first. But it follows a moment behind, and it never got the camera's hold.

{{figure: takeover@one-behind}}

In {{fig:takeover}}, the replica takes over and sees 920 free. Tom tries the sofa again, and it says yes. We've promised 1,100 again.

So say yes only after the hold is on two machines. Each shard keeps three copies, in three buildings of its home region. One copy is the leader, and only it approves.

A hold counts once two of the three copies have saved it. Enough copies to make a save count is called a **quorum**.

{{figure: takeover@two-of-three}}

If the leader dies, the other two pick a new one. Every hold we promised was on two of the three, so at least one of the two left has it. The copy with the most recent saves leads.

Here it sees 80 owed and 500 held, so 420 is free. The sofa doesn't fit.

Sometimes the old leader is alive, only cut off. It can't approve either. Alone, it never gets a second copy to save the hold.

| Option | Verdict |
|---|---|
| One replica that follows a moment behind | Breaks: the last holds are lost, and their room is promised again |
| Two copies that must both save | Works at a cost: no hold is lost, but if either machine stops, so do approvals |
| Three copies, and any two must save | Our pick |

The cost is three machines for each shard, and a short trip between buildings in every approval. That trip is already in the {{commit_ms}} of step 10.

A takeover takes about {{takeover_s}}. Until it's done, purchases on that shard get no answer. The network gives up and tells the shop no, so the customer has to try again.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is a purchase, while the shopper waits.

{{figure: flow-approve}}

If that yes comes too late, a reversal frees the room. The second flow starts days later, with nobody waiting.

{{figure: flow-charge}}

{{fig:stores}} shows what's kept where. All but the card directory lives on the account's own shard, until its month is old enough to move out.

{{figure: stores}}

## In the interview {#interview}

Spend your time on the hold and what can go wrong with it. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: who asks us, how long they wait, what repeats, one limit for many cards |
| 13 | Steps 1 to 4: the hold, two at once, resends, releases |
| 9 | Steps 5 and 6: the final charge, the entry, the daily sum |
| 7 | Steps 7 and 8: the bill and the dispute |
| 11 | Steps 9 to 11: split by account, one home, two of three copies |

Say early that an approval isn't a charge. Take the money at the till, and you can't explain the tip.

Expect a push on one of these. Each is answered under Go deeper.

- The fraud service is slow. Do you approve?
- Could the network answer for you while you're down?
- An order ships in two boxes. What happens to the hold?
- Your sum and the network's differ by a small amount. What now?
- One company has thousands of cards on one account. What breaks?
- A whole region is lost. Who can still pay?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one dinner from Friday's question to July's dispute, and then made it big.

1. An approval is a promise: save a hold, and count it.
2. Two cards at once: check and hold in one update.
3. A question sent twice: one id, with our answer beside it.
4. No charge coming: release the hold once, by message or by age.
5. The real amount: close the hold, and add what was charged.
6. A file that runs twice: one entry per charge, and a daily sum.
7. A bill: stamp each entry, and close the month in one step.
8. A dispute: new entries, never an edit.
9. Too many purchases: split by account, and move old months out.
10. Far away: one home that approves, and a trip that fits.
11. A dead machine: two of three copies before we say yes.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### Fitting the fraud score into the wait {#fraud-score}

We ask for the score first. Asking while the account's row is locked would make other purchases wait for another team's service. Asking after the hold would mean undoing it on a bad score.

The wait is capped, so a slow service can't use up the answer. When no score comes in time, simple rules of our own decide. A small purchase at a usual shop goes on. A large one, or one from a new country, is declined.

Some fraud then gets through while the service is slow, so score those purchases later.

A block on a stolen card is different. It's checked on the account's shard, in the same transaction as the hold, so it works from the next purchase on.

### If the network may answer for us {#stand-in}

Many banks allow **stand-in processing**: when the bank can't be reached, the network answers small purchases for it. Fewer customers are turned away at the till.

But the network can't see what is free. Its yes can take an account past its limit. A low cap on each card only keeps the damage small.

Those approvals reach us later, and we must take them as holds, whether they fit or not. Our scope says an approval never passes the limit, so we don't allow it. When we're down, the purchase is declined.

### Charges that don't match one hold {#odd-charges}

An order for 100 ships in two boxes. Two charges come, with one purchase id and two charge ids. The first shrinks the hold, and the last one closes it. The network marks which is last, and the sweeper covers a mark that never comes.

{{figure: two-boxes}}

A charge can come after its hold was released, or with no hold at all, such as one from a ferry with no connection. We post it anyway, and only what is owed changes.

A hotel can raise its hold when a guest stays longer. That's one more conditional update on the same purchase, and it can be refused.

A refund is an entry of its own, under its own id. It never touches the old charge.

### When our sum and the network's differ {#sums-differ}

The daily check compares two totals. Finding out why they differ is called **reconciliation**.

In **double-entry bookkeeping**, every movement is written in two places. When a charge is posted, the customer owes us more, and we owe the network more. When the network takes its money, we owe it less, and our cash drops by as much.

It takes a little less than the total, because it leaves us a fee. So we owe it less again, and we've earned that much.

{{figure: two-sides}}

{{fig:two-sides}} shows Sunday's file, with two amounts in every movement. What we have is on the left, and what we owe or earned is on the right. The two sides must always add up to the same: here, 126 - 124 on the left and 0 + 2 on the right.

What we owe the network ends at zero. Anything else is a gap.

A gap has a few usual causes: a file cut short, a charge for a card we don't know, or a charge the network took twice. The amount goes to a holding account, with a person's name on it, until it's explained.

One more check runs each night, inside each shard. An account's owed must match its last closed bill plus the entries stamped with the open one. Its held must match its open holds. So the check never needs the old months that have moved out.

### Interest, and a payment that bounces {#interest}

If a customer pays the whole bill by its due date, there's no interest. If not, each day's balance is charged a daily rate. We work out each day's balance from the entries, and post the interest as one more entry. A disputed amount is left out until its case ends.

A payment can come back days later, when the customer's bank finds no money. Then a second entry takes it back. So don't free all the room at once after a large payment. Someone could pay, spend, and let the payment bounce.

Instead, the transaction that lowers what is owed also adds a hold, for the part we aren't sure of. That hold has a release date of its own, a few days away. If the payment bounces, one transaction takes it back and releases the hold.

### One very busy account, and adding a shard {#busy-account}

A company can have thousands of cards on one account. Each purchase keeps the account's row for one save, about {{commit_ms}}. So one row takes at most {{account_rate}}, and a trade fair could pass that.

Give each team a row of its own, with a part of the company's limit. Each purchase checks its team's row. When one team runs short, a transaction moves room from another, so the parts always add up to the limit. The cost is a purchase declined, now and then, while another team has room.

To add a shard, we move whole accounts to it. Copy them, let the new shard catch up, and pause them for a moment. Then change the directory.

A server with an old copy of the directory still asks the old shard, which refuses and points to the new one. Only one shard may ever approve for an account.

### Losing a whole region {#region-lost}

Three copies in three buildings survive the loss of a building, but not of the whole region, in a flood for example. Then every account that lives there gets no answer until it's back.

{{figure: region-copies}}

Put the three copies in three regions near each other instead. Any one can go, and two are left. Every save now makes a short trip to the next region, and {{far_total}} leaves room for that.

A copy far away that follows behind still has a use. The app can show balances from it. It must never approve, because it may lack the last holds.

### Keeping card numbers out of reach {#card-numbers}

A stolen list of card numbers is worth money, so keep them in one place. At the door, a small locked-down service swaps the number for a **token**, a made-up number that stands for it. Holds, entries and logs only ever see the token.

The chip's one-time code is checked behind the same wall, before the token leaves it. When a card is lost, the new one gets a new token on the same account, and the old token is blocked.
