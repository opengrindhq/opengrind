## The question {#question}

Design a photo-sharing app. People post photos and follow friends. Each person sees a feed of the newest posts from the accounts they follow. Most people open the app several times a day, and a famous account's post may be seen by millions within an hour.

Explain how a post is saved and shown, and how each feed comes together fast. Say how likes stay current, and how the app stays quick when one account has far more followers than the rest.

{{figure: question}}

We'll follow one photo through the whole system. Noor runs a small bakery and has 300 followers. At 21:00, on a bus with a patchy signal, she posts a photo of her first sourdough loaf.

Her friend Theo follows her. He also follows Marisol, a singer with {{celeb_followers}}.

Here's one problem to keep in mind. Marisol posts at 21:00 too, and Theo should see both posts at the top of his feed within seconds.

Say every post is copied into each follower's feed, as {{fig:two-posts}} shows. Noor's post costs 300 copies, and Marisol's costs one for each of her followers. Should both posts travel the same way? Step 7 answers it.

{{figure: two-posts@copies}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many people, and how often do they open the app? | {{dau}} each day, and each opens the feed about {{opens_per_user}} a day. |
| How many photos are posted? Is video in scope? | About {{photos_per_day}} a day. Short videos exist too: size it for photos, and say what video changes. |
| How big is a photo? | Phones take big photos, and the app shrinks each one before sending. Assume {{upload_bytes}} as sent. |
| Do people post from bad networks? | Often. Many post from buses and trains, where the signal comes and goes in the middle of a photo. |
| How big are the biggest accounts? | The largest have {{celeb_followers}}. A post from one of them gets likes faster than anything else. |
| How live must likes and comments be? | Counts should move within a few seconds. Nobody checks a big number exactly. Your own like must show at once. |
| In what order is the feed? | Newest first. A ranking model can plug in later. |

So the app must do five things:

- Post a photo with a caption, from a phone on any network.
- Show each photo sharp on every screen, from a profile grid tile to a tablet.
- Follow and unfollow accounts.
- Show a feed of the followed accounts' posts, newest first, with like and comment counts.
- Take likes and comments, with counts that stay up to date.

And it must do them well. A feed opens in a few hundred milliseconds. Followers see a new post within seconds, and its author sees it at once.

A photo is never lost once the app says the post is up. And one huge account never slows anyone else down.

We're not building stories, search, messages, notifications, ads, the ranking model or account suggestions. Stories and search come back under Go deeper.

## The numbers that matter {#numbers}

Four numbers shape this design. Each comes back in the step it decides.

| Number | What it decides |
|---|---|
| {{image_qps}} at peak | Photo fetches dwarf every other request. Photos must be sized for each screen, and served from copies near the viewer. |
| {{peak_feed_qps}} at peak | Feeds open far more often than posts are made. So a feed is built when a post is made, not when it's read. |
| {{celeb_followers}} for the biggest accounts | One of their posts can't be copied into every follower's feed. |
| {{hot_likes}} on a famous post | Its count can't be one row that every like adds to. |

They come from a few givens. {{dau}} open the app each day, about {{opens_per_user}} each.

The peak, the busiest hour, runs at twice the day's average, which gives {{peak_feed_qps}}. Each open loads about {{photos_per_open}}, and each photo is a fetch.

## Step 1: Post a photo and show it to followers {#first-post}

Noor posts a photo of her loaf. Theo follows her, so it should show up in his feed. Start with the simplest design that does that.

> Think first: What's the simplest way to save Noor's photo and show it to Theo?

There are two kinds of data here. The photo is a file of a few megabytes. Everything else is small: who posted, when, the caption, and who follows whom.

So they get two homes. The photo goes to **object storage**: a store for big files that keeps each one under a name, cheaply. Everything else is small rows in a database, as {{fig:first-tables}} shows. A posts table holds each post with its photo's name, and a follows table holds one row per follow.

{{figure: first-tables}}

Noor's app sends the photo and caption to our API servers: the servers that take every request from the app that changes something. They save the file under a fresh name, then insert the post.

Theo's app asks a feed server for his feed. It runs one query: match posts to the accounts Theo follows, sort them newest first, and keep one page. Then it fetches each photo by name from the photo store, and sends it along.

```sql
-- Theo's feed, newest first
SELECT p.id, p.author, p.photo, p.caption, p.posted_at
FROM posts p
JOIN follows f ON f.followed = p.author
WHERE f.follower = 'theo'
ORDER BY p.posted_at DESC
LIMIT 20;
```

Keeping the photo's bytes in the posts table would also work, at a cost. Every view of a photo would read megabytes from a database built for small rows.

This design has two costs. Every photo travels through our API servers on its way up, and every feed open runs the query again. The first one bites at once, because Noor is on a bus.

## Step 2: Get the photo up on a weak signal {#upload}

On the bus, Noor's phone sends about {{phone_bytes_s}}. The app has already shrunk her photo to {{upload_bytes}}.

So the photo takes {{upload_seconds}} to send. At the seventh second, the signal drops. The server has most of the file, and the app starts again from the first byte, as {{fig:bus-upload}} shows.

{{figure: bus-upload@again}}

On a signal that drops every few seconds, starting again may never finish.

> Think first: Noor's signal drops a second before her photo finishes. How do we make sure she doesn't send it all again?

| Option | Verdict |
|---|---|
| Through the API servers | Works at a cost: servers sized for quick calls carry {{upload_bytes_s}} at peak, and a drop resends the whole photo |
| Straight to the photo store, in one go | Works at a cost: the servers are free, but a drop near the end still resends everything |
| Straight to the store, picking up after a drop | Our pick |

So the photo skips our servers, and the upload picks up where it stopped. That's a **resumable upload**: after a drop, it carries on from the last byte that arrived. {{fig:upload-path}} walks through it.

{{figure: upload-path}}

1. Noor's app asks the API servers for an upload. It gives the photo's size and a hash of its bytes, a short fingerprint computed from them.
2. The servers answer with an address in the photo store. It takes this one file, of this size, for a few minutes. It's signed: it carries a code only our servers can make, so nobody can forge one.
3. The app sends the photo straight there. When the signal drops, the store keeps what arrived.
4. Back online, the app asks how many bytes arrived, and sends only the rest. The store checks the whole file against the hash.
5. Then the app creates the post, naming the upload. Each upload makes at most one post, so if the bus drops this call and the app sends it again, it gets the same post back.

{{figure: bus-upload@resume}}

Now the drop costs a second of sending, not the whole photo again.

Three loose ends remain. The store deletes unfinished uploads once they're a day old. If an address runs out in a long tunnel, the app asks for a fresh one for the same upload. And a leaked address allows only its one upload, for minutes.

The store now holds Noor's photo as her phone sent it: {{upload_bytes}}. Every screen that shows it would get all of those bytes.

## Step 3: Send each screen the size it draws {#sizes}

Theo's feed loads about {{photos_per_open}}. Sent as uploaded, on a weak signal like Noor's, they'd take {{feed_open_seconds}}.

Yet a profile grid tile draws Noor's photo a few hundred pixels wide, as {{fig:five-screens}} shows. Across everyone, photos as uploaded would cost {{egress_original}} at peak.

{{figure: five-screens@screens}}

> Think first: A grid tile, a phone's feed and a tablet all show Noor's photo. What should each one get?

| Option | Verdict |
|---|---|
| Send every screen the photo as uploaded | Breaks: a grid tile gets {{grid_ratio}} the bytes it can draw, and a feed takes minutes on a weak signal |
| Make a size the first time a screen asks for it | Works at a cost: the first fetch of each size waits on a resize, and so does every fetch that arrives meanwhile |
| Make every size when the photo arrives | Our pick |

Resizing on every request costs more still. The same photo would be opened and shrunk again for each of millions of fetches.

So when a photo arrives, a resizer, a worker that shrinks photos, makes a few fixed widths of it. The smallest is a **thumbnail**: a small copy of a photo, for a small spot on the screen. The largest fills a tablet.

Each screen gets the smallest size at least as wide as it draws. Never narrower, which blurs, and never much wider, which wastes bytes. The app knows its screen, so it asks for the right width.

{{figure: five-screens@sized}}

A post can't show before its sizes exist. So the API servers save Noor's post hidden, and ask the resizer for sizes in the same call that creates it. The resizer marks the post ready once every size is written. {{fig:upload-to-ready}} shows the gap.

{{figure: upload-to-ready}}

Noor never sees that gap. Her own app shows her photo from the copy on her phone.

We pay twice for this: we store sizes of photos nobody may view, and a post shows a second or two after its upload. In return, peak sending drops to {{egress_sized}}, as {{fig:bytes-sent}} draws to scale.

{{figure: bytes-sent}}

Every fetch still goes to the one photo store, from anywhere in the world: {{image_qps}} at peak.

## Step 4: Bring photos close to every viewer {#near-viewers}

Each feed open loads about {{photos_per_open}}, so photo fetches reach {{image_qps}} at peak. And Theo lives on the other side of the world from the photo store.

Each of his fetches crosses half the world and back ({{fig:far-viewer}}). That's a few hundred milliseconds before the first byte, for every photo.

{{figure: far-viewer@far}}

> Think first: Theo opens his feed on the other side of the world. Where should Noor's photo come from?

More photo store servers would add room, but every fetch would still cross half the world. The distance is the problem.

So keep copies near viewers. A **CDN** is a network of caches in cities around the world. A cache is a fast store that keeps copies, so they aren't fetched from far away again.

Theo's app fetches Noor's photo from the nearest CDN site. Only a miss, a photo that site doesn't have yet, goes on to the photo store.

{{figure: far-viewer@near}}

A copy goes stale when the file it copies changes and the copy doesn't. So give each size a name whose bytes never change: an id drawn at random when the photo is uploaded, plus the width.

The id comes from a secure random source, one nobody can predict, so nobody can guess a photo they weren't shown. An id is never used twice. So a name always means the same bytes, and a site can keep its copy as long as it likes, without asking whether it changed.

If Noor edits her photo, the edit is a new upload with a new id, as {{fig:photo-edit}} shows. Her post now names the new files. Nobody asks for the old copies again, and they age out of the caches.

{{figure: photo-edit}}

Two other ways to name files fail. Named after the post, an edited photo keeps its name, so a cached copy can't be told from the new one. Named by a hash of its bytes, two people who upload the same picture share one file. Unless we count who uses each file, deleting one post deletes the other's photo.

That leaves two costs. With the CDN answering {{cdn_hit}} of fetches, {{origin_qps}} still miss it. And a copy cached for ever must still stop showing when a post is deleted, which Go deeper covers.

Photos now load fast. But building Theo's feed still asks for the newest posts of every account he follows, on every open.

## Step 5: Open a feed with one read {#ready-feeds}

At our size, one database can't hold every post: a year brings {{posts_year}}. So posts are split over many shards, databases that each hold a part. We split them by author, so a profile page reads one shard.

Each shard writes every change to a second machine before it answers, so losing one machine loses no post. Go deeper says how the second takes over.

The follows table is split too, by follower, since every feed needs whom one person follows.

Now look at Theo's feed. He follows about {{avg_following}}, spread over many shards. His feed open reads each author's newest posts, and waits for the slowest shard.

{{figure: feed-open@gather}}

Every open at peak does the same. At {{peak_feed_qps}}, the shards together read {{feed_reads}}: one author's newest posts for each account followed, on every open.

> Think first: Theo opens his feed {{opens_per_user}} a day. Do we need to gather it from scratch each time?

No. Opens far outnumber posts, so do the work once, when a post is made.

| Option | Verdict |
|---|---|
| Build the feed when it's read | Works at a cost: every open reads many shards, and the slowest one sets the time |
| Cache each finished feed for a few minutes | Works at a cost: each feed is rebuilt the slow way whenever it expires, and a new post waits out the cache |
| Push each post into its followers' lists | Our pick |

Copying each new post into every follower's feed list as it's posted is **fan-out on write**. It runs like this.

Every shard keeps a change log, its ordered record of every change it saves. When the resizer marks Noor's post ready, a reader of the change log puts the post's id on a log of post events, messages about posts. A log here is a list of messages that only grows, which readers work through at their own pace.

A fan-out worker reads the post events and finds Noor's followers. It pushes an entry onto each follower's feed list: the post's id, its author and its time, as {{fig:noor-post-copies}} shows. The lists live in a cache, in memory.

{{figure: noor-post-copies}}

Noor's own list is written first. Her phone already shows its own copy, and now her feed has the post on any device. A list holds each id once, in order of post time, so pushing an id twice does nothing. A worker that crashes halfway through a post can simply start it again.

The event comes from the change log, not from the resizer. A resizer could mark a post ready, then crash before sending anything. The change log holds every saved change, so a ready post is always pushed.

Theo's open now reads his one list. Then it loads those posts by id from a post cache, which holds each post and its counts. A post missing there is read from its author's shard, and kept. Counts in it expire after a few seconds, so they move as fast as we agreed.

{{figure: feed-open@one-list}}

Our price: a post is now one write per follower, so Noor's costs 300. A list keeps only the newest few hundred entries, {{feed_cache_bytes}} for everyone who opens the app in a day. A cache node, one machine of the cache, can die and lose its lists. Each is rebuilt the slow way on that person's next open.

To push Noor's post, the worker must ask who follows Noor. And the follows table is split by follower.

## Step 6: Find everyone who follows an account {#followers}

Since the follows table is split by follower, whom Theo follows sits on his one shard. But Noor's 300 followers are scattered over every shard, and {{fig:who-follows-noor}} marks where they sit. The worker would ask every shard, for each of {{upload_qps}} at peak.

{{figure: who-follows-noor@scattered}}

> Think first: The worker needs Noor's followers, but the follows table is split by follower. Where does it look?

| Option | Verdict |
|---|---|
| An index on each shard, a lookup sorted by account followed | Works at a cost: every shard answers for every post, so adding shards lightens none of them, and the slowest sets the time |
| Write both copies in one transaction, so both land or neither | Works at a cost: every follow waits on two shards and a transaction between them |
| Two copies, the second filled from the first one's change log | Our pick |

Each index lookup is cheap at this rate. The trouble is that no shard gets lighter as shards are added.

Instead, keep the graph, the who-follows-whom table, twice. The following copy, split by follower, answers whom Theo follows. The followers copy, split by the account followed, answers who follows Noor. Each question now reads one shard.

{{figure: who-follows-noor@two-copies}}

Keeping the same data twice, each copy shaped for one question, is **denormalization**.

One copy has to be the truth, the one we trust when they disagree. Here it's the following copy. When Theo follows Noor, the row on his shard is written first: it's what his button shows. Then his shard's change log carries the follow to Noor's followers copy, within seconds, as {{fig:theo-follows}} shows.

{{figure: theo-follows}}

Every follow is now stored twice. And the second copy lags by seconds, so a post pushed in that gap misses the new follower. Go deeper closes that gap, and covers unfollows.

Now the fan-out worker reads Noor's followers from one shard. But Marisol has {{celeb_followers}}, and the worker would push her post that many times. This is the problem from the start.

## Step 7: Keep a famous post from flooding the feeds {#big-accounts}

At peak, everyone's new posts bring {{feed_inserts}}, one per follower of each post. The fan-out workers run with room to spare above that, so a backlog drains.

Marisol's one post is {{celeb_followers}}. At the peak rate, pushing it alone would take {{celeb_push_min}}, as {{fig:marisol-post}} shows. Her followers wait minutes, and so does every post queued behind hers, Noor's too.

{{figure: marisol-post@rates}}

> Think first: Marisol posts at 21:00. Should her post reach Theo's feed the same way Noor's does?

| Option | Verdict |
|---|---|
| Add workers until the push is fast | Works at a cost: a fleet sized for one post's rush sits idle the rest of the time, and her post still writes once per follower |
| Pull every account's posts when a feed opens | Breaks: that's the slow open from step 5 again |
| Push for most accounts, pull for the biggest | Our pick |

So treat the biggest accounts differently. An account with more than {{push_limit}} is marked big, from its follower count.

Its posts aren't pushed. They're pulled instead: read when a follower's feed opens. The fan-out worker just adds each one to a short list of that account's recent posts.

Every feed server keeps the set of big accounts in memory, since it's small. When Theo opens his feed, the server reads his list, and whom he follows from his shard of the following copy. It picks out the big accounts, reads their recent posts, and merges everything by time.

{{figure: theo-opens}}

{{fig:theo-opens}} shows Marisol's 21:00 post landing beside Noor's. Pushing for most accounts and pulling for the biggest is called **hybrid fan-out**.

{{figure: two-posts@merged}}

Back to the problem from the start, in {{fig:two-posts}}. Noor's post is copied 300 times, as before. Marisol's is saved once, and read when each follower opens the app.

Where should the line go? A post just under it costs {{push_limit}} pushes. At the peak rate that's {{push_limit_s}} of work, and the workers absorb it with the room they keep spare.

{{figure: marisol-post@line}}

Only the very biggest accounts are over the line. Most people follow only a few of them, so the merge reads a few short lists.

The trade: opening a feed is one read plus a few. Marisol's short list is read on many opens, so each feed server keeps a copy for a few seconds. Her new post can take that long to show. Go deeper covers an account that crosses the line.

Feeds are fast for everyone now. And people start liking Noor's photo.

## Step 8: Count each like once {#likes}

Theo taps the heart on Noor's photo. The heart fills, and the count goes up. But his network is slow, and the app sends the tap twice. It must count once.

> Think first: Theo's app sends the same like twice. How do we make sure the count goes up by one?

A like is a fact: Theo likes this post. A count is a total. So they're kept apart.

A likes table has one row per post and liker. It lives on the post's shard, beside the post's count. Saving a like inserts the row only if it's absent.

Only a new row adds one to the count, in the same statement, one command the database runs whole. So the two never disagree.

```sql
-- Theo likes Noor's post: one statement on her post's shard
WITH added AS (
  INSERT INTO likes (post_id, liker) VALUES (:post, 'theo')
  ON CONFLICT DO NOTHING
  RETURNING post_id
)
UPDATE posts SET like_count = like_count + 1
WHERE id IN (SELECT post_id FROM added);
```

`ON CONFLICT DO NOTHING` skips a row that's already there. `RETURNING` hands back only a row that went in, and the update adds one for it.

In {{fig:double-tap}}, the second tap finds the row already there. It inserts nothing, so the count stays put. A request that changes nothing more when repeated has **idempotency**: twice has the same effect as once.

{{figure: double-tap}}

An unlike deletes the row, and subtracts one only if a row was deleted. So a repeated unlike changes nothing either.

Two shortcuts fail. Counting like rows whenever a feed shows a post means counting for every photo shown, {{image_qps}} at peak. And reading the count, adding one and writing it back loses likes: two likes that read at once both write the same total.

A feed shows the count stored with each post, through the post cache. A comment is a row too, kept on its post's shard, and for now its count works the same way.

That's fine for Noor. But every like on one post lands on one row, on one shard.

## Step 9: Count likes on a famous post {#famous-likes}

Marisol's post gets {{hot_likes}}. One database row takes about {{row_writes}} before writes queue up.

So her count row would need {{hot_over_row}} what it can take, as {{fig:count-row}} shows. Her like rows all land on her one shard too, which takes about {{shard_writes}}.

{{figure: count-row}}

> Think first: Marisol's post gets {{hot_likes}}, and one row takes {{row_writes}}. What do we change?

Her post's count is a **hot key**: one key, here her post's id, that gets more traffic than its machine can take. A key is the name a row or value is stored under.

| Option | Verdict |
|---|---|
| A faster database | Breaks: no single database row comes near her likes |
| Add one to a counter in the cache | Works at a cost: one cache node handles about {{cache_node_reads}}, enough for her likes, but a crash loses the count, and a repeated tap needs a check of its own |
| Split the count over many rows, added up on each read | Works at a cost: every read adds the rows up, the like rows still crowd one shard, and we must guess ahead which posts get famous |
| Save each like where it's cheap, and add up the count later | Our pick |

So each like row now lives on the liker's own shard. Marisol's likes spread over every shard, and one liker's repeated taps still meet on one shard. That row also answers whether Theo liked a post: one read on his shard covers a whole page.

Each shard's change log feeds a stream of likes, split by post. A stream is a log, like the post events. A summing job reads it.

Who liked a post still needs a home, and one shard can't take Marisol's likes. So the job writes each like into a likers copy, split by post and by a bucket picked from the liker's id. Her likes spread over {{like_buckets}}, at about {{bucket_likes}} each, well under what a row takes.

Each bucket inserts the like only if it's absent, and adds one to its own subtotal, in the same transaction. The job gathers likes over {{flush_s}}, then sets each post's count to the sum of its buckets' subtotals. Marisol's count gets one write a second, adding about {{hot_batch}}.

{{figure: second-of-likes}}

{{fig:second-of-likes}} shows one second of it. Comments come far slower, even on her post: about {{hot_comments}}, well under what her shard takes. So comment rows stay on the post's shard, and only their count moves: the same job sums it from that shard's change log.

Counts now run a second or two behind. Theo doesn't notice: his app fills his heart and adds one at once. It shows the larger of its own number and the server's, so a stale count never takes his like away.

A like and its count are now separate writes, and the change log makes sure every saved like gets counted. Go deeper covers a summing job that restarts.

The count is right in the store now. But Theo has Marisol's post open, and his screen shows the count from when he loaded it.

## Step 10: Keep an open post's counts moving {#live-post}

{{open_viewers}} have Marisol's post open, as Theo does. Each should see its likes and comments move within a few seconds.

> Think first: {{open_viewers}} watch Marisol's post. How does each screen see the count move?

Sending every like to every viewer would be {{push_msgs}}, as {{fig:open-post}} shows.

{{figure: open-post@push}}

| Option | Verdict |
|---|---|
| Push every like to every viewer | Breaks: {{push_msgs}} |
| Keep a connection open, and push the count each second | Works at a cost: millions of open connections, to move a number nobody checks exactly |
| The app asks every few seconds | Our pick |

So the app asks. While a post is on screen, the app asks for its counts and newest comments every {{poll_s}}. Asking again on a timer like this is **polling**.

The post cache holds each post's newest page of comments beside its counts, reloaded from the post's shard when it expires. Older comments are read a page at a time from that shard.

That's {{poll_reads}} for Marisol's post alone. One cache node answers about {{cache_node_reads}}. The cache spreads keys over its nodes, so her post's entry lives on one of them. Asked straight from the cache, it would be a hot key again.

So each feed server keeps each post's counts and newest comments in its own memory for a second. However many viewers ask one server, it reads Marisol's entry from the cache once a second. The cache sees one read a second from each feed server.

{{figure: open-post@ask}}

A feed shows the counts it loaded with. Only an open post asks again.

What it costs: counts on screen lag by a few seconds, as agreed. And feed servers answer many more requests for one famous post, nearly all from their own memory.

That's the final design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Noor's photo, posted.

{{figure: flow-post}}

1. Noor's app asks the API servers for an upload, and gets a signed address in the photo store.
2. The app sends the photo there, picking up where it stopped after each drop.
3. The app creates the post. The API servers save it hidden and ask the resizer for sizes.
4. The resizer makes every size, names each by the photo's id and width, and marks the post ready.
5. The shard's change log puts the ready post's id on the log of post events.
6. A fan-out worker reads Noor's followers from the followers copy, and pushes the id onto each follower's list, Noor's first.

The second is Theo opening his feed, and liking a photo.

{{figure: flow-open}}

1. Theo's app asks a feed server for a page.
2. The server reads Theo's list and the recent posts of the big accounts he follows, Marisol among them, and merges them by time.
3. It loads the posts and their counts from the post cache, and which ones Theo liked from his own shard.
4. The app fetches each photo's size for its screen from the nearest CDN site.
5. Theo likes Noor's photo. His app fills the heart, and the like row is saved on his shard.
6. Within {{flush_s}}, the summing job adds the like to its bucket and writes Noor's post's total.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Here's one way to use 45 minutes, weighted toward where interviewers push.

| Minutes | What to cover |
|---|---|
| 5 | Scope: sizes, networks, the biggest accounts, how live counts must be |
| 10 | Steps 1 to 4: two homes, the upload, sizes, the CDN |
| 15 | Steps 5 to 7: feed lists, the graph twice, the biggest accounts |
| 10 | Steps 8 to 10: likes, a famous post's count, open posts |
| 5 | Pushes: deletes, a stuck post, restarts |

Don't open with arithmetic. Give the sizes from the scope, then do each sum when it decides something. Here, that's the photo fetches, the feed opens, one famous post's pushes and its likes.

Expect a push on one of these. Each is answered under Go deeper.

- How does a deleted photo stop showing everywhere?
- The resizer crashes. Does the post stay hidden?
- Theo follows someone new. What happens to his feed?
- How does Theo scroll past the first page?
- The summing job restarts. Does any like count twice?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one photo from a bus to a feed, and one like back. Each stop fixed one thing, and each fix is on the final map.

1. Two kinds of data: object storage for photos, a database for rows.
2. A weak signal: a resumable upload, straight to the store.
3. Screens of every size: every width made when the photo arrives.
4. Viewers far away: a CDN, with names that never change meaning.
5. Feeds opened far more than posts are made: lists built when a post is made.
6. Followers on every shard: the graph kept twice.
7. A famous account: push for most, pull for the biggest.
8. A repeated tap: a like row inserted once.
9. A famous post's likes: each like saved on the liker's shard, then summed once a second from buckets.
10. An open post: the app asks every few seconds, answered from memory.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Deleting a photo cached everywhere {#delete}

Noor deletes her post at 10:00. Three things must stop showing it: the feeds, the CDN and any address someone copied earlier. {{fig:delete-photo}} shows them on one clock.

{{figure: delete-photo}}

Feeds first. The delete is a change to her post's row, so it rides the change log onto the post events, like a ready post. The fan-out worker removes the id from the lists it pushed to, and a feed server skips any post it finds deleted.

The post cache needs care. Dropping the post could race with a reader that loaded the old row a moment before, and puts it back. So every change to a post raises its version, the cache keeps the post marked deleted, and it never takes an older version over a newer one.

Then the files. The delete removes every size and the uploaded copy from the photo store, and only then tells the CDN to drop every size by name. A site asked for the photo after that misses, and the store has nothing to give it.

Last, a stranger who copied an address earlier. Every photo address the app hands out is a **signed URL**: an address with a signature and an end time, which runs out within hours.

Each CDN site checks the signature, but files its copy under the photo's name alone. So all the addresses of one size share one copy. If a drop is ever missed, old addresses still stop working when they run out.

A private account works the same way. Strangers stop getting new addresses, and the old ones run out.

### A post that never becomes ready {#stuck-hidden}

The resizer could crash halfway through Noor's photo, and her post would stay hidden for ever. So the hidden post row is itself the resize request, saved in the same write that creates the post. A sweeper looks for posts hidden for more than a minute, and asks the resizer again.

Making sizes twice is harmless. Each size has the same name, and writing it again writes the same bytes.

A post of several photos stays hidden until every photo's sizes exist. A photo that can't be resized at all, such as a broken file, marks its post failed, and Noor's app asks her to try again.

### Following, unfollowing and crossing the line {#following}

When Theo follows Noor, his list holds none of her past posts. So once the follow reaches Noor's followers copy, the job that copied it adds her few newest posts to his list. Any post pushed before that moment is among them, so nothing slips through the lag.

When he unfollows, his list still holds her ids. Each entry names its author, so the feed server skips posts by accounts missing from Theo's following copy. A cleanup removes them later.

A quick follow, unfollow and follow again must reach the followers copy in order. The change log is split by follower, so one person's changes stay in order. A replay can still bring an old change back, so each change carries a version, and the copy keeps the newest.

An unfollow leaves a **tombstone**: a marker kept in place of the row, with its version. So an older follow that arrives late can't bring the row back.

A big account's followers would crowd one shard: Marisol alone has {{celeb_followers}}. So each account's rows in the followers copy are split into buckets by the follower's id, on different shards. A worker reads them side by side.

An account can cross the big line. Once it's marked big, its new posts go to its recent list instead of being pushed, and its old pushed ids age out.

Coming back under, pushing starts again. The posts it made while big were never pushed, so feed servers keep merging its recent list until those posts age out. The merge drops a post that's in both places, by its id.

Two lines, one to mark big and a lower one to unmark, keep an account near the line from flipping back and forth.

### Feed lists: the next page, a lost node, quiet people {#feed-lists}

Each page Theo scrolls to comes with a **cursor**: a marker of where the last page ended, here the last post's time and id. The app sends it back, and the server reads on from there.

New posts arriving at the top don't shift the next page, as a page number would. Past the end of his list, the server falls back to the slow way, which few people ever reach.

A cache node can die. Each node's lists have a replica, a copy on a second node, which takes over. It's copied after each write, so it may miss the last second of pushes. To cover that, the fan-out workers read the post events again from a minute before the failure.

If both copies are lost, every person on them would rebuild the slow way at once. So rebuilds go through a queue that runs a fixed number at a time. Meanwhile Theo sees a shorter feed, read from the accounts he follows that posted lately, until his list is rebuilt.

Many of Noor's followers haven't opened the app in weeks, and pushing to them wastes writes and memory. So the fan-out worker skips them, and their next open builds the list the slow way.

### The summing job restarts {#job-restart}

The summing job can crash halfway through a second of likes. The reader of a change log can restart too, and send likes again that it had already sent. Either way, some likes reach their buckets twice.

That's harmless. A repeated like finds its row already in its bucket, so it inserts nothing and changes no subtotal. And the job sets each total from the subtotals rather than adding to it, so writing a total again changes nothing. {{fig:job-restart}} shows a crash and the second read.

{{figure: job-restart}}

Unlikes need one more rule. Each like row carries a version from the liker's shard, raised by every like and unlike. An unlike leaves a tombstone in its bucket with that version, and subtracts one only if a live row was there. So an old like, replayed after the unlike, can't undo it.

If anything ever drifts, a nightly job recounts the busiest posts from the likers copy.

### Keeping photos for years {#keeping-photos}

Each day adds {{daily_storage}} of photos, counting every size and the store's spare pieces. A year adds {{yearly_storage}}.

The store cuts each file into pieces, adds a few spare pieces, and spreads them over several buildings. Any one building can go, and the file can still be rebuilt from the rest. The app says a post is up only once those pieces are written.

A post is rows as well as a file. Each database shard writes every change to a second machine before it answers.

If the first machine dies, the second one is promoted. Posting and liking on that shard pause for a few seconds, and nothing saved is lost. The change log's reader then carries on from its saved place.

The uploaded copy is {{original_share}} of each photo's bytes, and it's rarely read once the sizes exist. So after a month, it moves to a cheaper, slower tier. We keep it at all so we can make new sizes when screens change.

### Short video {#video}

Video takes the same path, with bigger files. It goes up as a **multipart upload**: numbered parts that the store joins at the end. Parts go in parallel, and only a failed part is sent again.

Instead of widths, a transcoder, a worker that re-encodes video, makes a few qualities cut into short chunks. The post stays hidden longer. Playback picks a quality chunk by chunk as the signal changes, and the chunks go through the CDN like photos.

### Stories and search {#stories-search}

A story shows for a day. Deleting each one on time is a rush of work, and a race with viewers. So a story expires by reading: it carries its end time, and readers skip it once that has passed. A cleanup job deletes it later.

The tray of faces at the top comes from a small map in memory, from each account to its newest story's time. The feed server checks Theo's following against it.

Search finds accounts by the first letters of a name. An index of names by those letters, with each account's follower count, returns the best few matches as Noor types. It's filled from the databases' change logs.
