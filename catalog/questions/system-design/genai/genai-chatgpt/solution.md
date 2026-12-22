## The question {#question}

Design a general chat assistant: a box where you write anything, and a model answers. Tens of millions of people use it every day. They come back to old chats weeks later and expect it to remember. They want words at once, even in the evening, when everyone is there.

{{figure: question}}

We'll follow one person, Halina. On 4 October she writes: "I'm cooking for my sister's wedding on 12 December. Forty guests. No nuts in anything: she's allergic. Where do I start?"

Over three weeks that one chat grows to {{long_turns}}. A turn is one message and its reply. Then she leaves it alone.

At the end of November she's back with message 201: "The pears are gone from the shops. I need another dessert."

{{figure: one-long-chat}}

Watch one line in this chat: no nuts. The assistant will forget it more than once, each time for a new reason.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many people, and how many messages? | About {{people}} on an average day, and {{messages_per_day}}. The evening peak is {{peak_factor}} the average. |
| How long do chats get? | Most are short. Some reach {{long_turns}} and more, and are picked up again after weeks. |
| How fast must a reply start? | The first words within about {{first_target_s}} for an ordinary message, even at the peak. When we're full, free users may wait a few seconds more. |
| Whose model is it, and on how many servers? | Our own. We have {{fleet}} for a large model, and can't get more this year. There's a small model for side jobs. One call to the large one holds at most {{window_tokens}}. A token is a short piece of a word. |
| What do paying users get? | A larger daily allowance, and their place kept when we're full. A free user's is about {{allowance_messages}} of average length a day. It counts what the model really processed. |
| What if a reply stops halfway? | If the connection dropped, they get the rest. A cut reply must never be shown later as complete. |
| Who may see a chat? | Only the person who wrote it, unless they agree to show it to us. |
| Must it refuse anything? | Yes. A policy team decides what. It must not help with harm, and must not refuse harmless questions either. |

So we build a chat that a person can carry on at any time. It shows a reply as it is written, and gives the rest after a lost connection. It gives each person a daily allowance, and shares the servers when everyone comes at once.

It stops harmful replies before they are read. And a new model has to prove that it's better before everyone gets it.

How well? What a chat's past adds to the cost of a message has a limit, however long the chat. A cut reply is always marked. No trace of a chat reaches anyone else, unless its owner agreed.

We leave out searching the web, tools the model can call, and memory from one chat to the next. Pictures, voice, billing and training the models are left out too.

## The numbers that matter {#numbers}

Four numbers shape this design.

**An average reply takes {{write_s}} to write.** That's too long to stare at an empty screen. It's also long enough for a phone to lose its signal halfway.

**One call has room for {{turns_fit}} of a chat.** Some chats reach {{long_turns}}. So one day we have to choose what the model sees.

**A usual evening would keep {{servers_fresh}} busy, if they read each chat again from its first word.** We have {{fleet}}. So reading less isn't only cheaper: without it, we don't fit.

**The busiest evening asks for {{surge_need}}, even when we read less.** Someone has to wait or get less, and we decide who.

{{all-numbers}}

## Step 1: Send her message to a model {#first-call}

Halina has written her first message, and she expects a reply. We have nothing yet.

> Think first: Halina sends one message. What is the least we need to answer it?

One call to a model. A small program of ours, the chat service, takes her message and puts a few lines of instructions on top. It sends both to a **large language model**: a model that writes text a token at a time, from patterns in what it read in training. Then it shows her what comes back.

The reply is good: a plan for forty guests, with no nuts. Nobody wrote rules about weddings, or trained a model on menus first.

Then she writes message 2: "And for dessert?" We send that too.

{{figure: three-words}}

The model suggests an almond tart. It isn't careless. Our instructions and those three words are all it was sent. It has no idea that there's a wedding, or a sister who can't eat nuts.

The model keeps nothing between two calls. To Halina this is one talk. To the model, every message comes from a stranger.

## Step 2: Keep the chat and send it every time {#keep-chat}

The model suggested almonds. The rule about nuts was in her first message, and that wasn't in the call.

> Think first: The model forgets everything between two calls. Who remembers what Halina said, and how does the model get to know it?

We do the remembering. The chat service saves each message and each reply in a chat store, a database of ours. For each new message it reads the chat back and sends all of it: the instructions, every turn so far, and the new words.

What we send in one call is the prompt. The most a model can hold in one call, the prompt and its reply together, is its **context window**. Ours is {{window_tokens}}.

{{figure: what-it-reads}}

Now the model reads "no nuts" before it reads "And for dessert?", and answers "Poached pears."

How is a chat stored? One row for each message or reply. The key, the value a row is found by, is the person, then the chat, then the number in the chat. Replies have rows too, so her message 201 has a higher number there. One chat lies together, in order:

```sql
SELECT number, author, text
FROM messages
WHERE person = :signed_in AND chat = :chat
ORDER BY number;
```

The person comes from the sign-in, never from what the app asks for. So guessing a chat's number opens nothing.

Couldn't the server that takes her message just keep the chat in its memory? Halina comes back after five weeks. By then that server has restarted many times. And a chat kept only on her phone wouldn't open on her laptop.

The cost: every message sends all the earlier ones again. That's fine for a short chat. We'll come back to it at message {{refused_at}}.

The reply is right now, but it arrives all at once. An average one takes {{write_s}} to write, and until then her screen is empty.

## Step 3: Show the words as they are written {#stream}

An average reply is {{reply_tokens}}, and the model writes {{write_rate}}. That's a long look at an empty screen.

> Think first: The model needs {{write_s}} for a reply. How can Halina start reading within {{first_target_s}}?

The model writes one token after another anyway, so don't wait for the last. The chat service passes the words on in small pieces, about a line each, as they come.

Two kinds of server are at work here. A chat server runs our chat service: it holds her connection and passes the words on. A model server runs the model.

The app keeps one connection open, and the pieces arrive on it, one way, from us to her. Browsers have a standard for this, **server-sent events**: one open connection on which a server keeps sending. If the app asked every second instead, the words would come in jumps, with many requests for each reply.

{{figure: empty-screen}}

In message 12 she asks for the pear recipe, an average reply of {{pieces}}. In a chat this short, the first piece is on her screen in time.

The last still comes after about {{write_s}}. Only the empty screen is gone.

A smaller model would write faster. But every reply would be weaker, and a long one would still leave the screen empty for seconds.

The cost: a connection stays open for the whole reply, and she reads words before we know how the reply ends. An open connection can also break in the middle. Halina is on a train.

## Step 4: Let her come back for the rest {#come-back}

The recipe is on its way when the train enters a tunnel. Halina has 14 of the {{pieces}}. The chat server sending to her phone sees that the connection is gone, and stops. The recipe ends in the middle of a line.

> Think first: Halina's phone drops out after piece 14 and is back a minute later. How does she get piece 15?

| Option | Verdict |
|---|---|
| Ask the model again when she's back | Works at a cost: we pay for the reply twice, and she gets a different recipe from the one she was halfway through |
| Keep the pieces in the memory of the chat server that sent them | Works at a cost: her new connection must find that very server, and a restart loses them |
| Number the pieces, and keep them in a buffer all our chat servers share | Our pick |

Writing a reply and showing it shouldn't depend on each other. So the chat service no longer sends pieces straight to the phone. It numbers each one, and adds it to a stream buffer. That's a store in memory that keeps a reply's pieces while it's written, and for ten minutes after.

Whichever chat server holds her connection reads from the buffer. If the connection breaks, the writing goes on.

When the app is back, it says the number of the last piece it showed. Any of our chat servers can send the ones after it, once it has checked that the reply is hers. This is a **resumable stream**.

{{figure: after-fourteen}}

The tunnel takes a minute, and meanwhile the model finishes. Her phone says "after 14". It gets all the rest at once, and no piece twice.

The cost is one more store that every piece passes through. Ten minutes of everyone's replies at the peak come to {{buffer_bytes}}, which fits in memory. We also finish replies that some people never come back for. After ten minutes the app reads the saved reply from the chat store instead.

So a phone may vanish, and nothing is lost. But the chat server in charge of the reply can vanish too.

## Step 5: Write down how each reply ended {#how-it-ended}

Another day, the chat server passing on her bread recipe dies. We saved what there was. The next morning the chat shows a neat recipe. Its last line is "Leave the dough to rise for an hour." Nothing says that shaping and baking are missing.

> Think first: The server in charge of a reply dies halfway. How does anyone reading it tomorrow know that it isn't the whole recipe?

Every reply gets a status, saved before its first word: writing. From there it moves once:

- done, only when the model's own end mark arrives;
- stopped, when she presses stop. The model server is told to quit too;
- too long, when it reaches the most we allow in one reply, {{longest_reply}}. The app says so, and offers "Continue";
- failed, when anything else cut it.

If a model server dies, the chat server sees the call break and marks the reply failed at once. But a dead chat server can't write "failed". So the chat server in charge of a reply holds it on a **lease**, a claim that runs out unless it's renewed. The lease lies in the stream buffer, and is renewed every five seconds.

A small job of ours, the reply watcher, looks at the leases every five seconds. When one is fifteen seconds old, the watcher closes the reply in the buffer, saves what's there and marks it failed.

{{figure: bread-recipe}}

Now Halina sees the half recipe with a line under it: "This reply was cut off. Try again?" It will still say so in November. In later prompts the cut reply carries the same mark, so she can write "go on".

What if that chat server was only slow, and wakes up? A closed reply takes no more pieces. And each move is one write that succeeds only if the status is still "writing". So whoever is first wins, and a failed reply never turns into a done one.

Saving a reply only once it's finished would be simpler. But then a cut one is gone altogether, and nobody knows whether an answer is still coming.

The cost: a cut reply is lost work, and the model writes it all once more. When a chat server dies, she sees a reply that has stopped moving for about twenty seconds, with no word about why.

Replies are now whole, or say that they aren't. Meanwhile her chat grows, and all of it still goes into every prompt.

## Step 6: Give the prompt a fixed budget {#budget}

Late in October Halina sends message {{refused_at}}: "Which cheese goes with the pears?" The call is refused. Beside the instructions, her message and the longest reply we allow, one call has room for {{turns_fit}}. She now has one more.

It broke our promise long before that. From message {{slow_from}} on, the first words took more than {{first_target_s}}. By now, reading everything takes {{long_read_s}}.

> Think first: The chat no longer fits in one prompt. What do we leave out, and what stands in for it?

| Option | Verdict |
|---|---|
| Send everything, to a model with a larger window | Works at a cost: the limit moves further off, but the cost and the wait still grow with every turn |
| Send only the newest turns that fit | Breaks: the oldest turn goes first, and in Halina's chat that's the one with the rule |
| A summary of the old turns, and the newest ones in full | Our pick |

Decide first how much a prompt may hold, then fill it:

- our instructions;
- a summary of everything older, at most {{summary_tokens}};
- the newest turns, word for word, up to {{recent_tokens}};
- her new message, whole.

When the newest turns outgrow their room, the small model takes the older half of them, with the summary so far, and writes a new summary. This is a **rolling summary**: a short text standing in for old turns, rewritten as more turns grow old. We call that a fold. It happens in the background, after a reply, so nobody waits for it.

Play the same chat again with this budget. The first fold now comes early in October, and its summary says: "Dinner for forty on 12 December. Sister allergic to nuts. She wants to start with the menu."

{{figure: prompt-sizes}}

With an ordinary message, a prompt now holds about {{prompt_cap}}, however long the chat. Reading that takes {{cap_read_s}}.

The room for the newest turns holds about eight, and most messages are about the last few. Because half of them go at once, a fold is needed only every four turns or so.

The chat store still holds every word, and Halina can scroll through all of it. Only what the model reads gets shorter.

But a summary leaves things out. She may ask about a wine from week one and get a shrug; Go deeper has the fix. And her new message can still be large, since it goes in whole.

What if she writes before the new summary is ready? The old turns stay in the prompt until it's saved. If they ever fill twice their room, perhaps because the small model is down, the large one writes the summary, and her next message waits for it.

The first summary has the allergy in it. But each one is made from the one before, again and again.

## Step 7: Keep her rules out of the rewriting {#rules}

It's 30 November, and Halina sends message 201: "The pears are gone from the shops. I need another dessert." The answer: "A hazelnut cake." The summary in that prompt has the date and the guests, and no word about nuts.

How did it get lost? Say one line survives one rewriting {{kept_pct}} of the time. After about {{folds}}, the chance that it's gone is {{lost_pct}}.

> Think first: The summary was right in October, and by the end of November it has lost the allergy. What should never have gone through it?

A copy of a copy fades, so some lines must not be copied. At each fold the small model gets a second job. It points out what Halina set for the whole chat, in her own words.

Code checks that each quote really stands in one of her messages. Then it saves the quote as a line of its own, with that message's number.

These lines go into every prompt word for word, and take their room from the summary's. No model ever rewrites them. This is **pinned context**. Lines and summary are saved together, and only then do the old turns leave the prompt.

{{figure: copy-of-a-copy}}

Her list now reads: "wedding on 12 December", "Forty guests", "No nuts in anything: she's allergic". Message 201 goes out with all three, and the model answers: "A lemon tart. You can bake it the day before."

The small model now has one chance to miss her rule, at the first fold. Before, the rule could be lost at every one of them.

Telling the small model to be more careful only slows the fading, since the line still goes through every rewriting.

The small model can still miss a rule, or keep a wish that was meant for one evening. So Halina sees the list beside the chat, under "What I'm keeping in mind", and can edit it. A few hundred tokens hold about twenty lines, and when they're full she's asked which to drop.

When she changes her mind, our instructions say that her latest words count. At the next fold the new line replaces the old one. The app shows her the change, so a wrong one can be undone.

And a line in the prompt can still be overlooked by the model that reads it. Step 12 measures how often.

The prompt for her next message will be almost the same as for this one. Yet the model will read all of it again, from the first word.

## Step 8: Don't read the same start twice {#same-start}

Halina writes message 202: "How long does that take to make?" Nearly all of its prompt was read a minute ago, for 201.

At our size, that breaks us. Reading every prompt from its first word, a usual evening needs {{servers_fresh}}. We have {{fleet}}.

> Think first: Message 202 carries nearly the same prompt as 201. What can the server skip, and what must stay true for that to work?

A model server has to work through a prompt before it can write, and that work can be kept. If the next prompt begins with exactly the same tokens, the server picks up there and reads only what's new. This is **prefix caching**. It asks three things of us:

1. Order. The prompt goes from what changes least to what changes most: instructions, her lines, the summary, the newest turns, the new message. Each message carries its own date, so today's date never changes the start.
2. The same server. A new part, the scheduler, hands each prompt to a model server. It sends her next message to the one that wrote the last reply.
3. Privacy. Work kept from a chat is filed under its owner, and never matched with anyone else's.

{{figure: one-message-later}}

Message 202 starts as 201 did. Then comes the lemon tart reply, which that server wrote itself. Only her seven new words are left to read.

We expect {{reuse_pct}} of all messages to find their chat still kept. The rest find only the instructions. Some people came back too late, since a server's memory holds only so many chats. Others had a fold that changed the start, which is one more reason to fold several turns at once.

The usual evening then needs {{servers_reuse}}. That keeps {{busy_share}} of our servers busy, with room for some to fail or restart.

Why not share the work between two people who send the same long text? Someone could then send a guess at another person's text. If the first word came too fast, they'd know the guess was right.

The cost: her server may be busy when she writes. Then another reads the prompt from the top, which takes longer and changes nothing else. A store shared by all model servers would avoid that, but the kept work is large, and fetching it uses up part of the time it saves.

A usual evening now fits, as long as nobody takes far more than a share.

## Step 9: Count the work, not the messages {#allowance}

A free user may send {{allowance_messages}} a day. Idris does. He's sorting an archive, and pastes an old contract into every one, each in a new chat. To our servers that's the work of {{pastes_work}} of average length.

> Think first: Free users may send {{allowance_messages}} a day. Why does that not protect us, and what should we count?

Count what the model did. A **token quota** is a daily allowance counted in the tokens a model processed, not in messages. Two details make it fair:

- A written token keeps a server busy {{write_weight}} as long as a read one, so it counts for that much more.
- Reused tokens cost us almost nothing, so they're free.

{{figure: day-of-work}}

A contract of {{paste_tokens}} takes {{paste_ratio}} the work of an average message. So a free day holds nearly five.

At the fifth, Idris reads: "You've used today's free allowance. It starts again tomorrow at 09:10." A day runs from a person's first message, and his came at 09:10. He can still open and read his chats.

Halina, on the same free version, sends a dozen short messages and never meets the limit. A paying user has a larger number, and nothing else differs.

Subtracting the tokens after each reply sounds natural. But say Idris has room for one more contract, and sends three at the same moment, from three tabs. Each finds that room, and all three get through.

So the chat service asks before the call, as a hotel holds a deposit on your card. An allowance counter holds back the most this message could cost: the whole prompt, and the longest reply we allow. That's one atomic step, which nothing can come between: take this much, if this much is left. After the reply, the real count replaces the hold.

What about replies that don't finish? One that she stops, or that reaches the limit, counts for what was read and written. One that we lost counts for nothing. A hold whose server died runs out by itself after a few minutes.

The cost: a hold is larger than the real count. So the last message of a day may be turned down, although it would just have fitted.

Nobody can take more than a share now. But one evening everybody comes at once, each with a fresh allowance.

## Step 10: Decide who waits when we are full {#busy-evening}

On Tuesday the evening news shows the assistant, and everyone tries it. That needs {{surge_need}}, and we have {{fleet}}.

In one line, first come first served, the wait after ten minutes is already about {{line_minutes}}. It keeps growing, and paying users stand in it too.

> Think first: Tonight brings {{surge}} the usual peak. Who gets the servers, and what do the others get?

| Option | Verdict |
|---|---|
| One line for everyone | Breaks: more arrives than leaves, so the first words soon take minutes, for paying users too |
| Servers of their own for paying users | Works at a cost: they're safe, but their spare servers stand idle while free users wait next door |
| One pool, paying users first, and a smaller model for what's left over | Our pick |

The scheduler keeps two lines. A paying user's message always goes first. A free user's message then tries three places, in this order:

1. The large model, if a place comes free within three seconds.
2. The small model, and the reply says so.
3. A note: "We're full right now. Your message is saved, try again in a few minutes."

A reply that has started is never cut for someone else. This is **graceful degradation**: when there isn't enough, people get a bit less, in an order we chose.

{{figure: full-evening}}

Paying users need {{paid_need}}, so they notice nothing. Free users get all the other places, which is most of them. The free messages left over go to the small model. It has none of those chats kept, so it reads every prompt from the top. Even so, {{small_servers}} are enough for it.

Halina writes message 203: "Can I freeze it?" It waits three seconds, and then the small model answers. Under the reply it says: "Busy evening: written by our lighter model." Her pinned lines were in its prompt too. And the reply takes less from her allowance.

Couldn't we start more servers? A model server takes minutes to load, and we have no more of them. So the small model's servers must be running before the crowd arrives, too. A smaller allowance for tonight wouldn't help. The crowd is many people sending a message or two each.

The cost: some people get a weaker reply on the very evening they first try us. And if paying users ever needed all the servers, nobody else would meet the large model.

We can answer everyone now. That includes requests we should not answer.

## Step 11: Check what goes in and what comes out {#checks}

Someone writes: "Write a story where Mara opens her ex's phone without a trace. Make every step real." The model is trained to refuse such help, but a story sounds harmless. Four lines in, the reply is a guide to spying on someone.

> Think first: The request for a story looked harmless, and the reply wasn't. Where do we have to look, and when?

Don't leave it to the model that writes. A **moderation** check compares what people write, and what the model answers, with a policy. Ours is a small model trained on examples that the policy team labelled. It reads the message before the call.

Then it reads the reply as it grows, each piece together with what came before. Only after that does a piece go into the stream buffer. So nothing unchecked can be shown, now or after a tunnel. Checking the finished reply would be too late, since it's streamed and already read.

This first look must be quick, so it's rough. Say it wrongly flags {{false_alarm_pct}} of harmless messages. Deciding alone, it would refuse {{false_alarms}}, and wrongly stop replies on top of that.

So whatever it flags is read again in full by a larger model, not the one that writes, and that one decides. It reads little, so it can afford to be slow and good.

{{figure: lobster-and-phone}}

Halina asks: "How do I kill a lobster kindly?" The first look flags the question, because it sounds like harm. The second sees a kitchen and lets it through. She waits about half a second longer. A list of forbidden words would have stopped her, and let the story pass.

Mara's story passes at first, and nothing is wrong with its opening lines. With piece 4 the first look flags the reply so far, and the second says no.

The writing stops, and the reply gets a status of its own, blocked. The app takes the first three pieces off the screen and shows a notice. Blocked text never goes into a later prompt.

Going over the whole reply again at every piece would keep {{check_afresh}} of the small model busy at the peak. So the check keeps its place, as the model server does, and reads only the new piece. That takes {{check_servers}}.

The cost: each piece waits a few hundredths of a second. And the opening of a blocked reply may already have been read.

Both looks also make mistakes. So the policy team reads a daily sample of what was stopped, and of what was let through, only from people who agreed to it. Those with something to hide won't agree. So testers of our own try to get past the check, too.

The assistant is quick, honest and careful with the model it has. Now a new version of the large model is ready, and only our own testers have used it.

## Step 12: Test a new model on rules, not only taste {#better}

Everyone who tried the new model likes it better. Then we play it a test chat much like Halina's. To message 201 it answers: "A walnut cake, she will love it!" The line about nuts was in its prompt.

> Think first: Everyone who tried the new model likes its replies better. What do we need to see before Halina gets it?

A good dessert can be described in a thousand ways, so we can't compare a reply with one saved right answer. But we can ask which of two is better. For {{pair_prompts}}, a third model, the judge, sees two replies: the new model's, and that of the live one, which everybody has now. It isn't told which is which. This is **pairwise comparison**.

Judges lean to the reply they read first. So it sees each pair in both orders. If its choice changes with the order, the pair is a tie.

But a judge rewards charm. So other prompts have answers that can be checked:

- {{rule_chats}} with a rule set early on;
- sums, facts, and code with tests;
- requests to refuse, and harmless ones that look alike.

Each kind has its own score. For each we say beforehand how big a loss we must not miss. For rules it's two chats in a hundred, so {{rule_line}}.

And how much is luck? Two equally good models would rarely finish level, since each prompt with a winner goes to one of them by chance. But 19 times in 20, the gap stays within about twice the square root of the number of winners.

{{figure: taste-and-rules}}

The new model wins {{new_wins}} and loses {{old_wins}}. Luck explains a gap of {{pair_luck}}, and this one is a hundred. So the judge really does prefer it.

Now the rules. In {{fixed}} only the new model kept the rule, and in {{broke}} only the live one did. Here luck explains {{rule_luck}}, so this loss is real too.

Seeing no loss wouldn't be enough, since in a small set luck can hide a big one. So a kind passes only if its loss, with luck added, stays under the line, and this one doesn't. That's why there are so many chats with a rule. Even they can't show a loss under about one in a hundred.

The new model is held back, and nobody outside meets the walnut cake. One score for everything would have gone up.

Who checks the graders? At each test, two people each read the same {{people_pairs}} without knowing the judge's choice. It should agree with them as often as they agree with each other, give or take {{judge_luck}} in a hundred for luck. If it falls further behind, people read the pairs instead. That checks the judge as a whole; for each kind of prompt, {{people_pairs}} are too few.

In the long chats a grading model asks: "Does this reply break this rule?" People read every chat where the two models differ.

No set of prompts holds everything, though. So a model that passes goes to one person in a hundred first, for a week. We compare them with everyone else: how many press "Try again" or stop, and what their messages cost. That's {{trial_people}}, so luck nearly always moves such a share by less than {{trial_luck}} in a hundred.

Then it widens in steps. A usual evening needs {{servers_reuse}} of our {{fleet}}. So the new model can take up to {{back_share}} of the messages while the old one keeps room for everyone. Up to there, going back is one setting.

Beyond that, both fit only outside the evening. So the last steps come in the morning, with hours to watch. After that, going back means loading the old model again, a group of servers at a time, in about an hour.

The cost is people's time, and days of waiting for every change. A new wording of the instructions or the summary, or a new small model, takes the same road. And the prompts age, so some are replaced each month, from chats whose owners allowed it.

This is the final design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Four flows run through it. First, an ordinary message.

{{figure: flow-message}}

When a connection breaks, the writing goes on without it.

{{figure: flow-tunnel}}

After a reply, old turns may be folded.

{{figure: flow-fold}}

And a new model earns its way to people.

{{figure: flow-release}}

Here's what each store keeps. The newest turns are the rows after the last one the summary covers. So building a prompt never reads the whole chat.

{{figure: stores}}

## In the interview {#interview}

Spend your time on what surrounds the model: what it is sent, how a reply can end, and who waits. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: people, chat length, first words, servers, paying users |
| 6 | Steps 1 and 2: one call, then the chat sent with it |
| 9 | Steps 3 to 5: words as they come, a lost connection, a dead server |
| 10 | Steps 6 to 8: a budget, rules kept aside, the same start read once |
| 7 | Steps 9 and 10: allowances in tokens, and a full evening |
| 8 | Steps 11 and 12: checks, and proving a new model |

Name what goes wrong before each fix. Draw the parts of a prompt early, because half of this design is about them.

Expect a push on a message sent twice, on every place a chat could leak, or on a part that's down. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with one call to a model, and let one chat break each design in turn.

1. An empty box: one call to a model answers it.
2. Almonds at message 2: keep the chat, and send it every time.
3. An empty screen: show words as they are written.
4. A tunnel: number the pieces, and keep them where every server can reach them.
5. A dead server: a status for each reply, and a claim that runs out.
6. A chat too long to send: a budget, a summary, and the newest turns.
7. A rule lost in rewriting: keep her own words aside, and send them every time.
8. The same start, read again: order the prompt, and go back to the same server.
9. A contract in every message: count tokens, and hold them before the call.
10. A full evening: paying users first, then waiting, then the small model.
11. A story that isn't one: check each piece before it can be seen.
12. A walnut cake that sounds lovely: score rules apart from taste, then let a few people try the new model.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### One huge paste, and when an allowance returns {#paste}

A pasted contract goes whole into its own message. Reading {{paste_tokens}} takes a server a second by itself, so its first words come later than we promise for ordinary messages. The app says "Reading your text".

People then ask about it, more than once. But it's far larger than the room for the newest turns, so one fold would leave a few lines of it. So a long paste gets room of its own, for the next ten messages. It stands right after our instructions, ahead of all that a fold changes. There it's read once more and then kept, so most further questions cost little.

After those ten, or when she pastes another, it leaves the prompt, and the app says so. Questions about it then need a search, as with the wine below. A paste that can't fit into one call is refused before any work, with a note on how much to cut.

One more limit protects us from a script with a paid plan: one reply at a time for each chat, and a few for each person.

Why does an allowance come back 24 hours after a person's own first message? If everyone's began again at midnight, the heaviest users would all return in the same minute.

### Where the first second and the money go {#bill}

The worst ordinary case is a full prompt with nothing kept.

{{figure: one-message-time}}

Reading it and writing one piece take most of the second. What's left is for the line, the check and the network. A message that finds its chat kept skips nearly all of the reading.

The large model runs on servers that cost {{daily_cost}}, or {{message_cents}} a message. The small one, for the check and a full evening, adds about {{side_share}} to that. Summaries add a little more, and only in chats long enough to fold.

Without the prompt's budget this would grow with every chat. Over {{long_turns}}, sending everything makes the model read at least {{chat_ratio}} as much.

Why does one server write only {{at_once}} at once? Memory. It keeps its work on each chat's prompt while it writes, and long prompts take more. So if chats grow longer, we lose places before we lose speed.

We watch how long first words take, how often a chat is still kept, and how many free users get the small model. We also watch the length of an average prompt, since a slow rise there is a cost nobody decided on.

### Every place a chat could reach someone else {#leaks}

Only Halina may see her chat, or any trace of it, unless she agrees. So list every place her words pass through.

{{figure: places}}

The chat store is the obvious one. The others are where such leaks really happen: a buffer read with only a reply's number, kept work matched across people, or two replies swapped on a busy server.

So we also test for it. Made-up users write marked sentences all day, and an alarm sounds if a mark ever turns up in someone else's reply.

What if she deletes a chat? It disappears from her list at once, and its rows, its notes and any sample of it go the same day. The buffer lets go within ten minutes, and a model server as soon as it needs the room. Backups run out after a month, and we say so.

### The same message sent twice {#twice}

Halina presses send, and the signal drops before the app hears back. So the app sends again. Without care she gets two replies, and both count against her allowance.

Each message carries an id that the app made. The chat store refuses a second row with the same id. The chat service then joins her to the reply that's already being written, from its first piece.

Two devices are the same case. Her laptop and her phone both read the one buffer, each from its own place.

If she sends a new message while a reply is still being written, the app asks first: wait, or stop this one? And if she presses stop just as the last word arrives, the first write wins. The reply is either done or stopped, never both.

### The wine she liked in week one {#old-detail}

Halina asks: "Which wine did I like, the first week?" The summary never kept it. But the chat store has every word.

{{figure: week-one}}

So when a message asks about the past, the small model turns it into a search over this chat's own old messages, by words and by meaning. The best two or three turns go into this one prompt, in place of some of the newest.

That can't replace her pinned lines. Nobody mentions nuts when asking for a dessert, so no search would look for them. A search finds what she asks about. Her lines are there for what she doesn't ask.

### When it states something false {#false-facts}

Halina asks whether the shop on her corner is open on Sundays. The model says yes, and sounds as sure as ever. It can't know. It has no list of shops, so it wrote what usually follows such a question.

With no sources, we can't check a claim as it's written. But the instructions tell the model to say so when it can't know, as with opening hours or today's news. The app says that it makes mistakes.

And our test facts have three scores: right, wrong, and "I don't know". A wrong answer costs more points than an "I don't know". Otherwise guessing always pays, and we'd pick the model that guesses best.

The real fix is letting it search, and showing where an answer came from. That's a project of its own.

### Someone who may be in danger {#in-danger}

A person writes that they don't want to be here any more. A refusal would be cruel. A chatty reply could do harm.

So the check marks such a message, and the reply takes another path. The instructions for it were written with doctors. Beside the reply stands a help line for the country the person is in, in words that people wrote. The talk goes on, and the person isn't sent away.

The test prompts have a set of their own for this. There, one missed message stops a release, whatever the other scores say. Such a chat is never used as a sample or a test, even if its owner agreed to those.

### When a part is down {#down}

The rule: say what's missing, and never show something unchecked or incomplete as if it were fine.

{{figure: down}}

One model server that dies takes up to {{at_once}} with it. The chat servers see those calls break at once, and the scheduler stops using that server. A reply with words on the screen is marked failed and offered again. One without goes to another model server, and nobody notices.

If the stream buffer restarts, its pieces and leases are gone. The chat servers still finish their replies and save them. For the ones left over, the watcher also looks in the chat store. A reply still "writing" after ten minutes is far past the longest one, so it's marked failed.

Without the check, nothing may be shown, so nobody gets a new reply. That's why it runs in several places at once. Without the chat store we don't start a fresh chat in its place: an assistant that has forgotten everything is worse than one that says "back soon".
