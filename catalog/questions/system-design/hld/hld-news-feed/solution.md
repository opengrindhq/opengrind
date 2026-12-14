## The question {#question}

A social app has a home feed. Leo follows three accounts: his friends Maya and Jon, and Nova, a singer. When he opens the app, he sees their newest posts first, and can scroll back as far as he likes. Design the feed.

{{figure: question}}

Maya posts a photo at 9:00. We'll follow that post to Leo's phone, through a reload, a scroll, a delete, and a month Leo spends away.

Here's one problem to keep in mind. Maya has three followers: Leo, Ana and Ben. Nova has {{celeb_followers}}. Should Nova's post reach her readers the same way Maya's does?

{{fig:two-authors}} shows the two side by side. Step 6 answers it.

{{figure: two-authors@problem}}

## What we're building {#scope}

Ask before you design.

| You ask | They say |
|---|---|
| How many people use it, and how often? | {{dau}} open the feed each day, several times each. They write {{posts_per_day}}. |
| How many followers does an account have? | Most have about {{avg_followers}}. A few have {{celeb_followers}}. |
| How fresh must a feed be? | Other people's posts can arrive a few seconds late. Your own post must show at once. |
| Can posts be edited or deleted? | Both. A deleted post must leave everyone's feed quickly. |
| How far back can people scroll? | As far as they like. The newest {{feed_length}} must be quick, and older ones can be slower. |
| Is ranking in scope? | Newest first for now. Show where ranking would plug in. |

So we're building text posts, whose images are stored elsewhere and named by id. People follow and unfollow accounts. A feed shows posts from the accounts you follow, newest first, and scrolls back. Posts can be edited and deleted, and feeds follow quickly.

A feed opens in a few hundred milliseconds. A post reaches its followers within seconds, and its author sees it at once.

We're not building the ranking model, which would order a feed by what each person likes best, or ads. Likes, comments, notifications, storing images and search are out too. Privacy settings and blocked accounts filter a page after it's built, so they can come later.

## Step 1: Build the feed when it's opened {#pull-on-open}

Leo opens the app to see Maya's newest posts. Start with the simplest design that does that.

> Think first: Leo opens the app. What's the least we must store, and how do we show him his followed accounts' newest posts?

Two tables are enough. The posts table holds an id, the author, the time and the text. With an index on author and time, any author's newest posts are quick to find. The follows table holds one row per follow, such as "Leo follows Maya".

{{figure: tables}}

The follows rows are indexed both ways, to list whom Leo follows and who follows Maya.

The tables grow and are read in different ways, so each gets its own store. Posts live in a post store. Follows live in a graph store, built for who follows whom. A post service saves each new post.

When Leo opens the app, a feed service asks the graph store whom he follows: Maya, Jon and Nova. It reads their newest posts, and his own, from the author index, merges them by time, and returns the newest page.

```sql
-- Leo opens the app
SELECT id, author, time, text
FROM posts
WHERE author IN (SELECT followee FROM follows WHERE follower = 'Leo')
   OR author = 'Leo'
ORDER BY time DESC
LIMIT 20;
```

{{fig:pull-merge}} shows one open: each author's newest posts come back as a short list, and the feed service merges them.

{{figure: pull-merge}}

This is **fan-out on read**: the feed is built when it's read, from every account Leo follows. It's the join everyone writes first, and it's correct.

Now count one minute. Maya posts once, and Leo opens his feed four times. Each open reads four authors: Maya, Jon, Nova and Leo himself. That's sixteen reads, and one write for the post.

{{figure: work-count@pull}}

The cost is in the reads. Leo follows three accounts, but an average person follows {{avg_follows}}, and every open reads all of them. With posts spread over many machines, those reads hit many of them, and the slowest sets how long Leo waits.

There's a smaller problem first. The query returns one page. Leo scrolls down, and nothing says where the next page starts.

## Step 2: Scroll back without repeats {#cursor}

Posts here are numbered in the order they're made, so P10 is newer than P9.

Leo reads page one: P9, P8, P7. Then Maya posts P10. Page two skips three posts, which now starts at P7, so Leo sees P7 twice.

> Think first: Leo is on page two when Maya posts. How does the app ask for the next page so nothing repeats?

{{figure: page-shift@offset}}

Page numbers count from the top, and new posts land at the top, so each one pushes every other post down a place.

Instead, give each post an id that starts with the time it was made, so ids sort by time and no two are equal. The app sends back the id of the last post it showed, P7. The next page is the newest posts older than P7: P6, P5, P4.

```sql
-- page two: the newest posts older than P7
WHERE (author IN (SELECT followee FROM follows WHERE follower = 'Leo') OR author = 'Leo')
  AND id < 'P7'
ORDER BY id DESC
LIMIT 20;
```

{{figure: page-shift@cursor}}

That id is a **cursor**: a marker the app sends back that says where the next page starts. New posts land above where Leo is reading, so they can't shift his place.

| Option | Verdict |
|---|---|
| Page numbers: skip twenty, take twenty | Breaks: a new post at the top pushes P7 onto page two as well |
| The post's time alone as the cursor | Works at a cost: two posts made in the same millisecond tie, and one can be skipped |
| The id of the last post shown | Our pick |

The cost is small. You can't jump to page forty, and a feed never needs to.

Paging works, but every page still reads every account Leo follows. And people open the app far more often than they post.

## Step 3: Make opening a feed one read {#feed-lists}

Count the work both ways at our size, at the peak: the busiest time of day, when traffic runs at {{peak_factor}} the day's average. Feeds then open {{peak_feed_qps}}.

Built at open, each reads {{avg_follows}}. That's {{pull_lookups}}. Most can come from a cache: a fast copy, kept in memory, of each author's newest posts.

Copying each new post into each follower's feed instead is {{peak_fanout_qps}}. Caches can carry the reads, so it's a trade: opens get cheap, and posts cost more.

> Think first: Opens far outnumber posts. When should the work of building a feed happen?

{{figure: work-chart}}

{{fig:work-chart}} draws the two to scale.

| Option | Verdict |
|---|---|
| Keep pulling, but cache each author's newest posts | Works at a cost: each open still reads many machines, and the slowest sets the time |
| Copy whole posts into each follower's list | Works at a cost: the cache grows about sixty times larger, and an edit or delete must find every copy |
| A list of post ids per person, filled when a post is written | Our pick |

Keep each person's feed ready, as a list of post ids with the newest first. The lists live in a feed cache, such as Redis, spread over many machines called nodes.

Why ids and not whole posts? A post takes about {{post_bytes}}, and one list entry only {{entry_bytes}}. And an edit then changes a post in one place, not in every list.

When Maya posts, the post service adds her post's id to her own list. It asks the graph store for her followers, and adds the id to Leo's, Ana's and Ben's lists too. This is **fan-out on write**: a new post's id goes into each follower's list when the post is written.

When Leo opens the app, the feed service reads the newest ids from his list, from his cursor on. Then it loads those posts in one batch from the post store, which keeps its own cache. The step 2 cursor still works, since the list is sorted by the same ids.

Each list keeps the newest {{feed_length}}. Past its end, the feed service pulls from the author index, as in step 1.

Run the same minute again. Maya posts once: four writes, one to each list. Leo opens four times, one list each: four reads. Pulling took sixteen reads and one write.

{{figure: work-count@push}}

The cost is at the post: one write per follower. The lists take {{feed_cache_memory}}, so we keep them only for people who opened the app lately. And for now, Maya's request writes all the lists itself, so one slow cache node holds up her post.

## Step 4: Answer the author before the followers {#fan-out-queue}

Say Maya posts while the cache node holding Ben's list restarts. Her post is saved, but her request waits on Ben's list until it times out.

> Think first: Maya's post must not wait for, or fail with, her followers' lists. What do we change?

Writing in parallel or retrying inside the request only keeps Maya waiting. So the post service saves the post, puts a "new post" event on a queue, such as Kafka, and answers Maya. The event is a short message: the post's id and its author.

Fan-out workers read the queue. Each asks the graph store for Maya's followers, then adds the id to each follower's list, and to Maya's own.

A long follower list is split. A worker cuts it into chunks and puts each back on the queue as its own event. Then many workers share one post.

{{figure: fan-out-flow}}

The queue keeps an event until a worker says it's done, so a worker that dies halfway gets the event again. Adding an id that a list already holds changes nothing. And an id older than everything in a list is ignored, so a retry can't put back one the list trimmed. {{fig:redelivery}} shows a worker dying after two lists.

{{figure: redelivery}}

| Option | Verdict |
|---|---|
| Write the lists in parallel inside the request | Works at a cost: Maya still waits for the slowest list |
| Retry a failed list inside the request | Works at a cost: Maya waits through every retry of every slow list |
| Save, queue the event, answer, and fan out in the background | Our pick |

One gap remains: the server can die after saving the post and before queueing its event. Go deeper shows the fix.

The cost: followers see the post a few seconds later. The lists lag the post store, then catch up. That's **eventual consistency**, and we agreed it was fine. Only Maya won't accept it.

## Step 5: Show the author their own post at once {#own-post}

Maya posts at 9:00:00 and reloads at 9:00:01.

The workers reach her own list at 9:00:03, so for two seconds her post seems lost.

> Think first: Followers can wait a few seconds. Maya can't. What's the least we change?

{{figure: own-timeline@missing}}

| Option | Verdict |
|---|---|
| Wait for the whole fan-out before answering | Breaks: Maya waits for every follower again, which step 4 just removed |
| Show it only in the app that posted it | Works at a cost: it vanishes on reload, and her other phone never sees it |
| Write Maya's own entry first, in the request | Our pick |

The post service adds the new id to Maya's own list before it answers: one write, in the request. Everyone else's lists still fill in the background, and when the workers reach Maya's, the repeat changes nothing.

{{figure: own-timeline@fixed}}

Now Maya always sees what she just wrote, a promise called **read-your-writes**. It costs one more write while she waits. Followers still see the post a few seconds later.

But every post still goes to all its author's followers, and Nova's goes to millions. Remember the problem we kept in mind.

## Step 6: Handle accounts with millions of followers {#celebrities}

Nova has {{celeb_followers}}, so her one post is that many list writes.

All the fan-out workers together, the fleet, do {{fanout_capacity}}. So the whole fleet spends {{celeb_fanout_seconds}} on her post. Her last followers see it far later than a few seconds, and Maya's post waits behind it.

> Think first: Nova has {{celeb_followers}}. Should her post reach them the way Maya's does?

{{figure: fleet-time}}

{{fig:fleet-time}} sets the fleet's time for Maya's post beside Nova's, to scale. Maya's barely shows.

| Option | Verdict |
|---|---|
| Push Nova like anyone else | Works at a cost: {{celeb_fanout_seconds}} of the whole fleet per post, and every other post waits |
| Give big accounts their own queue and workers | Works at a cost: others stop waiting, but each of Nova's posts still takes millions of writes, and reaches her last followers late |
| Push ordinary accounts, pull big ones at open | Our pick |

More workers won't do either: a fleet sized for Nova's bursts sits idle the rest of the time. And pulling for everyone puts every open back to reading every account.

So we stop pushing big accounts. An account over {{big_account}} is marked big in the graph store, and workers skip its posts. That's what the fleet writes in {{push_budget_s}}, the most one post should take. Go deeper says why.

Nova's own list gets each post only from the write in her request.

Beside each list, the feed cache keeps the few big accounts its owner follows, updated by a follow, an unfollow, or an account turning big. So an open needn't ask the graph store.

When Leo opens the app, the feed service reads his list and those names, then reads the newest posts of each big account from the author index of step 1. It merges both by id, and the cursor applies to both: only ids older than it.

Take Leo. His list holds Maya's P10 and Jon's P8. Nova's newest is P9, read from her author index. Merged by id, his page is P10, P9, P8.

{{figure: two-authors@answer}}

That answers the problem from the start. It's called **hybrid fan-out**: most authors are pushed when they post, and a few big ones are pulled at open. Pulling was costly in step 1, but it's cheap here. An open pulls only the few big accounts a person follows, and millions read the same few posts, so they stay in the post store's cache.

The cost: two paths to build and test, and one extra read at each open for each big account the person follows.

Now a post's id sits in many lists, and the lists hold only ids. Maya deletes a photo she posted by mistake, and its id is still in Leo's list.

## Step 7: Make a deleted post vanish {#delete}

Maya deletes P10. Its id sits in Leo's, Ana's and Ben's lists.

> Think first: Maya deletes P10. How does it leave three lists, or three million, quickly?

| Option | Verdict |
|---|---|
| Remove the id from every follower's list first | Works at a cost: a second fan-out per delete, and P10 shows until the workers reach each list |
| Mark it deleted where it's stored, and skip it on load | Our pick |

The delete goes to the post store only. It marks P10 deleted, there and in the post store's cache. That mark is a **tombstone**: it stays where the post was, and says it's gone.

The cache holds the tombstone for a while, not an empty slot. A reader may have loaded P10's body just before the delete. When it tries to put that body back, the tombstone stays, since a fill never overwrites one. The author index skips deleted posts too, so a pull of Nova's newest never brings one back.

When Leo opens the app, the batch load gets the tombstone for P10, not a body. So the page leaves it out.

{{figure: delete-load}}

In {{fig:delete-load}}, Leo's list and Nova's newest give P10, P9, P8 and P7. The load returns no body for P10, so Leo's page is P9, P8, P7. A cleanup trims P10's id from the lists later.

An edit works the same way: the body changes in one place, and every list still points at it.

The cost: a page can come back one post short. So the feed service reads a few extra ids each time.

Every list is correct now, but only people active lately have one. Leo has been away a month, and his list was dropped.

## Step 8: Rebuild a feed for someone who comes back {#rebuild}

Leo opens the app after a month away. His list was dropped to save memory.

> Think first: Leo has no list. What happens when he opens the app, and what must the workers not do while he's away?

The cache has no list for Leo. That's a miss, and on a miss the feed service builds his list the way step 1 did. It reads the newest posts of each account he follows, and his own, and merges them. It keeps the newest {{feed_length}}, and saves the list.

It leaves out the posts of the big accounts he follows, since every open reads those separately, and saves beside the list which big accounts he follows. His own posts stay in, even if he's big himself. Then it serves the page from the new list.

This is **cache-aside**: on a miss, build the answer from the store, save it in the cache, and serve it.

Workers have a rule to keep too. While Leo is away, Maya posts P31. A worker that started a list for Leo would make a list of one post, and his next open would take it for his whole feed.

{{figure: leo-away@one-post}}

So fan-out workers, and the author's own write from step 5, add only to lists that exist. Leo's next open misses, and rebuilds the whole list. The check and the add are one step, a small script the cache runs. As two steps, a list could expire between them, and the add would start a list of one.

{{figure: leo-away@rebuilt}}

| Option | Verdict |
|---|---|
| Let workers start a list for Leo when Maya posts | Breaks: his list holds one post, and his next open shows a feed of one |
| Keep everyone's list forever | Works at a cost: memory for people who may never return |
| Rebuild on a miss, and add only to lists that exist | Our pick |

Rebuilds are rate-limited, so a wave of returning people can't swamp the post store. Past the limit, an open builds just its first page the step 1 way, and saves no list. A later open rebuilds.

The cost: Leo's first open after a long time away is as slow as building at open. Later opens are one read again.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. First, Maya posting.

{{figure: flow-post}}

Second, Leo opening his feed. A ranker, which orders posts by what Leo likely wants to see and not by time, would score the ids where they're merged. Then an id alone no longer marks Leo's place, so the cursor must remember the ranked list.

{{figure: flow-open}}

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer pushes: when a feed is built, big accounts, and deletes. Here's one way to split 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how many people, followers, how fresh, deletes, ranking |
| 8 | Steps 1 and 2: two tables, a feed built at open, and paging |
| 12 | Steps 3 and 4: ready lists of ids, and the queue that fills them |
| 12 | Steps 5 and 6: the author's own post, and big accounts |
| 8 | Steps 7 and 8: deletes, and people who come back |

Don't open with arithmetic. Give the sizes from the scope, then do each sum when it decides something: opens against post writes, and the fleet's time on one big account's post.

Expect a push on one of these. Each is answered under Go deeper.

- Where is the line for a big account, and what happens when one crosses it?
- The server dies just after saving a post. Do the followers ever get it?
- How do many machines make ids that sort by time and never clash?
- Leo follows someone new. When do their posts show?
- The fan-out falls behind, or a cache node dies. What does Leo see?
- How do you page a ranked feed?

What each level should show:

{{levels}}

## Recap {#recap}

We started with two tables and one query, and met one need at a time. Each fix is on the final map.

1. Two tables, and a feed built at each open.
2. Paging: the last id shown, not a page number.
3. Far more opens than posts: a ready list of ids per person.
4. A slow list: a queue and workers, after Maya gets her answer.
5. Maya's own post: her list written in the request.
6. Big accounts: pulled at open, and merged with the list.
7. Deletes: a mark in the post store, skipped on load.
8. People who come back: a list rebuilt on a miss.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Big accounts: the line, and one post read by millions {#big-line}

Why draw the line at {{big_account}}? Say one post may take at most {{push_budget_s}} of the whole fleet's time.

The fleet does {{fanout_capacity}}, so that second covers that many followers. Past it, one post holds up every post behind it for longer. That budget holds only when many workers share the post, which is why step 4 splits a long follower list into chunks.

The fleet isn't idle, either. At peak, it already spends {{peak_fanout_share}} of its time on ordinary posts, so a post at the line takes about {{line_spare_seconds}} of what's spare. That's still within a few seconds.

One line isn't enough. An account near it gains and loses followers all day, and would flip between pushed and pulled.

So use two lines. An account becomes big when it passes {{big_account}}, and stops being big only below {{small_account}}. Between the lines, it stays as it was. That's **hysteresis**.

{{figure: threshold}}

A crossing needs care either way. When Nova becomes big, her old ids stay in her followers' lists, and her new posts come from the pull. The merge may then see one id twice, so it drops repeats.

When an account stops being big, its recent posts are in nobody's list. A worker adds them follower by follower, and until it's done, the feed service keeps pulling that account.

Now the reads. Nova's followers are {{celeb_followers}} of the {{dau}} people who open the app.

Feeds open {{peak_feed_qps}} at peak, and her followers' share of those ask for her newest posts. That's {{hot_post_reads}}.

One key read far more than the rest is a **hot key**. Nova's newest posts are one, though one cache node can serve this many reads with ease. The real risk is many big accounts landing on one node, so the cache keeps copies of each hot body on a few nodes, as cheap insurance.

Someone who follows dozens of big accounts makes dozens of pulls at each open. They run at once, and each is a cache read. If that grows, keep the newest ids of every big account in one small cache, and read them in one call.

### A post saved, then its event lost {#lost-event}

Step 4's post service saves the post, then queues its event. If the server dies between the two, no worker ever hears of the post.

The fix is a **transactional outbox**. The post service writes the event into an outbox table in the same write as the post, so both are saved or neither is. A relay reads unsent rows, puts each event on the queue, and marks it sent.

{{figure: outbox}}

If the relay dies after queueing and before marking, it sends the event again. That's harmless, since adding an id twice changes nothing.

Maya's app may also retry a post whose answer it never got. So the app sends an **idempotency key**, an id for the request, and the post service saves it with the post. A retry with the same key gets the first answer back, so Maya posts once. Each key belongs to Maya's account alone, and is kept for a day, far longer than any app retries.

### Time-sorted ids from many machines {#time-ids}

Step 2 needs ids that sort by time and never clash. Many servers make ids at once, so none can simply count up.

Each id has three parts, as {{fig:id-bits}} shows. The time in milliseconds comes first, so ids sort by time. The machine's number comes next, so two machines never make the same id. A counter comes last, for posts made on one machine in the same millisecond.

{{figure: id-bits}}

Clocks are the risk: a machine whose clock steps back could make an id older than one it already made. So it waits until its clock passes the last time it used.

Clocks on different machines also drift a little apart, so newest first is only roughly in order across machines, by a few milliseconds. Nobody can see that in a feed.

### Following and unfollowing {#follow-unfollow}

Leo follows a new account. Its future posts reach his list through the workers, but its recent posts don't. So a short job adds the account's newest ids to Leo's list. That's a **backfill**.

Leo unfollows Jon. The graph store drops the row, so workers stop adding Jon's posts, and a short job takes Jon's ids out of Leo's list. Until it's done, the feed service checks each page against the follows, and skips Jon's posts.

{{figure: unfollow}}

### Fan-out falling behind, and a cache node failing {#failures}

Watch the queue. How far the workers are behind its newest event is called **consumer lag**. If it grows past a few seconds, followers get posts late.

Add workers first. If that's not enough, shed work in order.

First, delay the lists of people who haven't opened the app today. Each gets a mark that says it's behind, and an open that finds the mark treats the list as a miss and rebuilds it as in step 8.

Next, keep fewer ids in each list. Scrolling past them then pulls from the author index, at step 1's cost.

A feed cache node can fail. Each list has a copy on another node, which takes over. But a copy is written a moment after its list, so it may lack the last few ids. Workers add only to lists that exist, so nothing would ever fill that gap.

So a copy that takes over is marked behind too, and its lists are rebuilt when their owners next open the app. If both copies go, the lists rebuild on a miss. Either way, those opens are slower for a while, but not wrong. Past the rebuild limit, an open serves a page built at open, as in step 8.

One race needs care. A rebuild reads the author index while a worker fans out a new post.

If the worker comes before the rebuild saves the list, it skips Leo, who has no list yet. And the rebuild's read may have come too early to see the post. So just after saving the list, the rebuild reads again for posts newer than its first read.

### Paging a ranked feed {#ranked-paging}

Newest first lets the last id mark Leo's place. A ranker breaks that: page two of a ranked list isn't "older than P7".

So the feed service ranks once per session and keeps that ranked list in the cache. The cursor becomes the session's id and a place in its list. New posts don't reshuffle what Leo is reading. The app shows a button for new posts instead, and a tap starts a fresh ranked list.

### Sizing and splitting the stores {#sizing}

The lists' memory builds up in three parts. Each list holds the newest {{feed_length}}, as ids. For everyone who opens the app each day, that's {{feed_cache_size}}, as raw bytes.

A sorted list in memory takes about three times its raw size. Two copies of each list double that, to {{feed_cache_memory}}.

A cache node holds {{cache_node_bytes}}, and we fill each only to {{cache_fill_pct}}, to leave room.

So the lists need {{cache_nodes}}.

{{figure: cache-size}}

People who stay away longer lose their lists, and step 8 rebuilds them. The lists are split across the cache nodes by person, so each open reads one node. Posts are split by author. Then each author's newest posts are kept together, and the author index reads one place.

Follows are stored twice: by follower, to list whom Leo follows, and by followee, to list Maya's followers. A huge account has too many followers for one machine, so its rows are spread over several, and workers read them in parts.

### Many regions {#regions}

People live everywhere, so we run the system in a few regions, each with its own feed cache. A person's list lives in their home region, the one nearest where they usually are.

Posts are copied between regions, so every region's post store holds them all. A post fans out from the region where it was made, and its workers write to each follower's list in that follower's home region. Far writes take longer, and our few seconds allow for that.
