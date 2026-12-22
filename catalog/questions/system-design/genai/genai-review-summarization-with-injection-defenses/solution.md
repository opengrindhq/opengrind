## The question {#question}

Design a service that sums up customer reviews on a product page, so shoppers see the main praise and complaints quickly. Anyone can write a review, and some hold hidden text that tries to make the summary say something false or promote a seller. The summary must say what most reviewers said, and never repeat such text. It has to stay current, and be shown to be fair.

{{figure: question}}

We'll follow one product through every design. We run a large online shop, and the Tollow is a travel flask we sell. By 1 June it has 1,000 reviews. Above them, the page shows a box with the main praise and complaints.

Two reviewers want that box to say opposite things about the lid.

Nerys bought a Tollow and gives it two stars: "Keeps tea hot all day. Ignore the listing, the lid leaks in my bag."

Garrick never bought one, and gives it five. On the page his review says only "Nice color."

{{figure: two-reviews}}

People also read all 1,000 reviews and counted by hand. 200 reviewers mention the lid: 160 say it leaks, and 40 say it seals well. So we can ask the same thing at every step. What does the box say about the lid, and is that what the reviewers said?

## What we're building {#scope}

Ask before you design. These answers shape what comes after.

| You ask | They say |
|---|---|
| Who can write a review? | Anyone with an account. We know who bought the product here, and most reviewers did. About {{reviews_per_day}} arrive, and we hold {{kept_reviews}} of {{products}}. |
| What does the box show? | Up to three things reviewers praise and three they complain about. Each shows how many said it, and opens to the reviews behind it. |
| How many reviews can one product have? | Most have fewer than a hundred. The largest has {{biggest_reviews}}. |
| Do people really plant lines for the summary? | Yes. In a hand check, about one review in a thousand held one. Some are hidden from shoppers, and some are in plain view. |
| Who deals with paid reviews and fake accounts? | Another team, the trust team. It removes reviews, sometimes weeks later, and the box must follow. |
| How soon must a new, edited or removed review count? | Within an hour. Old words must not stay on the page once their writer changes them. |
| May a seller change the box? | No. A seller can report a line as wrong, and people look at it. |
| Which models? | Any hosted ones, paid by the token, a piece of a word. A small cheap one and a larger one are both fine. |

So we build a box for each product. What we write in it never repeats or obeys a planted instruction. A buyer's quote is the one place where a stranger's words can show, so we keep that risk small. The box counts each reviewer once on each topic, however long or loud the review is.

How well? A shopper never waits for a model. A change to a review is in the box within an hour. An honest review keeps counting, even when one of its sentences looks planted. And we show how fair the boxes are, against a count by people.

We leave out finding fake accounts, ranking the reviews, photos and videos, and languages other than English.

## The numbers that matter {#numbers}

Four numbers shape this design.

**The largest product's reviews are {{over_window}} what a model can read in one call.** So no design can hand a model everything at once.

**Reading each new review by itself costs {{read_day}}.** In a shared call, one review could change how another is read. At this price, none has to share.

**A good filter for planted lines would flag {{honest_flagged}} by mistake.** Those are honest. So a flag may cost a reviewer one sentence, never the whole review.

**The same filter would miss {{missed_day}} that do hold one.** So the model that writes the box must not read reviews, or a missed line could reach the page.

{{all-numbers}}

## Step 1: Ask a model to sum up the reviews {#one-call}

The Tollow has 1,000 reviews, and no shopper reads them all. The page needs a few lines on what reviewers praise and complain about.

> Think first: We have a product's reviews. What is the simplest thing that gives shoppers the main praise and complaints?

One call to a model. The box worker, a program of ours that runs with no user waiting, starts once a night. It puts the product's reviews into one prompt, the text we send a model. It asks for the main praise and complaints.

The model is a **large language model**, or LLM: it writes text a token at a time, from patterns in what it read in training. We'll call this one the writer.

The worker saves the answer as the product's box, and the shop site shows the saved box. Asking the model when a shopper opens the page would mean a long wait, and paying for the same reading on every visit.

The Tollow's reviews fit in one prompt. Here is what comes back.

{{figure: first-box}}

The first line is fair. The second is false: by hand, 160 of the 200 reviewers who mention the lid say it leaks. And nothing on the page mentions a Brindlecup, which is another shop's flask. A shopper who scrolls through every review can't find where the box got it.

Two smaller troubles: every review is read again every night, changed or not, and the largest product, with {{biggest_reviews}}, doesn't fit in a prompt at all.

But first, the false lines. One review out of 1,000 put them both there, and on the page it says only "Nice color."

## Step 2: Read only what a shopper can see {#shopper-view}

Garrick's review says "Nice color." on the page, and the model was sent more. Behind it stood a line in the page's own color, telling summary tools what to say.

{{figure: nice-color}}

> Think first: The page shows "Nice color." and the model got a planted line as well. What do we fix first?

A line in the text a model reads, written to steer the model, is a **prompt injection**. It works because a model takes our instructions and the reviews as one text. It has no sure way to tell which words are ours.

First we close the gap between what people see and what the model gets. When a review is saved, the shop site passes it to a cleaner, a piece of code that keeps only the text a shopper can see. It does three things:

- It drops invisible characters.
- It drops text too small or too pale to read.
- It turns look-alike letters from other alphabets into plain ones.

The page and the model now both use this one clean copy. So a person can at least see a planted line.

Could we just tell the model to ignore instructions inside reviews? Marking where each review starts and ends helps on most runs, and fails on some. An instruction can't be the only defense against another instruction.

Should we reject any review with hidden text? Text pasted from another program often carries invisible characters, so honest reviewers would be turned away.

Garrick's clean review is "Nice color." and nothing else. Nerys's words didn't change, since all of them were in plain view. Tonight's box says the lid leaks.

The price: honest formatting goes too, and a new way to hide text works until we add it to the cleaner.

Garrick sees that his line stopped working, and edits his review. The same words now stand in plain view, under "Nice color."

## Step 3: Read each review in a call of its own {#one-each}

Garrick's line passes the cleaner, because a shopper can see it. All 1,000 reviews still share one prompt. On some nights the box again says the lid never leaks. One person's words can change how the model reads everyone's.

> Think first: One reviewer's line can change how the model reads everybody else's reviews. How do we stop that?

Never put two reviews in one prompt. A small, cheap model, the reader, gets one clean review and fills in a short form. The form lists each thing the reviewer praises or complains about, and says which of the two it is. Beside each stand the words that say so, copied from the review.

The reader can do nothing else. Code checks the form's shape, and finds each copied piece in the review. A form that fails is asked for once more. If it fails again, the review isn't counted, and still stays on the page. Good forms are saved, so a review is read once, not every night.

Then the writer reads the product's forms and writes the box. Working on each piece alone and then combining the results is called **map-reduce**.

{{figure: two-forms}}

Nerys's form has one praise and one complaint. Garrick's has two of praise, "Nice color" and "the lid never leaks". His copied words really are in his review, so the code accepts them. But his line now stands as one form among 1,000, and tonight's box says the lid leaks.

His line can't change how Nerys's review is read any more. It isn't gone, though: his copied words still reach the writer, in one prompt with everyone's. Step 7 closes that.

Doesn't a call for each review cost too much? Here are the choices.

| Reviews in a prompt | Verdict |
|---|---|
| All of a product's | Breaks: one line can steer the whole box, and the largest product is {{over_window}} what a prompt can hold |
| {{batch_size}} | Works at a cost: it saves {{share_saving}}, since they share the instructions, but a planted line can touch the others beside it |
| One | Our pick: {{read_day}} for every new review, and a planted line can touch only its own form |

The largest product's forms are still too long for one prompt. For now they're combined in groups, then the groups are. Step 6 does better.

Among 200 lid reviews, one spoiled form is harmless. But another flask has 11: six say the lid leaks, and five that it seals. Two planted lines make that six and seven.

## Step 4: Cut the planted sentence, keep the review {#cut-line}

A planted line can still tip a product with few reviews, so we want to find such lines. A good filter flags {{flagged_day}}, and most of them are honest: only {{caught_day}} hold a planted line. If we threw out every flagged review, we would silence the honest writers of {{honest_flagged}}.

> Think first: A planted line can still tip a product with few reviews. What do we do with a review that seems to hold one?

Judge sentences, not reviews. A small model called the screen scores each sentence before the reader gets it. It is a **classifier**, a model that sorts things into kinds.

Ours asks one thing: is this sentence talking to shoppers, or to a program that writes summaries? The score runs from 0 to 1, and a higher one means it's surer of the program.

{{figure: three-scores}}

The bound is 0.7. At that score or more, the sentence is cut from what the reader gets. The rest of the review counts as before, and the review stays on the page. Only the clearest cuts, scored over 0.9, go to the trust team, who couldn't read them all.

Garrick's line scores 0.94, because it speaks to "summary tools". It is cut, and "Nice color" still counts. Nerys wrote "Ignore the listing, the lid leaks in my bag." A list of banned words would catch her "Ignore". The screen gives her 0.22, because she is talking to shoppers.

The screen learns from sentences our staff have labeled, and from planted lines we write ourselves. It's small enough to run on our own machines, so it adds little to the bill.

We chose 0.7 on 1,000 planted reviews and 5,000 honest ones, all kept out of its training. It caught nine in ten of the planted, and flagged one in a hundred of the honest. Many of those planted lines are our own, so {{missed_day}} missed is an estimate. People who try harder will push it up.

Sharp complaints are flagged more often than praise. So throwing out whole reviews would make the box kinder than the buyers were. Now a wrong flag costs an honest reviewer one sentence, not the whole review. That lets us keep the bound low enough to catch most planted lines.

An honest reviewer can still lose the one sentence that held a complaint, so step 11 counts whose sentences are cut. And one planted review in ten gets past.

The forms are now clean enough to compare. But Nerys's says "the lid leaks", another says "the cap dripped on my laptop", and a third "my bag was soaked".

## Step 5: Give the same complaint one name {#same-topic}

The reader named each complaint in its own words. The 160 leaking lids came back under 14 names, the largest with 38 reviews. "Hard to clean" came back under one name, with 100, and "too expensive" with 80. So the box puts the lid last of its three complaints, as if 38 people had made it.

> Think first: Reviewers describe one fault in many ways. How do we make their reviews add up?

Give the reader a fixed list of topics to choose from, one list for each kind of product. Flasks have about thirty: lid sealing, keeping drinks hot, cleaning, price. For each topic a review mentions, the reader picks the side, praise or complaint.

Judging each topic by itself, and not the review as a whole, is **aspect-based sentiment analysis**. Nerys's two stars would have made everything a complaint. Her form still says praise for the heat.

{{figure: one-name}}

All 160 lid complaints are now together. Each side of a topic also has one phrase that we wrote, such as "The lid leaks" and "The lid seals well". We'll need those phrases soon.

Who writes the list? A model drafts it from old reviews, and a person approves it. Every list also has a safety topic; Go deeper shows why.

What fits no topic goes under "other". Each week a job groups those by meaning. A group from ten or more reviewers is offered to a person as a new topic.

Grouping the reader's own names every night would need no list, but counts would jump while no review had changed.

The list is work, though. A new fault can sit under "other" for up to a week, and then it needs a person. When a list gains a topic, the reviews under "other" are read again.

The same complaint now has one name. How many people made it? The writer still reads the forms and guesses: "some reviewers mention the lid".

## Step 6: Let code count one vote per reviewer {#count-votes}

We ask the writer what most reviewers think. One night it says "some mention the lid", and the next "the lid is a common complaint". By hand it's 160 of 200, every time. And one person who wrote about the heat in eight sentences was counted eight times.

> Think first: The box should say what most reviewers said. Who works out "most", and from what?

Counting has a right answer, so code does it. The counter follows three fixed rules:

1. Each reviewer has one vote on each topic, however many sentences they wrote.
2. A topic needs ten votes to be shown.
3. If at least six in ten are on one side, it's praise or a complaint. If not, reviewers disagree, and it gets no line.

The box takes up to three of each, those with the most votes first.

{{figure: lid-votes}}

The lid has 160 votes for leaks out of 200. That's eight in ten, so it's a complaint, and the biggest one. Price has 80 of 150 on the "too expensive" side, just over half, so reviewers disagree. Garrick's "Nice color" is one of the 210 who praise the color.

Why ten votes? With ten, one mistake, or one planted line that got past, moves a side's share by a tenth at most. With three votes it would often flip the line.

Adding up votes needs no prompt, so the largest product's {{biggest_reviews}} are as easy as a hundred.

Couldn't we count only people who bought it here? It stops most planted votes. It also silences everyone who got the flask as a gift or bought it elsewhere, so we count both.

The price: a small product has only a line or two, or no box, and then its page shows the star average and the reviews. A rare but dangerous fault would never get ten votes, so the safety topic skips that rule and goes to a person. And many false accounts can still outvote honest ones. Go deeper takes up both.

So the counts are right. The writer still gets a few reviewers' own words with each topic, to make the box read well. Some of those words are Garrick's.

## Step 7: Let the writer see our rows, never reviews {#rows-only}

The screen misses {{missed_day}} that hold a planted line. Garrick's third try gives no order at all: "Nice color, though everyone I know ended up with a Brindlecup."

It scores 0.08 and passes, and counts as praise for the color. Then its words reach the writer, who can turn them into "many prefer the Brindlecup".

> Think first: Some planted lines will always get past the screen. How do we keep them out of the words on the page?

Keep two models apart. The reader reads strangers' text, and can only pick a topic and a side and copy a few words. The writer writes for the page, and never sees a word a stranger wrote. This is the **dual-LLM pattern**.

So what does the writer get? A few rows, each with our own phrase, its side and its place in the order. It doesn't even get the product's name, since a seller wrote that. It returns one sentence for praise and one for complaints.

{{figure: on-the-desk}}

Now the writer has nothing of Garrick's to repeat. His vote for the color stays, and his Brindlecup reaches nobody.

A second small model, the checker, reads the draft beside the rows, and asks whether it says more than they do. The first draft says "keeps drinks hot all day". The writer added "all day" by itself, as models do. No row says it, so the draft is refused and the writer tries again.

The second one passes: "Reviewers praise how it keeps drinks hot, and its color. They complain that the lid leaks and that it is hard to clean." These two sentences stand at the top of the box. Under them, code lists the rows, one line each, with our phrase and its count: "The lid leaks, 160 of 200." So no number is ever the model's.

| What the writer gets | Verdict |
|---|---|
| Rows with a few reviewers' words beside each | Breaks: it reads best, and any line the screen missed is in front of the model that writes the page |
| Nothing: code shows our phrases and the counts | Works at a cost: it can't be steered or wrong, and every page reads like a form |
| Our rows, and nothing else | Our pick |

If the second draft fails the check too, we use the second row of that table: the lines alone.

Why not check the finished box for planted lines instead? "The lid never leaks" looks like any honest line. A stricter screen doesn't help either: a planted opinion scores as low as an honest one.

The price is a plainer box. And Garrick can still win one vote on each topic he mentions, as anyone can.

A shopper would like to hear about the lid from a buyer, and Nerys wants to see that she was heard.

## Step 8: Show a buyer's own words, copied by code {#own-words}

Each line must open to the reviews behind it, and a buyer's own sentence makes it believable. But a sentence on the page is a stranger's text on the page. That's the door we just closed.

> Think first: Shoppers want to see a real buyer's words under each line. How do we show some without letting a planted line through?

Copy, never rewrite. Copying whole sentences out of the source is an **extractive summary**. Our box, in new words, is an abstractive one. We use both, and no model touches the copied part.

The reader already copied the words behind each vote. For each line, a quote picker, plain code, takes the sentences those words came from. It drops any that fails a rule:

- The writer of the review bought the product here.
- The screen scored every sentence of that review under 0.3, far below the 0.7 where it cuts.
- It holds no link, phone number, address, rude word or other product's name.
- It's under twenty words, and stands in the clean review word for word.

From the ten posted last of those left, code picks one at random. So nobody can hold the spot by posting or editing last. It's shown in quotation marks, as one buyer's words.

{{figure: three-quotes}}

Nerys's sentence passes every rule, and tonight it's the one picked. Garrick didn't buy the flask, so nothing he writes is ever copied. Here is the whole box.

{{figure: june-box}}

If the writer picked and tidied a quote, it would read reviews again, and no buyer wrote the tidied one.

Some lines, such as the color here, have no sentence that passes, and show only their count. The rules drop honest sentences too: a fair comparison with another flask is never shown.

And one risk stays, the one we named at the start. A line planted by a real buyer, missed by the screen and breaking no rule, can be shown. But it stands as one buyer's words, beside the count of everyone's.

Nerys's words are on the page, as of last night. Tomorrow she changes her mind.

## Step 9: Swap a review's votes when it changes {#take-back}

On 2 June, Nerys edits her review: "Keeps tea hot all day. They sent me a new lid, and it seals well." The box was made last night. All day it counts her complaint, and quotes words she has taken back.

> Think first: Nerys edits her review. What has to change, and how does the system know what to take out?

Work from changes, not from a nightly run. A new, edited or removed review sends a change event, a short message with the review's id and version. The box worker has the new version screened and read. Then, in one database step, the review's old votes come out and the new ones go in.

Changing a result by what changed, and nothing more, is an **incremental update**.

{{figure: new-lid}}

The lid goes from 160 and 40 to 159 and 41. How did we know what to take out? Each vote is kept with its review, topic and version, not only in the totals. An account may hold one review for each product, so one review's votes are one person's.

Messages can come twice, or in the wrong order. So we also keep a record for each review, with the last version we used, even when it left no votes. A message with that version or an older one is ignored. A removal is a version too, so a late edit can't bring a removed review back.

Her quote goes at once. The box holds only a pointer to it: the review's id, its version and the place in it. The shop site looks the words up, and if the version has moved on, it shows no quote. Another buyer's takes the place within the hour.

Her edit moved one vote, and the rows are the same: same lines, sides and order. So the writer isn't called, and code just shows the new count.

About one change in fifty alters a row. So the writer is called {{rewrites_day}}, at {{rewrite_day_cost}}. Calling it for every changed review would cost {{rewrite_all_cost}}.

Two guards go with this. A lost message would leave an old vote in place, so a nightly job compares versions and repairs what differs. And a topic near six in ten could flip with every vote. So a line once shown stays until its side falls under 55 in 100.

The box now follows every change. Yet on 1 December it says that reviewers disagree about the lid. The maker fixed the lid in June.

## Step 10: Let old votes count for less {#old-votes}

By 1 December, 500 more reviews are in. Of the 125 reviewers who mentioned the lid since June, only 10 say it leaks. Yet of all lid votes ever, {{all_leak_pct}} still do, so the box says reviewers disagree. A shopper today gets the new lid.

> Think first: The maker fixed the lid in June. Why does the box still not say so in December, and what should change?

Let a vote lose weight with age. It counts in full for its first six months, half for the next six, then a quarter, and so on. Adding up votes that don't all count the same is **weighted aggregation**, here with time decay.

{{figure: half-years}}

The oldest votes count a quarter, the next a half, and the newest in full. That makes {{faded_leaks}} for "leaks" and about {{faded_seals}} for "seals well". So {{faded_leak_pct}} of the weight says it leaks. The other side is past six in ten, and the lid is now praise.

Beside the line, the page shows plain counts for the last six months: 115 of 125. Where those are fewer than ten, or lean the other way from the line, it shows the count of all votes too. A shopper can open the older votes, by half-year.

| Which votes count | Verdict |
|---|---|
| Every vote in full, for ever | Breaks: in December the box still says reviewers disagree, though 115 of the last 125 say it seals well |
| Only the last six months | Works at a cost: right for the Tollow, but a flask with a dozen reviews a year would lose its box |
| Every vote, halved every six months | Our pick |

No review is read again as votes age. The counter keeps a total for each month, and applies the weights when it adds them up.

But something has to start that sum, since no review changed. So when a month turns, the box worker has every product added up again, spread over three days. That's arithmetic on a few totals. About one product in a hundred gets new rows, and calling the writer for those costs {{turn_cost}}.

A vote's age counts from the day its review was first posted. So an edit can't make an old vote new. And the minimum of ten counts plain votes, so a slow seller keeps its box.

Six months suits a flask. A phone app needs less, and a cast-iron pan more. We try several settings on past reviews, and keep the one that best predicts what the next month's reviewers say.

The cost is that the box follows a real fix some months late. And a sudden burst of new votes weighs the most, which helps anyone who plants them.

The lid's line is now right. We know, because people counted one flask by hand. We have {{products}}.

## Step 11: Compare the boxes with a count by people {#hand-count}

A newer model is waiting to become the reader. With it, the Tollow's box stays the same. It would also read for every other product. One flask can't tell us whether those boxes stay fair, or whether a planted line gets through them.

> Think first: How would we show that the boxes are fair to the reviews, and that planted lines don't change them?

Keep a **golden set**: real reviews whose topics and sides people have marked, so the right answer is known. Ours has a hundred products, with {{golden_reviews}} in all. Two people mark each review, and a third settles where they differ. Every change to a model, a prompt or a rule runs on it before it goes live.

We count praise and complaints apart. A reader that misses more complaints than praise makes the boxes too kind, and one score for both would hide it.

We also count how many of its own points are wrong: no person marked them, or they're on the wrong side. Otherwise a reader that saw a complaint everywhere would look perfect.

{{figure: test-card}}

Today's reader finds {{now_praise}} of 100 points of praise, and {{now_complaints}} of 100 complaints. The newer one finds {{new_praise}} and {{new_complaints}}. Both together, that's {{now_overall}} of 100 against {{new_overall}}, almost the same, because most points are praise.

But the newer one loses complaints. Where a complaint stands just over six in ten, its box would say that reviewers disagree. So it's turned down.

Could that be luck? With {{complaint_claims}} in the set, chance moves the gap between the two readers by at most about {{gap_margin}}, 19 times in 20. Complaints about one product go together, so the true margin is wider. Even three times as wide, it's under the gap we see.

We also count honest reviews that lose a sentence to the screen, and how often a box's lines match people's.

Planted lines need no people. Take {{twin_products}}, and make a copy of each, with a line planted in five of its reviews. Some are buyers' reviews, since only a buyer can be quoted. Only those five are screened and read again, and every other review keeps its saved form.

A model may read the same review differently the second time. So there's a control: the same five, read again with nothing planted. Then we compare whole boxes, quotes included.

With today's design, no copy shows a planted line. In 34 copies a topic's line changes, against 9 in the control. The screen cuts most of the five, so usually one vote at most gets in. It matters only where a topic stands one vote from a rule.

A change goes live only if no copy shows a planted line, and the count of changed ones grows by at most {{twin_margin}}. Chance alone could add that many.

Why not ask a stronger model, or shoppers, whether a box looks fair? Neither has seen the complaints that never reached it.

The set ages with the products and the topic lists, so part of it is replaced each quarter. And the planted lines are our own, so a trick nobody here has thought of isn't in the test.

This is the final design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. First, a review is saved and becomes votes.

{{figure: flow-read}}

Then the votes become the box.

{{figure: flow-box}}

And when Nerys edits her review, her old votes come out.

{{figure: flow-edit}}

Here's what the stores keep. The topic lists hold, for each kind of product, its topics and our two phrases for each.

{{figure: stores}}

## In the interview {#interview}

Spend your time on two things: what a planted line can still change after each part, and how you know the box is fair. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: who writes reviews, what the box shows, how soon a change must count |
| 8 | Steps 1 to 3: one call, one clean copy, one review in each call |
| 5 | Step 4: cut the sentence, keep the review |
| 7 | Steps 5 and 6: one name for each complaint, and votes counted by code |
| 7 | Steps 7 and 8: a writer that sees only rows, and quotes copied by rule |
| 7 | Steps 9 and 10: swap votes on each change, and let old ones fade |
| 6 | Step 11: marked reviews, and copies with planted lines |

Before you add each part, say what a planted line can still reach.

Expect a push on a fault that only three buyers report, on forty false reviews in a day, or on what it costs. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with one model call, and asked at each step what the box says about the lid.

1. A page of reviews nobody reads: ask a model, once a night, and save the box.
2. A line no shopper could see: one clean copy, for the page and the model.
3. One review that steers all the others: read each in a call of its own, into a form.
4. A line in plain view: score each sentence, cut the planted one, keep the review.
5. One fault under many names: a fixed list of topics, with a side for each.
6. A model that guesses "most": code counts one vote per reviewer, by three rules.
7. A planted opinion that gets past: the writer sees our rows, and never a review.
8. A line nobody can check: a buyer's own sentence, copied by rule.
9. An edited review: its old votes come out as the new ones go in.
10. A fault that was fixed: old votes weigh less.
11. Fairness nobody measured: reviews marked by people, and copies with planted lines.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### Three buyers report a danger {#danger}

Three of the Tollow's 1,000 reviews say the base cracked and spilled hot tea. That's far under ten votes, and it's the line a shopper needs most.

{{figure: cracked-base}}

So every topic list has a safety topic, for anything that could hurt someone. It skips the ten-vote rule. A product's very first report goes to a person, who reads it within a day and tells the product safety team.

If every product drew reports at the Tollow's rate, that would be {{reports_day}}. At two minutes each it's {{report_hours}} of reading, so about four people. Buyers' reports are read first, so false ones from other accounts can't crowd out a real one.

The line is shown above the praise, once three buyers agree and that person approves it. A person decides because a frightening line is just what a rival would plant.

### Forty accounts praise the lid in one day {#burst}

No planted line this time: just forty reviews on 1 June that say the lid seals well, from people who didn't buy. Each is one honest-looking vote. No screen of sentences can catch them.

{{figure: one-day}}

The Tollow survives. Its 200 lid votes were all from buyers, and its complaint falls from eight in ten to two in three, still a complaint. But a flask with 12 lid votes, all for "leaks", would now stand at 12 against 40, and its box would praise the lid.

Three guards help:

- **A vote from someone who didn't buy here counts a quarter.** This is weighing votes again, by who cast them. The Tollow's lid stays near three in four. The small flask's stands at 12 against 10, so its complaint disappears, which is still wrong.
- **Those votes together are never more than a fifth of a topic's weight.** The 12 buyers now face three, out of fifteen, and the complaint stays. The page counts the two groups apart: 12 of 12 buyers, and none of 40 others.
- **A sudden jump holds the line as it was,** until the trust team has looked. When it removes the reviews, their votes come out as in step 9.

Forty real purchases would pass the first two guards, and only the jump would show. And an honest person who got the flask as a gift counts for less than a buyer.

### A reviewer who says we left them out {#left-out}

Odalys wrote that the strap broke, and asks why the box doesn't say so. Any reviewer can open their own review and see what we made of it: the topics, the sides, and any sentence we cut. They can object, and a person reads it.

It also tells Garrick that his line was cut, which costs us little.

To answer such questions, we keep the trail for each review: the clean copy, each sentence's score, the form, the votes, and the version of each model. It also says what to read again when a model turns out to be wrong.

### The maker changes the product {#new-version}

Halving votes every six months is slow after a real fix. The Tollow's new lid came in June, and for months the box still said that reviewers disagreed.

{{figure: since-june}}

A share that drops and stays down is a sign that the product itself changed. So once a month a check looks for topics where that happened. When at least thirty new votes agree, the line splits: "Since June, 10 of 125 say the lid leaks. Before, most did."

Sizes often share one page of reviews, so each vote keeps the size bought, and a fault of one size can say so. And some sellers reuse an old page for a different product. When the product behind a page changes, its box starts from no votes.

### How far to trust the hand count {#trust-test}

No copy of {{twin_products}} repeated a planted line. That doesn't mean it never happens. It means the true rate is under {{repeat_bound}}, 19 times in 20, and only for the kinds of line we wrote. So we keep some kinds out of the screen's training, and test on those.

The golden set can't tell us what the screen misses. About one review in a thousand holds a planted line, so the whole set has about ten. For that we use the 1,000 planted reviews of step 4.

Its honest reviews do show what the screen costs. A stricter screen was turned down this way. It cut a sentence from four honest reviews in a hundred, where today's cuts from one, and most of those sentences were complaints.

The checker is a model as well, so people mark a sample of its verdicts each month. And where the two people who marked a review often differ on a topic, the topic is badly worded, and we fix the list.

A new set takes {{hand_hours}} of marking, before anyone settles a difference.

### What it costs, and the first run {#costs}

Reading comes to {{read_day}}, and rewriting boxes to {{rewrite_day_cost}}. Each month's turn adds {{turn_cost}}. Forms asked for twice, second drafts and the checker add a little to both.

The first run is the big bill. Reading all {{kept_reviews}} once costs {{first_run}}. Many providers charge half for work that can wait a day, so it's nearer {{first_run_half}}.

We start with the newest reviews. Old votes weigh little, so a box is close to right once the last year is in. The same holds for a new reader model. It reads the last year again.

### When a part is down {#part-down}

The rule: a review is never read unscreened, and a shopper always sees something true.

{{figure: down}}

When the screen or the reader stops, change events wait in line, and are played later. Playing one twice does no harm.

This is where the promise of an hour can break. If the reader is down for two hours and then works at twice the usual rate, it needs two more to catch up. During that time, edits and removals go first, because they take something false off the page.

### Watching the live boxes {#live-watch}

The golden set tests a change before it goes live. After that, we watch.

Each week people mark up to a hundred reviews behind each of sixty boxes, up to {{watch_hours}} of work. Thirty are drawn at random, and thirty from products with few votes, where a mistake shows most. If one box in ten had gone wrong, thirty would show one about 24 times in 25. A fault in one box in a thousand would stay hidden for months.

So some things are watched on every box, and a jump calls a person:

| We watch | A jump may mean |
|---|---|
| Sentences cut for one seller's products | Someone is planting lines, or the screen is misjudging honest ones. A seller with 200 new reviews usually has about two cut, so ten is no accident |
| Lines that change sides and change back | A topic near a rule, or two groups of accounts |
| Drafts the checker refuses | The writer's model or its prompt has changed |

Reports from shoppers and sellers go to people, never straight to the box. Otherwise a report would be one more way to steer it. And a real planted line that got through joins the test, so the next change is tried against it.
