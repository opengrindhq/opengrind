## The question {#question}

Design the system that gives each new post on a photo app its topics, before the post appears. It reads the photos, the caption, the hashtags and where the post came from, together. Feed and search use the topics, and the list of topics keeps growing.

{{figure: question}}

We'll follow one post. Inés lives in Madrid, and has just played her first padel tournament. Padel is a racket sport played in pairs, on a small court with glass walls.

On a Sunday at 19:40, the evening peak, she posts one photo: four players on a blue court with glass walls.

The caption says "Primer torneo. Perdimos, pero qué partido 🎾", which means "first tournament; we lost, but what a match". Her hashtags are #domingo and #amigas, Sunday and friends. The post is tagged at her club, and she follows padel clubs.

Three topics in the list matter here: Tennis, Racket sports and Friendship. There is no Padel topic yet. The topic team adds it on the Monday eight days later, and its page should hold Inés's post too.

One more thing about her post. That evening a random draw picks a few thousand posts for people to judge, about one in {{rated_one_in}}. It happens to pick hers. That luck is why we can follow her post all the way, from the upload, to a judged row, to the next model.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Who reads the topics, and how? | Feed reads a chance for each topic, to match posts to what people like. Search filters and topic pages need a yes or nothing. A wrong topic sends a post to the wrong people; a missing one hides it. |
| How many posts and topics? | About {{posts_per_day}}, {{peak_factor}} the average rate at the evening peak. The list holds {{topics}}, and a post fits about {{topics_per_post}}. |
| When must a post have its topics? | Before it appears anywhere, within {{upload_budget_ms}} of the upload. |
| What is in a post? | Photos, about {{images_per_post}} on average, a caption in any language, hashtags, and context: a place, a link, the author's account. {{no_text_pct}} of posts have no caption and no hashtags. |
| Who owns the topic list? | A topic team. It adds about {{new_topics_per_week}}, each with a name, a short description and a few example posts. A new topic's page should be full on its first day, last month's posts included. |
| What do we have to learn from? | Hashtag and keyword rules, and their history. People called raters can make {{checks_per_day}}. A check is one post and one topic, yes or no, answered by two raters. |
| Can we test on real users? | Yes, on a share of users, for as long as you need. |

So we build a service that gives every new post a score for every topic before it appears. It reads the parts of a post together. It takes a new topic the day it's added, old posts included. And it measures each topic's quality, the rare ones too, and notices when that slips.

What does doing well mean? Matching the hashtags isn't the goal. People finding posts they want, by topic, is. {{fig:goal}} splits that into what we measure live, what the model predicts, and what we check before a release.

{{figure: goal}}

We leave out video, safety and ads. How feed and search rank posts is theirs: we give them topics. Writing the topic list itself is the topic team's job.

## The numbers that matter {#numbers}

Five numbers shape this design.

**{{peak_qps}} at the evening peak.** Reading that many photos takes hundreds of graphics chips, as step 5 works out. So each post is read once, and nothing reads its photos again.

**{{upload_budget_ms}} to give a post its topics.** That's one pass over the post before it appears, with time to spare. When the readers fall behind, something cheaper must answer in time.

**{{avg_topic_pct}} of posts fit an average topic.** So a random draw finds only a few posts of any one topic.

**{{random_posts_day}} judged at random.** That's one post in {{rated_one_in}}. Every other post has no label at all, as {{fig:rated-share}} shows.

{{figure: rated-share}}

**{{new_topics_per_week}}.** Adding a topic can't mean training the whole model again, or reading last month's photos again.

{{all-numbers}}

## Step 1: Map hashtags to topics {#hashtags}

Inés posts at 19:40. Feed and search need her post's topics before it appears, within {{upload_budget_ms}}. Nobody has ever judged a post, so there is nothing to train a model on.

> Think first: A post arrives, and nothing has been judged yet. What can give it topics today?

Start with what exists. The topic team keeps a table that maps hashtags and keywords to topics, in every language it knows. The upload service, which takes each new post from the app, looks up each hashtag and caption word. Every topic it finds is a yes, saved with the post.

Run Inés's post through the table, as {{fig:tag-table}} shows.

{{figure: tag-table}}

The 🎾 emoji maps to Tennis, and #amigas to Friendship. #domingo maps to nothing, and no word in the caption names a sport the table knows. So her post is Tennis and Friendship, and not Racket sports.

The rules take a few milliseconds, need no training, and anyone can read why a post got a topic. They stay to the end of this design: as the fallback when the model can't answer in time, and as the bar every model must beat.

But the rules see words only. A post with no caption and no hashtags, {{no_text_pct}} of uploads, gets no topic at all. And authors choose hashtags to be found, not to describe. Every topic needs its word list in every language, kept by hand.

The rules say Tennis. Inés would say padel. Who decides what her post is about?

## Step 2: Ask people, one topic at a time {#raters}

Inés's hashtags say friends and Sunday. Her emoji says tennis. The photo shows a court with glass walls. Ask three people "what is this post about?", and you get three answers, none of them wrong.

> Think first: Who says what Inés's post is about, and what exactly do they answer?

So turn the vague question into many small ones. For each topic, the topic team writes a guide: what the topic covers, what it doesn't, and examples. The Tennis guide says padel is not tennis.

A rater then answers one question at a time: would someone who follows this topic want this post in it? Yes or no. Each topic is its own question, so one post can be a yes for several. That's **multi-label**: each topic its own yes-or-no question, so one post can be a yes for several.

Two raters answer each check, and a third breaks a split. {{fig:two-raters}} shows Inés's post.

{{figure: two-raters}}

Tennis is no and no. Racket sports is yes and yes. Friendship splits: one rater says yes, since her friends are in the photo, and one says no, since the post is about the match.

The third rater says no. So her post is a yes for Racket sports, and a no for the other two.

We count how often the two raters agree, topic by topic. Where they often split, the guide is unclear. The guide is fixed, and the topic stays out of search until it is.

Asking for the one best topic would throw the rest away. Trusting the author's hashtags fails too: hers say Sunday and friends.

The price is people. {{checks_per_day}} is tiny beside {{posts_per_day}}.

Raters see about one post in {{rated_one_in}}. Meanwhile the rules have labelled every post for years. Why not learn from those?

## Step 3: Learn only from what someone judged {#judged-only}

The rules have labelled billions of posts. In their history, Inés's post is Tennis and Friendship, and every other topic is silent. A model trained on that reads silence as a no, so Racket sports is a no. Posts with no hashtags aren't there at all.

> Think first: The rules have labelled every post for years. Why not train on that?

A model that learns from the rules' history learns to copy the rules, Tennis for 🎾 included. More of those rows only teach it the rules better, mistakes too. That's **selection bias**: learning only from the cases an old system chose to show us.

| Option | Verdict |
|---|---|
| Train on the rules' history | Breaks: it learns to copy the rules, and never meets a post without words |
| Train on what people click on each topic page | Breaks: only posts the rules put on a page get clicks there, and a click says liked, not about |
| Raters judge the posts the rules found for each topic | Breaks: a topic the rules miss never gets a yes |
| Raters judge a random draw, every unjudged topic counts as no | Breaks: a topic added after the post was judged is taught as a no on every old row |
| A random draw with its chance saved, and unjudged topics unknown | Our pick |

So we train only on what raters judged, and we know how each judged post was chosen. Each day the random stream draws {{random_posts_day}} from all uploads, those with no words too. It saves each post's chance of being drawn.

A rater reads the post, and picks every topic that fits from the list, which they can search. So each row holds a yes or a no for every topic that existed when it was judged. A rater who finds no topic that fits says so, with a word for what's missing.

{{figure: old-rows}}

A topic added later is unknown on that row, not a no. Training counts each known topic's answer, and leaves that one out. Inés's row says Racket sports yes, and no for every other topic of that Sunday. Eight days later Padel exists, and her row says nothing about it.

The rules' history trains nothing. It stays as the baseline that a model is compared with.

The random stream takes {{random_pct}} of rater time, and finds about {{avg_pos_day}} for an average topic. A rare topic gets a few a week. We have honest rows. What reads a photo, a caption and a club tag, and gives a score for each topic?

## Step 4: Read the photo and the words together {#together}

A model on the words alone has nothing to read in {{no_text_pct}} of posts, and Inés's words name no sport. A model on the photo alone scores her post Tennis 0.7: courts look alike. Only together do the glass walls, "torneo" and a padel club read as what the post is.

> Think first: Inés's photo alone says tennis, and her words name no sport. How does a model see padel?

Read each part with its own encoder, a network trained to turn one kind of input into a list of numbers, a vector. An image encoder reads each photo. A text encoder that knows many languages reads the caption and the hashtags. A small encoder reads the context: the place, a link's site, and the author's recent topics.

A join layer takes the three vectors, and makes one vector for the post. A last layer, one small piece for each topic, gives each topic a score between nothing and one, its own yes-or-no. So many can be high at once. That's **late fusion**: reading each part with its own encoder, then joining their vectors.

{{figure: three-readers}}

The join and the last layer are trained on the judged rows. The encoders start from ones trained on far more photos and text, and change little. Some posts lack a part, so in training a whole part is hidden at random. Then a post with no caption is a case the model has met.

| Option | Verdict |
|---|---|
| A model on the words only | Breaks: a quarter of posts have no words, and Inés's don't name the sport |
| A model on the photo only | Breaks: it scores her court as Tennis, and can't read the caption |
| Write a caption from the photo, then use a text model | Works at a cost: one more model on every post, and a written caption drops what it didn't mention, such as the glass |
| One large model that reads pixels and words at once | Works at a cost: better at linking a word to a spot in the photo, at several times the work for each post |
| An encoder for each part, joined late into one vector | Our pick |

Read together, Inés's post scores Racket sports 0.92, and Tennis and Friendship low. The photo says a court, the caption says a tournament, and her club tag says padel.

Joining late has a cost. It misses fine links, such as a word that names one thing in the photo. Hiding parts in training costs a little when every part is there. And the author's recent topics come from our own past answers, so a mistake can repeat; Go deeper covers it.

It reads Inés's post well. Can it read every post this way at 19:40 on a Sunday, before each one appears?

## Step 5: Label every post before it appears {#in-time}

At 19:40 on a Sunday, {{peak_qps}} arrive, and each must have its topics within {{upload_budget_ms}}.

Reading an average post takes {{gpu_ms_per_post}} of time on a graphics chip, a GPU.

> Think first: Thousands of posts a second, each needing its topics before it appears. Where does the time go?

Photos are {{image_gpu_pct}} of the work, so the image encoder sets the size of the fleet: the set of GPU machines that run the encoders. Scoring every topic is a few milliseconds of ordinary processor time. The topics are cheap, the photos are not.

The fleet is {{gpus_needed}}, kept half busy at peak. Then a burst, or a lost machine, still fits.

A GPU reads several posts at once in far less time than one by one. So the upload servers put posts in one shared queue, and each free GPU takes whatever is waiting, up to a few posts. A post waits at most {{queue_ms}}. That's **dynamic batching**: holding each request a few milliseconds so a GPU reads several at once.

At peak each GPU takes about {{posts_per_gpu}}, so about {{posts_in_wait}} reach it during the longest wait. Batches are small, one post or two, and the time per post above is the time at that size. Batching pays in a burst. Posts pile up, batches grow, each post costs less, and the queue drains faster than it would one by one.

The upload service fetches the photos, waits for a GPU, encodes, scores every topic and saves the answer. Then it lets the post appear. {{fig:time-split}} lays the path against the limit.

{{figure: time-split}}

That's {{path_ms}} at worst. The {{latency_headroom}} left covers retries and slow cases. Inés's post has one photo, so it needs less than the average post, and its topics are saved well inside the limit.

Giving posts their topics in a nightly job doesn't work. A post gets most of its views in its first hours, and it would spend them with no topics.

When the readers fall behind, the rules answer in time. The saved answer says so, and the post goes to a catch-up queue, which reads it again within minutes. Go deeper follows one such post.

The cost is the fleet, most of it idle at night. A post answered by the rules has worse topics for a few minutes.

Every post is read once. Eight days later the topic team adds Padel. Inés's post has been read, and nothing reads it again.

## Step 6: Add a topic without reading old posts again {#new-topic}

On Monday the topic team adds Padel. Search wants its page full today, with last month's posts too, Inés's among them. But the model has no Padel score, and no judged row says anything about padel.

> Think first: Padel is added today. How do the padel posts of last month get it, Inés's included?

Keep each post's vector, and give each topic its own small layer. The post's joined vector is its **embedding**: a list of numbers for a post, close together for similar posts. We save it at upload, with each part's own vector beside it and the encoders' version.

The encoders and the join stay fixed. Each topic's score is one small layer on the embedding, trained alone. So adding a topic means training one layer.

| Option | Verdict |
|---|---|
| Score new posts only | Breaks: Padel's page starts empty, and Inés's post never gets it |
| Train the whole model again, and read last month again | Works at a cost: every photo read again, about {{reencode_days}} of the fleet's spare time per pass; new topics wait for a weekly pass, and every other topic's scores move |
| Match each post to the words of Padel's description | Works at a cost: it needs no checks, so it helps find first examples, but scores worse than a trained layer |
| A small layer per topic, on saved vectors | Our pick |

Here's Padel's Monday. Find the saved posts whose embeddings lie nearest the team's examples, using an index of the month's embeddings kept for that search. Raters check them until {{seed_positives}} say yes. That takes about {{seed_checks}}, done by the afternoon.

Train Padel's layer on those, and on random-stream rows judged since it was added. Then score the last {{backfill_days}} of saved embeddings.

{{backfill_machines}} reading the store side by side do that in {{backfill_minutes}}. Topics added the same day share one pass.

{{figure: old-month}}

Inés's post scores 0.98. We don't yet know what Padel's scores mean, so until it has two weeks of checks, feed leaves Padel out. Search shows posts above a cautious raw 0.85. Hers is above it, so it enters the Padel filter that Monday, and Padel's page fills.

The month of vectors, four for each post, takes {{vector_store}}. Each part's vector is kept so that a change to one encoder reads only that part again; step 11 needs it. And a new topic's first examples all sit near the team's examples.

Padel's layer was trained on posts found near a few examples. How often is it right on the rest of the traffic?

## Step 7: Check each topic on posts drawn by its score {#audit}

Padel fits a tenth as many posts as an average topic. The random stream finds about {{tail_pos_week}}, and about as few above Padel's line.

To know Padel's precision to a few points, raters must make about {{top_pool}} on posts above its line. The random stream would take {{tail_random_weeks}} to find that many.

> Think first: Padel is rare. How do we find out how often its yes is right, in weeks and not months?

Judging it on the posts that found its first examples won't do. They sit near the team's examples, so they say nothing about the rest of the traffic.

So for each topic, draw its own checks by its own score. Each topic gets {{audit_per_topic_week}}. Half come from its top band, the posts it would show in search. The rest come from lower bands, at smaller chances, and each chance is saved.

{{figure: score-bands}}

A check drawn at a small chance stands for many posts that weren't drawn. A top-band check drawn at one in two stands for two posts: itself, and one like it. A low-band check drawn at one in a thousand stands for a thousand. If that one is padel, about a thousand padel posts sit down there, unshown.

So each check counts as one over its chance. Weighted that way, the checks give two numbers at any line. **Precision and recall**: of the posts shown for a topic, the share that fit it; of the posts that fit it, the share shown. The same weights let these rows train the layers too.

Are there enough? A topic is judged on its last {{audit_weeks}} of checks, all of them from its own draws.

From the top band, that's {{top_pool}}, so precision there is known to within {{moe_pooled}}, at worst.

Recall is rougher for a rare topic. It needs the padel posts we did not show, and those sit in the low bands. Few checks are drawn there, and each found one stands for thousands, so the count swings. The random stream's few padel posts add to it. Comparing two models on the same checks is tighter, since only posts where they differ count.

We report the average over topics, and the worst tenth. An average alone would hide a rare topic that fails. New layers go live only if, on the same checks, the average and the worst tenth don't fall. Among thousands of topics, a few drop by more than their noise by chance alone. So a release may have about as many such drops as chance would make, and a person reads each one.

The checks take {{audit_pct}} of rater time, the same for every topic whatever its size. A rare topic's recall stays rough.

Padel's precision is known now. But feed doesn't read a yes. It reads Padel's score as a chance. Is it one?

## Step 8: Make each topic's score a real chance {#true-chance}

In its first two weeks, Padel's filter showed posts above a raw 0.85, and its checks drew {{top_two_weeks}} from there.

Of those, 60 scored between 0.85 and 0.95, and raters found 36 were padel. If the scores were chances, about nine in ten would be.

So four in ten posts in the filter at those scores aren't padel. And feed, which reads a score as a chance, can't use Padel at all.

{{figure: score-vs-found@raw}}

> Think first: Padel says 0.9 for a post. Should feed believe it?

No. Padel's checks show its layer is too sure here. One likely reason: it was trained on its first examples, which were padel far more often than real traffic is. Each topic's layer is off by its own amount, some too sure and some not sure enough, so one curve for all topics won't do.

Fit a curve for each topic that turns its score into a real chance. That's **calibration**: making a score match how often the thing really is true. The curve never changes which post scores higher, only what the score means.

It's fitted on all of the topic's weighted checks, every band. Never on its first examples, which have no chance to weight by. It's then checked on the next weeks' checks. A topic with few checks borrows its shape from similar topics.

{{figure: score-vs-found}}

With the curve, the posts in that band come out at about six in ten, as the checks found. Higher up, 34 of the other 40 were padel, so the curve climbs there.

Inés's post, at 0.98, comes out at 0.86.

The cost is a curve per topic to fit, check and keep. A topic with few checks gets a rough one.

Feed reads Inés's 0.86. Search can't: its Padel filter shows a post or doesn't. Where is the line?

## Step 9: Set the search cut by what a mistake costs {#search-cut}

A line at a half treats a tennis post in the Padel filter as no worse than a padel post left out. The search team says a wrong post is about {{wrong_to_missed}} than a missed one.

> Think first: Where should the Padel filter start, and who decides?

Price both mistakes, and show a post when showing it costs less. Showing risks a wrong post: the chance it isn't padel, times three. Hiding risks a missed post: the chance it is, times one.

{{figure: cost-line@costs}}

The two cost the same at a chance of {{cut_chance}}, and showing wins above it. That line is a **threshold**: the line above which a score counts as a yes.

| Option | Verdict |
|---|---|
| Show at a raw score above a half, for every topic | Breaks: raw scores mean something different for each topic, and a half treats both mistakes as equal |
| The line that makes the most posts right | Breaks: for a rare topic it shows almost nothing, and treats both mistakes as equal |
| A line set by hand for each topic | Works at a cost: thousands of lines, each somebody's guess, and nobody can say why it sits there |
| One price, one chance line, the curve per topic | Our pick |

Because every topic's score is now a chance, one line serves every topic. In raw scores it would be a different line for each. A topic the team says costs more when wrong, such as one about health, gets its own price, and a higher line.

{{figure: cost-line}}

Inés's post, at 0.86, is above {{cut_chance}}, so it stays in the Padel filter. The posts that come out near six in ten leave the filter. Feed still shows them, weighted by their chance.

If the curve is right, posts above the line are padel at least that often. The top band's checks test that to within {{moe_pooled}} over {{audit_weeks}}. That can show a topic sitting well above the line or well below it, not one a point or two off.

Padel's first two weeks, at a raw 0.85, showed posts that were wrong more often than this line allows. That's the price of showing a topic before its checks come in. Search also leaves out some true padel posts. The price of a wrong post is the search team's estimate, so they own it and check it.

Each topic is judged, its chances are real, and search has its line. Then the posts start to change.

## Step 10: Notice a language the model reads badly {#language}

Over five weeks, posts mixing Tagalog and English grow from 2% to {{mixed_pct}} of uploads. Their words change too, with new slang and new hashtags. The text encoder read little of that mix, and its posts start missing topics.

The weekly checks won't show it. Half of each topic's checks come from its top band. A post missed for every topic scores low on every topic, so it lands in every topic's low bands, where checks are drawn at tiny chances. The few extra misses drawn there hide in the noise, and no topic's numbers move.

> Think first: Posts in one growing mix of languages lose topics. What could tell us within days?

Watch what needs no rater, slice by slice. When live posts move away from the ones the model learned from, that's **drift**, and some of it shows at once.

A monitor reads every saved answer, split into slices: each language, and each kind of post. It compares each slice with the weeks the live model was trained on, weekday for weekday. That baseline stays fixed until the next release, so a slow creep can't become the new normal.

It watches each slice's share of uploads, and the share of its posts with no topic above any line. It also watches how many topics a post gets, the spread of top scores, and how often the rules answered.

{{figure: no-topic-share}}

The mix has {{mixed_posts_day}}, so chance moves a day's share by at most {{mixed_share_noise}}. Each alarm's line sits a few times above that slice's usual swing from day to day. The mix's growing share of uploads crosses its line within days, and its no-topic share soon after, well before week five.

By week five, the mix's share with no topic is 19%, against 8% for other posts.

An alarm says that something moved, not that it's wrong. A holiday moves topics too, so a person looks.

The random stream already judges about {{mixed_judged_day}} of these posts. Sliced by language, a few days of them show whether the misses are real, or posts about nothing in our list. They're real: its posts miss topics they fit.

Slicing the judged rows by language works once you know to look at this slice. Across hundreds of languages and kinds of post, the monitor says where to look.

Then the mix gets a quota in the random stream, its chance saved. Its rows serve the text encoder, which every topic shares. Per topic they stay few, about {{mixed_pos_topic_day}}, so retraining the layers every night helps only a little. A layer only reweighs what the text encoder reads, and it reads the mix poorly.

The quota takes rater time from elsewhere. Raters' notes of "no topic fits" are counted the same way, and a word that keeps coming up goes to the topic team.

A new text encoder, trained on more of the mix's text, reads it far better. It also changes every saved vector.

## Step 11: Change an encoder without mixing vectors {#new-encoder}

The new text encoder wins on the judged mixed posts. Only the words are read again, and joined anew with the saved photo and context vectors. The month takes {{text_reencode_hours}} of spare GPU time.

Halfway through, a Racket sports layer trained on new vectors scores an old one. Cooking posts land in Racket sports, as {{fig:two-versions}} shows.

{{figure: two-versions@mixed}}

> Think first: The new encoder is better. Why not switch the vectors over as they are made again?

Every layer was trained on vectors from one encoder. On another encoder's vectors, its scores mean nothing. Keeping the old layers on new vectors fails the same way.

So treat a new encoder as a new release of everything that reads its vectors. Every saved vector carries its version, and so does every layer, curve and line made for it. A layer refuses a vector of another version.

1. The new version reads the month's words again, on spare time.
2. All {{topics}} layers are retrained, and their curves refitted. Judged posts, a few thousand a day, are kept past the month, so the new encoder reads their words too.
3. It passes the same gate as new layers, on the checks of step 7.
4. It runs beside the live version on every post, and its answers are only saved.
5. Users are split by a fixed rule on their user id, and each sees one version's topics for two weeks. Each version keeps its own topic pages and filters, so each user's search reads their own arm's.
6. If it wins, everything switches at once.

{{figure: two-versions}}

Item 4 is a **shadow run**: a new version scoring live posts beside the old, its answers only saved. Topic shares are compared, topic by topic and language by language, before anyone sees one.

A routine retrain of the layers, on the same vectors, needs the gate and a shadow run only. A new encoder needs the experiment too. Shipping it to everyone at once may work, but a mistake would reach everyone, and the checks can't show what live posts or people do.

During the experiment every post's words are read and joined twice, about {{shadow_extra_pct}} more GPU work; the photos are read once. A new image encoder would cost far more: every photo read again, {{reencode_days}}. The price is weeks between a better encoder and its users.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. First, Inés's post at upload.

{{figure: flow-upload}}

Then Padel arrives, eight days later.

{{figure: flow-new-topic}}

And every week, the judged rows train new layers.

{{figure: flow-learn}}

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on the labels and the topic list, not on the encoders. Say early that hashtags aren't the truth, that a topic added later is unknown on old rows, and that a rare topic needs its own checks. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: who reads the topics, how fast, and what raters can do |
| 10 | Steps 1 to 3: rules, raters' questions, and which rows to train on |
| 11 | Steps 4 to 6: reading the parts together, in time, and a new topic |
| 10 | Steps 7 to 9: checks by score, real chances, and the search line |
| 8 | Steps 10 and 11: a language that slips, and a new encoder |

Expect a push on posts with many photos, on creators who stuff hashtags, or on a new topic that steals from an old one. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with a hashtag table, and let one padel post break each design in turn.

1. Nothing judged yet: map hashtags to topics.
2. Three people, three answers: one yes-or-no question per topic, with a guide.
3. The rules' history copies the rules: train only on judged rows, and a topic added later is unknown.
4. Neither the photo nor the words alone: an encoder per part, joined late.
5. Thousands of posts a second: read each once, in batches, and let the rules answer when behind.
6. A new topic: save each post's vectors, and train one small layer.
7. A rare topic: draw its own checks by its score, with the chances saved.
8. A layer that's too sure: a curve per topic, fitted on its checks.
9. Search needs a yes: price both mistakes, and one chance line serves every topic.
10. A language that slips: watch what needs no rater, then judge that slice.
11. A better encoder: switch everything that reads its vectors together.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### When the readers fall behind {#behind}

A GPU pool goes down, or a burst comes past the peak. Batches can't start in time, and posts pile up.

{{figure: fallback}}

A post's wait for a GPU has a limit: the {{latency_headroom}} the path leaves free. Past it, the upload service takes the rules' topics, saves them marked as from the rules, and lets the post appear. The user sees their post on time. A post with no words gets no topic for those minutes.

The post goes to the catch-up queue, and is read again within minutes, when the fleet has room. If the queue holds more than an hour of posts, the newest go first, and the rest wait for the quiet night hours. Its saved answer is then replaced. The queue survives a restart, so no post is left with the rules' answer for good. The fleet grows back by adding machines, and the monitor counts how often the rules answered.

### Reposts and posts with many photos {#many-photos}

A photo seen before is found by its fingerprint, a short code made from its pixels. It reuses its saved vector, so a repost costs almost nothing.

A post with {{many_photos}} costs {{many_photo_cost}} an average post.

Its photos alone take {{many_photo_ms}} of GPU time, past the {{encode_ms}} a batch is allowed, so it would also miss the deadline. So only the first few photos are read, and a topic seen only in a later one is missed. Posts with many photos are a slice of the checks, so we see what that costs.

### When a new topic splits an old one {#split-topic}

Padel is added, and Tennis still says yes to padel posts. The Tennis guide already said padel is not tennis, but Tennis's layer learned from few padel posts.

{{figure: split}}

So when a topic is added, the posts it says yes to get checks for the topics nearest it, here Tennis. Tennis's layer is retrained on them. Until then, both topics may show the same post.

### Raters who disagree, and raters who drift {#rater-quality}

Each topic's agreement is counted week by week. A topic below a floor stays out of search, and its guide is rewritten.

Posts with a known answer are mixed into each rater's work, so a rater who drifts from the guide shows up. Their recent answers are judged again.

When a guide changes, old rows judged by the old guide keep its version. If the change is large, those rows are judged again, or left out.

### When our own answers feed back {#own-answers}

The author's recent topics come from our own past answers. A mistake on one post can then push the next post the same way. So only judged posts, or answers well above the line, count as recent topics.

Topic pages shape what people click, so clicks never train. The random stream is drawn from all uploads, whatever our answers said, so it stays apart from them.

### Creators who stuff popular hashtags {#hashtag-stuffing}

Some creators tag unrelated posts with a busy topic's hashtags, to be found. If hashtags alone could carry a topic, the model would learn the stuffing.

In training, hashtags are hidden at random, as whole parts are, so a topic can't rest on them alone. A topic's checks on new posts show stuffing that gets through, about a week behind.

### Where the raters' time goes {#rater-budget}

Raters make {{checks_per_day}}. The random stream takes {{random_pct}}, and each topic's own checks {{audit_pct}}.

Finding the first examples for new topics takes {{seed_week_pct}}.

The other {{rest_pct}} covers the third rater on splits, posts with known answers, quotas such as the language one, and checks for releases. When topics grow, each topic's checks grow with them, so that part goes first. Fewer checks per topic is the lever, at the price of rougher numbers for each.
