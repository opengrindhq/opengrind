## The question {#question}

People upload pictures and share them by link. Many of them upload the very same picture. We should store that picture once, and still let each person delete their own.

{{figure: question}}

Here's one problem to keep in mind. Goat is a picture of a goat in a raincoat, going round in group chats. Maya uploaded it on Monday, and Omar, who has never met her, uploaded the same file on Tuesday. Each has a link, and behind both is one stored copy, as {{fig:two-links}} shows.

{{figure: two-links}}

On Wednesday Maya deletes hers. What may we remove? Step 3 answers it, and the steps after it make the question harder.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What counts as the same picture? | The same file, byte for byte. A cropped or resaved one is a different picture. |
| How often does that happen? | Assume {{same_share}} of uploads are copies of a picture we already have. |
| Who may open a picture? | Anyone who has a link to it. Nobody should be able to guess a link. |
| When someone deletes, how fast must the link stop working? | Everywhere in the world, within about a minute. |
| May uploaders know that others have the same picture? | No. To each of them it is simply their own picture. |
| How big is a picture? | About {{picture_size}}, and at most {{max_size}}. |

So the service takes a picture and gives back a link. It stores identical pictures once, and lets each uploader list and delete their own. And it shows a picture quickly to anyone with a link, anywhere.

Two promises hold through every step. A deleted link stops working. A link nobody deleted always opens its picture.

We're not building albums, comments, or links with a password or an end date. A changed picture is a new upload, and we don't merge pictures that only look alike.

## The numbers that matter {#numbers}

People upload {{uploads_day}} a day. We assume each upload is viewed {{views_per_upload}} on average. From these, three sizes decide something.

| Size | What it decides |
|---|---|
| {{year_all}} of pictures a year, with a file for each upload | Whether storing copies once is worth the trouble |
| {{rows_year}} of rows a year | Whether the links fit on one database |
| {{peak_views}} at the busiest hour | Whether we can answer the views ourselves |

The last one is bigger than it looks. Every view sends a whole picture, so it comes to {{peak_bytes}} leaving our servers.

{{all-numbers}}

## Step 1: Upload a picture and share a link {#own-copy}

Maya uploads Goat and wants a link she can send to anyone. Nobody else is involved yet, so start with the simplest thing that works.

> Think first: Maya uploads a picture and wants a link to share. What do we store, and in what order?

We store two things. The picture's bytes go into **object storage**, a service that keeps whole files by name, such as S3. A small row goes into a database: the link, its owner, and which file it leads to.

An upload server takes the picture. It saves the file first and the row second. So if it crashes halfway, a link never points at nothing. The worst it leaves is a file nobody uses.

{{figure: own-rows}}

An image server answers the views. It finds the row by the link, gets the file, and sends it.

```text
POST   /pictures         the picture's bytes   → a link
GET    /p/<link>         anyone with the link  → the picture
GET    /me/pictures      signed in             → your own links
DELETE /pictures/<link>  signed in, its owner  → gone
```

The link ends in 22 random characters. If we numbered the links instead, anyone could count upwards and open every picture.

To list your pictures, find the rows with you as the owner. To delete one, remove its row, then its file. Omar uploads the same picture and gets his own row and his own file, as {{fig:own-rows}} shows. When he deletes, nobody else is touched.

Deleting is this easy because nothing is shared. The price is that for a thousand uploaders, Goat is stored a thousand times.

## Step 2: Store identical pictures once {#by-content}

If every upload keeps its own file, a year adds {{year_all}}. We assumed that {{same_share}} of uploads are copies. Stored once each, the same pictures take {{year_shared}}.

{{figure: year-storage}}

To save the difference in {{fig:year-storage}}, we have to spot a copy when it arrives.

> Think first: Omar uploads the very file Maya uploaded yesterday. How does the server find that out among billions of pictures?

Name the picture by its bytes. A hash function turns any file into one short value. The same bytes always give the same value, and a changed file gives a different one.

We call that value the picture's **content hash**. Goat's is long, so we'll write only its start: b7e.

| Compare by | Verdict |
|---|---|
| File name, or name and size | Breaks: two different pictures are both called IMG_0001.jpg |
| An MD5 hash, from an older hash function | Breaks: people can build two different pictures with one MD5. We'd take the second for the first, and its link would show the wrong picture |
| A SHA-256 hash, from a newer one | Our pick: nobody has ever found two files that share one |

The upload server takes in the whole picture, works out the hash, and looks for it. If it's new, the server stores the file under that hash. Either way the person gets a new link.

So there are now two tables. A link row belongs to a person, and holds the link, its owner and the hash. A picture row belongs to nobody, and says where the file with that hash is.

{{figure: rows@by-content}}

On Monday Goat hashes to b7e. There's no such picture, so the server stores the file and adds the picture's row and Maya's link. On Tuesday Omar's file also hashes to b7e, so the server adds only his link. A goat resaved by a chat app has other bytes, so it's a different picture.

The server must work out the hash itself. If it trusted a hash sent by a phone, that phone could name one picture and send another. Everyone who uploads the first picture later would get the second.

The link stays random, and isn't the hash. If the hash were the link, Maya and Omar would share one link, and neither could delete theirs alone.

This costs a hash and a lookup on every upload. And the saving rests on our guess, so measure it first: hash real uploads for a few weeks, and count the repeats. If few are copies, the rest of this isn't worth building.

On Wednesday Maya deletes her picture, and the file she would remove is also Omar's.

## Step 3: Delete one person's link and keep the other's {#count-links}

Maya presses delete. If we remove her row and then the file, as step 1 did, Omar's link shows a broken picture.

> Think first: Maya deletes Goat, and Omar still shares it. What do we remove, and how do we know when the file itself may go?

Split the delete in two. Maya's link goes at once, always, because it's hers. The file goes only when no link needs it.

To know when that is, keep a number on the picture's row: how many links lead to it. This is a **reference count**. An upload adds one, and a delete takes one off. At zero, remove the picture's row and its file.

{{figure: rows@counted}}

The link's row and the count must change together. So we put both in one transaction: a group of changes to a database that all happen or none do. A crash between them can't leave the count wrong. Removing the picture's row at zero is part of the same transaction.

If Maya presses delete twice, the second try finds no link row to remove, so it takes nothing off. If she uploads Goat twice, she has two links, and the count goes up by two.

{{figure: rows@count-links}}

Goat's count was 2 after both uploads, and Maya's delete takes it to 1. Her link says "not found". His opens as before. That's the answer to the problem from the start.

| Option | Verdict |
|---|---|
| Remove the file when its first uploader deletes | Breaks: Omar's link stops working |
| Never remove a file | Works at a cost: we pay for pictures everyone deleted, and people expect them gone |
| On each delete, look for another link with the same hash | Works at a cost: two people deleting at once can each still see the other's link. Then neither removes the file, and it stays for ever |
| Keep a count on the picture's row | Our pick |

Now every upload and delete also changes the picture's row. A count that's too low breaks a link, and one that's too high keeps a file for ever.

The count is right as long as people take turns. They don't.

## Step 4: Let the last delete and a new upload meet {#same-moment}

On Friday, Omar deletes the last link to Goat in the same second as Priya uploads it. Her server looks for b7e, finds it, and stores no file. Then Omar's server takes the count to 0 and removes the picture. Priya gets a link to nothing.

{{figure: same-second}}

> Think first: Omar deletes the last link in the same second as Priya uploads the same picture. How do we make sure her link works?

This is a **race condition**: the result depends on which of two things finishes first. Priya's server looked, and acted on what it saw a moment later. By then it was no longer true.

Looking again just before saving only makes the gap smaller. Omar's delete can still land between that look and the save. We take in {{uploads_day}} a day, so sooner or later it does, and that link is broken for good.

So don't look first. Make the change itself the check. Priya's server adds 1 to b7e without asking whether it's there. Then it reads how many rows changed.

```sql
-- Priya's upload, in one transaction
UPDATE pictures SET links = links + 1 WHERE hash = 'b7e';
-- 1 row changed: b7e is there, and it's now counted for her
INSERT INTO links (link, owner, hash) VALUES (:new_link, 'Priya', 'b7e');
-- 0 rows changed: b7e is gone, so store her file as a new picture
```

A database lets only one transaction change a row at a time. The other waits until the first is done. So there are only two orders, and {{fig:taking-turns}} shows both.

{{figure: taking-turns}}

If Priya is first, the count goes up before Omar takes one off. It never reaches zero, so the file stays.

If Omar is first, the row is removed. Priya's add then changes no row, and that tells her server the picture is gone. It still holds her bytes, so it stores them and starts a new row.

A separate lock service could settle the order too: only the server that holds the lock on b7e may change it. But that's one more system to run. And a lock runs out after a while, in case its holder has died, so a slow server can act after losing it.

The cost is a short wait. Two people changing the same picture queue for its row, a few milliseconds each time.

The rows now always agree with each other. But the file isn't in the database, and no transaction covers it.

## Step 5: Remove the file without hitting a new copy {#delete-file}

Say Omar was first. His server asks object storage to remove the file b7e, and that request is slow. Meanwhile Priya's server stores Goat again, under the same name. Then the old request arrives and removes her file, as in {{fig:late-request}}.

{{figure: late-request}}

There's a second problem. Omar's server can crash before it asks for the file to go. Then nobody knows that file is still there.

> Think first: The row is gone, and the file is in another system. How do we remove it so that a slow or lost request does no harm?

First, give every stored file a place of its own, with a random name. Omar's Goat sits at goat-a and Priya's at goat-b. The picture's row says which place holds its bytes. A late request for goat-a can never touch goat-b.

Second, write down every place that no picture is using. That's the delete list, a table beside the rows.

1. Before a server stores a file, it puts the new place on the list.
2. The transaction that adds the picture's row also takes its place off the list.
3. The transaction that removes the row puts its place back on.
4. A cleaner looks for places that have been on the list for {{file_wait}}. It removes each file, and only then crosses it off.

So every file is either in use or on the list. A crash at any point leaves a note of what to clean up. Removing unused things later, apart from the request, is called **garbage collection**.

{{figure: place-list}}

In {{fig:place-list}}, Omar's delete puts goat-a on the list. Priya's server lists goat-b, stores the file, and saves her row, which takes goat-b off. A day later the cleaner removes goat-a. If Priya's server had died before saving, goat-b would still be listed, and it would go too.

What if two people upload a new picture at the same moment? Both use one statement: add the row, or add 1 if it's already there. The first makes the row. The second adds 1 and gets a link as usual, and its own file, never used, stays on the list.

Another way is to compare all files with all rows now and then. It finds lost files, but it reads billions of names, and it must not touch an upload in progress.

What if an upload is so slow that the cleaner gets to its place first? The cleaner marks a place on the list before it removes the file. The transaction that adds the picture's row must find its place on the list, unmarked, and take it off. If the place is marked or already gone, nothing is saved, and the server stores the file again at a new place.

A file could also arrive after its place was crossed off, and then nobody would know about it. So a server gives up on storing a file after a minute, and the cleaner comes a day later.

The delete list costs a day of storage for each deleted picture, out of anyone's reach. The cleaner is a small job that runs on two machines, in case one dies. If both pick the same place, removing a file twice does no harm.

Uploads and deletes are now safe on one database. But a year of links doesn't fit on one.

## Step 6: Split the database, but never a picture {#split-database}

A year of rows takes {{rows_year}}, and we're comfortable with {{db_holds}} on one database. Every year adds as much again.

The writes still fit, but only just. There are {{peak_uploads}} at peak, a new picture changes about five rows, and deletes come on top. One database takes about {{db_writes}}, so splitting helps here too.

> Think first: The rows no longer fit on one database. What do we split them by, so that a link and its count stay together?

We'll cut the rows into shards: separate databases that each hold a part of the data. The value that decides where a row goes is the **shard key**. Goat's rows show why the choice matters.

{{figure: split-ways}}

| Split by | Verdict |
|---|---|
| Link | Works at a cost: a link and its count are on different databases, so a crash between the two leaves a wrong count to repair |
| Owner | Works at a cost: listing your pictures is easy, but Maya's link and Omar's need one count, and they are apart |
| Picture | Our pick |

Split by the picture's hash. The picture's row, every link to it, and its places on the delete list then sit in one shard. Adding a link and adding to the count are still one transaction, so steps 3 to 5 work unchanged. Copies also find each other, since the same bytes always lead to the same shard.

One thing is missing. A viewer brings a link, not a hash. So the link itself says where to look.

{{figure: link-parts}}

The first two characters come from a set of 64: letters, digits and two marks. Together they name one of {{partitions}} of the data. So put them in every link from the first day.

We start with {{shards}}, each holding many parts. To add a database, we move whole parts to it, and no link changes.

Each shard also has a standby: a second machine that saves and applies every change before we confirm it. If the shard's machine dies, the standby takes over, and nothing we confirmed is lost. Otherwise a dead machine could leave a wrong count, or undo a delete.

The switch takes up to a minute. Until it's done, uploads and deletes of that shard's pictures wait or are tried again. Views carry on, because the standby can answer them, and it already knows every confirmed delete.

Splitting has a cost: Omar's pictures are now spread over every shard. So a second table, split by owner, holds each person's list. A list worker copies changes into it from the shards, so it can be a second or two behind. With a row for every link, that table is cut into several databases too.

For now, every view still reads these rows. That's {{shard_views}} for each shard at peak, and caches will take most of them. But they're all answered from one place in the world, and many viewers are far from it.

## Step 7: Show pictures quickly around the world {#near-viewers}

Lena, in Sydney, opens Priya's link. A trip from her phone to our servers and back takes {{round_trip}}, because of the distance. Loading a picture takes more than one trip.

> Think first: Lena is in Sydney and our servers are on the other side of the world. How do we get Goat to her quickly?

Two trips open a secure connection. Then the bytes start slowly, and each trip carries about twice as much as the last. So one picture takes {{load_trips}} in all, and {{far_load}} pass before Lena sees Goat. Faster servers at home wouldn't help, because the wait is distance.

So keep copies near the viewers. A cache is a fast store of copies. A **CDN** is a network of caches in cities around the world, which we rent. We'll call each city's cache a site.

Lena's phone now asks the site in Sydney. If the site has the picture under that link, it answers at once. If not, it asks our image server, passes the picture on, and keeps it.

{{figure: far-load}}

The trips are the same, but each one goes only as far as Sydney, so they take {{near_load}} together. That's on a fast connection. A slow phone line adds its own time, wherever the picture comes from.

The sites also take the load off us. If they answer {{hit_share}} of the views, then of {{peak_views}} at peak, only {{misses}} reach our servers.

We could keep every picture on our own servers on each continent instead. But then we'd store each one once per continent, right after we worked to store it once, and mostly for pictures nobody there opens.

The first viewer of a picture in each city still waits the long way. And the world now holds copies that no delete in our database reaches.

## Step 8: Make every cache obey a delete {#check-link}

On Saturday Maya uploads Goat again. Lena opens Priya's link and then Maya's. The site in Sydney keeps pictures by link, so it now holds Goat twice. Then Priya deletes hers, and Sydney goes on showing it.

{{figure: site-copies@per-link}}

> Think first: Priya deletes her link, and Maya still shares the same picture. What should the cache in Sydney forget, and what should it keep?

It should forget Priya's link, and keep Goat. Our database keeps the link and the picture as two rows, so the site should keep two things as well.

A small program at the site handles each view in two parts.

1. It asks an image server where this link leads. The answer is short: a place such as goat-b, or "not found". The site trusts it for {{link_ttl}}.
2. It takes the bytes from its cache under the place, not under the link. A place never gets new contents, so the bytes may stay for a year.

The name a cache keeps something under is its **cache key**. We changed it from the link to the file's place.

{{figure: site-copies@priya-gone}}

Within about {{link_ttl}} of Priya's delete, every site asks again and hears "not found". Goat's bytes stay in Sydney, kept once, and Maya's link still works. A viewer sees only the link, and never learns the place.

Lena's browser keeps pictures too, so the site tells it to ask "is my copy still good?" each time, before showing one. If the link still works, the site says yes and sends no bytes. If not, it says "not found". So the browser never shows a deleted picture for longer than the site does.

| Option | Verdict |
|---|---|
| Keep every picture for only a minute | Works at a cost: a delete is quick, but every site fetches the same bytes from us again and again |
| Tell every site to drop the link when it's deleted | Works at a cost: quicker than a minute, but a lost message leaves the picture up, and Goat is still kept once per link |
| Send the viewer on to the file's own address | Breaks: whoever saved that address can still open it after the delete |
| Send the viewer to a signed address that runs out in a minute | Works at a cost: every address is different, so the site must check each one and still cache by file |
| Check the link often, keep the bytes long | Our pick |

The cost is the checks. A site asks again once a minute for a link people are opening, and that one view waits a trip home. We guess that sites answer {{link_hit_share}} of the checks themselves, which only busy links will reach. Then {{link_checks}} come to our databases at peak.

If the guess is wrong, then at worst every view becomes a check. That's the {{shard_views}} for each shard from step 6. Each one reads two small rows by key, and a shard and its standby can share them. If that's still too much, we add databases.

A picture someone has already saved to their phone is out of our hands. Deletes work, and views are quick. But the store still grows every day.

## Step 9: Pay less for pictures nobody opens {#cheaper-store}

Even stored once, pictures add {{year_shared}} a year. Most are hardly opened after their first weeks, and we pay for them every month.

> Think first: Most pictures are hardly opened after a few weeks. How do we pay less for them, and how do we choose which ones?

Object storage sells more than one **storage class**: a price plan for files, cheaper a month for the ones rarely read. We use the kind that watches each file for us. When nobody has asked our store for a file in {{cold_after}}, it moves to the cheap class by itself. At the next read, it moves back.

It still answers in well under a second there, so an old link opens as it always did.

What counts is when the file was last asked for, not when it was uploaded. Say Goat has been stored for two years, hardly opened. Today Omar uploads it again and puts his link on a busy forum.

His link is new, but the file is old. By age, Goat belongs in the cheap class. By last read, it's back at the normal price as soon as the first site asks.

| Option | Verdict |
|---|---|
| Move a file by its age, counted from the upload | Works at a cost: files stay in this class, and each read is charged. A shared file can be old and busy at once |
| Use the cheapest class, which takes hours to answer | Breaks: an old link must still open when someone clicks it |
| Move it by when it was last asked for | Our pick |

Say {{cold_share}} of the bytes sit in the cheap class, at {{cold_price}} of the normal price. The rest stay at the full price. Then keeping the files costs {{bill_left}} of what it did.

{{figure: bill}}

{{fig:bill}} puts the savings together. Storing copies once took the bill down to {{year_shared}}. The cheap class takes it to {{bill_left}} of that, which is what {{year_billed}} would cost at the normal price. Both cuts save about the same number of bytes, but the second takes a bigger share of what's left.

The store charges a small fee each month for keeping track of each file's last read, on top of that bill. And {{cold_share}} is our guess for a store that's a few years old. In the first {{cold_after}}, nothing is cold yet.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. First, Omar uploads a picture that Maya already has.

{{figure: flow-upload}}

If that add changes no row, the picture is new. Then the server lists a new place, stores the file there, and saves the picture's row with Omar's link. The same transaction takes the place off the list.

Second, Omar deletes the last link to a picture.

{{figure: flow-delete}}

If other links still lead to the picture, only his link goes, the count drops by one, and the flow ends there. The day's wait also covers a site that learned the place just before the delete. The file is still there for it.

Third, Lena opens a link in Sydney.

{{figure: flow-view}}

If Sydney didn't have the bytes, the site would ask an image server for goat-b, and keep what comes back. Only our sites may ask for a file by its place. If the link had been deleted, the answer would be "not found", and Lena would see that the picture is gone.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where two people meet: the delete that must not hurt anyone else, the race with a new upload, and the caches. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what counts as the same, how fast a delete must work, who may see what |
| 5 | Step 1: rows, files and links |
| 15 | Steps 2 to 5: the hash, the count, the race, removing the file |
| 15 | Steps 6 to 8: the split, the sites, deletes in caches |
| 5 | Step 9: the storage bill |

Expect a push on one of these. Each is answered under Go deeper.

- Could the phone send only the hash, and skip the upload?
- Why send the bytes through your server at all?
- A picture is illegal. How do you take it down for everyone?
- What if a count is wrong?
- A million people upload the same picture today. What happens to its row?
- Your home region goes dark. What still works?

What each level should show:

{{levels}}

## Recap {#recap}

We started with two people and two files, where a delete was easy. Sharing the file saved the space and tied the two people together. Every step after that kept one rule: a link belongs to a person, and a file belongs to nobody.

1. One file for each upload is simple, and stores Goat over and over.
2. A hash finds copies, so each picture is stored once.
3. A count says when the last link has gone.
4. Changing the count without looking settles who came first.
5. A place for each file, and a delete list, make a late removal harmless.
6. Splitting by picture keeps a picture and its links together.
7. Sites near the viewers make the trips short.
8. Sites check the link often and keep the bytes long, so they obey a delete.
9. Files nobody asks for move to a cheaper class.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### Could the phone send only the hash? {#hash-only}

The phone could work out the hash, ask "do you have b7e?", and skip the upload if we do. For {{same_share}} of uploads, nothing would be sent.

But a hash is no proof that you have the picture. In {{fig:hash-claim}}, a stranger has only the hash, perhaps from a leaked log. He claims to be uploading b7e, and gets a link that opens Goat.

{{figure: hash-claim}}

There's a quieter leak too. "Already here" tells the stranger that someone has uploaded this very file, and we promised uploaders would not learn that.

So our server always takes the whole picture, and gives the same answer each time. A copy is a little quicker, since no file is stored. To hide that, hold the answer until a usual upload would have finished.

Links leak a little as well. Their first two characters come from the hash, so someone who has a picture could rule out most links as leading to it. To stop that, mix the hash with a secret before choosing the part. The same bytes still give the same part, but only we can work it out.

### Sending a picture straight to storage {#straight-in}

At peak, uploads bring in {{upload_bytes}}, and all of it passes through our upload servers. A handful of machines can carry that, so the simple way is fine here. Skipping them pays when files are bigger or uploads often drop.

The server then gives the phone a **presigned URL**: an address that lets it write to one place in object storage, for an hour at most. The bytes never touch our server.

{{figure: straight-in}}

A {{max_size}} picture goes up in parts of a few megabytes. If the connection drops, the phone sends the missing part again, not the whole file.

The phone does say its hash up front, but only to choose the shard whose delete list gets the new place. We don't say whether we have the picture. When the last part is in, the address stops taking writes, and a worker reads the file and hashes it. If the two hashes differ, the upload is refused.

If the picture is new, its row takes that place, and no bytes move. If it's a copy, the cleaner removes it a day later. The cost is one extra read for each file, and a day of storage for each copy.

### Taking a picture down for everyone {#take-down}

Sometimes a picture has to go for all its uploaders, because it's illegal. This is the one delete that should reach every link.

Mark the picture's row as blocked. Every link check reads that row, so within about a minute every link to it says "removed". Then put the file's place on the delete list, and tell the sites to drop the bytes.

Keep the row, even at zero links, so new uploads of the same bytes are refused. For that, the add in step 4 also says `AND NOT blocked`. It changes no row, so the server tries to add the picture as new, finds the blocked row, and turns the upload away.

A resaved copy gets past this. {{fig:look-alikes}} shows why: change one byte, and the hash is new.

{{figure: look-alikes}}

A **perceptual hash** helps here. It's a short value that comes out close for pictures that look alike. Compare new uploads with the blocked pictures, and send close ones to a person to review.

Never use it to merge pictures, though. Two photos taken a second apart can have the same one. Merging them would show Omar someone else's photo under his own link.

Phones may also hide data in the file, such as where the photo was taken. If we strip that out, we do it before the hash, so the stored file never had it.

### Smaller sizes for small screens {#small-sizes}

A phone showing a grid of pictures doesn't need {{picture_size}} for each. So the site asks for a size along with the place.

The sizes belong to the picture, not to a link. So each is made once, for all of its uploaders. The image server makes one when it's first asked for, and stores it beside the file under the same place. The sites keep it by place and size.

Allow only a few fixed sizes, or anyone could make us work by asking for thousands. When the cleaner removes a place, it removes every size there too.

### Listing your own pictures {#own-list}

Step 6 split the rows by picture, so Omar's links are on every shard. His list lives in a second table, split by owner. The two can't change in one transaction, so the second must follow the first.

We use an **outbox**. The transaction that saves Omar's link also saves a note in the same shard: "Omar has a new link". If the link is saved, the note is too. The list worker reads the notes in order and copies each to Omar's list, then marks it done.

{{figure: own-list}}

If the worker crashes before marking, it copies the note again, and a list holds each link once. Deletes travel the same way, after the upload they belong to.

His list is a second or two behind, so his app shows a new picture from the upload's own answer.

### Checking the counts {#count-check}

A bug, or a repair done by hand, can still make a count wrong. Too high only wastes storage. Too low is dangerous: the picture's row goes while someone's link still needs it, and that link says "not found".

So a nightly job checks each shard. It counts the link rows for each hash on the standby, and compares. For each mismatch it goes to the main machine, takes a lock on the picture's row, counts again, and writes the true number.

The day on the delete list is a safety net too. Before the cleaner removes a file, it looks for links whose picture is gone and that have the same hash. If it finds one, the count was wrong. It puts the picture's row back, and raises an alarm.

So the file is saved, but those links are broken until the repair, for up to a day.

An upload that's sent twice is a different case. Omar's phone loses the answer and sends Goat again, so he has two links. To avoid that, the phone gives each upload an id, and the link row keeps it. The second try finds that id with Omar as owner, and gets the first link back.

### A picture everyone uploads at once {#busy-row}

Step 4 made people queue for a picture's row. A change holds it until the standby has it too, about {{commit_ms}}, so one row takes about {{row_changes}}.

Say one viral picture is {{viral_share}} of all uploads at peak. That's {{viral_uploads}}, and it fits.

If it didn't, add people up. The upload servers send adds for a busy picture to one of them. That server gathers a few milliseconds of links, then saves them all in one transaction and adds the total to the count. Nobody gets a link before their transaction is done.

Views are easier. Each site asks about the link once a minute, however many people open it, and sends one question for all who wait.

### If our home region goes dark {#dark-region}

One lost file now hurts everybody who uploaded it. Object storage already keeps each file in several buildings. To survive losing a whole region, keep a second copy of the files and the shards in another one.

The files' second copy is hardly ever read, so it goes straight to a cheap class. Even so, the {{bill_left}} from step 9 becomes {{bill_two}}.

The rows are copied a second or so late, in the order they changed. So the far copy is always a true picture of a moment ago, with its counts and links in step. The files are copied apart from the rows, and can be minutes late.

So if home is lost for good, the last second of links is gone. Pictures first uploaded in the last few minutes may have a row but no file, and their links open nothing. We could confirm an upload only once its file is in both regions, but every new picture would wait longer.

After the switch, a job marks the rows whose file is missing. The next upload of such a picture stores the file and puts its place in the row, and then the older links open too.

A delete that comes undone is worse, so it gets more care. The change is saved at home as usual, and the picture's row is free at once. Only the answer to the phone waits, until the far copy has the delete too. If the far region is down, the link still stops working, and the app shows the delete as pending.

While we switch regions, a site that gets no answer may use its last one for up to ten minutes. So does a site that is cut off by itself. This is the one case where we give up the promised minute: a link deleted just before may work for those ten.
