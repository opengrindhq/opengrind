## The question {#question}

Ravi posts a photo of a garden party, and tags his friend Mina in it. Now her name sits on her face, for whoever opens the photo. Mina didn't write that tag. It's Friday, 22:40, and she's asleep.

{{figure: question}}

Design the feature: tagging friends, telling them, letting them take a tag off, and suggesting names for faces, without breaking anyone's privacy settings.

Saving a tag is easy. The hard part is that two people have a say in it. Ravi's photo is for his friends. Mina lets only her friends see tags of her.

Omar is a friend of Ravi's, and he's also Mina's manager. When Omar opens the photo, should he see her name? Step 2 answers that.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Who can tag whom? | The person who posted the photo tags their own friends in it. Friends tagging in your photo can come later. |
| Who can see a photo? | Whoever posted it chooses: everyone, or their friends. That part exists already. |
| What can a tagged person control? | Who sees tags of them: everyone, their friends, or only them. And whether a tag needs their yes first. |
| Does a tag show the photo to the tagged person's friends too? | No. A tag never lets anyone see a photo they couldn't see before. |
| When someone removes a tag, how fast must it go? | Once their phone says "Removed", nobody who then opens the photo sees it. |
| Can a suggested face become a tag by itself? | No. The person tagging always confirms it. |

So we're building four things:

- Tag a friend at a spot in a photo.
- Tell the tagged person, who can take the tag off, or ask to say yes first.
- List the photos a person is tagged in.
- Suggest names for the faces in a photo.

It must also keep three promises. A name never reaches a viewer that the tagged person's setting leaves out, and if we can't check, we leave it out. Notices arrive within seconds, and none is quietly lost. And names never hold up a photo: they can appear a moment after it.

We're not building the photos themselves. A photo service already stores them, and decides who may open each one. A friends service already knows who is whose friend. We also don't train the model that reads faces.

## The numbers that matter {#numbers}

Three numbers shape the design.

At peak, people open {{page_loads}}, with {{page_photos}} on each.

Every photo asks for its tags, so that's {{photo_lookups}}. One database answers about {{db_reads}}, so tags must be read from memory.

People add {{tags_day}} a day. Five years of them take {{tags_bytes}}, so one database can't hold them all.

The app has {{members}}. Compare one face with all of them, and even a very good model finds {{wrong_everyone}}. So a face is compared with the poster's friends only.

These rest on assumptions, listed here with the sums.

{{all-numbers}}

## Step 1: Tag a friend in a photo {#tag-row}

Ravi taps Mina's face and types her name. From then on, everyone who opens the photo should see it there. Nothing stores that yet.

> Think first: Ravi tags Mina in his photo. What's the least we need to store, and what makes one tag different from another?

Keep one row per tag, in a table of its own. The row says which photo it is, who is in it, who tagged them, and where.

```sql
CREATE TABLE tags (
  photo      bigint, -- the photo's id, a whole number
  person     bigint,
  tagged_by  bigint,
  x          real,   -- how far across, as a share of the width
  y          real,   -- how far down, as a share of the height
  PRIMARY KEY (photo, person)
);
```

{{figure: tag-table}}

In {{fig:tag-table}}, the spot is saved as a share of the width and the height. So it lands on the same face on a small phone and on a wide screen.

A table's key is what tells one row from another. Ours is a **composite key**: two columns together, the photo and the person. So Mina is in a photo once. If Ravi's phone loses the reply and sends the request again, it finds the row that's already there.

| Option | Verdict |
|---|---|
| Write the names into the photo's caption | Breaks: it's only text, so there's no person to tell, and no tag for Mina to remove |
| Keep a list of tags inside the photo's own row | Works at a cost: every change to a tag rewrites Ravi's row, and Mina's photos are hard to find |
| One row per tag, keyed by photo and person | Our pick |

The server that takes these requests is the tag service. It refuses any tag that isn't from the person who posted the photo, about one of their friends. The photo service tells it who posted, and the friends service tells it who is a friend.

The cost is a second read for each photo opened, for its tags. And for now, everyone who sees the photo sees Mina's name. That includes Omar, her manager.

## Step 2: Decide who sees the name {#who-sees}

Omar is Ravi's friend, so he may see the photo. But Mina shows tags of her to her friends only, and Omar isn't one. Right now, he sees her name anyway.

> Think first: Omar is Ravi's friend but not Mina's. What should he see when he opens the photo, and when do we decide that?

Two people have a say, so the server asks two questions, in order.

1. May this viewer see the photo? That's Ravi's choice.
2. May this viewer see tags of Mina? That's hers.

The name shows only if both say yes. Try it on four people who open the photo. Each row says whose friend one of them is.

{{figure: viewer-grid}}

Look at Lena in {{fig:viewer-grid}}. Her friend is in the photo, but Ravi never shared it with her, so she sees nothing. So a tag can hide a name, but it can never open a photo.

This check is called **authorization**: deciding what one viewer is allowed to see. The question is when to make it.

| Option | Verdict |
|---|---|
| Send every tag, and let the app hide some | Breaks: Mina's name is already on Omar's phone, where he can read it |
| When Ravi tags, save the list of people who may see it | Works at a cost: each new setting or lost friendship means rewriting old tags |
| Check on the server each time the photo is opened | Our pick |

We check on every view, from the settings and friendships as they are now. A hidden name is left out of the answer, with no "1 hidden" to tell Omar that someone shut him out. If a question can't be answered in time, the name stays out too.

Ravi and Mina always see the tag themselves, so either can remove it. Mina may lose sight of the photo later, if Ravi changes who can see it. So she can also remove a tag from her own list of tags, without opening the photo.

The cost: each name shown now needs the tag, Mina's setting, and whether the viewer is her friend. And we hide the name, not the face. Omar can still recognise her.

Mina's setting now holds. But she has no idea that Ravi tagged her.

## Step 3: Tell Mina she's been tagged {#tell-her}

A push service can already reach Mina's phone. The obvious way is to save the tag, then ask that service to tell her. But what if our server stops between the two? Mina is tagged, and she'll never be told.

{{figure: notice-gap}}

> Think first: The server saves the tag, then crashes before it sends Mina's notice. How do we make sure she still hears?

Save the notice with the tag. A database can save a group of writes together, so that either all of them are kept or none is. That's a transaction. In one transaction, the tag service writes the tag, and a note that says "tell Mina".

The table of notes is an **outbox**: work saved together with the change that caused it.

{{figure: notice-gap-again}}

An outbox worker is a small program that reads the notes. It takes one, checks that Ravi hasn't taken the tag off meanwhile, and hands the message to the push service. Then it marks the note done.

In {{fig:notice-gap-again}}, the server stops at the same moment as before, but the note is already saved. If a worker stops half way, another one takes the note.

People often put a queue here instead: a waiting line of messages that workers read. But saving the tag and then putting a message on the queue leaves the same gap, one step along.

The cost is that a push can go out twice. That happens when a worker stops after sending, and before marking the note done. Mina's list of notices in the app still shows it once, because it's keyed by the tag. A repeated push is a small nuisance, but a missing one is a tag she never hears of.

On Saturday at 8:05, Mina wakes up and sees the notice. She wants the tag gone.

## Step 4: Remove a tag so it stays removed {#stay-removed}

Mina taps "Remove", and we delete the row. Ravi sees that the tag is gone, thinks it's a glitch, and tags her again. Her answer lasted a minute.

> Think first: Mina removes the tag. A minute later Ravi tags her again. What should our table have remembered?

It should have remembered that she said no. So keep the row, and mark it "removed by Mina" in a new column, its state.

{{figure: tag-again}}

A row kept to say that something was taken away is called a **tombstone**. Its key is still taken, so in {{fig:tag-again}} Ravi's second try finds that row and is refused. His phone says "Mina can't be tagged in this photo".

Who removed the tag matters. If Ravi took it off himself, he may put it back. If Mina did, he can't. So tagging becomes one careful write.

```sql
-- Ravi tags Mina: a new row, or his own removed one brought back
INSERT INTO tags (photo, person, tagged_by, x, y, state)
VALUES (:photo, :mina, :ravi, 0.62, 0.35, 'shown')
ON CONFLICT (photo, person) DO UPDATE
  SET state = 'shown', x = EXCLUDED.x, y = EXCLUDED.y
  WHERE tags.state = 'removed by Ravi';
```

The `WHERE` line lets Ravi bring back only a tag that he took off himself. If no row changed, the service reads the row to see why. Either the tag is already up, or Mina said no.

Mina's own no works from any state. Say Ravi takes the tag off a second before she does. Her tap finds "removed by Ravi", and still changes it to "removed by Mina". Otherwise her no would be lost, and Ravi could tag her again.

In each write, the database finds the row and changes it in one step. So two taps at the same moment happen one after the other.

The cost is a small row for each no, kept as long as the photo exists. Ravi also learns that Mina said no. Her answer is for this one photo. Stopping him everywhere is a bigger choice: Go deeper covers blocking.

The tag went up at 22:40 and came off at 8:05. All night, friends of both Ravi and Mina, such as Jo, saw her name.

## Step 5: Let Mina approve tags first {#ask-first}

Removing a tag only works after the fact. Her name was up the whole night.

> Think first: Mina is asleep, and the tag is up all night. What could she have chosen in advance?

She could have asked to be asked first. Give her that choice in her settings.

{{figure: tag-night}}

With it on, a new tag of her starts as "waiting". Only she and Ravi can see it, and her notice asks a question: "Ravi wants to tag you. Is that OK?"

Her yes makes it "shown". Her no makes it "removed by Mina". For everyone who hasn't turned this on, a tag starts as "shown", as before.

So a tag now has a few states, with a few allowed moves between them. That's a **state machine**.

{{figure: tag-states}}

Each move in {{fig:tag-states}} names the state it starts from. The database makes the move only if the tag is still in that state.

Say Mina taps yes just as Ravi takes the tag off, and his tap lands first. Her yes says "from waiting", finds "removed by Ravi", and changes nothing. Her phone says "Ravi removed this tag". Only her no works from any state.

The check from step 2 gains one line in front. A waiting tag goes to Mina and Ravi only. For anyone else, only a shown tag gets as far as the two questions.

A waiting tag may never get an answer. So once a day, an outbox worker moves tags that have waited {{waiting_days}} to "expired". The length is our choice, and nothing else depends on it.

After that, or after taking his own tag off, Ravi may tag her again. The second try needs her yes too. So the end of step 4's write changes:

```sql
-- :state is now 'waiting' if she asks first, and 'shown' if she doesn't
ON CONFLICT (photo, person) DO UPDATE
  SET state = EXCLUDED.state, x = EXCLUDED.x, y = EXCLUDED.y
  WHERE tags.state IN ('removed by Ravi', 'expired');
```

A second try mustn't make her phone buzz every day. So the row remembers that she was told, and the tag goes back to the top of her notices in the app, with no second push.

Asking first costs Ravi a wait. So it's a choice, off until someone turns it on: many people want their friends to see tags straight away.

The rules are done, and one database holds every tag. Now everyone opens the app.

## Step 6: Check tags for millions of photos a second {#keep-facts}

Every photo on every page asks for its tags. That's {{photo_lookups}} at peak, and one database answers about {{db_reads}}.

> Think first: We need {{photo_lookups}}, and one database gives {{db_reads}}. What can we keep in memory that's right for every viewer?

{{figure: lookup-load@gap}}

A **cache** is a store in memory that keeps things ready, such as Redis. The question is what to put in it.

| Option | Verdict |
|---|---|
| Add read copies of the database | Works at a cost: {{read_copies}}, each of them a full one that gets every change a moment late, to serve the same few rows |
| Keep the finished answer for each viewer and photo | Works at a cost: an entry for each pair is rarely read twice, and one new setting makes thousands of them wrong |
| Keep the facts, and work out the answer on every view | Our pick |

Look at what the check needs. A photo's tags are the same whoever is looking. So is Mina's setting. One copy of each serves Jo, Omar and everyone else.

{{figure: facts-and-answers}}

The answer is different for each viewer, so in {{fig:facts-and-answers}} we work it out each time and never keep it. When Mina changes her setting, one entry changes, and every later answer is right.

The third fact is who is whose friend. The friends service has it, in a cache of its own. We ask it once for all the names on a page.

Two details keep the database quiet. A photo with no tags gets an empty entry, or every view of it would go to the database to find nothing. And an entry goes only when nobody has read it for a day, so it stays as long as people keep reading it.

We assume {{miss_share}} of lookups still miss. That's {{cache_misses}}, which one database can take.

The cost is that the check runs for every name on every page: a few comparisons in memory. If the facts don't arrive in time, the photo shows without names.

But now there are two copies of every tag, and Mina's removal changes only one.

## Step 7: Make a removal reach every copy {#removed-now}

Mina's phone says "Removed". Jo opens the photo a second later. The copy in the cache still has Mina's name, so Jo sees it.

> Think first: Mina removes the tag, but a copy in memory still names her. What must happen before her phone may say "Removed"?

The copy must change too. Taking an old copy out of use once the real thing has changed is **cache invalidation**.

Waiting for the entry to run out won't do: it stays as long as people keep reading it.

Deleting it looks like enough. {{fig:late-reader}} shows why it isn't. Jo's request missed the cache, loaded the old tags from the database, and then stalled. Mina's removal deletes an entry that isn't there. When Jo's request wakes up, it puts the old tags into the cache, with Mina's name.

{{figure: late-reader}}

So give each photo's tag list a version, a number that goes up by one with every change. The steps of a removal are then:

1. In one transaction, save the removed tag, the new version 8, and a note in the outbox.
2. Write the new list into the cache, with version 8.
3. Tell her phone "Removed".

{{figure: late-reader-again}}

The cache takes a list only if its version is higher than the one it holds, and it compares and writes in one step. So when Jo's request offers version 7, the cache holds 8 and refuses it. That one page may still show the name, since it began before the removal. The next one won't.

This works as long as the cache still holds version 8. A cache that has just restarted is empty, and would take version 7. "When a machine is lost", under Go deeper, closes that gap.

On a miss, a reader loads from the main database, never from a copy that may be behind. Mina's setting has a version too, and changes in the same way. And the app never keeps names from an earlier view: it asks again each time a photo is opened.

The cost is that a removal waits for two writes. If the cache can't be reached, her phone says "Removing", and an outbox worker keeps trying until it's done. We also can't take back a page that's already open on Jo's phone.

One photo's tags are now safe and quick to read. But all the tags together are too many for one database.

## Step 8: Split the tags by photo {#split-tags}

We never delete a row while its photo exists, so the table only grows. Five years of tags are {{tags_bytes}}. One database holds about {{db_holds}} with room to spare.

> Think first: Five years of tags don't fit in one database. Which tags should sit together?

{{figure: tag-sizes}}

Cut the table into parts. Each part is a **shard**, and lives in a database of its own. Five years take {{tag_dbs}}. The rule that sends a tag to its shard decides which questions stay cheap.

| Option | Verdict |
|---|---|
| Split by the tagged person | Breaks: opening one photo would ask every shard, because the photo doesn't know who's in it |
| Split by date | Works at a cost: people mostly open today's photos, so one shard does most of the work |
| Split by photo | Our pick |

The photo's id picks the shard. So one photo's tags all sit in one place, as {{fig:two-orders}} shows, and a cache miss still asks one database.

{{figure: two-orders@by-photo}}

Each shard has its own outbox, so a tag, its photo's version and its note are still saved in one transaction. The outbox workers read every shard's notes.

Settings aren't about a photo. They stay in one database of their own, with a small row for each person, and an outbox beside them.

Does splitting replace the cache? No. Even {{tag_dbs}} together answer far fewer reads than the pages ask for.

The cost is any question that isn't about one photo. Mina's own tags are now spread over every shard.

## Step 9: List every photo Mina is in {#her-photos}

Jo opens Mina's profile, to see the photos that Mina is tagged in. No shard has them all.

> Think first: Tags are split by photo, over many databases. Jo opens Mina's profile. How do we find the photos Mina is in?

Keep a second table, split by person. For Mina, it holds the ids of the photos she's in, newest first. We call it her photo list. A table like this, which only says where to find rows of another, is a **secondary index**.

{{figure: two-orders}}

| Option | Verdict |
|---|---|
| An index by person inside each shard | Works at a cost: fine on one database, but now each profile opened asks every shard |
| A second table by person, filled from the outbox | Our pick |

The outbox workers fill it, usually a second or so behind. Notes can arrive twice, or out of order. So each line on the list keeps the photo's version, and a change is applied only if its version is newer. A photo that Mina leaves stays on the list as "off", so a late "add" can't bring it back.

When Mina opens the list herself, a photo she can no longer see is a line without its picture: just Ravi's name, and "Remove".

The list says where to look. It never says who may look. When Jo opens Mina's photos, we read some ids, then ask the same two questions about each photo.

{{figure: pointer-check}}

In {{fig:pointer-check}}, the garden party is still on the list, because the outbox hasn't caught up. The check finds the tag removed, so Jo doesn't see it. The book club photo is for other people's friends, so it stays hidden too.

A list that's behind can miss a photo for a moment. It can't leak one.

The cost: each tag is stored twice. And some ids may be hidden from Jo, so we read further until her page is full, up to a limit for one request.

Everything works now. But Ravi has forty photos from the party, and he's typing each name.

## Step 10: Suggest a name for a face {#name-faces}

Ravi would rather tap "yes" forty times than type. The app should offer "Is this Mina?" by itself.

> Think first: There's a face in Ravi's photo, and the app may know whose it is. Which faces should we compare it with, and what do we do with a match?

Each new photo goes onto a queue, a waiting line that workers read. A face worker takes it and finds the faces. A model turns each face into a **face embedding**: a list of numbers. Two pictures of the same person give lists that are close together.

The worker then compares that list with the known faces of Ravi's friends, kept in a database called the face store. For now, say a friend's known face is built from past tags of them.

{{figure: faces-compared}}

Why only his friends? Assume the model takes two strangers for the same person once in {{false_match_odds}}. Compare one face with all {{members}}, and it finds {{wrong_everyone}}.

{{figure: wrong-matches}}

Ravi has {{friends_each}}. Against them, it takes about {{faces_per_wrong}} in photos to make one wrong match. Fewer people to compare with means fewer chances to be wrong. And Ravi may only tag his friends.

Should a strong match become a tag by itself? No. Mina's sister looks like her, and a guess would become a public claim that nobody made. So a suggestion isn't a tag, and only Ravi sees it.

His tap makes an ordinary tag, so everything built so far still holds: her two questions, her notice, and her yes. If Mina already said no to this photo, the app doesn't suggest her in it.

The cost is that suggestions can be late, or missing. Then Ravi types the name as before.

One thing is wrong, though. To suggest Mina, the app must know her face. Nobody asked her.

## Step 11: Learn a face only after a yes {#face-consent}

The app learned Mina's face from photos that Ravi posted. She never agreed to that. And taking the tags off doesn't make the app forget.

> Think first: Mina turns face suggestions off while a worker is half way through learning her face. What must be true a minute later?

Learning a face is off until its owner turns it on. That's an **opt-in**.

If Mina turns it on, the tag service saves her yes in the face store, with a few photos where her tag is shown. Every few minutes, a face worker looks there for a yes with no face yet. From those photos it builds her known face: a few embeddings, each with the photo it came from.

For everyone else, a face is just a box with "Who's this?". Its embedding is thrown away when the photo is done.

When Mina turns it off, all her embeddings are deleted. A minute later, they must still be gone. A worker that was half way through could write them back, as in {{fig:half-learned}}.

{{figure: half-learned}}

This is step 7's problem again, with the same fix. So Mina gets a number, her consent number. Each yes or no raises it by one.

{{figure: consent-number}}

The worker starts with number 3. Her no makes it 4, and deletes her embeddings in the same step. The worker finishes, and offers its result with number 3. The face store refuses it.

Taking one tag off works in the same way. That photo's embedding is deleted, and the face store keeps the photo's new version in its place. An embedding made from an older version is refused. In both cases, the check and the write are one step.

An outbox worker carries a removal to the face store, so it lands a moment after "Removed". Mina's no to face learning goes there directly. And suggestions of her that were already made are checked against the store again before Ravi sees them.

The cost is fewer suggestions, since only people who said yes can be suggested. After Mina says no, the store keeps one small row for her, with her number and no face.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Every tag, yes, no and name goes through the tag service, so the rules live in one place. The outbox workers finish what each change started. If the push service, the photo lists or the face parts are down, tagging and removing still work.

Three flows run through it. In the first, Mina has asked to be asked. It starts with a suggestion, which the face worker had already saved beside the photo's tags.

{{figure: flow-tag}}

After the last step, an outbox worker adds the photo to Mina's list.

The second is one page of photos. When Omar opens the same photo, his page takes the same steps. The fifth gives a different answer, and the page comes back without her name.

{{figure: flow-view}}

The third is the promise that matters most to Mina.

{{figure: flow-remove}}

The same note also tells the face store to forget the embedding from this photo. If the third step fails, her phone keeps saying "Removing" until an outbox worker has done it.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: the check on every view, a removal that reaches every copy, and consent for faces. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: who tags whom, who sees a name, how fast a removal must be |
| 12 | Steps 1 to 3: the tag's row, the two questions, the notice |
| 8 | Steps 4 and 5: a no that's remembered, and asking first |
| 12 | Steps 6 to 9: the cache, versions, the split, the list for each person |
| 8 | Steps 10 and 11: suggestions, and a yes before learning a face |

Say early that two people have a say in one tag. Do each sum only when it decides something.

Expect a push on one of these. Each is answered under Go deeper.

- A page has many photos. How many calls is that?
- One photo is opened by everyone at once. What breaks?
- What if a friend tags in your photo?
- Mina blocks Ravi. What happens to the old tags?
- A machine dies just after "Removed". Can the tag come back?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one row, and gave Mina a say in it. Then each fix for size had to keep the promises made to her.

1. One tag, once: a row keyed by the photo and the person.
2. Two people's settings: two questions, on every view.
3. A crash before the notice: a note saved with the tag.
4. A tag that comes back: keep the row, and who said no.
5. A night in public: let her say yes first.
6. Millions of lookups: keep the facts, work out the answer.
7. A stale copy: write a version to both, then say "Removed".
8. Too many tags: split them by photo.
9. A profile page: a list by person that says where, never who.
10. Forty names to type: compare faces with friends, and ask.
11. A face she never shared: learn it only after a yes.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Checking a whole page in one go {#whole-page}

A page has {{page_photos}}. Asking about each photo, then each name, would mean dozens of calls. So the tag service works in batches: all the tag lists, then all the settings. It also sends the friends service one question: "which of these people are Jo's friends?"

{{figure: page-calls}}

The settings and the friends question run side by side, since both only need the names. {{fig:page-calls}} adds up a slow case, with each part as slow as its slowest one in a hundred.

A few entries aren't in the cache. In a hundred pages there are about {{page_misses}}, so a slow page also waits for the databases, for tag lists and then for settings. The names are ready in {{names_ready}}.

The photo service waits {{names_limit}} at most. After that it sends the photos without names, and the app asks for the names again. A late answer never holds up a photo, and never shows a name we didn't check.

### A photo everyone opens at once {#hot-photo}

For a few minutes, a famous person's public photo gets {{hot_views}}, on top of the usual pages. Each asks for the same tag list, and for the settings of the same people. One cache machine answers {{cache_rate}}.

So keep {{hot_copies}} of a busy entry, a tag list or a setting, on different cache machines. The photo's id, or the person's, decides which machines those are. Each tag server counts which entries it's asked for most. For those, it reads any one of the copies.

{{figure: hot-copies}}

A removal can't know whether a photo is busy. So it always writes to all of those places, and "Removed" waits for every one. A new setting does the same. That's a few extra writes, and changes are rare next to views.

The friends service gets more questions too, but each is about a different viewer, so its machines share them. It still has a limit on questions at once. Past it, the photo shows without names.

### When a friend tags in your photo {#friends-tag}

Jo tags Mina in Ravi's photo. Now three people have a say: Jo wrote the tag, it's Ravi's photo, and it's Mina's name.

Keep one row, with two answers on it: one from the owner of the photo, and one from the tagged person. The tag shows only when both are yes. A no from either stays, as in step 4. Each answer is its own move, so Ravi's yes and Mina's yes can arrive in any order.

Ask Mina first if her setting hides tags of her from Ravi. Otherwise his question, "Jo wants to tag Mina", would show him a name he may not see.

### Unfriending, blocking and leaving {#blocked}

The two questions are about the viewer. Neither asks whether Ravi and Mina still get on.

If they stop being friends, old tags stay. Jo is still a friend of both, so she still sees Mina's name. Mina can no longer open the photo, but the tag is on her own list, and she can remove it there. Ravi can't make new tags of her, as he may only tag friends.

Say Mina blocks Ravi. The check gains a third condition: no block between her and the person who tagged her. The friends service answers it in the same call as before. So once her phone says "Blocked", her name is gone from his photos for anyone who opens them.

The viewer counts too. If she blocks Omar, he never sees her name, even when her setting is "everyone".

A worker then goes through her photo list, and marks her tags in his photos as "removed by Mina". If she unblocks him one day, they don't come back.

This only works if the friends service answers with the block already made. A block, like a removal, must reach that service's own cache before the phone says it's done.

When a photo is deleted, its tags go, with its id on each person's list and any embeddings made from it. When Mina leaves the app, all of hers go. The outbox carries both, and names stop showing first: a person who has left passes no check.

### Tagged in forty photos at once {#many-tags}

Ravi taps yes forty times in a few minutes. Forty pushes would make Mina turn notices off.

The first tag sends a push at once, so she hears within seconds. What follows in the next {{gather_min}} goes into one more push, with the count.

{{figure: one-notice}}

No worker can keep that count in its own memory. The tags sit on different shards, and a worker may stop.

So Mina gets a row beside her photo list, saying when her next push is due. The first tag makes it due now, and later ones make it due {{gather_min}} after the last push. Each note changes the row in one step, whichever shard it came from.

When a push is due, a worker claims the row, counts the new tags that are still there, and sends it. If that worker stops, another takes over. Her list in the app still updates with every tag.

If she's asked first, she gets one screen with a button that says yes to all. Behind it, each tag still makes its own move from waiting to shown. A tag that Ravi has just removed stays removed.

### When a machine is lost {#machine-lost}

**A database machine.** Each database has a second machine, ready to take over. If it's copied to a moment later, the last few writes can be lost with the first machine, and Mina's tag comes back.

{{figure: failover}}

So a write counts as saved only when both machines have it.

{{figure: failover-again}}

This goes for every database here, not only the tags. Otherwise a lost machine could bring back Mina's old setting, or a face she said no to. The cost is that each write waits a little longer. If the second machine is down, writes wait until another takes its place.

**A cache machine that restarts empty.** It has forgotten version 8, so it would take version 7 from a slow reader. So on each miss, the cache hands the reader a ticket, and takes its list only with that ticket. A removal cancels the photo's tickets.

A cache that has restarted knows no tickets at all, so it refuses the late list.

**A cache machine that is cut off.** Some tag servers may still read its old list, after a removal went to its replacement. So a cache machine answers only while it holds a **lease**: permission that runs out after {{lease_s}} unless it's renewed.

A replacement starts empty, and only once the old lease must have ended. Until then, her phone says "Removing".

**A cache machine that is gone.** Its share of the lookups falls on the databases until its entries are loaded again. For the settings alone that's {{lost_settings}}, and the settings database answers {{db_reads}}.

So each database has a limit on reads at once. Over the limit, a photo shows without names, and the app asks again. The people named most often are asked for first, so most names are soon back.

**A stuck worker.** A worker holds a note, or a push that's due, for {{claim_s}} at most. After that, another may take it. The first may still wake up and finish, so everything a note does must be safe to do twice.

### Forgetting a face everywhere {#forget-face}

Step 11 deletes Mina's embeddings from the face store. Copies can hide in other places: a backup, a worker's memory, a log.

Backups are the hard ones, since nobody rewrites an old backup to take one person out. So encrypt each person's embeddings with a key of their own, kept outside the backups. When Mina says no, throw her key away, and nobody can read the old copies.

For the rest, set a limit on how long each copy may live. A worker forgets a face when its job ends. Embeddings never go into a log.

Some places need written consent for matching faces, or don't allow it, and children need stricter rules. So the switch must also work for a whole country or an age. Tagging by hand still works.
