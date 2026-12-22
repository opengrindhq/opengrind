## The question {#question}

Design an internal assistant that answers staff questions about policies, contracts and products. Its answers must come from the company's own documents. It should say it doesn't know before it makes something up, and tell staff when to double-check. And the team must know how often a wrong answer slips through.

{{figure: question}}

We'll follow one question. Corrowby makes water pumps, and Orla looks after its customers. One of them, Fennmark Dairies, calls: its P40 pump has failed.

Orla asks the assistant: "Fennmark's P40 has failed. How fast must we be there, and what do we owe them if we're late?"

Four passages from Corrowby's documents matter here. We'll use their numbers all the way through.

- **[1] Fennmark contract, late repairs:** "An engineer attends within 2 working days. For each further working day, Corrowby credits 5% of the monthly fee, up to 20%."
- **[2] Fennmark contract, parts:** "Worn seals are replaced free if the pump has had its yearly service."
- **[3] P40 product sheet:** "A seal change takes about 3 hours on site."
- **[4] P60 product sheet:** "It can run at half speed during a repair."

The assistant's draft will read well, with a source after every sentence. Four of the six things it says will be wrong. We chose a bad draft on purpose, and we'll run every check on it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Who asks, and about what? | Our own staff, about {{questions_per_day}}. Policies, contracts, and what our products do. |
| What counts as a wrong answer? | Anything our documents don't say. Even if it happens to be true, staff will act on it as if the company had said it. |
| How many can you live with? | When we show an answer with no warning, at most {{target_rate}} of them may hold something our documents don't say. That goes for contracts by themselves too: a mistake there costs most. |
| May it refuse to answer? | Yes, when nothing supports an answer. But if it refuses often, nobody will use it. |
| Who finds the documents? | The company search, run by another team. It returns the best {{prompt_passages}}, each with its title, date and owner, and only ones this person may read. Assume it is good. |
| How long will people wait? | Up to {{wait_target_s}} for the whole answer. They would rather wait than read something that is taken back. |
| Who can say whether an answer was right? | The teams that own the documents. Together they can give about one person's working time. |
| Which models? | A large and a small one, hosted, paid by the token. A token is a piece of a word. |

So we build the part between the search and the reader. It writes an answer from the passages and checks it. It shows what holds up, and says so when nothing does. Then it measures itself.

How well? At most {{target_rate}} of the answers shown with no warning may hold something unsupported, and at most {{target_rate}} of the contract answers alone. And checking an answer should cost less than writing it.

We leave out finding and ranking the documents, and who may read them: the company search does that. Acting on an answer, such as sending the email, is out too. So are long conversations.

## The numbers that matter {#numbers}

Four numbers shape this design.

**We expect about {{wrong_day}}.** That's our guess until people have counted. It's far too many to read by hand, so machines check every answer and people read a sample.

**At most {{target_rate}} may be wrong, unwarned.** The promise is a rate, so somebody has to measure it. It also decides which answers carry a warning.

**The large model could check every statement for {{judge_all_cents}} an answer.** That's more than writing the answer costs. So it reads only the doubtful ones.

**People wait up to {{wait_target_s}}.** That's long enough to write a short answer and check all of it. So nothing unchecked needs to be shown.

{{all-numbers}}

## Step 1: Write from our own documents {#documents}

Orla needs to know what Corrowby owes Fennmark. A language model alone has never read that contract. It writes from what it read in training, so it answers with what such contracts usually say.

> Think first: The model has never read Fennmark's contract. What do we change so that it can answer from it?

Give it the text. The answer service, our own program, takes Orla's question to the company search. The search returns the best {{prompt_passages}} that Orla may read. A passage is a short piece of a document, with its title.

The service puts the passages in the prompt, which is the text we send the model. The instructions say what to do with them:

```text
Answer only from the passages below. Keep it short.
After each sentence, put the number of the passage it came from, like [1].
If the passages don't answer the question, say so.
```

This is **grounding**: having the model write only from text we hand it, and mark where each sentence came from.

{{figure: two-drafts}}

Alone, the model says 24 hours and 10% a day. No document of ours says that. With the passages, it writes about this contract and this pump, and each sentence has a source mark.

Could we train the model on our documents instead? It still couldn't show which document a sentence came from. And it would need training again for every new contract.

What about turning the temperature down? That's the setting for how freely the model picks its words. Low, it gives its likeliest answer each time. Here the likeliest answer is still about contracts in general.

Every passage is paid for on every question. Writing one answer costs about {{write_cents}}.

The draft names the right customer and cites a source each time. Is each sentence what the source says?

## Step 2: Name the ways a sentence is wrong {#kinds}

Orla copies the draft into an email. Before she sends it, Devi Marlow, who owns the Fennmark contract, reads it beside the documents. Devi stops at "up to 25%", where the contract says 20%. Then Devi finds three more.

> Think first: The draft cites a source after every sentence. In what different ways can such a sentence still be wrong?

Before we build a check, let's look at what it has to catch. A **hallucination** here is a statement that our documents don't support, even when it's true by luck. Devi's four are of four kinds.

{{figure: four-wrongs}}

- **Changed.** The source says something else: 20%, not 25%.
- **Stretched.** The source says it with a condition, and the draft dropped the condition.
- **Misplaced.** The source says it about something else: the P60, not the P40.
- **Made up.** No source says it at all.

Two statements are right: 2 working days, and 5% a day.

All four wrong ones cite a real passage, so checking that the source exists finds nothing. Asking the model how sure it is doesn't help much either. It wrote 25% in the same voice as 20%. Whatever it misread while writing, it's likely to misread again while rating.

Each kind hides differently, so expect a different check for each.

Can people just read every answer, as Devi did? Most drafts have nothing wrong. Our guess, until people count them in step 10, is {{wrong_per_hundred}} in every hundred drafts. That's {{wrong_day}}.

Reading one answer beside its sources takes about {{review_min}}. Reading them all would take {{hand_hours}}. So people read a sample, and machines do the rest.

Devi marked one sentence half right: 5% a day is correct, and 25% isn't. What should a check say about a sentence like that?

## Step 3: Cut sentences into single claims {#split}

"Each further working day costs us 5% of the monthly fee, up to 25%." One half is right and the other is wrong. One verdict on the whole sentence either lets 25% through or throws 5% away.

{{figure: half-right@sentence}}

> Think first: One sentence holds a right fact and a wrong one. What is the unit you check?

Check the smallest thing that can be true or false alone. That's an **atomic claim**: one statement of one fact.

A small, cheap model does the cutting. It reads the question and the draft, and cuts each sentence into claims. It also rewrites each claim so that it makes sense by itself.

"It can run at half speed until then" becomes "Fennmark's P40 can run at half speed until the engineer comes". Each claim keeps its sentence's source mark. And the model marks which part of the question the claim answers, if any.

{{figure: half-right}}

So five sentences become six claims.

A model did the cutting, so code checks the cut. Every figure and name in the sentence must still be in one of its claims. If one is missing, the sentence is cut again, once. After that it isn't shown.

Couldn't we give the whole answer one score? One wrong figure among mostly right words barely moves it. And Orla wouldn't know which part to doubt.

The cut can still lose something in plain words, such as "even at weekends", and code can't see that. Step 9 will count how often such things get through.

Now we have six claims, each tied to a passage. Nobody has compared any of them with it yet.

## Step 4: Let code compare figures and names {#exact}

The claim says up to 25%. The contract says up to 20%. We asked the small model whether the contract says so, and it gave a 0.93 chance that it does. Same subject, same shape, nearly the same words.

> Think first: The claim says 25% and the passage says 20%. Who should compare them?

Figures have one right answer, so code compares them. First it writes each figure in one form: the value, the unit, and the words that bound it, such as "up to" or "within". This is **number normalisation**.

Then it looks for the claim's figure in every passage. A passage without it is ruled out: it can't back this claim. If all of them are ruled out, the claim fails.

Why passage by passage? Suppose a price list among them says "up to 25%", about bulk orders. Then only the price list could back our claim, and it says nothing about late repairs.

Names work the same way. Code has the company's lists of products and customers. The half-speed claim is about the P40, and its passage is the P60's sheet. So that passage is ruled out too.

{{figure: same-form}}

"25%, at most" is in no passage, so that claim fails. The half-speed claim hasn't failed yet. It has lost one passage, and another might still say it.

Why not ask a bigger model to compare the figures? It's right far more often, and still not always. Code is right every time on the figures it can read, and costs almost nothing.

The rules need care. "Two" and "2" are the same. "A month" and "30 days" aren't, in a contract, so code never converts one into the other.

A figure can also be in the passage and belong to something else. "The repair is finished within 2 working days" would pass. The contract does say 2 working days, but for the engineer's visit. The next check has to catch that one.

Two claims are left with nothing for code to compare: seals are free, and a loan pump is free.

## Step 5: Ask if any passage backs the claim {#backing}

"We lend them a pump meanwhile, free [1]." It has no figure in it, and it cites a real passage. That passage is about late repairs, and never mentions a loan.

> Think first: The loan pump cites a real passage and has no figure in it. How do we find out that no document says it?

We ask about meaning, one claim and one passage at a time. The question for the small model is always the same: if this passage is true, must the claim be true? That relation is called **entailment**.

The model answers yes, no, or "says otherwise". Its score is the chance it gave to "yes", from 0 to 1. A hosted model can return that chance with its answer.

We read each claim against every passage in the prompt. The writer sometimes cites the wrong one, and a right claim mustn't fail for that. The best score counts, and that passage becomes the claim's source.

A passage that code ruled out can't back the claim, whatever it scores. It can still say otherwise.

{{figure: best-match}}

The scores give three results:

- **From 0.90, backed.** The 2 working days and the 5% a day.
- **Under 0.20, nothing backs it.** The loan pump's best is 0.04. Half speed, with the P60's sheet ruled out, reaches only 0.06.
- **In between, doubtful.** Free seals got 0.71 on the parts passage. A claim is also doubtful, whatever its score, when any passage says otherwise.

That's at most {{pairs}} for one answer, all read side by side. The small model is cheap: with the cutting, it comes to {{score_cents}}, less than writing the answer.

Could we compare meanings with embeddings, lists of numbers that are close for similar texts? Close only means the same subject. "We lend a pump" and "we never lend a pump" sit side by side.

Two warnings. The score isn't the chance of being right, and both bars are guesses until we test them. And if the only passage we have is out of date, the claim still passes; "Go deeper" takes that up.

Free seals scored 0.71. Is it backed or not?

## Step 6: Send the doubtful ones to a second reader {#quote}

"Worn seals are replaced free" scored 0.71. The passage uses the same words, and then goes on: "if the pump has had its yearly service". The small model noticed something, and couldn't say what.

> Think first: A claim scored 0.71. Who decides, and how do we know that the decision rests on something real?

| Option | Verdict |
|---|---|
| The small model alone, with one bar | Breaks: set the bar under 0.71 and free seals gets out; set it over, and many right claims in unusual words go too |
| The large model on every claim | Works at a cost: it reads well, and costs {{judge_all_cents}} an answer, more than the {{write_cents}} of writing it |
| The large model on the doubtful claims only | Our pick |

A large model that grades another model's text is called an **LLM judge**. Ours gets the claim, its best passage, and any passage that says otherwise, in a fresh call. It never sees the conversation that wrote the draft, so it has nothing to defend.

It must answer backed or not backed. And it must copy the words it relied on, with any condition in them. Code then looks for those words in the passage, letter for letter. If they aren't there, the claim counts as not backed. When code quotes them to Orla, it takes the whole sentence, in case the judge left a condition out.

{{figure: dropped-condition}}

The judge copies the whole sentence, condition included. Its verdict: not backed as written, since the claim leaves the condition out.

A claim that failed on a figure goes to the judge too, with the passage it cites. There the judge only copies what the passage does say: "up to 20%". And if two passages disagree, it copies the words of both, and we show both.

About {{judge_share}} of claims go to the judge, so checking one answer costs {{check_cents}} in all. The small model settles the rest.

The copied words stop the judge from inventing support. They don't stop it from misreading a real passage. And a wrong claim that the small model scores over 0.90 never reaches it.

We know which claims failed. But the draft is still on Orla's screen, 25% included.

## Step 7: Show only what passed {#hold}

So far the draft appears word by word as the model writes it. By the time "up to 25%" is marked wrong, Orla has pasted it into her email.

> Think first: Two claims passed and four failed. What does Orla see, and when?

| Option | Verdict |
|---|---|
| Stream the draft, and mark bad claims later | Breaks: people act on what they read first, and the mark comes seconds after the copy |
| Show one checked sentence at a time | Works at a cost: the first words come sooner, but a later claim may show that the first needed a warning, and it's already read |
| Check it all, then show it | Our pick |

We hold the draft back until every claim has a result. A check that stands between the model and the reader is an **output guardrail**. Meanwhile the page lists the passages found, so the wait isn't empty.

Then code builds the reply, by three rules:

- A sentence whose claims all passed is shown as written. If only some passed, those claims are shown one by one.
- Where a passage says something else, or adds a condition, its sentence is quoted in the claim's place.
- Where no passage says it, the claim goes. A line names its subject: nothing found on a loan pump.

{{figure: what-orla-sees}}

No model writes at this stage, so nothing new can be made up. We could ask the model to rewrite the answer without the bad claims. It would read better. But it would be a new draft, to be checked all over again.

Is there time? Each sentence is checked while later ones are still being written, so only the last one adds to the wait. An average answer takes {{reply_s}}, and one {{longest_times}} as long still fits in {{wait_target_s}}.

We cap a draft at that length, and one that hits the cap says it was cut short. At {{wait_target_s}} the reply goes out anyway. A claim whose check hasn't finished counts as not backed.

Taking a claim out can take a needed warning with it. So a reply with anything taken out says so at the top. That line only says that something was removed. It says nothing about whether the rest is right.

Every claim on the screen now has a passage behind it. What if none of them answers the question?

## Step 8: Say so when the documents are silent {#silent}

Orla asks next: "Can we lend Fennmark a pump while theirs is repaired?" No document says. The search still returns its nearest passages, and the draft tells her about working days and seals. Every claim passes, and her question isn't answered.

> Think first: No document mentions a loan pump. How does the system find that out, and what does it say?

We already tell the model to say so when the passages don't answer. It often listens. But with several passages in front of it, it tends to use them.

So we test it ourselves. Declining to answer when nothing supports an answer is called **abstention**, and it happens at two points.

**Before writing.** The small model scores each passage on a new question: does this answer what she asked? If the best score is under a bar, no draft is written.

**After checking.** Each part of her question needs a passed claim, or a quoted passage, that answers it. A part without one is named as not found.

{{figure: loan-pump}}

"I don't know" alone would leave Orla no further. So the reply says what we looked for, lists the closest documents, and names who owns them. She asks Devi, who knows.

Where does the first bar go? Too low, and answers about something else go out. Too high, and it refuses questions it could answer, until staff stop asking.

So we try it on questions whose answer we know. The document owners go through {{test_questions}} that staff really asked, and mark which passage answers each, or that none does. We pick them so that for 200, none does. On a normal day such questions are far rarer.

{{figure: three-bars}}

We take 0.50. It still refuses 24 of 800 that it could have answered, 3 in every hundred. And 6 of the 200 get past it. The test after checking is there for those. We chose the bar on these same questions, so a fresh set has to confirm it.

The two bars on a claim's score, 0.90 and 0.20, are still guesses. And nobody has tested the checks. How many wrong claims get through?

## Step 9: Test on wrong claims we planted {#planted}

Someone proposes a cheaper small model. On Orla's draft it does just as well. But six claims can't tell us how many wrong ones it would let through in a day.

> Think first: How do we find out how many wrong claims the checks miss, before staff meet them?

Test on cases whose right result we know. Such a collection is called a **golden set**. The marked questions of the last step are its first part.

To test the checks we need many wrong claims, and real ones are rare. So we make them. We take a right claim and spoil one thing in it.

{{figure: spoiled@kinds}}

A person looks over each one. It goes in as a sentence, so the cut is tested too. We plant {{planted}}, and mix in as many right ones. Then we count two mistakes: wrong claims let through, and right claims stopped.

Before that, we set the two bars. We tried several places for each on a few hundred other claims, and kept 0.90 and 0.20. So these counts are fresh.

{{figure: spoiled}}

The checks miss {{miss_rate}} of the wrong ones. Dropped conditions are the weak spot, with 70 of the 100 misses.

Here's a change to try. When the passage has an "if", an "unless" or a time limit, and the claim doesn't, send it to the judge, whatever its score. That could be one claim in five, so checking would cost {{trial_cents}}, about as much as writing.

It isn't in our design yet. The set will say whether it's worth the price.

The other mistake: we mixed in as many right claims, and {{right_stopped}} of those were stopped. That sounds tiny. But an answer has about six claims, so {{loses_right}} of answers lose something right.

What does the miss rate mean for staff? In step 2 we guessed {{wrong_per_hundred}} in a hundred drafts. Miss {{miss_rate}} of those, and {{predicted_rate}} of answers go out wrong. That's if real errors come in the same four equal parts.

The miss rate is known to within {{miss_margin}} either way. So the prediction is just under our {{target_rate}}, and its range, {{predicted_low}} to {{predicted_high}}, reaches a little over. With more dropped conditions in the mix, it would be worse.

Could the large model just grade a thousand answers instead? The judge is part of what we're testing. It would pass again the claims it already passed.

From now on, every change to a model, a prompt or a bar runs on the whole set first, beside the current design. The set takes people about two months to build, before the audits start. When a document changes, its questions are replaced.

But we planted the kinds of error we had thought of. Real drafts may go wrong in ways we haven't.

## Step 10: Have people read a sample of real answers {#audit}

The test predicts {{predicted_rate}} wrong. The promise is about real answers, though, and nobody reports a wrong one they didn't notice. A thumbs-down button finds the annoying answers, not the ones that sound right. Someone has to go and look.

> Think first: The tests look good. How do we learn the rate on the answers that staff really get?

Every answer is saved in an answer log, with its claims, its passages and what each check said. Each month we draw answers from it at random. The documents' owners read each claim beside its source.

How many? If one answer in a hundred is wrong, reading a hundred could easily show none, or two. That can't tell a kept promise from a broken one. So we read 2,000.

And which? Contracts are only {{contract_share}} of answers, and a mistake there costs most. So we draw {{contract_read}} about contracts and {{other_read}} about everything else. An answer that uses any contract passage counts as a contract answer. Drawing from each group separately is a **stratified sample**.

{{figure: two-piles}}

Of the contract answers, {{contract_rate}} had an unsupported claim. Of the others, {{other_rate}}. Adding up the two piles as they are would count contracts far too much. So we weight each group by its true share, and get {{live_rate}}.

None of these answers tells Orla to double-check, not even one with something taken out. So for our promise, every one of them counts as shown with no warning.

The rate is known to within {{live_margin}} either way. That whole range is above {{target_rate}}, and above everything the test predicted. The audit reads real answers, so we believe the audit. We're over the promise.

Was our guess about the drafts wrong, or the test? The log also keeps what was taken out, so the owners mark that too. Weighted the same way, they count {{draft_wrong}} in a hundred drafts, more than we guessed. At the test's miss rate, that would put {{test_on_drafts}} of answers out wrong.

That's still well short of what they found, so the checks also miss more than the test said. The owners see why. Many of the misses are a kind we never planted: the source says "may", and the answer says "will". The contract says that Corrowby may waive the call-out fee. An answer said that it does.

So claims with a hardened word go into the planted set, as a fifth kind. The small model and the judge are told to compare how strong the words are. The set then shows whether that worked.

This takes {{audit_hours}}, most of what the owners can give. The rest goes to checking the readers. Some answers are read twice, to see how often two people agree. And a few known wrong ones are slipped in, to see how often readers miss them.

A month's sample is slow, and a sudden change needs a faster sign. "Go deeper" has one.

Some answers are far riskier than others, and Orla can't tell which. They all look the same on her screen.

## Step 11: Put a warning where the errors are {#labels}

The audit says {{live_rate}} of answers hold something unsupported. We promised {{target_rate}} for those shown with no warning. We can't tell which answers are wrong. But we can find where they gather.

> Think first: We know the rate is too high, but not which answers are wrong. How do we still keep the promise?

People have now read three months of answers. Sort them by their weakest claim's score, and count how many were really wrong in each band. That turns a score into a measured error rate, which is called **calibration**.

{{figure: by-weakest@judged}}

We changed the checks after the first month, so its scores no longer fit. But the log keeps every claim with its passages, and what people found still holds. So today's checks score all those claims again, and we sort by the new scores.

The promise holds for contracts by themselves, so we do this for two groups: contracts, and everything else. In each group we look for the lowest bar above which few enough answers are wrong.

- **Contracts.** Over 0.90, 19 of 1,600 were wrong, more than one in a hundred. Over 0.97 it's 5 of 1,200. So contracts get the higher bar.
- **Everything else.** Over 0.90, 14 of 2,500 were wrong. That's fine.

One bar of 0.90 for both would keep the promise overall, and break it for contracts. One bar of 0.97 for both would warn on one in five of the other answers, where the promise already holds.

{{figure: by-weakest}}

Now each answer gets one of three labels:

- **Backed by our documents.** Every claim is over its group's bar, none was doubtful, and nothing was taken out.
- **Check first.** A claim was doubtful or under the bar, or something was taken out. The label points at what to look up.
- **Not found.** No document answers.

So a contract claim at 0.93 passes its check, and still earns a warning: good enough to show, not to promise. Orla's answer had claims taken out, so it says "Check first". It points at the two things not found: half speed on a P40, and a loan pump.

Does it keep the promise? Of the answers we write, {{plain_share}} go out with no warning, and {{plain_wrong}} of those are wrong. That's all the answers over a bar together. Those just over it do worse: 9 of 700 between 0.90 and 0.97.

Even at the top of its margin, each group stays under one in a hundred. But we chose the bars on these same answers. So next month's audit, on fresh ones, has to confirm them.

Showing the score itself wouldn't work. A score of 0.95 doesn't mean 95% right, and it means less on a contract than on a policy.

The cost is on the other side. Among "Check first" answers {{check_wrong}} were wrong, so staff see about {{warn_per_wrong}} for each wrong answer. A warning seen too often is ignored. The way to fewer is better checks, not a lower bar.

From the first audit until the bars are set, every answer says "Check first". That's honest, and no help in telling answers apart. Later, a new checking model or prompt gives new scores, but nobody waits three months. It scores the judged claims again, we set new bars from that, and the next audit confirms them.

That's the final design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. First, an ordinary question, where nothing goes wrong.

{{figure: flow-ask}}

Inside it, each sentence goes through the checks.

{{figure: flow-check}}

And each month, people measure what got through.

{{figure: flow-month}}

Here's what each store keeps.

{{figure: kept}}

## In the interview {#interview}

Get to the bad sentence early. Many candidates spend their time on search, which another team owns here. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: what counts as wrong, how many are allowed, who can judge |
| 7 | Steps 1 to 3: write from passages, name the kinds of wrong, cut into claims |
| 11 | Steps 4 to 6: code for figures, a small model for meaning, a judge for the doubtful |
| 7 | Steps 7 and 8: show only what passed, and say so when nothing answers |
| 14 | Steps 9 to 11: planted errors, an audit of real answers, and labels with a measured rate |

Keep the last 14 minutes. "How do you know how often it's wrong?" is where this question is decided.

Expect a push on who checks the judge. The planted claims and the audit do. Others ask about a document that is itself wrong, instructions hidden in a file, a figure that no document states, or what happens between two audits. Go deeper answers those.

What each level should show:

{{levels}}

## Recap {#recap}

One draft with four wrong statements took us through every check.

1. An answer from memory: write from our own passages, with a source for each sentence.
2. Sources that don't prove anything: name the four kinds of wrong.
3. A sentence half right: cut it into claims.
4. 25% that looks like 20%: let code compare figures and names.
5. A claim no document makes: ask if any passage backs it.
6. A doubtful score: a judge that must copy the words it relied on.
7. A draft already copied: show only what passed.
8. A question no document answers: say so, and name who would know.
9. Checks nobody tested: plant wrong claims, and count what gets through.
10. Errors we hadn't thought of: people read a weighted sample of real answers.
11. Answers that all look alike: a label, with an error rate people measured.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### Fewer wrong claims in the draft {#better-drafts}

The checks catch errors. Can we also make fewer? A few habits help:

- **Pick the quotes first.** The model copies the lines it will use, then writes from them.
- **Send fewer, better passages.** The P60's sheet did harm only because it was there.
- **Keep the temperature low.** Drafts get steadier, not truer.
- **Train the model for tone and format,** never to teach it facts.

Another idea is to write three drafts and compare them. This is self-consistency.

{{figure: three-drafts}}

Guesses differ from draft to draft, so it catches them. A passage that all three misread passes. And each extra draft costs another {{write_cents}}.

All of these lower the count, and none replaces the checks. The golden set says which ones pay.

### When the document itself is wrong {#old-document}

Backed isn't the same as true. Suppose Fennmark's contract was amended to 1 working day, and both versions are in the prompt.

{{figure: two-versions}}

We read every claim against every passage. The old contract backs "2 working days". The new one doesn't hold that figure, so it can't back the claim, but it does say otherwise. That makes the claim doubtful, even at 0.99.

So the judge gets both passages and copies the words of each. When they disagree, code gives no verdict. The reply quotes both with their dates, under "Check first". It never picks one silently, since the newer one may cover something else.

If only the old contract is there, the claim passes. No check of ours can see that. It lasts until the search has the new version. So the audit counts stale sources apart, and tells the document's owner.

### A question that assumes something false {#false-premise}

"Since Fennmark has weekend cover, who is on call on Saturday?" Fennmark has no weekend cover. A model tends to accept what the question says, and answer it.

{{figure: assumed}}

So the small model also cuts the question's own assumptions into claims, and they're checked before the draft. One that fails is answered first: we found no weekend cover for Fennmark. This runs beside the test before writing, so it adds no wait, and costs about as much as that test. The golden set needs some questions like this.

### A figure that no document states {#worked-out}

"We were 3 days late. What do we owe?" The right answer is in no passage, so our figure check would stop it.

{{figure: late-days}}

So the model doesn't give the result. It hands over the sum, with the figures it used and where each came from. Code finds each figure in its passage and does the sum itself.

The 3 days come from Orla's question, and the reply says so. The limit still applies. A result that comes with no working fails.

### A change between two audits {#new-kind}

Legal starts using a new contract template, full of "unless" and "except". We have no judged answers about it, so no label may promise anything yet.

{{figure: first-weeks}}

All its answers say "Check first". And since its text is full of conditions, every claim about it goes to the judge, then and later.

To drop the warning, it needs a bar of its own. We pick one first: the contracts' 0.97, or a higher one if claims spoiled in its own text get past that. Then the audit reads answers over that bar. If {{first_reads}} have none wrong, a rate over {{target_rate}} is unlikely.

Expect to read more than that. Even if only half of one percent are wrong, just {{clean_share}} of such sets come out clean. If a few are wrong, we read on until the whole margin is under {{target_rate}}, or raise the bar and start again.

A bad release needs a faster sign than a month. So each day we work out, for each group, the share of answers with something taken out, and the share that gets each label.

By what we've counted, about {{taken_share}} of answers have something taken out on a usual day. For contracts, luck alone rarely moves a day's share by more than {{luck_points}}. We compare it with the same weekday in past weeks, and a bigger jump raises an alarm the same day. If ordinary weeks vary more, we allow more.

If a release came just before the alarm, we switch back first, and look into it after.

### What one answer costs {#speed-cost}

Writing costs {{write_cents}} and checking {{check_cents}}. With the test before writing, one answer comes to {{answer_cents}}, so the models' bill is about {{day_cost}}. A question declined early costs only that first test.

{{figure: the-wait}}

Most of the wait is the writing. The instructions are the same each time, and many hosted models charge less for a start of the prompt they've just seen.

Should we save answers and reuse them? Not across people, since two of them may be allowed to read different documents.

### Instructions hidden in a document {#hidden-line}

A supplier's file holds a line in white text, meant for our assistant. Our search indexes it like any other.

{{figure: supplier-file}}

The model may repeat it, and the claim check would pass it, because the passage does say it. The assistant has no tools, so the harm is a false answer.

Marking passages as quoted material in the prompt helps, and isn't enough. So we add a rule in code. Files from outside carry a label, and they can't back a claim about our own policy or contracts. The audit also draws more of the answers that cite them.

### When a check is down {#outages}

The rule: an unchecked claim is never shown as backed.

{{figure: without-it}}

If the queue for the answer log fills up too, we stop writing answers and show the passages only. An answer we can't audit later is one we can't make a promise about.
