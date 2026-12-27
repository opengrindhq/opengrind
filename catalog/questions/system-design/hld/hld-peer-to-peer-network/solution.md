## The question {#question}

Lena filmed her choir's concert, and called the video Harbour. Theo wants a copy. Design a network where people's own laptops share files and send each other messages, and no server holds any of it.

{{figure: question}}

Theo starts downloading from Lena's laptop, and after ten minutes she shuts it. Someone called Cy has the video too, but Theo doesn't know that. We'll follow Harbour until it's whole on Theo's laptop.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many laptops, and how long do they stay? | About {{online}} online at once. Half of those online now will be gone {{stay}} from now. |
| Is any server allowed? | None may hold files, messages or the list of who has what. The app may ship with a few addresses to start from. |
| How does someone learn that a file exists? | A friend sends a link. Searching by words is out for now. |
| Must a file stay available when nobody who has it is online? | No. The app should say so, and keep looking. |
| Can every laptop be called from outside? | No. Only about {{reachable_share}} can. The rest sit behind home routers. |
| How badly may they behave? | Plan for {{liar_share}} of them sending bad data, lying or staying silent. Expect one attacker who wants to hide one file. |
| What about a message to someone who's offline? | It should reach them if they're back within {{message_days}}, and only they may read it. |

So the network must let a new laptop join, find who has a file from its link alone, catch every changed byte, and deliver a private message. A download should start within about ten seconds when someone online has the file.

We're not building search by words. We don't hide who downloads what, and nobody can remove a file from everyone's laptops.

## The numbers that matter {#numbers}

These are assumptions, agreed with the interviewer. Each one decides something later.

- **{{online}} online.** Nobody can ask them all, and keeping a list of them all isn't free.
- **Half are gone within {{stay}}.** Whatever a laptop holds for others needs copies, and has to be renewed.
- **A home line sends {{home_upload}}.** One sender is slow, and a search that reaches everyone would fill the line.
- **{{reachable_share}} can be called from outside.** The rest need help before anyone can reach them.
- **{{liar_share}} may lie.** No single answer can be trusted.

{{all-numbers}}

## Step 1: Send a file from one laptop to another {#two-laptops}

Lena has Harbour, Theo wants it, and no server may hold it for them. So her laptop has to send it to his.

> Think first: Lena has a video and Theo wants it. What's the least that gets it to him with no server in between?

Lena's app listens for calls. She sends Theo a link that holds two things: her laptop's address, and the file's name. Theo's app calls that address and asks for the file, and her app sends it.

{{figure: direct}}

Usually one computer only asks (a client) and another only answers (a server). Here each app does both. So each laptop is a **peer**: a client and a server at once.

For now, let's assume two things that aren't true: any laptop can be called, and everyone tells the truth.

This works, at a cost. Lena's laptop must stay open the whole time, and Theo gets the file only as fast as her home line can send. For {{file_size}}, that's about {{one_sender}}.

The bigger gap: Theo has some bytes, and nothing tells him they're the ones Lena filmed.

## Step 2: Know the file is the right one {#right-file}

One byte of Harbour might change on the way. Or someone hands Theo a different video with the same name. Both look like a finished download.

> Think first: The download finished. How can Theo tell that it's Lena's video and not something else, without calling her?

Put the check in the link.

> Know first: a hash function turns any bytes, however many, into one short value. The same bytes always give the same value. Change one byte and the value is completely different. For a good one, such as SHA-256, nobody has ever found two inputs with the same value.

So the link now carries Harbour's hash instead of its name. Theo's app hashes what arrived, and compares. If the two match, it's Lena's file, whoever sent it.

{{figure: check-file}}

Naming a thing by the hash of its bytes is **content addressing**. This is what makes strangers useful: Theo needs a true link, not an honest sender.

The sender can't just send the hash along with the file. One who changes the file would send the hash of the changed file. The hash has to come from someone Theo trusts, and that's the friend who gave him the link.

A changed file has a new hash, so it needs a new link. Go deeper shows a link that follows a file through its versions.

One problem is left. The check runs only when the whole file is in, so one bad byte throws away {{file_size}}. And Lena may leave long before the end.

## Step 3: Keep downloading when the sender leaves {#laptop-closes}

Ten minutes in, Lena shuts her laptop. Theo has a quarter of the file, and can't tell whether it's good.

> Think first: Lena's laptop shuts with a quarter of the file sent. How can Cy carry on from there, and how does Theo catch a bad part at once?

| Option | Verdict |
|---|---|
| Start again from another sender | Works at a cost: a sender must stay for {{one_sender}}, and half leave within {{stay}}. So {{lost_tries}} of tries are cut off and thrown away |
| Continue from the same byte on Cy's copy | Works at a cost: a bad byte shows only at the end, and nobody knows whose it was |
| Cut the file into pieces, each with its own hash | Our pick |

Cut Harbour into pieces of {{piece_size}}, and hash each one. The list of those hashes, in order, is the file's **manifest**. The link now carries the hash of the manifest. From here on, that's the one we mean by Harbour's hash.

Theo gets the manifest first and checks it against the link. Then he checks each piece against the manifest as it lands. A bad piece is thrown away alone, and Theo knows who sent it.

{{figure: pieces}}

Now any piece can come from anyone who has it. Theo asks several peers at once, so it's faster too. And he can pass on a piece as soon as he's checked it.

Why pieces of that size? A bad or lost one costs about a second to fetch again, and the manifest stays small, at {{manifest_bytes}}.

The cost is a small file to fetch first. And part of Theo's own line now goes to sending pieces to other people.

For now, Lena's link also lists the people she knows have the file, so Theo finds Cy there. But next week they may all be offline, while strangers have it.

## Step 4: Decide who knows where a file is {#who-has-it}

The people in the link have gone, and all Theo has left is Harbour's hash. Some stranger online has the file. Asking everyone doesn't fit.

With no server, a search reaches every peer only if peers pass it on. So each line sends about as much as it receives. {{fig:flood}} puts that beside what a home line can send: {{flood_load}} of other people's searches, out of {{home_upload}}.

{{figure: flood@searches}}

> Think first: Theo has Harbour's hash and nothing else. Who among millions should know who has it, if nobody keeps a list?

| Option | Verdict |
|---|---|
| One server that lists every file's holders | Breaks: it's the server we may not have. Switch it off, and no file can be found |
| Ask every peer | Breaks: other people's searches nearly fill every home line |
| Ask your neighbours, and theirs, a few hops out | Works at a cost: finds a popular file nearby, and misses one that only two peers have |
| A rule that names one peer from the hash | Our pick |

The rule must be one that anyone can work out alone. Give every peer an ID: for now, a random number as long as a file's hash. The peer whose ID is closest to Harbour's hash keeps Harbour's record, a short note of who has the file and how to reach them. That peer is Harbour's keeper. What "closest" means comes next.

Lena and Cy leave their addresses with the keeper, and Theo asks it. The keeper holds the record, never the file.

> Know first: write two IDs in bits, and put a 1 wherever they differ. Read that as a number, and it's the distance between them, called XOR. The first bit that differs counts most, so two IDs that start alike are close.

Here are six peers, with IDs of four bits instead of 256. Harbour's hash is 1101.

{{figure: id-tree@who-has-it}}

Finn's ID, 1100, differs only in the last bit, so he's 1 away, and he's the keeper. Dee, the next closest, is 3 away. Lena works that out from the hash, and so does Theo, without a word between them.

A table spread over many peers by a rule like this is a **distributed hash table**, or DHT. It has a cost: every peer keeps records for files it has no interest in. And it answers exact hashes only, never "videos of choirs".

A simpler rule would divide the hash by the number of peers and keep the remainder. But nobody knows that number, and each time it changes, nearly every file gets a new keeper.

So Theo knows the keeper is whoever is closest to 1101. He doesn't know that this is Finn, or where Finn is.

## Step 5: Reach any peer through a few others {#no-full-list}

To see who is closest, Theo could keep a list of all {{online}}. The list fits on his disk. But peers come and go, at least {{change_rate}}, and somebody has to pass on the news of each.

{{figure: flood@news}}

That's {{list_load}} on every home line, about a tenth of it. It goes on all day, whether or not anyone searches. It works. We'd rather spend a few calls on each search.

> Think first: Theo can only keep a short list of contacts. Which peers should be on it, so that he can always get closer to any ID?

Draw the IDs as a tree that splits in half at each bit. Theo keeps one contact in the half he isn't in. Then one in the other quarter of his own half, one in the other eighth, and so on. That short list is his **routing table**.

{{figure: contact-lists}}

A dot stands for any bit, so "1···" is every ID that starts with 1.

To find 1101, Theo asks his contact in that half: who's the closest peer you know? That contact is in the right half already, so its own list covers the right quarter. Each answer settles at least one more bit.

{{figure: id-tree@no-full-list}}

1. Theo, 0010, asks Bo, 1001. Bo names Dee, 1110.
2. Theo asks Dee. She names Finn, 1100.
3. Theo asks Finn. He knows nobody closer, and he has the record: Lena and Cy.

Each peer shares one more leading bit with 1101 than the last. So what's left to search at least halves with every answer. With {{online}}, that's rarely more than about {{halvings}}.

Theo makes every call himself, rather than have each peer pass his question along. So he can see when an answer stops getting closer. When nobody can name a closer peer, he's there.

Other lists do worse. Contacts picked at random are unlikely to know anyone near the end of the search. With only the peers nearest to Theo, it would creep along, a few neighbours at a time.

The cost is time, since the calls go one after another. A search of {{halvings}} takes {{slowest_lookup}}, which fits our ten seconds.

This all rests on Theo knowing Bo and Ana. On his first day he knows nobody.

## Step 6: Join while knowing almost nobody {#first-contact}

Theo installed the app a minute ago. His list of contacts is empty, so he can't ask anyone anything.

> Think first: Theo has just installed the app and has one address. How does he end up with a good contact list?

The app ships with a few dozen addresses of peers that are nearly always on, run by different people. Each is a **bootstrap peer**. Theo calls several of them, and then does one thing: he looks up his own ID.

{{figure: join}}

Say Bo is one of them. Theo asks Bo who's closest to 0010. Bo names Ana, and Ana knows nobody closer. Theo now has Bo in the other half and Ana in the other quarter, which is the very list he used in the last step.

Why his own ID? Each peer on the way names others closer to him, so he meets the ones near him, which are hardest to find by chance. For now, the peers he calls put him on their lists too.

Some parts of his list are still empty. For each, he looks up a random ID in that part, and meets peers there.

Bo's whole list wouldn't do. It's built around Bo's own ID, rich near Bo and thin near Theo.

Theo saves his contacts to disk, so tomorrow he starts from those.

Somebody has to publish those first addresses. If all of them are down, a new peer can't join, unless a friend's link brings an address. Peers already in carry on.

Theo can now find Lena's address. Her laptop is open again. He calls it, and nothing answers.

## Step 7: Call a laptop behind a home router {#behind-router}

Lena's laptop is online. But her router, the box that joins her home to the internet, lets in only replies to calls that began inside. It drops Theo's call. Only {{reachable_share}} of peers can be called from outside.

> Think first: Lena can call out but nobody can call in. Theo is in the same position. How can the two of them talk directly?

Lena calling Theo doesn't help, since his router drops her call too.

| Option | Verdict |
|---|---|
| Ask people to change their router's settings | Breaks: most never will, and many share an address they don't control |
| Send every byte through a peer that can be called | Works at a cost: that peer's line carries the file twice, in and out |
| Meet at such a peer, then talk directly | Our pick |

Lena can call out, so her app calls Bo, who can be reached, and leaves that line open. Bo is now her relay: a peer both sides can reach, who passes small notes between them. Her record says "reach me through Bo".

Theo calls Bo. Bo tells each of them the other's outside address, the one their router shows to the internet. Then both call at the same moment.

{{figure: router@both-call}}

Each router has just seen a call go out to the other side. So it takes the call coming in for a reply, and lets it through. From then on, Theo and Lena talk directly. This is **hole punching**.

It also changes who does what. Only peers that can be called go on contact lists and keep records, so a quarter of them now do that work for everyone. A new peer finds out which kind it is by asking others to call it back.

If Bo leaves, Lena's app sees the line drop. It picks another relay, and stores a new record at once.

Hole punching fails on some routers, which use a new outside address for every call. Then Theo takes the file from anyone else who can be reached. If there's nobody, his app says "found, but can't be reached yet", and keeps trying. A relay passes on only small things, never whole files.

Now the path is complete. Then Finn, who keeps Harbour's record, goes to bed.

## Step 8: Keep a record when its keeper leaves {#keeper-leaves}

Finn shuts his laptop, and Harbour's record goes with it. Lena and Cy still have the file, but nobody can find them. Half of all keepers go like this within {{stay}}.

> Think first: Finn goes offline, and the only record of who has Harbour goes with him. How do we keep it findable all night?

Peers leaving and arriving all the time is called **churn**. We answer it with copies, and we keep renewing them.

- A record goes to the {{copies}} closest peers, not to one.
- Every {{renew_every}}, each holder looks up the closest {{copies}} again and leaves its record with them. New arrivals get one too.
- A record that nobody renews dies after {{record_life}}.

In the small network, keep two copies: Finn, 1 away, and Dee, 3 away. Finn leaves. Theo's search now ends at Dee, and she has the record.

{{figure: id-tree@keeper-leaves}}

At the next renewal, the two closest are Dee and Bo, so Bo gets a copy too.

Copies alone would drift away one by one, and by tomorrow they'd all be gone. Could Finn hand his records on as he leaves? A shut lid gives no warning.

A record must die, because holders leave too.

{{figure: record-life}}

In {{fig:record-life}}, Lena shuts her laptop, and her record runs out by itself. Cy misses one renewal, and his record outlives the gap, because its life is longer than two rounds of renewal. The half hour on top covers a renewal that comes late.

Is {{copies}} enough? Say each keeper leaves within the hour with an even chance, on its own. For all to go, that coin has to land the same way {{copies}} times in a row. It happens about one time in {{all_gone}}.

Keepers can also fail together, when a whole country goes offline. But IDs are random, so a file's keepers are spread over many places.

Contacts get the same copies: up to {{copies}} for each half, quarter and eighth, not one. Theo asks {{asks_at_once}} of them at a time, so a contact that has left costs him little.

There's a bonus. The best of {{copies}} contacts is several bits closer, not just one, so a search now usually takes about {{rounds}}.

The cost is steady work. A holder renews every file it shares, whether or not anyone asks. Everything a keeper holds takes only about {{records_bytes}}. And a holder that has just left stays listed for a while, so Theo sometimes calls an address where nobody answers.

This works when keepers leave. It doesn't yet when they stay and lie.

## Step 9: Find the file when some peers lie {#liars}

A peer on the way tells Theo "nobody has Harbour". It's lying, and Theo can't tell.

His search takes about {{rounds}}, so it leans on that many peers in a row. With {{liar_share}} of them lying, each one is honest three times in four. Five in a row are honest only {{clean_one}} of the time.

> Think first: A peer on the way tells Theo "nobody has Harbour". He can't tell a lie from the truth. What can he do?

| Option | Verdict |
|---|---|
| Peers rate each other | Breaks: liars rate each other highly, and a new name is free |
| Ask again when an answer looks wrong | Breaks: "nobody has it" looks just like the truth |
| Several separate searches, and every keeper asked | Our pick |

So Theo runs {{paths}} searches side by side that share no peer on the way. These are **disjoint paths**. One honest path is enough to reach the keepers.

{{figure: many-paths}}

Count a path as lost if even one peer on it lies, which is harsh. Still, at least one of the {{paths}} is clean {{clean_many}} of the time.

The other {{all_lost}} of the time, his app finds nobody. It says so, and tries again through other contacts, which adds about {{usual_lookup}}. That can help, but the second search may meet the same liars near the file.

Once a path gets there, he asks all {{copies}} keepers and combines their answers. He doesn't go by what most of them say. One keeper with a real record is right, even if every other says "nobody has it".

Lena and Cy need the same care. On a single path, one liar could send Lena's record to the wrong peers, and Theo would ask the right ones in vain. So holders also use {{paths}} separate paths, each time they store or renew a record.

But how does Theo know a record is real? A lying keeper could name people who never had the file.

> Know first: every peer makes a pair of keys. The private key stays on its laptop, and the public key can go to anyone. What the private key signs, anyone can check with the public one. Nobody can make that signature without the private key.

So each holder signs its own record.

```json
{
  "file": "1101",
  "holder": "Cy",
  "holder_key": "Cy's public key",
  "reach": "Cy's address, or his relay's",
  "signed_at": "20:30",
  "signature": "made with Cy's private key, over all of the above"
}
```

A keeper can't invent a holder now. And since the signature covers the file's hash and the time, it can't move an old record to another file, or pass it off as new.

What can still go wrong? A holder can sign, claim the file, and send nothing. That costs Theo {{piece_wait}}, and then he asks another. A bad piece still fails its hash.

It costs about {{paths}} times the calls, for each search and for each renewal. Go deeper adds that up. And "I found nobody" is never proof that nobody has it.

All this assumes liars are scattered at random. An attacker who wants to hide one file won't be.

## Step 10: Stop an attacker from picking its place {#chosen-place}

Someone wants Harbour gone. They run {{copies}} fake peers on one computer, and give each an ID right beside Harbour's hash. Now all the closest keepers are theirs, and every honest path leads Theo to them.

> Think first: One attacker runs {{copies}} fake peers placed right around Harbour's hash. Every keeper Theo asks is theirs. What would make that hard?

One person posing as many peers is a **Sybil attack**. What makes it work here is that an ID is a number the peer picked for itself.

So take the choice away. A peer's ID is now the hash of its public key, and it proves the key is its own by signing. IDs stay spread evenly, so nothing in the earlier steps changes.

That isn't enough, because keys are free. The attacker makes {{grind_keys}} and keeps the few whose hashes land beside Harbour. That takes one processor core {{grind_time}}.

| Option | Verdict |
|---|---|
| An office that hands out IDs | Works at a cost: it stops this, and puts someone in charge of who may join |
| The ID is the hash of the peer's key | Breaks on its own: keys are free, and good places are found in minutes |
| The key's hash, and one place for each block of addresses | Our pick |

So count internet addresses, which do cost money. They're handed out in blocks, long runs of neighbouring addresses, each given to one network. One computer or one home sits in a single block, however many fakes it runs.

A file has {{copies}} places for keepers. We give at most one of them to each block, and only to a peer that answers from there. Each part of a contact list follows the same rule.

{{figure: crowded}}

{{fig:crowded}} draws four places in place of {{copies}}. The fakes on one computer now fill one place, and honest peers fill the rest. Lena follows the same rule when she stores a record, so she and Theo still pick the same keepers.

This raises the price, and doesn't close the door. An attacker who rents addresses in dozens of blocks can still crowd one file, and with nobody in charge, no design rules that out. And honest peers that share a block get fewer places.

Theo now has Harbour, whole and checked. He'd like to thank Lena, but her laptop is shut again.

## Step 11: Leave a message for someone who's away {#friend-away}

Theo writes "Thank you, it's lovely" at midnight. Lena's laptop is shut. By the time she opens it, his will be too.

> Think first: Lena's laptop is shut, and Theo's will be when she opens it. Where can his message wait, and who may read it there?

Lena has an ID, like any file. So the same rule finds her keepers: the {{copies}} peers closest to it. When she's online, they hold her signed address, and Theo calls her as in step 7, through her relay. When she isn't, he leaves the message with them.

| Option | Verdict |
|---|---|
| Theo's app holds it until both are online | Works at a cost: he's up at midnight and she's up at six, so it could wait for days |
| Leave it with one friend they share | Works at a cost: fine while that friend's laptop is open |
| Leave it, sealed, with the peers closest to her ID | Our pick |

Her keepers are strangers, so the message needs two protections. Lena and Theo swapped contact codes when they became friends. A code holds a public key, and a pass: a signed note that lets the friend leave messages.

- Theo signs the message with his private key, so Lena knows it's his. Without that, anyone could write "from Theo".
- He seals it with Lena's public key, so only her private key opens it.

A message only its reader can open, whoever carries it, has **end-to-end encryption**.

It also has to last the night. A file's record should die when its holder leaves. But a message has to outlive Theo's evening. So here the keepers do the renewing, for up to {{message_days}}.

Every {{renew_every}}, a keeper asks the {{copies}} peers closest now which messages they lack, and sends only those. A keeper that has just been sent a copy skips its turn. So each missing copy is sent about once, not {{copies}} times.

{{figure: sealed-note}}

In the morning, Lena's app asks her keepers and opens the message. Several of them hold a copy, so it drops repeats by the message's ID.

Then her app leaves a signed receipt with Theo's own keepers, for him to find. Until it comes, his app keeps its own copy. If all her keepers drop the message, he leaves it again when his app is next open, and it arrives late.

A photo or a video goes as a link, like Harbour.

The cost: her keepers can't read the message, but they can see that one came, and how big it is. Go deeper says what stops strangers from filling her mailbox.

## The final design {#final}

{{figure: map}}

Apart from Theo and what's on his disk, every box is somebody's laptop. The same laptop is a holder of one file, a keeper of another and a peer on the way to a third.

Two flows run through it. In the first, Theo gets a file.

{{figure: flow-fetch}}

In the second, he leaves a message for someone who's away.

{{figure: flow-message}}

Here's what one laptop keeps. File records live only in memory, so a restart loses them. The other keepers still have theirs, and the next renewal brings them back.

{{figure: stores}}

## In the interview {#interview}

Spend your time on finding a file with no list, and on what breaks when peers leave and lie.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how many, how long they stay, who can be called, who lies |
| 8 | Steps 1 to 3: two laptops, the hash in the link, pieces |
| 14 | Steps 4 to 6: a rule for who knows, a short list of contacts, joining |
| 10 | Steps 7 and 8: home routers, copies and renewals |
| 8 | Steps 9 to 11: liars, fakes, a message for someone who's away |

Expect a push on one of these. Each is answered under Go deeper.

- Which piece do you ask for first, and why would anyone send to you?
- What does all this cost a laptop? What about a file everyone wants?
- How do you publish a new version?
- What if the attacker has addresses in many networks?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one file, and added a part each time it got stuck.

1. Two laptops: a link and a call, a hash that proved the file, and pieces that let anyone carry on.
2. Finding it: a rule on IDs said who keeps the record, and a short list of contacts led there.
3. Joining: looking up his own ID gave a new peer that list.
4. The real world: a relay for routers, copies and renewals for laptops that leave.
5. Bad peers: separate searches, signed records, and one place for each block of addresses.
6. A message: the same keepers, signed and sealed.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### Why a search usually takes a few rounds {#five-rounds}

With one contact in each half, an answer settles one bit for sure. With {{copies}} contacts there, a peer names the one that's closest to the target. Among {{copies}} random IDs, the best one usually matches about four more bits.

So each round leaves about one peer in {{copies}}, not one in two.

{{figure: narrowing}}

Four rounds get from {{online}} to the closest few, and one more asks them. That's {{rounds}}, or {{usual_lookup}}.

Both rows start from everyone online, as step 5 did. Since step 7, only {{callable_peers}} are on lists. From there, one contact in each half needs at most about {{halvings_callable}}, and the usual count stays the same.

Dead contacts add waiting. Theo gives up on a contact after {{ask_wait}}. He asks {{asks_at_once}} at once, so any answer moves the search on. Even if a dead one held up every round, it would take {{slow_lookup}}, still inside our ten.

### Who sends to whom {#who-sends}

A holder can stall in the middle of a piece. Theo's app gives it {{piece_wait}}, plenty for {{piece_size}} on a home line, then asks another holder for that piece.

The order of pieces matters too. If everyone asks for A first, copies of A pile up while D sits on one laptop.

{{figure: rare-piece}}

In {{fig:rare-piece}}, only Finn has D. If he leaves, nobody can finish. So each peer asks its holders what they have, and takes the piece that the fewest of them hold. This is called **rarest first**.

Why send at all? Each app sends mostly to the peers that are sending to it, and tries a stranger every so often. That gives a newcomer a first piece to trade. A peer that only takes gets files slowly.

### What it costs a laptop, and a very popular file {#laptop-load}

{{fig:laptop-bytes}} shows what a peer that can be called sends for others each second.

{{figure: laptop-bytes}}

Renewals cost more than searches. A peer shares {{shared_files}} and renews each one every hour, over {{paths}} paths.

The bar for messages is the worst case. Say as many people are away as are online, and every mailbox is full. Then each keeper holds {{mailboxes_each}}.

Half of a mailbox's keepers leave in an hour, so half its copies must be sent again. Keepers take turns at random minutes, so the first sends what's missing and the rest find little to do.

Together, that's {{laptop_total}}, or {{laptop_part}} of a home line.

A very popular file is different. Say {{hot_share}} of all peers want the same video in the same minute, and each asks every keeper. Each keeper would have to send {{hot_load}}, and its line takes {{home_upload}}.

So each search leaves copies behind it. When Theo's search ends, his app gives the signed records to the closest peer on his path that didn't have them. That peer keeps them for a few minutes, and hands them to the next one who asks. That's safe, since records are signed.

The next search meets those records before it reaches the keepers. If their holders send good pieces, it stops there. The more people ask, the further out the copies spread.

The list of holders needs a limit too. Without one, this file would put {{hot_records}} on every keeper. So a keeper lists at most {{holder_cap}} of one file, plenty to download from. One that's turned away waits a few hours before trying again.

A keeper also returns a few holders picked at random, so no holder is swamped.

### Publishing a new version {#new-version}

A hash names one exact file, so Lena can't change Harbour behind an old link. For something that changes, the link holds her public key and a name she picks, such as "harbour-latest". One key can then publish many things.

The hash of those two together says who the keepers are. They store a small signed record: the hash of the newest manifest, and a version number that only goes up.

This record runs out like any other. So everyone who has the file renews it along with their own, and it lives on when Lena is offline. They can't change it without her private key, and a keeper holds on to the highest version it's sent.

{{figure: versions}}

Theo asks all the keepers and takes the highest version that Lena really signed. In {{fig:versions}}, two keepers missed the last update, and one made a version up. Nobody can forge a newer version. But if every keeper he reaches is behind or lying, he sees an old one, and can't tell.

### An attacker with many networks {#many-networks}

Surrounding one file or peer with fakes, so that every search ends with them, is an **eclipse attack**. Step 10 makes it cost addresses in many blocks. A determined attacker pays.

What's a block? In IPv4, the older kind of address, we take all addresses that share the first half, about 65,000 of them. In IPv6 one home gets billions of addresses, so we compare only the first part, the one that names the network provider.

The same trick limits false holders. For one file, a keeper takes at most {{block_cap}} from each block. It isn't one, because honest neighbours can share a block, as Lena and Cy would in one town on one provider. The price is that each block an attacker rents can waste a few of Theo's calls.

Which address counts for a holder behind a router? The one her own router shows when she calls to store the record, not her relay's.

Three more defences help.

- **Check the spacing.** Theo knows roughly how far apart IDs sit near his own. If Harbour's keepers sit far closer than that, he asks everyone within the usual distance, not just the closest {{copies}}.
- **Keep old contacts.** A peer that has been up for hours is likely to stay up. So a new peer never pushes out an old one that still answers, and a flood of fakes can't take over Theo's list.
- **Start from several places.** One lying bootstrap peer could show a newcomer a network of fakes. Several make that harder.

An attacker with enough money can still hide one file for a while. They can't change it, since its hash is in the link.

### When the network splits in two {#network-splits}

A cable between two regions is cut.

{{figure: two-halves}}

Contacts across the cut stop answering and are dropped. The next renewal finds the closest {{copies}} that can be reached, so each side fills up its own set of keepers. A file held only on the far side can't be found, and the app says so.

When the cable is mended, contacts saved on disk join the two sides again. The next renewals go to the {{copies}} closest overall, and the extra copies run out by themselves.

After a power cut, everyone would renew at once. So each app first waits a random time, up to a few minutes.

### What strangers can see, and send {#strangers}

| Who | Can see | Can't see |
|---|---|---|
| Peers on the way, and keepers | Who asks for which hash | The file, unless they fetch it too |
| Other holders | Theo's address, and the pieces he wants | His other files |
| A person's mailbox keepers | That a message came, from which address, and how big it is | What it says |

So who downloads what isn't private. Passing calls through a few other peers would hide more, and be slower.

A mailbox needs a guard, or a stranger could fill it. That's what the pass in Lena's contact code is for. Her keepers take only messages that come with one, and at most {{mailbox_cap}} in all. When it's full, they refuse, and the sender's app keeps the message and tries later.

If a pass leaks, she signs a notice that cancels it. To collect, Lena's app signs a fresh question from the keeper with her private key. Nobody else can empty her mailbox.

A stolen private key opens every message sealed with it. Apps that chat often use a fresh key for each talk and throw it away after, so a stolen key opens little of the past.

### Other ways {#other-ways}

**IDs on a ring,** as in Chord. The keeper is the next peer clockwise, and contacts sit half, a quarter and an eighth of the way round. Searches are about as short. XOR is the same both ways, so a peer learns useful contacts from calls it gets.

**A list server beside the network.** It says who has a file in one call, and the DHT takes over if it's down. It's faster, but here it's ruled out.
