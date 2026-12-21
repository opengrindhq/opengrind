## The question {#question}

Build a system that checks whether a face in a photo matches an identity already enrolled, for unlocking a personal device or opening a building gate. A wrong match lets the wrong person in, so false accepts must stay very rare, and the answer must come back within a moment. Cover the goal and the privacy limits, how faces are captured and enrolled, how the matching decision and its threshold are set, how you would measure errors across different groups of people, and how the system is served and updated.

{{figure: question}}

We'll follow one person through one day. Maya works on floor 5 of the Alder Street building. She enrolled at its reception on her first day, fourteen months ago.

On a wet Tuesday in March she unlocks her phone on the train at 7:58. At 8:52 she walks into gate lane 3 with her hood up, and it should open. A minute later her younger sister Lina, who isn't enrolled, walks into lane 4 for a meeting at 9:00. That lane should stay shut.

At 8:55 Tomas, a courier of 63, walks into lane 2. The enrolled face most like his is Gil's, 66, from floor 2. At 19:40 someone holds a tablet showing Maya's profile photo up to lane 3. That evening, Lina picks up Maya's phone.

Here's one problem to keep in mind. A refused face shows itself, because the person taps a badge. A stranger let in looks like any other entry, and nobody ever reports it. Step 11 comes back to that.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Where does it run? | Two products. Face unlock on a phone, and hands-free gate lanes in the office buildings we serve. The same kind of network does both. |
| Does the person say who they are? | On a phone, only the owner is enrolled. At a gate nobody taps or types anything. The gate must find the face among everyone enrolled in that building, or decide it is nobody. |
| How many people and entries? | About {{enrolled_total}} enrolled across {{sites}}. Alder Street has {{site_people}}, each passing a lane about {{entries_per_person}}. About {{strangers_per_site}} who aren't enrolled walk into a lane at each building: visitors and couriers. |
| Which mistake is worse? | Letting the wrong person in. On a phone, a stranger may get in at most one in {{phone_one_in}}. At a gate the building's owner prices it: one stranger let in costs as much as {{stranger_price}}. Anyone refused taps a badge or types the passcode, which costs seconds. |
| How fast? | The lane opens within {{budget_ms}} of a face coming into view, so people don't break stride. |
| Where may faces live, and what may we train on? | A phone keeps its owner's face in protected hardware, and nothing leaves it. A building keeps its people's faces encrypted on its own controller, and no photos unless the person agrees. Training uses only faces given with consent and an end date. Anyone may withdraw and be deleted. |
| Who attacks it? | People holding up a printed photo, a screen or a mask, and a thief who keeps trying a stolen phone. |
| Must every kind of person be served the same? | Yes. The promise must hold for each group: age, sex and skin tone, and for each camera and light. |

So we build one kind of network for two products. Each answers "this person" or "no", in time, and keeps wrong yeses very rare.

What does doing well mean? We count both mistakes: strangers let in, and staff refused, who then tap a badge. {{fig:goal}} shows how each is counted, live and before a release.

{{figure: goal}}

Two promises sit beside that. The answer comes in time. And the promise on strangers holds for every group of people, not only on average.

We leave out searching crowds or street cameras, and watch lists. The badge system, the door hardware and the phone's passcode are someone else's. So is tailgating, one person following another through an open lane.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{site_people}} at Alder Street.** A gate has no name to check. It compares a face with everyone enrolled there, and each comparison is a chance to match the wrong person.

**One in {{phone_one_in}}.** That's the phone's promise for a single try. Every cut, test and count is sized to show a rate this small.

**{{strangers_per_site}} at each building.** People who aren't enrolled still walk into lanes. This turns a rate into strangers let in each day.

**{{volunteers}} to test on.** They are kept out of training. They decide how small a rate we can show, and for which groups.

{{all-numbers}}

## Step 1: Compare the face with the enrolment photo {#pixels}

Maya walks into lane 3 with nothing in her hands, and the lane must decide. No network is trained yet. The building has her enrolment photo from her first day, and her badge.

> Think first: Nothing is trained yet. How could the gate tell that the face in lane 3 is Maya?

Start with what needs no training. The lane camera finds the face, lines up the eyes, and shrinks it to a small grey picture. A lane unit, a small computer beside each lane, compares it pixel by pixel with each enrolment photo. If the closest photo is close enough, the lane opens.

The pixel distance says how different two pictures are, and 0 means the same picture. The lane opens under a cut, the threshold the question asks about. Anyone can see why it said yes. The badge reader stays beside the camera to the end, as the way in for anyone the face can't settle.

Try it on two faces from the morning, in {{fig:three-faces}}. Maya at 8:52 has rain on her face and her hood up, lit from one side. She is 0.41 from her enrolment photo. Lina at 8:53 is dry, under lights like the enrolment desk's, and she is 0.27 from Maya's photo.

{{figure: three-faces}}

Pixel by pixel, the sister is closer than Maya herself. Pixels measure light, angle, a hood and a haircut as much as who it is. Any cut that lets Maya in at 0.41 lets Lina in at 0.27.

What about measuring the face, the gap between the eyes or the length of the nose? A turned head or a smile changes every measure more than the difference between two sisters.

We need a distance where one person's faces sit together whatever the light, and other people's sit apart. Nobody can write that by hand.

## Step 2: Turn each face into a point {#face-points}

Maya in the rain is further from her own photo than Lina is. Who it is matters little beside light and angle, and no measure we write finds it. So we learn the distance from many people.

> Think first: How can a network recognise Maya if it has never seen her?

A network reads a face and gives {{vector_values}}: a point. That list is an **embedding**, the list of numbers a network gives for a face, a point where one person's faces land together.

Two points are compared by the angle between them. The score is 1 for the same direction and 0 for unrelated, so higher means more alike. That's the other way round from step 1, where a lower distance meant closer.

How do we train the network? Here are three ways.

| Option | Verdict |
|---|---|
| A classifier that names everyone enrolled at Alder Street | Breaks: every new hire needs a new model, and Lina has to come out as somebody, most likely Maya |
| Train on pairs, same person or not | Works at a cost: nearly every pair drawn from so many people is easy, so most of the training teaches nothing |
| A classifier over consented training volunteers, kept only for its point | Our pick: nobody at a gate is in it, so a new hire needs no new model |

Rows 1 and 3 both sort photos into people. The difference is whose. Row 1 sorts into the people at the gates, so its answer is always one of them. Row 3 sorts into volunteers who will never stand at a gate, and keeps only the point.

We train on {{train_people}}, about {{photos_each}} each. The network's last layer, the sorting layer, picks which of those people a photo shows. Training also keeps a gap: a photo must score clearly higher with its own person than with the nearest other one.

After training, the sorting layer is thrown away, and we keep the numbers that fed it: the point. Go deeper says why the gap matters.

The network never needs to have seen Maya. It has learned what makes faces differ, so her faces land near each other too. Enrolment keeps her point, and each new face is compared with it.

{{figure: face-space}}

{{fig:face-space}} shows the morning again. Maya in the rain scores 0.71 against her enrolment point. Lina scores 0.48, and a stranger off the street 0.02. The order is right now: Maya, then her sister, then everyone else.

A network trained to find faces in photos wouldn't do this. It learned where faces are, not whose, and to it two sisters are just two faces.

This has two costs. It needs photos of {{train_people}}, each given with permission. And a point means something only beside points from the same network, so a new network makes every stored point useless. Step 10 deals with that.

So whose faces are these, and who says which photo belongs to which person?

## Step 3: Train only on faces people agreed to give {#identities}

The network learns who is who from {{train_people}} people's photos. Every one must be given with consent. And the network learns whatever the names say, right or wrong.

> Think first: Where do a million people's labelled faces come from, and what is wrong with the labels?

Not from the web. Photos named by their captions were never agreed to, which breaks the privacy promise, and captions often name the wrong person. Not from the gates either. There the name is the gate's own guess, so any stranger it let in would be taught as that person.

So we collect from paid volunteers. Each proves who they are, agrees in writing, and sets an end date. A photo's label is the person who gave it. A volunteer who withdraws leaves the set before the next training run.

Labels still go wrong. About one in {{wrong_photo_one_in}} is someone else: a sister in a shared shot, or two volunteers filed under one name. That's {{wrong_photos}}. Photos filed under the wrong person are called **label noise**.

Here it does real harm. The network keeps a gap between people, so a wrong photo pulls two people together. In {{fig:far-photo}}, one volunteer gave 24 photos, and one of them is her sister. Left in, it teaches the network that the two sisters are one person, the mistake that would let Lina into Maya's phone.

{{figure: far-photo}}

So each photo is compared with the centre of its person's other photos, using points from the network trained last time. The far ones go to a person who checks them. Here the sister sits far from the other 23, and she is taken out. A sister is still the hardest photo to catch, since she sits nearer than a stranger would.

A second source teaches the hard cases. A gate refusal that ends in a badge tap is a face the network got wrong, and the badge, not the gate, names it: Maya, refused in the rain. We keep these only with her consent. A borrowed badge makes one of them wrong, so they are checked the same way.

Volunteers cost money and time, and they skew young. So who agrees decides who the network knows well, and step 7 finds out what that does. Checking far photos also drops some real hard cases. And a network trained before someone withdrew keeps what it learned until it is replaced.

Now the network is trained. Maya's own point must be stored at Alder Street, and someone must be sure the face is hers.

## Step 4: Enrol a face only after proving whose it is {#enrol}

On Maya's first day, Alder Street must store her point. If anyone could stand at a camera and say "I'm Maya", the gate would open for them ever after.

> Think first: What must happen before Alder Street stores a point under Maya's name?

Identity is proven once, at enrolment, as {{fig:enrol-desk}} shows.

{{figure: enrol-desk}}

1. At reception, a person checks Maya's ID against the record HR sent.
2. They watch three captures at a desk camera. These score 0.93, 0.95 and 0.94 against each other, so they agree.
3. Their points are averaged into her **template**, the stored point that every later face of hers is compared with.
4. The template is encrypted on the site controller, the building's own computer for its lanes. With it go who approved it, which network made it, and when.

Maya also signs a consent. It says what is kept and for how long, and whether her enrolment photos may be kept, encrypted, for a later network.

On a phone the proof is the passcode, and the template never leaves the phone's protected hardware. Nothing about it reaches us.

Deleting is part of the design. When Maya leaves or withdraws, her template is removed from every gallery, the set of templates a building stores, within minutes. Her photos go too, and the deletion is logged.

Two shortcuts fail. Letting new staff enrol at any lane means whoever stands there first owns the name. One central store of everyone's photos keeps photos nobody agreed to, and gives an attacker every building at once.

The cost is a person at reception for every new hire. And a template is only as good as the check behind it. One enrolled under the wrong name opens the lane for the wrong person until someone notices, which is why the approver is logged.

From now on, Maya's faces are scored against her template. Her phone scores her 0.78 at 7:58, and Lina 0.46 that evening. Where does the line between yes and no go?

## Step 5: Set the phone's cut from strangers' scores {#cut}

A stranger who picks up Maya's phone may get in at most one in {{phone_one_in}}. Maya scores 0.78, and Lina 0.46. The phone needs a cut, the score at or above which it opens.

> Think first: A stranger may get into Maya's phone once in a million tries at most. How do you find the score that keeps that promise?

Count strangers' scores, not owners'. We keep {{volunteers}} out of training, captured on phones and at gates. They are split off as whole people, with families kept on one side, so nobody's sister trained the network that is tested on her.

Then they are split again, the same way, into two halves. One sets every cut. The other is kept for step 8's release check, so no cut is tuned to it.

Every pair of two different volunteers in the first half is a stranger trying someone else's phone. That's {{stranger_pairs}}. We set the cut where strangers beat it at most one in {{phone_one_in}}, and that's 0.55. This share is the **false match rate**: the share of comparisons of two different people that score above the cut.

{{figure: two-hills}}

{{fig:two-hills}} shows both kinds of score. Of the {{stranger_pairs}}, about {{pairs_above_phone_cut}} score above 0.55. Maya at 0.78 is in. Lina at 0.46 is out.

Then read the owner's side at the same cut. Owners are refused {{loose_refused_pct}} of the time, and type the passcode. A cut at 0.45 would refuse Maya less often, and would let Lina into her sister's phone.

Two tempting readings fail. The score isn't a chance: 0.78 doesn't mean 78 in 100 that it's Maya. It's an angle between two points, and only counts at a cut say how often it's wrong. And a cut where both mistakes are equally common is the wrong trade, since a stranger in the phone costs far more than a typed passcode.

A phone checks one claim, its owner, so each try is one comparison. The cut moves both mistakes, and stricter refuses Maya more often. A rate counted on volunteers is only as good as their likeness to real users. And pairs share people, so the count is less sure than its size says, which step 8 takes up.

At the gate, though, nobody says "I'm Maya".

## Step 6: Search everyone at the gate, and allow nobody {#search}

At 8:55 Tomas walks into lane 2. Nobody names themselves at a gate, so his face is compared with all {{site_people}} enrolled at Alder Street, and each comparison is a chance to match. At the phone's cut, one in {{loose_search_one_in}} matches somebody. That's {{loose_in_per_day}} let in every day, and Tomas is one of them, at 0.57 against Gil.

> Think first: At the gate nobody says who they are. What changes when one face is compared with everyone enrolled?

Taking the closest template, whoever it is, fails at once. Everyone has a closest template. Lina's is Maya's, so every stranger would walk in as somebody.

So search, and let "nobody" be an answer. The site controller compares the lane's point with every template at Alder Street, and takes the best. The lane opens only if the best clears a stricter cut. Otherwise the answer is nobody, and the person taps a badge or goes to reception.

This is **open-set identification**: finding a face among everyone enrolled, where "nobody" is a right answer.

| Option | Verdict |
|---|---|
| Keep the phone's cut | Breaks: {{loose_in_per_day}} get in at Alder Street, Tomas among them |
| Tap a badge first, then check the face against that one person | Works at a cost: one comparison again, but the lane isn't hands-free. It stays the way in for anyone refused |
| One gallery of everyone, so anyone can enter any building | Breaks: a stranger is compared with {{enrolled_total}}, and one in {{central_search_one_in}} gets in |
| The cheapest cut at the owner's price, with nobody as an answer | Our pick |

How strict? That's a price. Each step stricter keeps out more strangers and refuses more staff. The owner prices one stranger let in at {{stranger_price}}, so we price a day at Alder Street at three cuts, in {{fig:day-prices}}.

{{figure: day-prices}}

The phone's cut costs {{loose_cost}} a day, nearly all of it strangers let in. One in {{mid_one_in}} costs {{mid_cost}}.

A stricter cut, one in {{strict_one_in}}, refuses {{strict_refused_pct}} of staff. It pays {{taps_per_kept_out}} for each stranger it keeps out. The owner prices a stranger at only {{stranger_price}}, so we take one in {{mid_one_in}}, a cut of 0.62.

At 0.62, Tomas's best match is too low: nobody. Lina's best is Maya at 0.48: nobody. Maya at 0.71 walks through.

Searching every template is cheap: one search is {{search_mults}}, about a millisecond. An approximate index could skip Maya's template, and Go deeper shows we don't need one.

Staff are refused more often: {{mid_taps}} a day here, not {{loose_taps}}. And each comparison must keep a far rarer promise. A stranger gets {{site_people}} chances to match, so for one stranger in {{mid_one_in}}, each chance must be {{site_people}} times rarer: one in {{mid_pair_one_in}}.

Only about {{pairs_above_gate_cut}} of the first half's pairs score that high, and they share people. So the cut is read off a curve fitted to the strangers' tail lower down, where pairs are many.

The cut was set on the first half's volunteers together. Tomas is 63. Is one in {{mid_one_in}} true for strangers like him?

## Step 7: Read the errors for each group of people {#groups}

Read the first half's volunteers by group, starting at the phone's cut, where matches are many. There, strangers over 60 match somebody {{older_loose_seen}} times, {{older_times}} as often as their share. At 0.62 that's one in {{older_one_in}}, not one in {{mid_one_in}}.

The total about kept the promise because most volunteers are young. Tomas, at 63, is in the group it fails.

> Think first: The gate keeps its promise over all volunteers. Who could it still be failing?

{{figure: group-bars@first}}

Why read the factor at 0.55? At 0.62 the older group matched only {{older_seen}} times, from a handful of people: enough to see a problem, too few to size it. From {{older_loose_seen}} matches, the factor is {{older_times}}, give or take {{older_times_spread}}. Using it higher up assumes the older group's scores tail off as fast as everyone's, and step 8 tests that.

So every rate is reported for each group: age band, sex and skin tone, and each camera and light. An error rate that differs from one group of people to another is a **demographic differential**. The network learned less about faces it saw less. In those groups, strangers look more alike to it, and score higher.

Why not give each group its own cut? That needs a sensitive group stored for everyone enrolled. Worse, the group that matters is the stranger's, and nobody knows it. The lane compares Tomas with Gil's template, and doesn't know Tomas's group, so it could only use Gil's.

So the gate keeps one cut, set where the worst group keeps the promise. The curve fitted in step 6 gives {{raised_drop}} fewer matches at 0.64 than at 0.62. That brings the older group to about one in {{older_raised_one_in}}.

{{figure: group-bars}}

Maya at 0.71 still walks through. Staff are refused {{raised_refused_pct}} of the time instead of {{mid_refused_pct}}, so Alder Street sees {{raise_taps}} more a day.

Step 6 refused a stricter cut as dearer than the owner's price, and this raise costs about as much per stranger kept out. We pay it for another reason: the promise must hold for every group, and no price decides that. It lasts until the cause is fixed, with more older volunteers in training and the next network checked group by group.

But 0.64 was read off a curve, on the half that set it. Does the older group keep the promise on people the cut has never seen?

## Step 8: Count enough strangers to trust a rate {#trials}

Now count the second half, which set no cut. Each volunteer there can be searched against everyone else in the half, about {{searches_per_person}} galleries the size of Alder Street's. Its older group's {{older_volunteers}} give {{older_searches}}, and none matched at 0.64. To show one in {{mid_one_in}}, we need {{searches_needed}} with none.

> Think first: None of the older group's searches matched. Does that prove the promise?

Zero mistakes proves a rate only as small as the count allows. Suppose the true rate were one in {{mid_one_in}}. Then {{searches_needed}} would show at least one match {{sure_pct}} of the time. So zero in that many shows the rate is under the promise, at that confidence.

That shortcut is the **rule of three**: with none seen in n tries, the rate is under three in n, 95 times in 100. Zero in the older group's {{older_searches}} shows only one in {{older_bound_one_in}}. A group exactly at the promise would show zero in {{older_searches}} about one time in {{older_zero_one_in}}. So this zero proves little yet.

{{figure: enough-searches@count}}

Searches aren't independent tries, either. A person with a double, someone who looks like them, fails in several searches, so the searches count for less than their number. At 0.55, where matches are many, each older volunteer with any had {{repeat_matches}}. We assume doubles repeat as much at 0.64, and divide the searches by {{repeat_matches}}, as {{fig:enough-searches}} shows.

{{figure: enough-searches}}

So the release rule is this: on the half that set no cut, every group's bound, counted this way, is under the promise. If not, the launch waits, and that group grows. Here it needs at least {{older_needed}} even if every search were independent, so that's a floor. With doubles counted, it's about {{older_needed_people}}.

Both rest on factors read at 0.55, so they're re-read as the group grows. The count itself tests them.

Only the older group falls short, and recruiting it is cheaper than a stricter cut for everyone. But every group needs this many, by age, sex, skin tone, camera and light. So recruiting is planned group by group, which multiplies it.

More photos of each volunteer won't help. More photos of the same two people aren't new strangers, because how sure we are comes from people. Recruiting takes weeks and money, and the launch waits. And no count of volunteers says anything about faces unlike any of them.

Galleries are mostly young, too, while older strangers match older staff, as Tomas matched Gil. So a building with many older staff is tested with galleries of its own age mix.

The counts hold now. But every one of them assumed a real face in front of the camera.

## Step 9: Check that a live face is at the camera {#live-face}

At 19:40 someone holds a tablet showing Maya's profile photo up to lane 3. It scores 0.83 against her template, well above the cut. The match is right, since it is Maya's face. The answer is wrong.

> Think first: A perfect photo of Maya scores 0.83. What stops the lane opening?

Raising the cut above 0.83 fails. Maya in the rain at 0.71 would be refused every morning, and a sharper photo would still score higher.

So ask a second question before the match: is a live face in front of the camera? That's **liveness detection**, checking that a live face, not a photo, a screen or a mask, is at the camera. A separate model on the lane unit looks for what a fake gives away: glare and a screen's edge, paper grain, no depth where the camera has an infrared sensor.

{{figure: fake-kinds}}

It learns from a red team, people paid to attack, who record every kind of fake in {{fig:fake-kinds}}. Asking everyone to blink helps a little. But a video blinks too, so blinking is one sign among many.

A face it calls fake never opens the lane, and goes to the badge. It is still compared with the templates, only to learn whom it aims at. The lane's record goes to the guard desk, where a person looks within a minute.

The tablet at 19:40 shows glare and a screen's edge. The check says fake, and the lane stays shut. It aims at Maya, so it is the first fake against her today. Maya at 8:52 is wet and lit from one side, but live, so the check passes and the match runs.

How good must it be? Each kind of fake is tested by the same counting: {{attacks_needed}} with none passing show fewer than one in {{attack_pass_one_in}}. The red team records {{attacks_per_kind}} of each kind, from many fakes of many faces, so one fake tried twice isn't two tests. With none passing, that shows one in {{attack_bound_one_in}}.

An attacker picks the best kind, so every kind must pass. Even so, one in {{attack_pass_one_in}} a try is far weaker than one in {{mid_one_in}}, and an attacker can try again elsewhere until one gets through.

So fakes are counted by whom they aim at, across every lane and building. After {{fake_tries}} in a day, that person's face alone opens nothing until tomorrow, and they tap a badge. An attack on Maya gets {{fake_tries}} tries, at one in {{attack_pass_one_in}} each.

At the owner's price, that attack costs at most {{attack_cost}}, and locking Maya costs her a few badge taps. A far stricter check would refuse real faces in poor light every day. That costs more than attacks that are rare and filmed as they happen.

A phone does the same: after {{lockout_tries}}, fakes included, it asks for the passcode.

The check refuses some real faces too, mostly in poor light, and they join the badge taps. And a new kind of fake is ahead of the recorded set until the red team finds it, so they attack every month.

The design holds on this network. Next quarter a better one is trained, and every template in every building was made by the old one.

## Step 10: Bring in a new network and new templates {#new-network}

A new network does better on the volunteers, group by group. Switched on at Alder Street, it scores Maya 0.09 against her own template. Every template was made by the old network, and the new one's points don't line up with them.

> Think first: The new network is better on the volunteers. What stops us switching it on tonight?

{{figure: two-networks@old}}

A template belongs to the network that made it, so the switch brings new templates. Keeping the old cut fails too. Each network spreads its scores its own way, so the old cut on new scores keeps no promise.

Where a person agreed to keep their enrolment photos, the new network makes a new template from them. That's {{keep_photo_pct}} of people. The rest enrol again at reception, {{site_reenrol}} at Alder Street, and use their badge until they do.

The new network gets its own cut, set on its worst group with step 8's counts. Then it runs beside the old one at a few buildings, scoring every face while only the old one answers. That's **shadow scoring**: a new network scoring live faces beside the old one, without opening anything.

{{figure: two-networks}}

Its answers are written down and compared lane by lane: how often each refuses staff, and where they disagree. Maya's photos were kept with her consent, so her new template is ready before Alder Street switches. While both run, her face scores 0.71 on the old network and 0.76 on the new, above the new network's own cut.

Shadow scoring can't see strangers let in. Their rate comes from step 8's count, and later from step 11's badge checks.

A building switches when the release rule holds. Every group's bound is under the promise, every kind of fake passes its test, and no more staff are refused at its lanes. Both templates are kept until then, so it can switch back.

Lane units run two networks for weeks, which uses their spare time. People without kept photos queue at reception. And kept photos are one more thing to protect, and to delete on request.

Every count so far came from volunteers. At real lanes, a stranger let in leaves the log looking like any other entry.

## Step 11: Find the strangers the gate let in {#blind-spot}

On a Saturday in April at 7:10, a stranger walks into lane 2. Alder Street still runs the old network, and he scores 0.65 against Gil, just above its cut of 0.64. The lane opens, and the log says Gil came in. Nobody reports it.

> Think first: A stranger was let in as Gil. Which record would ever say so?

None does. A refusal shows itself, because a badge tap follows within seconds. A stranger let in looks like any entry. If entries were labels, the next network would learn that this man is Gil.

That's **selection bias**: learning only from the cases our own answers let us see.

| Option | Verdict |
|---|---|
| Wait for reports | Breaks: a stranger who got in never reports it, and Gil never hears of it |
| Check only the entries just above the cut | Breaks: a twin or a mask that scores high is never checked, and nobody knows what share the checks stand for |
| A badge check drawn by chance, more often near the cut, with the chance saved | Our pick |

So now and then the lane asks for a badge even after a match. It's picked by chance, and the chance is saved in the entry log.

Mistakes sit just above the cut, where the lanes' logs show {{near_share_pct}} of entries within 0.05 of it. Those are drawn {{near_draw_pct}} of the time, and the rest {{far_draw_pct}}.

The draw happens as soon as the face matches, before the lane opens. A drawn entry stays shut until a badge is tapped. For staff that's a tap and a few seconds, about {{site_draws}} a day at Alder Street.

{{figure: badge-draw@draws}}

A badge that names someone else, or no badge, goes to a person at the guard desk, who checks the camera's record. The April stranger had a {{near_draw_pct}} chance of being drawn, and this time he was. He has no badge, the lane stays shut, and a guard comes.

Each case found counts for every entry like it that wasn't drawn, as {{fig:badge-draw}} shows. One near the cut counts as {{near_weight}}, and one far above it many times more. Counted once each, the mistakes would seem to sit only where we looked.

{{figure: badge-draw}}

Is it enough? At the promise, at most {{strangers_in_all}} are let in across all buildings. Most sit near the cut, so up to {{found_month}} are found a month. If the rate doubled, twice as many would be found, far more than chance moves a count that size.

A far draw stands for {{far_weight}} entries and a near one for {{near_weight}}, so a few far finds swing a rate over every entry. The {{draws}} drawn a day are only as steady as {{draws_count_like}} drawn evenly.

One building's month holds only about {{site_found_month}}. So the checks are read across buildings, by camera model and by month.

An entry is never a training label on its own. Only a badge-checked one is. Staff tap badges for checks they didn't need, and a case found takes weeks to reach a network. A fake that fools both the live-face check and the person reading the record stays unseen.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. First, Maya at lane 3 in the morning.

{{figure: flow-enter}}

Then Lina at lane 4, who is nobody here.

{{figure: flow-nobody}}

And how volunteers' faces become the next network.

{{figure: flow-learn}}

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on the cut, not on the network: what sets it, whom it fails, and how you prove it. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: phone and gate, which mistake is worse, what may be kept |
| 9 | Steps 1 to 4: pixels, points, faces given with consent, enrolment |
| 14 | Steps 5 to 8: the phone's cut, the gate's search, groups, enough strangers |
| 9 | Steps 9 and 10: fakes, and a new network |
| 7 | Step 11: the strangers the gate let in |

Say early that a gate compares one face with everyone, so the chances add up.

Expect a push on twins, a new camera, a face that changes, or deleting someone everywhere. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started from pixels, and let Maya's day break each design in turn.

1. The sister is closer than Maya, pixel by pixel: compare faces another way.
2. No hand-written measure works: a network turns each face into a point.
3. Its labels must be given, and some are wrong: consented volunteers, far photos checked.
4. Anyone could claim a name: prove it once at reception, and keep the template there.
5. Where is the line? The phone's cut, set from strangers' scores.
6. A gate has no claim: search everyone, allow nobody, and price the cut.
7. The total hides the older group: one cut, set on the worst group.
8. Zero matches isn't proof: count enough people, doubles included.
9. A perfect photo matches: check for a live face first.
10. A new network's points don't fit old templates: new templates, scored beside the old.
11. A stranger let in leaves no trace: badge checks drawn by chance, with the chance saved.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### Inside the time limit at the morning rush {#rush-hour}

The lane has {{budget_ms}} from a face coming into view. The camera picks its sharpest frame, and the lane unit runs the live-face check and the network. Then the site controller searches every template.

{{figure: rush}}

One search of Alder Street is {{search_mults}}, about a millisecond. Even if a whole day's entries came in one quarter hour, that's {{rush_searches_s}}, a few tens of millions of multiply-adds a second. The site controller's ordinary processor does that easily, so the search is exact, and never skips Maya's template.

A gallery of every building would be {{central_mults}} a search. That's where an approximate index becomes worth its misses, and one more reason the gallery stays one building.

If the site controller is down, the lanes take badges only, and say so on the screen. A phone does it all on the device, with nothing sent anywhere.

### A face that changes, and a template that drifts {#changing-faces}

Glasses, a beard, a year older: Maya's faces move slowly away from her template. Her scores fall, and one rainy day she drops under the cut.

{{figure: drift}}

So her template is refreshed, but only from entries that score far above the cut, and by a small step a month at most. A lookalike near the cut never moves it. Even one far above it pulls it only one small step, and Maya's own next entries pull it back. After some years, or a big change, she enrols again at reception.

### When a lane's camera changes {#new-camera}

Refusals per lane need no label, and they show within hours. If a new camera model doubles the refusals at the lanes that got it, something is wrong with it. The scores of accepted entries, by camera model, often move first.

Strangers' scores can't be watched that way, since strangers let in aren't known. So a new camera model gets volunteer captures before its cut is trusted, and the badge checks are read by camera model.

### Twins and close family {#twins}

A twin scores like the owner, and no group cut fixes it, because the network can barely tell them apart. The badge checks drawn far above the cut are what find it. Anyone with a twin may choose badge plus face, which is one comparison and no search.

### Why train with a gap between people {#why-the-gap}

Sorting {{train_people}} at once pushes each photo toward its own person and away from every other. The gap kept between people puts the line between "same" and "different" at about the same score for everyone, even people never seen. That's what lets one cut work for strangers.

Pairs and triples of photos learn the same thing, but most pairs drawn at random are easy, so the hard ones have to be hunted for.

### A thief with Maya's phone {#phone-thief}

A stranger gets {{lockout_tries}} before the passcode. For a random stranger, that's one in {{phone_thief_one_in}}. A sister is no random stranger: Lina scored 0.46, under the cut but closer than most. That's why anyone with a twin or a close lookalike may turn face unlock off.

After a restart, the phone always asks for the passcode. And nothing leaves the phone: its template, its scores and its photos stay on it.

### A fake sent down the camera's cable {#fed-video}

Video fed in behind the lens never shows glare or a screen's edge. So the camera signs each frame, and the lane unit checks the signature before anything else. The red team tries this too.

### Deleting a person everywhere {#deleting}

A template sits on the site controller of every building the person may enter. Kept photos sit encrypted beside it. Backups expire on a schedule, and a volunteer's photos leave the training set before the next run.

Logs keep ids and scores, never faces. A network trained before a withdrawal still holds what it learned, until the next training replaces it.
