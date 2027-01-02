## The question {#question}

A dating app shows you one person at a time, each on a card. You like them or you pass. When two people like each other it's a match: both are told, and they can chat. Design the system behind it.

{{figure: question}}

Here's one problem to keep in mind. Maya and Theo each have the other's card on screen. Both swipe right at 9:41:07.

Each like reaches a different server. Is a match sure to appear on both phones? Step 2 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What can people choose about who they see? | Who they want to meet, an age range, and how far away, up to 100 km. |
| Does the app tell someone that they've been liked? | No. A like stays secret until it's mutual. |
| How soon must both people see a match? | Within a couple of seconds if both have the app open. Otherwise, the next time it's opened. |
| Can someone I passed come back? | Not on their own. Once passed, they stay out. |
| What does a fair mix mean? | Nobody sees only the most popular people, and a new member should be seen on their first day. |
| What happens when one person blocks another? | From that moment neither can reach the other. Within a couple of seconds they're gone from each other's app. The blocked person isn't told. |

So the system does four things:

- It gives each person a **stack**: the next few cards to swipe. Everyone in it is near, and fits both ways.
- It turns two likes into one match, and never misses one. A like that the app has confirmed survives a lost machine.
- It gives new and less popular people a fair share of the cards.
- It lets two matched people chat in private, and lets either of them block the other.

We're not building the model that predicts who will like whom: a simple score stands in for it. We also leave out photos, fake accounts and the inside of chat, such as typing signs.

## The numbers that matter {#numbers}

Three numbers decide the design. The sizes behind them are our assumptions.

- **{{likes_peak}}** arrive in the evening. One database can't save that many, so the likes are split over several. How we split them decides whether a match stays simple.
- **{{active_people}}** used the app this month. That's too many to measure the distance to each one for every stack.
- **{{days_to_see}}** is how long Maya would take to swipe through everyone who fits her. Someone who likes her can't just wait their turn.

{{all-numbers}}

## Step 1: Turn two likes into a match {#first-like}

Theo likes Maya on Monday. If Maya likes him back on Tuesday, both should be told.

> Think first: Theo liked Maya on Monday. What should the server do when Maya likes Theo on Tuesday?

Start with one server and one database. The database has a table of people, and a table of likes. Each like is one row: who liked, whom, and when.

{{figure: first-like}}

On Monday, the server looks for a like from Maya to Theo. There isn't one, so it saves Theo's like and says nothing. Maya isn't told that he likes her.

On Tuesday, Maya likes Theo. The server looks for a like from Theo to Maya, and {{fig:first-like}} shows that it's there. So it's a match. The server saves her like too, and the reply tells her phone.

For now, take two things for granted. Maya and Theo each get to see the other's card, and a pass saves nothing. Later steps fix both.

Each like costs two small steps, a look and a save. But another like can slip in between the two.

## Step 2: Catch two likes that cross {#same-second}

Suppose both swipe at 9:41:07 instead. Each server looks for the other like, finds nothing, and then saves its own.

> Think first: Each server looks, finds nothing, and saves. How do we make sure the match is found?

{{figure: both-look}}

In {{fig:both-look}}, both likes end up in the table, and both servers have already looked. Nobody is told.

A database can group steps into a transaction, so that they all happen or none do. That doesn't help by itself. At the usual setting, one transaction can't see what another has written until it finishes. So both still find nothing.

| Option | Verdict |
|---|---|
| Look first, then save | Breaks: when two likes cross, both look before either has saved |
| Save first, then look | Works at a cost: with each save finished before its look, no match is missed. But both servers can find it, and make it twice |
| One row for the pair, changed in one step | Our pick |

So keep one row for the pair, not one row per like. Its key, the value we find it by, is the two ids with the smaller one first. Maya's id is 17 and Theo's is 52, so both servers reach for row 17-52. The row has a side for each person, and a time when they matched.

A like is now an **atomic update**: a change the database makes as one step, with nothing in between. It fills my side. If the other side is already full, it also sets the match time.

```sql
-- Maya (17) likes Theo (52)
INSERT INTO pairs (low_id, high_id, low_liked_at)
VALUES (17, 52, now())
ON CONFLICT (low_id, high_id) DO UPDATE
SET low_liked_at = COALESCE(pairs.low_liked_at, now()),
    matched_at   = COALESCE(pairs.matched_at,
                     CASE WHEN pairs.high_liked_at IS NOT NULL THEN now() END)
RETURNING matched_at;
```

The first like of a pair finds no row, so the insert makes one with her side filled. If the row is already there, `ON CONFLICT` changes it instead. `COALESCE` keeps a time that's already set. `RETURNING` hands the match time back to the server.

Two statements on the same pair take turns, even when both try to make the row.

{{figure: pair-row}}

In {{fig:pair-row}}, Theo's update gets there first. Maya's waits for it, then sees his side full and sets the match time. Her server gets that time back, so it knows there's a match.

Swap the order, and Theo's server gets it. Either way there's one match, and someone always finds it.

Phones lose their signal and send a like again. That's safe. My side is already full and the match time is already set, so nothing changes.

The cost is small: the second of two crossing likes waits a few thousandths of a second. But both likes must now sit in one place.

## Step 3: Split the likes over many databases {#split-pairs}

In the evening, {{likes_peak}} arrive. One database takes about {{db_writes}}, when each save is also copied to a second machine.

> Think first: We need several databases for the likes. What should decide which one a like goes to?

Copies of the database would share the reads. But every like would still have to be written to the first one. So we split the rows over several databases. Each one holds a share of them, and is called a shard.

| Option | Verdict |
|---|---|
| Split by who swiped | Works at a cost: each like is saved on one machine, and looked for on another. Both sides can find the match and make it twice |
| Split by who was liked | Works at a cost: still two machines for each like, and a popular person's shard gets more of the load |
| Split by where they live | Works at a cost: a big city fills its shard while others are idle, and people like each other across a border |
| Split by the pair | Our pick |

{{figure: split-keys}}

The value that picks the shard is the **shard key**, and ours is the pair's key. The server turns 17-52 into a number with a hash, a function that always gives the same result, and that number picks the shard. So both likes reach the same shard, as {{fig:split-keys}} shows. A like is still one update, to one row, on one machine.

No pair is ever busy, because a pair gets only a handful of writes in its life. So the load spreads evenly.

We also promised that a confirmed like survives a lost machine. So each shard keeps a second copy on another machine. The server confirms a like only when both copies have it. Three copies are better still, and Go deeper says why.

We run each shard about half full, so a busier evening or a restart still fits. That's {{shard_writes}} each, so the evening's likes need {{pair_shards}}. The people stay in a database of their own.

The cost shows up in questions about one person. "Who are Maya's matches?" would now have to ask every shard.

And there's a gap we've ignored. Maya's phone hears of the match in the reply to her swipe. Theo's phone isn't waiting for any reply.

## Step 4: Tell both people, even after a crash {#tell-both}

Maya's server saves the match, and dies before it tells anyone. The match is in the row, but neither of them hears of it.

> Think first: The match is saved, and then the server dies. How do Maya and Theo find out?

| Option | Verdict |
|---|---|
| Save the match, then push to both | Breaks: a crash between the two loses the news |
| Every phone asks for new matches every second or two | Works at a cost: millions of requests, nearly all answered "nothing new" |
| Save the news with the match, and let a worker send it | Our pick |

Each shard gets an **outbox**: a table of news still to be sent. The transaction that sets the match time also adds a line to the outbox. Both are saved or neither is. So there's never a match without its news.

{{figure: match-news}}

A worker, a small program that runs on its own, reads the outbox several times a second. {{fig:match-news}} shows what it does with the line:

1. It adds Theo to Maya's match list, and Maya to Theo's. We ask for match lists by person, so they live in a store of their own, split by person and copied like the pair shards.
2. It sends a push to both phones, through a push service that holds a connection to each open app.
3. Only then does it tick the line off.

Maya's phone usually knows already, from the reply to her swipe. It shows each match once, so the push changes nothing. But in our crash the reply never came, and the push is how she hears.

The worker can die too. Another one notices after {{takeover_s}} of silence, and starts from the first line not ticked off. It may send a line twice, which is harmless, because the list entry is the same one.

A push can get lost too. Then Theo hears the next time he opens the app, because his phone reads its match list each time, through the swipe service.

The cost is a short wait. On a slow day, the news takes about {{news_s}} from the save to both phones. That's inside the couple of seconds we agreed. If a worker has just died, it's about {{takeover_s}} more.

Two people who swipe on each other now match. But who picks the cards they see?

## Step 5: Find people near Maya {#nearby}

Maya opens the app, and wants people within 25 km. But {{active_people}} used the app this month. Measuring the distance to each of them is far too slow, with {{stacks_peak}} to build in the evening.

> Think first: How do we find people within 25 km of Maya without measuring the distance to everyone?

Cut the map into squares about 10 km wide, and file each person under their square. This is a **geospatial index**, an index that finds things by place.

{{figure: squares}}

Maya's circle touches only some of the squares, and {{fig:squares}} tints them. People anywhere else are never read. Her own square isn't enough, since Theo is 6 km away and sits in the next one. And some people in the squares are outside the circle, so we still measure the true distance to each person we read.

Why not an ordinary index on latitude, which is how far north someone is? It would find a strip right across the country, and most people in it live far to Maya's east or west.

One trap is left. Maya lives in a big city, with {{city_people}} within 25 km. Reading all of them would be the same mistake again, and we only need {{candidates}}.

So a crowded square is dealt, at random, into groups of about {{group_people}}. A new server, the stack service, asks the index who is near. The index visits the groups of the touching squares in random order, and stops as soon as it has {{candidates}} people. Now a big city costs no more than a town, and Maya doesn't get the same people each time.

The index sits in memory, and several copies of it share the searches. {{index_copies}} are enough for the evening, one of them a spare for a lost machine. A copy that restarts is filled again from the people database before it takes searches.

Maya shouldn't wait for any of this. Her phone asks for the next {{stack_size}} cards while it still has a few left.

The cost is a second copy of each person's place. It runs a few seconds behind the people database.

Being near isn't enough, though. Maya wants men of 28 to 38. And what do they want?

## Step 6: Check what both people want {#both-ways}

Leo is 30 and lives near Maya, so he fits what she wants. But he wants women of 21 to 28, and Maya is 31. He'll never be shown her card. If she likes him, her like can never become a match.

> Think first: Leo is near Maya and fits everything she asked for. Should he be in her stack?

No. A match takes two people, so the check goes both ways.

{{figure: both-ways}}

Each person's entry in the index holds what they are: age, gender and place. It also holds what they want: who, which ages, and how far. As the search reads each person, it checks both: do they fit Maya, and does she fit them?

Distance counts both ways too. Maya accepts 25 km, but Theo only 10. So they fit only within 10 km of each other. They're 6 km apart, so Theo stays. Leo goes.

The search now stops at {{candidates}} people who fit, not just anyone near. Of the {{city_people}} near Maya, about 1 in {{fit_one_in}} fits both ways. So a search reads about {{checked_people}} near her to find enough, and some more in the corners. That's quick in memory.

The index runs a few seconds behind, so one last check comes before the cards go out. The stack service reads the chosen people's profiles from the people database, which has copies to share these reads. It drops anyone who has just changed what they want, hidden their profile or left.

The cost is fewer cards. In a small town, the stack can run out. Go deeper says what Maya sees then.

And every search starts fresh. It will find Ravi, whom Maya passed yesterday.

## Step 7: Keep out people already swiped {#seen}

Maya passed Ravi on Monday, and we saved nothing. On Tuesday he still fits, so he's back in her stack.

> Think first: The search found {{candidates}} people who fit Maya. How do we leave out the ones she's already swiped?

The pair rows can't tell us. A pass has no pair row. And Maya's pairs are spread over every shard, so each stack would have to ask them all. And if only her phone remembered, a new phone would forget everyone.

So keep a seen list for each person, next to their match list in the store split by person. Every swipe adds one entry, a like or a pass.

| Option | Verdict |
|---|---|
| Send Maya's whole seen list along with the search | Works at a cost: someone who swipes every day adds {{history_year}} a year, and each search carries them all |
| A Bloom filter, a small set that is sometimes wrong | Works at a cost: it takes a few new people for seen ones, and hides them from Maya |
| Ask her seen list about the people just found | Our pick |

{{figure: seen-check}}

The stack service asks Maya's seen list about just the people it found, as {{fig:seen-check}} shows, and drops the ones it holds. This list is kept by person, so all her entries sit on one shard, and that's one request. If too few people are left, it searches again.

A like is now saved twice, on purpose. The pair row finds the match, and the seen list clears the stack. Keeping one fact in two places, each laid out for its own question, is called **denormalization**.

The two saves are on two machines, so a crash can come between them. Which should go first?

{{figure: write-order}}

If the seen list goes first, {{fig:write-order}} shows the worst case. Theo's card never comes back, and Maya's like was never saved. That's a lost match that nobody can see.

So the pair row goes first. Then the worst case is that Theo's card shows once more. Maya's phone also sends the swipe again until both saves are done.

A pass is saved only here. So this store confirms the way the pair shards do, once a second machine has the entry. Otherwise a lost machine would bring back people she'd passed.

The cost is one more write for every swipe. At {{swipes_peak}}, that's far more than one database takes. So the store split by person gets {{person_shards}}, run half full like the others. And a seen list only grows, so over the years we add shards to hold it.

Maya's stack now holds only new people who fit. In a big city, Theo is one of very many.

## Step 8: Bring a waiting like to the other person {#waiting-likes}

In step 1, Maya just happened to see Theo's card on Tuesday. But {{pool_people}} fit her, and she swipes {{swipes_each}}. Getting through them all takes her {{days_to_see}}. Theo's like could wait for more than a year.

> Think first: Theo liked Maya on Monday, and {{pool_people}} fit her. What makes sure she sees his card soon?

Keep a list of waiting likes for each person. When Theo likes Maya and there's no match yet, his update adds a line for the worker too. The worker then adds Theo to Maya's waiting likes.

Most likes don't match, so that's thousands of lines a second. In the same outbox, they would hold up the news of a match. So they get an outbox of their own.

The worker takes its lines a batch at a time, many pairs at once, and ticks off the whole batch in one save. Lines about the same pair stay in order.

{{figure: waiting-likes}}

Each stack takes the newest {{waiting_cards}} of them that still fit. They pass the same checks as anyone else. {{fig:waiting-likes}} shows them in Maya's next stack.

Where in the stack do they go? The secret can leak here.

| Option | Verdict |
|---|---|
| Tell Maya that Theo likes her | Breaks: a like is secret until it's mutual |
| Put waiting likes at the top of the stack | Breaks: people soon notice that the first cards always match |
| Mix a few into each stack, unmarked | Our pick |

Is {{waiting_cards}} a stack enough? Shared over everyone who used the app this month, a person gets {{likes_got}}. Someone who swipes every day goes through {{stacks_each}}, which makes {{waiting_places}} for them. So if they get fewer likes than that, each one gets its turn within a day or so.

The list also has to lose people, or it would fill with old ones. When Maya swipes Theo, one step adds him to her seen list and takes him off her waiting likes. Both lists are on her shard, so that's a single transaction. And the worker never adds someone she has already swiped.

Someone who gets more likes than places never reaches some of the older ones. So the list keeps only the newest {{waiting_kept}}. An older like leaves the list, but it stays in its pair row. If the two ever meet in a stack, it still makes a match.

In a small town, where few people fit, most of a stack may be waiting likes, and Maya could guess. That's a limit of this design.

The waiting likes take {{waiting_cards}} of the {{stack_size}} places. Who gets the rest?

## Step 9: Give everyone a share of the cards {#fair-mix}

Sort by likes received, and every stack in town starts with the same few people. Noor joined this morning and has no likes, so she comes last in all of them.

> Think first: If we show the most liked people first, what happens to Noor, who joined this morning?

Nobody sees her, so she gets no likes to rise with.

{{figure: same-faces@by-likes}}

Shuffling everyone who fits would be fair. But Maya would pass most of them, and fewer people would match. So give each group its own places in the stack:

- {{waiting_cards}} for waiting likes, from the last step.
- {{best_cards}} for the best scores. The score guesses how likely it is that *both* will like each other. It uses distance, shared interests, and how each has swiped so far.
- {{least_shown_cards}} for the people shown least in the last seven days, out of those the search found.

{{figure: stack-places}}

The last group is **exploration**: showing someone to find out how it goes, not because we already know. The three groups are then shuffled together.

To know who was shown least, each swipe adds one to a count for the person on the card. We keep one small count per day, and the oldest drops out each night. The counts sit in memory. If they're lost, they start again from zero, and the mix is a little off for a few days.

{{figure: same-faces@by-places}}

Is that enough? On average, these places give each person about {{floor_views}}. It differs by place, and someone whom few people fit gets fewer.

And is Noor seen today? In a city like Maya's, about {{new_finds}} a day will find her. Each one turns up only about {{new_in_batch}} who joined that day, for {{least_shown_cards}} places. So she's very likely seen within hours.

It isn't a promise, though. Where almost nobody fits Noor, almost nobody can be shown her.

The cost is that some places go to people Maya is less likely to like.

Now Maya and Theo have matched, and they want to talk.

## Step 10: Let only the two of them chat {#private-chat}

Every chat has an id. If the id alone opens a chat, Leo can change one number in his app's request. Then he reads what Maya wrote to Theo.

> Think first: Leo asks the server for chat 17-52. How does it know to refuse?

Leo's app has no button for that chat, but anyone can send a request without the app. So the server has to check.

{{figure: chat-door}}

A chat's id is the pair's key, 17-52. A chat service takes every read and every send. It knows who is asking from their sign-in, never from what the request says.

{{fig:chat-door}} shows its two checks. Is this person one of the two? And does the pair row have a match time?

Only when both are true does it show or save a message. Checking what a signed-in person may do is called **authorization**.

| Option | Verdict |
|---|---|
| Make chat ids long and random | Works at a cost: they're hard to guess, but an id that leaks still opens the chat |
| Check once, when the chat is opened | Breaks: the next request can name another chat, and nothing checks it |
| Check the pair row on each read and send | Our pick |

Messages go in a store of their own, in order, under the pair's key.

When Maya writes, Theo's phone gets a push. It says only that something is new, and never what. His app then reads the chat, and that read is checked like any other. So the words reach a phone in one way only, and we can guard it.

One cost is a lock screen that can't show the words. The other is a read of the pair row for every send and read, on top of the likes. That's far cheaper than a save, so the half we left free takes them. If chat outgrows it, add shards.

Don't ask a copy that runs behind, because it may not know of a block yet.

Then Maya changes her mind about Theo. He's in her chats, and she's in his.

## Step 11: Make a block hold everywhere {#block}

Maya blocks Theo while a message of his is on its way. She also blocks Owen, a colleague, straight from his card. They have no match, and his phone already holds her card.

> Think first: Maya blocks Theo while his message is on its way. What has to change so that she never sees it?

Deleting the match would close the chat with Theo. But with Owen there's no match to delete, so a like from him could still go through. And hiding Theo on Maya's phone leaves him free to write to her.

So put the block in the pair row. Everything the two can do to each other already asks that row: a like, a send and a read. One update shuts all three.

If the pair has no row yet, as with Owen, the block makes one. And a block takes turns with a like, just as two likes do.

{{figure: block-crossing}}

Now follow Theo's message in {{fig:block-crossing}}. It passes the check, then the block is saved, then the message is saved. We can't stop that, because the check and the save are two steps in two stores.

But Maya's phone can get the words only through a read, and that read asks the row again. It says blocked, so she gets nothing.

The lists still show them to each other, though. So the block also adds a line to the outbox for matches, and the worker tidies up a second or so later:

- It marks each as blocked in the other's seen list, in place of any like or pass. So every later stack leaves them out with no new check, and nothing removes that mark.
- It takes them off each other's match lists and waiting likes. Before it adds anyone to those lists, it looks for the mark, so a late line can't put them back.
- It tells both apps to drop the chat, and any card they still hold.

{{figure: block-reach}}

If the worker has just died, the tidying waits about {{takeover_s}} more. The block itself still holds at once.

Until Owen's phone hears of it, he can still like the card it holds. He gets the same reply as for any other like. The row is blocked, so there's no match and no waiting like.

If the chat service can't reach the pair row, it refuses. Theo's phone says that it can't send right now, and tries again later. That's to **fail closed**: with no answer, treat it as a no. The cost is that when a pair shard is down, its pairs can't chat until its second copy takes over.

A push that left just before the block can still arrive. But it holds no words, and opening it shows nothing.

## The final design {#final}

Here's the whole system. What two people share is kept by pair. What one person asks about is kept by person.

{{figure: map}}

The first flow builds Maya's next stack.

{{figure: flow-stack}}

Nothing here changes the pair rows, so a slow stack never holds up a like. If the shown counts can't answer, the stack service treats everyone as shown equally. If the index is slow, Maya still has a few cards left.

The second is the easy match from step 1, now through every part.

{{figure: flow-like}}

Here's what each part stores. Each database confirms a save only once a second machine has it.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: two likes that cross, how the likes are split, and the block. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: what people choose, whether a like is secret, what fair means, what a block does, and the sizes |
| 4 | Step 1: two tables and one server |
| 12 | Steps 2 to 4: the pair row, the split, and the news of a match |
| 15 | Steps 5 to 9: near, both ways, not seen, waiting likes, a fair mix |
| 8 | Steps 10 and 11: private chat and the block |

Start with the match, not the map search. It decides how the data is split.

Expect a push on one of these. Each is answered under Go deeper.

- What does your database do when two updates hit one row?
- A machine dies in the middle of a like. What does the phone see?
- Why not build everyone's stack overnight?
- How big does the seen list get?
- What happens when there's nobody left to show?
- Can someone work out where Maya lives?

What each level should show:

{{levels}}

## Recap {#recap}

We started with two likes and one table.

1. Two likes that cross: one row for the pair, changed in one step.
2. Too many likes for one database: split by the pair.
3. A crash before the news: an outbox saved with the match.
4. Too many people to measure: squares on a map, and a search that stops early.
5. Likes that could never match: check what both people want.
6. People already swiped: a seen list for each person.
7. A like that could wait a year: a few waiting likes in each stack, unmarked.
8. The same few faces: places kept for those shown least.
9. Chats and blocks: ask the pair row every time.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### Two likes, line by line {#two-orders}

{{figure: row-turns}}

Theo's update locks the row. Maya's arrives while the lock is held, so it waits. When Theo's is saved, hers reads the row again, as it now stands. So she sees his like, even though it wasn't there when she started.

How much one transaction sees of others is its **isolation level**. At the usual level, a look-then-save transaction can't see an unfinished save, so both likes miss. A stricter level, where each works from a frozen view, misses too. Only the strictest level notices the clash. It stops one of the two with an error, and the server must run it again.

Some stores have no such update. They offer compare-and-set: write this row only if it hasn't changed since I read it. If the write is refused, the server reads the row again and retries.

### A pair shard is lost mid-like {#shard-lost}

Maya swipes, and the machine with row 17-52 dies. Her phone gets no answer. It keeps the swipe and sends it again, after a short random wait so that all phones don't return at once. Meanwhile she swipes the cards she has.

The second copy takes over, usually within seconds. It holds every confirmed like, because we confirmed only once both had it. A copy filled a moment later would lose the last likes and, worse, the last blocks.

But that copy is now alone. It can answer reads, but it can't confirm a new like until another copy has been filled.

So in practice keep three copies, and confirm when two have the change. Two of three is a **quorum**: enough copies to decide. When one machine is lost, the more up to date of the other two takes over, and the likes go on.

The old machine may only have been slow. So each takeover raises a number, called an **epoch**, and the copies refuse changes that carry an older one.

That stops the old machine's saves, but not its answers. It may not know that it was replaced, and could let a chat be read after a block. So it answers only while it holds a lease: a promise from two of the three copies, good for a few seconds, that nobody else will take over. The new one waits for the lease to run out before it starts.

The lists kept by person, and the messages, are copied the same way.

### Build stacks ahead of time? {#stack-ahead}

A common answer builds everyone's stack overnight. What would it save?

One search reads {{checked_people}} in memory, which takes about {{search_ms}}. The whole index is {{index_bytes}}, so it fits on one machine, and {{index_copies}} take the evening. So building ahead saves a few machines.

And it costs freshness. By evening, people have moved, left or changed what they want. Noor joined after the stacks were built, so she's in none of them. Every card needs checking again before it goes out.

It starts to pay when scoring gets slow, say with a large model. Even then, build only the next stack, while she swipes this one.

### A Bloom filter for the seen list {#seen-size}

A Bloom filter is a row of bits. Adding a person sets a few of them, picked by hashes. To check someone, look at their bits. If any is unset, they were never added. If all are set, they probably were.

{{figure: seen-size}}

A year of Maya's swipes is {{history_year}}. As ids, that's {{ids_bytes}}. As a filter with {{filter_bits}} for each person, it's {{filter_bytes}}. So it's small enough to send along with every search.

The lists themselves, on disk, add about {{seen_shard_bytes}} a year to each person shard, before copies. That's why we add shards over the years.

The filter's catch is the word "probably". Once full, it takes about 1 new person in {{filter_one_in}} for a seen one. Out of the {{pool_people}} who fit Maya, it would hide {{filter_hides}}, and always the same ones.

Our request to one shard is cheap and never wrong, so we keep the list. A filter pays once Maya has swiped most of her city, and the search itself has to skip people. Then build it again with new hashes each week, so nobody stays hidden for good.

### When the stack runs out {#run-dry}

In a small town, a search visits every group and still finds too few. In a city, it can find {{candidates}} people whom Maya has nearly all seen. Then the stack service searches again, in groups it hasn't read yet. After three searches it sends what it has.

If that's nothing, say so: "You've seen everyone near you for now." Then offer a wider distance or age range.

People she passed don't come back by themselves. But she may ask to see them again. Then we clear only the passes from her seen list. Her likes stay, and so does anyone marked as blocked.

### Undo a swipe {#undo}

Maya passes Theo by mistake, and taps undo. A pass is only an entry in her seen list, so we remove it and show the card again. If the entry now says blocked, it stays. His like left her waiting list when she swiped. So we ask the pair row, and put him back if he likes her.

Undoing a like is one more update to the pair row: empty my side, only if there's no match time. It takes turns with Theo's like. If his came first, they've matched, and the undo is refused. If the undo came first, his like finds her side empty and waits.

The undo also takes him off her seen list. And it adds a line behind the like's own, so the worker takes Maya off Theo's waiting list.

### Hide where someone is {#hide-place}

Suppose the app showed Theo's exact distance. Someone could set a false place in their app, and read it. Then they'd do it twice more.

{{figure: three-distances}}

Each distance draws a circle around one false place. In {{fig:three-distances}}, three circles meet at one point: a home.

So first move each person to the middle of a square about a kilometre wide, and measure from there. Then round the distance we show. Use the same point each time, because a random shift on every request would average out.

The distance limit leaks too. Someone could set "within 10 km", move their false place bit by bit, and watch when Theo disappears. So the search uses the same moved point, not the real one.

### Who else can read a chat? {#staff}

The pair row keeps other members out, but not our own staff, or someone with a stolen disk.

Messages are encrypted on the way and on disk, with the keys kept in a separate service. Staff can open a chat only through a tool, and only when one of the two has reported it. Each time, the tool records who looked and why. A block doesn't erase the messages, so a report can still use them.

**End-to-end encryption** goes further: only the two phones can read the messages. Then we couldn't check a report unless the person sends us the messages, and moving to a new phone gets harder.

When someone deletes their account, their profile, lists and place go. Their pair rows are spread out, so a background job asks every shard for them. It marks each as ended, which closes the chat, and takes them off the other person's lists. Messages go after the time we keep them for reports.
