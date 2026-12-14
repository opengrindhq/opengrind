## The question {#question}

A company that stores files in the cloud wants a service that keeps a person's folders the same on their laptop, their phone and in the cloud. A file saved on one device shows up on the others. People edit files offline, and two devices may change the same file before they sync. Design it.

{{figure: question}}

Here's one problem to keep in mind. Asha's folder holds Harbor, a big project file, and the server's copy is version 41. On a plane, she edits Harbor on her laptop and on her phone, both starting from version 41.

The laptop lands first, and its edit is saved. Then the phone's edit arrives. What should the server do with it? Step 8 answers it.

{{figure: plane@edits}}

## What we're building {#scope}

Ask before you design. The answers shape everything after.

| You ask | They say |
|---|---|
| How many people, and how many devices each? | About {{accounts}}, most rarely used. On a given day, {{daily_users}} use it, with about {{devices}} each. |
| How big are files, and how do they change? | An average account holds {{files_per_account}} of about {{file_bytes}} each. A daily user adds or edits about {{changes_per_user}} a day. Some big files, such as a project file of {{big_file_bytes}}, are saved again and again. Many edits insert or remove bytes in the middle. |
| Two devices change one file before they sync. What then? | Never lose either version. The user can sort it out, but only if both are still there. |
| How fast should a change show up elsewhere? | Within a few seconds when both devices are online. A device that was off catches up as soon as it's back, however long it was away. |
| Can folders be shared? | Yes, with people who may view or edit. The largest company folder has about {{team_members}}. |
| May one person learn what another stores? | Never the content, and not even whether they hold a file. |
| How long is history kept? | Old versions and deleted files can be restored for {{keep_days}}. |

So the service must do six things.

1. A file saved on one device appears on the others and in the cloud.
2. A device that was away catches up fully.
3. Two edits of one file, made from the same version, both survive.
4. A shared folder is one folder that every member sees and changes.
5. A new device is usable at once.
6. Old versions and deleted files can be restored for {{keep_days}}.

And do them well: changes show in seconds, a small edit sends little, nobody learns what others store, and nothing confirmed is lost.

We're not building live co-editing, where several people type in one document at once, or search, previews, or the storage for the bytes. Scrambling files so only the user's own devices can read them comes back in Go deeper, the follow-up section at the end.

## Step 1: Show a saved file on every device {#one-copy}

Asha saves Harbor on her laptop, and it must appear on her phone and in the cloud. Start with the simplest design that does it.

> Think first: What's the simplest way to get a file saved on Asha's laptop onto her phone?

Put a small app on each device, called the sync client. The operating system tells it when a file in Asha's folder changes. It waits until Harbor is still for a moment, so it never sends half a save.

Then it uploads the whole file to an **object store**: a service that keeps a file's bytes safely under a name. A file table on the server records each path and the time of its save. The phone reads that table every few seconds, and downloads any file newer than its own copy.

{{figure: first-design@design}}

On start, the client scans the folder against a local record of each file as it last synced. That finds edits made while the app was closed.

Sending edits straight to the phone would fail sooner, since the phone is often off. Ours works for a demo, but it has four flaws, marked in {{fig:first-design}}.

{{figure: first-design@flaws}}

1. Every save sends the whole file, even for a one-line edit.
2. Each device's own clock decides which copy is newer, and clocks disagree.
3. The phone asks all day, and nearly every answer is "nothing new".
4. When two devices upload the same file, the later one silently wins.

The next steps fix them in turn, starting with the first.

## Step 2: Send only the blocks that changed {#blocks}

Harbor is {{big_file_bytes}}, and a one-line fix uploads all of it.

> Think first: Asha changes one line in a file of {{big_file_bytes}}. What should cross the network?

Big files are the ones saved most, so whole files add up to {{whole_day}} a day across every user.

| Option | Verdict |
|---|---|
| Compress the file before sending | Breaks: it shrinks the whole file a little, not the one line that changed |
| Work out a diff, the bytes that differ from the old file, and send that | Works at a cost: every save needs a comparison against that file's old version, and nothing is shared between files |
| Cut files into blocks named by their hash | Our pick |

Cut each file into blocks of about {{chunk_bytes}}, so Harbor becomes {{big_file_blocks}}. Name each block by its **content hash**: a short fingerprint worked out from the block's bytes. The same bytes always give the same hash, and different bytes, in practice, never do.

The name comes from the bytes, not from a place in one file. So the server can tell from a name alone whether it holds a block. A file is now a list of hashes, kept in the file table. In {{fig:harbor-blocks}}, the fix changed one block, so one hash changed.

{{figure: harbor-blocks}}

So the server from step 1 splits in two. A metadata service keeps the file table, the facts about each file. A block service keeps the bytes in the object store, with a block index: a table of the blocks it holds, by hash.

A save becomes a commit, a request to change the file table. It goes in two rounds, as {{fig:send-missing}} shows.

{{figure: send-missing}}

1. The laptop sends Harbor's new list of hashes.
2. The metadata service answers with the one hash the block index lacks.
3. The laptop sends that block to the block service, which checks it against its hash and stores it.
4. The laptop commits again, and the file table takes the new list.

The phone, in turn, fetches only the blocks it lacks. A day's uploads drop from {{whole_day}} to {{blocks_day}}, as {{fig:upload-bytes}} shows. New files still go whole.

{{figure: upload-bytes@blocks}}

In exchange, we keep an index of every block, and a save takes two round trips, each a request that waits for its answer. And the saving needs an edit to overwrite bytes. Plenty of edits insert them.

## Step 3: Keep an insert from moving every block {#cut-by-content}

Asha adds a paragraph halfway into Harbor.

> Think first: A paragraph goes in halfway through Harbor. With blocks cut at fixed sizes, which blocks still match?

Only the blocks before it. Every later cut moves along, so every later block gets new bytes and a new hash. One paragraph sends {{fixed_resent}}, half the file. Smaller fixed blocks just make more blocks that shift.

A tiny file shows it. Take "Boats rest. Gulls cry. Tide turns." and cut every 8 letters: five blocks.

{{figure: chunks@fixed}}

Now put "Old " at the front. Every block shifts by four letters, so all five are new.

{{figure: chunks@inserted}}

So let the bytes choose the cuts. Cut after each full stop instead, and the file makes three blocks. After the insert, only "Old Boats rest." is new. The other two keep their bytes, and so their hashes.

{{figure: chunks@full-stops}}

Real files have no full stops, so a hash plays their part. **Content-defined chunking** cuts where the bytes say. A small window covers the last few dozen bytes. It slides along the file, and the client hashes what it holds at each place.

A hash looks random, so each of its bits is zero half the time. Asking for twenty zero bits at the end picks about one place in a million. Cutting there puts cuts about {{chunk_bytes}} apart.

> Know first: a rolling hash updates in one step as its window moves along a byte. It takes out the byte that leaves and adds the byte that comes in. So hashing every place in a file costs about as much as reading it.

{{figure: sliding-bytes}}

A cut depends only on the bytes just before it. So an insert changes the block it lands in, and later cuts fall where they fell before. A smallest and a largest block size keep odd files from making tiny or huge blocks. They can move a cut or two, but the cuts line up again within a block or so.

{{fig:resend}} puts the two side by side: {{fixed_resent}} with fixed cuts, and {{cdc_resent}} when the bytes choose.

{{figure: resend}}

Hashing every byte of a changed file is a small cost. But step 2 left one thing unchecked: the laptop skips any block the server has. Is that safe?

## Step 4: Skip blocks without leaking files {#skip-own}

The server holds everyone's blocks, not just Asha's.

> Think first: The server already holds a block, in someone else's account. Should Asha's laptop skip sending it?

Meet Kai. He has the hashes of a private file of Asha's, and nothing else. A hash names its bytes exactly, so whoever holds it can ask about the file without seeing it. And hashes get out: in a log, say, or worked out from a copy Kai guesses she has.

{{fig:kai-hashes}} shows what he can do.

{{figure: kai-hashes@hashes}}

Say any block any account holds may be skipped. Kai commits a file made of those hashes. The server answers "nothing missing", so someone holds that file, and the commit puts it in his folder to download. The hashes alone have opened Asha's file.

{{figure: kai-hashes@any-account}}

| Option | Verdict |
|---|---|
| Skip any block any account has | Breaks: the answer tells Kai someone holds the file, and a commit of its hashes adds it to his folder |
| Never skip; send every block of every new file | Works at a cost: Asha resends bytes her own account already holds |
| Skip only blocks this account has; store each block once | Our pick |

The server still stores each block once, whoever sends it. Storing bytes once, however many files hold them, is **deduplication**. But a client may skip a block only if its own account already has it.

A second index, the account rows, says which account has which block, as {{fig:account-rows}} shows. Each block that arrives adds a row for its sender. A block only others hold is uploaded anyway, and the answer is the same either way.

{{figure: account-rows}}

Two more checks close the gap. A commit is accepted only if the account's rows hold every hash it names. And a block is fetched by naming a file the user may read, never by its hash alone.

So Kai is asked for every block, and without them his commit is refused. If he had the bytes, he'd have the file already.

{{figure: kai-hashes@own-only}}

Privacy costs bytes. Skipping the account's own blocks sends {{sent_day}} a day; skipping every account's would send {{stored_day}}.

{{figure: upload-bytes@skip-own}}

Harbor's new list is saved. Now the phone has to find out, with anything else that changed while it was off.

## Step 5: Tell a device exactly what it missed {#journal}

Asha's phone last looked at her folder at 9:00, true time, then went off for a week. At 9:00:30, the laptop saved Harbor.

> Think first: Asha's phone was off for a week. What exactly does it ask the server, and how does it know the answer is complete?

Back on, the phone asks for every file changed since it last looked. Its clock runs a minute fast, so it stored that look as 9:01 and asks from there. Harbor's save falls in the missing minute and never comes back, as {{fig:clock-miss}} shows.

{{figure: clock-miss}}

Stamping changes on the server fails too. A slow commit, stamped a second before a fast one, can finish after it. A phone that read the fast one asks from its stamp next time, and skips the slow one.

Downloading the whole file list and comparing works, at a cost: all of it goes on every ask.

So give the folder a **journal**: a list of every change, numbered one after another by the server, with no gaps. Each numbered change is an entry. It holds the path, the file's id and its list of hashes, and a delete is an entry too. Beside the journal, the file table still holds the folder as it is now.

The phone keeps the last number it applied, and asks for the entries after it.

{{figure: home-journal@entries}}

In {{fig:home-journal}}, the phone last applied entry 38. The next three entries add Notes, rename Draft to Plan, and change Harbor. The phone applies them in order and saves the last number.

```sql
-- Asha's phone, back after a week
SELECT seq, path, file_id, blocks, deleted
FROM journal
WHERE folder = :asha_home AND seq > 38
ORDER BY seq;
```

{{figure: home-journal@catch-up}}

The order inside the phone matters: it saves each number only after applying that entry. Say it crashes after applying an entry, before saving its number. Back up, it asks from the old number and applies that entry twice.

That's safe, because an entry says what a file is now: this file id is called Plan, with these blocks. Saving the number first and then crashing would skip the entry for good.

{{figure: home-journal@crash}}

The journal has a price. Every change is two writes, the entry and the file table, in one transaction: a group of writes that all happen or none do. And one place must number each folder's entries, for every folder of every account.

## Step 6: Hold every folder's journal {#shard-by-folder}

Every account's file table comes to {{meta_bytes}}. One database holds about {{shard_bytes}}.

> Think first: The file tables come to {{meta_bytes}}. How do we split them so each folder still gets numbers with no gaps?

| Option | Verdict |
|---|---|
| One big database | Breaks: {{meta_bytes}} doesn't fit |
| Split by file | Breaks: one folder's entries land in many databases, and no one place numbers them |
| Split by folder | Our pick |

Each part lives on a **shard**: a smaller database holding some of the folders. All of one folder's entries live on one shard. The shard's leader, the one copy that takes writes, numbers each entry inside the commit's transaction, so there are no gaps.

In the SQL below, BEGIN and COMMIT wrap the transaction. FOR UPDATE locks the folder's row, so two commits to one folder take turns.

```sql
-- one commit to Asha's home folder, on its shard's leader
BEGIN;
SELECT next_seq FROM folders WHERE folder = :asha_home FOR UPDATE;
-- step 8 adds two checks here: a commit id seen before, and the parent
INSERT INTO versions (folder, file_id, blocks, replaced_at)
  SELECT folder, file_id, blocks, now() FROM files
  WHERE folder = :asha_home AND file_id = :file_id;
INSERT INTO journal (folder, seq, path, file_id, blocks, commit_id)
  VALUES (:asha_home, :next_seq, 'Harbor', :file_id, :blocks, :commit_id);
UPDATE files SET blocks = :blocks, content_seq = :next_seq
  WHERE folder = :asha_home AND file_id = :file_id;
UPDATE folders SET next_seq = next_seq + 1 WHERE folder = :asha_home;
COMMIT;
```

The versions row keeps the old Harbor for restore, and the cleanup step returns to it. The journal kept for {{keep_days}} adds {{journal_bytes}}, and old versions a little more.

Bytes decide how many shards. Filled only half, to leave room, we need {{meta_shards}}.

Commits don't decide it. An average shard takes {{shard_load}} at peak, against the {{shard_commits}} one leader takes, as {{fig:shard-load}} shows.

{{figure: shard-load}}

A leader must never lose a save it confirmed. So it answers only once one of its two followers, copies that apply its writes in order, has the commit. If the leader dies, the follower furthest ahead takes over. The old leader is fenced off, barred from writing, in case it comes back.

The switch takes seconds, and saves wait on the device meanwhile, so nothing is lost. Copying to followers in the background would answer a few milliseconds sooner, but a dying leader would take its last confirmed saves along.

The block index and account rows outgrow one database too, and split by hash and by account.

What we give up: a folder is only as busy as one leader allows, which step 9 checks. Meanwhile, nothing yet says how often the phone should ask.

## Step 7: Hear about a change within seconds {#ping}

At the evening peak, {{online_devices}} are online, half of every daily user's devices.

> Think first: How does Asha's phone hear about the laptop's save within seconds, without asking all the time?

Asking every {{poll_s}} is barely fast enough, and over every device it's {{poll_qps}}, nearly all answered with nothing.

{{figure: asks-a-second}}

| Option | Verdict |
|---|---|
| Ask every few seconds | Breaks: far too many empty answers |
| Ask every few minutes | Breaks: a change takes minutes to show |
| Put the whole change in the push | Works at a cost: a lost push is a lost change, unless the device checks the journal anyway |
| Hold a connection, ping, and let the device ask | Our pick |

Instead, each online device keeps a quiet connection open to a notification server, a machine that just holds such connections. That's **long polling**: a request the server holds open until it has news. Once it's answered, the device opens the next. A WebSocket, a connection open both ways, does the same job.

Each request carries the device's numbers, so a server that knows of something newer answers at once. Nothing slips through between requests.

{{fig:ping-path}} follows the laptop's save to the phone.

{{figure: ping-path}}

1. The shard saves the laptop's commit as the next entry of Asha's home folder.
2. Its record of committed entries feeds a change feed: a log saying which folder moved on, and to which number.
3. A routing table says which notification servers hold devices watching which folder. The feed reaches only those.
4. The phone's server sends a ping, a tiny message: this folder moved on, to this number. No names, no content.
5. The phone asks the journal for the entries after its number, as in step 5.

The journal stays the truth, so a lost ping costs delay, never a change. The feed is kept on disk, and each notification server reads it from its own place, so a restart picks up where it stopped.

A device also asks when it reconnects, and checks in every {{floor_min}}. Its notification server answers from the numbers it read off the feed, so the shards never see it. For a folder it has no number for, it asks a follower of that shard.

{{notify_servers}} hold the connections, with one spare. A lost ping can still hold a change back by up to {{floor_min}}. So far, though, only one device edits at a time. Back to the plane.

## Step 8: Keep both edits from the plane {#conflicts}

Here's the problem from the start. A version is named by the journal entry that made it, so Harbor's version 41 is entry 41, and both devices edited from there.

The laptop's edit is saved as entry 42. Then the phone's arrives.

> Think first: Both devices edited Harbor from entry 41 on the plane. What does the server need to know to keep both?

The server can't merge the two, since to it a project file is just blocks. So one must be kept beside the other.

| Option | Verdict |
|---|---|
| Keep the later upload | Breaks: the earlier one is someone's work, silently overwritten |
| Lock the file, so only one device may edit | Breaks: a device on a plane can't take or release a lock |
| A counter for each device | Works at a cost: it's what a system needs when no one place orders commits, and the journal already is that place |
| Check the parent, and keep the second edit as a copy | Our pick |

Every commit carries its parent: the journal number of the content it edited. The file table keeps each file's content number, the entry that last changed its content. In the commit's transaction, the leader compares the two.

- If they match, nobody changed the file since this device saw it. It's an ordinary edit.
- If not, the edits were made apart. The server saves the second as a new file beside the first.

That file is a **conflicted copy**: the second of two edits made apart, under a name that says which device made it. The server picks the name, so every device sees the same one.

{{figure: plane@landing}}

Worked through: the laptop's parent matches, so its edit is saved as 42. The phone's parent is still 41, but Harbor's content has moved on.

So the server saves the phone's edit as entry 43, a new file called "Harbor (Asha's phone)". Both devices get both files, as {{fig:two-files}} shows.

{{figure: two-files}}

A rename leaves the content number alone, so it never turns an edit on another device into a copy.

On the device, an incoming entry never overwrites unsent edits. If entry 42 reaches the phone first, the phone still commits its edit, and the server decides.

Each commit also carries a commit id the device makes. A retry after a lost answer gets the first answer back, not a conflict with itself.

Asha now merges two files by hand, the price of losing neither. Next, she wants Ben in a shared folder with her.

## Step 9: Share one folder with Ben {#shared-folder}

Asha shares a folder called Studio with Ben, who may edit. Both must see one folder, with each other's edits.

> Think first: Asha shares Studio with Ben. Where does Studio's list of changes live, and how many places does one edit write?

Copying Studio into Ben's home makes two copies that change on their own, so Ben never sees Asha's edits. {{fig:ben-and-asha}} shows it.

{{figure: ben-and-asha@copies}}

| Option | Verdict |
|---|---|
| Copy Studio into each member's home | Breaks: the copies drift apart |
| Write each change into every member's journal | Works at a cost: {{team_writes}} for one change in the biggest folder, landing in different orders |
| One journal for the folder, mounted by each member | Our pick |

So Studio becomes a **namespace**: a folder with its own journal, numbers and members. Each member mounts it, showing it in their own tree at a path they choose. One edit is one entry, however many members there are, and they all read the changes in one order.

{{figure: ben-and-asha@mounted}}

In {{fig:mount-paths}}, Asha sees Studio at the top of her tree, and Ben inside his Work folder.

{{figure: mount-paths}}

A device now follows several journals, its home and each mount, with a number for each. A ping names the folder that moved. Access is checked on listing, on every commit, where a viewer is refused, and on every block fetch.

The skip rule from step 4 widens. Ben fixes one line in Reef, a big file Asha put in Studio, but his account never sent Reef's blocks. So a commit may also skip a block that a kept version names in any folder the committer may read.

The server checks both halves: Ben may read Studio, and a version there names the block. Kai, who can read none of Asha's folders, gains nothing.

Even the busiest company folder, at {{team_commits}}, is far under the {{shard_commits}} one leader takes. Its pings are another matter, left for Go deeper.

Left over: a device follows many journals, and removing a member can't take back what they copied. Next, Ben gets a new laptop.

## Step 10: Fill a new device quickly {#new-device}

Ben's account is a heavy one, {{big_account_bytes}}. On a good home connection, it takes {{big_sync_h}} to download. Ben wants to work in the first minute.

> Think first: Ben's new laptop signs in to an account of {{big_account_bytes}}. What does he see in the first minute?

Downloading everything first means hours with nothing to open. Nor can the journal rebuild the folder: it keeps entries for {{keep_days}}, then compacts them away, since the file table holds their result.

| Option | Verdict |
|---|---|
| Download every file before showing the folder | Breaks: {{big_sync_h}} with nothing to open |
| Replay the journal from its first entry | Breaks: the oldest entries are gone, and the rest is mostly history |
| Load the file table as of a number, then fetch bytes as needed | Our pick |

So load each folder's file table before any bytes, as a **snapshot**: the file table as of one journal number.

1. The laptop notes each folder's journal number. Say Ben's home is at 812.
2. It loads the file table in pages, a few thousand rows at a time. A change made meanwhile may be in some pages and not others.
3. It replays the journal from 812, so every change made during the load lands on top.

A change that already showed in a page is applied again, and as in step 5, that changes nothing.

The whole tree is {{snapshot_bytes}}, even for this heavy account, so every file shows within seconds, as {{fig:first-hour}} shows.

{{figure: first-hour}}

Bytes come later: recent files first, the rest as placeholders, a name and a size fetched on open. A placeholder not yet fetched is neither a delete nor an edit, so it's never committed as one.

A device away longer than {{keep_days}} takes the same path. Its next entries are gone, so the server answers with a reset, telling it to start from a snapshot. Go deeper covers its offline work.

Placeholders do need a connection to open. And old versions keep their blocks for {{keep_days}}; after that, something must free them.

## Step 11: Free the blocks nobody needs {#cleanup}

History is kept for {{keep_days}}, and then a deleted draft's blocks are dead weight. New blocks arrive at {{stored_day}} a day, most of them replacing older versions' blocks.

> Think first: Asha's old Harbor draft ages out. When can its blocks go, and what if Ben's commit names one of them at that moment?

The kept versions are each file's current one, plus every version replaced or deleted within {{keep_days}}. A version ages out after it was replaced, not after it was made.

The journal can't hold them, since it drops entries by age. A version made in March and replaced today has lost its entry. That's why each commit writes the version it replaces, with its block list and time, into the versions table. The table comes to {{versions_bytes}}, and restoring a version is a new commit of its old list.

The block index keeps a count for each block: how many kept versions name it. Deleting at zero races with a commit that checked the block a moment ago. Never deleting works, at a cost: every old version is kept, and paid for, forever.

So the block cleaner, a job that runs all the time, goes in careful steps, as {{fig:block-count}} shows.

{{figure: block-count}}

1. A commit raises its blocks' counts before the folder's transaction, so a crash leaves counts too high, never too low. A recount, run slowly in the background, walks the kept versions and puts high counts right.
2. When a version ages out, its shard marks it released, then lowers its blocks' counts, so a crash again leaves them high. An account's row goes only when none of that account's kept versions names the block, so each row keeps its own count.
3. A block at zero waits out a grace period of a day, far longer than any commit takes from asking what's missing to finishing.
4. The cleaner then marks it going with a compare-and-set: one step nothing can split, setting "going" only if the count is still zero. If a commit named the block meanwhile, its count is one, and it stays.
5. The cleaner deletes the bytes, then the record, but only if the record is still going and still names the old object.

A commit that names a going block is asked to resend it. The new copy gets a new object name, and the record takes that name and drops its going mark, so the cleaner leaves it alone.

Freeing blocks that no kept version names is **garbage collection**. Every block of every save changes a count, {{count_writes}} at peak, and as many again as versions age out. So the index runs on {{count_shards}}, more than its bytes need.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is a normal save, end to end.

{{figure: flow-save}}

1. The client cuts Harbor where the bytes say, and hashes each block.
2. It commits the hashes to the home folder, with the parent and a commit id.
3. The folder's leader names the one hash the account lacks.
4. The block service stores that block, and adds the account's row.
5. The laptop commits again. In one transaction, the leader checks the parent, adds the entry and updates the file table.
6. Once a follower has the entry, the leader answers, and the feed moves on.

The second is the phone picking up that save.

{{figure: flow-pickup}}

1. The notification server holding the phone's connection pings: the home folder, and its new number.
2. The phone reads the entries after its number.
3. It fetches the new block, naming Harbor, and checks it against the hash.
4. It swaps in Harbor, then saves the number.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

The pushes come on blocks, the journal and conflicts. Here's one way to spend 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: devices, file sizes, conflicts, sharing, history |
| 5 | Step 1: the first design, and its four flaws |
| 11 | Steps 2 to 4: blocks, cuts by content, skipping safely |
| 10 | Steps 5 to 7: the journal, shards, pings |
| 8 | Step 8: the plane, and conflicted copies |
| 6 | Steps 9 to 11: shared folders, a new device, cleanup |

Don't open with arithmetic. Give the people and file sizes, then do each sum where it picks a part: bytes sent a day, the size of the file tables, the connections held.

Expect a push on one of these. Go deeper answers each.

- A commit's answer is lost, and the laptop retries.
- One device deletes a file while another edits it.
- A phone comes back after two months.
- How big should a block be?

What each level should show:

{{levels}}

## Recap {#recap}

We started with an upload and a phone that asks, and let each promise break it.

1. A whole file on every save: blocks named by their hash, sending only the missing ones.
2. An insert that moves every block: the bytes choose the cuts.
3. A hash that could leak a file: skip only the account's own blocks.
4. A clock that misses a change: a journal per folder, numbered by the server.
5. Too many journals for one database: shards by folder, with followers.
6. Asking all day: a held connection, a ping, and the journal as the truth.
7. Two edits from one version: the parent check, and a conflicted copy.
8. Sharing, a new device and old blocks: a journal per shared folder, a snapshot first, and careful cleanup.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### Spotting a change on the laptop {#watch}

Change events from the operating system can be dropped in a burst, and none come while the app is closed. So the client also scans on start, and whenever the system says it dropped events.

The local record holds each file's last synced number, hashes, size and change time. The scan skips files whose size and time match, and hashes the rest. Apps often save by renaming a temporary file over the old one, so the client waits until a file has been still for a second or two.

### A lost answer and a retry {#retry}

The laptop's commit is saved as entry 42, but the answer is lost. The phone's change to Notes is saved as 43. Then the laptop retries, as {{fig:retry}} shows.

{{figure: retry}}

Without help, the retry looks like a conflict: its parent is 41, but Harbor's content is at 42. The laptop would get a conflicted copy of its own edit.

So the journal keeps each commit's id with its entry, and a commit whose id is already there gets the first answer back: saved as 42. The id decides, not the parent.

Doing a thing twice with the same effect as once is **idempotency**.

### Deletes and renames against an edit {#other-conflicts}

The parent check covers more than two edits.

- One device deletes Harbor while another edits it offline. The edit's parent is older than the delete, so Harbor comes back with the edit, since losing an edit is worse than undoing a delete.
- A device that never saw an edit deletes the file. The delete's parent is out of date, so it's refused, and that device gets the edit.
- An edit names the file's id, not its path, so it follows a rename made elsewhere.
- Two identical edits: the second's hashes match the file as it stands, so it changes nothing.
- Two new files at one path: the second finds the path taken by another file id, and becomes a conflicted copy.

Systems with no one place to order commits keep a **version vector**: a counter for each device, compared to tell "after" from "made apart". Our journal orders each folder, so one number does that job.

### Back after the history is gone {#reset}

A phone back after two months asks for entries the journal has compacted away. The server answers with a reset. The phone loads a snapshot, as a new device does, then sorts its own files against its local record.

- A file the snapshot lacks, synced before and unchanged since, was deleted elsewhere. It goes to the bin.
- A file the snapshot lacks, but edited on the phone, is committed. The edit beats the delete, as above.
- A file the record never saw was made offline, and is committed as new.
- A file in both, changed on the phone, is committed with its old parent, and the parent check decides.

### Notifications under load {#outage}

A notification server holding {{conns_per_server}} dies at peak. If its devices all reconnected at once, they'd hit the other servers like a wall. So each first waits a random time, spread over half a minute or so. That random wait is **jitter**.

{{figure: outage}}

Back on, each device asks the journal from its own numbers, so nothing is missed, only late.

In the busiest folder, pinging every member's devices on every change would send {{team_pings}}. So each device gets at most one ping a second per folder, which caps it at {{team_pings_capped}}. The reads that follow go to the shard's followers. A follower that hasn't reached the pinged number passes the read to the leader.

### Moving files between folders {#moves}

A move inside one folder is a rename: one entry. A move from Asha's home into Studio touches two journals, maybe on two shards, and no one transaction covers both.

So the move is an add, then a delete. The client commits Harbor into Studio, naming the same blocks, and only then the delete from home.

{{figure: move-crash}}

A crash between the two leaves Harbor in both folders, never in neither, and the client finishes the move on restart. When Ben moves Reef from Studio to his home, he may hold only a placeholder, with no bytes. Step 9's skip rule covers it: a commit may name blocks from any folder its sender can read.

If entries held paths, renaming a folder would write an entry for every file inside. So a real entry names a file by its parent folder's id and its own name, and a folder rename is one entry. Adding thousands of new files still takes an entry each, committed in batches of a few hundred.

### Choosing the block size {#block-size}

Smaller blocks send less for an edit, since an edit changes a smaller block. {{fig:block-size}} puts {{chunk_bytes}} beside {{small_chunk_bytes}}.

{{figure: block-size}}

With the smaller blocks, a day's uploads nearly halve, from {{sent_day}} to {{small_sent_day}}. That saving has a price.

The block index grows from {{block_index_bytes}} to {{small_index_bytes}}. Every save changes many more counts, and the store holds many times as many objects, each its own request to read or write. We pay in bytes to keep those small. A service of tiny edits to huge files might choose the other way.

### Other ways and variants {#other-ways}

**End-to-end encryption** means only the user's devices hold the keys, so the server stores blocks it can't read. It can't keep one copy of a block for many accounts: with different keys, the same file becomes different bytes. It can't show previews either, and sharing means handing each member the folder's key.

A laptop with little space can keep only some folders, showing the rest as placeholders. And two of Asha's devices on one home network can swap blocks directly. The journal still decides what changed.
