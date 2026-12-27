## The question {#question}

Reddit is a site made of communities. People join the ones they like, post links and text, and vote each post up or down. The best posts rise to the front page, and under each post people reply to each other. Design it.

{{figure: question}}

Here's one problem to keep in mind. Stargazers is a small community, and it's Tuesday, 20:00. {{fig:orders}} shows its four posts in two orders.

{{figure: orders}}

Newest first puts a question with one vote on top. Most votes first puts yesterday's map on top. Which post should be first? Steps 2 and 3 answer it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What decides the order of the front page? | Votes and age together. A good post should rise fast, and be gone in a day or two. |
| Does everyone see the same front page? | No. Each person's page mixes the communities they joined. A community's own page is the same for everyone. |
| How exact must a vote count be? | One person has one vote, always. The number shown may run a few seconds behind. |
| How large do communities and threads get? | From ten members to millions. A big story can draw tens of thousands of comments. |
| What can a moderator do? | Set rules for their own community, ban people from it, and remove posts and comments there. A removal may take a few seconds to show. |

So people post, comment and vote. Each community has a page, each person has a front page, and moderators keep order.

At peak, people open {{home_opens}}. A vote we said yes to must survive the loss of a machine. And a very large thread must open as fast as a short one.

We're not building search, chat, notifications or ads. Pictures live elsewhere, and a post keeps a link to them. And the front page doesn't learn from what you read.

## The numbers that matter {#numbers}

Three sizes decide most of the design. All of them are assumptions.

- **Lists read.** At peak, the front pages need {{list_reads}}. That decides whether a database can serve them.
- **Votes on one post.** A breaking story draws {{viral_votes}}. That decides whether a vote can update the post's total before it answers.
- **One thread.** All the comments under one big story come to {{thread_bytes}}. That decides whether we can send a thread whole.

{{all-numbers}}

## Step 1: Save posts, and one vote per person {#save-votes}

People post and vote, and one person must never count twice. That's harder than it looks: a phone that loses the reply sends the same vote again.

> Think first: Omar's phone sends his up vote twice. How do we make sure it counts once?

Start with one server and one database. Nadia posts a photo in Stargazers, "Comet over the harbour". It becomes a row in a table of posts: its community, title, author, time and vote total.

A vote is a row too. Its key is the post and the person together. That's a **unique key**: only one row may have that pair. The row holds +1 for up, -1 for down, or 0 for none.

One tap changes two rows, so it runs as one transaction: a group of changes that are all saved, or none are.

```sql
BEGIN;
-- make sure Omar has a vote row for Comet; keep the one he has, if any
INSERT INTO votes (post, person, vote) VALUES ('Comet', 'Omar', 0)
ON CONFLICT (post, person) DO NOTHING;
-- lock that row, and read his old vote
SELECT vote FROM votes
WHERE post = 'Comet' AND person = 'Omar' FOR UPDATE;
-- write the new vote, and add the difference to the total
UPDATE votes SET vote = 1 WHERE post = 'Comet' AND person = 'Omar';
UPDATE posts SET total = total + (1 - :old) WHERE id = 'Comet';
COMMIT;
```

`FOR UPDATE` locks the row: anyone else who wants it waits until this transaction ends. So if two copies of the tap arrive together, the second one waits, then reads the vote the first one wrote.

{{figure: vote-row}}

{{fig:vote-row}} follows the total. The first tap takes Comet from 99 to 100. The same tap again adds a difference of 0. Changing to down would add -2.

Looking for his vote first, and adding one if there's none, would fail. Two copies could both look, both find nothing, and both add 1. Greying out the arrow in the app fails too, since the phone itself resends.

The cost: every vote on a post also locks that post's row for a moment. Votes on one post wait in line. That's fine on a quiet evening. Now, which post goes first?

## Step 2: Rank by votes and age {#fade}

Newest first puts Star question on top, with one vote. Most votes first puts yesterday's Moon map on top, and it could stay there for weeks.

> Think first: Newest first shows a post with 1 vote. Most votes shows yesterday's. What order would you want, and how do you get it?

Let votes fade. For every {{fade_hours}} a post has aged, its votes are worth a tenth as much. After a day, that's a hundredth.

This is **time decay**: the older something is, the less it counts. The page sorts by what the votes are worth now.

{{figure: faded}}

In {{fig:faded}}, Comet is 8 hours old, and its 100 votes are worth about 22. Moon map is 32 hours old, and its 1,000 votes are worth about 2.2. So Comet comes first, with a tenth of the votes.

Why not take most votes, but only from the last 24 hours? It works at a cost: a post keeps every vote for a day, then falls off a cliff.

How fast votes fade is our choice. A slow hobby community may want longer than {{fade_hours}}.

One problem is left. A minute from now, every faded number is wrong. Do we work them all out again each time someone opens the page?

## Step 3: Keep a score that time can't change {#fixed-score}

The largest community holds {{big_posts}}. Fading them all again on every open, to show {{page_posts}}, is almost all wasted work.

> Think first: Every faded number changes every minute. But when does the order of two posts change?

Only when someone votes. Every post fades at the same rate, so in an hour all of them lose the same share. {{fig:fading}} shows our four through the night. The lines run side by side and never cross.

{{figure: fading}}

So we turn it around. Rather than take from old posts, give each new post a head start for its posting time.

- Ten times the votes is worth 1 point.
- Being posted {{fade_hours}} later is worth 1 point too.

That's the same trade: a post {{fade_hours}} older needs ten times the votes to keep up. The sum is the **hot score**, and we save it on the post's row. It changes when a vote comes, and never because time passed.

Count the hours from Monday 00:00. Comet has 100 votes, which is 2 points. It was posted at hour 36, which is 3 more, so it scores 5. Moon map gets 3 points for 1,000 votes and 1 for hour 12, so it scores 4.

{{figure: score-parts}}

That's the same order as the faded votes, and it still holds at midnight. In SQL, the points for votes are a logarithm: how many tens you multiply to reach them. 1,000 is 10 x 10 x 10, so 3.

```sql
-- in the same transaction as the vote
UPDATE posts
SET score = log10(greatest(total, 1)) + posted_hour / 12.0
WHERE id = 'Comet';
```

Now add an index: a sorted list the database keeps beside a table. Ours is sorted by community, then score. To show a community's page, read its first {{page_posts}} and stop.

| Option | Verdict |
|---|---|
| Fade every post again on each open | Breaks: millions of sums to show one page |
| Fade recent posts once a minute, in every community | Works at a cost: most communities had no vote that minute, and a new vote waits |
| Save a score that only a vote changes | Our pick |

The cost: each vote now also moves the post in the index. And the fading speed is built into every saved score. To change it, we'd score every post again.

One community's page is ready. But Omar has joined many, and he wants one page for all of them.

## Step 4: Build a front page from many communities {#merge-lists}

Omar joined {{joined}}. His front page should show the best of them, in one order.

> Think first: Each community already has its own sorted list. How do we get one front page for Omar?

Build it when he opens it. Every community uses the same formula and counts hours from the same Monday, so any two scores can be compared.

Reading is now a job of its own, so it gets its own servers, the page service. Posts and votes stay with the write service. The page service does three things:

1. It looks up the communities Omar joined.
2. It reads the top {{page_posts}} of each one's list.
3. It merges them. The best of the list heads goes on the page, the next post in that list steps up, and so on until the page is full.

Building a page at open, from many lists, is **fan-out on read**. Nothing is kept per person.

{{figure: merge@by-score}}

A news feed is often built the other way: a new post is copied to every follower's page ahead of time. Here that breaks. The order depends on votes, and votes never stop. One new score in a community of {{big_members}} could change millions of ready pages.

Copying only the post's id to every member, and ranking at open, works at a cost. One post is still millions of writes, and we'd still read the scores at open.

Our way costs one list read for each community, on every open. Step 6 comes back to that. First, look at Omar's page in {{fig:merge}}. The merge is right by score, and News still has the whole top.

## Step 5: Give small communities a place {#level-communities}

News has millions of members. Its "Bridge reopens" has 100,000 votes and scores 7.5. "Storm warning" has 10,000 and scores 6.75, and News has many more like them. Comet scores 5, though it's the best thing in Stargazers today.

> Think first: Omar joined News and Stargazers. By score, News has the whole top of his page. How do we make room without re-sorting any list?

Judge a post against its own community. For each community, we keep its usual votes. Take the posts that reached its first page this week, sort them by votes, and use the one in the middle, the median. A nightly job works it out.

On a front page, a post's votes are divided by its community's usual. That's **normalization**: judging a value against what's usual for its own group.

In points, dividing by ten is taking off 1. News usually gets 10,000 votes, so we take 4 off each of its scores. Most Stargazers posts this week were small, and its usual is 10, so we take off 1.

{{figure: merge@by-usual}}

Now Comet gets 4, Bridge reopens 3.5, Moon map 3, and Storm warning 2.75. The two communities take turns.

Every post in a community loses the same amount, so its own list keeps its order. We take the amount off as we merge, and save nothing new per post.

Taking one post from each community in turn works at a cost: a community's dullest day gets the same place as another's best.

A tiny community could now win a place with two votes. So a usual never counts as less than {{usual_floor}}. A community's own page doesn't use any of this.

The page is right. But each open reads many lists, and evening is coming.

## Step 6: Serve the evening peak {#lists-in-memory}

At the evening peak, people open {{home_opens}}. Each open reads the lists of {{joined}}, so that's {{list_reads}}. One database answers about {{db_reads}}.

> Think first: {{home_opens}}, each reading the lists of {{joined}}. What would you keep in memory, and how many copies of it?

{{figure: list-load}}

Keep what every page reads in a **cache**: a fast store that keeps copies in memory, such as Redis. Everyone who joined News reads the same News list. So we need one list per community, not one per person.

The cache holds:

- each community's top {{list_length}}, as ids and scores, kept sorted, with its usual votes;
- the posts themselves, by id;
- for each active person, the communities they joined and their votes of the last week, so the page can color the arrows Omar already tapped.

An open reads its lists, merges them, and then fetches the {{page_posts}} by id. After a post or a vote is saved, the write service adds that post to its community's list, or updates its score there. Then it trims the list to its length. So a post from far down comes in when its votes rise.

| Option | Verdict |
|---|---|
| Add copies of the database | Works at a cost: {{db_copies}} of everything we store, to read the same small part |
| Keep each person's finished page for a few minutes | Works at a cost: one person opens it a few times a day, so most opens still build it |
| Keep each community's list in memory | Our pick: about {{cache_machines}} |

Speed decides that count, not memory: the lists, posts and votes come to about {{cache_memory}} in all.

The cost is that each score now lives in two places. If the write service saves a vote and dies before it updates the list, the list stays behind until the post's next vote. The database is the one that's right. If we lose a list, we build it from there again.

That gap is still open. And at 21:00, the comet flares.

## Step 7: Count a burst of votes {#vote-burst}

The news spreads, and everyone wants Nadia's photo. Comet now gets {{viral_votes}}, and every one of them has to change the same row.

> Think first: {{viral_votes}} land on one post, and one row takes about {{row_updates}}. What do we do?

Why so few? A vote we said yes to must survive a dead machine. So the database answers only when a second machine, its standby, has saved the vote too. That holds the lock on Comet's row for about {{lock_ms}}, and only one vote can hold it at a time.

{{figure: one-row}}

One row that so many writers must change is a **hot row**. So take the total out of the vote.

The write service now writes two new rows in one transaction: Omar's vote row, as before, and a small note, "Comet, up +1", in a table of votes to count. Nobody else is changing those rows, so nobody waits, and Omar gets his answer.

A note keeps ups and downs apart, because step 9 needs both. If Omar switched to down, his note would say "up -1, down +1". A repeated tap leaves no note.

Once every {{counter_s}}, a background worker we call the counter adds up the waiting notes.

{{figure: vote-notes}}

```sql
BEGIN;
-- delete Comet's notes, and add what they held to its total
WITH used AS (
  DELETE FROM vote_notes WHERE post = 'Comet' RETURNING ups, downs
)
UPDATE posts
SET total = total + (SELECT COALESCE(SUM(ups - downs), 0) FROM used)
WHERE id = 'Comet';
-- then work out the score again, as in step 3, and mark the post
COMMIT;
```

The notes go and the total changes together. If the counter dies halfway, neither happened, and the next counter finds the notes still there. So a crash can't lose a vote, or count it twice.

Then the counter sends the new score to the cache. It could die just before that, which is step 6's gap.

So the same transaction also marks the post "tell the cache", and the mark goes only when the cache has the row as it now stands. Step 12 shows how we check that. A new post leaves the same mark.

| Option | Verdict |
|---|---|
| Split the posts over more databases | Breaks: Comet is still one row, in one of them |
| Add up in memory, and save now and then | Breaks: if that machine dies, votes we said yes to are missing |
| Split the total into many part totals | Works at a cost: every new score has to read all the parts |
| Put votes on a log, a list of events that workers read in order, such as Kafka | Works at a cost: one more system, and a vote read twice after a crash must be caught |
| Save a note with the vote, and add up once a second | Our pick |

The cost: a total runs about a second behind. Omar doesn't notice, because his own app shows his arrow and adds his vote at once.

Votes are fine now, and everyone is talking.

## Step 8: Store comments and their replies {#store-comments}

Ravi comments on Comet, and Nadia answers him. Someone will answer Nadia, and so on, as deep as people like. Opening a thread needs its whole shape.

> Think first: People reply to replies, as deep as they like. How would you store that, so one read brings the whole thread?

Make each comment a row. It holds its writer and its text, the post it's under, and its parent: the comment it answers, or nothing at the top of the thread. A tree kept this way is an **adjacency list**.

{{figure: comment-rows}}

A reply is one new row, and no other row changes. So people don't wait for each other.

Why keep the post on every row, when the parent leads there? So that one read finds the whole thread. An index sorted by post, then parent, keeps those rows together.

```sql
-- every comment under Comet: one read
SELECT id, parent FROM comments WHERE post = 'Comet';
-- only the replies to Ravi
SELECT id FROM comments WHERE post = 'Comet' AND parent = 'Ravi';
```

| Option | Verdict |
|---|---|
| The whole thread as one document on the post | Breaks: every new comment changes that document, so writers wait in line again |
| Only the parent, read one level at a time | Works at a cost: a deep thread takes a trip to the database for every level |
| Each comment's whole path, such as Ravi/Nadia | Works at a cost: paths grow with every level, and they sort by path, not by votes |
| The parent and the post on each row | Our pick |

People vote on comments the way they vote on posts, with the same notes and the same counter.

The cost: the database hands back rows, not a tree. A thread service links each row to its parent in memory. We have the tree, but which comment comes first?

## Step 9: Put the best comments first {#best-comments}

The easy rules get this wrong. Three comments sit under Comet:

- Ravi's "It's closest at 22:00" has 90 votes up and 10 down.
- An early "First!" has 300 up and 200 down.
- Lena's "Nice!" is new, and has 2 up.

> Think first: One comment has 90 up and 10 down, another 2 up and none down. Which goes first, and by what rule?

Up minus down puts "First!" on top, with 100 to Ravi's 80. It got there early, though 4 in 10 voters disliked it.

The share of up votes puts Lena on top, with 2 out of 2. But two votes tell us very little.

So ask a more careful question: given these votes, how low could the true share still be? That's the low end of a **Wilson score**, a range the true share probably lies in. We use the 95% range. Few votes make it wide, so its low end is far down.

{{figure: careful-share}}

{{fig:careful-share}} shows it. Ravi's share could be as low as 83%, "First!" 56%, and Lena's 34%. So Ravi leads, and Lena can still climb as votes come in.

The counter keeps each comment's ups and downs, from step 7's notes. When they change, it works out this share and saves it on the row. The index from step 8 gets it as a third part: post, parent, then share. So replies to one comment come out best first.

Why not the hot score, as for posts? It works at a cost. Newer comments would push a good answer down while people are still reading. In a thread, a good answer should stay on top.

The cost: a new comment starts low, and depends on people who scroll. Sorting by newest stays one tap away.

But Comet's thread is heading for {{big_thread}}.

## Step 10: Open a very large thread {#big-thread}

Sent whole, Comet's thread is {{thread_bytes}}. On a phone with a good connection, that's {{thread_wait}} of waiting, and most people read only the first few screens.

> Think first: The thread has {{big_thread}}, and we can send {{page_comments}}. Which ones, and in what order do we find them?

{{figure: thread-size}}

Send the best {{page_comments}}, and leave a "more replies" line wherever something was cut.

To choose them, walk the tree from the top. Put the top comments in a **priority queue**, a list that always hands you its highest score first. Take the best one, and add its replies to the queue. Repeat until the page is full.

{{figure: thread-walk}}

{{fig:thread-walk}} fills a page of four. Ravi goes first, and his replies join the queue. Then come Nadia, "First!" and Omar, while Lena and "Second!" stay behind "more replies".

A comment only enters the queue once its parent is taken. So no reply ever shows up without what it answers.

| Option | Verdict |
|---|---|
| Send only the top-level comments | Works at a cost: good answers are often replies, so readers tap again and again |
| Take the highest scores, wherever they are | Breaks: a reply can come without the comment it answers |
| Walk from the top, best first, until the page is full | Our pick |

Everyone who opens Comet gets the same first page. So we build it once and keep it in the cache for {{thread_ttl}}. A build reads only ids, parents and scores, about {{tree_bytes}} from the index. Then it reads the text of the comments it chose.

A tap on "more replies" reads the next replies under that one comment, best first, from the same index.

The cost: a good reply under a poor comment stays hidden until someone opens it. And the page can be {{thread_ttl}} old, so the app adds your own new comment itself.

A crowd this size also brings people who aren't there for the comet.

## Step 11: Check each community's rules {#community-rules}

Stargazers allows no links to shops. At 21:20, a shop posts "Half-price telescopes", with a link.

> Think first: Each community has its own rules and its own moderators. Where do we check them, and when?

Check on our server, before the post is saved. In the app, it would fail: a script can call our server without the app.

Rules are rows of data, not code. Each one says which community it's for, what to look for, and whether to refuse the post or hold it. So Vera, who moderates Stargazers, changes a rule herself, and it applies to the next post.

A members table says what each person is in each community: member, moderator or banned, and until when. What you may do depends on your role in that place, which is **role-based access**. Vera is a moderator in Stargazers. In News, she's just a member.

{{figure: rule-check}}

A held post is saved, but only the moderators see it. When one of them approves it, it joins the community's list like any new post.

A ban covers comments and votes too. Every vote is checked against the same members table before it's saved.

The cost: every post and comment waits for these checks. So only quick ones run here: words, links, the age of the account. Slow ones, such as reading a picture, run after the post is up.

A rule only catches what someone thought of. The shop's next ad is a picture, with no link.

## Step 12: Take a removed post down everywhere {#take-down}

At 21:25, Vera removes the picture ad. Its id already sits in the Stargazers list, and on front pages being built right now.

> Think first: Vera removes the ad, but its id is already in lists and on pages being built. How do we make it vanish from all of them?

Don't hunt for copies. The lists hold only ids, and every page fetches its posts by id just before it's sent. So write the removal where every page will look.

One transaction marks the post's row removed, and records who did it and why. That's a **soft delete**: the row stays, so a mistake can be undone. It also leaves the "tell the cache" mark from step 7. Then the write service replaces the cached copy of the post with one that says "removed".

{{figure: removal}}

Any page loaded from then on skips the ad, whichever list its id came from. The id leaves the list a moment later. The ad's own link says that moderators removed it.

A removed comment shows as "removed", so the replies under it keep their place.

Deleting the id from every list isn't enough. A page that had just read the list would still show the ad, and so would its link.

A page that skips posts would come out short, so it asks each list for a few spare ids.

Old copies need care too. A slow server could put the old, unremoved copy back. So each row has a version number that goes up with every change, and the cache refuses a lower one. The counter sends the whole row, so a new vote total can't bring the ad back either.

If the write service dies before it changes the cached copy, the mark is still there, and the counter finishes the job. A mark cleared too early would leave the ad up. So it's cleared in one update, and only if the row hasn't changed since:

```sql
-- the cache now has version 5 of the ad
UPDATE posts SET tell_cache = false
WHERE id = 'Telescope ad' AND version = 5;
```

Say the counter sent version 5, and Vera's removal has just made it 6. Nothing matches, the mark stays, and version 6 is sent too.

One delay is left. A thread's first page is kept with its text, so a removed comment can show for up to {{thread_ttl}} more. That's within the few seconds we agreed.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Omar's vote.

{{figure: flow-vote}}

The second is his front page. It never touches the database, unless the cache is missing something.

{{figure: flow-home}}

And here's what each part keeps. The database is right, and everything in the cache can be built from it again.

{{figure: stores}}

## In the interview {#interview}

Spend your time on the ranking and the burst of votes. Most candidates can draw a cache. Fewer can say why a saved score stays right as posts age. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what orders the page, how exact votes are, how large things get |
| 5 | Step 1: posts, and one vote per person |
| 12 | Steps 2 to 5: fading, the saved score, the merged page, small communities |
| 11 | Steps 6 and 7: lists in memory, and the burst of votes |
| 7 | Steps 8 to 10: storing, ordering and opening a large thread |
| 5 | Steps 11 and 12: rules, moderators and removals |

Do a sum only when it decides something: the list reads, the votes on one row, the size of a thread.

Expect a push on one of these. Each is answered under Go deeper.

- Omar scrolls to page two, and the order has changed. What does he see?
- Everyone opens the same thread. Can one cache machine send it?
- The database dies in the middle of the burst. What's lost?

What each level should show:

{{levels}}

## Recap {#recap}

One idea carried most of this: a score that only a vote can change.

1. One vote per person, by a key of post and person.
2. Votes that fade, turned into a saved score with a head start for newer posts.
3. A front page merged at open, with each community's usual votes taken off.
4. One list per community, in memory.
5. A burst of votes saved as notes, and added up once a second.
6. Comments as rows that name their parent, ordered by a careful share.
7. The best page of a large thread, built once for everyone.
8. Rules and roles kept as data, and a removal written where every page looks.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

Read these once the core makes sense.

### Page two, while the order moves {#next-page}

Omar reads page one, then scrolls. In that minute, a new post called Aurora took the top, and everything moved down one place.

{{figure: next-page}}

Each page here holds two posts. If page two means "places 3 and 4", he sees Bridge reopens twice. Asking for "posts below the last score he saw" is better, but votes change scores. A post that climbs past that mark is never shown to him.

So when he opens the page, we merge the first {{kept_ids}} he would see, and keep them in the cache for {{kept_min}}. The app sends back a **cursor**, a marker that says where his last page ended, and page two carries on from there. Removed posts still vanish, since each page fetches its posts by id. If the ids are gone, he starts again from the top.

The cost: every open reads that far down each list, and many people never scroll. At the peak, the kept ids come to {{kept_bytes}}. When he nears the end, we merge again and leave out the posts he's seen.

### Joined 2,000 communities, or none {#many-or-none}

Someone in 2,000 communities would need 2,000 list reads for one page of {{page_posts}}. So an open reads at most {{list_cap}}. We take the communities that person visits most, and fill the rest from the others, in a fixed order. Every hour we move on to the next ones, so every community gets its turn.

All visitors with no account share one page, merged from a set of large public communities. It's built every few seconds and kept in the cache.

### One list or thread that everyone reads {#everyone-reads}

A cached value that too many people read is a **hot key**: its one machine can't keep up. Check before you fix it.

The News list is in {{news_share}} of front pages, so it gets {{news_reads}}. One cache machine takes {{cache_rate}}. It fits.

Comet's thread is different, because its page is large. At the height of the story, there are {{comet_opens}}, and the first page is {{first_page_bytes}}. That's {{comet_traffic}}, and one cache machine sends about {{cache_traffic}}. It doesn't fit.

So each machine of the thread service keeps a hot page in its own memory for a second. The cache then sends it once a second to each machine, not to every reader.

When the page is {{thread_ttl}} old, one machine claims the rebuild, and the others serve the old copy until the new one is ready. The cost: a removed comment can show for that second too, on top of the {{thread_ttl}}.

### Splitting the database {#split-database}

A normal busy hour brings {{votes_peak}} across the whole site. Add Comet's burst, and that's {{votes_burst}}. One database saves about {{db_saves}}, so it falls short.

A year of vote rows is also {{votes_year}}, a lot for one machine to copy or repair.

So we split it into **shards**, databases that each hold one part of the data. We split by post. A post's row, votes, notes and comments all live together, so a vote is still one transaction. Each shard has its own standby and its own counter. Filled to half of what each can save, that takes {{shards}}.

{{figure: shards}}

The cost shows when a community's list is lost. Its posts are on every shard. So we ask each shard for its best {{list_length}} there, and merge the answers.

Who joined what, and who's banned where, is split by person. That's how both the page service and the checks ask for it. Each community's rules and usual votes are small, so they stay on one database, with copies in the cache. The nightly job asks every shard for the posts it needs.

If Omar's recent votes are lost from the cache, his votes sit on every shard. But a page only needs his arrows for its own {{page_posts}}. Each vote's key starts with the post, so we look them up by post and person.

### A post too hot for one database {#hotter-post}

Comet's burst fits on one shard. A post {{hotter}} hotter would bring {{hotter_votes}}, and no shard takes that.

Then split that one post's votes, by voter. Using half of each shard, that takes {{hotter_shards}}. Each one holds its own voters' rows and notes, and its counter keeps a part total. Once a second, the post's home shard adds up the parts.

Omar's id always picks the same shard. So a second tap still meets his first one at the unique key.

The switch needs care. The home shard keeps a small row for the post that says "split" or not. Every vote reads it under a shared lock, which many can hold at once. The switch needs the lock alone, so it waits for the votes already running, then writes "split".

So each vote is either saved before the switch, or sees "split" and goes to its voter's shard. The write service remembers that, so later votes go straight there. From then on, the old rows on the home shard no longer change. A voter's first tap after it reads their old vote there, and the new row starts from that.

### When a machine stops {#machine-stops}

**The database.** Every vote we said yes to is on a standby too, so none is lost. The switch to the standby is a **failover**, and takes about half a minute.

Pages keep loading from the cache. New votes and posts fail, so the app keeps them and sends them again. The unique key makes a repeated vote safe.

A post or a comment has no such key. So the app picks its id before the first send, and sends the same id again. The id is unique in the database, so a repeat finds the first one and adds nothing.

Two more rules make this hold. The old database must refuse writes from then on, or we'd have two. And we run two standbys and wait for either one, so a dead standby doesn't stop the votes. The one with every vote takes over.

**The counter.** A row in the database names the machine that counts, and that machine renews its claim every second or two. After {{dead_s}} without that, another machine takes it.

{{figure: counter-stops}}

Votes are saved all along, but the order stands still. In that time, Comet collects {{notes_waiting}}. The new counter adds up {{counter_rate}}, so it catches up in a second or so.

If the first one was only slow, both may run for a moment. That's safe: a note deleted by one isn't there for the other, and the cache refuses an older version.

**A cache machine.** Each one has a copy on a second machine, a moment behind, so step 6's count becomes {{cache_with_copies}}. After a switch, the counter sends again every post that changed in the last minute.

If both are lost, we build the lists again from the database, one build per list. Until a list is back, front pages leave that community out.

### Votes that shouldn't count {#fake-votes}

Someone can make a thousand accounts, with one vote each. Look for votes that move together: new accounts, shared addresses, the same posts in the same minute.

Keep such a vote, but don't count it, and don't tell the voter. An account that sees its votes refused learns what to change.

So each vote row also says whether it counts. A note then holds the change in what counts, so a tap on an uncounted vote changes no total. If a later check decides a counted vote was fake, one transaction locks the row, marks it uncounted, and writes a note that takes it out. When that voter changes the vote later, it can't be taken out a second time.

A class of students on one network can look like a ring, so a person reviews the large cases.

### Downvotes and other orders {#other-orders}

A total can be zero or below, and those have no logarithm. The step 3 formula gives them no points, so they rank as a post with one vote. To push bad posts down, count points the other way: a total of -100 gets -2.

Other orders are other lists. Top of the week uses votes only, from posts of the last seven days, and a job rebuilds it every hour. Rising compares a post's last hour with what's usual for its age. Controversial wants many votes, split close to half and half, so the counter saves a post's ups and downs too.

Some sites divide votes by a power of the age, such as the age times itself. Then time alone can swap two posts, and saved scores go stale. It's a fine choice if you score the newest thousand posts or so again every minute.
