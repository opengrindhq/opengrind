## The question {#question}

A company runs hundreds of thousands of machines out in the world: ticket kiosks and delivery vans. Some of them are off for weeks. Ravi, who looks after releases, has version 8 of their software ready. Design the system that gets it onto every device, and takes it back if it's bad.

{{figure: question}}

We'll follow version 8 into two devices. Harbour is a ticket kiosk in a ferry terminal. Van 12 is a delivery van that's online only while it's driven. Both run version 7 today.

Here's a problem to keep in mind. A day after {{group_installed}} took version 8, this is what they report.

{{figure: two-groups@reports}}

Is version 8 safe to give to everyone else? {{fig:two-groups}} doesn't hold enough to say. Two things are missing from it. Step 8 adds the first, and step 9 the second.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What are the devices, and how many? | {{fleet}}: ticket kiosks and delivery vans, in a handful of hardware models. Each model has its own package. |
| How are they connected? | Mostly by mobile networks. On a normal day, about {{online_share}} are online at some point. Some are off for weeks. |
| What does an update hold? | The device's whole software, about {{package_size}}, not only one app. |
| What happens today when a device won't start? | Someone drives to it. An update must not be the cause of that. |
| When may a device restart? | Only when nobody is using it: a kiosk between sales, a van when it's parked. With an update to start, a van's computer and modem can stay on for {{park_time}} after it parks. |
| How soon must everyone have a new version? | Days are fine. An urgent security fix should move faster. |

So the system must do five things:

- Get a new version to every device, however rarely it's online.
- Leave a device working when an update fails at any point, with nobody there to help.
- Give a version to a few devices first, and stop it before a fault reaches the rest.
- Take a bad version back.
- Show where every device is, including the ones we can't hear.

We're not building or testing the version itself. It reaches us as one finished package. We're also not sending live commands, such as unlocking a van, or changing single settings.

## The numbers that matter {#numbers}

These sizes are assumptions, so say them as assumptions.

Each device asks our servers for news every {{check_in_every}}. From the whole fleet, that's {{check_ins}}. One database takes about {{db_writes}}, so our servers are not the hard part.

A van needs {{download_time}} online to fetch one package, and a drive gives it {{van_drive}}. So a download has to survive being cut off.

The first group to get a version is {{first_share}} of the fleet. In a day, at most {{group_installed}} install it: the {{online_share}} that come online, if each has time to finish. Our example uses that number. It's what we can judge a version on before anyone else gets it.

{{all-numbers}}

## Step 1: Let each device ask for its version {#ask}

Ravi's first script connects to each device in turn and sends it version 8. It fails on both of ours. Harbour's mobile network accepts no calls from outside, and Van 12 is switched off.

> Think first: Version 8 is ready. How does Van 12, switched off right now, find out?

Turn it round, and let the device call us. A small program on each device, the updater, asks our update server a question: "I'm Harbour, this model of kiosk, and I run 7. What should I run?" It asks every {{check_in_every}}, and whenever it comes online. Asking again and again like this is **polling**.

{{figure: call-or-ask}}

The server looks in its database and answers "8", with a link to the package. For now the answer is the same for every device. Ravi sets it through a release service, a small web tool of ours that stores the package and writes the version into the database.

| Option | Verdict |
|---|---|
| Our server connects to every device | Breaks: mobile networks block calls from outside, and a device that's off misses its turn |
| Every device keeps a connection open to us | Works at a cost: news arrives in a second, but we hold a connection per device, and one that was off must still ask when it returns |
| Every device asks, every few minutes | Our pick: one short request, and a device that was off needs no special case |

The cost is a delay. A device that's online hears of a change up to {{check_in_every}} late, which is fine for a release that takes days. All together the fleet makes {{check_ins}}, and a few small servers and one database take that easily. Each device asks at its own random moment, so they don't all come at once.

When Van 12 is next driven, it asks and hears "8". Now it has to get the package, over a poor link, on short drives.

## Step 2: Finish a download in short drives {#chunks}

Van 12 needs {{download_time}} online to fetch version 8. A drive gives it {{van_drive}}. If each drive starts again from zero, it never finishes.

> Think first: The package takes {{download_time}} to fetch, and Van 12 is online for {{van_drive}} at a time. What do we change?

Cut the package into chunks of {{chunk_size}}. The release service does this once, when Ravi hands it over.

It also writes a **manifest**: a small file that lists the chunks in order. Beside each one is its hash, a short fingerprint worked out from its bytes. Change one byte, and the hash changes.

Van 12 fetches the manifest, then the chunks one at a time. It checks each against its hash, and keeps it on disk. When the link drops, only the chunk on its way is lost. The next drive starts at the first one that's missing.

{{figure: drives}}

The package is {{chunks}}, and one drive brings in {{drive_chunks}}, as {{fig:drives}} shows. After the second drive Van 12 holds {{two_drives}}. The third brings the last {{last_chunks}}.

| Option | Verdict |
|---|---|
| Start again on each drive | Breaks: no drive is long enough |
| Go on from the last byte of one big file | Works at a cost: a damaged byte shows only at the end, and then all of it is fetched again |
| Chunks, each checked as it arrives | Our pick: a cut link or a bad byte costs one chunk |

A chunk never changes once it's made, so it's easy to copy. The chunks sit in file storage behind a **CDN**: servers near the devices that keep copies. The update server only sends short answers.

The van still pays for all {{package_size}} of mobile data. Go deeper has a way to send less. And one thing should bother you. Every chunk matches the manifest, but who wrote the manifest?

## Step 3: Refuse a package we didn't make {#signed}

Someone breaks into the package storage. They swap the chunks for their own, and swap the manifest to match. Every hash is right, and every device would install their software.

> Think first: Every chunk matches the manifest. Is it safe to install?

No. A hash shows that a chunk is the one the manifest names. It doesn't show who made the manifest.

HTTPS, the lock on a web address, doesn't help either. It proves that a file came from our server. The swapped files do come from our server, because the storage behind it was changed.

So sign the manifest, which is called **code signing**. A signing service holds a private key, and turns the manifest into a signature that only that key can make. Every device got the matching public key at the factory. With it, a device can check a signature but not make one.

{{figure: swapped}}

Before installing, the device checks the manifest's signature, then every chunk against the manifest. If either is wrong, it deletes the package and tells us. One signature is enough for all {{package_size}}, because the manifest holds every chunk's hash.

The manifest also names the version and the hardware model it's for. So a kiosk refuses a van's package, even one that we signed.

The cost is that everything now rests on one key. Whoever holds it can sign for the whole fleet. So it stays inside the signing service, apart from the storage and the update server, and two people must approve each use. Go deeper covers what to do when a key is stolen.

Harbour now holds a good copy of version 8. Next, it has to put it in place of the software it's running.

## Step 4: Survive a power cut mid-install {#two-slots}

Harbour writes version 8 over version 7. Halfway through, a cleaner pulls the plug. The disk now holds half of each, and neither one starts.

{{figure: slots@one-slot}}

> Think first: Halfway through writing version 8, the power goes. What must still be on the disk?

A whole version that can start. So never write over the software that's running. Give the disk two slots, A and B, each big enough for a complete version. These are **A/B partitions**, a partition being a fixed part of the disk.

{{figure: slots@two-slots}}

Harbour runs 7 from slot A. It writes 8 into slot B, and goes on selling tickets meanwhile. Pull the plug now, and it starts 7 from A as if nothing had happened, then carries on filling B.

When B is complete and checked, Harbour waits until nobody is using it. Then one small record on the disk changes to "start from B", and it restarts.

That record must survive a power cut too. So the disk holds two copies of it, each with a number and a hash. Harbour writes over the older copy. If the power goes halfway, that copy's hash is wrong, and the other copy still counts.

| Option | Verdict |
|---|---|
| Write over the running version | Breaks: a power cut leaves nothing that starts |
| One slot, and a tiny rescue system beside it | Works at a cost: less disk, but the kiosk is out of service for the whole install, and a failed one has to download a version before it works again |
| Two full slots | Our pick: out of service for one restart, and the old version stays ready |

This costs disk for two versions. Tickets, settings and logs live in a third part that both versions use. Installing doesn't touch them. A new version may change them once it runs, and that matters when we go back.

Version 8 has now arrived whole. That doesn't mean it works.

## Step 5: Start version 8 on trial {#trial}

Imagine that version 8 hangs on its first screen. Slot A holds a version 7 that works. But the record says "start from B", so every restart hangs again. We can't tell Harbour anything, because the part that would listen never started.

> Think first: Version 8 is whole and signed, and hangs as it starts. Who puts version 7 back?

Something outside version 8 must, because the part that hangs can't also be the part that rescues. So the first start from B is a trial, run by the **bootloader**: the small program that starts first when the power comes on, and picks a slot.

On a kiosk, the bootloader gives B {{tries}}. Before each one it sets a **watchdog**, a timer in the hardware that restarts the device when it runs out. Version 8 has {{trial_time}} to show that it works. The ticket screen must open, the card reader must answer, and the update server must be reached.

Only when all three pass is B marked as good, and on trial only that mark stops the timer. Suppose any part that still runs could stop it. Then a version with a frozen screen would pass, because its other parts run.

{{figure: three-tries}}

Version 7 comes up and reports "went back from 8", and why. Going back needed neither us nor the network.

The count of tries is kept on disk, and a power cut in the middle of a trial uses one up.

A van gets a single try. It can stay on for {{park_time}} after it parks, and one failed try is over in {{van_trial}}, with version 7 back. If the driver leaves early, the try goes on as they drive. If the van is switched off instead, its one try is used, and it starts 7 the next time.

A good version can fail its trial too. The network can drop at the wrong moment, or our own servers can be down. Then Harbour runs 7, as it did yesterday, and is offered 8 again another day. A version that hung isn't offered to it again.

Going back by mistake costs a retry. Staying by mistake costs a visit. So every doubt goes back.

{{figure: slots@trial}}

The cost is time out of service. At worst, all {{tries}} run to their full length. With the restarts, the kiosk sells nothing for {{worst_trial}}. A driver who leaves in the middle of a failing try has no working computer for up to {{van_trial}}. And everything now rests on the bootloader, so an ordinary update never touches it.

One device can now take an update and look after itself. Ravi has {{fleet}}, and sees none of it.

## Step 6: See where every device is {#whole-fleet}

A month after the last release, Ravi's page says 92% of devices run version 7. It hasn't moved for a week. Is the release stuck, or is it finished?

> Think first: The page says 92% and hasn't moved for a week. What else must it show?

It must show where the other 8% are. So keep one row for each device: what it runs, the step it has reached, and when we last heard from it.

{{figure: device-rows}}

The check-in from step 1 already carries all of this. That makes it a **heartbeat** as well: a regular message that says a device is still alive. Pier, in {{fig:device-rows}}, is on its way to version 7. Quarry hasn't been heard from for weeks.

Ravi's page counts the rows.

```sql
-- a month after version 7 went out
SELECT CASE WHEN last_heard < now() - interval '7 days' THEN 'not seen'
            WHEN runs = 7                               THEN 'on 7'
            ELSE 'on the way' END AS state,
       COUNT(*) AS devices
FROM devices
GROUP BY state;
```

The three parts always add up to the whole fleet. A device can't drop out of the count by going silent.

{{figure: fleet-bar}}

So the release isn't stuck. In {{fig:fleet-bar}}, 276,000 devices run version 7, which is the 92%. Another 3,000 are on the way. The last 21,000 haven't been heard from for {{away_after}} or more, and the page can list them by site. Leave those 21,000 out, and the page would say 99%, as if they didn't exist.

The cost is one small write for each check-in. At {{check_ins}}, one database does that work, and counting {{fleet}} takes well under a second. No stream and no second store are needed.

Ravi can now watch a release. But he still gives it to everyone at once.

## Step 7: Give version 8 to a few devices first {#few-first}

The trial watches version 8 for {{trial_time}}. A fault that takes hours to show passes every trial. By the time we saw it, every device that's online could have it.

> Think first: Version 8 passes its trial, and breaks some hours later. How do we keep that from reaching everyone?

Open the release in groups. First {{first_share}} of the fleet, then {{second_share}}, then {{third_share}}, then everyone. Before each opening, watch the devices that have it for {{group_wait}} after they install. Some install late in the first day, so a group takes about two days.

The first small group has a name, the **canary group**: a few devices that meet a fault before the others do.

The server has to choose the group, and give the same device the same answer each time. So it hashes the device's id together with the version, which gives a bucket from 0 to 99. While the release is open to {{first_share}}, only bucket 0 is told "8". The rest are told "7".

{{figure: buckets}}

Harbour and Van 12 fall in bucket 0, so they hear about version 8 on the first day. Market, another kiosk, falls in bucket 37. It hears "8" only when the release opens to {{third_share}}. Opening wider adds buckets, and nobody drops out.

The version is part of the hash, so the same devices don't go first every time. The hash runs inside each hardware model, so every model is in the first group. One in a hundred of a rare model would be a handful, too few to show anything. So a rare model puts at least {{rare_group}} in the first group.

| Option | Verdict |
|---|---|
| Only the devices in our own office | Works at a cost: a good first hour, but they have good Wi-Fi and few models, so they miss what fails outside |
| The first devices that happen to ask | Breaks: those are the best connected ones, so they aren't like the fleet |
| A share picked by hash, within every model | Our pick |

Even a perfect version now takes days to reach everyone. And the first group, {{first_group}}, takes the risk for the rest.

Version 8 is on its first devices. Someone has to say whether it's going well.

## Step 8: Decide whether version 8 is healthy {#gate}

After a day, 46 devices on version 8 have reported failed card sales. Is that version 8's fault, or a normal Tuesday?

> Think first: 46 devices on version 8 report failed card sales. What do you need to know before you call that bad?

You need to know how many there would have been anyway. So compare with version 7 at the same time. Bucket 99 is the last one a release opens to, so its devices are still on 7. It's our **control group**: similar devices kept on the old version, to compare with.

{{figure: two-groups@gate}}

On version 7 the count is 48. So 46 is a normal day.

The two groups must be alike. Every device on 8 was online long enough to fetch it. Bucket 99 also holds devices that were off all day, and those can't fail a sale. So we take from it only the ones that could have installed 8 too. Their check-ins show it: {{download_time}} online in all, then free to restart.

We watch each device for {{group_wait}}, its day. A device getting 8 tells us "starting 8" just before it restarts, and its day begins there. For one on 7, the day begins when it could have installed. The device's row keeps when its day began and, afterwards, how it ended.

A **gate** makes the check. It's a job that runs every few minutes, by a rule written before the release starts. It counts failed sales and crashes in both groups. On 8, it also counts devices that went back.

It compares the whole groups, and then each hardware model with itself. Each model has its own package, and a fault in one would be thinned out among the others.

- If 8 is no worse than 7, within an agreed margin and on enough devices, the gate opens the next group. Go deeper works out how wide the margin must be.
- If 8 is worse, in all or in one model, it stops the release and calls Ravi.
- If it can't tell, it doesn't open.

| Option | Verdict |
|---|---|
| Ravi watches a graph and decides | Works at a cost: fine for one release, but not at night, and it's hard to be strict about your own version |
| A fixed limit, such as 50 failures | Breaks: a holiday, or an outage at a card network, goes over it on any version |
| The same count on version 7, at the same time | Our pick |

We opened version 8 to {{first_group}}, and {{group_installed}} took it. That many can show a jump in failures, but not a very small rise. Nor can one day show a fault that takes a week. So before each later opening, the gate looks at the new, bigger group, and again at the devices from the earlier ones.

The costs are a wait for each group, and a share of the fleet kept back. The match is also rough. Version 8's group had to get through a real download and a trial, so it leans a little in version 8's favour.

By everything the devices report, version 8 is as good as version 7. The gate is about to open {{second_share}}.

## Step 9: Count the devices that went quiet {#quiet}

Harbour passed its trial and ran well for six hours. Then version 8's modem driver hung. Harbour can't send a report, so in the gate's count it isn't a failure. It isn't there at all.

> Think first: Failed sales are the same on versions 7 and 8. What could still be wrong, and not be in any report?

{{figure: harbour-day}}

The worst fault is the one that cuts a device off, and it makes the reports look better. Judging only by the devices that can still answer is **survivorship bias**.

So start from every device that told us "starting 8", even one that never came back from that restart. Ask how many we can still hear. Of {{group_installed}}, 96 ended their day with {{quiet_after}} or more of silence. Some of that is normal, because kiosks get switched off and vans get parked. So compare again.

{{figure: two-groups@quiet}}

On version 7, 24 are quiet. Four times as many is no accident. The gate now counts a quiet device as a failed one, on both versions. Version 8 is clearly worse, and the gate stops the release.

We chose {{quiet_after}} because it's longer than most kiosks are off at night, and it fits inside a device's day. But it catches only silence that starts in the first {{quiet_after}}. A modem that dies at hour 15 hasn't been quiet long enough when the day ends, so the gate passes it.

The gate's second look at the same devices, before the next opening, finds those. By then the fault has reached {{second_share}} of the fleet, but not the rest.

One row can't tell Harbour from a parked van that runs 8. Both last said "running 8", and then nothing. Only the counts of the two groups can.

The costs are time and detail. Silence takes hours to mean anything, so this check is never quick. And the counts don't say why a device is quiet, only that more of them are.

No new device gets version 8. But {{group_installed}} already run it, and some of the quiet ones can't hear us.

## Step 10: Take version 8 back {#undo}

The gate has stopped the release. That changes nothing on the devices that already run version 8, and an order from us won't reach Harbour.

> Think first: Version 8 cut Harbour's own connection. How does Harbour get back to version 7?

Version 7 is still in slot A. So going back, called a **rollback**, is one restart, with nothing to download.

For a device we can hear, 8 is marked as withdrawn. On a gap as wide as this one, the gate does that itself, at three in the morning too. On a small gap it only stops the release, and Ravi decides. At the next check-in, the server answers "7". An idle kiosk that's online is back within {{undo_time}}.

For a device we can't hear, the device needs a rule of its own. A version counts as new for its first {{new_for}} of running. If a new version goes {{no_contact}} without reaching the update server, and the other slot still holds a complete good version, the device restarts into it.

Who runs this rule? The updater is part of version 8, so it may be broken too. It only keeps a count on disk: the hours since our server last answered. At {{no_contact}} it restarts the device. The choice belongs to the bootloader, which reads the count at every start and picks slot A. Go deeper covers an updater that hangs.

{{figure: come-home}}

Harbour does this alone, as {{fig:come-home}} shows. Version 7 starts, its modem works, and it checks in: "went back from 8, no contact". That report also tells Ravi where to look for the fault.

Three details make the rule safe.

- Both clocks count only the time a device is switched on. A van that spent a month in a garage doesn't go back as it wakes.
- {{no_contact}} is longer than a normal gap in coverage, so few devices go back for nothing.
- Version 7 isn't new. So a site with no network goes back once, and doesn't flip between the two.

{{figure: slots@undo}}

| Option | Verdict |
|---|---|
| Send version 7 again, as a new release | Works at a cost: only for devices we can hear, and each one downloads the whole package |
| Restart into the slot that still holds 7 | Our pick |

There are three costs. A site whose network fails for that long goes back, although 8 is fine there. Its row then says "went back", so the server keeps answering "7", though its bucket is open. Once 8 is open to everyone, it's offered 8 again.

A new version always goes into the slot that isn't running. When 8 runs from B, version 9 will be written over the 7 in A. After that, going back to 7 means a download. And 7 must be able to read what 8 saved, which Go deeper covers.

The fix goes out as version 9, never as a second version 8. The devices that are on have gone back. Van 12 isn't one of them.

## Step 11: Wake a van after five weeks {#long-offline}

Van 12 fetched its last chunk as it pulled into a repair garage. The battery came out before it could restart. Five weeks later it's switched on, and its updater's own note says "8 is ready, restart when parked". Version 8 was withdrawn a month ago.

> Think first: Van 12 wakes with version 8 ready to start. What must it do first?

It must ask again, because an old answer shouldn't count. A device restarts into a new version only on an answer less than {{permit_time}} old. That's longer than {{check_in_every}}, so a device that's online always holds one.

With no fresh answer, it stays on 7 and keeps asking. It loses nothing by that. With no network, the trial would fail anyway.

{{figure: five-weeks}}

What should the server say to a van that missed so much? It keeps no list of missed orders. It keeps the **desired state**: the version each device should run now. It works that out from today's rules, which are the model, the bucket, how far the release is open, and what's withdrawn.

| Option | Verdict |
|---|---|
| Keep a queue of orders for each device | Breaks: the van works through old orders in turn, and the first one starts the withdrawn version |
| Keep only what it should run now, and ask before the restart | Our pick |

By now version 9 is open to everyone. So Van 12 isn't told "start 8, undo 8, then start 9". It's told "9", and writes it over the 8 in slot B. A package holds the whole software, so the van can go straight from 7 to 9.

{{figure: slots@long-offline}}

The cost is that a device can't start a new version while it's offline, even one it has ready. And 9 must be able to read what 7 saved, since a van may skip the versions between.

That's also how a release ends. It's done when every device seen in the last {{away_after}} has it. The rest are a list by site, and each one gets the right answer whenever it wakes.

## The final design {#final}

Here's the whole system. The updater, the bootloader and the two slots are on every device. The rest is ours.

{{figure: map}}

Two flows run through it. The first is Market taking version 9 on an ordinary day.

{{figure: flow-update}}

The second is a group being judged.

{{figure: flow-group}}

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on the device, then on the decision to go on or stop. The servers are easy here, and saying so early is a good sign. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: the devices, their links, who can visit one, when it may restart |
| 9 | Steps 1 to 3: asking, chunks, a signature |
| 10 | Steps 4 and 5: two slots, and a start on trial |
| 12 | Steps 6 to 9: the fleet's rows, groups, the gate, the quiet devices |
| 8 | Steps 10 and 11: going back, and a van that slept |

Do only the sums that decide something. Here they are the check-ins, the download against a drive, and the size of the first group.

Expect a push on one of these. Each is answered under Go deeper.

- Version 8 changed the saved data. Can you still go back?
- How small a fault can your first group show?
- The signing key is stolen. What now?
- How do you update the updater?
- Your own servers go down in the middle of a release.
- A security fix can't wait for days.

What each level should show:

{{levels}}

## Recap {#recap}

We followed one version into two devices, and fixed it wherever it broke.

1. A device that's off or can't be called: it asks us.
2. Short drives: chunks, each checked, and never fetched twice.
3. A swapped package: a signature on the manifest.
4. A pulled plug: two slots.
5. A version that hangs: a trial, with a timer outside it.
6. A fleet nobody can see: a row per device, and three parts that add up.
7. Faults that take hours: a few devices first.
8. A normal bad day: the same count on version 7.
9. Devices that can't report: count the quiet ones too.
10. A version to take back: one restart, on our word or by the device's own rule.
11. A van that slept: the version it should run now, and a fresh answer before it restarts.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### When version 8 changes the saved data {#saved-data}

Both slots use the same tickets and settings. If version 8 rewrites them in a new form, version 7 can't read them, and going back breaks the kiosk.

{{figure: shared-data}}

So a version that adds a new form keeps writing the old one beside it. Version 7 reads the part it knows, and ignores the rest. The old form goes away one release later, when nobody needs to go back past it.

A van that skips versions can miss that one release. So each manifest also names the oldest version its package can follow. The server sends an older device to a version in between first.

### How small a fault the first group can show {#gate-size}

Take two groups of {{group_installed}}, both on version 7, where {{quiet_share}} are quiet on a normal day. They won't have the same count. Chance alone sets them up to {{chance_first_devices}} apart about 19 times in 20.

{{figure: chance}}

So the margin for quiet devices must be wider than that. Harbour's group was 72 devices apart, far outside it. A rise of five or ten devices would not have shown.

Each count has its own margin. Failed card sales are more common, at {{failed_share}} on a normal day. There, chance sets the two groups up to {{chance_failed}} apart.

A bigger group shows a smaller fault, as {{fig:chance}} shows. At {{second_share}} the group is ten times as big, and we compare it with ten buckets that are still closed. The gap from chance falls to {{chance_second}}.

Inside one model the groups are smaller, so its margin is wider. A rare model is the hard case. Its {{rare_group}} can show only a disaster, so watch it for longer.

Looking often also fools you, since each look, and each model, is another chance to be unlucky. So the gate opens a group on one look, at the end of the wait. Its early looks can only stop a release, and only on a much bigger gap.

### Old versions and stolen keys {#keys}

Version 5 had a hole, and its package is still correctly signed. Someone who controls the storage could offer it again. So each device keeps an **anti-rollback counter**: the lowest version number it will still start.

The counter lives in the bootloader's own protected storage. We raise it only when nobody needs to go back past it.

If the signing key is stolen, we need a new one on every device. So each device leaves the factory with two public keys, one in use and one spare. The spare's private half is kept offline. We sign the next package with the spare, and that package removes the stolen key and brings a new spare.

What stops the thief from removing the spare first? The public keys sit in the bootloader's protected storage, and it accepts a change of keys only when the spare signed it. The key in use can sign software, never keys.

A van that was off during the change still trusts the stolen key when it wakes. It asks our update server first, as in step 11, and gets the package signed with the spare. So keep that package for as long as any device may need it.

### Updating the parts that do the rescuing {#updater}

The updater lives in the slot with everything else, so version 8 brings its own. If that one is broken, the device can never update again. So the trial tests it too: version 8 must check in, and fetch and check one chunk, before B is marked as good.

After the trial, the watchdog still runs, and the updater resets it each time it saves its count of hours without contact. The bootloader decides on that count, as in step 10. If the updater hangs, the watchdog restarts the device within {{trial_time}}. The bootloader then adds those {{trial_time}} to the count itself. So an updater that hangs again and again still reaches {{no_contact}}, and the bootloader picks the old slot.

One case is left: an updater that runs, and saves a wrong count. Nothing outside it would notice. That's why the updater is kept small, and why the trial makes it do a real download.

The bootloader has nothing under it to rescue it. So it's kept tiny and changes rarely, in a release of its own that opens more slowly. The device keeps two copies of it, and the hardware starts the second if the first is damaged.

### When our own servers fail {#our-side}

If the update server or its database is down, devices get no answer. If the gate is down, no new group opens. Neither changes what a device runs at once. Two things can still send a device back: a trial that can't reach us, and the no-contact rule.

A failed trial costs little. The device runs the old version, and is offered the new one another day.

"Withdrawn" is a write we must not lose. If a copy of the database that never got it took over, we'd offer version 8 again. So it's saved on two databases before Ravi's page says it's done.

After an outage the whole fleet comes back at once. Each device waits a random part of {{check_in_every}} before it asks, so they spread out again.

The no-contact rule costs more. If we were down for {{no_contact}}, every device on a new version would go back, although nothing was wrong with it. So a device that can't reach the update server looks for a small file on the CDN, signed and dated. If the file says that we're down, the device's clock stops.

### Sending less than the whole package {#less-data}

One release to everyone is {{fleet_bytes}}, mostly over paid mobile links. Most of it hasn't changed since the last version.

The manifest already helps. The updater works out the hashes of the chunks in the slot that's running, copies the ones that match, and fetches only the others. This works only if the package is laid out so that unchanged files stay in the same place. A **delta update** goes further and sends the changed bytes, but needs one file for each version a device may come from.

Kiosks at one site can also pass chunks to each other. That's safe, because each chunk is checked against the signed manifest wherever it came from. And the device still checks the finished slot as a whole before it starts it.

### A security fix that can't wait days {#urgent}

Use the same groups, with hours between them. Be clear about what that gives up. With two hours' wait, nobody can be quiet for {{quiet_after}}, so the gate can't see a fault like Harbour's.

Never skip the first group. A fix written in a hurry is the likeliest to be bad, and even two hours catches one that fails its trial.

A kiosk that's busy all day may never find a quiet moment. So an urgent release carries a deadline. When it passes, the kiosk finishes the sale on its screen, shows a notice, and restarts.
