## The question {#question}

A hospital's programs save files to a shared folder, as if it were a local disk. The bytes are really kept in cloud storage, far away. Design the gateway in between.

A file that was saved must never be lost, even when the cable to the cloud is cut for hours. And an old copy must never be shown as the current one.

{{figure: question}}

Here's one problem to keep in mind. Omar is a doctor at a clinic across town, with a gateway of its own. On Monday at 8:30, he opens a report from the hospital: "No fracture". His gateway keeps a copy.

At 16:30, the hospital changes the report to "Small fracture". The hospital's cable is cut at the time, as {{fig:two-copies}} shows.

At 16:45, Omar opens the report again. What should his gateway show him? Step 8 answers it.

{{figure: two-copies}}

## What we're building {#scope}

Ask before you design.

| You ask | They say |
|---|---|
| What do the programs on site expect from us? | An ordinary shared folder. They open, change and save files, and we can't change the programs. |
| When does a program believe a file is saved? | When its save call returns without an error. From then on, the file must not be lost. |
| How long can the link to the cloud be down? | {{outage_hours}} has happened. Saving must go on all through it. |
| Who else uses the files? | A clinic across town reads them through its own gateway. Some programs in the cloud read them too, a little behind. Only the hospital changes them. |
| If the clinic can't learn whether its copy is the newest, may we show it? | Never as if it were current. Refusing is better. |
| What may fail at the hospital while the link is down? | Any one of our servers. If the whole building is lost during an outage, we accept losing what hadn't reached the cloud. |

So we make two promises. "Saved" means it can't be lost. "Here is your file" means it's the newest one.

We're not building a way for two sites to change the same files, though Go deeper, at the end, says what that takes. We assume that nobody writes to the cloud storage around the gateway, and that the site's logins decide who may open what. Files are encrypted on every disk and on the way out.

## The numbers that matter {#numbers}

The loads here are small. The few numbers that decide anything are about the link, meaning the site's connection to the cloud, and the disks.

- On a busy day, programs save {{save_rate}}, and the link sends {{send_rate}}. So the link keeps up on a normal day. After an outage, only the difference is left for catching up.
- The link can be down for {{outage_hours}}. Everything saved in that time exists only on site.
- All the files come to {{files_total}}, far more than the disks on site hold.

{{all-numbers}}

## Step 1: Turn each file save into an upload {#one-gateway}

The hospital's programs only know folders and files. The cloud doesn't. It keeps whole objects, each under a name, and you reach it over the internet.

> Think first: The programs speak files, and the cloud speaks whole objects. What's the simplest thing to put between them?

Put one server on site: the gateway. To the programs, it's a shared folder. They reach it over a file-sharing protocol, such as NFS or SMB, that every computer already speaks.

Behind it is **object storage**, such as S3: a store that takes a whole object under a name, and gives it back by name. A save becomes a put, which stores an object. An open becomes a get, which fetches one, as {{fig:two-languages}} shows.

{{figure: two-languages}}

Follow one file. Nina takes scans at the hospital, and saves one called knee-scan. The gateway sends it to the cloud, and waits. Only when the cloud says it has the scan does the gateway answer "saved".

For now, the gateway keeps nothing itself. That makes both promises easy to keep. A saved file is in the cloud, which stores several copies. And every open asks the cloud, so it gets the newest one.

The cost is waiting. Every save and every open makes a trip to the cloud and back, and only works while the link is up. A knee scan takes {{scan_send_s}} to send, and Nina's program gives up after {{file_timeout_s}}. So a big scan can fail even on a good day.

## Step 2: Answer before the cloud has it {#journal}

On Monday at 9:00, a digger cuts the hospital's cable. At 9:05, Nina saves the knee scan. The put can't finish, so her save fails, and so does every other save until 17:00.

> Think first: The link is down and Nina presses Save. What must be true before we may answer "saved"?

The save must be somewhere that survives, and the cloud is out of reach. That leaves the gateway's own disk.

| Option | Verdict |
|---|---|
| Keep the save in memory and send it later | Breaks: a power cut wipes the memory, and Nina was already told "saved" |
| Hold each save until the link is back | Breaks: the scanner can't wait until 17:00, and its save gives an error |
| Write it down on our own disk, answer, and send it later | Our pick |

So the gateway keeps a journal, a file that only grows. It adds each save to its end, with the next number. Nina's scan is entry 41. Writing a change down before acting on it is called a **write-ahead log**.

An operating system likes to keep new writes in memory for a while, and tell you they're done. So the gateway makes a second call, such as fsync, that returns only when the entry is really on the disk. Then it answers "saved".

{{figure: save-timeline}}

A background worker, the uploader, reads the journal in order and sends each entry when the link allows. It notes on disk the last entry the cloud confirmed. After a restart, it goes on from there. At worst, it sends one entry twice, and the same bytes under the same name do no harm.

An open now looks at the gateway's own copy first. So Nina reads back the scan she just saved, even though the cloud hasn't seen it.

The cost is that the cloud now runs behind. The clinic reads the cloud, so it can see an old file, and we've broken our second promise there. Step 8 fixes that.

There's a more urgent problem on site. By 11:00, the link is still down, and one disk holds two hours of saves that exist nowhere else.

## Step 3: Survive losing the gateway itself {#three-servers}

At 11:00, the server dies. Two hours of scans that we called saved are gone, and the cloud never had them.

> Think first: The link is down, so the cloud can't help. How do we make a save survive the loss of this server?

There has to be a second copy on site before we answer. The question is where, and how many copies to wait for.

| Option | Verdict |
|---|---|
| Two disks in the same server | Breaks: it covers a dead disk, but not a server that nobody can start |
| One spare server that gets a copy every few minutes | Breaks: the saves since the last copy are lost |
| Two servers, and wait for both | Works at a cost: nothing is lost, but saving stops when either one is down |
| Three servers, and wait for any two | Our pick |

The gateway is now three servers, each with its own disk and its own journal. One is the leader. It takes every save, gives it the next number, and copies the entry to the other two. It answers "saved" once two of the three have forced it to disk, counting itself.

{{figure: copies}}

{{fig:copies}} shows Nina's scan, entry 41. Servers 1 and 2 have it, so she hears "saved". The copy to Server 3 is still on its way.

Then Server 1 dies. Whichever one server we lose, one of the two left has the entry. Here it's Server 2.

Two of three is a **quorum**: enough servers that any two such groups share a member. Servers 1 and 2, say, and Servers 2 and 3. Nobody may read a save before its quorum has it. Otherwise someone could open a file that vanishes a moment later.

If two servers are down, saves and opens stop with an error, because one server alone can't keep the promise.

This costs three times the disks, and every save waits for one more server. And a fire can still take all three, which we agreed to accept.

One thing is missing. When the leader is gone, someone has to take over.

## Step 4: Never let two servers answer at once {#takeover}

Suppose Server 1 isn't dead. Its cable to the other two came loose, but Nina's computer still reaches it. From Servers 2 and 3, a silent leader looks the same as a dead one.

So they pick a new leader, and it takes a new version of today's list. Server 1 doesn't know. It still shows Nina the old list.

> Think first: Server 1 can't reach the other two, but Nina can still reach Server 1. How does it know to stop answering?

Nobody can tell it. So its right to answer has to run out by itself.

| Option | Verdict |
|---|---|
| Let the cloud decide who leads | Breaks: the link is down, which is exactly when we need the answer |
| Ask another server on every open | Works at a cost: always right, but every open waits for a second server |
| A right to answer that runs out | Our pick |

That right is a **lease**: a loan of the leader's job that runs out unless it's renewed. The leader asks the other two for it about once a second.

When one of them says yes, the leader may answer for {{lease_s}}, counted from when it sent that request. A request that gets no yes adds nothing. So a cut-off leader can go on asking, and still has to stop.

A server that says yes makes a promise. For the same length of time, counted from when it heard the request, it won't vote for anyone else, or stand for leader itself.

{{figure: two-leaders}}

{{fig:two-leaders}} shows why this is safe. A request is always heard after it was sent. So Server 1 stops at {{lease_s}}, and Server 2's promise lasts until {{promise_end}}. By the time Server 2 is free to vote, Server 1 has stopped.

Now the vote. Each new leader takes a higher number than the last, and writes it on every entry it makes. Servers refuse entries from a lower one. So if Server 1 wakes up with an old save in hand, nobody takes it.

A new leader needs two votes of three, and a server votes only for a journal at least as complete as its own. To compare two journals, look at their last entries. The higher leader number wins, and only if those are equal does the longer journal win. Length alone would fool us: a cut-off leader can pile up entries that nobody else has.

Every save we called saved is on two servers, so at least one voter has it. The winner's journal is at least as complete, so it has it too. A server writes its vote, and the leader number it's for, to disk before it replies, so a restart can't make it vote twice.

What does Nina see? The shared folder has one address, and it moves to the new leader. A save that got no answer is sent again by her program. Each call carries an id, kept in the journal, so a repeat isn't saved twice.

All of that takes at most {{takeover_s}}. Her program waits {{file_timeout_s}} before it gives an error. So she sees a slow save, not a failed one.

The cost is that pause. We also trust the servers' clocks to run at nearly the same speed, though not to show the same time. The leader ends its lease a little early to cover the difference.

The site can now stand on its own. Next, the saves have to reach the cloud.

## Step 5: Change a little of a big file {#blocks}

At 11:30, Nina fixes a misspelt name inside the knee scan. It's a few letters in {{scan_size}}. Object storage only takes whole objects, so the whole scan joins the queue again. That's {{scan_send_s}} of the link.

> Think first: Nina changes a few letters in a {{scan_size}} file, and the cloud only takes whole objects. How do we avoid sending it all again?

Once is fine. But suppose every scan gets two small fixes. Then we'd send {{fixed_twice}}, over a link that carries {{send_rate}}. The queue would grow even on a day when nothing breaks.

So cut each file into blocks of {{block_size}}. Each block is an object of its own, with a new name, and it's never changed. A small list says which blocks make up the file, in order. That list is the file's **manifest**.

{{figure: scan-blocks}}

{{fig:scan-blocks}} shows the first four of the scan's {{scan_blocks}}. The old manifest reads a1, a2, a3, a4. The name sits in the first block. Fixing it makes one new block, b1, and a new manifest: b1, a2, a3, a4.

Only b1 has to be sent, which takes {{block_send_s}}. The journal entry now holds the new manifest, with the new block saved beside it. So on site, the change still shows all at once, or not at all.

Why not overwrite a1 under its old name? Someone may be reading the scan at that moment. They'd get half the old file and half the new one. With new names, a reader who started on the old manifest keeps a1 to the end.

A few letters still cost a whole block. Replaced blocks such as a1 also stay behind, and something must delete them later.

And a new problem appears. A save is now many uploads. To fill the link, we send many blocks at once, and they finish in any order.

## Step 6: Show changes to the cloud in order {#publish}

At 9:06, right after the scan, Nina saved the day's list, which names it. The scan is entry 41 and the list is entry 42. Once uploads run again, the list is tiny and lands first. A cloud program opens it, and it names a scan that isn't there.

> Think first: The list lands before the scan it names. How do we upload side by side, and still never show the list first?

{{figure: upload-order@as-they-land}}

| Option | Verdict |
|---|---|
| Upload one block at a time, in order | Works at a cost: the order is right, but the link sits idle for a round trip after every block |
| Upload side by side, and show each file as it lands | Breaks: the list shows before the scan it names, and a late retry can put an old version back |
| Upload blocks in any order, show entries in order | Our pick |

Split sending from showing. Blocks may land in any order, because nobody can find a block that no manifest names.

The cloud keeps a catalog: a small database with each file's current manifest, and one counter. The counter says which journal entry was shown last. Cloud programs find every file through the catalog.

The uploader shows entries strictly in journal order. It publishes an entry only when two servers hold it, and the cloud has confirmed every block it needs.

{{figure: upload-order}}

In {{fig:upload-order}}, the counter reads 40. The list's block is in, but the scan's last block isn't, so neither shows. When that block lands, the uploader publishes 41 and 42 together. This is one transaction, a change that happens completely or not at all:

```sql
-- publish entries 41 and 42, as leader number 7
BEGIN;
UPDATE progress SET last_shown = 42, leader = 7
WHERE site = 'hospital' AND last_shown = 40 AND leader <= 7;
-- no row changed? it's a repeat, or a newer leader has signed in: stop here
-- otherwise add each file, or replace its manifest if it's already there
INSERT INTO files (path, manifest)
VALUES ('knee-scan', :scan_manifest), ('today-list', :list_manifest)
ON CONFLICT (path) DO UPDATE SET manifest = EXCLUDED.manifest;
COMMIT;
```

The update is a **conditional write**: it goes through only if the counter still reads 40.

Suppose it works, but the reply is lost. The uploader tries again, as {{fig:lost-reply}} shows. The counter reads 42 by now, so nothing happens twice.

{{figure: lost-reply}}

Remember Server 1 from step 4. Cut off from the other two, it may still reach the cloud. So each new leader writes its number in the catalog before it publishes anything, and from then on the catalog refuses lower ones. Until then, Server 1 can only publish what two servers hold, and those are real saves.

Cloud programs may be behind, but they never see a later save without the earlier ones. The cost is that one huge file at the front holds back everything after it. And each publish is a round trip, so entries go in groups.

## Step 7: Keep the files in use close by {#keep-close}

So far, the site's disks keep every file they've ever seen. All the files come to {{files_total}}, and each server's disk holds {{server_disk}}.

> Think first: The disk is nearly full. Which blocks may we let go, and which must we never touch?

{{figure: disk-share}}

People mostly open recent files. So keep every block there's room for, and when room runs out, let go of the ones unread for longest. But one rule comes first.

A block that isn't published yet is **dirty**: it's saved on site, but not yet safe in the cloud. A dirty block is never let go, however long it sits unread. Skip that rule, and we'd throw away the only copies of this morning's scans.

{{figure: let-go}}

Names, sizes and manifests always stay on site. We assume {{file_count}}, most of them small. All their names and manifests come to about {{manifests_bytes}}, a small part of the disk. So folders open and list their files without the cloud.

When an open needs a block that was let go, the leader asks the other two servers, then the cloud. It can't pick up an old version there. The manifest names the exact block, and a block never changes. So a copy found anywhere is the right one.

The cost shows up on files nobody has read for a while. They come in a block at a time, at the speed of the link. During an outage, they don't open at all.

At 12:00, a doctor wants a scan from January, and it isn't on site. The open gives an error, never a half-filled file, and the gateway's status page says why. A folder that must always open can be pinned, so its blocks are never let go.

The hospital now sees the newest version of everything. The clinic doesn't.

## Step 8: Never show the clinic an old report {#clinic}

Now the problem from the start. At 8:30, Omar read "No fracture", and his gateway kept the blocks. At 16:30, the report changed to "Small fracture", with the hospital's link still down. At 16:45, Omar opens the report again.

> Think first: Omar's gateway has a kept copy of the report. What must it find out before showing it?

It must find out whether the copy is still the newest. Only the hospital knows that.

| Option | Verdict |
|---|---|
| Trust a kept copy for one minute | Breaks: for up to a minute, an old report looks current |
| Ask the catalog in the cloud | Breaks: the hospital may hold a newer save that isn't published yet |
| Have the hospital send a message when a file changes | Breaks: when the link is down, no message comes, and that looks the same as no change |
| Promise the clinic such a message for the next minute, and keep renewing the promise | Works at a cost: every save at the hospital must reach the clinic, or wait until the promise ends |
| Ask the hospital on every open, and refuse without an answer | Our pick |

So the clinic's gateway asks the hospital's leader which manifest is newest, on every open. To stay safe, neither site accepts calls from the internet. So both keep a connection open to a relay, a small service in the cloud that passes messages between them. It runs on several machines, so losing one doesn't cut the clinic off.

If the clinic already has those blocks, the report opens at once. If the cloud has them, the clinic fetches them there. Any block that isn't in the cloud yet has to be sent by the hospital first.

{{figure: clinic-open}}

At 16:45, nobody answers, so Omar gets an error, as {{fig:clinic-open}} shows. His gateway holds "No fracture", but it can't know whether that's still true.

This is **close-to-open consistency**: when you open a file, you see every save that finished before you opened it. A file that's already open doesn't change while you read.

Some people can work with an older copy. For them there's a second folder, read-only. It shows what the cloud has published, and its name carries the time.

Every open at the clinic waits for a round trip to the hospital. If either site's link is down, the clinic can't use the live folder at all. We chose being right over being available, because they told us to.

That leaves one bad case. If the block Omar needs sits behind a day of unsent saves, sending it could take hours. Before that, though, there's the outage itself. How long can the hospital go on without its link?

## Step 9: Ride out hours without the link {#long-outage}

{{outage_hours}} without the link piles up {{backlog}} of saves that can't be let go. On a {{server_disk}} disk that sounds small. But the disk is already full, because we keep every file we have room for.

So each unsent save pushes a kept file off the disk, and it can't come back during the outage. If that goes on long enough, the disk is full of unsent saves, and saving stops without warning.

{{figure: pile@outage}}

> Think first: The link has been down for hours and the disk is filling with unsent saves. What do we do when it's full?

| Option | Verdict |
|---|---|
| Let go of the oldest unsent saves | Breaks: they were called saved, and there's no other copy |
| Let unsent saves take the whole disk | Works at a cost: saving lasts {{whole_disk_days}}, but the files in use are pushed out one by one |
| Set room aside, warn early, then refuse new saves | Our pick |

Each server sets {{journal_room}} aside for dirty blocks. That's {{room_hours}} at the busiest rate, or three outages like Monday's. It covers a cable that's cut again before the first pile is sent. Kept files never use that room, so the files in use still open all through the outage.

{{figure: disk-room}}

People are warned when the link drops, and again when half the room is used. At that second warning, someone can still make the room bigger, and give up some kept files for it.

If the room does fill, a save gets a "disk full" error. This is **back-pressure**: making new work wait or fail when there's no room for it. Nina's program knows the save failed, so she can keep the scan on the scanner. Everything we called saved is untouched, and opens go on working.

The cost is room that does nothing on a normal day, on all three servers.

## Step 10: Catch up without making people wait {#catch-up}

At 17:00, the link is back. New saves keep coming and take their part of it, so only {{spare_rate}} is left for the pile. Clearing it takes {{catch_up_time}}, until 22:20.

{{figure: pile@catch-up}}

> Think first: The link is back, and the pile takes {{catch_up_time}} to clear. Omar wants a report that was saved near the end. What do we send first?

At 17:05, Omar opens the report. The hospital answers now. But the report's new block isn't in the cloud, and it was one of the last saves before the link came back. In journal order, he'd wait {{report_wait}} for one small file.

| Option | Verdict |
|---|---|
| Send everything strictly in journal order | Works at a cost: the order is right, but Omar waits {{report_wait}} |
| Send and publish the newest saves first | Breaks: the cloud would show lists without the scans they name |
| Send waited-for blocks first, and keep publishing in order | Our pick |

Send what someone is waiting for first. The uploader works through the pile from entry 41. Omar's open jumps ahead, and the report's one block goes out before the rest. His gateway fetches it, and he reads "Small fracture".

{{figure: send-first}}

That's safe because of step 6: blocks may land in any order. The report's entry still waits for its turn to be published, as {{fig:send-first}} shows. So cloud programs keep seeing saves in order, only behind.

What if he wants a whole scan that the cloud doesn't have? It takes {{scan_send_s}} to send, and his program gives up after {{file_timeout_s}}. So the leader answers as soon as the first block has landed, and sends the rest in the file's order.

Each read at the clinic then waits only for its own block. If the link is cut midway, the next read gets an error.

The pile takes no longer in total, since the same bytes are sent once.

Watch one number: the age of the oldest save that isn't published. It says how far behind the cloud's readers are. It's also our **recovery point**, how much recent work we'd lose if the building burned down now. Until 22:20 that isn't zero, and nothing in this design can make it so.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. The first is a save on a normal day.

{{figure: flow-save}}

The second is Omar opening a report whose newest block isn't in the cloud yet.

{{figure: flow-open}}

The third is the link coming back.

{{figure: flow-return}}

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on what "saved" and "newest" mean when something breaks. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what "saved" means, how long an outage lasts, who else reads |
| 7 | Steps 1 and 2: a gateway, then a journal on disk |
| 13 | Steps 3 and 4: three servers, and one leader at a time |
| 10 | Steps 5 to 7: blocks, publishing in order, what may be let go |
| 10 | Steps 8 to 10: the clinic, a full disk, catching up |

For each part you add, say which failure it's there for.

Expect a push on one of these. Each is answered in a step or under Go deeper.

- What exactly has happened on disk when the program hears "saved"?
- A server comes back after five hours. What does it have to do first?
- Why not let the clinic trust its copy for a minute?
- When is it safe to delete an old block?
- Two programs have the same file open. What happens to their locks when the leader dies?
- What if the clinic wants to change files too?

What each level should show:

{{levels}}

## Recap {#recap}

We started with a gateway that waited for the cloud, and broke it one piece at a time.

1. The cable is cut: answer from a journal on disk, and send later.
2. A server dies: three servers, and two must have each save.
3. A leader is cut off: a lease that runs out by itself.
4. A small fix to a big file: blocks that never change, and a manifest.
5. Uploads finish out of order: publish in journal order, through a catalog.
6. The disk fills up: let go only of blocks the cloud has published.
7. A copy at the clinic goes old: ask the hospital on every open, or refuse.
8. The outage drags on: room set aside, warnings, then an honest error.
9. A day of saves to send: waited-for blocks first, publishing in order.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

Read these once the core makes sense.

### What counts as saved {#what-saved-means}

A program makes several calls while it saves. It opens the file, writes many times, perhaps asks for a flush, and closes it.

A flush makes a promise, and so does a close with NFS, whose clients send a commit first. A plain write may not.

So the gateway answers a flush, a commit or a close only when everything written so far is in two journals. Between them, it may gather small writes in memory. A program that never flushes, and crashes before it closes, was never told "saved".

A rename is one journal entry, so it happens completely or not at all. Many programs save by writing a new file and renaming it over the old one, and this keeps that safe.

A reply can be lost on site too. The program sends the call again with the same id. The new leader finds that id in its journal and repeats the old answer. So a published entry stays in the journal for one more day, in case a repeat comes late.

A disk can return wrong bytes. So every entry and every block carries a checksum, a short number worked out from its bytes. A block that fails its check is fetched again from another server.

After a power cut, the last entry may be half written, and its checksum doesn't match. It was never answered, so the server drops it.

### Two programs, one file {#file-locks}

Two programs on site may open the same file. One can ask for a lock, so that the other waits. If only the leader's memory held it, a new leader could give the same lock to someone else.

So a lock is granted the way a save is, as a journal entry on two servers. The new leader finds it there.

A lock also runs out unless the program's computer keeps renewing it, or a crashed computer would hold it forever. A new leader starts that time again. A save that arrives under a lock that has run out is refused.

If two programs take no lock and save the same file, the last save wins, as on any shared folder.

### A server comes back after hours {#server-returns}

Server 1 was cut off at 11:00, and returns at 16:00. Its journal may hold an entry the others don't: a save it wrote down, but never got to a second server. {{fig:server-returns}} shows one, a different entry 120 from the leader's.

{{figure: server-returns}}

Nina never heard "saved" for that entry, so it's safe to drop. Server 1 compares its journal with the leader's, goes back to the last entry with the same number and the same leader, and copies everything after it. If it was away for days, the leader's journal no longer reaches back that far. Then it copies the names and manifests first, and goes on from there.

It also waits before it votes. It may have promised a lease just before it restarted, and forgotten. So it stays quiet for one full lease first.

A server with a new, empty disk is different. It has forgotten entries it once counted for. If it voted, a save could be missing from both voters, and from the new leader. So it neither votes nor counts toward two until it has copied the names and manifests, the journal and every unsent block.

A new leader has a job before its first answer as well. Its journal may end with an entry whose fate it doesn't know. So it adds an empty entry of its own, and answers once two servers have everything up to there.

The number each leader takes is called a **fencing token**: it only goes up, so the servers and the catalog can both refuse a leader that was replaced.

### Many tiny edits, and many tiny files {#small-edits}

A program may save the same file ten times in a minute. Every save goes in the journal, because each was promised. But if the uploader publishes all ten entries in one transaction, readers only ever see the last, so only its block is sent.

What if a program inserts a sentence at the front of a file? With blocks cut at a fixed size, everything after it shifts, and every block is new. **Content-defined chunking** lets the bytes choose the cuts: the gateway cuts wherever a short stretch of bytes has a certain pattern. The pattern moves with the text, so the later cuts land in the same places.

{{figure: small-insert}}

We must also notice that a block is one we already have. So blocks are compared by a hash, a fingerprint of their bytes. That also helps with a program that rewrites the whole file on each save. The scans here are fixed in place, so fixed cuts do.

An edit may also touch a block that isn't on site. In an outage the gateway can't fetch it, so it keeps just the changed bytes, and builds the full block when the link returns. Until then, the changed part can be read back and the rest of that block can't.

And a million tiny files would mean a million puts. The uploader packs small ones into one object, and each manifest says where in it the file sits.

### Deleting old blocks {#old-blocks}

A delete is a journal entry like any other, so it's published in order. The blocks go later.

The easy mistake is to delete every block that no published manifest names. Omar's report was one until the evening: sent, but not yet published. So the hospital's leader does the deleting, because it knows which blocks unpublished entries still need.

A replaced block also stays for 30 days, as {{fig:old-blocks}} shows. The clinic may still be reading it. Someone may want yesterday's version back, perhaps because ransomware scrambled the whole folder.

{{figure: old-blocks}}

A file may also go back to bytes it had before, in a block that's waiting to be deleted. Reusing that block takes it off the list. Before it sends a delete, it writes that in the journal, and from then on the block can't be reused. The same bytes go up again under a new name.

What if someone steals the gateway's own login? It may delete a block, but not for good. The store is set to keep anything deleted or overwritten for another 30 days, current blocks included. Only a separate login, kept off site, can change that.

Some blocks have no manifest at all, such as ones a cut-off leader sent. Once a week, the leader lists every stored block, and deletes those that nothing has named for 30 days.

### The whole building is lost {#site-lost}

Say the hospital's server room burns at 18:00 on Monday. The catalog is a clean point to start from. It holds every save up to its counter, and none after. New servers load the names and manifests from it, and fetch blocks as they're opened.

What's lost is everything after the counter. That's the recovery point from step 10. At 18:00 it reads up to 11:30, so we can say exactly what's safe.

The blocks were encrypted before they left the site. So the key has to survive the fire too. Keep it in a key service away from the building, and test that you can read a file with it.

Two things make the loss smaller. A second link, over a mobile network or another company's cable, ends most outages before they grow. Or put one of the three servers in another building nearby, and wait for that one on every save. Then a fire loses nothing we called saved, but every save pays for the longer trip.

### When two sites both write {#two-sites-write}

Now the clinic wants to change files too. If both sites could save the same report during an outage, there'd be two newest versions.

The simplest answer gives each folder one home. Only the home takes saves, and the other site sends its saves there.

The catalog says which site is each folder's home. A home can move, in the order {{fig:folder-homes}} shows. The old home stops taking saves, publishes what it has, and only then hands over.

So a home can't move while its site is cut off. If the building is gone, a person has to decide, and accept what's lost.

{{figure: folder-homes}}

Or let both sites save, and merge later. That suits text notes, which can keep both changes. It doesn't suit "No fracture" against "Small fracture". There, a person has to choose, and one of the two was shown as current when it wasn't.

### Other ways {#other-ways}

One object per file is a fair choice too. Cloud programs can then read files directly, without our catalog, by the names people know. The cost is sending the whole file for each fix, and losing the order between files. Pick it when files are small, or never changed after they're saved.

A gateway can also keep every file on site and use the cloud as a second copy. Every open is then quick, even in an outage. It needs disks for all {{files_total}} on each server.

And some gateways show a disk instead of a folder. That suits databases, which want raw blocks. But the cloud then holds pieces of a disk, and neither the clinic nor a cloud program can read a file from them.
