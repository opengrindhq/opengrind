## The question {#question}

Design a service that turns a handful of phone photos into professional headshots, for a work profile. The pictures must look like the customer and nobody else. Each customer's photos are private: they never train a model for anyone else, and they are gone when the customer asks. And a set comes quickly, even in the busiest hour.

{{figure: question}}

We'll follow two sisters. Ilsa and Runa Tolvane are two years apart, and people mix them up. Both need a photo for work. On Tuesday evening, in the busiest hour, each orders a set of headshots from Halvern Portraits.

{{figure: sisters}}

We follow Ilsa's photos until her headshots are ready. On Friday she asks for everything about her to be deleted. Runa keeps hers.

At every step, ask what happens to the other sister. A picture that is nearly right is a picture of somebody else. And a face can't be changed like a password.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many sets, and when? | About {{sets_day}} on an average day. The busiest hour of the evening brings {{peak_factor}} the average hour. |
| What comes in, and what goes out? | About {{selfies}} from a phone, once the unusable ones are out. The customer picks {{styles}} from our list and gets {{keep_per_style}} of each. They never type a prompt. |
| How long may they wait? | A set within {{set_target_min}} of paying, in the busiest hour too, with progress on the screen. |
| May the photos go to a hosted image service? | No, they stay with us. Nothing learned from one customer may train or draw for another. One safety check may compare faces, if customers agree to it. |
| Whose face may the photos show? | Only the account holder's, and only adults. Someone will try it with a photo of a colleague. |
| What makes a headshot wrong? | It doesn't look like them, it looks like someone else, it copies one of their photos, or it has a flaw, such as an extra finger. |
| What does deletion cover, and how fast? | Everything. Live copies go within {{erase_days}} of the request. Backups are nightly, kept {{backup_days}}, and we must name a date when theirs can't be read. |
| Then whose photos may we test on? | People we pay, who agree in writing. We have {{eval_people}}, some of them sisters and brothers. |

Even if nobody asks, the photos and what we learned from them go {{keep_days}} after a set is delivered. Photos that never became an order go {{keep_days}} after they were sent. The headshots stay until the customer deletes them.

So we turn a customer's own photos into headshots, refuse photos of anyone else, check every picture, and delete everything when asked, with proof.

We leave out payment, tools to edit a headshot by hand, prompts typed by customers, and pictures of more than one person. Two other teams supply the image model and the face model, trained without our customers' photos.

## The numbers that matter {#numbers}

**One GPU needs {{set_gpu_min}} for a set.** A GPU is the chip that does this arithmetic fast. That is over the {{set_target_min}} we promise, before anyone waits.

**The busiest hour keeps {{peak_gpus}} busy.** The average hour needs a third of that. So it matters when we start them.

**We hold the photos of {{retained}} at once.** With so many faces, chance alone can give half of them a lookalike. So a check that asks "does this look like anyone else?" can't be simple.

**Backups live for {{backup_days}}.** If we only delete files, a deleted customer's photos stay in them that long.

{{all-numbers}}

## Step 1: Show the model her photos {#guide}

Ilsa wants an office headshot, and words can't describe her face. "Brown hair, round face, thirty" fits thousands of people.

> Think first: Ilsa gives us her photos and picks a style. What is the simplest thing that draws her?

One call to an image model, with her photos beside the prompt. She picks "office" on the site. Our headshot service sends the model a prompt we have tested for that style, "office portrait, soft light", and her photos.

The model is a **diffusion model**. It starts from random noise and removes a little at each step, until a picture is left. Different noise at the start gives a different picture. The prompt steers what is drawn, and the photos guide the face.

We can't send the photos to a hosted service, because they may not leave us. So we run a model with open weights, one whose files anyone may download, on our own GPUs. A GPU worker is one of those machines and the program that runs on it.

{{figure: first-try}}

Out comes a grey office, good light and a pleasant woman of about the right age. The hair is right. The jaw is narrower, and the eyes are set wider. Ilsa shows it to Runa, who asks: "Who is that?"

Couldn't we cut her face out of a selfie and paste it on an office? It would surely be her face. But it keeps the kitchen's light and the phone's wide lens, so it looks pasted.

A guide gives the model a rough idea of a face. It draws somebody like Ilsa, and she paid for Ilsa.

## Step 2: Learn each face in its own small file {#learn}

The first picture looks like Ilsa's cousin. To draw Ilsa herself, the model has to be trained on her photos: shown them again and again, while its numbers are nudged until it can draw her. Those numbers are its weights.

Runa has ordered too. So where does each face go?

> Think first: Both sisters' faces have to be learned. Where does each one go?

Suppose we train one model on both. Their faces blend, and Ilsa's office picture has Runa's chin. Worse, Ilsa's photos now shape a model that Runa uses. Taking Ilsa out would mean training it again without her.

{{figure: two-faces@together}}

So we leave the shared model alone. For each customer we train an **adapter**: a small file of extra weights that sits beside the shared model and teaches it one face. The usual kind is called LoRA. Her photos are captioned with a made-up word that stands for Ilsa, and the prompt uses that word.

{{figure: two-faces}}

To draw Ilsa, a worker loads the shared model and her file. For Runa, it loads Runa's file instead. To forget a face, we delete its file.

| Option | Verdict |
|---|---|
| Train one shared model on every customer | Breaks: faces blend, and nobody can be taken out |
| Keep using the photos as a guide | Works at a cost: it's faster and leaves no private file, but many customers say it isn't them |
| Train a full copy of the model for each customer | Works at a cost: slightly closer, but slower to learn, and a whole model to store, load and delete each time |
| Train a small adapter for each customer | Our pick |

The guide deserves a fair hearing, because it wins on time and on privacy. Only {{guide_pass_pct}} of its pictures pass for the customer, against {{pass_pct}} with an adapter. We could draw more of them, for about the same GPU time.

But the ones that pass only just look like her. We asked {{eval_people}}, all paid, to judge sets of themselves. Of those, {{guide_bad}} rejected only the guide's set, and {{adapter_bad}} only the adapter's. Step 9 shows how that test works, and we'd run it again for every better guide that comes out.

So we pay: {{train_min}} of a GPU before the first picture, and one more private file. Whoever holds Ilsa's adapter can draw Ilsa. It lives in a private store, beside her photos.

And an adapter learns whatever its photos show. One of Ilsa's fifteen photos is of Runa, at a wedding.

## Step 3: Match every photo to the live face {#live}

Trained on all fifteen photos, some of Ilsa's pictures have Runa's chin again. There's a worse case. Someone sends fifteen photos of a colleague who never agreed.

> Think first: How do we know that the photos show the customer, and that this person agreed?

A tick box that says "these photos are of me" stops neither. Both would tick it. And keeping the face that appears most often drops Runa, but fifteen photos of a colleague all agree with each other.

So we ask who is holding the phone. Before she pays, Ilsa takes a short clip in the app, turning her head as it asks. A face model then turns each face into a **face embedding**: a list of numbers for a face, close for two photos of one person. We'll call them her face numbers.

Each photo's numbers must be close enough to the live face's, or it is refused. The same check wants one clear face, the eyes visible, and more than one angle across the set.

{{figure: uploads@sent}}

Scores run up to 1, and the line is 0.60. Runa's photo scores 0.48 against Ilsa's live face, so it is refused. The sunglasses hide her eyes: refused. Two shots of the same moment teach the same thing twice, so one is dropped. Ilsa sees each reason at once.

{{figure: uploads}}

Twelve photos are left. From each we cut out the face, and the adapter trains on those crops. So it learns less of her kitchen and her friends. The clip and the refused photos are deleted at once.

This costs a minute of her time, and some people give up. The check is also wrong both ways. It refuses some honest old photos, and identical twins pass as each other.

It shows who is holding the phone, not what they agreed to. So the app still asks for consent in plain words, and checks age apart. A replayed clip of someone turning their head needs more, in Go deeper.

Now her adapter is trained on twelve good photos, all Ilsa. It draws the office style. Are the pictures good?

## Step 4: Draw extra, keep the ones that are her {#likeness}

Take five of the pictures Ilsa's adapter draws for her office style. One is a cousin, one has six fingers, and one is a selfie of hers with an office behind it. Over many customers, only about {{pass_pct}} of the pictures are fit to show.

{{figure: five@drawn}}

> Think first: About half the pictures are wrong somewhere. What does Ilsa see, and how many do we draw?

Score every picture before she sees it. The likeness score says how close the picture's face numbers are to her kept photos', on average. The lowest score we accept is the **similarity threshold**, the line. A picture under it is dropped.

Picture 1 scores 0.52, under 0.60: dropped. Picture 2 scores 0.74: kept. Picture 3 has the best score of all, 0.81. Look closer, though. It has the same tilt, the same half smile and the same yellow lamplight on her cheek as one of her selfies. The adapter has repeated a photo, not drawn a headshot.

So a high score isn't enough. A second check compares the face with each of her crops, and drops a picture that nearly repeats one. A third looks for flaws, such as extra fingers. That catches picture 4, which scores 0.71.

{{figure: five}}

Picture 5 scores 0.61: kept, just. A picture stops at the first check it fails, so the answers under that one are left empty.

How many do we draw? We show {{keep_per_style}} for each style. Of {{candidates}} drawn, about {{mean_passes}} pass. An unlucky style, about 1 in 40, still has {{low_passes}}. From those that pass we show the sharpest and best lit, not the ones with the highest score.

That nearly always covers bad luck. It doesn't cover a face the model finds hard, which falls short in most styles at once. A set that is short gets one more round. If it is still short, we deliver what passed, say so, and the customer pays less.

{{unseen_pct}} of what we draw is never shown. About half fails, and the rest is spare. Then we enlarge the chosen ones. Enlarging redraws the eyes and the skin, so they are checked once more.

The face model makes mistakes too, and more of them on some kinds of faces. So a line that suits most people can fail others. For now 0.60 is a guess, for the photos she sends as well as the pictures we draw. Step 9 sets both.

Ilsa opens the office style. She sees {{keep_per_style}}, chosen from all {{candidates}} we drew. Four are fine. The last is picture 5 from above, and she laughs: "That's my sister."

## Step 5: Ask who else it looks like {#closest}

Picture 5 scored 0.61 against Ilsa's photos, so we showed it. Against Runa's photos it scores 0.66. We never asked. No photo of Runa trained the adapter, but it is always a little off, and a little off from Ilsa can be Runa.

> Think first: Picture 5 passed the line for Ilsa and shows Runa. What should the check have asked?

Whether anyone else is closer. Everyone whose photos we hold has face numbers. We keep them in a face search, which finds the nearest faces to a given one. Now the picture check asks it about every picture.

Then what rule? "Nobody else over the line" sounds right. Try it on picture 2. It is plainly Ilsa, at 0.74. But a customer in another town, who has never met her, scores 0.62 against it.

{{figure: whose@anyone}}

That's chance. A face model has a **false match rate**: the share of strangers it takes for the same person. Ours is one in {{stranger_one_in}}. We take {{sets_day}} a day and keep photos for {{keep_days}}, so we hold {{retained}}. Then about {{lookalike_pct}} of customers have such a stranger among the rest.

That half is for strangers who match evenly. People of the same age, sex and background match more often. Then fewer customers have a lookalike, but each of them has more, and loses more good pictures.

So we ask who is closest. If another customer is closer than Ilsa, the picture goes.

{{figure: whose}}

Picture 5: Ilsa 0.61, Runa 0.66. Dropped. Picture 2: Ilsa 0.74, the stranger 0.62. Kept.

Couldn't we just raise the line to 0.70? Picture 5 would go, and so would many good pictures of Ilsa. A face the model scores low would never fill a set.

The cost: one service now holds everybody's face numbers. It answers only with an id and a score, and only to this check. Customers agree to this one comparison when they sign up, and it never trains or draws anything. If the search is down, the set waits. We don't skip the check.

It also sees only the people we hold now. If Runa had never ordered, or her face numbers were already deleted, picture 5 would pass. Then only Ilsa's own line and a "not me" button are left.

Sisters lose more pictures this way, so they need a second round more often. And all this looks at pictures already drawn. What if a worker opens Runa's file for Ilsa's job?

## Step 6: Let a job open one customer's files {#apart}

A bug in a worker mixes up two orders. Ilsa's office job asks the store for Runa's adapter, and the store hands it over. It trusts the worker to ask for the right one.

{{figure: wrong-row@trusted}}

> Think first: A bug makes Ilsa's job ask for Runa's file. What refuses it?

Not the worker. We test its code, and a rare bug still gets through. Encrypting the files doesn't help either, if the store unlocks them for any worker it trusts.

So the store decides. Every job gets a **job token**: a signed note that names one customer, what the job may do and when it ends. Signed means the store can tell if anyone made it up or changed it. Each customer has their own folder. The store checks the token on every read and write, and refuses any other folder.

{{figure: wrong-row}}

Ilsa's job carries "Ilsa, read and write her files, until 19:40". The bug asks for Runa's adapter. The store reads the token, refuses, and raises an alarm. The job fails and runs again. Ilsa waits a little longer, and nobody sees Runa.

| Option | Verdict |
|---|---|
| Keep an owner's id on every file, and look it up in the worker | Breaks: the bug is in the code that does the looking up |
| Give each customer a machine of their own | Works at a cost: the strongest wall, but every set waits minutes while a machine starts and fetches the model |
| A signed token for each job, checked by the store | Our pick |

The store guards files. It can't guard what is already loaded. An adapter left in a GPU's memory from the last job never passes the store. So each job runs in a new process, a fresh run of the program with empty memory. The price is that every job loads the shared model again, {{load_s}} from the worker's own disk.

Each adapter is saved with its customer's id inside. Before it draws, the worker checks that this id is the one in its token.

The rule about other customers' models is kept the same way. A job that trains anything shared can't get a token at all.

This moves the trust to one place: whoever can sign a token can open anything. So signing gets a small service of its own, the token signer. Its key never leaves it, and only the headshot service may ask it.

The right files, the right face, the right checks. It's Tuesday evening, and Ilsa has paid. How long does she wait?

## Step 7: Draw a set on four GPUs {#split}

One GPU loads the model, learns Ilsa's face, then draws and enlarges her set. That takes {{set_gpu_min}}, with nobody ahead of her. We promised {{set_target_min}}.

> Think first: One GPU can't finish a set in time. Which part of the work can be shared out?

Learning a face takes {{train_min}}. It's done in many short steps, one after another. Four GPUs could share each step, but they'd have to agree after every one. It would get faster, by much less than four times.

Drawing is different. Each style needs only the finished adapter, and none needs another style. So the drawing can be shared out.

We make the set several jobs in a job queue, which holds jobs until a worker takes one. Only then is the job's token signed, so a long wait can't use it up. One job learns the face. When the adapter is saved, the headshot service puts in drawing jobs for {{set_gpus}}, two styles each. This is **fan-out**: handing the parts of one piece of work to several workers at once.

{{figure: one-set}}

The drawing now takes {{drawing_wall_min}} instead of {{drawing_min}}, and Ilsa has her set {{split_min}} after paying. Each job loads the model again, so a set now uses {{split_gpu_min}} of GPU time in all.

Couldn't we hold four GPUs for her from the start? The set would be no faster. Three of them would stand idle while the first one learns, {{idle_gpu_min}} in all, more than the set itself uses. The GPU that learned her face may take one of the four jobs.

That leaves {{spare_min}} for what goes wrong. One more round of every style takes {{extra_round_min}} on four GPUs, loading included, so a face that is hard to draw still fits.

A set is ready when every style has reported. The headshot service keeps each style's state with the order, and Ilsa's screen shows each style as it arrives.

If a worker dies, its styles go back in the queue and are drawn again elsewhere. Each picture has a fixed name, from the order, the style and its number. So a repeat replaces the first, and nothing shows up twice.

All of this needs a free GPU the moment Ilsa pays. She pays in the busiest hour of the evening.

## Step 8: Start the GPUs before the evening {#evening}

An average hour keeps {{average_gpus}} busy. Suppose we run just those. The busiest hour brings {{peak_factor}} the work they can do. By the end of it, the last order waits at least {{average_wait_h}}. The busy hours around it add more.

{{figure: one-evening@average}}

> Think first: The rush comes every evening. When do we start the GPUs, and how many?

Adding machines when the queue grows is too late here. A GPU takes {{gpu_start_min}} to be ready, mostly to start the machine and fetch the shared model to its disk. And a set has {{spare_min}} to spare.

| Option | Verdict |
|---|---|
| Run enough for the average hour | Breaks: after the busiest hour, orders wait at least {{average_wait_h}} |
| Add GPUs when the queue grows | Breaks: they arrive after the waiting sets are late |
| Keep the evening's GPUs all day | Works at a cost: {{always_on_day}}, and most stand idle most of the day |
| Start them before the evening | Our pick: about {{follow_day}} |

The rush comes at about the same time every evening. So a fleet planner reads the last weeks' orders, hour by hour, and starts the GPUs before the orders come. This is **scheduled scaling**: starting machines ahead of a rush that comes at a known time.

{{figure: one-evening}}

Halvern's busiest hour starts at 19:00. At 18:40 the planner asks for its last big step, so those GPUs are ready ten minutes early. Ilsa pays at 19:10, and a GPU is free. At night the planner stops them, each after its last job.

How many? The busiest hour keeps {{peak_gpus}} busy, and we run {{fleet}}. So {{busy_share_pct}} of them are busy, and orders almost never wait. The spare ones do the extra rounds, which no sum here counts. And they're for an evening busier than the curve said, up to about a third.

Past that, a queue forms. The planner adds GPUs then too, and new customers see an honest time before they pay. A curve knows ordinary evenings, not the one after a famous person posts about us.

The cloud may also have no GPUs left when we ask. So the evening's share is reserved ahead. The fee for that comes on top of the {{follow_day}}, and it can be large.

Now look at where the time goes. Learning the face takes {{train_share_pct}} of it. An engineer tries a shorter one, and Ilsa's pictures still look fine.

## Step 9: Test on people who agreed to it {#volunteers}

Learning a face for {{short_min}} instead of {{train_min}} would save {{short_saves_pct}} of the GPU time. One set looks fine. Does it work for everyone? We may not find out on customers' photos.

> Think first: A shorter training would save money, and one set looks fine. What would you check before switching?

Not the average likeness score. The face model that gives the score is itself worse on some faces, and an average hides a small group. Our own team can't judge either. They don't know these people, and only the person can say "that isn't me".

So we keep an **evaluation set**, a fixed set of cases that every change is tried on before it ships. Ours is made of people: {{eval_people}}, who are paid and gave us their photos for this in writing.

Each gets two sets, one made each way, through the whole pipeline. They judge both without knowing which is which. Would you use this set? Is anyone in it not you? We count the people who reject only one of the two.

{{figure: judged@everyone}}

{{all_new_bad}} reject only the shorter training's set, and {{all_old_bad}} only the full one's. If the change did nothing, each of them would be a coin toss. A lead from coin tosses stays under {{all_luck}} about 19 times in 20. Ours is {{all_lead}}. So we see no clear difference, which doesn't prove there is none.

Then we look at each group of faces: by skin tone, age, glasses, beard and head covering.

{{figure: judged}}

In the group with the darkest skin, it's {{group_new_bad}} against {{group_old_bad}}. That's a lead of {{group_lead}}, where luck stays under {{group_luck}}. The shorter training looks worse for these people, and the average hid it. So it's held back.

Why count people, and not pictures? One person's pictures succeed or fail together. Forty bad pictures of one face are one failure, not forty.

Each group has at least {{group_people}}. That finds a large drop like this one, and a small one can still hide. And with many groups, one may look bad by luck. So we run that group again, with new volunteers where we can. Asking the same people would only rule out unlucky drawing. If the gap is still there, the change is rejected.

The volunteers also set the likeness line. They judge some of the pictures the checks dropped, too. We put the line where most pictures they call "not me" fall under it, and few they accept do. We check that in every group, not just overall. Their own old photos, and those of their sisters and brothers, set the line for uploads the same way.

Paying them costs {{eval_pay}} for one comparison, far more than its GPU time. So automatic scores come first, and people judge only what passes those. Volunteers may leave as well, and then their photos are deleted like anyone's.

Ilsa has her headshots, and a new photo at work. On Friday she presses "delete everything about me".

## Step 10: Delete from a list of every copy {#every-copy}

Ilsa can see her photos and her headshots, {{seen_copies}}. Delete those, and {{hidden_copies}} are left: a cropped face from each photo, her adapter, and her face numbers in the search.

{{figure: her-files@seen}}

> Think first: Ilsa presses "delete everything". How do we know what everything is?

Could we search every system for her id? That only looks in the places we thought of. We'd never know what we missed. Deleting her folder is closer. It still leaves her face numbers in the search, and whatever a running job writes a minute later.

So we keep a **deletion manifest** for each customer: a list of every copy we hold, written as each copy is made. We'll call it her copy list. Each entry is written before the copy itself. A crash can then leave an entry with no file, which is harmless. It can't leave a file with no entry.

{{figure: her-files}}

Ilsa's list has {{listed_copies}}: {{selfies}}, as many crops, {{set_keep}}, one adapter and her face numbers.

When she asks, the request goes into the job queue, so a crash can't lose it. Then four things happen, in this order:

1. The headshot service has the store block her. From then on every token of hers is refused, so a running job can't write a new copy.
2. An eraser goes down her list, and deletes the copy behind each entry.
3. It asks for each one again. It must be missing.
4. She gets a receipt.

The pictures she was never shown went when her set was delivered. Runa's list isn't touched.

Every part that keeps anything must use the list. A cache that somebody adds next month won't be on it. So each night a job compares the store with the lists, and reports any file in the store that no list knows. It can't see a copy kept elsewhere, such as on a worker's disk. Go deeper has a test for that. Logs hold ids and scores, never pictures. The payment record stays, as the law asks, and the receipt says so.

By Saturday every live copy is gone. But Thursday night's backup still holds {{backup_copies}}: all of it but her face numbers, which we never back up.

## Step 11: Destroy her key to reach the backups {#backups}

Each night's backup is a copy of everybody, kept for {{backup_days}}. Thursday's holds Ilsa beside Runa. If a disk fails next week and we restore from it, Ilsa's photos are back.

{{figure: last-night@open}}

> Think first: Thursday's backup holds both sisters. How do we remove one from it?

| Option | Verdict |
|---|---|
| Wait until the backups expire | Works at a cost: her photos can be read for {{backup_days}} more, and a restore brings them back |
| Rewrite every backup without her | Works at a cost: every kept backup of every customer is opened for each person who leaves, and a slip damages the copy we rely on |
| Give each customer a key, and destroy hers | Our pick |

Every customer gets a key of their own, and every file is encrypted with it before it's first written. So a backup only ever holds locked files. A key service keeps the keys, away from the store and its backups. The store asks it for Ilsa's key only for a job whose token names Ilsa, and unlocks her files itself.

To reach her files in every backup at once, we destroy that key. This is **crypto-shredding**: destroying the key that locks a file, so every copy of it becomes unreadable.

{{figure: last-night}}

Runa's files open as before, with Runa's key. One key for everybody wouldn't do: it would have to survive for Runa, and it opens Ilsa's files too.

We don't destroy the key at once. It can't be undone, and the request may come from a stolen account. So we wait {{key_wait_days}} after the live copies are gone. Her receipt names the date, {{key_gone_days}} after she asked.

If a thief did press delete, a backup gives Ilsa her files back until that day. A restore after a failed disk would bring back everyone who left. So it first reads the list of deleted customers, and removes them again before anyone is let in. That list is kept outside the store and its backups: a copy from Thursday wouldn't have Ilsa on it.

What does this cost? The key service is now in the path of every read. When it's down, no set is made. The keys' own backups must lose her key too, which Go deeper covers.

The face search isn't in the backups, so after a loss we build it again from the crops we still hold. And we can't reach what Ilsa has downloaded.

One gap is left. When photos go after {{keep_days}} unasked, one key can't be destroyed, since it also locks the headshots. A second key closes that, in Go deeper.

That's the final design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. First, Ilsa's photos come in.

{{figure: flow-photos}}

Then her set is made.

{{figure: flow-set}}

And on Friday, she asks to be forgotten.

{{figure: flow-delete}}

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on what makes this question different: two faces kept apart, a check that asks who this is, and a deletion that reaches the backups. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: who is in the photos, how fast, what deletion covers |
| 8 | Steps 1 and 2: photos as a guide, then a small file for each face |
| 11 | Steps 3 to 5: the live face, the checks, and who else it looks like |
| 9 | Steps 6 to 8: one customer for each job, four GPUs, and the evening |
| 5 | Step 9: test on volunteers, one group at a time |
| 7 | Steps 10 and 11: every copy, then the backups |

Name what happens to the other sister before each fix.

Expect a push on why you train at all, when a guide is faster. Others ask about identical twins, a fake live face, a GPU that dies halfway, or a restore of the keys. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We followed Ilsa's photos in and out again, and kept asking about Runa.

1. A cousin's face: photos beside a prompt only guide the model.
2. Two faces in one model: a small file for each customer, and a shared model that never changes.
3. A photo of someone else: match every photo to a live face.
4. A copy and six fingers: draw extra, score each picture, and check for copies and flaws.
5. Her sister in the set: drop a picture if another customer is closer.
6. The wrong file: a token for each job, checked by the store.
7. Too slow on one GPU: learn on one, draw on four.
8. A wait of hours after the rush: start the GPUs before the evening.
9. A change that hurts one group: volunteers judge sets of themselves, and we count people.
10. Copies she can't see: a list of every copy, written before the copy.
11. Last night's backup: a key for each customer, and hers destroyed.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### Sisters, brothers and identical twins {#near-twins}

Suppose most of Ilsa's job comes out closer to Runa. A few such pictures are normal for sisters. Most of a job isn't.

{{figure: stopped-job}}

So when more than half of a job's pictures are closer to one other customer, we stop it, show nothing and call a person. That's what a mixed-up file looks like. Her own line already blocks most of those pictures, since Runa scores about 0.48 against Ilsa. Stopping the job tells us why they failed.

The person looks at two things. Which adapter did the job load? And whose photos did it learn from? If both are right, the adapter caught what the sisters share and missed what sets Ilsa apart. We ask Ilsa for more varied photos and learn again.

Where should that share sit for real sisters? The volunteers include sisters and brothers, so their sets show how much of a normal job goes the wrong way.

Ilsa is never told that a picture looked like Runa. That would tell her Runa is a customer. She sees "we need a few more photos".

Identical twins pass as each other, in the live check and in this one. No face model of ours can fix that, and we say so in the consent text.

### A fake live face, and children {#fake-live}

The live check asks who is holding the phone. So someone will hold up something else.

{{figure: held-up}}

A printed photo can't turn its head. A clip of someone turning can, so the app asks for turns in a new random order each time. A made-up face, fed in place of the camera, can follow any order. Against that, we accept clips only from our own app on a phone that can prove the app wasn't changed.

On top runs a liveness check, a model that looks for signs of a screen, paper or a mask. It's wrong both ways too. So we measure it on staged attacks and on the volunteers, and three failed tries send the case to a person.

Children need their own check. A model estimates age from the clip, and it's off by a few years. So anyone it puts near eighteen is asked for proof of age, and refused without it.

Last, every headshot carries a mark in the file that says a model made it.

### A GPU dies while it learns a face {#dead-gpu}

A GPU dies nine minutes into learning Ilsa's face. Starting again would take {{train_min}} more, and she has {{spare_min}} to spare.

{{figure: last-save}}

So the worker saves the half-learned adapter every minute. A new worker goes on from the last save.

How does anyone notice the death? Each job is held under a lease, a claim that runs out unless the worker renews it. Ours runs out in half a minute. Then the job goes to the front of the queue. Half a minute lost, a model loaded again and a minute repeated still fit in the time to spare. If the set also needs an extra round, it comes a little late, and she is told.

A save is written under a new name and only then marked as complete. So a half-written one is never used. The saves are copies of her face too: they go on her copy list, and are deleted when the adapter is done.

### When a queue forms anyway {#queue-anyway}

One evening is twice as busy as planned, and the spare GPUs run out. Now a set stands in the queue twice: once to learn the face, and once to draw.

{{figure: two-queues}}

Should drawing jobs go first? Ilsa's set is nearly done, and a few short jobs finish it. (The picture shows two of her four.) So sets already learned are done sooner. But every GPU that draws isn't learning, so new sets wait longer, and the slowest sets get slower.

We take that trade: a customer who already sees progress minds waiting more than one who was told a time before paying.

The real relief is elsewhere. The volunteers' runs stop first. The planner adds GPUs. And the order page works out the time from the queue, and shows it before anyone pays. Those who paid and get a late set are told, and pay less.

### Testing the walls between customers {#test-the-walls}

How do we know that no job can open another customer's files? We try, all the time.

{{figure: made-up-pair}}

Two made-up customers order every day, and their jobs are sent to the same worker, one after the other. On every release, one job asks for the other's folder and must be refused. Another leaves an adapter in memory on purpose. And the source list of every shared model is searched for files from the private store.

One tempting change breaks all this: a cache of recent adapters on each worker, to save loading time. It skips the store's token check. It's on no copy list. And it outlives a deletion. The nightly comparison looks only at the store, so it would never see it. So the test also looks at each worker's disk between jobs, and finds it empty.

### When nobody asks for deletion {#nobody-asks}

Most customers never press delete. Their photos, crops, adapter and face numbers go {{keep_days}} after delivery anyway. The headshots stay until they say.

But with one key for each customer, the backups would hold those photos for {{backup_days}} more, readable. We can't destroy the key, because it also locks the headshots.

{{figure: two-keys}}

So each customer gets two keys: one for what we learned from, and one for the headshots. The first is destroyed by itself. The second goes when the customer asks.

This has a price. A customer who comes back next month for one more style has to send new photos.

### The keys have backups too {#key-backups}

If the key service loses its keys, everyone's headshots are gone. So it needs backups of its own. But restore an old one, and Ilsa's key is back.

{{figure: key-restore}}

Keys are tiny, so their backups can be written again. When a key is destroyed, it's removed from the kept copies too, and those are few. We also keep a list of destroyed keys, by customer id, in a separate place. After any restore, the key service reads that list and destroys those keys again before it answers anyone.

The store holds a customer's key in memory while a job of theirs runs. It drops the key when the token ends, so a destroyed key is gone from there too.

### A customer says it isn't them {#not-me}

Every check passed, and a customer still says "that's not me". They're right more often than our score is.

{{figure: report}}

Two kinds of report hide in that button. In one, the photos were ten years old. They passed the live check, and gave a younger face. That customer gets a second set from newer photos, or the money back.

In the other, they see somebody they know. That goes to a person at once, who looks at which files the job opened.

Reports are counted by style and by version. If a style's reports rise after a release, that style goes back to the last version, and then to the volunteers. A reported picture is never used to train or tune anything. It's a customer's photo, and we promised.
