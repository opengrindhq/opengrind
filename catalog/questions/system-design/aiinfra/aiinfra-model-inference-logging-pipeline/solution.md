## The question {#question}

A company runs machine learning models that answer its customers all day. Design a pipeline that records every prediction they make: the inputs, the answer, the model's version and the time it took. People use these records to explain one answer, or to study millions. Recording must never slow a prediction down or break it.

{{figure: question}}

We'll follow one prediction. Quillmarket is a large online shop. At 14:07 on 3 March, Hesper asks to pay for a bicycle in parts. A model called Credit says no.

On 9 June she asks why. Osric looks after Credit, and has only the *request id* from her refusal, the name her request was given that day.

He has two questions. What did the model see? And how many others were refused the same way?

Her record had a hard trip. The machine that answered her, Server 88, had just lost its link to the main site, where records are kept.

On the same machines runs Damage, a model that reads photos of broken goods. Corwin, on the Repairs team, looks after it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many predictions, from how many models? | About {{avg_preds}} on average and {{peak_preds}} at the peak, from {{models}} on {{machines}}. A machine runs several models. |
| What does one prediction carry? | About {{inputs_count}}, numbers and categories, {{input_bytes}} in all. And {{heavy_pct}} of predictions also carry a photo or a long text, {{heavy_bytes}} on average. |
| How much may recording add to a prediction? | Nothing anyone can measure. All but one in a hundred take {{predict_ms}} or less today. And it must never make a prediction fail. |
| Is a sample enough? | No. People ask about single decisions. If something has to give, say what, and how much was lost. |
| Who reads the records, and for how long? | A year. Owners look up one prediction by its request id. Analysts ask about a few inputs over months. Each team reads only its own models, and we have to be able to show it. |
| How fast must one be found? | In under a second, from a quarter of an hour after it was made. |
| Which inputs are sensitive, and what does deleting a person mean? | Account numbers, incomes, photos and typed text. Within a month of a request, nobody may be able to read them or tie them to that person. |
| May we change the model servers? | You may add a small library. Each machine has {{disk_bytes}} of its own disk to spare. |

A few words first. The **front door** is the first server that a request reaches. It gives each request its request id, which starts with the date and time.

A model's **inputs** are the values it's given, such as a number of orders. Each version of a model comes with a **schema**, the written list of its inputs.

So we build a pipeline that does six things:

- Record every prediction, with the inputs as the model saw them.
- Never slow or fail a prediction.
- Find one by its request id, and answer questions about a few inputs over months.
- Protect personal fields everywhere, and delete a person on request.
- Say how much was lost, for which model, and when.
- Let each team read only its own models' records, and show that this holds.

How well? Even a whole day without storage leaves a record of every prediction. One prediction is found in under a second, a year later. And each team sees the bill for its own models.

We leave out noticing that a model has gone wrong. Another system does that, and may read these records. We also leave out what happened later, such as whether Hesper paid.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{peak_preds}} at the peak.** Nothing may be done across the network for one prediction at a time.

**{{predict_ms}} for a prediction.** Recording has to hide inside this. Even one trip across the network would show.

**{{whole_record}} for an average record.** It sets how long a disk lasts, and what a year costs. Few predictions carry a photo, yet spread over all of them, photos weigh more than everything else together.

{{figure: weight}}

**{{year_preds}} in a year.** That's what we search when Osric asks for one.

{{all-numbers}}

## Step 1: Record what the model saw {#record}

In June, Osric looks up Hesper's profile. It says that she has been a customer for 75 months, with 33 orders. Nothing there explains a no.

{{figure: two-dates@june}}

> Think first: Osric wants to know in June what the model saw in March. Where, and when, do we write that down?

Write it down inside the model server, the moment the answer is made. Four things exist together only there: the exact inputs, the model's version, its answer, and the time it took. Together they are the record.

An input is also called a feature. So this is **feature logging**: saving the inputs exactly as the model was given them, when it answered.

{{figure: two-dates}}

Why does the record say 0 months? Her orders, her income and her account number came with the request. Her months as a customer didn't. Server 88 had to fetch those from the profile service, on the main site. It couldn't reach it, so it filled in a 0.

No other system knows that.

| Option | Verdict |
|---|---|
| Save the request, and look the inputs up when somebody asks | Breaks: the profile has changed since, and it never showed the 0 |
| Record at the front door, which sees every request and answer | Breaks: it sees what the shopper sent, not what the server fetched or filled in |
| Record inside the model server | Our pick |

The simplest design writes each record as a small file, named by its request id. It goes to a *file store*, cheap shared storage for files, such as S3.

The cost is that every input is copied again. A record is far bigger than the answer it explains, {{whole_record}} on average. And writing the file is a trip across the network, while Hesper waits for her answer.

## Step 2: Hand the record over without waiting {#hand-over}

One write to the file store takes about {{trip_ms}}. A whole prediction takes at most {{predict_ms}}, for all but one in a hundred. So recording more than doubles the wait. And when the store stops for two seconds, so does every prediction.

{{figure: threads@one}}

> Think first: The model has its answer. What may the thread that serves Hesper do for the record, and what must it never do?

A *thread* is one line of work inside a program. The thread that answers Hesper does just one thing for the record. It copies it into a **bounded buffer**, a fixed piece of memory set aside when the server starts. Then it moves on.

A second thread works in the background. It takes records from the buffer, packs {{batch_s}} of them into a *batch*, and sends the batch as one file. It gives way to the model when the machine is busy.

{{figure: threads}}

The copy takes about {{handoff_us}} for an average record. A prediction takes {{wait_ratio}} that, so nobody can measure the difference. A photo takes a few times longer to copy, and still can't be seen.

What if the buffer is full? Then the thread adds one to a count, and moves on without copying. It never waits for room. A full buffer means that the sending is stuck, and waiting would pass that on to shoppers.

| Option | Verdict |
|---|---|
| Send without waiting for a reply | Breaks: something must still hold the bytes while the network is slow. With no limit, that eats the server's memory |
| A buffer, and wait for room when it's full | Breaks: once the store is away for longer than the buffer lasts, every shopper waits |
| A buffer, and count what doesn't fit | Our pick |

This code is a small library inside every model server. We'll call it the *recorder*.

The cost is that records sit in memory for a few seconds. If the program crashes, those are gone. And what doesn't fit is lost, which is about to matter.

## Step 3: Wait out an outage on the machine's own disk {#disk}

At 14:00, Server 88 loses its link to the main site. Shoppers still reach it, since the front door is on its own site. At the peak its buffer holds {{buffer_s}} of records. Hesper's is made at 14:07, long after it filled up.

{{figure: cut-off@memory}}

> Think first: Server 88 can't reach the store for an hour and a half. Where is Hesper's record at 14:30?

Give records a second place to wait, one that lasts for hours. The background thread now writes each batch to the machine's own disk. Batches that wait on a disk to be sent are called a **spool**.

A third thread, the sender, reads the batches, oldest first, and sends them on. It deletes a batch only when the other side says it has it. While the link is down, batches pile up. When it's back, the sender works through them.

{{figure: cut-off}}

So Hesper's record goes into the buffer at 14:07, and a few seconds later into a batch on the disk. The batch stays there. At 15:30 the link returns, and at 15:31 her batch is sent.

| Option | Verdict |
|---|---|
| A bigger buffer | Breaks: an hour and a half of records is {{cut_off_bytes}} of memory that the models need, and a crash loses it all |
| Delete a batch as soon as it's sent | Breaks: a batch lost on the way is then gone from both ends |
| Keep batches on disk until the other side has them | Our pick |

The buffer now covers only a slow moment of the disk. And a crash of the program loses only what was still in memory.

The cost is {{disk_bytes}} of disk on every machine. If a disk dies, the batches on it die too. And records may now reach the store hours after they were made.

How long does the disk last? At the peak, {{whole_h}}. That covers this cut, but not a bad day. What fills it so fast?

## Step 4: Keep the big inputs by a rule {#big-inputs}

Only {{heavy_pct}} of predictions carry a photo or a long text. Yet those are {{heavy_part}} of the bytes on the disk, and of the bill for a year.

Take one. A customer sends Repairs a photo of a cracked lamp. Corwin's Damage model reads it.

{{figure: photo@whole}}

> Think first: A few predictions carry most of the bytes. What do we keep of a photo?

Give each version of a model a rule for its big inputs, and write the rule in its schema. Of every photo, we keep three small things:

- its size;
- a *fingerprint*, a short code worked out from its bytes, which tells whether two photos are the same;
- a small version of the photo, about {{cut_bytes}}. For a long text, it's the start of the text.

And {{keep_pct}} of them are also kept whole. This is **payload sampling**: keeping only some of the big inputs whole. A sum over the request id picks them, so the choice is fair, and anyone can repeat it.

{{figure: photo}}

The background thread applies the rule before anything reaches the disk. The average record there falls from {{whole_packed}} to {{cut_packed}}. So the disk lasts {{cut_h}} at the peak. Ordinary inputs are always kept in full.

| Option | Verdict |
|---|---|
| Keep every photo whole | Works at a cost: {{bill_whole}} in place of {{bill_cut}} for a year of records, and the disk fills over three times as fast |
| Keep only a link to the product's own copy | Works at a cost: free, but the product may delete the photo before anyone asks |
| A small version of all, and a few whole | Our pick |

The cost is that most photos can never be fed to the model again just as they were. So each team chooses its own rule. A team that must keep every photo says so in its schema, and pays for it.

But {{cut_h}} isn't forever, and an outage can last longer.

## Step 5: Give up inputs before records, and count it {#give-up}

Suppose the store is away for a whole day. At the peak the disk is full after {{cut_h}}. From then on whole predictions vanish, and nothing says so.

> Think first: The store is down all day, and the disk is nearly full. What do you give up first?

Decide it in advance. Giving up the less important things when there isn't room for all is **load shedding**. We do it in this order:

1. While there's room, keep records with their inputs.
2. When only {{reserve_pct}} of the disk is left, keep records without inputs: the ids, version, answer and time.
3. When that's full too, drop whole records. Never a prediction.

A record without inputs is tiny. So the last part of the disk outlasts all the rest. Whole records last {{full_h}}, and small ones {{slim_h}} more. That makes {{covered_h}} at the peak with a record of every prediction.

{{figure: long-day}}

Every loss is added to a count, by model, version and minute. The counts are tiny, so there is always room kept for them, and they're sent first. So a gap in the records comes with a number beside it.

One model could still take all the room. So each gets its own share of the buffer and of the disk, counted in bytes. A burst of photos then costs Damage its inputs before it costs Credit any.

| Option | Verdict |
|---|---|
| Delete the oldest records to make room | Works at a cost: it keeps the newest, but each one deleted is a prediction with no record at all |
| Drop records at random | Breaks: a shopper who asks may have no record |
| Inputs first, then records, and count both | Our pick |

The cost falls on a long outage. Osric would learn that Hesper was refused, by which version, and that her inputs were given up. He couldn't learn why. On 3 March the disk never got that full, so her inputs are safe.

## Step 6: Gather each model's records into its own files {#gather}

At 15:31, Hesper's batch leaves Server 88. It holds every model on that machine, mixed together. {{machines}} send such a file every {{batch_s}}, which makes {{mixed_files}} a day. A question about Credit's March would open millions of them.

{{figure: piles@mixed}}

> Think first: Each machine's batch mixes every model it runs. How do Credit's records end up together?

Sort the records by model before they become files in the store. The senders now send to a *log*, such as Kafka. A log is a queue that keeps what it's given for a while, here a day. It keeps {{log_copies}}, on different machines.

The log is cut into parts. A record's model and request id decide which part it goes to. That's **partitioning**: splitting data into parts by a value each record holds. A busy model has several parts, and quiet ones share.

Then programs called *writers* read the parts. They collect each model's records, from all machines, into large files. The files are laid out by model, version and hour.

{{figure: piles}}

A sender may delete its batch once the log has it. And if a writer stops, the log still has the records. Another writer takes over from the place it had reached.

| Option | Verdict |
|---|---|
| Each machine writes a file for each of its models | Breaks: that's even more files, and each one is smaller |
| Let the small files land, and merge them later | Works at a cost: no log to run, but every record is written twice, and reading is slow until the merge is done |
| A log sorted by model, and writers behind it | Our pick |

The cost is one more system to run, with a day of records on its disks. And a record waits up to ten minutes for its file to close.

Credit's March is now in files of its own. But each file holds whole records, one after another, and Osric's second question needs very little of each.

## Step 7: Store each input as a column {#columns}

Osric asks how many people with more than 10 orders were refused with 0 months as a customer, in all of March. Hardly anyone can place that many orders in no time. So these are probably people the model saw wrongly.

For an average model, a month of records is {{month_rows}}. Stored one after another, all of it is read, for three values from each.

{{figure: four-rows@rows}}

> Think first: Osric's question needs two of the inputs and the answer, over a month. How should the files be laid out?

Turn each file on its side. A **columnar file** stores all the values of one column together, then all the values of the next. A query reads only the columns that it names.

{{figure: four-rows}}

Here are four of Credit's predictions from that hour. The months read 26, 0, 0, 0. The orders read 40, 31, 12, 0, and the answers yes, no, no, no. Osric reads these three lines and counts Hesper and Tarn: 2. Wells joined that day, so that 0 is true.

Values in one column are alike, so they also pack smaller. For an average model's month, three columns are {{month_columns}}. A *query engine*, a program that spreads one question over many files, reads just those:

```sql
SELECT count(*) FROM credit_predictions
WHERE month = 'March' AND answer = 'no'
  AND months_a_customer = 0 AND orders > 10
```

| Option | Verdict |
|---|---|
| Put the records in a database, and index those inputs | Breaks: the next question names two others, and an index on every input is larger than the records |
| Add machines to read faster | Works at a cost: every question pays for reading what it didn't ask about |
| One column after another | Our pick |

The cost is in the writers, which hold many records in memory before they can write a stretch of columns. And one whole record is now scattered, a value in each column.

The count is 2 only if every record is there once, in the right hour. Hesper's arrives at 15:31, and then again.

## Step 8: Stamp each record where it is made {#stamp}

At 15:31, Server 88 sends Hesper's batch, and the reply is lost. So at 15:32 it sends the batch again. If records are filed as they arrive, there are two Hespers in the hour from 15:00, and none in the hour from 14:00. Osric's count reads 3.

{{figure: two-copies@arrival}}

> Think first: The same batch arrives twice, an hour and a half late. How is Hesper stored once, and in which hour?

Let the record itself say which one it is, and when it was made. Then it doesn't matter when it arrives, or how often.

- *When it was made:* the request id starts with the time, and a writer files the record by that time.
- *Which one it is:* the recorder gives each record a number of its own when it copies it. The number is made of the machine, the moment the program started, and a count. So even a restart never gives one twice. We'll write Hesper's as 88-5120.

Why not use the request id for both? One request may be scored by two models, and those are two predictions.

Now a writer can do **deduplication**: spotting a second copy of a record, and skipping it. It remembers the numbers that came in during the last hour. Both copies reach the same writer, since the log sorts by model and request id.

{{figure: two-copies}}

The first copy goes into Credit's hour from 14:00, and the second is skipped. The count is 2 again.

A writer can crash halfway too. So it publishes its new files and its place in the log in one step, or not at all. The writer that takes over starts from that place. First it reads the last hour of the log again, only to learn the numbers.

| Option | Verdict |
|---|---|
| Send each batch exactly once | Breaks: when the reply is lost, Server 88 can't tell a batch that arrived from one that didn't |
| A number and a time on every record | Our pick |

The cost is that an hour is never quite closed. It can grow after somebody has read it. And a copy that comes more than an hour after the first gets past the writer. The next step catches it.

## Step 9: Keep one sorted list of ids for every ten minutes {#find}

Osric types in her request id. It starts with 3 March, 14:07. From 14:00 to 14:10, {{slot_preds}} were made across all models, in {{slot_bytes}} of files. He wants one, in under a second.

> Think first: Osric has one request id, and a year holds trillions. Where do you look?

The time in the id has already cut a year down to ten minutes. So we only need a way to search those.

When ten minutes are over, a program called the *index maker* reads the ids from their files. It sorts them into one list. Each entry says: request id, record number, file, row. This is a **sorted index**: a list in order, so any id can be found without reading all of it.

{{figure: ten-minutes@list}}

Osric asks a small service, the *lookup*. It takes four trips to the file store:

1. Read a short table at the end of the list. It says which block of the list can hold the id.
2. Read that block. It gives the file and the row.
3. Read a short table at the end of that file. It says where each column is.
4. Read the row's values, all at once.

That's about {{lookup_ms}}. The first list for 14:00 to 14:10 was made just after 14:10, so Hesper isn't in it. When a late record comes, it goes into a small extra list for the same ten minutes. The lookup knows which lists exist, and reads them side by side.

{{figure: ten-minutes}}

Hesper is in the extra list. Her row says: Credit, version 12, months 0, orders 31, no. That's why she was refused.

Sorting also puts any copies side by side. All but one are marked, and every reader skips the marked ones.

| Option | Verdict |
|---|---|
| Read the ids of all ten minutes | Works at a cost: {{slot_list}} for each question. Doing that in a second takes a crowd of machines for one person |
| A database entry for every id | Works at a cost: {{kv_bill}} in disk alone, more than the {{bill_columns}} for the records themselves |
| A sorted list for every ten minutes | Our pick: {{list_bill}} |

The cost is a wait. A prediction can't be looked up until its ten minutes are over and sorted, which takes up to a quarter of an hour.

Osric has his answer. He is also looking at Hesper's income and account number. So could anyone who can open the file.

## Step 10: Lock personal fields before they leave the process {#lock}

Hesper's income and account number lay readable on Server 88's disk for an hour and a half. Then they lay in the log, and now in the files. We promised to protect them everywhere they are written.

{{figure: labels@plain}}

> Think first: Her income is about to be written to a disk. What happens to it first, and which key is used?

Mark every input in the schema as *plain*, *personal* or *never keep*. A version with an unmarked input can't go live. The recorder acts on the marks, before anything touches the disk:

- Plain fields stay as they are.
- Personal ones are locked, which means encrypted: unreadable without a key. Photos, their fingerprints and typed text count as personal.
- *Never keep* means dropped, such as a card number. An input that isn't in the schema is dropped too, and counted.

Which key? The recorder makes one for itself each hour. So no prediction waits for a key, and a machine that is cut off can still lock.

But the main site has to open these fields later. So the recorder locks its hourly key too, in a way that only the *key service* can open. That's the one place where keys are looked after. The locked key travels with the batch.

This is **envelope encryption**: locking data with one key, and that key with another.

{{figure: labels}}

In Hesper's record, months, orders and the answer stay plain. Osric's two questions need nothing else. We have counted {{personal_bytes}} of personal fields at full size from the start, because locked bytes don't pack smaller.

| Option | Verdict |
|---|---|
| Replace each income with a hash, a code worked out from it | Breaks: there are few enough incomes to work out every code, and compare |
| Ask the key service to lock each record | Breaks: that's {{peak_preds}} at the peak, and Server 88 couldn't reach it at all |
| Let the file store encrypt its files | Works at a cost: it helps if a disk of the store is stolen. But it opens files for anyone who may read them, and never covered our machines or the log |
| Lock in the recorder, with its own hourly key | Our pick |

The cost is care. Somebody has to mark every input, and a wrong mark is a leak. Locked fields can't be searched or averaged. And the model server itself still sees everything while it answers.

So far, every key belongs to a machine. When Hesper asks to be deleted, no key is hers.

## Step 11: Delete a person by destroying a key {#forget}

In September, Hesper asks to be deleted. Her predictions lie across a year of files, {{year_store}} in all, a row here and a row there. Others ask every day.

{{figure: one-person@before}}

> Think first: Hesper asks to be deleted, and her rows are in files all over the year. What do you change?

Don't change the files. Give each person a key of their own, and destroy that.

A writer already handles every record, so it does the change of locks. The key service opens the machine's lock, and the writer locks each personal field again with that person's key. It asks for thousands of keys in one call, and no shopper waits for it.

Each row also holds a *key number*, which says whose key it is. Only the key service knows which person has which number. The number is itself locked, so it looks different on every row. Otherwise it would tie all of one person's rows together.

To delete Hesper, the key service destroys her key and her entry. Writers forget a key after ten minutes. From then on, her fields are noise in every file, and in every copy of it.

No file was touched. This is **crypto-shredding**: deleting data by destroying the only key that opens it.

{{figure: one-person}}

Machine keys must go too, or an old batch could still be opened. So those are destroyed after about a week. Go deeper counts when a deletion is really complete.

| Option | Verdict |
|---|---|
| Hide her rows from readers | Breaks: her income is still in the files, for anyone who reads them another way |
| Rewrite the files she is in | Works at a cost: fine for a few people a year. With many a day, the same large files are rewritten again and again |
| Rewrite everything once a month, without those who asked | Works at a cost: it reads the whole year each time, {{rewrite_rate}} without pause, from a store that charges for reading |
| A key for each person, destroyed on request | Our pick: keys for {{people}} are only {{keys_bytes}} |

After this, Osric's lookup still finds the record: Credit, version 12, months 0, orders 31, no. Income and account number read "deleted". His count for March stays 2.

Some predictions have no person, such as a search by a visitor who isn't signed in. Their typed text gets a key made for that model and day.

The cost is that the key service must never lose a key by accident. That would delete people who didn't ask. The request id stays in the row too. So the order system, which knows whose request it was, has to delete its side.

Now every team's records sit in one store. Corwin has no business reading Credit's.

## Step 12: Show that each team reads only its own {#readers}

Many teams share the store, the query engine and the lookup. A query by Corwin must never return a Credit record. Osric shouldn't browse incomes. And the company has to be able to show it.

> Think first: Corwin and Osric use the same query engine. How do you stop Corwin reading Credit's records, and how would you show it?

Lock each model's files with a key for that model. The query engine and the lookup must ask the key service for that key each time. They get it only if the person's team may read the model.

{{figure: who-reads@gate}}

So a wrong path or a mistaken query returns noise. Saved query results are kept by model as well, and checked again for each reader.

Personal fields have a second gate. They are opened one record at a time, by someone with that right, who gives a reason. Each opening adds a line to an **audit log**: a list of who opened what, when and why, which its readers can't change. To check Hesper's income in June, Osric gives her complaint as the reason.

To show that it works, put made-up shoppers into every model's records, each with a marker. Once an hour, a test asks for them as every other team. A marker that comes back raises an alarm. Reports leave these shoppers out, so no count changes.

{{figure: who-reads}}

| Option | Verdict |
|---|---|
| Trust each team to read only its own files | Breaks: one wrong setting opens everything, and nobody would notice |
| A folder for each team, with permissions | Works at a cost: a good first wall. But the query engine reads every folder, so a mistake there crosses it unseen |
| A pipeline and a store for each team | Works at a cost: right for a team that the law keeps apart. For {{models}}, most would sit nearly idle |
| A key for each model, and a test that keeps trying | Our pick |

The cost is that every read needs the key service, so it has to be up. And the test tries only the paths that somebody thought of. So the keys are what prevent a leak. The test may tell us when they have failed.

## The final design {#final}

{{figure: map@final}}

This is what we keep.

{{figure: kept}}

First, Marlo's prediction, on an ordinary day, on Server 12.

{{figure: flow-keep}}

And Osric's lookup, months later.

{{figure: flow-find}}

## In the interview {#interview}

Spend the first half inside one model server. That's where a prediction can be hurt, and where a record can be lost. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: volume, what a record carries, who reads it, what deleting means |
| 11 | Steps 1 to 3: what to record, the buffer, the disk |
| 8 | Steps 4 and 5: photos by a rule, and what goes first when the disk fills |
| 12 | Steps 6 to 9: files for each model, columns, copies, finding one id |
| 9 | Steps 10 to 12: locking, deleting a person, showing who can read |

Say early what happens when the buffer is full, and when the disk is. Many people say "we send it in the background", and stop there.

Expect pushes on the bill, on late records, on one greedy model, and on when a deletion is complete. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We followed one record from March until it could answer a question in June.

1. A profile that has changed: record the inputs in the model server, as the model saw them.
2. A slow write: copy into a buffer and move on, and never wait for room.
3. A machine cut off: keep batches on its own disk until the other side has them.
4. Photos that fill the disk: a small version of all, and a few whole.
5. A disk that fills anyway: give up inputs first, then records, and count both.
6. Batches that mix models: a log sorted by model, and writers that build large files.
7. A question about three columns: files that store one column after another.
8. A batch that comes late and twice: a time and a number on each record.
9. One id among trillions: a sorted list for each ten minutes.
10. An income on a disk: lock it before it leaves the process.
11. A person to delete: destroy that person's key, and leave the files.
12. Teams that share a store: a key for each model, and a test that keeps trying.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These are the pushes that come after the core.

### What a year of records costs {#year-bill}

Three things are stored: the records, the sorted lists, and a day of records in the log. Together they come to {{month_bill}}. For an average model that's {{model_bill}}, and a million predictions cost {{million_bill}}.

{{figure: bill}}

The first {{first_days}} of records sit in the ordinary file store, and the rest of the year in a cheaper one that charges for reading. The sum leaves out the machines: the writers, the query engine and the key service. It also leaves out charges for each request and read, and the disk on every model server.

What if the bill must halve? First ask each team how long it needs its records, then tighten its rule for photos. Dropping records comes last. Each team sees its own line, so it can choose.

### One greedy model, and every machine back at once {#bursts}

If every prediction on a machine carried a photo, the buffer would fill in {{photo_buffer_s}}. So each model has a share of the buffer and of the disk, in bytes, set from what it usually writes. Unused room is lent out, and the borrower gives it back first.

{{figure: shares}}

On a machine where every prediction carries a photo, whole records last only {{photo_h}}. Then the small records last {{slim_h}} more. So a day still leaves a record of everything, but only just.

When one machine comes back, it sends oldest first, and the log hardly notices. After an outage everywhere, thousands come back at once, and the log gives each one a pace. A machine held to a pace sends new batches first, so today's lookups work, and old ones with what is left.

The log and the writers can take in {{write_room}} the average flow. New records use a third of that, so each hour away takes about {{drain_min}} to work off. It's quicker if inputs were given up.

### When a record comes after its list {#after-the-list}

Hesper's record came 80 minutes after its list was made. Such records are gathered into an extra list every few minutes, and an old ten minutes may have several. At night, a job folds them into the main list.

The job publishes the new list in one step, but only if nothing changed since it began. If something did, it starts again. A lookup that is already running keeps reading the old lists, which are deleted a day later.

A late copy may already be in the main list. The index maker checks the record number there, and marks the copy as one to skip.

A writer may also be paused, replaced, and then wake up. Now two of them think they own one part of the log. Each takeover gets a higher number, and publishing with a lower one is refused.

### When a deletion is really complete {#fully-gone}

Hesper's key is gone within minutes. But two kinds of copies can still open her fields.

{{figure: gone-by}}

One is a batch under a machine's key. It may wait for five days on a disk, after which it's counted as lost, and for one more in the log. Machine keys can be opened for seven days, so nothing outlives them.

The other is a backup of the key service, kept for 14 days. After a restore, the list of deletions is run again before anything is served.

So everything is gone after about two weeks, well inside the month.

A late record can still arrive for someone who was deleted. The key service answers "destroyed", and the writer drops the personal fields. If Hesper signs up again, she gets a new key, and nothing old opens with it.

Some records must be kept by law. Those use a second key for each person, which outlives the first. The answer to a deletion then says what is held, and until when.

### Counting people without naming them {#by-person}

An analyst asks how many different people were refused, not how many times. The plain fields can't say. That's on purpose: a plain code for each person would tie a year of their rows together.

So each row also holds a stand-in for the account number, made with that person's key and kept among the locked fields. A counting job with a right of its own opens the stand-ins and counts them. It gives back only the count. People who were deleted drop out of it.

What if someone complains and has no request id? The order system usually has it. If not, the key service can run a slow job over that month's key numbers, and it leaves a line in the audit log.

An analyst may need incomes too. The recorder can keep a wide band in plain beside the locked income. A narrow band, with a few other plain fields, would point to one person.

### When a new version has other inputs {#new-version}

Files are kept by version, so each has the columns of its own schema. An added input is a new column, and a dropped one ends.

The danger is an input that keeps its name and changes its meaning, such as an income that was yearly and is now monthly. So each input has an id in the schema. A new meaning gets a new id, and a query across versions goes by id.

Teams also feed old records to a new version, to compare. For photos, that works only for those kept whole.

### Half a million predictions at once {#many-ids}

A team wants the inputs behind every complaint of a day, half a million request ids. That many single lookups would crowd out Osric's. So group the ids by their ten minutes. For each group, read the list once, in order, and pick out the matches. Then read only those stretches of the files. This runs as a batch job in the query engine, with a limit on the bytes that it may read. It gets plain fields only.

### When a part of the pipeline stops {#lost-parts}

| What stops | What happens |
|---|---|
| The log | Batches wait on the machines' disks. Nothing is lost for hours, then inputs go first |
| A writer | Another takes over from the last published place. Files come a little later |
| The file store | Writers stop, and the log keeps a day. After that, batches wait on the disks |
| The index maker | New predictions can't be looked up yet. Counting still works |
| The key service | Nothing can be read, and writers wait. Recording goes on, since each recorder has its own key |

A dead machine takes its unsent batches with it, and its counts too. But each server also reports every minute how many predictions it served. Compare that with the records that arrived from it, and the difference is what was lost.

Watch three things: how full the disks are, the age of the oldest batch not yet sent, and losses by model.
