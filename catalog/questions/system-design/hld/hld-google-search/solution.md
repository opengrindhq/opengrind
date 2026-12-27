## The question {#question}

Ines is about to clean her bathroom. She types "bleach and vinegar" into a search engine, and a list of pages comes back in under a second. Design that engine, for the whole web and everyone on it.

{{figure: question}}

Here's a problem to keep in mind. Two of the pages use the same words and give opposite advice. City Hospital says never to mix the two. Sparkle Tips, a popular blog, says to mix them.

Mixed, they give off chlorine, a poison gas. Which page goes first, and what do we say in large type above them both? Steps 8 and 11 answer that.

## What we're building {#scope}

Ask before you design. These answers shape the rest.

| You ask | They say |
|---|---|
| Whole web, or a part of it? | The whole web, in every language. Plan for {{pages}} worth keeping. |
| How many searches, and how fast? | {{searches_day}} a day. Results on screen within {{page_promise_ms}}, for 99 searches in 100. |
| How soon must a new page be found? | News within {{fresh_promise_min}}. The rest of the web can take days. |
| Do two people get the same results? | Yes, if they share a language and a country, give or take a few minutes. |
| Do we only list links, or also answer? | Some searches get a short answer in a box above the links. We are responsible for what it says. |
| Is a page removed for being wrong? | No. A wrong page may rank low. One that attacks its readers, or that the law says must go, is removed. |

So we must find the pages that match, and put the most useful and trustworthy first. People who cheat must not be able to buy the top place. And searches go on when a machine, or a whole region, is lost.

Two things must never happen. On health, money or safety, the box must not quote a source nobody has vetted. And a page we've decided is harmful must be gone, everywhere, within {{block_limit_min}}.

The first is only as good as our guess at which searches are about those topics. Step 11 says what we do about wrong guesses.

We're not building adverts, image search, results that differ for each person, or suggestions while you type. The crawler, the program that downloads pages, has its own question. We use what it brings.

## The numbers that matter {#numbers}

These are assumptions to agree with the interviewer. Three of them shape the design.

- **{{peak_searches}}** at the peak. That's {{searches_day}} a day, doubled for the busy hours. It decides how much work each search may cost.
- **{{index_bytes}}** of index, the lists we'll look words up in, at {{index_per_page}} a page. That's far more than one machine holds, so we have to split it.
- **{{page_promise_ms}}** to a page on screen. It decides how few pages we can read closely, and that no search waits for a slow machine.

{{all-numbers}}

## Step 1: Find the pages that hold the words {#word-lists}

Ines types two words that matter, "bleach" and "vinegar". Reading every page on the web to look for them would take days.

> Think first: How could a search find the pages holding both words without reading every page?

Do the reading ahead of time. The crawler saves pages to a page store. An index builder cuts each page into words, and keeps a list for every word: the numbers of the pages it's on.

This is an **inverted index**. The index at the back of a book works the same way.

{{figure: word-lists}}

{{fig:word-lists}} shows four pages by their title lines. A search server reads the list for bleach and the list for vinegar side by side, and keeps the pages on both. Both lists are in order, so one walk down them is enough. Kitchen Notes has no bleach, so it drops out.

Now put the three in order. The more often a page uses the words, the more likely it's about them. So the list also keeps how often each page says the word, and that count is the score.

Across its whole page, City Hospital uses the words three times, and Sparkle Tips four. Cheap Bleach Deals, a shop that only wants visitors, repeats them sixty times.

{{figure: results@word-lists}}

One machine does all of this for now. The lists take space beside the pages, and a changed page means changing the list of every word on it.

There's a bigger problem. The page that shouted loudest came first, and it has nothing to say.

## Step 2: Let other sites vouch for a page {#links}

Cheap Bleach Deals leads because it says "bleach vinegar" sixty times. We can make repeats count for less and less, and we should. But its owner writes the page, and will write whatever words we reward.

> Think first: A page can say anything about itself. What could we use that its owner doesn't control?

Ask what other sites say. A link from one site to another is a small vote, and it's harder to fake than words on your own page.

| Option | Verdict |
|---|---|
| Count the links to each page | Breaks: a link from a page nobody reads counts as much as one from a newspaper |
| Rank by how often people click a page | Breaks: a page low in the list is hardly seen, so it never gets clicks, and clicks can be faked |
| Weigh each link by the score of the page it comes from | Our pick |

So a page has a score, in points, and shares it out over the pages it links to. The standard name for this is **PageRank**.

{{figure: vouching}}

In {{fig:vouching}}, the Daily Echo, a newspaper, has 6 points and links to two pages. Each gets 3.

The home blog passes its 3 on to three pages, so Sparkle Tips gets 1 more, and has 4. Town School gives City Hospital 2. Nobody links to the shop, so it gets nothing.

The Echo's own points came in the same way, from pages that link to it. But those pages got theirs from links too, so the points have to start somewhere. For now, every page starts with a tiny score of its own.

A link job, a long program that runs ahead of time, passes scores along all the links on the web. It goes round and round until they settle, and saves each page's score in the index.

A search now orders pages by words and link score together.

{{figure: results@links}}

The cost is a long job over every link there is. And a new page has no links yet, so it starts with almost nothing.

Cheap Bleach Deals is last. Its owner notices.

## Step 3: Stop a ring of fake sites {#fake-sites}

The owner of Cheap Bleach Deals sets up a thousand sites that all link to the shop. A day later, it's first again.

> Think first: A thousand new sites all link to one shop, and it's first again. Where did their score come from?

It came from us. Every page starts with a tiny score of its own, just for existing. Say it's a hundredth of a point. A thousand sites that pass it all to one page give that page 10, against 4 for Sparkle Tips.

A ring of sites built for this is a **link farm**.

{{figure: fake-ring@every-site}}

We could ban each fake site we find, and we do. But a new one costs its owner almost nothing.

So take the starting score away. Only sites that people have reviewed start with any, such as the Daily Echo and Town School. Every other site has only what reaches it through links.

{{figure: fake-ring@reviewed-only}}

Nobody at the Echo or the school links to the farm, so nothing flows into it. A thousand times nothing is nothing, and so is ten thousand times nothing.

Sparkle Tips keeps its 4 points, and City Hospital its 2. The job runs as before. Only the place where the score starts has changed. From here on we call the result trust.

The cost is people's time. They must review a few thousand starting sites, in every language, and keep the list current. An honest new site that nobody links to yet has no trust. So low trust moves a page down, and never removes it.

A farm can still buy a link from a reviewed site. Go deeper covers that trick and others.

Trust says that respected sites link here. It doesn't say the page is right: Sparkle Tips is popular, and wrong. Before we fix that, the web has to fit.

## Step 4: Split the index over many machines {#split-pages}

So far one machine holds every list. But the web's index is {{index_bytes}}, and one machine keeps {{machine_memory}} of it in memory.

> Think first: The index is {{index_bytes}} and a machine holds {{machine_memory}}. How would you cut it up?

We could split it by word, or by page.

{{figure: split-ways}}

| Option | Verdict |
|---|---|
| By word: one machine holds all of bleach, another all of vinegar | Works at a cost: a whole list crosses the network for each search, and a word everyone types lands on one machine |
| By page: each machine indexes its own pages | Our pick |

So each machine takes {{shard_pages}}, and keeps a small, complete index of just those. Each part is a **shard**, and we have {{shards}}. A hash, a sum that turns a page's address into a number, picks the shard. That spreads the pages evenly.

A search service, which is many search servers now, sends Ines's search to every shard at once. Each shard finds its own best pages, and sends back a short list with scores. The search server merges the lists and keeps the best.

A page is whole on one shard, with its counts and its trust. So a shard can score it without asking anyone.

The cost is that every search asks every shard, and some are always slow. So each has a deadline. A long one makes everyone wait, and a short one loses good pages. We set it so that only {{late_pct}} of answers miss it, and the search goes on without those.

That's about one shard in {{shards}}, so a usual search misses a thousandth of the web. It matters only when the best page was there.

Now each machine has two problems. It can't take the world's searches alone. And if it stops, its pages are gone from every result.

## Step 5: Keep many copies of each shard {#copies}

Every search asks every shard, so each shard gets all {{peak_searches}}. One machine answers {{machine_rate}}, and that leaves it room for a busy minute.

> Think first: Each shard now gets {{peak_searches}}, and one machine takes {{machine_rate}}. What do you do, and what happens when a machine dies?

Run each shard on many machines, all with the same pages. Each one is a **replica**. The search server asks one replica of each shard, and picks a less busy one. At our peak that takes {{shard_copies}} of each.

{{figure: machine-lost}}

The same copies cover a loss. Say a machine dies while it's working on Ines's search. That shard misses the deadline, so this one search goes out without its pages.

The search servers notice that the machine has stopped answering, and leave it out within seconds. The shard's other replicas take its share, a little more work for each. A new machine loads the shard from the last build and joins them. Nothing is lost, because the index can always be made again from the page store.

Cutting the index into more, smaller shards wouldn't do this job. Each machine would do less for a search, but a lost one would still take its pages with it.

The cost is {{ask_all_machines}}: {{shards}}, with {{shard_copies}} each. And much of their work is the same few searches, over and over.

## Step 6: Answer popular searches once {#ready-results}

In one minute, thousands of people type "weather". Each time, every shard does the same work and gives the same answer.

> Think first: Thousands of people type the same word in the same minute. What should we do the second time?

Put a **cache** in front: a store, in memory, that keeps finished results ready. The search server looks there first, under the search's words, language and country. If the results are there, they go straight out, and no shard is asked. If not, it does the work, and saves the results for {{cache_min}}.

When saved results run out, many search servers can miss them at once. So the first one puts a marker in the cache, in a single step that only one server can win. It does the work, and the others wait for its results. If nothing comes in half a second, that server has failed, and they do the work themselves.

We plan for the cache to answer {{cache_share}} of searches. A bigger one helps only a little, because many searches are typed once and never again.

{{figure: work-saved@ready}}

The cost is that results can be {{cache_min}} old. We could keep them for longer, but then a search for the news would show yesterday's. When we promise fresh news in step 9, we'll count those minutes.

The searches that are left still ask every shard, and still take {{cached_machines}}.

## Step 7: Search the best pages first {#best-pages}

The searches that are left look through all {{pages}}, on {{cached_machines}}. Yet most of them end on a few well-known pages.

> Think first: Must every search look at all {{pages}}?

No. Sort the web into two **index tiers**, a small one asked first and a large one. The top tier holds the {{best_pages}} with the most trust, and those that past searches ended on most often. That's {{best_shards}}, all in memory.

The second tier holds the rest of the web on flash disks, which are cheaper. We assume they answer half as many searches as memory does.

Every search that the cache can't answer asks the top tier. It goes on to the second tier only when the top one finds too few good matches. We plan for that in {{rest_share}} of them.

Throwing the rest of the web away would be simpler. But then a search for a rare part number, or a small village, finds nothing. With two tiers, those searches still get the whole web.

{{figure: work-saved@tiers}}

The work falls to {{tiered_machines}}, as {{fig:work-saved}} shows once more.

There are two costs. A search that needs the second tier waits for a second round. And a better page can sit unseen down there while the top tier looks good enough. So for a small sample of searches we always ask both tiers, and count how often that happens.

The web fits now, and we can afford to search it. But Sparkle Tips is still above City Hospital. Words and trust are all we've looked at.

## Step 8: Read only the best few closely {#read-closely}

City Hospital says "never mix". Sparkle Tips says "mix". Both hold the words Ines typed, and Sparkle Tips has more trust. Counting can't tell them apart.

> Think first: Two pages hold the same words and say opposite things. What has to look at them, and can it look at every match?

Something has to read them: a model that takes the search and the page together, and judges how well the page serves the person. That's slow. To read all {{broad_matches}} for Ines, one after another, would take {{read_all_min}}.

So rank in stages. This is **multi-stage ranking**. Each shard gives every match a cheap score, from words and trust, as before. The search server merges those, and takes the best {{read_pages}}.

It fetches their text from the shards, which keep it on flash beside the lists. Then a ranker, a service that runs the model, reads each one closely.

{{figure: stages}}

Why {{read_pages}}? Reading them takes {{read_top_ms}}. Ten times as many would take {{read_more_ms}}, which is all the time our servers have once the network has taken its part. Or it would take ten times the chips.

And we show only ten results. So the cheap score only has to get a good page into the best {{read_pages}}, not into the right place.

The model can't know which page is true. It reads what a page claims, and whether that's right depends on who says it.

So it also gets each page's trust, and how its site is regarded on the topic. It learned how to weigh these from searches whose results were marked by judges, people we train for it. Step 13 comes back to them. On a question of safety, they put a hospital above a tips blog.

{{figure: results@read-closely}}

That's the first half of the answer to our problem. City Hospital goes first.

The cost is {{reading_chips}} at the peak. These are accelerators, chips built to run models. We keep each only {{chip_busy}} busy, so that searches don't queue and a dead chip isn't missed. And if the cheap score leaves a page out of the best {{read_pages}}, nobody reads it, however good it is.

The order is right for pages we've had for weeks. Something happened at 10:00 this morning.

## Step 9: Show news within minutes {#new-pages}

At 10:00 the Daily Echo reports that BrightWave has recalled its bleach. Tom searches for it at 10:15. But our index is rebuilt a shard at a time, and each shard's turn comes every {{build_days}}.

> Think first: A piece of the index is rebuilt every {{build_days}}. How does Tom find a page that's fifteen minutes old?

| Option | Verdict |
|---|---|
| Rebuild the big index every few minutes | Works at a cost: the whole web is read again, for the few pages that changed |
| Change the big index's lists in place | Works at a cost: a page is on hundreds of lists, packed tight, that searches are reading |
| A small index beside the big one | Our pick |

So keep a **fresh index**: a small one that changes all day. A search asks both, and the ranker sees all the pages together.

The crawler looks at busy sites, such as the Echo's front page, every {{find_min}}. The index builder scans each page for known harm, such as a hidden download, and cuts it into words. Then the page goes straight to the fresh index.

{{figure: recall-timeline}}

{{fig:recall-timeline}} adds up the wait. The crawler takes up to {{find_min}} to find the page. Scanning it, cutting it and loading it take {{read_min}} at most.

The cache may show older results for {{cache_min}} more. That's {{fresh_sum_min}}, inside the {{fresh_promise_min}} we promised, with room for one retry.

The page is too new for links, so it borrows the Echo's trust.

When an old page changes, its new copy goes to the fresh index. The shard with the old copy marks that one dead, so it's left out of every result. Once the shard is rebuilt with that version of the page, or a newer one, the fresh index drops it. So the fresh index stays small.

It has replicas, like any shard. The page store also keeps a list of every change, in order. A machine that restarts goes through the changes since its last build again. That fills a fresh index, and puts the dead marks back on a shard.

The cost is a second index to ask, and a rule about who may use it. A page minutes old has shown us little about itself. If any page could go in, a spammer's would be live in minutes too. So only sites with trust of their own get this fast lane, and news from an unknown site waits for the next build.

All of this still stands in one place.

## Step 10: Keep searching when a region is lost {#many-regions}

At 10:20 a power fault takes out the site where all our machines stand. Nobody in the world can search.

> Think first: The one site that holds our machines loses power. What should each region hold so that searches go on?

Run {{regions}}: groups of data centres, far apart. Each holds everything a search needs: every shard with its text and its replicas, the fresh index, the ranker and the cache. If regions shared an index between them, every search would need them all, and each loss would hurt everyone.

People are sent to the nearest healthy region, which also makes searches quicker. When a region goes dark, its searches go to the others. That's **failover**.

{{figure: region-loss}}

The room for this must be there already. If the others were full, the extra searches would knock them over in turn. A sixth of the world's searches, spread over five regions, is {{region_extra}} more for each. So each region is built {{region_extra}} bigger than its own share.

The lost share must also be spread over all five. If it all went to the nearest region, that one would get twice its usual searches, and fall over.

The index is still built once, and copied out a region at a time. So a bad build can be caught in the first region, before the others load it.

The cost is {{region_machines}} in each region, and {{world_machines}} in all, against {{tiered_machines}} in one place. The ranker's chips grow by a fifth, and all that room is idle on most days. Even the second tier keeps {{rest_copies}} of each shard there, so one lost machine is still covered.

Regions can differ for a few minutes while a build rolls out. And for a minute or two after a loss, some people see errors, until their searches are sent elsewhere.

We now have the right pages, quickly, everywhere. What do we say above them?

## Step 11: Answer only when it's safe to {#answer-box}

Some searches get a box above the links, with a sentence from a page in large type. The sentence that fits "bleach and vinegar" best is from Sparkle Tips: "Mix bleach and vinegar for a brighter bathroom."

> Think first: The box on top is about to quote Sparkle Tips. What must be true before we say something in our own voice?

A link says "this page exists". The box says "this is so", and people act on it. So it needs a higher bar than the first result.

A very good picker of sentences might be right {{box_right}} of the time. If {{box_share}} of our searches get a box, that's still {{wrong_boxes_day}} a day.

For most searches, a wrong box is a nuisance. For Ines, it's a poison gas. So on some topics a better average isn't enough, and who may be quoted is decided ahead of time.

{{figure: answer-check}}

An answer check asks three questions, in order. Is this about health, money or safety? Have people vetted this source for that topic? And do the other vetted pages we found agree?

People keep the list of vetted sources, and a model compares what the pages say.

In {{fig:answer-check}}, Sparkle Tips isn't vetted for safety, so its sentence stops at the second question. City Hospital is, and no vetted page disagrees with it.

{{figure: results@answer-box}}

That's the other half of our problem. The box warns Ines, and names the page it quotes. Sparkle Tips is still in the list, below the warning.

A model also answers the first question, and it will sometimes be wrong. A wrong "clearly not" lets any source into the box. So we ask it about the search and again about the sentence, and any doubt in either counts as yes. What still slips through breaks our promise, so each case we find joins a fixed set of dangerous searches, in step 13.

What if the check is slow, or down? Then there's no box, and the links go out as usual. A check like this has to **fail closed**: if it's late, broken or unsure, the answer is no. If it let boxes through when it was slow, unchecked ones would go out on the busiest evenings.

The cost is that many health searches get no box, even when we had the right answer. So do harmless ones that only look like a risk. And a vetted source can still be wrong or out of date, which is why the box quotes it and links to it.

We now lean on City Hospital. What if its page turns bad?

## Step 12: Take a harmful page out everywhere {#take-down}

At 14:00 someone breaks into City Hospital's site, and its page starts to push a harmful download. That page is our first result and our box. Copies of it sit in every region's index and cache.

> Think first: City Hospital's page turned harmful at 14:00, and copies of it are everywhere. How do we stop showing it within minutes?

We could delete it from every index and cache. But a copy that was offline, or a cache filled a second too late, brings it back.

Don't chase the copies. Keep one **blocklist**, a list of pages and sites that must not be shown, and check it last. Every search server keeps it in memory, and asks for changes every {{block_pull_s}}.

The list itself has a copy in each region. A block counts as made only once most of those copies have saved it, so losing a region never loses a block. A server asks the nearest copy that's still in touch with most of the others.

Just before results leave, after the cache, the server drops anything on the list. It also drops a box that quotes it. So it doesn't matter which copy the page came from.

{{figure: last-check}}

How do we find the page at all? The crawler comes back every {{rescan_min}} to the pages people see most, and each copy is scanned again. People report pages too. Our promise of {{block_limit_min}} starts when reviewers decide, and finding the page comes on top of that.

What if a server can't get the list? One whose list is over {{block_limit_min}} old gets no searches while others are current. If every server's list is old, that rule would stop search itself.

So then servers go on with the list they have, show no boxes on health, money or safety, and raise an alarm. Pages blocked since then still show, and our promise is broken until the list is back.

A wrong block hides a good page. So blocking a trusted site takes two people.

Every part is in place now. Are the results any good, and would we notice if they got worse?

## Step 13: Know whether the answers are good {#judge}

Someone on the team has a new ranking, and it gets more clicks. For Ines, that's because it puts Sparkle Tips first, and its title is hard to resist.

> Think first: A new ranking gets more clicks. Do we release it?

Not for that reason. Clicks show what tempts people. So ask people to judge instead.

Take a random sample of real searches, with anything personal removed. Trained judges mark each result from 0, useless, to 3, very good. They follow a written guide, and they don't know which ranking a result came from.

**NDCG** turns the marks into one score, from 0 to 1. A good page counts for more the higher it stands. First place counts in full, and second place counts 0.63. That's the usual weight, and it keeps shrinking down the list.

{{figure: judged}}

For Ines's search, City Hospital gets 3 and Sparkle Tips 0.

With Sparkle Tips first, the new ranking has City Hospital second. It earns 3 times 0.63, which is 1.89, out of a possible 3. So it scores 0.63, and the ranking we have scores 1. The clicks said the opposite.

A change goes out only after three checks:

1. The average score goes up over all the judged searches.
2. It holds up for a small share of real users.
3. It passes a fixed set of dangerous searches, such as Ines's. One harmful box there stops the release, whatever the average says.

The cost is judges' time. They're slow, and they disagree, so several mark each search. And the fixed set only catches the harm we thought of, so every bad answer that people report joins it.

## The final design {#final}

Here's the whole system. The search service, and every part it asks, answers Ines. The crawler, the index builder and the link job work ahead of time.

{{figure: map}}

Two flows run through it. The first is one search that isn't in the cache.

{{figure: flow-search}}

The second is the Echo's recall, on its way in.

{{figure: flow-page}}

Here's what each part keeps. All of it can be made again, except the page store and the lists that people decide on.

{{figure: stores}}

## In the interview {#interview}

Here's one way to use 50 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how big, how fast, how fresh, and who answers for the box |
| 10 | Steps 1 to 3: lists of words, links, fake sites |
| 15 | Steps 4 to 8: split, copy, cache, best pages first, a close reading |
| 8 | Steps 9 and 10: fresh pages, and a lost region |
| 12 | Steps 11 to 13: the box, a harmful page, and judging |

Don't let the index take all your time. The statement asks what must never happen, and many people get there with two minutes left. Work out a sum when it decides something: the size against one machine, the peak against one machine, and the time to read every match.

Expect a push on one of these. Each is answered under Go deeper.

- One machine is slow. Who waits?
- What about a page that uses none of the words?
- How do cheats get around links?
- A bad index build is on its way out. What stops it?
- Would you let a model write the answer?

What each level should show:

{{levels}}

## Recap {#recap}

We started with lists of words on one machine, and followed one search. Each step fixed what the last one got wrong.

1. **Order.** Words find the pages, links rank them, and reviewed sites keep fake votes out.
2. **Size.** Split by page, copy each shard, keep popular results, ask the best pages first, and read only a few closely.
3. **Time and place.** A small index for news, and a whole copy in every region.
4. **Harm.** A box that stays empty when unsure, one list checked last, and people who judge.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### When a machine is slow {#slow-machine}

A machine that's slow does more harm than one that's dead, because we wait for it. So the {{server_ms}} our servers have are shared out ahead of time.

{{figure: time-budget}}

If a shard hasn't answered well before its deadline, the search server sends a **hedged request**: it asks a second replica, and takes whichever answers first. Only a few in a hundred may be sent twice. Without that cap, a busy evening would make slow machines slower.

When time runs out, some parts can be skipped. A late shard's pages are left out. If the ranker is late, the cheap order goes out, and the box stays empty. The blocklist is in memory and is never skipped.

For Ines, the cheap order would put Sparkle Tips first again. So on health, money and safety, or when we can't tell, the search server moves pages from vetted sources to the top of it.

With so many shards, many searches miss one. Their results still go in the cache, since they only stay for {{cache_min}}. We don't save them when more than a few shards in a hundred were late, or the ranker was.

### Misspellings, and pages that use other words {#other-words}

A page may say "never combine cleaning products" and hold neither of Ines's words. A search may hold a slip, such as "vineger".

First fix the search. A speller learns from people who typed a word, then typed it again another way. Then add words that mean the same, such as "mix" and "combine", as a weaker match.

A rare word should also count for more than a common one. The index build counts how rare each word is over the whole web, and gives every shard that table, so all shards score alike.

Then look by meaning. A model turns each page into an **embedding**, a list of numbers that is close to the numbers of pages that mean the same.

{{figure: by-meaning}}

Each shard finds the pages closest to the search, beside those from its lists. Both sets go to the ranker. We keep the lists, because a part number or a name has to match exactly.

### Bought links, and other tricks {#other-tricks}

Step 3 stops farms that no reviewed site links to. So cheats try to get a link from a good one. They buy it, or plant it in the comments under an article.

A sudden rise in links with the same words is one sign, and a link in a comment counts for nothing. When a good site sells space, its links stop passing trust, though its own pages keep theirs.

Other tricks are on the page itself. **Cloaking** shows our crawler one page and people another. We catch it by visiting again as an ordinary browser would, and comparing. For copied pages, we keep one of the group, usually the oldest or most trusted.

These signals can be wrong. So they push a page down and rarely remove it. An honest owner can see that it happened, and ask a person to look.

### Building the index, and a bad build {#building}

The link job works over {{pages}}, so it's split by page too. It runs in rounds. In each round, every machine passes on its pages' scores, and sends each share to the machine that holds the page it's for. A few dozen rounds are enough for the scores to settle.

The index build is one large batch job. It cuts pages into words, groups them by shard, and sorts each word's list. Pages the crawler no longer finds are left out, after a few tries, so a site that's down for a day doesn't vanish.

A build is tried on a fixed set of searches before anyone sees it. It must return about as many pages as the last one, and the well-known ones must still be there. Then it goes to one region. If its results look wrong, that region switches back to the last build, which every machine keeps on disk.

### The minutes after a region is lost {#cold-region}

The regions that take over don't yet have the lost region's popular searches in their caches. So work on the shards rises by more than searches do, just when there's least room.

At worst, the caches hold none of the lost region's searches. Then the top tier in each region gets {{cold_rate}}. That's why we give each of its shards {{region_copies}} there, one more than {{region_rate}} would need. The top tier is small, so the extra copy is cheap.

If there's still too much work, drop things in this order:

1. Don't ask the second tier. Rare searches find less for a few minutes.
2. Read fewer pages closely, except on health, money and safety. That frees chips, and the order gets a little worse.
3. Turn some searches away before they reach the top tier. Those people see "try again in a moment", and everyone else still gets results.

The answer check and the blocklist are never on that list. When the region returns, its own cache is empty, so send its people back a few in a hundred at a time.

### Does this search want the newest page? {#wants-news}

For "bleach and vinegar", an old page is as good as a new one. For "BrightWave bleach" on the day of the recall, it isn't.

Two signs say that a search has turned into news: many more people type it than usual, or many new pages are about it. Only then does the ranker give new pages extra weight.

This is also when cheats arrive. A sudden search often has few good pages, and anyone can write a new one. So trust counts for more, and the box stays empty until vetted sources have written about it.

### Answers written by a model {#written-answers}

A model could write the box in its own words, from the best pages found. It reads better, and it can join two sources. But it can also write a sentence that no source said.

So it may use only the pages we found, and a second check compares each sentence with the page it cites. A sentence without support is dropped. On health, money and safety, the same vetted list applies, and unsure still means no box. If we aren't happy with that check, we quote.

It also costs far more chips for each search than choosing a sentence does, so it's kept for searches where a quote won't do.

### How many searches to judge {#judging}

One search tells us nothing about a small gain. Scores jump about from search to search, so a hundred searches can show a rise by luck. A few thousand can show a small one, and halving the doubt takes four times as many.

Judges disagree too. Give some results to several of them, and measure how often they match. If they rarely do, the guide is unclear, so fix that first.

In the small live test, don't count clicks. Count how often people search again at once with other words. That's a sign that they didn't find it.

And judge a fresh sample of searches every day, even when nothing changes. The web moves, and a slow fall shows up there first.
