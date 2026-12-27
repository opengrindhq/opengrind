## The question {#question}

Nadia asks, "Why doesn't my sourdough rise?" Three years later her page has 400 answers, and people still open it every day. Design the site that keeps such a page useful.

{{figure: question}}

Here's one problem to keep in mind. Ravi's joke has 750 ups and 250 downs. Kofi's careful answer has 400 ups and 20 downs. Ines wrote an answer this morning, and has 2 ups and no downs. Which one goes first?

And when Tom asks the same thing in other words, how does he find these answers? Steps 2 and 10 come to that.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How big is it? | {{daily_readers}} a day, and each opens {{opens_per_reader}}. There are {{questions}} by now, and {{answers}}. |
| What does "best answer for this reader" mean? | Mostly the best answer for anyone, judged by votes. Then the writers this reader follows, and never one they've blocked. |
| How fast must a vote or a new answer change the page? | People see their own vote and their own answer at once. For everyone else, some seconds is fine. |
| Must every follower of a topic hear about every new answer? | They must be able to see it. They shouldn't be buried in notices. People waiting on one question want to know at once. |
| Who decides that two questions are the same? | We may suggest it. A person decides, and must be able to undo it. |
| Does an old answer lose its place because it's old? | No. A good answer from years ago should still be found. One that has stopped being true should give way. |

So people ask questions under topics, write one answer to a question, and vote on answers. They follow questions and topics to hear about new answers. They follow writers to see their answers sooner, or block them and never see them.

Questions that ask the same thing get merged into one page. Everything can be searched, however old. A page shows its first answers within half a second, even when it's in the news. A merge never loses an answer.

We're not building the home feed, comments, messages or ads. We assume another service has checked an answer for spam before it's shown.

## The numbers that matter {#numbers}

The sizes are assumptions, agreed with the interviewer. Four numbers decide something.

- Evening page opens read {{site_rows}}, and one database reads about {{db_rows}}. So the pages must be spread over many databases.
- One page in the news reads {{busy_rows}} by itself. So it can't be built from its database on every open.
- A keen reader's topics get {{notices_per_reader}}, at one notice for each new answer. So topics can't send a notice for each.
- Comparing one new question with every old one takes a machine {{scan_time}}. So nobody can wait while we do that.

{{all-numbers}}

## Step 1: Link questions, answers and topics {#linked-rows}

Nadia asks her question under two topics, Baking and Bread. Kofi answers it. Lena votes on his answer, follows Baking, follows a writer called Dana, and blocks Ravi.

> Think first: Nadia's question is about both Baking and Bread, and each topic has thousands of questions. How do we store that?

Start with one server and one database. A question, an answer, a topic and a person are each a row. An answer belongs to one question, so its row holds that question's id.

A topic is different. A question has several topics, and a topic has many questions. A list of topics inside the question's row would work for showing the question. But to show all of Baking, we'd have to read every question there is.

So each link gets a row of its own, in a **join table**: a table whose rows each say "this goes with that".

{{figure: link-tables}}

{{fig:link-tables}} shows the links as rows. A follow is a link from a person to a topic, a question or a writer. A block is a link between two people. A vote is a link too, between a person and an answer, with up or down on it.

A row's key is what makes it unique. A link's key is its two ids together, so the same link can't be saved twice. That gives us one vote per person per answer. An answer's question and writer are a key together too, so a writer has one answer per question, and edits it.

```sql
-- Lena votes on Kofi's answer; if she votes again, her old vote is replaced
INSERT INTO votes (question, answer, person, up)
VALUES ('rise', 'kofi-rise', 'lena', true)
ON CONFLICT (answer, person) DO UPDATE SET up = true;
```

The cost is that opening a page reads several tables. An index, a sorted lookup kept beside a table, takes each read straight to one question's rows. A vote's row holds the question's id too, so an index on question and person finds Lena's votes on one page.

Now Nadia's page can list its 400 answers, in the order they were written. That's the wrong order.

## Step 2: Put the best answer first {#fair-order}

Four of the 400 answers show the problem. {{fig:vote-counts}} draws their votes to scale.

{{figure: vote-counts}}

> Think first: Ravi has the most ups, Ines has no downs, and Kofi is in between. What single score would you sort by?

| Rule | Verdict |
|---|---|
| Ups minus downs | Breaks: Ravi leads with 500, though one voter in four disliked his joke |
| The share of ups | Breaks: Ines leads with 2 of 2, and so would anyone with two friends |
| A cautious share, which doubts a small number of votes | Our pick |

The share is the right idea, but two votes prove little. Ines's true share could be almost anything. Kofi's 420 votes leave far less room. {{fig:score-ranges}} draws the range of shares that each answer's votes make believable.

{{figure: score-ranges}}

Score each answer by the low end of its range. That's the **Wilson score**: the lowest share of ups that an answer's votes still make believable. We use a 95% range: drawn this way, it holds the true share 95 times in 100. The formula needs only an answer's ups and downs.

{{figure: three-rules}}

In {{fig:three-rules}}, Kofi now leads with 0.93. Dana has 0.87 and Ravi 0.72. Ines has 0.34, not because she's bad, but because we don't know yet. The other 396 answers score between Ravi and Ines, so she's last.

Each answer's row keeps its ups, its downs and its score. A vote's row and those totals change in one transaction: both are saved, or neither is. So a vote counts once, and changing it takes the old one back out.

The cost: votes say what people liked, not what is true. And a group of friends can still push an answer (Go deeper).

## Step 3: Fit the order to one reader {#for-reader}

So far everyone sees the same order. But Lena has blocked Ravi, so she must never see his answer. She follows Dana, so Dana's should get a small push.

> Think first: Lena has blocked Ravi and follows Dana. Do we rank all 400 answers again just for her?

No. Nearly all of the order is the same for everyone. Rank in two stages.

1. The first is shared. An index on the question and the score gives the best {{list_size}} without reading the rest.
2. The second is Lena's, and runs as the page opens. It drops writers she blocked. It adds answers by writers she follows, even from outside the short list; step 1's key on question and writer finds them. Those get a bonus of 0.1, and the list is sorted again.

{{figure: lena-order}}

In {{fig:lena-order}}, Dana goes from 0.87 to 0.97 and passes Kofi. The bonus is small on purpose, so a poor answer from someone she follows still can't reach the top. This is **re-ranking**: a cheap order over everything, then a careful one over a short list.

A trained model could take the bonus's place, and weigh more about her, such as the topics she reads. It would still score only this short list.

Saving an order for each reader would be wasted work. Most readers open a question once, so nearly every saved order would never be read again.

The page sends the first ten. "Show more" goes on down the list. The app says which answers it has already shown, so none is repeated if the order changed in between. Past the short list, the next ones come from the index.

The cost: an answer outside the short list, by a writer she doesn't follow, never moves up for her. And each open now reads up to {{list_size}}. One database can do that for a small site.

## Step 4: Spread the pages over many databases {#many-databases}

Ours isn't a small site. {{daily_readers}} a day each open {{opens_per_reader}}. The evening is about twice as busy as the average, so that's {{opens_peak}}.

> Think first: In the evening the site needs {{site_rows}}, and one database reads {{db_rows}}. How would you split the data so that opening a page stays cheap?

Most pages are short, but the ones people open are long. So count a full list of {{list_size}} for each open, to be safe. That comes to {{site_rows}}, as {{fig:site-load}} draws.

{{figure: site-load}}

Split the data over many databases, and choose the split so that opening a page still asks only one. Each part is a **shard**: a database that holds one slice of the data.

| Option | Verdict |
|---|---|
| More copies of the one database | Works at a cost: every copy holds {{answers}}, and every vote is written to every copy |
| Split by topic | Breaks: a question has several topics, and Baking alone would fill a database |
| Split by the answer's id | Breaks: one page's answers sit on every database, so each open asks them all |
| Split by the question's id | Our pick |

So a hash of the question's id, which turns it into a number, picks the shard. Everything on a page lives together: the question, its answers, their votes, and who follows the question.

A person's own rows are different. Whom Lena follows and blocks matters on every page she opens. So those rows are kept by her id, in a second set of databases, the people store.

{{figure: two-shards}}

We plan for shards that run half full, which leaves room for each open's smaller reads and for a bad evening. That makes {{shards}}, each with a copy ready to take over.

One server can't answer this many opens either. So reading gets its own servers, the page service. A load balancer, a machine in front, spreads the opens over them. The answer service takes the writes.

The cost: anything across questions now asks every shard, such as "all of Baking's questions". Topics get lists of their own in step 7. And a page still lives on one shard.

## Step 5: Survive a page in the news {#busy-page}

A cooking show mentions sourdough. Nadia's page is opened {{busy_opens}}, and every open goes to the one shard that holds it.

> Think first: Nadia's page is opened {{busy_opens}}, and every signed-in reader sees their own order. What can we still cache?

The page needs {{busy_rows}}, and its shard reads {{db_rows}}, as {{fig:busy-load}} shows. The other shards can't help.

{{figure: busy-load@gap}}

A **cache** is a fast store in memory, for answers that would be read again and again. We can't cache Lena's whole page, because she'd open it about once. But look at what's really hers.

{{figure: shared-and-hers}}

{{fig:shared-and-hers}} takes her page apart. The short list of {{list_size}} is the same for everyone. So is the list of who wrote which answer here, and so is each answer's text. All of those go in the cache.

The two lists are remade at most every {{list_age}}. One request remakes them, and the others use the old ones meanwhile. A text stays until its writer edits it.

Lena's follows and blocks are cached under her id. Each change to that set raises its version number. When she blocks someone, the new set replaces the old one at once, and a late write of an older version is refused.

That leaves one short visit to the shard, by question and person: Lena's votes on this page, and her own answer if she wrote one. Most readers have neither. Count one row an open, and that's {{own_vote_rows}} here, which leaves the shard plenty of room.

Copies of that shard would work too, but they'd sit idle once the news moves on.

A reader who isn't signed in gets the shared order. So that page can be kept whole, on servers near readers, for up to {{list_age}}.

The cost is a short delay. A vote or a new answer can take {{list_age}} to show for others, and up to twice that for readers who aren't signed in. The person who made it sees it at once, because it's read from the shard. Ines finds her new answer on top, marked as hers.

The cache can also fail. So each page server keeps the lists and texts it has read in its own memory, for up to {{list_age}}. With no cache, a server reads a page's shared parts from the shard once, and all its readers of that page share them. So the busy page costs its shard one read per server, not one per reader. The shards were sized without the cache, so ordinary pages carry on.

## Step 6: Tell the people waiting for an answer {#tell-askers}

Now Ines presses Publish. Nadia and other bakers, 300 in all, follow this question and asked to hear at once.

> Think first: 300 people follow Nadia's question. Ines has just pressed Publish. What must happen before she sees "published", and what can wait?

Only saving her answer must happen first. If she waited for 300 notices, one slow phone service would make her answer look as if it had failed.

So the answer service saves the answer, and puts a "new answer" event on a **queue**: a line of work that holds each piece until someone is ready to do it. Then Ines sees her answer published.

A worker called the notifier takes the event and reads who follows the question. It leaves out anyone who has blocked Ines, which here is nobody, and writes a notice for each of the others. Then it sends them one by one: it claims a notice, sends it, and marks it as sent.

{{figure: publish-and-tell}}

In {{fig:publish-and-tell}}, the notifier dies after 120. A working notifier keeps telling the queue that it's still busy. This one has gone quiet, so after a minute the queue gives the event to another.

A notice's key is the person and the answer, so the second run can't write one twice. It sends only the unmarked ones.

The first notifier may only have been slow, and wake up. Claiming is one atomic step, so only one of the two gets each notice. A claim runs out after a minute, in case its owner died.

The cost: a notice comes some seconds after the answer. And if the notifier stops between sending one and marking it, that one person hears twice. That's better than never hearing. A crash after the save but before the queue leaves a gap too, and Go deeper closes it.

Three hundred people is easy. Baking has {{topic_followers}}.

## Step 7: Reach a topic's millions of followers {#topic-list}

Ines's answer is also news for everyone who follows Baking.

> Think first: Baking has {{topic_followers}}, and a topic like it gets {{answers_per_topic}}. Who gets told what, and when?

Someone who follows {{topics_followed}}, each with {{answers_per_topic}}, would get {{notices_per_reader}}. They'd turn notices off by lunch.

{{figure: notices-a-day}}

A topic's followers want the best of what's new, when they have time. So write once per topic, not once per person.

{{figure: one-list}}

Each kind of worker gets every event on the queue. So a topic worker takes this one too, and adds the answer to one list for Baking and one for Bread, as {{fig:one-list}} shows. New questions go on these lists too. When Lena opens the app, it reads the lists of her topics, drops writers she blocked, and shows what came since her last visit.

This is **fan-out on read**: write once, and do each reader's share of the work when they come. A row for every follower would mean {{topic_followers}} written for one answer, and most would never look.

Lena also gets one digest a day. Once an hour, the topic worker picks each topic's best answers of the last seven days.

At the hour she chose, the notifier merges those for her topics. It drops writers she blocked, and every answer that already has a notice row for her. It writes a notice row for each of the best five left, and sends them as one message. So tomorrow's digest won't repeat them.

The cost is that a topic's follower may hear a day late. But by then the first readers have voted.

So Ines's answer is on Baking's list. But on Nadia's page itself, she's last.

## Step 8: Give a late answer its turn {#first-turn}

Ines runs a bakery, and she wrote a very good answer. But it's below 399 others. Nobody scrolls that far, so nobody votes, so it stays there.

> Think first: Ines's answer has 2 votes on a page of 400. How could it ever reach the top, if it deserves to?

{{figure: unseen-circle}}

Votes come from being seen, and being seen comes from votes. To break the circle in {{fig:unseen-circle}}, keep the fourth place on the page for an answer that few people have been shown. That's still on the first screen, but below the three best.

Putting new answers on top for a day would be worse: every poor one would push the best one down. And free votes for new answers would make the score say something no reader said.

Each new answer gets a turn there of at least {{trial_showings}}. The app reports when the fourth place was on the screen. Those reports go on the queue, and a turn worker adds them up in batches, so there's no write for each one. When the turn ends, the answer goes where its own score puts it.

About one vote comes for every {{vote_rate}}, so {{trial_showings}} bring about {{trial_votes}}. Ines gets 19 ups and 1 down, and her score goes from 0.34 to 0.78.

{{figure: ines-turn}}

She was last of 400. In {{fig:ines-turn}} she's now third, just above Ravi, and stays on the first screen without help.

This is **exploration**: spending a little of the page to learn what we don't know yet.

So few votes can't rank two good answers. They can tell a very good one from a middling one. If {{middling}} of voters like an answer, it gets 18 or more ups out of 20 only about one time in {{lucky_in}}. And one that got lucky slips back as more votes come.

When several answers wait, each open picks one of the first few in line. When none waits, answers outside the first ten can have a second and last turn. The one whose range from step 2 reaches highest goes first. Few votes leave a wide range, so a good answer with an unlucky first turn is likely to get another.

The cost: the fourth place is sometimes a poor answer. And on a quiet page with many new answers, the line is long. On a page in the news, a turn runs far past {{trial_showings}}, because the cached lists take up to {{list_age}} to drop an answer whose turn is over.

## Step 9: Judge an old answer by its newest votes {#newest-votes}

Another page asks, "Which phone takes the best photos?" Its top answer is years old: 4,800 ups, 400 downs. This year, 150 of its 200 voters voted it down. It's still first.

> Think first: An old phone answer and an old bread answer both have hundreds of ups. One is out of date. How can the page tell?

Age isn't the fault. Kofi's advice on bread is as good as the day he wrote it. What changed is what readers say now.

So score each answer on about its newest {{vote_window}} instead of all of them. That is a **sliding window**: only the newest stretch counts, and it moves on as more votes come.

{{figure: two-old-answers}}

So that no score has to add up single votes, each answer keeps its ups and downs for each month. The score starts at this month and adds whole months, back until it has at least {{vote_window}}. Older months no longer count. A vote's row keeps its month, so when Lena changes her mind, the old vote comes out of the right one.

In {{fig:two-old-answers}}, the phone answer's window covers this year and last year. Those happen to add up exactly: 810 ups and 190 downs. Its score falls from 0.92 to 0.78, as {{fig:phone-votes}} shows.

{{figure: phone-votes}}

An answer written this year has 95 ups and 5 downs. It scores 0.89, and goes first.

Kofi's 420 votes are all inside his window, so his score is still 0.93. A quiet page loses nothing, because old months leave only when newer votes have taken their place.

| Option | Verdict |
|---|---|
| Lower every score as the answer gets older | Breaks: Kofi's good answer sinks with the bad ones |
| Let every vote fade with time | Works at a cost: on a quiet page, a good answer runs out of votes though nobody disagreed |
| Count about the newest {{vote_window}} | Our pick |

The cost: if readers of an old answer shrug and don't vote, its score doesn't move. So the page shows each answer's date too.

Nadia's page can now last for years. Then Tom comes along.

## Step 10: Spot a question asked before {#same-question}

Tom types, "My loaf comes out flat. What went wrong?" That's Nadia's problem in other words. If he posts, its answers will be split over two pages.

> Think first: Tom's question shares almost no words with Nadia's. How do we notice it's the same question?

Matching words picks the wrong question, as {{fig:words-mislead}} shows. "Why does my sourdough rise too fast?" uses nearly all of Nadia's words, and needs the opposite advice.

{{figure: words-mislead}}

Compare what the questions mean instead. A trained model turns a text into an **embedding**: a list of numbers that places the text by its meaning, so that like texts land close together.

Pretend each list has just two numbers, so a question is a point on a sheet.

{{figure: question-sheet}}

In {{fig:question-sheet}}, Tom's question lands at (4, 6). Nadia's is 1 away. "Rises too fast" is a little over 2 away, and the iron pan is 7 away. We suggest what's within 3 on this sheet, so the first two are shown.

Near doesn't mean the same. One of those two needs the opposite advice, and only a person can tell which. So we never merge by ourselves. When Tom presses Ask, he sees up to five close questions: "Is it one of these?" If he taps Nadia's, he has 400 answers now, and nothing new is saved.

If he posts anyway, the Ask service saves his question and adds its position to the index of positions. So the next question like it finds his too. The pair goes on a list for editors, people trusted to merge questions, with the busiest pages first.

One machine would need {{scan_time}} to compare Tom's question with all {{questions}}. Shared between {{scan_machines}}, it takes under half a second, but every question asked keeps all of them busy. So that index looks only in the closest part (Go deeper).

The cost: asking takes a moment longer. If the model or the index doesn't answer within half a second, we save the question without a position. The Ask service looks for such questions every minute, compares them, and adds them to the index. A close pair found then goes on the same list.

## Step 11: Merge two questions into one page {#one-page}

Tom didn't look at the list. By the time an editor sees the pair, his page has 3 answers, 12 followers, and links to it from other places. None of that may be lost. And the editor may be wrong.

> Think first: Tom's question has 3 answers, 12 followers and links from outside. What do we change to make it one page with Nadia's?

Move nothing. Write one row that says Tom's question belongs to Nadia's page.

{{figure: merge-rows@merged}}

Nadia's is now the **canonical question**: the one that stands for all its wordings. Everything else in {{fig:merge-rows}} follows from that row.

- A link to Tom's question opens Nadia's page.
- Nadia's short list is made from the top {{list_size}} of each question, read from each one's shard. Answers keep their own votes, and Tom's say which wording they were written for.
- A new answer goes to Nadia's question, and the followers of both hear about it, once each.
- To undo the merge, delete the row. Tom's page is back, with its answers.

Deleting Tom's question would lose its answers and break every link to it. Moving its answers over would work, until an undo has to know which came from where.

A writer may have answered both. Then the better one stands in the list, with the other folded under it.

These rows live in one small table of their own, since the two questions may be on different shards. The merge service takes merges one at a time. It always points at the last page, never at a question that is itself merged. So two merges can't make a circle.

The cost: making the short list now reads from a shard for each question on the page. That happens once per remake, not once per reader. Lena's votes, and an answer of her own, take a read from each of those shards too. And answers written after the merge stay with Nadia's if it's undone.

## Step 12: Find the page years later {#years-later}

Lena read Nadia's page two years ago, and wants it again. All she remembers is "flat loaf". Nadia's question has neither word.

> Think first: Lena types "flat loaf". Those words are only in Tom's question, which was merged away. What should one search result be, and what puts it first?

Search needs an **inverted index**: for each word, the list of pages that have it. The unit is the page, not the question or the answer. A page's entry holds every wording merged into it, and the text of its best few answers.

{{figure: ways-in}}

So "flat loaf" finds Nadia's page through Tom's words, as {{fig:ways-in}} shows. The duplicate has become one more way in.

Among {{questions}}, many others have both words too, and each year brings more. So order the matches by how well the words fit, times the score of the page's best answer. A word fits better when it's rare, or in the question itself.

{{figure: search-results}}

In {{fig:search-results}}, a page about pans fits the words better, but its best answer is poor. Nadia's page comes first.

Age isn't in the sum. A bread answer from years ago can win, and step 9 already moved the outdated ones down. An entry for each answer would find more, but one page's 400 answers could crowd out the other pages.

An index worker keeps the entries fresh. It takes new questions, edits and merges from the queue at once. For votes, it acts only when a page's best answers change. The index is split over several machines by page, and gets another part as the archive grows.

The cost: a phrase found only in the 300th answer isn't in the entry (Go deeper has a way). And a new page can be found some seconds after it's saved.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. In the first, Lena opens Nadia's page through an old link.

{{figure: flow-open}}

Only her votes, and any answer of her own, are read from a shard. If the cache doesn't answer within a tenth of a second, the page server uses its own copy, or one shared read of the shard, as in step 5. If the shard doesn't answer within a fifth of a second, she's asked to try again in a moment.

If the service can't read whom she follows and blocks, she gets the shared order. Her app keeps its own list of writers she blocked, and hides Ravi.

In the second, a new answer goes out.

{{figure: flow-publish}}

Ines waits only for the save and the queue. If the notifier or the topic worker is down, its events wait on the queue, and the notices come late.

In the third, Tom asks Nadia's question again.

{{figure: flow-ask}}

Here's what is kept, and what picks the machine it's on.

{{figure: stores}}

## In the interview {#interview}

Spend your time on the order of the answers, the topics and the duplicates. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what "best" means, who gets told, who merges |
| 9 | Steps 1 to 3: the links, the score, one reader's order |
| 8 | Steps 4 and 5: many databases, and one busy page |
| 7 | Steps 6 and 7: notices, and topic lists |
| 6 | Steps 8 and 9: new answers and old ones |
| 10 | Steps 10 to 12: duplicates, merging and search |

Score the four answers by hand early. It shows why the simple rules fail.

Expect a push on one of these. Each is answered under Go deeper.

- A database dies. What's lost?
- The answer was saved, and nobody was told. Why?
- Twenty friends vote for one answer. What happens?
- Ines deletes her answer. Where might it still show up?
- How do you find the nearest question without comparing them all?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one question for years, and added a part wherever its page got stuck.

1. Links: a row each, so a vote can't be saved twice.
2. The best answer first: a cautious share, not a count.
3. One reader's order: a shared short list, then a small adjustment.
4. Too many opens: split the data by question.
5. One busy page: cache what readers share.
6. People waiting: a queue, and a notice each.
7. A topic's millions: one list, read when they come.
8. A new answer: a turn in the fourth place.
9. An old answer: judged by its newest votes.
10. The same question again: found by meaning, settled by a person.
11. A merge: one row, and so is its undo.
12. Search: pages, by every wording they ever had.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### When a database dies, and adding one {#a-dead-database}

Each shard has a copy on another machine, which takes over when the first one stops answering. The copy is a moment behind. That gap is called **replication lag**, and writes made in it are lost.

A lost vote is a small thing. A lost answer isn't, because Ines was told it's published. A lost delete or block is as bad: a deleted answer, or a writer Lena blocked, would come back.

So everything but a vote is confirmed only once the copy has it: questions, answers, edits, deletes, blocks, unblocks and merges. That goes for the people store and the merge table too, and makes those writes a little slower. A vote is confirmed at once, and we accept losing a second of them.

To make adding a database easy, hash each question's id into one of a few thousand small slices, and keep a list of which database holds which slice. A new database takes some slices from each old one, and the rest stay where they are.

Ines's own profile lists all her answers, which sit on many shards. So a short row for each of them is kept a second time, by person, in the people store.

### An answer saved, its event lost {#lost-event}

Step 6 saves Ines's answer, then puts an event on the queue. If the answer service dies between the two, the answer is there but nobody is told. It's also missing from the topic lists and from search.

{{figure: saved-then-crash}}

So save the event in the same transaction as the answer, in a small table on the same shard: an **outbox**. In {{fig:saved-then-crash}}, a relay reads it, sends what's waiting, and marks it sent.

The relay can die between sending and marking, so an event may be sent twice. Every worker allows for that: a notice has its key, a topic list holds an answer once, and the index worker writes the same entry again.

### Hundreds of votes a second on one answer {#busy-votes}

Every vote changes its answer's totals, and two votes can't change one row at the same moment. At {{row_hold}} each, one row takes about {{row_votes}}.

On the page in the news, an answer that everyone sees gets about {{busy_votes}}. That fits, with half to spare. A page three times as busy wouldn't.

Then save each vote's row at once, and let a worker add the new votes to the totals once a second. The voter still sees her own vote, since it's read from its row. The score is a second older, which nobody notices on a list that is {{list_age}} old.

### Votes that shouldn't count the same {#fake-votes}

Twenty friends of one writer vote her answer up in the same hour. Step 9 makes this worse, because the newest votes are the ones that count.

{{figure: vote-crowd}}

A sudden crowd is easy to see in {{fig:vote-crowd}}. When an answer's hour is far above its usual one, and most of the voters are new or arrived by the same link, hold those votes back. They're saved, and each voter sees her own, but they don't enter the score until a check has passed. A page in the news brings a crowd too, but on all its answers.

A vote can also carry a weight. Someone whose own answers in Baking did well may count as two, and a new account as a half. Keep the weights close, or a few experts decide every page.

### An answer edited or deleted {#gone-answer}

Ines deletes her answer. It has copies in the cache, in the page servers' own memory, in whole pages kept near readers, in the topic lists, in tonight's digest and in the search entry. The delete is saved on the shard first. Then a "deleted" event goes to every worker that made a copy.

The topic lists and the digest hold only ids, and look an answer up before showing it, so a deleted one is left out. The search entry is made again without it.

We don't chase the page servers' copies, or the pages near readers. They run out after {{list_age}}, so a reader who isn't signed in may still see the answer until then. A merge or an edit reaches them the same way.

The cached text needs more care. A page service may have read the text just before the delete, and write it back just after.

{{figure: delete-race}}

So each text has a version, which goes up with every edit. A delete leaves a small marker with the next version, kept for an hour. In {{fig:delete-race}}, the late copy has a lower version, so the cache refuses it. An edit works the same way.

### Finding the nearest among all questions {#nearest}

A real position has {{vector_dims}}, not two. All the positions together take {{vectors_bytes}}, so they're split over several machines. Reading all of them for each question is wasteful.

A **nearest-neighbor index** sorts them into groups of close ones first, here {{position_groups}}. Each group has a center, the average of its members.

{{figure: closest-groups}}

To place Tom's question, compare it with the centers, then read only the closest {{groups_read}}. That takes {{group_ms}} of one machine's reading instead of {{scan_time}}. In {{fig:closest-groups}}, Tom's is near an edge, and Nadia's is in the next group. That's why we read more than one group. It can still miss a near question.

To cut the wrong suggestions, a slower second model can read Tom's question beside each of the nearest twenty, and judge whether they ask the same.

Positions from two models can't be compared. To change the model, fill a second index with new positions, and then switch over.

### Merging a page that has merges {#undo-merge}

Tom's row points at Nadia's page. Later, an editor merges Nadia's page into a third one. If Tom's row stayed as it is, his link would lead to a page that leads to another.

{{figure: third-page}}

So the merge service writes Nadia's row and changes Tom's in one transaction, as {{fig:third-page}} shows. Every row points straight at the last page, and a link never takes more than one hop.

Each row also keeps where it pointed before, and which merge changed it. Undoing the second merge deletes Nadia's row and points Tom's back at her.

### When the search index outgrows a machine {#bigger-archive}

The word index is split by page into parts. A search asks every part at once, each returns its best ten, and the search service keeps the best of those. Each part has copies, so a dead machine loses no pages.

The slowest part sets the pace. So the service waits a fifth of a second, then shows what it has.

When the words find too little, try the meaning index from step 10. "Bread like a pancake" has none of Nadia's words, but it lands near her question.

And for the phrase in the 300th answer, keep a second index with an entry for each answer. It's several times bigger, so ask it only when the page index finds too little, and show at most one result per page.
