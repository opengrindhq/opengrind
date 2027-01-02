## The question {#question}

On a morning in May, Car 7 drives down Cooper Street with cameras on its roof. Every few metres it takes photos in all directions. Some days later, Maya taps Cooper Street on a map at home. She sees the bakery that stands there, looks around, and walks on down the street.

Next spring Car 9 drives the same street. The bakery is now a bookshop, and the map should show it.

{{figure: question}}

We'll follow one shot the whole way. It's number 412, taken outside the bakery.

Here's a problem. The car's GPS, which works out its position from satellites, puts shots 410 to 414 on the map below. Shot 412 is on River Lane, the next street over. Car 7 never drove there.

{{figure: five-readings@readings}}

How could the system know that? And where should it put shot 412? Step 5 answers it.

## What we're building {#scope}

Ask before you design.

| You ask | They say |
|---|---|
| What does a car record? | A shot every {{shot_gap}}: {{lenses}} at the same moment, facing all around. Also GPS, a motion sensor, and how far the wheels have turned. |
| How much driving is there? | {{cars}}, each about {{drive_km}} a day, on {{drive_days}} of the year. We want {{road_km}} on the map. |
| How soon must a street appear? | Within two weeks. Being right matters more than being quick. |
| How many people look at it? | About {{viewers_day}} a day, all over the world. Each looks at about {{views_each}}. |
| How fast should it feel? | A first view within about {{first_view_goal}} of a tap. A step down the street should take at most {{next_view_ms}}. |
| What about people in the photos? | Every photo is blurred before it's public. What the blur misses is taken down when someone reports it. |
| What if a new drive is bad? | Show the old one. A whole older street is better than a broken new one. |
| Do we have a road map? | Yes. It knows each street and where streets cross. We add the pictures. |

So every shot must come home safely, go to the right place on the right street, and be blurred. People must be able to tap a street and walk along it. And new pictures must replace old ones, with no broken street in between.

We're not planning which roads the cars drive, building the road map, or reading shop signs.

## The numbers that matter {#numbers}

Four numbers decide this design.

| The number | What it decides |
|---|---|
| One car brings home {{drive_day_bytes}} in a day. | The photos can't go over a mobile network |
| With every road driven, there are {{shots_live}} on the map. | We can't measure the distance from a tap to each one |
| One shot, joined into a single picture, is {{pano_bytes}}. | A phone can't wait for the whole picture |
| From storage across an ocean, a first view takes {{first_view_far_s}}. | Copies of the pictures must sit near the viewers |

{{all-numbers}}

## Step 1: Show one street on a map {#one-street}

Maya taps Cooper Street, and wants to see what stands there. Start with one car, one street and one server.

> Think first: We have one car and one street. What's the least we need so that a tap on the map shows what stands there?

Every {{shot_gap}}, the car takes a shot: {{lenses}} at once, with the time and the GPS position. In the evening, someone copies the car's disk to the server.

The server joins each shot's photos into one picture that wraps all the way round. That's a **panorama**. It saves the picture, and a row that says where the shot was taken.

When Maya taps, the server measures the distance from her tap to every shot, and sends back the nearest panorama. Her phone shows the part she's facing. As she drags, it turns the picture.

{{figure: shot-to-view}}

This works for one street. But the server trusts the copy, it trusts the GPS, and it sends whole pictures.

Now follow a shot from a real fleet along the same path, and see where it gets stuck. The first place is the car.

## Step 2: Get a day's photos off the car {#depot}

Car 7 takes {{drive_day_bytes}} in a day. A mobile network would need {{mobile_upload_days}} to send it, and tomorrow there's another day's worth.

> Think first: A car records {{drive_day_bytes}} a day. How does that reach us?

The car doesn't send its photos while it drives. It saves them on its own disks and carries them home to its depot, where it parks for the night.

There it's plugged into a fixed line, with {{depot_line}} to itself. The whole day is sent in {{depot_hours}}.

{{figure: day-to-send}}

| Option | Verdict |
|---|---|
| Send the photos over the mobile network as we drive | Breaks: each day takes {{mobile_upload_days}} to send, so the car falls further behind every day |
| Post the disks to a data centre | Works at a cost: days in the post, and spare disks for every car |
| Carry them to a depot with a fast line | Our pick |

Shrinking the photos in the car doesn't help. To send a day within a day, they'd have to be more than ten times smaller, and the detail we need would be gone for good.

Where do they go? All the cars together bring {{fleet_day_bytes}} on a driving day. One big server would be full in a day or two.

So the photos go straight into **object storage**, such as S3. It keeps files of any size, each under a name, and spreads them over as many disks as it takes. They don't pass through our server on the way.

The cost is that nothing reaches us until the evening, and every depot needs a line that gives each parked car that much. With two weeks to get a street on the map, we can wait.

But the copy runs for hours, and lines drop.

## Step 3: Carry on after the line drops {#chunks}

Car 7 starts its copy at 19:30. At 22:00 the line drops for a minute. The end was in sight, and the whole copy is lost.

> Think first: The line drops hours into the copy. How do we avoid starting again?

Cut the day into pieces. The car packs its shots, in the order taken, into chunks of {{chunk_shots}}. A chunk is {{chunk_bytes}}, which takes a few seconds on the depot's line. Each one has a number and is sent on its own.

An upload service keeps a list of the chunks. When one is in storage, it ticks that number. After a drop, the car asks which numbers are missing, and sends only those. This is a **resumable upload**.

{{figure: dropped-line}}

Take a tiny day of 8 chunks. Chunks 1 to 5 are ticked when the line drops in the middle of chunk 6. When it comes back, the car asks, hears "6, 7 and 8", and sends chunk 6 again from its start.

A chunk may arrive twice, if the car misses our answer. That's harmless: it's saved under the same name, with the same content.

The cost is a small service, and a list with a row for each chunk. Making every photo its own piece would mean hundreds of thousands of rows for each car.

By morning every chunk is ticked. Car 7 needs empty disks for a new day. Is it safe to wipe them?

## Step 4: Wipe the car only when it's safe {#safe-to-wipe}

Not yet. Chunk 17 is ticked because it arrived, but some of it was damaged on the way, and shot 412 is inside. If the car wipes its disks now, someone must drive Cooper Street again.

> Think first: Every chunk has been sent. What must be true before the car deletes its copy?

The car writes down what it took, and we check what we have against that list. It's called a **manifest**. It names every shot, the chunk each one is in, and a checksum for each chunk.

A **checksum** is a short code worked out from a file's bytes. If some bytes change, the code comes out different. The car works it out as the photos are taken, and sends the manifest before any chunk.

When a chunk arrives, the upload service works out the code again, from the file in storage. So we make the tick stricter than in step 3: from now on, only a match earns one.

{{figure: check-then-wipe}}

Chunk 17's codes differ, so it gets no tick, and the car sends it again. If the copy on its first disk is the bad one, it reads the chunk from the second.

When every line is ticked, the car may wipe that day, and not before. So there are always two good copies of each shot. In the car, they're on two disks. Once in storage, each file is kept in more than one building.

The manifest shows one more thing: what was never taken. The car counts up by one every {{shot_gap}}, photo or no photo. If the numbers jump from 437 to 440, two shots are missing, and we know it tonight.

We note every hole. One missing shot is easy to step over. But two in a row leave {{gap_two}} between shots, so that street goes on a list to drive again.

The cost is two sets of disks in each car, with room for a second day in case one night isn't enough.

Shot 412 is safe at last. But its GPS says it was taken on River Lane.

## Step 5: Put each shot on the right street {#path}

Between tall buildings, GPS signals bounce off the walls. They put shot 412 on River Lane, 30 metres from where Car 7 really was.

> Think first: GPS puts shot 412 on the next street. What else do we know that could put it right?

Snapping each shot to the nearest road won't help. The nearest road to a bad reading is the wrong road, so now 412 is exactly on River Lane.

Averaging is better, but still wrong. The five readings are 0, 1, 30, -1 and 0 metres to the side of Cooper Street. Their average is 6 metres, because one bad reading pulls them all.

{{figure: five-readings@average}}

So don't ask where one shot was. Ask what path the whole drive took. We know two things about it.

- GPS says roughly where the car was. Its mistakes jump about.
- The wheels and the motion sensor say how far the car went and how it turned. They can't say where it is, but from one shot to the next they're very close.

Here they say that Car 7 went straight on from 410 to 414, and never swerved. So all five shots must be the same distance to the side.

Four readings say about 0. The fifth is the odd one out, so we trust it less. Shot 412 is on Cooper Street, between 411 and 413.

{{figure: five-readings@path}}

Done for a whole drive, this finds the one smooth path that best fits everything the car measured. That's **sensor fusion**: one answer from several sensors, each wrong in its own way.

A placing worker, a program that runs in the background, does this once the whole drive has arrived. That's on purpose. Later readings help earlier ones. When GPS comes back after a tunnel, it fixes the shots inside the tunnel too.

The cost is the wait for the whole drive. And in a long stretch of bad GPS, the path can still be off by a few metres.

Each drive is now smooth in itself. But two drives that meet can disagree.

## Step 6: Make two drives agree where they meet {#crossings}

Car 7 drove Cooper Street in the morning and Bridge Road in the afternoon. Both paths are smooth. But where the streets cross, the two drives put the same red door 2 metres apart. Walk round that corner, and the world jumps.

> Think first: Two smooth drives put the same door 2 metres apart. How can we tell, and what do we do about it?

Use what the cameras saw. The door is in photos from both drives.

The placing worker looks for small details that are the same in both, such as the door's corners and its number. Each match says how the two shots must lie to each other.

{{figure: red-door}}

A newer drive isn't more exact than an older one. Moving the older onto the newer only copies the newer one's error. We trust both the same here, so they share the 2 metres, and each moves 1 near the crossing. Further along the street, the move fades out.

Think of the shots as a web. There's a tie between two shots wherever we know how they lie to each other, from the wheels, from GPS, or from a matching door. The worker pulls the whole web into the shape that fits all the ties best. That web is a **pose graph**.

A driving day brings {{daily_shots}}, far too many to compare each with every other. So we compare only shots already placed near each other. That's why step 5 comes first.

Sometimes a shot can't be made to fit its neighbours. It gets a mark, and the mark stays with it. We'll use that mark later.

This is the heaviest sum in the system. And two doors that look alike can make a false tie, so many details must agree before we believe one.

The shot is where it should be. But a woman is walking out of the bakery, and her face is clear.

## Step 7: Hide faces before anyone can look {#blur}

The woman leaving the bakery never agreed to be on our map. Every photo must be blurred before it's public.

> Think first: A face is clear in shot 412. Where in the path do we hide it?

Not in the phone. If the phone draws the blur, it has already been sent the clear photo, and anyone can save it.

So keep two stores, with a wall between them. Photo storage holds what the cars took, and nothing that serves viewers can read it. Public storage holds what people see.

{{figure: two-stores}}

Photo workers sit between the two. A photo worker takes a shot, finds the faces and number plates in its {{lenses}}, and paints over those pixels. Only then does it join the photos into a panorama.

It works on the single photos because two photos never meet perfectly. A face on the join can come out cut in half, and then it's harder to find. Only the blurred result crosses the wall.

One shot doesn't depend on another here, so many workers share the day. Each asks the upload service's list for the next chunk. "Working through a day of photos", under Go deeper, counts them.

The cost is that the finder is never perfect. We set it to blur too much rather than too little, so some signs and statues are blurred as well. It still misses a few faces, so every view has a "report" button, and a missed face is taken down.

Shot 412 is safe, placed and blurred. Now Maya opens the map and taps.

## Step 8: Find the shot nearest a tap {#nearest}

The first design measured the distance from the tap to every shot. Now there are {{shots_live}}.

> Think first: There are {{shots_live}}. How do we find the one nearest to a tap without checking them all?

Look only where she tapped. Lay a grid over the map, with cells about {{cell_m}} across. Each cell has a short code worked out from its position, called a **geohash**. So a tap turns straight into a cell's code.

A cell could list its shots, but those change each time a car comes by. Streets hardly change.

The road map already cuts each street into sections, from one crossing to the next. A long road is cut into pieces of at most a kilometre, and the average section is {{section_m}}. So each cell lists the sections that pass through it. That's {{sections}} instead of {{shots_live}}.

{{figure: nine-cells}}

Maya taps near the bottom edge of cell B2. The only street in B2 is River Lane, 26 metres away. Cooper Street is 4 metres away, but it runs through the next cell down.

Reading one cell gives the wrong street. So the server reads that cell and the 8 around it, skips sections with no pictures, and picks the one whose line is nearest.

Each section has one small file: its shots in order, with their positions. Maya's phone gets that file and picks the nearest shot. Now it knows the shot's neighbours too.

Our first server now does nothing but answer taps, so we call it the view server. The cells and sections are in the street database, {{table_bytes}} in all. Two more machines hold replicas, which are full copies.

The view server keeps nothing of its own. So we run several behind a load balancer, which hands each tap to one that's up. One machine could answer {{peak_taps}}, the busiest we get. The others are there so that one can die.

The cost is two lookups instead of one. And in open country all 9 cells can be empty. Then we say there's no street view here.

Her phone knows which shot to show. But one panorama is {{pano_bytes}}.

## Step 9: Send only the part she looks at {#pyramid}

Maya's phone could ask for the whole panorama, all {{pano_bytes}} of it. On an ordinary phone connection that takes {{full_load_s}}. And the phone shows only the part Maya faces.

> Think first: A panorama takes {{full_load_s}} to load. What does Maya's phone really need first?

Cut each panorama into small squares, called tiles, and do it at several sizes. The smallest size is the whole panorama in one tile. It's soft, with little detail, but complete. Each next size has twice the detail each way. This stack of sizes is an **image pyramid**.

{{figure: tile-sizes}}

Maya's phone loads the one small tile first, so she can look around at once. Then it loads sharp tiles, only in the direction she faces, and only at the size her screen can show. That's {{tiles_per_view}} of {{tile_bytes}} each, and they arrive in {{view_load_ms}}. If she turns or zooms, the phone loads the few more it needs.

{{figure: load-times}}

| Option | Verdict |
|---|---|
| Send one smaller panorama | Breaks: it's quick, but she can't read the shop signs when she zooms in |
| Have a server cut out each view she asks for | Works at a cost: every turn is new work, and people rarely ask for exactly the same view |
| Cut tiles at every size ahead of time | Our pick |

The photo worker cuts all the tiles once, right after it joins the panorama. From here on, phones read tiles straight from public storage.

The cost is storage: the smaller sizes add about a third, and one shot is now {{tiles_per_shot}}.

But our storage is on another continent from Maya.

## Step 10: Keep copies near the viewers {#near-viewers}

On a slow evening, one trip across the ocean and back takes {{far_trip_ms}}. A first view needs three of them, one after the other.

1. Ask the view server which street this is.
2. Get that section's file.
3. Ask for the tiles.

Her phone opened its connections when the map loaded, so we don't count those. Then the tiles still have to come down her line. In all that's {{first_view_far_s}}, and we promised {{first_view_goal}}.

> Think first: A first view needs three trips across an ocean, one after the other. Where does the time go, and what would you move?

The time goes on distance, so faster servers won't help. Move the files towards her.

Between our storage and the phones we put a **CDN**: servers in many cities that keep copies of what people there have asked for. Only the first trip is still long. The other two go to a city nearby, and take {{near_trip_ms}} each.

{{figure: trips}}

Now the first view takes {{first_view_near_s}}.

The CDN also takes the load off our storage. At {{peak_views}}, the busiest we get, about {{peak_tile_bytes}} of tiles goes out every second. Nearly all of it comes from the cities.

Copies are usually a worry, because they go out of date. Ours can't. A tile never changes once it's made, and a changed picture gets a new name. So the CDN keeps a copy for as long as it has room.

The one exception is a tile we must delete, such as a face someone reported. We tell every city to drop that one.

The cost is on quiet streets. The first person in a city to open one finds no copy there, and waits the whole {{first_view_far_s}}. Keeping each street's tiles on its own continent helps, since people mostly look at streets near home. Putting every tile in every city isn't an option: they come to {{tiles_live_bytes}}.

The first view is quick enough now. But Maya taps to walk forward, and waits for tiles again at every step.

## Step 11: Have the next view ready before the tap {#walk}

A step down the street should take at most {{next_view_ms}}. But the sharp tiles need {{view_load_ms}} on Maya's own line, however near the copies are.

> Think first: Each step should take at most {{next_view_ms}}, and the tiles take {{view_load_ms}} on Maya's line. How can both be true?

Ask for the tiles before she needs them. The section's file already told her phone which shots come next.

While she looks at shot 412, the phone fetches the small tile of the next two shots each way. It also fetches the sharp tiles of shot 413, in the direction she's facing. This is **prefetching**: fetching what will probably be asked for next.

{{figure: step-ahead}}

The small and the sharp tiles together take {{ahead_ms}}, which is less than most people spend looking at a view. So when she taps, the picture is already in her phone.

Why not load the whole street when she opens it? It's {{street_bytes}}, and she may look at one shot.

Some of what we fetch is never seen, because she may turn round or stop. And if she taps faster than her line can load, she gets the soft picture first, and the sharp one a moment later.

Next spring, Car 9 comes down it with its cameras on, in heavy rain.

## Step 12: Check a new street before showing it {#check-street}

Car 9's photos of Cooper Street are blotched with rain. One camera also failed for a while, so four shots in a row are missing. Show this, and we replace a whole street with a broken one.

> Think first: Car 9's photos of Cooper Street have arrived. What would you check before anyone sees them?

Judge the street as a whole, before anyone sees it. A release worker looks at every shot of the section and asks four things.

1. Is every shot placed, with no mark from step 6?
2. Is every shot blurred?
3. Is there a hole of two or more shots, in the middle or at either end?
4. Could the cameras see?

The ends matter: if a car turned off halfway down Cooper Street, half the street is missing. The photo worker answers the last question while it has the photos open. It saves a score for how clear each one is.

A single "no" holds the whole section. The old pictures stay, and the street goes on the list to drive again.

{{figure: hold-or-show}}

A week later, Car 9 comes back in the sun. This time one shot is missing. The street passes.

Why is one missing shot fine, and two aren't? One leaves {{gap_one}} between its neighbours, so nothing on the street is more than {{shot_gap}} from a shot. Two in a row leave {{gap_two}}, and a shop in the middle is seen only at a slant.

The cost is that one bad stretch holds back a whole section. A street driven for the first time shows nothing until it's driven again.

Car 9's second drive is good. Its shots still have to take the place of the old ones, while people are looking.

## Step 13: Replace a street in one go {#release}

Say we swap the shots in one at a time. Until the last one is done, a walk down Cooper Street goes bakery, bookshop, bakery.

{{figure: two-versions@mixed}}

> Think first: Car 9's street is good. How do we swap it in without anyone seeing a half-changed street?

Never change a street that people can see. Build the new one beside it.

Car 9's tiles all have new names, so they sit beside the old ones in public storage. The release worker then takes the next version number from a counter on the street's row, in one step, so no two jobs ever get the same number. Under it, the worker writes a new section file that lists the tiles. That's version 2 of Cooper Street.

Now one row in the street database changes. "Cooper Street shows version 1" becomes "Cooper Street shows version 2".

{{figure: two-versions@release}}

That's an **atomic switch**: it happens all at once, so a viewer gets the old street or the new one, never a mix.

Maya is at shot 412 when it happens. Her phone already has version 1's section file, and version 1's tiles are still there. So her walk carries on past the bakery. The next person to tap Cooper Street sees the bookshop.

Taking the old street down first would leave a blank one in between, and nothing to go back to.

One danger is left. A slow job for Car 7's old drive might finish late and put the bakery back. So the row also keeps the date of the newest drive it has taken, and the switch looks at that first.

```sql
-- show version 2 of Cooper Street, from Car 9's drive
UPDATE sections
SET version = :version, driven_at = :driven_at
WHERE id = :cooper_street
  AND (driven_at IS NULL          -- a street's first drive
       OR driven_at < :driven_at
       OR (driven_at = :driven_at AND version < :version));
```

The database checks and changes the row in one step. An older drive changes nothing. The same drive is let in only with a higher version number. We need that when a missed face is blurred: the street gets a new version from the same drive.

It's also how we go back. Say version 2 turns out to be wrong after all. We don't return to number 1. We write version 3, a section file that lists Car 7's tiles again, and switch to it with Car 9's date. The rule lets it in. Late jobs still change nothing: Car 7's date is older, and version 2 is lower than 3.

The old tiles stay for a while, so walks like Maya's can finish and we can go back. The cost is the room it takes. Streets also switch one by one, so a walk round a corner can cross from one year into another.

## The final design {#final}

Here's the whole system. Maya's phone touches only the view server and the CDN.

{{figure: map}}

Three flows run through it. First, a night at the depot.

{{figure: flow-night}}

Over the next days, the workers turn that drive into a street. Placing and blurring can run in either order. The release worker waits for both.

{{figure: flow-shot}}

Last, Maya looks. After the first tap, her walk along this section needs only the CDN.

{{figure: flow-walk}}

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Say early that you'll follow one photo from the car to the screen. Here's one way to spend 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what a car records, how soon, how fast, what may be shown |
| 10 | Steps 1 to 4: one street, the depot, chunks, a safe wipe |
| 10 | Steps 5 to 7: the true path, drives that agree, blurred faces |
| 12 | Steps 8 to 11: the tap, the tiles, the CDN, the next view |
| 8 | Steps 12 and 13: check the new street, then switch it |

You don't need the maths of step 5. Say which sensors you have, how each goes wrong, and why the whole drive is fitted at once.

Expect a push on one of these.

- A photo worker dies halfway. What happens to its work?
- How do you line up a whole country, not one crossing?
- What happens at a corner where one street is new and the other is old?
- Someone reports a face. How fast is it gone, and from where?
- A new street turns out to be wrong a day later. How do you go back?
- The street database goes down. What does Maya see?

What each level should show:

{{levels}}

## Recap {#recap}

We followed shot 412, and fixed each place it got stuck.

1. In the car: too big for the air, so it goes home and over a fixed line, in chunks that can be sent again.
2. On the disk: the car wipes only what we've checked against its own list.
3. On the wrong street: the whole drive is fitted as one path, and drives are tied together by what their cameras saw.
4. In the open: faces are blurred before a photo reaches the public store.
5. Among billions: map cells list streets, and a street lists its shots.
6. On the way to a phone: small tiles, from a city nearby, fetched one step early.
7. Out again: a new street is checked whole, built beside the old one, and switched with one row.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### Working through a day of photos {#night-work}

Blurring, joining and cutting one shot takes about {{shot_work_s}}. A driving day brings {{daily_shots}}. To finish one day's photos before the next day's, with half as much again to catch up after a bad night, we need {{photo_workers}}.

They share the work through the day's list. A worker asks for a chunk, and the list notes who has it and until when. One chunk is {{chunk_work_min}} of work, so a worker may hold it for {{claim_min}}.

{{figure: worker-dies}}

If a worker dies or hangs, its time runs out, and the next worker that asks gets the chunk.

The first one may only have been slow. What it wrote does no harm. A tile's name holds its drive, its shot and how many times that shot has been blurred afresh. So both workers write the same tile under the same name.

But it mustn't write forever. If it woke up after a face was taken down, it would put the deleted tile back. So its permission to write ends when its time does, and storage refuses anything later. Only the worker that holds the chunk now may mark it done.

A chunk that fails three times is set aside for a person to look at. Workers take the oldest drive first, but only a few dozen may work on one drive. So one very long drive can't hold up the rest.

Placing and release workers take their work from a list in the same way: a whole drive, or one section. Placing a drive takes about {{placing_h}}, so we need {{placing_workers}}. A placing worker asks for more time every few minutes, so a dead one is noticed long before the drive would be done.

### Lining up a whole country {#whole-country}

Step 6 fixed one crossing. Every crossing ties two more streets together, so in the end the whole country is one web. One sum over all of it is too big to run.

So we work on one area at a time, about the size of a small town. The shots on its edge are held still, and everything inside is fitted to them.

{{figure: area-by-area}}

Then we do the areas next to it, and later come back with the edges in the middle. After a few rounds, the areas fit each other.

Streets that are already public are held still too. When Car 9 drives Cooper Street, its new shots are fitted to the live ones around them. The cars' own photos of those may be deleted by then. So for every live shot we keep the small details that matching needs, which are numbers and not a picture. Otherwise one new drive could move pictures that were already right, and we'd have to release those streets again.

### Walking across a crossing {#round-the-corner}

A section's file ends at the crossing. It doesn't name the shots on Bridge Road, because those change whenever Bridge Road is driven again.

{{figure: corner}}

Instead the file names the crossing. When Maya is a few shots from the end, her phone asks the view server which sections meet there, and which version each one shows. It fetches their files, and the first small tiles, before she arrives.

The two streets were switched at different times. So she may step from this spring on Cooper Street into last year on Bridge Road. We show the date of each picture, so the change makes sense. The places still line up, because new drives are fitted to the live streets.

Switching whole towns at once would avoid this, but then one bad street would hold back the town.

### Someone reports a face {#take-down}

A report must work quickly, so we hide the picture first and fix it after.

{{figure: report}}

The order matters. The release worker deletes the shot's tiles from public storage first, and then tells the CDN to drop its copies. The other way round, a city could fetch the tile again in between. A fetch that had already started can still leave a copy behind. So the worker purges again a minute later, then asks a few cities for the tile to be sure it's gone.

For now the street has one missing shot, which people step over. Then a photo worker blurs the face. The new tiles get new names, and the street gets a new version from the same drive.

The same face may be in the shots before and after, and in older versions we still keep. So the worker looks at those too before it closes the report. A phone that already holds the picture keeps it until the view is closed. We can't reach into it.

A request to blur a house is kept by place, not by shot, so the next car's photos are blurred there too. And nobody can empty a street with false reports: after a few in a row, a person looks before anything more is hidden.

### When a part stops {#parts-stop}

| What stops | What Maya sees | What we do |
|---|---|---|
| One view server | Nothing, or one slow tap | The load balancer stops using it within seconds |
| Every view server | The map works, but a new tap finds no street view. A walk she's on carries on to the end of the section | Run view servers, each with a replica of the database, on more than one continent |
| The street database's main copy | Nothing. Taps read the replicas | A replica takes over. No street is switched until it does |
| A city of the CDN | A slower first view | Phones are sent to the next nearest city |
| The day's list | Nothing. New streets come later | A replica takes over. Until then no chunk is ticked or given out, and no car wipes |
| The upload service at night | Nothing | Cars keep their photos, and have room for a second day |

A tick counts only once the list's replica has it too, so no car wipes on a tick that could be lost.

The street database's replicas get each change a moment late. So when one takes over, the last few switches may be lost. Those streets show their old version again, which is whole and still stored. The release worker compares the database with the section files it has written. It moves each counter past the numbers already used, and switches again. The rule on dates makes that safe.

A late replica can also send a tap to a version with a reported face in it. But that tile has been deleted, so the phone steps over the shot.

### What to keep, and for how long {#what-to-keep}

The tiles for every street are {{tiles_live_bytes}}, and a year of driving adds {{year_tiles}}. The cars' own photos are {{raw_year_bytes}} a year. These are single copies, so the disks we pay for hold more.

{{figure: year-of-photos}}

The cars' photos are useful for a while: a better face finder can run over them again. But they're also the only place where faces are still clear. So they move to slower, cheaper storage once a street is released, and are deleted after {{raw_keep}}.

Then we hold about {{raw_kept_bytes}} of them. A face reported later than that is blurred on a private copy of the tiles, taken before they're deleted.

An old version of a street is worth keeping as its history: people like to see the bakery. After a year we drop its sharpest size, which is three quarters of its bytes.

### Other ways {#other-ways}

**A depot with no fast line.** Swap the car's disks and post them, encrypted, since they hold clear faces. The manifest and the checks are the same at the other end. One copy stays at the depot until every line is ticked.

**Photos from the public.** They come with no wheels and no motion sensor. So they can only be placed by matching them to shots we already have.

**A tree instead of a grid.** Cells of one size are crowded in a city and empty in a desert. A tree of areas splits a crowded area again, and keeps the lists even. The grid is simpler, and our lists are short enough.
