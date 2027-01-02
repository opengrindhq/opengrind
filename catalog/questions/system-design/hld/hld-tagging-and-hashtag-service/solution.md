## The question {#question}

It's the night of a lantern festival. Priya posts a photo: "Lanterns over the river! @tomas #lanternfest #river".

Her friend Tomas is told he was tagged. Anyone who opens the page of #lanternfest or #river finds her post there. Later she edits it, and then deletes it. Design the service behind those tags.

{{figure: question}}

Here's one problem to keep in mind. Priya posts with #river, then sees it's a canal and takes #river off. Each change is sent to #river's list, and the second one gets there first, as {{fig:race}} shows.

When both have landed, is her post on #river's page? Should it be? Step 8 answers it.

{{figure: race@old-lands-last}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What does a tag's page show? | The newest posts first, twenty at a time, as far back as you scroll. Every post with the tag must be there. |
| How soon must a new post be on its tags' pages? | The tags are on the post the moment it's published. On a normal day, its tags' pages have it within {{listed_within}}. |
| And when a tag or a post is removed? | Gone from the tag's page within {{listed_within}} too, even on a bad day. People delete posts for a reason. |
| How many tags can one post have? | At most {{max_tags}}, people and hashtags together. Most have about {{tags_per_post}}. |
| Are posts from private accounts listed? | No, only public ones. A post that turns private is treated like a delete here. |
| Does Tomas hear again each time the post is edited? | No. He hears once per post. |

So there are four jobs:

- Save a post's hashtags and tagged people with it.
- List every public post with a given tag, newest first.
- Tell a tagged person, once.
- Take tags off when a post is edited or deleted.

We're not building the trending list, a tag's "top posts", suggestions as you type, the home feed or photo storage.

## The numbers that matter {#numbers}

These are sizes we assume for a large app. Three of them change the design.

- **{{tag_rows_peak}}** go into the tag lists at the busiest moment. One machine can't write them, so the lists are split over many, in step 4.
- **{{hot_opens}}** land on one tag's page when the fireworks start. One machine can't answer them, which is step 10.
- **{{hot_posts}}** carry that same tag. One list can't take them in, which is step 11.

{{all-numbers}}

## Step 1: Save the tags with the post {#keep-tags}

Priya taps Publish. From that moment, her post must carry its three tags: #lanternfest, #river and Tomas.

> Think first: Priya's text has @tomas, #lanternfest and #river in it. What exactly do we save, and when?

Her phone sends the text to our post server. The server picks out the tags, and saves them in the post's own row in the database, in the same write as the text. So there's never a moment when the post is live without its tags. With two writes, a server that stopped between them would leave a live post with no tags.

{{figure: saved-post}}

{{fig:saved-post}} shows that we save what a tag means, not how it was typed. People write #LanternFest and #lanternfest for the same thing, so hashtags are saved in lower case. Tomas can change his name tomorrow, so he's saved as his user id, which never changes. The text stays just as Priya typed it. (We'll go on writing "Tomas" for his id.)

The cost is a little work on each post: one lookup for each tagged name. A post has at most {{max_tags}}, so that work has a limit.

Now we can go from a post to its tags. Mei, across town, taps #lanternfest. She needs to go the other way.

## Step 2: Find every post with a tag {#tag-lists}

Mei taps #lanternfest, and our only table is sorted by post. To find the posts with that tag, we'd have to read every post there is. We add {{posts_day}}.

> Think first: The posts table says which tags a post has. Mei wants the posts a tag has. What do we add?

Keep a second table, turned the other way round. It has one row for each tag on each post: the tag, then the post's id. This is an **inverted index**, like the index at the back of a book.

{{figure: turned-round}}

In {{fig:turned-round}}, two rows start with #lanternfest, and they're the two posts Mei wants. Tomas is a tag as well, so the posts he's tagged in are found in the same way.

Why not one row per tag, holding a list of all its posts? #lanternfest is on {{tag_posts}}. That row would be huge, and every new post would have to change it. With a row per post, a new post only adds rows.

For now both tables are in one database. So the post and its three rows are saved in one **transaction**: a group of writes that all happen, or none do.

Priya's post is now four rows, not one. And one fact, "this post has #river", is written in two places. Most of the trouble ahead comes from those two places saying different things.

## Step 3: Show the newest twenty, then the next {#newest-first}

Mei wants twenty posts, and #lanternfest is on {{tag_posts}}. Fetching them all and sorting them would throw away nearly all of that work, on every tap.

> Think first: How do we show the newest twenty of a very long list, and then the next twenty?

Keep each tag's rows in order, newest first. A post's id starts with the time it was published, so a bigger id is a newer post. Then the table can be sorted by tag, and inside a tag by post id.

The newest twenty are the first twenty rows, side by side. Reading them costs the same for a tag with forty posts or forty million.

```sql
-- Mei's first page
SELECT post_id FROM tag_rows
WHERE tag = '#lanternfest'
ORDER BY post_id DESC
LIMIT 20;

-- the next page: post 481 was the last one she saw
SELECT post_id FROM tag_rows
WHERE tag = '#lanternfest' AND post_id < 481
ORDER BY post_id DESC
LIMIT 20;
```

Why not ask for "rows 21 to 40"? Look at {{fig:one-stretch}}. Mei's first page ends at post 481. While she reads, three new posts arrive at the top and push every row down by three.

{{figure: one-stretch}}

Skipping twenty rows would show her three posts again. Starting after 481 shows her the right ones, whatever arrived above. That last id she saw is a **cursor**: it marks where the next page starts. Her phone sends it back with each request.

The cost is that there's one order only, the time a post was published. Add #lanternfest to a post from last year, and it goes where last year's posts are. So nobody can push an old post to the top with a busy tag.

For a small app, we could stop here. Ours isn't small.

## Step 4: Spread the lists over many machines {#split}

At the busiest moment, {{posts_peak}} arrive, and they need {{tag_rows_peak}} in the tag lists.

One machine takes about {{db_writes}}, so even the posts alone are too many for it.

{{figure: rows-each-second}}

> Think first: The lists must be split over many machines. Should we split them by post, or by tag?

Extra copies of the database don't help, since every copy has to take every write. So each machine must hold different rows. What we split by decides what a reader pays. {{fig:two-splits}} opens one page both ways.

{{figure: two-splits}}

| Split the rows by | Verdict |
|---|---|
| Post, so a post's rows stay beside it | Works at a cost: saving stays one transaction, but every page asks every machine. Add more machines, and each one still gets a question for every page. So they make no room for more readers |
| Tag, so a tag's whole list is on one machine | Our pick: one page asks one machine, and each new machine takes a share of the readers |

The field that decides which machine a row goes to is the **partition key**. For the lists, it's the tag. For the posts, it's the post id, because a post is always looked up by its id.

We run {{list_machines}} for the lists. At the busiest moment each takes about {{usual_rate}}, half of what it can. That leaves room for when something goes wrong. Each one's rows are also kept on two more machines, so one of those can take over if it dies (see Go deeper).

The cost is that a page is now two trips: twenty ids from the tag's machine, then those twenty posts from theirs. And a busy tag's whole list is on one machine, which steps 10 and 11 come back to.

One thing breaks, too. Priya's post is on one machine, and its three rows are on up to three others. One transaction can no longer cover them all.

## Step 5: Get the post onto every list {#never-missed}

The post server saves Priya's post and adds it to #lanternfest. Then it crashes, before #river. Nobody is left who knows that #river is missing a row.

{{figure: half-done}}

> Think first: The post server crashes after writing one of three lists. How does the post still get onto the other two?

The work that's left has to be written down somewhere safer than the server that just crashed.

| Option | Verdict |
|---|---|
| The post server retries until every list is written | Breaks: if it crashes, the retry goes with it |
| One transaction across all the machines | Works at a cost: a post waits for the machines of up to {{max_tags}}, and one that's down stops every post with a tag on it |
| Save a note of the work with the post, and let a worker follow it | Our pick |

So beside the post's row, in the same transaction, the post server saves a change note: "post 900, version 1, add #lanternfest, #river, Tomas". Version 1 is her first saved version. That table of notes is an **outbox**. If the post is saved, so is the note.

Two more parts carry it from there. A small program, the relay, copies each new note to a **log**: a list of messages that only grows, such as Kafka. Ours keeps each note for {{log_days}}. Then an index worker reads the note, and writes the three rows.

{{figure: note-kept}}

A worker remembers its place in the log, and moves it forward only when all of a note's rows are written. If it stops halfway, as it might after #lanternfest in {{fig:note-kept}}, another worker starts from that place. It does the whole note again. Writing the same row twice changes nothing, so that's safe.

The relay saves its place in the same way, and at worst copies a few notes twice.

The log is split too, by post id. So all of one post's notes reach one worker, in order.

Could the post server send the note straight to the log, and skip the outbox? It could crash between saving the post and sending the note. Then no note is ever sent, and the post is on no list at all.

The cost is a short wait. The tags are on the post at once, but the lists follow a second or two later. When a worker or a relay dies, another takes over after {{worker_silence}} of silence. Posting still works, but the posts it had in hand are listed late by about that long.

The lists will now be complete. But Tomas still doesn't know he was tagged.

## Step 6: Tell Tomas once {#tell-tomas}

Tomas should hear that Priya tagged him. But a worker that stops halfway does its note again. A row written twice is harmless. A phone that buzzes twice is not.

> Think first: The worker that tells Tomas may handle the same note twice. How does he hear only once?

The change is already on the log. So we add a second worker that reads the same notes: the notifier. Posting doesn't change at all, and a slow push service delays nobody's post. A push service is the phone maker's system that makes a phone buzz.

Before the notifier sends anything, it saves a notification. Its key is the post and the person together, and no two rows may have the same key. The row also says whether the push went out. A key like this, which makes a repeat harmless, is an **idempotency key**.

{{figure: told-once}}

In {{fig:told-once}}, the first worker saves the row, sends the push and marks it as sent. Then it crashes, before moving its place in the log. The next worker reads the same note and finds the row, marked as sent. So it moves on, and nothing buzzes.

Could the notifier move on in the log first, and send after? Then a crash in between would mean Tomas never hears at all. We'd rather risk a second buzz than silence.

And a small risk remains. If the worker crashes after sending the push and before marking the row, the push goes again. It carries the same key, so his phone shows one banner, though it may buzz again. In the app, his list of notifications only ever shows one.

Priya's post is saved, listed and announced. Two minutes later, she changes it.

## Step 7: Change the lists when the post changes {#edit}

At 20:42, Priya sees it's a canal, and changes #river to #canal. Her post now says #canal. But #river's list still has it, and #canal's doesn't.

> Think first: Priya's edit arrives with the new text. How do we know which lists to change?

Compare the old tags with the new ones. Only the edit sees both, so that's the moment to do it. In one transaction, the post server reads the saved tags, and works out which left and which came. It saves the post as version 2, with a note beside it.

{{figure: before-and-after}}

{{fig:before-and-after}} shows the note: take off #river, add #canal. #lanternfest and Tomas are on both sides, so nothing happens to them. The relay and the index worker then follow this note like any other.

What if the edit took Tomas off? The notifier marks his row off, but keeps it, with whether his push went out. So if Priya puts him back, he's on the post again, and his phone doesn't buzz a second time.

Could we send only the new tags, and let the worker add them? Then nothing says that #river has to go.

The cost is that an edit reads before it writes. If Priya edits on two devices at once, the database lets only one of them change the post's row at a time. So there's a version 2, and then a version 3.

A push already on someone's phone can't be taken back.

The notes reach the worker in order. That sounds like enough, and it isn't.

## Step 8: Stop an old change undoing a new one {#late-change}

Here's the problem from the start. A worker reads version 1, "add #river", and hangs. After {{worker_silence}} of silence, another worker takes over. It adds #river, then takes it off for the edit.

Then the first worker wakes up, and finishes what it was doing: it adds #river back.

> Think first: The old "add #river" lands after the newer "remove #river". How can the list tell which one to believe?

Put the answer in the changes themselves. Each one carries its post's version. Each row remembers the version that last changed it, and refuses anything older.

| Option | Verdict |
|---|---|
| Send one post's changes to one worker, in order | Breaks: the log already does this, and a worker that was replaced can still wake up and write |
| Believe the change that was written last | Breaks: the late write has the newest time, and it's the wrong one |
| Compare the post's version, row by row | Our pick |

That means a removal can't just delete the row. There would be nothing left to compare with, and the late "add" would go in. Instead it leaves a marker, a **tombstone**: "post 900, off, version 2".

{{figure: race@versions}}

The row says "off, version 2". The late change says "on, version 1". One is older than two, so it's refused. If Priya puts #river back herself, that's version 3, and it goes in.

```sql
-- the late "add #river", from version 1
INSERT INTO tag_rows (tag, post_id, state, version)
VALUES ('#river', 900, 'on', 1)
ON CONFLICT (tag, post_id) DO UPDATE
  SET state = EXCLUDED.state, version = EXCLUDED.version
  WHERE EXCLUDED.version > tag_rows.version;   -- 1 > 2 is false: nothing changes
```

The check and the write are one step, on the row's own machine. So two workers can't both pass the check. Tomas's notification row carries a version too, so a late change can't undo a newer one there either.

The cost is space, and a little reading. A page has to skip past the rows that are off. A cleaner removes each tombstone after {{marker_days}}. The log keeps a note for only {{log_days}}, so by then no old note can come back.

So each list ends up saying what the post says. But "ends up" can be too late for a delete.

## Step 9: Hide a deleted post at once {#delete}

At 21:10, Priya deletes her post. The index workers are restarting, and they're a few minutes behind. So three lists still have it, and we promised it would be gone in {{listed_within}}.

> Think first: Priya deletes her post while the workers are behind. How is it off the #lanternfest page in seconds?

Let the post have the last word. The page server loads the twenty posts anyway, to show them. So as it loads each one, it checks that the post is still there, is public, and still has this tag. If not, it's left out.

{{figure: last-word}}

The delete itself is one small write: version 3 of the post, on the post's own machine. In {{fig:last-word}}, the list still gives 900, but the post says "deleted", so Mei never sees it.

The rows are marked off later, from a note like any other. So is Tomas's notification. Until then, his list makes the same check.

| Option | Verdict |
|---|---|
| Wait for the worker to mark the rows off | Breaks: when the workers are behind, a deleted post is shown for minutes |
| Mark the rows off before answering Priya | Works at a cost: the delete waits for every tag's machine, and one that's down leaves her post up |
| Check each post as the page loads it | Our pick |

The post is the **source of truth**: when two places disagree, it decides. A list only says where to look.

We still need the outbox and the versions. The check covers one kind of mistake only: a row that should be gone.

Say Priya had put #river back, and then the old "take #river off" landed late. With no versions, the row would go off. The page would never learn there's a post to load, so no check could bring it back.

The cost is that a page can come up a few posts short. So the page server reads a few more rows, until it has twenty.

Everything is right now. At 22:00, the fireworks start.

## Step 10: Serve a page everyone opens {#busy-page}

Half the city opens #lanternfest: {{hot_opens}}. Its whole list is on one machine, which answers about {{db_reads}}. And every open loads the same twenty posts, so each of those posts is asked for just as often.

> Think first: {{hot_opens}} of the same page, and one machine holds its list. What do we do?

Everyone who opens #lanternfest in the same second can be shown the same page. So each page server keeps the first page it built, with its posts already checked, for {{page_kept}}. How long a kept answer may be used is its **time to live**.

{{figure: one-second}}

However many people come, each page server asks the list once a second, as {{fig:one-second}} shows. We run {{page_servers}}, so the list sees {{hot_refreshes}}. Twice the crowd would change nothing.

When a page runs out, many requests find it gone at once. So one of them builds the new page, and the others wait for it.

| Option | Verdict |
|---|---|
| More copies of the list's machine | Works at a cost: one machine answers a fifth of the crowd, so we'd need more than five copies, ready before it comes. The twenty posts need the same |
| Keep the page in one shared **cache**, a fast store in memory | Works at a cost: one page lives on one cache machine, which answers about {{cache_reads}}. That's the whole crowd, with no room to spare. If it stops, the crowd lands on the list |
| Keep the page on every page server for a second | Our pick: the crowd is already spread over them |

Why not keep the page for a minute? A deleted post would stay up for that minute, and we promised {{listed_within}}.

The cost is that second. A new post shows up to a second later, and a deleted one stays up to a second longer. Both still fit.

Older pages aren't kept, since few people scroll to the same place.

But the crowd isn't only looking. It's posting too.

## Step 11: Take in a flood of posts on one tag {#busy-list}

At the fireworks, {{hot_posts}} carry #lanternfest. Each is a row in one list, on one machine. That machine takes about {{db_writes}}, and it already has its usual {{usual_rate}} from other tags.

> Think first: #lanternfest gets {{hot_posts}}, all for one list on one machine. How do we take them in?

One key that sends its machine more than it can take is a **hot key**. Step 10 doesn't help, because keeping a page saves reads, and these are writes. The list itself has to be on more than one machine.

| Option | Verdict |
|---|---|
| Start a new list every hour | Breaks: at 22:05, every new post still goes to the same list, the newest one |
| Write many rows at once | Works at a cost: worth doing, but each row still has its version checked, and one machine is still the limit |
| List only some of the posts | Breaks: every post with the tag must be found |
| Cut the busy list into parts, by post id | Our pick |

{{figure: where-rows-go}}

So we cut #lanternfest's list into {{list_parts}}, on different machines. A hash, a number worked out from the post's id, picks its part. So new posts spread evenly, and an edit or a delete finds the row where it was put.

Why eight? Each part brings its machine {{part_rate}} more, on top of its usual {{usual_rate}}. {{fig:how-many-parts}} compares the choices.

With two parts, each machine gets {{two_parts}}, which is too many. With four it gets {{four_parts}}, which fits with little room. Many more than eight would make each page wait for more machines, and gain little.

{{figure: how-many-parts}}

Now a page has to put the parts back together. It asks every part for its newest twenty, puts them in order, and keeps the newest twenty of all. {{fig:merge-parts}} does it with three parts and a page of two.

{{figure: merge-parts}}

The page is 2099 and 2098. Nothing can be missed: a post in the newest two of all is also in the newest two of its own part. And these extra questions are cheap for the first page, since each page server asks only once a second.

Only busy tags are cut. A row in a small table, the tag settings, says which ones, and every other tag keeps its single list.

A page of a busy tag now waits for the slowest of its parts. Scrolling further back asks all of them, each time.

There's a bigger cost: it takes about {{cut_after}} to notice the flood and cut the list. Until then, one machine gets more rows than it can take, and its other tags would wait too. And a worker that waits for it holds up every note behind.

So no list may take more than {{tag_limit}}. That's less than its machine has to spare, so the other tags on it are written on time. Rows above the limit are refused.

{{figure: slow-list}}

The worker doesn't wait either. It puts a refused row on a **side queue**, a second line for work that can come later, and moves on. Another pass writes those rows when the list has room. A row that lands late is safe, because its version is checked like any other.

What does Mei see meanwhile? Until the cut, most of the newest #lanternfest posts are missing from her page. After it, new posts are listed at once again. The ones that waited fill in further down, over about {{gap_fills}}.

Every other tag is up to date, and everyone can still post. For a festival we know about, we cut the list the day before, and none of this happens.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Four flows run through it. The first is Priya's post.

{{figure: flow-publish}}

Priya waits only for the first arrow. At the same time, the notifier reads that note too.

{{figure: flow-tell}}

Next, Mei opens the page.

{{figure: flow-open}}

Mei's page server keeps its copy of the tag settings in memory, and reads it again every few seconds.

{{figure: flow-edit}}

A delete takes the same path as this edit. It's version 3, with a note that takes every tag off. And here's what each store holds.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: what the lists are split by, how a list stays right, and the busy tag. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what a page shows, how soon, and how fast a removal must work |
| 8 | Steps 1 to 3: tags on the post, a row per tag, newest first |
| 12 | Steps 4 to 6: split by tag, the note beside the post, telling Tomas once |
| 10 | Steps 7 to 9: the edit, versions on rows, the check at load |
| 10 | Steps 10 and 11: a page kept for a second, a list cut into parts |

Don't open with arithmetic. Three sums decide things: all the rows, one tag's opens, and one tag's posts.

Expect a push on one of these. Each is answered under Go deeper.

- You cut a list while people are posting. Where do old posts live?
- How long can a deleted post really stay up?
- Ten of the twenty posts are hidden. What does the page show?
- Tomas takes his own tag off. What happens when Priya edits again?
- A machine that holds tag lists dies. What's lost, and what do people see?
- How would you know that a row is missing?

What each level should show:

{{levels}}

## Recap {#recap}

1. The tags are saved with the post, in one write.
2. A second table goes from a tag to its posts, newest first.
3. It's split by tag, so a page asks one machine.
4. A note beside the post makes sure every list hears about it.
5. A second worker reads the same note, and tells Tomas once.
6. Each row keeps a version, so an old change can't undo a new one.
7. The post has the last word, so a delete works at once.
8. A busy page is kept for a second, and a busy list is cut into parts.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

Read these once the core makes sense.

### Cutting a list while people post to it {#cut-a-list}

Who notices that a tag is busy? The list's own machine does, since all the tag's rows come to it. When a list gets near its limit of {{tag_limit}}, the machine reports it. A small job then cuts the list, with no person involved.

At 22:01 it writes a row in the tag settings: "#lanternfest, in parts, from 22:02". Workers and page servers read the settings every few seconds, so a minute ahead is enough.

In case one doesn't, the machine with the one list is told first. It refuses any row from after 22:02, and tells readers that the list was cut. Whoever is refused reads the settings again.

{{figure: new-layout}}

What decides is the time inside the post's id, not the time a row is written. In {{fig:new-layout}}, a post from 20:50 is always in the one list, and a post from 22:05 is always in a part.

So an edit at midnight to the older post still goes to the one list. No row is ever looked for in two places, and none has to move.

From 22:02, new posts go straight to the parts, so the top of Mei's page is up to date again.

By then about {{waiting_rows}} are on the side queue. They're from before 22:02, so they belong in the one list. It takes no new posts now, so it can write them at its limit, and it's done in about {{gap_fills}}. The queue keeps a row for at most {{log_days}}, like the log.

When Mei scrolls back past 22:02, the page server reads on in the one list. Going back to a single list is another row in the settings, with another moment ahead.

### How long does a change take to show? {#how-long-shown}

Start with a delete. Add up the delays until the last page that shows the post. Take a slow case for each: only one in a hundred is worse.

Say a page server loaded the post just before the delete. It finishes building the page within {{build_slow}}, keeps it for {{page_kept}}, and sends it within {{trip_slow}}. That's {{shown_direct}} in all.

{{figure: delete-path}}

If the posts' machines get too busy, we'd put a cache in front of them. Then a delete also writes "deleted, version 3" to the cache. A page server may have read version 2 just before, and save it just after. So the cache compares versions too, and refuses the older one.

What if the cache never hears about the delete? Each copy is thrown away after {{post_copy}}. {{fig:delete-path}} adds that in: {{shown_copy}} at most, still inside the {{listed_within}} we promised.

So the check never reads anything more than {{post_copy}} old. If a post can't be checked because its machine is down, the page leaves it out. A short page is better than a deleted post.

A new post has further to go. Its note reaches the log within {{note_slow}}, and its rows are written within {{row_slow}} more. A page built just before that lasts the same {{shown_direct}} as above. So every page has the post within {{listed_slow}}, on a day when nothing is down.

We can't change a page that's already open on a screen. The app checks again when someone taps the post.

### A page that comes up short {#short-page}

The page server asks for twenty rows, and some lead nowhere. Some are tombstones, and some posts are hidden. So it reads a few more than twenty at first, and reads on when that's not enough.

That needs a limit, or a spammer's thousand deleted posts would make the page slow. So it stops after a few hundred rows. The cursor is the last row it read, not the last post it showed, so the next request starts beyond the gap.

Mei has also blocked a few people, yet the kept page is the same for everyone. So the page server builds it with a few posts to spare, and takes those people out as it answers her.

A whole account can also turn private, or be deleted. That's thousands of posts. The page server loads each author's name anyway, so it checks the account too, and all of them are hidden at once.

A job then goes through the posts slowly. It saves each one as a new version, with a note that takes its tags off. Without one, the rows would refuse the change. If the account turns public again, the job puts the tags back in the same way.

### Tomas takes his own tag off {#tomas-untags}

Suppose Priya hasn't deleted her post, and Tomas taps "remove my tag". It's her post, but the change is made in the same way: a new version, with a note that takes him off.

{{figure: tomas-untags}}

Her text still says "@tomas". So her next edit would find his name, and tag him again. That's why version 3 in {{fig:tomas-untags}} also keeps "Tomas said no" with the post. Each edit reads that answer, and leaves him out.

People he has blocked can't tag him at all. The post server checks when it looks up his name, and if the answer is no, the name stays as plain text. If Priya's account is private, he's told only if he may see the post. And one account can tag only so many people in an hour, so nobody can buzz strangers all day.

### Finding a row that went missing {#missing-rows}

The check at load hides extra rows, so nobody sees those. A missing row is quieter.

So every night, a job takes the posts that changed that day, and looks for each one's rows. If a row is missing, or off by mistake, it writes it again. Run over all the posts, the same job can rebuild a whole list.

It writes with the post's version, like a worker. So if Priya edits while the job runs, her newer change wins. But its write also goes in when the versions are equal. Otherwise a row that's wrong at the post's own version could never be put right.

Going from posts to lists can't find a row whose post no longer has the tag. So a second, slower pass reads the lists, loads each row's post, and marks such rows off.

During the day, watch the age of the oldest note that isn't done. On a normal day it's a second or two. When it grows, the workers are behind, and new posts are missing from tag pages.

### When a machine dies {#lost-machine}

Say the machine with #river's list stops. Its rows are on two more machines, {{copies}} in all. One of the three is the main one, and takes the writes. It answers "saved" only when one of the others has the row too.

{{figure: machine-dies}}

Why wait for that? If rows were copied later, the last few would die with the main machine. The worker has already moved on in the log, so nobody would write them again. #river would miss those posts until the nightly job.

After {{takeover}} of silence, one of the two that are left takes over: the one with the newer rows. So it has every row that was ever answered "saved". If the old one wakes up, the others refuse its rows, so it can't save anything alone. A machine that can't reach the others also stops answering before then, so an old copy of a post is never shown as the newest.

Until then:

- **Mei can still open #river.** The page server asks another copy. That one may lack the last few posts. It can't bring back a deleted one, because each post is still checked.
- **New rows wait on the side queue.** So new posts with that machine's tags are listed about half a minute late.
- **Posts are kept in the same way,** but the check can't trust a copy that may be behind. So that machine's posts are left out of every page. If Priya posts or deletes there, she isn't told it's done. Her phone tries again with the same key, so it happens once.
- **Notifications too.** No saved row is lost, so nobody is told twice because of it. Some buzzes come late.

### How many machines {#sizing}

**Lists.** {{flat_machines}} would take the {{tag_rows_peak}}, each running flat out. We run twice that, so there's room for a busy tag's parts, and for catching up after a stop. Each has two more behind it with the same rows, so that's {{list_all}} in all.

**Storage.** A year of tag rows takes {{list_year}}, with {{copies}} of each row. Old rows can move to slower, cheaper disks.

**Posts.** Each post is two rows, the post and its note. At the busiest moment that takes {{post_machines}}, again half full, and two more behind each.

**Workers.** We run {{index_workers}}, twice what the busiest moment needs. Say they all stop for five minutes. With twice the room, in both the workers and the lists, they catch up in about five more.

**Adding machines.** The tags are first shared out over many small groups, far more groups than machines. A new machine takes over whole groups, one at a time. A group is copied while its old machine still serves it. Then the old one starts to refuse it, passes on the last few changes, and the new one takes over.

### Other questions you may hear {#other-ways}

**A search engine**, if the app already runs one, is a fine first version. It keeps an inverted index too, and can find words as well as tags. But most split their rows by post, so each page asks every machine.

**A person tagged by thousands,** such as a singer at the festival, doesn't want thousands of buzzes. The first tag buzzes as usual. For the next few minutes, new ones only add their rows. Then one push says "Priya and many others tagged you".

**The number of posts** at the top of a tag's page needn't be exact. Let a worker count the rows as they change, and save the total every few seconds.

**Posts with two tags at once**, such as #lanternfest and #river: read the shorter list, and check each post's own tags for the other one.
