## The question {#question}

Build a system that flags accounts made to impersonate people, run by software, or mass-produced to spam and scam on a social platform. It scores each account from its sign-up, its profile and how it behaves, and decides whether to leave it alone, limit it, or send it to a reviewer. Honest users must rarely be caught, and fake accounts keep changing their tactics.

{{figure: question}}

We'll follow two people. At 20:14 on a Tuesday, Rosa signs up with her first smartphone. At 20:15 Kai signs up. Kai isn't a person: the photo is stolen and the name is made up, and he is one of forty accounts a farm makes that week on six phones.

Both come from the same mobile network address. The carrier shares that address across thousands of phones, and about forty thousand accounts use it that week.

At 20:30 Rosa sends a burst of friend requests to her contacts, and some of them report her. Kai follows famous accounts and speaks to nobody.

By day 3 Kai has twelve friends, all farm accounts. On day 10 the farm plans to message strangers with a scam.

Every design in this story runs on the two of them. We judge it by two things anyone can check. Did it stop Kai's farm? And what did it do to Rosa?

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What counts as a fake account? | One not run by the person it claims to be: it impersonates someone, software runs it, or it is one of many one operator made to spam or scam. A real person who posts too much or annoys people is never fake. |
| What can we do to an account? | Leave it alone; challenge it, the lightest limit, to confirm a phone number no other account holds; limit it, with few friend requests and no messages to strangers; or send it to a reviewer, who may disable it. Only a reviewer, or a fixed rule for phones known to be bad, locks an account. |
| How many sign-ups, and how many fakes? | About {{signups_per_day}}, up to {{peak_signups_s}} in the evening peak. When new accounts are checked at random, about {{fake_pct}} are fake. |
| How fast must we answer? | The sign-up screen waits {{signup_ms}}. Everything after sign-up can run in the background. |
| Who can look at an account? | Reviewers close about {{review_capacity}}. They see what users can't: sign-up details, phones, logins and who the account talks to. Appeals go to them too. |
| Which mistake is worse? | Limiting or locking out a real person. At most {{cap_pct}} of real new accounts may be limited by mistake. |
| What exists today? | A few sign-up rules, and a report button. Reviewers judge what the rules and reports send them. |
| Can we run experiments? | Yes, on new accounts. |

So we build a service that answers every sign-up in time, and scores each account again as it acts. It must stop farms early, before their accounts reach strangers. It must keep real people out of limits, under the cap, and know how many it hurts. And it must keep up with farms that change their habits.

What does doing well mean? Fewer fake accounts reaching people, with real people limited by mistake under the cap. {{fig:goal}} splits that into what we count live, what the model predicts, and what we test before a release.

{{figure: goal}}

Every limit also needs a plain reason, and a way out that a real person can use.

We leave out sending the codes and building the challenge itself. Judging what accounts post belongs to another team, and so do the reviewers' own tools. We decide what reaches them.

## The numbers that matter {#numbers}

Five numbers shape this design.

**{{signup_ms}} at sign-up.** That's time for one light score, from the form and a few counts. Anything about linked accounts is read from a store, never built while the person waits.

**{{fakes_per_place}} for each review place.** That many fakes sign up for every case reviewers can close, as {{fig:fakes-and-places}} shows. Most fakes must be handled by automatic limits, and a person gets the few where a look saves the most.

{{figure: fakes-and-places}}

**{{first_month_days}} of scoring.** An account is scored again through its first month, and its answer is fixed at the end of it. Everything a model learns is at least this old.

**{{wrong_cap_per_day}} at most.** That's the cap, as real people limited by mistake in a day. Somebody must keep that count, though few of those people tell us.

**{{audit_fakes_per_day}} found by chance.** Reviewers find these in accounts nobody chose. A fair test needs weeks of them, pooled.

{{all-numbers}}

## Step 1: Check each sign-up with a few rules {#rules}

About {{signups_per_day}} people sign up a day, and the sign-up screen waits {{signup_ms}} for an answer. Reviewers have judged accounts before, but nobody joined those verdicts to what sign-up saw. So there's nothing to train a model on yet.

> Think first: Two sign-ups arrive a minute apart from the same network address, and nothing is trained. What can decide them today?

Start with what the team already knows: the sign-up service runs a short list of rules. Has this phone made more than a few accounts today? Is the email from a throwaway service? Have many sign-ups come from this network address in the last hour?

After sign-up, one more rule watches what an account does. An account that sends a burst of friend requests is limited. A match blocks or limits; anything else is allowed.

{{figure: two-signups@signup}}

Run Rosa and Kai past them. The address rule would block both, since they share an address. But the carrier puts thousands of phones behind it, so it would also block every new customer of that carrier. We drop that rule.

Then Kai passes everything: his phone has made no other account today, his number is new, and he signs up once. Rosa passes at sign-up too. At 20:30 she sends thirty friend requests in twenty minutes, and the burst rule limits her.

{{figure: two-signups}}

Rules need no training, and anyone can read why one fired. They stay to the end of this design, for phones and lists already known to be bad, and as the fallback when a model is down.

But a rule sees one sign at a time, and says yes or no. The farm learns which rule stopped it, and steps under it.

So the rules limited a real person and let the farm's account through. Which of the two is fake? Nothing in this design says, and nobody has written down what fake means.

## Step 2: Decide who says an account is fake {#verdicts}

By 20:50 three of the people Rosa sent requests to have reported her. They don't know this account. Nobody reports Kai: he follows famous accounts and speaks to no one.

{{figure: who-says@reports}}

> Think first: Three people reported Rosa and nobody reported Kai. Who should say which account is fake?

Write down what fake means, and let a reviewer decide it. A reviewer sees what users can't: the sign-up details, the phones and logins, who the account talks to.

The reviewer's verdict is the **label**: the answer a model learns from, here fake or real. It is saved with the account, the reviewer, and where the case came from: a report, a rule, and later the model.

| Option | Verdict |
|---|---|
| A report is the label | Breaks: Rosa is taught as fake, and a quiet farm never is |
| An account nobody reported in its first month is real | Breaks: Kai means to stay quiet until day 10, and a farm can wait longer |
| A reviewer's verdict, saved with where its case came from | Our pick |

A report only sends an account to a reviewer. People report what they don't recognise, which is why Rosa looks fake to them.

Each account's label is fixed {{first_month_days}} after sign-up, from its newest verdict. A later verdict still corrects it for the next model.

{{figure: who-says}}

The burst rule and the reports send Rosa to a reviewer. Her phone holds only her account, and her requests went to her own contacts. Most of them accepted by morning, so the verdict is real.

Kai matches no rule and has no report, so nobody looks. He has no label at all.

Reviewers make mistakes too. So some cases are read twice. Two reviewers agree {{agree_pct}} of the time, and if their mistakes are independent, each is wrong about {{reviewer_error_pct}} of the time. Go deeper says what to do when they aren't.

All this has a cost. Reviewers close about {{review_capacity}}, so labels are few, and they come only where something sent a case. Reading cases twice takes places too.

We can label accounts now, and a model could learn from those labels. But at sign-up Rosa and Kai gave the same values.

## Step 3: Score again as the account acts {#checkpoints}

At sign-up Rosa and Kai look the same: a phone new to us, a new number, the same network address, no photo. A model that scores the sign-up once can't tell them apart. By the next day they look nothing alike.

> Think first: At sign-up Rosa and Kai look the same. When can we tell them apart, and which values do we train on?

Score each account again whenever it has done something new. A checkpoint is a moment we score it: sign-up, the end of its first day, its first week, the end of its first month. A burst is a checkpoint too, such as many friend requests in an hour.

Each checkpoint reads what is known by then. That's the sign-up details, and how the account has behaved since: requests sent and accepted, who follows back, messages to strangers, reports.

The model is boosted trees: many small decision trees whose answers add up to one score. They mix counts of different kinds, and they score in milliseconds. At sign-up the scorer has {{signup_ms}}, so it reads the form and a few counts kept up to the minute.

{{figure: first-days@signup}}

At 20:50, after her burst, Rosa has sent thirty requests, four are accepted so far, and three people reported her. She scores {{raw_rosa}}. For now, one value decides, called the cut: an account scored above it is limited, as the rules did. Rosa is above it, so she is limited.

By the end of day 1, nineteen of Rosa's thirty have accepted. Kai has followed three hundred accounts, and three followed back. By day 3 Kai has twelve friends, all accepted, and two photos.

{{figure: first-days}}

Now the training rows. Each checkpoint saves the values it used, under the account and the checkpoint, and that saved row is what training uses. Kai's day 3 row holds only what was known on day 3, even though his label comes weeks later.

That rule is **point-in-time correctness**: building each training row only from what was known at the moment it was scored. Rows built from the account tables at the month's end would hold day 30. A day-1 row would then learn from what came later, and the model would look better tested than it is live.

A second rule. A limited account's later rows show the limit, not the account, with few requests and no messages. So training uses an account's rows up to its first limit, and no further.

The cost is a saved row for every checkpoint. And at sign-up the scorer has almost nothing to go on, so most of what it catches comes days later.

By day 3, though, Kai's own behaviour looks like Rosa's: friends who accept, and a few photos. His friends are the farm's other accounts.

## Step 4: Link accounts that share a phone {#links}

On day 3 Kai has twelve friends who accepted, and two photos. On his own signals, he now looks like Rosa. What gives him away is outside his account: forty accounts on six phones, and the farm's software logs each one in from whichever phone is free.

{{figure: six-phones@alone}}

> Think first: On day 3 Kai's account looks like Rosa's. What does Kai have that Rosa doesn't?

Join accounts by what they share, and score the group. A key is something two accounts can share: a phone, a payment card, a profile photo, an uploaded contact list, a home network address.

Accounts that share a key are linked. Together they make an **account graph**: accounts joined by what they share. Linked accounts form a cluster.

A key shared by more than {{key_cap}} in a week links nothing. That's a carrier's address or a library's network, not one operator.

| Option | Verdict |
|---|---|
| Any shared key links two accounts | Breaks: Rosa joins a cluster of tens of thousands through her carrier's address |
| Rescore every live account with its links each day | Works at a cost: {{all_cores}}, {{cores_ratio}} the cost of the first month alone, nearly all spent on accounts real for years |
| First-month accounts each day, busy keys left out, the cluster's signals as columns | Our pick |

Each day a job, the linker, rebuilds the clusters of accounts in their first month. That takes {{young_cores}}, with room to spare. It writes each cluster's signals to a store: its size, how fast it formed, how many of its friendships stay inside it.

One more signal counts the other members a reviewer had found fake. A row reads the cluster as it stood at its checkpoint, and never counts the account's own verdict. Otherwise the label would leak into its own row, and step 3's rule would break one step later.

{{figure: six-phones}}

Every checkpoint reads those signals as a few more columns. Kai's three phones join him to the farm's other thirty-nine accounts, all made that week. Nearly all their friendships stay inside the cluster. Rosa's only shared key is the carrier's address, used by about forty thousand accounts that week, so it links nothing.

There are costs. The scorer reads a cluster up to a day old, and a farm that shares no key stays unseen. A farm that puts more than {{key_cap}} on one phone links nothing through it, though step 1's phone rule already sees a phone that busy.

And real people share phones too, such as a family on one tablet. Go deeper covers them.

The trees learn from verdicts on cases that rules and reports sent: every one was reported or caught by a rule. Nobody reports Kai's farm, and no rule fires on it. No case has ever come from it.

## Step 5: Send some new accounts to reviewers at random {#audit}

Every fake in the training rows was reported or caught by a rule, so every one was loud. The trees learn that bursts and reports mean fake, which is why Rosa's burst scored {{raw_rosa}}. Kai's quiet farm never sent a case, so the rows hold nothing like it.

> Think first: Every fake in the rows was loud. Is a burst a sign of a fake, or a sign of what sent the cases?

This is **selection bias**: learning only from the cases our own rules and reports chose to look at. More cases of the same kind won't fix it.

{{figure: which-get-verdicts@sent}}

| Option | Verdict |
|---|---|
| Train on the sent cases alone | Breaks: the model learns the rules and the reports back, and the quiet farms never appear |
| Send the accounts the model scores highest | Works at a cost: more fakes found today, but the rows are still chosen, now by the model |
| A random draw, whatever the score, with its chance saved | Our pick |

So let chance send a few. Each new account has a {{audit_pct}} chance of a reviewer's verdict, whatever the rules or the model did to it. The chance is saved with the account.

These are the only rows nobody chose. They show the real share of fakes, and the quiet kinds no report finds.

{{figure: which-get-verdicts}}

One drawn account stands for all those like it that weren't drawn. So whenever we count or test with drawn accounts, each one counts as {{audit_weight}}. That number is its weight.

A drawn account may already be limited when its turn comes. That's fine. A reviewer judges an account from its details and links, such as its phones and who it talks to, not from the harm it did. So a limit doesn't hide the answer.

One reader isn't enough here. The draw is mostly real people, so a reviewer's {{reviewer_error_pct}} error would put many wrong fakes beside the few true ones. So each drawn account is read twice, and a third reader settles any disagreement. A settled verdict is wrong about {{settled_error_pct}} of the time.

Is it enough? The draw finds about {{audit_fakes_per_day}}. That's too few to train on alone, so the sent cases stay in, each marked by where it came from. It is enough to measure with, once weeks are pooled, as step 10 does.

The draw will most likely miss Kai's farm itself. A farm of forty has a {{farm_drawn_pct}} chance that it reaches even one of its accounts. But it reaches farms like it, a few accounts at a time, and over a month the rows hold quiet fakes that no rule sent.

It takes {{audits_per_day}} of the reviewers' places, and their second reads take more. Nearly all of them find a real person.

So the rows now hold quiet fakes and fair counts. But the trees still learn mostly from sent cases, where fakes are far more common than among sign-ups. What does Rosa's {{raw_rosa}} mean?

## Step 6: Turn the score into a chance {#real-chance}

Rosa's burst scores {{raw_rosa}}, and the cut limits her. But of new accounts that score like her, only about {{rosa_risk}} are fake. The rest are real people limited on their first evening.

> Think first: The trees give Rosa a score of a half. Should we limit her?

The rows teach a share of fakes far above what sign-ups hold, and we know both shares. In the training rows about {{sent_fake_pct}} are fake. Among new accounts, {{fake_pct}} are.

Picture a thousand training rows that score like Rosa. Half are fake. But each real row among them stands for many real sign-ups that nobody sent, as {{fig:undo-mix}} shows.

{{figure: undo-mix@rows}}

Odds are a chance counted as fakes for each real account. Half fake is even odds: one fake for each real one. Odds make the fix one division, since each real row stands for the same number of sign-ups.

Here is that division on the thousand rows. Their 500 fakes and 500 real are even odds. Among sign-ups, those 500 real rows stand for {{mix_real}}. So the odds are 500 fakes to {{mix_real}}, and {{rosa_risk}} are fake.

{{figure: undo-mix}}

For any score, we divide its odds by {{odds_factor}}: the odds of a fake in the rows, over the odds among sign-ups.

That's **calibration**: making a score match how often the thing really happens. The division is only a first correction. The sent cases were the loud ones, so even among fakes the rows hold mostly loud ones.

So the fit that counts is made on drawn accounts kept out of training, each at its weight. Of drawn accounts given a risk of one in ten, about one in ten must be fake. From now on, an account's risk is this chance. The order of accounts doesn't change, only what the number means.

Kai's day 3 score, with his cluster's columns, becomes {{kai_risk}}.

On day 1, with three hundred follows and no cluster yet, he was at {{kai1_risk}}.

The fit has a price. It needs drawn accounts whose first month has ended, so it lags. And a chance that is right over all sign-ups can be wrong in one country, so it is checked in each large country. A small country has too few drawn fakes for that. There, the count of real people limited, which step 8 builds, holds its lines.

The risk is now a real chance. But the only answers are still allow and limit, and on day 1 Kai was at {{kai1_risk}}. Which does he get?

## Step 7: Price each action at the account's risk {#actions}

On day 1 Kai's risk is {{kai1_risk}}, about one fake in five. One cut gives two answers, and both are bad.

Limit him, and four real people are limited for each fake at his risk. Allow him, and his farm runs free until day 3.

> Think first: On day 1 Kai's risk is about one in five. Allow him or limit him?

Don't look for a better cut. Put a price on each action, and take the cheapest at the account's risk. That price is the **expected cost**: what an action costs on average, each outcome's cost times its chance.

Costs here are in points. 100 points is the harm a fake does in its first month if nothing stops it.

- Allow: a fake does all its harm.
- Challenge, the lightest limit: it asks for a phone number no other account holds. A real person loses a minute, and a few give up. A farm buys a number, so it stops only some fakes.
- Limit: few friend requests and no messages to strangers. It cuts most of a fake's harm, and costs a real person {{limit_honest}}, those who leave included.

The risk where an action starts to pay is its line. A challenge stops {{challenge_saves}} of a fake's harm, and costs a real person {{challenge_honest}}, the few who give up.

Its line is where the two weigh the same: {{challenge_honest}} over {{challenge_honest}} plus {{challenge_saves}}, which is {{challenge_line}}. The limit's line comes the same way, from what a limit adds over a challenge: more harm stopped, and more cost to real people. It is {{limit_line}}.

Locking an account is left to a person, since a lock by mistake costs a real person the most. And no action refuses a sign-up. Step 5's draw picks from accounts, so a refused sign-up could never be drawn, and its mistakes would stay unknown. Only step 1's rules refuse, for phones known to be bad.

{{figure: risk-line@costs}}

Now take Kai's first day. Allowing him costs {{kai1_allow}}, and a limit costs {{kai1_limit}}, mostly the real people it would hit.

A challenge costs {{kai1_challenge}}, the cheapest. He gets a code, and the farm types it from a number it bought.

Rosa at her burst, {{rosa_risk}}, sits just above the challenge line, so she gets a code too. She types it, and her requests go on. At sign-up both of them scored under the challenge line, like most new accounts.

{{figure: risk-line}}

On day 3 Kai is at {{kai_risk}}. Now a limit is the cheapest, at {{kai_limit}}, and he is limited.

The part that holds the costs is the policy, and it's kept apart from the model. People change the costs, and the model stays as it is. A challenge, like a limit, is saved with the row.

The costs are estimates, and a wrong one moves every line. So somebody owns them, and checks them against the count of real people limited.

Rosa passed her code. But some accounts above the limit line are real, and few of them will tell us. How many real people did we limit today?

## Step 8: Count the real people we limit {#harm}

We may limit at most {{wrong_cap_per_day}} by mistake. Few of them tell us. And at the cap, the random draw over all sign-ups finds only about {{audit_wrong_at_cap}}, too few to see the count move.

> Think first: How many real people did we limit today, when none of them told us?

Look where the harm is. Reviewers judge {{harm_draws}}, drawn at random from the accounts limited that day. They don't see what the system did, and the chance is saved. Each real person they find stands for the others like them.

{{figure: harm-draws@plain}}

The share of limits that land on fakes is the limit's **precision**: of the accounts we limited, the share that really were fake. At the cap it is {{limit_precision}}.

Appeals help, but they can't count it. A limited account may ask for a person, and {{appeals_per_day}} do, real and fake alike. Most real people never appeal, so upheld appeals are a floor.

Go back to step 1's rules, which limited Rosa at her burst. She didn't appeal: she thought the app was broken. Only a draw from that day's limited accounts would have found her. The real people above today's limit line are like that Rosa.

The harm draws are read twice too, with a third reader on disagreement. Here it matters most: nearly every drawn account is fake, so one reader's errors would call fakes real. That would overstate the count of real people by about {{one_read_overcount_pct}}. Settled verdicts overstate it by about {{settled_overcount_pct}}, well inside the margin.

Is a week enough? At the cap a week of draws finds about {{harm_found_week}}. That's few, so the count is known only within about {{harm_margin_pct}}, either way.

When the count's high side passes the cap, the limit line moves up until it doesn't. The cost line is a floor; the cap is a ceiling.

A plain draw has one gap. It would find about {{country_plain_week}} in a small country, too few to read. So the country gets its own share of the draws, weighted back in the total. That's **stratified sampling**: drawing from groups apart, each with its own share, and weighting them back.

{{figure: harm-draws}}

The draws and the appeals take reviewers' places, and the appeals grow with every limit.

Kai's farm is limited now, and waits for a person. After the draws and the appeals, is a place left?

## Step 9: Give reviewers the cases that save the most {#places}

Reviewers plan for {{review_places}}, and {{fakes_per_place}} sign up for each place, before the draws and the appeals take theirs.

> Think first: Reviewers have far fewer places than there are fakes. Which cases get one, and does the day add up?

Fill the day, and no more. Places go first to what measures or can't wait: the random draw, the harm draws, and the appeals. The two draws are read twice, and their second and third reads take {{second_reads}}. What is left, {{model_places}}, goes to the cases where a person saves the most.

{{figure: review-day@fixed}}

What a person saves is the cheapest automatic answer's cost, less the cost with a review. A review isn't perfect. These cases get one read, and a reviewer errs about {{reviewer_error_pct}} of the time. So a review costs that share of a missed fake, or of a real person locked out.

These cases wait in the **review queue**: cases waiting for a reviewer, in the order of what a look saves. A cluster is one case. One reviewer looks at its accounts together, and one verdict covers them all.

{{figure: review-day}}

| Option | Verdict |
|---|---|
| The riskiest accounts first | Works at a cost: a near-certain fake is already limited, so a review saves less there than near the limit line, where it also frees real people |
| Each account as its own case | Works at a cost: the farm takes forty places in place of one, and each reviewer sees one account's share of the evidence |
| Cases ranked by what a review saves, a cluster as one case | Our pick |

Take Kai on day 3. His cheapest automatic answer is the limit, at {{kai_limit}}. A review costs only its rare mistakes, a fake missed or a real person disabled. Take those off, and a person saves {{kai_saving}} on Kai alone. The farm's forty together save {{farm_saving}}, as one case.

A review of Rosa at her burst would save only {{rosa_saving}}. The farm wins a place. On day 4 a reviewer disables all forty, six days before their scam messages.

The plan leaves room for a busy day. If appeals jump, they eat the model's places, and the saving needed to win one rises. Below that bar, an account keeps its automatic action. A bar that stays high says to hire, or to answer a cluster's appeals once. The gold set of Go deeper comes out of the model's places too.

The cost: most fakes are only ever limited, and still do some harm. A limited real person may wait for a place that never comes, so the way out must not need one.

The design works today. Then a new model arrives that reads more about each cluster. On old accounts it catches nearly all of Kai's farm. Can we trust it?

## Step 10: Test a new model with each farm on one side {#one-side}

The new model was tested on a random split of old accounts, and it catches nearly all of Kai's farm. But thirty of the forty were in its training rows, and it learned their phones.

{{figure: farm-split@random}}

> Think first: A new model wins on a random split of old accounts. What did the test measure?

It measured **leakage**: a test the model can pass because it saw the answer in training. A model that learned those phones catches none of a farm it never met.

So test where the model can't have seen the answer. Train on accounts that signed up before a day, and test on later ones whose first month has ended. Keep each cluster wholly on one side. With Kai's farm on the test side, the new model must catch the forty from their cluster's shape, not from phones it met in training.

{{figure: farm-split}}

Grade on drawn accounts at their weight, never on the sent cases, which the live model chose. Set the new model's lines so it limits as many accounts as the live one, so neither wins by limiting more people. Then compare the fakes each catches.

That share is **recall**: of all the fakes there were, the share we limited. The gate: ship only if the new model's recall is higher by more than the margin, and it limits no more real people beyond its margin.

Is there enough to decide? Four weeks of draws hold {{gate_fakes}}, so recall is known within about {{gate_margin_pts}}. Their verdicts are settled ones, and both models are graded on the same verdicts.

A country with {{slice_pct}} of sign-ups has {{slice_fakes}}, known within about {{slice_margin_pts}}. That catches a large drop only, and the result says so.

Harm is looser. Few real people limited at the cap are in those draws, so their count is known only within about {{gate_harm_margin_pct}}. So the live harm draws of step 8 read it closely once the model runs.

Live, the new model first scores beside the live one and only writes. Then it takes a share of sign-ups, chosen by a fixed hash of the phone each signed up on. At sign-up there is no cluster yet. Once the daily run links one, all its accounts follow its oldest account's side, and so does a merged cluster.

So from its first daily run, a farm meets one model. Split by account instead, and the farm lands on both sides, sees which side limits it, and moves its work there.

The newest test rows are a month old, so a new habit shows late. And two models run during the test.

It passes on the past and on a live share. But the farm sees which of its accounts are limited, and changes.

## Step 11: Catch the farm's next move {#next-move}

Two months on, the farm has changed. Each account gets its own cheap phone, and stays quiet for forty-five days, past its first month. Then all of them send one message text to strangers. The daily run never sees them.

{{figure: past-month@quiet}}

> Think first: The farm's new accounts wait past their first month and share no phone. What can tell us this week, before any verdict?

This is **concept drift**: fakes changing how they behave, so what the model learned stops holding. Their verdicts are weeks away, and the share of fake verdicts can't show it. Cases come from what the model sends, and it no longer sends these.

So watch what needs no label. A monitor compares each day with past weeks, by country and carrier. It counts sign-ups in each risk band and clusters found. It also counts accounts past their first month that message strangers for the first time.

The farm's move shows as fewer clusters found while sign-ups hold steady, and as quiet old accounts that start messaging. An alarm goes to the team, and a reviewer traces a few. An alarm says what changed, not who. A holiday moves the same counts, so a person decides.

The fix is triggers. An account past its first month gets a checkpoint when it does something new: a first message to strangers, a login from a new phone, or a new name. A triggered account rejoins the daily run, with a new kind of key: the same message text sent from many accounts. A farm picks its own text, so unlike a phone, a text shared by more than {{key_cap}} isn't dropped. It goes to the monitor as an alarm.

{{figure: past-month}}

Triggers reach about {{triggers_per_day}} older accounts. That takes {{trigger_peak_cores}} in the evening peak, with room to spare. Their limits join step 8's harm draws, so a real person of long standing limited by mistake is counted too.

Rescoring every account instead costs {{all_cores}}, mostly on accounts that changed nothing.

The farm's quiet accounts trigger on their first message to a stranger, and their one message text links them. Retraining every night wouldn't have helped: last night's accounts have no verdicts yet.

Past farms stay in a fixed test that every new model must pass, so a dropped habit isn't forgotten. And every trigger is a door the farm will learn to avoid, so the monitor keeps watching.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. First, Rosa's first evening.

{{figure: flow-evening}}

Then Kai's farm, from the link to the disable.

{{figure: flow-farm}}

Weeks later, the verdicts teach the next model.

{{figure: flow-learn}}

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the labels come from and what the actions cost, not on the model itself. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: what fake means, the actions, the cap on real people limited |
| 11 | Steps 1 to 3: rules, verdicts as the answer, checkpoints with saved rows |
| 10 | Steps 4 to 6: linked accounts, the random draw, a score that means a chance |
| 9 | Steps 7 to 9: priced actions, counting the harm, the reviewers' day |
| 9 | Steps 10 and 11: a fair test, and the farm's next move |

Say early that cases come only from what something sent, even if you only fix it later.

Expect a push on a slow cluster store, or a family that shares a tablet. Others ask about a country where nearly every verdict turns fake, or an old account that was bought. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with a few rules, and let Rosa and Kai break each design in turn.

1. Nothing to train on: a few rules, and they limit Rosa and miss Kai.
2. Reports that mean the wrong thing: a reviewer's verdict, saved with where its case came from.
3. Two accounts alike at sign-up: score again as they act, and train on what was known then.
4. Kai's own signals look real: link accounts by what they share, and score the cluster.
5. Only loud fakes in the rows: a random draw for reviewers, with its chance saved.
6. A score that means too much: divide out the mix, and fit it on drawn accounts.
7. One cut with two bad answers: price each action, and take the cheapest.
8. Harm nobody reports: draw from the limited accounts, and hold the cap.
9. Far more fakes than places: fill the day, and give a person the cases that save the most.
10. A test that saw the farm: keep each cluster on one side.
11. A farm that waits: watch what needs no label, and score old accounts again when they change.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### When a signal or the cluster store is slow {#late-signals}

The sign-up screen waits {{signup_ms}}. The reads start together, each with a short limit, and the score goes on without the late ones.

{{figure: timeout}}

Suppose the cluster store doesn't answer in time. Writing zero would say "this phone is linked to nobody", which looks like a good sign. So we mark the value missing instead, and the model has met marked gaps in training.

A cluster signal is used with its age beside it. If the linker's daily run fails, the rows say how old the clusters were, and the policy leans on the rules until it catches up.

Nobody is limited for a timeout alone. If the scorer is down, the rules decide alone, and the record says so. The load is small: {{peak_signups_s}} at the evening peak, each a light score.

### Families, schools and phone shops {#real-clusters}

A family on one tablet, a school's computer room, and a shop that sets up phones for customers all share keys. Those links are real, and the people behind them are real too.

{{figure: family}}

The cluster's shape tells them apart from a farm. A family has friends outside the group, accounts made over years, and different ages and habits. A farm's friends stay inside, and its accounts are made in one week and act alike.

When a real cluster does score high, a challenge comes before any limit. Each family member can confirm their own number.

### When reviewers disagree {#reviewer-noise}

Double reads give each reviewer's error only if their mistakes are independent. Two reviewers trained the same way can make the same mistake, and then agreement hides it.

{{figure: double-read}}

So keep a gold set of settled cases, and mix them into each reviewer's day. Suppose that in one country nearly every verdict turns fake, and limits there have doubled. Compare that country's reviewers with the gold set, and with its drawn accounts. A pool of verdicts that drifted is dropped or weighted down before the next model trains on it.

### What a limited person sees {#appeals}

A limited person gets a plain reason, and a way out: a challenge first, then a person. They never get the line itself, or the signal that mattered, since a farm reads the same message.

{{figure: appeal}}

An upheld appeal is a label too, marked with its source, since only some people appeal. Farms appeal in floods, so a cluster's appeals get one answer.

### Farms that test the lines {#probing}

A farm makes test accounts to learn where limits start. It sends some just under the line, and watches which ones survive.

Reasons that name no line make that harder. A small random share of would-be-limited accounts is also left unlimited and watched, with the chance saved and the harm capped. Those rows show what a limit would have stopped, and the farm's test accounts become a signal of their own.

### Old accounts bought and turned {#bought-accounts}

An account that was real for years can be stolen or sold. It sits past its first month, so the daily run never sees it.

A trigger catches the change: a login from a new phone, a new password and a new name, together, bring a checkpoint. The challenge then goes to the number the old owner holds, which the buyer doesn't have.

### Phones, networks and private data {#private-data}

Phone ids and network addresses are kept as hashes, and only for a set time. Only reviewers may see a cluster, and every look is logged.

The harm is read by country and by kind of user, since a model can be unfair without anyone choosing it.
