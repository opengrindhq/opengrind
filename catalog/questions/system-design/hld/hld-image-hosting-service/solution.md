## The question {#question}

Dalia is on a train, and her phone keeps losing its signal. She uploads a photo called Heron: a heron standing on her car. She gets a link, and posts it on a forum at 10:00. Soon people all over the world are opening it.

Then she notices that her number plate can be read. She taps "hide". Design the service behind this.

{{figure: question}}

One problem to keep in mind. The link now sits on pages that belong to other people. We can never change it. So when Dalia hides Heron, what exactly has to change?

## What we're building {#scope}

Ask before you design. These answers shape what comes after.

| You ask | They say |
|---|---|
| Can people open a photo without an account? | Yes. Anyone with the link can see it. Only the owner needs an account. |
| Where do the links end up? | Mostly on forum pages and in chats that belong to other people. We can't edit those pages. |
| Do owners get back the exact file they uploaded? | Yes. They can download the original at any time. |
| How is hiding different from deleting? | A hidden photo can be shown again, under the same link. A deleted one is gone for good, files too, within {{erase_days}}. |
| How fast must a hide work? | Within a minute, for anyone who hasn't just loaded the photo. If part of the network can't be reached, an hour at the worst. |
| Do photos expire? | No. A link should work for years. |

So an owner can upload a photo from a bad connection and get a link. Anyone can open that link quickly, anywhere. And the owner can hide the photo, show it again, or delete it.

In an ordinary busy hour we serve {{peak_views}} across all photos, and take {{peak_uploads}}. A viral photo comes on top of that. Once an owner has a link, the photo must survive the loss of a machine or a whole building.

We're not building albums, comments, likes or search. We also won't decide which photos break the rules, though Go deeper covers taking one down.

## The numbers that matter {#numbers}

Four numbers decide this design. They're assumptions, or sums of them, so agree on them with your interviewer.

| Number | What it decides |
|---|---|
| {{upload_seconds}} to send one photo on a weak signal | Longer than the signal lasts, so an upload must survive a drop |
| {{far_load}} to open a photo from an ocean away | Too slow, so copies must sit near viewers |
| {{viral_rps}} for one viral photo | Far more than the store gives out for one file, so a crowd must share one fetch |
| {{year_originals}} of originals after a year | A bill that grows every month, for files almost nobody opens |

{{all-numbers}}

## Step 1: Give a photo a link {#one-link}

Dalia uploads Heron and gets a link. Anyone who has the link sees the photo. Start with the simplest design that does that.

> Think first: What has to be stored so that a link shows Heron, and in what order do we write it?

Two things: the file, and a small row about it. {{fig:file-and-row}} shows both.

{{figure: file-and-row}}

The phone sends the file to our server. The server puts it in **object storage**, such as S3: a store that keeps whole files by name, each on several machines in separate buildings.

Then the server saves a row in a database: the photo's id, its owner, and whether it's shown. The database keeps a second copy of every row in another building, and answers only when both copies are saved. Last, the server answers with the link, which is just the id.

To open the link, a server reads the row, then sends the file.

Could the photo sit inside the database row? It works, at a cost: the database fills with large files it never searches.

The id is long and random. If we numbered photos one, two, three, anyone could walk through all of them by adding one to a link.

The cost is two places to keep in step. We write the file first and the row last. A crash in between leaves a file nobody points at, which is harmless. The other order would leave a link that shows nothing.

This works on good wifi. But the phone sends Heron in one long request, and Dalia is on a train.

## Step 2: Finish an upload on a patchy signal {#pick-up}

Heron takes {{upload_seconds}} to send, and the signal drops about every {{drop_every}}. If the phone starts again each time, it may never finish.

> Think first: The signal drops before Heron has finished sending. How does the phone avoid starting again?

Send the photo in numbered pieces, {{piece_bytes}} each. {{fig:pieces}} shows Heron sent whole, then sent in {{pieces}}, over the same signal.

{{figure: pieces}}

The phone first asks to start, and gets the photo's id. The server saves each piece in a waiting area of the store before it says "got it". After a drop, the phone asks "which do you have?" and sends the next one. This is a **resumable upload**.

Here the signal drops while the fifth piece is on its way. The phone sends that one again, then the rest. The drop cost part of one piece.

Any of our servers can answer that question, because the pieces are in the store. If each server kept the pieces it received, a phone that reconnected to another server would have to start again.

When every piece is in, the phone says "finish". A server joins the pieces and compares them with the phone's checksum, a short code worked out from the file. If they match, it writes the original, then the row. If they don't, the phone hears that the upload was damaged, and sends its pieces again.

If the answer to "finish" is lost, the phone asks again. So the server starts both "which do you have?" and "finish" the same way: it looks for the photo's row. If there is one, the upload is over. The server answers from the row and writes nothing, even a week later, when the pieces are long gone.

Two finishes can also run at the same moment, and both find no row. So the row is saved with one database write that means "only if this id has no row yet". One photo comes out, with one link.

Shrinking the photo on the phone first would also make the upload much shorter. But then the owner could never get the original back.

The cost is several small writes and a join for each photo, in place of one write. Some uploads are never finished, so the store throws away anything left in the waiting area for a day.

Heron is now in the store, exactly as the phone took it. That's not what the world should download.

## Step 3: Make a smaller, cleaner copy for the link {#link-copy}

The original is {{original_bytes}}. And hidden inside the file is the spot where Dalia took it: outside her home. Every forum reader would download both.

> Think first: Should Heron's link send the file Dalia's phone took?

No. A phone writes details into each photo it takes: the place, the time, the kind of phone. These details are called **EXIF**. A link should send only the picture, as {{fig:copies}} shows.

{{figure: copies}}

So at "finish", before the phone gets its link, we make a second file. A resizer, a server that draws images, reads the original. It draws a **link copy**: the same picture, 1,200 pixels wide, about {{display_bytes}}. It writes nothing else into the file, so the details are left behind.

One of those details says which way up the phone was held. So the resizer turns the picture upright first, or some photos would open on their side.

Why one width? A page that shows Heron asks for one fixed address. So we pick one good width that suits most screens. Go deeper shows how one address can still send different files.

We could wait, and make the copy when someone first opens the link. That saves work on photos nobody opens. But the first viewer waits, and that viewer is often a crowd.

The phone is waiting for its link, so the server calls the resizer directly and waits for it. If the resizer dies or is too busy, the phone asks to finish again.

The original stays private. When Dalia wants it back, she signs in, and a server checks that the row names her as the owner. It checks the same before it hides, shows or deletes a photo.

Views need little work and come in huge numbers. Uploads are few and heavy. So we split our servers, and each kind grows by itself: **image servers** answer links, and **upload servers** take everything an owner does.

The cost is about a second more before the link appears, for every photo, even one that nobody opens. And every view still comes to our one region, wherever the viewer is.

## Step 4: Load quickly on the other side of the world {#near-viewers}

At 10:05, Kenji opens the forum page in Osaka. Our servers are in Europe. Each trip there and back takes {{far_rtt}}, and opening a photo takes several trips.

> Think first: Kenji is in Osaka and our servers are in Europe. How does Heron open quickly for him?

First his browser connects. Then the photo arrives in bursts, a trip for each, and a new connection starts with small ones.

In all it takes {{far_load}}, and nearly all of that is distance. More servers in Europe wouldn't help.

So keep copies near the viewers. A **cache** is a store that keeps copies of things people ask for. A **CDN** is a rented network of caches, here in {{cities}}.

{{figure: far-and-near}}

Kenji's browser asks the cache in Osaka. If Osaka has Heron, it answers at once. The same trips now cross only the city, and take {{near_load}}. If Osaka doesn't have it, it asks our image server, sends Kenji the photo, and keeps a copy for the next person.

Heron's picture never changes: a new photo gets a new id. So a copy can't go out of date, and for now we let each city keep its copy for a year.

We could run our own servers on three continents instead. That's still far from many people, and three sets of machines to look after.

The CDN has a price too. We pay for every byte it sends. The first person in each city still waits for the long trip. And our photos now sit on machines we don't run, which will matter soon.

Osaka's copy helps only once it's there. What if a crowd arrives first?

## Step 5: Survive a crowd that arrives at once {#share-a-fetch}

At 10:15 a big chat app shows Heron to everyone at once: {{viral_rps}}, spread over the world. Few cities have a copy yet, so nearly all of those requests come to us. The store gives out one file only {{file_reads}}.

> Think first: Over a hundred people in Lima ask for Heron before Lima has a copy. What should the caches there do?

A city's first fetch takes about {{first_fetch}}. Before it lands, {{city_rush}} arrive in Lima alone, all for the same file.

{{figure: crowd@no-copy}}

So let one request fetch, and let the rest wait for it. The first request in Lima that finds no copy goes to get Heron. Everyone else is held, and gets the same answer when it lands.

This is **request coalescing**. A CDN can do it, but often only if you turn it on.

We do it twice. Every city asks a **shield**, one more cache in front of our image servers. The shield holds requests in the same way. So at most {{cities}} send one fetch each, and about one reaches us.

{{figure: crowd@share-a-fetch}}

| Option | Verdict |
|---|---|
| Add image servers, and copies of the file in the store | Works at a cost: it holds until the next, bigger crowd, and stands idle in between |
| Send viral photos to every city ahead of time | Breaks: nobody knows which photo it will be |
| One fetch for each city, then one for all cities | Our pick |

Now many people depend on one fetch, so it needs a limit. The whole answer must arrive within {{fetch_limit}}. If it doesn't, the cache throws away whatever came, and never keeps it. Then one of the waiting requests tries.

Nobody is held for longer than {{hold_limit}}. After that they get an error, and the page shows a broken picture. Reloading the page asks again.

That's the cost. When a fetch is slow, everyone waits, and when it fails, it fails for all of them. A city with no copy also makes one extra stop, at the shield.

Heron is now copied in cities all over the world. Then Dalia looks at the photo again.

## Step 6: Put an end time on every copy {#copies-end}

At 10:20 Dalia sees her number plate, and hides Heron. Our row now says "hidden". But Osaka has a copy that's good for a year, so Osaka never asks us. Kenji still sees it.

> Think first: Dalia hides Heron, and our database says so. Why can Kenji still see it, and what would stop that?

No copy may live without checking back. The row decides whether a photo is shown. A copy only borrows that decision, for {{copy_life}}. That's its **time to live**.

{{figure: copy-clock@copies-end}}

Osaka's copy was made at 10:05, so it's good until 11:05, as {{fig:copy-clock}} shows. Osaka goes on showing Heron for 45 minutes after the hide. Then it has to ask, and it stops.

Each answer from our image server says how long it's good for, counted from the moment the server read the row. The shield, the cities and the browsers pass on only the time that's left. So a copy ends at the same moment, however many caches it went through.

Many CDNs can go on sending an ended copy while they can't reach us. We turn that off.

{{figure: recheck}}

When the time runs out, the city asks: is it still good? The image server reads the row in the main database, never in an extra copy kept for reading, which can be a moment behind.

If Heron is still shown, the server sends a tiny "no change", and the city keeps the picture it has. If Heron is hidden, it sends a small grey picture that says the photo isn't available.

| Option | Verdict |
|---|---|
| Ask our row before every view | Breaks: every view waits for the long trip again, which the CDN was there to remove |
| Move the photo to a new address | Breaks: the old address still works in every city, and Dalia can't edit the pages that hold it |
| End every copy after {{copy_life}}, then ask | Our pick |

The cost is a slower view now and then: in each city, the first one after a copy ends waits for the long trip.

A browser that has already shown Heron also keeps its own copy, for up to {{browser_life}} and never past the copy's end. And a person who saved the photo has it for good. No design can take that back.

Every copy now ends by itself, even if everything else fails. But we promised a minute, not an hour.

## Step 7: Hide a photo within a minute {#tell-cities}

Waiting for copies to end takes up to {{copy_life}}. We promised {{hide_promise}}.

> Think first: Copies end within {{copy_life}}, but we promised a minute. What do we do when Dalia taps hide?

Tell the cities. A **purge** is a message to the CDN: drop every copy of this photo. The CDN passes it to the shield and to every city, and confirms it within about {{purge_spread}}. The next request finds no copy, asks our row, and gets the grey picture.

{{figure: copy-clock@tell-cities}}

The order matters. The upload server changes the row first, then sends the purge. The other way round, a city that asked in between would hear "still shown", and keep Heron again.

We could end every copy after a minute instead, and send no purges. But then a photo opened every ten minutes in Osaka would make its viewer wait for Europe every time. All of that would help only the few photos that are ever hidden.

The one-hour end time still earns its place. If a purge can't reach a city, that city stops by itself within {{copy_life}}.

The cost is one message to every city for each hide, and hides are rare next to views. The weak spot is somewhere else. Changing the row and sending the purge are two separate acts, and a server can die between them.

## Step 8: Don't lose a purge when a server dies {#save-the-job}

Dalia taps hide. The server saves "hidden", then dies before it sends the purge. The row is right, yet every city still shows Heron. And nothing remembers that a purge is owed.

> Think first: The server that takes Dalia's hide dies right after changing the row. How does the purge still get sent?

Write the purge down with the hide. The database can change two tables in one write, called a transaction: both changes are saved, or neither is. So the write that changes the row also saves a job, "purge Heron", in a jobs table. {{fig:hide-write}} shows the hide saved alone, and then with its job.

{{figure: hide-write}}

This is a **transactional outbox**. A purge worker, a server that only does these jobs, reads the table. It repeats each purge until the CDN confirms it. Repeating does no harm, because a purge only ever means "ask again".

A worker can die too. So it takes each job on a **lease**: the job is its own for a short time, and it must keep asking for more. If it dies, the lease runs out and another worker carries on.

| Option | Verdict |
|---|---|
| Have the phone send the hide again if it hears nothing | Works at a cost: it helps while the app is open, but Dalia may have put the phone away |
| Put a message on a queue, a waiting line for workers, after saving the row | Breaks: it's still two acts, and a server that dies between them leaves no message |
| Save the hide and its purge job together, and retry the job | Our pick |

The cost is a table of jobs, and workers to watch. If a job is still unfinished after a minute, someone is alerted, and Dalia's app goes on saying "still hiding". After {{copy_life}} the job can stop, because every copy has ended by itself.

Now every hide is followed by a purge that every city confirms. Yet a second after the CDN says Heron is gone, Nairobi has it again.

## Step 9: Catch a copy that lands late {#late-copy}

At 10:19:59, someone in Nairobi opens Heron for the first time there. Nairobi asks the shield, over a slow link. Dalia hides Heron a second later, and a second after that every city has dropped its copy.

Then, at 10:20:02, Nairobi's old answer lands. Nairobi keeps it for the rest of its hour.

{{figure: late@one-purge}}

> Think first: Every city confirmed it dropped Heron, and then Nairobi has it again. How, and what stops it?

This is a **race condition**: the result depends on which of two things finishes first. The purge arrived while the fetch was still running, so there was no copy to drop yet.

A second purge straight away won't help. A slow fetch can land after that one too. We need to purge again once every old fetch must be over.

We can't see those fetches, but step 5 gave them a limit. An answer that isn't whole within {{fetch_limit}} is thrown away. So {{fetch_limit}} after a purge, every fetch that began before it has either landed or been dropped.

{{figure: late@late-copy}}

So the job goes on after its first purge.

1. Once the first purge is confirmed, it waits {{fetch_limit}}. Any fetch the shield had started before the hide has now landed or been dropped.
2. It purges the shield again. From here on, no city can get an old copy.
3. Once that is confirmed, it waits {{fetch_limit}} more, for cities that were still fetching from the shield.
4. It purges the cities again, and the job is done.

The shield has to go before the cities. Otherwise a city we had just cleared could fill up again from the shield's old copy.

Each wait starts only when the purge before it is confirmed. So a purge that had to be repeated delays the job, but breaks nothing. On a normal day each purge is confirmed within about {{purge_spread}}. So the whole job takes about {{hide_done}}, and leaves over half the minute for repeats.

The cost is three purges for each hide. And a late copy like Nairobi's can be on show for a few seconds before the last one.

Heron is gone from every city. But the forum page still asks for it, and so does the crowd.

## Step 10: Hide a photo while the crowd is watching {#keep-the-no}

The link is still on every page, so the crowd still asks: {{viral_rps}}. We just emptied every city. Our database is sized for {{record_reads}}.

> Think first: Heron is hidden, and the crowd is still asking for it. What do we let Lima keep?

It's tempting to say "nothing", so that a hidden photo is always checked fresh. But a cache can only share an answer it's allowed to keep. If "hidden" may not be kept, nobody can share it, and every request comes to our database. Then photos that have nothing to do with Heron stop loading.

So let the cities keep the "no" as well. The grey picture may be kept for {{hidden_life}}, in a browser too. This is **negative caching**: keeping the answer "there's nothing here".

{{figure: crowd@keep-the-no}}

The crowd in Lima shares one grey picture, just as it shared Heron. Each time the grey picture ends, the shield asks us once. Our database sees a few reads a minute.

Why not keep it for {{copy_life}}, like a photo? Our database would see even fewer reads. But if a purge went missing, a photo would stay grey that long after its owner shows it again.

What if Dalia changes her mind and shows Heron again? The same machinery runs. One write sets the row to "shown", only if the photo isn't deleted, and saves a purge job. The purge clears the grey picture.

The cost is small: in a city that missed that purge, Heron stays grey for up to {{hidden_life}} more.

Heron is hidden, but its files are all still in our store. That evening, Dalia decides she wants it gone.

## Step 11: Delete a photo for good {#erase}

Hiding only changed a row. The original and the link copy are still in our store, and Dalia has asked us to delete them.

> Think first: How is deleting Heron different from hiding it, and what do we keep afterwards?

A delete is a hide that can't be undone, followed by an erase. One write sets the row to "deleted" and saves two jobs. The purge job runs just as before, so Heron disappears as fast as it does for a hide.

The erase job removes every file whose name starts with Heron's id: the original, the link copy, any pieces. It repeats until none are left. A day later it looks once more, in case a finish that began before the delete wrote a file late.

{{figure: what-is-left}}

The row stays, but only its id and the word "deleted". That's a **tombstone**.

It's there for a phone that lost its last answer. Say Dalia's old phone wakes up next week and tries to finish the upload. The server looks for the row before anything else, as in step 2, and finds the tombstone. The phone hears "deleted", and no file is written.

With no row, the id would look new, and Heron would come back.

Removing the files first would be wrong. The cities would still show Heron, and a crash halfway would leave a row that says "shown" with nothing behind it.

The cost is a small row for every deleted photo, for good. And "gone" isn't instant. After we erase a file, the store still holds it for some days, so that we can undo our own mistakes. That's why we promise {{erase_days}}.

Everything we were asked for now works. What's left is the bill.

## Step 12: Pay less for files nobody opens {#cold-originals}

A year of originals is {{year_originals}}, and the pile only grows. Links never send originals, so almost none of those bytes are ever read.

> Think first: The storage bill grows every month. Which files would you make slower or dearer to read, and which never?

Put each file where its readers are. A store offers more than one **storage class**: a price level, from fast and dear to slow and cheap. A cold class is cheap to keep, but charges for every read.

An original is large, and only its owner may open it, mostly in the first days. So after {{cold_after}}, a rule in the store moves it to a cold class. The link copies stay in the fast class. They're a small part of the bill, and any old link can wake up any day.

{{figure: storage-bill}}

{{fig:storage-bill}} shows a month's bill after a year of photos. Storage falls from about {{bill_fast}} to {{bill_cold}}.

The third bar is where we pay for speed. The CDN answers {{views_day}} a day. That's {{month_delivery}} to send each month, for about {{bill_cdn}}. It's now twice the storage bill, so Go deeper looks there next.

So this is our trade. We pay for speed on the small files the world sees, and save on the large ones it never does.

| Option | Verdict |
|---|---|
| Throw originals away once the link copy is made | Breaks: owners were promised their own file back |
| Move everything old to the cold class | Works at a cost: each read is charged, and link copies are a small part of the bill |
| An archive class for originals, cheaper still | Works at a cost: an owner who wants an old original waits hours for it |
| Move only originals, after {{cold_after}} | Our pick |

The cost is a fee each time an owner downloads an old original. Cold classes also bill each file for a minimum time. So we go on paying for an original that's deleted soon after it moves.

## The final design {#final}

Here's the whole system. The owner's calls come in through the upload servers. Views are answered in the cities, and only a miss comes to us.

{{figure: map}}

The first of its three flows is an upload.

{{figure: flow-upload}}

The second is a view in a city with no copy. When the city has one, only the first and last lines happen.

{{figure: flow-view}}

The third is a hide. "Show again" runs the same flow, and so does a delete, with an erase job beside the purge.

{{figure: flow-hide}}

{{figure: stores}}

The row is the only place that decides whether a photo is shown. {{fig:stores}} shows what each part keeps. Every copy outside our own store borrows that decision, and has an end.

## In the interview {#interview}

Spend your time on the link and its copies. Most candidates reach the CDN, and stop before the hide. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: who opens links, where they live, hide against delete, how fast |
| 10 | Steps 1 to 3: the file and the row, pieces, the link copy |
| 10 | Steps 4 and 5: the CDN, and the crowd |
| 15 | Steps 6 to 10: the end time, the purge, the late copy, the grey picture |
| 5 | Steps 11 and 12: the delete, and the bill |

Expect a push on one of these. Each is answered under Go deeper.

- Why don't phones send straight to the store?
- How do you send a newer image format?
- What if the file isn't really a photo?
- Your region goes dark. What still works?
- Where else would you trade cost for speed?

What each level should show:

{{levels}}

## Recap {#recap}

The first half of the design makes copies, because that's where speed comes from. The second half takes them back.

1. A link is an id. Behind it are one file and one row, and the row decides.
2. A bad signal: numbered pieces, and a finish that's safe to repeat.
3. A file that says too much: a smaller copy with only the picture.
4. Distance and crowds: copies in many cities, and one fetch for everyone waiting.
5. A hide: an end time on every copy, and a purge that can't be forgotten.
6. A late copy and a watching crowd: purge again after a wait, and keep the "no" for a short time.
7. A delete: a hide, an erase, and a tombstone.
8. The bill: old originals go cold, and link copies stay fast.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### Phones that send straight to the store {#straight-to-store}

Our servers carry every uploaded byte, {{peak_in}} a second at peak. A handful of servers can do that. At a hundred times the size, we'd avoid it.

The upload server would then hand the phone a **signed link** for each piece: an address in the store, with an end time and a seal the store can check. The phone sends its pieces there, and our servers only see "start" and "finish".

Two things change. Many stores set a smallest piece of several megabytes, larger than ours. On Dalia's signal, a piece that big may never fit between two drops.

And we no longer see the bytes arrive. So "finish" has to ask the store which pieces it holds, then check the size, the checksum and the file type before anything else happens.

### One address, many screens {#many-screens}

A forum page asks for one address, but browsers differ. A newer image format, such as AVIF, can be much smaller than JPEG for the same picture. Each browser says in its request which formats it can read.

{{figure: formats}}

So the resizer can make the link copy in two formats, and the city picks one by what the browser says. The city keeps both, side by side, under the same address. A purge must drop both, so we purge by photo and never by file.

Our own app can ask for more, such as a tiny copy for a list of photos. It knows the size it wants, so the size goes in the address. We allow only a short list of sizes. Otherwise someone could ask for thousands of widths and keep the resizers busy.

### A file that isn't really a photo {#hostile-file}

The resizer opens files that strangers send. Some of them will be built to break it.

A **decompression bomb** is a small file that unpacks into billions of pixels, far too big for memory. So the resizer first reads the width and height the file claims, and refuses a photo over a fixed size. It stops if the picture turns out larger.

Other files attack bugs in the image code itself. So each resize runs in its own closed box. It can read one original and write one copy, with a limit on time and memory. If the box dies, only that upload fails.

We also serve photos from a web address of their own, apart from the app. If a file ever slips through as a web page, it can't read anyone's sign-in.

The photos can be real and still be an attack: one account that uploads without end. So "start" counts each account's photos and bytes for the day. Past a limit, it gives out no id, and the app says to try again tomorrow.

### Taking down a photo that breaks the rules {#takedown}

Someone reports Heron, and a reviewer agrees. The takedown is the same hide, with a different person's hand on it. It needs its own state, "taken down", because the owner must not be able to undo it with "show again". The one write that shows a photo checks for that state too.

Then we stop the same file coming back. An exact copy is easy to catch: keep the checksum of every file we took down, and compare at "finish".

A photo that was cropped or saved again gets past that. For those, compare a fingerprint of the picture itself, which changes little when the photo does. It can be wrong, so a person should look at a match.

### Photos only some people may see {#only-some}

Dalia hid Heron, but her own app should still show it to her. So her app doesn't use the public link. It signs in, and an upload server checks the row's owner and sends the file with a note that no cache may keep it.

To share with a few friends, we could give them a signed link that ends after a day. A city can check the seal and the end time by itself.

But a signed link suits a private message, not a forum. Once it ends, the page that holds it shows a broken picture for good.

### Our region goes dark {#region-dark}

Say our one region loses power at 14:00. {{fig:region-dark}} shows what a viewer in Osaka gets.

{{figure: region-dark}}

A photo Osaka has already kept opens until its copy ends. After that, Osaka can't read the row, so it can't know whether the photo was hidden. We told the CDN never to send an ended copy, so viewers get an error. Sending the old copy would keep the site up longer, but it might be a photo its owner took back.

Uploads wait on the phone. A hide can't be saved either, so the app says so and keeps trying.

To do better, we need a second region with the files and the rows. A hide or a delete must be saved in both regions before we confirm it. If the second one lagged behind, it would show a hidden photo after we switched. That adds a trip between the regions to every hide, and roughly doubles the storage bill.

If the two regions can't reach each other, a hide has to wait, and Dalia sees "still hiding".

### Where else to trade cost for speed {#more-trades}

After step 12, the CDN is the largest bill. {{fig:trades}} lists the main ways to spend less on it and on resizing.

{{figure: trades}}

Start with newer image formats. No viewer waits longer, and the price is one more resize for each photo.

Fewer cities is next. CDNs charge more in some parts of the world, so dropping the dearest ones helps. But a viewer there gets the long trip back.

Longer-lived copies save little, because asking "is it still good?" sends almost no bytes.

Then there's the site that uses us as its free image store. Browsers usually say which site a photo is shown on, so we can limit how many views one site may take. We limit rather than refuse, because links on other people's pages are the point of the service.

### What breaks first, and what to watch {#breaks-first}

- **Purge jobs get old.** A stuck job is a hidden photo still on show. Watch the age of the oldest unfinished job, and wake someone at a minute. The end time covers us for the rest of the hour.
- **Too many views reach our database.** It's sized for {{record_reads}}, and we get {{peak_views}} in an ordinary busy hour. So the cities must answer more than two views in three. Watch that share, and add read capacity before it gets close.
- **The shield is down.** Cities skip it and ask our image servers directly. That's still one fetch for each city, so at most {{cities}} reach us for one photo. Purges still reach the cities. Each job stays open until the shield is back, and has dropped its copies too.
- **The CDN is down.** We can't answer the whole world from one region. Keep a second CDN ready, and send it a small share of views all the time, so we know it works. It must also get every purge.
- **The rows outgrow one database.** Split them by photo id, which every link carries. Split the jobs table the same way, so a hide and its job still share one write. An owner's list of photos needs a second table, split by owner.
- **A restored backup brings back deleted photos.** A backup from last week still says that Heron is shown. So keep a separate list of hides and deletes, and apply it again before a restored database answers anyone.
