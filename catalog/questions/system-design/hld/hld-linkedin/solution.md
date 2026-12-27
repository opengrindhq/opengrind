## The question {#question}

A professional network has a home feed. Omar is a recruiter, and opens it about twenty times a week. Hana is a nurse, and looks in about once a month. Both follow the same people. Design the feed.

{{figure: question}}

They follow four accounts: Ines, a former colleague; Kofi, their old manager; Northbeam, a company; and Delphine, a well-known founder with {{top_followers}}.

On Tuesday at 9:00, Ines posts that she has a new job. Omar opens the feed a minute later. Hana opens it the next Monday at 9:00, for the first time in four weeks. We'll follow that week.

Here's one problem to keep in mind. Putting a post in a feed is work, and somebody has to do it: the author's side when it's posted, or the reader's side when the feed is opened.

{{figure: four-pairs@asked}}

{{fig:four-pairs}} has four cells to fill. Should they all get the same answer? Steps 4 and 5 fill them in.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Whose posts are in the feed? | People and companies the member follows. Nothing suggested, for now. |
| How often do members open it? | It varies a lot. Some open it all day. Most look in less than once a week. |
| How soon should a new post show up? | Within about {{fresh_s}} of posting, on the follower's next open. |
| Newest first, or most relevant first? | Most relevant first, among recent posts. A member who was away shouldn't miss a colleague's big news. |
| How many followers can one account have? | Up to {{top_followers}}. |
| What happens when a post is deleted? | It must be gone from the next page anyone loads, within seconds. |

So members publish posts, open a feed with the posts that matter most to them first, and scroll with nothing repeated or skipped. They can also take a post back, everywhere. The first page shows within half a second, and no published post is lost when a machine dies.

We're not building likes and comments, adverts, job suggestions or search. We're also leaving out connection requests. We only need to know who follows whom.

## The numbers that matter {#numbers}

Four numbers decide this design. They're assumptions, so say them out loud and check them.

- An average member follows {{follows}}. That's what building one feed costs: a lookup for each. (A lookup is one question to a store, such as "Ines's newest posts".)
- About {{arrivals_day}} arrive for that member. That's what keeping a feed ready costs: a write for each.
- At the weekday morning peak there are {{peak_opens}}. The first cost is paid at every open. The second is paid whether the member comes or not.
- The biggest accounts have {{top_followers}}. That's how much copying one post can set off.

{{all-numbers}}

## Step 1: Build the feed when it's opened {#at-open}

Ines posts that she has a new job. Omar follows her, and opens the app to see what's new. Start with the simplest design that shows him.

> Think first: Omar follows four accounts and opens the app. What's the simplest way to show him their newest posts?

Two tables are enough. A post store holds each post: an id, the author, the time and the text. An index on author and time, like the index of a book, makes one account's newest posts quick to find. A follow store has one row for each follow, such as "Omar follows Ines".

When Omar opens the app, the feed service asks which accounts he follows. It looks up the newest posts of each, and merges them, newest first for now.

```sql
-- one lookup, run for each account Omar follows
SELECT id, author, time, text
FROM posts
WHERE author = 'Ines'
ORDER BY time DESC
LIMIT 20;
```

One machine can't hold every post, so posts are split across machines by author. Each account's newest posts are then one lookup on one machine.

Posting costs one write. All the other work is done when somebody looks, and only for that person. This is **fan-out on read**: a feed is put together when its reader opens it.

Let's keep a bill for the week, Tuesday to Monday. Omar opens twenty times and follows four accounts, so that's 80 lookups. Hana opens once, so hers is 4.

{{figure: bill@at-open}}

The cost is waste. Each open looks up every account the member follows, even when none has posted since the last time. The four accounts posted ten times all week, and Omar's 80 lookups found only those ten posts. What does that waste come to at our size?

## Step 2: Copy each post when it's made {#at-post}

At the peak, building every feed at open is {{pull_lookups}}. Each open also waits for the slowest of its {{follows}}.

> Think first: Omar opens twenty times a week, and most of those lookups find nothing new. When else could we do that work?

Do it when the post is made. Keep a feed list for each member: the ids of the newest {{list_len}} from the accounts they follow. The lists live in a cache, a fast store in memory, such as Redis. They're split across machines by member, so one list is one read.

When Ines posts, her post's id is added to the list of each of her followers. This is **fan-out on write**: a new post is copied into every follower's list when it's made.

An open now reads one list, then loads those posts in one batch. Followers of one account all load the same posts, so we keep their text in a second cache, the post cache. It asks the post store only for a post it doesn't have.

Here's the week again. We count a write and a lookup as the same work, which is close enough for small ones in memory.

{{figure: bill@at-post}}

Omar's bill falls from 80 to 30: ten ids written to his list, and twenty reads of it. Hana's rises from 4 to 11: the same ten ids written, for a list she read once.

So which way is less work for everyone together? Writing each new post once for every follower comes to {{push_writes}} at the peak.

{{figure: two-loads}}

{{fig:two-loads}} draws the two to scale. Either can be built, but copying is far less work, and an open no longer waits for the slowest of many lookups.

| Option | Verdict |
|---|---|
| Save each finished feed for ten minutes | Breaks: Omar opens at 8:55 and again at 9:01, and gets the first feed again, without Ines's post |
| Add copies of the post store, and keep building at open | Works at a cost: the same lookups on more machines, and each open still waits for the slowest |
| Copy each post's id into its followers' lists | Our pick |

We take it for now, and keep Hana's bill in mind. The cost is that one post is now a write for each follower. And a list is written whether or not its owner ever comes.

## Step 3: Answer the author before copying {#answer-first}

Ines has about {{followers_per_post}}. When she posts, one of the cache machines that hold their lists is restarting. Her post is saved, but her request waits for the lists on that machine, and times out. She presses Post again, and now there are two.

> Think first: Ines presses Post while one cache machine is restarting. What has to be done before we tell her "posted"?

Ines needs to know that her post is safe, not that everyone has it. So the post service saves the post together with a "new post" message, and answers her.

"Saved" means on two machines. The post store writes every change to a second copy, and the answer waits for both. If one machine dies, the other has her post and its message.

Then the post service passes the message to a **message queue**, such as Kafka: a list of jobs kept safe until a worker has done each one.

Copy workers read the queue. For each message, a worker asks the follow store who follows Ines, and adds the id to their lists.

{{figure: answer-first}}

In {{fig:answer-first}}, a worker dies halfway. A message counts as done only once all its lists are written. If that takes longer than {{retry_s}}, because the worker died or hangs, another worker gets the same message.

It does every list again. Adding an id that a list already holds changes nothing, so the repeat does no harm.

Three details make this work:

- The post and its message are saved in one step, so there's never a post whose message was forgotten. Go deeper shows how.
- A long list of followers is cut into parts, so many workers can share one post. Each part takes well under a second, and is repeated on its own.
- The app gives each post a key of its own, a random id made once. If Ines presses Post twice, both requests carry the same key, and one post is saved.

There's a wrong way to answer first: copying from the same server's memory, with no queue. If that server restarts, the copying stops halfway, and nobody knows.

Ines's followers now see the post a few seconds after she does. That fits the {{fresh_s}} we promised only while the workers keep up. So for now we need enough of them for the whole load of step 2, {{push_writes}}, and some to spare. That's a big fleet, and it writes to every list, read or not.

## Step 4: Stop copying for members who are away {#away}

On the Tuesday Ines posts, Hana hasn't opened the app for three weeks. Her four accounts post ten times a week, so about 30 ids have been written to a list nobody read. Building it once would have taken 4 lookups, one for each account.

> Think first: Hana was last here three weeks ago, and we've written her list all that time. When should we have stopped?

Choose for each reader. What we need is the day to stop.

Take an average member. Building the feed once costs a lookup for each of {{follows}}. Keeping the list ready costs a write for each post, {{arrivals_day}}. So after {{active_days}} away, the writes have cost as much as one build.

{{figure: break-even}}

That's the **break-even point**: where going on has cost as much as the other choice would. In {{fig:break-even}} it's where the two lines cross, and that's where we stop. The list is dropped, and workers skip its owner.

When Hana comes back, the feed service builds her list as in step 1 and saves it. The copying starts again.

Why there? Nobody knows when Hana will be back, so no line is perfect. This one limits the worst case.

A member who returns just after we stop has cost us the wasted writes plus one build. That's about twice the better choice, and for a member whose accounts post at the average rate, it never gets worse.

Hana's four accounts post more than average. Each visit starts {{active_days}} of copying again, about 14 ids on top of her 4 lookups. Never copying would have been cheaper for her, and never stopping dearer, at over 40 a month.

Her own line would come after three days. One line for everybody is simpler, so we accept that.

| Option | Verdict |
|---|---|
| Keep every member's list ready | Works at a cost: most writes go to lists nobody opens |
| Stop as soon as someone misses a day | Works at a cost: anyone who skips weekends is rebuilt on Monday morning, our busiest hour |
| Stop when the wasted writes equal one build | Our pick |

Workers need to know whom to skip. They keep an active set: one bit for each member, a yes or no for whether they've been here in the last {{active_days}}. For all our members that's {{active_set_bytes}}, small enough for every worker to hold.

The feed service sets a member's bit when they open the app. A nightly job clears the bits of members past the line, and drops their lists.

Now count who that leaves out. We assume {{away_share}} of members haven't opened the app in that time.

- The copying falls to {{push_writes_active}} at the peak. A fleet that does {{fanout_capacity}} has room for a burst and a lost machine.
- The lists shrink from {{lists_all_bytes}} of memory to {{lists_active_bytes}}.

Back to our two readers, for the week we follow. Omar stays on copies, at 30. Hana is built at open, at 4 (we leave out the one write that saves her list). Together that's 34.

Building both at open was 80 and 4, so 84. Copying for both was 30 and 11, so 41.

{{figure: bill@away}}

The cost falls on Hana. Her first open is slower, because it waits for the build. Members coming back like her add {{return_lookups}} at the peak, a small part of what step 1 needed.

{{figure: four-pairs@away}}

That fills the top row. But Delphine posts too, and her followers aren't counted in thousands.

## Step 5: Leave out the biggest accounts {#big-accounts}

Delphine has {{top_followers}}. Even without the members who are away, one post by her is {{big_writes}}.

> Think first: Delphine posts, and even without the members who are away that's {{big_writes}} at once. What would you do with her post?

At the peak, a good part of the workers are busy with everyone else's posts. They do {{fanout_capacity}}, and {{push_writes_active}} are taken. That leaves {{spare_writes}}, so copying her post takes {{big_push_s}}. We promised {{fresh_s}}.

Put every worker on it, and it still takes {{big_all_s}}. Ines's post, queued behind it, waits all that time.

{{figure: big-post}}

So don't copy Delphine's posts at all. An account with more than {{big_line}} is marked big, and workers skip its posts. Beside each member's list, we keep the short set of big accounts they follow.

When Omar opens the app, the feed service reads his list. It also looks up the newest posts of those few accounts in the post store, as in step 1, and merges the two. Delphine's post is one write, and every follower's next open finds it.

A feed is now part copied and part looked up. That's a **hybrid fan-out**: ordinary authors' posts are copied, and the biggest authors' are looked up at open.

Why draw the line at {{big_line}}? One post by an account that size is {{line_writes}}. With {{spare_writes}} to spare, that's about one second of work, so it can't hold up the others for long.

| Option | Verdict |
|---|---|
| Add enough workers to copy it in time | Works at a cost: {{big_fleet}}, nearly three times the fleet, idle except for the seconds after a big post |
| Give big accounts a queue of their own | Breaks: Ines no longer waits, but Delphine's last followers still get her post late |
| Look big accounts up at open | Our pick |

{{figure: four-pairs@big-accounts}}

All four cells are full. Three are looked up when the feed is opened, and only one is copied. But that one covers most opens and most posts.

The cost is two ways to build and test. By count alone, it's even more work. Delphine's week is {{big_reads_week}}, one for each time a follower opens, against {{big_writes_week}} if we copied. The promise decides here, not the count.

And each open now has an extra trip to make, for the big accounts.

## Step 6: Keep the biggest accounts' lists close {#shared-lists}

A member follows about {{big_follows}}. So at the peak those add {{big_lookups}}, and every open waits for one more trip. The post store could take that. But nearly all of it asks for the same few lists.

> Think first: Everyone who follows Delphine looks up the same short list at every open. How could we do less work?

Everybody who follows Delphine gets the same answer. And there are only about {{big_accounts}} this big. The ids of their newest posts, {{big_kept}} each, fit in {{big_lists_bytes}}.

So every feed server keeps all of these lists in its own memory. This is **replication**: keeping the same data on several machines. An open finds Delphine's posts without asking anyone.

{{figure: shared-lists}}

Copy workers still get every "new post" message. When the author is big, the worker adds the post to one small log: a list that only grows, where each entry gets the next number. Every feed server reads that log in order, and adds each post to its own copy.

Could Ines's followers share like this? No. There are millions of accounts her size, too many to keep on every server, and each is asked for rarely.

| Option | Verdict |
|---|---|
| Leave the lookups in the post store | Works at a cost: a few extra copies of the store carry the load, and every open waits for one more trip |
| Keep the big lists on one shared cache | Works at a cost: the store is spared, but an open still makes the trip |
| Keep them on every feed server | Our pick: no trip, and the lists are small |

So this step isn't forced on us. It buys a shorter open.

The cost is that every server must hear about each big post, or it shows an old list. One log makes that easy to check. A server remembers the last number it read and asks for the next, so it can't skip a post.

But when nothing new comes, it may be a quiet minute, or the server may be cut off from the log. To tell them apart, a small job adds a "still here" entry every {{heartbeat_s}}.

A server that reads nothing for {{silent_s}} stops trusting its copy. It uses the post store, as in step 5, until it has read on to the end.

A new server notes the log's last number, loads all the lists from the post store, and reads on from there. Only then does it take members.

Every follower now has each post in time. But is it anywhere they'll look?

## Step 7: Put what matters first {#order}

Hana opens on Monday. There are ten posts from this week, with older ones below them. A page holds three posts in our small example.

Newest first, Ines's new job is the oldest of the ten, so it's on page four. Above it are five posts from Northbeam. Hana reads one page and leaves.

> Think first: Hana is back after four weeks and reads one page. Which posts should be on it?

Give every post a score for this reader, and sort by that. A post starts with points for who wrote it and what it is. A close colleague's new job gets many, and a company's notice gets few.

Then the points halve every {{half_life}}, so old news sinks by itself. A score that shrinks as a post gets older is called **time decay**.

Here's Hana's Monday:

- Ines's new job starts at 40 points. It's six days old, so it has halved twice: to 20, then to 10.
- Delphine's essay from Friday starts at 12. It has halved once, to 6.
- Northbeam's notice from this morning has 4, and hasn't had time to fade.

The other seven posts score lower than these.

{{figure: monday-feed}}

By time alone, those three would run the other way round. {{fig:score-fade}} shows how each got there. It also shows why Ines won't win for ever: in another week, her post will score about 2.

{{figure: score-fade}}

Where do the points come from? We set the points for each kind of post. For who wrote it, a nightly job gives each follow a closeness, a number that grows with what the member has opened and replied to. It's saved with the follow, and a copy sits beside the member's list.

A list entry also grows, from the post's id to its id, author, kind and time: {{entry_bytes}} in all. So one read brings everything the scores need. The feed service merges in the big accounts' posts, keeps the newest {{list_len}} of them all, and scores those.

| Option | Verdict |
|---|---|
| Newest first | Works at a cost: simple, and fine for Omar, but whoever posts most fills the page for someone who was away |
| Score each post once, when it's copied | Works at a cost: cheap to read, but a post Omar has already seen can't drop, and big accounts' posts are never copied |
| Score the recent posts at each open | Our pick |

The cost is {{scores_peak}} at the peak. Each is a few multiplications, so a handful of processor cores do it. A large learned model, with millions of multiplications for each post, couldn't score every post this way. Go deeper shows where one fits.

Another cost is hidden. The order now depends on when you ask, and Omar is about to scroll.

## Step 8: Scroll without repeats {#pages}

It's Friday, 8:59. Omar reads page one: posts A, B and C. At 9:00 Delphine publishes her essay, D, and for Omar it scores highest. If page two means "skip three", it skips D, A and B, and opens with C again.

> Think first: Omar has read three posts, and a new one lands on top. What should page two be?

{{figure: page-two}}

Order the feed once for each visit. A visit starts when Omar opens the feed, and gets an id of its own. That first open scores the posts and saves the ordered ids for {{order_ttl_min}}, under the visit id. Page two asks for that visit, from the fourth place on.

The saved order is a **snapshot**, a saved copy of how something stood at one moment. It never changes, so nothing repeats and nothing is skipped.

D doesn't push its way in. The app asks now and then whether anything new has come, and shows a "New posts" button. Tapping it starts a new visit, with a new order.

| Option | Verdict |
|---|---|
| Skip the posts already shown | Breaks: one new post at the top moves everything down |
| Continue below the last score shown | Works at a cost: every page scores everything again, and a post whose score changes in between is skipped or repeated |
| Send the whole order to the app | Works at a cost: nothing to store, but every kind of app must keep it, and a reload loses it |
| Save the order for the visit | Our pick |

The cost is about {{orders_bytes}} of saved orders at the peak, spread over the cache machines. A saved order ends after {{list_len}}. Below that, the app says "You're all caught up".

Come back after {{order_ttl_min}}, and the feed starts again from the top. The same happens if the machine holding the order dies. Omar gets a new order, and may see posts he has already read.

Post ids now sit in many lists, and in saved orders too. The next problem needs one of them gone.

## Step 9: Take a post back everywhere {#take-back}

A week later, Northbeam publishes its results a day early, by mistake. It deletes the post five minutes later. By then its id is in thousands of lists, and in the order saved for Omar's visit.

> Think first: Northbeam deletes a post whose id is already in thousands of lists. What do we change?

Change one place, and check it on every read. Lists and saved orders hold no text. The text comes from the post cache, or from the post store behind it, each time a page is built.

So a delete marks the post as deleted in the post store. The same mark takes the text's place in the post cache. Such a mark, left in place of deleted data, is a **tombstone**.

{{figure: take-back}}

The next page that would show the post finds the mark, and leaves it out. Nobody hunts through the lists: the dead ids sink, and fall off the end. A copy worker that's still adding the id does no harm either.

| Option | Verdict |
|---|---|
| Delete the row in the post store, and nothing else | Breaks: the post cache still has the text, and goes on serving it |
| Remove the id from every list | Works at a cost: as much work as copying the post, and it shows until the last list is done |
| Mark the post, and check when a page is built | Our pick |

The mark has to reach the post cache within seconds, so it can't wait behind other people's posts. The post service writes it there itself, right away.

If it dies between the two writes, the store has the mark, and the cache goes on serving the text. So the mark is saved together with a message, as a new post is in step 3. A small job repeats that message until the post cache has taken the mark. Edits and changes of who may see a post go the same way.

One race is left:

1. A feed server doesn't find the post in the cache, and loads its text from the store.
2. Northbeam deletes the post. The mark goes into the store and the cache.
3. The feed server puts the text it loaded into the cache, over the mark.

So each post carries a version that goes up with every change. The post cache refuses a version older than the one it holds, and the old text can't replace the mark. It also makes a repeated mark harmless.

Two small costs remain. A page can come up a post short, so the feed service loads a few extra. And a page already on someone's screen stays until they load another.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first takes Ines's post out to her followers.

{{figure: flow-post}}

If Delphine posts instead, the worker stops at the fourth message. It adds her post to the log that every feed server reads, and no list is written.

The second is Omar opening his feed, then scrolling.

{{figure: flow-open}}

For Hana on Monday, the second message finds no list. The feed service marks her active, builds a list from the follow store and the post store, and saves it. The rest is the same.

{{figure: stores}}

Only the two stores on disk can't be rebuilt. Everything in memory can be, at the price of slower opens for a while.

## In the interview {#interview}

Spend your time where the interviewer will push: who pays for the copying, the biggest accounts, and paging a feed that isn't in time order. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: how often members open, how fresh, what order, how many followers |
| 11 | Steps 1 to 3: build at open, copy at post, answer the author first |
| 14 | Steps 4 to 6: members who are away, the biggest accounts, their shared lists |
| 14 | Steps 7 to 9: the order, paging, taking a post back |

Don't stop at "copy for small accounts, look up for big ones". That's half the answer. Say what each choice costs, for which reader, and where you draw both lines.

Expect a push on one of these. Each is answered under Go deeper.

- Ten accounts just under the line post in the same moment. What happens?
- The post is saved, and the server dies. Who sends the message?
- Ines posts while Hana's list is being built. Does Hana see it?
- Everyone comes back on one morning. What breaks?
- You lose a cache machine. What do members see?
- A member follows twenty thousand accounts. What happens to their feed?

What each level should show:

{{levels}}

## Recap {#recap}

We kept a bill for two readers, and let it choose.

1. Build at open: cheap for Hana, wasteful for Omar.
2. Copy at post: cheap for Omar, wasteful for Hana.
3. Answer the author first, and copy from a queue.
4. Stop copying where the wasted writes equal one build.
5. Look up the biggest accounts at open, because copying them is late.
6. Keep their lists on every feed server, because they're few and shared.
7. Score by who, what and age, so a rare visitor sees what matters.
8. Save each visit's order, so scrolling never repeats.
9. Mark a deleted post once, and check the mark on every page.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Where the line for big accounts goes {#line}

One post at the line takes about a second of spare time. But posts come together. If ten accounts just under the line post in the same moment, copying them takes {{ten_line_s}}, all of what we promised.

Posts by big accounts pass through the same queue, so they'd be late too. So watch how long messages wait in the queue, and lower the line when the wait grows.

Accounts also cross the line. When one grows past it, a job first puts its newest posts in the log, and adds it to the set of big accounts beside each follower's list. Only then do workers stop copying its posts.

For a while a post may come both ways, copied and looked up. The merge keeps one copy of each post id, so it shows once.

Going down works in the other order. Workers start copying its posts again, and also go on adding them to the log. Once the posts made while it was big have dropped out of its newest {{big_kept}}, it leaves the log and the sets.

An account must fall well below the line, say to 80% of it, before it changes back. Otherwise one near the line would keep flipping.

### A post saved, and its message lost {#lost-message}

Suppose the post service saved the post first, and sent the message after. If it died in between, Ines would see her post, and her followers never would.

So both are written in one database transaction, which saves all of its changes or none. The message goes into an **outbox**, a table in the same database as the posts, holding messages still to be sent.

{{figure: lost-message}}

The post service normally passes the message on at once. A small sender job looks for messages still unsent after a second or two, and sends them. A message may then go out twice, and step 3 already made repeats harmless.

One more gap is Ines herself. She reloads right after posting, before the workers are done.

So the post service leaves a short note beside her list when she posts. For the next minute, an open that finds the note also looks up her own newest posts. Other opens make no extra trip.

### A post made while a list is being built {#return-race}

Hana returns, and Ines posts in the same second. The build has already read Ines's posts. A worker still has Hana down as away, and skips her. The new post reaches her neither way.

{{figure: return-race}}

The order of work closes most of this gap. The feed service marks Hana active first, and only then builds. Workers refresh their copy of the active set every few seconds, and one whose copy is over thirty seconds old stops until it has a fresh one. So a minute after the build, every worker knows Hana is back.

At that point the feed service looks once more at the accounts she follows, and adds anything the build missed. That doubles the lookups for returning members, to {{return_lookups_twice}}, still small beside step 1's. Counted strictly, a build now costs two, so our line could come later. We leave it, since stopping also frees memory.

Workers only add to a list that exists. If a list were missing, an add would otherwise create one with a single post in it, and Hana's feed would look empty.

What does Hana wait for? The lookups run side by side, and her first page waits {{build_wait}} at most, inside our half second. An account that hasn't answered by then is left out, and the second look adds it.

### The first Monday of January {#january}

After a long holiday, most lists have been dropped. Then {{january_back}} come back within {{morning_hours}}. Building all their lists at open would take {{january_lookups}}, against {{return_lookups}} at a usual peak.

{{figure: january}}

We know the date, so we start early.

Over the weekend before, take the members who came back on earlier Mondays like this one, about four in five of them. Mark each one active first, then build their list, as for Hana. Workers keep it fresh, and the nightly job leaves it alone, until Monday. Spread out like that, it's {{weekend_lookups}}. Monday is left with {{january_left}}.

That's still several times a usual peak, so builds get a limit. Beyond it, a member's first page comes from the twenty accounts closest to them, and the full list is built a little later. They see a shorter feed for a minute, not an error.

### Not showing the same post at every visit {#seen}

Omar opens twenty times a week. Ines's post scores high all week, so it would sit on top each time.

The app reports which posts were on his screen. The feed service keeps those ids beside his list, for as long as the posts are in it. At the next open, a post he has seen loses most of its points. A seen post with a new edit or a reply can win some back.

The score also shouldn't let one busy company fill a page. After sorting, walk down the list. If an author already has two posts on this page, move their next one to the page after.

### A learned model instead of a formula {#model}

A model that predicts what Hana will read can beat our formula. It's also far slower for each post. So rank twice: the formula picks the best hundred, and the model orders only those. That's **two-stage ranking**: a cheap rule picks a short list, and a costly model orders only that.

Give the model a time limit, say a tenth of a second. If it misses that, the formula's order goes out, and nobody sees an error.

Likes from people you follow, and suggested posts, come in at the same place. They're more candidates for the short list, scored with the rest.

Is a new order better? Show it to a small random share of members for a few weeks, and compare. Look at how often they come back and reply, not only at clicks. Look at rare visitors like Hana apart from Omar, or his many visits will hide hers.

### Following and unfollowing {#follow-changes}

Two questions are asked of the follow store: whom does Hana follow, and who follows Ines? Each needs its own split across machines. So a follow is stored twice, once by follower and once by the account followed.

The copy by follower is written first, and is the one we believe. The other is filled in through a queue, as posts are, so it can be a few seconds behind. A nightly check compares the two and repairs any gap.

When Hana follows someone new, the feed service looks up that account's recent posts and adds them to her list. If the account is big, it joins her set of big accounts instead.

What about a member who follows twenty thousand accounts? A build looks up only the thousand closest to them. Their list also fills in hours, and would soon push out a colleague's news. So when it's full, the accounts furthest from them lose their posts first.

Hundreds of big accounts are easier, since their lists are already in the feed server's memory. It takes only the few newest posts of each, so they can't crowd out everyone else.

When Hana unfollows someone, their posts are still in her list. The feed service keeps a short note of accounts she has just left, and drops their posts from each page. The note can go once those posts have fallen off the list.

### Losing a cache machine, and splitting the stores {#lost-cache}

Each store is split by what we ask it for:

- Posts by author, since we ask for one account's newest. A list entry carries the author, so a post's text is found there too.
- Lists by member, since we ask for one member's list.
- The post cache by post id, so one author's posts are spread out.

Entries for active members take {{lists_active_bytes}}. But closeness and the posts already seen sit beside each list, and bring one member to {{member_bytes}}. With {{cache_node_bytes}} on each machine and two copies of everything, that's {{cache_nodes}}, before spares.

Why pay for two copies, when a list can be rebuilt? One machine holds {{node_lists}}. Rebuilding them all is {{node_rebuild}}, and the members would arrive all at once.

With a second copy on another machine, reads move there in a few seconds. In the meantime, those members' opens fall back to a build, within the limit January gave us.

The second copy runs slightly behind, so the last few writes before the crash can be missing. That would leave a hole in a feed.

The queue keeps its messages for a day after they're done. So the workers go back to a minute before the crash, and do those messages again. Repeats change nothing.
