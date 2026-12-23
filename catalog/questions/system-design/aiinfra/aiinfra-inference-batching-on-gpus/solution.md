## The question {#question}

A model server runs on expensive graphics processors, and most of the time those chips sit idle between requests that arrive one at a time. Build a serving layer that groups the requests, so the hardware does more work each second. No caller may wait past a strict ceiling, memory may never overflow, and every reply must reach the right caller.

{{figure: question}}

We'll follow two people through one company. It runs a small model that reads a text and scores how likely it is to be a scam. Dozens of the company's services call it.

Ines sends a message in Chat: "running late, start without me". Chat holds it until the score comes back. Victor uploads a contract to Files, which needs a score too. His text is as long as the model can read.

If no score comes in time, a service falls back on a simple word list. So a late score is worth nothing.

## What we're building {#scope}

A few words first. An **accelerator** is a chip built for a model's sums, such as a GPU, with its own memory. The **runtime** is the software that runs the model on it.

A **token** is a piece of a word, the unit a model reads. One run of the model, from texts in to scores out, is a **pass**.

Ask before you design.

| You ask | They say |
|---|---|
| What does a request ask of the model? | One text in, one score out. The model is small, {{params}}. It doesn't write text. |
| How long are the texts? | Mostly short. More than half are at most {{first_edge}}. Longer ones are rarer, up to {{max_len}}, about one in a hundred. Anything longer is refused. |
| What is the ceiling, and what if we miss it? | {{ceiling_ms}} inside the server, for every request. A quick "busy" is better than a late score. |
| How much traffic, and how does it arrive? | {{peak_rps}} at the peak, one text to a request. It comes in bursts, sometimes a few dozen in the same millisecond. |
| What does a server have? | One accelerator with {{acc_memory}} of memory. We plan to use {{plan_pct}} of what a server can do, so a burst or a lost server has somewhere to go. |
| Does our runtime keep anything large in memory? | Yes. For this model, it writes out a number for every pair of words in a text. Go deeper looks at runtimes that don't. |

So we build a layer that does five things. It groups waiting requests into passes. It answers every request it accepts within the ceiling, and says "busy" at once to the rest. It never sends a pass the memory can't hold.

It sends each score to the caller that asked, and nobody else. And it shows the gain on real traffic before anyone buys servers.

How well? A score leaves within {{ceiling_ms}} of its text arriving. At the rate we say a server can carry, at least {{in_time_pct}} of requests are scored in time.

We leave out models that write text, overnight jobs with no deadline, and training the model.

## The numbers that matter {#numbers}

Four numbers shape this design.

**{{fixed_ms}} to start a pass.** The accelerator pays it for every pass, however little is in it. Sharing a pass is a way to share this.

**{{ceiling_ms}} at most.** This covers a request's wait for other passes and the time for its own.

**{{max_len}} in the longest text.** It says how much one long text can cost everyone who shares a pass with it.

**{{acc_memory}} of memory.** It says how many long texts one pass can hold.

{{all-numbers}}

## Step 1: Score one message in one pass {#alone}

Ines presses send. Chat needs a score for her message before it delivers it. Let's start with the simplest server that can give one.

> Think first: Ines's message is about a dozen tokens. Where does the time of its pass go?

Give each request a pass of its own. A **load balancer** spreads requests over the servers, and picks the one that last looked emptiest. There, a process we'll call **intake** holds Chat's connection open and cuts the text into tokens.

The accelerator runs the model over those tokens once. Intake sends the score back on the same connection. The accelerator runs one pass at a time, and a pass can't be stopped once it starts.

{{figure: one-pass@whole}}

Now cut that time in two. One part is starting up: launching the model's many small steps, and copying the text over. That takes {{fixed_ms}}, whatever the text. It's called the **fixed cost**, the part of a pass's time that is the same whatever is in it.

The other part is the text's own work. We'll count every short text as {{first_edge}}, more than hers needs. Step 4 shows why. At that length, the work is {{msg_work}}.

{{figure: one-pass}}

So her pass takes {{msg_alone}}, and nearly all of it is the fixed cost. A faster accelerator wouldn't help much. It speeds up the text's own work, which is already the small part.

Over the whole mix of texts, the fixed cost is still {{fixed_pct}} of a request sent alone. At the peak, that adds up to {{solo_servers}}, and most of what they do is starting passes.

## Step 2: Put waiting messages into one pass {#together}

Sent one at a time, the peak needs {{solo_servers}}. Yet while Ines's message runs, others are already waiting. Each of them will pay {{fixed_ms}} again.

> Think first: Many messages are waiting, and each would pay the fixed cost. How can they pay it once?

Let one pass carry many messages. Stack them as rows of one block, and the model works through all the rows together. The fixed cost is paid once for the block, and each extra row adds only its own work. This is **batching**: running many texts through the model in one pass.

The messages wait in a **queue**, a line in the server's memory, until their pass starts. For now every message is short, so every row costs the same.

Take {{small_batch}}, Ines's among them. A pass each, one after another, they take {{apart_ms}}. As rows of one pass, they take {{batch_ms}}.

{{figure: share-start}}

Running several passes at once on one accelerator wouldn't do the same. Each would still start its own steps, and they would slow each other down.

Could we keep old scores, and skip the model for a repeated text? That helps with copied spam. But most messages are new, so most still need a pass.

The cost is a slightly longer pass. And every row is answered only when the whole pass ends, so Ines waits for her neighbours' work too.

Messages don't arrive in groups, though. Something has to decide when a group is ready to go.

## Step 3: Send whenever the accelerator is free {#free}

The usual rule is a batch size and a timer. Say, go at four messages, or ten milliseconds after the first of them arrived. Late at night, one message arrives alone. The accelerator is idle, and the message sits beside it until the timer ends.

> Think first: A message arrives and the accelerator is idle. Should it go now, or wait a little for company?

Try the rules on the same five messages. Four arrive close together, at 0, 0.4, 0.9 and 1.4 ms, and the fifth at 5 ms.

{{figure: send-when@timer}}

Sent one at a time, they need five passes. The fifth message ends at 7.9 ms, because it waits behind the others. On a busy server the line grows.

With the timer, the first four share a pass. The fifth starts a new batch, and a new timer, at 5 ms. It waits ten for nobody, goes at 15, and ends at 16.6 ms.

So don't wait for company. A **dispatcher**, the part that decides what runs next, watches the accelerator. If it's free and anything is waiting, the dispatcher sends a pass at once, with everything in the queue. While that pass runs, new messages collect, and they are the next batch.

{{figure: send-when}}

Now the first message goes alone, the next three go together, and the fifth ends at 6.6 ms. No message waits while the accelerator is idle.

| Rule | Verdict |
|---|---|
| Each message alone, in order | Works at a cost: nobody waits for company, but five messages pay five fixed costs |
| Four messages or ten milliseconds | Works at a cost: fewer passes, but a lone message waits beside an idle accelerator |
| Whatever is waiting, as soon as the accelerator is free | Our pick |

Nobody picks a batch size any more. At a quiet hour a batch is one message. At a busy one, it is however many arrived during the last pass. This is **dynamic batching**: letting each batch be whatever is waiting when the accelerator frees up.

The cost is that passes at a quiet hour are nearly empty, so much of the accelerator's time goes on starting them. Nobody else wanted that time.

Everything in the queue now goes together, whatever its length. Then Victor uploads his contract.

## Step 4: Give each range of lengths its own queue {#lengths}

Victor's contract arrives with a burst of short messages, and the dispatcher puts them all in one pass. Beside it, Ines's message costs {{doc_work}} of the accelerator's time, in place of {{msg_work}}.

> Think first: Victor's contract lands in the queue beside Ines's message. What does her message cost if they share a pass?

A block has one width. So every row is filled out to the longest one with **padding**, empty tokens the model still works through. Ines's few tokens cost as much as Victor's whole contract.

{{figure: padded}}

Say the burst is {{waiting}}. In a pass of their own, they take {{messages_ms}}, and Victor's contract takes {{contract_ms}} in another.

Filled out to his length, all of them together are {{joined_ms}} of work. That's over the ceiling before anyone has waited. Step 7 will show that such a pass wouldn't even fit in memory.

Why so much? The model compares every token of a row with every other token of it. So part of the work grows with the square of the row's length.

Texts of very different lengths must not share a pass, then. Keep {{ranges}}, one for each range of lengths. The first takes texts up to {{first_edge}}, and each next one goes up to twice the length of the last. A pass takes rows from one queue only.

{{figure: length-queues}}

This is **length bucketing**: keeping texts of similar length together, in a queue for each range. No row is ever padded past the top of its range. That's why we count Ines's message at the top of the first one: it's the most her row can cost.

| Option | Verdict |
|---|---|
| One queue, padded to the longest in each pass | Breaks: one contract makes every message beside it cost as much as a contract |
| Wait a moment, sort what is waiting, and cut it into passes | Works at a cost: neighbours are close in length, but every message pays the wait |
| A queue for each range, each to twice the last | Our pick |
| Twice as many, narrower ranges | Works at a cost: less padding, but nearly twice as many passes, each with a fixed cost |
| Texts end to end in one long row, with no padding | Works at a cost: on our runtime, one long row fills the memory; Go deeper takes it up |

Could we cut the contract into short pieces instead? The model scores a text by comparing its tokens with the whole of it. Scored in pieces, the contract would get a different score.

Some padding stays. An average row costs {{pad_factor}} what its text's own tokens would. And each queue with a text in it needs a pass of its own, with its own fixed cost.

Now there are {{ranges}} and one accelerator. Which one goes first?

## Step 5: Give every queue a turn in each round {#rounds}

Sending the fullest queue first looks best, since it fills the passes. But Victor's contract is alone in its queue. Any queue holding two texts goes before it, and the short ones refill while they run.

> Think first: The message queue is always the fullest. When does Victor's lone contract get its pass?

{{figure: turns@fullest}}

There's no telling: a fuller queue can go ahead of it every time. Work that is ready to run and is passed over again and again suffers **starvation**. Always sending the contract first only turns the problem round, since a run of contracts would hold up every message.

Work in **rounds** instead. When the accelerator frees up, the dispatcher takes everything waiting in every queue at that moment. It makes one pass for each queue that has any. It sends those passes in the order of their oldest text. Whatever arrives while the round runs waits for the next one.

{{figure: turns}}

So Victor's contract waits for at most the round under way, and then goes in the next. It doesn't matter how full the message queue is.

We simulated ten minutes of our mix of texts, arriving at random, on a server taking {{server_plan}}, three times over. With the fullest queue first, about one longest text in ten took over {{ceiling_ms}}, and in one run the worst took over a second. With rounds, every text was in time.

| Option | Verdict |
|---|---|
| The fullest queue first | Breaks: a lone contract can be passed over again and again |
| The queue with the oldest text first, one pass at a time | Works at a cost: about as quick as rounds, but newcomers make the passes ahead of the contract longer, so we can't say when it arrives how long it will wait |
| Rounds that take what is waiting now | Our pick: no faster, but a text waits for one round and then goes in its own |

The cost: a contract alone in its queue still gets a whole pass, and pays the fixed cost by itself. And a message that just missed a round waits for all of it.

A text now waits for one round, then its own. Nothing yet says how long a round may be.

## Step 6: Refuse what the next round can't hold {#door}

Files sends {{doc_burst}} at once. Our server last looked emptiest, so they all land on it, in the middle of a round. The next round now holds {{burst_ms}} of work, past the ceiling of {{ceiling_ms}}.

The last of the contracts will be late. So will any message that arrives just after that round starts.

> Think first: A text may spend {{ceiling_ms}} in the server, and it may have to wait out one round first. How long may a round be?

Work back from the ceiling. Reading the request and sending the reply take {{outside_ms}}. What's left must cover the round under way, and then the text's own round. So each may take half: {{ceiling_ms}} less {{outside_ms}}, halved, is {{round_max}}.

{{figure: two-rounds}}

The picture shows the worst moment to arrive, just after a full round has started. The message waits that round out. Its own round may be full too, with its pass the last to go. It still leaves just in time.

Now hold rounds to that limit. Intake is the door, so it does the counting.

For the next round it keeps a running total: a fixed cost for each pass, and the cost of a row for each waiting text. It counts every row at the top of its range, the longest it can be padded to. So padding can't make a round longer than its total.

If a new text would push the total past {{round_max}}, intake says "busy" at once.

{{figure: door-total}}

This is **admission control**: refusing work at the door when it can't be done in time. Of Files' contracts, {{doc_fit}} fit in the next round, and the rest hear "busy" within milliseconds. The balancer tries one other server for each. If that one is busy too, Files uses its word list.

Checking the total and adding to it is one step, so two texts can't both take the last place. When a round starts, a new total begins for the one after it.

Counting requests wouldn't do, since one contract is more work than a hundred messages. Nor would accepting everything and dropping what is late. The caller would wait out the whole ceiling to hear nothing.

Every round is let in under the same limit. So an accepted text never waits behind more than one full round and its own. That holds as long as passes take the time we predicted, which step 8 comes back to.

The cost: in a burst, some callers hear "busy" though a longer wait would have served them. And the door counts only time. It just let {{doc_fit}} in together.

## Step 7: Count a pass's memory before sending it {#memory}

The contracts the door let in fit the round's time. But in one pass they need {{ten_memory}}, and the accelerator has {{free_memory}} free. The pass would fail, and take every contract with it.

> Think first: Time allows {{doc_fit}} in a round. What else decides how many may share one pass?

The model's weights, the numbers it learned, are a tiny part of the memory, and the runtime keeps a tenth of it. What fills the rest is the work of the pass itself.

Each token needs {{token_bytes}} of working room. On top of that, our runtime writes down the **attention scores**, a number for every pair of tokens that says how much one matters to the other. The model compares each pair many times over, and all those scores take {{pair_bytes}} for each pair. So this part grows with the square of the row's length.

{{figure: row-memory}}

Ines's row needs {{msg_memory}}. Victor's is 64 times as long, so it has 4,096 times the pairs. It needs {{doc_memory}}, about 2,500 times as much in all. So {{doc_cap}} fit in a pass.

All of this can be worked out before the pass starts, from the number of rows and their padded length. If a pass wouldn't fit, the dispatcher takes the oldest rows that do. The rest go in a second pass of the same round.

{{figure: fits}}

Files' contracts go as {{doc_cap}}, then {{doc_rest}}. Both passes are in the same round, and all of them make their time. The door counts that second pass's fixed cost too, so the round still keeps to its limit. And the longest text we accept is one that fits by itself.

| Option | Verdict |
|---|---|
| At most a set number of rows | Breaks: a number that suits contracts wastes most of a pass on messages, and one that suits messages overflows on contracts |
| At most a set number of tokens | Breaks: a limit big enough for a round of messages would let in {{token_docs}}, over three times the {{doc_cap}} that fit |
| Send it, and split it if it fails | Works at a cost: each failure throws away a pass's time, and it happens in bursts, when time is shortest |
| Work out the memory first, and split before sending | Our pick |

The cost is a second fixed cost for a split pass. And the free memory we count must be the real one. Anything else that uses the accelerator makes the sum wrong.

The door and this check both lean on predictions. So far, those came from sums on paper.

## Step 8: Measure what each pass really costs {#learn}

A new version of the runtime makes every pass a quarter slower than our sums. The door still lets in what it thinks is {{round_max}} of work. The worst text now takes {{slow_worst}}, past the ceiling of {{ceiling_ms}}, and nothing warned us.

> Think first: The door promises a time for passes that haven't run. Where should its numbers come from?

Not from the accelerator's published speed. Passes like ours reach well under half of it, so every prediction would be far too short.

Measure instead, on this very server. Before a server takes traffic with a new model or runtime, it does a **warm-up**: trial passes, run before any real ones. It tries each range's top length with more and more rows, and records the time and the most memory used.

{{figure: cost-table@trials}}

From those it fills a small **cost table**. The table holds the fixed cost, and for each range the time and memory of one row at the range's top. The door and the dispatcher read only this table.

After the new runtime, the trial passes show a contract's row taking {{slow_doc}}, in place of {{doc_work}}. So the door stops at fewer contracts, and a round is {{round_max}} again.

Things also change while a server runs. So every real pass reports how long it took, and the table moves up as soon as passes run over. It comes down again only after a long stretch of faster ones.

{{figure: cost-table}}

What it holds is a time nearly all recent passes stay under, never their average. Many passes run over an average, and each one takes time from the rows behind it.

A new runtime may also need less memory. The dispatcher puts more contracts in a pass only once this server has measured that they fit. A server that restarts fills its table again before it serves.

The cost is a wait for the trial passes with every new version. And a careful table refuses a few texts that would have made it.

Passes now start on time and fit. Each one ends with a block of scores, and the block has no names on it.

## Step 9: Send each score to its own caller {#replies}

One pass carries texts from Chat, Mail and Files. Chat and Mail each count their requests from one, so both have a request 7 in it. Each score must reach the caller that asked, and nobody else.

{{figure: whose-row@block}}

> Think first: The accelerator hands back a block of scores with no names. How does Ines's reach Chat?

Matching scores to requests in the order they arrived is fragile. One cancelled request would shift every score after it to the wrong caller. And the request id alone isn't enough, since two callers used the same one.

So the dispatcher keeps a list beside every pass. Row 0 is Chat's request 7, row 1 is Mail's request 7, and so on, always the caller and its id together.

{{figure: whose-row}}

Until now, scores went straight back to intake. Now a **reply router** walks the block with that list. For each row, it checks that the request is still waiting for this very pass. Then it hands the score to intake, for that caller's connection.

Say Ines closes Chat while the pass runs. Her row is scored and dropped, and no other row moves. Had she closed it earlier, her text would have left the queue, and its cost the round's total.

The texts must stay apart inside the model too. An **attention mask**, a list of which tokens a token may look at, keeps each row to its own real tokens. It hides the padding as well. So one caller's text doesn't change a neighbour's score, beyond the rounding of the last digits.

How would we show that this holds? Each server scores a few test texts among the real ones, all day. It compares each score with the one that text got alone. A test that gets a wrong score, or somebody else's, rings an alarm.

Those tests notice a mix-up only when it touches one of them. The reply router's check on every row is what prevents it.

The cost is wasted work for callers who left in the middle of a pass. Every row now stands alone on the way out. Inside the pass, one bad row can still take the others down.

## Step 10: Fail one row, not its whole pass {#failures}

One odd text from Mail makes a pass of {{waiting}} stop with an error. A simple server fails the whole pass. Then everyone in it loses their score because of one caller's text.

> Think first: One text makes the whole pass fail. What do the other callers get?

If they all try again, the bad text comes back too. It joins another pass, and fails that one.

Keep a failure as small as its cause. There are three kinds.

The smallest is one row that comes back wrong, as something that isn't a number. Only that caller gets an error, and the rest are scored.

Next is a pass that stops with an error, like Mail's. The dispatcher splits it in half and runs both halves. It splits the failing half again, until the bad row is alone.

{{figure: halves}}

That's at most five splits, two small passes each, about 18 ms in all. Everyone else gets a score, and Mail gets one error. Running every row by itself would find it too, with a fixed cost for each.

A pass that runs out of memory is halved the same way, though the sums said it would fit. Its range's memory goes up in the cost table, so the next one is split first.

The worst is a pass that never returns. Nothing else can run while the accelerator hangs, so each waiting caller hears "busy" when its own {{ceiling_ms}} runs out.

A **watchdog**, a timer on every pass, gives up after {{stuck_after}}. No pass is predicted to take over {{round_max}}, so by then it's stuck, not slow. A tighter limit, such as twice the predicted time, would be about 3 ms for one message. Any small pause would then restart a healthy server.

{{figure: no-return}}

The server then takes no traffic, and anyone still waiting hears "busy". It restarts, loads the model, runs its trial passes, and tells the balancer it's ready. That can take a minute or more. The other servers cover its share, since we plan to use only {{plan_pct}} of each. Its queues are gone, but everyone in them already has an answer.

The cost is time. The extra small passes come out of the round, so a text late in that round may not make it. When its time is up it hears "busy", and it isn't sent.

The server now keeps its promises. Is it worth buying, and how many do we need?

## Step 11: Replay a real day to prove the gain {#proof}

On paper, batching needs {{servers}} where sending alone needs {{solo_servers}}. If passes reach only half the speed we assumed, it's {{servers_low}} against {{solo_low}}. And every one of these sums assumes full rounds and even arrivals. Real traffic comes in bursts.

{{figure: servers-needed}}

> Think first: You say batching saves most of the servers. What would you measure to show it before we buy any?

Count what a caller values: scores that arrive within the ceiling, each second. This is **goodput**: answers a second that arrive in time to be useful.

How busy the accelerator looks won't tell us. We send whenever it's free, so it looks busy even when its passes are nearly empty. More traffic just fills them.

How the test sends its requests matters as much. The easy test uses clients that each wait for a score before sending the next.

Take the door off, and give the server {{test_clients}} like that. The test reports {{closed_rate}}, which sounds fast. But each score took {{closed_wait}}. Every one was late, so the goodput was zero.

{{figure: two-tests@waiting}}

Those clients also hide trouble. When the server slows, they slow with it, so the line that real callers would form never shows.

So replay a real day. Intake already sees every request, so it logs each one's time, caller and length, never its text. A **replayer** sends that day to one spare server, each request at its recorded moment.

It doesn't wait for earlier ones to be answered, which makes this an **open-loop test**. The texts are made up, at the recorded lengths, since the work depends on length.

{{figure: two-tests}}

Run the day faster and faster, once with batching and once without. A server's capacity is the highest rate where at least {{in_time_pct}} of requests are scored in time. A "busy" counts as a miss. Take the worst of three runs, and buy servers on {{plan_pct}} of it.

Bursts really do change the answer. We simulated one server at {{server_plan}}, with the door on. With texts arriving one by one, all were in time.

With bursts of about a dozen texts of one length, about 98 in a hundred were, and the rest heard "busy". That misses the target.

So {{servers}} is a first guess, and the replay sets the number we buy. Spreading a burst over servers and giving a refused text a second try should both help (Go deeper).

| Test | Verdict |
|---|---|
| Clients that wait for each score | Breaks: they slow down with the server, so the line never shows |
| Requests at a steady rate | Works at a cost: a slow server shows, but there are no bursts, so the result is too good |
| A recorded day, on its own schedule | Our pick |

An hour of one server's traffic is millions of requests, so one late in a thousand is thousands of cases, enough to measure.

The cost is a spare server and a log of arrivals. And last week's day can't show a service that starts sending contracts tomorrow, so we run it again on fresh days.

## The final design {#final}

Here's the whole system.

{{figure: map}}

First, Ines's message on an ordinary afternoon.

{{figure: flow-message}}

And a burst of contracts from Files.

{{figure: flow-burst}}

## In the interview {#interview}

Spend your time on one server. The fleet is that server many times over, and every hard part is inside it. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: lengths, the ceiling, what a late score is worth, memory |
| 12 | Steps 1 to 4: the fixed cost, sharing a pass, when to send, queues by length |
| 13 | Steps 5 to 7: rounds, the door, memory |
| 9 | Steps 8 to 10: measured costs, replies, failures |
| 6 | Step 11: proving the gain |

Write the ceiling on the board early, and cut it in two rounds. It answers "how big is a batch", "what do you refuse" and "how long can anyone wait" in one go.

Expect pushes on holding a lone text for company, on dropping the padding, and on a caller with a much shorter deadline. Also on one service that changes what it sends, and on what changes if the model writes text. The steps and Go deeper answer each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with one message on one accelerator, and let each number push the design.

1. A pass that is mostly start-up: see the fixed cost.
2. A fixed cost paid by everyone: share one pass between many rows.
3. A message waiting beside an idle accelerator: send whenever it's free.
4. One contract that makes every row long: a queue for each range of lengths.
5. A lone contract passed over: rounds that take everything waiting.
6. A burst too big for the ceiling: half the ceiling to a round, and refuse the rest at the door.
7. Contracts that fit the time but not the memory: work it out first, and split the pass.
8. Sums that drift from the truth: a cost table, measured on this server.
9. Scores with no names: a list beside every pass, checked on every row.
10. One bad text that fails its neighbours: halve the pass until it's alone.
11. A gain that is only on paper: replay a real day, and count scores in time.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These are the pushes that come after the core.

### No padding, and no table of pairs {#no-padding}

Many runtimes work through attention in small tiles, and never write out the whole table of pairs. If ours could, a contract would need about a hundredth of the memory. Time would be the limit again, not memory.

Then the padding can go too. Texts can lie end to end in one long row, with the mask keeping each text to itself.

{{figure: end-to-end}}

The limit on a pass becomes a number of tokens, plus the time of each text's own pairs. That square is still there in the time, so a contract stays expensive, and the door still counts it.

This needs a model whose way of comparing tokens those runtimes support. Ours doesn't have one yet. If yours does, start here, and most of the queues in step 4 become one.

### A caller with only fifty milliseconds {#short-deadline}

A new service sends a tenth of its texts with a deadline of fifty milliseconds. A round under way can't be stopped, and a full one is longer than that.

So the door asks a different question for these. Do the rest of the round under way, one more pass and the time outside passes all fit in fifty milliseconds? If not, it says "busy" at once. If so, the text goes first in the next round, and counts in that round's total like any other.

At a quiet hour nearly all of them get in. At a busy one many won't, and the caller should be told how many were refused. If that stays high, give the service servers of its own with shorter rounds. Those hold fewer texts each, so the same traffic needs more servers.

### One service starts sending contracts {#heavy-caller}

One service sends a tenth of all traffic, all of it short. One day, a tenth of its texts become contracts. Only one request in a hundred has changed, and a chart of requests a second shows nothing. But the accelerators' work grows by {{heavy_pct}}.

{{figure: work-share}}

Servers we planned to run at {{plan_pct}} are now nearly nine tenths full. In a burst, everyone's "busy" count goes up.

So count each service in accelerator time, from the cost table, not in requests. Give each one a cap on its part of a round, which applies only when others are waiting. The service that changed then hears most of the "busy", and Ines doesn't. And size the fleet by work, so the change shows up as a need for more servers.

### Spreading requests over the servers {#fleet}

Picking the server that last looked emptiest has a trap. Reports are a moment old, so every balancer picks the same server, and a burst lands on it whole.

Instead, look at two servers picked at random, and take the one with less waiting work. This is the **power of two choices**. It spreads a burst, and needs only a rough idea of who is busy. "Work" here is the door's own total, not a count of requests.

A refused text gets one more try, on another server, and no more. Otherwise a busy fleet would drown in its own retries. The replay has to send that second try too, or it leaves out load the fleet will really see.

A caller may also lose its connection and ask again, with the same request id. The new connection replaces the old one on the server that still holds the text, so it's scored once. If the balancer picks another server, the text is scored twice, which costs a row and harms nothing.

When a server dies, its callers' connections close, and they ask again.

### Where the rest of the cost is {#cheaper}

By the paper figures, a million requests cost {{solo_cost}} sent alone and {{cost}} batched, at {{price}} an hour for each server.

What's left to save? In a full round, one pass for each queue, the fixed costs are under a tenth of the time. Halving them would save less than a twentieth.

The larger parts are padding and the rare long texts. Narrower ranges at the long end cut padding where it costs most. A runtime with faster attention cuts the square itself. And at night the fleet can shrink, as long as each server that comes back runs its trial passes before the morning rise.

### Two models on one accelerator {#two-models}

A second small model could share the accelerator, and its weights would easily fit. But the round's time and the free memory are shared as well.

So one dispatcher must plan for both. Each model gets queues of its own, and every round takes from all of them under the same limits. The trial passes run with both models loaded, since each leaves the other less memory.

With a dispatcher each, both would count the whole round and the whole memory as their own, and both promises would break.

### Why a score can change in its last digits {#tiny-differences}

The same text can get a slightly different score on another day. That's usually not a bug. The accelerator adds numbers in a different order for a pass of a different shape, and each sum is rounded.

So when trial passes and test texts compare a score with the one given alone, they allow a tiny difference. A larger one is a real fault, such as a row that sees its neighbour or its own padding.

### When the model writes text {#writes-text}

Ours reads a text once. A model that writes needs a pass for every token of its answer, hundreds of them, and nobody knows how many until it stops.

So a batch can't be fixed for the length of an answer. It is made up again at every token, and texts join and leave between passes. Each text also keeps what the model worked out so far in memory, and that grows with every token.

The ceiling changes as well. It becomes a wait for the first token, and then a steady pace after it. What stays is the heart of this design: share the fixed cost, and admit only what fits in time and memory.
