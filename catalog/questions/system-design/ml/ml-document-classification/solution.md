## The question {#question}

Design a system that sorts a company's incoming documents into the right folders, without a person reading each one first. Documents arrive as scanned PDFs and as text, and some belong in more than one folder. A wrong folder can cost a minute of someone's time, or a missed legal deadline.

{{figure: question}}

We'll follow one document. Quorvale Foods, a large food maker, gets about {{docs_per_day}}. At 09:10 on Tuesday 3 March, the day after launch, an email arrives from Brintmoor Packaging, which supplies its trays.

It says "please find attached our February invoice and our updated terms of supply". The attachment is a scan of 38 pages: the invoice first, then the new terms.

Deep in the terms, on page 31 under a fax stamp, prices rise 12% from 1 May. The contract also renews for two years unless Quorvale objects within 30 days. So the package belongs in two folders: Supplier invoices, in Accounts payable, and Supplier contracts, in Legal.

Beside it we watch an ordinary document: a one-page electricity bill from Ellowick Power. It belongs in Supplier invoices alone.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What comes in, and how much? | About {{docs_per_day}}, by email, the supplier portal and the post, which the mail room scans. {{scanned_pct}} are scans, pictures of pages. An average document has {{pages_per_doc}}; some run to hundreds. |
| Where do documents go? | Into {{folders}}, grouped in {{departments}}: Supplier invoices in Accounts payable, Supplier contracts in Legal, and so on. Some documents belong in more than one. |
| Who sorts them today? | The mail room, about {{today_clerks}}, each sorting about {{reviews_per_clerk}}. After launch it keeps {{clerks}}. Each department also has a few assistants who file within it. |
| What does a wrong folder cost? | A document in the wrong place costs someone's time to send it back. One sent to Legal by mistake costs {{legal_wrong}} of a lawyer's time. A contract change Legal never sees costs {{legal_miss}} on average, an average over all of Legal's documents, most of them minor. A missed invoice costs {{invoice_fee}} in late fees and chasing. |
| How fast must a document arrive? | Within the hour if nobody needs to look at it. Within the working day if a person does. |
| What history is there? | Years of the clerks' sorting, one folder per document, since their screen takes one. And the moves departments made afterwards. |
| Can we change the clerks' screen? | Yes. |

So we build a service that puts every document in every folder it belongs in, or gives it to a person. It reads scans, and reads long documents to the last page. It keeps the clerks' queue within what they can sort, at month-end too. It learns from people's corrections, adds a folder when a department asks, and replaces its own model safely.

What does doing well mean? Not the share sorted with nobody. We count money lost to wrong and missed folders, plus people's time, as {{fig:goal}} shows.

{{figure: goal@live}}

Before a release, we also test each route: a folder, or later a department's inbox, that gets documents with no clerk's look. Its **precision** is, of the documents it sent, the share that belonged.

Two promises sit beside that. Nothing is sent alone where a person's look would cost less: there, a person decides. And every routing can be explained later, by the page behind it and the versions used.

We leave out reading amounts and dates out of invoices, and paying them. What Legal or Procurement do once a document arrives is theirs. So are the scanners, the email gateway and the document store, with its rules on who may open what.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{docs_per_day}}.** Every one needs its folders. Even a small share of doubt is thousands of documents a day.

**{{clerk_capacity}}.** That's what the {{clerks}} kept after launch can look at, about one document in ten, as {{fig:people}} shows. The model and the departments must place the other nine.

{{figure: people}}

**{{legal_miss}}** for a contract change Legal never sees. Against a clerk's look at {{review_cost}}, even a small chance of one is worth a look.

**{{rare_folders}}** get under ten documents a day each. Their own answers can't be trained or checked soon, so their departments sort them.

{{all-numbers}}

## Step 1: Sort the plain cases with rules {#rules}

Brintmoor's email arrives at 09:10. Today the mail room, about {{today_clerks}}, sorts everything by hand, and it must shrink to {{clerks}}. Nothing sorts a document without a person yet.

> Think first: The mail room must shrink, and no model exists. What can sort some documents today?

Start with what the mail room already knows. An intake service, the one program every document passes through, receives each document and saves it. A table of known senders, and a few phrases in a subject line or an email's text, send a document to a folder. A supplier's billing address and "invoice" mean Supplier invoices.

A document no rule matches goes to a clerk, as today. The rules need no training, and anyone can read why a document went where it did. They stay to the end of this design: for the plain cases, and as the fallback when a model is down.

Run Brintmoor's email past them, as {{fig:the-email}} shows.

{{figure: the-email}}

The email comes from Brintmoor's billing address, and its subject says "February invoice". A rule sends it to Supplier invoices. No rule reads the attachment: it's a picture of 38 pages. Ellowick's bill goes the same way, rightly.

Could a rule find the contract change? A rule on the word "terms" would fire on every invoice, since every invoice states its payment terms.

A rule sees a sender or a word, never what a document says. The plain cases are a small part of the flow, so the clerks still sort most documents, far more than {{clerks}} can.

And Brintmoor's new terms went to Accounts payable alone. Nothing will ever tell us. To do better, we need to know where documents really belong.

## Step 2: Turn the clerks' sorting into labels {#clerk-rows}

A model learns from rows: a document's text, and every folder it belongs in. Today's screen takes one folder, so a clerk picks the first that fits. The history says that packages like Brintmoor's are invoices and nothing else.

> Think first: Where do the rows a model learns from come from, and how wrong are they?

Change the screen first: each clerk now ticks every folder a document belongs in. Then collect rows. The build takes two months before launch, and the full mail room still sorts everything, {{rows_four_weeks}} every four weeks.

A document's label, what a model learns to give, is the set of folders it sits in {{settle_days}} after it was sorted. That's the clerk's ticks, plus any folder a department moved it to, minus any it sent back. Moves into a personal or "to discuss" folder don't count, as {{fig:one-doc-days}} shows.

{{figure: one-doc-days@ticks}}

How wrong are those labels? To find out, {{double_sort_week}} are sorted twice, by two clerks who can't see each other's ticks. A senior clerk reads every page and settles any split. The settled rows become the test.

{{figure: one-doc-days}}

Two clerks give the same whole set for {{agree_pct}} of the doubles. If each slips on their own, one clerk's set is wrong somewhere on about {{set_error_pct}} of documents. That's **label noise**: wrong answers among the rows a model learns from.

Most splits are long documents. A clerk sorting cold reads the first pages, and would file Brintmoor's package as an invoice alone.

Is the sample big enough? The doubles come to {{double_sorted}} in four weeks, which puts the agreement within {{agree_moe}}. That's enough to know the slips are a few in a hundred. For one folder it isn't: a rare folder gets about {{rare_rows}} in the four weeks, doubled or not.

The noise stays, too. A model trained on these rows learns the clerks' slips, and no test can show it better than the settled rows it's tested on.

And the rows hold text only for emails and text files. {{scanned_pct}} of documents are pictures of pages, Brintmoor's among them.

## Step 3: Read the text out of every scanned page {#read-scans}

Brintmoor's attachment is 38 pictures of pages. Its row has folders and no text at all, and neither a rule nor a model can read a picture.

> Think first: Brintmoor's attachment is 38 pictures. What do we keep from them, and what if a page can't be read?

Run **OCR**, optical character recognition, a reader that turns a page's image into text, on every scanned page. Keep each line's page number, and a confidence for each page: how sure the reader was.

{{figure: stamped-page@image}}

A page below a confidence cut-off is marked unreadable, never passed on as empty text. Treated as empty, the page would count as saying nothing, and it may hold the one clause that matters. Its document goes to a clerk with the images.

Brintmoor's pages read cleanly, except page 31, where a fax stamp crosses three lines. Its confidence is lower, but above the cut-off, and the price rise comes through.

{{figure: stamped-page}}

The text, the confidences and the reader's version are saved when the document is read. Models train on that saved text, never on text read again later by a newer reader. A newer reader changes the text, so a model trained on the new text would meet the old text live.

Can we afford every page? At the morning peak the reader gets {{peak_scan_pages_s}}, which needs {{read_cores}}, planned half busy. That's a few machines: a price, not a limit. Reading only the first two pages would save little, and Brintmoor's clause is on page 31.

The reader gets some words wrong, worst in tables, stamps and handwriting. And changing the reader is released like a new model.

Every page now has text. Brintmoor's says invoice on page 1, and new terms from page 3. What reads it and learns the folders?

## Step 4: Give every folder its own yes or no {#per-folder}

No rule tells Brintmoor's new terms from the payment terms on every invoice. A clerk can, by what the sentences mean. And the package belongs in two folders at once.

> Think first: Brintmoor's package is an invoice and a contract change. What should a model give for it?

| Option | Verdict |
|---|---|
| One output that picks the single best folder | Breaks: the package is an invoice and a contract change, and one answer drops one, as for every document in two folders |
| Word counts per folder, in a simple linear model | Works at a cost: it reads every page cheaply and stays as the baseline to beat. But "we dispute invoice 4471" counts like an invoice, and every terms page like a contract |
| Ask a large language model for the folders | Works at a cost: it reads meaning well, at far more work per page, and it still has to be judged on the clerks' rows. Go deeper has it |
| An encoder trained on our rows, with a yes or no for each folder | Our pick |

So we train a model on the rows. A text encoder, a network already trained on a great deal of text, reads the words in order, and we train it further on the clerks' rows. On top sits one output for each of the {{folders}}, each its own score between no and yes.

That's **multi-label classification**: a yes or no for each folder, so one document can get several. Each output is trained on every row: yes if its folder is in the label, no if not. One encoder is shared by every output, so it learns the language once, and a rare folder borrows it.

Beside the text, the model gets a few facts about the sender, such as the folders its past documents went to. They are counted only from settled documents before this one, and saved with the score, so training sees what serving saw. A count that included the document itself would hold its own answer.

{{figure: first-read@window}}

The encoder reads a window of 512 tokens, the word pieces it reads, about one page. Brintmoor's first window holds the email's text and page 1, the invoice.

{{figure: first-read}}

The model says Supplier invoices 0.99. The email's "updated terms of supply" lifts Supplier contracts to 0.20. These are raw scores: they rank documents, but 0.20 doesn't yet mean 20 in 100. The model never reads page 31.

The model trains and reads on graphics chips, and it reads one window, about one page of each document. Brintmoor's clause is on page 31, and its package is 38 windows long.

## Step 5: Read a long document page by page {#every-page}

Brintmoor's package is 38 pages, about as many windows. The model reads the first and says Supplier contracts 0.20. The clause that matters is on page 31.

> Think first: Brintmoor's package is 38 windows long. How does the model read page 31, and what does that cost?

| Option | Verdict |
|---|---|
| The first window only | Breaks: the clause is on page 31 |
| The first and the last pages | Breaks: a contract puts its changes anywhere, and page 31 is neither |
| A model with a far longer window | Works at a cost: several times the work for each document, and a tender of hundreds of pages still doesn't fit |
| Every page, and the highest piece for each folder | Our pick |

Cut each document into pieces of about one page, a window each, read every piece with the same encoder, and give each folder the highest score any piece got. That's **chunking**: cutting a long document into pieces a model can read, then joining their scores. A sentence split across two pages would be read in halves, so pieces overlap by a few lines. A dense page takes two windows.

Why the highest, not the average? One page in 38 carries the clause, and an average would bury it.

{{figure: pages-read@pieces}}

In training, the model's own highest piece for each folder stands for the document. A contract's label lifts that page's score, and an invoice's label pushes down its terms page.

Every piece is read. The invoice page scores Supplier invoices 0.99. Page 31 scores Supplier contracts 0.95, and no other page passes 0.4.

{{figure: pages-read}}

The page behind each folder's score is kept, as the evidence a person sees. A first model, trained on the first build month's rows, makes these lists. In the second month the clerks' screen shows them for every long document, without the scores. So labels stop missing page 31 too.

What does it cost? Reading every page is {{peak_pieces_s}} at the peak, five times the work of one window. That needs {{gpus_needed}}, planned half busy, and a spare.

Reading the first window alone would need {{first_page_gpus}} too, the fewest we can run. So reading every page buys no more machines.

But now Brintmoor scores 0.95 for Supplier contracts. A long invoice pack, whose back pages print standard terms, scores about the same. Can both be 95 in 100?

## Step 6: Make a long document's score a real chance {#length-chance}

In the second build month the clerks still sort everything, page list in hand. Take every document the first model scored 0.9 or more for Supplier contracts. Of the short ones, 920 in 1,000 were contracts. Of the long ones, only 140 in 400 were, as {{fig:high-scores}} shows.

{{figure: high-scores@short}}

> Think first: Brintmoor scores 0.95 for Supplier contracts. Should we read that as 95 in 100?

No. The highest of 38 pages is high far more often than the score of one page, because any terms page can fire. Training didn't teach the model that.

{{figure: high-scores}}

So fit a curve for each folder that turns its score into a chance. It uses the score and the document's length in three bands: one or two pages, three to 19, and 20 or more. One curve per folder whatever the length wouldn't do: short documents far outnumber long ones, so they'd set the curve.

That's **calibration**: making a score match how often the thing really happens. Within one length band the curve keeps the order, so a higher score still means a higher chance. It changes only what a score means.

Each curve is fitted on the second build month's rows: every document, not picked ones, and none the first model trained on. It's checked on the weeks that follow: of documents given 0.35, about 35 in 100 should be in the folder. Each later model fits its curves the same way, on a month after its training rows.

From here on, a folder's chance means this fitted chance.

Brintmoor's long package comes out at {{contract_chance}} for Supplier contracts: of long documents scoring like it, about a third change a contract. Its Supplier invoices score comes out at 0.97. Ellowick's one-page bill has a contract chance of 0.001.

There's a curve to fit and keep for each folder and band. A rare folder has too few rows for three bands, so it borrows the length effect of its department's other folders. The long band has few rows: its 400 high scorers pin their share within a few points, enough to tell it from the short band's. Lower in the band there are fewer rows to each score, and the curve is less sure.

Brintmoor's contract chance is {{contract_chance}}. Send it to Legal, leave Legal out, or ask a clerk?

## Step 7: Price each folder's three answers {#prices}

A line at a half leaves Legal out of Brintmoor's package. Legal then never sees a clause whose miss costs far more than a wrong arrival.

> Think first: Brintmoor's contract chance is {{contract_chance}}. What happens to it, and who decides?

Each folder has three answers: send the document there, leave the folder out, or ask a clerk. Price each at the folder's chance, and take the cheapest. That price is the **expected cost**: what an answer costs on average, each outcome's cost times its chance.

- Send: the chance it doesn't belong, times a wrong arrival.
- Leave out: the chance it belongs, times a miss.
- A clerk: {{review_cost}} for two minutes, plus their own slips. With the page in front of them, a clerk gets the flagged folder wrong {{flag_miss_pct}} of the time.

{{figure: three-prices@two}}

For Brintmoor's contract folder, sending to Legal costs {{route_cost}} on average. Leaving Legal out costs {{skip_cost}}. A clerk costs {{clerk_cost}}, so a clerk it is.

{{figure: three-prices}}

For Legal's folders the prices give two lines. Below {{legal_skip_line}}, leave Legal out. Above {{legal_route_line}}, send it with nobody. Between, ask a clerk.

Why not send to Legal at any doubt? Lawyers would read every invoice pack with a terms page, at {{legal_wrong}} each, where a clerk's look costs {{review_cost}}.

An invoice folder's band is narrower. A wrong arrival there costs only a return, an assistant's look and then a clerk's, {{return_cost}}. So Supplier invoices sends from {{invoice_route_line}}. That's the lowest chance it sends at: most of what it sends scores far higher.

Ellowick's bill has a contract chance of 0.001, below Legal's skip line. Its invoice chance is far above the invoice line, so it goes to Supplier invoices with nobody.

A document goes to a clerk if any folder falls between its lines, and the clerk ticks its whole set. At 10:40 a clerk opens Brintmoor's package, sees page 31 on the list, and ticks Supplier invoices and Supplier contracts. Legal objects two days later, well inside its 30 days to object.

The prices live in a policy, apart from the model, so a new price moves the lines without training anything. Training the model to pick the answer itself would need a new model for each new price. The prices are estimates, and the lines move with them, so a person owns them and checks them every few months.

Two things here are rough. One look settles every folder of a document, so a look priced per folder overstates the clerks' share. And a miss's price is an average; pricing a change by its size is a later refinement.

At these lines, {{clerk_share_pct}} of documents have a folder between its lines. The clerks can sort about a tenth.

## Step 8: Let a department sort what only it is sure of {#departments}

At the lines, {{clerk_queue}} go to the clerks. They can sort {{clerk_capacity}}. The queue grows by {{queue_growth}} and never empties, as {{fig:queue-size}} shows.

{{figure: queue-size@over}}

> Think first: The clerks get {{clerk_queue}} and can sort {{clerk_capacity}}. What do we do?

| Option | Verdict |
|---|---|
| Let the queue grow | Breaks: it grows by {{queue_growth}}, and a document waits weeks for its folder |
| Hire another {{extra_clerks}} | Works at a cost: the queue fits, and the mail room doubles |
| Move the clerks' lines until the queue fits | Works at a cost: the documents pushed out go to a folder with their doubt, so wrong and missed folders rise |
| A department's inbox, priced like the other answers | Our pick |

Most of the doubt is between neighbours: Supplier invoices or Credit notes, both in Accounts payable. So give the model one more output for each department: yes if any of its folders is in the label. A department's chance is sure far more often than one folder's, since it learns from all its folders' rows.

That's **hierarchical classification**: using the tree of departments and folders, here by scoring each department as well as each folder.

Then add a fourth answer: the department's inbox. An assistant who knows its folders files the document for {{dept_cost}}. If the department is wrong, the assistant sends it back and a clerk sorts it.

So the inbox beats a clerk once the department's chance passes {{inbox_line}}. An assistant's slips inside their own folders are no worse than a clerk's, so they don't change that.

An inbox is a route too: no clerk checks the department. And the assistant ticks only their own department's folders, so an inbox row says nothing about the others.

A week after its terms, Brintmoor sends a one-page credit note for damaged trays. Accounts payable's chance is 0.99. The model is torn among Accounts payable's folders: Credit notes has 0.18 and Supplier invoices 0.12, both between their lines, and the rest is spread over its other folders. A clerk would cost {{review_cost}}.

Accounts payable's inbox costs {{dept_cost}}, and at 0.99 a return is rare. An assistant files it under Credit notes.

{{figure: queue-size}}

That takes {{dept_docs}} off the clerks, who keep {{clerk_after}}. It costs the time of about {{dept_people}} a day, spread over the departments, about two each. A document sent to the wrong department costs a return, {{return_cost}}, and half a day.

The rare folders, {{rare_folders}}, never send alone until their route is proven, so their department sorts them too.

The clerks now see one document in twenty. Who checks the rest, sent with nobody looking?

## Step 9: Check a random share of what nobody saw {#random-check}

A month after launch, Accounts payable has sent back 1 in 500 of the documents sent to Supplier invoices. Returns count only what someone noticed and bothered to send back. And every new row now comes from a document a person looked at: the doubtful ones, and the inboxes, as {{fig:routed-docs}} shows.

{{figure: routed-docs@gap}}

> Think first: Since launch, nobody looks at most documents. How do we know how often their folders are wrong?

Train the next model on only those rows, and it never again sees an easy invoice. Its chances there drift, and nobody sees. That's **selection bias**: learning only from the cases our own choices let us see.

Checking the documents whose chances were closest to a line doesn't help either. It shows the edge, says nothing about confident mistakes, and nobody knows how many documents each one stands for.

So every working day, draw {{audit_pct}} of the documents sent with nobody, and the same share of the inbox documents, at random. Clerks sort them blind and tick the whole set. They see the page list, not where the document went. Where the clerk and the routing disagree, a senior clerk settles it.

An inbox draw finds what an assistant can't. A package Accounts payable was sure of, with a contract change below Legal's skip line, still meets a clerk who can tick Supplier contracts.

{{figure: routed-docs}}

Each draw saves its chance with the document. A row drawn at {{audit_pct}} stands for {{audit_weight}} like it, and in every overall number it counts that many times.

The audit measures each route's precision, of a folder or of a department's inbox. A route that sends few gets extra draws, at a chance of its own, so it has enough rows.

A route's own number uses its own rows, which share one chance. Elsewhere rows of different chances mix: in training, the curves and overall numbers. There each row counts for the documents it stands for: one for a clerk's row, {{audit_weight}} for a random draw.

In its first four weeks the audit sorts 4,700 documents sent to Supplier invoices, and 52 belonged elsewhere. Returns had suggested about 9.

Most were supplier statements, which list open invoices. Accounts payable files them and never sends them back. Their rows train the next model.

Are the rows enough? A route gets up to {{line_rows}} in four weeks, and a route that sends fewer than ten a day has every document checked. If none of them is wrong, the route is right at least {{line_zero_bound}} of the time. That bound can be wrong one time in twenty, the usual allowance for chance.

Rows that each stand for many documents make an overall number shakier. The month's {{mixed_rows}} of whole sets, clerks' rows and blind sorts, are worth about {{mixed_effective}} drawn evenly at random. Nearly all of that comes from the blind sorts. Inbox rows are left out, since each says nothing about other departments.

The audit adds at most {{audit_max}} to the clerks' queue. On a month-end day the clerks' queue with the audit is {{month_end_load}}, inside what they can sort, and the audit is the part that can wait a day. A rare folder's own route stays unproven for months.

Then Procurement asks for a new folder: notices that raise a supplier's prices, which it must answer within 30 days.

## Step 10: Add a folder carved out of old ones {#new-folder}

On Monday 1 June Procurement asks for Price changes. Until now these notices sat in Supplier contracts, in Legal, or Supplier letters, in Procurement. No row says which. Brintmoor's March row says Supplier invoices and Supplier contracts, and nothing about price changes.

> Think first: Price changes is new today, and every past notice sits in other folders. Where do its first rows come from?

Treating every old row as a no would teach every past price change, Brintmoor's among them, as a no. A new folder with no rows of its own is a **cold start**.

Old rows say what they can, as {{fig:two-old-folders}} shows. A document in either old folder is unknown, and training leaves it out for this folder. A document in neither is probably a no, but not surely: a clerk sorting cold could file a price rise inside an invoice pack as an invoice alone. So those rows wait too.

{{figure: two-old-folders@old}}

New rows come from Procurement's inbox. For four weeks, every document the model puts in either old folder, {{candidates_per_day}}, goes there too, and an assistant ticks Price changes or not.

That finds about {{price_changes_day}}, {{price_changes_found}} in four weeks, enough to train the folder's output and fit its curve. Until its precision is measured on those ticks and the blind sorts, it sends nothing on its own.

{{figure: two-old-folders}}

Why Procurement, not the clerks? A clerk's look costs {{review_cost}} against {{dept_cost}} in Procurement, whose assistants know the notices. And at month-end the clerks' queue, audit included, would reach {{month_end_with_new}}, past what they sort.

On 3 June a letter from another supplier raises its prices 8%. The model puts it in Supplier letters, so it also reaches Procurement's inbox, and the assistant ticks Price changes. Brintmoor's March row stays out of the new folder's training.

Nobody knows on 1 June how many price changes sit outside the two old folders. From that day the clerks' screen lists Price changes, so the clerks' rows and the blind sorts say yes or no for it. If four weeks of blind sorts find none outside, fewer than {{outside_bound}} hide there, nineteen times in twenty. Then old rows in neither folder join training as a no.

Once the output is trained, it scores the last four weeks of the two old folders' saved text, {{backfill_docs}}, in minutes. Procurement checks first those whose 30 days are still open.

It costs the time of about {{candidate_people}} a day for four weeks, in Procurement, not the mail room. A long contract takes an assistant longer than a letter, so that's a floor.

A model with the new folder, trained on a month of new rows, is ready. It beats the live one on last month's rows. Do we switch?

## Step 11: Release a new model behind a written rule {#release}

Split last month's rows at random, and the June model looks far better. But Ellowick sends the same bill every month. A random split puts one month's bill in training and the next in the test, so the model is tested on bills it has nearly seen.

{{figure: monthly-bills@random}}

> Think first: The June model beats the live one on last month's rows. What must hold before it sorts real documents?

That's **data leakage**: a test that lets the model see something it won't have when it is used. Test as it will be used instead. Train on rows up to a date, test on the month after, and report apart the senders first seen in that month. Copies of one document, emailed and posted, stay on one side.

{{figure: monthly-bills}}

Each test row counts one over its chance. Then a written rule decides.

1. On the same rows, no route's precision may fall by more than twice its noise, the usual spread of a share measured on that many rows. Of the {{auto_lines}}, {{gate_chance_fails}} would fall that far by chance alone, so a person reads each one that does.
2. The cost of wrong and missed folders per document must fall, overall and for new senders.
3. The clerks' queue at month-end volume must still fit.

The first rule has a blind spot. On {{line_rows}} the noise is about {{line_noise}}, so a small route can lose nearly two points and pass, and nothing else in the release sees it. The audit goes on measuring every route after the switch, so such a fall shows within a few months. A big route has thousands of blind sorts, and there a small fall shows at once.

The cost rule has a limit too. Most of the cost is Legal's misses, and a miss among documents sent past the clerks shows only in a blind sort, which stands for {{audit_weight}}. One miss more or less moves a month's cost by {{miss_swing}}. So the cost rule judges the big routes and the clerks' share, and a person reads every blind sort that found a Legal miss.

An average alone isn't enough: an average over {{folders}} hides a legal folder that got worse, and says nothing about the clerks' queue.

If all three hold, the new model scores every live document for a week beside the live one, its answers only saved. We compare each folder's share. Then it takes over.

Model, curves, lines and the folder list go out as one version, and the old one stays loaded. The June model with Price changes passes the rule. In its week beside the live model, Price changes takes about the share Procurement's inbox found, and no other folder moves more than in an ordinary week. It takes over, and going back would be one switch.

This costs weeks between a better model and the documents.

A new reader or encoder changes every saved text or score, so it gets one more test. It runs for two weeks on half the senders, split by a fixed rule on the sender, and the audit judges both halves. In each half a small route gets a quarter of its usual four weeks' rows, so this trial judges the overall cost and the big routes, not the small ones.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. First, Brintmoor's package arrives.

{{figure: flow-arrive}}

Then the clerk's ticks teach the next model.

{{figure: flow-learn}}

And a department gets a new folder.

{{figure: flow-folder}}

Here's what each store keeps.

{{figure: stores}}

If the reader or the model is down, documents wait in a queue that survives a restart, and nothing goes to a guessed folder. Go deeper says what happens past the hour.

## In the interview {#interview}

Spend your time on what surrounds the model: where labels come from, what each answer costs, and who sees what. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: the folders, what a wrong or missed folder costs, how many people can look |
| 10 | Steps 1 to 3: rules, labels from the clerks, reading scans |
| 10 | Steps 4 to 6: a yes or no per folder, every page, a score that means a chance |
| 10 | Steps 7 and 8: three priced answers, and the department inboxes |
| 9 | Steps 9 to 11: the random check, a new folder, a safe release |

Say early that a long document's clause can sit on any page, and that people stop seeing most documents after launch.

Expect a push on a page the reader can't read, a reader that's down, the same document twice, or a sender that changes its layout. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with rules, and let one long scanned package break each design in turn.

1. No model yet: rules for the plain cases, and clerks for the rest.
2. One folder per document: tick every folder, and measure the clerks' slips.
3. Pictures of pages: read them, and save the text the model learns from.
4. A package in two folders: a yes or no for each folder.
5. A clause on page 31: read every page, and take the highest.
6. A long document scoring too high: a curve per folder and length.
7. One line for everything: price three answers, and take the cheapest.
8. A queue twice what the clerks can sort: department inboxes.
9. Nobody sees most documents: a random draw, with its chance saved.
10. A new folder with no rows: old rows wait as unknown, and the department ticks.
11. A test that flatters: split by time, and a written rule.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews.

### Pages the reader can't read {#bad-pages}

Handwriting, stamps, rotated pages and tables are where the reader slips most. Its confidence for each page tells us when.

{{figure: bad-page}}

A page below the confidence cut-off is marked unreadable, and its document goes to a clerk with the page images. That adds to the clerks' queue, and only the month-end slack holds it, so the unreadable share is watched. The cut-off was set on build-month pages: the lowest confidence at which the reader's text still gave the clerks' folders.

Watch the unreadable share by mail room and by scanner. A rise there is usually a dirty scanner, not new documents. A model that reads the layout as well as the words could help with tables. It's released like any model.

### When the reader or the model is down {#reader-down}

Every document waits in a queue that survives a restart, each with its state saved: received, read, scored, routed. A part that comes back picks up where the state says.

{{figure: waiting}}

Past the hour, the rules send the plain cases. The rest wait, and urgent ones go to the clerks. Nothing goes to a guessed folder.

A folder write is keyed by document id, so a retry never files twice. A sender sees nothing; a department sees its documents arrive late, with the delay recorded.

### The same document twice {#twice}

A bill is emailed and then posted. A fingerprint of its text finds the copy, which gets the first one's folders and costs no second look. Copies stay on one side of a train and test split, or the test rewards remembering them.

### Noticing a change before the audit does {#notice-change}

Some things need no labels to watch: each folder's share by sender and source, the clerks' share, and the reader's confidence by scanner.

{{figure: layout-shift}}

Ellowick changes its bill's layout. The share of its bills sent to Supplier invoices with nobody falls the same day. The model scores the new page lower, and the curves turn those scores into lower chances. A person looks, and the audit confirms within days.

### Month-end, holidays and the queue {#month-end}

At month-end the clerks' queue is ordered by deadline, Legal's folders first. The audit waits a day. The inboxes get {{month_end_factor}} a usual day's documents, and their assistants know it is coming. If a clerk is off sick, the lowest-priced looks wait until tomorrow, and the department sees them a day late.

### Who may see a document {#who-sees}

Personnel and legal documents hold private things. A clerk sees what sorting needs, and no more. The record keeps the versions, chances, the page behind each score and who ticked. A correction is a new entry, never an edit, and records are kept as long as the documents they describe.

### A large language model for the doubtful ones {#big-model}

A large language model could read the clerks' queue first and suggest folders. Its work per page is far more than the encoder's, but small against a clerk's two minutes. It has its own window, so long documents are still read in pieces. It's judged by the same audit and the same written rule, and its instructions are versioned like a model.

### Years of one-folder history {#old-history}

An old row is a yes for its folder, and unknown for every other. It can seed the rare folders and the department outputs. Folders renamed or split since need mapping by hand. It never tests anything, since nobody checked it.
