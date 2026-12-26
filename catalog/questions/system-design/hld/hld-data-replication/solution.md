## The question {#question}

A payments company holds everyone's balance in a database. If the one server behind it dies, nobody can pay. So the database keeps several copies of each account, on servers in different buildings. Design the part that keeps those copies the same.

{{figure: question}}

Here's a problem to keep in mind. Tara has 100. She pays 30 for groceries, and her phone shows 70. Then the server that told her so goes silent.

{{figure: copies-left@left}}

Two copies are left, as {{fig:copies-left}} shows. One has her payment, and the other still says 100. Which is right, and how can they tell without asking the silent one? Step 7 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What counts as a single failure? | One server, or one whole zone. A zone is a separate building with its own power and network. We have three, in one region. |
| Must payments carry on with no gap at all? | A gap of up to {{allowed_pause_s}} is fine, for the accounts affected. Losing a payment, or making it twice, never is. |
| What if two zones fail together? | Then stop, rather than show a wrong balance. |
| May a customer ever see an older balance than one already shown? | No, on any device. A statement of past payments may be a little behind, if it says what time it's from. |
| How busy does it get? | About {{peak_changes}} at peak, customers and shops together, across {{accounts}}. |
| Does one payment change two accounts, the customer's and the shop's? | Yes. Start with the customer's. The shop's can follow a moment later, as long as it's never lost or doubled. |

So we're building five things:

- Every account has a copy in three zones, and payments carry on when any one server or zone fails.
- A payment a customer was told is done is never lost.
- Each payment counts once on every copy, even when it's sent twice.
- No screen ever shows a balance older than one already shown.
- A server that comes back gets level with the others, and payments don't stop for it.

We're not building fraud checks or refunds. The shop's side, and copies in another region, wait for "Go deeper", at the end.

## The numbers that matter {#numbers}

Two numbers decide something here.

- **{{confirm_ms}}** is about what a payment waits, at a slow moment, for a second zone to save it too. That's short enough to wait every single time.
- **{{peak_changes}}** is more than one server can save. So in the last step we split the accounts.

The rest is about failures. We'll follow Tara's two payments, and break one thing at a time.

{{all-numbers}}

## Step 1: Take a payment on one server {#one-server}

Tara has 100 and pays 30. Her phone must show 70. And if the server restarts a second later, she must not be back at 100.

> Think first: One server holds Tara's balance. What must it do before it tells her phone 70?

It must write the payment to disk first. The server keeps a **log**: a numbered list of changes that only grows at the end. Beside it, it keeps a table of balances, worked out from the log.

{{figure: payment-log}}

For Tara's payment, the server does four things, in this order.

1. It checks that she has at least 30.
2. It adds entry 42 to the log on disk: "Tara pays 30, leaves 70".
3. It changes her balance in the table.
4. It answers her phone.

It takes one payment at a time for each account. So the check and the new entry act as one step, and two payments can't both spend the same 100.

What if the power is cut after step 2? When the server restarts, it reads the log from the last entry its table had. It finds entry 42, and Tara is at 70. Had it answered before writing, she would be back at 100, with 70 still on her phone.

The cost is a short wait for the disk on every payment.

This works until the server itself is lost. Then nobody can pay. If its disk is gone too, so is every balance.

## Step 2: Keep a second copy in another zone {#second-copy}

Say Server A's disk dies. Every balance goes with it. So a second copy must live in another building, away from the same fire or power cut.

> Think first: Server A must keep a copy up to date in another zone. The network between them can lose a message, or deliver it twice. What should A send?

Put Server B in zone B, with the same log and the same table. Server A is the **primary**: the one copy that takes payments and decides their order. B is a follower. It takes payments from nobody, and copies what A does.

What A sends matters, because it sends again whenever a reply is lost. Say Tara pays 30, then 20. Then the message about the 30 arrives a second time, after the one about the 20. {{fig:resent-change}} shows where B ends.

{{figure: resent-change}}

| What A sends | Verdict |
|---|---|
| The change: "take 30" | Breaks: delivered twice, it takes 60 |
| The new balance: "Tara has 70" | Breaks: an old message that arrives late puts back an old balance |
| Numbered entries, applied in order | Our pick |

So B takes entries strictly by number. If its last entry is 42, there are three cases:

- Entry 43 comes: B saves it.
- Entry 42 comes again: B says "I have it", and changes nothing.
- Entry 44 comes first: B asks for 43.

Now each entry counts once on B, however often it's sent. B also saves the number of its last applied entry together with the balance. So a crash halfway can't apply an entry twice.

For now, A answers Tara first and sends the entry afterwards. If A dies, a person points payments at B. Step 6 does that part without a person.

The cost is a second server that repeats every write. And B is always a moment behind A. What if A dies in that moment?

## Step 3: Answer only when a second zone has it {#wait-for-copy}

A tells Tara she has 70, then dies before entry 42 reaches B. Payments are pointed at B, and it says 100. A payment she was told is done has vanished.

{{figure: lost-payment}}

> Think first: A told Tara 70, and died before B heard. What should A have waited for?

It should have waited for B. A now writes the entry to its own disk, and sends it to B at the same time. It answers Tara only when both have it on disk.

{{figure: safe-payment}}

So any balance on a screen is already safe in two buildings. This is **synchronous replication**: the customer's answer waits until another copy has saved the change.

How long is the wait? The two saves overlap, so it's one trip to the other zone and back, and one save there. {{fig:payment-wait}} adds them up: {{confirm_ms}}, even at a slow moment. Nobody notices that on a payment.

{{figure: payment-wait}}

If A finished each payment before it started the next, it could take only {{serial_rate}}. So it sends the next entry while the last one is still on its way. Many entries share one save and one message, and B still saves them in order.

There's a new problem. B restarts for an update, and A waits for a reply that isn't coming. Payments stop. With two copies that must both answer, we now stop twice as often as with one.

## Step 4: Keep taking payments with one copy down {#third-copy}

One restart has halted every payment.

> Think first: Waiting for one other copy means its restart stops payments. How do we wait for safety, and still survive one failure?

Add Server C in zone C, and wait for any two of the three. A counts itself, so it needs one more. Whichever of B and C answers first is enough.

| Try | Verdict |
|---|---|
| Two copies, and stop waiting while one is down | Breaks: if A then dies too, every payment it took alone is lost |
| Three copies, and wait for all three | Breaks: any one of them down stops payments |
| Three copies, and wait for any two | Our pick |

Once two copies have saved an entry, the primary counts it as confirmed. Interviewers also say "committed". This is enough while the same server stays primary. Step 7 adds one rule for a new one.

The two we wait for are a **quorum**: enough copies to go ahead, here a majority.

{{figure: any-two}}

{{fig:any-two}} shows why two is enough. Entry 42 is on A and B. Lose any one server, and at least one of the two left still has it. That's because any two groups of two, out of three, share a server.

So of any two copies, one has entry 42. Entries are saved in order, with no gaps, so the one further along must have it. The same goes for every confirmed entry. The next steps lean on that.

Two details keep the money right.

- The balance on a screen counts only confirmed entries.
- A new payment is checked against every entry in the log, confirmed or not. Otherwise two payments on their way could both spend the same 70.

With each message, A also tells the followers how far the confirmed entries go.

If two copies are lost, the last one can't confirm anything. Payments stop, as we agreed. The cost is a third server, and three writes for each payment.

But now one copy can be behind while everything looks fine.

## Step 5: Show the same balance on every screen {#read-balance}

A and B have entry 42. C hasn't got it yet. Tara's phone shows 70. Her laptop happens to ask C, and shows 100.

{{figure: two-screens@any-copy}}

> Think first: Tara's laptop asks for her balance and reaches C, which hasn't got entry 42. What can C answer, and is that all right?

C answers with a balance that was true a moment ago. That's what makes it dangerous: nothing about it looks wrong.

How far a copy is behind the primary is its **replication lag**. It's often a few milliseconds. When a copy is struggling, it can be minutes.

| Try | Verdict |
|---|---|
| Read any copy | Breaks: C is behind, and shows 100 after 70 |
| The phone remembers it saw entry 42, and only a copy that has it may answer | Breaks: her laptop never saw 42, so it still gets 100 |
| Balances from the primary, dated statements from the followers | Our pick |

So every balance a customer sees comes from the primary. It knows the last confirmed entry. Tara sees 100 until entry 42 is confirmed, then 70, on every screen.

{{figure: two-screens@primary}}

The followers still help. They serve statements of past payments, which may be a little behind if they say so: "payments up to 9:00".

The cost is that followers don't share the work of balance reads. Each one is a tiny lookup in memory, and step 12 spreads them over many servers.

Everything now leans on Server A, for payments and for balances. And zone A has just gone silent.

## Step 6: Choose a new primary when zone A goes silent {#new-primary}

Payments may stop for {{allowed_pause_s}} at most. That's too short to wake somebody up. And if B and C each decide to take over, we have two primaries.

> Think first: A is silent, and B and C could both take over. How do we end up with exactly one new primary, without asking A or a person?

| Try | Verdict |
|---|---|
| A person decides | Breaks: waking someone and checking takes minutes |
| One monitoring server picks | Breaks: it can be down or cut off itself, and then nobody picks |
| Each follower takes over when A is silent | Breaks: B and C both do |
| The copies vote, and two votes of three win | Our pick |

The primary sends each follower a short "still here" many times a second. A follower that hears nothing for {{silence_s}} adds a short random wait, then calls an election: it asks the others to vote for it as primary.

Each election has a number, one higher than the last. That number is the **epoch**. A was primary in epoch 1. So B, whose wait ends first, asks for votes in epoch 2.

{{figure: election}}

Two rules make this safe:

- A copy votes once in each epoch. It writes the vote to disk before it answers, so a restart can't make it vote twice.
- The winner needs two votes of three, its own included.

Two winners would need two votes each. With three servers, one of them would have to vote twice. So each epoch has at most one primary.

{{figure: silence}}

{{fig:silence}} adds up the gap: about {{pause_s}}. Two things can make it longer.

- B and C ask at the same moment, and each votes for itself. That's a tie. Each waits a new random time, then asks again in a higher epoch.
- The payment service, which sits between the apps and the servers, is still waiting for A. It gives up after {{try_next_s}}, then tries the next server.

With one tie and that wait, it's {{worst_gap_s}} at most. That still fits in what we're allowed.

Why not wait less? A short network hiccup or a slow disk would then replace a healthy primary.

B asked first here. C's wait could just as well have ended first. And C has never heard of entry 42.

## Step 7: Let only an up-to-date copy win {#up-to-date}

This is the problem from the start. A is silent. B has entry 42, and C stops at 41. If C asks first and B says yes, C becomes primary, and Tara is back at 100.

> Think first: C asks for votes first. How do we make sure Tara's 70 survives?

Add one rule: a copy says no to anyone whose log is behind its own. To compare two logs, look at their last entries. The higher epoch is ahead. If the epochs are equal, the higher number is ahead.

{{figure: copies-left@vote}}

C asks B, and B says no, because its own log goes further. C has one vote, its own, and can't win.

That vote is now spent. So B asks in a new, higher epoch, and C says yes. Tara's 70 stands. In our story B asked first, as in step 6, so it won in epoch 2.

This always works out, because a winner needs two votes. Of any two copies, the one further along has every confirmed entry, as in step 4. So a copy that lacks one is always refused by someone it needs.

This is **consensus**: a majority settling on one answer, even when some don't reply. Raft and Paxos are well-known ways to do it.

B has won, but it isn't ready yet. It has entry 42, but A may have gone silent before telling it that 42 was confirmed. If B guesses wrong, Tara could still see 100.

So B's first act is to write a blank entry, 43, in its own epoch. It sends that to C, with whatever C lacks.

{{figure: blank-entry}}

Here's the rule for a new primary. It counts copies only for entries of its own epoch. An older entry, like 42, is confirmed once a newer one on top of it is.

Why isn't 42 on B and C enough? A cut-off server might hold an entry from an epoch after 42's. It would count as ahead of both, so it could win later and overwrite 42. With 43 on top, B and C are both in the newest epoch, and they refuse it.

So when C has saved 43, that entry is confirmed, and 42 with it. Only then does B show balances and take payments. This is part of the {{pause_s}} we counted.

The cost is what we agreed at the start. If B were silent too, C alone could never win. Payments would stop, but nobody would be shown 100.

Tara was paying 20 for a taxi when A went silent. She never got an answer.

## Step 8: Make a payment sent twice count once {#sent-twice}

Tara's taxi payment went to A, and nothing came back. Was she charged? Her app can't know. If it gives up, the driver may go unpaid, and if it sends again, she may pay twice.

> Think first: The app sends the taxi payment again, and it reaches B. How does B know whether to charge her?

The entry numbers from step 2 don't help. They stop a copy from applying one entry twice. Here one payment could become two entries, with two numbers.

So the app gives each payment an id before it first sends it. The taxi payment is `p-2`, every time it's sent. This id is an **idempotency key**: it lets one payment arrive many times and count once.

| Where B looks for a repeat | Verdict |
|---|---|
| A payment of the same amount a moment ago | Breaks: two taxi rides at 20 are two real payments |
| Ids in a separate cache, a fast store in memory | Breaks: a crash between the two saves keeps one without the other |
| The id inside the payment's own log entry | Our pick |

When the id is in the entry, any new primary has the ids of every confirmed payment. B looks for `p-2` and adds the entry in one step, as {{fig:taxi-again}} shows.

{{figure: taxi-again}}

- If `p-2` isn't there, B runs the payment.
- If it's there and confirmed, B gives the first answer again.
- If it's there but still on its way, B waits until it's confirmed, then answers.

Here it isn't there. A had written the taxi as its own entry 43, and never got to send it. B's 43 is the blank one, so it runs the taxi as entry 44.

Tara sees 50, and in every case she pays once.

Tara doesn't press anything. After {{try_next_s}}, the payment service tries the next server with the same id. A server that isn't the primary says who is.

The cost is storage and a lookup. Each copy keeps {{id_hours}} of ids, and checks them on every payment.

So far we've treated A as dead. It isn't. Its link to B and C is cut, but customers near zone A can still reach it.

## Step 9: Stop a cut-off primary showing an old balance {#old-balance}

Tara's phone shows 50, from B. Her laptop reaches A. Nobody told A that it was replaced, so it still thinks it's the primary. It shows 70.

{{figure: cut-off@alone}}

> Think first: A is cut off and doesn't know B has replaced it. It can't confirm a payment. Can it still do harm?

Yes. Two servers acting as primary at once is called **split-brain**. Payments are already safe from it, because A needs a second copy to confirm one, and can't reach any. But it answers a balance read alone, from its own memory, and that answer is old.

So a read needs a majority too. Before it shows a balance, the primary asks the others: "do you still follow me?" One yes is enough. With itself, that's two of three.

{{figure: cut-off@asks}}

Cut off, A hears nothing, so it shows no balance. Tara's laptop says "try again", until it reaches a zone that can talk to B. Even if a message got through, B and C would say no. They follow B now.

One question covers every read that is waiting at that moment. So a busy primary asks a few hundred times a second, not once for each read.

| Try | Verdict |
|---|---|
| The primary answers from memory | Breaks: a replaced primary doesn't know it |
| One yes lets it answer alone for a second or two, by its clock | Works at a cost: reads are faster, but a server with a slow clock can show an old balance |
| Ask a majority each time | Our pick |

The cost is one trip to another zone for each balance read, {{zone_trip_ms}} at a slow moment.

After {{step_down_s}} without a yes, A also stops acting as primary. It turns people away at once, so nobody waits for a yes that isn't coming. But no balance rests on it, because A's clock could be slow too.

A still holds two entries it couldn't confirm. Entry 43 is Tara's taxi. Entry 44 is from Nils, another customer, who paid 15 just after the cut. Seconds later, before A gives up, its link to C comes back for a moment.

## Step 10: Refuse what an old primary sends {#old-entries}

A sends C its entries 43 and 44. So far, C looks only at an entry's number. It already has a 43 and a 44, from B, so by step 2's rule it answers "I have them".

A takes that as a second copy, and tells Nils his payment is done. But C's entry 44 is Tara's taxi. B, the real primary, has never heard of Nils.

{{figure: two-logs@meet}}

> Think first: C already has a 43 and a 44. How can it tell that A was replaced?

The numbers alone can't say. The times on the entries can't either. A time says when, not who was in charge.

The epoch can. Every message and every entry now carries the epoch of the primary that made it. Each copy remembers the highest epoch it has seen, on disk, and refuses any message from an older one.

So C, in epoch 2, refuses A's message from epoch 1, and says why. Nils hears nothing yet, which is right. Refusing an old primary by its number is called **fencing**.

A learns that it was replaced, and becomes a follower. It compares its log with B's, from the end back, until an entry matches in both number and epoch. That's 42. Then it drops its own 43 and 44, and takes B's.

{{figure: two-logs@level}}

Is it safe to drop entries in a payments system? Yes, for these two. Neither was ever confirmed, so nobody was told they were done. Any confirmed entry would be on B, because step 7 let B win only with all of them.

Tara has paid for the taxi once, on all three copies. Nils's app got no answer, so it sends his payment again with the same id. B runs it as entry 45.

The cost is one small number on every entry and message. And payments that an old primary never confirmed have to be sent again.

A has just come level when its link fails once more. This time it's gone for two hours, and thousands of payments a second go by.

## Step 11: Bring a returning server back in step {#catch-up}

A was away for {{outage_hours}}. Until it's level again, only B and C are working, and one more failure stops payments. So it should catch up fast.

> Think first: A returns after two hours. What does it ask for, and how does it end up with each payment exactly once?

It tells B that its last entry is 44, from epoch 2. B sends every entry after that, in order. New payments don't stop for this. A applies them by number, as in step 2, so each counts once.

A helps confirm payments only once it has no gap. It says "I have it" for an entry only when it has every entry before it.

{{fig:copy-sizes}} compares two ways back, for all the accounts together. A missed {{missed_bytes}} of entries. A full copy of everything is {{full_copy_bytes}}.

{{figure: copy-sizes}}

| Try | Verdict |
|---|---|
| Copy everything again, every time | Works at a cost: several times more to send after a short absence |
| Send only the balances that changed | Works at a cost: every changed balance and every new id must be searched for, while the log already has them in order |
| Send the missed entries, or a full copy once the log doesn't go back far enough | Our pick |

The log can't be kept for ever. Each copy keeps the last {{log_hours}}. Beyond that, the entries come close to the size of a full copy, so a longer log would save little.

A server that was away for longer gets a **snapshot**: a copy of all balances and payment ids as they stood at one entry, marked with that entry's number. The server swaps in the snapshot, then takes the entries after it.

{{figure: way-back}}

Each follower makes a snapshot every hour, before anyone needs it. So there's always one newer than the oldest entry in the log.

Making and sending snapshots does cost something. While A is away, every payment waits for C. A copy busy sending a snapshot is slower to save new entries. So both jobs are held to a set speed, and catching up takes a little longer.

One group of three servers now survives any one failure. But every payment still goes through a single primary.

## Step 12: Split the accounts over many servers {#many-groups}

At peak we take {{peak_changes}}. We plan {{server_rate}} for one server, which is half of what it could save. The other half is for the day a zone is lost. More copies don't help: each one saves every entry.

{{figure: peak-load}}

> Think first: How do we grow without letting one account's payments get out of order?

| Try | Verdict |
|---|---|
| A bigger server | Works at a cost: it helps until the next busy season, and its failure still pauses every account |
| All three copies take payments for every account | Breaks: two copies could each let Tara spend the same 50 |
| Many small groups, each with its own accounts | Our pick |

Cut the accounts into {{shards}}. A **shard** is a share of the accounts with its own log, its own primary, and its own copy in each of the three zones. A hash turns an account's id into a number, and that number picks the shard. So all of Tara's payments stay in one log, in one order.

Each zone has {{zone_servers}}. A server holds copies of many shards: it's the primary for some, and a follower for the rest. Everything from steps 1 to 11 happens inside each shard by itself.

{{figure: spread}}

Why so many shards? Each server is the primary for {{primaries_each}}. When it dies, each of those holds its own election, so the work lands on many servers, as {{fig:spread}} shows. About {{paused_pct}} of accounts pause for a few seconds, and the rest notice nothing.

If a whole zone goes, about a third of accounts pause, and servers in the other zones take over as primaries. They already save every entry. The half we left free is for the extra work.

How does the payment service know where to go? It keeps a small map of which servers hold which shard. If it asks the wrong copy, that copy says who its primary is. The map itself lives in one more group of three, built the same way.

A server now holds only its share of the accounts. So a returning one has far less to fetch than the sizes in step 11.

The cost is that one payment may touch two shards, Tara's and the shop's. Go deeper covers that.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is an ordinary payment: Tara buys a coffee for 10, on a day when nothing fails. Server B is her shard's primary.

{{figure: flow-pay}}

The second is a primary going silent, then coming back.

{{figure: flow-takeover}}

Here's what each copy of a shard keeps on disk, with the taxi payment as its last entry.

{{figure: stores}}

The payment id is stored twice on purpose: in the log it travels with the payment, and in its own table it can be looked up quickly.

## In the interview {#interview}

Spend your time on what happens when things fail. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what counts as one failure, how long a gap, what a customer may see |
| 11 | Steps 1 to 4: a log, a numbered copy, waiting, any two of three |
| 14 | Steps 5 to 8: reads, the election, who may win, payments sent twice |
| 10 | Steps 9 to 11: the cut-off primary, its old entries, catching up |
| 5 | Step 12: splitting the accounts |

You can say "Raft" early. Then expect to walk through one payment and one election by hand.

Expect a push on one of these, each answered in a step or under Go deeper.

- Can two servers both think they're the primary? What can each one do?
- The new primary has an entry, and doesn't know if it was confirmed. What does it do?
- What if the primary is slow, but not dead?
- How do you replace a server for good, or add more servers?
- Would you put a copy in another region?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one server and a numbered list, and broke one thing at a time.

1. A restart: write the entry to disk before answering.
2. A lost server: a second copy, sent as numbered entries.
3. A payment lost with the primary: wait until a second zone has it.
4. A copy down: wait for any two of three.
5. A copy that's behind: show balances only from the primary.
6. A silent primary: hold numbered elections, one vote each.
7. A winner that lacks a payment: refuse a log that's behind.
8. A lost answer: an id inside the payment's entry.
9. A primary that's only cut off: ask a majority before showing a balance.
10. What it still sends: refuse older epochs.
11. A long absence: the missed entries, or a snapshot.
12. Too much for one server: many shards, each a small group of its own.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### When the longer log must lose {#longer-log}

Step 7 compares the epoch before the number. Here's a case where that order matters.

Say A was busy while it was cut off, with more payments from Nils, and its log ends at 46. Meanwhile Tara bought a coffee, saved as entry 45 on B and C. Then B dies before A has dropped anything. A and C are left.

{{figure: longer-log}}

If only the length counted, A would win. It would send C its own entries, and Tara's confirmed coffee would be overwritten. By epoch, C is ahead: its last entry is from epoch 2, and A's is from epoch 1. So C refuses A, and A votes for C.

The same order is why step 7 needs the blank entry. Say one server wins epoch 2, writes an entry, and is cut off before anyone copies it. Another wins epoch 3, and copies an old entry from epoch 1 to a second server.

That old entry is on two copies now. But the first server still ends in epoch 2, so it can still win and overwrite it. An epoch 3 entry on top, on both copies, prevents that.

### Refusals, and how long an id lives {#id-life}

Say Tara has 5 left, and a payment of 20 is refused. Money arrives a minute later, and the app sends the same payment again. If it now succeeds, she pays for something she was told had failed. So a refusal is a log entry too, under the payment's id.

An id that comes back with a different amount is a bug in the app. Refuse it, rather than guess which amount is right.

Ids are dropped after {{id_hours}}. So each payment also carries the time it was first made, and anything older than that is refused. Otherwise a very late repeat would look new, and charge again.

### Replacing a server that won't return {#replace-server}

A server that lost its disk has forgotten its votes and what it saved. If it came back under its old name, it could vote twice in one epoch. So it comes back as a new server, with a new name.

{{figure: replace-server}}

At first, the new server copies everything and has no vote. Once it's level, one log entry adds it, and another removes the old name.

Change one server at a time. If two changed at once, a majority of the old group and a majority of the new one might share no server, and each could elect a primary.

Adding servers works the same way. Pick a shard on a busy server, give it a new copy on the new server, let that catch up, swap it in, and update the shard map. With {{shards}} there are many small pieces to move. If one shard is too busy by itself, split it: one log entry marks the cut, and each half goes on with its own log.

### Paying the shop {#shop-side}

The shop's account is usually in another shard, with its own log. No single entry can cover both.

{{figure: shop-side}}

So the entry that takes Tara's 20 also records that the shop is owed 20. A worker asks for debts that are confirmed, never ones still on their way, or it could pay for an entry that is later dropped. It adds the money in the shop's shard, and repeats until that's confirmed.

The credit has an id of its own, `p-2-shop`. If both accounts happen to share a shard, `p-2` alone would look like a repeat of Tara's payment. A crash anywhere only means another try, and the id stops a second credit.

The age limit on ids doesn't apply to these credits. One that has been stuck for two days must still be paid. So the shop's shard keeps the id until Tara's shard has marked the debt as settled. Alert somebody when a debt is more than a few minutes old.

For a second or so, the money has left Tara and not reached the shop. If nobody may ever see that, use **two-phase commit**: both shards first promise the change, then both make it. The price is that a failure in between holds both accounts until it's settled.

A very busy shop would get thousands of entries a second in one shard. Add up its payments for a second, and write one entry for the total that lists their ids.

### A primary that is slow, not dead {#slow-primary}

A failing disk can still let a server say "still here". No election starts, and every payment crawls. So the primary times its own saves. If they're slow for several seconds, it hands over: it stops taking payments, brings a follower level, and tells it to call an election at once.

The opposite also happens. A copy with a bad link keeps losing touch, and keeps calling elections that unseat a healthy primary. The fix is a **pre-vote**: before it raises the epoch, it asks whether the others would vote for it. While they still hear the primary, they say no.

Watch three things: how far each follower is behind, how often elections happen, and how many shards are down to two copies.

### Checking that the copies agree {#check-copies}

A bug or a bad disk can still make one copy differ, and nobody would notice until it became primary.

{{figure: check-copies}}

So each night, every copy of a shard takes its balances as they stood at the same entry, and turns them into one short hash. If one hash differs from the other two, that copy is rebuilt from a snapshot. If all three differ, page somebody.

Copies aren't a backup. If a bug takes money from the wrong account, all three copies repeat it faithfully. So also keep snapshots and the log in separate storage, for weeks, where nothing can change them.

### Faster balance reads {#faster-reads}

At peak we serve {{peak_reads}}, or about {{reads_each}} for each server. Those are lookups in memory, so our size needs nothing more. These two ways help when it does.

A **lease** is a promise that lasts a set time. The followers promise to elect nobody for, say, two seconds, and the primary answers reads alone until then. It's safe only if every clock runs at nearly the same speed. A server that is paused has to check the time again before it answers.

A follower can also serve exact balances. It asks the primary for the last confirmed entry, and waits until it has that entry itself. The primary must first check that the others still follow it, as in step 9, or a cut-off one could give an old answer. That saves the primary work, not time.

### Other ways {#other-ways}

**Five copies** survive two failures at once. Each payment then waits for three copies, and there are five to pay for.

**A copy in another region** survives losing the whole region. If payments wait for it, each takes a long trip, often tens of milliseconds or more. If they don't wait, a lost region also loses its last payments. Many teams don't wait, and accept that for a disaster.

**Only two zones** can't work on their own. Whichever zone holds two of the three copies takes payments down with it. A small third site that only votes and keeps the log is enough.

**An outside service that picks the primary** can replace the elections. It's built from three or five servers with the same rules inside. You still need the epoch on every message, because the old primary may not know it was replaced.
