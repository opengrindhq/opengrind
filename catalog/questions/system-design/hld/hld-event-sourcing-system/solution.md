## The question {#question}

Ines has an account at Harbour Bank. This evening its balance says 75. But yesterday her rent of 50 was declined, and she wants to know why.

{{figure: account-page@row}}

The row can't tell her. Each payment wrote over the balance before it, so the reason is gone.

Harbour Bank wants a store that keeps every change to every account, in order, for years. Other services build what people see from it: balances, lists of payments, the total held at a branch. And an auditor, Omar, can ask what an account looked like on any past day, with proof that nobody has changed it since. Design that store.

{{figure: question}}

Keep Ines's question in mind. Step 1 finds what's missing, and step 10 gives her the full answer.

## What we're building {#scope}

Ask before you design.

| You ask | They say |
|---|---|
| What needs a strict order? | The changes to one account. Between two accounts, no order is promised. |
| May we ever lose a change we said yes to? | No. One data centre may go down at any time. If we can't save safely, refuse the payment. |
| Who decides whether a payment is allowed? | The service that owns the accounts. The store keeps changes for it, and for others such as stock counts, without knowing their rules. |
| How fresh must the read views be? | A second or so behind is fine. But people must see their own payment at once. |
| How long do we keep the history? | Seven years at least. Anything older than a few months is rarely read. |
| What does an auditor ask for? | An account as it was at the end of a given day, what we knew then, and proof that nobody has changed it since. |

So we're building a history for each account, read views made from it, cheaper storage for old history, and proof of what it said on any day. We're not moving the money itself, and we leave out losing a whole region of data centres at once.

## The numbers that matter {#numbers}

Three numbers decide this design. We assume {{events_day}} a day, and a payday ten times as busy.

- At payday's peak we save {{peak_appends}}, where an append is one change added to the history. One set of machines can't safely save that, so the accounts have to be split.
- If the machines that take payments kept all seven years, each would hold {{history_per_machine}}. Most of it is never read again, so it has to move.
- One worker reading the whole history again would need {{rebuild_one}}. So rebuilding a view has to be shared out.

{{all-numbers}}

## Step 1: Keep every change, not just the balance {#every-change}

Ines's row says 75, and her rent of 50 was declined. The row can't say why, because each payment wrote over the last balance.

> Think first: The balance row says 75 and can't say why the rent was declined. What should we store instead?

Keep the changes, not the result. Each change is an **event**: a fact that has happened, such as "deposited 100" or "paid 60 by card". We never edit or delete one.

A new event goes at the end of that account's own list, its **stream**. There it gets the next number, its **version**.

{{figure: account-page@events}}

{{fig:account-page}} shows Ines's stream. The balance isn't the record any more. We get it by **replaying**: start at 0, and apply the events in order. Her first four events give 0, 100, 70 and 90.

To see an earlier day, we stop earlier. After event 3, at the end of 2 March, she had 70.

Keeping every change, and working out the balance from them, is **event sourcing**. If an event turns out to be wrong, we leave it there and add another that reverses it.

Keeping the balance with an audit table beside it also works, at a cost. Everyone uses the balance, so code that forgets the audit line goes unnoticed. With events alone, no change can reach the balance without being in the history.

The list already hints at the rent: at event 6 the balance was 30, and the 45 in cash came after. But Ines handed that cash in on 4 March. Step 10 comes back to it.

Our system is two parts so far. The accounts service knows the bank's rules and decides each payment. The event store only keeps events, and checks how they're added.

The cost is that reading a balance now means reading a history. And events stay for years, so their shape needs care (Go deeper).

## Step 2: Catch two payments that read the same balance {#next-event}

On 5 March at 18:00, Ines pays 60 by card for shoes. At the same moment, her rent of 50 goes out. Both payments read her stream up to event 4 and see 90. Each looks fine alone, but together they'd spend 110.

> Think first: Both payments read 90 and both want to be event 5. How does the store let only one through?

Make each append say which version it was decided on: "add this after version 4". The store adds it only if 4 is still the stream's last version. The check and the write are one atomic step, so nothing can come between them.

{{figure: two-payments}}

In {{fig:two-payments}} the card payment arrives first and becomes event 5. The rent also says "after version 4", but the last version is now 5, so the store refuses it.

The accounts service reads event 5, sees 30, and decides again. It appends "rent of 50 declined" after version 5. A refusal is a fact too, one that changes no balance.

In SQL, the append is one transaction: a set of changes that all happen, or none do.

```sql
BEGIN;
UPDATE streams SET version = 5
WHERE account = 'ines' AND version = 4;
-- no row changed? someone was first: ROLLBACK, and say so
INSERT INTO events (account, version, type, amount)
VALUES ('ines', 5, 'paid by card', 60);
COMMIT;
```

The events table has a primary key, the columns that must differ in every row. Here it's account and version together. So even if some code skips the check, two events can't both be event 5. The check on the `streams` row also stops a gap, such as an event 7 straight after 5.

| Option | Verdict |
|---|---|
| Read the balance once more just before writing | Breaks: the other payment can still land between that read and the write |
| Lock the account while a payment is decided | Works at a cost: payments wait, and a service that dies holding the lock blocks the account until a timeout |
| Append only if the version hasn't moved | Our pick: nobody waits, and clashes on one person's account are rare |

This is **optimistic concurrency**: decide without a lock, and check at the end that nobody else got there first. The store knows nothing about balances. It only promises that nobody writes on top of something they haven't read. That also gives the strict order we were asked for: each stream runs 1, 2, 3, with no gaps and no repeats.

The cost falls on the loser, which has to read and decide again. After a few tries it answers "busy, try again". On an account with hundreds of payments a second, most tries would lose (Go deeper).

## Step 3: Count a resent payment once {#lost-reply}

The card payment is saved as event 5, but the reply gets lost on its way back. So the shop's terminal sends the 60 again.

The version check doesn't help. The accounts service reads the stream afresh, sees 30, and declines. That's a new decision on the newest version, so the store accepts it.

Ines has paid, and the shop keeps the shoes. Had her balance been 200, she would have paid twice.

> Think first: The terminal never got its answer and sends the 60 again. How do we avoid a second decision?

Give each payment an id. The terminal makes it once, and sends the same one every time it tries again. This is an **idempotency key**: however often it arrives, the payment counts once.

The id is saved with the event. Before the store checks the version, it looks for the id in that stream. Both checks and the write are the same atomic step. If the id is there, the store adds nothing and returns the first result.

{{figure: resent-payment}}

In {{fig:resent-payment}} the accounts service sees 30 the second time, and asks the store to append "declined". The store finds the id on event 5, and returns "paid, event 5". The accounts service passes on what the store returned, not what it had just decided.

A declined payment is an event with an id too, so its resend gets the same "declined". If Ines tries again on purpose, the terminal makes a new id.

The cost is one more index, a lookup table that finds an event by account and payment id. A terminal stops resending within a day, and we keep each id for months.

## Step 4: Keep every accepted event when a machine dies {#copies}

So far every event sits on one machine's disk. If that disk dies, we lose events we said yes to, and we may never do that.

> Think first: The machine can die at any second. When may we tell the shop "paid"?

Keep three copies, on three machines in three data centres, which are separate buildings full of machines. We call the three a **group**. One is the leader. It takes every append, does the checks, and sends the event to the other two, the followers.

The leader says yes only when two of the three have the event on disk, itself included. That number is a **quorum**: how many copies must have a write before it counts.

| Option | Verdict |
|---|---|
| Say yes at once, and copy a moment later | Breaks: if the leader dies in between, an event we said yes to is gone |
| Wait for all three copies | Works at a cost: one slow or dead machine stops every payment |
| Wait for two of the three | Our pick: any one machine can go, and nothing accepted goes with it |

{{figure: three-copies}}

In {{fig:three-copies}} the leader dies. After about 2 seconds of silence the followers hold a vote, and a copy votes only for one that has everything it has itself. So the follower without event 5 can't win, and the other one takes over. Every event we said yes to is on at least one of the two left.

The old leader may only have been cut off, and wake up later. The others follow a new leader now and refuse its events, so it never reaches two copies.

A resend can arrive while event 5 is still only on the leader. Then the leader waits for the second copy before it answers "paid, event 5".

A service may also read from a copy that is behind, or from an old leader that was cut off. That's safe only because of one rule: a copy gives out an event only once two copies have it. The leader tells the followers which event was the last to get there.

Without the rule, a cut-off leader could show a deposit that nobody else has. The new leader's event 5 would be something else, so a payment decided on that deposit, "after version 5", would pass the check. With it, a copy may be old, but never wrong. So whatever is decided on an old version, a yes or a no, is refused at the append.

The cost is a few milliseconds on each append, to reach a second data centre. Payments pause for some seconds while a new leader is chosen, and stop if two of the three are down, as we agreed. If a leader dies before it answers, the event may or may not be saved. The resend, with its id, settles it.

## Step 5: Take a payday's payments {#partitions}

One leader takes every append for the whole bank. That's enough on a normal day. On payday we get {{peak_appends}}, and one group can safely save {{group_appends}}.

> Think first: Payday brings {{peak_appends}}, and one group can save {{group_appends}}. How do we split the work without breaking the version check?

{{figure: payday-load}}

Split by account. A hash turns the account's id into a number that looks random but is always the same for that id. The number picks one of {{partitions}}. A **partition** is a slice of the accounts that always stays together, and each one lives on one group.

{{figure: split-accounts}}

All of Ines's events are in partition 12. So one leader still sees her whole stream, and checks her versions on its own.

| Option | Verdict |
|---|---|
| Buy bigger machines | Works at a cost: it may carry this payday, but one leader still holds up the whole bank |
| Send each event to whichever group is free | Breaks: Ines's events land on several groups, and none can say what her last version is |
| Split by account | Our pick: the version check only ever needs one account |

We run each group at half of what it can save at most, so a spike still fits. That takes {{groups}}.

As a leader accepts events, it also numbers them in order within the partition. That number is the event's **position**. A version counts within one account, and a position within the whole partition. Step 7 needs it.

The number of partitions never changes. There are many more than groups, so that they can move one at a time and be read side by side.

A new group takes over whole partitions. It copies one, then follows its new events. Once it has caught up, writes to that partition pause for a moment, and the new group becomes the owner. From then on the old group refuses any append to it.

The cost is that there's no order between accounts on different partitions, which nobody asked for. But moving money from Ines to someone else now takes two appends, not one (Go deeper).

## Step 6: Load an account with a long history {#long-account}

The accounts service replays a stream before every decision. Ines has a handful of events. But the Corner Bakery takes card payments all day, and its account gathers {{shop_events}} in a year. Replaying them takes {{shop_replay_s}}, and a payment has to be decided in well under a second.

> Think first: A shop's account has {{shop_events}}, and each payment replays them all. How do we load it faster?

Now and then, save the result of a replay: "up to version 729,900, the balance is 14,200". That's a **snapshot**. To load the account, read the latest snapshot and only the events after it.

{{figure: snapshot-strip}}

The accounts service saves one after every {{snapshot_every}} or so, in the background, once the append is done. That many events replay in about {{gap_replay_ms}}, and a gap ten times as long would fit too. A snapshot is a shortcut, never the truth. If one is missing, loading only takes longer.

| Option | Verdict |
|---|---|
| Remember the balance in the accounts service's memory | Works at a cost: safe, but every restart replays the whole account again |
| Save the balance with each append | Works at a cost: fine for one number, but a big record is written out in full every time |
| Save a snapshot every so often | Our pick: the replay is never much longer than the gap between two snapshots |

The cost is a risk: a snapshot made by code with a bug stays wrong until it's made again. So each one records which version of the code made it. When that code changes, we make new snapshots in the background first. Until they're ready, the old code and its own snapshots go on serving.

## Step 7: Answer questions about many accounts {#views}

The manager of the Dockside branch wants the total held there. Our streams are kept by account, so we'd have to replay every account at the branch.

> Think first: The manager wants the total held at Dockside. How do we answer without replaying every account?

Keep a separate table, shaped for that question: the total held at each branch. A view worker follows the events and updates it. A table built from events to answer one kind of question is a **projection**, or a read view.

We could update the total inside each append instead. It would always be up to date, but every payment at a branch would wait for the same row, often on another group. A worker keeps nobody waiting.

A worker reads one partition's events in position order. An account's "opened" event names its branch, so the worker knows where each payment belongs. In {{fig:follow-events}}, position 812 is Ines's card payment. (Real positions are far bigger.)

{{figure: follow-events}}

In one transaction, the worker takes 60 off its Dockside row and moves its saved position from 811 to 812. If it crashes, work starts again from the saved position, and no event is counted twice or skipped. Each partition keeps its own row for Dockside, so workers never wait for each other. The page adds up those rows.

Who starts the replacement? Each worker holds a claim on its partitions, a row in a small table that it renews every 2 seconds. When a claim is 10 seconds old, another worker takes it over. That's five missed renewals, so one slow one does no harm.

But the first worker may only have been stuck. It wakes up, still holding position 812, and tries to save it a second time.

{{figure: late-worker}}

So the transaction has a condition. It goes through only if the saved position is still the one this worker read, 811. If it has moved, everything is undone. It's the version check from step 2 again.

Each question gets its own view. The cost is that a view runs a little behind, so we never decide a payment from one.

It also means Ines could pay a bill in her app, open her list of payments, and not see it. So the app passes along the position its payment got.

{{figure: own-payment}}

If the view hasn't read that far within half a second, the app gets her payments from her own stream instead.

## Step 8: Rebuild a view while people use it {#rebuild}

Dockside's total is wrong. When a withdrawal is reversed, the money goes back, but for months the worker counted each reversal as one more withdrawal. The events are right. The view's code wasn't.

> Think first: The view's code had a bug for months. How do we put the totals right without taking the page down?

Build a second view beside the first. The fixed code starts at the first event, with its own tables and its own saved positions. Managers go on reading the old view.

When the new view has caught up on every partition, compare the two. They should differ only where a withdrawal was reversed. Then switch every reader to the new one in one change. This is a **blue-green switch**.

{{figure: two-views}}

The old view stays for a few days, still fed, so we can switch back.

Emptying the view and filling it again would show managers totals that are far too low until it caught up. Correcting rows by hand would mean finding every reversal ourselves, with nothing to show we found them all.

One worker would need {{rebuild_one}} for seven years of events. But partitions can be read side by side, so {{partitions}} with a worker each would take {{rebuild_full}}.

That's if every worker runs at full speed. The workers read from the followers, so each follower would have to give {{follower_load}}. Its disk gives {{disk_read}}. Followers also have to keep up with new payments, or appends slow down.

So we cap the rebuild at a quarter of each follower's reading, {{rebuild_cap}}, and leave the rest for payments. The rebuild then takes {{rebuild_capped}}. No payment waits for it.

The cost is two views to store for a while, and an old total that stays wrong until the switch. The page says so meanwhile.

Only a view may start again from the first event. A worker that sends texts, or adds events of its own, must never do so. People would get years of old messages, or be paid twice.

## Step 9: Move old events to cheaper storage {#archive}

After seven years, each machine holds {{history_per_machine}}, nearly all of it never read. If one dies, filling its replacement takes {{refill_hours}}, with only two copies left meanwhile. And every rebuild reads all of it off the machines that take payments.

> Think first: Nearly all of these events will never be read again, but none may be deleted. Where do they go, and when may a group drop its copy?

Keep the last {{hot_days}} on the groups. The rest goes to **object storage**, such as S3: slower and far cheaper storage for big files, which keeps each file in several data centres.

{{figure: archive-move}}

1. Just after midnight, each partition's leader adds an event of its own, "day closed". Yesterday's events are now final.
2. An archiver writes them to one file for each partition.
3. It reads the file back, checks it, and lists it in a catalog, a table of all the files, with its first and last position.
4. Once the events are {{hot_days}} old, and only if their file is in the catalog, the group drops its copy.

If the archiver dies halfway, the next run writes the same file again, since a closed day never changes. At every moment, each event is on its group, in a checked file, or both.

One row for each account always stays on the group, with its last version and a snapshot that covers everything dropped. Without it, the next load would miss those events.

Ines has too few events to have a snapshot yet, so the archiver makes one before her events go. An account that has been quiet for years can still take a payment.

Keeping only the snapshots and deleting old events wouldn't do. A snapshot says how much, never why.

{{figure: disk-load}}

Each machine now holds {{recent_per_machine}}, and filling a replacement takes {{refill_recent_hours}}.

Rebuilds read the old files, not the groups. We expect object storage to feed every worker at full speed, so only the last {{hot_days}} are read under the cap. A rebuild now takes {{rebuild_files}}. New snapshots, for new code, are made from the files too.

The cost is that old events take longer to read, because a year of one account is spread over hundreds of files. Each file carries an index by account, and an auditor can wait a minute for one account's events.

## Step 10: Say what we knew on a given day {#given-day}

Omar asks for Ines's balance at the end of 5 March. She handed in 45 in cash on 4 March, at a branch whose line was down. The bank recorded it on 6 March. So is the answer 30 or 75?

> Think first: The cash was handed in on 4 March and recorded on 6 March. What was the balance at the end of 5 March?

Both, because they answer two questions. So every event carries two times, which is called **bitemporal**. "Happened" comes from the branch: 4 March. "Recorded" is stamped by the partition's leader as it accepts the event: 6 March.

{{figure: two-times}}

- Replay what was *recorded* by the end of 5 March, and we get 30. That's what the bank knew.
- Replay what had *happened* by then, with all we know today, and we get 75.

That's Ines's answer. Her rent was declined because the bank knew of only 30 when it decided. She had handed in enough, but the record was missing it.

What we knew on a day must never change later, so the recorded time needs two rules. It never runs backwards: a leader whose clock is behind reuses the last event's time. And every event after "day closed" is stamped with the next day or later, whatever the leader's clock says.

A leader closes the day before its first event of a new one. If its partition is quiet, a nightly job asks it to, soon after midnight. So a slow clock can't add an event to a closed day.

The cost is that every report has to say which of the two it means. The "happened" answer can still move when another late event comes in. The "recorded" one can't.

## Step 11: Prove nobody changed the history {#proof}

Omar has his answer. But an engineer with access to the machines could have edited event 6 last week. All the copies and the files would then agree on the lie.

> Think first: Omar has the seven events. How can he be sure they are the ones we had in March?

Start with a hash of each event's contents. This hash is a short fingerprint: change anything in the event, and it comes out different.

Then give each event a link, made by hashing two things together: its own content hash, and the link of the event before it in the partition. Links made this way form a **hash chain**. Change one old event, and its link no longer fits, nor does any link after it.

{{figure: linked-events@edited}}

That isn't enough. Someone with full access could work out every later link again. So the last link has to be somewhere we can't reach.

Each night, once the day's files are checked, the archiver passes on the link of every partition's "day closed" event. A small job hashes them all into one short value, the day's digest, and sends it to the auditing firm Omar works for. The firm expects one digest a day, and calls us when one is missing. Otherwise a failed job could leave a day unsealed, and nobody would know.

{{figure: linked-events@sealed}}

In June, Omar checks a day of Ines's account like this.

1. We give him Ines's events of that day in full, and he hashes them himself.
2. For the other events in her partition, we give him only the content hashes, so he sees nobody else's payments.
3. He works out the links in order, from the one that closed the day before.
4. We give him the other partitions' last links, and he makes the day's digest.
5. He compares it with the digest his firm received in March.

If they match, that day is as it was when the digest was sent. A balance rests on every day she had events, so he checks each of those days. On an account used every day, that's a lot of other people's hashes to hand over. Go deeper cuts it to a few for each event.

Taking away people's right to edit is worth doing too, but alone it asks Omar to trust whoever still holds it.

The proof has limits. It doesn't prove an event was true when it was written. An edit made before that night's digest goes out wouldn't show. And a short event can be guessed from its content hash, which Go deeper fixes.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is one payment on a normal day.

{{figure: flow-pay}}

The second is Omar's question, asked in June.

{{figure: flow-audit}}

Here's what each part stores.

{{figure: stores}}

## In the interview {#interview}

Spend your time on the append: the version check, the lost reply, and when "yes" is safe. Then show that every view can be made again. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: order per account, no lost event, who decides, what the auditor wants |
| 10 | Steps 1 to 3: the events, the version check, the resent payment |
| 10 | Steps 4 and 5: three copies, then the split by account |
| 12 | Steps 6 to 8: long accounts, views, rebuilding a view |
| 8 | Steps 9 to 11: old files, two times, the proof |

Expect a push on one of these. Go deeper answers the first four.

- Hundreds of payments a second hit one account. What happens to the version check?
- Money moves between two accounts, and the second append fails.
- A customer asks you to erase their details, and events are never edited.
- How do you prove one account without showing the others?
- A service reads from a copy that's behind. Can it approve a bad payment? See step 4.

What each level should show:

{{levels}}

## Recap {#recap}

We started with one list of events, and put one new question to it at a time.

1. Why was the rent declined? Keep every change, and replay.
2. Two payments at once: append only after the version you read.
3. A lost reply: look for the payment's id first.
4. A dead machine: say yes once two of three copies have it.
5. Payday: split by account.
6. A long history: start from a snapshot.
7. Many accounts: a view, saved together with its position.
8. A view with a bug: build a new one beside it, then switch.
9. Seven years: checked files, then drop the group's copy.
10. A late record: keep two times.
11. A doubting auditor: linked events, and a digest he keeps.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

Read these once the core makes sense.

### Hundreds of payments a second on one account {#hot-account}

A ticket seller's account takes {{hot_rate}} during a big sale. Deciding on one payment and saving it takes about {{append_ms}}. In that time {{owner_batch}} more arrive, and all read the same version. Only one append can win, so most tries fail, and the retries add load.

Give the busy account one owner: one copy of the accounts service that takes all of its payments in turn. It keeps the balance in memory, and decides each payment on the result of the last.

{{figure: one-owner}}

New payments wait while one append is on its way. Then they all go together: several events in one append, with one version check. If one is a resend, the store refuses the batch and names it. The owner answers that one with its first result, and decides the rest again.

The owner holds a claim on the account, as a view worker does in step 7. If it dies or hangs, another copy of the service takes over after 10 seconds. Until then, new payments get "busy, try again". If the old owner wakes up, the version check refuses its appends.

If one owner can't keep up either, split the account into parts, each with its own stream. The balance is their sum. This suits accounts that mostly receive, because one part may hold too little to spend from.

### Moving money between two accounts {#transfer}

Ines sends 40 to her friend Theo. Their streams are on different partitions, so there's no single transaction that can change both.

{{figure: two-appends}}

The accounts service appends "sent 40 to Theo" to Ines's stream, after the usual checks. A transfer worker reads that event, and appends "received 40" to Theo's. It uses the transfer's own id as the payment id. So if the worker restarts and sends it again, the store finds the id, and nothing changes.

That protects a resend, not a replay of the whole history. The ids leave the group with their events after {{hot_days}}. Sent back to the first event, this worker would credit older transfers twice, so we never do that.

If Theo's account was closed that morning, the worker appends "returned 40" to Ines's stream instead. A change made in steps, where a failed step is answered by one that undoes the earlier ones, is a **saga**.

Between the two appends, Ines sees "on its way", and Theo sees nothing yet. A report that adds up all balances has to count that money too, or it comes out short.

### Changing what an event looks like {#event-shape}

Events are never edited, so a seven-year-old event keeps its seven-year-old shape. Say card payments start to carry a currency.

```json
{"type": "paid", "shape": 1, "amount": 60}
{"type": "paid", "shape": 2, "amount": 60, "currency": "EUR"}
```

Every event says which shape it has. When old code can ignore a new field, adding it is all we do. When the meaning changes, we write an **upcaster**, a small function that turns an old shape into the new one as it's read. Here it fills in the only currency the bank had then.

The stored event stays as it was, so its hash still fits. Snapshots are made again.

### Erasing a person from a permanent history {#personal-data}

A customer leaves, and asks the bank to erase their details. But events are never edited, and changing one would break the links.

So personal details, such as names and addresses, never go into an event as plain text. They're encrypted with a key kept for that person, in a separate store. The content hash covers the encrypted text.

{{figure: erased-person}}

To erase the person, delete every copy of the key. The details can't be read any more, in any file, and every hash still fits. This is **crypto-shredding**.

Views and snapshots may hold readable copies, so they have to be cleaned too. Amounts and dates stay. What has to go and what the bank must keep is a question for its lawyers.

### Proving one account without showing the others {#one-account-proof}

Step 11 gives Omar content hashes in place of other people's events. That leaves three gaps.

{{figure: masked-day}}

**A hash can be guessed.** "Paid 15 by card" is short, so Omar could hash every likely payment and see which one fits. So each event also carries a long random value, and the content hash covers it. He gets that value only for Ines's events, so he can't check a guess about the others.

**An event could be left out.** Ines's versions run 1, 2, 3, so a missing one in the middle would show. One missing at the end wouldn't. So "day closed" also seals every account's last version, and Omar checks that hers is the last event we gave him.

**The proof is long.** A partition gets {{partition_day}} on a normal day, and their hashes come to {{masked_bytes}}. For an account used every day, that's {{masked_year}} a year. And we'd read each day's whole file to make them.

A **Merkle tree** is shorter. It hashes the events' content hashes in pairs, then the results in pairs, up to one value, the root. The leader puts the day's root into its "day closed" event. So the root is sealed by that night's digest, and nobody can swap in a tree built later over edited events.

To prove one event, Omar needs one hash from each level: {{tree_steps}}. With them he works out the root, and finds it in "day closed". We give him that event and the link before it, so he can go on to the digest as before. The archiver saves the tree in the day's file, so we read only her events and those few hashes.

The last versions get a small tree of their own, with its root in the same event. Each entry carries a random value too. A few more hashes then prove Ines's last version, and show him nobody else's.

### The event a view never saw {#skipped-event}

In a plain SQL database, a counter hands out positions before a transaction is saved. That hides a trap.

{{figure: late-commit}}

One payment gets position 811 and is slow to finish. Another gets 812 and is saved first. A view worker reads at that moment, sees 812, and saves "read up to 812".

When 811 appears, the worker is already past it. The view is wrong for good, and nothing reports an error.

Our leader doesn't have this problem. It hands out a position only as it accepts the event, one at a time, and workers see only events that two copies have.

With SQL, let the worker read only up to the oldest transaction still open. Then 812 waits until 811 is in.

### Other ways, and when not to do this {#other-ways}

A log such as Kafka is ordered and copied, and views can follow it. But it can't refuse an append because an account's version has moved. So keep the events in a database that can check, and send them on to a log for everyone else.

A balance plus an audit table, written in one transaction, is enough for many systems. But you can rebuild views from it only if every change is truly there.

Some databases keep every old version of a row. That says what it held on 5 March, but not why.

Event sourcing costs more to build and to run. So use it where the history is the point, such as money or stock. The bank's list of branches can stay a plain table.
