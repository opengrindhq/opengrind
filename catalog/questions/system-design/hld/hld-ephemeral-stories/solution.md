## The question {#question}

A social app lets people post photos and short videos as stories. A story lasts a day, then vanishes.

Across the top of the app, each person sees a tray: a ring for each friend with a live story, one that hasn't ended yet. Tapping a ring plays that friend's stories, from the oldest. Design the stories feature, from the upload to the owner's list of who watched.

{{figure: question}}

We'll follow one story the whole way. Ines posts a short video from a train at 18:00 on Friday, on a bad signal. Her friend Dev sees her ring and taps it. Kai, a singer with {{celebrity_followers}}, posts that evening.

Here's one problem to keep in mind. Two minutes before the end, Dev opens his tray, so his phone now holds the link to Ines's video. A minute later Ana, another friend near Dev, watches it, so a server near them keeps a copy. A minute after the end, Dev taps Ines's ring.

{{figure: late-tap@the-tap}}

The nearby server has the bytes, and Dev has the link. What stops the video playing? Step 7 answers it.

## What we're building {#scope}

Ask before you design. The answers shape everything after.

| You ask | They say |
|---|---|
| How many people use it, and how often do they post and watch? | About {{dau}}. {{posters_pct}} post, about {{stories_per_poster}} each. Each person opens the tray about {{tray_opens}} and watches about {{watch_per_user}} a day. |
| How many friends, and how many have a live story at once? | About {{friends}} each, and about {{active_pct}} of them have a live story at any moment. A few accounts have {{celebrity_followers}}. |
| When exactly does a story end? | {{story_hours}} after it was posted. It must never play after that, even from a copy near the viewer. Freeing the space can come a little later. |
| How fresh must the tray be? | A friend's new story should show within a minute or so. Your own shows at once. |
| Who sees the views, and how exact? | Only the owner, as a list and a count, while the story lives. They may lag by seconds, but nobody is listed twice. |
| What about bad connections? | An upload must survive a dropped signal, and a retry must never post twice. |

A friend, here, is anyone you follow. So Kai's followers count as his friends.

So we're building posting, the tray, an end that holds everywhere, and the owner's list of viewers. The tray opens in about a fifth of a second.

We're not building media editing or filters. Replies, close-friend lists and highlights come back as practice variants. Ads and moderation are out. So is the friend graph itself: we ask it for a person's friends and take the answer.

## The numbers that matter {#numbers}

Five numbers, each from the answers above, shape the design.

- Watching outnumbers posting by {{read_write_ratio}}. So the work is in the tray and the media, not in posting.
- The tray is opened {{peak_tray_qps}} at peak, the busiest hour of the day. Any cost per open is multiplied by that.
- A person has {{friends}}, but only {{tray_entries}} have a live story at any moment. The tray only needs those.
- At peak, {{peak_egress}} of media is watched. That can't pass through our own servers.
- Kai's story draws {{hot_view_qps}} in its first minutes. One slice of a database records about {{partition_writes}}.

## Step 1: Post a story that ends in a day {#one-story}

Ines posts a short video. It must play for her friends for a day, and then never again. Start with the simplest design that does that.

> Think first: Ines posts a video that must vanish after a day. What do we store, and who decides when it ends?

Her phone sends the video to a story server, our service that takes posts. The video's bytes go to an **object store**: a store of files by name, such as S3. It's cheap for big files, and each file is read whole.

A row goes in a stories table: the story's id, its owner, its kind, the media's name, and an end time. The database runs on several nodes, each one machine. The table is split among them by owner, so all of Ines's rows sit together.

The database sets the end time from its own clock: the post time plus {{story_hours}}. A phone's clock can be wrong, or lie. So one clock decides.

```sql
-- Ines posts at 18:00 on Friday
INSERT INTO stories (owner, story_id, kind, media, ends_at)
VALUES ('Ines', 'train', 'video', 'ines/train', now() + interval '24 hours');
```

Every read asks only for rows whose end is still ahead, by the same clock.

```sql
-- Ines's live stories, oldest first
SELECT story_id, kind, media, ends_at
FROM stories
WHERE owner = 'Ines' AND ends_at > now()
ORDER BY ends_at;
```

{{figure: story-row}}

{{fig:story-row}} shows three rows read at noon on Saturday. Bo, another of Dev's friends, had a story that ended that morning. The read leaves it out, though its row is still there.

The story server stores the bytes first, then the row, so a row never names missing media. Each slice of the table is also kept on two other nodes. A write counts once a second node has it, and only then does Ines hear her post went through.

If a node dies, one holding a copy takes over within seconds, and no confirmed story is lost. Ines's phone just retries meanwhile.

{{figure: story-day@the-day}}

A job that deletes the row when the day is up would leave the story playing for as long as the job is late. With the end in the row, a late job only holds space.

The cost: every read compares a time, and ended rows and bytes stay until something removes them. Step 8 comes back to that.

## Step 2: Finish an upload on a bad signal {#retry-upload}

That retry brings the next problem. Halfway through Ines's upload, her train enters a tunnel. Later, once the bytes are in, the reply to her post is lost, so her phone sends the post again.

> Think first: Ines's upload drops halfway, and later the reply to her post is lost. What must the phone and the server do so she ends up with exactly one story?

Start with the bytes. The phone sends the video in parts, and the object store keeps each part it gets. After a drop, the phone asks which parts arrived, and sends only the rest.

{{figure: upload-parts}}

In {{fig:upload-parts}}, parts one to three arrive, then the tunnel. Part four is lost. Out of the tunnel, the phone asks, hears "one to three", and sends four and five. Starting over would work too, but on a bad signal a large video may never finish.

Now the post. The phone picks an **idempotency key** once for this post: an id it sends with every try. The stories table keeps the key under a unique constraint on owner and key, a rule that refuses a second row with the same pair.

So the first try writes the row, and its reply is lost. The second try, with the same key, finds the first row and returns it.

```sql
-- every try of Ines's post carries the same key, K
INSERT INTO stories (owner, idem_key, story_id, kind, media, ends_at)
VALUES ('Ines', 'K', 'train', 'video', 'ines/train', now() + interval '24 hours')
ON CONFLICT (owner, idem_key) DO NOTHING;
-- then read the row back by owner and key, whichever try wrote it
```

Refusing a video that matches a recent post would break. Ines may post the same clip twice on purpose.

The price is clutter: parts of uploads that never finish. A rule on the object store drops them after a day.

## Step 3: Show the tray of friends' stories {#build-on-open}

Ines's story is stored. Now Dev opens the app and should see a ring for each friend with a live story.

> Think first: Dev opens the app. What's the simplest way to show him which friends have a live story?

Build the tray when it's opened. A tray server, the service that builds trays, asks the friend graph for Dev's friends. The friend graph is the store of who follows whom.

Then it reads each friend's live stories from the table, one read per friend, since the table is split by owner. Friends with any live story go in the tray, the latest poster first. Each entry carries links to the media, so a tap plays at once.

This is **fan-out on read**: what Dev sees is built when he opens it, from each friend's own data. Nothing is prepared ahead, so the tray is never stale.

The other way round is pushing: when Ines posts, write her story into every friend's stored tray. Step 4 weighs it.

{{figure: dev-opens@all-eight}}

Dev has eight friends, and two of them, Ines and Ana, have a live story. {{fig:dev-opens}} shows one open: eight reads, and six find nothing. A small app can live with that. But an average person has {{friends}}.

## Step 4: Ask only the friends who have a story {#live-friends}

Now multiply by our size. A read per friend on every open is {{naive_head_reads}} at peak. One database node answers about {{head_node_reads}}.

{{figure: open-load@every}}

> Think first: At peak, a read per friend per open is {{naive_head_reads}}. Most of those friends have no story. What could we skip?

Adding nodes would work, at a cost. We run each node at half load, leaving room for a burst, and keep one spare for a failure. That's about {{naive_nodes}}, nearly all their work finding nothing.

Only {{tray_entries}} of a person's friends have a live story at any moment. So skip the rest.

Each tray server keeps a set in memory: every user with a live story, listed once, with their latest end time. The set is fed by **change data capture** on the stories table: a stream of every change the table makes, that other servers can follow. When Ines posts, the stream carries her row, and every tray server adds her.

{{figure: tray-server}}

An expired user is skipped on read, so a late sweep only frees memory. A sweep every few minutes drops them. Each entry is a user id and a time, {{active_set_bytes}} in all, and a few times that once in memory. That fits on every tray server.

To build Dev's tray, the server keeps the friends in the set whose end is ahead, and reads just their stories. For Dev, that's two reads, not eight.

{{figure: dev-opens@two-live}}

The reads go out together, so the slowest sets the time. One slower than a tenth of a second is dropped, and the tray ships without that friend until the next open.

Now weigh pushing. Writing each story into every friend's tray costs {{write_fanout_peak}} at peak. Our reads make {{live_head_reads}}, so pushing isn't wrong.

{{figure: two-trays}}

| Option | Verdict |
|---|---|
| Add database nodes until the reads fit | Works at a cost: about {{naive_nodes}}, nearly all finding nothing |
| Write each new story into every friend's stored tray | Works at a cost: fewer writes than our reads, but a stored tray for every person. One of Kai's posts takes {{celeb_push_s}}, even at {{tray_write_rate}} for that post alone, and an early delete must reach every copy |
| Draw the rings from the set, and read stories only at a tap | Works at a cost: no reads at open, but every tap waits on a read |
| Keep the set, and read only the friends in it | Our pick |

We read more than pushing would write, and in return nobody keeps a stored tray.

{{figure: open-load@live-only}}

The cost: Dev sees a friend's new story a few seconds late, once the stream reaches his server. And most of these reads rebuild trays Dev saw seconds ago.

## Step 5: Reuse a tray for a minute {#tray-cache}

Reading only live friends is {{live_head_reads}} at peak, about {{live_head_nodes}} at half load with a spare. It fits. But Dev goes back to his tray between friends' stories, again and again.

> Think first: Dev opens his tray four times in a minute, between friends' stories. Must we build it four times?

No. Keep each finished tray in a cache: a fast store in memory, keyed by the viewer. A cached tray lives a minute at most. That limit is its **time to live**: how long a cached copy may be used before it must be built again.

A tray also never lives past the earliest end among its stories. An open the cache answers is a hit; one it can't is a miss, which builds the tray. A hit still drops any story whose end has passed.

{{figure: tray-reuse}}

In {{fig:tray-reuse}}, Dev's first open builds his tray, and his next two are hits. Gus's story ends at 17:40:40, so the tray expires then, and the next open builds it again.

People dip in and out of the tray while they watch, so we assume {{tray_miss_pct}} of opens miss.

Story reads then fall to {{head_reads_peak}}, about {{head_nodes}}.

If every open missed, we'd be back to {{live_head_nodes}}. That still works, so guessing wrong costs us machines, not the design. We measure once live.

{{figure: open-load@after-cache}}

| Option | Verdict |
|---|---|
| No cache: build every tray at open | Works at a cost: about {{live_head_nodes}} for the story reads |
| Cache each author's live stories, shared by all their friends | Works at a cost: database reads fall as far, with no stale minute, but every open still gathers one entry per live friend from many cache nodes |
| Cache each viewer's tray for a minute, never past its earliest end | Our pick |

A tray can now be a minute behind. An hour would break what we agreed. Ines's own app shows her story at once, from the reply to her post.

So Dev taps Ines's ring, and the tray holds a link. Where do the bytes come from?

## Step 6: Send the video from near the viewer {#from-the-edge}

Stories are watched {{peak_view_qps}} at peak, at about {{avg_media_bytes}} each.

So at peak, {{peak_egress}} of media goes out.

> Think first: Dev taps Ines's ring. At peak, {{peak_egress}} of media is being watched. Where should the bytes come from?

Through the tray servers, every byte would cross our servers twice. Straight from the object store works, at a cost: it's far from most viewers, and every view reads it again.

Instead, the tray hands out links, and the phone fetches the bytes from a **CDN**: a network of servers near viewers, called edges, that keep copies of what's asked for.

An edge with no copy fetches it from the object store once, and keeps it. The edges answer all but {{cdn_miss_pct}} of requests, so the object store sends {{origin_egress}}.

{{figure: media-load}}

When Ana watches Ines's video, the edge near her and Dev fetches it once. When Dev taps, the edge sends him its copy.

The catch: copies of Ines's video now sit on edges that run none of our code, kept as long as each edge likes.

## Step 7: Stop a story at its end, everywhere {#end-everywhere}

Back to the problem from the start. Ines's story ends Saturday at 18:00. At 17:58, Dev opened his tray, so his phone holds the link.

At 17:59, the edge near him copied the video for Ana. At 18:01, Dev taps. The table and the tray check the end, but the edge never asks them.

> Think first: The edge near Dev holds Ines's video, and Dev's phone holds the link. He taps one minute after the end. What stops it?

A job that deletes the story at its end may be late, and never touches the edge. Telling the edge to expire its copy fails too: an edge may keep a copy past its expiry, and a later request fetches the bytes again.

{{figure: three-ends}}

So put the end time in the link. The tray server signs each link with a secret it shares with the CDN. The link holds the media's name, the story's end time, and a signature over both. This is a **signed URL**: a link that carries its own terms, with a signature nobody else can forge.

> Know first: a signature here is a short code worked out from the link's text and a secret key, such as an HMAC. Without the key, nobody can make a code that fits. Change one letter of the end time, and the code no longer fits. The key comes from a secure random source.

{{figure: media-link}}

The edge checks the signature and the time first, on every request. Only then does it look up its copy, by the media's name alone. A request before 18:00:00 plays. One at 18:00:00 or later is refused, even with the bytes in hand.

{{figure: late-tap@the-check}}

So at 17:59:59 Dev would see it, and at 18:01 he doesn't. The link signs only the name and the end, so it's the same for every friend. If Dev forwards it to a stranger, it plays for them too, until the end. Go deeper narrows that.

Two more doors stay shut. The object store is private to the CDN, so nobody can go around the edge with a bare name.

And the phone's own bytes are a copy too. Dev's phone may have fetched Ines's video ahead, so the app checks each story's end before playing it. It uses the server's time, which every tray carries, never the phone's clock.

{{figure: copies}}

{{fig:copies}} shows every place a copy sits, and what stops each one.

What's left is clock error. Each edge checks on its own clock, so a story ends early or late by that clock's error.

## Step 8: Free the space after the end {#free-space}

Nothing ended can play. But {{daily_media_bytes}} of media is written every day, and nothing removes it yet.

> Think first: Ended stories can't play. Must we still delete them, and how soon?

Yes, for space, though no viewer depends on how soon. A sweeper, a background job, finds ended stories through each partition's index on the end time. A partition is the slice of the table on one node. Its index is a list the database keeps of the rows sorted by end, so the oldest come first.

For each ended story, the sweeper deletes the media, then the row. Over a day, it removes as many stories as are posted.

{{figure: after-the-end}}

The order matters. If the sweeper crashes after deleting the media, the row is still there, so the next pass finds it and finishes. Deleting the row first would leave media that nothing names.

{{figure: story-day@bytes-freed}}

One gap is left. If the story server crashes between storing the bytes and writing the row, nothing names the media. So a rule on the object store drops any media older than two days. It's a backstop: a second net behind the sweeper.

| Option | Verdict |
|---|---|
| Never delete, since nothing ended plays | Breaks: {{daily_media_bytes}} more every day, for nothing |
| Only a rule on the object store that drops media after two days | Works at a cost: the rule runs about once a day, so media can sit for up to three days, three times what we need |
| A sweeper soon after each end, with the rule as a backstop | Our pick |

The cost is a job to run and watch. Its lag, the age of the oldest ended story still stored, is the number to alert on.

With space handled, Ines wants to know who watched.

## Step 9: Show Ines who watched {#who-watched}

Ines opens her story and wants the list of who watched it, and how many.

> Think first: Dev watches Ines's story. How does Ines get a list of viewers with Dev on it exactly once?

Dev's phone reports a view once the story starts playing. The story server puts the report on a **message queue** and answers at once. A message queue is a list of work, kept in order until it's done, such as Kafka.

A recorder, a worker that reads the queue at its own pace, writes one row per viewer in a view store. The view store is split by story, and each row is keyed by story and viewer.

{{figure: view-path}}

A queue can hand over the same report twice, for example when a recorder dies before telling the queue it's done. The key refuses the second row, so Dev is listed once.

{{figure: same-view-twice}}

The story's count sits in the same partition as its rows. So one transaction adds the row and, only if it was new, adds one to the count. A transaction is a group of writes that happens whole or not at all. Together they are one view recorded.

At peak, the recorders take {{peak_view_qps}}, spread over many stories and so over many partitions. Each row keeps the story's end time, and the view store drops it a little after.

| Option | Verdict |
|---|---|
| Write the row inside the report call | Works at a cost: the call waits on the view store, and when that's slow or down, every report fails and phones retry at once |
| One counter per story | Breaks: Ines asked who, not only how many |
| A queue, then one row per viewer, keyed by story and viewer | Our pick |

In exchange, counts lag by seconds, and a view store outage only delays them.

Ines's story gets a few views a minute. Kai's is another matter.

## Step 10: Spread one story's viewers {#kai-crowd}

Kai posts, and a big share of his {{celebrity_followers}} rush in. His story gets {{hot_view_qps}} in its first minutes.

Every view is keyed by the same story, so all land on one partition of the view store. One partition records {{partition_writes}}, and we plan to use half.

> Think first: Kai's story gets {{hot_view_qps}}, and one partition records {{partition_writes}}. What do we do?

{{figure: kai-rush@rush}}

Kai's story is a **hot key**: one key that sends its partition more than it can take. More partitions won't help, since every row of Kai's story has the same key.

Split the story's viewer list into buckets instead. The bucket comes from a hash of the viewer's id: a number worked out from the id, always the same for the same id. So Dev always lands in the same bucket. The key is now story, bucket and viewer, and it still refuses Dev's second row.

{{figure: kai-viewers}}

A random bucket would break: a repeated report could land in a second one, and list Dev twice.

Each bucket keeps its own count, in its own partition. Kai's story gets {{hot_buckets}}, set when he posts, from his follower count. Most stories get one.

{{figure: kai-rush@buckets}}

The queue is split by story and viewer too, or its partition for Kai would be just as hot. To see his count, Kai adds up every bucket's count. His list of viewers is paged, one bucket at a time.

The tray side is fine. Kai's stories are read {{celeb_head_reads}} at peak, after the cache, far below one node's {{head_node_reads}}. And the edges carry his video.

The cost: Kai's reads merge several buckets. And the bucket count is fixed at posting, so a small account's story that suddenly goes viral stays in one bucket. Go deeper comes back to that.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. First, Ines posting from her train.

{{figure: flow-post}}

Second, Dev opening his tray and tapping Ines's ring. On a normal open, the tray comes from the cache; this is a miss.

{{figure: flow-open}}

Third, Ines's story ending on Saturday.

{{figure: flow-end}}

Here's what each store keeps, and when it goes.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: a cheap tray, an end that holds everywhere, and Kai's crowd. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how many post and watch, friends, when a story ends, who sees views |
| 8 | Steps 1 to 3: the row with its end, safe retries, a tray built at open |
| 12 | Steps 4 and 5: only live friends, pushing against reading, the tray cache |
| 12 | Steps 6 to 8: the edges, the link that carries the end, freeing space |
| 8 | Steps 9 and 10: views through a queue, and Kai's buckets |

Don't open with arithmetic. Give the sizes from the scope, then do each sum when it decides something. Here, that's reads per open against one node, media at peak, and Kai's rush against one partition.

Expect a push on one of these. Each is answered under Go deeper.

- A tray server restarts at the busiest hour. What do its trays look like?
- Why does every upload pass through your servers?
- The view store is down for twenty minutes. What's lost?
- Whose clock ends a story?
- Ines deletes a story an hour after posting. How soon is it gone?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one row, and let each requirement and number push the design.

1. A story is a row whose end comes from the database's clock, and every read checks it.
2. Bad signals: uploads in parts, and a key on each post.
3. The tray: built at open, from only the friends in a set fed by the table's changes.
4. Repeated opens: each viewer's tray cached for a minute, never past its earliest end.
5. Media at peak: edges near the viewer.
6. Copies everywhere: the end in a signed link, checked by the edge and the app.
7. Space: a sweeper after the end, with a backstop rule.
8. Views: a queue, a row per viewer, and buckets for a big story.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### A tray server restarts at peak {#cold-start}

A restarted tray server has an empty set, so its trays would come out empty. It copies the set from another tray server, with that server's place in the stream, and follows the stream from there. The load balancer, which spreads opens over the tray servers, sends it no opens until it has caught up.

If every tray server restarts at once, each rebuilds its set from the stories table, reading every row whose end is ahead through the end-time index.

The stream can also stall without an error, and new stories then quietly miss trays. So we alert when a tray server falls more than a few seconds behind. Ines still sees her own story, from the reply to her post.

The tray cache is its own store, so no trays are lost when a tray server restarts. Losing a cache node sends its viewers to the database at once, a small share of {{head_reads_peak}}. Losing the whole cache would send reads toward {{live_head_reads}}, more than the database takes. So the cache keeps a copy of each node.

A cold cache has one more trap. Dev opens twice in a second, and both opens miss. The load balancer sends one viewer's opens to the same tray server, so that server builds his tray once and answers both.

{{figure: cold-tray}}

Builds cost processor time too. At peak, {{tray_servers}} do the building, with one spare.

### Uploads that skip our servers {#direct-upload}

So far, every upload passes through the story server: {{peak_upload}} at peak, through servers that only pass bytes along.

Instead, the story server hands the phone a **presigned upload**: a short-lived link that lets a phone write one file straight to the object store. The phone sends the video as a **multipart upload**, the object store's own way to take a file in numbered parts, as in step 2.

When the upload is complete, the phone posts with its key, and the story server writes the row. The row still comes after the bytes. An upload link lives a few minutes and names one file, so it can't be used for anything else.

### The view store is down for twenty minutes {#view-outage}

The view store goes down for {{outage_min}}. Dev watches Ines's story in the middle of it.

His phone reports the view as usual. The story server puts it on the queue and answers, so Dev notices nothing. The recorders can't write, so the queue holds the reports, for days if need be.

{{figure: view-outage}}

When the store is back, the recorders work through the backlog, oldest first. Sized at half load, they can take twice the normal rate. Half keeps up with new reports, and the other half works off the backlog as fast as the outage built it, in about {{drain_min}}.

Dev reported five minutes in, so his row is written two and a half minutes after the store returns. Ines's count is late by that much, and then right.

A phone that couldn't reach the story server sends its report later. The key makes that safe, even if the first one got through after all.

When one node of the view store dies, the harm is smaller. Like the stories table, each partition is kept on other nodes, and one with a copy takes over in seconds. Its reports wait in the queue meanwhile.

### Whose clock ends a story? {#clocks}

The database sets the end, once, from its own clock. After that the end is a fixed time, written in the row and the link.

Many clocks compare against it. The database filters reads on its clock, and each edge checks links on its own. An edge whose clock runs slow plays a story late by as much. So edge clocks are kept in sync, and an alert fires when one drifts by {{clock_alert_s}}.

The phone's clock is never trusted. The app corrects it with the server's time from each tray.

A video already being sent at 18:00 finishes, since the check happens when the request starts. Long videos fetched in pieces would carry the link on each piece, so the edge would refuse pieces after the end.

### A small account goes viral {#surprise-viral}

Bo's story starts in one bucket, like most. Then it takes off, and its one partition heats up. Raising the bucket count can move viewers, since a viewer's hash picks a different bucket out of more. Dev could be listed again in another bucket.

So the bucket count only ever doubles, and the story records it in the view store. A recorder doubles it when one bucket passes half a partition's rate.

Under each doubling, a viewer either stays put or moves to exactly one new bucket. Before writing, a recorder checks every earlier bucket the viewer could have been in, one per doubling. If the viewer is in any, it skips the write.

That costs an extra read per report for each doubling, for that story alone. Reading Bo's list and count now means reading every bucket.

### Putting unwatched friends first {#unwatched-first}

People expect friends with unseen stories to come first. The phone already knows what Dev watched, since it played those stories.

So the phone keeps the ids it has played, until each story's end, and puts friends with an unwatched story first. Our side keeps nothing for this. Two of Dev's phones may disagree for a while, which only changes an order.

### Ines deletes a story early, or blocks Dev {#delete-early}

Ines deletes her train video an hour after posting. Her links still work until the story's end, and edges hold copies. So a delete has three parts: drop the row, drop the bytes, and ask the CDN to purge the media by name.

A crash between them must not lose a part. So the story server puts the delete on a queue and answers Ines, and a worker retries until all three succeed.

Once the row is gone, every read skips it, though a cached tray may hold the link for a minute. Edges take seconds to minutes to purge, and may send their copy until then. A phone that fetched the video ahead can play it until its next tray, or the story's end if Dev never opens one. That's the window, and we say so.

A block is harder. If Ines blocks Dev, his next tray leaves her out, but the link he holds works until the end.

To shrink both windows, sign links for a few minutes at most, never past the end. Each tray is signed afresh when it's built, and the edge still keys its copies by name.

### Other ways {#other-ways}

Pushing has a standard name too: **fan-out on write**, copying each new post into every friend's stored list when it's posted. Many real systems mix it with ours. Small accounts push their stories into each friend's stored tray, and big accounts are read at open. That writes less than pushing everything and reads less than our design, at the price of two paths to keep right.

An app may run in several regions, each a group of data centers in one part of the world. Each region keeps its own copy of the stories table, the set and the cache. The end in the row and the link still decides, wherever the copy sits.

A reply is a message to the story's owner, kept in messaging, not with the story.

A highlight is a story kept past its end on purpose. Its media is copied to a place neither the sweeper nor the two-day rule touches. It gets its own row in a highlights table, and links signed for a while at a time.
