## The question {#question}

Build a system that finds faces and car licence plates in street photos and blurs them before the images are published, so people cannot be identified. Photos come from many cities and cameras, and a missed face is worse than a false alarm. Cover the goal and what counts as success, the training images you would need and how you would label them, the detector and how its output becomes a blur, and how you would check quality in a new city and notice when cameras or streets change.

{{figure: question}}

We'll follow one photo. Camera cars drive every street and take panoramas: one wide picture that shows all the way round. Panorama P is taken on a market street, in a city that is already live.

Ana waits at a bus stop across the road. Her face is {{smallest_face_px}} wide in P, the smallest that can still identify someone. A car is parked in front of her, and its plate is easy to read. Further along there is a shop sign, and a house with a number on its door.

Later the same afternoon, panorama Q is taken on the same street. In it, Tomás sits behind a bus window. His face is clear, but half lost in reflections.

Keep one problem in mind. Suppose the system misses Tomás. Nobody is shown Q, nobody flags his face, and no label ever says we got it wrong.

How would we ever find out? Step 8 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What must be hidden? | Faces and car licence plates, of anyone, at any angle, half hidden or not, down to {{smallest_face_px}} wide in the original. Anything smaller identifies nobody. |
| What must a published image guarantee? | Nobody can be identified from it. The original is never published. |
| How many images, and how fast? | About {{panos_per_day}}, each {{pano_width}} wide, as one batch a day. A day of them must be done within {{window_hours}}. No single image has a deadline. |
| Which mistake is worse? | A face left clear, by far. A blurred sign costs a little of the picture. Leave at most {{miss_target_pct}} of faces and plates clear. |
| Do we have labels, and people? | Boxes drawn by hand on images from earlier cities. And a team that checks the images the system flags. |
| Can we run an experiment on viewers? | Not in the usual way. You can run a new model beside the live one on the same images, and draw images at random to check by hand. |
| What if someone finds their face in a published image? | They send a blur request, and it is honoured at once. |
| Where next? | A new country opens next month. Its plates look nothing like the ones we have. |

So we build a pipeline. It takes each day's panoramas, finds every face and plate, blurs them so they can't be recovered, and publishes only the blurred copy. It must also learn from the faces it misses, prove itself in a city it has never seen, and notice when cameras or streets change.

What does doing well mean? Blurring everything hides every face, and leaves nothing worth looking at. So we count the faces and plates left clear, on images nobody chose, and keep an eye on what the blur costs, as {{fig:goal}} shows.

{{figure: goal}}

We leave out identifying anyone, blurring homes on request, the cameras and the upload, the viewer, and the legal text.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{panos_per_day}}.** No team can look at every one. A model does the bulk, and people see a small, chosen share.

**{{window_hours}} for a day's batch.** Nobody is waiting on one image, so this is a batch job, not a reply in milliseconds. What it decides is how many accelerators we need, not how fast one is.

**{{miss_target_pct}} left clear, at most.** The goal is counted in misses. Every line we set, every check and every sample is sized to show a rate this small.

**{{smallest_face_px}} for the smallest face.** It says how small a face we must still find, and so how far a panorama may be shrunk before the detector reads it.

{{all-numbers}}

## Step 1: Blur the band where people appear {#band}

P must be published tomorrow with nobody in it identifiable. Nothing has been trained on this street yet.

> Think first: Nothing is trained yet and P must go out tomorrow. How can we publish it safely?

Start with a blur that needs no model. Faces and plates appear in a band around eye level, between the sky and the road beside the camera car. Blur that whole band in every panorama, and publish the rest.

The camera car uploads each panorama to a store of originals, which is never published. A small job, the band blur, reads each original, blurs its band, and writes the blurred copy to the published store.

{{figure: band-blur@taken}}

Run P through it. Ana, the plate, the car's wheel and the shop sign are all inside the band, so all are hidden. Anyone can check that by looking, and no face is ever left clear.

{{figure: band-blur}}

But so is every shop front, every street sign and every door number. Of P's street, only the sky and the road are left. People open these images to see shops, signs and doors, and those sit in the same band as the faces.

The band blur stays to the end, for one job. When the detector we build next can't finish an image, that image is held back, or published with its band blurred. It is never published clear.

To keep the street, we must blur only the faces and plates. Then we need to say what counts as one, and when we have failed.

## Step 2: Count misses, one face or plate at a time {#misses}

"Blur only the faces and plates" is not something a model can learn, or a test can score. Mark P as an image that has a face and a plate, and a design that blurs only the plate still passes.

> Think first: P has a face and a plate, and we blurred only the plate. Which way of labelling notices?

| Option | Verdict |
|---|---|
| One yes or no for the whole image | Breaks: it says nothing about which face was missed, so a miss can't be counted |
| A mask of every pixel to blur | Works at a cost: slow to draw by hand, and a half-blurred face still scores well on pixels |
| A box per object, a miss per box no blur covers | Our pick |

So label each object, not each image. A label is a box drawn by hand around one face or plate at least {{smallest_face_px}} wide, with its class. A miss is a labelled box that no blur covers whole. A face blurred only by half is still a miss.

{{figure: four-things@image}}

Mark P both ways. As one image, it has a face and a plate, so blurring the plate alone scores "handled". As objects, it has two labelled boxes, Ana and the plate. Blur the plate alone, and that is one miss in two.

{{figure: four-things}}

The wheel and the sign have no label. Blurring them costs picture, not a miss.

Specks smaller than that are boxed as their own kind, and never counted as misses.

The goal is a rate of misses: at most {{miss_target_pct}} of faces and plates, which is {{misses_per_thousand_images}} in every thousand panoramas.

Its other side has a standard name, **recall**: the share of labelled faces and plates that were blurred. False alarms are a cost too. We count them as blurred area, and never let them be a reason to leave a face clear.

Where do the first boxes come from? People box every face and plate on about {{labelled_per_week}} from the earlier cities. Whole cities are kept apart for testing, so a test city is never one the model trained on.

Every label is a box someone drew. Tiny or half-hidden faces are hard to box, and two people draw them differently. Go deeper comes back to that.

## Step 3: Find boxes with one detector pass {#one-pass}

We know what to find, and how to count a miss. Now something must box every face and plate on {{panos_per_day}}. That's {{sensitive_per_day}}, and no team of people can draw them.

> Think first: What kind of model finds every face and plate in a photo, and gives us something to blur?

A model that answers yes or no for a face gives no position, so there is nothing to blur. We need an **object detector**: a model that reads an image and returns boxes, each with a class and a score. The score is its chance that the box holds a face, or a plate.

We train one on the boxes people drew in the earlier cities. A trainer job reads the labels and writes each new model.

{{figure: what-it-reads@reads}}

There are two common kinds.

| Option | Verdict |
|---|---|
| Two stages: first propose regions, then judge each | Works at a cost: a little better on hard boxes, but slower on every read, and the reads are the bill |
| One pass that returns every box at once | Our pick |

Ours is a single-stage detector. Its shared layers read the image once, and give every box at once, for both classes. So its cost is one read for each square it is shown.

{{figure: what-it-reads}}

The simplest use is one read per panorama. Shrink P to the detector's input, {{tile_px}} wide, and read it once. A day of that needs only {{one_pass_accelerators}}.

P goes in shrunk. The plate comes back at 0.91. The car's wheel, round and dark like a face, comes back at 0.40. Ana is not among the boxes at all.

The detector reads {{tile_px}} across, and P is {{pano_width}} wide. Where did Ana go?

## Step 4: Cut the panorama into overlapping pieces {#pieces}

Shrinking P to fit makes it {{shrink_ratio}} smaller. So Ana's face comes out {{face_px_shrunk}} wide. That's a smudge no detector can find.

{{figure: face-pixels@shrunk}}

> Think first: P is {{pano_width}} wide and the detector reads {{tile_px}}. What happens to Ana, and what do we do about it?

Read P at full size, in pieces. This is **tiling**: reading a large image as overlapping pieces, each at full size.

A cutter splits P into {{tiles_per_pano}}, squares of the detector's size. They lie in two rows over the band, and each overlaps its neighbours on every side by more than a face. So a face narrower than the overlap sits whole in at least one piece.

Pieces with no overlap would fail. A face on the line between two pieces is half in each, and each half scores low.

{{figure: face-pixels}}

One more read takes the whole panorama shrunk, for a face so close that every piece cuts it. Then the cutter maps each piece's boxes back onto P. Where two neighbouring pieces found the same thing, it keeps one box, at the higher score.

Run P again. In the shrunk read, Ana is a speck, and nothing is found. In her piece she is {{smallest_face_px}} wide again, and the detector scores her 0.12.

The plate turns up in two neighbouring pieces, and the cutter keeps one box, at 0.91.

The price is the reads: {{reads_per_pano}} of every panorama instead of one. Within the day's window, that's {{accelerators}} instead of a handful.

That isn't a wall. It's a few machines' worth of accelerators, and it is what a far face costs. A detector with a larger input would cost about the same: the reads just get bigger.

Every box now has a score. Ana's 0.12 is low, and the wheel's 0.40 is higher. Which boxes get blurred?

## Step 5: Set the cut for misses, not balance {#cut}

The cut is the score above which a box is blurred. The usual way to place it balances false alarms against misses, and for P's boxes that puts it at 0.3.

{{figure: two-cuts@scores}}

At 0.3, the plate and the wheel are blurred. Ana, at 0.12, is left clear.

> Think first: Ana scores 0.12 and the wheel 0.40. Where do we put the cut, and why there?

Price the two mistakes. A blurred wheel costs a little of the picture. A clear face costs a person their privacy, and it can't be taken back once published. A balanced cut treats the two as equal, and they aren't.

So set the **confidence threshold**, the score above which a box is blurred, from the miss target. On images checked by hand, take the highest cut that still leaves at most {{miss_target_pct}} of faces and plates clear. Everything above it is blurred.

{{figure: two-cuts}}

Put P's four boxes under both cuts. At 0.3, one miss: Ana. At 0.1, the plate, the wheel and Ana are blurred, and the sign stays clear. No miss, and one wheel blurred for nothing.

A cut at 0.5 fails too, though it sounds natural. Ana and every far face score lower than that. Here a score ranks boxes; it doesn't promise a face.

The false alarms a low cut brings are paid in blurred area. We watch that area, but we never pay for it by raising the cut past the target.

Which hand-checked images? For now, the whole cities of the boxed set that were kept out of training.

That's a first guess. People picked those images to label, so they aren't a fair draw of today's streets. Step 8 replaces them.

More of every image is now blurred. And even at the target, {{misses_per_day}} stay clear somewhere. The cut is only as good as the images it was set on.

Ana's box is marked for blurring. What does "blurred" have to mean, so nobody can read her face back?

## Step 6: Make each blur impossible to undo {#blur}

The detector drew Ana's box tight around her eyes and mouth, and a light blur covered it. Her ear and the edge of her jaw are still sharp. A light blur can also be partly undone, enough to read a plate.

{{figure: ana-box@tight}}

> Think first: Ana's box is marked. How could someone still get her face back from the published image?

Blur so that nothing is left to recover. The blurrer, the job that writes each blurred image, does three things.

1. It grows each box by a quarter on every side, because the detector's box is a guess, and the edge of a face identifies too.
2. It joins boxes that touch into one region.
3. Inside the region it replaces the pixels, not softens them: it shrinks them to a few blocks, smears them hard, and writes them back.

{{figure: ana-box}}

Ana's padded box now covers her ear, her hair and her jaw. Her face becomes a few flat blocks of colour. The plate's box, padded the same way, hides the frame around its numbers too.

A black box would be as safe, and as final. It is harsher to look at, and hides no more.

Only the blurred image is published. The original stays in the private store, so a later model can blur it again. That copy must be protected, and bigger blurs hide a little more street around each box.

Ana scored 0.12, just over the cut. A face a step further back may score just under it, and be left clear.

## Step 7: Hold doubtful images for a person {#review}

Boxes just under the cut are where the faces we still miss are most likely to be. Lowering the cut would blur every sign and wheel there too. A person could settle each one, but looking at every panorama would take {{manual_reviewers}}.

{{figure: people-needed}}

> Think first: Some boxes sit just under the cut. Who should see them, and what happens to the image meanwhile?

Hold back only the images the model is least sure of. That's **human in the loop**: people settling the cases the model is least sure of, before anything is published.

Draw a second, lower line: the hold line, at 0.05. Between it and the cut is the doubtful band. A box in that band is blurred anyway, and its image waits in a review queue until a person has looked.

The person removes a wrong blur, confirms a right one, and adds a box for any face nearby that the model missed. Every fix is saved as a label for the next model.

So the cut decides what is blurred with no person, and the hold line decides what a person sees. The miss target counts what is published, so the two lines are set together.

About {{review_images_per_day}} are held, work for {{review_people}}.

P's lowest box is the sign, at 0.03, under the band. So P has no doubtful box, and goes out at once.

Another panorama of the same street has a box at 0.08: a child half hidden by a pram. It is blurred and held. A person confirms it is a face, and the image goes out the same day.

Why not publish now and review later? A face the review would have caught is public by then, and can't be taken back.

A held image waits for a person, and people are the slowest part of the day. When they fall behind, images wait. They don't go out unchecked.

But people see only the images the model flagged. Tomás's face in Q scored 0.02, under every line. Nobody will ever look at Q.

## Step 8: Draw images at random to find misses {#audit}

Q is never flagged and never shown to anyone, so it is published with Tomás's face clear. No label will ever say so. A test built from reviewed images can't contain a miss like his.

{{figure: four-images@day}}

> Think first: Tomás's face in Q was never flagged. Which label, anywhere, says the model missed it?

None does. That's **selection bias**: learning only from the cases our own model chose to show us. The reviewed images were chosen by the model, so its misses are exactly what they leave out.

| Option | Verdict |
|---|---|
| Judge the model on what reviewers fixed | Breaks: reviewers only see flagged images, so the misses that matter are never in it |
| Wait for blur requests | Breaks: only faces someone noticed are reported, and only after they were published |
| Audit the images the model is least sure of | Breaks: Q looked sure; a draw the model steers can't show what it doesn't see |
| Draw images at random, box everything, and save the chance | Our pick |

So check some images the model didn't choose. Before publishing, a random draw takes {{audit_images_per_day}}, a fixed share of each day. A person boxes every face and plate in each, missed or not. The chance of each draw is saved with the image.

{{figure: four-images}}

One image in a thousand is drawn, and today Q is one of them. The person draws two boxes: a plate the model blurred, and Tomás, whom it didn't. His face is blurred before Q is published, and his box becomes a labelled miss.

On a day Q isn't drawn, the same kind of face behind the same kind of window is missed, and counted nowhere. The draw finds a fair share of those days.

These drawn images are the only ones that can show a miss the model never flagged. So from now on they alone set the cut and judge every model. At the target they turn up about {{audit_misses_per_day}}.

A full check takes four times as long as settling a held image, so the team grows to {{reviewers}}. And a fixed share of each day holds few of the rare cases, such as one new camera. Step 12 comes back to that.

Boxes now come from reviewers, from the draw and from the old cities. How do they become something the detector learns from?

## Step 9: Turn boxes into training rows {#rows}

Tomás's box is drawn on the whole of Q, but the detector learns from pieces. And Q's boxes, the reviewers' fixes and the earlier cities' boxes were each found a different way.

> Think first: Which pixels does a row hold, and which images may say "nothing here"?

One training row is one piece. It is cut again from the stored original by the crop and scale logged when it was scored. So training sees the pixels the detector saw.

That needs a scoring log. For every piece it reads, the cutter writes the crop, the boxes and their scores, the model and the cut. Cutting the pieces again with today's code isn't the same: a changed resize moves every box a few pixels.

Each row holds the boxes people drew in it, where they came from, and the chance it was drawn.

A drawn piece was checked whole, so an empty one is truly empty. A reviewed image was checked only where the person looked, around the doubtful box. So only those pieces become rows. Treat the whole image as checked, and a face elsewhere in it becomes a row that says "no face".

Some things the model keeps taking for faces, like the wheel. Rows of those are a **hard negative**: an example the model keeps taking for a face, kept to teach it what a face is not.

{{figure: three-rows}}

Here are three rows. Tomás's piece of Q, from the draw, with one face box. The wheel's piece of P, from a reviewer who removed its blur, with no box. And a piece of Q's shop fronts, from the draw, with no box at all: an empty piece we can trust, because a person checked all of Q.

Rows chosen by people, such as the wheel, teach well, but they aren't a fair sample. So they train, and never judge. And the log grows with every read.

A new model is trained on these rows. It looks better. Do we swap it in tonight?

## Step 10: Judge a new model before it blurs anything {#gate}

The new model, trained with rows like Tomás's, finds faces behind glass. On last month's draw it misses fewer. But last month's draw is what it trained on. And at night it blurs far more of every image.

> Think first: The new model misses fewer faces on last month's draw. What still has to be true before it blurs a published image?

Test it on what it never saw, then let it run without publishing.

The newest {{eval_days}} of drawn images are kept out of training. The new model gets its own cut, set on them to meet the target, since its scores mean something different. Keeping the old cut could meet the target, or miss it by far.

It must miss no more than the live model in total. We also split the results by country, camera, face size and night, and no slice may rise beyond what its own count can tell from noise.

{{figure: before-swap@offline}}

How much can a month show? It holds about {{eval_misses}} at the target. That's enough to see a large drop overall, not a small one. One camera or one night holds far fewer, so a slice can stop a model, but rarely proves it better.

Then a **shadow run**: a new model reading the same images as the live one, with none of its blurs published. Both read the same day. Every box one finds and the other doesn't goes to a person.

Why not give the new model half of today's images? Its misses would be published before anyone counted them.

{{figure: before-swap}}

Offline, at its own cut, the new model misses fewer faces overall and at night. In the shadow run, it blurs twice the area at night: it takes street lamps for faces. People look at a sample of those boxes, the lamps join the hard negatives, and the model is trained again.

Only then do the model and its cut go live together, with the old one kept to go back to.

A shadow day reads every image twice. And a model waits a month for a test set it never trained on.

Every test so far used cities we already have draws for. The new country opens next month.

## Step 11: Clear a new city with its own sample {#new-city}

The first city of the new country comes in. Its plates are square, in two lines, and the model has never seen one. Misses across all our cities are under the target, and that says nothing about these plates.

> Think first: The model meets the target everywhere we have draws. A country with new plates opens next month. What do we know about it?

A good average hides it. One country is a small part of a large total, so its plates can fail and the total barely moves.

So prove each new place on its own images. Until a city is cleared, its images are held. A random sample of them is checked by hand, every object boxed.

How big must the sample be? Use the **rule of three**: a clean sample of n rules out a rate above three in n, nineteen times in twenty. For our target, a clean sample needs {{audit_objects_needed}}.

{{figure: city-sample@sample}}

Each class is counted apart, so the rarer plates set the size. That's {{city_check_images}}, and {{city_check_hours}} of people's time. A few hundred clean images can't tell our rate from one ten times larger.

The first miss pauses the city. What was missed is boxed, the model is retrained, and a fresh sample is drawn.

{{figure: city-sample}}

Here, the first images checked already show square plates left clear. So the city is paused at once. The people finish boxing every plate in the sample, hundreds of them, and those become rows.

The model is retrained and passes its gate. A fresh sample of the same size finds no miss, and the city goes live. Its share of the draw stays larger for its first months.

The test is strict. A city exactly at the target passes only {{pass_chance_at_target}} of the time, so a city must be well under it to pass.

The city is live and cleared. Six months on, its cameras and streets are not what they were.

## Step 12: Notice a change before the draw does {#drift}

A new camera rig with a wider lens starts in one city. Its faces come out smaller and softer. The draw sees a miss from that rig about once every {{rig_days_per_miss}} at the target, so even a tripling takes weeks to show.

> Think first: A new camera starts today. Its misses won't show in the draw for weeks. What could tell us tonight?

Retraining every night doesn't help. Last night's images have no labels yet, so tonight's model learns nothing about the lens.

Watch what needs no label. When the images coming in move away from the ones the model learned from, that's **drift**, and some of it shows at once.

A monitor reads the scoring log every day, for each camera, city and time of day. It counts the boxes in the doubtful band, the boxes in an image, the blurred area, and the images waiting for review.

{{figure: one-camera@ordinary}}

On the new rig's first day, its images hold fewer boxes than the old rig's on the same streets, and more of them doubtful. The alarm goes off that evening.

{{figure: one-camera}}

When a slice moves, raise its share of the draw at once, and save that larger chance with each draw. Its rows then still count right in every test. Send more of its doubtful band to people, and retrain once the new rows are in.

Here, in a week the draw has found the faces the new lens shrinks too far. They become rows, and the next model, through its gate, knows the lens.

Blur requests, about {{requests_per_day}}, are an alarm too. They come only for faces someone noticed, so they say that something was missed, never how much.

Alarms fire for harmless changes too, such as a festival or snow, so a person decides. And a larger share of the draw costs people's time.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. First, P goes from the originals to the published image.

{{figure: flow-publish}}

Then Tomás's face, found by the draw, teaches the next model.

{{figure: flow-learn}}

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on misses: what counts as one, how far a face shrinks, where the cut goes, and how you'd find the faces the model never flags. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: what is hidden, which mistake is worse, the target and the window |
| 8 | Steps 1 and 2: a safe fallback, and labels counted per face or plate |
| 9 | Steps 3 and 4: the detector, and reading the panorama in pieces |
| 8 | Steps 5 to 7: the cut, a blur that can't be undone, and who a person sees |
| 14 | Steps 8 to 12: the random draw, training rows, a new model, a new city, a new camera |

Say early that a face the model misses is never shown to anyone, even if you only fix it later.

Expect a push on a face cut by a piece's edge, on the detector going down mid-window, on a review queue that is too long, or on blur requests. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with a blur that needs no model, and let P and Q break each design in turn.

1. Nothing trained yet: blur the whole band, and keep it as the fallback.
2. "Blur the faces" can't be scored: a box per face or plate, and a miss per box left clear.
3. Too many faces for people: one detector that returns every box at once.
4. Ana shrinks to a speck: read the panorama in overlapping pieces.
5. A balanced cut leaves Ana clear: set the cut from the miss target.
6. A tight box with a light blur leaves her ear: pad the box, and replace the pixels.
7. Faces just under the cut: hold doubtful images for a person.
8. Faces nobody flags: draw images at random, and box everything in them.
9. Boxes found many ways: rows of logged pieces, with their source and chance.
10. A new model that looks better: its own cut, a test it never saw, and a shadow run.
11. A country we've never seen: a clean random sample, sized for its rarest class.
12. A new camera: watch what needs no label, and raise its share of the draw.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### A face on a piece's edge {#edge-faces}

Pieces overlap by {{overlap_px}}, wider than any face we must find. So a face that crosses one piece's edge sits whole in its neighbour.

{{figure: edge-face}}

Both pieces may find it, and the cutter joins the two boxes into one, at the higher score. It joins boxes that overlap, rather than dropping one as a copy, so a face found only in halves still gets a whole box.

A face wider than the overlap is close to the camera, and it is whole in the shrunk read. A panorama wraps all the way round, so its last piece overlaps its first.

### When the detector stops mid-window {#detector-down}

An image with no answer from the detector is never blurred and never published. It is held, and its pieces are read again when the detector comes back.

{{figure: held-back}}

If the window runs short, we stretch it, or add accelerators. Past a limit the business has agreed, the band blur publishes the image instead.

What survives a restart: the originals and the scoring log. So only pieces with no logged boxes are read again.

### When review falls behind {#queue-full}

Held images wait. They never go out unchecked. First look at which line, camera or city fills the queue: a new rig or a bad model often does.

Reviewers may ask for a higher cut, since most of what they see is wheels. Check on the draw what that would cost in misses first. Adding the wheels as hard negatives usually does more.

### Blur requests from the public {#requests}

A request is honoured at once: the region is blurred and the published image replaced. Then a person confirms it.

{{figure: blur-request}}

A confirmed one is a labelled miss, counted for its city and camera. It is an alarm, not a measure, since only noticed faces are reported. A request to blur a home or a whole person is out of scope here.

### Tiny faces and boxes people disagree on {#specks-and-noise}

Specks under {{smallest_face_px}} get their own class, with little weight in training, so the model isn't punished for finding them.

People draw boxes differently. So a slice of images is boxed by two people, and their overlap is scored. Boxes too loose or too tight are sent back.

Reviewers who see the model's boxes tend to agree with them. In the draw, people box first, and only then see the model's boxes.

### Counting rows drawn at different chances {#pooled-weights}

A new city or a new camera is drawn at a larger share. When we pool results across slices, each drawn image counts by one over its chance. Otherwise the slices we drew more of would weigh too much.

A row with no saved chance can train, but it can't judge. And rows chosen by people never judge.
