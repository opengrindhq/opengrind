## The question {#question}

A mapping company has very large photographs of the ground, taken from the air. People open its map, then pan and zoom to look around. Each view should appear almost at once, and be sharp at every zoom. From time to time a newer photograph of a place arrives, and it must replace the old one.

{{figure: question}}

We'll follow one person. Maya is looking at the harbour of Port Alder, a town by the sea. In the spring photograph, a ferry crosses the harbour. Since then the Alder Bridge has replaced it, and a new photograph shows the bridge.

Here's one problem to keep in mind. To be fast, we'll keep copies of our pictures all over the world, for weeks. So when the new photograph arrives, how does Maya get to see the bridge, all of it, and never half? The last three steps answer that.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How large is one image, and how fine is it? | About {{image_side_px}} a side. One pixel covers about {{pixel_ground_cm}} of ground, so an image covers about 20 km a side. |
| How much of the world do we cover? | About {{covered_km2}}, mostly towns and farmland. People can zoom out to the whole world. |
| How many people look at once? | About {{viewers}} at the busiest. Panning and zooming, each needs about {{squares_per_viewer}}: small pieces of picture, as step 2 will show. |
| How fast should a view appear? | Sharp within {{view_budget_ms}} in places people look at often. Elsewhere, sharpen it as it arrives, and don't leave holes in an open map. |
| How soon must a new image be live? | Within {{live_target_h}} of being sent to us, even after a flood, when {{flood_images}} come in one evening. |
| May someone see part old and part new? | A few minutes of the old town is fine. Half of each on one screen is not. |

So the service does two things. It shows any place, at any zoom, as people move around. And it takes in new images, and puts each in the place of the older one.

We're not drawing roads or names over the pictures, or views from the street. Images reach us already corrected for the camera's angle and for hills.

## The numbers that matter {#numbers}

Five numbers decide the design.

| Number | What it decides |
|---|---|
| {{image_pixels}} in one image | We can never send a whole image, or read one for each view. |
| {{screen_pixels}} on Maya's screen | It's all a view ever needs, at any zoom. We'll send about this much, and little more. |
| {{view_budget_ms}} for a view | It's too short for a trip across an ocean and back, three times over. |
| {{peak_asks}} at the busiest | It's far more than one store of files hands out, so most must be answered before they reach it. |
| {{live_target_h}} for a new image | How many machines prepare it. |

Look at the first two together. An image has thousands of times more pixels than a screen, but the screen never grows. The whole design stands on that.

{{all-numbers}}

## Step 1: Show the part of an image on the screen {#crop}

Maya opens the harbour. The image of Port Alder is {{image_bytes}}, and her screen shows a tiny part of it.

> Think first: One image is {{image_bytes}}. Maya wants to see the harbour. What's the least we can send her?

Only the pixels on her screen. {{fig:screen-on-image}} draws the two to scale.

{{figure: screen-on-image}}

Start with the simplest design that does this. Keep the image on a server's disk. Maya's browser says which rectangle of ground is on her screen. The server reads those pixels, shrinks them to the size of the screen if it has to, and sends back one picture.

There's one image, one server, and nothing to prepare. For a few people looking at one town, it works.

The cost comes when Maya moves. Each time she drags the map, the server reads and cuts pixels again. And every picture it makes fits one person's one rectangle. Nothing made for Maya helps anyone else, or even helps Maya a second later.

## Step 2: Cut the image into squares everyone shares {#tiles}

Maya drags the map a little to the right. Most of the new picture is already on her screen. But the server cuts all of it again, and sends all of it again: {{crop_bytes}}.

> Think first: Maya drags the map a little to the right. How do we avoid sending what she already has, and reuse it for others?

Cut the image once, along a fixed grid. Each piece is a **map tile**: a square picture that everyone can share. Ours are {{tile_px}} a side, and we'll mostly just call them squares.

The browser works out which squares its screen touches, and asks for those files. Maya's screen is 6 of them wide and 4 high. It rarely lines up with the grid, so it touches up to 7 by 5, which is {{view_tiles}}.

{{figure: pan@tiles}}

In {{fig:pan}}, Maya pans right by one square. She needs 5 new squares, {{new_column_bytes}} in all. The other 30 are already in her browser.

The grid also helps everyone else. Two people looking at the harbour rarely have the same rectangle on their screens. But they ask for the same squares, because the grid is fixed and a rectangle isn't.

The image server is gone. A program we call the tiler cuts the squares once. It saves them in object storage, a store that holds files and hands each one out by its name.

We pay for this by cutting every square before anyone asks for it. A view is also {{view_tiles}} to ask for instead of one picture, though a browser can ask for them all at once.

And this only works while Maya is zoomed right in. When she zooms out, her screen covers more and more squares.

## Step 3: Zoom out without fetching the whole town {#pyramid}

Maya zooms out until all of Port Alder fits on her screen. Now her screen touches every square we cut. That's {{deepest_tiles}}, or {{deepest_bytes}} of pictures, for a screen that shows about {{view_tiles}} at a time.

> Think first: Maya zooms out until the whole town fits on her screen. How many squares does that take now, and how could it take fewer?

Make the smaller pictures ahead of time. Take four neighbouring squares, join them, and shrink the result to one square of the same pixel size. Do that across the whole image. You now have the next zoom level: the same ground in a quarter of the squares. Then do it again, until one square holds everything.

{{figure: pyramid}}

This stack of levels is an **image pyramid**. {{fig:pyramid}} shows a small one. It starts with 64 squares, then 16, then 4, then 1. The tinted box is a screen, and it's the same size on every level.

When a zoom ends, the map settles on a whole level, never between two. So the browser always has a level whose pixels match its screen. At every one of them, a view is {{view_tiles}} or fewer.

And it's sharp. Each pixel is the average of the four under it. It comes from the image, and isn't guessed.

Why not shrink the squares when someone zooms out? Because that one view would read all {{deepest_tiles}} first.

What does it cost to make them ahead? Count the small pyramid: 64, 16, 4 and 1 make 85, which is 21 more than we started with. Each level is a quarter of the one below. A quarter, plus a quarter of that, and so on, never passes a third, however large the image. Port Alder's image becomes {{image_tiles}}.

But this pyramid belongs to one image, and we hold thousands. How does Maya's browser know which files show the harbour?

## Step 4: Name every square so nobody has to search {#one-grid}

Each image was taken on its own flight, so it starts at its own corner and is turned its own way. Two pans from the harbour, Maya is over another image, and its squares don't line up with ours.

> Think first: We hold thousands of images. How does Maya's browser find the right files without asking anyone?

Lay one grid over the whole world, and make every image fit it. At zoom 0, one square holds the world. Each zoom splits every square into four.

So three numbers name any square on Earth: its zoom, its x and its y. These are its **tile coordinates**.

{{figure: world-grid@one-grid}}

{{fig:world-grid}} goes down to the harbour. At zoom 3, its square is x 5, y 2.

To find the square above, halve both and round down: x 2, y 1. Then x 1, y 0. Then x 0, y 0, the whole world.

The browser does the same with a place on the map. A little arithmetic turns it into zoom, x and y, and those numbers are the file's name. A database of images would need a search before every view, and its squares still wouldn't line up.

The tiler has a new job. Before it cuts an image, it warps it: it moves the pixels so the image sits straight on the world's grid. There's now one pyramid, for the whole world. Our finest level is zoom 19, where one pixel of a square is about one pixel of a photograph.

Warping softens the pixels a little. We do it once, from the original, so the loss never adds up.

Much of the grid has no image at all, such as the open sea. A square like that has no file. The store answers with one plain square, the same for all of them.

One problem comes with the grid. It ignores where images end, so many squares now lie on two of them.

## Step 5: Fill a square that two images share {#overlap}

One square of Port Alder lies on two images. The newer one ends halfway across it. If we cut the square from that image alone, half of it is empty.

> Think first: The newer image ends halfway across a square. What should that square show, and how does the tiler find out what to use?

{{figure: shared-square}}

{{fig:shared-square}} tries three ways. The newest image alone leaves a hole. Averaging the two shows a faint ferry through a faint bridge.

The third way is right: draw the older image first, then the newer one on top. The newest pixel wins wherever there is one, and older images fill the rest.

"Newer" means taken later, not sent to us later. An old photograph that arrives today still goes underneath.

So the tiler has to know which images touch a square. Keep a table of images: when each was taken, and its outline on the ground. The table has a **spatial index**, an index that finds shapes by where they are: give it a square, and it gives back the images over it.

Only the tiler asks this table. Maya's browser never does, because the answer is already baked into the squares.

The cost is that a square at an edge reads more than one image. And a line can show where two images meet, because the light and the season differ. The tiler softens it by matching their colours near the edge.

Cloud hides the ground, so pixels marked as cloud count as missing. Where no image reaches at all, the tiler paints one plain colour.

One tiler does all of this work, one image after another.

## Step 6: Prepare a flood's worth of images in time {#workers}

After a flood, {{flood_images}} arrive in one evening. One tiler needs {{one_tiler_h}} to draw them. They should be live within {{live_target_h}}.

> Think first: {{flood_images}} arrive in one evening, and one tiler needs {{one_tiler_h}}. How do you split the work?

Split it into pieces that don't wait for each other. The left side of {{fig:block}} shows one. We call it a block: 16 by 16 neighbouring squares, with the four smaller levels above them. That's {{block_tiles}}, made together.

{{figure: block}}

A program called the planner lists the blocks an image touches. For Port Alder's image that's about {{image_blocks}} at the deepest levels. It puts one task for each on a **task queue**, a list of work that many workers take from. Then many tile workers each take a block, draw it, and come back for another.

| Option | Verdict |
|---|---|
| One task for each square | Works at a cost: every worker opens the same images again for each small square, and a square higher up waits for the four under it |
| One task for each image | Works at a cost: a worker that dies near the end loses up to {{image_min}} of work |
| One task for each block | Our pick |

The smallest square of each block feeds the block above it, as the right side of the picture shows. So the planner queues that block only when the ones under it are done. It reads the parts that didn't change from the store. Four blocks, one above another, reach from the street to the whole world.

How many workers? To do {{one_tiler_h}} of work in {{draw_target_h}}, with room for a few to die, takes about {{tile_workers}}. The other hour is for the raw images to arrive, {{flood_bytes}} of them.

We rent them only when the queue grows.

A worker never fetches a whole image. The raw image is stored in large squares of its own, so a worker reads only the part under its block, {{block_read_bytes}}.

{{figure: worker-dies}}

In {{fig:worker-dies}}, a worker takes the harbour's block and dies halfway. A task is only lent, for thirty seconds at a time. When the worker stops renewing it, the queue lends it to another.

The second worker draws the whole block again. The planner wrote down the list of images when the work began, so both workers draw from the same ones. The second writes the same files under the same names. So doing a block twice changes nothing.

A worker can also hang, and go on renewing for ever. So no task may be renewed past ten minutes. A block that fails three times is set aside, and a person is told. The squares it would have replaced stay as they are.

Every square is ready now. But the store that holds them is in one place, and people are everywhere.

## Step 7: Keep popular places close to people {#near}

Maya is an ocean away from our store. Her first view takes three trips there and back: one to connect, one to make the connection secure, and one to ask. Then the pictures have to arrive. That's {{far_view_ms}}, against a budget of {{view_budget_ms}}.

> Think first: Maya's first view takes {{far_view_ms}}, and we promised {{view_budget_ms}}. Where does the time go, and what do we do?

{{figure: view-time@near}}

{{fig:view-time}} shows that most of it goes on distance. So shorten the distance.

Put a **CDN** in front of the store: servers in many cities that keep copies of the files people nearby asked for. The first person in Maya's city to look at the harbour waits for the store. Everyone after gets the copy, and their view takes {{near_view_ms}}.

| Option | Verdict |
|---|---|
| Faster disks, or more servers at the store | Breaks: the time goes on distance, not on reading |
| A full copy of the store on every continent | Works at a cost: {{all_bytes}} each time, mostly fields nobody opens today |
| A CDN that copies only what people ask for | Our pick |

It works well here because the grid is fixed, so everyone asks for the same squares. And people mostly look at the same places. The browser keeps its own copies too, so panning back costs nothing.

The CDN also carries the load. At the busiest, browsers ask for {{peak_asks}}. We assume the CDN answers {{cdn_hit}} of them. The store sees the other {{store_asks}}, and it can hand out {{store_reads}}.

That share is the number to watch: if it drops, the store feels it first.

The copies live a long time. Images change rarely, so we let the CDN and the browser keep a square for {{cache_days}}. For now, that only helps us. One person still waits: the first to look at a place nobody nearby has opened.

## Step 8: Fill the gaps while sharp squares load {#stand-in}

Maya pans to a quiet village up the coast. Nobody nearby has looked at it lately, so its squares come all the way from the store. That's {{miss_view_ms}}, and until then her screen has holes.

> Think first: Nobody nearby has looked at this village, so its squares are slow to arrive. What can the screen show in the meantime?

The pyramid holds the village at every zoom. So show a blurred square at once, and sharpen it when the real one lands.

{{figure: blur-then-sharp}}

The square one level up covers the same ground with half the detail. Maya's browser often has it from the last zoom. It takes the piece it needs and stretches it over the gap. This is called **overzooming**.

If it has nothing that near, it asks for the square four levels up, ahead of the sharp ones. One such square covers the ground of 256 squares, 16 by 16, which is more than a whole screen. So one file fills the screen, or a few where the screen crosses an edge.

Everyone who looks anywhere near the village shares that file, so a copy is likely to be nearby.

Fetching a ring of squares around the screen ahead of time would help too. But most are never seen, and it can't help when she jumps to a new place. Keeping every square in every city would take {{all_bytes}} in each.

From four levels up, the picture is very blurred: 16 pixels are stretched over 256. But the coast is in the right place, and it lasts a moment.

It helps a map that's already open. Someone who opens the map straight onto the village has nothing to stretch yet. They see a plain background until the first file lands.

Popular views are fast now, and an open map rarely shows a hole. All of it depends on copies that live for {{cache_days}}. Then a new image arrives.

## Step 9: Replace a picture that has copies everywhere {#new-names}

The new image of Port Alder is ready, with the Alder Bridge in it. We write over the harbour's old square. Maya still sees the ferry, because her browser may keep its copy for {{cache_days}}.

> Think first: The new image is ready, but Maya's browser may keep the old square for {{cache_days}}. How does she get to see the bridge?

{{figure: old-copy}}

The top row of {{fig:old-copy}} is what we just did. The store has the bridge, and every copy still has the ferry.

So never change a file once it's written. Give each new picture a new name. Each time we publish new pictures, we make a release, with the next number. Each release has its own set of names: the browser puts the release's number in front of every square's zoom, x and y.

```text
the ferry     42/zoom/x/y
the bridge    43/zoom/x/y
```

A file like this is an **immutable file**: it never changes, so any copy of it stays right, however long it's kept.

Now the browser needs to know which release to use. One small file, called current, says so. It's the only file we write over, so it's the only one kept briefly: a copy lasts {{release_check_s}}, and the browser asks for it again once a minute.

| Option | Verdict |
|---|---|
| Tell the CDN to drop the old copies | Breaks: it can't reach the copy in Maya's browser |
| Keep every square for only a minute | Works at a cost: popular squares are checked with the store again every minute, though nearly none have changed |
| A new name for each new picture | Our pick |

The cost is that a change shows a little late. The CDN keeps current for a minute. For one more minute, it may answer with the old number while it fetches the new one, so nobody waits. Then the browser takes up to a minute to ask.

That's {{switch_delay_min}} at most.

If the store is down, the CDN may go on giving out the last number for a day. A place with copies nearby still shows, old but whole. A place without them stays blurred or plain. So we keep a second copy of the store far away, as Go deeper explains.

There's a much bigger cost. The release is part of every name. So release 43 gives every square in the world a new name, for one town.

## Step 10: Rename only what changed {#changed-only}

The new image redraws {{image_tiles}}. But the browser will ask for every square under 43, so all {{all_tiles}} must exist under that name. We'd copy {{all_bytes}}, and every copy near people would be useless.

> Think first: One town changed, and a new release number renames the whole world. How do we rename only the town?

Put a different number in the name: the last release that drew it. We already draw block by block, so all the squares of a block change together. One number for each block is enough.

{{figure: block-list}}

{{fig:block-list}} shows a corner of the numbers. Before, the harbour's two blocks say 42, and a field outside town says 17. After release 43, the two blocks say 43. The field still says 17, so its name hasn't changed, and its copies stay good everywhere.

These numbers go in a **manifest**: a short list that says which files are the current ones. Each area, about 50 km wide, has one. Maya's browser loads the list for the area she's looking at. It finds the harbour's block, reads 43, and knows the name.

| Option | Verdict |
|---|---|
| Look for the square in 43, then in 42, then in 41 | Breaks: a field last drawn in release 17 takes 27 tries, one for each release from 43 down to 17 |
| A release number for every square | Works at a cost: lists hundreds of times longer, for squares that are always drawn together |
| A release number for every block | Our pick |

The list costs one more small file before the first square: {{area_list_bytes}}, less than one picture. And if one square in a block changes, the whole block is drawn again.

A block with no image has the number 0. The browser paints the plain square itself, and asks for nothing. So from here on, every square it asks for should exist.

Areas hold the blocks from zoom 10 down to the street. The few blocks above them, up to the whole world, go in one more list of their own.

For now, we write over each list in place, as we do with current. So a list is kept only briefly too. When current changes, the browser asks for its lists again.

One question is left. A new image touches hundreds of blocks, and they finish one by one. When do the lists change?

## Step 11: Show the new town all at once {#switch}

Suppose we update a list as each block finishes. Maya opens the harbour when one block is done and its neighbour isn't. She sees half a bridge, ending in open water beside a ferry.

> Think first: The new blocks finish one by one. How do we make sure nobody ever sees half a bridge?

{{figure: half-a-bridge}}

Prepare everything first, then switch in one step.

1. The workers write every new square, under 43.
2. The planner checks that all the blocks are there. It writes the new area lists as new files, named by release like the squares.
3. It writes one release file for 43. That says which list is right for each area, and holds the numbers of the few blocks above them.
4. Last, it changes current from 42 to 43, and only if it still says 42.

{{figure: release-files@before}}

In {{fig:release-files}}, everything for 43 is in place, and nobody can see it, because nothing points to it.

{{figure: release-files@switch}}

Then one small write moves the pointer. This is an **atomic switch**: it makes the whole new version live, or none of it. Before it, nobody can get the new town. After it, each browser moves over, whole, when it next asks.

Maya is looking at the harbour as current changes. Her browser holds release 42, and goes on using it for everything on her screen. Within {{switch_delay_min}} it learns of 43.

It loads the new lists, and fetches the squares whose names changed. When the last one lands, it swaps them all together. The ferry goes, and the whole bridge appears.

Now only current is ever written over. Squares, lists and release files never change, so they can all be kept for {{cache_days}}.

What does it cost? A first view now opens three small things in turn: current, the release file, and the lists for the areas on the screen. The release file is {{release_file_bytes}}, about six pictures, so fetching it again at each release costs little. With all three nearby, the view takes {{open_view_ms}}, still inside {{view_budget_ms}}.

Right after a release, no city has the new files yet. The first person to open the map in each city would wait for the store. So the planner loads the release file and the new lists into the CDN before it switches.

Old squares have to stay for a week, for browsers that still use 42. That also gives us a way back if 43 turns out wrong.

Pointing back to all of 42 would also undo every town that went live since. So a new release gives back only the blocks 43 drew: each gets the number it had before. Their old squares are still there. Only the few blocks at the top are drawn again.

A release takes one image. So one bad block holds back one town, and not a hundred. All towns share the blocks at the top of the pyramid, though, so releases take turns there. Each redraws up to four blocks over its town, and two more up to the world.

The flood's turns take {{turns_min}}. They run while other images are still being drawn, so they fit in the same hour.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. In the first, Maya opens the harbour a few days later.

{{figure: flow-open}}

The second is a new image going live.

{{figure: flow-replace}}

Here's what each part stores.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: why the pyramid works, and how a new image replaces an old one that's copied everywhere. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how large an image is, how fast a view, how soon a new image |
| 10 | Steps 1 to 3: one screen, fixed squares, the pyramid |
| 10 | Steps 4 to 6: one grid, overlapping images, many workers |
| 7 | Steps 7 and 8: copies near people, and a stand-in for the rest |
| 13 | Steps 9 to 11: new names, only what changed, one switch |

Draw the pyramid early, with one screen-sized box on every level. Do each sum when it decides something: the squares in a zoomed-out view, the hours one tiler needs, the trips in a first view.

Expect a push on one of these. Each is answered under Go deeper.

- Why {{tile_px}} a side, and not larger?
- Do you have to draw every square ahead?
- The flooded town is on the evening news. What happens to the store?
- Two new images cover the same place. What if both go live at once?
- When may an old square be deleted?
- Someone asks us to remove a picture for good. Can we?

What each level should show:

{{levels}}

## Recap {#recap}

A screen always holds about the same number of pixels. Everything follows from that.

1. One screen of one image: a server cuts out a rectangle.
2. Panning: fixed squares that everyone shares.
3. Zooming out: a pyramid of levels, made ahead for a third more.
4. Thousands of images: one grid, where a square's place is its name.
5. Overlapping images: oldest first, newest on top.
6. A flood of images: blocks on a queue, and many workers.
7. Distance: copies near people, and the store sees few asks.
8. A place nobody opened: a blurred stand-in from higher up.
9. Old copies everywhere: never change a file, give it a new name.
10. A whole world renamed: one release number for each block.
11. Half a bridge: write everything first, then switch one file.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### Choosing the size and format of a square {#square-size}

{{figure: square-sizes}}

Larger squares mean fewer files, but more wasted pixels. In {{fig:square-sizes}}, the same screen sits over three sizes. Small squares take {{view_tiles}} and fetch {{waste_small}} the pixels on the screen. The largest take only {{big_tiles}}, but fetch {{waste_big}}. The middle size is a good choice too.

Phones often have twice as many pixels per inch. There, the browser asks one zoom level deeper, for four times the squares, and draws them at half size.

Use a photo format, which throws away detail the eye won't miss. That should happen once.

If each level were made from the compressed level below, the damage would pile up. So a worker keeps a block's squares uncompressed until all five levels are drawn. For the block above, it also saves its smallest square in a format that loses nothing.

### Fitting a round world onto a square grid {#flat-map}

The world is round and the grid is flat. Nearly every web map uses **Web Mercator**. It keeps shapes right in a small area, but stretches land more and more away from the equator.

So one square covers less ground in the north than at the equator. At 60 degrees north it's half as wide. The same zoom is then finer: a pixel at zoom 19 covers about 30 cm at the equator, and about 20 cm at Port Alder, 48 degrees north. We stop at zoom 19 everywhere, so a town near the equator is a little softer than its photograph.

The stretch has no limit at the poles, so the map is cut off near 85 degrees north and south.

### Storing billions of small files {#many-files}

We hold {{all_tiles}}, each a file. Many stores charge for each write, and listing billions of names takes days.

A block is always drawn together, so store it together. Pack its {{block_tiles}} into one file, with an index at the front that says where each square starts. That leaves {{all_blocks}}.

{{figure: packed-block}}

To get one square, read the index, then ask for one **byte range**: a part of a file, from this byte to that one.

Maya's browser needn't know. It asks for the same names as before. When the CDN has no copy, a small service beside the store turns the name into a block's file and a range.

It keeps the indexes it has read, so most misses still cost one read. The price is one more thing to run.

A second copy of the store, on another continent, covers a day when the first is down. The CDN asks it when the first doesn't answer. New files are copied there as they're written, and current last, so it never points to a file it lacks. It may be a release behind for a while.

Raw images need that copy most. Squares can be drawn again from them, though it takes days. A lost photograph can't be taken again.

### Drawing squares only when someone asks {#on-demand}

Most of the deepest squares are never opened, and that level holds three squares in every four. So a cheaper design draws them on the first request, and keeps the result. The levels above are still made ahead, since one of those needs many squares from below.

But the first person to look waits while a worker reads and warps the image. And the work arrives in bursts, just when a place is in the news.

Draw on demand when images change more often than people look, as with daily pictures of farmland. We draw ahead, because people open a flooded town the moment it's live.

### When a quiet place is suddenly famous {#sudden-crowd}

The flooded towns go live just as they appear on the evening news. Every square has a new name, so no copy exists anywhere. Can the store take it?

Suppose someone opens every new square of the flood within an hour. If each is asked for once, that's {{flood_asks}}. On top of a normal evening, the store sees {{store_with_flood}}, about half of the {{store_reads}} it can hand out.

But each city's servers keep their own copies. If {{cdn_cities}} each ask for their own, it could reach {{cities_asks}}, and the store fails.

{{figure: crowd}}

So the CDN gets a middle layer, an **origin shield**. The cities ask it, and it asks the store. When many ask for the same square at once, it sends one request and lets the others wait for that answer.

We can also go first. The zoomed-out squares are the most popular, and they change with every release. So before the switch, the planner loads them into the CDN, with the new lists and the release file. Nothing points to them yet, so nobody can see them early.

### Two new images of the same place at once {#two-releases}

Two towns are being drawn at the same time, as releases 43 and 44. They share no block near the ground. But both have to redraw the zoom 0 square, because both towns are in it. If each drew it alone, the last to finish would erase the other's town.

{{figure: two-planners}}

So releases take turns at the top, as in {{fig:two-planners}}. Only one release at a time holds the turn. It writes down what's live, draws the few shared blocks from that, writes its lists, and switches. The drawing takes about {{turn_s}}.

Two images may also overlap, and share blocks near the ground. Then they go live one after the other. The later release draws its own blocks at once, but waits with the shared ones until the first is live. Then it draws those from both images.

If the first is set aside, the later one goes ahead without it.

The turn is only lent, like a task, so a planner that dies can't hold it for ever. A slow planner may then think it still has its turn. So it changes current only if it still says what the planner read at the start. The late one finds a different number, and must take its turn again.

A turn that is taken again starts from a newer map, so it draws different pictures. Under the same names, that would change files the CDN may already have loaded, and it could keep the wrong ones for weeks.

So every new try takes the next free release number, and never uses an old one. Say the second try of 43 becomes 45. Its shared blocks, lists and release file are all written under 45. The blocks near the ground keep the number 43, because they haven't changed, and the new lists say so.

### Deleting old squares {#clean-up}

The ferry can go once no browser may still ask for it. A nightly job compares each live release with the one live before it. Where a block's number changed, the old squares are marked, with the date.

After a week they're deleted, unless the live lists name them again. That happens after a step back, when a new release gives the harbour's blocks the number 42 again.

A step back also takes the wrong photograph out of the table of images. If a later release drew one of its blocks too, that block has a newer number. It's drawn again without the wrong photograph, and nothing else is touched.

Maya closes her laptop, and opens it ten days later. Her browser asks for a square that's gone. Every square on a list once existed, so a missing one means the list is too old. The browser asks for current, loads the new lists, and draws the screen again.

The job also removes files that no live release ever named, once they're a week old. A turn that was given up leaves some behind.

### Removing an image for good {#take-down}

A court orders us to remove a photograph of a private yard. A new release hides it from the map. But the old squares still open for anyone who kept their address.

So a removal takes the photograph out of the table of images, and draws its blocks again without it, at every zoom. After the switch it deletes the old squares and the raw image at once, without the week's wait.

Browsers still on the old release find them gone, and ask for current. Then it clears those names from the CDN. The request is saved first, and each part is tried again until it confirms.

One copy stays out of reach. A browser that already showed the yard may keep it for up to {{cache_days}}, so don't promise more than that.
