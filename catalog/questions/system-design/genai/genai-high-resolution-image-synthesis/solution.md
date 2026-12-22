## The question {#question}

Design a service that turns a short text prompt into a very large picture, for print shops and designers. The finished picture is about 8,000 pixels on each side. Each one takes a lot of computing, yet a designer wants a preview within seconds and the finished file within minutes. And no order may cost more to compute than it can spend.

{{figure: question}}

We'll follow one picture. Noor designs wall prints. She types: "One red kite high over a calm lake at dawn, its string held by a boy on a jetty."

She tries a few rounds of small previews, and approves one: preview 3 of her fourth round. She wants it 2 meters wide. Foldgate Press will print it.

{{figure: how-big}}

Three things in this picture are easy to get wrong. There is one kite, and a model with too much space to fill draws more. The sky is clear, so any line across it shows. And the string is one pixel wide in the preview, yet it has to stay one string all the way across the wall.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How big is the finished picture? | {{side_px}} on each side, square for now. Printed 2 meters wide, people stand close to it. |
| How fast must it be? | A round of {{candidates}} within {{preview_target_s}}, since designers try several prompts. The finished file within {{print_target_min}} of approving one. |
| Must the print be the preview they approved? | Yes. The same things in the same places, with the detail a print needs. Anything else, and they ask for their money back. |
| How many orders? | About {{orders_busy_hour}} in the busy hour, each after about {{rounds_per_order}} of previews. |
| What may one order spend on computing? | At most {{budget_cents}} for each order, previews included. The designer pays when the order starts. Today some renders cost us more than that. |
| What do we draw on? | GPUs we rent, one kind, at {{gpu_hour_price}} an hour. A GPU is a chip that does a model's arithmetic fast. You may use a hosted model, one another company runs, if it does the job. |
| What may not be drawn? | Sexual, hateful or violent pictures, and real people. Refuse them, and say why. |
| Who fetches the finished file? | The designer or the print shop, over an ordinary office line, about {{shop_bytes_s}}. On a bad day it drops every minute or two. |

So a prompt becomes a round of small previews. The designer approves one, and it becomes a full-size file. We call that second job a render. The print must be the approved picture, with no visible joins and nothing new in it.

We know what a render will cost before it starts, and keep it inside the order's budget. The file gets through even when the line drops.

How well? Previews come on time however many renders are running. A file comes on time even when a machine is lost on the way. And a cheaper setting goes live only after people have judged its prints.

We leave out training the image model, editing a picture by hand, the printing itself and the payment. Shapes other than square are in Go deeper.

## The numbers that matter {#numbers}

Four numbers shape this design.

**Drawing the whole picture in one pass, every step over all of it, takes {{one_pass_min}} of a GPU.** So it has to be cut into pieces.

**One full-size picture takes {{render_s}} of GPU time.** That's minutes, not seconds. It decides the price of an order, and who waits for whom.

**At the finest setting, an order costs {{detail_order_cents}}.** That's over the budget. So we must know the price before we start.

**After its own work, a round of previews has {{round_room_s}} left of its {{preview_target_s}}.** So it can't wait for a render to finish.

{{all-numbers}}

## Step 1: Draw four small previews {#preview}

Noor types her prompt about the kite. She wants to see a few pictures in seconds, and to pick one.

> Think first: Noor types a prompt and wants a few pictures in seconds. What is the simplest thing that works?

One call to an image model. The order service is our own small server behind the page. It passes her words to a **diffusion model**: a model that starts from random noise and removes a little of it at each step, steered by the words. In the end a picture is left.

It draws at the size it was trained on, {{tile_px}} on each side. A seed, which is just a number, picks the starting noise. So four seeds give four different pictures.

{{figure: first-round}}

We use a quick version of the model that needs only {{preview_steps}} for a preview. A round of {{candidates}} takes {{round_s}} of one GPU, well inside the {{preview_target_s}} we promised.

In Noor's fourth round, preview 3 has it all. There's one red kite, a clear sky, the boy, and a thin string between them.

Some prompts we must refuse. A small classifier, a model that sorts things into kinds, reads the words before anything is drawn. Then it looks at each preview before anyone sees it. It learned from prompts and pictures that people marked allowed or not. When it refuses the words, or one of the four, the page says so and why.

Could we call a hosted image model instead? It draws good previews, with nothing for us to run. But it hands back only a finished picture, in its own sizes and versions.

We'll soon need to work inside the drawing, between two steps. So we run an open model ourselves, on GPUs we pay for, busy or not.

Now Noor has a picture she loves, {{tile_px}} on each side. The print needs {{side_px}}.

## Step 2: Grow the preview she approved {#enlarge}

The first idea is to ask the same model for the same prompt, at {{side_px}}. Three kites come back, over a lake we've never seen. The model learned from small pictures, so it fills a large space with several of them.

{{figure: same-kite@asked}}

> Think first: Noor approved preview 3. How do we get that same picture, eight times as wide?

| Option | Verdict |
|---|---|
| Ask for the prompt at full size | Breaks: three kites, and not the picture she approved |
| Draw preview 3's seed again at full size | Breaks: more pixels need more noise, so it's different noise and a different picture |
| Only enlarge the pixels, or use a small model that sharpens as it enlarges | Works at a cost: fast, nearly free, and fine for a small print. Up close the kite's cloth is a smear |
| Enlarge it, add part of the noise, and draw again | Our pick |

Start from preview 3, not from the words. We enlarge its pixels to the full size. That gives the right picture, but a soft one. Then we add back part of the noise, and let a model remove it again. This time it's the full model, slower and better at detail: {{tile_steps}} where the quick one takes {{preview_steps}}.

This is **image-to-image**: starting the drawing from a picture with part of the noise added, not from pure noise.

{{figure: same-kite}}

The kite, the lake and the boy are already there, so they stay in place. The model draws fine detail on top: threads in the cloth, ripples, planks. Enlarging alone can't do that, because the preview never held those threads. That's the aim, at least. Step 4 shows that one jump of eight doesn't get there.

How much noise to add is a dial. Too little, and the picture stays soft. Too much, and the kite moves, or grows a second tail. And new detail can be wrong detail, so we'll have to check it.

Could we add "only one kite" to the prompt? It may draw one. It's still another kite over another lake.

So we know what to draw. But the model must now work on the whole large picture at once. How long does that take?

## Step 3: Redraw it in tiles {#tiles}

Redrawing the whole picture in one pass takes about {{one_pass_min}} of a GPU. We promised the file within {{print_target_min}}.

> Think first: One pass over the whole picture takes {{one_pass_min}}. Where does the time go, and how do we cut it?

Most of it goes to **attention**: the part of the model where every patch of the picture looks at every other patch. Eight times as wide and eight times as tall is sixty-four times the patches, and about four thousand times the pairs.

So we cut the enlarged picture into tiles of {{tile_px}}, the size the model knows, and redraw them one at a time. The enlarged picture we work on is the canvas. A patch now looks only at the patches of its own tile.

{{figure: pairs}}

Side by side, {{cut_tiles}} cover the canvas. Each takes {{tile_s}}, so all of them take {{cut_tiles_s}}. The time now grows with the pixels, not with the pairs.

There's a second reason for tiles: memory. The model draws in a compact form of the picture, much smaller than its pixels. A last short job turns that into pixels.

For the whole picture at once, that job needs about {{decode_bytes}}, more than one of our GPUs has. So we do that a tile at a time too.

Would a GPU with more memory do instead? The whole picture might fit. But every patch still looks at every other, so the time hardly changes. And with a third of the steps, one pass still takes longer than we promised.

A tile sees nothing outside itself. The one that holds the kite's tail doesn't know where the kite is. Now look at a tile in the middle of the sky. It covers a patch of preview 3 only {{seen_px}} wide, blown up eight times.

## Step 4: Double three times, not eight at once {#double}

Eight times larger in one jump, each tile is a blur. With little noise added, the sky and the string stay blurred. With a lot, one tile of empty sky is told "one red kite", and draws a small kite of its own.

{{figure: bigger@one-jump}}

> Think first: A tile of empty sky, eight times enlarged, has drawn its own little kite. What do we change?

Take smaller jumps. We go up in three doublings: enlarge to twice the size, redraw in tiles, and use the result as the start of the next. This is **coarse-to-fine** drawing: the large shapes first at a small size, then finer detail at each larger one.

At each doubling, a tile only adds the detail of one doubling. A little noise is enough for that. And with little noise, a patch of sky stays a patch of sky.

{{figure: bigger}}

At the first doubling, one tile holds a quarter of the picture: the kite, its tail and the sky around it. At the last, a tile at the kite holds mostly cloth. By then the doubling before has already shown it which way the threads run.

What do the extra doublings cost? They take {{three_cut_tiles}} in place of {{cut_tiles}}, so {{three_cut_s}} in place of {{cut_tiles_s}}. It's a small rise, because each doubling has four times the tiles of the one before. The last is most of the work.

Couldn't we write separate words for each tile, such as "clear sky"? That stops the small kites. But something must describe every tile, from a blur, and the detail still has to be made in one jump.

One thing to watch: a fault in an early doubling is copied into every later one.

Now there's one kite, one lake and sharp cloth. Then we look along the sky, and there's a faint straight line where two tiles meet.

## Step 5: Let the tiles agree at every step {#joins}

Two tiles meet in the clear sky. Each was drawn alone, from its own noise, and one came out a shade lighter. On a screen nobody sees it. On a wall it's a straight line, and the first thing people notice.

> Think first: Two tiles meet in the middle of a clear sky. What makes them agree there?

First, let them overlap by {{overlap_px}}, so both draw the strip between them. Then there are three ways to join them.

| Option | Verdict |
|---|---|
| Finish each tile, then fade one into the other | Breaks: each has drawn its own faint haze by then, and the two fade into a smudged band, {{band_cm}} wide on the wall |
| Draw tiles in order, each continuing its finished neighbor | Works at a cost: each join is good, but small drifts of color add up along a row |
| Average the overlaps at every step | Our pick |

The noise is drawn once, for the whole canvas. Then, at each step:

1. Every tile says what noise it would remove.
2. Where tiles overlap, we average what they say. A tile counts for less towards its own edge.
3. The whole canvas moves on by one step.

This is **tiled diffusion**: drawing overlapping tiles together, and averaging the overlaps at every step.

{{figure: two-skies}}

In the shared strip, the left tile would leave the sky a little lighter, the right one a little darker. After step 1, both carry on from the average. By the last step they're drawing the same sky, so there are no two versions of it to hide.

Overlaps mean some sky is drawn twice or more. The three doublings now take {{all_tiles}} instead of {{three_cut_tiles}}, and {{render_s}} instead of {{three_cut_s}}. And every tile must finish a step before any starts the next. Several GPUs would have to swap strips after every step, so we keep a doubling on one.

Couldn't we blur the line away at the end? On a clear sky, a blurred strip is itself a mark. And giving every tile the same noise makes a pattern that repeats across the sky like wallpaper.

Turning the canvas into pixels a tile at a time can still bring a faint line back. So each tile is turned with a margin that's thrown away, and we look at the result.

The sky is one sky now. But look at the string. In one shared strip, it has become two pale strands.

## Step 6: Check the joins, and redraw only the fault {#inspect}

One tile put the string a little to the left, its neighbor a little to the right, and the average kept both. Averaging suits a sky, not a thin line. For {{band_cm}} on the wall, the kite hangs on two pale strands.

{{figure: the-string@broken}}

> Think first: The sky is smooth, and in one strip the kite's string has split in two. Who notices, and what do we redraw?

Not Noor. On her screen the whole picture is shrunk, and the two strands melt into one. A model that reads pictures, given a shrunk copy, can count the kites but not see the split. It could look at every strip at full size. That's {{strips}} to read for one print, and each look is slower and costs more than following a line in code.

So our own code looks, at full size, after each doubling. It follows every shared strip and asks two things. Does the color jump at its edges? And does a line that goes in on one side come out on the other as one line, as strong all the way through?

When a join fails, we redraw the two tiles beside it, and the ring of tiles around them. They go back to the picture as it was before this doubling, and take new noise, but less of it. The overlaps are averaged at each step as before.

Everything outside the ring is held still. At every step it's set back to the finished picture, with as much noise as that step has, so the new part has to meet it. This is **inpainting**: redrawing one region of a picture while the rest is held still.

{{figure: the-string}}

The string was whole after the second doubling. So with less noise, the redrawn tiles keep to it. That's {{repair_tiles}}, which take {{repair_s}}. Drawing the whole last doubling again would take {{last_s}}, and could split the string somewhere else. Faults found in one doubling are mended together, and each one far from the others costs a repair of its own.

Two quicker looks run beside this one. Shrunk to its size, the picture must still match preview 3. If the kite moved or grew a second tail, that doubling is drawn again with less noise. That's cheap after the first, which settles the large shapes. When the budget has no room for it, as after the last, a person looks.

And the classifier from step 1 reads every tile at full size, since a tile can draw a face too small to see in the whole. What it refuses is redrawn the same way.

The checks are wrong both ways. They pass a faint fault, and they can stop a real edge, such as the jetty's, that happens to lie along a join. So a suspect edge is compared with the picture before this doubling. If it was there already, it isn't a fault.

How rarely may the check be wrong? A print has {{strips}}, over its three doublings. If it wrongly stopped one in a hundred, every print would need about two repairs for nothing. We plan for {{repair_pct}} of prints to need one. So it may stop only about one in {{strips_per_stop}}, real faults included.

After two failed repairs a person looks, and Noor's page says her file will be late.

So we can make a good file. Then Noor picks the setting called "finest detail". Can we afford it?

## Step 7: Price the render before it starts {#budget}

The finest setting gives each tile {{detail_steps}} instead of {{tile_steps}}. With her previews, Noor's order would cost {{detail_order_cents}}. An order may spend at most {{budget_cents}}.

> Think first: Noor picks the finest setting. When do we learn that it costs too much?

When she clicks approve, before any GPU starts. We can, because the drawing takes the same time whatever is in the picture. It's the number of tiles, times the steps for each, times the time of a step. Only repairs depend on the picture, so we set some time aside for them.

So the order service adds up four things: what her previews used, the render, one repair, and a little for work a lost machine makes us do twice. It compares the sum with the budget.

If it fits, it sets that GPU time aside and stores the render, in one write to the order store, and answers at once. If it doesn't fit, the page offers what does. This is **admission control**: deciding whether work may start before any of it is done.

An average order at the standard setting costs {{order_cents}} when nothing needs a repair. That counts the hours GPUs stand idle, since we pay for those too. With what we set aside, it's {{held_cents}}. That fits.

{{figure: fits}}

For Noor's kite, the page offers three choices:

- the standard setting at full size;
- the finest for a print 1 meter wide, half the size and just as sharp, for {{half_detail_cents}};
- the finest at full size, for an extra charge that raises the order's budget.

She takes the standard one. She has the page open in two tabs, and clicks approve in both. She gets one render, because the write goes through only if the order isn't rendering already.

Can previews eat up the render? Beside a standard render and what we set aside, {{free_rounds}} fit in the budget. The page says so before she starts one that costs extra.

Why not start, and stop when the budget runs out? Then we've spent it all, and have nothing to give her.

What about a second repair? It runs only if the order still has room, and an average one does.

Past the limit, nothing starts by itself. A person on our side lets it run at our loss, or gives Noor her money back. We count how often that happens.

The estimate leans on step times we measured, so each new kind of GPU needs measuring first.

To keep a second of GPU time this cheap, we run few spare ones. In the busy hour, all of them are often drawing prints. Then Noor's colleague asks for a round of previews.

## Step 8: Pause a render for a preview {#pause}

The busy hour's orders keep {{offered}} drawing, so we run {{fleet}}, a few to spare. When all of them are on prints, one comes free about every {{free_gap_s}}. After its own work, a round can spare only {{round_room_s}}.

> Think first: Every GPU is in the middle of a print when a round of previews arrives. What does it wait for?

| Option | Verdict |
|---|---|
| One line, first come first served | Breaks: a round waits behind every render in front of it |
| Rounds go first, but no render is interrupted | Breaks: the next GPU comes free after {{free_gap_s}} or so |
| Some GPUs only for previews | Works at a cost: rounds keep only {{preview_gpus}} busy on average, but they come in clumps, so several more stand idle |
| Interrupt a render after one step on one tile | Our pick: a GPU stops within {{tile_stop_s}}, the longest of a render's small jobs |

We keep two queues, lines of waiting work: one for rounds, one for renders. A worker is the program that runs on a GPU. A free worker takes rounds first.

If none is free, a round interrupts a render. That worker finishes the one drawing step it's doing on one tile. It leaves the canvas in the GPU's memory, draws the round, and carries on with the next tile. Taking a machine from work that can wait, and giving it back later, is called **preemption**.

{{figure: who-waits}}

It's quick for two reasons. The pieces of work are small: waiting for the step to end over the whole canvas would take up to {{step_loss_s}}, far too long. And every GPU keeps both models loaded, the quick one and the full one.

Say the round arrives while a worker is on tile 40 of its {{tiles_last}}, in drawing step 7. It ends that step on that one tile, and draws the four previews. Then it goes on with the next tile, still in drawing step 7. Noor's print is {{round_s}} later, and nobody notices.

Couldn't we pause only between two doublings? Each render has just three such places to stop, so the next one is still several seconds away. And a new GPU takes minutes to start.

Do the prints suffer? Even with a repair, a lost machine and the work of putting the file together, a print takes {{print_time_min}} of the {{print_target_min}} we promised. The rest is room for pauses and a short line. We always pause the render that has been paused least, so none is held up again and again.

If rounds pour in, every render slows down together. Then the page shows a later time for the file.

Noor's canvas now sits in one GPU's memory for minutes. Then that machine dies.

## Step 9: Save the canvas after every step {#save}

It dies near the end of the last doubling. Doing that doubling again takes {{last_s}}, and brings an average order to {{redo_cents}}. It may spend at most {{budget_cents}}.

> Think first: The GPU dies near the end of the last doubling. How much do we draw again?

One step, if we saved the rest. Each time a step is done over the whole canvas, the worker saves the canvas to the picture store. Then it notes in the order store which save is the latest. This is a **checkpoint**: a copy of work so far, saved so another machine can carry on from it.

How do we know a worker is dead? It holds the render on a lease: a claim that runs out after {{lease_s}} unless it's renewed. It keeps renewing while it's paused, too. When the lease runs out, the render goes back in the queue. Another worker takes it as attempt 2, and starts from the latest save.

{{figure: lost-gpu}}

So the GPU dies in drawing step 11. The second worker loads the canvas as it stood after drawing step 10, and draws the eleventh again. At most {{step_loss_s}} of drawing is lost, which is what we set aside for when we priced the order.

What if the first worker was only cut off, and comes back? The order store holds the number of the current attempt. The old worker's note says attempt 1, so it's refused, and its save is never used.

Who puts a render back in the queue? The order service sweeps the order store every few seconds. Any render there that isn't finished, and that no live lease holds, is queued again. So an approved render isn't lost either, if the order service dies after storing it and before queueing it. If a render lands in the queue twice, only one worker gets the lease.

A round has no lease. If it isn't back within {{preview_target_s}}, the order service queues it again for another GPU, and the page says it's taking longer.

Is saving this often too much? In the compact form the model works on, the canvas is {{canvas_bytes}}. That's quick to save beside a step that takes {{step_loss_s}}. Saving after every tile would lose less, for many times the writes.

Once a doubling's steps are done, each tile is saved as pixels when it's ready. So that part isn't lost either.

Couldn't we save only after each doubling? The last doubling is most of the work, and it's the one we lost. Running every render on two GPUs at once would lose nothing, and cost nearly twice as much.

Noor's file comes about a minute later, and her page says it's still being drawn. Then the last tile is done, and every join passes. The file is {{file_bytes}}, and the shop's line drops.

## Step 10: Send a file that can be resumed {#deliver}

Foldgate Press downloads Noor's file. At {{shop_bytes_s}}, it takes {{download_s}}. Three quarters of the way, the line drops, and a plain download starts again from nothing. On a day when the line drops every minute or two, that may never finish.

> Think first: The shop's line drops three quarters of the way through the file. What does the next try download?

Only what's missing. The shop's download asks for every byte after the last one it holds. That's a **range request**: asking for part of a file, not all of it.

{{figure: the-line}}

For that to work, the file behind the link must never change. So it gets a name that never means anything else. A corrected file gets a new name, and two versions are never mixed.

Who makes the file? When the last check passes, the render is marked as drawn in the order store. An assembler, a program that needs no GPU, picks it up:

1. It joins the finished tiles into one picture.
2. It converts the colors to the four inks of the shop's printer.
3. It uploads the file in parts, each with a checksum, a short number that shows whether a byte changed.
4. The file appears only when every part is in.

Noor's page then gives a signed link: a link to this one file that carries its own permission and an end date. If it has run out by the time the line is back, her page makes a new one for the same file.

A browser may take a new link for a new file, and start again. So the link opens our own small download page. It checks that the file's checksum is the same, and asks only for the bytes it lacks.

Anyone who has the link can fetch the file until it ends. So it ends within a week, and only Noor's page can make another. After that week we delete the large file and its tiles, and keep the preview, the settings and the seeds.

Couldn't we compress the file hard, to make it small? That leaves blocks and bands in a clear sky, the very marks we worked to remove. Mail won't take a file this large. And cutting it into several files leaves the shop to join them, and maybe get it wrong.

Noor's kite is on the wall. Now someone proposes fewer steps in the last doubling, to save money. Would anyone see it?

## Step 11: Judge a cheaper render at print size {#measure}

With {{cheap_steps}} instead of {{tile_steps}} in the last doubling, each order costs {{cheap_save_cents}} less. The first few prints look the same. But a few prints can't show a fault that hits one picture in twenty.

> Think first: Fewer steps would save money on every order. How do we find out whether the prints get worse?

Keep a **golden set**: fixed, approved previews that every new way of rendering is tried on. Ours has {{golden_previews}}. Each is labeled by what's hard in it, such as clear skies, thin lines or fine texture. The hard kinds get more than their share, so each can be read alone: {{thin_previews}} have thin lines.

We render each preview both ways, from the same noise. Then two people from the print room look at both files, side by side, without knowing which is which. They mark each one fit to print or not. A third settles it when they disagree.

They look on a large 4K screen that shows the picture as large as the print, and move over all of it, about twelve screenfuls. Shrunk to fit the screen, the two would look alike.

Now count only the previews where one way is fit and the other isn't.

{{figure: both-ways@whole-set}}

Over the whole set, the cheaper way is behind by {{all_loss}}. Could that be luck?

If the two were equally good, each of those previews would be a coin toss. The gap from coin tosses alone usually stays under {{all_luck}}, twice the square root of how many there are. So there's no clear loss.

{{figure: both-ways}}

Then we look at the previews with thin lines. There it's behind by {{lines_loss}}, where luck usually stays under {{lines_luck}}. Strings and wires break more often. So pictures like Noor's keep all {{tile_steps}}.

On all the others together, the cheaper way isn't behind at all. It's ahead by {{rest_lead}}, which luck alone could do. So it's tried only on those.

"No clear loss" isn't "the same". A set this size can hide a small one. So the cheaper way goes to a small share of orders first, and we watch the repairs and the complaints.

Something must now spot thin lines in a preview. A small model does, trained on previews people marked. It runs before the price is given, since it decides the steps. When it isn't sure, the render gets all of them.

One comparison takes {{golden_hours}} of people's time, and about {{golden_gpu_dollars}} of GPU time, drawn outside the busy hour. And with several labels looked at together, one may look bad by luck. So a label that fails is judged once more, on new previews of that kind.

Couldn't our own checks count the good files? They look at joins. Rough cloth in the middle of a tile passes every one of them. And waiting for complaints is slow and costly: each one is a wall print paid for twice, and most people never say why they left.

That's the final design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. First, a prompt becomes a round of previews. This time every GPU is busy.

{{figure: flow-round}}

Then the approved preview becomes a file.

{{figure: flow-print}}

And before a cheaper setting goes live, it's tried on the golden set.

{{figure: flow-change}}

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on how a small picture becomes a large one without a visible join, and on who pays for it. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how large, how fast, whether the print must be the preview, what an order may spend |
| 8 | Steps 1 and 2: small previews, then the approved one as the start of the large one |
| 13 | Steps 3 to 6: tiles, doublings, overlaps averaged at every step, and a check on the joins |
| 9 | Steps 7 and 8: the price before the start, and a render that pauses for a round |
| 5 | Steps 9 and 10: a lost machine, and a file that can be resumed |
| 5 | Step 11: whether a cheaper setting is good enough |

Work out the GPU time early. Nearly every later decision leans on it.

Expect a push on memory, on splitting one picture over several GPUs, or on colors that ink can't make. Others ask about long prints, a reprint next year, how you know the checks work, or a part that's down. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with a small preview that works, and asked for it with sixty-four times the pixels.

1. A few pictures in seconds: a quick diffusion model, at the size it was trained on.
2. Three kites: start from the approved preview, part noised, not from the words.
3. {{one_pass_min}} for one pass: cut the picture into tiles, so patches look only at their own tile.
4. A small kite in an empty sky: three doublings, each with a little noise.
5. A line down the sky: overlap the tiles, and average at every step.
6. Two pale strands: check every shared strip at full size, and redraw only the tiles around a fault.
7. An order over its budget: price the render first, and set the time aside.
8. A round behind a print: pause a render after one step on one tile.
9. A dead machine: save the canvas after every step, hold each render on a lease, and queue again what no worker holds.
10. A dropped line: a file that never changes, fetched from where it stopped.
11. Is cheaper good enough? People judge a fixed set at print scale, label by label.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### What has to fit on the GPU {#what-fits}

One GPU has {{gpu_memory}}. Both models stay loaded, and take {{models_bytes}} of it.

The canvas itself is tiny. In interviews its compact form is called a latent: a grid of numbers with one cell for every 8 by 8 pixels. So the whole canvas fits beside the models, and the worker reads its tiles from there.

{{figure: fits-in-memory}}

Turning the latent into pixels is what needs room, for that job holds many numbers for each pixel while it works. For one tile it's {{decode_tile_bytes}}. For the whole picture it's {{decode_bytes}}, more than the GPU has.

So it's done a tile at a time, and that has a trap. A tile's edge pixels depend on what lies just past the edge. Cut there, and the two sides differ by a shade, so a faint line comes back at the last moment. So we turn each tile with a margin around it, throw the margin away, and keep the middle.

### Colors the printer can't make {#colors}

A screen makes colors with light, and some of them no ink can match. The bright red of Noor's kite prints a little duller.

{{figure: ink}}

The assembler converts the picture with the shop's color profile: a table of the colors its printer can make. Colors outside it move to the nearest one inside.

Noor shouldn't learn this from the wall. So when she approves, the page shows preview 3 as it will look in ink, and warns her when much of it will shift.

If the shop picked the wrong profile, we convert again from the finished tiles, as a new file. No GPU is needed. That's why the tiles are kept until the week is over.

### One picture on several GPUs {#many-gpus}

One render takes {{render_s}} on one GPU. Could several share it? The tiles of a step don't need each other until they're averaged. So two GPUs can take half the tiles each.

{{figure: shared-out}}

But after every step they must swap the strips they share, and each waits for the slower one. The GPU time is the same, plus a little for the swapping. The wait is shorter.

It doesn't make an order cheaper, and it takes two GPUs from everyone else at once. And if one dies, both go back to the latest save. So we use it only for an order that's running late.

### Long and narrow prints {#other-shapes}

A shop window needs a print five times as wide as it is tall. Tiles are counted along each side, so the price still comes straight from the shape.

{{figure: panorama}}

The preview is drawn in the same shape, with about as many pixels as a square one. The model manages mild shapes. Past a limit, it repeats the kite even in the preview, because it never learned such wide pictures.

Past that limit, we draw the preview in overlapping tiles too, averaged at every step. Each part gets its own words: "a red kite" for one, "calm lake, clear sky" for the rest. Long prints also get a label of their own in the golden set.

### The same print a year later {#print-again}

Foldgate Press's print fades, and Noor wants another. The large file is long gone. We kept what's small.

{{figure: reprint}}

The same preview, seeds, setting and model version draw the same picture again, near enough. It isn't byte for byte the same, since another kind of GPU rounds its sums a little differently. So the new file goes through every check, like any other.

That means keeping each old model version for as long as we promise reprints. We say how long that is when Noor orders. Anyone who needs the exact file is told to keep it.

### Keeping the checks honest {#honest-checks}

How often does the join check miss a fault? We can't ask the check. So each day a person looks closely at a random sample of delivered files, and at some the check stopped.

Real faults are rare, so that sample holds few. So we also plant some. We take files a person passed, split a string or shift a shade at a few hundred joins, and count how many the check finds.

{{figure: planted}}

The check needs a line for how large a jump in color is too large. That's set on joins people have marked good or bad, never by a guess. It's set again after each change of model or steps, since a new model fails in new ways.

An alarm goes off when the share of renders that need a repair rises well above its usual level. The checks haven't changed, so the pictures have.

The classifier and the model that spots thin lines are tested the same way: on previews and tiles that people marked, and that neither was trained on. The classifier's line leans towards refusing.

### When a part is down {#outages}

The rule: nothing is shown or delivered unchecked, and the page says what it's waiting for.

{{figure: down}}

With the order store down, no worker can renew its lease. If every lease then ran out at once, the renders would all be handed out a second time. So when the store returns, it extends every lease first, and only then gives any away.

With the picture store down, a render waits at its next save. Its GPU can still draw rounds, but the previews have nowhere to go either, so the page tells designers to try again shortly.

With half the GPUs gone, rounds still go first. Prints are late, and the page gives the new time. If the line grows too long, we stop taking new renders before we break a promise to those already in it.
