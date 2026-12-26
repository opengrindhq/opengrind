## The question {#question}

Marlow Dental runs its clinics on one machine, Frontdesk. It holds the bookings and years of X-rays. On Tuesday 12 May, at 14:00, an attacker locks every file on it and asks for money.

Nora, who looks after Frontdesk, opens our backup service and picks Monday night. Design the service so that this click works.

{{figure: question}}

Here's a small problem to keep in mind. A tiny disk holds four pieces, A to D, and is first copied on a Friday. {{fig:nights}} shows what each night changed.

{{figure: nights@changes}}

What do we keep each night, so that Monday comes back quickly and Friday can still be thrown away? Step 4 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What do we back up? | Folders of files, databases and whole virtual machines. The customer picks which. |
| How often, and how far back? | Once a night, inside a window of {{night_h}}. Any night of the past {{keep_days}} can be restored. |
| So a customer can lose up to a day of work? | Yes. That's the promise for now. |
| How big is one machine? | A big one holds {{machine_bytes}}, behind a line of {{line_rate}}. About {{change_share}} of it changes in a day. |
| How soon must a lost machine be working again? | Within {{back_h}}, if the customer marked it as vital. |
| How many customers? | {{customers}}, with {{machines}} between them. |
| May two customers share one stored copy of the same file? | Only if neither can ever get, or learn of, the other's data. You decide. |

A virtual machine is a whole computer run as software on a bigger one, its host. Frontdesk is one of these.

So we copy every night, off the customer's site, and restore any kept night, whole or one file at a time. One customer's data never reaches another. We say truthfully which nights are complete and which are known to work. And a thief who has a customer's password still can't destroy them.

We're not building a second copy in another region of ours, file sync between devices, or archives kept for years.

## The numbers that matter {#numbers}

Sending all of Frontdesk takes {{full_send_h}}, more than twice the night. So a night can send only what changed.

What changes in a day is small, about {{changed_bytes}}. So keeping {{keep_days}} can cost about as much as two full copies.

Marlow must be working again within {{back_h}}. That's too short to download the machine, so it has to start before its data has arrived.

And we protect {{machines}}. That's too many to start each one every night as a test, so the tests take turns.

{{all-numbers}}

## Step 1: Copy everything every night {#full-copy}

If Frontdesk is lost today, Marlow needs all of it as it was last night. And the copy has to be somewhere that isn't Marlow. Start with the simplest thing that does that.

> Think first: Frontdesk may be lost any day. What's the simplest thing we can do each night so that Nora can get it back?

Put an agent on Frontdesk: a small program of ours that runs there. At 22:00 it reads every disk Marlow picked at setup, and sends it to a backup server. That's ours, in another city.

The server saves the copy in object storage: a store for files, each under a name, such as S3. The name says whose it is, and which night: Marlow, Frontdesk, Monday 11 May.

Each night is now a **restore point**, a moment in the past that we can bring a machine back to. To restore Monday, read Monday's folder and nothing else. After {{keep_days}}, delete the folder.

Two easier ideas fail on a bad day. A second disk in the same machine burns in the same fire. A live copy of the database repeats every change, the attacker's included, and holds no older night.

Nothing we build later will be this easy to restore, so keep it in mind.

The cost is that every night sends and stores the whole machine again, changed or not. And there's a nearer problem: the bookings database is still taking payments while we copy it.

## Step 2: Copy a machine that never stops {#one-moment}

The agent reads the page of appointments at 22:10, and the page of payments at 23:40. Ravi, a patient, books and pays at 23:00. So our copy has his payment, but no appointment.

> Think first: Ravi books and pays while we're halfway through copying the database. What's wrong with our copy, and how do we get a good one without closing Marlow?

{{figure: frozen@torn}}

That copy matches no moment that ever existed. Reading the changed parts again at the end won't fix it. More changes land while we read those.

| Option | Verdict |
|---|---|
| Stop the database while we copy | Works at a cost: Marlow is closed for as long as the copy takes, every night |
| Have the database export all its rows | Works at a cost: a big export and its reload each take hours, and it covers nothing else on the machine |
| Freeze a view of the disks, then copy the view | Our pick |

The agent asks the system for a **snapshot**: a view of the disks as they were at one moment, made in about a second. New writes go on as usual. Before a block, a small stretch of disk, is overwritten, the old one is kept aside for the view. The agent copies the view, then lets it go.

{{figure: frozen@snapshot}}

All the disks we back up are frozen at the same moment. That matters because a database keeps a log, a running record of its changes, often on another disk. With both from one moment, the database starts from our copy as it would after a power cut.

Folders are copied from a frozen disk in the same way. A virtual machine is frozen by its host.

The cost is an extra write the first time each block changes, and spare disk for the old blocks. If that space runs out, the view is lost, and the backup fails and says so.

Now the copy is right. But is there time to make it every night?

## Step 3: Send only what changed {#changed-only}

Sending all of Frontdesk takes {{full_send_h}}. The night has {{night_h}}.

> Think first: Sending all of Frontdesk takes {{full_send_h}}, and the night has {{night_h}}. What do we send instead?

Compressing won't save us, since X-ray images are compressed already. Copying only at weekends breaks the promise, since a loss on Friday would cost a week. A faster line works, but Marlow pays for it to send the same bytes every night.

Cut each disk into chunks, pieces of {{chunk_bytes}} each. In a day, only about {{changed_bytes}} of them change. An **incremental backup** saves only what changed since the last one. Sending that takes {{changed_send_min}}.

{{figure: send-time}}

How does the agent know which chunks changed? The host can keep a change tracker: a map with a mark for each chunk that was written. Each snapshot starts a fresh map.

The old map is thrown away only when a night that used it has finished. So the marks always reach back to the last finished night, and a night that dies halfway loses none. If the tracker has lost its map, the agent sends everything.

{{figure: nights@chain}}

On our small disk, Friday saves four chunks, and each later night saves one. To restore Monday, lay down Friday's copy, then each night's changes over it, in order.

The very first night is still a full copy, and it can't fit. It holds one snapshot until it's done, about {{first_nights}} in all. Until then Frontdesk needs spare disk, and nothing can be restored.

The other cost is that a night can't be read alone any more. Rebuilding Monday reads seven chunks to get four, and lays down B2 only to cover it with B3. Four nights are easy to replay. Ninety aren't, and Friday is the night all the others stand on.

## Step 4: Make every night stand alone {#full-list}

In August, that Friday is past its {{keep_days}}, and should go. But every later night is a change laid over it. Delete it, and none of them can be restored. Keep it, and the chain grows every night, forever.

> Think first: Ninety nights lean on one full copy that's about to expire. How can each night be restored alone, without sending it all again?

| Option | Verdict |
|---|---|
| Start a new chain with a full copy each week | Works at a cost: the copy that doesn't fit in a night is back every week, and a dozen or so are stored |
| Fold the oldest night into the full copy, every night | Works at a cost: it keeps rewriting the one copy all the others stand on, and the newest night still has the longest replay |
| Save a full list each night, over shared chunks | Our pick |

Save each chunk once, and save a full list each night. The list is a **manifest**: for every place on the disk, it says which chunk belongs there.

The agent still sends only the changes. The backup server copies the last finished night's manifest, swaps in tonight's new chunks, and saves the result as tonight's.

{{figure: nights@lists}}

This answers the problem from the start. Monday's manifest says A1, B3, C2, D1. Fetch those four, in any order, and Monday is back. No night leans on another.

{{figure: kept-and-read}}

{{fig:kept-and-read}} counts all three ways. The lists keep as little as the chain, and read as little as a full copy. And when Friday's list goes, only B1 can go with it, since every other chunk is still on a later list.

For Frontdesk, the full {{keep_days}} take {{kept_bytes}}. As full copies, they would take {{kept_full_bytes}}. We never need a second full copy.

A manifest for Frontdesk is {{manifest_bytes}} a night, small beside the night's changes. The bigger cost is that A1 is now on every list. If that one chunk goes bad, it's bad for every night, so it needs more care. Go deeper says how.

So far, we trust the change tracker to say what's new. It can forget.

## Step 5: Skip bytes we already hold {#same-bytes}

Marlow moves Frontdesk to a new host on Monday. Hardly a byte on its disks changes. But the change tracker on the new host starts from nothing. Every chunk counts as new, so tonight is {{full_send_h}} again.

> Think first: The change tracker forgot everything, so all of Frontdesk looks new. How do we avoid sending bytes we already hold?

Sizes and dates won't tell us: a database changes inside a file that keeps its size. And if the agent sends everything and the server drops the repeats, all of it still crosses Marlow's line.

> Know first: a **hash** is a short fingerprint worked out from all the bytes of something. Change one byte, and it changes. With a strong one, such as SHA-256, two different chunks sharing a hash is far less likely than a disk error.

So name each chunk by its hash. Before sending anything, the agent asks which of its names the server lacks. The server looks in the chunk index, a table from a chunk's name to where it's stored. Only the missing chunks are sent.

Storing the same bytes once, however often they turn up, is **deduplication**.

{{figure: ask-first}}

Now a lost map costs a reread, not a full send. The agent reads all of Frontdesk from its own disk in {{reread_h}}, and sends {{names_total}} of names. Almost no chunk follows.

The same check skips a chunk that was sent just before the line dropped. It also skips a file that ten of Marlow's machines share, in folder backups or on disks cloned from one image.

The server also works out each name again from the bytes that arrive. A chunk damaged on the way doesn't match its name, so it's refused and sent again.

The cost is a read and a hash for each marked chunk, and a row in the index for every chunk we store.

Brightwater, a law firm, runs the same system files as Marlow. Should they share chunks too?

## Step 6: Keep each company's data apart {#own-key}

A restore for Marlow must never return Brightwater's data. If all customers share one pool of chunks, one wrong row in the index is enough to do it.

> Think first: Marlow and Brightwater hold thousands of identical system files. Should we store those once for both?

| Option | Verdict |
|---|---|
| One pool for everyone, with a check on who may read | Breaks: one missed check returns another company's bytes, and "we already have that chunk" tells Marlow that someone else holds the same file |
| A separate system for each customer | Works at a cost: every customer pays for machines that sit idle all day |
| Shared machines, with an index, a folder and a key for each customer | Our pick |

So chunks are shared inside one customer, never between two. Each customer has their own part of the index, their own folder in storage, and their own key. The server encrypts each chunk with that key before it's stored. A key service, a small system that only holds keys, looks after them.

Who is asking? A backup takes the customer from the agent's certificate, an identity we gave it at setup. A restore takes it from the account Nora signed in to. Neither takes it from what the request says.

A restore then gets a pass: a permission for one customer's folder and key, which ends with the restore.

{{figure: wrong-key}}

Now suppose a bug in the index still hands Marlow's restore one of Brightwater's chunks. We use **authenticated encryption**, which refuses to open data with the wrong key, or with a changed byte. The restore stops with an error, and shows Marlow nothing of Brightwater's.

That covers a wrong chunk, not a wrong pass. So passes are made in one small piece of code, from the signed-in account alone, and that piece is tested hardest.

By not sharing, we store more. We assume about {{common_share}} of all we protect, a small price. The bigger cost is the key: whoever loses it loses every backup under it. So the key service keeps copies of its own.

Chunks now land safely. When may we call a night done?

## Step 7: Show a night only when it's whole {#seal}

Frontdesk restarts at 22:06, with half of the night's chunks sent. If tonight already shows in Nora's list, she could pick a backup that's half there.

> Think first: Frontdesk restarts with half of tonight's chunks sent. What should Nora see, and what should the agent do next?

She should see last night, and nothing of tonight yet. Showing tonight with a percentage doesn't help: on the worst day, it looks like something she can restore.

So we save the chunks first, and the manifest last. Each night's run also gets a row in a catalog, our database of nights, and the row starts as "running".

1. The agent sends tonight's missing chunks, and the server stores them.
2. The server builds tonight's manifest from the last complete one.
3. It checks that each of tonight's new entries is stored.
4. One write changes the row to "complete".

Before that write, no restore can pick the night. After it, the night never changes. One write that makes a whole piece of work count, or none of it, is an **atomic commit**.

The check covers only the new entries, tens of thousands for Frontdesk. The millions carried over are on the last complete night, and we never delete a chunk that night still names.

{{figure: half-night}}

After the restart, the old view is gone. The agent freezes a new one and starts a new run. It reads every mark since the last complete night, those from the dead run included, because marks are dropped only when a row turns complete. Chunks the dead run sent are already in the index, so they're skipped.

If the restart cost the tracker its marks, the agent rereads the disks and compares names, as in step 5.

Only a machine's newest run may finish, so an old agent that wakes up late is refused. And if the agent couldn't read a file, the night says so, and names it.

The cost is litter. A run that dies leaves chunks that no manifest names. Expired nights leave some too.

## Step 8: Free the chunks no night needs {#expire}

In August, that Friday passes its {{keep_days}}, and its manifest goes. B1 is on no list now, so it can go too.

But that same night, someone puts the old file back. The agent asks for B1, hears "we have it", and doesn't send it. Then our cleanup deletes B1.

> Think first: Friday's manifest has expired. How do we know which of its chunks can go, while tonight's backup is running?

{{figure: nights@expired}}

We can't free everything Friday stored: Monday still needs A1 and D1.

| Option | Verdict |
|---|---|
| Count the manifests that name each chunk, and free it at zero | Works at a cost: each night changes millions of counts, and one count that ends up too low deletes data a night still needs |
| Read the live manifests, mark what they name, and free the rest after a wait | Our pick |

A sweeper, a job that runs once a week for each customer, starts in the catalog. It deletes the manifest of every night past its {{keep_days}}.

Then it reads all the manifests that customer has left, and marks every chunk they name. What has no mark isn't needed. This is **garbage collection**, and it stays small because no chunk belongs to two customers.

Then comes the wait. A backup still running has no manifest yet, so its chunks look unneeded. So the answer "we have it" now leaves a trace: today's date on the chunk's row. A chunk that has just been stored gets a date too.

{{figure: freed-too-soon}}

The sweeper frees a chunk only when both are true:

- no manifest names it;
- its date is more than {{claim_days}} older than the start of this sweep.

The date is checked in the same write that takes the row out. So if an answer gets there first, the delete fails.

A run that isn't complete within {{run_limit_days}} is refused. So no run can outlive its dates, however long the sweep takes.

One night never expires by age: a machine's newest complete one. If its agent went quiet months ago, that may be the only copy left.

The cost is space and reading. What a dead run leaves stays for {{claim_days}} or more. For Frontdesk alone, each sweep reads {{sweep_read_bytes}} of manifests.

So one job of ours may delete backups. Who else can?

## Step 9: Keep the backups from a thief {#lock}

Before locking Frontdesk's files, the attacker found Nora's password. Backups are why victims don't pay. So he signs in to our service as Nora, and presses delete on every night.

> Think first: The attacker has Nora's password and presses delete on every backup. What stops him?

A rule that only administrators delete won't: Nora is one, and he is signed in as her.

| Option | Verdict |
|---|---|
| Ask for a code from her phone before a delete | Works at a cost: worth having, but a bug, or someone on our own staff, can still delete |
| Keep deleted backups in a bin for a week | Works at a cost: it saves the day only if someone notices within the week |
| Locks with an end date, held by the storage | Our pick |

Take the right to delete away from everyone, for a time. The storage puts a lock with an end date on every manifest and every chunk. Until that date it refuses to change or delete them, whoever asks: Nora, the agent, or our own sweeper. That makes each night an **immutable backup**, one that nobody can change until a set date.

{{figure: stolen-login}}

Each night's manifest is locked for {{keep_days}}, and so is every chunk it names. Monday still uses chunks from Friday, whose locks end too soon. So the server moves those locks later, before it marks Monday complete.

The storage's own clock decides when a lock ends. An end date can move later, never earlier.

Four side doors need closing too:

- Destroying Marlow's key would ruin every night at once. So the key service refuses to, while any lock under that key is running.
- A shorter keeping time applies only to nights still to come.
- He could stop the backups, or leave a disk out. So a setting that would back up less rings Nora's phone, and waits a week before it counts.
- The password would let him read the backups. So a restore also asks for a code from Nora's phone.

The first cost is work. Moving every chunk's lock every night is too much. So we set each one a month too long, at {{lock_days}}, and the sweeper moves it about once a month.

One lock a chunk would still mean about {{moves_monthly}} to move each night. So we store {{pack_chunks}} to a file, called a pack, with one lock on the pack.

The second cost is space. The sweeper can take a dead chunk's row, but the bytes stay until their lock ends. So a chunk that has since changed, or one that a dead run left, can stay for {{lock_days}}.

For Frontdesk, that turns {{kept_bytes}} into as much as {{kept_locked_bytes}}. Packs add to that, since a dead chunk waits until its whole pack can go. And mistakes are locked in too: back up the wrong disk, and you pay for it until the lock ends.

It's Tuesday, 14:00. Monday night is complete, and still there. Now Nora needs it back.

## Step 10: Open before the data has arrived {#mount}

All of Frontdesk takes {{full_send_h}} to come back down Marlow's line. Nora was promised {{back_h}}. And the machine it would land on is still locked.

> Think first: Marlow must be working within {{back_h}}, and the data takes {{full_send_h}} to arrive. How can both be true?

One download already fills Marlow's line, so fetching chunks side by side won't help. A copy of every machine, ready to start, costs a second full disk that sits idle nearly every day.

| Option | Verdict |
|---|---|
| Download the whole machine, then start it | Works at a cost: fine for a small machine, too slow for this one |
| Post Marlow a disk with Monday on it | Works at a cost: good for a very big machine on a slow line, and still a day or more |
| Start it in our cloud, and fetch each chunk when it's read | Our pick |

Start Frontdesk in our cloud, on a disk that isn't there yet. A restore server shows a new machine a disk of the right size. The data comes when the machine asks for it, as {{fig:one-read}} shows.

{{figure: one-read}}

What the machine writes goes to a new disk beside it, so Monday's backup never changes. The rest of Monday is copied in behind.

A machine needs little of its disk to start work. We assume {{first_share}} for Frontdesk. Even fetched one chunk after another, that takes {{first_open_min}}. It leaves nearly three hours to change the stolen passwords and connect the clinics over a private link.

{{figure: back-open}}

The time a customer can wait is their **recovery time objective**, or RTO. Ours is {{back_h}} for a vital machine.

One lost file works the same way. Open the night as a disk, and copy the file out.

The cost is a slow first read of anything, and spare machines kept ready for bad days. Moving back to Marlow later takes a copy down the line, then a short stop to send the last changes.

It worked on Tuesday. How could Nora have known, on Monday, that it would?

## Step 11: Prove that a backup starts {#test-restore}

In March, someone at Marlow moved the database's log to a new disk. Nobody added that disk to the ones we back up. That night was complete, and every chunk matched its name. The database would not have started from it.

> Think first: Every chunk of the March backup is stored and matches its name. What could still stop it from being restored?

{{figure: missing-disk@complete}}

Matching names prove that we kept what we were sent, not that we were sent all the machine needs. Adding every new disk by ourselves is worth doing. But it closes this gap, not the next one nobody thought of.

So restore the night before anyone needs it. A tester opens it the way step 10 does, on a machine in a **sandbox**: a sealed place for tests, cut off from the internet and from Marlow. There, Frontdesk can't send patients a second reminder.

The tester waits for the system to start, and starts the database. Then it asks one thing we already know: when was the newest booking made? Each night, just before it freezes the disks, the agent asks the live database the same thing, and we keep the answer. If the restored one answers with an older time, or not at all, the test fails.

{{figure: missing-disk@tested}}

In March, the test fails the same night, and Nora hears why. She adds the disk, and the next night passes.

A test of an average machine takes about {{test_min}}. That machine is far smaller than Frontdesk, and the tester fetches many chunks at once inside our cloud. Testing all {{machines}} every night would keep {{nightly_sandboxes}} busy around the clock.

Once a week takes {{weekly_sandboxes}}, plus spares. We also test on any night a machine's disks or system change, which is how March was caught.

A passed test speaks for that night, not for the six after it. It shows that the machine starts and answers, not that every file is good.

A backup that fails its test tells us. What about a backup that never ran?

## Step 12: Tell Nora what we know, and when we don't {#silence}

In April, a system update stops the agent on Frontdesk. There's no backup, and no error either. The program that would report the error is the one that's dead.

> Think first: The agent on Frontdesk has died, so it sends no backup and no error. How does Nora find out?

A green tick that stays until something goes wrong would stay green here. So don't wait to hear about failures. Expect successes.

Our side knows the plan: Frontdesk should have a complete night by 06:00. Each morning a small job of ours, the checker, looks through the catalog for machines that don't, and calls them late.

{{figure: quiet-agent}}

An alarm that rings when an expected sign doesn't come is a **dead man's switch**. It rings Nora's phone, not a mailbox that lives on Frontdesk. A machine that's still making its first copy isn't late. It shows how far it has got, and the day it should be done.

For each machine, Nora sees two dates, and each says only what we know.

{{figure: two-dates}}

The last complete night was all sent and stored. The last tested night was started, and it worked. We never show just "OK".

The cost is false alarms. A laptop left at home rings too, so each machine needs its own idea of late. And the checker can die as quietly as an agent. So we use a second system, outside ours. It expects a sign from the checker every morning.

## The final design {#final}

{{figure: map}}

First, one normal night.

{{figure: flow-night}}

Then, Tuesday's restore.

{{figure: flow-restore}}

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Judge every choice by the restore, and don't leave it for last. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what is copied, how often, how far back, how soon it must work again |
| 12 | Steps 1 to 4: a full copy, one moment, only changes, a full list each night |
| 10 | Steps 5 to 7: names, one customer's data, when a night counts |
| 10 | Steps 8 and 9: freeing chunks, and stopping a thief |
| 8 | Steps 10 to 12: starting early, testing, and hearing nothing |

Expect a push on one of these. Each is answered under Go deeper.

- What if the change tracker misses a write?
- What if an answer and a delete meet on one chunk?
- How big does the chunk index get?
- What happens when everyone starts at ten?
- How would you lose minutes of work, not a day?

What each level should show:

{{levels}}

## Recap {#recap}

We started with a full copy each night, the easiest kind to restore. Each step had to keep it that easy.

1. A machine in use: freeze a view, then copy it.
2. A night too short: send only what changed.
3. Nights that lean on each other: a full list each night, over shared chunks.
4. A tracker that forgets: ask by name before sending.
5. Many customers: a folder and a key for each.
6. A run that dies: one write makes a night count.
7. Expired nights: free what no list names, after a wait.
8. A thief: locks that nobody can shorten.
9. A slow line: start the machine before its data arrives.
10. A copy that won't start: restore it every week, in a sandbox.
11. An agent that dies: ring when no good news comes.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### Chunk size, and how big it all gets {#where-to-cut}

Smaller chunks send less when a database changes one small page. But every chunk needs a row in the index and a line in each manifest. Cut them ten times smaller, and there are ten times as many of both.

With {{chunk_bytes}} chunks, the nights we keep name {{total_bytes}} for all customers. That's {{total_rows}} in the index.

The locks can take the bytes to {{total_locked_bytes}}. Packs that are part dead, and the storage's own spare pieces, come on top.

No single machine should hold {{index_bytes}} of index. But no chunk is shared between customers, so the index splits by customer, and the catalog with it. An average part is {{customer_index}}, small enough for one machine's memory. A very large customer's part is split again by chunk name.

Fixed cuts suit disks and databases, which overwrite in place. Files are different. Add one word at the front, and everything after it moves.

{{figure: insert-shift}}

With **content-defined chunking**, a file is cut where its own bytes say to. An insert then changes only the piece it lands in. We use it for folder backups.

### When the change tracker is wrong {#tracker-wrong}

A tracker that loses its map is safe, because the agent knows and rereads the disks. A tracker that misses a write is worse. The night is complete, every check passes, and one chunk is old.

So once a month the agent rereads every chunk and compares names with the last manifest. For Frontdesk that takes {{reread_h}} of disk reading. A chunk that differs without a mark is a fault in the tracker. We send it, stop trusting that tracker, and tell Nora which nights may hold the old one.

### The answer and the delete, step by step {#sweep-race}

An agent asks about B1 at the moment the sweeper frees it. The index settles it, because both change the same row.

{{figure: answer-or-delete}}

If the answer comes first, the row has a new date and the delete is refused. If the delete comes first, the row is gone, and the agent hears "missing".

The bytes go later than the row, once their pack's lock has ended. A chunk that's sent again gets a new place in storage, so a late delete of the old bytes does it no harm.

If a sweeper dies halfway, it leaves bytes with no row, and a later sweep frees those. But a pack that was saved a moment ago has no rows yet either. So a pack with no rows goes only when it's more than {{claim_days}} old, and its lock has ended.

If the sweeper can't read a manifest, it frees nothing for that customer and calls for help.

### Packs, and moving locks once a month {#packs-and-locks}

Storage charges for each file and each request, so {{live_chunks}} as single files would be slow and dear. Packs cut both. They also cut the locks to move each night, to about {{pack_moves}}.

{{figure: lock-months}}

A month after it's set, a lock has {{keep_days}} left, just enough for that night. The sweeper comes once a week, so it moves a lock up to a week before that. If a sweep is late, the server moves the lock itself, before it marks the night complete.

Only packs that a machine's newest night names are moved. If a machine has gone quiet, its newest night never expires. So the lock on its manifest keeps moving, with those on its packs.

A pack that is mostly dead wastes space. Once few of its chunks are live, the sweeper copies those to a new pack and points their rows there. The old pack goes when its lock ends.

### Everyone at ten o'clock {#ten-oclock}

In a night, the fleet sends {{fleet_night_bytes}}. Spread evenly, that's {{fleet_rate}}. If everyone starts at ten and sends as fast as they can, it's many times that for a short while, then almost nothing.

{{figure: start-times}}

So each machine gets a start time inside its window, and the longest runs go first. We keep room for half as much again, in case we lose a building.

First copies go in small pieces, behind the nightly runs. One that would take more than {{run_limit_days}} travels to us on a posted disk instead.

Restores go before backups. A flood can send us hundreds of customers on one morning, more than our spare machines can hold. Vital machines start first, and everyone else sees their place in the line.

### Losing less than a day {#less-than-a-day}

How much recent work a customer may lose is their **recovery point objective**, or RPO. Ours is a day.

For a database, we can do better. Its log already records every change, so the agent sends the log every {{log_every}}. To restore, take the last night, then replay the log up to a minute just before the attack.

{{figure: log-replay}}

The log must have no gap, because the replay stops at the first one. So a missing piece starts a new backup at once. Files and whole machines have no such log. For those, take a snapshot every hour or so and send its marks, as at night.

### Who holds the key {#who-holds-keys}

Once the last lock under a key has ended, destroying the key still takes a month's wait and a second person. When a customer leaves, that's how we forget them: any stray copy of a chunk is then unreadable.

Some customers want to hold the key themselves. Then the agent encrypts each chunk before it's sent. The server can check that the bytes arrived whole, but not that they match their name. And we can't start their machines, for a test or a restore, unless they lend us the key each time.

Keys should change every year or so, without rewriting every chunk. So each pack has a small key of its own, encrypted with the customer's key. One copy is in the index, and one is at the front of the pack, in case we lose the index.

Changing the customer's key rewrites only the copies in the index. The packs are locked, so their copies still need the old key. We keep an old key until the last pack under it is gone.

### When our own side breaks {#our-side-breaks}

A chunk can go bad on our disks. The storage keeps spare pieces of every file, on several machines, and rebuilds what it loses. We also read a share of the packs each week, and check them against their names.

If a chunk can't be saved, its row is marked missing. The next night the agent rereads the disks, and sends it if Marlow still has those bytes. Then every list that names it is whole again. If not, we say which nights are hurt.

The index and the catalog have copies of their own. If we lost both, we could rebuild them. Each pack begins with its small key and a list of what's in it, and each manifest says whose night it is.

A manifest is saved before its night is complete, so it doesn't prove that the night was. So right after that one write, the server also saves a small locked file that says "complete". A rebuilt night without one is checked again before Nora can pick it.

An attack can also show on our side first. Files an attacker has encrypted all look new. So a night when far more chunks change than usual is a warning, and it hints at the last clean night to pick.
