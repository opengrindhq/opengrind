## The question {#question}

Think of the store on your phone where you get your apps. Developers upload them. Millions of people search for them, install them and update them, often on a weak link. And every build, meaning one version of an app packed for installing, must be checked before anyone sees it.

{{figure: question}}

We'll follow one build from a laptop to a phone. Lena makes Trailmap, a hiking map, and she has just finished version 7. Omar wants it. He lives in a mountain village, where the link is slow and keeps dropping.

A third person wants something else. Rook makes Flashy, a torch app, and he'll try to cheat at every door we build.

Here's one problem to keep in mind. Flashy passes every check we have, and three weeks later it turns bad on {{flashy_phones}}. What can we still do? Step 12 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Can people install apps from anywhere else? | Not our concern. On our store, every file must be one we checked. |
| Phones only, or computers too? | Both. A computer is one more kind of device, with a file of its own. Our store is built into its system, as on a phone. |
| How long may a review take? | A small update from a known developer, within the hour. Anything a person must read, within two days. |
| How weak is a weak link? | {{weak_link}}, and it drops every couple of minutes. |
| An app turns out to be harmful after release. What must we do? | Stop new installs at once, and switch it off on the phones that have it. |

So a build goes live only after it's checked. People search a catalog of {{apps}} and find ones worth having. A phone installs an app and keeps it up to date, even on a weak link. And a harmful app can be stopped, and switched off where it's already installed.

We're not building payments, or the writing of reviews and star ratings, though we'll use the rating. We also leave out ads and personal recommendations.

## The numbers that matter {#numbers}

Three numbers decide this design.

Developers upload {{builds_day}}. That decides whether people can check every build, or only some.

Phones start {{downloads_day}}, installs and updates together. At the evening peak, that needs {{peak_rate}}. It decides where downloads are sent from.

And a full upload is {{app_mb}}, for Trailmap and on average. That decides how much we must cut before a weak link can carry it.

{{all-numbers}}

## Step 1: Publish an app and install it {#one-store}

Lena has built Trailmap 7, and Omar wants it on his phone. Start with the least that gets it there.

> Think first: What's the least we need so Lena can publish an app and Omar can install it?

We need an app server, a database, and a place for big files. That place is **object storage**: cheap storage for big files, each under a name. Cloud companies rent it out, S3 for one. A server can hand out a link that lets someone upload or download one file for a short time.

1. Lena's laptop tells the app server it has Trailmap 7. The app server hands back a link to one place in storage.
2. The laptop uploads the file straight to storage.
3. The app server saves a row: Trailmap, version 7, and where its file is.
4. Omar's phone asks for the apps, and he picks Trailmap.
5. The app server hands the phone a link, and the phone downloads the file from storage.

```sql
INSERT INTO versions (app, version, file_at)
VALUES ('Trailmap', 7, 'uploads/trailmap-7');
```

The big file never passes through the app server, which only handles small rows.

Kept in the database instead, every download would go through it.

The cost of this design is trust. Whatever a developer uploads is live the same second, and Rook can upload too.

## Step 2: Check each build before anyone sees it {#check-first}

Rook uploads Flashy, a torch that blinks when a friend calls. When it opens, it copies your contacts to his server. In our first design, it's live at once.

> Think first: Rook's torch app copies your contacts. How do we stop it reaching a phone?

Give every version a state. It starts as uploaded, and becomes live only after it's checked. The store shows and sends live versions, and nothing else.

{{figure: build-states@check-first}}

Checking takes about {{check_min}}, too long for the upload to wait. So the app server puts a job on a queue: a waiting line that workers take jobs from. Our workers here are called checkers.

A checker does two things. It scans the file for bad code we already know. Then it runs the app in a **sandbox**, a sealed test machine where the app can do no harm. It taps through the app, and records what the app reads and where it sends it.

{{figure: torch-run}}

{{fig:torch-run}} shows Flashy's turn. It asks for contacts, to know which callers are friends, so reading them is fair. But it also sends them to an address, and nothing a torch does explains that. Flashy is refused, and Rook is told why.

Only a passing result moves a version on. A check that crashes or runs out of time isn't a pass.

We could go live first, and take the app down if it fails. But everyone who installed it in those minutes has already lost their contacts.

The cost is a wait for every release. Until Trailmap 7 passes, the store still offers Trailmap 6.

A machine finds only what it's told to look for. An app that copies a bank's look, or hides its purpose, needs a person to judge it.

## Step 3: Send only the risky builds to people {#send-to-people}

A person needs about {{review_min}} for a build. With {{builds_day}}, reading them all takes {{reviewers_all}} on duty every day. That includes {{spare}} spare, or the line would never shrink after a busy day.

> Think first: {{builds_day}} arrive, and a person needs {{review_min}} for one. Who should look at what?

| Option | Verdict |
|---|---|
| A person checks every build | Works at a cost: {{reviewers_all}} on duty, and a one-line fix waits as long as a new app |
| Machines only | Breaks: a copy of a bank's app does nothing a scan calls bad |
| Machines check everything, and people read the risky tenth | Our pick |

So the machine decides how closely to look. Each build gets a **risk score**, a number worked out from plain facts:

- Is the developer new, or the app?
- Has this developer been refused before?
- Does the build ask for a new permission, such as reading contacts?
- How much of the code changed?
- Did a check find something odd?

A low score is approved on the checks alone, within the hour. A high score waits for a person. So does every new app, whatever its score. In all, about {{risky_share}} of builds reach a person, which takes {{reviewers_risky}} on duty.

{{figure: review-load}}

{{fig:who-looks}} follows two builds. Trailmap 7 comes from a developer of four years, asks for nothing new, and changes little. It's live within the hour.

Rook's second Flashy keeps the contacts on the phone, so it passes the checks. But he's a new developer with a new app, refused once already, so a person reads it.

{{figure: who-looks}}

A few low-score builds, picked at random, also go to a person. Without them, we'd never learn what the score misses.

{{figure: build-states@send-to-people}}

This is where we trade safety for speed, and we should say so. We'll let a few bad updates past, so good ones aren't held for days. In return, later steps must keep each mistake small.

One gap is left. We approve a row in a table. Nothing yet ties that row to the bytes a phone receives.

## Step 4: Prove the phone gets the checked file {#same-file}

Rook sends a clean Flashy, and a person approves it. His upload link still works, so he puts another file in the same place. The row still says approved.

> Think first: The review said yes to Flashy. How does Omar's phone know its file is the one that was reviewed?

{{figure: swap@by-name}}

> Know first: a file's **hash** is a short code worked out from its bytes. Change one byte, and the code changes. Nobody knows how to make a second file with the same code.

Three fixes come to mind.

| Option | Verdict |
|---|---|
| Turn off the upload link after approval | Breaks: a leaked key, a bug or one of our own staff can still write to our storage, and the phone checks nothing |
| Send files over an encrypted connection | Breaks: it protects the trip, not the file. A file swapped in storage arrives safely, and wrong |
| Name the file by its hash, and sign the approved hash | Our pick |

We store each file under its hash, and write that hash in the row. So a reviewer approves those exact bytes, not a name.

The phone still has to know that the hash it's given is ours. A hash kept beside the file proves nothing, since whoever swaps the file can swap the hash too.

That's what **code signing** is for. We hold a secret key, and every phone is built with a matching public key that can only check our work. A separate worker, the signer, reads each approved row. It signs three things together: the app, the version and the hash.

{{figure: phone-checks}}

Before it installs, the phone checks the signature. Then it works out the hash of the file it received, and compares. {{fig:swap}} shows Rook's second file again.

{{figure: swap@by-hash}}

Wherever the file is swapped, it has the wrong hash, and the phone won't install it.

The cost is a key we must guard above all else. It lives in the signer's secure hardware and never leaves it, and the signer signs only approved rows. Someone who can forge an approval would still win, so every approval records who gave it. A leaked key must also be replaceable, and Go deeper shows how.

One hole is left. An app could download new code next week and run it, and nobody would have checked that code. So the store's rules ban it. The checks refuse apps that do it, and the phone runs only signed code where it can. An app's own server can still tell checked code what to do, and step 12 meets exactly that.

Trailmap 7 is live and signed. Now Omar has to find it among {{apps}}.

## Step 5: Find an app by its words {#find-by-words}

Omar types "hiking maps". Trailmap's listing says "maps for every hike".

> Think first: Omar searches for "hiking maps", and the listing says "maps for every hike". How do we find it quickly?

The obvious query reads the listings of all {{apps}}, and still misses Trailmap. The exact text "hiking maps" isn't in there.

```sql
SELECT app FROM listings
WHERE description LIKE '%hiking maps%';
```

Build an **inverted index** instead: for each word, the list of apps that use it. Cut each word to its stem first, the part its forms share. So "hiking" and "hike" share one list, and "maps" and "map" share another. A search looks up its words, and keeps the apps that are on every list.

{{figure: word-lists}}

"Hiking maps" reads two short lists and finds three apps. It never touches Flashy.

The index is a copy. An index job reads the rows that changed, and updates the index within a minute. So a removed app could still turn up in a search for a minute.

The database has the last word. Before the app server shows a page of results, it asks the database which of those few apps are live, and drops the rest.

The cost is that second copy. It's only {{index_gb}}, so it fits on one machine. We run a few whole copies, for load and for a lost machine.

Hundreds of apps can match two common words. Omar reads the first few.

## Step 6: Put the apps people keep first {#rank-by-kept}

Three apps match, and something must come first. Rook has a second app, MapBlast. Last month he bought 900,000 installs for it, so by installs it comes first. Nearly everyone removes it within days.

> Think first: MapBlast has the most installs, and most of them were bought. What should decide who comes first?

Rank by something harder to buy: **retention**, the share of people who still have the app a week later.

Our store is built into the phone's system, so we can know this. Once a day, each phone reports which of our apps it still has, and which ones crashed. It also says when it installed each one.

That's far too much writing for our database. So the app server adds each report to a log, a file that only grows at the end. A job adds the log up into counts for each app and version: how many installed it, still had it a week later, or saw a crash. Once a day, the index job turns those counts into one share for each app, and puts it in the index.

{{figure: kept@as-it-is}}

By that share, MapBlast falls to last. But look at who's first in {{fig:kept}}. PeakNotes is new, with 12 installs, and all 12 kept it. A perfect share from 12 people tells us very little.

So pull small counts towards the average. Say 30 people in 100 keep a typical app. Then we add 1,000 pretend installs to every app, with 300 of them kept.

- Trailmap: 24,300 kept of 41,000, or 59%.
- PeakNotes: 312 kept of 1,012, or 31%.
- MapBlast: 36,300 kept of 901,000, or 4%.

{{figure: kept@by-kept}}

Trailmap comes first. PeakNotes gets about the average until it has more installs.

A search now has two parts. It takes the few hundred apps that match the words best. Then it orders those by how well they match and how many people keep them, and an app with a poor rating or many crashes moves down.

The cost: the order is up to a day old. And a patient cheat can keep fake installs for a week. Cheating costs more now, but it isn't impossible.

Omar sees Trailmap first, and taps Install. So do people all over the world, all evening.

## Step 7: Send files from nearby {#send-from-nearby}

At the evening peak, downloads need {{peak_rate}}. One server sends about {{server_rate}}, and ours are far from most phones.

> Think first: Downloads peak at {{peak_rate}}, to phones everywhere. Where should the files come from?

{{figure: send-load}}

| Option | Verdict |
|---|---|
| More servers in our own data center | Works at a cost: hundreds of them for the evening peak, and still far from most phones |
| Phones pass files to each other | Works at a cost: the phone can still check the file, but it spends strangers' data and battery |
| A CDN | Our pick |

A **CDN** is a company's servers in many cities, which keep copies of our files near the people who want them. The phone asks the nearest one, as {{fig:near-copy}} shows.

{{figure: near-copy}}

The first phone in a region waits while the CDN server fetches the file from our storage. Everyone after gets the copy.

Our files suit this well. A file is named by its hash, so it never changes, and a copy can't be out of date. A new version is a new name.

And we don't have to trust those servers. The phone checks the signed hash, whoever sends the file. That's step 4 paying off.

The cost: we pay for every byte the CDN sends. The size of a download is now a bill as well as a wait.

The nearby server is fast. The last stretch, to Omar's village, isn't.

## Step 8: Send each phone only its own parts {#one-file-per-kind}

Trailmap 7 is {{app_mb}}. On {{weak_link}}, that takes {{whole_wait}}. More than half of it is for other phones.

> Think first: On Omar's link, {{app_mb}} takes {{whole_wait}}. What in there does his phone not need?

Phones have different chips, and each chip needs its own code. They have different screens, and each size needs its own pictures. Lena uploads one **app bundle**, a single upload that holds the parts for every kind.

A new worker, the builder, cuts the bundle into one smaller file for each kind of phone. The phone says what kind it is, and gets that file.

{{figure: cut-kinds}}

Three chips and four screen sizes make {{file_kinds}}. A computer is one more kind, with files of its own.

{{figure: what-travels@one-file-per-kind}}

Omar's phone needs {{phone_mb}} in place of {{app_mb}}. So he waits {{phone_wait}} in place of {{whole_wait}}. If other apps shrink as much, the evening peak falls from {{peak_rate}} to {{cut_rate}}. That's still over a hundred servers, so the CDN stays, with a smaller bill.

The builder cuts before the checks run, not after. If it cut an approved upload, the smaller files would have no approved hash, and phones would refuse them. This way the checks look at the very files phones will get, and the row holds a signed hash for each one.

So a build now waits in two queues. The app server puts it on a new one, for the builder. Once the files are cut, the builder puts a job on the checkers' queue.

It costs work for every build: {{file_kinds}} to cut, scan and store. Every file is scanned, and the sandbox runs one for each chip. All of that happens side by side, so a build still takes about {{check_min}}. A reviewer reads it once.

The CDN holds more files, each asked for less often. So more requests go back to our storage. The builder now opens files nobody has checked, so it runs sealed off, as the checkers do.

That's still {{phone_wait}} of download, and Omar's link rarely stays up that long.

## Step 9: Carry on after the link drops {#carry-on}

The download needs {{phone_wait}}. Omar's link drops every {{drop_every}}. If each drop starts it again, it never finishes.

> Think first: The download needs {{phone_wait}}, and the link drops every {{drop_every}}. How does it ever finish?

{{figure: drops@start-again}}

Each stretch brings {{got_mb}}, and starting again throws them away. So keep what arrived, and ask only for the rest. That's a **range request**: "send this file from this byte on".

```text
GET /files/9f2c41d8
Range: bytes=15000000-
```

{{figure: drops@carry-on}}

Now the first {{got_mb}} are kept. When the link is back, the phone asks for the file from there on. The last {{rest_mb}} arrive before the next drop.

The second half may come from a different CDN server. That's safe: both hold the same bytes, or the check at the end fails.

When the last byte is in, the phone works out the hash of the whole file. Only then does it install, in one move. A half-finished file never opens as an app.

| Option | Verdict |
|---|---|
| Start again | Breaks: the link drops before the end every time |
| Cut the file into pieces, each with its own hash | Works at a cost: one bad piece is sent again, not the whole file, but there's a list of hashes to sign and keep |
| Ask for the rest of the same file | Our pick |

Pieces are worth it for desktop apps and games of many gigabytes.

The cost: a wrong byte is only found at the end, and then the whole file is sent again. The phone also needs room for the part it's keeping.

Omar has Trailmap 7. But Lena releases a new version every two weeks. Does he wait {{phone_wait}} every time?

## Step 10: Update by sending only what changed {#send-changes}

Lena fixes two screens, and uploads Trailmap 8. Omar's phone would fetch {{phone_mb}} again, for about {{patch_mb}} of changes.

> Think first: Version 8 changes {{patch_mb}} of a {{phone_mb}} file that Omar already has. What should we send him?

Send the difference. When version 8 is approved, the builder compares its file with version 7's. It makes a patch, a small file that turns 7 into 8. Updating this way is a **delta update**.

The phone already reports once a day which apps it has. Now the report gets an answer, so we'll call it the daily question.

```json
{
  "phone_says": {"app": "Trailmap", "version": 7},
  "we_answer": {
    "version": 8,
    "hash": "4b1de07a", "signature": "signed by the store",
    "patch_from_7": "c07e95b3"
  }
}
```

The phone downloads the patch, and applies it to its own copy of version 7. Then it works out the hash of the result.

{{figure: make-new}}

If that's version 8's signed hash, it installs. If the patch was damaged, or made for another version, the hash is wrong, and the phone fetches the whole file. So a patch needs no trust of its own. What counts is the file it makes.

How far back should patches go?

| Option | Verdict |
|---|---|
| Send the whole file each time | Works at a cost: {{phone_wait}} on Omar's link, and a CDN bill for bytes the phone already has |
| A patch from every old version | Works at a cost: the list grows with every release, mostly for versions almost nobody has |
| Patches from the last {{old_versions}}, and the whole file for the rest | Our pick |

{{figure: what-travels@send-changes}}

Omar's phone fetches {{patch_mb}} in place of {{phone_mb}}. That's {{patch_wait}} on his link, in place of {{phone_wait}}. If the link drops, it carries on as before.

The cost is more work for the builder. {{file_kinds}} and {{old_versions}} make {{patches}} for each new version. For an app with few users, that work isn't repaid, so it gets no patches and sends the whole file.

Within a day of going live, version 8 is on nearly every phone that has Trailmap. If the checks missed something, so is the mistake.

## Step 11: Release an update to a few phones first {#few-first}

Trailmap 8 passes every check, then crashes on some phones. Within a day, it would be on nearly all of Trailmap's {{app_phones}}.

> Think first: Version 8 passed every check and still crashes on some phones. How do we keep that small?

Testing for longer would hold up every good update. And a test lab lacks most of the phones people really have. So let real phones test it, a few at first. That's a **staged rollout**.

The daily answer offers version 8 to {{first_share}} of phones, then to a tenth, then to everyone. There are {{hold}} of watching before each step up.

{{figure: share-by-day}}

To choose who goes first, hash the phone's id together with the version, and turn the result into a number from 0 to 99. One number in a hundred is {{first_share}}, so at first only phones that get 0 are in. At a tenth, it's 0 to 9.

So a phone always gets the same answer, and each new version tries a different group first.

A health watcher compares phones on 8 with phones still on 7, over the same hours. It reads the counts from step 6, and looks at crashes and failed starts. A crash can't wait for the daily question, so the phone reports it within the hour, and the counts are added up every hour.

If 8 is worse, the rollout stops by itself. A step up needs a fresh "healthy" verdict, from enough phones. So if the watcher dies or the reports stop, the share stays where it is.

Is {{first_share}} enough? Here it's {{first_phones}}. On a normal day, about one phone in a hundred sees a crash: {{usual_crashes}}. With version 8 it's five in a hundred, or {{new_crashes}}.

{{figure: two-groups}}

Nobody could take {{fig:two-groups}} for luck. A rare fault won't show this early: one phone in ten thousand is about two of these.

A new install still gets 7 until the rollout ends. So version 8 stops at the first small group, and everyone else never sees it.

Phones already on 8 are another matter. Phones refuse an older version, since it may not be able to open the data that 8 has changed.

So Lena fixes the crash and sends version 9. Phones on 8 are offered it as soon as it's live, and everyone else gets it in stages. Until then, theirs keeps crashing.

The cost is time. A good update takes {{rollout}} to reach everyone. And an app with few users has too few phones to learn from, so its updates go to everyone at once.

This catches what breaks loudly. An app that steals quietly looks healthy. And a new app like Flashy has no older version to compare with.

## Step 12: Switch off a bad app on every phone {#take-back}

Now the problem from the start. The Flashy we approved kept contacts on the phone. After three weeks, Rook's server gives it a word, and it starts sending them out. By then it's on {{flashy_phones}}.

> Think first: Flashy passed every check, and three weeks later it turned bad on {{flashy_phones}}. What can we still do?

{{figure: three-weeks}}

A stricter review wouldn't have helped. On the day it was checked, Flashy did nothing wrong. Taking it out of the store stops new installs, but it keeps running on every phone that has it.

So we need a **kill switch**: a way to turn an app off on phones that already have it. Ours is a signed list of removed apps, and every phone keeps a copy.

The phone's system stops an app on the list. It won't run it again, not even in the background. It tells the owner why, and offers to delete it.

People report Flashy, and after two days a reviewer has seen it send contacts. Two people must agree to remove it, because a mistake here switches off a good app everywhere. Then one change marks it removed.

{{figure: build-states@take-back}}

The app server stops giving it out, and search drops it. The signer signs the new list, the only other thing it may sign besides approved files.

Phones pick the list up with the daily question. But that could take {{check_every}}, and Flashy is sending contacts now. So we also push a short message, "ask now", over the message channel built into the phone's system.

A phone that installs an app also signs up for messages about it. So the push reaches only the phones with Flashy. We spread it over a few minutes, so they don't all ask at once.

But app servers answer from memory, which can be a minute old. A phone could get the old list, and not ask again for {{check_every}}. So every list has a number, and the push names the new one. A phone that gets a lower number asks again each minute until it has the right list.

{{figure: switch-off}}

Phones that are online act within minutes. But a message can be lost, or a phone be off. So the push is only for speed, and the daily question makes sure.

Old copies of Flashy may stay on the CDN. They do no harm, because a phone installs only what the app server's answer names. Everything else Rook has published is hidden and checked again.

The cost: this limits the harm, and doesn't undo it. Contacts already sent are gone. And a phone that can't reach us keeps running Flashy until it can.

So no single part keeps a bad app out. Each catches some of what the last let past.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. The first is a normal build on its way to live.

{{figure: flow-publish}}

The second is Omar finding an app and installing it.

{{figure: flow-install}}

The third is the daily question.

{{figure: flow-update}}

Here's what each part stores.

{{figure: stores}}

The database and the files are what we can't lose. The index can be built again from the database and the counts. Losing the log costs a few days of counting, and no app.

## In the interview {#interview}

Spend your time where the interviewer will push: how a build is checked, how a phone knows it got that build, and what you do when a check was wrong. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how long a review may take, how weak the link is, what happens to a harmful app |
| 9 | Steps 1 to 3: publish, check, and who reads what |
| 6 | Step 4: tying the approval to the bytes |
| 7 | Steps 5 and 6: search, then ranking |
| 10 | Steps 7 to 10: a small, steady download, then patches |
| 8 | Steps 11 and 12: a few phones first, and switching an app off |

Say the trade between speed and safety out loud, at step 3.

Expect one of these. Go deeper answers each.

- A checker crashes halfway. What happens to the build?
- Uploads double before a holiday. What do developers see?
- Someone steals Lena's password. Can they ship an update?
- Our signing key leaks. What now?
- Every phone asks once a day. What does that take?
- You learn of a new kind of bad code. What about apps already live?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one build down the road from Lena's laptop to Omar's phone, and fixed what stopped it.

1. A small row and a big file, kept apart.
2. A state for every version, and a check before live.
3. People for the risky builds, and machines for all of them.
4. A signed hash, so the phone installs only what we approved.
5. An index of words, and an order based on what people keep.
6. Copies near every phone, and a smaller file for each kind.
7. A download that carries on, and updates that send only the change.
8. A few phones first, and a switch for what gets past.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### A checker crashes, hangs or comes back late {#stuck-check}

A checker holds its job on a **lease**: it's the checker's for {{lease}}, twice what a check usually takes. If the checker says nothing by then, the queue gives the job to another one. The builder's queue works the same way.

{{figure: late-checker}}

The first checker may only have been slow, and come back with an answer. So each try has a number, and the row names the current one. In {{fig:late-checker}}, the late answer names an old try, so the database doesn't save it. The comparison and the save are one step, so nothing can slip in between.

After three tries, a person looks. An app that crashes every sandbox may be doing it on purpose.

One more gap: the app server saves the row first, then puts the job on the queue. If it crashes in between, the build would wait for ever.

So a small job looks every few minutes for rows that have sat in one state too long, and queues them again. A build checked twice does no harm.

### When the review line grows {#review-line}

Suppose uploads double for the working week before a holiday, and the number of reviewers doesn't. Usually {{risky_day}} reach people, who can read {{read_day}}. Now {{busy_day}} arrive.

{{figure: review-week}}

After {{busy_days}}, {{left_over}} are waiting. The last of them waits about {{left_days}}, and we promised two. After that, only the spare reviewers shorten the line, so it takes about {{clear_days}} to clear.

The spare covers a bad day, not such a week. So we plan ahead, and borrow {{borrowed}} from other work. Within one level of risk, the oldest build goes first, so nothing waits for ever. The developer sees how long the line is before uploading.

We never approve a build because its time ran out. That would tell Rook when to upload.

One kind of build may jump the line, and skip the slow rollout too: a fix for a hole that is being used to harm people now. It still goes through the checks.

### A stolen developer account {#stolen-account}

Someone guesses Lena's password and uploads a Trailmap that steals. It's an old account with a good name, so the score would be low.

A password alone shouldn't be enough. Lena signs each upload with a key of her own, kept on her machine. We record the matching public key with her first version.

When an upload arrives, the store checks her signature before the builder touches it. A wrong key stops it there.

Her signature stops at our door, because the builder cuts new files. From there on, it's our signature that phones check.

Signing in also takes a second step, such as a code from her phone. A new laptop or a new country raises the score, so a person reads the next build. If Lena loses her key, a person confirms who she is before a new one is recorded. Otherwise "I lost my key" becomes the way in.

### Our signing key leaks {#leaked-key}

Whoever holds our key can sign anything, and every phone trusts it. If phones know only that key, we can't even replace it.

So put a second key above it, the root key. Phones are built with the root's public half. The secret half stays offline in a safe, and signs one thing: a numbered note that says which signing key is good now.

When the signing key leaks, we make a new one, and the root signs a new note. The signer signs every live file again. The files themselves don't change. Phones get the note with a push or the daily question, and from then on refuse the old key and any older note.

Until then, a phone still trusts the leaked key. But the thief must also get a file to it, and phones ask only our app servers what to install.

### Fake installs, and a fair chance for new apps {#fake-installs}

Rook can still rent phones that install MapBlast and keep it for a week. So count only installs from phones that can prove they're real. The phone's hardware holds a key that answers for it, and software pretending to be a phone doesn't have one.

Rented phones also behave alike. The same group installs and rates the same apps in the same hour. Find such groups and stop counting them, without telling the cheat which phones gave them away.

New apps have the opposite problem. PeakNotes gets the average share, so it sits in the middle of the page, where few people see it. Keep one or two places near the top for new apps, and rotate them. Then a good one can earn a share of its own.

### Why a small change can make a big patch {#patch-size}

App files are compressed. In {{fig:packed-patch}}, one letter changes, "pine" to "line". Unpacked, one word is different. Compressed, the bytes from there on are new, or have moved.

{{figure: packed-patch}}

So the builder works out a patch on the unpacked contents. The phone unpacks its copy of version 7, applies the patch, and packs the result again with the same settings. It must end up with the very same bytes as version 8's file, since that's the file whose hash we signed.

If it doesn't, the phone fetches the whole file, which is slower but safe.

Sometimes everything changes, as when Lena redraws all her maps. Then the patch is no smaller than the file, and we don't offer one.

### Every phone asks once a day {#daily-question}

There are {{phones}}, and each asks once in {{check_every}}. At the peak, that's {{questions_rate}}. If one app server answers {{answers_rate}}, we run {{app_servers}}, so half of them can be lost and the rest still cope.

That's for this question alone. Installs and updates add at most {{ask_rate}}, and searches come on top, so we'd run more.

The question is also the daily report. At about {{report_kb}} each, a day of them is {{reports_day}}. The log is split over several machines by the phone's id, and kept for a week. After that, only the counts stay. A report sent twice names the same phone and day, so it's counted once.

Most answers need no database. The latest version of each app, its hashes and its share of phones fit in each app server's memory. They're refreshed every minute, from read-only copies of the database.

The main copy takes only the small writes: uploads, approvals and removals. If it's lost, a copy that was kept fully up to date takes over, so an approval or a removal isn't forgotten.

Each phone picks its own time of day at random. If they all asked at midnight, the whole day's questions would arrive in minutes. After an outage, a phone waits a random while before it tries again, and longer each time.

When nobody answers, the phone's apps still open. Updates wait, and the phone keeps the last removed list it had.

The list's number and its date are signed too. A phone never accepts a lower number than it has. So an attacker who controls Omar's link can't pass off an old list as new. They can only block it, and after a few days without a fresh list, the phone warns him.

### Checking old apps again {#check-again}

After Flashy, we know a new trick to look for: code that waits for a word from a server before it touches contacts. So apps that are already live must be checked again.

There are {{apps}}. Suppose we keep enough spare checkers for one more normal day's builds, {{builds_day}}. A full pass then takes {{recheck_days}}.

So order matters. Rook's other apps come first, then those on the most phones, and those that may read something private. New builds still jump ahead of all of these.

This never finds them all. An app that waits for a word shows nothing until the word comes. So reports from people, and the switch in step 12, stay part of the design.
