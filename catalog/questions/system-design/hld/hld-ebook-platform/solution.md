## The question {#question}

A publisher wants a platform for ebooks. Authors upload manuscripts, and readers buy books. They download them to e-readers and phones, and pick up where they stopped on any device. When a big title comes out, thousands of people open it at the same moment. Design it.

{{figure: question}}

We'll follow one book all the way. Ines writes a novel, The Salt Road, in Word. It can be read from midnight on Tuesday, and orders open a week before.

Noor orders it early. She reads on an e-reader at home, and on her phone on the train. Her friend Theo would like the book without paying.

Here's one puzzle to keep in mind. Noor stops at page 142 on her e-reader. Her phone has a smaller screen, so the same book has more pages there. Which page should the phone open at? We'll know in step 10.

{{figure: two-screens@stops}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What do authors upload, and what do readers read on? | Word, EPUB, PDF or plain text. Readers use e-readers, phones and a web page. Each opens its own kind of file. |
| Must a book open with no network? | Yes, on e-readers and phones. An e-reader can be offline for weeks. The web page works online only. |
| How strong must the protection be? | A copied link or a copied file must not open for someone else. We accept that nobody can stop a person photographing the pages. |
| Can a reader return a book? | Yes, for a full refund within {{refund_days}}. |
| When may readers open a new title? | At the release time its publisher sets. One moment, for everyone. Orders open earlier. |
| If two devices disagree about the place, may we ask her? | Yes, but only when they really disagree. |

So the platform turns a manuscript into files that every device can open. It lets readers find a book within a minute of it going on sale. It gives a buyer a copy that opens offline, on her own devices only. And it opens a book on one device at the place where she stopped on another.

We're not taking the payment itself. A payment provider does that, and tells us when it's done. We also leave out library loans, monthly plans and audiobooks.

## The numbers that matter {#numbers}

Only three numbers press on this design.

- **The catalog** has {{catalog_titles}}, with new ones every day. That decides how search works.
- **The launch minute.** Up to {{launch_readers}} may want one new book in its first minute. Sending it to all of them takes {{launch_rate}}. That decides where files are sent from.
- **Page turns.** {{peak_readers}} read at the same time in the evening. If every page turn reached us, that would be {{turn_saves}}. That decides how often a device tells us its place.

Everything else is small. A book is text, so its file is about {{book_bytes}}.

{{all-numbers}}

## Step 1: Sell a book as one file {#one-file}

Ines wants to sell her book, and Noor wants to read it. Start with the simplest shop that works.

> Think first: What's the least we need so that Ines can sell a book and Noor can read it?

One store server, one database and one disk. Ines uploads her file. The server puts it on its disk, and adds a row for the book, one line in a table, to the database.

Noor finds the book in a list and pays. The server gives her the file's address, and her e-reader downloads the file, once.

From then on she reads from her own device, and turning a page never touches us. Sending one page at a time would leave her stuck on a plane.

That choice shapes the rest of the story. Once the book is on her device, it's out of our hands.

This shop has a catch. Noor gets exactly the file that Ines uploaded: a Word document, which her e-reader can't open.

## Step 2: Convert each book before it goes on sale {#convert-once}

Noor's e-reader opens only its own kind of book file. Her phone opens another kind. Ines's Word document opens on neither.

> Think first: Noor's e-reader can't open a Word document. When should we convert it?

| Option | Verdict |
|---|---|
| Ask Ines to upload one file for each device | Breaks: she has a Word document, and no way to make an e-reader's file |
| Convert when a reader downloads | Works at a cost: the first reader waits minutes, and is the first person to see what went wrong |
| Convert at upload, and let the author check | Our pick |

A long book takes minutes to convert, so the upload shouldn't wait for it. It leaves a job on a **job queue**: a list of work to do, which workers take from when they're free. Our workers are called converters.

{{figure: proof}}

{{fig:proof}} shows one upload. If a converter dies halfway, the job goes to another, which starts again from the saved manuscript.

A converter runs on its own machine, so it can't use the server's disk. The files move to a file store, such as S3: a service that keeps big files, and hands them out by name.

A conversion can go wrong quietly: a chapter heading becomes an ordinary line. Ines will spot it, and a program often won't. So the book goes on sale only when every file exists and she has approved them.

The cost is storage, even for a book nobody buys. Step 3 adds one more copy. With that and the manuscript, there are five files a book. The whole catalog comes to about {{store_bytes}}, which is ordinary for a file store.

Now the next author uploads a PDF. How many converters do we write?

## Step 3: Convert through one master copy {#one-master}

Authors upload {{upload_formats}}, and we make {{device_formats}}. A converter for each pair means {{pair_converters}}, and each makes its own mistakes.

> Think first: Four kinds of manuscript, three kinds of device file. How do we avoid a converter for every pair?

{{figure: converters@pairs}}

Put one form in the middle. Turn every manuscript into a master copy first: chapters, paragraphs and pictures, in one form of our own. Then make each device's file from the master. The usual name for a middle form like this is a **canonical format**.

{{figure: converters@through-master}}

That's {{master_converters}}, not {{pair_converters}}. The count is the small win. The bigger one comes when a new kind of e-reader appears. It needs one new converter, and we already hold every master to run it on.

We also number its paragraphs, and every device's file carries the same numbers. That gives each spot in the book one name, whatever the screen.

{{figure: master}}

{{fig:master}} shows a few of them. Paragraph 1,057 has that number on the e-reader, on the phone and on the web page. Step 10 uses it to find Noor's place.

The cost is that a master holds only what we planned for. A PDF is the hard one: it stores letters at positions on a page, so its converter has to guess where each paragraph ends.

The Salt Road is ready to sell. Among all the other titles, nobody can find it.

## Step 4: Find a book by its words {#find-by-words}

Noor types "salt road". Our list lives in a database with {{catalog_titles}}. Looking for those words inside every title and description means reading every row, on every search.

> Think first: Noor types "salt road". How do we find it without reading every title?

Turn the list around. For each word, keep the list of books that have it in the title, the author's name or the description. This is an **inverted index**, and it's what a search index is made of.

{{figure: word-lists@lists}}

In {{fig:word-lists}}, "salt" has books 1 and 2, and "road" has books 1 and 3. Only book 1 is on both lists, so that's the answer. No title was read.

At a few hundred words a title, the whole index is about {{index_gb}}. That fits in one machine's memory, so there's no need to split it. We add copies to share the searches and to survive a crash.

New titles arrive every day. When a book goes on sale, one transaction saves its row and a note saying "index this book". A small program, the indexer, reads the notes and adds each book to its lists, within a minute. Here, Salt Winter joins the list for "salt".

{{figure: word-lists@new-book}}

Rebuilding the index every night would be simpler, but a book approved in the morning couldn't be found until the next day. The database's own text index is a fair start at this size. We don't keep it, because searches would share the machine that takes orders.

The cost is one more store, up to a minute behind. So the index only finds books. A book's own page, with its price, always reads the database.

Noor finds The Salt Road and pays. All she gets is the file's plain address.

## Step 5: Give a download only to buyers {#library}

Noor pastes the file's address into a group chat. Theo clicks it, and has the book.

> Think first: Noor pastes her download link into a group chat. How do we keep it from working for everyone there?

When the payment provider says that Noor's payment went through, we save a row in her library: this reader may read this book. The row holds the order's id. If the provider tells us twice about the same order, the second time changes nothing.

Now a download starts at the store server. It checks the row, then gives her device a **signed URL**, or signed link. The link holds the file's name, an end time {{link_min}} away, and a signature: a short code that only we can make, with a secret.

Change the name or the time, and the signature no longer matches. The file store can check that by itself, with no lookup.

{{figure: pasted-link@signed-link}}

{{fig:pasted-link}} shows Theo's click with each kind of link. An hour later, the signed one has ended.

A long, secret address wouldn't do. Theo doesn't guess it; Noor pastes it. Sending every file through the store server would work, but every book's bytes would then pass through the machine that takes orders.

The cost is a gap. For those {{link_min}}, a pasted link still works for anyone. And if a download breaks off too late, the device has to ask for a new link.

Every download still leaves from our one file store, and Tuesday is close.

## Step 6: Send files from near the readers {#near-readers}

On launch day, {{launch_readers}} may ask for The Salt Road in one minute. Count one device each: the one in her hand.

> Think first: Everyone who ordered wants the same file in the same minute. Where should it come from?

Each file is {{book_bytes}}. Send one to every reader within a minute, and that's {{launch_rate}}. One file server sends about {{server_gbps}}. A gigabit is a billion bits, and a byte is 8 of them.

{{figure: launch-load}}

This isn't a flood. We could run {{file_servers}}, one of them a spare, and carry the minute ourselves. They'd sit nearly idle the rest of the week, and still be far from many readers.

But it's the same file, over and over. So put copies of it on a **CDN**: servers in many cities that keep copies of files and send them to people nearby. Each one is called an edge server.

{{figure: near-copy}}

In {{fig:near-copy}}, the first request in a city fetches the file from our store, and the rest get the copy. If many ask before the copy arrives, the edge server makes one fetch, and they all wait for it.

The edge server checks the signature itself, as the file store did. Then it looks for its copy by the file's name, not by the whole link. Every reader's link is different, so by the whole link it would never find a copy. The name also carries the edition, so a corrected book is a new name, and no old copy is sent by mistake.

The CDN is nearer to readers, and nothing of ours sits idle. We pay for what it sends. It also sets a rule for the next step: to share one copy, the file must be the same for every reader.

Noor's download is on her disk now. She copies the file to a memory stick, and gives it to Theo.

## Step 7: Lock the file, and give each device a key {#lock}

Theo has the file on a memory stick. It needs no link and no library row to open.

> Think first: Theo has a copy of the file. How do we make it useless to him, and still store one file for everyone?

The protection has to travel with the file. So once Ines has approved, a new server makes a key for The Salt Road, and encrypts the e-reader's and the phone's files with it. Every file a reader downloads is now a locked one. Everyone still downloads the same one, so the CDN still holds one copy.

Only this server ever holds the books' keys. The converters open files from strangers, so they never see a key.

Now the key has to reach Noor, and be no use to Theo.

> Know first: a device can make a **pair of keys**, one public and one private. Anyone can lock a message with the public key. Only the private key opens it.

When Noor signs in on her e-reader, it makes such a pair. It sends us the public key, which we save with her account. Most devices keep the private key in a protected part of their hardware, which uses it but never hands it out. So even a full copy of her disk doesn't hold it.

{{figure: license}}

{{fig:license}} shows her e-reader opening the book for the first time. Our new server, the license server, checks her library row. Then it takes the book's key, and locks it with that device's public key. The result is a **license**: the book's key, readable by one device, with our signature on it.

{{figure: one-lock@two-licenses}}

Theo can copy the file, and the license too. Without the private key, his device can't open the license, and the book stays locked. The usual name for all this is **DRM**, digital rights management.

An account may have {{device_limit}}. Without a limit, Noor could simply add everyone's.

Locking a separate copy for each reader would stop Theo too. But then every file is different, and the CDN has nothing to share.

A first open on a new device now needs the network once, for the license.

The lock makes copying harder; it doesn't end it. Someone can photograph the pages, or break open a reading app. Go deeper has the rest, with the web page and devices that have no protected hardware. Each book has its own key, so one leaked key opens one book.

The locked file is no use without its key. So why wait until midnight to send it?

## Step 8: Send the book before its release {#before-midnight}

It's midnight on Tuesday. Noor is in a hotel, and its Wi-Fi gives her {{slow_line_mbps}}. The edge server is quick, but her line isn't. {{book_bytes}} takes {{slow_wait}}, and longer if the line drops.

> Think first: The file is useless without its key. What does that let us do before midnight?

The CDN could send every copy at midnight, so we don't have to do this step. We choose it because it buys a book that opens at once, on the one night people care most.

Send the locked file early. In the days before, each device with an order downloads it whenever it's on Wi-Fi. This is **preloading**. The license server gives out no license for the book before the release time, by its own clock.

{{figure: release-week}}

At midnight, a device needs only a license, about {{license_bytes}}. If every reader's device asks in the first minute, that's {{license_rate}}. Each one is a couple of row reads and a small encryption, so a few servers carry it. The web page waits for the same moment.

Most of the {{launch_rate}} is gone from midnight. The CDN sends what's left: to devices that never found Wi-Fi, and to people who buy at midnight.

A device nobody is reading waits a random few minutes before it asks. One whose reader opens the book asks at once.

Why not send the license early too, marked "not before midnight"? Then the device's own clock decides, and Theo sets his forward.

The cost is that the launch now depends on the license server. So it runs with spares. A device that gets no answer says "unlocking soon", and tries again after a random wait that grows each time.

Theo gives up on copying. He buys the book, downloads it, and asks for his money back.

## Step 9: Take a book back after a refund {#take-back}

Theo turns off his e-reader's Wi-Fi, then gets a refund on his laptop. The e-reader already holds a license, so it still opens the book.

> Think first: Theo's e-reader is offline when he gets his refund. How does it ever lose the book?

Taking back a right that was already given out is called **revocation**. It's hard here because we can't reach the device: a message telling it to delete the book would never arrive.

So put an end date inside the license. A refund is allowed for {{refund_days}}, and a license given in that time ends {{license_days}} after the sale. The days in between give an honest device time to connect. For an early order, both count from the release, the first day she can read. The license is signed, so nobody can change its date.

{{figure: refund-days}}

{{fig:refund-days}} shows two buyers. A refund closes the library row. Theo's e-reader stays offline, so it never hears, and its license ends by itself on the end date. Had it come online, it would have dropped the license then.

Noor keeps her book. Once the refund days are over, we let go of it. The next time her e-reader connects, it swaps its license for one with no end, and she never sees it happen. Her device needs to connect only once between {{refund_days}} and {{license_days}}, and most connect every few days.

| Option | Verdict |
|---|---|
| Ask us each time a book is opened | Breaks: no network, no book, and books must open offline |
| A license with no end, from the start | Works at a cost: an e-reader kept offline keeps every refunded book for good |
| A license that ends, then one that doesn't | Our pick |

There are three costs. Theo can read a refunded book until its license ends. A buyer whose device is offline for that whole gap finds the book locked, with a message to connect once. And a card payment can be disputed weeks later, when an offline device already holds a license with no end. We accept that.

All of this trusts the device's clock. A clock set back can be noticed, but time can't be proven offline. Go deeper says how far that lets Theo go.

Noor is on page 142 of her e-reader, and picks up her phone.

## Step 10: Find the same place on another screen {#same-place}

This is the puzzle from the start. Noor stops at page 142 on her e-reader. If her phone opens its own page 142, she sees a scene she read days ago.

> Think first: Noor stops at page 142 on her e-reader. What should we save, so that her phone opens at the same words?

{{figure: two-screens@page-number}}

Work it out. The Salt Road has 90,000 words. Her e-reader fits 300 on a page. The 141 pages before hers hold 42,300, so page 142 starts at word 42,301. That's almost halfway.

Her phone fits 120. Its first 141 pages hold 16,920, so its page 142 starts at word 16,921, less than a fifth of the way in.

A page belongs to the device: its screen and its letter size decide where each page ends. So save a place in the text instead.

Step 3 gave every paragraph a number, and every device's file carries it. The e-reader saves the top of her page as paragraph 1,057, first letter. A place in the text like this is a **locator**.

{{figure: two-screens@locator}}

The phone finds paragraph 1,057 in its own file. Its first 352 pages hold 42,240 words, so word 42,301 is halfway down page 353. That's the page it opens, and the answer to the puzzle. If she makes the letters bigger, the page changes, and the locator doesn't.

We could save how far through the text she is, as a share. That lands close too, until Ines adds a foreword and every saved place shifts.

The cost falls on us. A new edition can't simply number its paragraphs again from 1. Each unchanged paragraph has to keep its number. Go deeper shows how.

The locator is on her e-reader. Now her phone has to hear of it.

## Step 11: Tell the other device, but not every page {#save-place}

In the evening, {{peak_readers}} are reading, and each turns a page about once a minute. Send us every turn, and that's {{turn_saves}}. One database takes about {{db_writes}}.

> Think first: Noor turns a page about once a minute. When should her e-reader tell us where she is?

We could split the places over several databases. But almost nobody asks for those places: while Noor reads on her e-reader, her phone is in her pocket.

So save every page turn on the device itself, at once, with no network. Tell us only when another device could need it: when she closes the book, when the device goes to sleep, and every {{send_min}} while she reads. Work that's saved on the device first and sent later is called **local-first**.

{{figure: reading-hour}}

{{fig:reading-hour}} shows a short sitting. Every turn is kept, and three saves leave the device.

{{figure: save-load}}

Now count again. Each reader sends one save every {{send_min}}, and one more when she stops. That's {{place_saves}}, less than half of what one database takes, so there's room for a busier evening. The e-reader's Wi-Fi can also stay off in between, which spares its battery.

A place is one row for each reader and book. The rows get a small service and a database of their own, so a busy evening of reading never slows a purchase. When Noor opens the book on her phone, the phone asks for that row and turns to it.

Sending only on close would be cheaper still. But an e-reader whose battery dies mid-chapter would have sent nothing of the whole sitting.

The cost is a small gap. If the e-reader dies mid-chapter, the phone can be {{send_min}} behind. If the phone is offline, it opens at its own last place.

One row, and two devices write to it. The last save to arrive wins, and it may be an old one.

## Step 12: Settle two devices that read apart {#two-places}

Noor flies home. On the plane, her e-reader is offline, and she reads on to paragraph 1,400.

After landing, she takes out her phone, scrolls to about where she was, and reads to 1,650. That night the e-reader finds Wi-Fi and sends 1,400. The phone's 1,650 is wiped out.

> Think first: The e-reader's old place arrives after the phone's newer one. How do we notice, and what do we do?

{{figure: two-devices@last-arrives}}

Give the row a version: a number that goes up by one at each save. Each device remembers the version it last saw, and sends it with its save. The database saves only if that's still the row's version. In the database's own language, the e-reader's save says "change this row, but only where the version is 7":

```sql
-- the e-reader's save: "paragraph 1,400, after version 7"
UPDATE places
SET paragraph = 1400, letter = 1, version = 8, save_id = 'e-31'
WHERE reader = 'noor' AND book = 'salt-road' AND version = 7;
-- 0 rows changed: somebody has saved since version 7
```

The check and the save are one statement, so two saves can't both pass. Saving only if nobody else has saved since you looked is called **optimistic concurrency**.

{{figure: two-devices@versions}}

Before the flight, both devices had seen version 7. The phone saved 1,650 as version 8. So the e-reader's save is refused. That tells us that the two devices read apart, and no clock was needed.

No rule can know which place Noor wants. So the next time she opens the e-reader, it asks: stay here, or go to where your phone stopped? Her answer is saved as version 9.

A device with nothing unsent never asks. It moves to the row's place.

| Option | Verdict |
|---|---|
| The last save to arrive wins | Breaks: the e-reader's old 1,400 arrives last |
| The furthest place wins | Breaks: she peeks at the last page once, and every device opens there from then on |
| The latest by the device's clock wins | Works at a cost: often right. But an e-reader offline for weeks can have a wrong clock, and the other place vanishes without a word |
| Refuse a save based on an old version, and ask | Our pick |

The cost is that question, asked only when both devices read on without hearing from each other.

A lost reply needs care too. The e-reader's save went through, but it never heard, and it can't tell that from a save that was lost. So it sends the same save again, unchanged, before anything newer. By now the version has moved on. That's why each save has an id, and the row keeps the last one.

The e-reader sees its own id there, and knows its save went through. Then it sends her newer place, after that version. If the phone has saved since, it sees another id, and Noor is asked, sometimes without need.

## The final design {#final}

Here's the whole system. Each server that readers call runs as a few copies, behind a load balancer, which shares out the requests.

{{figure: map}}

Three flows run through it. The first takes a book from manuscript to sale.

{{figure: flow-publish}}

The second is an early order, then midnight.

{{figure: flow-read}}

The third is one ordinary evening with two devices.

{{figure: flow-resume}}

And here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: what happens to a book once it has left you, and two devices that disagree. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: formats, offline reading, how strong the protection is, refunds |
| 8 | Steps 1 to 4: one file, converting once, the master copy, search |
| 14 | Steps 5 to 8: the signed link, the CDN, the lock, sending it early |
| 5 | Step 9: the refund |
| 13 | Steps 10 to 12: the place, how often it's sent, two devices |

Do each sum when it decides something. Here, that's the launch minute against one file server, and page turns against one database.

Expect a push on one of these. Each is answered under Go deeper.

- A corrected edition comes out. What happens to every reader's saved place?
- The provider's payment message never arrives. What does the buyer see?
- What can someone still copy, and what do you do about it?
- Someone loses an e-reader. How does it stop opening books?
- The license server is down at midnight. What do readers see?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one book, and added a part wherever it got stuck.

1. Noor's devices can't open a Word file: convert it once, before the sale, through a master copy.
2. Nobody can find it: keep a list of books for each word.
3. A link gets pasted: check the sale, and give out links that end.
4. Everyone wants it at once: copies near the readers.
5. A file gets copied: one locked file, and a license for each device.
6. Midnight on slow Wi-Fi: send the locked file early, and the license at the release.
7. A refund on an offline device: a first license that ends by itself.
8. A page means nothing on another screen: save the paragraph.
9. Two devices read apart: a version on the row, and a question for Noor.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### Ines uploads a corrected edition {#new-edition}

Ines fixes some typos, adds a paragraph and cuts another. If the new master numbered its paragraphs again from 1, every number after the new paragraph would move by one. Every saved place would point at the wrong words.

So the converter compares the two masters, paragraph by paragraph and in order. A paragraph that's the same, or nearly the same, keeps its number. A new one gets a number never used before.

{{figure: edition}}

In {{fig:edition}}, a paragraph is cut. The new master notes that its number now points to the next paragraph. So a reader who had stopped there lands beside it.

Buyers get the new file the next time their device connects. The book's key stays the same, so the license they hold still opens it.

### A payment message that comes twice, or never {#pay-messages}

The provider tells us about a payment by calling our server. If it doesn't hear back from us, it calls again. So our handling must be **idempotent**: doing it twice leaves the same result as doing it once.

There's one library row for each reader and book, and it holds the order's id. The first message opens the row. A second message for the same order finds that id, and changes nothing.

A refund marks the order as refunded, and closes the library row. A late copy of the first payment message may turn up after that. It names a refunded order, so it changes nothing. If Theo buys the book a second time, that's a new order, and only a new order opens the row again.

Sometimes the message never comes. Every few minutes, a small job looks for orders that are still waiting, and asks the provider about each one.

Until then, Noor's screen says "payment is being confirmed". After a day with no payment, we cancel it with the provider, close the order, and tell her.

A payment can still slip through while we cancel. If one arrives for an order that was closed unpaid, we give the money back, once, under that order's id. So she never pays for a book she didn't get.

### A manuscript that breaks the converter {#bad-manuscript}

A manuscript comes from a stranger, and may be built to attack the program that opens it. So a converter runs walled off. It can read one manuscript, write to one folder and report on its own job. It has no way out to the internet, and no way to the book keys.

A file can also make a converter run forever. A normal book takes under ten minutes, so each try may run for an hour. After three tries the job is set aside, and Ines is told which part of her file failed.

While it works, a converter reports every minute. If it's quiet for ten minutes, the queue gives its job to another. But it may be slow, not dead: the first one wakes up and finishes.

{{figure: late-converter}}

Each time the job is handed out, the try number in its row goes up. A result is accepted only if it comes from the current try. This is **fencing**: refusing the late work of a worker that has been replaced.

Each try also writes to a folder of its own, and the row says whose folder counts. So a late converter can't overwrite the good files.

### What the lock can't stop {#lock-limits}

Anyone can photograph the pages. And while a book is open, its words are in the device's memory, so a person who takes the reading app apart can get at them. We can make each leak small:

- **A device with no protected hardware.** Its private key sits in an ordinary file, so a determined person can copy the key with the book. A publisher may refuse such devices. Otherwise we accept it.
- **A device that isn't what it says.** Many devices carry a key that their maker built in, and can sign a statement of what they are and what they run. This is **attestation**, and the license server asks for it.
- **A leaked private key.** We block that device, so it gets no new licenses. The books already on it stay open to whoever has the key.
- **A clock set back.** Theo sets his e-reader's clock back a week, again and again, so the end date never comes. The app remembers the latest time it has seen, and adds the time the device has been running since. So he gets at most {{license_days}} of running time out of one license. While the device is off, no time counts, and offline we can't prove otherwise.
- **The web page.** A browser has no safe place for a private key, so it gets no license and no file. We keep an unlocked web copy that only the store server can read. For each chapter, that server checks the library row and, by its own clock, the release time. Then it sends that one small chapter over HTTPS. A reader could still save the chapters one by one.

The other road is no lock at all: a hidden mark in each copy that says who bought it. A leaked copy can be traced, but it still opens. And every copy is then different, so a CDN has nothing to share.

### Adding, losing and removing a device {#devices}

Noor has five devices, and adds two at the same moment. Both requests could count five and add one. So counting and adding happen in one transaction, which first locks her account's row.

She leaves her e-reader in a taxi. From her phone, she removes it. It gets no new licenses, and the next time it connects, it drops the ones it has. If it never connects, the books with no end date stay on it.

A removed device frees its slot at once, because Noor wants to use her new one tonight. That opens a way to share: remove a friend's device, add another friend's, and the books stay on both. So the number of removals is limited, say to {{device_limit}} a year.

### A new e-reader needs every book again {#new-format}

We write one converter, and run it over every master we hold. No author has to do anything.

Say one machine needs {{convert_min}} for a book, and we set aside {{rerun_machines}}. The whole catalog takes {{rerun_days}}. So start with the titles that people read most. The first day covers {{rerun_first_day}}.

These jobs wait on a queue of their own, behind new uploads. If someone opens a book that isn't ready yet, its job moves to the front, and she sees "ready in a few minutes".

We can't ask every author to check again. So people look at a sample, starting with the books that have the most pictures. When one looks wrong, we fix the converter and run it again.

### When a part fails {#when-parts-fail}

{{figure: outages}}

**The license server at midnight.** Books already opened still open. A device waiting for The Salt Road says "unlocking soon", and tries again after a wait that grows and is partly random. Without the random part, they'd all come back at the same second and knock it over again.

**An edge server.** Its readers go to one further away.

**The place database.** It has a copy on a second machine, and a save is confirmed only when both have it. So when the first machine dies, the copy takes over with every confirmed save. For the minute that takes, saves fail. The device keeps its place and sends it later.

**The indexer** stops for an hour. New books don't show up in search, but a book's own page works.

No note is lost, because each was saved in the same transaction as its book. A table of messages saved like this is an **outbox**. The indexer marks each note once its book is in the index. When it's back, it takes every note without a mark, and adding the same book twice does no harm.

**The main database.** It too confirms a save only when both machines have it, so no paid order is lost. While it moves to its copy, nobody can buy, or get a first license. Everyone else reads on.

**The book keys.** They're kept encrypted, on two machines, with a backup elsewhere. While they can't be reached, a new book says "unlocking soon". If they were all lost, we'd have to lock every book again from its master, and send it out again.

### Highlights and notes {#notes}

Noor marks a sentence. A highlight is two locators, one at each end. So it lands on the same words on any screen, and it survives a new edition the way her place does.

Each note is its own row, with an id that the device makes up. If she writes one note on her e-reader and another on her phone, both offline, we simply keep both.

Deleting is the trap. She deletes a note on her phone, while her e-reader is offline and still has it. When the e-reader sends its notes, the deleted one would come back. So a delete leaves a marker with the note's id, called a **tombstone**. The e-reader's old copy meets the marker, and is dropped.

If one note was edited on both devices, step 12's version catches it, and we keep both texts.
