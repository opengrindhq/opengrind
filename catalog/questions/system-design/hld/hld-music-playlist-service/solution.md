## The question {#question}

A music app lets people make playlists: songs in an order they choose. A playlist's owner can invite friends to add, move and remove songs with them. Everyone with the playlist open sees each change as it happens. Design the service behind it.

We'll follow one playlist, called Road Trip. Maya owns it. Leo may edit it too. Priya may only look, and she has it open.

Road Trip has four songs: Amber, Breeze, Comet, Dune. In the same second, Maya adds a song called Ember just after Breeze, and Leo adds one called Fable just after Breeze.

{{figure: question}}

Here's the problem to keep in mind. What order are the songs in now? And how do all three phones end up showing the same one? Step 5 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Who can see a playlist, and who can edit it? | A private one is open only to people the owner invites, to edit or just to look. The owner can make it public, and then anyone may look. |
| How fast must an edit reach the other screens? | Within a second or so for people sharing a private playlist. Fans of a public one can be about ten seconds behind. |
| If two people move the same song at once, who wins? | Either is fine, as long as everyone ends up with the same list, and the song is in it once. |
| Can the same song be in a playlist twice? | Yes, if someone adds it twice on purpose. |
| How long can a playlist get? | Up to {{max_songs}}. Most have about a hundred. |
| Can people edit with no signal? | Yes. The edits go in when the phone is back. |

So people create, open and delete playlists, and add, move and remove songs. The owner invites people, and can remove them at any time.

We make three promises. An edit the app says is saved is never lost, and never lands twice. Everyone who has seen the same edits sees the same list. And someone who is removed can't save another edit after that moment.

We're not building the music player or the song catalogue. We store song ids, and another service turns them into titles and covers. Recommended playlists, search and comments are out too.

## The numbers that matter {#numbers}

Three sizes decide the design. They're assumptions, so ask for real ones.

- **{{opens_peak}} at peak.** Opening a playlist must cost less than reading every one of its songs from the database.
- **{{edits_peak}} at peak.** That's few. Each one can be saved with care, one at a time for each playlist.
- **{{max_songs}} in the longest playlist.** Moving one song must not rewrite the whole list.

{{all-numbers}}

## Step 1: Save and open a playlist {#one-list}

Maya makes a playlist and puts the songs in the order she likes. Tomorrow she must find them in that order.

> Think first: Maya makes a playlist and orders her songs. What's the least we can store to bring it back tomorrow, in order?

Start with one server and one database. A playlist is one row. It holds a name, an owner, and the list of song ids in order.

```json
{ "id": "road-trip", "owner": "maya",
  "songs": ["amber", "breeze", "comet", "dune"] }
```

To open the playlist, the server reads that one row. After any change, the phone sends the whole list back, and the server saves it over the old one.

A row for each song would work too, if it also stored the song's place. For one person with one phone, a single list is simpler.

The cost is that every change writes the whole list. That's fine while only Maya edits. Now she wants Leo to add songs too.

## Step 2: Keep both people's changes {#send-edits}

Maya and Leo both have the four songs open. Maya adds Ember at the end. In the same second, Leo moves Dune to the top. Each phone saves its whole list, and Leo's arrives second. His phone never had Ember, so Ember is gone.

{{figure: two-saves@whole-lists}}

> Think first: Maya adds Ember while Leo moves Dune. Both phones save their whole list, and Ember vanishes. What should the phones send instead?

This is a **lost update**: a change that vanishes because someone else saved over it without having seen it. Leo moved one song, and his phone rewrote the whole list.

So send the edit, not the list. Maya's phone sends "add Ember at the end". Leo's sends "move Dune to the top". The server applies each one to the list as it is now, and both survive.

{{figure: two-saves@edits}}

Other fixes work less well here:

- *Merge the two lists on the server.* From two lists alone, it can't tell whether Maya added Ember or Leo removed it.
- *Let one person edit at a time.* Nothing is lost, but everyone else waits.
- *Refuse a save made from an old list.* Nothing is lost, but the phone must load the new list and make its person's change again. For that it needs to know the change, so it may as well send that.

Edits touch one song at a time, so the database now keeps one row for each song in a playlist. Each row stores its place: 1, 2, 3 and so on. For now, one server applies every edit, one after another.

The cost is that the server must understand each kind of edit. And an edit made on an old screen can still point at the wrong song.

## Step 3: Point at a song that may have moved {#entry-ids}

Start again from the four songs. Leo sees Comet in third place and removes it. His phone sends "remove number 3". A moment earlier, Maya added Ember at the top, so number 3 is now Breeze. The server removes Breeze.

{{figure: wrong-song@by-number}}

> Think first: Leo's phone says "remove number 3". By the time it arrives, number 3 is a different song. What should it say?

It should name the song in a way that doesn't change when the list does. So every song added to a playlist gets an **entry id**: a name for that one entry, which it keeps wherever it moves.

The song's own id won't do. The same song may be in the list twice, and then "remove Comet" doesn't say which one.

{{figure: wrong-song@second-try}}

Places are named the same way. Leo's phone never says "move it to number 2". It says "just after Amber", by Amber's entry id:

```json
{ "do": "move", "entry": "d4", "after": "a1" }
```

The phone that adds a song makes its entry id, a long random one. So it can move or remove its own new song before the server has even answered.

What if someone has just removed Amber? We mark its row as removed, and don't erase it. It leaves the screens but keeps its place, so "just after Amber" still means something.

The cost is that removed rows pile up. A nightly job erases those older than {{keep_days}}.

And one thing is still slow: the rows store place numbers, and one move changes many of them.

## Step 4: Move one song in a long list {#order-keys}

A playlist can hold {{max_songs}}. Leo drags the last one to just after the first. Every song in between shifts down by one, so nearly every row is written again, for one drag.

> Think first: Leo drags the last song of a long playlist to just after the first. How can we save that by changing one row?

We only use the numbers to sort. So they may have gaps between them, and they don't have to be whole. Store an order key instead of a place, and sort by it.

Our four songs have keys 1, 2, 3 and 4. To move Dune between Amber and Breeze, give it a key halfway between theirs: 1.5. One row changes, and the others stay as they are.

{{figure: number-line}}

This is **fractional indexing**: each item gets a number to sort by, so a new one always fits between two others. A song added at the end takes the last key plus one. A song put at the top takes the first key minus one.

| Option | Verdict |
|---|---|
| Renumber the songs in between | Works at a cost: fine for a hundred songs, but in the longest list one drag writes thousands of rows |
| Each entry points to the next one | Works at a cost: a move changes three rows, but one bad link loses the rest of the list |
| An order key between its two neighbours | Our pick |

A computer's usual type for fractions, a floating-point number, keeps a fixed number of digits. Halve one gap about fifty times and they run out, so two songs get the same key. So the key is an exact decimal, a type that keeps every digit. Most databases have it, and there's always room between two different keys.

The cost is that keys grow longer when many songs go into one small gap. Go deeper shows the tidy-up. And one thing is still too simple: one server applies every edit, and if it stops, nobody can edit.

## Step 5: Drop two songs into the same gap {#same-gap}

So we run several playlist servers, and any of them may get any edit. That brings back the problem from the start.

The list has keys 1 to 4, and Maya and Leo each add a song after Breeze. Two servers get the two edits. Both look up the gap, from 2 to 3, and both pick 2.5.

{{figure: same-gap@tie}}

Now two songs share a key. Which comes first is a coin toss, so two phones may disagree. And nothing can ever be put between them.

> Think first: Two servers both read the gap between Breeze and Comet, and both pick 2.5. How does the second one find out?

Give each playlist a version number, which goes up by one with every saved edit. Road Trip is at version 41. A server reads the version first, and then the gap. It saves only if the version is still the one it read, so any change after that first read stops the save.

> Know first: a **transaction** is a group of database changes that all happen, or none do.

The check, the song and the new version go into one transaction. Here is Maya's:

```sql
BEGIN;
UPDATE playlists SET version = 42
WHERE id = 'road-trip' AND version = 41;
-- no row changed? Someone else saved first: stop, and read again.
INSERT INTO entries (playlist, entry, song, order_key)
VALUES ('road-trip', 'e5', 'ember', 2.5);
COMMIT;
```

Read {{fig:two-servers}} from the top:

1. Both servers read version 41, then the gap from 2 to 3.
2. Maya's server saves Ember at 2.5, and the version becomes 42.
3. Leo's server tries Fable at 2.5, if the version is still 41. It isn't, so nothing is saved.
4. It reads again: version 42, and a gap that now ends at 2.5. Halfway between 2 and 2.5 is 2.25, so Fable goes there, as version 43.

{{figure: two-servers}}

That answers the question from the start: Amber, Breeze, Fable, Ember, Comet, Dune. Leo sees none of the retry.

{{figure: same-gap@apart}}

This is **optimistic locking**: nobody holds the list while they work, and a save goes in only if nothing changed meanwhile.

| Option | Verdict |
|---|---|
| Put each edit in a transaction, and nothing more | Breaks: at a database's usual setting, both servers can read the gap before either saves |
| Break ties by entry id | Breaks: everyone sees one order, but no key fits between two equal ones for the next song |
| Lock the playlist's row for each edit | Works at a cost: just as safe, but others wait on whichever server holds the lock, and we want the version anyway |
| Save only if the version hasn't moved | Our pick |

Edits to one playlist now happen one after another, whichever servers they reach. So other clashes have plain answers too:

- Two people move the same song: it has one row and one key, so the later move wins, and it's never in two places.
- One moves it, one removes it: it ends up removed, whichever came first.
- Both add a song at one spot: both are kept, and the later one is nearer the song it follows.
- Both add a song to a list with room for one more: the playlist's row also counts its songs, and each save checks the count. The second person is told the list is full.

The cost is that an edit that loses the race is done again. And since one playlist's edits go one at a time, about {{save_ms}} each, a playlist takes about {{edits_one_playlist}}. Friends sharing a list come nowhere near that.

The save is safe now, but the reply can still get lost.

## Step 6: Save a resent edit once {#resend}

Leo's phone sends "add Fable". The server saves it. Then Leo's train enters a tunnel, and the reply never arrives.

His phone can't tell a lost edit from a lost reply. If it gives up, the song may be missing. If it sends again, Fable may be in the list twice.

> Think first: Leo's phone never hears back about his edit. Should it send it again? What could go wrong?

It must send it again, or a truly lost edit stays lost. So the server has to notice a repeat.

The phone gives each edit an id, once, and every resend carries the same one. That's an **idempotency key**: with it, doing a request twice has the effect of doing it once.

The server keeps an edits table, with a row for every saved edit. That row goes into the same transaction as the song and the new version. The table refuses an id it already has for that playlist.

{{figure: resend}}

Only the phone knows that the second request is the first one again, so the phone makes the id.

Moves need an id too, not only adds. If Maya moved the song in between, Leo's repeat would undo her move. And the server can't just skip a song that's already in the list, because adding one twice on purpose is allowed.

Meanwhile, Leo doesn't wait. His phone shows Fable at once, marked as not saved yet. If he makes more edits, the phone sends them one at a time, in order.

"Saved" has to mean it, even if the database's machine dies a moment later. So the database answers only once a second machine has the edit too. Go deeper shows the switch between them.

The cost is a row for every edit, kept for {{keep_days}}. And the server still takes edits from anyone.

## Step 7: Let friends in, and take one out mid-edit {#access}

Maya wants to choose who edits. So we add a members table: one row for each person in a playlist, with their role. That's an **access control list**: a list, kept with a thing, of who may do what with it.

| Role | May |
|---|---|
| Owner | See it, edit it, invite and remove people, make it public or private, delete it |
| Collaborator | See it, and edit the songs |
| Viewer | See it |
| Anyone else | See it, if it's public |

The server looks up the role on every edit, and never trusts the app. An old screen, or a program that calls our servers directly, can send any edit it likes. A role written in a login token, the pass a phone gets when its person logs in, isn't enough either. It would say "collaborator" until the pass runs out, long after Maya removed that person.

One order matters here. The server looks up the edit's id before the role. If Leo's edit was saved and he was then removed, his resend must still hear "saved".

Even so, there's a gap. Nora helped with last year's trip, and can still edit. She removes Amber, and her server checks that she's a collaborator.

At that moment, Maya takes Nora off, and her change is saved first. Then Nora's edit is saved too, though she's out.

> Think first: Nora may edit when her server checks, and may not a moment later when it saves. How do we close that gap?

Checking again just before the save only makes the gap smaller. The check and the save have to be one step, and we already have a way to do that. Let a change of members be an edit like any other: it moves the version, with its own row in the edits table. Then a role read at an old version can't be used to save.

{{figure: last-edit}}

Nora's server read her role at version 43. Maya's change makes it 44, so Nora's save is refused. Her server reads again, and now she has no role.

Her phone puts Amber back, and tells her she can no longer edit Road Trip. The version check from step 5 did all of it.

Making a playlist public or private is an edit too, and so is deleting it. A delete marks the playlist as deleted. Every later open or edit is told that it's gone, and its rows are erased after {{keep_days}}.

The cost is that a change of members makes any edit in flight read again, which is what we want. The list is now right in the database. But nothing tells Priya's screen that it has changed.

## Step 8: Show each edit on every open screen {#live}

Go back a few versions, to Maya's edit. She adds Ember, and it's saved as version 42. Priya has Road Trip open, and should see it within a second or so.

> Think first: Maya adds a song while Priya has the playlist open. How does her phone find out?

Every phone could ask "anything new?" every couple of seconds. At peak, {{open_screens}} have a playlist on screen. That's {{poll_rate}}, to hear about {{edits_peak}}. Nearly every answer is "no", and one database does only {{db_lookups}}.

{{figure: poll-load}}

So push instead. While a playlist is on screen, the phone keeps a connection open to a live server, whose job is to pass edits on. It first checks that this person may see the playlist.

But Maya's edit is saved by a playlist server, which doesn't know which live server Priya is connected to. So they meet in the middle, on a channel for each playlist. A channel is a named place where servers send messages, and others listen for them:

1. After saving, the playlist server publishes the edit once, on Road Trip's channel.
2. Every live server with Road Trip open listens to that channel.
3. Each one passes the edit to its phones.

{{figure: live-push}}

This is **publish-subscribe**: one sender, and everyone who listens gets the message. Redis, a store that keeps its data in memory, has channels like this.

The message holds the edit as it was saved, not the list: version 42, entry e5, Ember, key 2.5. The key matters. It's the one the server chose, so every phone sorts by the same keys and shows the same order. It's sent as text and sorted as an exact decimal, because a phone's ordinary numbers would round a long one.

A change of members goes out the same way. When it takes someone off, the live servers close the list on that person's screens. When a public list turns private, they close it for everyone who isn't a member.

The cost is a separate set of servers that do little but hold connections for {{open_screens}}. And the channel keeps nothing. A message can be lost, and the phone never knows.

## Step 9: Fill in the edits a phone missed {#catch-up}

Priya's phone shows version 42. Leo adds Fable, version 43, but the channel drops that message on its way to her live server. Her own connection is fine, so nothing looks wrong. Then version 44 arrives: the edit that took Nora off.

If the phone just carries on, Priya's list has no Fable.

{{figure: missing-number@hole}}

> Think first: Priya's phone is at version 42, and the next message it gets says 44. What should it do?

A phone at 42 that receives 44 has missed one. So it holds on to 44, and asks a playlist server what came after 42. Perhaps 43 is only late. The phone can't tell late from lost, so it asks either way.

{{figure: missing-number@filled}}

The server checks that Priya may still see the list, and reads the answer from the edits table: 43 and 44. The phone applies them in order. Sending only what changed since a version is called **delta sync**.

A phone that connects says which version it has. The live server starts listening, and then reads the current version and the person's role. If the version has moved, the phone asks the same question. If it's hundreds of edits behind, or was away for longer than the edits are kept, it loads the whole playlist instead.

What if the very last edit was the one lost? Then no later number comes to show the hole.

So every {{check_every}}, each live server compares its playlists' versions with the database. If one has moved on, it reads the missing edits and passes them to its phones. In all, that's at most {{check_rows}}. It's a third of what one database does, so we'll count it in step 10.

The same check catches a lost change of members, so Nora's open screen closes even then.

The cost is that a lost last edit can stay hidden for up to {{check_every}}.

Sharing now works. But every open still reads every song.

## Step 10: Open a playlist without reading every row {#ready-copy}

We get {{opens_peak}}, and each one reads about a hundred rows. One database serves about {{db_opens}} like that. And most of those lists haven't changed since the last person opened them.

{{figure: open-load}}

> Think first: Most opens want a list that hasn't changed. How do we keep a ready copy that is never the old one?

Keep each finished list in a **cache**, a fast store in memory. It must never give out an old list, so the usual way is to delete the cached copy on every edit. That nearly works.

{{figure: old-copy}}

In {{fig:old-copy}}, a slow server reads version 44 and stalls. Leo's edit makes version 45, and his server deletes the copy. Then the slow one wakes, and saves its old list. Everyone gets that list until the next edit, or until it expires.

The trouble is one name for two different lists. So put the version in the name: "Road Trip, version 45". That's a **versioned cache key**, and an open now takes two steps:

1. Read two small rows from the database: the playlist's, with its version, and this person's role.
2. Take the copy with that version from the cache.

{{figure: two-copies}}

Version 44 is finished, so its copy can never go out of date. The old list goes in under 44, and nobody asks for 44 any more. Old copies expire within a day.

On a miss, the server reads the rows and the version as they stood at one moment. It saves the copy under that version. If many people miss the same list at once, one request reads the rows, and the rest wait for it.

The role is never cached with the songs. If it were, Nora could go on opening a private list after Maya removed her.

Could we add read copies of the database instead? At {{db_opens}} each, it would take at least {{open_copies}}, and a copy that lags would hide the song Leo just added.

The cost is that every open still reads two small rows, and the live server reads them again when the phone connects. With the version checks from step 9, that's {{all_lookups}}. One database does {{db_lookups}}.

So one isn't enough. We spread the playlists over {{databases}}, and each does {{each_lookups}}. That leaves room for a bad day. Everything about one playlist stays on one of them, so no earlier step changes.

That works while opens are spread over millions of playlists. What if they all want one?

## Step 11: Open one playlist for millions of fans {#front-page}

Maya makes Road Trip public, as version 46. The app puts it on its front page, and sends an alert to its fans. Now {{fan_opens}} arrive for this one playlist, and every one reads the same small row. One database does {{db_lookups}}.

{{figure: many-fans@before}}

> Think first: Millions of fans open the same playlist in one minute, and all of them read the same row. What can we do for a public playlist that we couldn't for a private one?

More databases don't help, since Road Trip lives on one of them.

A public playlist gives every fan the same answer, and nobody's role needs checking. So servers near the fans can give that answer. That's a **CDN**: servers in many cities that keep copies, and answer the people near them.

Each CDN server keeps two things for Road Trip:

- **Its current version,** for {{pointer_s}}.
- **That version's songs,** for {{songs_s}}.

{{figure: many-fans@after}}

When a copy runs out, a thousand fans may ask at once. The CDN server sends us one request, and the rest wait for its answer. Most CDNs can do this, but it may have to be switched on.

So our servers get about {{cdn_asks}} about the version, and now and then one for the songs. More fans make the CDN's bill larger, but not our database's work.

A fan's phone holds no live connection. While the list is on screen, it asks the CDN for the version every {{pointer_s}}. In step 8, asking again and again was a waste, because each question reached our own servers. Here the CDN answers from a copy.

People Maya invited have Road Trip in their own list of playlists. Their app still opens it from our servers, with live edits.

The cost is that a fan can see a list that's up to {{fan_lag_s}} old: {{pointer_s}} on the CDN, and {{pointer_s}} until the phone asks again. That's what we agreed.

Privacy needs care too. Suppose Maya makes the list private again.

{{figure: going-private}}

If the message to the CDN is lost or late, the version copy still runs out in {{pointer_s}}, and our servers refuse to give another. But someone who kept the address of the songs could go on fetching them for up to {{songs_s}}. A version's songs never change, so their copy is never wrong. It has a time limit only for this case.

If our servers don't answer at all, the CDN may keep giving out its version copy, but only until that copy is {{songs_s}} old. So {{songs_s}} is the worst case, even in an outage.

Deleting a public playlist works the same way. A private playlist never goes to the CDN.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is an ordinary edit. We're back while Road Trip is private and at version 44, and Leo moves Dune to just after Amber.

{{figure: flow-edit}}

The list now reads Amber, Dune, Breeze, Fable, Ember, Comet, on every phone. If the server dies just after the save, the edit is safe, and the live servers find it at their next check.

The second is Priya opening the same playlist, a moment later.

{{figure: flow-open}}

Here's what each part stores. Only the first four are the truth. The other two can be thrown away and made again.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: two edits at once, a removed collaborator, and one very popular playlist.

| Minutes | What to cover |
|---|---|
| 5 | Scope: who sees, who edits, how fresh, and what happens on a clash |
| 8 | Steps 1 to 3: a saved list, edits in place of lists, and entries with names |
| 12 | Steps 4 to 6: the order, two servers in one gap, and a resent edit |
| 10 | Steps 7 to 9: who may edit, live screens, and missed edits |
| 10 | Steps 10 and 11: ready copies, and a playlist with millions of fans |

Expect a push on one of these. Each is answered under Go deeper.

- A hundred songs go into the same gap. What happens to the keys?
- Fifty guests at a party add songs at once.
- The database machine dies just after it said "saved".
- Someone edits for a whole flight, then lands.
- Why not a data structure that merges by itself?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one saved list, and let two people share it. Each fix lives somewhere on the final map.

1. Two saves at once lost a song, so phones send edits, not lists.
2. Places shift, so an edit names an entry by its id.
3. A move changes one key, halfway between two others.
4. A version for each playlist makes its edits happen one after another. It also stops a removed friend.
5. An id for each edit means a resend is saved once.
6. Edits are pushed to open screens. A missing version number shows what was lost.
7. A cached copy has the version in its name, so it's never the wrong list.
8. For a public list, servers near the fans give the answer.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

Read these once the core makes sense.

### When order keys grow long {#long-keys}

Someone keeps adding songs just after Breeze, each halfway between Breeze and the one before.

{{figure: long-keys}}

Every halving adds one digit. When a key would pass {{key_digits}} after the point, the server tidies up. It gives the playlist's entries the keys 1, 2, 3 and so on, in their present order.

Removed entries get new keys too, or "just after" one of them would lose its place.

That's one ordinary edit, with one new version. Its row in the edits table keeps the old keys. The entries keep their ids, so a waiting "just after Breeze" still works. Phones that get this edit load the list again.

To find the middle, add the two keys and multiply by 0.5. Dividing may round, and a rounded key can land on its neighbour. When Leo adds a whole album, spread its songs evenly over the gap, so ten songs cost two digits and not ten.

### A party where everyone adds songs at once {#party}

At a party, {{party_people}} each add a song in the same moment. One save goes in, and the rest are refused and try again. Then one more goes in, and so on. Most of the work is thrown away.

Two changes fix it. After a refused save, a server waits a short random time before it tries again. After three refusals, it locks the playlist's row, so the edits line up, and each is done once.

At {{save_ms}} each, the last guest waits at least {{party_wait}}, plus the refused tries before the lock. Nobody watches that wait, since each phone shows its own song at once.

Each person also gets a limit, so one faulty phone can't fill the line.

### When a machine fails {#failover}

**A database.** Each one has two **standbys**, machines with their own copy, ready to take over.

{{figure: failover}}

Leo hears "saved" once either standby has his edit, so one slow standby doesn't stop every save. If the database answered first and copied later, a crash in between would lose his edit. Worse, a standby at version 44 would give the number 45 to a different one.

The old machine may only look dead, and one standby's answer is enough for it to say "saved". So the switch has an order:

1. Both standbys stop taking copies from the old machine. Now it can't tell anyone "saved".
2. They compare their latest edits, and the one that's ahead takes over.
3. The old machine comes back later as a standby, with a fresh copy.

What if one standby can't be reached? It may hold an edit the other lacks, and may still be answering the old machine. So we wait for it, and that database's playlists can't be edited until then.

A normal switch takes about half a minute. Edits wait on people's phones, marked as not saved yet, and opening a playlist shows the phone's own last copy. Fans see the CDN's, for at most {{songs_s}}. After that, new fans are asked to try again.

**A live server.** It holds about {{live_phones}}. If they all came back in the same second, each reading two small rows, they'd need more than a whole database does. So each phone waits a random time, up to {{rejoin_s}}, which spreads them to about {{rejoin_rate}}. Until then its list may be a little old.

**A channel machine.** Each has a spare. The live servers notice the broken connection, and listen on the spare. An edit saved in between isn't lost, but only the usual check finds it, so other screens can get it {{check_every}} late.

**A cache machine.** The copies are spread over {{cache_machines}}, so losing one makes about {{cache_lost}} miss. That's {{miss_rows}} to read from the databases, on top of their lookups. Each is then about {{busy_after}} busy, and it falls as the lists go back into the cache.

If the whole cache is lost, the servers let only as many opens read the rows as the databases can take. The other phones show their last copy meanwhile.

### Splitting the database {#shards}

It wasn't size that made us split. All the playlists' songs come to about {{stored_bytes}}, which fits on one machine. It was the {{all_lookups}} from step 10.

Each of the {{databases}} is called a **shard**. The playlist's id decides which one it lives on. When opens grow, we add a shard and move some playlists to it.

{{figure: shards}}

Everything about one playlist stays together: its entries, edits, members and version. So an edit is still one transaction on one machine, and nothing in steps 5 to 7 changes.

One screen gets harder: "my playlists". Leo's are now on many machines. So keep a second list, stored by person. A small job reads each change of members from the edits table, and copies it there a moment later. Opening a playlist still checks the members table.

### Editing on a plane {#offline}

Leo edits for six hours with no signal. His phone queues each edit, with its id, and shows the result at once. When he lands, it sends them one at a time, in order.

Each one is applied to the list as it is now:

- Maya removed a song he moved: it stays removed.
- Maya removed the song he placed one after: its row still holds the place, so his song goes there.
- Maya took him off: the server refuses the edits, and his phone says so. It offers to save his version as a list of his own.

A phone could also come back after months. By then the edits table may have forgotten its ids, so a repeat would look new.

So each edit also says which version its maker had seen. If any edit after that version has been erased, the server refuses, and the phone asks Leo what to do. A list nobody has touched since is fine, however old.

### Undo, and a friend who removes everything {#undo}

Undo is a new edit. To undo a remove, the phone sends "bring entry c3 back". The row is still there with its key, so Comet returns to its old place.

For this to work, a gap must count removed entries too. Otherwise a new song could have taken Comet's key.

What if Nora removed all the songs just before Maya took her off? The edits table holds every change, in order, with what was there before: "d4, from 4 to 1.5". So the server can go back through them to the list at any version that's still kept.

"Go back to version 43" is then saved as one new edit, which can itself be undone.

Everyone's later edits go too, so the app shows Maya the list first, and asks.

A deleted playlist can be brought back the same way, until its rows are erased.

### Invite links, and leaving {#invites}

Maya can invite people by name, or share a link with a long random secret in it. Opening the link adds a row to the members table, which is an edit like any other.

A link gets forwarded, and everyone it reaches can join. So it runs out after a few days, Maya can turn it off, and she sees who joined.

Leaving is the same edit as being removed, made by the person themselves. An owner first hands the playlist to someone else, or deletes it.

No design can take back what a removed viewer has already seen.

### Other ways {#other-ways}

**One stored list, with a version check.** Keep the songs in one row, as in step 1, and save only if the version hasn't moved. A list of a hundred songs is a few kilobytes, so writing it again is cheap. Edits still name entries by id.

With a limit of a few hundred songs, this is simpler than ours, and a good answer. At {{max_songs}}, every small edit rewrites a very long row.

**A conflict-free replicated data type (CRDT).** Here each edit carries enough to be applied in any order, and every phone still ends with the same list. It suits phones that sync with each other directly. But each phone carries the merge rules. And "Nora is out from now on" needs someone to say what came first, which our server already does.

**Operational transformation.** The server changes each edit to fit the ones before it. Text editors use it, because letters are named by position. Our entries have ids, so there's nothing to change.
