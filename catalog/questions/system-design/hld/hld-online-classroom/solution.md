## The question {#question}

A school wants an online classroom. Teachers post lessons and assignments. Students hand in work, see their grades, and join live lessons, a few thousand at once.

Design the main flow, from joining a class to handing in homework. Show how a live lesson reaches every student without lag, and how grades and files stay safe all year. And show how the system copes when every class starts at once.

{{figure: question}}

We'll follow one class all the way through. Mira teaches Year 10 Biology at a large online school. On Monday at nine she gives a live lesson on cells to the whole year, {{big_class}}.

Theo is one of them, on his phone, on a train. During the lesson Ana raises her hand, and Mira draws on the whiteboard. Mira also posts an assignment, Label a cell, due on Friday at five.

Here's one problem to keep in mind. On Monday at nine, {{peak_live}} press Join in the same two minutes, and a new server takes minutes to start. How do we have enough servers ready? Step 9 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How big is the school? | {{students}}. Most classes have about thirty. A lecture for a whole year can have {{big_class}}. |
| How much lag is fine in a live class? | Under half a second, so a student can ask a question and get an answer while it still matters. |
| Do classes start at different times? | No. The timetable starts most of them on the hour. Nine is the busiest, with {{peak_live}} live. |
| What must never be lost? | Submitted work and grades, all year and after it. A chat message missed for a few seconds should catch up, but that isn't a loss. |
| Do students turn their cameras on? | In a big lecture, only the teacher's video goes out. A student speaks when the teacher lets them. |
| Can students watch a lesson again? | Yes. Every live lesson is recorded. |

So we're building two halves. Coursework is posts, files, hand-ins and grades: slow, and never lost. Live lessons are video, a whiteboard, chat and raised hands: fast, and a dropped frame is fine.

We're not building exams with checks against cheating, every camera on in a class of thousands, parents' accounts, the timetable itself, or payments.

## The numbers that matter {#numbers}

A few numbers decide this design. Each one is worked out in the step where it decides something.

| Number | Where it comes from | What it decides |
|---|---|---|
| {{year_file_bytes}} | a year of homework photos, a few a week from each student | Files live outside the database, which keeps only where each one is |
| {{big_class}} | the biggest lecture | One lecture needs more than one media server |
| {{media_servers_peak}} | everyone live at nine, against what one media server serves | How many media servers run at nine |
| {{join_rate}} | the nine o'clock joins, in about two minutes | Servers must run before nine, not start when the rush comes |
| {{recording_year_bytes}} | a school year of recorded lessons | Old recordings move to cheaper storage |

## Step 1: Post lessons and assignments to a class {#class-page}

Mira posts the lesson on cells and the assignment Label a cell. Theo opens the class page and sees both. Start with the least that does that.

> Think first: What's the least we need for Mira to post an assignment and Theo to see it?

One app server and one relational database are enough. The app server is a program that takes requests from the apps and answers them. The database keeps tables of rows, and answers queries in SQL, the language for asking it. We need three tables: classes, members and posts.

{{figure: class-tables@tables}}

Posting writes one row. The class page is one query: the posts of this class, newest first, for a student who is a member.

```sql
-- Mira posts the assignment
INSERT INTO posts (class, kind, title, due, posted)
VALUES (:biology, 'assignment', 'Label a cell', :friday_five_pm, now());

-- Theo opens the class page
SELECT p.kind, p.title, p.due, p.posted
FROM posts p
JOIN members m ON m.class = p.class AND m.student = :theo
WHERE p.class = :biology
ORDER BY p.posted DESC
LIMIT 20;
```

The posts table holds every class's posts, and it grows all year. Reading all of it for each page load gets slower every week. So we add an **index**: a sorted copy of some columns, so a query finds its rows without reading the whole table. This one is on class, then time posted.

{{figure: class-tables@by-class}}

With it, the query jumps straight to Biology's newest posts and reads twenty rows, whether the table holds a thousand posts or a million.

The price is small: a post is a few hundred bytes, and each one also writes the index. But one server and one database are each one machine to lose. Later steps deal with both.

The lesson has slides and a video, though. Theo's homework is a photo. Where do the files go?

## Step 2: Keep lesson files and homework {#files}

Theo hands in a photo of his drawing, a few megabytes. Every student hands in a few a week.

> Think first: Theo's photo is a few megabytes, and the year holds millions of them. Where does it live?

Add it up. {{students}}, each handing in a few photos a week, all school year, is {{year_file_bytes}}. {{fig:year-of-files}} sets that beside what one database holds comfortably.

{{figure: year-of-files}}

| Option | Verdict |
|---|---|
| Store the files in the database | Works at a cost: it grows by {{year_file_bytes}} a year, and every backup copies all of it |
| Save them on the app server's disk | Breaks: a second app server can't see them, and a dead disk loses the year |
| Object storage, with a row that points to the file | Our pick |

Put files in **object storage**: a store that keeps whole files by name, and copies each one across several machines. It's cheap by the gigabyte. The database keeps only each file's name and size.

Theo's photo never passes through the app server, which would otherwise carry every megabyte twice, in and out. Three things happen in order, as {{fig:homework-photo}} shows.

1. Theo's app asks the app server for an upload link.
2. The app server picks a new name, and signs a link that lets the app create that one file, for a few minutes.
3. The app sends the photo straight to storage, under that name.

{{figure: homework-photo}}

Storage checks our server's signature on the link before it lets the photo in. It must also refuse any name already in use. Otherwise the link could overwrite the file until it expires, and Theo could swap his photo after the deadline. Students read files the same way, with a signed link to read.

One upload now means two writes: the file, and its row. If the row is never written, the file is an orphan, with no row pointing to it. A nightly job sweeps those up, skipping files under a day old, whose row may still be on its way.

Theo's file is stored. But is his homework handed in, and was it on time?

## Step 3: Hand in homework once, on time {#submit}

Theo presses Submit at 16:59:58, two seconds before the deadline. The request arrives at 16:59:59. Then his signal drops, and the reply is lost. His app can't tell whether it worked, so it tries again at 17:00:03.

{{figure: submit-retry@pressed}}

> Think first: Theo's app sends Submit again because the reply never came. How does the server tell a retry from a new hand-in?

On its own, it can't. It writes a second submission at 17:00:03, marked late. Mira sees Theo's work as late, though his first try was on time.

{{figure: submit-retry@no-key}}

Ignoring a second Submit would block a better version before the deadline. Refusing everything after 17:00 refuses this very retry. And a time sent by the app can't be trusted: a phone's clock can be wrong, or set back on purpose.

So each press of Submit carries an **idempotency key**: an id the app makes for that one press, and sends again with every retry of it. The key is unique in the submissions table.

First, the app server checks that the photo is in storage. Then one SQL statement inserts the submission, stamped by the database's own clock, and marked late if that's after the due time. If the key is already there, the `ON CONFLICT` line makes the insert do nothing. Either way, the server then reads the row by its key and returns it.

```sql
INSERT INTO submissions (key, student, assignment, file, handed_in, late)
SELECT :key, :theo, a.id, :file, now(), now() > a.due
FROM posts a
WHERE a.id = :label_a_cell AND a.kind = 'assignment'
ON CONFLICT (key) DO NOTHING;

SELECT handed_in, late FROM submissions WHERE key = :key;
```

{{figure: submit-retry@with-key}}

The retry at 17:00:03 finds the row written at 16:59:59, and gets it back: on time. Theo's phone could say 16:58, and the database's clock still decides.

A new press, with a new key, is a new version, and Mira grades the latest. One worst case remains. If the first request never arrived at all, the retry is the first the server sees, and it's late. Nothing on the server could know otherwise.

Each row pays a few bytes for its key. A Friday deadline brings about {{deadline_rate}} on average, well within one database.

But that database is one machine. If its disk dies tonight, Theo's work and Mira's grades go with it.

## Step 4: Never lose a grade {#grades}

Mira grades Theo's work 17 out of 20 at 20:14, and sees it saved. At 20:15 the database machine fails.

> Think first: The database machine fails a minute after Mira saved a grade. What must be true for the grade to survive?

A copy must be on another machine before Mira is told "saved". A replica is such a copy: a second database, kept up to date from the main one. Here are the ways to keep one.

| Option | Verdict |
|---|---|
| A backup every night | Breaks: a failure at 20:15 loses every grade since last night |
| A replica copied in the background | Works at a cost: when it takes over, it lacks the last seconds of writes |
| One replica that must have each write before we say saved | Works at a cost: while that replica is down, every save stops |
| Two replicas, and wait for either | Our pick |

Copied in the background, the main database says "saved" first, and sends the copy a moment later. {{fig:replica-behind}} shows what that costs Mira.

{{figure: replica-behind@lost}}

The replica takes over without it. Mira saw "saved", and her 17 out of 20 is gone.

So keep two replicas, each in another data centre: another building, with its own power and network. The main database sends every write to both, and tells Mira it's saved once either one has it. A write that counts as saved only once another machine has it too is **synchronous replication**.

{{figure: two-replicas@survives}}

When the main machine fails, a watcher, a small service of its own, hands the main role to a replica. This handover is called failover. The watcher asks both replicas and picks the one with the latest write. It also cuts the old main off, so it can't come back and keep saving on its own.

The new main has every grade we said yes to. And with two replicas, one can be down for repairs while saves go on. Files get the same care: object storage keeps copies in more than one data centre, and old versions, so a deleted photo can come back.

We pay a few milliseconds a write, waiting for another data centre. Grades and hand-ins are tens of writes a second at busy times, so nobody notices. If neither replica answers, Mira's app says the grade isn't saved and tries again. Nothing shows as saved that isn't.

A replica copies mistakes too. So nightly backups stay, for the day a teacher deletes a class by accident.

Everything so far waits for a request. A live class can't. Mira speaks, and every student must hear her within half a second.

## Step 5: Teach one class live {#live-video}

Start small. Mira teaches a class of thirty from home, and her video must reach each of them within half a second.

> Think first: Mira's video must reach thirty students within half a second. Where does it go after it leaves her laptop?

The simplest way is for each student's app to connect straight to Mira's. Then Mira sends a copy to each student. One stream is {{video_rate}}, so thirty copies take {{p2p_upload}}. Her home connection uploads {{home_upload}}.

{{figure: mira-upload@direct}}

| Option | Verdict |
|---|---|
| Each student's app connects straight to Mira's | Breaks: Mira uploads {{p2p_upload}} for thirty |
| Cut the video into short files, and serve them from servers near each student | Breaks: each student sees Mira {{segment_lag}} late |
| A media server that forwards Mira's one stream | Our pick |

Short files suit a sports final watched by millions. But each must be finished before it's sent, so a question gets its answer after Mira has moved on.

So Mira's app sends one copy of her video to a media server, an **SFU**: a server that forwards each stream it gets to many people, without decoding it. Decoding means turning compressed video back into pictures, and this server never does. It sends a copy on to every student, so Mira's upload stays at one stream, whatever the class size.

{{figure: mira-upload@server}}

Video travels over a protocol made for calls, such as WebRTC. A protocol is the rules two machines follow to talk. A packet is a small piece of the video. A lost one is sent again only if it can still arrive in time; otherwise it's skipped, because a frozen moment beats a picture that keeps falling behind.

When Mira lets Ana speak, Ana's audio goes up the same way, and the server forwards it to the class. {{fig:lag-compare}} sets the three ways side by side: only the media server is within half a second and light on Mira's upload.

{{figure: lag-compare}}

The work moves to the server. It sends a full stream per student, {{video_rate}} each, and encrypts every copy: scrambles it with that student's own key, so only they can watch. The video stays compressed, but all that encrypting keeps the processor busy. That and the network card cap one server at about {{server_viewers}}.

But the lecture on cells has {{big_class}}.

## Step 6: Reach a few thousand students at once {#media-tree}

The lecture on cells has {{big_class}}, and one media server serves {{server_viewers}}.

> Think first: {{big_class}} students, and one media server serves {{server_viewers}}. How does Mira reach them all?

{{figure: big-lecture@one}}

A bigger server is the first thought. A large network card does carry {{lecture_out}}. But encrypting a copy per student still caps one machine, so the limit only moves. And one crash would end the whole lecture.

Instead, chain media servers into a tree. Mira's video reaches one server, the first, which forwards one copy to each of a few edge servers. Each edge server sends the video on to its own students, up to its limit. Sending one stream out to many receivers like this is **fan-out**.

{{figure: big-lecture@many}}

Count the streams. Mira sends one to the first server, which sends one to each edge server, and each edge server sends {{server_viewers}}. With the first server and one spare edge server, for students whose server fails, the lecture needs {{class_servers}}. Mira still sends one stream.

Every student is now two hops from Mira, a hop being one leg from one machine to the next. A class's servers sit in one data centre, so the extra hop adds milliseconds, not seconds. When Ana speaks, her audio climbs the other way. Her edge server sends it up to the first server, which sends it down to every other edge server.

When Theo joins, something must pick his edge server. Each class's servers, and the free seats on each, live in a shared store: an in-memory store every app server can reach, such as Redis. A seat is one student's place on an edge server. The app server runs one short script on the store, a small program the store runs whole, which finds a free seat and takes it.

Reading the seat counts first and taking a seat after would break under a rush: two app servers would read the same last seat, and both would take it. The store runs one script at a time, so that can't happen.

A seat is held under the student's id, and expires unless the edge server renews it every few seconds. So a student who leaves frees their seat, and one who drops and rejoins gets the same seat back.

The tree costs more servers per class, and one more hop of lag. If an edge server fails, its students' video freezes for a few seconds while their apps move to the spare. Go deeper walks through that.

Video is half of the class. Ana's raised hand, the chat and Mira's whiteboard must reach every student too.

## Step 7: Send hands, chat and the whiteboard to everyone {#class-events}

Ana raises her hand, and Mira must see it. Mira draws, and all {{big_class}} must see the stroke. These are small messages, a few hundred bytes each, and the server must push them.

So each app keeps a WebSocket, a connection that stays open so the server can send whenever it likes. It goes to a gateway, a server whose job is holding these connections, picked by the app server when the student joins. One gateway holds many thousands of connections, so the lecture is spread over many gateways.

> Think first: Mira's stroke must reach {{big_class}} students on many gateways. How does each gateway learn about it?

| Option | Verdict |
|---|---|
| Each app asks the server every second | Breaks: a stroke waits up to a second, twice the half second we have |
| Put every student of a class on one gateway | Works at a cost: classes change every hour, so students keep moving, and one crash ends the lecture |
| A channel per class, any student on any gateway | Our pick |

Our pick uses the shared store again, which also does **pub/sub**: a server publishes a message on a channel, and the store passes it to every server listening there. Each class gets a channel, and a gateway with students in the lecture listens on it.

Start with Ana's hand. Her gateway publishes it on a second channel, the teachers'. Only Mira's gateway, and her helpers', listen there. So Mira sees the hand, and the other students don't.

{{figure: raised-hand@publish}}

Now Mira's stroke. It goes up her own WebSocket to her gateway, which publishes it once on the class channel. Each listening gateway gets it once, and pushes it to its own students. Between servers, the stroke travels once per gateway, never once per student.

{{figure: raised-hand@deliver}}

Chat is where this gets expensive. Say every student chats once a minute, and each message goes to everyone. That's {{chat_screen}} on each screen, too fast to read, and {{chat_out}} pushed in all.

So in a big lecture, each student's message goes on the teachers' channel, and each student may send one every few seconds. Helpers read that stream and pass Mira the questions worth her time. The messages Mira or a helper picks go out on the class channel, for everyone.

Every message now takes one more hop, through the store. And pub/sub passes a message only to whoever is listening now. Theo's train goes into a tunnel, and he isn't listening.

## Step 8: Catch up a student who drops out {#catch-up}

Theo's train enters a tunnel. For twenty seconds, Mira draws five strokes. When his phone reconnects, his board is missing all five, and nothing tells him.

> Think first: Theo comes back after twenty seconds. How does his app know what it missed, and where does it get it?

Give each class event, such as a stroke or a picked chat message, a **sequence number**: the next number in that class's count. Then a gap shows. Say Theo's phone has seen event 40 when the tunnel starts, and Mira draws 41 to 45 while he's away.

{{figure: tunnel@gap}}

To fill the gap, the class keeps a log: its last few minutes of events, in order. It also keeps the board, the whiteboard's drawing as it is now. Both live on the shared store, next to the channel. The teachers' channel keeps a count and log of its own, so students never see gaps for hands they weren't meant to see.

The count belongs to the class, not to a gateway, since Theo may reconnect to a different gateway.

Numbering and publishing must also be one step. Say a helper's gateway takes 41 for a picked message, and Mira's takes 42 for a stroke a moment later. If each publishes on its own, 42 can go out first, and every app thinks it missed 41.

So the gateway that takes an event runs one script on the store. In one step, it takes the next number, adds the event to the log, updates the board, and publishes the event with its number. The store runs one script at a time, so events go out in order.

When Theo reconnects, his app says it has seen 40. The gateway listens on the class channel first. Then it reads the log after 40, and sends 41 to 45 in order. If 46 comes in live meanwhile, the app holds it until 45 is in, and drops any number it already has.

{{figure: tunnel@replay}}

Why listen first? Here's the other order, one moment at a time.

1. The gateway reads the log after 40, and gets 41 to 45.
2. Mira draws 46. It goes into the log, and out on the channel.
3. The gateway starts listening, just too late for 46.

Stroke 46 missed the read and went out before the listen, so Theo never gets it. Listening first closes that gap, and a stroke that arrives twice is dropped by its number.

If Theo has been gone longer than the log keeps, he gets the board instead, stamped with its last number. Then come the events after it.

{{figure: tunnel@too-long}}

One gap hides: a lost event just before a quiet stretch. So a quiet channel sends its latest number every few seconds, and the app notices then. Video needs none of this, since it starts again from the next frame.

Reloading the whole board on every reconnect also works, but phones on bad signal would reload it many times a lesson. Our way adds one step on the store per event. The log is capped at a few minutes, and dropped with the board when the class ends.

One class works now. But at 9:00 on Monday, every class starts at once.

## Step 9: Start every class at nine {#nine-oclock}

This is the problem from the start. At 9:00, {{peak_live}} press Join in about two minutes, so {{join_rate}}.

A new server takes {{boot_min}} to start, longer than the rush.

> Think first: {{peak_live}} students join in two minutes, and a server takes {{boot_min}} to start. When do we start them?

At nine we need {{media_servers_peak}}: everyone live, at {{server_viewers}} a server. Small classes share a server, so the count follows students, not classes.

| Option | Verdict |
|---|---|
| Add servers when they get busy | Breaks: new servers are ready after {{boot_min}}, and the rush is over by then |
| Keep the nine o'clock servers running all day | Works at a cost: it pays for the peak all night and all weekend |
| Start servers from the timetable before each hour | Our pick |

Adding servers as load grows, and removing them as it falls, is **autoscaling**. Done on load, it reacts too late here. {{fig:nine-rush}} shows the rush against when servers started on load are ready.

{{figure: nine-rush@on-load}}

But a school knows its load ahead of time. The timetable says which classes start at nine, and how big they are. So at 8:45 a scheduler, a program that runs jobs at set times, starts the media servers, gateways and app servers they need, plus a few spares.

{{figure: nine-rush@timetable}}

> Know first: with more than one app server, each request goes through a load balancer, a machine that hands it to one of several servers. Our app servers keep nothing between requests, so any of them can answer Theo.

The shared store must be ready too. It's split into parts called shards, each on its own machine, and a class's id decides its shard. Sized for the busiest hour, no one machine carries every class. A class's count, log, board and channel share one shard, so its script still runs in one place.

Joining also checks that Theo is a member of the class. One database could answer {{join_rate}} by index, but it also saves grades and hand-ins, and we'd rather keep the rush off it. So at 8:45 the scheduler fills a cache, a fast store that keeps answers ready, with the members of every class at nine. A miss, a member the cache lacks, reads the database.

An app whose join fails waits a random moment before trying again. If every failed app retried at once, the retries would arrive as a second rush.

Scaling on load stays on, for surprises. A class that isn't on the timetable uses the spares; if none are free, its students wait {{boot_min}} or more. Spares cost money every hour they're up. After a class ends, its servers take no new students, and stop once they're empty.

Theo lost twenty seconds of Mira talking in the tunnel. The board caught up, but the video didn't. He wants to watch the lesson again tonight.

## Step 10: Watch a live lesson later {#recordings}

That evening, Theo wants the whole lesson again, board and all. A few seconds' wait before it starts is fine.

> Think first: Theo wants the lesson tonight, with the board, and a few seconds of delay is fine. Where should it come from?

Not from the media servers. They forward live packets and keep nothing, so there's nothing to replay or skip through.

So a recorder joins each class like a student. It takes Mira's video from an edge media server, and writes it to object storage as it goes. It also listens on the class channel, and saves every event with its time and number, in storage next to the video. A missing number it fills from the log, and every few minutes it saves a copy of the board.

{{figure: evening-replay}}

When the class ends, a job cuts the video into segments, short files a few seconds long, at a few sizes for good and bad connections. A replay plays the video and the board's events together, by time. To skip to minute forty, the app loads the last board copy before it, and plays the events from there.

A recording of the video alone would lose the board and the chat Mira picked.

Theo watches through a **CDN**: servers near the viewer that keep copies of popular files. His app fetches segments with signed links that only the class's students get. The short files that were seconds too slow for the live class fit here, and the CDN takes the evening's load off our servers.

Storage is the price. A school year of recorded lessons is {{recording_year_bytes}} at full size, and the smaller sizes add more: the biggest thing we keep. After the term, recordings move to cheaper, slower storage, and take a few seconds longer to start.

That completes the design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Theo joining the nine o'clock class, on a normal Monday.

{{figure: flow-join}}

1. At 8:45 the scheduler starts the servers, and fills the cache with each class's members.
2. Theo asks an app server to join. It checks the cache, and takes him a seat on an edge server with one script.
3. It gives him that server, a gateway, and a signed token: a short pass naming him, his role and the class.
4. The gateway listens on the class channel, then sends Theo the board with its last number.
5. Mira draws. Her gateway's script numbers the stroke, logs it, updates the board and publishes it.
6. Every listening gateway pushes the stroke to its students, Theo among them.

The second is Theo's homework, from photo to grade.

{{figure: flow-submit}}

1. Theo's app gets an upload link to a new name, and sends the photo straight to storage.
2. He presses Submit, with the file's name and a new idempotency key.
3. The database stamps the time by its own clock and writes the row, or finds the one with that key.
4. A replica in another data centre has the write before Theo sees "Handed in".
5. Mira grades it, saved the same way, and Theo sees his grade on the class page.

Here's what each part keeps, and for how long.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: the live half. Cover coursework briskly, but don't skip the retry and the replicas. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: class sizes, lag, what must not be lost, and the nine o'clock start |
| 10 | Steps 1 to 4: tables, files, a hand-in once, and replicas |
| 15 | Steps 5 to 7: the media server, the tree, gateways and channels |
| 10 | Steps 8 and 9: catching up, and the rush at nine |
| 5 | Step 10, and a push from Go deeper |

Don't open with arithmetic. Give the sizes from the scope, then do each sum when it decides something. Here, that's the year of files, Mira's upload, the lecture against one server, and the rush against start time.

Expect a push on a weak signal, a server failing mid-lesson, a quiz, the Friday deadline, or who may see what. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with one server and one database, and let each need break them.

1. Posts: tables and an index on a database.
2. Files: object storage, with create-only upload links.
3. Retries: an idempotency key, and the database's clock.
4. Lost grades: two replicas, and a write waits for either.
5. Mira's upload: one stream to a media server.
6. A big lecture: a tree of media servers, and each seat taken in one script.
7. Hands, chat and the board: gateways and a channel per class.
8. A tunnel: numbered events, a log, and the board.
9. Nine o'clock: servers started from the timetable.
10. Replays: a recorder, segments and a CDN.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Theo on a weak signal {#weak-signal}

On a train, Theo's connection can't always carry a full stream. So Mira's app uploads three sizes of her video at once: large, medium and small. That's **simulcast**: the sender uploads a few sizes of the same video, and each viewer gets one. Mira's upload grows a little, since the small sizes are cheap.

{{figure: video-sizes}}

The edge server picks a size for each student, from how fast their packets arrive. Theo on the train gets the small one, and moves up when the signal comes back. The server only switches which stream it forwards, so it still decodes nothing.

When even the small size doesn't fit, Theo keeps the audio and the board. Those are small, and they carry most of the lesson.

### A server fails mid-lesson {#media-fails}

An edge media server fails. Its students' apps notice in a second or two, when packets stop. Each asks an app server for a new edge server, and gets a seat on the spare through the same script. Their video freezes for a few seconds, then comes back.

{{figure: server-fails}}

The first media server fails. Every edge server loses Mira's video at once. Mira's app reconnects to a spare, and the edge servers take the video from it. The whole lecture sees a few seconds of frozen video, then carries on.

A gateway fails. Thousands of WebSockets drop, and thousands of apps reconnect. If they all come back in the same instant, they knock over the next gateway too.

That's a **thundering herd**: many clients retrying at the same moment. So each app waits a random moment first, then catches up from the log, like Theo after the tunnel.

A part of the shared store fails. Its classes' strokes, hands and chat freeze, and new students can't take seats there. Video keeps playing, since a connected student's video never touches the store.

A replica of that part takes over. It was copied in the background, so the last few events can be lost, and its count may be behind what apps have seen. So it starts a new run of numbers, marked as new. Apps see the mark, drop their board and load the replica's, and Mira's app sends her last strokes again.

Mira's own connection drops. Her video freezes for everyone, and the apps show that she's reconnecting. Her app holds any strokes she draws meanwhile, and sends them when it's back.

The recorder fails. It saved as it went, so nothing it wrote is lost. A new recorder joins and takes the missed events from the log. Only the seconds of video in between are gone.

### A quiz for the whole lecture {#quiz}

Mira asks the lecture a question, open for {{quiz_window_s}}. Every answer is a mark that must not be lost, so answers skip the channel. They go through the app servers into the database, where question and student are unique together. A second press or a retry changes nothing.

If all {{big_class}} answer, that's {{quiz_rate}}, which one database takes easily. Only a new row adds one to a live count on the shared store, which Mira's screen shows. The quiz closes by the database's clock, not each phone's. The database stays the record; the count is only for show.

### Everyone hands in at five on Friday {#deadline-rush}

Say {{deadline_hand_ins}} are due at 17:00 on Friday, and most arrive in the last {{deadline_window_min}}. That's about {{deadline_rate}} on average, more in the final seconds.

Each hand-in is one small insert, because the photos went straight to object storage. The database sees only rows.

A teacher may give a grace period. It's a column on the assignment: how long after the due time a hand-in still counts as on time. The insert compares against the due time plus that.

### Who may see what {#who-sees-what}

The members table says each person's role in a class: teacher, helper or student. Every query checks it. A student's grades query also filters by the student who is signed in, so Theo sees only his own.

Signed links expire in minutes, and each names one file. The token for a gateway and an edge server names the student, their role and one class. Each refuses what that role can't send, so a student can't draw or speak until Mira lets them. Recordings show who spoke, so only the class's members get their links.

Children's data is kept in the school's own region. It's deleted when the time the school sets runs out.

### Many schools, many countries {#many-schools}

Each school's data lives in its own region: its database, object storage, shared store and media servers. That keeps it close to its students, and under its own country's rules.

The scheduler reads each school's timetable in its own zone, and starts each region's servers before its own nine. Each region is sized for its own nine o'clock, since its data and servers are its own.
