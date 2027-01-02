## The question {#question}

Priya has an account in an app used by millions. Other people see her name and photo all day, in lists and chats. She changes her profile once in a while, on her phone or her laptop. Design the service that stores profiles, with their photos, bios and settings, and shows them.

{{figure: question}}

Here's one problem to keep in mind. Priya's laptop has her profile form open. On her phone, she changes her photo. A minute later, the laptop saves a new bio. Now her old photo is back. What went wrong?

Step 2 answers it, with two devices and one row. After that, every step asks the same thing again: where could Priya's edit vanish now?

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How do other parts of the product read profiles? | By user ID, and usually many at once. A screen with a list of people asks for all of them in one call. |
| If two devices change the same thing, what should happen? | Neither edit may disappear without the person knowing. Asking them to choose is fine. |
| How soon must other people see an edit? | Within a few seconds. The person who made it must see it at once. |
| Where do we run? | Three data centers in one region, a few milliseconds apart. |
| What has to survive a failure? | Any one machine or any one data center may go. Once we've said "saved", the edit must survive that. |
| May saving stop for a moment during a failure? | For some people, for some seconds, yes. Reading should carry on. |

So the service shows anyone's name, photo and bio, by user ID. It lets people edit their own profile and settings, from any device. And it keeps every saved edit, through a dead machine or a dead data center. Settings are private: only their owner gets them back.

It must do this for {{users}}. A whole screen of people should load in under {{read_promise}}, 99 times in 100. We measure from the moment the request reaches us.

We're not building a second region far away, though Go deeper shows what one changes. Nor search by name, sign-in, friends or posts. Those services hold a user ID, and ask us for the rest.

## The numbers that matter {#numbers}

Four numbers decide this design.

**Reads.** At peak, {{peak_reads}} arrive. People scroll through lists and chats full of other people, and every name and photo on a screen is a profile read.

**One database.** We plan for one database to answer {{db_reads}}, with room left for a bad day. Steps 4, 6 and 9 compare with this.

**Edits.** At peak, there are only {{peak_edits}}. They're so rare that we can afford to check, copy and announce every one.

**Size.** Every profile together is {{all_bytes}}. That fits on one disk, so size is not why we'll need several databases.

{{all-numbers}}

## Step 1: Save a profile and show it {#one-row}

Priya fills in her name, photo and bio. Ben, a friend, opens her profile and sees them. Start with the least that does this.

> Think first: What's the least we need to store Priya's profile and show it to Ben?

One server, the profile service, and one database. The database has a row for each person, found by user ID. Priya is user 4821.

{{figure: profile-row}}

Ben's app asks for user 4821, and gets her name, photo and bio. A screen with a list of people sends all their IDs in one call, and the service reads the rows together.

```sql
-- a screen with three people on it
SELECT user_id, name, photo, bio
FROM profiles
WHERE user_id IN (4821, 977, 30562);
```

The photo is a file, and far bigger than the rest of the profile. In the row, it would slow down every read of her name. So it goes in **object storage**, such as S3: cheap storage for big files, each found by its name. The row keeps only the file's name.

To edit, Priya's app loads her profile into a form. When she taps Save, it sends the whole form back, and the service writes it to her row.

This works for a small app, though one dead disk loses everyone. Before that, there's a problem that needs no scale at all. Priya has two devices, and each can have the form open.

## Step 2: Stop one device undoing another {#changed-fields}

Priya's laptop has the form open, with photo Beach and bio "Student". On her phone, she changes the photo to Graduation. Then the laptop saves a new bio, "Nurse", and sends its whole form. Her photo is Beach again.

{{figure: lost-photo}}

> Think first: The laptop saved a bio and brought back the old photo. What should the laptop have sent?

The laptop never meant to touch the photo. It sent Beach only because Beach was in its form. That's a **lost update**: an edit that is silently undone by a later one that never saw it.

So send only what changed. The laptop sends the bio and nothing else, and the database sets that one column.

```sql
-- the laptop's save, with only the bio in it
UPDATE profiles SET bio = 'Nurse' WHERE user_id = 4821;
```

{{figure: both-kept}}

The service mustn't fill in the rest. Suppose it took the bio, read the whole row, changed it, and wrote the whole row back. Then the same race moves to our server. It writes back the photo it read, and undoes one saved in between.

The same rule covers an old version of the app. It can't wipe a field it has never heard of, if it sends only what changed.

The app must remember what the form held when it opened. But this only works because the two edits touch different fields. Both devices could change the bio.

## Step 3: Settle two edits to the same bio {#version-check}

Both devices show the bio "Nurse". The phone saves "Nurse in Pune". A minute later, the laptop saves "Nurse and runner". Pune is gone, and nobody told Priya.

> Think first: Both devices change the bio. How does the database know the laptop's edit is out of date?

Here are three ways to treat the second save.

| Option | Verdict |
|---|---|
| The last save wins | Breaks: the first edit vanishes, and nobody is told |
| Lock the profile while a form is open | Works at a cost: a laptop that was closed and forgotten blocks her phone until someone times out its lock |
| Refuse an edit that started from an older version | Our pick |

Give each row a version number that goes up by one with every edit. An edit says which version it started from. The database applies it only if the row is still at that version.

```sql
-- the laptop's save, which started from version 7
UPDATE profiles
SET bio = 'Nurse and runner', version = version + 1
WHERE user_id = 4821 AND version = 7;
-- no row changed: someone else got there first
```

The check and the write are one statement. If the service read the version first and wrote after, another edit could land in between.

{{figure: two-bios}}

In {{fig:two-bios}}, the phone's edit turns version 7 into 8. The laptop's edit also starts from 7, so it's refused, and the laptop gets the current profile back. This is **optimistic locking**: let everyone edit, and refuse an edit that started from an older version.

A refusal isn't the end. The app compares three things: the form as it opened, what Priya typed, and the row as it is now.

{{figure: after-refusal}}

Here the bio itself changed, so the laptop shows her both. She joins them into "Nurse in Pune, and runner", and saves from version 8. That makes version 9.

The last case in {{fig:after-refusal}} is a lost reply. The phone's save worked, but the answer never reached it. So it sends the edit again. The row has moved on, so the edit is refused. But the row already has the phone's own bio, so the app knows the first try worked, and stops.

If another device changed the bio in between, Priya is asked to choose, and nothing is lost.

All this costs a second request now and then, and rarely a question. With {{peak_edits}}, both are cheap. Edits are now safe in one database. But that database also answers every read.

## Step 4: Answer far more reads than one database can {#cache}

One database answers about {{db_reads}}, and {{peak_reads}} arrive. {{fig:read-load}} draws the two to scale.

{{figure: read-load@gap}}

> Think first: We get {{peak_reads}}, and one database answers about {{db_reads}}. Most of them ask for the same people. What do we add?

Our own servers are the easy part. They keep nothing, so we run many, behind a load balancer: a front door that picks a server for each request.

The database is harder, because it holds the data. We could copy it, and share the reads. But that takes {{read_copies}} or more, nearly all of them repeating the same lookups.

The same people are read again and again. So keep copies of their profiles in memory, in a **cache**, such as Redis, a store that keeps everything in memory. Our server looks there first. If the profile is there, that's a hit. If it isn't, that's a miss. The server then reads the database, puts a copy in the cache, and answers.

{{figure: cached-read}}

This pattern is **cache-aside**: look in the cache first, and on a miss, read the database and keep a copy. We plan for {{hit_share}} of reads to be hits. Each copy is dropped after {{short_life}}, so a wrong one can't last for ever.

Misses still matter. A screen shows many people, and one miss makes the whole screen wait. Even at that hit share, {{screen_miss}} of screens have at least one. So a database read is part of an ordinary screen, and our {{read_promise}} has to cover it.

Priya's own view works differently. Her app asks for her own profile and settings apart from everyone else's. Those reads skip the cache, which may hold an old copy, and go to the database. Any of her devices shows her edit on its next load, and her form always starts from the current version.

That adds little. People open their own profile or settings about twice a day, which comes to {{own_reads}}.

There are now two copies of Priya's profile, and only one of them hears about her edit. She saves a new photo, Hiking. Ben can go on seeing Graduation for up to {{short_life}}.

## Step 5: Keep an old photo from coming back {#newer-only}

Ben must see the new photo within seconds, not after {{short_life}}. The obvious fix is to delete Priya's cached copy each time she saves. Then the next reader misses, and loads the new row.

> Think first: We delete the cached profile after each save. How can the old photo still come back?

A slow server can bring it back. Ben's server misses, reads Priya's old row just before her save, and then stalls. Priya saves Hiking, and her server deletes the cached copy. Now Ben's server wakes up, and puts Graduation in the cache.

{{figure: late-copy}}

Nothing will correct that copy until it runs out. Deleting twice, a moment apart, catches most slow servers, but not one that is slower still.

The version number from step 3 solves this too. Keep it with the cached copy. After a save, the server puts the new profile in the cache itself, as version 10. And the cache takes a copy only if it's newer than the one it holds.

{{figure: older-refused}}

Ben's server arrives with version 9, and is turned away. While the cache still holds version 10, it doesn't matter who arrives last. Only the version counts.

The comparison and the write must be one step inside the cache. In Redis, that's a short script. Otherwise another copy could slip in between, as in step 3. Getting an old copy out of the cache once the real thing has changed is called **cache invalidation**.

The cost is that every write to the cache carries a version and goes through this check. Two rare gaps are left:

- A server can die after the save and before it updates the cache.
- A cache machine can restart empty just before the slow server arrives. Then nothing is there to refuse version 9.

Each leaves an old photo for up to {{short_life}}. Step 10 closes the first. For the second, a slow server throws its row away: nothing read more than a second ago may go in the cache. That makes the gap tiny, though not zero.

The cache is honest now. But the reads it misses still land on one database.

## Step 6: Spread the profiles over several databases {#split}

Even with the cache, {{miss_reads}} miss it at peak. One database should answer {{db_reads}}. The third bar here is still too tall.

{{figure: read-load@misses}}

> Think first: The cache misses {{miss_reads}}, more than one database should take. How do we share them out, and still find Priya?

Copies of the one database could answer misses. But a copy runs a moment behind, so a miss could load an old profile. And one failure would still stop everyone's edits. So split the people instead.

How do we split them? By ranges of ID, the newest people would share one database, and they're often the most active. So use a hash. It turns any ID into a number that looks random, so neighbours end up far apart.

We use it to pick one of {{partitions}}: slices of the people. A small table says which of our {{databases}} holds each slice, and every server keeps a copy of that table.

{{figure: pick-database}}

Priya's ID lands in partition 37, and partition 37 lives on database C. That's **hash partitioning**: a hash of the ID picks the slice, and so the database, a row lives in. All of her profile is there, so the version check from step 3 works as before.

Why not hash straight to a database? It works until we add a fifth one, and then most people have to move. With partitions, we move a few slices and change the table.

A screen of people asks all the databases it needs at the same time. They all work at once, so it waits for the slowest, not for the sum.

For misses, each database now answers about {{miss_share}} at peak, and a few hundred more for people's own profiles. That's about a third of what it can. We split for the reads. And now one failed database touches a quarter of the people, not everyone.

The cost: anything that isn't "by user ID", such as finding a handle like @priya, has no one place to look. Go deeper comes back to that. And with four machines, a failure is more likely. Database C holds the only saved copy of Priya's profile.

## Step 7: Keep a saved edit when a machine dies {#copies}

Database C saves photo Hiking, and tells Priya "saved". A moment later, its disk fails. There was a copy on another machine, but it was running just behind. It still says Graduation.

{{figure: copied-later}}

> Think first: When may database C tell Priya her photo is saved?

A promise made by one disk dies with that disk. So database C must not answer until another machine has the edit too.

Keep three copies of each database, one in each data center. One of them is the primary, and takes the edits. The other two are standbys, and copy it.

| When does the primary say "saved"? | Verdict |
|---|---|
| At once, and it copies after | Breaks: the last edits die with the primary |
| When both standbys have it | Works at a cost: nothing is lost, but one slow or dead standby stops every save |
| When either standby has it | Our pick |

{{figure: wait-for-one}}

When we say "saved", the edit is on two machines, in two data centers. This is **synchronous replication**: a save counts only once a second machine has it too.

Until a standby has the edit, the primary shows it to nobody. Suppose it did, and Ben's server cached Hiking as version 10. Then the primary dies before any standby has heard. The new primary gives number 10 to Priya's next edit, and the cache refuses it, because it isn't newer.

A repeated save waits too. It hears "saved" only once a standby has the edit.

If the primary dies, we promote a standby. One of them may be behind. But every saved edit reached at least one of the two, and each standby copies the edits in order. So we compare them, and the one further ahead has them all.

{{figure: three-centers}}

{{fig:three-centers}} spreads the primaries out, so that losing a data center takes one or two of them, not all. We do the same for our servers and for the cache: a third in each data center.

The cost is three times the disks, and about {{copy_wait}} more on every save. Edits are rare, so nobody notices.

Saving also needs two of the three copies alive: a primary, and a standby to confirm. If two are gone, saves stop until one returns. A standby left alone may be the one that's behind, and there's nothing to compare it with.

Something still has to decide that a primary is dead. What if it's wrong?

## Step 8: Stop an old primary taking edits {#one-primary}

Replay Priya's save, with a different failure. The primary of database C isn't dead, only frozen for half a minute. We promote a standby.

Then the old primary wakes up. It still believes it's in charge, and it takes Priya's photo. Nobody will ever read the photo from there.

> Think first: A frozen primary wakes up after we've replaced it, and takes an edit. How do we make sure it can't say "saved"?

It could check that it's still in charge before each edit. But it can freeze right after the check. And if the standbys decide between themselves, a broken network could let both take over.

Let one small service decide. The **coordinator** says who is primary for each database. It runs on three machines, one in each data center, and acts only when two of them agree. So one may fail, and a broken network can't leave two sides both deciding. etcd, a small store built for this, is an example.

A primary checks in with the coordinator every few seconds. Each check-in gives it a lease: the right to lead for a few seconds more. If it stays silent until the lease has run out, the coordinator names a new one and tells our servers. From the last word of the old primary to a new one taking edits takes about {{takeover}}.

Each new primary gets a number, one higher than the last. The old primary of C was number 5, and the new one is number 6. Before it takes any edit, the new primary tells the other standby its number, and collects any edit it lacks.

{{figure: old-primary}}

Every edit sent to a standby carries the primary's number. A standby that has seen 6 refuses anything marked 5. Since "saved" needs a standby, the old primary can't say it. That number is a **fencing token**: it goes up with each new primary, so messages from an old one can be refused.

Priya's app gets an error. It keeps the edit, sends it again, and the new primary takes it. The old one finds out it has been replaced. It drops the edit it never confirmed, copies what it missed, and becomes a standby.

Reads need a rule too. A server that hasn't heard of the change may still ask the old primary, and get a row without Priya's latest edit. So a primary reads the row, then checks its lease, and answers only if the lease still holds. A primary that can't reach the coordinator soon stops answering at all.

For those {{takeover}}, people on that database can't save. Their profiles still load, mostly from the cache. One that isn't cached is read from a standby, and so is a person's own view. That may be a moment old, so it isn't put in the cache.

In that time, Priya may not see an edit she has just made. It's the one time we bend that promise.

Edits now survive a machine and a data center. But reads have a problem of their own when a data center goes.

## Step 9: Lose a data center, and keep reads fast {#full-caches}

A third of the cache goes with the data center. So a third of the cached profiles are gone, and all of those reads turn to the databases. That's {{lost_cache_reads}}, and the four primaries can answer {{db_total}}.

> Think first: One data center goes, and a third of the cache with it. The databases get {{lost_cache_reads}}, and can take {{db_total}}. What would you change beforehand?

Won't the cache just fill itself again? It fills from the databases, and they're getting more than twice what they can take. Requests queue, time out, and are sent again. The cache fills far too slowly.

This is a **cold cache**: one that's empty or nearly so, and sends most reads on to the databases.

| Option | Verdict |
|---|---|
| Run enough databases to take it | Works at a cost: more than twice as many, idle on every normal day |
| Send the misses to the standbys too | Breaks: too few copies, and some run behind |
| Turn some reads away until the cache has filled | Works at a cost: people see blank names and photos for minutes |
| Keep a full cache in every data center | Our pick |

Look closer at the standbys, since we already pay for them. With one data center gone, two copies of each database are left. Even if all of them answer reads, that's {{copies_left}}. {{fig:lost-cache}} shows it still doesn't fit.

{{figure: lost-cache}}

There's a second reason. A standby can be a moment behind, and still say Graduation. If that goes into an empty cache, no newer version is there to refuse it. So a normal miss always reads the primary.

So give each data center a full cache of its own, instead of a third of one. A server reads the cache beside it. When a data center goes, the load balancer sends its people to the other two. Their caches have been serving the same popular profiles all along, so reads hardly notice.

{{figure: cache-layout}}

The cost is three times the memory, which is small here. And each cache now loads every profile for itself, so more reads miss. At worst, that's {{three_misses}}, or {{three_share}} on each database. It's about half of what one can take, so it still fits.

A new problem comes with it. A save updates only the cache beside the server that handled it. The other two still hold Priya's old photo.

## Step 10: Tell every cache about an edit {#follow-log}

Priya saved photo Hiking through data center 1. Ben's requests go to data center 2, whose cache still says Graduation. And if her server dies right after the save, no cache is told at all.

> Think first: Priya saves in data center 1. How does the cache in data center 2 find out, even if the server that saved it dies?

Her server could write to all three caches. But if it dies halfway, or one cache is out of reach, that cache is never told. Or copies could live only a few seconds, so old ones soon go. But then most reads of all but the busiest profiles would miss.

The database can't forget. It already writes every edit to a log, a list of changes that only grows. The standbys copy that log. Let the caches follow it too.

In each data center, a small worker that we call the refresher reads the logs of all four databases. It puts each edited profile in its own cache, with its version and without the settings. The cache still takes a copy only if it's newer.

{{figure: log-to-caches}}

Learning about each change by reading the database's own log is called **change data capture**. Four details make it safe:

- The refresher saves its place in the log only after the cache has answered for that edit. If the cache is silent, it tries again. So a crash can repeat an edit, which does no harm, but it can't skip one.
- It reads only edits that are already on two copies, as everyone must since step 7. So no cache shows an edit that a failover undoes.
- The database refuses any change that doesn't raise the version. So even a support tool's fix reaches the caches.
- A cache machine that was cut off has missed edits, so it comes back empty. A profile that moves to another cache machine starts empty there too.

The refresher also writes the profile when the cache didn't hold it. Then a slow server from step 5 can't slip an old one in behind it.

If a refresher hangs, its cache goes stale and still looks fine. So each database adds a tick to its log every second, a tiny entry that says only "still here".

Servers look at the newest tick their cache has seen from each database. If another data center's is newer by more than {{stale_limit}}, the load balancer sends people there until this one has caught up. During a failover the ticks stop everywhere at once, so nobody is moved.

Logs are kept for {{log_days}}. A data center that was away for longer has missed edits it can never read, so it empties its cache. A power cut empties it too, and the log refills only the profiles that were edited.

Send everyone back to an empty cache at once, and up to {{center_reads}} miss. The databases can take {{db_total}}. So people return a few at a time, while the cache fills.

Ben now sees Priya's photo a moment late, usually under a second. And because edits arrive by themselves, copies can live for {{long_life}} instead of {{short_life}}, so far fewer reads miss. That life is the safety net, for the tiny gap left in step 5 and for faults we didn't think of.

That's the final design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three paths run through it. The first is the one we followed: Priya's new photo.

{{figure: flow-edit}}

If her server dies after line 5, nothing is lost. Line 6 is only a shortcut, and the log brings the edit to every cache anyway.

The second path is the busiest. Ben opens a list of people.

{{figure: flow-read}}

The third is the bad day. Data center 3 goes dark, and the primary of database C with it.

{{figure: flow-loss}}

People notice little. Lists and chats carry on. Someone on database C who saves at that moment may see "saving" for about {{takeover}}.

Only two of these stores hold something we can't make again: the databases and the photo files.

{{figure: stores}}

## In the interview {#interview}

Open with the two devices. It shows that you heard "no lost updates". Then let the numbers lead. Here's one plan for 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how fresh, what two devices should do, what must survive |
| 8 | Steps 1 to 3: one row, changed fields, the version check |
| 12 | Steps 4 to 6: the cache, the race that brings an old photo back, the split |
| 10 | Steps 7 and 8: copies, and an old primary |
| 10 | Steps 9 and 10: a lost data center, and caches that follow the log |

Expect a push on one of these. Each is answered under Go deeper.

- What changes with a second region, far away?
- What if one person is read more than one machine can take?
- How many machines is this, and does it meet the time limit?
- How do you find someone by handle?
- How do you add a fifth database?
- What happens when Priya deletes her account?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one edit, and asked at each step where it could vanish.

1. One row per person, and the photo file beside it.
2. A whole form undoes another device's edit, so send only what changed.
3. Two edits of one field: a version number, checked inside the write.
4. Far more reads than one database takes: a cache, which the owner's own view skips.
5. A slow server brings an old copy back: the cache takes only newer versions.
6. The misses are still too many: split the people by a hash of their ID.
7. A disk dies after "saved": wait for one standby first.
8. An old primary wakes up: number the primaries, and refuse the old number.
9. A data center takes its cache with it: a full cache in each.
10. The other caches never hear: follow the database's log.

The version number did three jobs, in steps 3, 5 and 10. If you remember one thing, make it that.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### A second region, far away {#second-region}

Without one, people on another continent wait for every read to cross an ocean. So put a copy of every database there, with a full cache in each data center. The databases' logs feed both, as in step 10.

{{figure: second-region}}

Reads are now near. Edits still need one place that decides, or the version check means nothing. So each person has a home region, and their edits go there from wherever they are. When Priya travels, her saves take a little longer.

Her own view goes to her home region too, because the far copy may not have her edit yet. That's slower on a trip, but every device of hers shows it. The far copies serve everyone else.

Losing the whole home region is a choice to put to your interviewer. If a save waits for the far copy too, no saved edit is lost, but every save crosses the ocean. If it doesn't, the last second or so of edits may go. For profiles, we'd take the second.

### One profile everyone opens {#hot-profile}

A star goes live, and {{star_share}} of all reads are for one profile. That's {{star_reads}}, and all of them go to the one cache machine that holds it. We plan for a machine to answer {{cache_reads}}.

{{figure: hot-profile}}

The full caches from step 9 already help. Each data center takes a third of it, {{star_center}}, and that fits.

With one data center gone, it's {{star_two}}. The same machine also answers its part of all other reads, {{star_rest}}. Together that's {{star_machine}}, which doesn't fit.

So each server also keeps the few busiest profiles in its own memory, for one second. Then it asks the cache for the star once a second. Fans may see an edit a second later, which is inside our promise.

When the star's copy runs out, thousands of requests miss together. Let the first one load it, while the others wait for that answer. That's **request coalescing**.

### How many machines, and where the time goes {#sizing}

Size for the evening peak with one data center gone, not for the average.

**Servers.** One of ours handles about {{server_reads}}. Two data centers must carry everything, so each has {{servers_center}}, counting a spare.

**Cache.** Here memory decides, not speed. To hold every profile, each data center needs {{cache_machines}}, counting a spare. With a data center gone, each of them answers {{cache_load}}, half of what it can.

If one cache machine dies, its profiles go cold. {{dead_cache_reads}} turn to the databases, {{dead_cache_share}} on each. Four databases take that. One alone couldn't.

The cache drops the dead machine from its list within seconds, so the refresher isn't held up by it. The machine comes back empty, so the databases carry that load once more.

**Databases.** With copies that live {{long_life}}, at most about {{long_misses}} miss. One database could answer that. We keep four for the bad days, such as a dead cache machine. And a failover then stops saves for some people, not all.

**Time.** Add up a screen with one miss, at a slow moment.

{{figure: screen-time}}

That's {{slow_screen}}, inside the {{read_promise}} we promised. A server waits {{db_timeout}} for the databases at most. Then it answers with the people it has, and the app asks again for the rest. So even a silent database gives an answer after {{worst_screen}}.

The load balancer must not be the one machine that takes us down. It runs in every data center, and phones try another address when one doesn't answer.

### Unique handles {#handles}

Priya wants to be @priya. Profiles are split by user ID, so no single database can say whether the name is free. Asking all of them, and then saving, leaves a gap for someone else.

So add a second table, split by a hash of the handle. Its key is the handle, and each row says who owns it. All claims for one name reach one database, and only one row can exist.

{{figure: claim-handle}}

Claim first, then point the profile at it. The claim starts as unconfirmed, with a time on it. If our server dies halfway, a cleanup job looks at Priya's row a few minutes later. If her row names the handle, it confirms the claim. If not, it raises the version of her row, with the check from step 3, and then frees the name.

Why raise the version? A server that was only slow may still be about to write the handle to her row. That edit started from the older version, so it's refused, and she has to claim the name again. Otherwise her profile could show a name that someone else now owns.

Freeing and confirming are each one statement, which first checks that the claim hasn't changed.

When she changes her handle, claim the new one first, and free the old one last.

### Adding a fifth database {#fifth-database}

Move whole partitions, one at a time, while people keep reading and saving.

{{figure: move-partition}}

1. Copy the rows of partition 37 to database E. Then follow C's log for that partition, until E is less than a second behind.
2. Database C refuses saves for partition 37. E takes the last few edits.
3. The coordinator changes the table: 37 is on E now. Saves work again.

Saves to that partition fail for about a second, and the app tries again, as it does in a failover. Reads carry on from the caches and from C until the switch.

A server may still hold the old table. So C keeps a note of every partition that left. To any read or edit for one, it answers "ask for the new table". A few days later, the old rows are removed.

The refreshers follow E's log too. Its versions go on from C's, so the caches sort them out as usual.

### Deleting an account {#delete-account}

Suppose we just delete Priya's row. A refresher or a slow server with an old copy could then put her profile back. With no row, there's no version to compare with.

So a delete is an edit. It empties her name, photo, bio and settings, marks the row as deleted, and raises the version. That marker is a **tombstone**. It travels down the log like any edit, and every cache takes it, because its version is higher. The same goes for the far copies.

The rest follows in the background. A job removes her photo files and frees her handle. Backups expire on a schedule, and restoring one replays the deletes made since. The tombstone holds only an ID and a version, so it can stay.

Keep settings away from other people at the source. The service has two calls: one for anyone's public profile, and one for your own. The public call never reads the settings column. And nothing puts settings in the cache.

### Changing a photo safely {#photos}

Upload first, save second. The app puts the file in object storage, and only then saves its name in the row. In the other order, Ben could see a name with no file behind it.

Every photo gets a new name, and a file never changes. So a copy of a photo is never wrong, wherever it's kept. Copies can sit close to readers, in a CDN, which is a network of servers that keep files near people. Each photo is also saved in a few small sizes, since a list needs a tiny one.

Two kinds of files are left behind: uploads that nobody saved, and old photos. A daily job removes files that no profile names. It skips new uploads, so a save that's still on its way keeps its photo. An old photo waits a few days too, since its name can live on in a cache or an open screen.

### Other ways {#other-ways}

**A document store** keeps each profile as one document, such as JSON, in place of a row. New fields are easier to add. The rest of this story stays the same, if the store can check a version and write in one step.

**A store where any copy takes edits** has no primary to lose, so saves carry on through a failure. But two copies can take two edits of the same bio. Many such stores settle it by **last write wins**: the one with the later clock time is kept. Then "Nurse in Pune" vanishes again, as in step 3, and nobody is told.

**Merging edits** works well when they touch different fields. Two bios still need Priya. We gave up some seconds of saving during a failover instead, which is the simpler trade.
