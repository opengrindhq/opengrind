## The question {#question}

People upload photos to us, and people all over the world look at them, on every size of screen. Design the service that keeps each photo safe, makes it fit each screen, and sends it quickly. It must keep working when a whole region, all our machines in one part of the world, goes dark.

{{figure: question}}

Here's one problem to keep in mind. Tala, a photographer in Naples, uploads a photo called Storm. Her phone says "saved" at 10:05:00. One second later, every server we own in Europe goes dark.

Where is Storm? Steps 7 and 8 answer it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many uploads and views? | About {{uploads_day}} and {{views_day}} a day. |
| How big is a photo? | About {{original_bytes}} as it leaves the phone. Screens run from thumbnails to wide desktop pages. |
| What does "saved" promise? | That the photo survives losing any one region, whenever it happens. If we can't promise that yet, don't say it. |
| What does losing a region look like? | Every server and disk we have in one part of the world goes dark at once, perhaps for hours. We run three regions. |
| How fast must a picture arrive? | In tens of milliseconds when someone nearby has looked at it already. In under a second when nobody has. |
| And during an outage? | The first pictures may be slow, or a little soft. None may be missing or wrong, and uploads must still work. |
| Can a photo be changed? | An edit is a new photo with a new address. The old one can be deleted. |

So the service takes a photo, and says "saved" only when the photo can survive losing a region. It shows each photo at a size that fits the screen, quickly, anywhere in the world. And it keeps doing all of that with one region dark.

We're not building albums, search, video or private photos. Other services hold our addresses and show them.

## The numbers that matter {#numbers}

Four numbers shape this design. Each comes back in the step it decides.

| Number | What it decides |
|---|---|
| {{peak_views}} at peak | Nearly all views must be answered near the viewer, before they reach our servers. |
| {{original_bytes}} for a photo as uploaded | A screen should never get the original, only a size that fits it. |
| {{peak_uploads}} at peak | A copy that runs even seconds behind is thousands of photos behind. |
| {{copy_year}} for one more copy of a year's originals | Only what can't be made again is worth keeping twice. |

{{all-numbers}}

## Step 1: Store a photo and show it {#store-one}

On Monday, Tala uploads a photo called Lighthouse. Anyone with its address should be able to see it.

> Think first: What's the least we need so Tala can upload a photo and anyone can open it?

Start in one region, Europe. A region is a group of our data centers in one part of the world. We need two stores, because a photo is two kinds of thing.

The photo itself is a big file. It goes to **object storage**, a store that keeps whole files by name. It keeps each file on several machines in separate buildings, so one dead disk or one fire loses nothing.

What we know about the photo is small: its id, its owner, and where its bytes are. That's a record, one row in a database. Keeping the photos in the database too would fill it with bytes it never searches.

An upload server saves the bytes, then the record, and only then answers "saved". The order matters. If the server crashes after the bytes, we have a file nobody can see, and the phone sends the photo again. If the record came first, a crash would leave an address that opens nothing.

An image server answers the views. It finds the photo by the id in the address, and sends the file.

It works. But every view sends the photo exactly as it was uploaded, however small the screen.

## Step 2: Send each screen a size that fits {#right-size}

Lighthouse is {{original_bytes}}. Ren opens it in Tokyo, on a phone whose screen is 1,170 pixels across. A copy that wide is about {{phone_bytes}}. He downloads the rest and never sees it.

{{figure: screen-bytes}}

> Think first: Ren's phone is 1,170 pixels across. What should we send it, and who decides?

| Option | Verdict |
|---|---|
| One medium size for everyone | Breaks: blurred on a desktop page, and still far too heavy for a thumbnail |
| Any width a screen asks for | Works at a cost: every fit is perfect, but one photo can turn into thousands of files, few of them asked for twice |
| A short list of widths | Our pick |

The list is 200, 400, 800, 1200, 1600 and 2400 pixels. The app or the page knows how wide its space is. It asks for the smallest width that fills it, so Ren's phone asks for 1200, as {{fig:widths}} shows.

{{figure: widths}}

Each width comes as a WebP, a newer kind of image file that's small for its quality. It also comes as a JPEG, the older kind, for browsers that can't read WebP.

One width in one kind of file is a **variant**. We'll just say a size. So a photo has {{sizes_each}}.

The address names all of it, such as `lighthouse/1200.webp`. The server refuses a width that isn't on the list, so nobody can make us work by asking for odd ones. It never sends the original, which can carry the place where the photo was taken.

A screen between two widths downloads a little more than it needs. That's a small price for a short list.

For now, the upload server makes every size before it answers. So Tala waits for {{sizes_each}} before her phone says "saved".

## Step 3: Make a size when it's first asked for {#on-ask}

Tala is waiting for work that may never be used. Making every size of every photo is {{made_ahead_day}}. Say people only ever ask for about {{asked_each}} of each photo. Then {{asked_day}} would do.

{{figure: sizes-made}}

> Think first: Making all {{sizes_each}} of every photo is {{made_ahead_day}}. When should a size be made?

| Option | Verdict |
|---|---|
| Every size, before "saved" | Works at a cost: Tala waits, and a server that crashes on her photo fails the whole upload |
| Every size, after "saved", in the background | Works at a cost: nobody waits, but most of the files are never opened. A fine choice for a smaller service |
| Each size, the first time someone asks | Our pick |

So we make nothing at upload. When Ren asks for `lighthouse/1200.webp`, the image server looks in a second store, the size store. The file isn't there, so it asks a resizer, a server that makes sizes.

The resizer reads the original, makes this one size, and sends it back for Ren. Then it saves the file under that name. The next viewer gets the saved one, as {{fig:first-ask}} shows.

{{figure: first-ask}}

This works because of one fact, and the rest of the design leans on it. A size can always be made again from the original. The original can't be made from anything. So the sizes are **derived data**: data that can be made again from something else we keep.

The two now get different care. A size nobody has opened for months can be deleted. The original stays until its owner deletes it.

The cost falls on the first person to ask for a size. They wait while it's made, which takes at most {{resize_slow}} in all but the slowest 1%. And a photo gets most of its first views in the minutes after it's uploaded, when no size exists yet.

## Step 4: Have the common sizes ready early {#head-start}

Tala's followers open Lighthouse seconds after she uploads it. Nearly all of them are on phones, and want the same two widths: 400 for the small picture in a list, and 1200 for the whole screen. The first to ask for each one waits. That's true of every new photo.

> Think first: Everyone opens a new photo in its first minutes, mostly on phones. How do we spare them the wait without making every size?

Give the common widths a head start. Once a photo is saved, the upload server puts a job on a **message queue**, a list of jobs that other machines take from. A resize worker takes the job, and makes widths 400 and 1200 as WebP, under the same names step 3 would use. Tala's phone has already heard "saved".

{{figure: head-start-line}}

What if something goes wrong?

- A worker dies halfway. A job leaves the queue only once its files are stored, so another worker gets it.
- Two workers do the same job. They write the same files under the same names.
- A job is lost altogether. Then step 3 makes the size when someone asks.

So the queue only makes things faster, and nothing depends on it.

It costs {{head_day}}, whether anyone opens them or not. And the workers need machines of their own, so a pile of jobs can't slow down a viewer who is waiting for a resizer.

Lighthouse is now ready before most people ask for it. But Ren is in Tokyo, and every byte is in Europe.

## Step 5: Answer from near the viewer {#nearby}

Distance is now most of Ren's wait. Tokyo to Europe and back takes {{far_rtt}}.

First the phone and the server connect and agree on secret keys, which takes two of those trips. Asking for the photo takes a third. So his first byte comes after {{far_first}}.

> Think first: Ren waits {{far_first}} for the first byte. Where should the answer come from, and how long may that place keep it?

More image servers in Europe won't help. They can answer more people, but each still waits for the distance. The copy has to be near Ren.

So we rent a **CDN**, a network of caches in cities around the world. A cache keeps copies of files that were asked for, ready to send again. Ours has a site in each of {{edge_sites}}. From the site in Tokyo, the same three trips take {{near_first}}.

{{figure: first-byte}}

If the Tokyo site holds `lighthouse/1200.webp`, it answers. If it doesn't, it asks our image server, keeps the file, and answers.

What makes images so easy to keep is their names. A name stands for one photo, one width and one kind of file. An edit gets a new name. So a copy never goes out of date, and a city may keep it for a year without asking us.

Say the cities answer {{edge_hit}} of views. Then of {{peak_views}} at peak, only {{misses}} reach us.

Those still travel, but not as slowly as before. A site keeps a connection to Europe open, so it needs one round trip there, not three. Even a size that must first be made starts within {{new_far}}, under the second we promised.

The CDN is a bill for every byte it sends. And a deleted photo must now be removed from every city, since no copy runs out for a year. Go deeper takes that up.

A popular photo is answered nearby. The dangerous moment is just before that, when no city has it yet.

## Step 6: Make a size once when thousands ask {#one-make}

A news site puts Lighthouse across its front page at width 2400, a size nobody has asked for yet. {{rush_rps}} want it at once. Until the first copy is made, everyone else finds nothing, and asks for one too.

> Think first: {{rush_rps}} want a size that doesn't exist yet. What should reach the resizer?

If the file takes {{resize_slow}} to make, {{rush_makes}} arrive before it's there. Each would start the same resize, as {{fig:front-page}} shows. A cache is no help until it holds the file. More resizers would make the same file many times over, and keep one.

{{figure: front-page@everyone}}

So let the first request do the work, and let the others wait for its answer. That's **request coalescing**, and it happens twice.

{{figure: front-page@one-each}}

In each city, the CDN site sends us one request and holds the rest. That still leaves up to one from each of {{edge_sites}}.

So in front of our image servers we put a shield, a layer of cache that every city asks. It has many servers, and each file belongs to one of them. Every city works out which one from the file's name, by the same rule, so they all meet at the same server. It passes on one request, and normally one resizer makes one file.

If that shield server dies, the rule gives its files to the next one. That one starts without them, so a file being made just then may be made once more.

What if that resizer dies? The shield gives each try {{wait_max}}, over twice what a resize takes. Then it lets one more request try, and everyone keeps waiting.

After {{wait_limit}} in all, it answers "not yet", and the page shows a plain box and asks again. No cache may keep that answer.

The first resizer may only have been slow, and then the file is made twice. That's wasted work and nothing worse: both write the same file under the same name.

The cost is one more stop for every view a city can't answer. And one slow resize now holds up everyone waiting for it.

Lighthouse is on every screen. But everything we own is still in Europe. Remember the problem from the start.

## Step 7: Keep the bytes in two regions before "saved" {#two-regions}

On Friday, Tala's phone says Storm is saved at 10:05:00. Europe goes dark at 10:05:01. Say we copy photos to America in the background, {{copy_lag}} behind. Then Storm never left, as {{fig:storm-later}} shows.

{{figure: storm-later}}

Storm isn't alone. At peak, {{lost_photos}} that people were told are saved can't be reached. If Europe's disks are destroyed, they're gone.

> Think first: Storm was called saved one second before Europe went dark. What must already have happened by then?

| Option | Verdict |
|---|---|
| Copies in three buildings of one region | Breaks: they survive a fire, and we're losing the whole region |
| Copy to a second region in the background | Breaks: every photo saved in the last {{copy_lag}} goes dark with Europe |
| Wait for all three regions | Breaks: with one dark, nobody can upload |
| Wait for any two of the three | Our pick |

So we change what "saved" waits for. While Storm arrives, the upload server passes its bytes to Europe's store and to America's, side by side. It answers only when both have the whole file on disk.

It also checks that both have the right file. The phone sends a checksum, a short number worked out from the photo's bytes, and each store's copy must give the same one. Answering only once another copy has the data on disk is **synchronous replication**.

{{figure: storm-first}}

If America makes no progress for {{second_wait}}, the upload server sends the photo to Asia: any two of the three will do. If Europe can reach neither, it doesn't say "saved", and the phone keeps the photo.

Only the original gets this care. No size has to cross before "saved", because any size can be made again.

What does it cost? Each upload waits about one more round trip between regions, {{region_rtt}}. That's little beside the {{upload_send}} the phone takes to send the photo. The larger cost is {{copy_year}} more a year, paid for as traffic between regions and then as storage.

Storm's bytes are safe in America. But the record that says it exists, and whose it is, was only in Europe.

## Step 8: Keep the photo's record safe too {#safe-record}

America has Storm's bytes, but nothing there says that Storm exists, or that it's Tala's. To everyone, it's gone.

{{figure: records-kept@europe-only}}

> Think first: America holds Storm's bytes. What else must it have before anyone can see Storm, and how do we make sure it does?

It needs the record, and before "saved". Copying records in the background would lose the last few seconds of them. We could write the owner beside the bytes, and rebuild the records from the files. That works at a cost: until every file has been read, saved photos are missing.

Records are tiny, so keep each one in all three regions, and count a write as done when two have it. Two of three is a **quorum**: enough of the copies that any two groups of them share one.

One copy is the leader. It takes each write, sends it to the other two, and waits for the first to answer.

When the leader's region goes dark, the two that are left compare notes. At least one of them has every finished write. Writes are numbered in order, so they can see which of them has the latest, and that one becomes the leader. So nothing finished is lost.

{{figure: records-kept@two-of-three}}

The order from step 1 stays: bytes in two regions, then the record in two regions, then "saved". The record also names the regions that hold the original.

Does one leader take every write? It could take {{peak_uploads}}. But {{uploads_day}} a day add a record each, so the records are split by photo id into many parts. Each part has its own three copies and its own leader.

The cost is one more round trip between regions before "saved", and two when the leader is in another region from the upload. And when a leader's region goes dark, its records can't be written for about {{elect_s}}, while a new leader is chosen. Views only read, so they carry on.

Everything called saved is now safe. But Tala had a second photo on its way.

## Step 9: Finish an upload the outage cut off {#send-again}

Ferry was half sent when Europe went dark, and Tala's phone has heard nothing. Perhaps the bytes never arrived. Perhaps Ferry was saved, and only the answer was lost. If the phone sends it again, she may get it twice, and if it doesn't, she may lose it.

> Think first: Tala's phone sent Ferry and heard nothing back. What should it do, and how do we avoid saving it twice?

Tala can't decide for us, because she can't know either. So make sending again always safe.

Before the first byte, the phone picks a long random id for Ferry, which becomes the photo's id. It keeps the photo until it hears "saved". The id is an **idempotency key**: however often a request with it arrives, it counts once.

After {{retry_after}} with no progress, the phone sends Ferry again:

1. It sends the same photo, with the same id, to the next region on its list: America.
2. America saves the bytes there and in Asia, under a name for this try.
3. It adds the record only if no record has that id. Records are split by id, so every try for Ferry reaches the same leader. The leader checks and writes as one step, so two tries can't both win.
4. If a record is there with the same checksum, Ferry was already saved. America answers "saved", and drops the extra bytes.

If the checksum differs, it's another photo under a used id, and we refuse it. {{fig:ferry}} walks through the three moments Europe could go dark.

{{figure: ferry}}

In all three, Tala ends with one Ferry. The cost is some litter. A try that never finished leaves bytes behind, and a daily job clears them. And an app that's closed mid-upload must pick the photo up again when it opens.

Uploads now get through an outage. What about everyone who is just looking?

## Step 10: Serve every photo with a region dark {#dark-region}

The cities still answer for the images they hold. But a reader in Paris opens Lighthouse at width 1600, which Paris doesn't hold. The Paris site asks Europe, and nothing comes back.

> Think first: A city asks Europe for a size it doesn't hold, and Europe is dark. Who can answer, and what do they need to have?

Let every region answer for every photo. Each runs every part we've added: upload servers, a job queue and its workers, a shield, image servers, resizers and a size store. It already has the records.

Any region can find a photo's record, fetch the original from a live region, and make the size. Each keeps the sizes it makes, so a size is now made once in each region that's asked for it.

On a normal day, a city asks the nearest region, so Tokyo now asks Asia. If no answer comes within {{failover_s}}, it asks the next region. That's **failover**.

{{figure: paris}}

Why {{failover_s}}? A healthy region always answers sooner, because its shield says "not yet" after {{wait_limit}}. So a longer silence is trouble, not a slow resize.

Most viewers never feel that wait. After a few failures in a row, a city sends its requests straight to the next region. It only tries Europe now and then, to see if it's back. The cities near Europe are shared between America and Asia.

On a normal day, the promise of a second holds. A size nobody has made, from an original in another region, starts within {{slow_miss}}.

The cost is room we don't use. Say three regions share the load evenly. Each takes {{region_misses}}, and with one dark, the other two take {{dark_misses}}. We add a fifth for a lost machine, so each is built for {{region_takes}}.

{{figure: region-load}}

We could keep one region as a spare that wakes when another fails. But it sits idle, and nobody knows whether it works until the day it must.

That counts requests. Europe also held sizes that the other two regions never made.

## Step 11: Keep two sizes ready in a second region {#two-sizes}

On a normal day, most requests find their size already made. A region makes {{region_resizes}}, and its resizers can make {{resize_capacity}}.

Now Europe's viewers ask America and Asia for sizes that only Europe had made. Say {{lost_share}} of the requests that come over need a size made. Then each region has to make {{rush_bare}}.

{{figure: resize-rush@bare}}

> Think first: Sizes can always be made again. With Europe dark, each region must make {{rush_bare}} and can make {{resize_capacity}}. Which sizes are worth keeping twice?

| Option | Verdict |
|---|---|
| Every size, in every region | Works at a cost: we store and send each one three times, all year, for the few hours it helps |
| None, and enough resizers for the worst day | Works at a cost: most of them sit idle on every other day |
| Only the two common sizes, in a second region | Our pick |

Step 4 already makes widths 400 and 1200 for every photo. So when a worker has made them, it stores them in both regions that hold the original, and only then drops the job. They're made once and copied, so there's no extra resizing. We keep those two files as long as the photo.

What if one of the two regions is dark? The worker stores the copy it can, and the job stays on the queue. It's tried again later, with a longer wait each time.

With Europe dark, a live region finds them in its own store, or in the other one's. The record says where. Say half of the missing sizes are one of these two. Then the extra work is cut in half, and each region makes {{rush_left}}.

A photo saved just before the outage may have neither, because its job went dark with Europe. Storm is one of those. Step 3 makes its sizes when someone asks.

The cost is {{common_year}} a year, for both copies of the two sizes. That's small beside the {{copy_year}} for just the second copy of the originals.

{{figure: keep-costs}}

It helps, but {{rush_left}} is still more than a region can make.

## Step 12: Send the closest size when resizers are full {#closest-size}

The resizers in America are full, and requests keep coming.

{{figure: resize-rush@kept}}

> Think first: America must make {{rush_left}} and can make {{resize_capacity}}. The resizers are full. What does Paris get?

Suppose the extra requests wait in line. In {{line_full_s}}, the line is longer than the {{wait_limit}} a shield waits. From then on, nearly every new size turns into a plain box. New resizers will help later, but machines take minutes to start.

So limit the work, and send something close. Each resizer runs a fixed number of jobs at once. It takes a new one only while the line ahead is short enough to finish in time.

When they're all full, the image server sends the closest width already made, a wider one if there is one. It looks in its own region's store, then in the other live one's.

The reader in Paris asked for 1600, and only Europe had anything wider than 1200. So she gets 1200. It's the right photo, a little soft.

{{figure: stand-in}}

The stand-in goes out under the name of the sharp file. So every cache on the way, her browser too, may keep it for only {{stand_in_s}}, not a year. That's long enough to spare the resizers a repeat ask on every view. It's short enough that the sharp one soon takes its place.

A stand-in must also be a kind of file the browser can read. The two widths we make early are WebP. A browser that reads only JPEG gets a stand-in only if someone has asked for a JPEG of that photo before.

So some requests have nothing to send. Storm has no sizes at all, and some photos have no JPEG. Those requests go to the front of the line, so the resizers' time goes first to pictures that would otherwise be missing.

This is **graceful degradation**: giving a slightly worse answer on purpose, and not an error. The cost is honest. For the first hours of an outage, some pictures are softer or heavier than they should be. The rush fades as each region fills its own size store.

## The final design {#final}

Here's the whole system. Europe is drawn in full. America's servers stand for the same parts in either of the other two regions.

{{figure: map}}

Two flows run through it. The first is one upload, end to end.

{{figure: flow-upload}}

The second is a view that no city can answer yet. Ren asks, and Asia is his nearest region.

{{figure: flow-view}}

When Asia's resizers are full, the image server sends the closest width it can find instead, in the same kind of file.

Here's what's kept where, and what losing a region costs.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: what "saved" waits for, and what happens when a region goes dark. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what "saved" promises, how fast, what an outage looks like |
| 9 | Steps 1 to 4: two stores, a short list of widths, sizes made when asked |
| 9 | Steps 5 and 6: copies near the viewer, and one resize for a rush |
| 12 | Steps 7 to 9: bytes and records in two regions, and safe retries |
| 10 | Steps 10 to 12: every region serves, two sizes kept, the closest size sent |

Say the one idea early: the original can't be made again, and every size can. Most later choices follow from it.

Expect a push on one of these. Each is answered under Go deeper.

- How do you delete a photo that's cached in {{edge_sites}}?
- What happens when Europe comes back?
- Could a photo I just saved look missing?
- What would still lose a photo?

What each level should show:

{{levels}}

## Recap {#recap}

We followed photos from Tala's phone, and added a part wherever one got stuck.

1. Bytes, then the record, then "saved".
2. A short list of widths, so each screen gets one that fits.
3. Sizes made when asked, because they can always be made again.
4. Two common widths made early, from a queue.
5. Copies near the viewer, under names that never change meaning.
6. One request does the work while the others wait.
7. The original in two regions before "saved".
8. The record in two of three regions before "saved".
9. An id from the phone, so sending again is safe.
10. Every region can serve every photo.
11. Two sizes of each photo kept in a second region.
12. The closest size when the exact one must wait.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Deleting a photo {#take-down}

A delete is a write we can't lose, so it takes the same path as an upload. First the record is marked deleted, and that counts once two regions have it. Then the owner hears "deleted".

The files go next. A job tells every city, every shield and every region's stores to drop them. It keeps a list of who has confirmed, and asks the others again until they do. A region that's dark gets its turn when it returns.

One race is left. A resizer may have opened the original just before the delete, and save its file just after.

{{figure: late-resize}}

So a resizer checks before it saves. The viewer gets the file first. Only then does the resizer ask the records' leader whether the photo is still there. The leader may be in another region, and this way no viewer waits for it.

If there's no leader just then, the file isn't saved, and the next request makes it again.

The check isn't quite enough. The file has already passed through a shield and a city. A delete can also slip in between the check and the save. So the job clears the stores and caches a second time a few minutes later, when any resize under way has ended.

We can't reach a copy in a viewer's own browser, or a picture somebody saved. Say so if you're asked how final a delete is.

### Europe comes back, or never does {#europe-back}

When Europe's power returns, its records are hours old. They'd show photos deleted meanwhile. So Europe serves nothing until its records have caught up, deletes included.

Its shield is empty too, and its size store lacks everything new. If all its viewers returned at once, its resizers would face the rush of step 11. So its cities come back a share at a time, and each share waits until the last one runs smoothly.

{{figure: comeback}}

Europe can also be cut off and not dark. Its power is on, but it can't reach the other two regions. It can't say "saved", because no second region answers. But it could go on showing photos that were deleted elsewhere.

So a region that can't reach either of the others for a minute stops serving. Its cities then move to the next region, as if it were dark.

If Europe's disks are gone, about two thirds of all photos have one copy left. We copy them again between America and Asia, at once. At {{recopy_rate}} a second, each year of photos takes {{recopy_days}}. Until that ends, losing a second region would lose photos.

### A photo saved a moment ago isn't found {#just-saved}

"Done" means two regions have the record. The third may be a moment behind. If Tala sends a friend the address at once, the friend's region may say there's no such photo.

So before a region answers "not found", it asks the leader. If there's no leader just then, it answers "try again".

A cache could also keep the wrong answer. So "not found" is kept for a few seconds, never a year.

### How far "never lost" goes {#how-sure}

Our promise covers one region. Other things can still lose a photo.

- **A disk changes bytes quietly.** **Scrubbing** finds it: a job reads every file back now and then, and compares it with its checksum. A bad copy is replaced from the other region's.
- **We delete the wrong thing.** Two regions would delete it faithfully. So an original's bytes wait some days after a delete before they go.
- **Two regions are lost for good.** Photos kept in just those two are gone. A third copy would cost another {{copy_year}} a year.
- **The daily cleanup is wrong.** It removes bytes that no record names, but an upload still under way looks the same. So it only touches tries more than a day old, and an upload server never adds a record for a try that old.

### A picture that breaks the resizer {#bad-picture}

Uploads come from strangers. A small file can unpack into billions of pixels and fill a machine's memory. Another may be made to attack the code that opens it.

So read the picture's stated width and height before opening it, and refuse absurd ones at upload. Run each resize in a sandbox, a closed box with no network and a limit on time and memory. If a picture fails a few times, its record is marked, and the queue drops its job. Viewers get the plain box, and one bad picture can't block the rest.

### Other ways {#other-ways}

**Phones can send straight to the store.** The upload server hands out a **signed URL**, an address that lets the phone save one file for a short time. It spares our servers the bytes. But the store must then copy to the second region, and we still can't say "saved" until it has.

**The CDN can do the resizing.** Some offer it, which removes our resizers. Each city may then make its own copy of a size, and we depend on one supplier for more.

**A second CDN** covers the day the first one fails. It costs a second contract, and its caches start cold.

**Old originals can move to cheaper storage** that takes longer to read. That suits photos nobody opens, as long as their two common sizes stay in the fast store.

**The way we make sizes will change.** Put a version in the name, such as `lighthouse/1200.v2.webp`. New pages ask for new names, and the old files age out.
