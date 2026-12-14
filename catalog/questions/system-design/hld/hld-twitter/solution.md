## The question {#question}

Build a short-message app. People post short texts and follow each other. Each person reads a timeline: the newest posts of everyone they follow. Posts arrive all the time, and one account can have tens of millions of followers.

Show how a post reaches its followers, and how a timeline is built and refreshed. Show how replies and reshares, posts that pass another post on, point back to the original. And keep timelines fast when big news breaks.

{{figure: question}}

We'll follow a few people the whole way. Rosa follows about {{avg_follows}}. Two are her friends, Dev and Tomas. One is Meridian, a news account.

Here's one problem to keep in mind. Dev has a few hundred followers, and Meridian has {{celeb_followers}}. {{fig:two-authors}} shows a post from each.

Should both posts reach their followers the same way? Step 5 answers it.

{{figure: two-authors@problem}}

## What we're building {#scope}

Ask before you design.

| You ask | They say |
|---|---|
| How many people read, and how often? | {{dau}} read their timeline each day, about {{reads_per_user}} each, refreshes and scrolls included. |
| How many posts are written? | About {{posts_per_day}}. In a major news event, {{event_factor}} the usual rate for about {{event_minutes}}. |
| How big do accounts get? | The biggest has {{celeb_followers}}. About {{big_accounts}} have more than {{push_limit}}. A reader follows about {{avg_follows}}, and about {{big_followed}} among them. |
| What order, and how fresh? | Newest first, no ranking for now. A post reaches followers within {{deliver_s}}, and its author sees it at once. A refresh must never miss a post. |
| What do replies, reshares and mentions need? | A reply links to the post it answers, and you can open the whole thread: a first post and every reply under it. A reshare shows the original. A mention puts the post on that person's mentions tab. |
| Are like counts shown, and how exact? | Every post shows its likes. A second or two behind is fine, but a like never counts twice. A popular post can get {{viral_likes}}. |
| What happens in a major news event? | Everyone posts and refreshes. Reading must keep working, and people following the news get posts on time. |
| Can posts be deleted? | Yes, and they should leave timelines within seconds. No editing. |

A page loads within {{page_ms}}, even at the busiest hour. We're not building search, images and video, direct messages, or notifications. The timeline isn't ranked, and trending topics wait for Go deeper.

## Step 1: Build the timeline when it's read {#build-on-read}

Rosa opens the app and wants the newest posts of everyone she follows. Start with the simplest design that does that.

> Think first: What's the least we store, and how do we show Rosa the newest posts of everyone she follows?

> Know first: a post's id starts with the time. It's one 64-bit number: the time in milliseconds, then the number of the server that made it, then a counter. Ids sort by time, no two are equal, and each server makes its own without asking anyone. So the newest post has the biggest id.

Two tables are enough. Posts holds one row per post: its id, its author, its time and its text. Follows holds one row per follow, such as "Rosa follows Dev".

{{figure: tables}}

Each table gets an index: a sorted copy of some of its columns, so a lookup by them is quick. Posts is indexed by author, then id, so an author's newest posts are one short read. Follows is indexed twice: by follower, for whom Rosa follows, and by the account followed, for who follows Dev.

When Rosa opens the app, her phone asks the timeline service, the server that builds pages. It reads whom she follows and their newest posts, and returns a page of {{page_posts}}. The query joins the two tables: it matches each of Rosa's follows with that account's posts.

```sql
-- Rosa's page, built when she opens the app
SELECT p.id, p.author, p.text
FROM follows f
JOIN posts p ON p.author = f.followee
WHERE f.follower = 'rosa'
ORDER BY p.id DESC
LIMIT 20;
```

{{figure: rosa-page}}

This page is Rosa's **home timeline**: the posts of everyone she follows, newest first. It's built from scratch each time, so it's always right.

That's fine for a small app. But every page reads the newest posts of about {{avg_follows}}, and waits for the slowest. And so far a post is plain text. Nothing points from a reply to what it answers.

## Step 2: Link replies, reshares and mentions {#links}

Before the cup final, Meridian posts the line-ups. Dev replies, and mentions Rosa. Tomas reshares Meridian's post. Each new post must point back, and Rosa must be able to open the whole thread.

> Think first: Dev replies to Meridian's post and Tomas reshares it. What does each new post store so it points back?

Give a post row three more ids:

- `reply_to`, the post it answers. Dev's reply points at the line-ups.
- `thread`, the first post of its thread. A reply copies it from its parent.
- `reshare_of`, the original. Tomas's reshare is a tiny post with no text of its own.

{{figure: reply-thread@rows}}

Copying the thread id is the trick. One read of an index on `thread` returns every post in the thread, in id order. Without it, we'd follow `reply_to` links one at a time, each read waiting on the last. Copying a value into a row so a read needs no walk or join is **denormalization**.

```sql
-- the whole thread of the line-ups, in one read
-- (:lineups is the line-ups post's id)
SELECT id, author, text
FROM posts
WHERE thread = :lineups
ORDER BY id;
```

{{figure: reply-thread@thread}}

A reshare stores no text. A page shows the original's body, its text, so deleting the original removes it everywhere.

A mention adds a row to a Mentions table, looked up by the person mentioned. It's written in the same transaction as the post: a group of writes that all happen or none do. Rosa's mentions tab reads her rows, newest first.

Rosa follows both Tomas and Meridian, so the line-ups reach her twice: as Meridian's post, and as Tomas's reshare. The merge drops a second entry with the same original.

The links cost three ids per post and a row per mention. But every page still reads every account Rosa follows, and the busiest hour has far more pages than posts.

## Step 3: Make reading a page one read {#ready-timelines}

Let's count. At the evening peak, the busiest hour of the day, readers load {{peak_read_qps}}.

Each page built on open reads about {{avg_follows}}, one lookup per account. That's {{pull_all_lookups}}.

> Think first: Pages far outnumber posts. When should the work of building a timeline happen?

Turn it around, and do the work once per post, when it's written. Copy each new post into the list of every follower who reads regularly. At peak that's {{peak_inserts}}.

{{figure: work-chart}}

Caches could carry those lookups, so this is a trade: far fewer operations, and one read for a page's ids instead of hundreds.

| Option | Verdict |
|---|---|
| Keep building on open, with each account's newest posts cached | Works at a cost: every page still makes hundreds of lookups on many machines, and waits for the slowest |
| Copy whole posts into each follower's list | Works at a cost: one copy of the text per follower, and a delete must find every copy |
| A list of small entries per reader, filled when a post is written | Our pick |

So keep a ready timeline for each reader: a list of small entries, newest first. It lives in a cache such as Redis, a fast store in memory that keeps answers ready. The lists are split by reader over many cache machines, called nodes, so Rosa's whole list sits on one node.

{{figure: one-entry}}

An entry holds three ids. The post id orders the list. The author lets an unfollow drop that author's entries. The original lets the merge show a reshared post once.

When Dev posts, the post service saves the post, adds the entry to Dev's own list, and answers him. So Dev sees his post at once.

The rest happens later, through a log, such as Kafka. A log is a list of messages that only grows, and each reader works through it at its own pace.

> Know first: the outbox. The post service saves the post and an event row, "Dev posted", in one transaction. A small relay reads new event rows and puts them on the log. So a post is never saved without its event, even if a server dies between the two.

Fan-out workers, the servers that do the copying, read the log. For Dev's post, a worker asks Follows who follows Dev, and adds the entry to each of their lists, Rosa's among them.

{{figure: dev-posts}}

This is **fan-out on write**: each post is copied into every follower's timeline when it's written. Step 1's way is fan-out on read. People also call them push and pull.

A page now reads {{page_posts}} entries from Rosa's list. Then it loads their bodies in one batch from a post cache, a cache in front of Posts, looked up by post id. On a miss, when the cache doesn't hold a post, the timeline service reads Posts and fills the cache.

The price is one insert per follower for every post, and followers see a post within {{deliver_s}}, not at once. Dev still sees his own at once.

There's a catch, too. Entries land in the order the workers reach them, so a slow one can land below a post Rosa has already seen.

## Step 4: Refresh without missing a post {#refresh}

Dev posts at 20:00:00, and Tomas a second later. Tomas's worker is quick, so his entry reaches Rosa's list first. She refreshes and sees it on top.

Dev's worker is slower. His entry lands at 20:00:03, below Tomas's, since its id is smaller.

> Think first: Rosa's app has Tomas's post on top. What should her next refresh ask for, so Dev's late post isn't missed?

{{figure: two-posts@first}}

The obvious answer fails. Her next refresh asks for ids above Tomas's, and Dev's post sits below it, so she never sees it. Asking for "page two" fails too. New posts on top shift every page, so posts repeat or vanish.

Paging uses a **cursor**: a marker of where a page ended, so the next page starts there. Rosa's app keeps two: the newest id it has shown, and the oldest. Scrolling down asks for ids below the oldest.

A refresh needs one more fact: which posts might still land. So each second the workers publish a mark: the time of the oldest post not yet in every list. It counts posts still waiting in the outbox. It also takes off a margin of a second or two, for slow saves and server clocks that disagree.

Ids start with the time, so the mark works as an id. Every response from the server carries it. The server reads the mark before it reads the list, so a post that lands in between is still covered.

The next refresh asks for ids from the earlier of two points: the last mark, or the newest id shown. That point itself is included, and the app drops posts it already shows. If more than {{page_posts}} posts sit above that point, the app asks for the next page down until it reaches it.

{{figure: two-posts@second}}

When Rosa refreshed, Dev's fan-out hadn't finished, so the mark was at or before 20:00:00. Her next refresh asks from there on, and Dev's post is in that range. The app gets Tomas's post again, drops it, and adds Dev's below it.

The workers write the mark to one small cache entry, which every timeline server reads once a second. A stale mark is only earlier, which is safe. The app takes a new mark only from a refresh, since a scroll's later mark could pass a post still landing.

A fixed look-back of a few seconds would be simpler. But a post stuck behind a stalled worker can be later than any look-back, and the mark waits for it. It costs each refresh a few posts the app already has.

Every post is still pushed the same way. Dev's goes to a few hundred lists. Then Meridian posts, and its post goes to {{celeb_followers}}. Remember the problem from the start.

## Step 5: Handle accounts with tens of millions of followers {#big-accounts}

Meridian posts at 20:00:02. That one post means {{celeb_followers}} inserts, one per follower.

> Think first: Meridian has {{celeb_followers}}. Should its post reach them the way Dev's does?

The fleet, all the fan-out workers together, makes {{fanout_capacity}}. So Meridian's post takes all of it for {{celeb_push_s}}.

The promise is {{deliver_s}}. And every other post, Dev's included, waits behind it.

{{figure: fleet-time}}

| Option | Verdict |
|---|---|
| Push Meridian like anyone else | Breaks: {{celeb_push_s}} of the whole fleet per post, and every other post waits |
| Split Meridian's followers into chunks for many workers | Breaks: it spreads the work but not the total |
| Give big accounts their own workers | Works at a cost: to meet the promise they need {{celeb_need}}, several times today's fleet, idle between big posts |
| Build every timeline on open again | Breaks: every page reads every followed account, the cost step 3 removed |
| Push ordinary accounts, pull big ones when a page is read | Our pick |

Pulling cost too much in step 3 because every page pulled from hundreds of accounts. Big accounts are few, and each is read by millions. Pulling only them adds a few lookups a page, and saves millions of inserts a post.

Draw a line. An account with more than {{push_limit}} is marked big in Follows.

A worker doesn't push a big account's post. It appends the post's id to that account's own short list of newest ids, kept in the post cache. Meridian's own timeline still gets the entry from the post service, like every author's.

Beside Rosa's list sits a second small list: the big accounts she follows, about {{big_followed}}. Follow and unfollow keep it current. A page reads Rosa's list and the newest ids of each big account she follows, and merges them by id. The cursors and the mark apply to the merged result.

{{figure: two-authors@answer}}

Rosa's list holds Tomas's post and Dev's, from 20:00:01 and 20:00:00. Meridian's list holds its post, a second newer. Merged by id, Rosa's page reads Meridian, Tomas, Dev.

{{figure: big-lists@network}}

Pushing ordinary accounts and pulling big ones is **hybrid fan-out**. It costs two paths to build and test. And each page now reads about {{big_followed}} more lists, on other machines, at the busiest rate in the system.

## Step 6: Merge the big accounts without network calls {#merge-on-node}

Count those extra lookups. At peak they come to {{merge_lookups}}, about {{big_followed}} for each page, on many machines.

> Think first: Every page merges about {{big_followed}} big lists. Where should those lists live?

Nothing breaks yet, since the lookups can run at the same time. But a page waits for the slowest of them, and the post cache serves millions of extra reads. So this step is a trade: fewer lookups, and the ids read from one machine.

The big lists are few and small. Each keeps its newest {{big_recent}}, and all of them together take {{big_lists_bytes}}. So copy every big list onto every timeline cache node, beside that node's share of readers' lists. Keeping copies of the same data on several machines is **replication**.

{{figure: every-node}}

When Meridian posts, the workers append its id to its list on every node. That's one write per node, a few hundred, against {{celeb_followers}} if pushed. A page now asks one node: the one holding Rosa's list.

On that node, a script does the merge: a small program the cache runs on its own data in one step, as Redis allows. It merges Rosa's list with her big lists and drops a second entry with the same original. It returns a page of ids, plus a few spare in case some drop out later, such as deleted posts.

{{figure: big-lists@on-node}}

| Option | Verdict |
|---|---|
| Read the big lists from the post cache, as in step 5 | Works at a cost: about {{big_followed}} lookups a page on many machines, and the page waits for the slowest |
| Give each big list its own cache node | Works at a cost: still a lookup per big account per page |
| Copy every big list onto every timeline cache node | Our pick |

A node that restarts loads the big lists from the author index on Posts before it serves a page. In exchange, each big post is written to every node, and the copies take {{big_lists_bytes}} on each, a sliver of its memory.

The big lists are tiny, then. But how much memory do the readers' own lists take?

## Step 7: Fit every timeline in memory {#memory}

Every post adds an entry to about {{avg_pushed}}. So the lists grow by {{list_growth_day}} a day, one copy, and they never stop.

> Think first: The lists grow with every post. Who gets a list, and how long is it?

Bound them. Only people active in the last month get a list. Each list is capped at its newest {{timeline_len}}, about {{days_held}} of posts for an average reader. An older entry falls off the end.

{{figure: memory-bars}}

One copy of every list takes {{timeline_bytes}}. We keep two copies on different nodes, so losing a node empties no one's list. That's {{fleet_bytes}}.

A node gives {{node_usable}} to readers' lists. The rest holds the big lists and the cache's own records. So we need {{cache_nodes}}, one of them spare.

| Option | Verdict |
|---|---|
| Keep every entry for everyone | Breaks: {{list_growth_day}} more every day, for ever |
| A capped list for every account ever made | Works at a cost: memory for people who may never come back |
| A capped list for people active in the last month | Our pick |

Now Rosa comes back after six weeks away, and she has no list. Her first page builds one as step 1 did, and saves it. Reading the cache, and on a miss loading from the database and filling the cache, is **cache-aside**.

{{figure: rosa-away}}

The order matters. Her page first makes an empty list on her node, marked as building. Then it reads Follows and Posts, and merges what it finds into that list, skipping ids already there.

Workers add only to lists that exist, checking and adding in one script. So a post that arrives during the build lands in the new list.

A worker never starts a list it didn't find. If it did, Rosa's first page would find a list of one post and show that as her timeline.

That leaves a returning reader's first page as slow as step 1, and scrolling past the end of a list too. Every other page is one read from memory now. Then the cup final ends.

## Step 8: Serve one post that every page shows {#hot-post}

The final whistle goes. Meridian posts the result, and everyone opens the app. Pages run at {{event_read_factor}} the evening peak: {{event_pages}}.

> Think first: {{hot_share}} of all body lookups are for one post, and its body lives on one cache node. What do we do?

First, check what holds. A page is one script that reads a few lists, so each timeline cache node gets about {{node_list_reads}}. One node serves {{cache_node_reads}}, so that's fine.

Body lookups come to {{event_body_reads}}. The post cache has nodes enough for them, spread over many posts.

One post doesn't spread. {{hot_share}} of body lookups are for Meridian's result post: {{hot_post_reads}}. The post cache is split by post id, so all of them reach one node.

{{figure: result-post}}

Meridian's post is a **hot key**: one key so popular that its machine gets more than it can take. More post cache nodes don't help, since the post still lives on one of them. Pushing it into every list doesn't either. The lists hold ids, and the body still comes from one node.

Instead, each timeline server keeps the hottest posts' bodies and like counts in its own memory, for {{hot_ttl_s}}. A post is hot when the server served it many times in the last second. The first page on a server loads Meridian's post from the post cache. The rest in that second use the copy.

{{figure: many-servers}}

We run {{timeline_servers}} for the event's pages. So the post cache node sees {{hot_after}} for Meridian's post, one from each server.

| Option | Verdict |
|---|---|
| Add copies of the post cache node, and spread reads over them | Works at a cost: every key gets copies, though only a handful are ever this hot |
| A short-lived copy of hot posts in each timeline server | Our pick |

What we give up: Meridian's body and count can be a second or two old, and a delete takes up to that long to reach every page. Meanwhile, millions of those readers tap like.

## Step 9: Count likes on a viral post {#likes}

Meridian's post gets {{viral_likes}}. Say each like adds one to the post's count row. One database row takes about {{row_updates}}, since each update waits for the row's lock, which lets one write through at a time. Likes queue, and give up after waiting too long.

> Think first: One post gets {{viral_likes}}. How do we keep its count, and make sure no like counts twice?

{{figure: like-burst@burst}}

Split it in two: who liked, and how many.

Who liked lives in a Likes table, looked up by person, with one row per person and post. Each row has a state, liked or not, and a tap sets it. Only a change puts something on the log: a plus one for a like, a minus one for an unlike. It goes through the same outbox as a post, so a second tap counts nothing.

{{figure: like-taps}}

How many is a counter's job. The log is split by post id into partitions, slices that one reader each works through. So every change to Meridian's post reaches the same counter. The counter adds them up in memory, and once every {{flush_s}} writes each changed post's total.

{{figure: like-burst@added-up}}

Adding up many changes in memory and writing the total once is **write batching**. Meridian's count row now takes one write a second.

Two restarts could still count a like twice. If the counter restarts, it reads again from a place it saved once every row up to there was written. Each count row also holds the log place of the last change it took, and older changes are skipped.

If the relay restarts, it may put a change on the log again, at a new place. So each change carries an id: the person, the post, and a version the Likes row bumps on every change. The counter keeps the last few minutes of ids, saved with its place, and skips a repeat. After each write, it updates the count in the post cache.

| Option | Verdict |
|---|---|
| Add one to the post's count row on every like | Breaks: {{viral_likes}} against about {{row_updates}} for one row |
| Split the count into {{hot_shards}} | Works at a cost: every read adds them up, and the number must be chosen before the post goes viral |
| Keep the count in the cache, and add one there | Works at a cost: a lost node loses the count, and a retried tap adds twice |
| Add up in memory, and write once every {{flush_s}} | Our pick |

Rosa's own heart, the lit like button, comes from her own Likes row, read in one batch with the page. Counts can be a second or two behind, as agreed.

Reading holds up. But everyone is posting too.

## Step 10: Keep timelines fresh in a burst of posts {#news-event}

After the whistle, posts come in at {{event_factor}} the usual rate for {{event_minutes}}.

Pushing them all needs {{event_inserts}}. The fleet makes {{fanout_capacity}}.

> Think first: Posts come in at {{event_factor}} the usual rate. What happens to timelines, and what do we do?

{{figure: final-whistle@one-queue}}

Left alone, the log falls behind. Work that has arrived but isn't done yet is a **backlog**. When the burst ends, a new post waits {{event_lag_min}} behind it, for everyone. The people refreshing to follow the news get their posts that late.

| Option | Verdict |
|---|---|
| Let the log fall behind and catch up afterwards | Breaks: posts up to {{event_lag_min}} late, for the very people following the news |
| Add workers when the burst starts | Works at a cost: new machines take minutes to start, and the burst lasts about {{event_minutes}} |
| Insert first for people reading now, and put off the rest | Our pick |

Serve the people reading first, then. Each timeline server notes who reads. Every few seconds those notes go into an active set, {{active_set_bytes}}, one bit, a yes or no, per account. It's copied to every worker, and rebuilt every few minutes, so people who stop reading drop out.

The split turns on only when the log falls behind. On a normal evening every insert goes straight out.

In a burst, a worker checks each follower's bit. Inserts for active readers go out at once. About {{online_share}} of followers are reading, so that's {{event_online_inserts}}, which fits.

For everyone else, the worker puts the post on a slow queue, a waiting line that gets the fleet's spare time. It's one item per post, or per chunk of followers, never one per follower.

{{figure: final-whistle@two-queues}}

Marking each put-off list as incomplete would tell a page to look elsewhere. But that's a write to the follower's node, as costly as the insert it saves. So the worker never touches a put-off follower's node.

The slow queue publishes a mark of its own: the time of its oldest unfinished post. Now there are two. Step 4's mark becomes the fast mark, for the lists of active readers. The slow queue's is the slow mark: the lists of everyone else are complete up to it.

After the burst, posts still come at the evening peak, so the slow queue gets only what's left. It catches up about {{drain_min}} after the burst ends.

People not reading get their entries late, then. That's fine while they aren't looking. But Tomas is about to look.

## Step 11: Catch up readers who missed the burst {#catch-up}

Tomas watched the final at the stadium, with his phone in his pocket. He opens the app at 22:00. He's not in the active set, so his list is complete only up to the slow mark. The posts after it still wait in the slow queue.

> Think first: Tomas opens the app while the slow queue is still behind. What does his first page show, and how?

Showing his list as it is would skip the burst for many minutes. Pulling the gap on every page would bring back step 1's slow path, on every page.

So pull the gap once. That happens when someone outside the active set opens the app while the slow mark is more than {{deliver_s}} behind. The timeline service reads posts newer than the slow mark from the accounts Tomas follows, as in step 1. It merges them into his list, saves them there, and marks him active.

{{figure: tomas-back}}

Posts meant for him still sit in the slow queue, and land later. The node drops an entry whose post id is already in the list, so nothing shows twice.

The workers learn he's active a few seconds late, once the new set reaches them. A post made in those seconds may still be put off. So his responses carry the slow mark, not the fast one, until it passes 22:00 plus that delay. Any reader outside the active set gets the slow mark the same way, so a put-off post still shows when it lands.

A mark like these two, saying everything before it is done, is a **watermark**.

Each pull costs the author index one lookup per account followed. So pulls are capped at {{pull_cap}}, which is {{pull_lookups}}. Over the cap, the page shows Tomas's list as it is, with a line saying more posts are coming. The app tries again a few seconds later.

Our cost: a returning reader's first page in a burst is slower, and some see "more coming" for a few seconds. And that's the whole design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Dev posting, on a normal evening.

{{figure: flow-post}}

1. Dev's app sends his post to the post service.
2. The post service gives it an id that starts with the time. It saves the post and its event row in one transaction.
3. It adds the entry to Dev's own list, and answers Dev.
4. The relay puts the event on the log. Mention and thread rows are written from it, since those tables live on other machines.
5. A fan-out worker reads it. Dev isn't big, so it asks Follows for his followers.
6. It adds the entry to each follower's list. A big author's post would go to its list on every node instead. In a burst, only active readers' entries go now.

The second is Rosa's refresh.

{{figure: flow-page}}

1. Rosa's app asks the timeline service for posts from the earlier of its newest id and the last mark.
2. The timeline service reads the current mark, then asks the node that holds Rosa's list. If she has none, it builds one first.
3. A script on the node merges her list with the big lists she follows, drops repeated reshares, and returns ids with a few spare.
4. The service loads bodies and counts in one batch, the hottest from its own memory, and drops any deleted post. It reads Rosa's own likes alongside.
5. It returns the page with the mark. The app drops posts it already shows.

Here's what each part stores.

{{figure: stores}}

## In the interview {#interview}

Most candidates know push and pull. Spend your time on the extremes: the big account, the memory, and the cup final. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: readers, posts, the biggest account, freshness, likes, a news event |
| 5 | Steps 1 and 2: two tables, a page built on open, the links |
| 10 | Steps 3 and 4: ready lists filled by workers, and a refresh that misses nothing |
| 12 | Steps 5 to 7: big accounts, the merge on the node, memory |
| 13 | Steps 8 to 11: the cup final's hot post, likes, burst and catch-up |

Don't open with arithmetic. Give the sizes from the scope, then do each sum when it decides something. Here, that's lookups against inserts, Meridian against the fleet, the lists' memory, and the burst against the fleet.

Expect a push on one of these. Each is answered under Go deeper.

- Why put the line at {{push_limit}}?
- How do ids sort by time when many machines make them?
- Dev deletes a post that's already in millions of lists. What happens?
- A cache node dies during the final. What do readers see?
- How are the tables split across machines?

What each level should show:

{{levels}}

## Recap {#recap}

We started with two tables and a query, and let each number break it. Each fix lives somewhere on the final map.

1. Built on open: two tables, always right, but hundreds of lookups a page.
2. Links: three ids per post, a thread id copied from the parent, and a Mentions table.
3. Pages far outnumber posts: a ready list per reader, filled by workers from a log.
4. Late entries: refresh from the earlier of the mark and the newest id shown.
5. Meridian: push ordinary accounts, and pull big ones.
6. Lookups per page: every big list on every node, merged by a script.
7. Memory: capped lists for people active lately, rebuilt when they return.
8. One hot post: a short-lived copy in each timeline server.
9. A viral like count: a like as a state, added up in memory, each change counted once.
10. A burst of posts: readers first, a slow queue for the rest.
11. People coming back: the gap pulled once, and the slow mark until it passes.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Where the line goes {#the-line}

The fleet has spare capacity at peak. Within {{deliver_s}}, it can push {{line_pushes}} from accounts at the line. So an account just under the line is safe to push, even if a few post at once.

A lower line makes more pages merge more lists. A higher one lets a few accounts eat the spare.

{{figure: threshold}}

Use two limits, not one. An account becomes big above {{push_limit}}, and ordinary again only below a lower limit. Otherwise an account near the line flips with every follow and unfollow.

An account that crosses the line isn't yet on its followers' lists of big accounts. So a job first adds it to every follower's list, and only then does pushing stop. Entries already pushed stay, and the merge drops a second entry with the same id. Going back down, the job pushes its recent ids into followers' lists before taking it off theirs.

A few people follow thousands of big accounts. For them, the node keeps the big lists in order of their newest post, and the merge reads only those that posted since the page's cursor.

### Ids from many machines, and scrolling down {#ids-paging}

Each server that makes ids needs its own machine number. It gets one from a small store of settings when it starts, and gives it back when it stops.

{{figure: id-bits}}

Clocks drift, and sometimes step back. A server whose clock steps back waits until it passes the last time it used, so its ids never repeat or go backwards. Ids are bigger than a browser can hold exactly as a number, so the app's interface sends them as strings.

A late post can land below the oldest shown, and the next scroll finds it. One that lands between posts already shown is newer than the mark, so the next refresh finds it.

### Deleting a post already in millions of lists {#delete}

Dev deletes a post. The post service marks the row deleted in Posts, with a delete event in the same transaction. A worker takes the event off the log and writes a mark into the post cache in place of the body, retrying until it's written. A mark left in place of deleted data is a **tombstone**.

{{figure: delete}}

The entries stay in millions of lists, and that's fine. Every page loads bodies, sees the tombstone, and drops the post, and the spare ids fill the page. Copies in timeline servers expire within {{hot_ttl_s}}. The entries age out as newer posts push them off the end.

Simply removing the post from the cache isn't enough. A page that read the old body from Posts a moment earlier would fill the cache with it again. A fill never overwrites a tombstone, and nor does a count update, so the old body can't come back.

A reshare points at its original, so it shows nothing once the original is gone. The delete rides the outbox, never a message that could be lost.

### Following and unfollowing {#follow}

When Rosa follows someone new, the Follows row is written first. Then a job reads that account's newest posts and adds them to her list, a pull of one account. A big account goes into her list of big accounts instead, and shows at once, since big accounts are merged when a page is read.

When she unfollows, the Follows row goes. A script on her node removes that author's entries, which is why an entry holds the author. A big account just leaves her list of big accounts.

### A timeline cache node dies mid-event {#node-down}

Every list has two copies, on two nodes. When a node dies, its reads and inserts go to the second copy, active readers first.

{{figure: node-down}}

A replacement node copies lists from the second copies at a capped rate, so it doesn't swamp them. It serves only once it holds every big list and has caught up with the inserts since it started copying. Until then each of its lists has one copy. If that one dies too, those readers rebuild from Posts, capped like step 11's pulls.

Smaller failures each have a plain answer:

- A worker dies mid fan-out. The log hands its post to another worker, and inserts are keyed by post id, so a repeat changes nothing.
- Dev's phone retries a post. It sends a request id, and the post service keeps one post per request id.
- The post service dies after saving, before Dev's own entry. The worker adds Dev's entry too.
- A post cache node dies. Its replica, a copy on another node, takes over. Until then a miss reads Posts once per post.
- A thread grows to thousands of replies. It's read a page at a time, with a cursor, like the timeline.

### Splitting the tables across machines {#split-tables}

Posts is split by author into shards, each one machine's slice of the table. So an author's newest posts, which rebuilds and pulls read, sit on one machine. A reshare or a delete knows only a post id. So the post service makes each id with a machine number from the author's shard, and the id names where the post lives.

A post's thread row and mention rows now live on other machines, so one transaction can't hold them. They're written from the post's event, keyed by post id, so a repeat changes nothing. The thread index is a table of its own, split by thread.

Follows is kept twice: once split by follower, for whom Rosa follows, and once split by the account followed, for who follows Dev. Meridian's followers fill many machines in the second copy. Big accounts aren't pushed, so workers rarely read that part.

Likes is split by person, so "did Rosa like these posts" is one read. Count rows are split by post. Mentions is split by the person mentioned.

### What's trending {#trends}

The most-used words are always the same: "good morning", "the". Trending means sudden. So score each term by its count in the last hour over its usual count for that hour of the week. A floor, a smallest usual count we allow, stops a rare term from winning on a handful of uses.

{{figure: trend-score}}

Count each author once per term per hour, so one account repeating a word can't make it trend. A city's trends use the same counts, kept by place too. Counting terms at this rate is the top K question again, finding the most-used items: count in memory, split by term, and add up before sending.

### Ranking, and many regions {#ranking-regions}

A ranked timeline starts from the same merge. The node returns a few hundred candidates, posts that might go on the page, and a ranker, a model, scores each for Rosa.

Ids no longer give the order, so their cursors stop working. The server keeps her ranked list for a while and pages through it by position. A refresh ranks new candidates onto the top.

Many regions, data centres in different parts of the world, each run their own timeline cache and fan-out workers. Posts are copied between regions over the log. Each region's workers push to the readers who live there, and each region has its own mark.
