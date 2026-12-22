## The question {#question}

Design a support bot for a large online store. Shoppers ask about their own orders, and the bot answers from the store's records. It can also act: start a return, cancel an order that hasn't left, or make a small refund. When it can't help, or shouldn't decide alone, a person takes over.

{{figure: question}}

We'll follow one shopper and one store. Marrowby is a large online store. On 1 November, Jonna ordered three things there, with a fifth off everything. They came on 3 November.

| Order M-2208 | Price, in dollars | What she paid |
|---|---|---|
| walking boots | 95.00 | 76.00 |
| desk lamp | 40.00 | 32.00 |
| wool socks | 10.00 | 8.00 |
| in all | 145.00 | 116.00 |

On Monday 7 December she ordered a blanket too. On Tuesday she opens the chat, and writes five messages before the day is over.

{{figure: her-day}}

The right end to this day: 32.00 back for the lamp, once. The boots stay with her, the blanket is on its way, and she's talking to a person about her hand. Each design below misses that end in a different place.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Who writes to it, and how much? | Shoppers signed in to the store's app or site. About {{conversations_per_day}}, with {{turns_per_conv}} from the shopper in an average one. The busiest hour is {{peak_factor}} the average. |
| What may it do, besides answer? | Start a return, cancel an order that hasn't left, and refund within the store's rules. Up to {{auto_limit}} it may refund without one of our people. |
| What can we call? | The store has services for orders, returns and refunds, and they take the shopper's own sign-in. An order shows what has been refunded on it. The refund service won't pay back more than the whole order cost, but it doesn't check each item. Each service takes a key, a name we choose for one request. For a day, it treats the same key as the same request. |
| Where are the rules? | The policy team writes them, by country, with a start and an end date. Something changes most weeks. |
| Who are the people behind it? | A support desk, open from 07:00 to 23:00. A conversation a person takes costs about {{person_cost}}. |
| How fast? | The first words within {{first_target_s}} for 95 messages in 100, and the rest as it's written. |
| How good is good enough? | Fewer than {{wrong_target_pct}} of refunds wrong, and none paid twice. We expect about {{handoff_pct}} of conversations to go from the bot to a person. |
| May her order go to a model another company runs? | Yes, under terms that keep nothing. But card numbers must be kept from it. |

So the bot answers about her own orders, from the records as they are now, over many messages. It acts only after she says yes, and what it says about an action comes from the record of that action.

A person who takes over sees what was asked, what's true and what was done. And we can show that answers and actions are right, before a change goes out and after.

We leave out the store's own order, refund and stock systems, and how the desk plans its people. Voice calls, photos and other languages can wait. So can organised fraud: we only cap what one shopper gets without a person.

## The numbers that matter {#numbers}

Four numbers shape this design.

**The models cost {{conv_cents}} for a whole conversation.** A person costs {{person_cost}}. So we can afford a second look at each message and each sentence.

**Needless handovers cost {{needless_cost}}.** The bot could have closed those conversations. That's far more than the models' bill, so when to hand over is worth getting right.

**The store's reply is lost for {{lost_replies}}.** We can't tell then whether the money moved. So sending a refund again must be safe.

**The first words within {{first_target_s}}.** That's too short to wait for each part in turn. So some work has to start before anyone asks for it.

{{all-numbers}}

## Step 1: Answer from the model alone {#one-call}

It's 12:10, and Jonna asks: "My boots don't fit. Can they still go back?" We need something that answers her.

> Think first: Jonna asks if her boots can still go back. What is the simplest thing that answers her?

A single call to a model. The chat service, a small service of ours, takes her message and puts a few lines of instructions on top. It sends that to a **large language model**, or LLM: a model that writes text a token at a time, from patterns in what it read during training.

A token is a piece of a word, and we pay for each one, read or written. The reply goes straight to her screen.

Why not a menu of buttons, such as returns, refunds and parcels? Buttons are exact for the few things on them, and we'll keep them for when the model is down. But "they don't fit, and it's been a while" is on no menu.

{{figure: usual-answer}}

The model replies: "Boots can go back within 30 days of delivery." Jonna counts 35 days, and gives up.

But she ordered on 1 November. Marrowby's holiday rule says that anything ordered from 1 November to 24 December can go back until 31 January. The model has seen neither her order nor that rule. Thirty days is what many stores say, so it's what the model says.

Training the model on our rules wouldn't fix it. It would still know nothing about her order, and the rules change most weeks. The day the boots came, and the rule that covers them, are both in our own records.

## Step 2: Look up her order and the store's rule {#facts}

The model said 30 days, and Jonna gave up on boots she could still send back. It had read neither her order nor our rule.

> Think first: The model has never seen her order or our rules. How does it get the ones this question needs?

We give the model a short list of lookups: her orders, one order, and the store's rules on a subject. The model replies with the name of the lookup it wants. Our code runs it, and calls the model again with the result. Then the model writes its answer.

This is **tool calling**: the model asks for a program by name, our code runs it, and the model reads what came back.

{{figure: two-lookups}}

For the boots it asks for her orders, and for the rules on sending things back. It gets the dates, the usual rule and the holiday rule. It writes: "Yes. You ordered them on 1 November, so they can go back until 31 January." Under the answer, code shows the order line and the rule it came from.

What if someone types a neighbor's order number? Look at what the lookup doesn't have: a field for the shopper. Code passes Jonna's own sign-in to the store, whatever is typed. An order that isn't hers isn't found.

Each rule carries its country and its dates. Once both lookups are back, code hands over only the rules in force on the day she ordered.

Couldn't we put all her orders and all the rules in every prompt, the text we send the model? Every message would then pay to read hundreds of rules about other things, and the one that matters is easy to miss.

This has two costs. The model now runs twice for each message, so the first words come later; step 10 deals with that. And the model still picks between the two rules by itself, which step 4 takes away.

At 12:12 Jonna asks whether she can still cancel the blanket. It's in the warehouse, so the bot says yes. She goes back to work.

## Step 3: Remember what she wants, look up what is true {#state}

At 18:40 she writes: "Cancel the blanket, then. And I'll keep the boots." We send the model the whole chat so far, as we did at noon.

In that chat, the bot says that the blanket can still be cancelled. So the model looks nothing up, and says: "Done!" But the blanket left the warehouse at 15:05.

> Think first: Six hours pass between two of her messages. What should the bot remember, and what should it not?

A model keeps nothing between calls. It knows only what we send it each time. So we keep two things apart.

What she wants, we save. The **conversation state** is a short record beside the chat: each thing she raised, what she wants done with it, and what we told her.

After each reply, a second model fills in what changed. It's smaller and cheaper, and good enough for simple jobs like this one. Code checks that the order and the line it names are real.

What is true, we never save there. Where a parcel is, what was paid, what was refunded: these are looked up again for every message. Until the order lookup has run for this message, code lets no reply out. And we never send the results of old lookups again.

{{figure: noon-and-evening}}

So in the evening the model gets the state, her last few messages, and the facts as of now. The bot writes: "The blanket left at 15:05, so I can't cancel it. You can send it back until 31 January."

After that reply, the state says two things. Boots: keeping them. Blanket: wanted to cancel, told it can't be. When she writes "it" three messages from now, the state shows which things are still open.

An average conversation has {{turns_per_conv}} from the shopper, so its whole chat fits in the prompt. Then why bother with a state? It's for the long, unhappy conversations, and the ones picked up hours later. Old messages can drop out of the prompt, and what she asked for is still there.

The cost is a lookup for every message, even when nothing changed, and a small call after each reply. The small model can also note a wish wrongly. So nothing ever acts on the state alone.

And there's a second thing wrong with "Done!" The bot can't do anything yet. At 18:43, she wants money back.

## Step 4: Let the model propose and code decide {#propose}

"The lamp came cracked. Can I get my money back for it?" Say we give the model a refund tool, with an amount to fill in. It fills in 40.00, the lamp's price. Jonna paid 32.00.

> Think first: The model understands that the lamp is broken. Which parts of a refund should it fill in, and which not?

| Option | Verdict |
|---|---|
| The model fills in the amount | Breaks: it picks the price, not what she paid. And a shopper who writes "you promised me the whole order back" can talk it up to 116.00 |
| The model fills in the amount, and code refuses one over a limit | Works at a cost: a loose limit lets a wrong 40.00 through. A limit of what she paid stops it, but then code has already worked the amount out |
| The model names the line, and code works out the amount | Our pick: the amount comes from her order and the rule, whatever was said in the chat |

So the model may only propose. It asks for an action the same way it asks for a lookup, and our code passes that on. It names the kind of action, the order, the line and the reason: refund, M-2208, desk lamp, came broken. There's no field for an amount.

A separate service of ours, the action service, decides. It reads the order again, and it reads the rule.

For that, each rule is saved once in two forms: the words the model reads, and a few fields that code can run. For broken goods the fields say: for 60 days, pay back what was paid, and up to 35.00 the item needn't be sent back. This is called **policy as code**: rules saved as fields that code can run, beside the words people read.

{{figure: who-says-how-much}}

The lamp came 35 days ago, and the rule allows 60. She paid 32.00, and nothing has been refunded yet. So the answer is yes, 32.00. A no comes with the rule that says no.

Suppose she adds: "Your phone team promised me the whole order." The model may well propose all three lines. No rule knows a promise as a reason. So code says no to the boots and the socks: they have to be sent back first.

The same code now runs on every order the bot looks up. In step 2 the model got two rules and picked one, and on a bad day it would pick wrongly. Now it gets a verdict for each line: "boots: can go back until 31 January, holiday rule". The model puts that in words, and code shows the verdict itself under the answer.

Why not send every refund to a person? It's safe, but there are {{refunds}}. Each would wait for someone to agree with what a rule already says.

This has two costs. The policy team must keep each rule as fields too.

And code can't see the crack. It takes Jonna's word, so a shopper who lies gets a small refund. We accept that up to {{auto_limit}}, and keep a running total for each shopper, which Go deeper covers.

Code says yes, 32.00. But Jonna only asked whether she could. She may prefer a new lamp.

## Step 5: Get a yes before anything changes {#go-ahead}

She asked a question. The model proposed a refund, and code allowed it. If it ran now, a question would have moved 32.00, and she might have wanted a new lamp.

> Think first: Code has allowed the refund. Is that enough to send the money?

No. Nothing runs until she says yes, and she says it to a card.

{{figure: the-card}}

The action service draws the card from its own answer, and the model writes no word of it. Jonna taps Confirm or Not now. The tap goes straight to the action service, past the model. That's her confirmation.

Couldn't the model just ask, and act when she types yes? Now and then it would take "yes, or could I have a new one?" for a yes. A tap on a card means one thing.

Over {{auto_limit}}, her tap isn't enough. One of our people has to say yes too, and she's told so. That's a **human in the loop**: a person on our side agrees before the system acts.

She taps Confirm at 18:44. The action service checks the order and the rule once more, since the card may be some minutes old.

An untapped card lapses after ten minutes. Once she has confirmed, a refund that waits for our person doesn't lapse. It's checked again when that person says yes.

The card catches a misunderstanding. Had the model misread her and proposed the boots, the card would have said boots, and she'd have tapped Not now. It doesn't catch a lie. And over {{auto_limit}} the refund waits for one of our people, overnight if the desk is closed.

Jonna has tapped Confirm. The action service calls the store, and the store pays 32.00. Its reply never arrives.

## Step 6: Pay each refund once {#once}

The action service waits ten seconds, and gives up. It can't tell whether the store paid. Say it sends the refund again. The store takes that for a new refund, and Jonna has 64.00.

The store won't stop it. Its own check is on the whole order, and 64.00 is under the 116.00 she paid. If {{lost_pct}} of replies are lost, that's {{lost_replies}}, and each can be paid twice when the rest of the order covers it.

> Think first: The store may have paid, or may not. Its reply is lost. What do we do?

Not sending again is no better. If the first call never arrived, she never gets the refund she confirmed.

Couldn't we look at the order first, and send only if it shows no refund? The first call may still be on its way. We'd see nothing and send again, and then both would pay.

So we must send it again, and have the store see that it's the same one. Only the store can check and pay in one step.

We write it down before calling. When the card is drawn, the action service adds a row to the action ledger: a table with every action and where it stands. The row gets an **idempotency key**: a name for this one action, sent with every try, so the action happens once.

{{figure: lost-reply}}

The store has seen the key, so the second try pays nothing. It returns the first result: paid, 32.00.

A small job, the settler, does the sending. Each minute it takes the rows that have been running for over a minute, and sends them again with the same key. Jonna's row was running at 18:44, and at 18:46 it's done. Had the first call never arrived, the second would have paid, once.

A row moves through a few states:

| State | It means |
|---|---|
| proposed | The card is on her screen |
| waiting | She confirmed, and one of our people must say yes |
| running | We've called the store, or are about to |
| done, failed | The store did it, or refused |
| ended | She tapped Not now, our person said no, or the card lapsed |

Her tap moves the row from proposed to running in one write, and only if it's still proposed. So a double tap does nothing. Over {{auto_limit}} it moves to waiting, and our person's yes moves it to running. The settler ends a card that has lapsed, so a new one can be drawn.

The table also allows one row for each order line and kind of action, not counting rows that failed or ended. So a second browser tab finds the first card, and a lamp that's been paid for can't be paid for again. Nor can it be returned for money: a return pays nothing by itself. When the item is back, the money goes out as that line's one refund.

A cancel runs the same way. If the parcel leaves just before our call, the store refuses, and the row becomes failed. She reads that it has left, and that she can send it back.

The cost is a table and a job to look after, and a refund that can stand at "running" for a minute or two. The store also remembers a key for a day only. So a row nearly that old is never sent again, and a person checks it.

The money has moved once. Now the bot has to tell her.

## Step 7: Hold back what the records don't show {#say}

The refund is done. The chat service reads that in the ledger, and asks the model for a closing reply:

"I'm sorry the lamp came cracked. Your 32.00 dollars is on your card now. I've sent you a new lamp too."

Banks take three to five days, and nobody sent a lamp. Jonna will hold the store to both.

> Think first: The refund went through as it should. What can still go wrong in the sentence about it?

We could tell the model never to promise anything. It would still slip, and a slip here is a promise in the store's name.

So we check each sentence before she sees it. Code compares every amount, date and time with the facts looked up for this message. Then the small model answers two questions:

- Does the sentence say that we did something for her, or promise that we will?
- Does it go against a verdict, such as "no" for boots that can go back?

A sentence that fails any of this is held back. Only code speaks about actions. Its sentence comes from the ledger row, with one fixed wording for each state.

This is an **output guardrail**: a check between what a model writes and what the reader sees.

{{figure: held-sentences}}

"I'm sorry the lamp came cracked" states no fact and makes no promise, so it goes out. The sentence about her bank card has the right amount, but it speaks about an action, so it's held. So is the new lamp.

The row says done, so code adds its own line: "We've sent 32.00 dollars back to your card. Banks take three to five days to show it." While the row was running, she read: "We're sending your refund."

This costs plainer words, and a short wait for each sentence. If every sentence is held back, she sees a fixed line that says what we do know.

It also lets some things by. The small model misses some promises and some wrong answers, and holds back some harmless lines, so step 11 counts its mistakes. If a wrong "yes, you can still cancel" slips out, the true verdict stands right under it.

And a true date about the wrong item gets by: code sees that 31 January is in the facts, not that it belongs to the blanket.

At 18:47 she writes something that no refund answers.

## Step 8: Fetch a person by rule, not by doubt {#when}

"The crack cut my hand, by the way." The model writes: "Sorry to hear that! Anything else I can do?" Every check passes. But a person was needed, and nobody was called.

> Think first: What tells the bot that Jonna needs a person now, if the model feels no doubt?

We can't wait for the model to say that it's unsure. It isn't unsure here: a model can be calm and wrong, and it hedges on easy questions. Nor can we wait for Jonna to ask, since she mentions the cut in passing.

So we decide before the model writes. The small model reads each message first, and marks a few signs: someone is hurt, a legal threat, a request for a person. Code adds what it can see for itself: the same thing asked a third time, no rule found, an action refused twice.

A list of rules then says which signs fetch a person. This is called **escalation**: passing a conversation to a person, because a rule says so.

{{figure: five-messages}}

A list of words, such as cut and hurt, would be simpler. It would find this message. It would also find "cut my order in half", and miss "there's blood on the box".

"The crack cut my hand" is marked as hurt, so the bot writes no reply of its own. Code sends a fixed line and fills in the item: "I'm sorry you're hurt. Please don't use the desk lamp. I'm getting a person now."

A request for a person is always met. A refund over {{auto_limit}} isn't on the list, though. It waits for its second yes while the bot goes on talking.

Why not fetch a person whenever in doubt? About {{handoffs}} go to the desk already. In {{needless_pct}} of them, the person did nothing the bot couldn't have done.

That's {{needless}}. At {{person_cost}} each, they cost {{needless_cost}}, or {{needless_ratio}} the models' whole bill.

The other mistake is worse for the shopper: someone stuck, or hurt, with a bot. So we count both, rule by rule:

- Needless handovers: the desk marks them, with one tap when a conversation closes.
- Missed ones: we count shoppers who write again about the same order within seven days. And each week, people read 200 messages marked "not hurt": the ones that came closest to "hurt", some that hold a word such as cut, and some drawn at random.

Those 200 turn up examples to test with. They're too few to say how many we miss.

Jonna is waiting for a person, and Tobin is free. What does he see?

## Step 9: Give the person one page, not the chat {#hand-over}

Say that Tobin gets the chat, two screens of it. Jonna is waiting, so he skims, and asks her to start again. She tells him about the cracked lamp. He refunds it from his own screen, and she has 64.00.

> Think first: Tobin takes over at 18:48. What does he need on his screen, and what must the bot stop doing?

He needs one page, and code fills it from what we already keep:

- From the state: what she wants, and what we told her.
- From the lookups: her orders, as of now.
- From the ledger: each action, and where it stands.
- On top: the rule that fetched him.

The model adds two sentences, marked as its own. If it wrote the whole page, it could leave out the refund, or make one up. Facts come from the records.

This is a **warm handoff**: the next person starts where the last one stopped, with the facts in hand.

{{figure: what-tobin-sees}}

His first words are: "Jonna, is your hand all right?"

Now the second refund. Tobin's refunds go through the same action service as the bot's, so the same rules and the same ledger hold for him. If he tries to refund the lamp again, the service says it's already paid.

And the bot must stop writing. Each of its sentences goes out only if the bot still owns the conversation, which is checked in the same step as the send. When Tobin closes it, her next message goes to the bot again.

This has costs too. The desk's screens must call our action service, which is work for another team. And Tobin may trust the model's two sentences and read no further. So they look different from the facts, and the whole chat is one click away.

When everyone at the desk is busy, Jonna is told how long the wait is. She may leave, and the answer comes as a message.

Every message now passes through two models, two lookups and a check. Jonna watches a blank line meanwhile.

## Step 10: Look things up before the model asks {#quick}

Follow one message through what we've built. It's read for signs. The model asks for its lookups, and they run. The model writes a first sentence, and that's checked.

One after the other, this takes {{in_turn_s}}. We promised the first words within {{first_target_s}}.

> Think first: The parts add up to {{in_turn_s}}. Which of them really have to wait for another?

The two lookups don't wait for each other, so run them side by side, and read for signs meanwhile. That's still {{asking_s}}. The slow part is the asking: the large model has to start and write a request before anything runs, and then start again to answer.

But most messages need the same two things: her recent orders, and the rules on the subject. So we don't wait to be asked. When a message arrives, three things start together:

1. The small model reads it for signs.
2. The store returns her orders, and code adds the verdicts.
3. The rules are searched, with her words, the state and her country.

The search doesn't know yet when she ordered, so it may bring a rule that wasn't in force that day. Once both are back, code drops those, in next to no time.

Then the large model is called once, with all of it in the prompt.

{{figure: one-clock}}

Now add it up again. The slowest of the three takes {{read_s}}. The model starts to write after {{first_token_s}} more. Engineers call that last wait the **time to first token**: how long until the first piece of the reply comes out.

Its first sentence takes {{sentence_write_s}} to write and {{check_s}} to check. So the first words leave us after {{first_words_s}}. What's left of the {{first_target_s}} is for her phone's network and the sign-in. The rest of the reply follows, a checked sentence at a time.

These are usual times, and some messages are slower. If no sentence is ready after {{fallback_s}}, code sends the status of her orders, with a button for a person. The reply follows when it comes.

If the order lookup itself is late, there's no status to send yet, so she sees "Checking your order". We count both. Past one message in ten, the wait needs work.

Couldn't we show sentences first, and check them after? Then she has read "I've sent you a new lamp", and taking it back is worse than waiting.

The cost is lookups that some messages never use, such as "thanks". They're cheap, and most messages save a call of the large model. The model can still ask for one more, and she sees "Checking your order" while it runs.

The bot now does right by Jonna. But a new version of the large model is out, cheaper and friendlier. Is it right for everyone?

## Step 11: Replay whole conversations before a release {#replay}

The new version writes warmer replies. We had another model grade the old and new replies one by one, and it preferred the new ones.

But told that the lamp "came cracked", the new version proposes a return, not a refund. The card looks fine, and Jonna taps it. Now she has to post a broken lamp.

> Think first: The new version's replies read better. What would tell us whether it treats shoppers better?

Test the conversation, not the reply. We keep {{test_cases}}, made from real ones with names and details changed. Each has a made-up store, and an end that two people from the desk agreed on.

A saved chat can't simply be played back, since her next message depends on what the bot says. So a model plays the shopper, from a short brief that says what she wants, what she knows and what she'd tap. This is called **user simulation**. The made-up store can misbehave too: it can lose a reply, or send the blanket off halfway through.

The end has two parts: what the store's records must hold, and the few things she must have been told. For Jonna that's the date for her boots, and that the blanket can't be cancelled.

Code compares the records, the dates and the amounts. A small grader, one more model, answers yes or no for the rest. We check the grader too, on 200 replies that people judged. If it differs on more than ten, we don't use it.

{{figure: two-ends}}

A model varies from one run to the next. So each case is played {{runs_each}}, and it's right only if every run is.

The new version gets {{fixed}} right that were wrong, and {{broke}} wrong that were right. That's {{worse_by}} worse.

Could that be luck? If neither version were better, each of these {{changed}} would be as likely to go one way as the other, like a coin toss. Then the gap would stay under {{luck}}, about twice the square root of their number, 95 times in 100. Ours is wider, so the new version is held back.

A few dozen cases may never fail: a refund paid twice, someone else's order shown, someone hurt left with the bot. One failure there stops a release, whatever the total says.

The small model has tests of its own, for the sentences of step 7 and the signs of step 8. People marked 600 of each, and half of them should be caught. We count misses and false alarms apart, and run the tests again whenever that model or its instructions change.

All this finds a large change for the worse. A version ten cases worse gets through, so now and then we also compare with one from half a year ago. Nor does it show that what shoppers really get is right. For that, people read real cases after the release, drawn at random:

| What | How much | What it can show |
|---|---|---|
| Refunds | {{audit_needed}} a month | With none wrong, we're 95 per cent sure that we meet the target |
| Returns and cancels | 300 a month | With none wrong, that fewer than 1 in 100 is |
| Answers | 300 a week, beside the facts logged with them | A rise from 1 wrong in 100 to 4, but not to 2 |
| Refunds paid twice | all of them, each night: code compares the ledger with the store | Every one |

Why read answers too? In step 1, Jonna got a wrong one, gave up, and never wrote again. Nothing else here would have noticed.

A refund counts as wrong when it paid the wrong amount or the wrong line, or broke a rule. A shopper's lie doesn't count: code did what the rule says.

At the rate we allow, {{audit_needed}} would hold about three wrong ones, so finding none would be rare. But one wrong is normal, and nobody rolls back for it: a bot at half that rate has a clean month only one time in five. So we also read three months together. There, up to three wrong still shows that we meet the target.

A version that passes goes first to one shopper in twenty, about {{canary_convs}}, for two weeks. It goes back if handovers rise by a tenth, or if shoppers who write again within seven days do. Refunds put right are too few to count like that, so people look at each one.

All this takes people's time. The played shopper can go wrong too, so a run where it left its brief doesn't count. Cases also age, so new ones come from what the desk had to put right.

That's the last piece. This is the final design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Four flows run through it. First, a plain question.

{{figure: flow-message}}

The refund takes the longest path, because each part of it can go wrong.

{{figure: flow-refund}}

When a person is needed, the bot stops writing.

{{figure: flow-person}}

And a change to any part of the bot goes out like this.

{{figure: flow-release}}

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend the most on the refund. Follow the money, and break it at each point: the amount, the yes, the call, the sentence. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what it may do, what a wrong refund costs, who the people are |
| 9 | Steps 1 to 3: a model call, the lookups, and what to remember |
| 14 | Steps 4 to 7: the refund, from the proposal to the sentence about it |
| 8 | Steps 8 and 9: when to fetch a person, and what they see |
| 9 | Steps 10 and 11: the wait, and testing a change |

Expect a push on a message that tries to trick the bot, or on a day when the action service is down. Others ask what a conversation costs, how a rule changes, or what you keep and for how long. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with one model call, and let Jonna's five messages break it.

1. An answer about no store: one model call, and its 30 days.
2. The missing facts: the model asks, our code looks up her order and the rule.
3. A pause of six hours: save what she wants, look up what's true.
4. The wrong amount: the model proposes a line, and code works out the money.
5. A question taken for a yes: a card, a tap, and a second yes over the limit.
6. A lost reply: a row before the call, and the same key on every try.
7. A promise nobody made: check each sentence, and let code speak about actions.
8. A cut hand, mentioned in passing: signs and rules fetch a person.
9. A person who starts again: one page from the records, one action service for all.
10. A blank line: start the lookups before the model asks.
11. A friendlier version that's worse: replay whole conversations, and compare the ends.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### A message that tries to trick the bot {#tricked}

A courier leaves a note on one of Jonna's orders. The order lookup returns it, so the model reads it.

{{figure: courier-note}}

This is a prompt injection: text that tries to give the model orders. We send notes as quoted text, with a line that says they aren't instructions. That helps, and it's no defense. So ask what a fooled model could do.

It can propose, and only that. Every lookup carries Jonna's own sign-in, so other shoppers' orders stay out of reach. No rule allows "everything". And nothing moves until she taps a card that says in plain words what will happen.

One hole is left. A fooled model can say that an item came broken when she never said so, and code takes its word. The card then offers a small refund that she must still tap. The limit and the running total cap what that can cost.

A fooled model can also talk. It may write "call this number for your refund". So links and phone numbers must come from our own list, or code takes the sentence out.

### Finding a rule, and changing one {#rules}

The search has to find one rule among hundreds. Each rule is one passage, never a page of them.

The search first drops rules for other countries, and versions too old for any order we'd still take back. Then it ranks what's left, by shared words and by meaning. If nothing is close enough, a person takes it.

The version that counts was in force on the day she ordered. The search runs before her order is back, so code picks that version afterwards.

{{figure: rules-in-force}}

When Jonna asks, the usual rule's 30 days are over. The rule itself is still in force, so the search finds it, but it no longer helps her. The holiday rule still covers the boots, and the rule for broken goods still covers the lamp.

An edit never changes a rule in place. It makes a new version with a start date, words and fields together. The replayed conversations run against it before it starts, because a wrong field is wrong for everyone at once.

What if a rule is wrong today? The policy team can withdraw it at once. Until the new version is ready, questions about it find no rule, so they go to the desk.

### What a conversation costs {#bill}

One message costs {{turn_cents}} in all. Here are its parts.

{{figure: bill}}

Most of it is the large model reading: the state, the last messages, her orders and the rules.

The start of the prompt is nearly as long, and costs far less. It holds our instructions, the same for every shopper, so the host keeps the work done on it and charges less. That's called prompt caching, and it only works if the shared part comes first.

That makes the models' bill {{daily_cost}}, beside {{needless_cost}} for needless handovers. Reading refunds takes people about {{audit_hours}}.

One cost is in none of these sums: our people's yes to each refund over {{auto_limit}}. Many of those are plain returns, such as boots that came back unworn. Once the item is back, the policy team could allow more without a person.

A long chat costs more because it has more messages, not longer prompts: old messages drop out, and the state stays short. A smaller model might do for easy replies, such as "where is my parcel". The replayed conversations decide that.

### A shopper who claims too often {#claims}

The limit is on each refund. So a shopper who says that ten small things came broken gets ten small refunds, and each one is within the rules.

So the ledger also keeps a running total for each shopper: what they were refunded without a person in the last 90 days. Say the most is 100 dollars. Over it, a refund needs the second yes, however small it is.

Two taps at the same moment could both see room under the total. So checking the total, adding to it and moving the row to running are one write. A refund that fails gives its amount back.

What does the shopper see? "One of our people will look at this one." The bot never accuses anyone.

### Refunds left running too long {#stuck}

A bad release takes the settler down for a day and a half. The action service goes on taking taps, and it still loses the reply for {{lost_replies}}. Nobody sends those again. So when the settler is back, it finds rows of every age.

{{figure: stuck-rows}}

A young row is easy. It's sent again with its key, and the store either pays or says it already did.

An old one isn't. After a day, the store has forgotten the key, so the same refund looks like a new one, and could be paid twice. So past 20 hours a row is never sent again, which leaves room for clocks that differ.

A person looks for the refund on the order, and then closes the row or starts a new one. Looking is safe by now, since no call can still be on its way.

It should never have taken a day and a half to notice. A separate monitor reads the ledger once a minute, and rings when any row has been running for five minutes. So someone hears within six minutes of the first stuck refund.

And what does the shopper see? The row says running, so code's sentence says: "We're sending your refund. It's taking longer than usual, and you don't need to ask again."

### The phone drops in the middle of a reply {#dropped}

Jonna is on a train, and the connection drops after two sentences. Each sentence we send has a number, and the reply is saved as it's written. When her phone is back, it asks for whatever comes after the last number it has. The model isn't called again.

A tap on Confirm may be sent twice, because the phone never heard the answer to the first. The second finds the row already running, and changes nothing.

Two messages sent quickly take turns. The second waits until the first has its reply and the state is updated. The same holds for two devices: there's one conversation, and one queue of messages.

### When a part is slow or down {#down}

The rule: no sentence goes out without its check, and no action runs without its row.

{{figure: down}}

The large model has a limit too. Its host caps how much we may send in a minute, and the busiest hour brings {{peak_turns}}. We reserve room for that, and replays before a release wait for quieter hours. Past the limit, shoppers see the same buttons as when the model is down.

At two in the morning the desk is closed. A refund that needs a second yes waits, and she's told that the desk opens at 07:00. Someone who's hurt can't wait. They get the fixed line, the number of the emergency services, and a person on call is woken.

### What we keep, and for how long {#kept}

A shopper writes three weeks later: "Your bot told me I could send it back." Can we tell?

The message log can. For each message it holds what was looked up, which rule and which version of it, what was said, what was held back and what was tapped. So an old answer can be explained, even after the rule has changed.

Shoppers do type card numbers. Code takes them out as a message arrives, before any model reads it and before anything is saved. It looks for long numbers in the pattern of a card, so one spelled out in words can get by.

A message marked as hurt stays in the desk's own case, and never enters the log. Only the people who read refunds and work on the bot may open the log, and each look is recorded.

How long is for the store's lawyers to say. A fair start is 90 days for chats and the log, and years for the ledger, since it's a record of money. If she asks to be forgotten, her chats, state and log go. The ledger rows stay for as long as the law asks, with no words of hers in them.
