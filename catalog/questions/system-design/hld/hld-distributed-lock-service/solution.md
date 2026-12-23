## The question {#question}

A shop reads its prices from a price store. A price job reads them, works out new ones and writes them back. The job runs on two machines, Ash and Birch, so that one can take over from the other. If both run it at once, they overwrite each other.

So a worker must hold a lock called "prices" before it touches them. Design the service that hands out such locks, for many applications.

{{figure: question}}

Here's one problem to keep in mind. Ash holds "prices", and its machine pauses at second 4. The service hears nothing more from Ash, so at second 15 it gives the lock to Birch.

{{figure: late-write}}

At second 24 Ash wakes, and sends the write it was about to send, as {{fig:late-write}} shows. Which of the two writes should the price store keep, and how can it tell them apart? Step 4 answers it.

## What we're building {#scope}

Ask before you design. The first two answers shape everything after.

| You ask | They say |
|---|---|
| If we can't be sure who holds a lock, do we wait, or let someone in? | Wait. Two holders at once is never acceptable. A short wait is. |
| What do the locks protect? Can that thing check a number on each write? | Databases and services we control. Yes, they can. |
| What if a holder crashes? | The lock must free itself, within about half a minute. A holder that finishes should free it at once. |
| How long do workers hold a lock? | Mostly seconds, sometimes hours. The worker can't always say in advance. |
| How many locks, and how many handed out? | {{locks_held}} at peak, and {{grant_rate}}. A grant is one lock given to one worker. |
| One region, or many? | One region with three zones, which are separate buildings with their own power. Losing one zone must not stop the service. |

So the service must do four things:

- Give a lock to one worker at a time, even while the network is split.
- Let the holder keep it for as long as it works, and release it.
- Free it by itself when the holder crashes.
- Give the protected thing a way to refuse a worker that has lost its lock.

We're not building one lock shared across regions, or locks that many readers can hold together. A job queue is out too, and so is a transaction over several locks.

## The numbers that matter {#numbers}

Three numbers shape the design. They matter from step 9 on. One lock has to be safe first.

- **{{locks_held}}** at peak. A live holder must keep telling us it's alive, and this decides how often we hear that.
- **{{grant_rate}}** at peak. Each one must be saved before anyone may rely on it.
- **{{ordered_writes}}** is the most that one machine can save, one after another. These are small changes, and writing many to the disk together is already counted. Past this, we must split the work.

{{all-numbers}}

## Step 1: Let one worker in at a time {#one-server}

Ash and Birch both start the price job. Each reads the same old prices, and the second write wipes out the first.

> Think first: Ash and Birch both want to run the price job. What's the simplest way to let only one of them in?

Put one lock server between them, with a table. The table has a row for each lock that's held: its name and its holder. To take "prices", a worker asks the server to add the row, if there isn't one yet.

```sql
-- Ash asks for "prices"
INSERT INTO locks (name, holder) VALUES ('prices', 'Ash')
ON CONFLICT (name) DO NOTHING;
-- one row added: Ash has the lock. None added: someone else has it.
```

The server saves the row on disk before it answers. To release the lock, Ash asks the server to delete the row.

The check and the write must be one step. {{fig:two-asks}} shows what happens when they aren't.

{{figure: two-asks}}

If a worker first reads the row and then writes it, both can read "no row" before either writes. Both go in. When the server does the two together, one worker adds the row, and the other finds it there.

Letting in only one at a time is called **mutual exclusion**. A lock inside the job's own code can't do it, because Ash and Birch don't share a memory.

For now, a worker that's refused asks again every second. We'll follow this one lock through every failure first, and count how many there are later.

The first failure: Ash takes the lock and crashes, and nobody will ever delete its row.

## Step 2: Free the lock when its holder dies {#lease}

Ash takes "prices", and its machine loses power. The row stays, and Birch waits for ever.

> Think first: Ash crashes while it holds the lock. How does Birch ever get it?

The server could ask Ash whether it's alive. But silence can mean a crash or a slow network. So the lock itself has to run out.

| Option | Verdict |
|---|---|
| Wait until someone releases it by hand | Breaks: every crash blocks a job until a person wakes up |
| Free it at the first missed sign of life | Breaks: one lost message takes the lock from a healthy worker |
| Give the lock for an hour | Works at a cost: a crash blocks the job for up to an hour, and a longer job still loses its lock |
| Give it for a short time, and let the holder ask for more | Our pick |

A lock that ends by itself unless its holder renews it is a **lease**. Ours lasts {{lease_s}}. A holder renews every {{renew_s}} for as long as it works, and each renewal starts the {{lease_s}} again. So a long job keeps its lock, and one lost renewal does no harm.

The server times each lease on its own clock. If Ash goes silent, the server ends the lease and Birch can have the lock.

{{figure: lease-line}}

In {{fig:lease-line}}, Ash renews at second 10 and then dies. Its lock ends at second 25, and Birch can take it.

The length of the lease is a trade. After a crash, Birch waits up to {{lease_s}}. A shorter lease frees the lock sooner. But it sends more renewals, and a healthy holder loses its lock over a smaller hiccup.

A lease only catches a holder that goes silent. One that hangs, while something else in it keeps renewing, holds its lock for ever. Go deeper has a fix for that.

There's a gap left, though. The server ends the lease on its own clock. How does Ash know when to stop?

## Step 3: Stop before the lease ends {#stop-early}

Ash asks for the lock, and the server's reply takes 4 seconds to arrive. If Ash counts {{lease_s}} from the reply, it works on for 4 seconds after the server has given the lock to Birch.

> Think first: The reply that gives Ash its lease took 4 seconds to arrive. When should Ash stop working?

Ash can't know when the server started to count. But it does know when it sent the request, and the server can only have started later than that. So Ash counts from the send. Its count then ends before the server's does.

Ash also stops a little early, by {{margin_s}}. This is its **safety margin**. It leaves time to finish the write Ash is in, and it covers two clocks that run at slightly different speeds. So Ash stops {{stop_after_s}} after it sent its last answered request.

{{figure: slow-reply}}

{{fig:slow-reply}} has the times. Ash sends its request at second 0 and gets the reply at second 4. The server ends the lease no earlier than second 15.

- Counting from the reply, Ash would stop at second 19. That's too late.
- Counting from the send, less the margin, it stops at second 12.

Before then, Ash has two tries at a renewal, at seconds 5 and 10. Each one that gets an answer moves the stop point to {{stop_after_s}} after that renewal was sent. If none is answered, Ash stops, even if the server is fine.

Sending back the clock time when the lease ends wouldn't work. The clocks on two machines disagree, and if Ash's is behind, it stops too late.

The cost: a holder that can't reach the server gives up a lock it may still hold, and the last {{margin_s}} of each lease go unused.

All this works only while Ash is running. What if its whole machine pauses?

## Step 4: Refuse a late write {#fence}

This is the problem from the start. Ash pauses at second 4 and wakes at second 24. Its lease ended long ago, and Birch has the lock. Ash doesn't know that time has passed, and its next instruction is the write.

> Think first: Ash wakes from a long pause and sends its write. Who can stop that write, and what do they need to know?

Such pauses are real: a program may stop to clean up its memory.

| Option | Verdict |
|---|---|
| Ash checks its clock just before each write | Breaks: the pause can fall between the check and the write |
| Ash asks the lock server just before each write | Breaks: it has the same gap, and the write itself can be held up on the network |
| Make the lease longer than any pause | Breaks: a pause has no upper limit, and every crash would block the job for longer |
| Send a rising number, and let the store refuse a smaller one | Our pick |

Neither Ash nor the lock server can stop that write. The price store can, if it can tell an old holder from a new one.

So the lock server numbers its grants, with one counter that only goes up. A later grant always has a bigger number.

A worker sends its number with every write. The store keeps the highest number it has seen for this lock, and refuses a smaller one. That number is a **fencing token**.

{{figure: numbered-write}}

In {{fig:numbered-write}}, Ash's grant is number 33. Other locks take the numbers in between, and Birch's is 41. We keep the numbers small here. Gaps don't matter, only the order.

When Ash wakes and writes with 33, the store has already seen 41, so it refuses. Ash learns that it has lost the lock, and stops.

The store checks the number and writes the prices in one step, for the same reason as in step 1.

```sql
-- Ash's write, with number 33
BEGIN;
UPDATE lock_numbers SET highest = 33
WHERE lock = 'prices' AND highest <= 33;
-- no row changed: a newer holder has been here, so ROLLBACK and stop
UPDATE prices SET amount = 499 WHERE item = 'mug';
COMMIT;
```

There's one catch. The store only knows about Birch once it has seen Birch's number. So Birch's first act is to save its number in every store it will write to. That adds the store's row for this lock if there's none, and only ever raises the number. If the store has a higher one, Birch is too late, and stops. Only then does it read the prices.

The cost falls on whatever the lock protects. Each such store must keep a number per lock, and check it. Something that can't, such as an outside email service, isn't safe from a late call. Go deeper says what to do there.

So far, every message got through. What if a reply is lost?

## Step 5: Make a lost reply safe to retry {#safe-retry}

The server gives Ash the lock, but the reply is lost. Ash asks again, and is told the lock is held. It's held by Ash, and nobody works until the lease runs out.

> Think first: Ash's release got no reply, so Ash sends it again. What could go wrong, and what should the release say?

Letting the same worker back in looks like a fix. But two jobs on Ash's machine would then both get the lock, and neither would know. So each request has to say exactly which grant it means.

An acquire, the request that takes a lock, carries an id that Ash made up for it. The row keeps that id.

```json
{ "lock": "prices", "worker": "Ash", "request": "a7f3" }
```

If the same id comes again, the server returns the same grant with the same number. Ash still counts its time from the first send.

A renewal or a release carries the grant's number, and only touches a row with that number. {{fig:late-release}} shows why.

{{figure: late-release}}

1. Ash releases 33, and the reply is lost. So Ash sends the release again.
2. The network holds on to that second copy. Meanwhile, Birch takes the lock as 41.
3. The late copy arrives and says "release 33". The row says 41, so nothing happens.

A release that said only "prices" would have freed Birch's lock, and let Cedar, a third worker, in beside it. Adding the worker's name isn't enough either. If Ash itself had the lock again by then, its own old release would free it.

A request that's safe to send twice, because the second copy changes nothing, is **idempotent**. Our release now is. The other two come close: a very late copy can cost some waiting, but never lets two workers in.

- A late renewal starts the lease again, so a dead holder's lock is freed a little later.
- A late acquire, after its grant has ended, can win a new grant that nobody uses. That lock sits idle for one lease.

The other cost is one more field in the row.

But every fact about every lock is still on one machine.

## Step 6: Survive losing the lock server {#majority}

Suppose a second machine, a standby, keeps a copy of the table that's always a moment behind. The server gives Birch the lock with number 41, and dies.

The standby takes over. It never heard of Birch's grant, so it gives Cedar the lock, with the number 41 again. The price store can't tell the two apart.

> Think first: The lock server dies right after it gives Birch the lock. What must be true for the next server to know?

The grant must already be somewhere else before anyone relies on it.

| Option | Verdict |
|---|---|
| One standby, copied a moment later | Breaks: the last grants are lost, and a number is used twice |
| Restart the server, and read its disk | Works at a cost: if the disk survives, no grant is lost, but every holder must stop until the machine is back |
| One standby that must save every change too | Works at a cost: nothing is lost, but if either machine stops, no lock can be granted |
| Three copies, and two must save each change | Our pick |

So keep {{copies}} of the table, one in each zone. One of them, the leader, puts the changes in order and sends each to the others. A change counts only when {{quorum}} of the {{copies}} have saved it on disk, the leader included. Only then does the leader answer.

{{figure: lost-grant}}

In {{fig:lost-grant}}, Copy 1 dies right after it gives Birch the lock. Copy 2 had saved the grant before the answer went out. Lose any one copy, and at least one that's left has every grant ever answered.

Two of three is a majority. Enough copies to decide are called a **quorum**. Ours works because any two majorities share a copy, so what one of them saved, the next one can find.

The cost: every grant, renewal and release now waits for a disk in another zone, a thousandth of a second or two. We run three machines to survive the loss of one. If two are lost, the service stops rather than guess.

But finding the grant isn't enough. Which copy leads next? And what if the leader isn't dead, only cut off?

## Step 7: Stay safe when the network splits {#split}

The network splits. Copy 1, the leader, is on one side with Ash. Copies 2 and 3 are on the other, with Birch. Copy 1 is healthy, and still gets requests.

> Think first: The leader is cut off from the other two copies, but Ash can still reach it. Should it renew Ash's lease?

It mustn't. The other two may have chosen a new leader, which will never hear of that renewal. And if a cut-off copy could make itself leader, there would be two of them.

So leading takes a majority too. A copy that hears nothing from the leader asks the others for their votes. It needs {{quorum}} of the {{copies}}, its own included, to become leader. Three rules make this safe:

1. Each election has a higher number than the last, and a copy votes once in each.
2. A copy that has voted in a newer election refuses changes from an older leader.
3. A copy only votes for one whose list of changes is at least as complete as its own. So a new leader has every grant that was answered.

{{figure: split-network}}

In {{fig:split-network}}, Copy 1 gets Ash's renewal, and can't reach a second copy. It says that it's unavailable, and Ash stops at its stop point. On the other side, Copy 2 gets Copy 3's vote, and leads.

Copy 1 can't get a grant saved on Copy 3, because Copy 3 now follows Copy 2. So only one side can ever hand out "prices". Once the network heals, Copy 1 sees the newer election, and follows Copy 2.

Several machines agreeing on one order of changes this way is **consensus**. Raft is one well-known method. In an interview, name one and explain these rules. Don't build your own.

The cost is that the smaller side stops. Nobody can take or renew a lock through it. Even the larger side stops for about {{election_s}} while it elects. That's well inside a holder's {{stop_after_s}}, so a leader change alone stops nobody's work.

One thing is still open. Copy 2 knows that Ash holds "prices". Does it know when Ash's lease ends?

## Step 8: Keep every lease through a leader change {#new-leader}

Ash renews at second 10. The leader dies at second 11, and Copy 2 leads from second 13. The old leader was timing Ash's lease on its own clock, and that clock is gone.

> Think first: Copy 2 has just become leader. It knows Ash holds "prices", but not since when. When may it give the lock to Birch?

| Option | Verdict |
|---|---|
| Free every lock and start clean | Breaks: Ash is alive and still working, and Birch gets in beside it |
| Save the time each lease ends, as a clock time | Works at a cost: it's safe only while every machine's clock is close to right, so we'd have to watch them all |
| Give every held lock a fresh lease | Our pick |

Assume the best for every holder. A new leader treats each lock in the table as if it had just been renewed. It starts a full lease of {{lease_s}} on its own clock.

This wait is a **grace period**. Locks that are free can be given out at once.

It's safe for a simple reason. Any renewal the old leader answered was sent before the new leader was elected. So the holder's own count started earlier, and runs out first.

{{figure: leader-line}}

{{fig:leader-line}} is the same lock as in step 2, with the leader dying at second 11.

- If Ash is alive, it renews with Copy 2 before its stop point at second 22, and never notices.
- If Ash died after second 10, Birch would have had the lock at second 25. Now it's second 28, because Copy 2 started a full lease at second 13.

Whoever waits for a dead holder pays. The worst case is a leader that dies just before the lease would have ended. Then one lease has passed, an election follows, and another lease starts.

With one leader change, the lock is free after at most {{worst_wait}}. That's still about half a minute.

One lock is now safe through every failure we listed. But we hold a million.

## Step 9: Stop saving every renewal {#renewals}

Each of the million locks is renewed every {{renew_s}}. That's up to {{renew_rate}}, and each one must be on at least two disks before the leader answers. One leader can get {{ordered_writes}} saved, because it saves them in order.

{{figure: write-load@renewals}}

> Think first: Renewals come at up to {{renew_rate}}, and one leader can save {{ordered_writes}}. What would we lose if we didn't save them?

| Option | Verdict |
|---|---|
| Add more copies | Breaks: every copy saves every change, so more copies add work and no room |
| Share the locks over more leaders, each with its own copies | Works at a cost: saving everything takes {{all_machines}}, most of them for saves we may not need |
| A lease four times as long, renewed a quarter as often | Works at a cost: renewals alone still fill all the room there is, and a crash blocks a lock for a minute |
| Renew in memory, after a check with a majority | Our pick |

A new leader gives every held lock a fresh lease anyway, so it never needs to know when the last renewal was. So don't save renewals. The leader keeps the end of each lease in memory.

It still must not renew after it has been replaced. A leader that's cut off would renew Ash's lease, while the new leader gives the lock away. So first it asks the other copies "am I still your leader?", and it answers once a majority says yes, itself included.

{{figure: one-check}}

One check covers every renewal that arrived before it was sent, as {{fig:one-check}} shows. With a check every {{check_ms}}, that's about {{renewals_per_check}} each time. A check is a short message, and nothing goes to disk.

Step 8's argument still holds. The renewal was sent before the check, and any new leader is elected after it. So Ash's own count still runs out first.

Only grants, releases and leases that run out are saved now. The cost is a short wait: a renewal waits for the next check, a few hundredths of a second at most. And the grace period of step 8 is no longer a choice, because the ends of the leases aren't written anywhere.

Grants and their endings still have to be saved, and there are too many of those as well.

## Step 10: Split the locks over groups {#groups}

Every grant is saved, and every grant ends once, by a release or by running out. So {{grant_rate}} means {{saved_rate}}. One leader can get only {{ordered_writes}} saved.

{{figure: write-load@ends}}

> Think first: Grants and their endings come to {{saved_rate}}, twice what one leader can save. How do we split the work without ever having two answers for one lock?

Two different locks never need one order. Nobody asks whether "prices" was taken before "invoices". So split the locks by name into parts, called **shards**. Give each shard its own group of {{copies}}, with its own leader.

A hash, a function that turns a name into a number, picks the group. Everyone who wants "prices" gets the same number, so they all ask the same group. If each request went to the least busy group instead, Ash and Birch could each get "prices" from a different one.

We plan for {{group_plan}} in a group, well below its limit, to leave room for a busy moment. So we need {{groups}}, and each saves about {{group_rate}}.

{{figure: write-load@split}}

Each copy gets its own machine, so that's {{machines}}. Every zone holds one copy of each group, and the leaders are spread over the zones. On shared machines, each disk would still have to save every change, and the split would gain nothing.

Could one leader pack many grants into one disk write? It already does, and that's in its {{ordered_writes}}. Each grant must still be checked, numbered, sent and answered on its own.

Every leader also hears a share of the renewals, {{group_renewals}}. They cost only messages and memory, far less than a save.

Workers know the three addresses of each group. Any copy says which one leads, and a worker that gets no answer tries the next copy. Each group has its own counter, which is fine, because a store only compares numbers for the same lock.

The cost is more than machines. A group that loses two copies stops its quarter of the locks.

A worker that needs two locks may also have to ask two groups. If Ash holds one and Birch the other, each can wait for ever for the lock the other has, a deadlock. So all workers must take locks in the same order, such as by name.

And one very popular lock still lives in one group. Its waiters are the last thing to fix: Birch still asks every second whether "prices" is free.

## Step 11: Hand the lock to the next in line {#waiting}

A finished holder should hand over at once. But Birch asks once a second, so the lock can sit free for up to a second. And whoever asks first gets it, however long Birch has waited.

> Think first: 1,000 workers are waiting for "prices", and Ash releases it. Who should hear about it?

| Option | Verdict |
|---|---|
| Ask more often | Works at a cost: the gap is shorter, paid for with more requests that are refused |
| Tell every waiter when the lock is free | Works at a cost: there's no gap, but all of them ask at once, and all but one are refused |
| Keep a line, and tell the first | Our pick |

The leader keeps a line of waiting workers for each lock, in memory. Each waiter keeps a connection open, so the leader can reach it at any time. When "prices" is free, the leader tells only the first in line.

{{figure: next-in-line}}

{{fig:next-in-line}} has both ways. Tell all 1,000 waiters, and 1,000 acquires arrive together for one winner. That rush is a **thundering herd**. Tell only Birch, and one acquire arrives.

The leader doesn't grant Birch the lock straight away. Birch may be gone, and the lock would sit idle for a lease. If it's there, it has no fresh send to count from. So Birch sends a normal acquire, and step 3 works as before.

Anyone else who asks goes to the back of the line. If Birch doesn't ask within {{turn_s}}, the leader tells the next.

The cost is memory for the line, and an open connection for each waiter. The line isn't saved. So after a leader change, the waiters ask again and may stand in a new order. A waiter that has gone silent delays the next one by {{turn_s}}.

## The final design {#final}

The whole system, with the group that holds "prices" drawn in full:

{{figure: map}}

Three flows run through it. The first is a normal day.

{{figure: flow-write}}

The second is a crash.

{{figure: flow-crash}}

The third is a group that loses its leader.

{{figure: flow-leader}}

If a whole zone goes dark, the same flow runs in several groups at once. Each group loses one copy, and those led from that zone elect a new leader.

{{figure: stores}}

{{fig:stores}} shows what survives a restart. What's only in memory is safe to lose: a new leader starts fresh leases and a new line.

## In the interview {#interview}

Spend your time on correctness: the late write, the lost server and the split network. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: wait or let someone in, what the lock protects, how fast a dead holder's lock is freed |
| 7 | Steps 1 and 2: one server, and a lock that runs out |
| 12 | Steps 3 to 5: when the holder stops, the late write, retries |
| 12 | Steps 6 to 8: three copies, a split network, a new leader |
| 9 | Steps 9 to 11: renewals, groups, the waiting line |

Bring up the late write before you're asked.

Expect a push on one of these. Each is answered in a step or under Go deeper.

- The old holder writes after the new grant, but before the store has seen the new number. Is that safe?
- What if the thing you protect can't check a number?
- The job is stuck, but it keeps renewing. Who notices?
- Whose clock decides, and what if it's wrong?
- A group was down for a minute and comes back. What happens next?
- How do you add a group without two groups owning one lock?
- Why not one entry in a cache, a fast store in memory, with a time limit?

What each level should show:

{{levels}}

## Recap {#recap}

Each thing that broke, and its fix:

1. Two asks at once: the check and the write are one step.
2. A dead holder: the lock runs out unless it's renewed.
3. A slow reply: count from the send, and stop early.
4. A paused holder: a rising number, checked by the store.
5. A lost reply: each request names its grant.
6. A dead server, then a split network: a majority saves each change, and a majority picks the leader.
7. A new leader: a full fresh lease for every held lock.
8. A million holders: renewals stay in memory, and locks are split by name.
9. A crowd of waiters: tell only the first in line.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### Before the store sees the new number {#read-then-write}

Birch has the lock as 41, but hasn't told the price store yet. Ash wakes and writes with 33. The store has seen nothing higher, so it accepts the write. Is that safe?

It is, because of the order in step 4. Birch saves 41 first and reads the prices after.

{{figure: number-first}}

{{fig:number-first}} shows both orders. If Birch reads first, Ash's write lands after that read, and Birch then writes over it without having seen it.

If Birch saves 41 first, Ash's write lands either before that or after it. Before, and Birch reads it like any other price. After, and the store refuses it.

So Ash's write counts as if Ash had finished just before Birch began. A job with several writes should send them in one transaction. Otherwise the first can land and the second be refused, which leaves half of its work done.

The number must also outlive the store's own machine. If the store has a standby that's a moment behind, the standby may never have heard of 41, and would accept 33. That's step 6 again, with the same fix: the store saves the number on a second copy before it answers.

### When the protected thing can't check a number {#no-check}

Put a small service in front that can. Every call to the protected thing goes through it, and it checks the number. This only works if there's no other way in.

But once a call has left for an outside email service, nothing can call it back. Ash may send its email just before Birch's number arrives.

So give each piece of work an id, such as "price email for Monday", and send it along. If the outside service drops repeats of an id, two workers do no harm.

If a double run costs only time, such as building a report twice, the lock needs no number.

### A holder that hangs but keeps renewing {#stuck-holder}

Renewals are often sent by a small helper beside the job. If the job hangs, the helper goes on renewing, and "prices" is held for ever. The lease can't see it, and the store has nothing to refuse.

- **Renew only on progress.** The job marks each item it finishes. The helper stops renewing when there's been no mark for a while.
- **Set a longest hold.** Each lock has a limit, such as an hour, and a job that needs longer asks for it at the start. A job that loops, and still marks progress, is caught here.
- **Let an operator end a grant.** The leader saves the end of the lease, as if it had run out, and the next worker gets a higher number.

In all three cases the stuck job may wake up later and write with its old number. Once the next holder has saved its own number, the store refuses that write.

### What the clocks must get right {#clocks}

A machine has two clocks. One shows the date, and it can jump when it's corrected. The other only counts up from when the machine started. Workers and leaders use the second one, because they only measure how much time has passed.

Two such clocks drift apart, normally by well under a thousandth. That's under a fiftieth of a second in {{lease_s}}, far less than the margin of {{margin_s}}.

- **A frozen machine.** On some virtual machines the counting clock stops too. When Ash wakes, its clock says that no time has passed, and it goes on working. Only the store's check catches this.
- **A renewal that arrives as the lease runs out.** The leader takes one thing at a time for each lock. Once it has begun to save the end of the lease, it refuses the renewal, and Ash stops.

### When many leases end at once {#ends-together}

A group loses two copies, and is down for a minute. Every one of its holders reaches its stop point and stops. Then the group comes back, and the new leader gives each held lock a fresh lease.

Some holders renew with their old number and carry on, since nobody else can have had the lock. The others have given up. Their leases all end at the same moment, up to {{group_locks}} of them.

Each end must be saved. Beside the usual work, that would take the leader about {{ends_s}}, while the waiters all come back too.

- **Save many ends as one change.** A grant can't be packed like this, because each needs its own number and answer. These ends are all known at once, and nobody waits for an answer to each. So one change can name thousands of locks.
- **Spread out the retries.** A waiter that gets no answer waits a random time before it asks again, and longer after each failure.

What users see is a long pause. For that minute, a quarter of the locks can't be taken or renewed, and their jobs stop. An abandoned lock then waits {{lease_s}} more, plus at most {{ends_s}} for the saves. That's past our half minute, which holds only while two copies are up. But no lock is given twice.

### Keeping the list of changes short {#snapshots}

Each copy keeps the changes in order on its disk, and the list only grows. So from time to time a copy saves the whole table as it stands, a **snapshot**, and drops the changes before it. A restarted copy loads its snapshot, and reads the changes that follow.

A new copy, for a machine that's gone for good, gets a snapshot from the leader and the changes since. It counts toward the two of three only once it has caught up.

A group restored from yesterday's backup has forgotten a day of grants, and its counter has gone back. The stores have seen higher numbers, so they would refuse every new holder.

So move the counter far past any number the group could have given out. Then wait a full lease before granting anything, because holders it has forgotten may still be working.

### Adding a group {#move-locks}

Say we divide the hash by the number of groups, and the remainder picks the group. Then a fifth group moves most of the locks. So hash each name into one of 1,024 slots, and keep a small map from slots to groups. Adding a group then moves a few slots, and the rest stay.

Two groups must never both think they own "prices". So the old group is the first to act.

{{figure: move-locks}}

1. The old group saves a change that says these slots are no longer its own. From then on it refuses them, and says who has them.
2. It sends the new group the rows, and the last number it gave out.
3. The new group saves them. It lifts its own counter past that number, and starts a fresh lease for each held lock.
4. The map is updated. A worker with an old map asks the old group, and is sent on.

Between the first step and the third, nobody can renew these locks. Holders try again, as they do after a lost message. So move a few slots at a time, and finish within a few seconds, before anyone reaches a stop point.

### Other ways {#other-ways}

**A service that already does this.** ZooKeeper, etcd and Consul all keep a small table on a majority of copies, with locks that run out. In real life you'd run one of those.

**A row in the database you already have.** Add a time limit and a number to step 1's table, and let the database's own clock decide. For a few thousand locks, this is often the right answer. Check how its standby is copied, as in step 6.

**An entry in a cache with a time limit,** such as Redis. It's fast and simple. But its standby is copied a moment later. When the standby takes over, one lock can go to two workers. Use it when a lock only saves work.

**The same entry on five separate caches,** where three must agree. It has no leader and no shared list of changes. If one cache restarts and has forgotten its entry, or a clock jumps, two workers can each get three. It also gives out no rising number for the store to check.

**Five copies in place of three.** The group survives the loss of two, at the cost of more machines.

**One renewal for many locks.** A worker can open a **session** with a group: one lease, which all of its locks there hang on. It sends far fewer renewals. But a worker that misses its stop point loses all its locks at once.

**A page that shows who holds a lock.** It can read any copy, and may be a moment out of date. Only a grant gives permission to work.

**Shared locks.** Many readers may hold one together, or one writer alone. The row lists its holders, each with its own lease.

**One lock across regions.** Every save would cross regions, which is slow. Give each lock a home region instead.
