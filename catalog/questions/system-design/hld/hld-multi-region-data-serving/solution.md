## The question {#question}

A streaming video service has viewers on several continents. Each of them opens the app, looks at titles, and keeps a list of films to watch. We design the data behind that. It has to be close to the viewers, show each viewer's own changes at once, and go on working when a whole region drops out.

{{figure: question}}

A **region** is a group of data centres in one part of the world. We have three: Asia, America and Europe.

We'll follow one tap. Mei lives in Singapore. On her phone she adds a film, Night Ferry, to My List. Every part of the design is a place that has to hear about that tap.

Here is a problem to keep in mind. Two copies of her list disagree, and each believes it's right.

{{figure: two-lists@two-copies}}

If you ask only the shorter copy, it answers happily. Nothing on it says it's behind. How could it find out? Step 3 gives an answer, and step 10 needs a better one.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What data are we serving? | The catalog: titles, artwork links and descriptions. And accounts: My List, the place in each title, the plan and the sign-ins. The video files are somebody else's job. |
| How fast should a tap feel? | Within {{tap_ms}} for viewers near home. Someone travelling can wait a little longer. |
| Must a viewer see their own change on every device? | Yes, on the phone that made it and on the TV next to it. |
| Must other people see changes at once? | No. A new title can reach another continent a few seconds later. |
| What must still work when a region goes dark? | Browsing and playing go on. Lists and saves are back within a minute. Slower is fine that day. |
| A phone is stolen. How soon must "Sign out everywhere" shut it out? | Within {{pass_min}}, in every region. |
| May anything be lost? | Not a plan or a sign-in change that we said was done. The last seconds of list changes may go missing for a while, if we can put them back. |

So the design has three jobs:

- Serve the catalog and the viewer's own account from a place near them.
- Show a viewer's own change to them at once, on every device.
- Keep working when a region goes dark, and take it back afterwards.

We're not storing or streaming the video files, recommending films, searching, or taking payments.

## The numbers that matter {#numbers}

Four numbers decide something here. All of them rest on assumptions we would check with the interviewer.

**Distance.** A message from Asia to another region and back takes {{region_trip_ms}}. That's twice what a tap may take. So on an ordinary day, no list tap near home may wait for another continent.

**The catalog.** All of it is {{catalog_bytes}}. That fits in one server's memory, so every region can hold the whole catalog.

**The accounts.** Together they are {{account_bytes}}. That's too much to keep, copy or lose as one piece. So we split them into **shards**: groups of accounts kept together on the same servers.

**The day a region is gone.** Each region left must carry {{survivor_load}} its usual peak. That room has to be there before the outage.

{{all-numbers}}

## Step 1: Serve everyone from one region {#one-region}

Viewers open the app, see titles, and keep a list. Start with one place that does all of it.

> Think first: What's the simplest design that shows titles and keeps My List, and what does Mei in Singapore feel?

Put the web servers and one database in America. The database holds the catalog and the accounts. Mei's phone asks America for everything.

This gets one thing right that we'll work hard to keep. Every change and every look meet in one database. So Mei's film shows at once, on every screen she has.

The trouble is distance. The time for a message to get there and its answer to come back is a **round trip**. From Singapore to America, one takes {{region_trip_ms}}. Opening the app takes three of them before anything shows: one to connect, one to agree on keys for a private line, and one to ask for the page.

{{figure: open-wait}}

Mei waits {{open_wait_ms}}, and one tap may take only {{tap_ms}}. Faster servers in America won't help, because the time goes on the wire.

What is she waiting for? Mostly for titles, and those are nearly the same for everyone.

## Step 2: Keep a copy of the catalog in every region {#catalog-copies}

One trip takes {{region_trip_ms}}, and a tap may take {{tap_ms}}. So what Mei reads has to be near her. Most of what she reads is the catalog.

> Think first: Everyone reads the same catalog, and only editors change it. How do we make it fast for Mei?

Add web servers in Asia and Europe. The whole catalog is only {{catalog_bytes}}, so each region holds all of it.

Editors still save to one database, in America. It answers the editor first, and sends the change to the other regions afterwards. This is **asynchronous replication**: the copies follow, a moment behind.

{{figure: catalog-spread}}

Night Ferry shows up in Asia a second or two after America. No viewer can tell. If the line to America goes down, Asia goes on serving the catalog it has.

We could make the editor wait until every region has the change. Then one region out of reach would stop all publishing, to save a second that nobody notices.

We could also fill Asia's copy page by page, as people ask. But then the first viewer of each page waits for America. And when America is gone, so is every page not yet asked for.

Mei's phone also has to find Asia. The app knows our service by its name. It asks a name service (DNS), which answers with the address of a region near the asker. In Singapore that's Asia, and in Paris it would be Europe.

That region's first answer also carries the addresses of all three regions, and the app keeps them for later.

The cost is that every copy is a little behind, and doesn't know by how much. The name service can also pick a region that isn't quite the nearest. That's slower, but not wrong.

Mei's list is still in America, one long trip away. Can we copy the accounts the same way?

## Step 3: Show Mei the film she just added {#own-changes}

Copy the accounts to Asia as well. Now Mei adds Night Ferry, and her change goes to America, the only place that takes changes. She opens My List, and Asia's copy answers. The film isn't there.

{{figure: missing-film}}

> Think first: Mei adds a film, opens My List, and it isn't there. Asia's copy doesn't know it's behind. Who does?

Mei's phone does. It was there when the change was made.

So give every account a version: a number that goes up by one with each change. America answers the tap with "saved, change 8", and the phone keeps the 8. With every request, it sends the highest number it has seen.

{{figure: two-lists@ask-far}}

Asia compares. The phone says 8 and the copy says 7, so Asia asks America, this one time. A second later the copy reaches 8, and Mei's next look is answered in Asia.

Most looks need no trip at all. Omar, another viewer in Asia, has changed nothing today. His phone's number is never ahead of Asia's copy, so Asia answers him by itself.

Always seeing your own changes is called **read-your-writes**. Here are the other ways to get it.

| Option | Verdict |
|---|---|
| Read every list from America | Breaks: every look at the list takes the long trip again |
| Let the app draw the film itself | Works at a cost: the next load from Asia brings the old list back |
| Read from America for ten seconds after a change | Works at a cost: ten seconds is a guess, and on a bad day the copy is a minute behind |
| The phone says which change it has seen | Our pick |

The cost is one long trip for the first look after a change. Two problems remain. Every change still crosses the ocean. And only Mei's phone knows about the 8.

## Step 4: Give each account a home near its viewer {#home-region}

Mei's phone shows Night Ferry. She turns on the TV beside her. It has seen nothing yet, so it has no number to send. It asks Asia, whose copy is still at change 7, and the film is gone again.

{{figure: two-screens@far-changes}}

> Think first: The phone shows the film and the TV beside it doesn't. How do we make every screen agree, without the long trip?

Mei's changes are made in one region and read in another. So move the place that takes her changes to where she is.

Each account gets one **home region**: the one place where it's changed and read. Mei's is Asia. Her phone and her TV now ask the same database, so they agree. And a tap no longer crosses the ocean.

{{figure: two-screens@near-changes}}

One place is enough here, because only Mei's own screens read her list, and they're usually near each other. The catalog is different: everyone reads it, everywhere.

We give the home to a whole shard, not to each account. At sign-up, Mei goes into a shard whose home is Asia, because the app reached us there.

Inside Asia, each shard is kept in three separate buildings. We say "Saved" when two of them have the change on disk. So one broken building neither loses a save nor stops the next one.

| Option | Verdict |
|---|---|
| Let every region take changes, and merge them later | Works at a cost: fast from anywhere, but a screen that reaches another region can still show the old list, and two regions can accept changes that clash |
| Save in every region before saying "Saved" | Breaks: every tap waits for the longest trip, and one dark region stops all saving |
| One home for each account | Our pick |

The phone still keeps the highest change it has seen. On a normal day nobody needs that number now. Step 10 will.

The cost: far from home, her account is a long trip away. And requests go to the nearest region, which isn't always her home.

## Step 5: Find an account's home from anywhere {#find-home}

Mei is in Paris for a week. Her phone reaches Europe, the nearest region. Europe has the catalog, but not her list.

> Think first: Mei opens the app in Paris, and Europe answers. How does it show her list?

Europe has to find her home. It looks in a **directory**, which answers in two short steps: which shard is this account in, and which region is that shard's home? Every region keeps a copy of it.

{{figure: directory}}

Then Europe builds the page from two places.

{{figure: paris-trip}}

The titles don't wait for the list. They come from Europe's own catalog, and the list fills its space one long trip later. If Asia doesn't answer in time, she still has the titles.

Her changes go the same way. When Mei removes a film in Paris, Europe passes the change to Asia, and Asia saves it. So there's still one place that takes her changes.

A copy of the directory can be late too. So the region that is asked always checks that it really is the home. If it isn't, it says who is, and Europe asks there.

Europe could instead ask all three regions, but then every request pays for three and waits for the slowest. The phone could carry the name of its home. That saves the look-up on most days. But it's wrong from the day the home changes, so the region still has to check.

The cost: a traveller waits {{region_trip_ms}} for her list, and for each change. Someone who moves for good gets a new home, as Go deeper shows.

Everything now works on a good day. But Mei's account is in Asia and nowhere else.

## Step 6: Keep every account in a second region {#second-region}

The service has to survive the loss of a region. If Asia went dark now, every account with its home there would go too.

> Think first: If Asia went dark now, Mei's account would be gone. Where do we keep another copy, and does her tap wait for it?

Each shard gets a second region. Right after Asia answers a tap, it sends the change on, in order. Mei's shard goes to America.

It's the same asynchronous replication as the catalog's, for a different purpose. Nobody reads this copy. It waits for the day it's needed.

Asia's shards don't all go to one place. Half have their second copy in America, and half in Europe. So neither would have to take over everything.

{{figure: shard-halves}}

| Option | Verdict |
|---|---|
| A nightly copy to another region | Breaks: a day of changes would be lost |
| Wait for America before saying "Saved" | Works at a cost: nothing goes missing, but the trip alone is {{region_trip_ms}} against {{tap_ms}} for a tap, and every save then needs a second region to be up |
| Say "Saved", then send it on | Our pick |

The cost is a small gap. At a slow moment, the second copy is {{lag_s}} behind.

{{figure: not-yet-sent}}

Lose Asia at that moment, and about {{taps_at_risk}} that said "Saved" exist only there. How much an outage may cost, counted in time, is the **recovery point**. Ours is a few seconds, and we would watch that gap all day.

For a film on a list, that's a small loss, and step 10 puts it back. For some changes it isn't small at all.

## Step 7: Make a sign-out wait for a second region {#careful-saves}

Ben's phone is stolen. From his laptop he taps "Sign out everywhere", and it says "Done". A second later Asia goes dark. America never heard, so the thief's phone is still signed in.

{{figure: sign-out}}

> Think first: Ben taps "Sign out everywhere" and sees "Done". What has to be true before we show that word?

The sign-out has to be somewhere that survives Asia. Plan changes, passwords and sign-ins are rare and small, so we can afford to treat them with more care than lists.

All three regions keep these records. The home says "Done" only when one other region has the change on disk too, whichever answers first. That is **synchronous replication**: the answer waits for the copy.

Why not always wait for America? Because on the day America is gone, nobody could change a password.

The home doesn't wait for the third region, so that one may still be behind. It has no way to tell. So no region may trust its own copy alone. A sign-in works like this:

- Signing in gives the phone a pass, a sealed note with the viewer's plan on it. Any region can check it by itself, with no trip.
- A pass lasts {{pass_min}}. The app asks for a new one in the background, before the old one runs out.
- To give a new pass, a region needs two of the three regions to answer.

{{figure: two-of-three}}

The sign-out is in two regions. Any two that are asked include at least one that has it. So the thief's phone gets no new pass, wherever it asks, even with one region dark.

The thief can't change Ben's list, because the home checks its own record on every change. But until the pass runs out, that phone can still browse and play. That's the {{pass_min}} we agreed to. An old plan can last as long.

{{figure: kinds}}

The same care settles a clash at sign-up. Two people may use one email address in two regions at the same moment. So each address has one home too, picked from the address itself, and that region says who was first. The claim is on disk in a second region before we say "Done".

The cost is one long trip, {{region_trip_ms}}, behind a button where people expect a moment's wait. If both other regions are out of reach, the button says "Try again". It never says "Done" when it isn't.

Now the data is ready for an outage. Let's have one.

## Step 8: Keep browsing and playing when Asia goes dark {#next-region}

The whole Asia region goes dark. Mei's app gets no answer. America and Europe both have the catalog, but her phone is still asking Asia.

> Think first: Asia stops answering. What can Mei still do straight away, and what must America have ready?

The app already holds the addresses of all three regions, from step 2. Since step 6, Asia's answers have also named her account's second region: America. So when Asia doesn't answer within {{app_wait_s}}, the app tries America by itself.

{{figure: next-try}}

A healthy region taking over the work of one that's gone is called **failover**. Browsing goes on, because America has the whole catalog. Playing goes on, because America can check her pass by itself. When the pass runs out, America and Europe together can renew it.

We also stop the name service from giving out Asia's address. But that can't be the main plan. Devices remember an old address for minutes, and some for much longer.

The cost is room, and it has to be bought beforehand. New servers take minutes to start, and everyone else who lost that region wants them too. Asia's viewers split over the two regions left.

{{figure: outage-load}}

The work of three regions now falls on two. So each carries {{survivor_load}} its usual peak, if the three are about equal at the busiest hour. That extra half has to stand ready, so on a normal day about {{spare_share}} of every region's servers have nothing to do.

With only two regions, each would need room for double. That's one reason to run three.

Mei can browse and play. My List shows what her phone last saw, and new changes wait on the phone. Who may save them now?

## Step 9: Move the home without having two {#one-home}

America can't reach Asia. But maybe Asia is fine, and only the line between them is cut. If America starts taking Mei's changes while Asia still does, her list has two homes, and they drift apart.

{{figure: two-homes}}

> Think first: America can't reach Asia. Is it safe for America to start taking Mei's changes right away?

No. From outside, a dead region and a cut-off one look the same. And we can't order Asia to stop if we can't reach it. So Asia has to stop by itself.

The three regions already have a directory that says where each shard lives. Now they keep it together: a change to a home needs two of the three to agree. And a region may act as a home only while it holds a **lease**: permission that runs out by itself unless it's renewed.

1. Asia renews its lease every few seconds. A renewal needs two of three as well: Asia, and one more. Each one lasts {{lease_s}}.
2. Cut off from both others, Asia can't renew. Its lease runs out, and it stops taking account requests.
3. America and Europe each wait {{takeover_s}} from the last renewal they granted. Then they agree on the new homes.
4. America asks Europe for the newest plan and sign-in records, and starts.

{{figure: lease-times}}

The others wait longer than the lease lasts, so Asia has always stopped before America starts. Asia also counts from the moment it asked, and the others from the later moment they said yes. The rest of the gap covers clocks that don't run at quite the same speed.

Viewers in Asia may still reach a cut-off Asia, and it mustn't leave them stuck. It goes on serving titles. But for a list, a save or a new pass, it answers "try another region".

The app treats that like silence, and moves to its account's second region. So Mei ends up in America whether Asia is dead or only cut off.

The directory has one row for each shard. So the move touches {{asia_shards}}, not {{asia_accounts}}.

Each row also counts its homes. Mei's shard goes from home 1, Asia, to home 2, America.

The cost: for up to about {{takeover_s}}, nobody with a home in Asia can save. Until America is the home, it says "not yet", and their apps keep new changes and try again. A much shorter wait would move homes on every brief blip. A longer one would eat into the minute we promised.

If Asia was only cut off, it stops too, though it was healthy. We chose one right list over two different ones. The editors' database has a row there too, so it moves the same way if America goes.

America is Mei's home now. Its copy of her list ends at change 7, and it looks complete.

## Step 10: Put back the change America never got {#missing-change}

This is the problem from the start. Asia said "Saved" to change 8, and went dark before sending it on. America's copy says 7, and nothing on it says a change is missing.

In step 3 the longer copy could still be asked. Now it's gone.

> Think first: America's copy stops at change 7, and Asia is dark. Where in the world is change 8?

It's on Mei's phone. The phone was there for the tap, and it still has its note: home 1, change 8. When America took over, it wrote down where home 1 ended for her: change 7. So her first request tells America that it's one short.

{{figure: two-lists@far-gone}}

The home number matters here. Suppose her TV removes a film first, in America. That's home 2, change 8. Now both sides say 8, and the gap is hidden.

So America compares the phone's note with the end of home 1. Any change of home 1 above 7 is missing, whatever home 2 has done since.

Knowing isn't enough, so the phone also keeps the change itself. On a normal day, that's only for a moment. Each answer says how far the second region has got, home by home. The phone lets go of home 1's change 8 only when both regions have home 1 up to 8.

{{figure: send-again}}

The phone gave the change an id, p31, before sending it the first time. A home applies each id once, and the used ids are copied along with the changes. So if America did get the change after all, sending it twice does no harm. An id used this way is an **idempotency key**.

A phone may also send late, after Mei has touched the same film on another screen. An old "add" must not undo a newer "remove". So each film on the list carries a stamp: the home and number of its last change. If that stamp is newer than the change that arrives, America skips the change.

Night Ferry was added under home 1, as change 8. So it keeps that stamp, even though America saves it now as a change of its own. A stamp says when Mei did it, not when it arrived. Mei's phone keeps p31 until America's own number for it has reached a second region too.

Her TV asks a moment later, and sees Night Ferry. Her place in a film works the same way: the player keeps the last place it reported until both regions have it.

The cost: only the device that made a change can send it again. Omar added Red Kites just before the outage, and his phone stays off. So his TV shows the list without it.

And during the outage nothing reaches a second region, so a phone would keep its changes for ever. It lets go after {{pending_days}}.

Omar's change still exists, on a disk in Asia. And one day Asia comes back.

## Step 11: Let Asia back in without undoing anything {#asia-returns}

Two days later Asia is back. Its disks hold "add Night Ferry". But Mei watched the film on Tuesday and took it off her list, in America. If we simply put the two lists together, the film comes back.

> Think first: Asia is back, with a few changes nobody else ever saw. Can America simply apply them?

Not simply. Asia comes back as a second region, not as a home, because it has no lease. All it brings was made under home 1, before the outage. Anything done under home 2 is newer.

So Asia hands America the changes America never got, and America judges each one:

1. If America has already used that id, skip it.
2. If the film has changed since, under home 2, skip it.
3. Otherwise, apply it.

{{figure: three-late-changes}}

Mei's phone already sent p31, so that one is skipped. Omar's change is new, and nothing newer touched that film, so it's applied. His list is whole again.

Lena's is the hard one. She added Low Season just before the outage, and her phone stayed off. Her TV didn't show the film, so she added it there again, and yesterday she removed it.

The id is new to America, but the film has changed since. The removal has to win.

America can only know that if the removal left something behind. So a removed film leaves a row that says "Low Season, removed", called a **tombstone**. Without it, America couldn't tell "removed" from "never heard of it".

Then Asia replaces the last part of its copy with America's, and follows along. When it has caught up, the homes move back, a few shards at a time. America stops saving for a moment, sends the last change, and Asia becomes home 3.

The cost is some rows that nobody sees. Tombstones and used ids stay for {{marks_days}}, well past the {{pending_days}} that a phone keeps a change. So no phone can send a change so late that its mark is gone.

A region that was away for longer than {{marks_days}} is wiped, and copied afresh. First we set aside any changes that only its disks hold, as Omar's was. We can't judge them safely any more, so a person has to look, and some may be lost. And until its sign-in records and directory are copied back, that region doesn't count as one of the three.

Until Asia is back, these accounts are in one region only. If it looks like more than a few hours, we copy its shards to Europe as well.

## The final design {#final}

Here's the whole system, with the paths an outage uses. Only Asia's accounts are drawn apart. America and Europe keep the accounts that live there in the same way.

{{figure: map}}

Follow Mei's tap through it one last time.

{{figure: flow-tap}}

The phone waits only for the fourth line. The fifth happens after the answer, which is why a tap stays fast and why a change can go missing.

And this is the day the region goes dark.

{{figure: flow-outage}}

The first two lines take seconds, and need nobody to agree on anything. The third is the only wait, and it's the only point where two regions could have clashed.

Here's what each place keeps.

{{figure: stores}}

## In the interview {#interview}

Most of the interest is in two places: seeing your own change, and moving the home safely. Get there in the first half. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: which data, how fast, what must survive, what may be lost |
| 8 | Steps 1 to 3: distance, a catalog in every region, your own change |
| 10 | Steps 4 to 6: one home for each account, finding it, a second region |
| 7 | Step 7: which changes must wait, and how a sign-out holds |
| 15 | Steps 8 to 11: the outage, the new home, the missing change, the return |

Split the data by kind early. "The catalog may be late, a list may not look late to its owner, and a sign-out may not be lost" is a strong first sentence. Each kind then gets its own answer.

Expect a push on one of these. Each is answered under Go deeper.

- Why not wait for a second region on every save?
- What if only one line is cut, or only the database is broken?
- What happens when half a region's viewers arrive in one minute?
- What do you cache?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one tap to every place that has to know about it.

1. Distance is the first problem, so the catalog is copied whole to every region.
2. A copy can't know it's behind. The phone can, so it says what it has seen.
3. One home for each account makes every screen agree, and a directory finds it.
4. A second region gets each change a moment later. A sign-out waits for it.
5. The app tries the next region by itself, and the room is already there.
6. A lease makes sure there is never a second home.
7. The phone sends back what the outage took, and tombstones keep old changes from undoing new ones.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### When Mei moves to Paris for good {#moving-home}

A holiday shouldn't move anything. So we wait until most of Mei's requests have come through Europe for some weeks. Then we move her account to a shard whose home is Europe.

{{figure: move-account}}

Europe copies her account while Asia goes on serving it. Removed films and used ids move with her. Then Asia stops saving her changes, sends the last ones, and the directory changes her shard. That takes a second or so, and her app keeps any change made in between.

A request may still reach Asia with an old copy of the directory. Asia knows it isn't the home for Mei any more, so it answers "ask Europe".

One trap is the home number, because it's counted for each shard. Say Mei's old shard is at home 3, and her new one is still at home 1. Then her next change would look older than her last one.

So before the switch, we raise the number of the new shard until it's higher. That's an ordinary change in the directory.

### A title that must appear at midnight {#exact-times}

Some titles must appear everywhere at the same moment. Sending them at that moment won't do it, since some copies may arrive late.

So send the title days ahead, with its time on it. Each region shows it when its own clock says so.

{{figure: title-times}}

A copy that arrives a day late does no harm. Taking a title down when its rights end works the same way.

The same speed carries mistakes. A bad edit reaches every region in seconds, and three copies of a broken catalog are no safer than one. So a new version goes to one region first, and the others wait a few minutes. Each region also keeps the last version that worked, so we can switch back.

### A broken line, or half a broken region {#cut-line}

Suppose only the line from Asia to America is cut. Asia still reaches Europe. That makes two of three, a **quorum**, so Asia keeps its lease and stays the home. Viewers in Asia notice nothing.

{{figure: cut-line}}

But Asia's changes for America are piling up, and someone from Singapore on a trip to America can't reach their list. So both go through Europe instead. The traveller waits a little longer. We watch how far behind America's copies are, because that's exactly what an outage would cost.

Now suppose Asia's servers are fine but one shard's database can't save any more, in any building. The servers could go on renewing the lease for a home that can't save.

So a renewal has to be earned. Every few seconds the servers make a small test save in each shard. Asia renews only the shards where it worked. The broken one runs out, and its second region takes over, as in step 9. The others stay.

One more trap. A slow message from Asia may reach America after the home has moved. Each message carries the number of its home, so America refuses anything sent by home 1 as if it still were the home. The late change is then judged like the ones in step 11.

### Everyone arrives at once {#all-at-once}

Half of Asia's viewers reach America within the same minute. A region that was healthy can fall over from that alone.

- Each app adds a short random wait, called **jitter**, before it tries again. It tries a few times, not for ever.
- The catalog is already in memory. Nothing has to warm up first.
- Extras go first. Rows of recommendations can be switched off, and browsing still works.
- If it's still too much, America answers some requests with "try again in a minute" rather than all of them slowly.

Practise it. Switch a real region off on a quiet morning, with everyone at their desks. A plan that has never run usually has a hole in it.

Evenings come at different hours in Asia, Europe and America. So the three peaks come at different times, and we may need less spare room than step 8 says. We always need some.

### Why not wait on every save? {#why-not-wait}

A good interviewer pushes here. The app can draw the film at once, and wait for the second region behind the screen. Then who minds the long trip?

That buys something real. Lose one region, and no change that said "Saved" is missing, so step 10 is hardly needed.

It costs three things. "Saved" now means a longer wait, so a phone that loses its signal is left unsure more often. A shard's saves stop when its one second region can't be reached, unless we let the third region stand in. And each save stays open for much longer, so the servers hold more of them at once.

For a list, a phone that can send again is cheaper. For money or medical notes, wait.

### What may be cached {#caches}

A cache keeps an answer ready so it isn't worked out again. Only cache what may be late.

- **Titles** may. Each server holds the catalog in memory, and takes each change as it reaches the region.
- **The plan** may, for a while. The pass is a cache of it, and it says until when.
- **Lists** we don't cache. A list is one small read, by account, in its home. A cached list that missed a change would look right to Mei's TV, as in step 4.

If reads ever outgrow the home's database, put the version on each cached list. A home saves to the database first, then puts the new list in the cache, and a lower version never replaces a higher one. If that second write fails, the cached list is old until it expires. So it must expire within seconds, and we'd have to say so.

### Accounts that may not leave a country {#must-stay}

In some countries, personal data must stay inside the borders. The home is chosen for each shard, so put those accounts in shards of their own. Their home and their second region must both be allowed. That may mean running a second, smaller region in the same country.

If there is no such place, there is no second region. Then an outage there takes those accounts down until it ends. It's better to say so early than to break the rule on the worst day. The catalog isn't personal, and still goes everywhere.

### Other ways {#other-ways}

**Every region takes changes.** Any region saves, and the regions merge later. It's fast from anywhere, and needs no lease.

It suits lists, where adding two films is easy to merge. It doesn't suit plans, where two regions can accept things that can't both be true.

**One database over all regions.** Some databases, such as Spanner, agree on every change across regions by themselves. The app becomes simple, and nothing goes missing. Each save waits for another region.

**Two regions only.** Neither can tell whether the other is dead or cut off, and there's no majority of two. So a small third place is still needed to break the tie. And each region needs room for double.
