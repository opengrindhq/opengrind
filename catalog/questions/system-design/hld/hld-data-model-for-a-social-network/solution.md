## The question {#question}

A social network has profiles, friendships, posts, likes and direct messages. People tap through its screens all day, and a team of analysts asks about everyone at once. Design the stored records behind both.

{{figure: question}}

Here's one problem to keep in mind. Leo opens Nina's page, and it says "You both know Ana and Maya". Apart from Nina, Leo's friends are Ana, Ben and Maya. Nina is a DJ who says yes to everyone, so she has {{big_friends}} friends.

Say each of her friendships is one line in a table: a row. How many of her rows must we look for to find those two names? Step 6 answers it.

{{figure: shared-friends@problem}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Which screens must be quick? | A person's page and posts, a friend list, likes on a post, the friends two people share, a chat, the inbox, and home. |
| How many friends can one person have? | Most have about {{avg_friends}}. A few have {{big_friends}}. |
| Do both people have to agree to be friends? | Yes. If Leo is Maya's friend, Maya is Leo's. |
| Who may see a post? | The author's friends, and nobody else. |
| How fresh must a screen be? | What you did yourself shows at once. What others did can take a few seconds. |
| What do the analysts ask? | Totals over everyone, by day or country. An hour old is fine. They never need the text of a message. |

So each screen gets its own lookup, ready in well under a second, even for a person with {{big_friends}} friends. And a friend you've removed can't open new pages of your posts.

We're not storing the image files, only a link to each. Home is newest first, not ranked by interest. Pushing messages to phones and searching the text of posts are left out.

## The numbers that matter {#numbers}

We assume {{dau}} open the app each day. Three numbers decide things later.

- We read {{reads_per_change}} for each row we change. So a little extra work at a change is worth it, if it shortens a read.
- Nina has {{big_friends}} friends. Reading a whole friend list is fine for most people, and wasteful for her.
- A year of messages takes {{chats_per_year}}. That's more than one machine should hold, so we'll have to split the tables.

{{all-numbers}}

## Step 1: Write each fact down once {#plain-tables}

Leo opens Maya's page. It shows her name and photo, and what she has posted. Start with the least we must write down.

> Think first: What's the least we must write down so Leo can open Maya's page?

Three tables in one database, the program that stores our records, are enough: people, friendships and posts. Each table holds one kind of record, with a row for each.

Every person and every post has an id, a short code that never changes. A post's row holds its text, its time, and Maya's id, which leads to her row in the people table.

{{figure: tables}}

Databases are asked in a language called SQL. This asks for the top of Maya's page:

```sql
-- one row, found by her id
SELECT name, photo FROM people WHERE id = 'p1';
```

A post doesn't hold Maya's name or photo, because she may change them. With only her id there, a new photo changes one row, and every screen that follows the id shows it. Copied onto her posts, the old photo would stay until we had rewritten them all.

Friends don't go inside a person's row either. Nina's row would hold thousands of ids, and every new friend would rewrite it.

Tables like these, with each fact written down once, are **normalized**. The cost is that one screen may gather rows from several tables. The top of Maya's page is one row, but her posts are mixed in with everyone else's.

## Step 2: Find one person's newest posts {#newest-posts}

Posts sit in the order everyone wrote them. Maya's last few are scattered among millions of others, so finding them reads the whole table.

> Think first: Maya's posts are scattered through everyone's. How do we keep them so her newest twenty are one quick read?

Keep an **index**: a second copy of a few columns, held in sorted order, with a pointer to each full row. Sorted by time alone, it gives everyone's newest posts, and we'd still pick through strangers' posts for Maya's. Sorted by author alone, it finds all of Maya's posts, then has to sort years of them to show twenty.

So sort by author first, then newest first. An index over more than one column is a **composite index**.

{{figure: post-shelf@sorted}}

In {{fig:post-shelf}}, Maya's two posts are apart in the order written, and side by side in the index. The database jumps to her first entry, reads the next twenty, and stops.

```sql
-- DESC means from high to low, so the newest comes first
CREATE INDEX posts_by_author ON posts (author, time DESC);

SELECT id, text, time FROM posts
WHERE author = 'p1' ORDER BY time DESC LIMIT 20;
```

That gives us a test for every screen from here on. Can it read one short stretch of rows, side by side and already in the order it shows them?

The cost is that every new post now updates the index too. But we read {{reads_per_change}} for each one we change, so it pays.

Next, Leo opens his own friend list. A friendship has two people in it. Which one do we sort by?

## Step 3: List friends from either side {#both-sides}

Maya asked Leo to be friends, so the row says "Maya, Leo". Sorted by the first name, it lies under Maya. Leo opens his friend list, and she isn't there.

> Think first: The friendship row says "Maya, Leo". How does Leo's friend list find Maya?

Store each friendship as two rows, one from each side: "Maya, Leo" and "Leo, Maya". (The real rows hold ids. Names are easier to read here.)

{{figure: friend-rows@two-rows}}

Now all of Leo's friends lie in one stretch, and so do Maya's. Links kept this way, sorted by person, are an **adjacency list**.

| Option | Verdict |
|---|---|
| One row per friendship, with an index on each column | Works at a cost: every friend list reads two stretches and merges them, for a fact that hardly ever changes |
| A graph database, built for links between things | Works at a cost: it's a second system to run, and our screens go only one or two friends deep |
| Two rows, one from each side | Our pick |

The rows are kept in order by their **key**, the columns that name a row. Here it's the person, then the friend. A key can appear only once, so two people can't become friends twice.

```sql
CREATE TABLE friends (
  person TEXT, friend TEXT, since TIMESTAMP,
  PRIMARY KEY (person, friend)
);
```

Both rows are written in one **transaction**: a group of changes that all happen, or none do. So one side can't exist without the other.

This key also answers a question we ask all day: may Leo see Maya's posts? Look for the one row "Maya, Leo". It's there, so her page opens.

The cost is twice the rows, and every change to a friendship must change both.

Leo has four friends. Nina's stretch is {{big_friends}} rows long, and her friend list tries to show it all.

## Step 4: Open a list of thousands of friends {#friend-pages}

Nina's friend list is {{big_friends}} names and photo links. Sending them all to a phone takes {{full_list_s}}, to fill a screen that shows ten.

> Think first: Leo opens Nina's friend list. What do we send his phone, and how does it ask for more?

Send {{page_size}} at a time. The list shows the newest friends first, so give the friend rows an index in that order: person, then the date they became friends. Two friends may share a date, so the friend's id comes last, to settle ties.

The phone could ask for more by saying "skip the ones I've had". {{fig:friend-cursor}} shows that going wrong, with pages of three to keep it small.

{{figure: friend-cursor@skip}}

Leo has seen Zoe, Raj and Kim. Then Tom becomes Nina's friend and lands at the top. Skipping three now ends at Raj, so Kim shows twice. Skipping is also slow deep in the list: the database reads every row it skips, then throws it away.

Instead, each page comes with a **cursor**: a mark that says where it ended. Here it's the date and id of the last friend sent. The phone hands it back, and the database jumps to that spot in the index and reads on.

{{figure: friend-cursor@after}}

```sql
-- the next page of Nina's friends, after Kim:
-- an earlier date than Kim's, or the same date and a lower id
SELECT friend, since FROM friends
WHERE person = 'nina' AND (since, friend) < (:kim_since, :kim_id)
ORDER BY since DESC, friend DESC
LIMIT 50;
```

A new friend at the top no longer moves anything, and the first page and the last cost the same. The names and photos come from the people table, asked for in one batch.

The cost is that nobody can jump straight to page forty, and there's one more index to keep up to date.

Nina's friends don't only fill lists. Thousands of them like her photos.

## Step 5: Show a like count without counting {#like-count}

Nina's rooftop photo has {{nina_likes}}. Counting its rows once is quick. But if each of her friends sees the photo once, that's {{nina_count_reads}} read, to show one number.

> Think first: How do we show how many people liked Nina's photo, when Leo may tap twice?

Start with the like itself. It's a row whose key is the post, then the person. So "did Leo like this?" is one row. And since a key can appear only once, Leo can't like a photo twice.

Beside the likes, keep a count for each post. Adding one to it at every tap would go wrong. Leo's signal is weak, so he taps the heart, sees nothing, and taps again.

{{figure: double-tap@second}}

So let the count follow the row. In one transaction, add the like row, and only if it's new, add one to the count.

```sql
-- "added" holds the new row, or nothing if the like was already there
WITH added AS (
  INSERT INTO likes (post, person) VALUES (:photo, 'leo')
  ON CONFLICT DO NOTHING
  RETURNING post
)
-- start the count at 1, or add one if this post has a count
INSERT INTO like_counts (post, n)
SELECT post, 1 FROM added
ON CONFLICT (post) DO UPDATE SET n = like_counts.n + 1;
```

Leo's first tap adds his row, and the count goes up. The second finds the row there, so the count stays. Taking a like back lowers the count only if a row really went.

We could always work the count out from the rows. Storing the same fact again to make reads quick is **denormalization**. The second friend row was the same trade.

In the same way, each person's row gets a count of their friends. The next step uses it.

The cost is that every like changes two rows, and all the likes of one post take turns on one count. Go deeper checks how busy that gets.

Under the photo and on Nina's page, Leo also wants to see which of his own friends are there.

## Step 6: Find the friends Leo and Nina share {#shorter-list}

"You both know Ana and Maya." The plain way is to read both friend lists and compare them. For an ordinary visitor to Nina's page, that's {{both_lists}}, to show a name or two.

> Think first: Leo has three other friends, and Nina has {{big_friends}}. How do we find the ones they share without reading her list?

That isn't slow once, but on every visit it's a lot of work thrown away. So start from the shorter list, which the friend counts from step 5 tell us. Read Leo's friends, and look up each one among Nina's rows.

{{figure: shared-friends@answer}}

That's the problem from the start. "Nina, Ana" and "Nina, Maya" are there, and "Nina, Ben" isn't. We looked for three of Nina's rows, and never read the others.

Each check is a **point lookup**: it goes straight to one row by its whole key, or finds nothing there. All the checks go to the database together, as one query.

```sql
-- the three names were read from Leo's list
SELECT friend FROM friends
WHERE person = 'nina' AND friend IN ('ana', 'ben', 'maya');
```

| Option | Verdict |
|---|---|
| Read both lists and compare | Works at a cost: {{both_lists}} on every visit |
| Store the shared friends of every two people | Breaks: there are far more pairs of people than friendships, and one new friend changes the answer for hundreds of pairs |
| Check each name on the shorter list against the longer one | Our pick |

The work now follows the shorter list. For an ordinary visitor it's {{short_work}}: their own list, plus a check for each name on it.

{{figure: rows-read}}

The same move answers "which of my friends liked this?". For a photo with thousands of likes, check Leo's friends against the like rows. For a photo with five, check those five against Leo's friends.

It helps only when one list is short. Go deeper handles two long ones.

Pages, posts and likes are seen by many. A chat belongs to two people.

## Step 7: Give each chat a record of its own {#chats}

Leo writes "Friday?" and Maya answers "Yes, at 7". If a message holds only a sender and a receiver, his lines lie in one stretch and hers in another. Their chat is in neither.

> Think first: Leo and Maya write to each other. How do we store the messages so their chat is one stretch?

Make the chat a record with its own id, and keep its messages under it. Each message gets a **sequence number**, which goes up by one with each message of that chat. A message's key is the chat, then the number.

{{figure: thread@one-chat}}

The whole chat is now one stretch, in one order on both phones. The chat's own row gives out the number, in the same transaction that saves the message. A phone's clock can't do that job. If Maya's clock ran slow, her answer would sit above Leo's question.

| Option | Verdict |
|---|---|
| Sender and receiver on each message, with an index each way | Works at a cost: every open merges two stretches, and a third person never fits |
| A full copy of each message for each person | Works at a cost: the largest table we have doubles, and taking a message back must find every copy |
| One chat record, with numbered messages and a row for each member | Our pick |

Leo's inbox is a second screen: all his chats, latest first. So each person in a chat has an inbox row, kept under that person.

{{figure: inbox}}

An inbox row copies the first words of the last message, with its number and time. It also holds the last number that person has read. An index sorts the rows by person, then by that time.

In {{fig:inbox}}, Maya's answer is message 2 and Leo has read up to 1. So one is unread, and the chat is at the top.

The cost is that every message also updates each member's inbox row.

Every screen is a short stretch now. But it all sits in one database, and the messages never stop piling up.

## Step 8: Split the tables over many machines {#split}

A year of messages takes {{chats_per_year}}. We let one machine hold {{machine_storage}}, and next year adds as much again.

{{figure: storage}}

> Think first: The messages outgrow one machine. How do we split each table so its screen still reads one stretch?

Cut each table into **shards**, one part per machine. The id that decides which machine a row goes to is the **shard key**. For each table, take the id its lookup starts with. A hash of it, a fixed scramble into a number, picks the machine.

{{figure: split-keys}}

People, friend rows, posts and inbox rows go by person, so everything under Leo sits together. Likes and their count go by post, and messages go by chat. Every stretch we built stays whole on one machine.

A post is also asked for by its id alone, from a link for example. So each post's id starts with its author's id, as "p1b" did in step 1. That says which machine to ask.

| Option | Verdict |
|---|---|
| Split by time, this year on one machine and last year on another | Works at a cost: nearly every read and write lands on the newest machine |
| Split likes by the person who liked | Works at a cost: one photo's likes and its count end up on different machines |
| Split each table by the id its lookup starts with | Our pick |

A like and its count are both under the post, so they still change in one transaction. The friends Leo shares with Nina take two machines: read his list on his, then send the names to hers as one batch.

Each machine also has two **replicas**: copies of all its rows, kept up to date on other machines. A change is confirmed only once a replica has it too. So when a machine dies, the replica that's furthest along takes over, and no confirmed change is lost. Screens that need that machine wait a few seconds.

The cost is that the names on a friend page now come from many machines, asked side by side. And a replica can be a moment behind. So just after Leo changes something, his own reads go to the main machine.

One thing did break. Leo's friend row for Ben is on Leo's machine, and Ben's row for Leo is on Ben's. A transaction runs inside one machine's database, so it no longer covers both. A message and the inbox rows it updates have the same problem.

## Step 9: Keep two copies on two machines in step {#agree}

Leo removes Ben. We change Leo's row, and the service dies before it changes Ben's. Ben's list still shows Leo, and nobody is left to fix it.

{{figure: half-done@stuck}}

> Think first: Leo removes Ben, and their two rows are on two machines. How do both get changed if something dies halfway?

Change one row, and let the other follow. Leo's machine marks his row as ended and answers him. A database already writes every change to a **log**, a list on disk that's only added to, before the change counts as done. So Leo's change is there to follow, even if the service is gone.

A copy worker reads that log and changes Ben's row too. If Ben's machine is down, it tries again until it works. Updating one copy from another's log is **change data capture**.

{{figure: half-done@copied}}

| Option | Verdict |
|---|---|
| The service writes both rows, and retries the second | Breaks: the service can die between the two, and the retry dies with it |
| One transaction across both machines | Works at a cost: both must be up, and each keeps its row locked while it waits for the other |
| Commit one row, and copy the change from the machine's own log | Our pick |

If the worker dies, another carries on from the last change noted as finished, so it may send one change twice. To make that harmless, each friend row now holds a state and a **version**, which goes up with each change.

A row takes a change with a higher version. On equal versions, it takes only "ended", and only if it doesn't say that yet. Any other change writes nothing, so no count moves.

1. Leo's row for Ben goes from version 1, friends, to version 2, ended.
2. The worker sets Ben's row to version 2, ended, and lowers his friend count in the same transaction.
3. The worker dies before noting that it finished. The next one sends the change again.
4. Ben's row already says version 2, ended. Nothing changes, and neither does the count.

Ben's changed row is in his machine's log too, so a worker sends it back to Leo's. Leo's row says the same already. Nothing is written, so nothing more is logged, and the copying stops there.

Lists and checks now count only rows that say "friends". Ben's list may show Leo a moment longer, usually under a second.

Until the copy lands, may Ben still see Leo's posts? No. To open a post, we check the row under its author. Here that's Leo's row, and it has already ended, so Ben is shut out at once.

The other way round, there's a gap. Ben's own row still says "friends", so Leo might open Ben's posts for that moment. We accept that, since Ben hasn't hidden anything from Leo.

Inbox rows follow a new message in the same way, with the message's number as the version. But what you did yourself must show at once. So the service updates the sender's own inbox row before it answers, and the worker's repeat changes nothing.

The cost is a short time when two copies disagree. If Ben's machine is down, that lasts until its replica takes over.

One screen is left. Home needs the newest posts of all Leo's friends, and those friends now live on different machines.

## Step 10: Open home with one read {#home}

Home could look up each friend's newest posts every time it's opened. Over a day, that's {{pull_reads}}. And when Nina opens home, she'd look up {{big_friends}} friends.

> Think first: Leo's friends are spread over all the machines. How does home open with one read?

Get home ready before it's opened. Each person has a home list: rows sorted newest first, and split by the person who reads them. When Maya posts, her post's id is added to each friend's home list, and the post itself stays in one place. Doing the work for every reader at the moment of writing is **fan-out on write**.

{{figure: home-work}}

{{fig:home-work}} compares a day of each. Adding to friends' lists writes {{push_writes}}. Each open then reads one stretch, and loads its twenty posts by id: {{home_loads}}. Together that's far less work.

| Option | Verdict |
|---|---|
| Look up every friend's new posts at each open | Works at a cost: far more work, and a merge at every open |
| Copy posts to lists, but fetch Nina's at each open | Works at a cost: a second path to build and test. It pays when an account has millions of readers, not thousands |
| Copy each new post's id to every friend's home list | Our pick |

Home workers do the copying, reading the same logs as step 9's copy workers. They're a separate group, so a burst of posts never holds up a removed friend.

One worker writes {{copy_rate}}, so the evening peak takes {{home_workers}}, with one to spare.

{{figure: home-copy}}

A post by Nina is {{big_friends}} rows, and one worker writes them in {{nina_fanout_s}}. It works in small pieces, a page of friends at a time, and takes turns between posts. So Maya's post isn't stuck behind Nina's.

A worker that restarts may repeat a piece. That's harmless: a home row's key is the reader, the time and the post, so adding it twice changes nothing.

Ben's home still lists Leo's old posts, so we check again as each post is loaded. An author's friend rows are on the same machine as the author's posts. That machine sees the row "Leo, Ben" has ended, and leaves the post out. A deleted post is left out too.

A home list keeps the newest {{home_length}}. Further back than that, we look up his friends' older posts directly, which is slower but rare.

The cost is a row for every friend of every author, and a post that reaches friends' homes a few seconds late.

Every screen of the app is quick now. The analysts ask about everyone at once.

## Step 11: Let analysts ask about everyone {#analytics}

An analyst asks for last month's likes by country: {{month_likes}}. Our likes are kept by post, not by time. So the app's tables would read every like ever stored to find last month's, then look up each liker's country. Leo's taps would wait for the same disks.

> Think first: An analyst wants last month's likes by country. Why not ask the app's tables, and what do we do instead?

Give the analysts their own copy, laid out for their questions. Our tables keep a row's values together, because a screen wants the whole row. A sum over everyone wants two columns of a great many rows.

{{figure: by-column@rows}}

A **column store** keeps each column's values together instead, split by day.

{{figure: by-column@columns}}

```sql
SELECT country, COUNT(*) AS likes
FROM likes
WHERE day >= '2026-11-01' AND day < '2026-12-01'
GROUP BY country;
```

In this store, each like holds its day and its country. So the question reads two columns of one month, and skips the rest.

| Option | Verdict |
|---|---|
| Run the questions at night, on the app's replicas | Breaks: answers are up to a day old, and we agreed an hour. Each question also reads whole rows on every machine |
| A separate store kept by column, fed from the change logs | Our pick |

A loader reads the same logs as the other workers, and writes the changes to the column store every few minutes. It adds little work to the app's machines.

A like in the log doesn't say which country. So the loader keeps its own copy of the people table, fed by the same logs, and adds the country as it writes. It leaves out the text of messages, which analysts never need.

The loader may see a change twice as well. Each row keeps its key and its place in the log, and the store keeps only the latest. A like taken back is removed there too.

The cost is a second store to run, some minutes behind the app. If the loader stops, its changes wait in the logs, which keep a few days of them. After a longer stop, it starts again from a fresh copy of the tables. So we watch how far behind it is.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. First, Nina posts a photo.

{{figure: flow-post}}

1. Nina's app sends the post to the social service.
2. The service saves one post row on Nina's machine.
3. It answers her. She's done.
4. The machine's change log now holds the new post.
5. A home worker reads it from the log.
6. The worker goes through Nina's friend rows, a page at a time.
7. It adds the post to each friend's home list, Leo's among them, and trims each list to {{home_length}}.

Second, Leo opens home.

{{figure: flow-open}}

1. Leo's app asks for home.
2. The service reads the first stretch of his home list.
3. It loads those posts from their authors' machines. Each post's id starts with its author's.
4. Each machine checks that the author's row for Leo still says friends, and leaves the post out if it doesn't.
5. The service asks for the authors' names and photos.
6. At the same time, it asks for each like count, and whether Leo liked the post.
7. The screen goes back to the app.
8. Leo taps the heart on Nina's photo.
9. The service adds his like row and moves the count, in one transaction on the photo's machine.

Here are the tables, how their rows are sorted, and what each one answers. Likes by person comes from Go deeper.

{{figure: stores}}

## In the interview {#interview}

Spend your time on the keys: for each screen, which rows it reads and in what order. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the screens, the biggest friend list, who sees a post, what analysts ask |
| 10 | Steps 1 to 3: tables, an index for each screen, a friend row on each side |
| 10 | Steps 4 to 6: pages of friends, the like count, shared friends |
| 12 | Steps 7 to 9: chats, splitting the tables, two copies in step |
| 8 | Steps 10 and 11: home, and the analysts' copy |

The question is about records, not services, so write the tables, their keys and two example rows. Do a sum only when it decides something, such as a year of messages against one machine.

Expect a push on one of these. Each is answered under Go deeper.

- What if Leo takes back a request just as Ben accepts it?
- It's mostly reads. Where's the cache?
- What if two people both have thousands of friends?
- How do you add a machine?
- Leo deletes his account. Where are all his rows?
- Why not a graph database?

What each level should show:

{{levels}}

## Recap {#recap}

We went screen by screen, and asked each time for one short stretch of rows.

1. One person's page: each fact once, linked by ids, and posts sorted by author and time.
2. A friend list: a row on each side, sent a page at a time.
3. A like: a row that can't repeat, with a count beside it.
4. Shared friends: check the shorter list against the longer one.
5. A chat: its own record, numbered messages, and an inbox row for each member.
6. Too big for one machine: split each table by the id its lookup starts with.
7. Copies on other machines: change one row, and let the others follow its log. That feeds the second friend row, home and the analysts.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### Requests, blocking, and both acting at once {#requests}

A friend request uses the same two rows, in a waiting state, at version 1. The state says who asked, so Ben sees a request to accept, and Leo sees one he sent. Waiting rows don't say "friends", so they open no pages and appear in no friend list. When Ben accepts, his row says "friends", version 2, and Leo's follows.

Leo and Ben may also ask each other at the same moment. Each row then says "I asked", version 1, when the other's request arrives. Step 9 would ignore an equal version, so this case has its own rule: both want it, so each machine makes its row "friends", version 2.

Leo may take the request back at the moment Ben accepts it. Each machine changes its own row first, so both rows reach version 2 and disagree.

{{figure: request-tie}}

Then the two changes cross. The rule from step 9 settles it: on equal versions, "ended" wins. So both rows end up ended, whichever change arrives first. Ben can always ask again.

Blocking is one more state of the same row, and it wins every tie.

An ended row stays for a month before it's deleted. If it went at once, a late repeat of an older "friends" change would find no row, and bring the friendship back.

When two people become friends, the workers also add each one's recent posts to the other's home.

### Names on a friend row: copy or look up? {#names}

A page of friends needs {{page_size}} names from the people table. They're asked for in one batch, split by machine, and the page waits for the slowest one. Copying the name onto each friend row would save that trip. But then a rename by Nina must reach {{big_friends}} rows.

So we look names up, until a screen has to search by one. Say Leo types "Raj" into the search box of Nina's friend list. Then we need a second copy of the friend rows, sorted by person and then the friend's name. The copy workers keep it up to date, and it pays the price of a rename.

### Where does a cache help? {#caching}

A **cache** is a fast store in memory that keeps answers ready. Our rows are already quick to find, so the design works without one. It helps where the same few rows are asked for all day: names and photos, like counts, and the first page of a popular friend list.

The copy workers see each change in the log, so they update the cache too. A reader that loaded the old row a moment earlier might write it back afterwards. So each cached value carries its row's version, and an older version never replaces a newer one. Values also expire after a few minutes, in case an update is lost.

Whether someone may see a post never comes from the cache or a replica. It's read from the author's main machine. Otherwise Ben could keep opening Leo's posts from an old copy.

If the cache restarts empty, every read goes to the tables. So size the machines without counting on it.

### What else grows with Nina {#big-lists}

**Two long lists.** Nina and another DJ both have thousands of friends, so checking one list against the other is thousands of point lookups. Both lists are sorted by friend, so read them side by side instead, as you'd merge two sorted piles. That reads both in full, so save the answer for a day.

**People you may know.** This looks at friends of friends, too much work to do while Leo waits. Work it out each night in the analysts' store, and save a short list for each person.

**A burst of likes.** All the likes of one photo change one count. Say a tenth of Nina's friends like it in its first minute.

{{figure: like-burst}}

That's {{like_burst}}, and one row takes about {{row_updates}}, so one count is enough here. For a photo liked by millions, split the count into ten rows, add each like to one of them, and sum the ten when reading.

### How many machines, and adding one {#machines}

Messages are the largest table, then likes and posts. Two years of all three need {{machines}}, each with its two replicas.

Then check the reads. At the evening peak, each main machine reads {{rows_per_machine}} if the replicas do nothing. Those rows mostly sit in memory, side by side, so we expect one machine to cope, and we'd measure it first. A busy page such as Nina's can also be read from the replicas.

If the hash pointed straight at a machine, adding one would move nearly every row. Instead it picks one of 1,024 small **buckets**, and a short table says which machine holds each.

{{figure: buckets}}

A new machine takes a few whole buckets from each of the others. A bucket is copied while the old machine still serves it. Then the new one catches up from the log, writes to that bucket pause for a moment, and the table is changed. No other bucket is touched.

### Starting a chat once, and group chats {#inbox-more}

Leo and Maya might both start a chat at the same moment, and end up with two. So the id of a chat between two people is made from their two ids, always the smaller one first. Both attempts then name the same chat, on the same machine, and the second one finds it already there.

Leo's phone may lose the answer after sending "Friday?", and send it again. So the phone gives each message an id. The chat's machine keeps that id, and answers a repeat with the number it already gave.

A group chat only adds inbox rows. A message is still one row, but it updates one inbox row for each member. For a group of twenty that's fine. For thousands, stop copying: keep only what each member has read, and look up the group's last message when an inbox opens.

### Deleting an account {#delete-account}

Most of Leo's rows are under his own id, on one machine: his posts, friend rows, inbox rows and home list. The others are harder to find.

{{figure: left-behind}}

- **His friends' rows for him.** His own friend rows say who they are, so each one is ended through the log, as in step 9.
- **His likes** lie under other people's posts. To find them, keep a second like row under the person who liked. The copy workers write it from the log.
- **His messages.** His inbox rows name his chats. We keep the messages there and show "deleted account", but that's for the product to decide.

His page closes at once: his row in the people table is marked deleted, and every lookup of a person skips it. The clean-up then runs in small pieces. It notes each finished piece, so a restart carries on where it stopped.

The loader carries the same deletes to the analysts' store. A restored backup runs the list of deleted accounts again before it's used.

### Which database, and why not a graph one? {#which-database}

These keys fit most databases. A relational database, such as PostgreSQL, gives us the transactions and indexes used here. Past one machine, we have to add the splitting, or choose one that comes with it.

A wide-column store, such as Cassandra, splits by the first part of the key and sorts by the rest, much as we do. Its transactions across tables are limited or slow, so the like and its count need more care.

A graph database earns its place when live questions go three or more friends deep, such as "how are Leo and this stranger connected?" None of our screens asks that.
