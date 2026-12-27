## The question {#question}

Ama makes a cooking podcast called Slow Kitchen. On Monday at 8:00 she posts a new episode, called Stew. Kwame follows her show in an app on his phone. By the time he's on the bus, Stew should be there to play.

We build the part in the middle, which gets Ama's recording to Kwame. We don't build his app. There are dozens of podcast apps, written by other people, and any of them may ask us for Slow Kitchen.

{{figure: question}}

We'll follow Stew out to Kwame's phone, and then follow the trail back. That evening Ama wants to know how many people downloaded it.

All we have is a record of what was asked for. Kwame's phone asked for Stew's audio five times. Esi, another listener, has a bad signal, and her phone asked three times.

How many downloads is that? Steps 10 and 11 answer it.

## What we're building {#scope}

Ask before you design.

| You ask | They say |
|---|---|
| Do we write the listening app too? | No. People listen in dozens of apps made by others. We host the show, and those apps read it. |
| How do those apps learn about a new episode? | They ask us again and again. Take it that each phone asks about once an hour. |
| How soon must a new episode appear? | On our side, within {{feed_promise}} of publishing. After that it's up to when each app next asks. |
| What counts as a download? | One listener who was sent at least a minute of audio, once a day for each episode. |
| How current must the dashboard be? | Within {{stats_promise}} is fine. It must never slow the listeners. |

So we're building three things. A creator uploads and publishes an episode. Any podcast app can find it and play it, on any connection. And the creator sees how many downloads it has had.

We're not building a listening app, search, recommendations, live audio, or a way to sell ads.

## The numbers that matter {#numbers}

Three sums decide this design. A feed is the list of episodes that an app asks us for. Each time it asks is a poll.

| The sum | What it decides |
|---|---|
| Our biggest show has {{hit_followers}} following it. If they all download an episode in the hour after it's posted, that's {{launch_rate}}. | Copies near the listeners beat buying {{launch_lines}} for an hour a week |
| A phone asks every hour, and a show posts once a week. So one in {{news_one_in}} finds something new. | Saying "nothing new" must cost almost nothing |
| An average show's feed gets about {{city_polls}} from any one city. | A copy that lives there for a minute would hardly ever be used |

{{all-numbers}}

## Step 1: Publish an episode as two files {#two-files}

Ama has a recording, and Kwame has an app we didn't write. Something they both understand has to carry Stew across.

> Think first: Kwame's app was written by someone else. What do we have to put on the internet so that it finds and plays Stew?

We can't send Stew to Kwame. He follows the show in somebody else's app, so we don't know he exists. But every podcast app reads the same thing: an **RSS feed**. It's a text file at a fixed address that lists a show's episodes, newest first.

{{figure: feed-and-audio}}

Each entry has a title, a date, and the address of an audio file. To follow a show, an app keeps its feed's address and asks for it again and again. That's called **polling**. When the app sees an entry it hasn't seen before, it asks for the audio.

So we need two files. The simplest design is one server.

1. Ama uploads her recording. The server puts it in **object storage**, a store that keeps whole files, each under a name.
2. The server saves a row for Stew in a database: the show, the title, the date and the audio's address.
3. When an app asks for the feed, the server reads the show's rows and writes out the list.
4. When an app asks for the audio, the server reads the file from the store and sends it.

The order of the first two matters. The audio is stored before the row, so the feed never lists a file that isn't there.

The cost is that we can't tell an app anything. We can only have the right answer ready when it asks.

This works for a small show. But Stew is stored exactly as Ama recorded it, and Kwame is on a bus.

## Step 2: Make one audio file every app can play {#one-copy}

Ama's recording is {{wav_bytes}}. On a weak link of {{weak_link}} it takes {{wav_wait}} to arrive, and Stew only lasts {{episode_len}}. The sound would keep stopping.

> Think first: Ama uploads a studio recording. Should Kwame's phone on the bus download that file?

No. Keep her file, but never send it. A worker is a program that does jobs in the background. One of ours, the **encoder**, makes a smaller copy for listeners.

The copy is an MP3 at {{mp3_rate}}. That's its **bitrate**: how many bits each second of sound takes. It's plenty for speech. Stew shrinks to {{mp3_bytes}}, and arrives in {{mp3_wait}}.

{{figure: arrive-or-play}}

Why just one copy, in such an old format?

| Option | Verdict |
|---|---|
| Send the recording as it is | Breaks: on a weak link it arrives more slowly than it plays |
| Cut it into short pieces at several sizes, as video apps do | Works at a cost: it suits a changing signal best, but many podcast apps can't play it, so we'd still need the MP3 |
| One MP3 at a modest bitrate | Our pick |

An entry in the feed carries one audio address that every app is sure to read, and every app plays MP3. So we pick the one file that suits the weakest link and the oldest app.

We hold the bitrate steady for the whole file, and send the show's cover picture separately. So every minute of sound is the same number of bytes. That lets us tell, later on, how many minutes of sound a phone was sent.

Music loses a little quality. And Ama waits a few minutes for the encoder, because the feed may list Stew only once its MP3 is stored.

Now Stew takes {{mp3_wait}} to arrive on the bus. The bus reaches a tunnel before then.

## Step 3: Carry on after the tunnel {#carry-on}

Kwame's phone has 14 MB of Stew when the signal goes. When it comes back, starting again would send those 14 MB twice. On a route with many tunnels, the download might never finish.

> Think first: The signal drops with 14 MB of Stew on the phone. What should the phone ask for when it comes back?

It should ask for the rest. A **range request** asks for part of a file and says which bytes it wants: "Stew, from 14 MB to the end". The phone joins them to what it has.

{{figure: byte-strip@carry-on}}

The phone keeps track, not the server. The server knows what it sent, but not what got through before the tunnel. The same request lets Kwame skip to minute 30 without fetching the minutes before it.

There's a catch. Say Ama replaces Stew's audio while Kwame is in the tunnel. His phone would join the first part of the old file to the last part of the new one, and get noise.

So we make a rule: **an audio address always means the same bytes**. If Ama fixes the audio, the new file gets a new address. The old file stays where it is, for anyone halfway through it.

This has a price that shows up later, when we count. One download is now several requests.

That works for one phone. But a million phones follow Slow Kitchen, and they'll want Stew in the same hour.

## Step 4: Send one episode to a million phones {#near-listeners}

Within an hour of 8:00, {{hit_followers}} find Stew and start downloading it by themselves. Together that's {{launch_rate}}. One server's network line carries {{server_line}}.

> Think first: A million phones want the same file in the same hour. Where should those bytes come from?

{{figure: launch-load}}

We could buy servers. It takes {{launch_lines}} running flat out, and more like {{launch_lines_peak}} at the top of the hour, when phones wake together. We'd pay for them all week to use them for an hour.

And they'd still sit in one place, so a phone in Accra would fetch Stew from another continent.

All of those phones want the same bytes. So keep a copy near them. A **CDN** is a rented network of caches in {{cities}} around the world. A cache keeps copies of things people have asked for.

The audio address in the feed now points at the CDN.

- The first phone in Accra to ask makes the cache there fetch Stew from our store.
- After that, phones in Accra get Accra's copy, for as long as the cache keeps it.
- If a thousand phones ask before that copy lands, they wait for the one fetch.

A cache may keep the audio as long as it likes. An audio address always means the same bytes, so a copy can't go out of date. The caches answer range requests too.

The CDN charges for each byte it sends, and that's most of our bill. There's a second cost that's easy to miss: downloads no longer pass through our servers, so we don't see them.

The audio is now safe from the crowd. The feed that leads to it is still written by our server, on every poll.

## Step 5: Never let a broken feed go live {#checked-feed}

Next week Ama posts an episode called Rice & Peas. In a feed, a bare "&" is a mistake. A forgiving app copes. A strict one refuses the whole file, so there Slow Kitchen simply stops getting new episodes.

> Think first: An "&" in a title can make an app drop the whole show. Where do we catch that, so no listener ever meets it?

If the server writes the feed on every poll, the first one to read a mistake is a listener's app. Few listeners will tell us. They just see a quiet show. A separate feed for each app would mean dozens of files for every show, and none for a new app.

So write the feed once, when Ama publishes, and look at it before anyone else does. Publishing saves the episode's row and a build job together, both or neither, so a change can't be saved and then forgotten. A **feed builder**, another worker, takes the job. It reads the show's rows and writes a new feed to one side.

{{figure: build-and-check}}

A feed is written in XML, a text format made of tags. The builder uses a proper XML writer. It turns "&" into "&amp;", which every app reads back as "&". Then it checks the new file against the strictest rules we know:

- Can a strict XML reader get through the whole file?
- Is every date in the form a feed needs?
- Does each new or changed audio address answer, with the length and type the feed claims?

It checks only new or changed addresses, since an old one always means the same bytes. So a show with years of episodes doesn't take longer to publish.

If every check passes, the new file takes the live one's place in the object store in a single step. This is an **atomic swap**: an app reads the old feed or the new one, never half of each. If a check fails, nothing is swapped. Listeners keep the feed they had, and Ama is told what to fix.

For each poll, our server now reads one finished file from the store and sends it.

The cost is a few seconds' wait for each new episode, and a list of checks to look after. When an app refuses a feed for a new reason, that reason becomes a check.

The file passes the strictest rules we know. That doesn't mean apps will understand it when Ama changes something.

## Step 6: Fix an episode without posting it twice {#same-episode}

Ama cuts a cough out of Stew and uploads it again. By our own rule, the new audio gets a new address. Some apps now take it for a new episode. A million followers may see Stew twice, and download it twice.

> Think first: Ama uploads a cleaner version of Stew. How does Kwame's app know it's the episode he already has?

It goes by an id. Each entry in a feed carries one, called a **GUID**. An app that has seen the id before treats the entry as the same episode. An app that hasn't treats it as new.

{{figure: known-or-new}}

So the id must not come from anything Ama can change. The audio's address changes when she fixes the sound. The title changes when she corrects a typo, and two episodes may both be called "Bonus".

Instead, we make a random id when the episode is first created, save it in its row, and never touch it again.

An app that meets a known id with new details updates the entry. Most keep the audio they already have. That's the cost here: someone who has the old Stew probably keeps the cough. To make everyone fetch it again, Ama has to post it as a new episode.

The builder's list of checks grows by one. Every id in the live feed must still be in the new one, for the same episode, unless Ama deleted it. This catches our own mistakes, such as a bug that makes fresh ids for a whole show.

The feed is now right. But every phone that follows any show asks for it every hour.

## Step 7: Make "nothing new" cost almost nothing {#nothing-new}

Kwame's phone asks once an hour, and Ama publishes once a week. So one in {{news_one_in}} brings news. The rest download the same {{feed_bytes}} again.

{{figure: week-of-polls}}

Across every show, at the top of the hour, that's {{poll_traffic}}. It's more than a server's whole line of {{server_line}}, spent on saying that nothing changed. We pay for those bytes, and so do the listeners.

> Think first: Nearly every poll finds a feed that hasn't changed. How can we answer without sending it?

Let the app say what it already has. The feed goes out with an **entity tag** (ETag), a short stamp for exactly that version of the file. The app keeps the stamp and sends it back with its next poll: "the feed, unless it's still v41". This is a **conditional request**.

{{figure: poll-answers}}

At 7:40 the live feed still has that stamp. So the answer is "not modified", {{same_bytes}} with no file. At 8:40 the stamp is different, so the app gets the whole feed and its new stamp.

Listing only the newest episodes would shrink the file too. But a new follower couldn't find the old ones.

The stamp is worked out from the file's bytes. So the builder leaves out anything that changes by itself, such as the time it ran. Otherwise building the same feed twice would send every follower back for the whole file.

It does need the app's help. An app that never sends the stamp still gets the whole file on every poll.

The answers are tiny now. But every one still comes from our one region.

## Step 8: Serve feeds from every city, and keep them new {#feed-copies}

Phones wake together on the hour: {{peak_polls}}, from everywhere, to our servers in one region. While that region is down, every poll of every show fails. And every far phone crosses an ocean just to hear "nothing new".

The CDN already sits near those phones, so put the feeds on it too. When a city has no copy of a feed, it fetches one from our object store. Our servers no longer have a part in any poll.

> Think first: Copies of a feed now sit in a hundred cities. How long may each city keep its copy?

A feed changes at the same address, so this is harder than audio. A minute sounds safe. But an average show has {{show_followers}}, spread over {{cities}}. That's about {{city_polls}} in each.

{{figure: city-copy}}

With a minute, every one of these polls is a miss: the last copy is long gone, so the poll still comes to us. A very big show would gain from it, but most shows aren't big.

An hour doesn't work either: a new episode could be an hour late in our own feed, before the app's own wait even starts.

So we let a city keep a copy for up to a day, and take it back ourselves when it changes. A city may also drop a copy sooner, to make room. Then the next poll there goes on to our store, which is fine.

That day is for the CDN only. Apps keep copies too, and nothing we send can clear one.

So a feed goes out with two instructions. One, which only the CDN reads, allows a day. The other tells the app to check back every time before it uses its own copy.

Right after the swap, the builder sends a **purge**: a message that tells every city to drop its copy of this one feed. The next poll in each city fetches the new file. From then on, the city itself answers "not modified".

The order is fixed: swap, then purge. The other way round, a city could fetch the old file again in between, and keep it for a day.

One gap is left. A city may begin fetching the old file just before the swap, and store it just after the purge. We have the CDN give up on any feed fetch after {{fetch_limit}}. So the builder purges again {{second_purge}} later, when no such fetch can still be running.

The build job stays open until the CDN confirms both purges. So if the builder dies, another one takes the job and purges again.

Building and checking takes up to {{build_s}} in a slow case. So the second purge has reached every city {{feed_path}} after a builder takes the job. We agreed on {{feed_promise}}. The {{feed_spare}} left over cover the wait for a free builder, usually a few seconds, and the swap.

{{figure: publish-to-phone}}

Kwame's phone asked at 7:40, so it asks again at 8:40, and finds Stew. Our minute is hidden inside the app's hour.

If purges can't get through, a city may show yesterday's feed for up to a day. So we raise an alarm when a purge stays unconfirmed.

Stew is on Kwame's phone. The CDN sent it, his app played it, and we saw nothing.

## Step 9: Count downloads without standing in the way {#from-the-log}

That evening Ama asks how many people downloaded Stew. The audio came from the CDN, and the apps report nothing to us.

> Think first: The CDN sends the audio and the apps tell us nothing. Where can a download count come from?

It comes from something already written down. For every request, the CDN adds a line to an **access log**: the time, the file, the internet address that asked, the app's name, and which bytes were sent.

{{figure: log-lines@from-the-log}}

Every few minutes the CDN drops its new lines into our object store as files. A **counter**, a worker of ours, reads them and picks out the lines for audio. An audio address names its episode, so each line says which one it was.

| Option | Verdict |
|---|---|
| Have the apps tell us when someone listens | Breaks: we didn't write them, and most send nothing |
| Send each download through our server first, which counts it and points on to the CDN | Works at a cost: the count is instant, but if that server is down nobody can play anything |
| Read the CDN's log | Our pick |

The counting happens after the download. If the counter is slow, or stops for an hour, no listener notices. The files wait for it, and the dashboard shows an older time.

The cost is that the numbers are some minutes old, and a log says what was sent, not what was heard.

Now look at the lines again. Kwame downloaded Stew once, and he's on five of them.

## Step 10: Count one phone once {#count-once}

Counting lines gives five downloads for Kwame, and they're all one. His app peeked at the first bytes to learn how long the file is. It fetched two short pieces on a poor signal, a long stretch up to the tunnel, and then the rest.

> Think first: Five lines came from one phone. What in the log tells us they belong together?

We get no name and no login, only what's in the line. So we use a rule: the same episode, the same internet address, the same app name and the same day mean one listener.

{{figure: log-lines@count-once}}

Those four make a key, the thing we look a row up by. The counter keeps one row for each key, in a **stats database** of its own, apart from the episodes. Kwame's five lines all find the same row. Counting repeats of one thing once is called **deduplication**.

The day is a UTC day: one world clock, the same for every city, read from the time on the line. So a line is judged the same way whenever it reaches us.

This is a rule, not the truth, and it can be wrong both ways:

- Two people at home with the same app share one address, so they count as one.
- A phone that moves from home wifi to mobile halfway gets a new address, so it can count as two.

Podcast apps mostly don't send an id back to us. A feed address for each follower would do it, but a public show has no sign-up. So we keep the simple rule, and the dashboard says what it is.

Esi is one listener by this rule too. Her app asked three times, and never got half a minute of Stew.

## Step 11: Count only a minute or more of audio {#enough-sent}

Esi has one row, so right now she counts as a download. But her app asked for the first 300 KB three times and gave up. That's the same 25 seconds each time. We agreed that a download is at least a minute.

> Think first: Esi's app fetched the same 25 seconds three times. How do we keep that from counting as a minute?

The obvious fix is to add up the bytes in her row. A minute of our MP3 is {{minute_bytes}}. But three tries at 300 KB make 900 KB, so Esi would still pass.

Don't keep how many bytes were sent. Keep **which ones**. Think of the file as a strip of paper, and colour in each stretch the log says was sent. Colouring the same part again changes nothing.

{{figure: byte-strip@enough-sent}}

When a minute's worth of the strip is coloured, the row counts as a download. Kwame passes at his third line, and his last two change nothing. Esi stays at 300 KB, so she doesn't count.

So the question from the start has an answer. Eight requests, one download.

In practice, each row holds a short list of stretches, such as "0 to 900 KB", and a new one is merged with any it touches. Once a row counts, we can throw its list away.

We run more than one counter, so two may hold lines from the same listener at the same moment. If both read the row, merge and save, the second wipes out what the first added.

So a counter locks the row first, which makes any other counter wait for it. It reads, merges and saves, and only then can the other one read it.

A listener's first lines find no row, and a row that isn't there can't be locked. So the counter first adds an empty one. If two counters try at once, the database keeps only one.

This pays off a second time. A log file can arrive twice, and a counter that dies halfway reads its file again. The same lines colour the same stretches, so nothing is added.

We pay with a small row for each listener, episode and day. We keep the rows for {{late_days}}, while late log files may still come in. Lines older than that are refused, so a download that arrives so late isn't counted.

Each row now knows whether it counts. Ama wants a number, not a million rows.

## Step 12: Keep the dashboard current {#live-totals}

Ama refreshes her dashboard all evening. If each refresh counted the rows, it could read a million of them, one for each of the {{hit_followers}} that follow her. And after {{late_days}} the rows are gone.

> Think first: Ama refreshes her dashboard every minute. What should it read, and who keeps that number right?

Working it out once a night would be simplest, but Ama is watching tonight. So keep the answer as we go.

A small table in the stats database holds one total for each episode and hour. When a row passes a minute, the counter marks it, and adds one to the total for that hour. The dashboard reads only the totals.

A counter can die between the mark and the add. So both changes go in one **transaction**, a group of database changes that are all saved, or none are.

Here it is for Kwame. `marked` says whether his row has been counted already, and `FOR UPDATE` is the lock from step 11. It holds until `COMMIT`, which saves everything at once.

```sql
BEGIN;
-- :k is Kwame's key: episode, address, app, day
INSERT INTO listeners (key, marked, stretches) VALUES (:k, false, '{}')
ON CONFLICT DO NOTHING;           -- an empty row, unless he has one
SELECT marked, stretches FROM listeners WHERE key = :k
FOR UPDATE;                       -- lock it

-- merged, he now has a minute, and he isn't marked yet
UPDATE listeners SET marked = true, stretches = NULL WHERE key = :k;
INSERT INTO totals (episode, hour, downloads) VALUES ('Stew', :h, 1)
ON CONFLICT (episode, hour) DO UPDATE SET downloads = totals.downloads + 1;
COMMIT;
```

The counter adds to the total only when it made the mark itself. And the row stays locked until the end, so two counters can't both do it.

{{figure: mark-and-add}}

The counters share out the log files. Each one claims a file, and the claim runs out by itself if that counter dies. Another one then reads the file again, and nothing is added twice. Work that is safe to repeat like this is called **idempotent**.

One total is popular. In Stew's first hour, a million listeners all add to the same row, and each add would wait its turn. So the counter works in batches. One transaction updates many listeners' rows, and adds to each total once. It takes rows in a fixed order, so two counters can't each wait for the other.

One database can take this. At the busiest moment of that hour, {{launch_rows}} start Stew. Each has a handful of lines, so that's a few thousand small updates a second, even before batching.

No poll and no download ever touches the stats database. So a busy evening of dashboards and counting can't slow a feed.

The page is usually within {{stats_promise}}. But log files can be late, so it shows the time it was last brought up to date.

## The final design {#final}

Here's the whole system. A listener's phone touches only the CDN.

{{figure: map}}

Three flows run through it. First, Ama publishes.

{{figure: flow-publish}}

Next, Kwame's phone finds Stew and downloads it.

{{figure: flow-listen}}

Last, the trail leads back to Ama. It starts from the CDN's log, not from Kwame's phone, so nothing here can hold up a download.

{{figure: flow-count}}

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Say early that you don't write the apps, since most of this design follows from it. Here's one way to spend a 45-minute round.

| Minutes | What to cover |
|---|---|
| 5 | Scope: whose apps, how soon, what counts as a download |
| 8 | Steps 1 to 3: two files, one MP3, carrying on after a drop |
| 12 | Steps 4 to 6: a million downloads, a checked feed, an id that never changes |
| 8 | Steps 7 and 8: "nothing new", and feeds kept in every city |
| 12 | Steps 9 to 12: from log lines to a number Ama can trust |

Expect a push on one of these.

- A city still shows the old feed. How did that happen, and for how long?
- Two builds of the same feed run at once. Which one wins?
- Your counter reads a log file twice. What changes?
- Two counters hold lines from the same listener. What stops a double count?
- Your region goes down. What does a listener notice?

What each level should show:

{{levels}}

## Recap {#recap}

The way out is about copies: which may be kept, and for how long. The way back is about repeats.

1. Two files at fixed addresses, a feed and an audio file, reach apps we didn't write.
2. One small MP3 suits every app, and a dropped download carries on from the byte it reached.
3. An audio address always means the same bytes, so a CDN can keep copies near the listeners.
4. A feed is checked before it goes live, and an episode's id never changes.
5. A poll that brings no news gets a tiny answer, from a city that holds the feed until we purge it.
6. The CDN's log says what was sent, and the same episode, address, app and day mean one listener.
7. A row counts when a minute's worth of the file has been sent, and is marked and added in one step.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### Reaching the app sooner {#sooner}

For most apps, we can't shorten the hour between polls. A few large ones give us a way. Their own servers ask once for all their listeners, and tell the phones. Many of them accept a message that says "this feed changed", straight from us or through a shared hub that passes such messages on.

{{figure: tell-the-app}}

The message goes out after the second purge, or the app might fetch an old copy. If it's lost, the app still finds Stew at its next poll. That's why polling stays, even for apps we can tell.

### Two edits at once, or a builder that dies {#two-edits}

Ama publishes, spots a typo, and publishes again. Now there are two build jobs for one feed.

A builder takes a job with a **lease**, a claim that runs out by itself if the builder stops renewing it. If the builder dies, another one takes the job when the lease ends. The counters' claims on log files are leases too.

But a slow builder isn't dead. It can wake up after its lease has gone, holding rows it read before the typo was fixed.

{{figure: late-build}}

So each swap names the version it replaces. The builder notes the live version before it reads the rows. The store then swaps only if that version is still live, in one step. The slow builder is refused, and starts again.

Taking an episode back works in the same way: a new feed without it, then purges, for the audio too. What's already on a phone stays there, and we tell Ama so.

### An upload that stops halfway {#big-upload}

Ama's recording is {{wav_bytes}}. Sent in one go, it would start from nothing each time the hotel wifi drops.

So her browser cuts the file into numbered pieces, and sends them straight to the object store, with a permission from our server that ends after a few hours. When the wifi comes back, the browser asks which pieces arrived, and sends the rest. The store joins them once they're all there.

If the encoder dies, its lease ends and another one starts the file again. If the file isn't audio at all, it stops after a few tries, and Ama reads "we couldn't read this file".

### One listener, or two? {#who-is-one}

**Addresses that change.** With the newer kind of internet address, a phone may change the last part of its own address many times a day. So for those we compare only the first half, which names the home or the network.

**Robots.** Programs fetch audio too, from data centres. We keep a list of their names and addresses, and leave their lines out.

**Midnight.** Someone starts an episode at 23:54 and finishes after midnight.

{{figure: midnight}}

Each line belongs to the day its request began. So a download in one request counts once, however late it ends. A download split into two requests can fill a minute in both rows, and count twice.

**A fixed episode.** If Ama swaps the audio, one row may hold parts of two files. So the row keeps a separate list for each file, and counts when either one reaches a minute.

**Privacy.** An address points at a person's home. So the row holds a scrambled form of it, made with a secret that changes each day. Once the day is closed we throw its secret away, and nobody can turn the rows back into addresses.

The raw log files still hold the addresses, until we delete those too.

### Late log files, and counting again {#late-logs}

A log file can turn up hours late. Each line carries its own time, so it goes to the day it happened, and yesterday's total goes up a little.

After {{late_days}} the day is closed. Lines for it are refused, and its rows are deleted some hours later. If the rows went first, a late line would look like a new listener. The downloads on refused lines are lost, so that day's total stays a little low.

If the list of robots was wrong, we need to count a day again. So we keep the raw log files for a few weeks, where few people can read them, and then delete them. A recount fills fresh rows and totals beside the old ones, and the dashboard switches in one step.

### Ads and paid shows: a file of their own {#own-file}

Some shows stitch an ad into the audio, picked for each listener. Then the same episode has different bytes for different people, and the rule from step 3 breaks.

{{figure: stitched}}

If Kwame's phone resumes into Esi's file, it gets the wrong sound. So the first request goes to a small service of ours. It picks an ad, and sends the phone on to an address that names that exact mix. It's fetched, resumed and cached like any other file, and phones that get the same mix share a copy.

An app may go back to the first address to resume. We know a phone only by its internet address, so once it leaves the wifi it may get a different mix.

So each mix has a stamp, as a feed does. The app sends it back, and gets the rest only if the file is still that one (`If-Range`). Otherwise it gets the new mix from the start. An app that sends no stamp may still join two mixes.

The bigger cost is a service of ours back in the way. While it's down, no download of a show with ads can start.

A show for paying followers gives each of them a secret feed address. If one leaks, we close that address and nobody else's changes. The cost is that no two followers share a cached feed, so their polls come to a service of ours. The audio can still be shared.

### When a part goes down {#region-down}

| What stops | What people notice |
|---|---|
| Our server or the database | Ama can't publish or see her numbers. Listeners notice nothing |
| The builder | A new episode waits. Ama sees "publishing" until another builder takes the job |
| The counter or the stats database | The dashboard shows an older time. The log files wait |
| The object store | What a city already holds keeps playing. The rest comes from a second copy of the store. New episodes wait |
| The CDN | Nothing plays until we move to a second one |

Cities read from the second copy, in another region, when they can't reach ours. It runs a few seconds behind, so an episode posted just before the outage may be missing. Once we're back, we purge the feeds that changed in those seconds.

If a city can't reach either copy, it may serve a feed that's past its day, since an old feed is better than none.

The CDN is the one that hurts. So every address we give out is on a name we own, and we can point that name at a second CDN. If it held no copies, its first hour would all land on our store. So we give it a small share of the traffic every day, to keep it warm.

That makes it a full member. The builder purges both CDNs and waits for both to confirm, and the counter reads both logs. If one is down, its purges wait, and we send no phones back to it until they're done.

### Moving a show to us, or away {#moving-show}

A show that moves to us has followers whose apps know its old address. The old host answers that address with "moved for good, to here". Apps follow over weeks, so the old address must keep answering.

We must copy every episode's id exactly as it was. With new ones, an app might download every old episode again.

Better still, a creator can use a feed address on a name they own. Then a move changes nothing that a listener's app can see.
