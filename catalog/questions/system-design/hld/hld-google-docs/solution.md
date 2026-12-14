## The question {#question}

Design a document editor that several people use at once. Your own typing shows straight away, and other people's within a moment. Two people may change the same sentence together, and every screen must end with the same text, with nobody's typing lost.

We'll follow one document the whole way. Ana and Ben plan their team's offsite in a document called Offsite plan, which Ana owns. One line reads "Team lunch at noon." At the same moment, Ben deletes "Team " at the start, and Ana types "Friday " just before "at". {{fig:crossing}} shows the line and the two edits.

{{figure: crossing@case}}

Here's one problem to keep in mind. Later, Ana flies to the offsite and types for two days with no connection. Meanwhile the others make {{missed_ops}}.

When she lands, how does her work join without losing anyone's, and what does it cost? Step 11 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many people edit at once? | About {{peak_sessions}} at peak, two or three to a document. A busy document has up to {{hot_editors}}. |
| How quickly must others see a change? | Your own typing must feel instant. Others should see it within a fraction of a second. |
| Can two people type in the same sentence at once? | Yes, and neither may be blocked. Both changes survive, and every screen ends the same. |
| Can someone edit with no connection? | Yes, for a day or two. When they're back, their work joins without losing anyone's. |
| What history do people need? | Undo of their own typing, a list of past versions, and restoring one. Recent changes say who made them; older ones say which version. |
| Who can see or change a document? | The owner shares it as editor, commenter or viewer, by person or by link. Removing someone works even while their page is open. |
| How large can a document get? | Most are about {{avg_doc_bytes}}. A few reach {{big_doc_chars}}, with {{big_doc_ops}} of history. |

So we're building a shared editor with three promises. Every screen ends with the same text. No edit that anyone has seen is ever lost. And your own typing never waits for the network.

We're not building comments, suggested edits, spreadsheets or search across documents. Formatting, such as bold, comes back in practice. It shifts like typing, though two people setting and clearing bold on the same words need a rule of their own. We run in one region, one group of data centres, for now.

## Step 1: Send each change, not the whole text {#send-edits}

Start with the simplest design that lets Ana and Ben both type.

> Think first: Ana and Ben both have the document open. What should Ana's editor send when she types a word?

Ana's editor is the page in her browser that shows the document and takes her typing. It shows her typing at once, whatever it sends.

The first idea is to save the whole text every few seconds. In {{fig:whole-save}}, Ana fixes the title while Ben adds a paragraph, in the same second. Each save holds the whole text as its sender saw it, so the later one wipes out the other's change.

{{figure: whole-save}}

| Option | Verdict |
|---|---|
| Each editor saves the whole text every few seconds | Breaks: the later save erases the other person's typing |
| Lock a paragraph while someone types in it | Breaks: Ben is blocked from text he can see, and Ana's sleeping laptop can hold the lock |
| Send small edits as they are typed | Our pick |

So the editor sends only what changed. It gathers what Ana types in a short moment into one edit. An edit is a short list of pieces, read along the text from the start: keep some characters, insert some, delete some.

{{figure: edit-steps}}

In {{fig:edit-steps}}, Ana's edit says: keep 11 characters, insert "Friday ", keep the rest. A delete piece carries the text it removes, as Ben's does. So any edit can be turned back later, which undo will need.

The edit travels over a **WebSocket**: one connection that stays open, so the browser and the server can each send at any time. The server, a machine running our code, holds the document's text in memory. It applies each edit, passes it on to Ben, and saves the whole text to a database every few seconds.

This works while one person types at a time. But an edit names its place by a position in the text as its sender saw it. Two edits made at the same moment break that.

## Step 2: Make both screens end the same {#shift-edits}

Go back to the line from the question. Each screen applies its own edit at once, and the other's edit as it was sent.

{{figure: crossing@as-sent}}

Ben's screen deletes "Team ", then inserts "Friday " at 11, which is now inside "noon". His screen reads "lunch at noFriday on." Ana's reads "lunch Friday at noon." Nothing reports an error, and the screens disagree for good.

> Think first: Each screen applied the other's edit as it was sent, and the two screens now differ. Who decides, and how is Ana's insert fixed?

| Option | Verdict |
|---|---|
| Keep the edit that reached the server first, and drop the other | Breaks: Ana's word is lost, and we promised no edit is lost |
| Give every character its own id, and insert after an id, not at a number | Works at a cost: no shifting, but every character carries an id and deleted ones stay; Go deeper weighs it |
| One order on the server, and shift a late edit past the ones it missed | Our pick |

The server puts every edit of the document in one order, and numbers each one. That number is a revision. Each edit carries its base revision: the last revision its editor had when the edit was made.

When an edit arrives on an older base, the server shifts it past every edit stored since. {{fig:server-order}} walks through it.

{{figure: server-order}}

1. Revision 0 is "Team lunch at noon."
2. Ben's delete, base 0, reaches the server first. It becomes revision 1.
3. Ana's insert at 11 arrives next, on the same base. It missed a delete of five characters before it.
4. So the server moves her insert to 6, and stores it as revision 2.
5. Ben applies revision 2, and reads "lunch Friday at noon.", the same as Ana.

{{figure: crossing@agreed}}

On Ana's screen, Ben's delete sits before her word, so it applies just as it came.

This is **operational transform**: shifting an edit past the edits it missed, so every copy of the text ends the same. It needs a rule for every pair of kinds: two inserts, an insert and a delete, or two deletes. Each rule must give the same text in either order, and that keeps the screens equal.

Two inserts at one position go in the server's order. If Ana types inside a stretch Ben deletes, her insert survives, and his delete splits around it. Text they both delete goes once. Agreeing isn't the same as making sense, though: the screens match, but the sentence may read oddly until someone fixes it.

The price is that every edit of a document goes through one server. And here Ben's edit was before Ana's word. Next, it lands after her word, while hers is still on its way.

## Step 3: Keep typing while an edit is on its way {#pending-edit}

The line now reads "lunch Friday at noon.", revision 2. Ana types "Team " back at the start. Ben, at the same moment, changes "noon" to "one".

Ben's edit reaches the server first and becomes revision 3. It comes to Ana while her own edit is still in flight: sent, but not yet confirmed.

Ben's edit says: at 16, replace "noon" with "one". But Ana's screen has five more characters in front. Applied as sent, her screen reads "Team lunch Fridaone noon."

> Think first: Ana's edit hasn't been confirmed yet, and Ben's edit arrives, made without hers. What does her editor do with it?

The editor shifts too. It keeps the edit it sent, waiting, until the server answers with its revision. An edit that arrives meanwhile is shifted past the waiting edit first. Ben's change moves along by five, to 21, and Ana reads "Team lunch Friday at one."

{{figure: waiting-edit}}

The shift runs both ways. Her waiting edit, and anything typed since, are shifted past Ben's as well. Otherwise her edits would still describe the text before his.

Ties follow the server. When both edits insert at the same position, the arriving one goes first. It's already in the server's order and Ana's isn't, so the server will place them the same way.

Then Ana's edit reaches the server, on base 2. It missed revision 3, which is after her word.

So her insert stays at 0 and becomes revision 4. Both screens read "Team lunch Friday at one."

The editor keeps at most one edit in flight. What Ana types meanwhile is joined into one next edit. To **compose** two edits is to join two edits in a row into one edit that does both. When the server answers, the composed edit leaves, based on the revision just confirmed.

The limit matters. A second edit sent early would sit on Ana's text with her first edit in it. No server revision holds that text yet, so the server couldn't tell what it missed.

That costs little. Ana's next edit may wait a round trip, the time for a message to reach the server and the answer to come back. Her screen never waits. Cursors, though, are positions too.

## Step 4: Show where everyone is typing {#cursors}

The line reads "Team lunch Friday at one." Ben's cursor sits just before "one", at 21.

Ana now types "this " before "Friday". Ben's cursor message, sent at the revision before her edit, arrives just after it.

{{figure: cursor-jump@as-sent}}

> Think first: Ben's cursor was sent at an older revision. Where should Ana's editor draw it?

Drawn at 21, Ben's cursor lands inside "Friday" on Ana's screen, since it was taken on a text without "this ".

A cursor is an edit that's never stored. An editor sends its cursor and selection when they move, at most a few times a second. It sends them once none of its own edits is waiting, with their revision, so they sit on a text the server knows.

A receiving editor treats the cursor as an empty insert at that spot. It shifts it past every edit applied since, its own waiting edits included. Ben's cursor shifts past Ana's "this " to 26, just before "one".

{{figure: cursor-jump@moved}}

Who is in the document and where their cursors are is called **presence**. It lives only in the server's memory: an editor joins when it connects and leaves when its connection drops.

Storing cursors would mean a write for every move of something nobody needs a minute later. So the server only passes them on, and a cursor may lag a fraction of a second. So far, though, one server holds every document.

## Step 5: Give each document its own server {#spread-documents}

At peak, {{peak_sessions}} are open. About {{typing_share}} of them are typing at any moment.

Each typing editor sends {{op_rate}}. That's {{peak_ops}} to order.

> Think first: One server orders {{server_ops}}, and we must order {{peak_ops}}. How do we split the work without losing one order per document?

{{fig:edit-load}} draws the two to scale.

{{figure: edit-load}}

| Option | Verdict |
|---|---|
| One bigger server for everything | Breaks: none comes near {{peak_ops}} |
| Any server takes any edit, with a lock per document | Works at a cost: a lock round trip on every edit, and every server loads every document |
| One server per document, found through a directory | Our pick |

Split by document. Each open document is held by exactly one document server, which keeps its text in memory and orders its edits.

Splitting work across machines by a key is **sharding**, and here the key is the document. A placement directory, a small store, says which server holds which document. When someone opens a document nobody holds, the directory picks a server with room.

Editors don't connect to document servers directly. They connect to gateways: servers that hold the live connections and pass each message to the document's server. A load balancer, a machine that spreads new connections out, picks the gateway.

A gateway holds {{gateway_conns}}. We run every server at {{target_util}} busy, leaving room for spikes.

So the open editors need {{gateways}}, and the edits need {{doc_servers}}. Gateways also keep a connection open while its document moves to another server.

The busiest document has {{hot_editors}}, sending {{hot_ops}}. That's only {{hot_share}} of one server, so one server is never too slow for one document.

Its real load is sending each edit to everyone else: {{hot_fanout}}. Spread at random, those editors would sit on most gateways, and sending once per gateway would save little. So the load balancer keeps a busy document's editors on a few gateways. The server sends each edit once to each, and each gateway copies it out.

The catch: if a document's one machine fails, the document stops. And the server still saves the text only every few seconds, so a crash loses what it hasn't saved.

## Step 6: Store each edit before anyone sees it {#log-first}

The server passes Ana's "Friday " to Ben, then crashes before its next save. Restarted, it loads the old text. Ben's screen has "Friday", and the document doesn't.

{{figure: crash-gap@shared-first}}

> Think first: The server crashes just after passing Ana's edit to Ben. How do we make sure no edit someone has seen is lost?

| Option | Verdict |
|---|---|
| Send to others first, store after | Breaks: a crash in between loses an edit Ben already sees |
| Write the whole text to a database on every edit | Works at a cost: a whole document written for a few characters, and no record of who changed what |
| Append each edit to a log, then share it | Our pick |

Saving more often still leaves a gap. Instead, every edit is appended to an edit log before anyone hears of it. The log holds each document's edits in order, each with its revision and its author.

The log keeps every edit on a few machines, each copy a replica. An append counts once a majority of them, more than half, have it. Only then does the server answer Ana and send the edit to Ben, so one replica can fail with nothing lost.

{{figure: crash-gap@stored-first}}

A log that every change goes into before anyone acts on it is a **write-ahead log**. It's the truth now. Step 1's save of the whole text goes, since the text in memory can always be rebuilt from the log. Step 9 brings back full copies, to make that rebuilding fast.

An append takes {{append_ms}}. One at a time, a document gets {{appends_max}}, less than the busiest document's {{hot_ops}}. So each document keeps one append in flight, and the next append carries every edit that waited for it.

Resends need care. If Ana's editor hears nothing back, it sends the edit again, and the first copy may be stored already. So each edit carries its session, the open editor that sent it, and a count that rises by one with each edit. The log keeps the last count stored for each session, and a resend gets the stored revision back.

Ben now waits a few milliseconds of storing. And a crashed server's documents have nobody ordering them until something hands them on.

## Step 7: Hand a document on when its server dies {#move-on-crash}

The server holding Offsite plan dies. Ana keeps typing, and nothing orders her edits.

> Think first: How does the system notice a dead document server, and who takes over its documents?

Gateways could ping the server and each pick a new one, but two might pick different servers, and we'd have two orders again. One place must decide: the directory.

Each document server holds a **lease** in the directory: a hold that lasts {{lease_s}} unless its holder renews it. A server renews its lease every {{renew_s}}. When a lease runs out, the directory hands that server's documents to others.

The lease is per server, not per document. A hold for every open document would mean {{per_doc_renewals}} to the directory. One per server is {{per_server_renewals}}. {{fig:renewals}} draws them to scale.

{{figure: renewals}}

Here's the handover, in order.

1. The server stops renewing, and its lease runs out.
2. The directory gives each of its documents to another server, spread across them.
3. The new server reads the document's log to its end and rebuilds the text.
4. Gateways find the new server in the directory.
5. Every editor resends its waiting edit, with its session and count. An edit already stored is answered, not stored twice.

{{figure: pause@handover}}

The directory must not fail either. It keeps its records on a few machines and acts only when a majority agree, as small coordination stores such as ZooKeeper or etcd do. For now, a document server that can't renew stops ordering on its own.

What we pay is a gap. For up to {{lease_s}}, plus the time to load, a document has no server. Editors keep showing typing, and send it when the new server answers. Presence starts empty, and each editor announces itself again.

## Step 8: Stop a paused server from writing {#paused-server}

A server can pause rather than die, for example while it stops everything to clean up unused memory. Say the server holding Offsite plan pauses with Ana's edit in its hands, for longer than its lease. A new server takes the document and reads the log to its end.

{{figure: pause@two-writers}}

Then the old server wakes, and appends Ana's edit at the next free revision. The log takes it, and Ana gets her answer. But the new server has already read the log, so Ben never gets her edit.

> Think first: The old server wakes up after its lease has run out and keeps writing. What stops it?

| Option | Verdict |
|---|---|
| The old server checks its lease before each write | Breaks: it can pause between the check and the write |
| Wait longer before handing a document on | Breaks: a pause can always be longer than the wait |
| The log refuses an append whose revision is taken | Breaks: the old server's append is at a free revision, after the new server has read |
| A number for each holder, which the log checks on every append | Our pick |

The old server has no way to know it paused, since its own clock says no time passed. So the log must refuse it.

Each time the directory hands a document on, it gives a higher number, called an epoch. Every append carries its writer's epoch and the revision it expects. The log refuses an append whose epoch is older or whose revision is taken.

That shapes the log. It's a replicated store keyed by document and revision, and it keeps each document's epoch. The refusal is a conditional write: the check and the append are one step on the log's machines, so nothing slips between them.

The new server starts by sealing the log. It writes its epoch into the document's log before it reads anything.

{{figure: seal}}

Now either order is safe. Anything the old server stored before the seal, the new server reads. Anything after is refused, and the old server drops the document. Ana's editor, with no answer, resends to the new server.

A number that rises with each new owner, which the store checks so an old owner's writes are refused, is **fencing**. It costs one more number on every append, and one seal write per document moved.

Fencing also relaxes step 7's rule. A server cut off from the directory can keep ordering, since the log refuses it once its documents move. So if the directory goes down, open documents carry on, and only opening a document nobody holds waits.

One cost has crept in since step 6, though. A new server rebuilds the text by reading every edit in the log, from the first.

## Step 9: Open a document with years of edits {#snapshots}

The large document has {{big_doc_ops}} of history. A server replays, or reapplies, about {{replay_rate}}.

So every open, and every handover, waits {{replay_full_s}}.

{{figure: history@log}}

> Think first: Someone opens a document with {{big_doc_ops}} of history. What does the server have to read first?

Keep full copies of the text along the log. A **snapshot** is a full copy of a document's text at one revision.

A snapshot writer, a job of its own, follows the log behind the document servers. After every {{snapshot_every}} of a document, it applies them to the last copy and stores a new one. It keeps them in object storage, which is cheap storage for big files. It also makes a copy when someone names a version, and when the last editor leaves.

{{figure: history@copies}}

Opening, or a handover, now fetches the newest copy and replays the edits after it. While the writer keeps up, that's about {{snapshot_every}}, and replaying them takes about {{replay_snap_ms}}.

A copy can be wrong if the writer has a bug. So now and then, the document server writes a checksum, a short fingerprint of its text, into the log. The writer checks each checksum as it passes that revision, and a copy that fails is rebuilt from the copy before it.

The price is a store of copies beside the log, and those copies also give people their history.

## Step 10: Restore a version, and undo your own typing {#restore-undo}

People asked for undo, a list of past versions, and restoring one.

> Think first: Ana presses undo just after Ben typed. Whose typing goes, and how is it stored?

| Option | Verdict |
|---|---|
| Rewind the log to the old revision | Breaks: it erases everyone's later typing, and screens at later revisions no longer match |
| Undo the last edit in the document | Breaks: Ana presses undo, and Ben's typing disappears |
| Restore and undo as new edits | Our pick |

Never rewrite history. Add an edit.

To restore a version, the server works out one edit that turns today's text into the old copy. It stores that edit as the next revision, with Ana as its author. Everyone gets it like any edit, and it can be undone.

{{figure: restore}}

The list of past versions comes from step 9's copies: the named ones, and the ones made when the last editor leaves. Each shows the authors of the edits since the one before. Viewing one reads the nearest copy and the edits up to it.

Undo works the same way. Ana's editor keeps her own recent edits. To undo, it takes the inverse of her last one: an insert becomes a delete of the same text, and a delete becomes an insert of the text it carried. It shifts that inverse past what others stored since, and sends it as a new edit.

{{figure: undo}}

In {{fig:undo}}, Ana inserts "Friday ". Ben then deletes "Fri". Ana presses undo. The inverse of her insert would delete "Friday ", but shifted past Ben's delete, it removes only "day ", what's left of her word.

Undoing only your own edits, shifted past what others did since, is **selective undo**.

A restore is a big edit in the log, though, and history only grows; Go deeper says how it's thinned. Next, Ana is about to fly, and her editor will have no server to send to.

## Step 11: Bring back two days of offline typing {#offline}

This is the problem from the start. Ana types for two days on a plane. Her editor composes her typing into one edit, which holds up to {{offline_ops}}. Others store {{missed_ops}} meanwhile.

The usual path shifts her edit past each missed edit in turn. Each shift walks, or steps through, her whole edit: {{pair_shifts}}.

At {{transform_rate}}, that's {{naive_merge_s}} of the document's one server. Done in line with the ordering, nobody's edits get through meanwhile.

{{figure: rejoin@pairs}}

> Think first: Ana lands with {{offline_ops}} made on an old revision. Others stored {{missed_ops}} meanwhile. How does her work join, and what does it cost?

| Option | Verdict |
|---|---|
| Her copy replaces the document | Breaks: {{missed_ops}} of other people's work lost |
| Shift her edit past each missed edit in turn | Works at a cost: {{naive_merge_s}} of work, which stalls the document if done in line |
| Compose the missed edits into one, then shift once | Our pick |

First, her editor keeps its base text, its base revision and her typing in the browser's own storage on her laptop. A closed lid or a restart doesn't lose them.

One edit was in flight when she lost the connection, and it may already be stored. So her editor resends it first, with its session and count, and the log stores it once. Everything she typed after it is composed into one edit.

The server composes the edits she missed into one edit too. It joins them in pairs, then joins the pairs, like rounds of a knockout. Each round walks every missed edit once and halves how many are left, so the rounds are few. Then it shifts her edit past that one edit, once.

{{figure: rejoin@joined}}

Her later typing sits on top of the resent edit. So her typing shifts past the missed edits as they look after that edit, never past the edit itself. If that edit was already stored among them, the server joins the edits before it and after it separately, and leaves hers out.

Composing cuts the work to about {{joined_merge_ms}}. The server also works beside the ordering, on a copy, so others keep typing. Only the result enters the order, shifted past the few edits that arrived meanwhile.

Ana catches up the same way: she gets the missed edits as one edit, and her editor shifts both ways, as in step 3.

Her two days are stored as one batch, though: one author entry in the history, and one undo step. If her browser's storage is cleared before she lands, her edits are gone. And while she was away, someone may have changed who can edit.

## Step 12: Take access away from an open editor {#access}

Ana removes Cleo, a contractor, while Cleo has Offsite plan open in a tab. If access is checked only when a page opens, a tab left open all week keeps editing all week.

> Think first: Ana removes Cleo while Cleo has the document open. When does Cleo stop being able to change it?

| Option | Verdict |
|---|---|
| Check only when the document opens | Breaks: Cleo keeps typing until she closes the tab |
| Read the grants on every edit | Works at a cost: a read of the grants for each of {{peak_ops}} |
| A pass, a role check on every message, and a push on change | Our pick |

Access is checked in three places. A document service keeps the grants: who may do what to each document. On open, it checks the person's grant and signs a pass naming the document, the person and the role. Signing adds a code only the document service can make, and anyone can check.

A signed pass like this is an **access token**: a short-lived pass that says who you are and what you may do. Ours lasts {{pass_min}}. The gateway checks its signature, with no database read. Editors fetch a fresh pass before theirs runs out, and the gateway closes any connection whose pass has expired.

The document server checks the role on every message. It reads the grants when it loads the document, and keeps them in memory. A viewer's edit is refused there, whatever the pass says.

{{figure: remove}}

When Ana removes Cleo, the document service pushes the change: it tells the document's server without being asked. The server drops Cleo's session at once, and refuses her if she rejoins. The push is retried until the server confirms it.

If it still never lands, Cleo's pass runs out within {{pass_min}}. The document service signs her no new one, so the gateway closes her connection. The pass is the backstop, the limit that holds when the push fails.

An offline return is checked against the role when it arrives. A removed person's edits aren't stored; their editor offers the text back as their own copy.

That's the last piece, at the price of a push for each change of access and a role check, from memory, on every message.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is one edit on a normal day, end to end.

{{figure: flow-edit}}

The second is opening a document that nobody has open.

{{figure: flow-open}}

And what each part keeps:

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: two edits at once, one order per document, and a server that loses its document. One way to use 50 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope |
| 15 | Steps 1 to 4: small edits, shifting, the waiting edit, cursors |
| 15 | Steps 5 to 8: a server per document, the log, leases, the paused server |
| 10 | Steps 9 to 11: full copies, restore and undo, offline return |
| 5 | Step 12: access while a page is open |

Show the clash on a real line of text, and read out both screens. It makes the case for an order in seconds.

Expect a push on a topic from Go deeper. The usual ones are ids on characters, the log's rate, a dying server, the size of history, a long absence and crowds of readers.

What each level should show:

{{levels}}

## Recap {#recap}

We started with one server and a line of text, and let each case break it.

1. Send small edits, not the whole text.
2. Keep one order per document, and shift each late edit past the ones it missed.
3. The editor shifts both ways around its one edit in flight, and composes the rest.
4. Cursors shift like edits and are never stored.
5. A server per document, found through a directory, behind gateways.
6. Store each edit in a replicated log before anyone sees it.
7. A lease per server hands documents on when one dies.
8. An epoch the log checks refuses a paused server's writes.
9. Full copies make opening fast.
10. Restore and undo are new edits.
11. Offline work joins by composing each side once.
12. Access is checked on every message, and removal is pushed.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### Naming every character instead {#character-ids}

Step 2 named another way: give every character its own id, and say "insert after this id", not "insert at 11". Ids never move, so nothing needs shifting. Structures built this way are called a **CRDT**: copies that merge in any order and still agree.

{{figure: char-ids}}

The cost is what deletes leave behind. Others may still insert after a deleted id, so each deleted character stays as a **tombstone**, a marker to find their place by.

Take the large document, {{big_doc_chars}}. If {{deleted_share}} of what was ever typed was later deleted, it holds {{ever_typed}}, deleted ones included.

Stored one by one at {{crdt_char_bytes}} of id and links each, that's {{crdt_bytes}}: about {{crdt_over_plain}} the plain text. Real libraries store runs of characters typed together under one id, which shrinks this a lot.

Without a server, shifting is hard: every pair of edits must agree in any order, which is easy to get wrong. With one server's order, it's simple. Character ids win when there's no server at all, such as two phones syncing directly.

### Millions of appends a second {#group-commit}

At peak, the log takes {{peak_ops}}. It's split by document into {{log_shards}}, each a part with its own replicas. A shard gathers the appends of a few milliseconds into one write. That's **group commit**: many appends, one write to the disk.

Every {{append_ms}}, each shard writes about {{batch_edits}}. Across all shards, that's {{log_writes}}.

If a shard loses its majority, edits to its documents can't be stored. Editors keep showing typing and resend it once the shard is back. Until then, people see only their own new typing.

### A server dies holding thousands of documents {#server-dies}

Each document server holds about {{docs_per_server}} at peak, {{server_mem}} of text. When one dies, all of them move at once.

The directory spreads them over every other server, not one. Each new holder seals and loads only the documents it's given. Gateways stay up, so connections stay open. Each editor resends its waiting edit after a short random wait, which keeps a crowd from arriving in the same instant.

A dead gateway is simpler. Its editors reconnect through the load balancer to any other gateway. Each resends its waiting edit and asks for the edits after its revision, and a connection that blips does the same.

The same handover moves documents off a server that's too busy.

### Keeping history without keeping everything {#thinning}

A day stores {{day_ops}}, at {{op_bytes}} each: {{log_day}}.

Kept for {{hist_days}}, that's {{log_kept}}, and {{log_stored}} with every replica.

So single edits are kept only for that window, then dropped. The regular copies from the snapshot writer come to {{snap_day}}. After the window, we keep only the copies at version points, in object storage.

{{figure: thinning}}

After the window, authorship is per version: the list says who changed the document between two copies.

### Back after forty days {#long-absence}

If Ana's base revision is older than the window, the single edits she missed are gone. The server can't compose them.

Her editor kept her base text, though. The server works out one edit from it to today's text, and her typing shifts past that once.

Her edit in flight needs care here too. A small table keeps each session's last count and revision for a year, so the server can tell whether that edit was stored.

If it was, today's text holds it, and the server starts from her base text with that edit applied. If not, the edit joins her typing. After more than a year away, her editor offers her text back as her own copy.

What's lost is intent: a moved paragraph looks like a delete and an insert. Her editor shows her which stretches both sides changed, to check.

### Ten thousand people reading live {#many-readers}

A popular document has {{hot_viewers}} reading it live. Sending every edit to every reader is {{viewers_live}}.

{{figure: readers}}

Readers don't need every keystroke. So the document's server sends one batch every {{viewer_batch_s}}, once to each gateway, and each gateway copies it out. From the gateways to the readers, that's {{viewers_batched}}. A new reader loads the newest copy plus the edits after it, without touching the document's server.

### Catching copies that drift apart {#drift}

A bug in a shifting rule could make one screen differ from the server, silently. So now and then, the server sends the checksum of its text at a revision. An editor compares only when it's at that revision with none of its own edits waiting; otherwise its text is meant to differ.

On a mismatch, it reloads the document from the server. It keeps its unsent typing through the reload, and sends it afterwards.

Every editor also counts positions in one agreed unit, since an emoji is two units in some programming languages and one in others.

### Several regions {#regions}

With several regions, each document's server sits in the one nearest most of its editors, and moves when they do. Someone far away has a longer round trip, which step 3 already hides: their typing shows at once, and only the answer comes later.
