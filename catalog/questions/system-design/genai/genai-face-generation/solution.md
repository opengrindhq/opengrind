## The question {#question}

Design a service that draws faces of people who don't exist, for game studios and for a stock photo library. Each face must look real, and must never closely resemble a real person from the training data. Studios need theirs in a few seconds. The people whose work trained the model must be paid. And every image sold needs a record of its licence and where it came from.

{{figure: question}}

We'll follow one face. Marrowby Stock sells pictures of faces, all drawn by a model. Quillhaven Games needs a ship's doctor for its game *The Salt Ferry*. Nerys, an artist there, fills in a form, gets a face she likes, and the studio buys it.

A year later a letter reaches Marrowby. A stranger, Berit Uldrik, writes: "The woman in your advert is me."

{{figure: letter}}

We never meant to draw anyone. How would we show it? Keep the letter in mind: every step decides something we'll need for the answer.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Who asks for faces, and how? | Game studios send about {{studio_requests_day}}. They fill in a form, sometimes with a detail in words, and get up to {{candidates}} at a time. Others browse the library, which shows {{library_faces_s}} at its peak. The busiest hour is {{peak_factor}} the average. |
| How fast? | A studio has its faces within {{target_s}}. Library pages feel like any photo site. |
| What does "nobody" mean here? | Nobody looking at the face should take it for someone in the training photos, or for a famous person. We can't know every face on earth, and we don't claim to. |
| What may the model learn from? | Only licensed work, from about 50,000 contributors. Every person photographed has signed a release, and nothing is scraped. |
| What do buyers get? | A standard licence, which many may buy, or an exclusive one: nobody else gets this picture or one nearly identical to it. We sell about {{licences_day}}, at {{price}} each on average. |
| How are the contributors paid? | They share {{royalty_pct}} of every sale, once a month. The rule is ours to choose, and each of them must be able to check their sum. |
| How long must a sale be provable? | As long as the licence lasts, and for most that is for ever. By then the picture has been cropped, resized and saved again. |
| May someone ask for a child, or for a real person? | No. Adults only, and nobody real, by name or by description. |

So we turn a form into new faces, compare each one with real people, sell it with a licence, record where it came from, and pay the people behind the training photos.

How well? Studios wait at most {{target_s}}, at the daily peak too. Nobody can promise "never", so we agree on a number. Of the faces we deliver, at most 1 in {{promise_one_in}} may be a near-copy, a face people would take for a real person we know of. That holds for every group of faces, not just on average. And no record changes without it showing.

We leave out running the training itself, payments, the studios' own tools, video, and pictures of more than one person.

## The numbers that matter {#numbers}

Four numbers shape this design.

**A new face looks enough like {{chance_matches}} to unlock their phones.** That's by chance alone, because we compare it with everyone we know of. So what counts as "too close" has to fit the size of the crowd.

**About {{copies_day}} would come out as somebody real.** That's with no check at all. So every face is checked before it's stored.

**Being strict throws away good faces, and they cost {{waste_day}} to draw.** That's time on GPUs, the chips that draw them. It's tiny beside a day's sales, so we can afford to be strict.

**Drawing every library page as it opens would take {{browse_gpus}}.** So most faces are drawn before anyone asks.

{{all-numbers}}

## Step 1: Draw a face from a form {#draw}

Nerys needs a ship's doctor. She fills in the form: a woman in her fifties, grey hair, tired eyes, soft light. In the box for details she types "a nose that was broken once".

> Think first: Nerys has filled in the form. What is the simplest thing that gives her a face?

One call to an image model. Our face service turns the form into a prompt, a line of text that says what to draw. It sends that to a model that another company hosts.

The model is a **diffusion model**. It starts from random noise and removes a little at each step, steered by the prompt, until a picture is left.

The noise comes from a seed, a number we choose. Another seed gives other noise, and so another person. So we ask for {{candidates}} in one go, each from its own seed, and Nerys can choose.

{{figure: four-seeds}}

Four women come back, all in their fifties, grey and tired, each with a crooked nose. Every one looks like a photograph of someone. Nerys likes face 1.

Couldn't we search a photo library instead? Every photo there shows a real person, and the studio wants a face that belongs to nobody.

Two asks are refused before any model runs. The ages on the form start at 18. And a small text model reads the detail first. It refuses a real person's name or description, and anything that asks for a child. Had Nerys typed "like the star of that film", the form would have come back.

That's the whole first design, and the faces are good. But nobody posed for these pictures. So where did the faces come from?

## Step 2: Learn only from people we can list {#known}

The model learned what a face is from photos of real people. Its owner won't say whose. So we can't tell a buyer whom a face might copy, and we can't pay anyone.

> Think first: The faces look real because the model learned from real people. What must we know about those people?

We need to know who they are, one by one. Two promises rest on it: that a face is nobody the model learned from, and that the people behind the photos are paid.

| Option | Verdict |
|---|---|
| Keep the hosted model | Breaks: we can't compare a face with people we can't list, or pay them |
| Take an open model, and train it further on our photos | Breaks: most of what it knows about faces still comes from photos we never saw |
| Train a model on licensed photos only | Our pick: everyone who could come back in a face is on our list |

So another team trains our own model, and we run it on our own GPUs. Each version comes with a **training manifest**: the exact list of what it learned from. We'll call it the training list. For each photo it holds who is in it, the signed release, and the contributor who sent it. The list is fixed when training starts, and never edited after.

{{figure: whose-photos}}

Version 7 learned from {{v7_photos}}. Photo 81 on its list shows Odile Brannic, with her release, sent by the photographer Sunniva Arkwell. Now we can say who might come back.

Couldn't the prompt just say "don't draw anyone real"? The model doesn't know when it does. It keeps no list inside that it could check.

This costs a training run for each version, and GPUs to run it on. The faces may also look plainer than those of a model that has seen far more photos.

So we know everyone the model has seen. And face 2 looks exactly like one of them.

## Step 3: Look for her among the real faces {#near}

Nerys's four faces are a bad batch, picked to show us each case. Face 2 is Odile Brannic. The expression and the light are new, and it's her. The model saw many photos of Odile and drew her again. She agreed to help train a model. She never agreed to be a ship's doctor on a poster.

{{figure: four-faces@drawn}}

> Think first: Face 2 looks like someone from the training photos. How do we find that out before Nerys sees it?

Compare each new face with every real person we know of. Not pixel by pixel: Odile with a new expression in new light shares almost no pixels with her photo.

Instead, a face model turns a face into a **face embedding**: a list of numbers that comes out close for two photos of one person. How close two lists are is their score, and it runs up to 1.

We keep one list for each real person in a face index, a store we can search for the closest list. It holds everyone on the training list. It also holds famous people, from licensed photos of them, because a look-alike doesn't have to come from the training photos.

{{figure: four-faces}}

Face 2 scores 0.83 against Odile. Face 4 is far from everyone in the training photos, and scores 0.74 against Livia Ashmere, a film star. Both are dropped. A dropped face is never stored: a copy of Odile on our disks is one that could leak.

Do we need anything clever to search? One list for each of {{index_people}} takes {{index_bytes}}. One machine holds that in memory. A GPU compares a batch of faces with all of them at once, so no close match is skipped to save time. A second machine holds a copy.

The same check guesses the face's age. One that looks under 18, or might be, is dropped too.

The check is one more thing that can be down. Then the request waits, and Nerys sees "still checking". A face is never shown unchecked.

And there are limits. A stranger in no list is not found. Face numbers are also sensitive data. The signed release covers them for the training photos. For famous people, our lawyers must agree on what grounds we hold them, and they serve this check alone.

So 0.83 is plainly Odile. But face 3 scores 0.58 against its nearest. Face 1 scores 0.51, against a woman called Tilda Vance. Is 0.58 someone? Is 0.51? We need a line, and a guess won't do.

## Step 4: Set the line for a crowd of millions {#line}

Phones that unlock with a face use a line of about 0.40. Two strangers score over it one time in {{pair_one_in}}. That sounds safe. Yet with that line, all four of Nerys's faces are dropped, and so is nearly every face we draw.

{{figure: crowd@one-pair}}

> Think first: A line of 0.40 works well for unlocking phones. Why does it drop every face we draw?

A phone makes one comparison. We make one for each person in the index. The chance that two different people score over a line is its **false match rate**, and over a crowd it adds up. With {{index_people}} in the index, about {{chance_matches}} score over 0.40 against any new face, by chance alone.

{{figure: crowd}}

So we work backwards. Decide how many good faces we can afford to lose, divide by the size of the crowd, and read off the line. The larger the crowd, the higher the line must sit.

Say we can lose a few in a hundred, or one in ten. That gives us two lines to try.

At 0.60, strangers match one time in {{loose_one_in}}. Over the whole index that loses about {{loose_loss_pct}} of good faces. At 0.56 it's one time in {{strict_one_in}}, and about {{strict_loss_pct}}. The doctor, at 0.51, passes both.

What does losing {{strict_loss_pct}} mean to Nerys? By chance alone, about {{short_pct}} of requests come back with fewer than {{candidates}}. The page says so, and one click draws more.

Only about {{all_lost_day}} lose every face, if each passes or fails by itself. Faces from one form are alike, so the real number is higher. Then a second round is drawn without asking. It comes after the {{target_s}} we promised, and the page tells her.

Where do the rates come from? From training photos of different people, compared in pairs. Then we count again on faces our model drew. Those are more typical than real ones, and match strangers more often.

Would a better face model help? It lowers the chance for every pair, and the crowd still multiplies what is left. Its line needs the same sum. And so does ours, whenever the index grows.

Both lines keep the doctor. Face 3, at 0.58, is where they differ: the line at 0.60 lets it through, and the one at 0.56 drops it. Which is right? Counting strangers can't say.

## Step 5: Ask people where "someone" begins {#judged}

Face 3's nearest real face is Hanne Orrick, from the training photos. Her photo is taken from the front, and face 3 has her head turned. That lowers the score. But people shown the two side by side say it's the same woman.

{{figure: two-lines@drawn}}

> Think first: Face 3 falls between two possible lines. Who decides whether it is too close?

People do. We put faces the model drew beside their nearest real face, from every range of scores. Three people see each pair, and say whether the two could be one person.

If two of them say yes, it's a near-copy. About 1 drawn face in {{copy_one_in}} is one: {{copies_day}}.

Now each line has a second number, its **miss rate**: the share of near-copies that slip under it. The false match rate counts good faces lost. The miss rate counts real people let through.

Misses are too rare to find by asking people about drawn faces. But we already own pairs with a known answer: two photos of the same person, both on the training list. So we score {{known_pairs}} like that. People look only at those that score low, in case a label is wrong.

At 0.60, 1 in {{miss_loose_one_in}} slips under. At 0.56, it's 1 in {{miss_strict_one_in}}. That is still {{known_misses}}, enough to read the rate for each group of faces apart.

{{figure: two-lines}}

| Option | Verdict |
|---|---|
| The line at 0.60 | Breaks: {{loose_escapes_day}} get through, 1 delivered face in {{loose_escape_one_in}}. We promised 1 in {{promise_one_in}} |
| The line at 0.50 | Breaks: {{too_strict_short_pct}} of requests come back short, and {{too_strict_all_lost}} lose every face. The doctor goes too, and 0.56 already keeps the promise |
| Several photos of each person, front and side | Works at a cost: it finds more turned heads, but five photos each means five times the chance matches, so the line must rise |
| The line at 0.56 | Our pick: {{strict_escapes_day}} get through, 1 delivered face in {{escape_one_in}} |

Our pick throws away {{waste_day}} of GPU time in good faces. That's an easy trade. So face 3 is dropped, and the doctor is the one face Nerys sees.

An average can hide a group. The face model is weakest on faces over seventy, so more of their near-copies slip by. And with fewer such people in the training photos, the model may repeat them more often.

So we read both rates for each age, skin tone and head angle apart: near-copies drawn, and near-copies missed. Together they must keep the promise.

Say 1 drawn face in {{old_copy_one_in}} over seventy is a near-copy. Then the check may miss at most 1 in {{old_miss_one_in}} of them. A group that misses more gets a stricter line of its own, and loses more good faces.

How far can we trust this? For each version of the model, people judge {{pairs_judged}}. That's enough to say where "someone" begins and how many near-copies are drawn. We slip in pairs with a known answer, to check the judges too.

But known pairs are photos, not drawn faces. So the miss rate is an estimate until we also check what was delivered.

Couldn't a person look at every face instead? We draw {{faces_day}} for studios, and Nerys was promised hers in {{target_s}}.

All this was measured on version 7. Version 8 is ready, and its faces are better.

## Step 6: Test a new version before it draws {#versions}

Shown pairs of faces, without being told which is which, people prefer version 8's 570 times in 1,000. The team wants to switch today. Does it also draw real people more often?

> Think first: Version 8 draws better faces. What else do you want to know before it goes live?

We keep an **evaluation set**: a fixed list of {{gate_requests}} that covers every kind of face we sell. Both versions draw all of it, and we measure three things:

- Near-copies: how many requests gave one, before the check drops it? A score over the line isn't enough, since most of those are chance matches. So people judge those faces, {{gate_pairs}} for the two versions.
- Looks: which version's faces do people find more real?
- Match: does each face fit its form?

A new version must win on one and lose on none. Within one age band, the set holds too few near-copies to tell a real change from luck. There we only watch for a jump, and the same goes for skin tone and head angle.

{{figure: report-card}}

With version 7, {{v7_copy_requests}} gave a near-copy. With version 8, {{v8_copy_requests}} did. That's {{copy_gap}} more, and luck alone seldom passes {{copy_luck}}. So version 8 draws better faces and more real people.

Can't it ship anyway, since the check drops near-copies? It misses a few, so more copies made means more copies out. If it misses them as often as before, that's 1 delivered face in about {{v8_escape_one_in}}, which still keeps the promise.

But a few more steps like this one would break it. So our rule is that near-copies never rise, and version 8 is held back. A small rise can hide in the luck. So the count to beat stays version 7's, and small rises can't add up.

Why did it get worse? Look at whom the near-copies resemble: the same few people, each with hundreds of photos in training. So the training team caps the photos of any one person, and trains again.

We count requests, not faces, because the faces of one request come from one form, and can fail together.

The set never sees what buyers got. So each month people also compare {{audit_faces}} we delivered with their five nearest real faces. If none is a near-copy, the promise is very likely kept.

One find is no alarm, since we expect {{audit_expected}} when all is well. Three or more is.

So the faces are good, and nobody we know. It's the busiest hour of the day. Every studio is asking, and thousands of people are browsing the library.

## Step 7: Draw most faces before anyone asks {#ahead}

At its peak the library shows {{library_faces_s}}. Drawn as each page opens, they'd keep {{browse_gpus}} busy, against {{live_gpus}} for all the studios.

{{figure: busy-hour@live}}

> Think first: Thousands of people browse faces every second. Which faces really have to be drawn while someone waits?

Could we rent GPUs only as pages open? That would still cost {{browse_follow_day}}. After the contributors' share, our sales leave {{kept_day}}, for everything we do.

But most people browsing don't need a face made for them. So we draw ahead, on quiet nights, and check each face as usual. This is **precomputation**: doing work before it's asked for.

| Option | Verdict |
|---|---|
| Draw everything when it's asked for | Breaks: it takes all that our sales leave us |
| A library drawn ahead, and studios live | Works at a cost: the studios' peak needs {{live_gpus}} |
| A library, and a stock for common studio requests too | Our pick: the studios' peak needs {{stock_gpus}}, and common requests are answered at once |

The library holds 5 million finished faces, sorted by age, look and light. Each night {{pool_night}} are drawn and the oldest make way, so each stays about {{library_days}}. That's under a tenth on top of what the studios ask for.

The stock is for studios. Many forms hold only common choices, such as a smiling man of thirty. His face was drawn last night. Each stock face goes to one studio, once. Only a request with a detail in words, like Nerys's, is drawn while someone waits.

{{figure: busy-hour}}

Those live requests go through a queue, a waiting line that hands each one to the next free GPU. Drawing ahead goes last in it. Nerys asks at the busiest hour, and drawing and checking her {{candidates}} takes {{request_gpu_s}}. That leaves two seconds for the wait.

The stock saves no GPU time. The same faces are drawn, at night, and some are never wanted. It saves machines at the peak.

When one kind runs out, its requests are drawn live again. And when we change the line, everything waiting is compared again, from its saved numbers.

Faces now wait, in our stock or on a studio's list. Nerys's art director takes nine days to say yes. Then Quillhaven buys the doctor.

## Step 8: Check again on the day of the sale {#resell}

Quillhaven bought the doctor yesterday, as an exclusive. Today Brackwater Studio wants a face it has had on its list for ten days, and it's nearly identical to her. It passed its check, because the doctor wasn't sold yet. Sell it, and two games share one face.

{{figure: two-lists@waiting}}

> Think first: Brackwater's face passed every check on the day it was drawn. What could be wrong with selling it ten days later?

The check was right that day, and the world changed after it. Marking the doctor as sold doesn't help: Brackwater's is another picture, of nearly the same woman.

So sold faces go into the face index too, in a part of their own, and we compare again at the moment of sale. Which line should that part use?

| Option | Verdict |
|---|---|
| Trust the check from the day it was drawn | Breaks: it never saw the doctor |
| Compare at the sale, with the line for real people | Works at a cost: with {{sold_faces}} after three years, chance drops {{one_line_loss_pct}} of new faces, and {{short_sold_pct}} of requests come back short, up from {{short_pct}} |
| Compare at the sale, with a line for nearly identical faces | Our pick: chance drops only {{sold_loss_pct}} more |

Look at what an exclusive licence promises: nobody else gets this picture, or one nearly identical to it. It doesn't promise that no other face could be taken for her. So we asked people about pairs again, this time in the licence's words. Nearly every pair they called nearly identical scored over 0.65, and that's the line. We count its chance matches on pairs of faces we drew, which resemble each other more than strangers do.

{{figure: two-lists}}

Brackwater's face scores 0.78 against the doctor, so it isn't sold. The studio is told that it's too close to a sold face, and gets new ones from the same form.

Many may buy a standard licence for the same face. So a standard sale skips the face's own entry, and is refused only if the face or a look-alike is held or sold as an exclusive. An exclusive sale is refused if either was ever sold at all, or is on hold. So a face once sold as standard can't become an exclusive.

What if two look-alikes are bought in the same minute? A face goes on hold before it's compared. It joins the sold part, marked as held, and then we compare. So a sale that's still going through is seen as well.

This has a price. A studio can lose a face it has waited for. And a face at 0.60, which someone could take for the doctor's sister, can still be sold. The licence says so.

A studio that wants more can pay for a stricter line around its one face.

A face on a studio's list is deleted after 14 days if nobody buys it, so no list grows old. New faces are compared with the sold part when they're drawn, too.

The doctor is sold, once. That sale is a row in a table, and anyone who can write to the table can change it.

## Step 9: Write a record nobody can quietly change {#record}

Two months later, Quillhaven says its licence was exclusive. Our table says standard. A bug, or anyone with access, could have changed that row, and nothing would show it.

> Think first: A buyer and our own table disagree about a licence. What would make our record worth believing?

Fewer people with access would help a little. It still proves nothing to a buyer who thinks one of them changed it. Nightly backups are ours too, so there as well a buyer has only our word.

| Option | Verdict |
|---|---|
| A row in the sales table | Breaks: it can be edited, and nothing shows that it was |
| The same row, with a signed copy for the buyer | Works at a cost: it settles this dispute, but contributors, who are paid from every sale, can't tell that no row was changed |
| A public shared ledger | Works at a cost: every sale pays a fee and waits, and rivals see who buys what |
| A ledger of our own, chained, with a signed copy for the buyer | Our pick |

The buyer's copy carries a digital signature, so anyone can check that it came from us and wasn't changed.

We write each sale to a ledger, a list we only ever add to. Every record carries a hash of the one before it: a short fingerprint that changes if anything in the record does. This is a **hash chain**. Change an old record, and the next one no longer matches.

{{figure: chain@written}}

The doctor's record is L-702041. It says: Quillhaven, exclusive, face 1, drawn by version 7 from this seed, on this day. The nearest real face scored 0.51, and the line was 0.56. It also names the index she was compared with, and holds a hash of the training list.

Now someone turns "exclusive" into "standard". The record's hash changes, and the next record still holds the old one.

{{figure: chain}}

Couldn't we rewrite every record after it? We could. So once a day the newest hash is signed and sent to an outside auditor. A chain that was rebuilt in secret no longer leads to the hash the auditor holds.

A correction, or a face we withdraw, is a new record that names the old one.

What can't this show? That a record was right to begin with, or that a sale was never written. For the second, the auditor also matches the ledger with the payments we received. And an edit made before the day's hash goes out shows only against the buyer's copy. Records are kept for ever, so they hold ids and hashes, and never a real person's name.

Every sale is now on record, with the version that drew the face. A share of {{royalty_pct}} belongs to the people behind the training photos. Which of them?

## Step 10: Pay by what trained the model {#pay}

Each sale owes the contributors about {{royalty_sale}}. The doctor's five nearest faces on the training list score 0.51, 0.47, 0.45, 0.44 and 0.43, with more just below. Did any of them make her?

{{figure: who-made-her@nearest}}

> Think first: The doctor was sold. Whose photos made her, and how do we split the money?

Nobody can say. Every photo shaped the model a little, and no method we could defend traces one face back to a few of them.

| Option | Verdict |
|---|---|
| Pay whoever took the photos she looks most like | Breaks: we only sell faces that look like no one, so the nearest are nearly level, and chance decides |
| Estimate how much each photo shaped each face | Breaks: today's methods cost GPU time on every sale, and small settings change the answer, so nobody can check it |
| Split equally between contributors | Works at a cost: easy to check, but one photo earns as much as two thousand |
| Split by photos on the training list | Our pick: it claims only what we know, and everyone can check it |

So we put a month's royalties for each version into a **royalty pool**, one sum to be shared out. We split it by how many photos each contributor has on that version's training list.

{{figure: who-made-her}}

Say version 7 drew every face sold in a month. The pool is {{pool_month}}. Sunniva has {{sunniva_photos}} of the {{v7_photos}}, so she gets {{sunniva_pay}}. The doctor adds the same to her share as any other sale, whoever she looks like.

How does Sunniva check it? The sales come from the ledger, and the photo counts from the training list. She sees both totals and her own photos, and an auditor can work out the whole sum again.

One sale split between 50,000 contributors is a tiny part of a cent each. So we add up the month first, and round once. Near-identical photos count as one, so sending the same shoot twice earns nothing more.

The rule has a weakness. It pays for being on the list, not for how much a photo helped. A photographer of rare faces earns no more for each photo than anyone else, and the contract says so.

The doctor is sold, recorded and paid for. Her picture goes on a box, into adverts, and onto web pages we'll never see.

## Step 11: Lead any copy back to its record {#mark}

A year has passed, and Berit Uldrik's letter is here. She sends a picture from a web page: "The woman in your advert is me." The picture has been cropped and saved again. The file name, the licence and the date are gone. Which face is it?

{{figure: found-copy@stripped}}

> Think first: All we have is a cropped copy from a web page. How do we find the sale it came from?

We need the licence id in the picture itself. So at the sale we write an **invisible watermark**: a faint pattern spread over the pixels, which a program can read and an eye can't see. It carries the id through a crop, a resize and a new save.

The file also gets a signed note. It says more: that a model drew this, and which licence it has. It's exact, and the first new save usually strips it. So we write both.

{{figure: found-copy}}

On Berit's copy, the note is gone. The watermark reads L-702041. A watermark can be misread, so we compare the copy with the sold face that the id names. It's the same picture.

Now the record speaks. Version 7 drew her, from a seed we can name. She was compared with {{index_people}}, and the nearest scored 0.51. Berit's name isn't on the training list.

A name can differ, so with Berit's consent we look for her own photo in the index too. Nobody there is over the line. Then we compare it with the doctor. It scores 0.36.

Which line is fair here? Berit is no random stranger: she wrote because she saw a likeness. And the worse mistake is to send away someone who is right. So we use the phone's low line of 0.40, and she is under even that. Three people look at the pair as well, and say no.

So we write back with how the face was made, whom it was compared with, and her score. We don't write that nobody looks like the doctor. Somebody always does.

What if the watermark is gone? Another model may have redrawn the picture, or someone worked to remove it. Then we search our sold faces with the copy. That finds the likely sale, and proves less.

So we test the mark against the crops, sizes and new saves we expect, and again as editing tools change.

And a preview that nobody has bought? It carries its face's own id in the same way, so a stolen one is known too.

Every part of the answer came from an earlier step. This is the final design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. First, Nerys gets her faces.

{{figure: flow-draw}}

Then Quillhaven buys the doctor.

{{figure: flow-sell}}

And a year later, Berit's letter is answered.

{{figure: flow-letter}}

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on what "nobody" means: who a face is compared with, where the line sits, and how often it's wrong. Most people draw an image model and a box called "duplicate check". Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what "nobody" means, what the model learned from, what a licence promises |
| 6 | Steps 1 and 2: one model call, then a model whose training photos we can list |
| 13 | Steps 3 to 5: compare with real faces, a line for the crowd, and people to judge it |
| 5 | Step 6: test a new version |
| 5 | Step 7: draw most faces ahead |
| 11 | Steps 8 to 11: check at the sale, record it, pay, and trace a copy |

Give a number for the line before you defend it. "We set a threshold" is where most answers stop.

Expect a push on the near-copies that still pass, on a claim that turns out to be right, or on two buyers in the same minute. Others ask what happens when the stock runs out, or when a photographer leaves. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We followed one face from a form to a stranger's letter.

1. A form: one model call, and a seed for each face.
2. Nobody knows whose photos: a model of our own, with a list of everyone it saw.
3. A face that is Odile: compare each one with real people, and never store a match.
4. A phone's line drops everything: set the line for the size of the crowd.
5. Hanne with her head turned: let people say where "someone" begins, and count the misses.
6. Better faces, more real people: test each version on the same requests.
7. A library page every moment: draw ahead, and keep live drawing for details in words.
8. A look-alike sold ten days late: compare again at the sale, with a line of its own.
9. A changed word: chain the records, and send the newest hash outside.
10. Nobody's photo made her: one pool, split by photos on the list.
11. A cropped copy: a mark in the pixels leads back to the record.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### The copies that still get through {#second-look}

The line at 0.56 lets {{strict_escapes_day}} pass. If buyers pick at random, {{sold_copies_year}} are sold.

{{figure: second-model}}

A second face model, trained differently, can look at each face before its first sale. It makes other mistakes. It would be slow and dear on every face drawn, but only the sold ones need it.

How much does it help? We can't multiply the two miss rates. A hard head angle is hard for both, so they often miss together.

We score the same known pairs with both models, and count. The second one also misses {{second_miss_pct}} of what the first missed, so about {{sold_copies_left}} are left.

And how would we know our estimate is off? Even a year of monthly checks can't tell today's rate from the one version 8 would give. We'd expect {{year_finds}} against {{year_finds_v8}}, and luck alone can close that gap.

So we aim. Most misses gather just under the line, so people also judge delivered faces that scored there. Each find is weighed by how common such scores are. The random check stays: only it sees a miss far below the line, and the promise rests on it.

It has a blind spot too. Our face model picks the five nearest faces, so a person it ranks low is never shown. Now the second model picks five of its own.

### When the letter is right {#over-the-line}

Suppose another letter comes. This time the photo scores 0.61 against the sold face, and people say it's the same woman. We drew a real person who was in none of our lists.

{{figure: claim}}

First we check that the photo is of the person who wrote. Then the face is held within the hour, so nobody else can buy it. A new record withdraws it. The buyer is told, and offered another.

If she agrees, her face numbers join the index. The same day, everything in the library and the stock is compared with her.

We can't call back a box that is already printed. So the licence says in advance who pays when a face is withdrawn.

### A request for someone real {#named}

People try to get around the refusal in step 1. Three kinds of detail show where each one stops.

{{figure: three-asks}}

A list of names catches the first. The small text model catches the second, which describes someone without the name. Both are refused before any GPU time is spent.

The third says only how a face looks, so it's drawn. If it comes out as Livia Ashmere, the famous part of the index catches it. That's why the check never trusts the form.

Children are kept out twice too: by the ages on the form, and by the age guess on each face.

One abuse passes every check: a face that is truly nobody, bought by the hundred for fake accounts. So buyers are known to us and limited, and every file says that a model drew it.

### Two buyers in the same minute {#two-buyers}

A sale is a few steps in a row, and any of them can fail. So each sale has a state, and each move is one write that works only from the state before.

{{figure: sale-states}}

Two studios can hold two look-alikes at once, one or both as an exclusive. Each joins the sold part as held before it compares, so each sees the other. The one whose hold came later gives way, judged by a number the store hands out. Two machines' clocks can disagree. Two standard sales never block each other.

If the look-alike is already sold, and either sale is an exclusive, this one is refused. A hold that isn't paid within ten minutes runs out, and the face is free again.

What if we crash after the card is charged? A sweeper, a small job that runs every minute, finds sales stuck in "charging". It asks the payment service what happened, then finishes the sale or frees the face. The ledger refuses a second record with the same licence id, so finishing twice is harmless.

### When the stock runs out at the peak {#empty-stock}

A fault is found in a version that's live: it draws smiles badly. We pull it, and its stock goes with it, in the busiest hour.

{{figure: pulled}}

Now common requests are drawn live too, and {{stock_gpus}} should be {{live_gpus}}. New machines take minutes to start.

So after a switch we keep the last version's stock for 14 days, and it answers first. (If the fault is a photo's release, we check first that the last version didn't learn from that photo.) In those days we also hold a few spare GPUs. Studios go ahead of refilling the stock. If the queue still grows, the page shows an honest time.

A mistake in the line is cheaper. The saved numbers are compared again, and nothing is redrawn.

### A photographer or a model leaves {#withdrawn}

Sunniva may withdraw her photos, and so may anyone who is in them. The next version's list leaves them out. The versions already trained can't forget them.

{{figure: leaving}}

So version 7 keeps paying Sunniva until it retires. Odile's numbers also stay in the index for as long as a version that saw her still draws, or its faces are still sold. Without them we couldn't stop her from coming back. The release says this before anyone signs it.

A release that was never valid is worse. That photo's share is held, and lawyers decide. The version is trained again without the photo, or retired early.

### A GPU dies halfway through {#dead-gpu}

Nerys's request is half drawn when its GPU dies.

{{figure: redo}}

A GPU doesn't own a request. It holds a lease on it, a claim that runs out unless it's renewed every second. When it runs out, the queue hands the request to another GPU.

The second one uses the same version, seeds and settings, so it draws nearly the same faces. Each face is saved under its request and seed. One that's already there isn't saved twice, even if the first GPU wakes up late.

This takes time. A request drawn twice needs at least {{second_round_s}}, past the {{target_s}} we promised. The page shows the faces that are ready, and says the rest are on their way.
