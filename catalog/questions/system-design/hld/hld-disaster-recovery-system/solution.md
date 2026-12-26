## The question {#question}

A bank runs from one data centre, called Harbour. Every balance and every payment lives there. If a flood destroys the building, the bank goes with it.

Design a second site that can take over, with its data almost current. It must never claim to be ready when a switch would lose confirmed transfers. And the switch itself must be rehearsed, so nobody has to improvise it.

{{figure: question}}

Picture a screen on the bank's wall. We'll call it the board. In {{fig:question}} it has two blanks: what we'd lose, and how soon we'd be back. Each step either shrinks a blank or catches the board lying.

Here's one problem to keep in mind. We've added the second site, called Hill, and {{fig:false-zero}} shows its screen on a Tuesday morning. The screen hasn't changed for ten minutes. Harbour is running, and customers are paying as usual.

{{figure: false-zero@screen}}

"Last entry" is the newest change Hill has from Harbour. Real entry numbers are long, so we write only their last three digits. Is Hill ready to take over? Step 5 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What must we survive? | The loss of a whole data centre, for good. One broken server is already handled inside each site. |
| How much may be lost? | While the sites can talk, nothing a customer was told is done. If they can't, tell us at once what is at risk. |
| How soon must the bank be back? | Within {{back_target_min}} of the site going silent. |
| If the link to the second site breaks, should payments stop? | No. Cables break far more often than buildings do. Keep going, but don't call the second site ready. |
| Does the switch have to be automatic? | That's your call. Tell us who decides, and on what. |

So we're building four things:

- a second site with nearly current data, and enough servers to carry the busiest hour alone;
- a way to decide on the switch, and to carry it out;
- an honest answer to "are we ready?";
- a way to prove it.

We're not building for the loss of both sites on one day. And we don't design how the ledger, the book of all balances, does its sums.

## The numbers that matter {#numbers}

The sizes and times here are assumptions for one imagined bank. Three of them decide the design.

- **Loading a full copy of the data takes {{restore_hours}}.** That's longer than the whole promise. So Hill must already be running, with the data loaded.
- **One round trip to Hill takes {{link_wait_ms}}.** No customer notices that. So Harbour can wait for Hill on every transfer.
- **The bank must be back in {{back_target_min}}.** That leaves no time for a meeting, or for typing commands.

{{all-numbers}}

## Step 1: Keep a copy of everything far away {#nightly-copy}

On Friday at 10:42, a flood takes Harbour. Every balance in the bank goes with it.

> Think first: Harbour could be destroyed. What's the simplest thing that lets the bank start again?

Each night at midnight, copy the whole database to a second site. Hill is {{site_km}} away, so one flood, fire or power cut can't take both. A copy on other machines in Harbour would drown with the first.

If Harbour goes, we load the last copy onto servers at Hill, and carry on from there. {{fig:day-lost}} shows what that copy misses on Friday.

{{figure: day-lost}}

Now we can fill in the board.

{{figure: board@nightly-copy}}

The first blank, what we'd lose, has a standard name: the **recovery point objective** (RPO). It says how much recent work we accept losing. Ours is up to a day, and a bank can't tell people that a day of payments never happened.

The second blank, how soon we're back, is no better. Loading the copy alone takes {{restore_hours}}, before a single system starts.

Both are far too big. A closed bank can open again, but a lost payment may never be found. So we start with the first blank.

## Step 2: Send every change as it happens {#ship-log}

We take {{transfers_day}} a day. A flood just before midnight would lose nearly all of them.

> Think first: What could we send Hill all day long, instead of a full copy once a night?

A database already keeps what we need. Before it changes a balance, it writes the change to a file, in order, and gives it a number. That file is its **write-ahead log**. So send the log to Hill, entry by entry, as it's written.

Hill runs the same database. It applies each entry in the same order, and holds the same balances a moment later. A second site that follows the first like this is a standby.

{{figure: two-logs}}

In {{fig:two-logs}}, Mira has just sent Theo 500 for rent. That's entry 204, and it's on its way. If an entry goes missing, Hill asks for it by number. Until it comes, Hill applies nothing after it.

Two other ideas come up here.

| Option | Verdict |
|---|---|
| Copy the whole database every hour | Breaks: one copy takes {{restore_hours}}, so the next is due long before it ends |
| Send each account's new balance | Works at a cost: one that arrives late overwrites a newer one, and a balance alone doesn't say which transfers made it |
| Send the log, in order | Our pick |

The data at Hill is already loaded, so there's nothing to restore.

{{figure: board@ship-log}}

The cost is a cable, and a full set of servers that mostly wait.

We also keep the nightly copies, and with each one the log written since. Both are kept at Hill, and again in far storage: a third place, away from both sites, that only stores files. A mistake is an entry too, and Hill repeats it faithfully. Go deeper shows how the old copy helps then.

Hill is always a little behind, though. Mira's transfer was in that last second.

## Step 3: Say "Sent" only when Hill has it {#wait-for-hill}

At 10:41:58, Harbour saves entry 204, and Mira's phone says "Sent". The flood comes before the entry leaves the building. Hill has never heard of her rent.

> Think first: Mira was told "Sent", and Hill never got her transfer. What should happen before Harbour says "Sent"?

So change the order. Harbour saves the entry, sends it to Hill, and waits. Once Hill has saved it to disk, it says so, and only then does Harbour tell Mira "Sent". This is **synchronous replication**: the second copy is made before the answer, not after it.

{{figure: when-sent}}

{{fig:when-sent}} shows both orders. Sending faster won't help, since there's always a last entry that hasn't arrived. Nor will waiting until the entry has left Harbour. If the cable is cut while it's on its way, it never arrives, and Mira has already been told.

How long should Harbour wait for?

| Harbour answers | Verdict |
|---|---|
| First, and sends a moment later | Breaks: transfers people were told are done can vanish |
| Once Hill has it on disk | Our pick |
| Once Hill has applied it too | Works at a cost: one slow entry at Hill holds up everyone, for no extra safety |

Saved is enough. Hill applies whatever is left before it ever takes over.

{{figure: board@wait-for-hill}}

Every transfer now takes {{link_wait_ms}} longer. Nobody sees that, though one very busy account feels it (Go deeper). The bigger cost is that Harbour depends on Hill. If Hill can't answer, nobody can pay.

## Step 4: Keep paying when the cable is cut {#go-alone}

On Tuesday at 10:20, a digger cuts the cable to Hill. Harbour is fine, but every transfer waits for a Hill that can't answer. The bank has stopped.

> Think first: The cable to Hill is cut, and Harbour is healthy. Should Harbour keep confirming transfers?

We agreed that it should. So give the wait a limit. If Hill hasn't answered for {{give_up_s}}, Harbour goes on alone. It confirms transfers with only its own copy, and keeps the entries to send later.

The app waits {{app_wait_s}} for an answer. Our limit is inside that, so customers see a slow transfer, not a failed one.

{{figure: cut-cable}}

Once alone, Harbour stays alone until Hill has nearly caught up. Otherwise, a flickering cable would make transfers slow again and again.

| Option | Verdict |
|---|---|
| Stop paying until the cable is mended | Works at a cost: nothing can be lost, but a digger can close the bank |
| Add a second cable, by another route | Works at a cost: cuts get rarer, but Hill itself can still be down |
| Go on alone after a short wait | Our pick |

Some banks do stop, for their largest payments only. A second cable is worth having too, but it doesn't replace the short wait.

Going on has a price. Tuesday's cut lasts {{cut_min}}, at a busy time. By the end, about {{alone_transfers}} are confirmed and sit in one building. A flood before Hill catches up would lose them.

Harbour knows that it's alone. Does Hill?

## Step 5: Never let Hill say it's ready when it isn't {#honest-claim}

Harbour knows that it's alone, but Hill doesn't. This is the problem from the start. At 10:30 on Tuesday, Hill's screen says "Last entry 870, 0 behind, READY".

Hill compares itself with the last thing it heard, and it has heard nothing for ten minutes.

> Think first: The cable is cut, and Harbour is confirming alone. How can Hill's screen be stopped from saying "READY"?

{{figure: false-zero@truth}}

Hill can't find out what it's missing. The only site that knows is the one it can't hear.

Turning "not ready" after a minute of silence isn't right either. In a real flood, Hill hears nothing either. And that's just when it does have everything, because Harbour waited for it on every transfer until the end.

So Harbour must say it first. We keep one small note, the **site record**. It says which site is the bank, and what the other site is known to have. And we follow one rule: Harbour changes the record *before* it confirms even one transfer alone.

{{figure: claim-first}}

Why before, and not just after? If a flood came in between, the record would still say "everything", and a confirmed transfer would be missing.

Where can the record live? It must outlive Harbour, and be reachable when the cable isn't. So it has three copies: one at Harbour, one at Hill, and one at a small third site, the **witness**.

The witness stands apart from both, on other power and other lines. It holds this note, and no transfers.

A change counts once two of the three copies have it. So any one of them can be down. A small ready-made store does this for you, such as etcd or ZooKeeper.

If Harbour can reach neither of the others, it can't change the record. Then it stops confirming, and the app shows "Checking" in place of "Sent".

Now the board can be honest. It's a screen that runs outside Harbour, and it reads the record from at least two copies, every second. If it can't, it says NOT KNOWN. Silence never reads as READY.

{{figure: board@honest-claim}}

At 11:00, the cable is mended, and the way back runs in the same careful order. Hill fetches what it missed, and when it has nearly caught up, Harbour waits for it again on every new transfer. Once Hill has every entry, and not before, the record says "everything". A crash halfway leaves the record too gloomy, never too hopeful.

The ledger isn't the only thing that must survive. Logins, payments still waiting to go out, and the app's own data are sent to Hill in the same way. The record says "everything" only when Hill has all of them.

This costs a third site, though a tiny one. And a healthy Harbour that is cut off from both others has to stop. The first blank is now true at any moment. The second still says that we don't know.

## Step 6: Decide to switch {#decide-switch}

It's Friday, 10:42, and Harbour goes silent. From Hill, a flood looks exactly like Tuesday's cut cable. The promise is to be back within {{back_target_min}}. That promise is the board's second blank, the **recovery time objective** (RTO).

> Think first: Hill can't reach Harbour. What do you need to know before moving the bank, and who decides?

Machines collect the facts, and a person decides. Three watchers in different places keep trying Harbour: Hill, the witness, and test customers. A test customer is a program that uses the bank over the public network, as a phone would.

{{figure: three-watchers}}

{{fig:three-watchers}} shows why one watcher isn't enough. When all three have failed for {{notice_min}}, a program calls the person on duty. If nobody answers within {{call_min}}, it calls the next name.

Failing test customers alone also call them. Harbour may be half dead. Machines still get answers from it, but people get errors.

The board shows two things: who can't reach Harbour, and what a switch would lose. The second comes straight from the site record. One named person decides, within {{decide_min}}, with no meeting.

| Option | Verdict |
|---|---|
| Switch as soon as Hill loses Harbour | Breaks: Tuesday's digger would have moved the bank to a site with missing entries |
| Switch by itself when all three watchers agree | Works at a cost: saves a few minutes, but a network fault that would soon clear closes the bank for a full switch |
| One person decides, on facts already gathered | Our pick |

Some trouble isn't a reason to switch at all. If a bad release shows wrong balances, Hill has the same ones, so moving fixes nothing.

With one call that nobody answers, {{before_min}} go by before anything moves. And someone must be awake, and allowed to decide, at any hour.

In {{fig:three-watchers}}, two cases look the same to every watcher: Harbour flooded, and Harbour running with all its long lines cut. What if we're wrong, and it's still running?

## Step 7: Make sure only one site is the bank {#stop-old}

Go back to Tuesday. At 10:30, Harbour's other long lines fail too, so from outside it looks dead.

The board warns that a switch loses everything since 10:20. The person on duty accepts that loss, and we switch to Hill. But Harbour is still serving its own city.

> Think first: Harbour may still be running where we can't see it. How do we make sure it isn't acting as the bank?

{{figure: two-banks}}

Theo has 500. He takes it out at a branch, which asks Harbour. Then he sends it in the app, which asks Hill. Two sites acting as one is called split brain, and here it paid out his money twice.

We can't order Harbour to stop, because we can't reach it. Sending all customers to Hill isn't enough either, since branches near Harbour still have a way in. So Harbour must stop by itself.

Harbour may act as the bank only while it holds a **lease**: a permission that runs out by itself. It lasts {{lease_s}}, and Harbour renews it every few seconds, with two of the record's three copies. Without a lease, it doesn't even show a balance. A site cut off from the other two can't renew, so it stops.

Here is the switch, in {{fig:stop-then-start}}.

1. The person on duty presses Switch. The record changes to "Hill is the bank" and "Harbour has nothing promised". Both change in one atomic step, which happens whole or not at all. It's refused if the record no longer reads as the person saw it.
2. From then on, no renewal for Harbour can get two copies.
3. Hill waits {{takeover_wait_s}}. A lease lasts {{lease_s}} at most, so any that Harbour still held has run out, with some time to spare. Then Hill begins.

{{figure: stop-then-start}}

The record also counts the switches, with a number called the term. This one takes it from 7 to 8. Hill refuses anything sent under term 7, so a late entry from Harbour can't slip in.

The record is just as strict: every change to it names the owner and the term it expects to find. Say Harbour times out on Hill just then, and tries to write "going on alone". It expects term 7 and the record says 8, so the change is refused. Harbour confirms nothing.

Hill's wait is dead time, and it's the price of never having two banks. Harbour's own city loses service too, when Harbour is cut off.

Hill is now the only bank, and it has the data. But a database isn't a bank.

## Step 8: Start the bank's systems in the right order {#start-order}

Hill has five systems to start. Someone starts cards first. It asks the ledger for a balance, gets nothing, and refuses every card.

Started safely, one by one, they take {{start_sum}}. Add {{before_min}} before the switch and {{open_min}} of last checks after it, and we're back in {{one_by_one_min}}. We promised {{back_target_min}}.

> Think first: Hill has the data, and five systems to start. In what order, and what can start together?

Write down what each system needs, and let a program start each one as soon as those are up. That plan is the **runbook**, and ours is code. It lives at Hill and at the witness, never only in Harbour.

| System | Needs | Takes to start |
|---|---|---|
| Ledger | nothing | {{ledger_min}} |
| Login | nothing | {{login_min}} |
| Payments | the ledger | {{payments_min}} |
| Cards | the ledger | {{cards_min}} |
| App | login and payments | {{app_min}} |

The ledger and login need nothing from each other, so they start together. Payments and cards start when the ledger is up, and the app starts last. {{fig:start-times}} draws both ways against the time we have.

{{figure: start-times}}

The time is now the longest chain, {{start_chain}}, and not the sum. With the same {{before_min}} before it and {{open_min}} after it, the bank is back in {{in_order_min}}.

Each step ends with a check, such as "the ledger reads back its last entry". A failed check stops the run and calls a person. Typing from a written checklist would take one step at a time, and tired people skip lines.

Customers come last. Phones, branches and cash machines find the bank by its name, which leads to an address. The runbook changes that address from Harbour's to Hill's.

Phones and networks remember an address for a while. The bank chooses for how long, with a setting called the TTL, or time to live. We keep it under a minute, and set it long before any flood. Apps retry and look the name up again, and Hill lets people in a share at a time.

{{figure: board@start-order}}

The cost is care. The runbook changes whenever a system does. And Hill must run the same releases, settings and keys as Harbour, so every release goes to both.

The ledger is up. But three people had pressed Send around the moment of the flood, and two of them never got an answer.

## Step 9: Settle the transfers caught in the middle {#caught-middle}

Mira's phone said "Sent". Omar and Priya pressed Send at 10:42:00, and Harbour went dark before it answered them. Omar's entry reached Hill, and Priya's didn't. Their two phones look the same.

> Think first: Omar pressed Send, got no answer, and the bank has moved to Hill. What should his phone show, and do?

"Failed" would be a lie, because Omar's went through. A fresh try would pay twice. "Sent" would be a lie for Priya. So the app shows "Checking", and asks again once Hill is open.

It must ask with the same request. Every transfer carries an id made by the phone, an **idempotency key**. The id is saved inside the same log entry as the transfer, so it reaches Hill with it or not at all. An id kept in a separate cache could be lost while its transfer survives.

{{figure: three-transfers}}

{{fig:three-transfers}} shows all three.

- Mira, entry 204. Hill has it, and she was told. It stands.
- Omar, entry 205. Hill has it, and he wasn't told. His phone asks again, Hill finds the id, and he sees "Sent".
- Priya, entry 206. Hill never got it. Her phone asks again, and Hill doesn't find the id, so it handles the transfer now, as a new one.

Usually Priya then sees "Sent". If her money has gone in the meantime, she sees "Failed", and now that's true.

None of them moves money twice. Finding the id and saving it are part of one database transaction, a group of changes that happens whole or not at all. So two retries at once can't both get in.

Payments to other banks need the same care, because Hill can't be sure which messages left Harbour. They carry the id too. Many banks keep it, and ignore a second copy, so Hill can send again. Where a bank can't do that, Hill first asks it what arrived.

Now we can say exactly what a flood loses.

{{figure: what-is-lost}}

Hill keeps the ids for {{id_days}}, so a phone that was switched off can still ask. It refuses an older request, since it may have forgotten the id. The price of all this is that Omar and Priya see "Checking" until Hill opens, about {{in_order_min}}.

On paper, everything now works. Nobody has ever done it.

## Step 10: Prove it before the flood {#rehearse}

The first time we try it, cards won't start at Hill. A certificate there, the file that proves who a server is, ran out months ago. All that time the data was complete, and the board said READY.

> Think first: The data at Hill is complete. What would convince you that Hill can really run the bank?

Only one thing proves that Hill can be the bank: Hill being the bank. So every {{drill_days}} at most, we switch for real. That's a **failover drill**.

{{figure: drill-run}}

Harbour stops taking transfers, and Hill gets the last entry. Then the record names Hill, and the runbook starts it. It's the same runbook we'd use in a flood. Nothing is lost, because Harbour stops first.

The bank then runs from Hill for a week, through the busiest hours, with Harbour as its standby.

| Option | Verdict |
|---|---|
| Read the plan through together | Works at a cost: people learn their parts, but it can't find an expired certificate |
| Each week, start the systems on a separate copy of Hill's data | Works at a cost: finds most broken steps, but says nothing about real load or moving customers |
| Run the bank from Hill, for real, a few times a year | Our pick, with the weekly run in between |

A program also checks Hill every day. For every block of accounts, it works out a checksum, a short number made from the data, at both sites as of the same entry. A damaged block gives a different number, where reading back a few accounts could miss it.

It checks that Hill has the same releases, settings and keys, and looks for certificates about to run out.

A daily check can't see what breaks an hour later. So Hill's servers also report every few seconds that they're up. If too few report to carry the bank, the board says NOT READY at once.

Our last drill took {{drill_min}}. But a planned drill skips the noticing, the calls and the decision, which take {{before_min}}, and Hill's short wait. So the board adds those, and shows {{flood_min}}. That total must fit in {{back_target_min}}, not the drill's own time.

READY now needs three facts, as {{fig:ready-facts}} shows.

{{figure: ready-facts}}

The site record says Hill has everything. Hill itself is fit: the latest daily and weekly checks passed, and its servers are reporting now. And the last drill is under {{drill_days}} old, with a total that fits the promise. If one is missing or old, the board says NOT READY, and why.

{{figure: board@rehearse}}

Each drill costs a planned pause, at a quiet hour, and a risk we take on purpose. A planned drill also never tests the people. So some start with a surprise call to whoever is on duty.

After a real switch, Hill is the bank, and it has no standby of its own.

## Step 11: Get a second site back {#go-home}

Harbour's servers were upstairs, and stayed dry. Switched on again, its log ends with entry 206: Priya's transfer, never confirmed. Hill's entry 206 is somebody else's. Priya's phone has asked again since, so Hill made her transfer under a later number. If Harbour carries on from its own log, she pays twice.

> Think first: Harbour is dry, and its servers start. What must happen before it can be trusted with a copy again?

From the switch on, Hill's log is the true one, whatever Harbour holds. Harbour wakes without a lease, so it can't act as the bank. It becomes Hill's standby, in {{fig:parted-logs}}.

{{figure: parted-logs}}

1. Harbour compares its log with Hill's. Both have 205, written under term 7. At 206 the terms differ, so that's where they part.
2. It undoes its own 206, and sets it aside for people to check.
3. It fetches everything Hill has done since.
4. When it has nearly caught up, Hill waits for it again on every transfer. Once Harbour has every entry, the record says so.

Merging the two logs would be wrong. They hold different entries under the same numbers, built on different balances. Playing both would take Priya's money twice.

Wiping Harbour and copying everything is safe, but it takes {{restore_hours}}, for a few hours of difference. If the servers were destroyed, new ones do need that full copy.

Moving the bank home is called **failback**. It's one more planned drill, on a quiet night, and there's no hurry.

Until Harbour catches up, a second disaster would lose confirmed transfers, and the board says so. Far storage limits the damage. It already holds the last nightly copy and the log written since. From the first minute, Hill sends it any entry it's missing, then every new one, and the nightly copies too.

If we then lost Hill as well, we'd load that copy somewhere new and play the log. That would cost the last few seconds of transfers. But the bank would be closed for hours, far beyond our promise.

We also set up a new third copy of the site record, the same day. With Harbour gone, only Hill and the witness are left, and losing the witness would stop Hill.

Now we have two sites again, and a board that people can believe.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is one transfer on a normal day.

{{figure: flow-transfer}}

The second is Friday's switch.

{{figure: flow-switch}}

Here's what's kept where.

{{figure: stores}}

## In the interview {#interview}

Open with the two blanks. They give you an order to work in, and the interviewer a way to follow. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what we must survive, how much may be lost, how soon we're back |
| 10 | Steps 1 to 3: a nightly copy, the log, and waiting for Hill |
| 10 | Steps 4 and 5: the cut cable, and an honest READY |
| 12 | Steps 6 to 8: who decides, one bank at a time, and starting in order |
| 8 | Steps 9 to 11: transfers in the middle, drills, and going home |

The step people miss is step 5. Many designs end with "Hill reports how far behind it is". Show that report saying 0 while the cable is cut.

Expect a push on one of these. Each is answered under Go deeper.

- A bad release sets balances to zero, and Hill copies it. Now what?
- The flood comes while Harbour is alone. What do you tell customers?
- The bank has several databases. Do they stop at the same moment?
- What if the sites are thousands of kilometres apart?
- What if a clock runs fast, or a server freezes for a while?

What each level should show:

{{levels}}

## Recap {#recap}

We started with two blanks, and broke the design until both could be filled in truthfully.

1. What we'd lose: a day, then a second, then nothing a customer was told is done.
2. A cut cable: Harbour goes on alone, but changes the site record first.
3. The switch: facts from three places, one person who decides, and a lease that keeps it to one bank.
4. The start: a runbook, as fast as its longest chain.
5. Caught in the middle: ask again, with the same id.
6. The proof: a real switch, a measured time, and READY that expires.
7. Afterwards: the old site follows the new one, and we go home when it's quiet.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### When the mistake is copied too {#copied-mistake}

At 14:05, a bad release goes out, and thousands of balances become zero. Hill applies those entries milliseconds later. A second site protects you from losing a building, not from a mistake.

This is why the nightly copy stayed. Load it on spare servers, then play the log up to 14:04 and stop. That's **point-in-time recovery**.

{{figure: undo-mistake}}

The transfers made after 14:05 are real, but we can't play their entries. Each was built on the zeroed balances. So a program reads each later transfer's id, accounts and amount from the log, and sends it in again as a new request. The restored ledger has never seen those ids, so each is done once.

Some will now be refused, because the money isn't there. Others were wrongly declined that afternoon, because a balance read zero. People settle both kinds, one by one.

All of this takes hours, because the copy alone needs {{restore_hours}}. So the promise of {{back_target_min}} covers a lost site, not a copied mistake. Say so, and practise this on its own.

An attacker can delete copies as well as data. So keep them where nobody can change or delete them for a set time, under a separate login.

### If the flood comes while Harbour is alone {#lost-while-alone}

This is the one case that loses confirmed transfers, so the board must size it. The site record says where the gap starts: after 870. While it's alone, Harbour also tells the witness its newest entry number every second. That says roughly where the gap ends.

The person on duty then has a real choice. If the building is gone, waiting gains nothing, so switch.

If it still stands, and only its lines are down, waiting may lose nothing. But with its lines down, Harbour has no lease, so the bank is closed for as long as we wait. After {{back_target_min}} we've broken the other promise.

Then say it plainly to customers: transfers between these two times may be missing, and we're rebuilding them. Other banks and card networks have their side of each payment. Each phone kept a receipt with its transfer's id. And if Harbour's disks survive, its log holds the rest.

### Several databases, one moment {#same-moment}

A bank has more than one database. Say the ledger and cards each send their own log. The ledger loses its link and goes on alone, while cards still reaches Hill. Now Hill can hold a card payment of 40 that no account has paid for.

{{figure: one-moment}}

So databases that share payments share one claim in the site record. When one of them gives up on Hill, all of them stop sending, and the record changes once for the group.

A few payments were under way at that moment, and may have one half at Hill. Both halves carry the same id. So Hill lists the halves without a partner, and finishes or undoes each one before it opens.

### When the sites are further apart {#further-apart}

The wait hurts most on one busy account, such as a large shop's. If each change waits for Hill before the next begins, that account takes at most {{busy_account}}. The usual fix is to add many payments into one entry, so they share one wait.

On another continent, {{far_km}} away, one round trip is {{far_wait_ms}}. Then don't wait for the far site. Put a log keeper {{keeper_km}} away: a small site that only holds log entries. Harbour waits for it, which takes under a millisecond, and the keeper passes the log on.

That changes what "has everything" means. The site record now counts an entry as safe once the keeper has it. And before the far site takes over, it must fetch every entry the keeper still holds.

{{figure: near-keeper}}

The keeper holds only the last stretch of log, so it's cheap. The risk is one disaster that takes both. Then the newest entries, those not passed on yet, are lost. The board should say that too.

### Why the wait is longer than the lease {#lease-margin}

Harbour's lease lasts {{lease_s}}, and Hill waits {{takeover_wait_s}}. The extra covers two small errors.

The first is clocks. Harbour counts its lease from the moment it asked, and Hill counts from when the switch was saved, each on its own clock. Neither compares the time of day. Two clocks can run at slightly different speeds, but over a few seconds that's far less than the margin.

The second is a frozen server. Harbour checks its lease, freezes for a minute, wakes, and finishes its answer. So it checks again just before it answers. A tiny gap remains, between the last check and the answer leaving.

If Hill was connected, a late transfer still needs Hill's yes, and Hill refuses the old term. If Harbour was alone, one late answer could get out. No wait removes that fully. The entry is in Harbour's log, so the check in step 11 finds it, and a person settles it.

### Everyone comes back at once {#crowd-returns}

When Hill opens, half an hour of waiting customers arrive together. Hill's caches, its stores of ready answers, are empty. Phones retry all at once. That can knock over a site which has just started.

So Hill's front door lets in a share of customers, watches the ledger's response time, and then lets in more. The rest see "back in a moment", with a time to try again. Apps spread their retries out at random, so they don't come in waves.

This is also why drills run through the busiest hours. Hill needs room for more than a usual peak, and only real load shows whether it has it.

### Other ways {#other-ways}

**Both sites serve at once.** Each is the bank for half of the accounts, and the standby for the other half. Nothing sits idle, and both sites prove themselves daily. But a transfer between the halves now needs both sites, and each must still have room for everything on the day the other is lost.

**A cheaper standby.** Keep the data at Hill current, with most servers switched off until they're needed. Starting is slower, and it's less often proven. That suits systems that can wait a day, such as reports.

**Rent the second site** in a cloud. You pay for less while it waits. Make sure the servers you need are reserved, because after a big flood others will ask for them too.

**One promise per system.** Payments may need {{back_target_min}}, while the staff canteen can wait a week. Sort systems by what an hour without them costs, and spend the money at the top of the list.
