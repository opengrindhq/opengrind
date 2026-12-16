## The question {#question}

Build a visual search feature for a shopping app. A person photographs an item and gets back similar products they can buy. Photos are taken in poor light and at odd angles, and the catalogue changes every day.

{{figure: question}}

We'll follow one photo. Tara is in a café in Pune, and likes the table lamp in the corner: a white linen shade on a brass base. She takes a photo from above, in lamplight. A sofa fills much of it, and a cushion hides the lamp's foot.

We sell that lamp. Our own picture shows it bright, straight on, on plain white. Every design in this story gets Tara's photo, and each time we ask: where in the results is the brass lamp?

Here's one problem to keep in mind. Suppose the search puts the right lamp far down the list. The shopper never scrolls that far, and saves another lamp. We write down a search that ended in a save.

{{figure: one-save}}

How would we ever find out that we had the right one? Step 10 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Does the shopper want that exact product, or anything like it? | The exact product if we sell it, and it comes first. If we don't, or it can't be bought, things that look like it. |
| How big is the catalogue, and how fast does it change? | About {{products}}, with {{images_per_product}} of each on average. About {{new_products_per_day}} arrive, and about as many leave. |
| How many searches, how fast, and how many results? | About {{searches_per_day}}. Our servers get {{server_budget}} once the photo has arrived. The first screen shows {{shown}}. |
| Is stock the same everywhere? | No. A shopper can only buy what ships to their region, and there are {{regions}}. A stock service knows every warehouse. |
| Do we have photos matched to products today? | There's no photo search yet. Buyers have attached {{review_photos}} to their reviews. A small team can grade {{graded_pairs_per_week}}, each a photo beside a product. |
| May we keep shoppers' photos? | Only if the shopper agrees, and about {{consent_pct}} do. A kept photo is deleted when they ask. |

So the search must put the exact product first, and show only what can be bought in the shopper's region now. A new product should be findable soon after it goes on sale. And we must find out when the search misses, and learn from it.

A good search ends with a product saved or put in the basket. We also watch how many results turn out to be sold out. And we look at dim and tilted photos on their own, because a good average can hide them.

We leave out text search, checkout and the product page, which exist. Taking the catalogue's pictures is somebody else's job, and so is checking uploads for harmful ones.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{images}} in the catalogue.** Any of them could be the match, so the way we search them decides the cost.

**{{server_budget}} for our servers.** That's time for a careful look at a few hundred pictures. The rest must be ruled out almost without looking.

**{{review_photos}} from buyers' reviews.** They're the only photos taken in real homes that already come with a product. They can teach a model what lamplight does.

**{{stock_ratio}} for each new picture.** Stock moves far more often than pictures do, as {{fig:two-speeds}} shows. So the two should be kept apart.

{{figure: two-speeds}}

{{all-numbers}}

## Step 1: Look for the closest pictures {#closest-pictures}

Tara sends a photo and no words. We could compare it with our picture of the lamp, dot by dot. That fails at once, because the light, the angle and the background are all different.

> Think first: How can we compare a photo from a café with a picture taken in a bright studio?

Compare what the pictures show, not their dots. Somebody has already trained a model to name everyday things in pictures. **Training** means showing a model many examples, and nudging it after each one until its answers are good.

Just before it picks a name, that model turns the picture into a list of a few hundred numbers. We take that list.

Pictures of like things get lists that are close. Such a list is called an **embedding**. Picture it as a place on a map: lamps sit in one corner, and sofas in another.

{{figure: near-far@catalogue}}

So the first design needs no training and no labels. Run the model once over every catalogue picture, and store the lists. When a photo arrives, run the model on it, and compare its list with every stored one. Show the closest.

It works on the first day, and every later design has to beat it.

Now Tara's photo. It lands here.

{{figure: near-far}}

Her first screen is full of sofas and cushions. The model isn't wrong: much of her photo is a sofa, and it compares whole pictures.

## Step 2: Find the item in the photo {#crop}

The numbers describe all of Tara's photo, and the lamp is a small part of it. So the sofa wins.

> Think first: The photo is mostly sofa, and Tara wants the lamp. What would you change?

Cut the lamp out first. A second model draws a box around each thing in the photo that we might sell. That's called **object detection**. It learns from photos where people have drawn the boxes.

{{figure: crop}}

The app puts a dot on each thing, and searches at once with the one nearest the middle. If we guessed wrong, she taps another dot. That's one more search, and our count includes it.

Only the part inside the box becomes numbers. Some catalogue pictures show a whole room, so we cut those the same way. Now both sides show one item.

Tara's crop lands in the lamp corner of the map, and every result is a lamp. The brass one has come up to place 900, counting each product once.

{{figure: lamp-place@cropped}}

The detector is one more model to look after. If it misses the item, Tara has to draw the box herself. When it cuts too tightly, part of the base is lost.

So the screen shows a full page of lamps, and the brass one is at place 900. Does that count as working?

## Step 3: Agree on what a good match is {#good-match}

One of us says the page of lamps works, and the other says it failed. Until we agree, we can't tell whether a change helps.

> Think first: The screen is full of lamps, and not the one Tara saw. Did the search work? Who says so?

Write down what Tara would say. A person looks at a photo beside a product, and gives one of four grades.

{{figure: four-grades}}

The black lamp is the same design in another colour, so it's close. The cushion is no match, though its linen is just like the shade's.

We could launch, and count what people open. But people open whatever is on the screen, so a page of wrong lamps still gets taps.

Instead, keep a fixed set of test photos, and run every design on them. Two questions matter.

**Did the exact product reach the first screen?** This one needs no grades. We use photos whose product we already know: some from buyers' reviews, and some that our own staff take in dim rooms. Then we count how often that product is among the first {{shown}}. The measure is called **recall at K**, and here K is the size of the screen.

**Is the rest of the screen any good?** Recall can't say, because it only looks for one product. The grades can. Grading is slow, paid work, and the graders need written rules with pictures, or they disagree too.

One rule protects the test. The products in these photos are fenced off now, before any training, and so is each one's **family**: the same design in its other colours. No model may ever learn from their pictures. Otherwise the test asks what it has already seen.

For Tara's photo, the answer is now clear: the search fails. It knows a lamp from a sofa, but not this lamp from the next one.

## Step 4: Teach it which lamps are the same {#pairs}

The brass lamp is at place 900 because the ready-made model learned to name things. To that model, one lamp with a white shade is as good as another.

> Think first: The model puts every white-shaded lamp in one heap. How would you teach it which ones are the same product?

Train it on pairs. Show it two pictures of one product, and nudge it so that their places on the map move closer. Then show it a different product, and nudge that one away.

{{figure: pull-push}}

The score that guides each nudge is a **contrastive loss**. It's low when pictures of one product are close together and others are far away.

Which products do we push away? A sofa is far off already, so pushing it teaches nothing. The pushes that teach most are look-alikes, such as the other maker's lamp. We find the first ones with the ready-made model: which wrong products does it put nearest to each picture?

We leave the black lamp alone. It's the same design, and if the brass one is sold out, it's what Tara would want next. So products of one family are never pushed apart.

| Option | Verdict |
|---|---|
| Train the model to name the exact product | Breaks: {{products}} is a huge list of names, and each day brings products that have no name in it yet |
| Push every other product away equally | Slow: most pushes are on sofas and shoes that are far off already, so it learns little about lamps |
| Pull pictures of one product together, and push look-alikes away | Our pick |

We call the trained model the **encoder**. It handles both sides, the photo and the catalogue, so both land on one map. It never learns product names. A lamp that arrives tomorrow gets its place without any training.

And we already own pairs for nearly every product: its own catalogue pictures. The price is days of machine time. Two sellers may also list the same lamp, and we'd push those apart. Go deeper shows how we catch that.

Does it work? As a quick test, we hold back some catalogue pictures at random, and ask for another picture of the same product. The encoder gets nearly all of them right.

Then we try Tara's photo. The brass lamp is at place 212.

## Step 5: Train on photos like Tara's {#real-photos}

A nearly perfect test, and place 212. The quick test asked an easy question: match one bright catalogue picture with another. No shopper ever sends one of those.

{{figure: two-pictures}}

> Think first: The encoder is nearly perfect on catalogue pictures, and poor on Tara's photo. What's missing from its training, and where could you get it?

It has never seen lamplight, so training must look more like the job.

| Option | Verdict |
|---|---|
| Spoil the catalogue pictures ourselves | A fallback: it covers every product, but a tilt can't show a side the camera never saw, and darkening isn't lamplight |
| Use buyers' review photos | The best we have: real light and real homes, but probably mostly clothes and shoes, and some will show the box or the wrong item |
| Pair a photo with whatever the shopper saved | Breaks: nobody has searched yet, and people also save by price and taste, so a saved look-alike would be taught as the same lamp |
| Review photos first, spoiled pictures where there are none, graded photos for the gaps | Our pick |

Buyers have left {{review_photos}}, each tied to the thing they bought. We count them by category first, to see what's missing. Then the detector must find the right kind of thing in each one, and the ready-made model must place it near the product. People look over a sample.

Photos that pass are paired with their product's catalogue pictures. The fenced-off families stay out.

Nobody reviews some products. For those, we change the catalogue picture on purpose: darken it, tilt it, cover part of it, paste it into a room. That's **data augmentation**. Graded photos fill the gaps that are left.

The quick test had a second fault. We held back pictures at random, so some pictures of the brass lamp trained the encoder, and another one tested it. It had nearly seen the answer.

{{figure: families}}

So the quick test goes. From now on a whole family trains, or a whole family tests. The test then asks about designs the encoder has never met, and that's what every new product is. Only the fixed photos of step 3 count, and we read them apart: dim ones, tilted ones, cluttered ones.

With real photos in training, Tara's lamp moves up again.

{{figure: lamp-place@real}}

Place 4 is on the first screen at last. Mirrors and large furniture stay weak, and Go deeper takes those.

One more thing has been waiting since step 1. We still compare Tara's photo with every picture we have, one after another.

## Step 6: Search without looking at everything {#graph-search}

Comparing her photo with all {{images}} takes {{brute_s}} on one core, one of the many workers inside a processor. All our servers together get {{server_budget}}.

We could spread the work over many cores. That meets the deadline, and it misses nothing. But the busiest hour would keep {{brute_machines}} busy, only comparing, and the number grows with every product we add.

> Think first: How could you skip most of the pictures, and still find the lamp?

Searching only the kind of thing the detector named is less work. But when it takes a lamp for a vase, the lamp is never found.

Our pick is to link each picture ahead of time to its nearest neighbours, the pictures closest to it on the map. A few links also go far, so that crossing the map takes only a few steps. Then a search can walk.

{{figure: walk}}

Every search starts at the same picture. Here it's a desk lamp, and we compare Tara's photo with its neighbours. A table lamp with a white shade is closer, so the walk steps there, and looks at that lamp's neighbours. A few steps on, it meets the black lamp, and the brass one is linked to it.

One wrong turn mustn't trap the walk. So it keeps a list of the best pictures found so far, and explores from each of them. It stops when nothing left to explore is closer than the worst one on the list.

Pictures linked like this are called a **graph index**. An index is anything we build ahead of time so that a search needn't look at everything.

The numbers and the links take {{index_bytes}}, and they must sit in memory, because the walk jumps about. That's more than one machine gives it. So we cut the graph into {{shards}}, each a piece on a machine of its own, and walk them all at the same time.

Each shard has {{replicas}}, in case a machine dies. That makes {{index_machines}}, far fewer than comparing with everything would need.

Over all the shards, a search makes one comparison for every {{pictures_per_look}} we own. One core gets through its shard's comparisons in {{ann_ms}}, and the waits for memory add a few more.

The walk can miss. The brass lamp may be truly near, and no step reaches it. A longer list misses less, and takes longer.

No record of a search shows such a miss. So each week we run some photos against every picture, and see which ten are truly nearest. The walk must find {{walk_recall}} of those. If it finds fewer, we give it a longer list.

Now the answer is fast, and the brass lamp is still at place 4. Above it are its black twin, and two lamps by other makers.

## Step 7: Give the best few a second look {#second-look}

Three lamps stand above the right one. We told the encoder to leave the twins close, so it can't say which of them Tara saw.

> Think first: The right lamp is found, but it's under its black twin. Where would you fix that: in the encoder, or after it?

We could teach the encoder to push the two colours apart. Then the brass one may rise. But when it's sold out, the black one is far away on the map, and may not be found at all.

So let the encoder find, and let a second model sort. The walk hands over its closest {{neighbours}}. Several may be pictures of one product, so we merge them, and each product counts once. About {{candidates}} are left.

{{figure: short-list}}

For so few, we can afford more facts about each one:

- how close its best picture is, and how close all its pictures are on average
- how well the colours of the shade and the base match, allowing for lamplight, which tints everything yellow
- whether it's the kind of thing the detector saw
- how dark the photo was

The second model asks many short chains of yes-or-no questions about these facts. Is the photo dark? If not, does the base match? Each chain, known as a decision tree, adds a little to the product's score.

Sorting a short list again like this is **re-ranking**. The model learns its questions from graded photos, so an exact match should score above a close one. But if the encoder trained on a product, its pictures look closer than a new product's ever will. So the encoder gives up a few more families, apart from the test's, and the second look learns from those.

{{figure: three-lamps}}

The black lamp has the closest picture of all, but its base is the wrong colour. The other makers' lamps have the right colours, but only one picture of each is close. The brass lamp has the right colours, and all its pictures are close. It goes first.

Had the photo been darker still, colour would tell us little, and the model would trust it less.

{{figure: lamp-place}}

This second look takes {{rerank_ms}} in all. Scoring the whole catalogue that way would take {{rerank_all_min}}, so it can only ever sort what the walk found.

So we now measure two things apart. Did the walk bring back the exact product? And are the best grades at the top?

It's another model to train and watch. And it leans on grades, so it's weakest for the kinds of product we graded least.

The brass lamp is first. Tara taps it, and the page says it's sold out.

## Step 8: Keep stock beside the pictures {#stock}

The last brass lamp that ships to Pune sold at 7:41. Tara's photo arrived at 7:42, and we showed it first.

> Think first: The lamp sold a minute before her photo arrived. How does the search know?

| Option | Verdict |
|---|---|
| Build the graph each night from what's in stock | Breaks: the lamp sold at 7:41 stays first until tomorrow |
| Ask the stock service about the products we found | Not enough alone: it's right at that moment, but after a big sale most of them may be gone, and the screen is half empty |
| Keep a mark for each product and region beside the graph | Nearly enough: the walk collects only what ships there, but a mark can be a few seconds late |
| Marks during the walk, then one live check | Our pick |

A sale changes nothing in a picture. The encoder would give the same numbers again, at {{stock_ratio}} for each new picture. So stock must never touch them.

Instead, each machine that holds a shard keeps a small table beside it: one yes or no for every product and region.

{{figure: region-marks}}

For the whole catalogue that's only {{region_bytes}}. When a product sells out in a region, or comes back, the stock service sends a message, and the mark changes within seconds.

The walk may still step through a sold-out lamp's picture, but it never returns it. It keeps going until it has enough that can be bought.

Then, before we sort the {{candidates}}, we ask the stock service about all of them, in one request. That covers the last few seconds.

{{figure: last-one}}

At 7:42 the walk passes through the brass lamp, and returns the black one, which comes first. In Delhi, a shopper with the same photo still sees the brass lamp first.

The price is a wait for the stock service on every search. And a sale can still land just after our check, so the product page checks again, and we count what it finds sold out.

A lost message would leave a mark wrong. So each night the marks are copied afresh. Each change carries the time it happened, and the newer one wins.

Stock is now right to within a moment. The pictures are only as new as the last time we built the graph.

## Step 9: Add new products the day they arrive {#new-arrivals}

At nine this morning the same lamp goes on sale with a green base. At noon somebody photographs one in a shop window. The graph was built last night, so for our search the green lamp doesn't exist.

> Think first: A lamp went on sale this morning, and the graph was built last night. How does a photo find it at noon?

Waiting for tonight's build would hide every product on its first day, often the day it's advertised. So let new pictures trickle in by day, and tidy up by night.

{{figure: day-night}}

By day, a new product's pictures are cut out, and the encoder turns them into numbers. The numbers go into a store of their own, outside the graph. Then each picture is linked to its neighbours in the live graph. For the green lamp, those are the brass one and the black one.

By ten past nine, a photo can find it, with no training.

When a product leaves, its marks turn to no at once. Its pictures stay in the graph, only as stepping stones.

That's fine for a day. But about as many products leave as arrive. After a month with no tidying, the dead pictures would come to {{dead_month_pct}}. The walks would get longer, and miss more.

Each night, other machines build a fresh graph from the stored numbers. The encoder isn't needed. We run the fixed test photos against it, and count what its walks lose, as in step 6. If it passes, each copy of a shard swaps it in, one copy at a time, while the others answer.

The build starts at two in the morning. What about a lamp that arrives at three? It's in the old graph and missing from the fresh one. So every arrival is also written to a list, and before the swap we go through that list again from two o'clock on.

There are now two ways into the graph, and they must agree. By day, one writer per shard links new pictures in order, and the copies follow. So a new lamp may reach one copy a few seconds late.

If a build fails its test, we keep yesterday's graph. It still takes new pictures, but the dead ones pile up, and within a month the machines would run out of memory. So a second failed night in a row calls somebody.

The search is fast, fresh and in stock. Shoppers use it, and many save something. Does that mean it works?

## Step 10: Find the misses nobody reports {#unseen}

This is the problem from the start. On a darker evening, Omar photographs the same lamp. The second look leaves it at place 37 of about {{candidates}}, and the first screen shows {{shown}}. He saves another maker's lamp, and our records call it a good search.

{{figure: no-trace}}

> Think first: Omar saved a lamp, so the records call his search a success. How could we ever learn that we had the exact one?

The records can't say. They hold what we showed, and what he did with it. That's **selection bias**: our own choices decide what we ever hear about. More searches bring more of the same.

| Option | Verdict |
|---|---|
| Count what was saved as right, and what wasn't opened as wrong | Breaks: Omar never scrolled to the brass lamp, so it would be taught as wrong |
| Ask shoppers if they found it | Tells us little: few answer, and Omar doesn't know that we sell the lamp |
| Now and then, move a lower result onto the screen at random | Worth adding: it teaches us about results we hide, but can't bring up what the walk never found |
| Have people grade long lists for a sample of photos | Our pick |

So people grade past the screen. From the photos shoppers let us keep, we pick some, with more dim and tilted ones than usual. For each, a grader gets a long list of about {{pairs_per_photo}}.

{{figure: deep-list}}

Most of it is the top of what we found, on the screen or not. Some comes from a full comparison with every picture. The grader can also search by words, in case both of those missed it.

Now Omar's photo has an exact match on record, at place 37. So the walk did find it, and the second look left it low. In such a dark photo, the encoder had put the lamp far off, and the colours said little.

Graded photos like this do several jobs. Those of fenced-off families join the test, or teach the second look. The rest become new training pairs. That's why nearly all of the graders' week goes to these lists.

Even so, they reach only about {{graded_photos}}, a speck beside the searches we answer. But they only have to say which kinds of photo fail. A large gap, such as dark photos failing far more often, shows within weeks. A small one takes months, because each kind gets only a few photos a week.

Grades cost money, and they run weeks behind. And shoppers who agree may differ from the rest, so we balance the sample by kind of product and kind of phone.

We train an encoder with the new dark photos, and test it on families it never saw. If it does better, how do we bring it in?

## Step 11: Switch the encoder and its index together {#matching-index}

We load the better encoder. The next photo of a lamp brings back garden hoses.

{{figure: two-maps}}

> Think first: The new encoder is better on every test. Why does it fail the moment we load it?

It drew a new map of its own, and the graph still holds places from the old one. Closeness between the two means nothing.

| Option | Verdict |
|---|---|
| Load the encoder now, and redo the pictures bit by bit | Breaks: until that ends, one graph holds two maps |
| Train the new encoder to fit the old map | Possible: the old graph stays useful, but the old map's mistakes hold the new encoder back |
| Build a second graph, and switch the pair | Our pick: twice the memory for a few weeks, and a clean way back |

So treat an encoder and the graph made from it as one thing, with one name: an **index version**. The second look belongs to it too, because it reads closeness, and closeness means something else on the new map.

First, the new encoder turns every catalogue picture into numbers again. That's {{reembed_hours}} of work for one GPU, a chip that runs models fast, and we share it over several. We build a graph from the results, and load it beside the old one. Every search names its version, so a photo never meets the wrong graph.

{{figure: switch}}

Better on test photos isn't yet better for shoppers. So a random share of them gets the new pair for a week or more, and the rest stay on the old one. That's an A/B test. A shopper stays with one pair for the whole test.

We compare how many searches end in a save or a basket. Omar showed that a save can hide a miss, so people also grade long lists from both sides. And we read the test photos one kind at a time. If bright photos improve and dim ones get worse, we don't launch, even if the average went up.

If the new pair wins, everyone moves. If it doesn't, we're back at once, since the old pair is still loaded.

While both run, each graph has its own marks and its own nightly build. A stock message changes the mark in both. A new lamp is encoded twice, once for each.

All that costs memory and care, so we change the encoder only a few times a year. A fresh second look for the encoder we have needs no new graph, and can go out every week.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. First, a photo of the lamp on an ordinary evening, with the lamp in stock.

{{figure: flow-search}}

While shoppers search, the catalogue and the stock keep changing.

{{figure: flow-change}}

And a miss that left no trace helps to teach the next encoder.

{{figure: flow-learn}}

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on where the training pairs come from, and on what the records can't tell you. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: exact or similar, regions, what we may keep |
| 8 | Steps 1 to 3: closest pictures, the item, what a good match is |
| 9 | Steps 4 and 5: pairs, real photos, an honest test |
| 10 | Steps 6 and 7: skipping most pictures, then a second look |
| 6 | Steps 8 and 9: stock, new arrivals |
| 7 | Steps 10 and 11: misses nobody reports, a new encoder |

Say early that a search can fail without anybody telling you, even if you only fix it at the end.

Expect a push on how you choose look-alikes, whose miss it was, or a stock service that goes silent. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We gave one photo to every design, and watched the brass lamp climb.

1. A photo and no words: turn pictures into numbers, and look for the closest.
2. A screen of sofas: cut the item out first.
3. Two people who disagree: four grades, a fixed test, and families fenced off.
4. One lamp as good as another: pull pictures of one product together, push look-alikes away.
5. A perfect test and a bad result: train on photos from real homes, and keep families whole.
6. Too many pictures to compare: walk a graph of neighbours.
7. The right lamp under its twin: sort the few again, with more facts.
8. A match that just sold out: marks beside the graph, then one live check.
9. A lamp that arrived this morning: link it in by day, rebuild by night.
10. A miss that looks like a success: people grade past the screen.
11. A better encoder that finds hoses: switch it only together with its own graph.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews.

### When a part is slow or down {#part-down}

The stages of one search are allowed {{serve_ms}} together, which leaves {{spare_ms}} for waiting and slow moments.

{{figure: time-share}}

- **The stock service is silent.** We wait for its share of the time, and no longer. Then we trust the marks, which are seconds old, and the product page checks again.
- **The GPUs are full.** A photo waits its turn briefly, then gets "try again". We can't fall back to a smaller encoder, because it would need a graph of its own.
- **One machine of the graph dies.** Each shard has {{replicas}}, so another one answers.
- **A shard is slow.** Halfway through its time we ask another copy too, and take the first answer. If neither has answered after {{walk_ms}}, we go on without that shard. Tara's lamp may be missing then, so we count these searches, and somebody is called when they rise.
- **The photo is too dark, or shows nothing we sell.** We say so, and ask for another. A page of guesses would look like an answer.

### When the catalogue doubles {#index-size}

Twice the pictures need twice the memory, so the {{shards}} become more. The walk barely grows, since each shard stays the same size and they run side by side. A search does wait for the slowest one, though, and more shards mean more chances of a slow one.

To save memory, we could squeeze each list of numbers into a short code. That's **product quantization**. It takes far less room, and it blurs small differences, the very ones that tell look-alikes apart. So we walk on the codes, then compare the best few with their full numbers, read from disk.

### Choosing look-alikes to push away {#look-alikes}

The best products to push away are the ones the encoder itself gets nearly wrong. They're called **hard negatives**. After each round of training we ask it again for its nearest wrong products in the same category, because its mistakes have moved.

Training goes in batches, a few thousand pairs at a time. Each photo in a batch has one right picture, and the other pairs' pictures serve as wrong ones. A bigger batch holds more wrong ones, and so a few more hard ones, but it needs more memory. Filling a batch from one category makes them harder.

A batch takes only one product of a family, so the black lamp never serves as a wrong answer for the brass one.

Look-alikes can also be traps. Two sellers may list one lamp, and pushing those apart teaches a mistake. So when two products are nearly identical, a person decides whether they're the same.

Some differences never show: no photo can tell a small shirt from a large one. Show one result, and let the product page ask for the size.

### Glass, mirrors and sofas {#hard-items}

Darken a picture of a glass vase, and it's still the wrong picture. In a home, glass shows glare, and the room behind it. A mirror shows somebody else's furniture.

So only real photos help. Spend the graders' time on these kinds first, and ask sellers for a picture taken in a room.

Sofas are too big to fit, so a photo shows half of one, and few buyers review them. Cut several pieces from such a photo, search with each, and keep the best result.

### Learning the order from saves {#learn-from-saves}

Grades are few, and shoppers save things all day. Could the second look learn from saves?

Yes, with care. The top results get more taps, whatever they are, which is **position bias**. A model that learns from raw saves learns to agree with itself.

So now and then, swap two neighbouring results at random, and write down the chance of the swap. Those swaps show how much a place is worth, and every save can be weighed by it.

Save the facts about each product as they were at that moment. Looked up a week later, the price and the stock have changed. A new product has no record of saves, so mark that as missing, not as zero.

### Testing a new model fairly {#fair-test}

When a photo misses, whose miss was it? Check in this order.

- Draw the box by hand. If that fixes it, the detector was wrong.
- Look through the products the walk handed over. If the lamp is there but low, the second look lost it.
- Compare with every picture. If the lamp is near, the walk lost it.
- If it's still far off, it was the encoder.

Omar's lamp was handed over and ended at place 37, so we start with the second look.

To score a whole screen, use the grades. Add them up, and let the top places count most. Then divide by the total that the best possible order would get, so a perfect screen scores one. That score is called **NDCG**.

A new encoder brings up products nobody has graded.

{{figure: ungraded}}

Count those as wrong, and every change looks bad. So grade the new model's top results first, then compare.

Then read every score by kind: dim, tilted, by category, by phone. Watch the same kinds after launch. A new phone or dark winter evenings change the photos, and the encoder stays the same.

The fixed photos age too, as their products leave. Refresh them every few months with products we still sell, and keep some old ones to compare with.

### When almost nothing can ship {#few-left}

A flash sale empties a whole category. The walk steps through picture after picture that it can't return, so it needs a longer list to find enough.

{{figure: refill}}

If the live check leaves fewer than half the usual products, we walk once more, with a longer list. There's no time for a third walk. If places are still empty, we fill them with lamps that sell well and ship there, and say that's what they are.

And if the exact lamp is sold out, say so: "sold out in your region". Tara learns that we have it, and can ask to be told when it's back.

### Whose photo is it? {#kept-photos}

A photo of a lamp may also show a child, a letter, or the inside of somebody's home. So a photo is kept only with a clear yes. It stays apart from the search records, and faces are blurred before a grader sees it. A home is private even with no face in it, so few people may open these photos.

Review photos get the same care. Faces are blurred, and we use them only where the terms the buyer agreed to allow it.

When Omar, or a reviewer, asks us to delete a photo, everything made from it goes too: its numbers, its grades, its training pairs. That's why each of them keeps the photo's id.

An encoder that has already learned from it can't simply forget. The next one trains without it, and that's the honest promise to write in the app.
